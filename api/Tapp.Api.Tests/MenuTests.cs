using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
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
            var stock = new StockItem { Name = "Cola", Unit = "blik", Quantity = 1 };
            db.StockItems.Add(stock);
            await db.SaveChangesAsync();
            var picture = new ProductPicture { ContentType = "image/png", Bytes = [1] };
            db.ProductPictures.Add(picture);
            await db.SaveChangesAsync();
            var beer = new Product { Name = "Hertog Jan", Category = "Bier", PriceCents = 300, Is18Plus = true, PictureId = picture.Id };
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
            new("Bier", [new(beer.Id, "Hertog Jan", "", 300, true, false, [], beer.PictureId)]),
            new("fris", [new(cola.Id, "Frisdrank", "Koud", 250, false, false, [new(group.Id, "Smaak",
                [new(group.Options[0].Id, "Cola", false), new(group.Options[1].Id, "Fanta", false)])], null)]),
        }, menu, strict: true);
        Assert.DoesNotContain("stockAmounts", await client.GetStringAsync("/api/menu"));
    }

    [Theory]
    [InlineData(2, 5, false)]
    [InlineData(1, 5, true)]
    [InlineData(5, 0, true)]
    public async Task Menu_marks_a_product_and_an_option_as_sold_out_when_one_portion_cannot_be_made(
        int first, int second, bool soldOut)
    {
        var product = await api.InDb(async db =>
        {
            var items = new[] { first, second }
                .Select(quantity => new StockItem { Name = "Item", Unit = "stuk", Quantity = quantity }).ToList();
            db.StockItems.AddRange(items);
            await db.SaveChangesAsync();
            List<StockAmount> Usage() =>
                [new() { StockItemId = items[0].Id, Amount = 2 }, new() { StockItemId = items[1].Id, Amount = 1 }];
            var product = new Product
            {
                Name = "Mix",
                Category = "Sold out",
                StockAmounts = Usage(),
                OptionGroups = [new OptionGroup
                {
                    Name = "Smaak",
                    Options = [new Option { Name = "Met", StockAmounts = Usage() }, new Option { Name = "Zonder" }],
                }],
            };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return product;
        });

        var menu = await (await api.LoginAsAdmin()).GetFromJsonAsync<List<MenuCategoryDto>>("/api/menu");

        var shown = menu!.SelectMany(c => c.Products).Single(p => p.Id == product.Id);
        Assert.Equal(soldOut, shown.IsSoldOut);
        Assert.Equal([soldOut, false], shown.OptionGroups[0].Options.Select(o => o.IsSoldOut));
        await api.InDb(db => db.Products.Where(p => p.Id == product.Id).ExecuteDeleteAsync());
    }

    [Fact]
    public async Task Menu_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/menu");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
