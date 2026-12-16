using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Products;

public record StockAmountDto(int StockItemId, int Amount);

public record ProductDto(
    int Id, string Name, string Description, string Category, int PriceCents, bool Is18Plus, bool IsHidden,
    List<StockAmountDto> StockAmounts);

public record ProductRequest(
    string Name, string Description, string Category, int PriceCents, bool Is18Plus, bool IsHidden,
    List<StockAmountDto> StockAmounts);

public static class ProductEndpoints
{
    private const int MaxPriceCents = 100_000;
    private const int MaxAmount = 1_000_000;

    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").RequireAuthorization(Policies.Admin);

        group.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.Products
            .OrderBy(p => p.Category.ToLower()).ThenBy(p => p.Name.ToLower())
            .Select(p => ToDto(p))
            .ToListAsync()));

        group.MapPost("/", async Task<Results<Created<ProductDto>, ValidationProblem>> (
            ProductRequest request, AppDbContext db) =>
        {
            if (await Validate(request, db) is { Count: > 0 } errors)
            {
                return TypedResults.ValidationProblem(errors);
            }

            var product = new Product { Name = "", Category = "" };
            Apply(product, request);
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/products/{product.Id}", ToDto(product));
        });

        group.MapPut("/{id:int}", async Task<Results<Ok<ProductDto>, NotFound, ValidationProblem>> (
            int id, ProductRequest request, AppDbContext db) =>
        {
            if (await Validate(request, db) is { Count: > 0 } errors)
            {
                return TypedResults.ValidationProblem(errors);
            }
            if (await db.Products.FindAsync(id) is not { } product)
            {
                return TypedResults.NotFound();
            }

            Apply(product, request);
            await db.SaveChangesAsync();
            return TypedResults.Ok(ToDto(product));
        });

        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, AppDbContext db) =>
            await db.Products.Where(p => p.Id == id).ExecuteDeleteAsync() > 0
                ? TypedResults.NoContent()
                : TypedResults.NotFound());
    }

    private static ProductDto ToDto(Product product) => new(
        product.Id, product.Name, product.Description, product.Category, product.PriceCents, product.Is18Plus, product.IsHidden,
        ToDtos(product.StockAmounts));

    private static List<StockAmountDto> ToDtos(List<StockAmount> amounts) =>
        [.. amounts.Select(a => new StockAmountDto(a.StockItemId, a.Amount))];

    private static List<StockAmount> FromDtos(List<StockAmountDto>? amounts) =>
        [.. (amounts ?? []).Select(a => new StockAmount { StockItemId = a.StockItemId, Amount = a.Amount })];

    private static void Apply(Product product, ProductRequest request)
    {
        product.Name = request.Name.Trim();
        product.Description = (request.Description ?? "").Trim();
        product.Category = request.Category.Trim();
        product.PriceCents = request.PriceCents;
        product.Is18Plus = request.Is18Plus;
        product.IsHidden = request.IsHidden;
        product.StockAmounts = FromDtos(request.StockAmounts);
    }

    private static async Task<Dictionary<string, string[]>> Validate(ProductRequest request, AppDbContext db)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors["NameRequired"] = ["Name is required."];
        }
        else if (request.Name.Trim().Length > 100)
        {
            errors["NameTooLong"] = ["Name is at most 100 characters."];
        }
        if ((request.Description ?? "").Trim().Length > 500)
        {
            errors["DescriptionTooLong"] = ["Description is at most 500 characters."];
        }
        if (string.IsNullOrWhiteSpace(request.Category))
        {
            errors["CategoryRequired"] = ["Category is required."];
        }
        else if (request.Category.Trim().Length > 50)
        {
            errors["CategoryTooLong"] = ["Category is at most 50 characters."];
        }
        if (request.PriceCents is < 0 or > MaxPriceCents)
        {
            errors["PriceInvalid"] = [$"Price is between 0 and {MaxPriceCents} cents."];
        }
        await ValidateStockUsage(request.StockAmounts, db, errors);
        return errors;
    }

    private static async Task ValidateStockUsage(
        List<StockAmountDto>? amounts, AppDbContext db, Dictionary<string, string[]> errors)
    {
        var ids = (amounts ?? []).Select(a => a.StockItemId).ToList();
        if ((amounts ?? []).Any(a => a.Amount is < 1 or > MaxAmount))
        {
            errors["StockAmountInvalid"] = [$"Amount is between 1 and {MaxAmount}."];
        }
        if (ids.Distinct().Count() < ids.Count)
        {
            errors["StockItemDuplicate"] = ["Each stock item is used once."];
        }
        if (await db.StockItems.CountAsync(i => ids.Contains(i.Id)) < ids.Distinct().Count())
        {
            errors["StockItemUnknown"] = ["Stock item does not exist."];
        }
    }
}
