using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Events;

public record EventDto(int Id, string Name, DateTime StartedAt, DateTime? EndedAt);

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
