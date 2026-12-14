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
}
