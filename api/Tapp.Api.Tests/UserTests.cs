using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Users;

namespace Tapp.Api.Tests;

public class UserTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private async Task<HttpClient> LoginAs(string username, string password)
    {
        var client = api.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));
        response.EnsureSuccessStatusCode();
        return client;
    }

    private Task<HttpClient> LoginAsAdmin() => LoginAs(ApiFactory.AdminUsername, ApiFactory.AdminPassword);

    private async Task<AppUser> CreateUser(string username, string role, bool is18Plus = false)
    {
        using var scope = api.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = new AppUser { UserName = username, Is18Plus = is18Plus };
        await users.CreateAsync(user, "secret");
        await users.AddToRoleAsync(user, role);
        return user;
    }

    [Fact]
    public async Task List_returns_users_alphabetically_with_role_and_18plus()
    {
        var zoe = await CreateUser("Zoe", Roles.Employee, is18Plus: true);
        var bram = await CreateUser("bram", Roles.Guest);
        var client = await LoginAsAdmin();

        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");

        var names = users!.Select(u => u.Username).ToList();
        Assert.Equal(names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase), names);
        Assert.Contains(new UserDto(zoe.Id, "Zoe", Roles.Employee, true), users);
        Assert.Contains(new UserDto(bram.Id, "bram", Roles.Guest, false), users);
    }

    [Fact]
    public async Task List_is_forbidden_for_staff()
    {
        await CreateUser("listing-employee", Roles.Employee);
        var client = await LoginAs("listing-employee", "secret");

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
