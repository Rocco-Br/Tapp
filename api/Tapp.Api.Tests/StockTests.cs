using System.Net;
using System.Net.Http.Json;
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

        var items = await client.GetFromJsonAsync<List<StockItemDto>>("/api/stock");

        var names = items!.Select(i => i.Name).ToList();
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
        Assert.Contains(created, await client.GetFromJsonAsync<List<StockItemDto>>("/api/stock"));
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
        Assert.DoesNotContain(await client.GetFromJsonAsync<List<StockItemDto>>("/api/stock"), i => i.Id == item.Id);
    }
}
