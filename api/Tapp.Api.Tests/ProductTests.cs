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

        var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/products");

        var keys = products!.Select(p => (p.Category, p.Name)).ToList();
        Assert.Equal(keys.OrderBy(k => k.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(k => k.Name, StringComparer.OrdinalIgnoreCase), keys);
        Assert.Equivalent(new ProductDto(nachos.Id, "Nacho's", "", "Snacks", 600, false, true, []),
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
        bool is18Plus = false, bool isHidden = false, List<StockAmountDto>? stockAmounts = null) =>
        new(name, description, category, priceCents, is18Plus, isHidden, stockAmounts ?? []);

    [Fact]
    public async Task Create_trims_and_returns_the_product()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/products",
            Request(" Rum-cola ", " Mix ", 650, " Met ijs ", is18Plus: true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equivalent(new ProductDto(created!.Id, "Rum-cola", "Met ijs", "Mix", 650, true, false, []), created, strict: true);
        Assert.Contains(await client.GetFromJsonAsync<List<ProductDto>>("/api/products"), p => p.Id == created.Id);
    }

    [Theory]
    [InlineData(" ", "Fris", 250, "NameRequired")]
    [InlineData("Cola", "", 250, "CategoryRequired")]
    [InlineData("Cola", "Fris", -1, "PriceInvalid")]
    [InlineData("Cola", "Fris", 100_001, "PriceInvalid")]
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
        Assert.Equivalent(new ProductDto(product.Id, "Bier", "Van de tap", "Bier", 300, true, true, []),
            await response.Content.ReadFromJsonAsync<ProductDto>(), strict: true);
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
}
