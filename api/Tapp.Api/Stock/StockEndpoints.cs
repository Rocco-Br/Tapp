using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Stock;

public record StockItemDto(int Id, string Name, string Unit, int Quantity, int LowAt);

public record StockItemRequest(string Name, string Unit, int LowAt = 5);

public record StockCorrectionRequest(int Delta, string Reason);

public record StockLogEntryDto(int Id, int Delta, string Reason, string User, DateTime At);

public static class StockEndpoints
{
    private const int MaxDelta = 1_000_000;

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

            var name = request.Name.Trim();
            if (await NameTaken(name, db))
            {
                return NameTakenProblem();
            }

            var item = new StockItem { Name = name, Unit = request.Unit.Trim(), LowAt = request.LowAt };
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

            var name = request.Name.Trim();
            if (name != item.Name && await NameTaken(name, db, id))
            {
                return NameTakenProblem();
            }

            item.Name = name;
            item.Unit = request.Unit.Trim();
            item.LowAt = request.LowAt;
            await db.SaveChangesAsync();
            return TypedResults.Ok(ToDto(item));
        });

        admin.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound, Conflict>> (int id, AppDbContext db) =>
        {
            if (await db.Products.AnyAsync(p => p.StockAmounts.Any(a => a.StockItemId == id))
                || await db.Options.AnyAsync(o => o.StockAmounts.Any(a => a.StockItemId == id)))
            {
                return TypedResults.Conflict();
            }
            try
            {
                return await db.StockItems.Where(i => i.Id == id).ExecuteDeleteAsync() > 0
                    ? TypedResults.NoContent()
                    : TypedResults.NotFound();
            }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.RestrictViolation)
            {
                return TypedResults.Conflict();
            }
        });

        admin.MapPost("/{id:int}/corrections", async Task<Results<Ok<StockItemDto>, NotFound, ValidationProblem>> (
            int id, StockCorrectionRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (request.Delta == 0)
            {
                errors["DeltaZero"] = ["Delta cannot be 0."];
            }
            else if (request.Delta is > MaxDelta or < -MaxDelta)
            {
                errors["DeltaTooLarge"] = [$"Delta is at most {MaxDelta} either way."];
            }
            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                errors["ReasonRequired"] = ["Reason is required."];
            }
            else if (request.Reason.Trim().Length > 200)
            {
                errors["ReasonTooLong"] = ["Reason is at most 200 characters."];
            }
            if (errors.Count > 0)
            {
                return TypedResults.ValidationProblem(errors);
            }

            await using var transaction = await db.Database.BeginTransactionAsync();
            var updated = await db.StockItems
                .Where(i => i.Id == id && i.Quantity + request.Delta >= 0)
                .ExecuteUpdateAsync(s => s.SetProperty(i => i.Quantity, i => i.Quantity + request.Delta));
            if (updated == 0)
            {
                return await db.StockItems.AnyAsync(i => i.Id == id)
                    ? TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["BelowZero"] = ["Stock cannot go below 0."] })
                    : TypedResults.NotFound();
            }

            db.StockLogs.Add(new StockLogEntry
            {
                StockItemId = id,
                Delta = request.Delta,
                Reason = request.Reason.Trim(),
                User = principal.Identity!.Name!,
                At = DateTime.UtcNow,
            });
            await db.SaveChangesAsync();
            var item = await db.StockItems.AsNoTracking().SingleAsync(i => i.Id == id);
            await transaction.CommitAsync();

            return TypedResults.Ok(ToDto(item));
        });

        admin.MapGet("/{id:int}/log", async Task<Results<Ok<List<StockLogEntryDto>>, NotFound>> (int id, AppDbContext db) =>
            await db.StockItems.AnyAsync(i => i.Id == id)
                ? TypedResults.Ok(await db.StockLogs
                    .Where(e => e.StockItemId == id)
                    .OrderByDescending(e => e.At).ThenByDescending(e => e.Id)
                    .Select(e => new StockLogEntryDto(e.Id, e.Delta, e.Reason, e.User, e.At))
                    .ToListAsync())
                : TypedResults.NotFound());
    }

    private static StockItemDto ToDto(StockItem item) => new(item.Id, item.Name, item.Unit, item.Quantity, item.LowAt);

    private static Task<bool> NameTaken(string name, AppDbContext db, int? ownId = null) =>
        db.StockItems.AnyAsync(i => i.Id != ownId && i.Name.ToLower() == name.ToLower());

    private static ValidationProblem NameTakenProblem() =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["NameTaken"] = ["Name is already in use."] });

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
