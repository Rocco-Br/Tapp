using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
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

    private static async Task<string[]> ErrorCodes(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        return [.. problem!.Errors.Keys];
    }

    [Fact]
    public async Task Create_adds_user_who_can_log_in()
    {
        var client = await LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest("new-guest", "secret", Roles.Guest, true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal(new UserDto(created!.Id, "new-guest", Roles.Guest, true), created);
        var guest = await LoginAs("new-guest", "secret");
        Assert.Equal(new MeResponse("new-guest", Roles.Guest, true), await guest.GetFromJsonAsync<MeResponse>("/api/auth/me"));
    }

    [Theory]
    [InlineData("taken", "secret", "Guest", "DuplicateUserName")]
    [InlineData("short-password", "12345", "Guest", "PasswordTooShort")]
    [InlineData("bad-role", "secret", "Owner", "InvalidRole")]
    public async Task Create_returns_identity_error_code(string username, string password, string role, string code)
    {
        await CreateUser("taken", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest(username, password, role, false));

        Assert.Contains(code, await ErrorCodes(response));
    }

    [Fact]
    public async Task Update_changes_role_and_18plus()
    {
        var user = await CreateUser("promote-me", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("promote-me", Roles.Employee, true));
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(new UserDto(user.Id, "promote-me", Roles.Employee, true), users!);
    }

    [Fact]
    public async Task Update_renames_user_who_can_log_in_with_new_name()
    {
        var user = await CreateUser("old-name", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("new-name", Roles.Guest, false));

        Assert.Equal(new UserDto(user.Id, "new-name", Roles.Guest, false), await response.Content.ReadFromJsonAsync<UserDto>());
        var guest = await LoginAs("new-name", "secret");
        Assert.Equal(new MeResponse("new-name", Roles.Guest, false), await guest.GetFromJsonAsync<MeResponse>("/api/auth/me"));
    }

    [Theory]
    [InlineData("taken-name", "DuplicateUserName")]
    [InlineData("no spaces", "InvalidUserName")]
    public async Task Update_rename_returns_identity_error_code(string username, string code)
    {
        await CreateUser("taken-name", Roles.Guest);
        var user = await CreateUser($"rename-{code}", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest(username, Roles.Guest, false));

        Assert.Contains(code, await ErrorCodes(response));
    }

    [Fact]
    public async Task Update_own_account_is_forbidden()
    {
        var client = await LoginAsAdmin();
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        var me = users!.Single(u => u.Username == ApiFactory.AdminUsername);

        var response = await client.PutAsJsonAsync($"/api/users/{me.Id}", new UpdateUserRequest(me.Username, Roles.Guest, false));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_unknown_user_returns_404()
    {
        var client = await LoginAsAdmin();

        var response = await client.PutAsJsonAsync("/api/users/unknown", new UpdateUserRequest("unknown", Roles.Guest, false));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_with_unknown_role_returns_error_code()
    {
        var user = await CreateUser("keep-role", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("keep-role", "Owner", false));

        Assert.Contains("InvalidRole", await ErrorCodes(response));
    }

    [Fact]
    public async Task Delete_removes_user()
    {
        var user = await CreateUser("delete-me", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.DeleteAsync($"/api/users/{user.Id}");
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.DoesNotContain(users!, u => u.Id == user.Id);
    }

    [Fact]
    public async Task Delete_own_account_is_forbidden()
    {
        var client = await LoginAsAdmin();
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        var me = users!.Single(u => u.Username == ApiFactory.AdminUsername);

        var response = await client.DeleteAsync($"/api/users/{me.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_unknown_user_returns_404()
    {
        var client = await LoginAsAdmin();

        var response = await client.DeleteAsync("/api/users/unknown");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Set_password_lets_user_log_in_with_new_password()
    {
        var user = await CreateUser("forgot-password", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/users/{user.Id}/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await LoginAs("forgot-password", "new-secret");
    }

    [Fact]
    public async Task Set_password_shorter_than_6_returns_error_code()
    {
        var user = await CreateUser("short-reset", Roles.Guest);
        var client = await LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/users/{user.Id}/password", new SetPasswordRequest("12345"));

        Assert.Contains("PasswordTooShort", await ErrorCodes(response));
        await LoginAs("short-reset", "secret");
    }

    [Fact]
    public async Task Set_password_lifts_lockout()
    {
        var user = await CreateUser("locked-out", Roles.Guest);
        using (var scope = api.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            await users.SetLockoutEndDateAsync((await users.FindByIdAsync(user.Id))!, DateTimeOffset.UtcNow.AddMinutes(5));
        }
        var client = await LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/users/{user.Id}/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await LoginAs("locked-out", "new-secret");
    }

    [Fact]
    public async Task Set_own_password_is_forbidden()
    {
        var client = await LoginAsAdmin();
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        var me = users!.Single(u => u.Username == ApiFactory.AdminUsername);

        var response = await client.PostAsJsonAsync($"/api/users/{me.Id}/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Set_password_for_unknown_user_returns_404()
    {
        var client = await LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users/unknown/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
