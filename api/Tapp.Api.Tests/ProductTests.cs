using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Products;

namespace Tapp.Api.Tests;

public class ProductTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<Product> AddProduct(string name, string category, int priceCents = 250, bool isHidden = false) =>
        api.InDb(async db =>
        {
            var product = new Product { Name = name, Category = category, PriceCents = priceCents, IsHidden = isHidden };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return product;
        });

    [Fact]
    public async Task List_returns_all_products_including_hidden_by_category_then_name()
    {
        var nachos = await AddProduct("Nacho's", "Snacks", 600, isHidden: true);
        await AddProduct("bitterballen", "Snacks");
        await AddProduct("Spa rood", "fris");
        var client = await api.LoginAsAdmin();

        var products = (await client.GetFromJsonAsync<List<ProductDto>>("/api/products"))!;

        var seeded = new[] { "Nacho's", "bitterballen", "Spa rood" };
        Assert.Equal(["Spa rood", "bitterballen", "Nacho's"], products.Select(p => p.Name).Where(seeded.Contains));
        Assert.Equivalent(new ProductDto(nachos.Id, "Nacho's", "", "Snacks", 600, false, true, [], [], null),
            products.Single(p => p.Id == nachos.Id), strict: true);
    }

    [Fact]
    public async Task List_is_forbidden_for_employees()
    {
        await api.CreateUser("product-employee", Roles.Employee);
        var client = await api.LoginAs("product-employee", "secret");

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static ProductRequest Request(
        string name = "Cola", string category = "Fris", int priceCents = 250, string description = "",
        bool is18Plus = false, bool isHidden = false, List<StockAmountDto>? stockAmounts = null,
        List<OptionGroupRequest>? optionGroups = null) =>
        new(name, description, category, priceCents, is18Plus, isHidden, stockAmounts ?? [], optionGroups ?? []);

    [Fact]
    public async Task Create_trims_and_returns_the_product()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products",
            Request(" Rum-cola ", " Mix ", 650, " Met ijs ", is18Plus: true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equivalent(new ProductDto(created!.Id, "Rum-cola", "Met ijs", "Mix", 650, true, false, [], [], null), created, strict: true);
        Assert.Contains((await client.GetFromJsonAsync<List<ProductDto>>("/api/products"))!, p => p.Id == created.Id);
    }

    [Theory]
    [InlineData(" ", "Fris", 250, "NameRequired")]
    [InlineData("Cola", "", 250, "CategoryRequired")]
    [InlineData("Cola", "Fris", -1, "PriceInvalid")]
    [InlineData("Cola", "Fris", 100_001, "PriceTooHigh")]
    public async Task Create_returns_error_code(string name, string category, int priceCents, string code)
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products", Request(name, category, priceCents));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Create_accepts_a_free_product()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products", Request("Water", priceCents: 0));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_is_forbidden_for_employees()
    {
        await api.CreateUser("product-create-employee", Roles.Employee);
        var client = await api.LoginAs("product-create-employee", "secret");

        var response = await client.PostAsJsonAsync("/api/products", Request());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_changes_all_fields()
    {
        var product = await AddProduct("Cola", "Fris");
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/products/{product.Id}",
            Request("Bier", "Bier", 300, "Van de tap", is18Plus: true, isHidden: true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equivalent(new ProductDto(product.Id, "Bier", "Van de tap", "Bier", 300, true, true, [], [], null),
            await response.Content.ReadFromJsonAsync<ProductDto>(), strict: true);
    }

    private static async Task<string> CategoryOf(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ProductDto>())!.Category;

    [Fact]
    public async Task Save_reuses_the_spelling_of_an_existing_category()
    {
        await AddProduct("Merlot", "Wijnen");
        var client = await api.LoginAsAdmin();

        var created = await client.PostAsJsonAsync("/api/products", Request("Rosé", " wijnen "));
        var product = await AddProduct("Malbec", "Rood");
        var updated = await client.PutAsJsonAsync($"/api/products/{product.Id}", Request("Malbec", "WIJNEN"));

        Assert.Equal("Wijnen", await CategoryOf(created));
        Assert.Equal("Wijnen", await CategoryOf(updated));
    }

    [Fact]
    public async Task Update_can_change_the_case_of_a_category_only_this_product_uses()
    {
        var product = await AddProduct("Tosti", "tosti's");
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/products/{product.Id}", Request("Tosti", "Tosti's"));

        Assert.Equal("Tosti's", await CategoryOf(response));
    }

    [Fact]
    public async Task Save_keeps_the_chosen_spelling_when_a_category_already_exists_in_two_spellings()
    {
        await AddProduct("Espresso", "Koffie");
        await AddProduct("Latte", "koffie");
        var client = await api.LoginAsAdmin();

        var upper = await client.PostAsJsonAsync("/api/products", Request("Mokka", "Koffie"));
        var lower = await client.PostAsJsonAsync("/api/products", Request("Lungo", "koffie"));

        Assert.Equal("Koffie", await CategoryOf(upper));
        Assert.Equal("koffie", await CategoryOf(lower));
    }

    [Fact]
    public async Task Update_unknown_product_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync("/api/products/999999", Request());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_product()
    {
        var product = await AddProduct("Weg ermee", "Fris");
        var client = await api.LoginAsAdmin();

        var response = await client.DeleteAsync($"/api/products/{product.Id}");
        var again = await client.DeleteAsync($"/api/products/{product.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    private Task<StockItem> AddStockItem(string name) => api.InDb(async db =>
    {
        var item = new StockItem { Name = name, Unit = "ml" };
        db.StockItems.Add(item);
        await db.SaveChangesAsync();
        return item;
    });

    [Fact]
    public async Task Stock_usage_is_saved_and_replaced_on_update()
    {
        var rum = await AddStockItem("Rum");
        var cola = await AddStockItem("Cola");
        var client = await api.LoginAsAdmin();

        var created = await (await client.PostAsJsonAsync("/api/products",
                Request("Rum-cola", stockAmounts: [new(rum.Id, 40), new(cola.Id, 200)])))
            .Content.ReadFromJsonAsync<ProductDto>();
        var updated = await (await client.PutAsJsonAsync($"/api/products/{created!.Id}",
                Request("Rum-cola", stockAmounts: [new(cola.Id, 250)])))
            .Content.ReadFromJsonAsync<ProductDto>();

        Assert.Equivalent(new List<StockAmountDto> { new(rum.Id, 40), new(cola.Id, 200) }, created.StockAmounts, strict: true);
        Assert.Equal([new StockAmountDto(cola.Id, 250)], updated!.StockAmounts);
        Assert.Equal([new StockAmountDto(cola.Id, 250)],
            (await client.GetFromJsonAsync<List<ProductDto>>("/api/products"))!.Single(p => p.Id == created.Id).StockAmounts);
    }

    [Theory]
    [InlineData(0, false, "StockAmountInvalid")]
    [InlineData(1, true, "StockItemDuplicate")]
    public async Task Stock_usage_returns_error_code(int amount, bool twice, string code)
    {
        var item = await AddStockItem($"Item {code}");
        var client = await api.LoginAsAdmin();
        List<StockAmountDto> amounts = twice ? [new(item.Id, amount), new(item.Id, amount)] : [new(item.Id, amount)];

        var response = await client.PostAsJsonAsync("/api/products", Request(stockAmounts: amounts));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Stock_usage_of_unknown_item_returns_error_code()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products", Request(stockAmounts: [new(999999, 1)]));

        Assert.Contains("StockItemUnknown", await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Stock_item_used_by_a_product_cannot_be_deleted_until_the_product_is_gone()
    {
        var item = await AddStockItem("In gebruik");
        var client = await api.LoginAsAdmin();
        var product = await (await client.PostAsJsonAsync("/api/products", Request(stockAmounts: [new(item.Id, 1)])))
            .Content.ReadFromJsonAsync<ProductDto>();

        var refused = await client.DeleteAsync($"/api/stock/{item.Id}");
        await client.DeleteAsync($"/api/products/{product!.Id}");
        var allowed = await client.DeleteAsync($"/api/stock/{item.Id}");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, allowed.StatusCode);
    }

    private Task<HttpResponseMessage> SendDuring(Func<AppDbContext, Task> change, Func<Task<HttpResponseMessage>> send) =>
        api.InDb(async db =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync();
            await change(db);
            var response = send();
            while (!response.IsCompleted && !await db.Database
                .SqlQuery<bool>($"SELECT EXISTS (SELECT 1 FROM pg_locks WHERE NOT granted) AS \"Value\"").SingleAsync())
            {
                await Task.Delay(20);
            }
            await transaction.CommitAsync();
            return await response;
        });

    [Fact]
    public async Task Stock_item_cannot_be_deleted_while_a_product_that_uses_it_is_being_saved()
    {
        var item = await AddStockItem("Net gekozen");
        var client = await api.LoginAsAdmin();

        var response = await SendDuring(db =>
        {
            db.Products.Add(new Product { Name = "P", Category = "C", StockAmounts = [new() { StockItemId = item.Id, Amount = 1 }] });
            return db.SaveChangesAsync();
        }, () => client.DeleteAsync($"/api/stock/{item.Id}"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_while_its_stock_item_is_being_deleted_returns_error_code()
    {
        var item = await AddStockItem("Net weg");
        var client = await api.LoginAsAdmin();

        var response = await SendDuring(
            db => db.StockItems.Where(i => i.Id == item.Id).ExecuteDeleteAsync(),
            () => client.PostAsJsonAsync("/api/products", Request(stockAmounts: [new(item.Id, 1)])));

        Assert.Equal(["StockItemUnknown"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Update_while_the_stock_item_of_an_option_is_being_deleted_returns_its_own_error_code()
    {
        var item = await AddStockItem("Net weg bij optie");
        var product = await AddProduct("Met optie", "Fris");
        var client = await api.LoginAsAdmin();

        var response = await SendDuring(
            db => db.StockItems.Where(i => i.Id == item.Id).ExecuteDeleteAsync(),
            () => client.PutAsJsonAsync($"/api/products/{product.Id}",
                Request(optionGroups: [new(null, "Smaak", [new(null, "Zero", [new(item.Id, 1)])])])));

        Assert.Equal(["OptionStockItemUnknown"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Database_restricts_deleting_a_used_stock_item()
    {
        var item = await AddStockItem("Beschermd");
        await api.InDb(async db =>
        {
            db.Products.Add(new Product { Name = "P", Category = "C", StockAmounts = [new() { StockItemId = item.Id, Amount = 1 }] });
            return await db.SaveChangesAsync();
        });

        await Assert.ThrowsAnyAsync<Exception>(() =>
            api.InDb(db => db.StockItems.Where(i => i.Id == item.Id).ExecuteDeleteAsync()));
    }

    [Fact]
    public async Task Option_groups_are_saved_with_their_options_and_stock_usage()
    {
        var cola = await AddStockItem("Cola groep");
        var zero = await AddStockItem("Cola Zero groep");
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products", Request("Frisdrank", optionGroups:
        [
            new(null, " Smaak ", [new(null, " Normaal ", [new(cola.Id, 1)]), new(null, "Zero", [new(zero.Id, 1)])]),
            new(null, "IJs", [new(null, "Met ijs", []), new(null, "Zonder ijs", [])]),
        ]));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equal(["Smaak", "IJs"], created!.OptionGroups.Select(g => g.Name));
        var taste = created.OptionGroups[0];
        Assert.Equal(["Normaal", "Zero"], taste.Options.Select(o => o.Name));
        Assert.Equal([new StockAmountDto(zero.Id, 1)], taste.Options[1].StockAmounts);
        var listed = (await client.GetFromJsonAsync<List<ProductDto>>("/api/products"))!.Single(p => p.Id == created.Id);
        Assert.Equivalent(created, listed, strict: true);
    }

    [Fact]
    public async Task Update_keeps_ids_of_sent_groups_and_options_adds_new_and_removes_missing()
    {
        var client = await api.LoginAsAdmin();
        var created = await (await client.PostAsJsonAsync("/api/products", Request("Cocktail", optionGroups:
        [
            new(null, "Smaak", [new(null, "Aardbei", []), new(null, "Mango", [])]),
            new(null, "Glas", [new(null, "Groot", [])]),
        ]))).Content.ReadFromJsonAsync<ProductDto>();
        var taste = created!.OptionGroups[0];

        var response = await client.PutAsJsonAsync($"/api/products/{created.Id}", Request("Cocktail", optionGroups:
        [
            new(taste.Id, "Fruit", [new(taste.Options[1].Id, "Mango", []), new(null, "Kiwi", [])]),
        ]));

        var updated = await response.Content.ReadFromJsonAsync<ProductDto>();
        var fruit = Assert.Single(updated!.OptionGroups);
        Assert.Equal((taste.Id, "Fruit"), (fruit.Id, fruit.Name));
        Assert.Equal(taste.Options[1].Id, fruit.Options[0].Id);
        Assert.Equal(["Mango", "Kiwi"], fruit.Options.Select(o => o.Name));
        Assert.Equal(1, await api.InDb(db => db.OptionGroups.CountAsync(g => g.ProductId == created.Id)));
    }

    [Fact]
    public async Task Update_with_an_option_of_another_product_returns_error_code()
    {
        var client = await api.LoginAsAdmin();
        var other = await (await client.PostAsJsonAsync("/api/products", Request("Ander",
            optionGroups: [new(null, "Maat", [new(null, "Klein", [])])]))).Content.ReadFromJsonAsync<ProductDto>();
        var product = await AddProduct("Eigen", "Fris");
        var otherGroup = other!.OptionGroups[0];

        var response = await client.PutAsJsonAsync($"/api/products/{product.Id}", Request("Eigen",
            optionGroups: [new(otherGroup.Id, "Maat", [new(otherGroup.Options[0].Id, "Klein", [])])]));

        Assert.Contains("OptionUnknown", await ApiFactory.ErrorCodes(response));
    }

    [Theory]
    [InlineData(" ", "Cola", true, "OptionGroupNameInvalid")]
    [InlineData("Smaak", " ", true, "OptionNameInvalid")]
    [InlineData("Smaak", "Cola", false, "OptionGroupEmpty")]
    public async Task Option_groups_return_error_code(string group, string option, bool withOption, string code)
    {
        var client = await api.LoginAsAdmin();
        List<OptionRequest> options = withOption ? [new(null, option, [])] : [];

        var response = await client.PostAsJsonAsync("/api/products",
            Request(optionGroups: [new(null, group, options)]));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Option_stock_usage_returns_its_own_error_code()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products",
            Request(optionGroups: [new(null, "Smaak", [new(null, "Cola", [new(999999, 1)])])]));

        Assert.Equal(["OptionStockItemUnknown"], await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Stock_item_used_by_an_option_cannot_be_deleted()
    {
        var item = await AddStockItem("Optie-item");
        var client = await api.LoginAsAdmin();
        await client.PostAsJsonAsync("/api/products",
            Request(optionGroups: [new(null, "Smaak", [new(null, "Zero", [new(item.Id, 1)])])]));

        var response = await client.DeleteAsync($"/api/stock/{item.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_product_with_its_option_groups()
    {
        var client = await api.LoginAsAdmin();
        var created = await (await client.PostAsJsonAsync("/api/products",
            Request("Met opties", optionGroups: [new(null, "Maat", [new(null, "Groot", [])])])))
            .Content.ReadFromJsonAsync<ProductDto>();

        var response = await client.DeleteAsync($"/api/products/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(0, await api.InDb(db => db.OptionGroups.CountAsync(g => g.ProductId == created.Id)));
    }

    [Fact]
    public async Task Kept_option_gets_new_stock_usage_and_removed_rows_are_deleted()
    {
        var a = await AddStockItem("Behouden A");
        var b = await AddStockItem("Behouden B");
        var client = await api.LoginAsAdmin();
        var created = await (await client.PostAsJsonAsync("/api/products", Request("Behouden", optionGroups:
        [
            new(null, "G", [new(null, "O1", [new(a.Id, 1)]), new(null, "O2", [new(b.Id, 2)])]),
            new(null, "H", [new(null, "P", [new(a.Id, 3)])]),
        ]))).Content.ReadFromJsonAsync<ProductDto>();
        var group = created!.OptionGroups[0];

        var response = await client.PutAsJsonAsync($"/api/products/{created.Id}", Request("Behouden",
            optionGroups: [new(group.Id, "G", [new(group.Options[0].Id, "O1", [new(b.Id, 7)])])]));

        var option = Assert.Single(Assert.Single((await response.Content.ReadFromJsonAsync<ProductDto>())!.OptionGroups).Options);
        Assert.Equal(group.Options[0].Id, option.Id);
        Assert.Equal([new StockAmountDto(b.Id, 7)], option.StockAmounts);
        Assert.Equal(1, await api.InDb(db => db.OptionGroups.Where(g => g.ProductId == created.Id).SelectMany(g => g.Options).CountAsync()));
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/stock/{a.Id}")).StatusCode);
    }

    [Fact]
    public async Task Null_entries_in_lists_return_400()
    {
        var client = await api.LoginAsAdmin();
        var body = new StringContent(
            """{"name":"X","description":"","category":"C","priceCents":1,"is18Plus":false,"isHidden":false,"stockAmounts":[null],"optionGroups":[null]}""",
            System.Text.Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/products", body);

        Assert.Contains("NullEntry", await ApiFactory.ErrorCodes(response));
    }
}
