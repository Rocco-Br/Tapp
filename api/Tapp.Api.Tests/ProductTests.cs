using System.Net;
using System.Net.Http.Json;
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
        Assert.Contains(new ProductDto(nachos.Id, "Nacho's", "", "Snacks", 600, false, true), products);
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
}
