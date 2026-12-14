using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Products;

public record ProductDto(int Id, string Name, string Description, string Category, int PriceCents, bool Is18Plus, bool IsHidden);

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").RequireAuthorization(Policies.Admin);

        group.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.Products
            .OrderBy(p => p.Category.ToLower()).ThenBy(p => p.Name.ToLower())
            .Select(p => ToDto(p))
            .ToListAsync()));
    }

    private static ProductDto ToDto(Product product) => new(
        product.Id, product.Name, product.Description, product.Category, product.PriceCents, product.Is18Plus, product.IsHidden);
}
