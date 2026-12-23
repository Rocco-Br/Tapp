using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Stock;

namespace Tapp.Api.Tests;

public class StockTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<StockItem> AddItem(string name, int quantity = 0) => api.InDb(async db =>
    {
        var item = new StockItem { Name = name, Unit = "fles", Quantity = quantity };
        db.StockItems.Add(item);
        await db.SaveChangesAsync();
        return item;
    });

    [Fact]
    public async Task List_returns_items_alphabetically_with_default_threshold_for_staff()
    {
        var tripel = await AddItem("Tripel", 4);
        var bier = await AddItem("bier", 24);
        await api.CreateUser("stock-employee", Roles.Employee);
        var client = await api.LoginAs("stock-employee", "secret");

        var items = (await client.GetFromJsonAsync<List<StockItemDto>>("/api/stock"))!;

        var names = items.Select(i => i.Name).ToList();
        Assert.Equal(names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase), names);
        Assert.Contains(new StockItemDto(tripel.Id, "Tripel", "fles", 4, 5), items);
        Assert.Contains(new StockItemDto(bier.Id, "bier", "fles", 24, 5), items);
    }

    [Fact]
    public async Task List_is_forbidden_for_guests()
    {
        await api.CreateUser("stock-guest", Roles.Guest);
        var client = await api.LoginAs("stock-guest", "secret");

        var response = await client.GetAsync("/api/stock");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/stock");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_starts_at_zero_and_trims()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/stock", new StockItemRequest(" Rum ", " fles ", 2));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<StockItemDto>();
        Assert.Equal(new StockItemDto(created!.Id, "Rum", "fles", 0, 2), created);
        Assert.Contains(created, (await client.GetFromJsonAsync<List<StockItemDto>>("/api/stock"))!);
    }

    [Theory]
    [InlineData(" ", "fles", 5, "NameRequired")]
    [InlineData("Cola", "", 5, "UnitRequired")]
    [InlineData("Cola", "blik", -1, "LowAtNegative")]
    public async Task Create_returns_error_code(string name, string unit, int lowAt, string code)
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/stock", new StockItemRequest(name, unit, lowAt));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Theory]
    [InlineData("Dubbel", "Dubbel")]
    [InlineData("Rosé", " ROSÉ ")]
    public async Task Create_refuses_a_name_that_exists(string existing, string name)
    {
        await AddItem(existing);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/stock", new StockItemRequest(name, "fles", 5));

        Assert.Equal(["NameTaken"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Update_refuses_the_name_of_another_item()
    {
        await AddItem("Gin");
        var item = await AddItem("Jenever");
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/stock/{item.Id}", new StockItemRequest(" gin", "fles", 5));

        Assert.Equal(["NameTaken"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Update_can_change_the_case_of_its_own_name()
    {
        var item = await AddItem("tonic");
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/stock/{item.Id}", new StockItemRequest("Tonic", "fles", 5));

        Assert.Equal("Tonic", (await response.Content.ReadFromJsonAsync<StockItemDto>())!.Name);
    }

    [Fact]
    public async Task Update_of_an_existing_duplicate_works_when_the_name_stays_the_same()
    {
        await AddItem("Limoen");
        var item = await AddItem("Limoen");
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/stock/{item.Id}", new StockItemRequest("Limoen", "stuk", 9));

        Assert.Equal(new StockItemDto(item.Id, "Limoen", "stuk", 0, 9), await response.Content.ReadFromJsonAsync<StockItemDto>());
    }

    [Fact]
    public async Task Create_is_forbidden_for_employees()
    {
        await api.CreateUser("stock-viewer", Roles.Employee);
        var client = await api.LoginAs("stock-viewer", "secret");

        var response = await client.PostAsJsonAsync("/api/stock", new StockItemRequest("Rum", "fles", 5));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_changes_name_unit_and_threshold_but_not_quantity()
    {
        var item = await AddItem("Wijn", 7);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/stock/{item.Id}", new StockItemRequest("Rode wijn", "ml", 500));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new StockItemDto(item.Id, "Rode wijn", "ml", 7, 500), await response.Content.ReadFromJsonAsync<StockItemDto>());
    }

    [Fact]
    public async Task Update_unknown_item_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync("/api/stock/999999", new StockItemRequest("Rum", "fles", 5));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_item()
    {
        var item = await AddItem("Weg ermee");
        var client = await api.LoginAsAdmin();

        var response = await client.DeleteAsync($"/api/stock/{item.Id}");
        var again = await client.DeleteAsync($"/api/stock/{item.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.DoesNotContain((await client.GetFromJsonAsync<List<StockItemDto>>("/api/stock"))!, i => i.Id == item.Id);
    }

    private Task<List<StockLogEntry>> LogOf(int itemId) =>
        api.InDb(db => db.StockLogs.Where(e => e.StockItemId == itemId).ToListAsync());

    [Fact]
    public async Task Correction_changes_quantity_and_logs_who_why_and_when()
    {
        var item = await AddItem("Pils", 4);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(24, " Aangevuld "));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(28, (await response.Content.ReadFromJsonAsync<StockItemDto>())!.Quantity);
        var entry = Assert.Single(await LogOf(item.Id));
        Assert.Equal((24, "Aangevuld", ApiFactory.AdminUsername), (entry.Delta, entry.Reason, entry.User));
        Assert.Equal(DateTimeKind.Utc, entry.At.Kind);
        Assert.InRange(entry.At, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow);
    }

    [Fact]
    public async Task Correction_below_zero_is_refused_and_changes_nothing()
    {
        var item = await AddItem("Bijna leeg", 3);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(-4, "Kapot"));

        Assert.Contains("BelowZero", await ApiFactory.ErrorCodes(response));
        Assert.Equal(3, (await api.InDb(db => db.StockItems.SingleAsync(i => i.Id == item.Id))).Quantity);
        Assert.Empty(await LogOf(item.Id));
    }

    [Theory]
    [InlineData(0, "Telling", "DeltaZero")]
    [InlineData(5, " ", "ReasonRequired")]
    [InlineData(int.MinValue, "Telling", "DeltaTooLarge")]
    public async Task Correction_returns_error_code(int delta, string reason, string code)
    {
        var item = await AddItem($"Fout {code}", 10);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(delta, reason));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Correction_of_unknown_item_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/stock/999999/corrections", new StockCorrectionRequest(1, "Telling"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Correction_is_forbidden_for_employees()
    {
        var item = await AddItem("Niet aankomen", 10);
        await api.CreateUser("stock-corrector", Roles.Employee);
        var client = await api.LoginAs("stock-corrector", "secret");

        var response = await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(1, "Telling"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_item_with_its_log()
    {
        var item = await AddItem("Met log", 1);
        var client = await api.LoginAsAdmin();
        await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(1, "Telling"));

        var response = await client.DeleteAsync($"/api/stock/{item.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await LogOf(item.Id));
    }

    [Fact]
    public async Task Log_lists_corrections_newest_first_with_username()
    {
        var item = await AddItem("Gelogd", 10);
        var client = await api.LoginAsAdmin();
        await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(12, "Startvoorraad"));
        await client.PostAsJsonAsync($"/api/stock/{item.Id}/corrections", new StockCorrectionRequest(-2, "Kapot"));

        var log = (await client.GetFromJsonAsync<List<StockLogEntryDto>>($"/api/stock/{item.Id}/log"))!;

        Assert.Equal(
            [(-2, "Kapot", ApiFactory.AdminUsername), (12, "Startvoorraad", ApiFactory.AdminUsername)],
            log.Select(e => (e.Delta, e.Reason, e.User)));
        Assert.True(log[0].At >= log[1].At);
    }

    [Fact]
    public async Task Log_of_unknown_item_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.GetAsync("/api/stock/999999/log");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Log_is_forbidden_for_employees()
    {
        var item = await AddItem("Geheim", 1);
        await api.CreateUser("log-reader", Roles.Employee);
        var client = await api.LoginAs("log-reader", "secret");

        var response = await client.GetAsync($"/api/stock/{item.Id}/log");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
