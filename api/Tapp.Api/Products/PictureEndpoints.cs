using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Products;

public static class PictureEndpoints
{
    private const int MaxBytes = 2 * 1024 * 1024;

    public static void MapPictureEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/products/{id:int}/picture", [DisableRequestSizeLimit] async Task<Results<NoContent, NotFound, ValidationProblem>> (
            int id, Stream body, AppDbContext db) =>
        {
            var buffer = new byte[MaxBytes + 1];
            var length = await body.ReadAtLeastAsync(buffer, buffer.Length, throwOnEndOfStream: false);
            if (length > MaxBytes)
            {
                return Invalid("PictureTooLarge", "Picture is at most 2 MB.");
            }
            var bytes = buffer[..length];
            if (ContentType(bytes) is not { } contentType)
            {
                return Invalid("PictureTypeInvalid", "Picture is a jpg, png or webp.");
            }

            await using var transaction = await db.Database.BeginTransactionAsync();
            if (await db.LockProduct(id).Select(p => new { p.PictureId }).SingleOrDefaultAsync() is not { } old)
            {
                return TypedResults.NotFound();
            }
            var picture = new ProductPicture { ContentType = contentType, Bytes = bytes };
            db.ProductPictures.Add(picture);
            await db.SaveChangesAsync();
            await db.Products.Where(p => p.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.PictureId, picture.Id));
            await db.ProductPictures.Where(p => p.Id == old.PictureId).ExecuteDeleteAsync();
            await transaction.CommitAsync();
            return TypedResults.NoContent();
        }).RequireAuthorization(Policies.Admin);

        app.MapGet("/api/pictures/{pictureId:guid}", async Task<Results<FileContentHttpResult, NotFound>> (
            Guid pictureId, HttpResponse response, AppDbContext db) =>
        {
            if (await db.ProductPictures.AsNoTracking().SingleOrDefaultAsync(p => p.Id == pictureId) is not { } picture)
            {
                return TypedResults.NotFound();
            }
            response.Headers.CacheControl = "private, max-age=31536000, immutable";
            response.Headers.XContentTypeOptions = "nosniff";
            return TypedResults.Bytes(picture.Bytes, picture.ContentType);
        }).Produces<FileContentHttpResult>(StatusCodes.Status200OK, "image/jpeg", "image/png", "image/webp").RequireAuthorization();
    }

    private static string? ContentType(ReadOnlySpan<byte> bytes) =>
        bytes.StartsWith<byte>([0xFF, 0xD8, 0xFF]) ? "image/jpeg"
        : bytes.StartsWith<byte>([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ? "image/png"
        : bytes.Length >= 12 && bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WEBP"u8) ? "image/webp"
        : null;

    private static ValidationProblem Invalid(string code, string message) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]> { [code] = [message] });
}
