using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Data;

namespace Tapp.Api.Menu;

public record MenuOptionDto(int Id, string Name, bool IsSoldOut);

public record MenuOptionGroupDto(int Id, string Name, List<MenuOptionDto> Options);

public record MenuProductDto(
    int Id, string Name, string Description, int PriceCents, bool Is18Plus, bool IsSoldOut, List<MenuOptionGroupDto> OptionGroups,
    Guid? PictureId);

public record MenuCategoryDto(string Name, List<MenuProductDto> Products);

public static class MenuEndpoints
{
    public static void MapMenuEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/menu", Menu).RequireAuthorization();
    }

    private static async Task<Ok<List<MenuCategoryDto>>> Menu(AppDbContext db)
    {
        var products = await db.Products
            .Where(p => !p.IsHidden)
            .Include(p => p.OptionGroups).ThenInclude(g => g.Options)
            .AsSplitQuery()
            .OrderBy(p => p.Category.ToLower()).ThenBy(p => p.Name.ToLower())
            .ToListAsync();
        var stock = await db.StockItems.ToDictionaryAsync(i => i.Id, i => i.Quantity);
        return TypedResults.Ok(products
            .GroupBy(p => p.Category)
            .Select(c => new MenuCategoryDto(c.Key, [.. c.Select(p => ToDto(p, stock))]))
            .ToList());
    }

    private static MenuProductDto ToDto(Product product, Dictionary<int, int> stock) => new(
        product.Id, product.Name, product.Description, product.PriceCents, product.Is18Plus, IsSoldOut(product.StockAmounts, stock),
        [.. product.OptionGroups.OrderBy(g => g.Id).Select(g => new MenuOptionGroupDto(g.Id, g.Name,
            [.. g.Options.OrderBy(o => o.Id).Select(o => new MenuOptionDto(o.Id, o.Name, IsSoldOut(o.StockAmounts, stock)))]))],
        product.PictureId);

    private static bool IsSoldOut(List<StockAmount> usage, Dictionary<int, int> stock) =>
        usage.Any(a => stock.GetValueOrDefault(a.StockItemId) < a.Amount);
}
