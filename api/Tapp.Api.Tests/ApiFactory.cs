using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Testcontainers.PostgreSql;

namespace Tapp.Api.Tests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminUsername = "admin";
    public const string AdminPassword = "secret";

    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:18-alpine").Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
        .UseSetting("ConnectionStrings:Default", _db.GetConnectionString())
        .UseSetting("Admin:Username", AdminUsername)
        .UseSetting("Admin:Password", AdminPassword);

    public Task InitializeAsync() => _db.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _db.DisposeAsync();
    }

    public async Task<HttpClient> LoginAs(string username, string password)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));
        response.EnsureSuccessStatusCode();
        return client;
    }

    public Task<HttpClient> LoginAsAdmin() => LoginAs(AdminUsername, AdminPassword);

    public async Task<AppUser> CreateUser(string username, string role, bool is18Plus = false)
    {
        using var scope = Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = new AppUser { UserName = username, Is18Plus = is18Plus };
        await users.CreateAsync(user, "secret");
        await users.AddToRoleAsync(user, role);
        return user;
    }

    public async Task<T> InDb<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public static async Task<string[]> ErrorCodes(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        return [.. problem!.Errors.Keys];
    }
}
