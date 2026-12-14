using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Stock;

public record StockItemDto(int Id, string Name, string Unit, int Quantity, int LowAt);

public record StockItemRequest(string Name, string Unit, int LowAt);

public static class StockEndpoints
{
    public static void MapStockEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stock").RequireAuthorization(Policies.Staff);

        group.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.StockItems
            .OrderBy(i => i.Name.ToLower())
            .Select(i => ToDto(i))
            .ToListAsync()));

        var admin = group.MapGroup("/").RequireAuthorization(Policies.Admin);

        admin.MapPost("/", async Task<Results<Created<StockItemDto>, ValidationProblem>> (
            StockItemRequest request, AppDbContext db) =>
        {
            if (Validate(request) is { Count: > 0 } errors)
            {
                return TypedResults.ValidationProblem(errors);
            }

            var item = new StockItem { Name = request.Name.Trim(), Unit = request.Unit.Trim(), LowAt = request.LowAt };
            db.StockItems.Add(item);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/stock/{item.Id}", ToDto(item));
        });

        admin.MapPut("/{id:int}", async Task<Results<Ok<StockItemDto>, NotFound, ValidationProblem>> (
            int id, StockItemRequest request, AppDbContext db) =>
        {
            if (Validate(request) is { Count: > 0 } errors)
            {
                return TypedResults.ValidationProblem(errors);
            }
            if (await db.StockItems.FindAsync(id) is not { } item)
            {
                return TypedResults.NotFound();
            }

            item.Name = request.Name.Trim();
            item.Unit = request.Unit.Trim();
            item.LowAt = request.LowAt;
            await db.SaveChangesAsync();
            return TypedResults.Ok(ToDto(item));
        });

        admin.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, AppDbContext db) =>
            await db.StockItems.Where(i => i.Id == id).ExecuteDeleteAsync() > 0
                ? TypedResults.NoContent()
                : TypedResults.NotFound());
    }

    private static StockItemDto ToDto(StockItem item) => new(item.Id, item.Name, item.Unit, item.Quantity, item.LowAt);

    private static Dictionary<string, string[]> Validate(StockItemRequest request)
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
        if (string.IsNullOrWhiteSpace(request.Unit))
        {
            errors["UnitRequired"] = ["Unit is required."];
        }
        else if (request.Unit.Trim().Length > 50)
        {
            errors["UnitTooLong"] = ["Unit is at most 50 characters."];
        }
        if (request.LowAt < 0)
        {
            errors["LowAtNegative"] = ["Threshold cannot be negative."];
        }
        return errors;
    }
}
