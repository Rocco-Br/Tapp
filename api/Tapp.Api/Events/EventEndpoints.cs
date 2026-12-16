using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Events;

public record EventDto(int Id, string Name, DateTime StartedAt, DateTime? EndedAt);

public record StartEventRequest(string Name, bool ResetStock = false);

public record OrderCountsDto(int Total, int Open);

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/events").RequireAuthorization();

        group.MapGet("/current", async Task<Results<Ok<EventDto>, NoContent>> (AppDbContext db) =>
            await db.Events.Running().Select(e => ToDto(e)).SingleOrDefaultAsync() is { } current
                ? TypedResults.Ok(current)
                : TypedResults.NoContent());

        var admin = group.MapGroup("/").RequireAuthorization(Policies.Admin);

        admin.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.Events
            .Where(e => e.EndedAt != null)
            .OrderByDescending(e => e.StartedAt)
            .Select(e => ToDto(e))
            .ToListAsync()));

        admin.MapPost("/", async Task<Results<Created<EventDto>, Conflict, ValidationProblem>> (
            StartEventRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var name = request.Name?.Trim() ?? "";
            var errors = new Dictionary<string, string[]>();
            if (name.Length == 0)
            {
                errors["NameRequired"] = ["Name is required."];
            }
            else if (name.Length > 100)
            {
                errors["NameTooLong"] = ["Name is at most 100 characters."];
            }
            if (errors.Count > 0)
            {
                return TypedResults.ValidationProblem(errors);
            }

            await using var transaction = await db.Database.BeginTransactionAsync();
            var started = new Event { Name = name, StartedAt = DateTime.UtcNow };
            db.Events.Add(started);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException e) when (e.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: AppDbContext.RunningEventIndex,
            })
            {
                return TypedResults.Conflict();
            }

            if (request.ResetStock)
            {
                var items = await db.StockItems
                    .FromSql($"SELECT * FROM \"StockItems\" WHERE \"Quantity\" <> 0 FOR UPDATE")
                    .ToListAsync();
                foreach (var item in items)
                {
                    db.StockLogs.Add(new StockLogEntry
                    {
                        StockItemId = item.Id,
                        Delta = -item.Quantity,
                        Reason = $"Voorraad op 0 bij start van {name}",
                        User = principal.Identity!.Name!,
                        At = started.StartedAt,
                    });
                    item.Quantity = 0;
                }
                await db.SaveChangesAsync();
            }

            await transaction.CommitAsync();
            return TypedResults.Created("/api/events/current", ToDto(started));
        });

        admin.MapGet("/{id:int}/order-counts", async (int id, AppDbContext db) =>
            TypedResults.Ok(new OrderCountsDto(
                await db.Orders.CountAsync(o => o.EventId == id),
                await db.Orders.CountAsync(o => o.EventId == id
                    && (o.Status == OrderStatus.New || o.Status == OrderStatus.Preparing)))));

        admin.MapPost("/{id:int}/stop", async Task<Results<NoContent, NotFound, Conflict>> (int id, AppDbContext db) =>
        {
            if (await db.Events.Running().Where(e => e.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.EndedAt, DateTime.UtcNow)) > 0)
            {
                return TypedResults.NoContent();
            }
            return await db.Events.AnyAsync(e => e.Id == id) ? TypedResults.Conflict() : TypedResults.NotFound();
        });
    }

    private static EventDto ToDto(Event e) => new(e.Id, e.Name, e.StartedAt, e.EndedAt);
}
