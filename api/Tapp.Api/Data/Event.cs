using System.ComponentModel.DataAnnotations;

namespace Tapp.Api.Data;

public class Event
{
    public int Id { get; set; }

    [MaxLength(100)]
    public required string Name { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }
}

public static class EventQueries
{
    public static IQueryable<Event> Running(this IQueryable<Event> events) => events.Where(e => e.EndedAt == null);
}
