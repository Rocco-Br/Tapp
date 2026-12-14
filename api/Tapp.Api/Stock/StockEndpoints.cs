using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Stock;

public record StockItemDto(int Id, string Name, string Unit, int Quantity, int LowAt);

public static class StockEndpoints
{
    public static void MapStockEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stock").RequireAuthorization(Policies.Staff);

        group.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.StockItems
            .OrderBy(i => i.Name.ToLower())
            .Select(i => new StockItemDto(i.Id, i.Name, i.Unit, i.Quantity, i.LowAt))
            .ToListAsync()));
    }
}
