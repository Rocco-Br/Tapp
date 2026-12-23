using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Events;
using Tapp.Api.Stock;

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

    private Task<StockItem> AddItem(string name, int quantity) => api.InDb(async db =>
    {
        var item = new StockItem { Name = name, Unit = "fles", Quantity = quantity };
        db.StockItems.Add(item);
        await db.SaveChangesAsync();
        return item;
    });

    [Fact]
    public async Task Start_carries_stock_over_by_default()
    {
        await StopAll();
        var item = await AddItem("Cola", 12);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/events", new StartEventRequest(" BBQ buren "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var started = await response.Content.ReadFromJsonAsync<EventDto>();
        Assert.Equal("BBQ buren", started!.Name);
        Assert.Equal(started.Id, (await client.GetFromJsonAsync<EventDto>("/api/events/current"))!.Id);
        Assert.Equal(12, await api.InDb(db => db.StockItems.Where(i => i.Id == item.Id).Select(i => i.Quantity).SingleAsync()));
        Assert.False(await api.InDb(db => db.StockLogs.AnyAsync(e => e.StockItemId == item.Id)));
    }

    [Fact]
    public async Task Start_with_reset_zeroes_stock_and_logs_each_changed_item()
    {
        await StopAll();
        var full = await AddItem("Bier", 24);
        var empty = await AddItem("Wijn", 0);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/events", new StartEventRequest("Housewarming", ResetStock: true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(0, await api.InDb(db => db.StockItems.CountAsync(i => i.Quantity != 0)));
        var log = await client.GetFromJsonAsync<List<StockLogEntryDto>>($"/api/stock/{full.Id}/log");
        var entry = Assert.Single(log!);
        Assert.Equal((-24, ApiFactory.AdminUsername), (entry.Delta, entry.User));
        Assert.Contains("Housewarming", entry.Reason);
        Assert.Empty((await client.GetFromJsonAsync<List<StockLogEntryDto>>($"/api/stock/{empty.Id}/log"))!);
    }

    [Theory]
    [InlineData(" ", "NameRequired")]
    [InlineData("", "NameRequired")]
    public async Task Start_returns_error_code(string name, string code)
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/events", new StartEventRequest(name));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Start_returns_409_while_an_event_runs_and_leaves_stock_alone()
    {
        var running = await RunEvent("Kerstborrel");
        var item = await AddItem("Tonic", 6);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/events", new StartEventRequest("Tweede", ResetStock: true));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(running.Id, (await client.GetFromJsonAsync<EventDto>("/api/events/current"))!.Id);
        Assert.Equal(6, await api.InDb(db => db.StockItems.Where(i => i.Id == item.Id).Select(i => i.Quantity).SingleAsync()));
    }

    [Fact]
    public async Task Concurrent_starts_let_exactly_one_win()
    {
        await StopAll();
        var client = await api.LoginAsAdmin();

        var responses = await Task.WhenAll(Enumerable.Range(1, 5).Select(i =>
            client.PostAsJsonAsync("/api/events", new StartEventRequest($"Race {i}"))));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.Created),
            r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
        Assert.Equal(1, await api.InDb(db => db.Events.Running().CountAsync()));
    }

    [Fact]
    public async Task Start_is_forbidden_for_employees()
    {
        await api.CreateUser("event-starter", Roles.Employee);
        var client = await api.LoginAs("event-starter", "secret");

        var response = await client.PostAsJsonAsync("/api/events", new StartEventRequest("Nope"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_returns_stopped_events_newest_first()
    {
        var older = await RunEvent("Oud en nieuw");
        var newer = await RunEvent("BBQ buren");
        var running = await RunEvent("Nu bezig");
        var client = await api.LoginAsAdmin();

        var events = (await client.GetFromJsonAsync<List<EventDto>>("/api/events"))!;

        Assert.All(events, e => Assert.NotNull(e.EndedAt));
        Assert.Equal(events.OrderByDescending(e => e.StartedAt), events);
        Assert.DoesNotContain(events, e => e.Id == running.Id);
        Assert.True(events.FindIndex(e => e.Id == newer.Id) < events.FindIndex(e => e.Id == older.Id));
    }

    [Fact]
    public async Task List_is_forbidden_for_employees()
    {
        await api.CreateUser("event-lister", Roles.Employee);
        var client = await api.LoginAs("event-lister", "secret");

        var response = await client.GetAsync("/api/events");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
