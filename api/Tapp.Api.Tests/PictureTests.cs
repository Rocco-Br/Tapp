using System.IO.Pipelines;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Products;

namespace Tapp.Api.Tests;

public class PictureTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private const int MaxBytes = 2 * 1024 * 1024;

    private static readonly byte[] Jpg = [0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3];
    private static readonly byte[] Webp = [.. "RIFF"u8, 4, 0, 0, 0, .. "WEBP"u8, 1, 2, 3];

    private Task<int> AddProduct() => api.InDb(async db =>
    {
        var product = new Product { Name = "Pils", Category = "Bier" };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product.Id;
    });

    private static Task<HttpResponseMessage> Upload(
        HttpClient client, int productId, byte[] bytes, string contentType = "application/octet-stream")
    {
        var body = new ByteArrayContent(bytes);
        body.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        return client.PutAsync($"/api/products/{productId}/picture", body);
    }

    private static async Task<Guid?> PictureId(HttpClient admin, int productId) =>
        (await admin.GetFromJsonAsync<List<ProductDto>>("/api/products"))!.Single(p => p.Id == productId).PictureId;

    private Task<int> UnusedPictures() => api.InDb(db =>
        db.ProductPictures.CountAsync(p => !db.Products.Any(product => product.PictureId == p.Id)));

    private static byte[] JpgOf(int length)
    {
        var bytes = new byte[length];
        Jpg.CopyTo(bytes, 0);
        return bytes;
    }

    public static TheoryData<byte[], string> Pictures => new()
    {
        { Jpg, "image/jpeg" },
        { Png, "image/png" },
        { Webp, "image/webp" },
    };

    [Theory]
    [MemberData(nameof(Pictures))]
    public async Task Upload_can_be_read_back_with_the_real_type_whatever_the_claimed_type(byte[] bytes, string contentType)
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();

        var uploaded = await Upload(admin, productId, bytes, "text/html");

        Assert.Equal(HttpStatusCode.NoContent, uploaded.StatusCode);
        var response = await admin.GetAsync($"/api/pictures/{await PictureId(admin, productId)}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(contentType, response.Content.Headers.ContentType!.ToString());
        Assert.Equal(bytes, await response.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task Picture_is_cached_privately_for_a_year_and_not_sniffed()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);

        var response = await admin.GetAsync($"/api/pictures/{await PictureId(admin, productId)}");

        Assert.Equal(["private, max-age=31536000, immutable"], response.Headers.NonValidated["Cache-Control"]);
        Assert.Equal(["nosniff"], response.Headers.GetValues("X-Content-Type-Options"));
        Assert.False(response.Headers.Contains("Pragma"));
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Replace_gives_a_new_id_and_removes_the_old_picture()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);
        var old = await PictureId(admin, productId);

        var response = await Upload(admin, productId, Png);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var replaced = await PictureId(admin, productId);
        Assert.NotEqual(old, replaced);
        Assert.Equal(Png, await admin.GetByteArrayAsync($"/api/pictures/{replaced}"));
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/pictures/{old}")).StatusCode);
        Assert.Equal(0, await UnusedPictures());
    }

    [Fact]
    public async Task Uploads_at_the_same_time_leave_one_picture()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Upload(admin, productId, Png)));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.NoContent, r.StatusCode));
        Assert.Equal(Png, await admin.GetByteArrayAsync($"/api/pictures/{await PictureId(admin, productId)}"));
        Assert.Equal(0, await UnusedPictures());
    }

    [Fact]
    public async Task Saving_the_product_keeps_its_picture()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);
        var pictureId = await PictureId(admin, productId);

        var response = await admin.PutAsJsonAsync($"/api/products/{productId}",
            new ProductRequest("Pils groot", "", "Bier", 400, true, false, [], []));

        Assert.NotNull(pictureId);
        Assert.Equal(pictureId, (await response.Content.ReadFromJsonAsync<ProductDto>())!.PictureId);
    }

    [Fact]
    public async Task Deleting_the_product_deletes_its_picture()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);
        var pictureId = await PictureId(admin, productId);

        var response = await admin.DeleteAsync($"/api/products/{productId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/pictures/{pictureId}")).StatusCode);
        Assert.Equal(0, await UnusedPictures());
    }

    [Fact]
    public async Task Upload_of_exactly_the_limit_is_accepted()
    {
        var admin = await api.LoginAsAdmin();

        var response = await Upload(admin, await AddProduct(), JpgOf(MaxBytes));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Too_large_returns_error_code_and_keeps_the_old_picture()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);
        var old = await PictureId(admin, productId);

        var response = await Upload(admin, productId, JpgOf(MaxBytes + 1));

        Assert.Equal(["PictureTooLarge"], await ApiFactory.ErrorCodes(response));
        Assert.Equal(old, await PictureId(admin, productId));
    }

    [Fact]
    public async Task Too_large_without_a_length_returns_error_code_without_waiting_for_the_end()
    {
        var login = await api.CreateClient().PostAsJsonAsync("/api/auth/login",
            new LoginRequest(ApiFactory.AdminUsername, ApiFactory.AdminPassword));
        var productId = await AddProduct();
        var neverEnding = new Pipe(new PipeOptions(pauseWriterThreshold: 0));
        await neverEnding.Writer.WriteAsync(JpgOf(MaxBytes + 1));

        var context = await api.Server.SendAsync(c =>
        {
            c.Request.Method = "PUT";
            c.Request.Path = $"/api/products/{productId}/picture";
            c.Request.Headers.Cookie = login.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
            c.Request.Body = neverEnding.Reader.AsStream();
        }).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Contains("PictureTooLarge", await new StreamReader(context.Response.Body).ReadToEndAsync());
    }

    [Theory]
    [InlineData("Dit is geen foto.")]
    [InlineData("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>")]
    [InlineData("RIFF1234WAVEfmt ")]
    [InlineData("RIFF")]
    [InlineData("")]
    public async Task Other_content_that_claims_to_be_a_jpg_returns_error_code(string content)
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();

        var response = await Upload(admin, productId, Encoding.UTF8.GetBytes(content), "image/jpeg");

        Assert.Equal(["PictureTypeInvalid"], await ApiFactory.ErrorCodes(response));
        Assert.Null(await PictureId(admin, productId));
    }

    [Fact]
    public async Task Unknown_product_and_unknown_picture_return_404()
    {
        var admin = await api.LoginAsAdmin();

        Assert.Equal(HttpStatusCode.NotFound, (await Upload(admin, 999999, Jpg)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/pictures/{Guid.NewGuid()}")).StatusCode);
        Assert.Equal(0, await UnusedPictures());
    }

    [Theory]
    [InlineData(Roles.Guest)]
    [InlineData(Roles.Employee)]
    public async Task Guests_and_employees_can_see_a_picture_but_not_upload_one(string role)
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);
        var pictureId = await PictureId(admin, productId);
        await api.CreateUser($"picture-{role}", role);
        var client = await api.LoginAs($"picture-{role}", "secret");

        Assert.Equal(HttpStatusCode.Forbidden, (await Upload(client, productId, Png)).StatusCode);
        Assert.Equal(Jpg, await client.GetByteArrayAsync($"/api/pictures/{pictureId}"));
    }

    [Fact]
    public async Task Without_cookie_both_return_401()
    {
        var admin = await api.LoginAsAdmin();
        var productId = await AddProduct();
        await Upload(admin, productId, Jpg);
        var client = api.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await Upload(client, productId, Png)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync($"/api/pictures/{await PictureId(admin, productId)}")).StatusCode);
    }
}
