using System.Net;
using System.Net.Http.Json;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Menu;

namespace Tapp.Api.Tests;

public class MenuTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Menu_returns_visible_products_grouped_by_category_with_options_without_stock_usage()
    {
        var (beer, cola) = await api.InDb(async db =>
        {
            var stock = new StockItem { Name = "Cola", Unit = "blik" };
            db.StockItems.Add(stock);
            await db.SaveChangesAsync();
            var beer = new Product { Name = "Hertog Jan", Category = "Bier", PriceCents = 300, Is18Plus = true };
            var cola = new Product
            {
                Name = "Frisdrank",
                Description = "Koud",
                Category = "fris",
                PriceCents = 250,
                StockAmounts = [new StockAmount { StockItemId = stock.Id, Amount = 1 }],
                OptionGroups = [new OptionGroup
                {
                    Name = "Smaak",
                    Options = [new Option { Name = "Cola" }, new Option { Name = "Fanta" }],
                }],
            };
            db.Products.AddRange(
                cola, beer,
                new Product { Name = "Amstel", Category = "Bier", PriceCents = 250, IsHidden = true },
                new Product { Name = "Nacho's", Category = "Snacks", PriceCents = 600, IsHidden = true });
            await db.SaveChangesAsync();
            return (beer, cola);
        });
        await api.CreateUser("menu-guest", Roles.Guest);
        var client = await api.LoginAs("menu-guest", "secret");

        var menu = await client.GetFromJsonAsync<List<MenuCategoryDto>>("/api/menu");

        var group = cola.OptionGroups[0];
        Assert.Equivalent(new List<MenuCategoryDto>
        {
            new("Bier", [new(beer.Id, "Hertog Jan", "", 300, true, [])]),
            new("fris", [new(cola.Id, "Frisdrank", "Koud", 250, false, [new(group.Id, "Smaak",
                [new(group.Options[0].Id, "Cola"), new(group.Options[1].Id, "Fanta")])])]),
        }, menu, strict: true);
        Assert.DoesNotContain("stockAmounts", await client.GetStringAsync("/api/menu"));
    }

    [Fact]
    public async Task Menu_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/menu");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
