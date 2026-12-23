using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Events;
using Tapp.Api.Orders;

namespace Tapp.Api.Tests;

public class OrderTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<Event> RunEvent() => api.InDb(async db =>
    {
        if (await db.Events.Running().SingleOrDefaultAsync() is { } running)
        {
            return running;
        }
        var started = new Event { Name = "Feest", StartedAt = DateTime.UtcNow };
        db.Events.Add(started);
        await db.SaveChangesAsync();
        return started;
    });

    private Task<StockItem> AddStock(int quantity) => api.InDb(async db =>
    {
        var item = new StockItem { Name = "Item", Unit = "stuk", Quantity = quantity };
        db.StockItems.Add(item);
        await db.SaveChangesAsync();
        return item;
    });

    private Task<Product> AddProduct(
        string name = "Cola", int priceCents = 250, bool is18Plus = false, bool isHidden = false,
        List<StockAmount>? stock = null, List<OptionGroup>? groups = null) => api.InDb(async db =>
    {
        var product = new Product
        {
            Name = name,
            Category = "Fris",
            PriceCents = priceCents,
            Is18Plus = is18Plus,
            IsHidden = isHidden,
            StockAmounts = stock ?? [],
            OptionGroups = groups ?? [],
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    });

    private async Task<HttpClient> Guest(bool is18Plus = false)
    {
        var username = $"guest-{Guid.NewGuid():N}"[..20];
        await api.CreateUser(username, Roles.Guest, is18Plus);
        return await api.LoginAs(username, "secret");
    }

    private static PlaceOrderRequest Request(params PlaceOrderLine[] lines) => new([.. lines]);

    private static async Task<PlacedOrderDto> Place(HttpClient client, params PlaceOrderLine[] lines)
    {
        var response = await client.PostAsJsonAsync("/api/orders", Request(lines));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PlacedOrderDto>())!;
    }

    private Task<int> EndEvent() =>
        api.InDb(db => db.Events.Running().ExecuteUpdateAsync(s => s.SetProperty(e => e.EndedAt, DateTime.UtcNow)));

    private static PlaceOrderLine Line(int productId, int quantity = 1, params int[] optionIds) =>
        new(productId, [.. optionIds], quantity);

    [Fact]
    public async Task Place_saves_the_order_with_snapshots_and_returns_id_and_total()
    {
        var running = await RunEvent();
        var fris = await AddProduct("Frisdrank", 250, groups:
        [
            new OptionGroup { Name = "Smaak", Options = [new Option { Name = "Cola" }, new Option { Name = "Fanta" }] },
            new OptionGroup { Name = "IJs", Options = [new Option { Name = "Met ijs" }, new Option { Name = "Zonder ijs" }] },
        ]);
        var spa = await AddProduct("Spa rood", 200);
        var client = await Guest();
        var smaak = fris.OptionGroups[0].Options;
        var ijs = fris.OptionGroups[1].Options;

        var response = await client.PostAsJsonAsync("/api/orders", Request(
            Line(fris.Id, 2, ijs[0].Id, smaak[1].Id), Line(spa.Id, 1)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var placed = await response.Content.ReadFromJsonAsync<PlacedOrderDto>();
        Assert.Equal(700, placed!.TotalCents);
        var order = await api.InDb(db => db.Orders.Include(o => o.Lines).Include(o => o.Guest)
            .SingleAsync(o => o.Id == placed.Id));
        Assert.Equal(running.Id, order.EventId);
        Assert.Equal(OrderStatus.New, order.Status);
        Assert.Equal(order.GuestId, order.PlacedById);
        Assert.StartsWith("guest-", order.Guest.UserName);
        Assert.Equal(DateTimeKind.Utc, order.CreatedAt.Kind);
        Assert.Equivalent(new[]
        {
            new { ProductId = fris.Id, ProductName = "Frisdrank", OptionsText = "Fanta, Met ijs", UnitPriceCents = 250, Quantity = 2 },
            new { ProductId = spa.Id, ProductName = "Spa rood", OptionsText = "", UnitPriceCents = 200, Quantity = 1 },
        }, order.Lines.OrderBy(l => l.Id));
    }

    [Fact]
    public async Task Place_deducts_product_and_option_stock_floored_at_zero_without_logging()
    {
        await RunEvent();
        var cola = await AddStock(10);
        var ice = await AddStock(4);
        var product = await AddProduct(stock: [new StockAmount { StockItemId = cola.Id, Amount = 1 }], groups:
        [
            new OptionGroup
            {
                Name = "IJs",
                Options =
                [
                    new Option { Name = "Met ijs", StockAmounts = [new StockAmount { StockItemId = ice.Id, Amount = 3 }] },
                    new Option { Name = "Zonder ijs" },
                ],
            },
        ]);
        var client = await Guest();

        var response = await client.PostAsJsonAsync("/api/orders",
            Request(Line(product.Id, 2, product.OptionGroups[0].Options[0].Id)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var quantities = await api.InDb(db => db.StockItems
            .Where(i => i.Id == cola.Id || i.Id == ice.Id).ToDictionaryAsync(i => i.Id, i => i.Quantity));
        Assert.Equal(8, quantities[cola.Id]);
        Assert.Equal(0, quantities[ice.Id]);
        Assert.False(await api.InDb(db => db.StockLogs.AnyAsync(e => e.StockItemId == cola.Id || e.StockItemId == ice.Id)));
    }

    [Fact]
    public async Task Place_without_running_event_returns_409()
    {
        var product = await AddProduct();
        var client = await Guest();
        await EndEvent();

        var response = await client.PostAsJsonAsync("/api/orders", Request(Line(product.Id)));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 11)]
    [InlineData(2, 6)]
    public async Task Place_with_wrong_item_count_returns_error_code(int lines, int quantity)
    {
        await RunEvent();
        var product = await AddProduct();
        var client = await Guest();

        var response = await client.PostAsJsonAsync("/api/orders",
            Request([.. Enumerable.Repeat(Line(product.Id, quantity), lines)]));

        Assert.Equal(["ItemCount"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Place_with_hidden_or_unknown_product_returns_error_code_and_saves_nothing()
    {
        await RunEvent();
        var stock = await AddStock(5);
        var visible = await AddProduct(stock: [new StockAmount { StockItemId = stock.Id, Amount = 1 }]);
        var hidden = await AddProduct("Nacho's", isHidden: true);
        var client = await Guest();

        foreach (var id in new[] { hidden.Id, 999_999 })
        {
            var response = await client.PostAsJsonAsync("/api/orders", Request(Line(visible.Id), Line(id)));
            Assert.Equal(["ProductUnavailable"], await ApiFactory.ErrorCodes(response));
        }
        Assert.Equal(5, await api.InDb(db => db.StockItems.Where(i => i.Id == stock.Id).Select(i => i.Quantity).SingleAsync()));
    }

    [Fact]
    public async Task Place_with_18_plus_product_is_forbidden_for_a_guest_under_18_and_saves_nothing()
    {
        await RunEvent();
        var stock = await AddStock(5);
        var beer = await AddProduct("Hertog Jan", is18Plus: true, stock: [new StockAmount { StockItemId = stock.Id, Amount = 1 }]);
        var before = await api.InDb(db => db.Orders.CountAsync());

        var minor = await (await Guest()).PostAsJsonAsync("/api/orders", Request(Line(beer.Id)));
        var adult = await (await Guest(is18Plus: true)).PostAsJsonAsync("/api/orders", Request(Line(beer.Id)));

        Assert.Equal(HttpStatusCode.Forbidden, minor.StatusCode);
        Assert.Equal(HttpStatusCode.Created, adult.StatusCode);
        Assert.Equal(before + 1, await api.InDb(db => db.Orders.CountAsync()));
        Assert.Equal(4, await api.InDb(db => db.StockItems.Where(i => i.Id == stock.Id).Select(i => i.Quantity).SingleAsync()));
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 0, 1 })]
    [InlineData(new[] { 0, 0 })]
    [InlineData(new[] { 0, -1 })]
    public async Task Place_without_exactly_one_option_per_group_returns_error_code(int[] picks)
    {
        await RunEvent();
        var other = await AddProduct("Ander", groups: [new OptionGroup { Name = "Maat", Options = [new Option { Name = "Groot" }] }]);
        var product = await AddProduct(groups:
            [new OptionGroup { Name = "Smaak", Options = [new Option { Name = "Cola" }, new Option { Name = "Fanta" }] }]);
        var options = product.OptionGroups[0].Options;
        var client = await Guest();

        var response = await client.PostAsJsonAsync("/api/orders", Request(Line(product.Id, 1,
            [.. picks.Select(i => i < 0 ? other.OptionGroups[0].Options[0].Id : options[i].Id)])));

        Assert.Equal(["OptionInvalid"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Place_with_an_option_for_a_product_without_groups_returns_error_code()
    {
        await RunEvent();
        var withOptions = await AddProduct(groups: [new OptionGroup { Name = "IJs", Options = [new Option { Name = "Met" }] }]);
        var plain = await AddProduct("Spa");
        var client = await Guest();

        var response = await client.PostAsJsonAsync("/api/orders",
            Request(Line(plain.Id, 1, withOptions.OptionGroups[0].Options[0].Id)));

        Assert.Equal(["OptionInvalid"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Place_more_than_5_times_in_10_seconds_returns_429_per_user()
    {
        await RunEvent();
        var product = await AddProduct();
        var client = await Guest();

        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.Created,
                (await client.PostAsJsonAsync("/api/orders", Request(Line(product.Id)))).StatusCode);
        }
        var limited = await client.PostAsJsonAsync("/api/orders", Request(Line(product.Id)));
        var other = await (await Guest()).PostAsJsonAsync("/api/orders", Request(Line(product.Id)));

        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
    }

    [Fact]
    public async Task Place_without_cookie_returns_401()
    {
        var response = await api.CreateClient().PostAsJsonAsync("/api/orders", Request(Line(1)));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<(string Id, HttpClient Client)> User(string role, bool is18Plus = false)
    {
        var username = $"{role}-{Guid.NewGuid():N}"[..20];
        var user = await api.CreateUser(username, role, is18Plus);
        return (user.Id, await api.LoginAs(username, "secret"));
    }

    private static Task<HttpResponseMessage> PlaceFor(HttpClient client, string? guestId, params PlaceOrderLine[] lines) =>
        client.PostAsJsonAsync("/api/orders", new { guestId, lines });

    [Theory]
    [InlineData(Roles.Employee)]
    [InlineData(Roles.Admin)]
    public async Task Place_by_staff_saves_the_order_for_the_guest_and_the_placer(string role)
    {
        await RunEvent();
        var product = await AddProduct();
        var guest = await User(Roles.Guest);
        var staff = await User(role);

        var response = await PlaceFor(staff.Client, guest.Id, Line(product.Id));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var placed = await response.Content.ReadFromJsonAsync<PlacedOrderDto>();
        var order = await api.InDb(db => db.Orders.SingleAsync(o => o.Id == placed!.Id));
        Assert.Equal(guest.Id, order.GuestId);
        Assert.Equal(staff.Id, order.PlacedById);
        Assert.Contains(placed!.Id, (await guest.Client.GetFromJsonAsync<List<OrderDto>>("/api/orders"))!.Select(o => o.Id));
    }

    [Fact]
    public async Task Place_by_staff_without_a_guest_or_for_a_non_guest_returns_error_code_and_saves_nothing()
    {
        await RunEvent();
        var product = await AddProduct();
        var employee = await User(Roles.Employee, is18Plus: true);
        var colleague = await User(Roles.Employee);
        var admin = await User(Roles.Admin);

        foreach (var guestId in new[] { null, "", "unknown", employee.Id, colleague.Id })
        {
            var response = await PlaceFor(employee.Client, guestId, Line(product.Id));
            Assert.Equal(["GuestId"], await ApiFactory.ErrorCodes(response));
        }
        Assert.Equal(["GuestId"], await ApiFactory.ErrorCodes(await PlaceFor(admin.Client, admin.Id, Line(product.Id))));
        Assert.False(await api.InDb(db => db.Orders.AnyAsync(o => o.PlacedById == employee.Id || o.PlacedById == admin.Id)));
    }

    [Fact]
    public async Task Place_by_a_guest_is_only_allowed_for_themselves()
    {
        await RunEvent();
        var product = await AddProduct();
        var guest = await User(Roles.Guest);
        var other = await User(Roles.Guest);

        foreach (var guestId in new[] { other.Id, "unknown", "" })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await PlaceFor(guest.Client, guestId, Line(product.Id))).StatusCode);
        }
        Assert.False(await api.InDb(db => db.Orders.AnyAsync(o => o.GuestId == other.Id || o.PlacedById == guest.Id)));
        Assert.Equal(HttpStatusCode.Created, (await PlaceFor(guest.Client, guest.Id, Line(product.Id))).StatusCode);
    }

    [Fact]
    public async Task Place_by_staff_checks_18_plus_on_the_guest()
    {
        await RunEvent();
        var stock = await AddStock(5);
        var beer = await AddProduct("Hertog Jan", is18Plus: true, stock: [new StockAmount { StockItemId = stock.Id, Amount = 1 }]);
        var minor = await User(Roles.Guest);
        var adult = await User(Roles.Guest, is18Plus: true);
        var adultEmployee = await User(Roles.Employee, is18Plus: true);
        var minorEmployee = await User(Roles.Employee);

        var refused = await PlaceFor(adultEmployee.Client, minor.Id, Line(beer.Id));
        var allowed = await PlaceFor(minorEmployee.Client, adult.Id, Line(beer.Id));

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
        Assert.False(await api.InDb(db => db.Orders.AnyAsync(o => o.GuestId == minor.Id)));
        Assert.Equal(4, await api.InDb(db => db.StockItems.Where(i => i.Id == stock.Id).Select(i => i.Quantity).SingleAsync()));
    }

    [Fact]
    public async Task Place_by_staff_counts_the_rate_limit_per_employee()
    {
        await RunEvent();
        var product = await AddProduct();
        var anna = await User(Roles.Guest);
        var bram = await User(Roles.Guest);
        var employee = await User(Roles.Employee);
        var colleague = await User(Roles.Employee);

        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.Created,
                (await PlaceFor(employee.Client, i % 2 == 0 ? anna.Id : bram.Id, Line(product.Id))).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, (await PlaceFor(employee.Client, bram.Id, Line(product.Id))).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await PlaceFor(colleague.Client, anna.Id, Line(product.Id))).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await PlaceFor(anna.Client, null, Line(product.Id))).StatusCode);
    }

    private static async Task<int> PlaceWithKey(HttpClient client, Guid? key, params PlaceOrderLine[] lines)
    {
        var response = await client.PostAsJsonAsync("/api/orders", new { key, lines });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PlacedOrderDto>())!.Id;
    }

    private Task<int> QuantityOf(StockItem item) =>
        api.InDb(db => db.StockItems.Where(i => i.Id == item.Id).Select(i => i.Quantity).SingleAsync());

    [Fact]
    public async Task Place_again_with_the_same_key_returns_the_first_order_and_deducts_stock_once()
    {
        await RunEvent();
        var stock = await AddStock(10);
        var product = await AddProduct(stock: [new StockAmount { StockItemId = stock.Id, Amount = 1 }]);
        var guest = await User(Roles.Guest);
        var key = Guid.NewGuid();

        var first = await guest.Client.PostAsJsonAsync("/api/orders", new { key, lines = new[] { Line(product.Id, 2) } });
        var again = await guest.Client.PostAsJsonAsync("/api/orders", new { key, lines = new[] { Line(product.Id, 2) } });

        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.Equal(await first.Content.ReadFromJsonAsync<PlacedOrderDto>(), await again.Content.ReadFromJsonAsync<PlacedOrderDto>());
        Assert.Equal(1, await api.InDb(db => db.Orders.CountAsync(o => o.PlacedById == guest.Id)));
        Assert.Equal(8, await QuantityOf(stock));
    }

    [Fact]
    public async Task Place_again_with_the_same_key_works_after_the_event_stopped_and_the_product_was_hidden()
    {
        await RunEvent();
        var product = await AddProduct();
        var client = await Guest();
        var key = Guid.NewGuid();
        var first = await PlaceWithKey(client, key, Line(product.Id));
        await api.InDb(db => db.Products.Where(p => p.Id == product.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsHidden, true)));
        await EndEvent();

        Assert.Equal(first, await PlaceWithKey(client, key, Line(product.Id)));
    }

    [Fact]
    public async Task Place_again_with_the_same_key_works_when_the_rate_limit_is_reached()
    {
        await RunEvent();
        var product = await AddProduct();
        var client = await Guest();
        var key = Guid.NewGuid();
        var first = await PlaceWithKey(client, key, Line(product.Id));
        for (var i = 0; i < 4; i++)
        {
            await PlaceWithKey(client, Guid.NewGuid(), Line(product.Id));
        }

        var limited = await client.PostAsJsonAsync("/api/orders", new { key = Guid.NewGuid(), lines = new[] { Line(product.Id) } });

        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.Equal(first, await PlaceWithKey(client, key, Line(product.Id)));
    }

    [Fact]
    public async Task Place_twice_at_the_same_time_with_the_same_key_saves_one_order()
    {
        await RunEvent();
        var stock = await AddStock(10);
        var product = await AddProduct(stock: [new StockAmount { StockItemId = stock.Id, Amount = 1 }]);
        var guest = await User(Roles.Guest);
        var key = Guid.NewGuid();

        var ids = await api.InDb(async db =>
        {
            // locking the stock row holds both requests past the check for an earlier order
            await using var transaction = await db.Database.BeginTransactionAsync();
            await db.StockItems.FromSql($"SELECT * FROM \"StockItems\" WHERE \"Id\" = {stock.Id} FOR UPDATE").SingleAsync();
            var requests = Enumerable.Range(0, 2).Select(_ => PlaceWithKey(guest.Client, key, Line(product.Id))).ToList();
            for (var i = 0; i < 100 && await db.Database
                .SqlQuery<int>($"SELECT count(*)::int AS \"Value\" FROM pg_stat_activity WHERE wait_event_type = 'Lock'")
                .SingleAsync() < 2; i++)
            {
                await Task.Delay(50);
            }
            await transaction.CommitAsync();
            return await Task.WhenAll(requests);
        });

        Assert.Equal(ids[0], ids[1]);
        Assert.Equal(1, await api.InDb(db => db.Orders.CountAsync(o => o.PlacedById == guest.Id)));
        Assert.Equal(9, await QuantityOf(stock));
    }

    [Fact]
    public async Task Place_with_the_same_key_by_different_users_saves_an_order_for_each()
    {
        await RunEvent();
        var product = await AddProduct();
        var key = Guid.NewGuid();

        var anna = await PlaceWithKey(await Guest(), key, Line(product.Id));
        var bram = await PlaceWithKey(await Guest(), key, Line(product.Id));

        Assert.NotEqual(anna, bram);
    }

    [Fact]
    public async Task Place_twice_without_a_key_saves_two_orders()
    {
        await RunEvent();
        var product = await AddProduct();
        var client = await Guest();

        Assert.NotEqual(await PlaceWithKey(client, null, Line(product.Id)), await PlaceWithKey(client, null, Line(product.Id)));
    }

    [Fact]
    public async Task Order_counts_return_all_and_open_orders_of_the_event()
    {
        await EndEvent();
        var running = await RunEvent();
        var product = await AddProduct();
        var client = await Guest();
        for (var i = 0; i < 4; i++)
        {
            await client.PostAsJsonAsync("/api/orders", Request(Line(product.Id)));
        }
        await api.InDb(async db =>
        {
            var orders = await db.Orders.Where(o => o.EventId == running.Id).OrderBy(o => o.Id).ToListAsync();
            orders[0].Status = OrderStatus.Served;
            orders[1].Status = OrderStatus.Cancelled;
            orders[2].Status = OrderStatus.Preparing;
            return await db.SaveChangesAsync();
        });
        var admin = await api.LoginAsAdmin();

        var counts = await admin.GetFromJsonAsync<OrderCountsDto>($"/api/events/{running.Id}/order-counts");

        Assert.Equal(new OrderCountsDto(4, 2), counts);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/events/{running.Id}/order-counts")).StatusCode);
    }

    [Fact]
    public async Task List_returns_only_own_orders_of_the_running_event_newest_first()
    {
        await EndEvent();
        await RunEvent();
        var cola = await AddProduct("Cola", 250);
        var fris = await AddProduct("Frisdrank", 300, groups: [new OptionGroup { Name = "Smaak", Options = [new Option { Name = "Fanta" }] }]);
        var client = await Guest();
        await Place(client, Line(cola.Id));
        await EndEvent();
        await RunEvent();
        var first = await Place(client, Line(cola.Id, 2));
        var second = await Place(client, Line(fris.Id, 1, fris.OptionGroups[0].Options[0].Id), Line(cola.Id));
        await Place(await Guest(), Line(cola.Id));
        await api.InDb(db => db.Orders.Where(o => o.Id == first.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, OrderStatus.Preparing)));

        var orders = (await client.GetFromJsonAsync<List<OrderDto>>("/api/orders"))!;

        Assert.Equal([second.Id, first.Id], orders.Select(o => o.Id));
        Assert.Equal([OrderStatus.New, OrderStatus.Preparing], orders.Select(o => o.Status));
        Assert.Equal([new OrderLineDto("Frisdrank", "Fanta", 1, 300, null, "Fris"), new OrderLineDto("Cola", "", 1, 250, null, "Fris")], orders[0].Lines);
        Assert.Equal([550, 500], orders.Select(o => o.TotalCents));
        Assert.All(orders, o => Assert.Equal(DateTimeKind.Utc, o.CreatedAt.Kind));
        Assert.All(orders, o => Assert.StartsWith("guest-", o.GuestName));
        Assert.All(orders, o => Assert.Equal(o.GuestName, o.PlacedByName));
    }

    [Fact]
    public async Task List_shows_the_current_picture_and_category_until_the_product_is_deleted()
    {
        await EndEvent();
        await RunEvent();
        var cola = await AddProduct("Cola", 250);
        var chips = await AddProduct("Chips", 150);
        var client = await Guest();
        await Place(client, Line(cola.Id), Line(chips.Id));
        var pictureId = await api.InDb(async db =>
        {
            var picture = new ProductPicture { ContentType = "image/png", Bytes = [1] };
            db.ProductPictures.Add(picture);
            await db.SaveChangesAsync();
            await db.Products.Where(p => p.Id == cola.Id).ExecuteUpdateAsync(s => s
                .SetProperty(p => p.PictureId, picture.Id)
                .SetProperty(p => p.Name, "Cola nieuw")
                .SetProperty(p => p.Category, "Dranken"));
            return picture.Id;
        });
        async Task<List<OrderLineDto>> Lines() =>
            Assert.Single((await client.GetFromJsonAsync<List<OrderDto>>("/api/orders"))!).Lines;

        var before = await Lines();
        await (await api.LoginAsAdmin()).DeleteAsync($"/api/products/{cola.Id}");
        var after = await Lines();

        Assert.Equal([new("Cola", "", 1, 250, pictureId, "Dranken"), new("Chips", "", 1, 150, null, "Fris")], before);
        Assert.Equal([new("Cola", "", 1, 250, null, null), new("Chips", "", 1, 150, null, "Fris")], after);
    }

    [Theory]
    [InlineData(Roles.Employee)]
    [InlineData(Roles.Admin)]
    public async Task List_returns_all_orders_of_the_running_event_with_names_for_staff(string role)
    {
        await EndEvent();
        await RunEvent();
        var product = await AddProduct();
        await Place(await Guest(), Line(product.Id));
        await EndEvent();
        await RunEvent();
        var anna = await Guest();
        var first = await Place(anna, Line(product.Id));
        var second = await Place(await Guest(), Line(product.Id));
        var username = $"staff-{Guid.NewGuid():N}"[..20];
        var placer = await api.CreateUser(username, role);
        await api.InDb(db => db.Orders.Where(o => o.Id == second.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.PlacedById, placer.Id)));
        var staff = await api.LoginAs(username, "secret");

        var orders = (await staff.GetFromJsonAsync<List<OrderDto>>("/api/orders"))!;
        var own = await anna.GetFromJsonAsync<List<OrderDto>>("/api/orders");

        Assert.Equal([second.Id, first.Id], orders.Select(o => o.Id));
        Assert.Equal(username, orders[0].PlacedByName);
        Assert.NotEqual(orders[0].GuestName, orders[0].PlacedByName);
        Assert.Equal(orders[1].GuestName, orders[1].PlacedByName);
        Assert.Equal([first.Id], own!.Select(o => o.Id));
    }

    [Fact]
    public async Task List_returns_204_without_running_event_and_401_without_cookie()
    {
        await RunEvent();
        await api.CreateUser("list-employee", Roles.Employee);
        var employee = await api.LoginAs("list-employee", "secret");
        var client = await Guest();

        var anonymous = await api.CreateClient().GetAsync("/api/orders");
        await EndEvent();
        var guest = await client.GetAsync("/api/orders");
        var staff = await employee.GetAsync("/api/orders");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, guest.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, staff.StatusCode);
    }

    private Task<int> PlaceWithStatus(OrderStatus status, int stockItemId = 0) => api.InDb(async db =>
    {
        var running = await RunEvent();
        var guest = await api.CreateUser($"guest-{Guid.NewGuid():N}"[..20], Roles.Guest);
        var product = await AddProduct(stock: stockItemId == 0 ? null : [new StockAmount { StockItemId = stockItemId, Amount = 1 }]);
        var order = new Order
        {
            EventId = running.Id,
            GuestId = guest.Id,
            PlacedById = guest.Id,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            Lines = [new OrderLine { ProductId = product.Id, ProductName = product.Name, UnitPriceCents = 250, Quantity = 1 }],
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order.Id;
    });

    private Task<OrderStatus> StatusOf(int id) =>
        api.InDb(db => db.Orders.Where(o => o.Id == id).Select(o => o.Status).SingleAsync());

    private static Task<HttpResponseMessage> ChangeStatus(HttpClient client, int id, object body) =>
        client.PatchAsJsonAsync($"/api/orders/{id}/status", body);

    public static TheoryData<OrderStatus, OrderStatus, bool> AllTransitions()
    {
        var allowed = new HashSet<(OrderStatus, OrderStatus)>
        {
            (OrderStatus.New, OrderStatus.Preparing),
            (OrderStatus.Preparing, OrderStatus.New),
            (OrderStatus.Preparing, OrderStatus.Served),
            (OrderStatus.Served, OrderStatus.Preparing),
            (OrderStatus.New, OrderStatus.Cancelled),
            (OrderStatus.Preparing, OrderStatus.Cancelled),
        };
        var data = new TheoryData<OrderStatus, OrderStatus, bool>();
        foreach (var from in Enum.GetValues<OrderStatus>())
        {
            foreach (var to in Enum.GetValues<OrderStatus>())
            {
                data.Add(from, to, allowed.Contains((from, to)));
            }
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(AllTransitions))]
    public async Task Change_status_allows_only_valid_transitions(OrderStatus from, OrderStatus to, bool allowed)
    {
        var id = await PlaceWithStatus(from);
        var admin = await api.LoginAsAdmin();

        var response = await ChangeStatus(admin, id, new { status = to.ToString() });

        Assert.Equal(allowed ? HttpStatusCode.NoContent : HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(allowed ? to : from, await StatusOf(id));
    }

    [Fact]
    public async Task Change_status_works_for_an_employee_and_is_forbidden_for_a_guest()
    {
        var id = await PlaceWithStatus(OrderStatus.New);
        await api.CreateUser("status-employee", Roles.Employee);
        var employee = await api.LoginAs("status-employee", "secret");

        var guest = await ChangeStatus(await Guest(), id, new { status = "Preparing" });
        var anonymous = await ChangeStatus(api.CreateClient(), id, new { status = "Preparing" });
        Assert.Equal(OrderStatus.New, await StatusOf(id));
        var staff = await ChangeStatus(employee, id, new { status = "Preparing" });

        Assert.Equal(HttpStatusCode.Forbidden, guest.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, staff.StatusCode);
        Assert.Equal(OrderStatus.Preparing, await StatusOf(id));
    }

    [Fact]
    public async Task Change_status_returns_404_for_an_unknown_order_or_one_of_an_ended_event()
    {
        var id = await PlaceWithStatus(OrderStatus.New);
        var admin = await api.LoginAsAdmin();
        await EndEvent();

        var ended = await ChangeStatus(admin, id, new { status = "Preparing" });
        var unknown = await ChangeStatus(admin, 999_999, new { status = "Preparing" });

        Assert.Equal(HttpStatusCode.NotFound, ended.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(OrderStatus.New, await StatusOf(id));
    }

    [Fact]
    public async Task Change_status_without_status_returns_error_code()
    {
        var id = await PlaceWithStatus(OrderStatus.New);
        var admin = await api.LoginAsAdmin();

        var response = await ChangeStatus(admin, id, new { });

        Assert.Equal(["Status"], await ApiFactory.ErrorCodes(response));
        Assert.Equal(OrderStatus.New, await StatusOf(id));
    }

    [Fact]
    public async Task Cancel_does_not_return_stock()
    {
        var stock = await AddStock(5);
        var id = await PlaceWithStatus(OrderStatus.Preparing, stock.Id);
        var admin = await api.LoginAsAdmin();

        var response = await ChangeStatus(admin, id, new { status = "Cancelled" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(5, await api.InDb(db => db.StockItems.Where(i => i.Id == stock.Id).Select(i => i.Quantity).SingleAsync()));
    }
}
