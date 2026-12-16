using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Events;

namespace Tapp.Api.Tests;

public class EventTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<Event> RunEvent(string name) => api.InDb(async db =>
    {
        await db.Events.Running().ExecuteUpdateAsync(s => s.SetProperty(e => e.EndedAt, DateTime.UtcNow));
        var running = new Event { Name = name, StartedAt = DateTime.UtcNow };
        db.Events.Add(running);
        await db.SaveChangesAsync();
        return running;
    });

    private Task StopAll() => api.InDb(db =>
        db.Events.Running().ExecuteUpdateAsync(s => s.SetProperty(e => e.EndedAt, DateTime.UtcNow)));

    [Fact]
    public async Task Current_returns_running_event_for_any_role()
    {
        var running = await RunEvent("Verjaardag Sanne");
        await api.CreateUser("event-guest", Roles.Guest);
        var client = await api.LoginAs("event-guest", "secret");

        var current = await client.GetFromJsonAsync<EventDto>("/api/events/current");

        Assert.Equal(running.Id, current!.Id);
        Assert.Equal("Verjaardag Sanne", current.Name);
        Assert.Null(current.EndedAt);
    }

    [Fact]
    public async Task Current_returns_204_without_running_event()
    {
        await StopAll();
        var client = await api.LoginAsAdmin();

        var response = await client.GetAsync("/api/events/current");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Current_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/events/current");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Stop_ends_the_running_event()
    {
        var running = await RunEvent("Housewarming");
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsync($"/api/events/{running.Id}/stop", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.GetAsync("/api/events/current")).StatusCode);
        Assert.NotNull(await api.InDb(db => db.Events.Where(e => e.Id == running.Id).Select(e => e.EndedAt).SingleAsync()));
    }

    [Fact]
    public async Task Stop_returns_409_when_already_stopped_and_404_when_missing()
    {
        var running = await RunEvent("Oud en nieuw");
        await StopAll();
        var client = await api.LoginAsAdmin();

        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsync($"/api/events/{running.Id}/stop", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PostAsync("/api/events/999999/stop", null)).StatusCode);
    }

    [Fact]
    public async Task Stop_is_forbidden_for_employees()
    {
        var running = await RunEvent("Kerstborrel");
        await api.CreateUser("event-employee", Roles.Employee);
        var client = await api.LoginAs("event-employee", "secret");

        var response = await client.PostAsync($"/api/events/{running.Id}/stop", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Database_allows_only_one_running_event()
    {
        await RunEvent("Eerste");

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => api.InDb(db =>
        {
            db.Events.Add(new Event { Name = "Tweede", StartedAt = DateTime.UtcNow });
            return db.SaveChangesAsync();
        }));

        Assert.Contains(AppDbContext.RunningEventIndex, error.InnerException!.Message);
    }
}
