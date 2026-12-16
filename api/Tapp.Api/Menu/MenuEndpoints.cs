using Microsoft.EntityFrameworkCore;
using Tapp.Api.Data;

namespace Tapp.Api.Menu;

public record MenuOptionDto(int Id, string Name);

public record MenuOptionGroupDto(int Id, string Name, List<MenuOptionDto> Options);

public record MenuProductDto(
    int Id, string Name, string Description, int PriceCents, bool Is18Plus, List<MenuOptionGroupDto> OptionGroups);

public record MenuCategoryDto(string Name, List<MenuProductDto> Products);

public static class MenuEndpoints
{
    public static void MapMenuEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/menu", async (AppDbContext db) =>
        {
            var products = await db.Products
                .Where(p => !p.IsHidden)
                .Include(p => p.OptionGroups).ThenInclude(g => g.Options)
                .AsSplitQuery()
                .OrderBy(p => p.Category.ToLower()).ThenBy(p => p.Name.ToLower())
                .ToListAsync();
            return TypedResults.Ok(products
                .GroupBy(p => p.Category)
                .Select(c => new MenuCategoryDto(c.Key, [.. c.Select(ToDto)]))
                .ToList());
        }).RequireAuthorization();
    }

    private static MenuProductDto ToDto(Product product) => new(
        product.Id, product.Name, product.Description, product.PriceCents, product.Is18Plus,
        [.. product.OptionGroups.OrderBy(g => g.Id).Select(g => new MenuOptionGroupDto(g.Id, g.Name,
            [.. g.Options.OrderBy(o => o.Id).Select(o => new MenuOptionDto(o.Id, o.Name))]))]);
}
