using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Products;

public record StockAmountDto(int StockItemId, int Amount);

public record OptionDto(int Id, string Name, List<StockAmountDto> StockAmounts);

public record OptionGroupDto(int Id, string Name, List<OptionDto> Options);

public record ProductDto(
    int Id, string Name, string Description, string Category, int PriceCents, bool Is18Plus, bool IsHidden,
    List<StockAmountDto> StockAmounts, List<OptionGroupDto> OptionGroups, Guid? PictureId);

public record OptionRequest(int? Id, string Name, List<StockAmountDto> StockAmounts);

public record OptionGroupRequest(int? Id, string Name, List<OptionRequest> Options);

public record ProductRequest(
    string Name, string Description, string Category, int PriceCents, bool Is18Plus, bool IsHidden,
    List<StockAmountDto> StockAmounts, List<OptionGroupRequest> OptionGroups);

public static class ProductEndpoints
{
    private const int MaxPriceCents = 100_000;
    private const int MaxAmount = 1_000_000;

    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").RequireAuthorization(Policies.Admin);

        group.MapGet("/", ListProducts);
        group.MapPost("/", CreateProduct);
        group.MapPut("/{id:int}", UpdateProduct);
        group.MapDelete("/{id:int}", DeleteProduct);
    }

    private static async Task<Ok<List<ProductDto>>> ListProducts(AppDbContext db) =>
        TypedResults.Ok((await WithOptions(db)
            .OrderBy(p => p.Category.ToLower()).ThenBy(p => p.Name.ToLower())
            .ToListAsync())
        .Select(ToDto).ToList());

    private static async Task<Results<Created<ProductDto>, ValidationProblem>> CreateProduct(
        ProductRequest request, AppDbContext db)
    {
        var product = new Product { Name = "", Category = "" };
        if (await Validate(request, product, db) is { Count: > 0 } errors)
        {
            return TypedResults.ValidationProblem(errors);
        }

        Apply(product, request, await CategorySpelling(request, product, db));
        db.Products.Add(product);
        if (await Save(db) is { Count: > 0 } saveErrors)
        {
            return TypedResults.ValidationProblem(saveErrors);
        }
        return TypedResults.Created($"/api/products/{product.Id}", ToDto(product));
    }

    private static async Task<Results<Ok<ProductDto>, NotFound, ValidationProblem>> UpdateProduct(
        int id, ProductRequest request, AppDbContext db)
    {
        if (await WithOptions(db).SingleOrDefaultAsync(p => p.Id == id) is not { } product)
        {
            return TypedResults.NotFound();
        }
        if (await Validate(request, product, db) is { Count: > 0 } errors)
        {
            return TypedResults.ValidationProblem(errors);
        }

        Apply(product, request, await CategorySpelling(request, product, db));
        if (await Save(db) is { Count: > 0 } saveErrors)
        {
            return TypedResults.ValidationProblem(saveErrors);
        }
        return TypedResults.Ok(ToDto(product));
    }

    private static async Task<Results<NoContent, NotFound>> DeleteProduct(int id, AppDbContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (await db.LockProduct(id).Select(p => new { p.PictureId }).SingleOrDefaultAsync() is not { } product)
        {
            return TypedResults.NotFound();
        }
        await db.Products.Where(p => p.Id == id).ExecuteDeleteAsync();
        await db.ProductPictures.Where(p => p.Id == product.PictureId).ExecuteDeleteAsync();
        await transaction.CommitAsync();
        return TypedResults.NoContent();
    }

    private static IQueryable<Product> WithOptions(AppDbContext db) =>
        db.Products.Include(p => p.OptionGroups).ThenInclude(g => g.Options).AsSplitQuery();

    private static ProductDto ToDto(Product product) => new(
        product.Id, product.Name, product.Description, product.Category, product.PriceCents, product.Is18Plus, product.IsHidden,
        ToDtos(product.StockAmounts),
        [.. product.OptionGroups.OrderBy(g => g.Id).Select(g => new OptionGroupDto(g.Id, g.Name,
            [.. g.Options.OrderBy(o => o.Id).Select(o => new OptionDto(o.Id, o.Name, ToDtos(o.StockAmounts)))]))],
        product.PictureId);

    private static List<StockAmountDto> ToDtos(List<StockAmount> amounts) =>
        [.. amounts.Select(a => new StockAmountDto(a.StockItemId, a.Amount))];

    private static List<StockAmount> FromDtos(List<StockAmountDto>? amounts) =>
        [.. (amounts ?? []).Select(a => new StockAmount { StockItemId = a.StockItemId, Amount = a.Amount })];

    private static async Task<string> CategorySpelling(ProductRequest request, Product product, AppDbContext db)
    {
        var category = request.Category.Trim();
        return await db.Products
            .Where(p => p.Id != product.Id && p.Category.ToLower() == category.ToLower())
            .OrderByDescending(p => p.Category == category).ThenBy(p => p.Id)
            .Select(p => p.Category)
            .FirstOrDefaultAsync() ?? category;
    }

    private static void Apply(Product product, ProductRequest request, string category)
    {
        product.Name = request.Name.Trim();
        product.Description = (request.Description ?? "").Trim();
        product.Category = category;
        product.PriceCents = request.PriceCents;
        product.Is18Plus = request.Is18Plus;
        product.IsHidden = request.IsHidden;
        product.StockAmounts = FromDtos(request.StockAmounts);
        product.OptionGroups = [.. (request.OptionGroups ?? []).Select(g =>
        {
            var group = product.OptionGroups.SingleOrDefault(e => e.Id == g.Id) ?? new OptionGroup { Name = "" };
            group.Name = g.Name.Trim();
            group.Options = [.. g.Options.Select(o =>
            {
                var option = group.Options.SingleOrDefault(e => e.Id == o.Id) ?? new Option { Name = "" };
                option.Name = o.Name.Trim();
                option.StockAmounts = FromDtos(o.StockAmounts);
                return option;
            })];
            return group;
        })];
    }

    private static async Task<Dictionary<string, string[]>> Save(AppDbContext db)
    {
        try
        {
            await db.SaveChangesAsync();
            return [];
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ForeignKeyViolation,
            ConstraintName: "FK_ProductStockAmounts_StockItems_StockItemId" or "FK_OptionStockAmounts_StockItems_StockItemId",
        } violation)
        {
            var prefix = violation.TableName == "OptionStockAmounts" ? "Option" : "";
            return new() { [$"{prefix}StockItemUnknown"] = ["Stock item does not exist."] };
        }
    }

    private static async Task<Dictionary<string, string[]>> Validate(
        ProductRequest request, Product product, AppDbContext db)
    {
        if (HasNullEntries(request))
        {
            return new() { ["NullEntry"] = ["Lists cannot contain null."] };
        }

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
        if (request.PriceCents < 0)
        {
            errors["PriceInvalid"] = ["Price cannot be negative."];
        }
        else if (request.PriceCents > MaxPriceCents)
        {
            errors["PriceTooHigh"] = [$"Price is at most {MaxPriceCents} cents."];
        }
        await ValidateStockUsage([request.StockAmounts], "", db, errors);
        await ValidateOptionGroups(request.OptionGroups ?? [], product, db, errors);
        return errors;
    }

    private static bool HasNullEntries(ProductRequest request) =>
        (request.StockAmounts ?? []).Contains(null!)
        || (request.OptionGroups ?? []).Any(g => g is null
            || (g.Options ?? []).Any(o => o is null || (o.StockAmounts ?? []).Contains(null!)));

    private static async Task ValidateOptionGroups(
        List<OptionGroupRequest> groups, Product product, AppDbContext db, Dictionary<string, string[]> errors)
    {
        if (groups.Any(g => string.IsNullOrWhiteSpace(g.Name) || g.Name.Trim().Length > 50))
        {
            errors["OptionGroupNameInvalid"] = ["Group name is required and at most 50 characters."];
        }
        var options = groups.SelectMany(g => g.Options ?? []).ToList();
        if (groups.Any(g => g.Options is not { Count: > 0 }))
        {
            errors["OptionGroupEmpty"] = ["A group has at least one option."];
        }
        if (options.Any(o => string.IsNullOrWhiteSpace(o.Name) || o.Name.Trim().Length > 50))
        {
            errors["OptionNameInvalid"] = ["Option name is required and at most 50 characters."];
        }

        var groupIds = groups.Where(g => g.Id is not null).Select(g => g.Id).ToList();
        var optionIds = options.Where(o => o.Id is not null).Select(o => o.Id).ToList();
        var unknown = groupIds.Distinct().Count() < groupIds.Count
            || optionIds.Distinct().Count() < optionIds.Count
            || groups.Any(g => g.Id is not null && product.OptionGroups.All(e => e.Id != g.Id))
            || groups.Any(g => (g.Options ?? []).Any(o => o.Id is not null
                && product.OptionGroups.SingleOrDefault(e => e.Id == g.Id)?.Options.Any(e => e.Id == o.Id) != true));
        if (unknown)
        {
            errors["OptionUnknown"] = ["Option group or option does not belong to this product."];
        }

        await ValidateStockUsage([.. options.Select(o => o.StockAmounts)], "Option", db, errors);
    }

    private static async Task ValidateStockUsage(
        List<List<StockAmountDto>?> lists, string prefix, AppDbContext db, Dictionary<string, string[]> errors)
    {
        var amounts = lists.Select(l => l ?? []).ToList();
        if (amounts.Any(l => l.Any(a => a.Amount is < 1 or > MaxAmount)))
        {
            errors[$"{prefix}StockAmountInvalid"] = [$"Amount is between 1 and {MaxAmount}."];
        }
        if (amounts.Any(l => l.DistinctBy(a => a.StockItemId).Count() < l.Count))
        {
            errors[$"{prefix}StockItemDuplicate"] = ["Each stock item is used once."];
        }
        var ids = amounts.SelectMany(l => l.Select(a => a.StockItemId)).Distinct().ToList();
        if (await db.StockItems.CountAsync(i => ids.Contains(i.Id)) < ids.Count)
        {
            errors[$"{prefix}StockItemUnknown"] = ["Stock item does not exist."];
        }
    }
}
