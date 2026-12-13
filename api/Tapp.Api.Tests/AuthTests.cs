using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Tests;

public class AuthTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<HttpResponseMessage> Login(HttpClient client, string username, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

    [Fact]
    public async Task Login_with_correct_password_returns_user_and_starts_session()
    {
        var client = api.CreateClient();

        var login = await Login(client, ApiFactory.AdminUsername, ApiFactory.AdminPassword);
        var me = await client.GetAsync("/api/auth/me");

        var expected = new MeResponse(ApiFactory.AdminUsername, Roles.Admin, true);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(expected, await login.Content.ReadFromJsonAsync<MeResponse>());
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal(expected, await me.Content.ReadFromJsonAsync<MeResponse>());
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_401()
    {
        var response = await Login(api.CreateClient(), ApiFactory.AdminUsername, "wrong-password");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_locks_account_after_five_failures()
    {
        using (var scope = api.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = new AppUser { UserName = "lockme" };
            await users.CreateAsync(user, "secret");
            await users.AddToRoleAsync(user, Roles.Guest);
        }
        var client = api.CreateClient();

        for (var i = 0; i < 4; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await Login(client, "lockme", "wrong")).StatusCode);
        }

        Assert.Equal(HttpStatusCode.Locked, (await Login(client, "lockme", "wrong")).StatusCode);
        Assert.Equal(HttpStatusCode.Locked, (await Login(client, "lockme", "secret")).StatusCode);
    }

    [Fact]
    public async Task Password_change_ends_existing_session()
    {
        using (var scope = api.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = new AppUser { UserName = "rotate-me" };
            await users.CreateAsync(user, "secret");
            await users.AddToRoleAsync(user, Roles.Guest);
        }
        var client = api.CreateClient();
        await Login(client, "rotate-me", "secret");

        using (var scope = api.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            await users.ChangePasswordAsync((await users.FindByNameAsync("rotate-me"))!, "secret", "secret2");
        }
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Me_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_ends_session()
    {
        var client = api.CreateClient();
        await Login(client, ApiFactory.AdminUsername, ApiFactory.AdminPassword);

        var logout = await client.PostAsync("/api/auth/logout", null);
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }
}
