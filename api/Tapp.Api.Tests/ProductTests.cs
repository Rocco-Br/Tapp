using System.Net;
using System.Net.Http.Json;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Products;

namespace Tapp.Api.Tests;

public class ProductTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<Product> AddProduct(string name, string category, int priceCents = 250, bool isHidden = false) =>
        api.InDb(async db =>
        {
            var product = new Product { Name = name, Category = category, PriceCents = priceCents, IsHidden = isHidden };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return product;
        });

    [Fact]
    public async Task List_returns_all_products_including_hidden_by_category_then_name()
    {
        var nachos = await AddProduct("Nacho's", "Snacks", 600, isHidden: true);
        await AddProduct("bitterballen", "Snacks");
        await AddProduct("Spa rood", "fris");
        var client = await api.LoginAsAdmin();

        var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/products");

        var keys = products!.Select(p => (p.Category, p.Name)).ToList();
        Assert.Equal(keys.OrderBy(k => k.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(k => k.Name, StringComparer.OrdinalIgnoreCase), keys);
        Assert.Contains(new ProductDto(nachos.Id, "Nacho's", "", "Snacks", 600, false, true), products);
    }

    [Fact]
    public async Task List_is_forbidden_for_employees()
    {
        await api.CreateUser("product-employee", Roles.Employee);
        var client = await api.LoginAs("product-employee", "secret");

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static ProductRequest Request(
        string name = "Cola", string category = "Fris", int priceCents = 250, string description = "",
        bool is18Plus = false, bool isHidden = false) =>
        new(name, description, category, priceCents, is18Plus, isHidden);

    [Fact]
    public async Task Create_trims_and_returns_the_product()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products",
            Request(" Rum-cola ", " Mix ", 650, " Met ijs ", is18Plus: true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equal(new ProductDto(created!.Id, "Rum-cola", "Met ijs", "Mix", 650, true, false), created);
        Assert.Contains(created, await client.GetFromJsonAsync<List<ProductDto>>("/api/products"));
    }

    [Theory]
    [InlineData(" ", "Fris", 250, "NameRequired")]
    [InlineData("Cola", "", 250, "CategoryRequired")]
    [InlineData("Cola", "Fris", -1, "PriceInvalid")]
    [InlineData("Cola", "Fris", 100_001, "PriceInvalid")]
    public async Task Create_returns_error_code(string name, string category, int priceCents, string code)
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products", Request(name, category, priceCents));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Create_accepts_a_free_product()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products", Request("Water", priceCents: 0));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_is_forbidden_for_employees()
    {
        await api.CreateUser("product-create-employee", Roles.Employee);
        var client = await api.LoginAs("product-create-employee", "secret");

        var response = await client.PostAsJsonAsync("/api/products", Request());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_changes_all_fields()
    {
        var product = await AddProduct("Cola", "Fris");
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/products/{product.Id}",
            Request("Bier", "Bier", 300, "Van de tap", is18Plus: true, isHidden: true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new ProductDto(product.Id, "Bier", "Van de tap", "Bier", 300, true, true),
            await response.Content.ReadFromJsonAsync<ProductDto>());
    }

    [Fact]
    public async Task Update_unknown_product_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync("/api/products/999999", Request());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_product()
    {
        var product = await AddProduct("Weg ermee", "Fris");
        var client = await api.LoginAsAdmin();

        var response = await client.DeleteAsync($"/api/products/{product.Id}");
        var again = await client.DeleteAsync($"/api/products/{product.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }
}
