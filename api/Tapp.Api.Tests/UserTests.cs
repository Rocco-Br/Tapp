using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Users;

namespace Tapp.Api.Tests;

public class UserTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private Task<int> PlaceOrder(AppUser guest, AppUser placedBy) => api.InDb(db =>
    {
        db.Orders.Add(new Order
        {
            Event = new Event { Name = "Feest", StartedAt = DateTime.UtcNow, EndedAt = DateTime.UtcNow },
            GuestId = guest.Id,
            PlacedById = placedBy.Id,
            CreatedAt = DateTime.UtcNow,
        });
        return db.SaveChangesAsync();
    });

    [Fact]
    public async Task List_returns_users_alphabetically_with_role_and_18plus()
    {
        var zoe = await api.CreateUser("Zoe", Roles.Employee, is18Plus: true);
        var bram = await api.CreateUser("bram", Roles.Guest);
        await api.CreateUser("\u00c9mile", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var users = (await client.GetFromJsonAsync<List<UserDto>>("/api/users"))!;

        string[] expected = ["bram", "\u00c9mile", "Zoe"];
        Assert.Equal(expected, users.Select(u => u.Username).Where(expected.Contains));
        Assert.Contains(new UserDto(zoe.Id, "Zoe", Roles.Employee, true, false), users);
        Assert.Contains(new UserDto(bram.Id, "bram", Roles.Guest, false, false), users);
    }

    [Fact]
    public async Task Guests_are_listed_alphabetically_with_accents()
    {
        await api.CreateUser("yara", Roles.Guest);
        await api.CreateUser("\u00c9va", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var guests = await client.GetFromJsonAsync<List<GuestDto>>("/api/guests");

        string[] expected = ["\u00c9va", "yara"];
        Assert.Equal(expected, guests!.Select(g => g.Username).Where(expected.Contains));
    }

    [Fact]
    public async Task List_shows_whether_user_is_guest_or_placer_of_an_order()
    {
        var guest = await api.CreateUser("ordering-guest", Roles.Guest);
        var waiter = await api.CreateUser("ordering-waiter", Roles.Employee);
        var idle = await api.CreateUser("idle-guest", Roles.Guest);
        var other = await api.CreateUser("other-guest", Roles.Guest);
        await PlaceOrder(guest, guest);
        await PlaceOrder(other, waiter);
        var client = await api.LoginAsAdmin();

        var users = (await client.GetFromJsonAsync<List<UserDto>>("/api/users"))!.ToDictionary(u => u.Id, u => u.HasOrders);

        Assert.True(users[guest.Id]);
        Assert.True(users[waiter.Id]);
        Assert.True(users[other.Id]);
        Assert.False(users[idle.Id]);
    }

    [Fact]
    public async Task List_is_forbidden_for_staff()
    {
        await api.CreateUser("listing-employee", Roles.Employee);
        var client = await api.LoginAs("listing-employee", "secret");

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_without_cookie_returns_401()
    {
        var response = await api.CreateClient().GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_adds_user_who_can_log_in()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest("new-guest", "secret", Roles.Guest, true));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal(new UserDto(created!.Id, "new-guest", Roles.Guest, true, false), created);
        var guest = await api.LoginAs("new-guest", "secret");
        Assert.Equal(new MeResponse("new-guest", Roles.Guest, true), await guest.GetFromJsonAsync<MeResponse>("/api/auth/me"));
    }

    [Theory]
    [InlineData("taken", "secret", "Guest", "DuplicateUserName")]
    [InlineData("short-password", "12345", "Guest", "PasswordTooShort")]
    [InlineData("bad-role", "secret", "Owner", "InvalidRole")]
    [InlineData("", "secret", "Guest", "InvalidUserName")]
    [InlineData(null, "secret", "Guest", "InvalidUserName")]
    [InlineData("Zo\u00eb B", "secret", "Guest", "InvalidUserName")]
    [InlineData("2\u00d73", "secret", "Guest", "InvalidUserName")]
    public async Task Create_returns_identity_error_code(string? username, string password, string role, string code)
    {
        await api.CreateUser("taken", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest(username!, password, role, false));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Theory]
    [InlineData("no spaces", "12345")]
    [InlineData("", "")]
    public async Task Create_returns_username_and_password_errors_together(string username, string password)
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest(username, password, Roles.Guest, false));

        Assert.Equal(["InvalidUserName", "PasswordTooShort"], (await ApiFactory.ErrorCodes(response)).Order());
    }

    [Theory]
    [InlineData("Zo\u00eb")]
    [InlineData("Rene\u0301")]
    [InlineData("\u0218tefan")]
    [InlineData("Nguy\u1ec5n")]
    public async Task Create_accepts_accents_and_login_ignores_case_and_encoding(string username)
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest(username, "secret", Roles.Guest, false));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(username.Normalize(), (await response.Content.ReadFromJsonAsync<UserDto>())!.Username);
        foreach (var form in new[] { NormalizationForm.FormC, NormalizationForm.FormD })
        {
            await api.LoginAs(username.Normalize(form), "secret");
            await api.LoginAs(username.ToUpperInvariant().Normalize(form), "secret");
            await api.LoginAs(username.ToLowerInvariant().Normalize(form), "secret");
        }
    }

    [Theory]
    [InlineData("ANA\u00cfS")]
    [InlineData("anai\u0308s")]
    public async Task Accented_username_is_unique_whatever_the_case_or_encoding(string username)
    {
        await api.CreateUser("Ana\u00efs", Roles.Guest);
        var user = await api.CreateUser($"rename-{username.Length}", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var create = await client.PostAsJsonAsync("/api/users", new CreateUserRequest(username, "secret", Roles.Guest, false));
        var update = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest(username, Roles.Guest, false));

        Assert.Contains("DuplicateUserName", await ApiFactory.ErrorCodes(create));
        Assert.Contains("DuplicateUserName", await ApiFactory.ErrorCodes(update));
    }

    [Fact]
    public async Task Update_accepts_a_decomposed_accent()
    {
        var user = await api.CreateUser("Chloe", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("Chloe\u0308", Roles.Guest, false));

        Assert.Equal(new UserDto(user.Id, "Chlo\u00eb", Roles.Guest, false, false), await response.Content.ReadFromJsonAsync<UserDto>());
    }

    [Fact]
    public async Task Update_changes_role_and_18plus()
    {
        var user = await api.CreateUser("promote-me", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("promote-me", Roles.Employee, true));
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(new UserDto(user.Id, "promote-me", Roles.Employee, true, false), users!);
    }

    [Fact]
    public async Task Update_renames_user_who_can_log_in_with_new_name()
    {
        var user = await api.CreateUser("old-name", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("new-name", Roles.Guest, false));

        Assert.Equal(new UserDto(user.Id, "new-name", Roles.Guest, false, false), await response.Content.ReadFromJsonAsync<UserDto>());
        var guest = await api.LoginAs("new-name", "secret");
        Assert.Equal(new MeResponse("new-name", Roles.Guest, false), await guest.GetFromJsonAsync<MeResponse>("/api/auth/me"));
    }

    [Theory]
    [InlineData("taken-name", "DuplicateUserName")]
    [InlineData("no spaces", "InvalidUserName")]
    public async Task Update_rename_returns_identity_error_code(string username, string code)
    {
        await api.CreateUser("taken-name", Roles.Guest);
        var user = await api.CreateUser($"rename-{code}", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest(username, Roles.Guest, false));

        Assert.Contains(code, await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Update_returns_whether_user_has_orders()
    {
        var waiter = await api.CreateUser("update-placer", Roles.Employee);
        var guest = await api.CreateUser("update-guest", Roles.Guest);
        await PlaceOrder(guest, waiter);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{waiter.Id}", new UpdateUserRequest("update-placer", Roles.Employee, false));

        Assert.True((await response.Content.ReadFromJsonAsync<UserDto>())!.HasOrders);
    }

    [Fact]
    public async Task Create_and_update_save_nothing_when_the_role_cannot_be_saved()
    {
        var user = await api.CreateUser("halfway", Roles.Employee);
        var client = await api.LoginAsAdmin();
        await api.InDb(db => db.Database.ExecuteSqlRawAsync(
            "ALTER TABLE \"AspNetUserRoles\" ADD CONSTRAINT no_new_roles CHECK (false) NOT VALID"));
        try
        {
            var created = await client.PostAsJsonAsync("/api/users", new CreateUserRequest("halfway-new", "secret", Roles.Guest, false));
            var updated = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("halfway-renamed", Roles.Guest, true));

            Assert.False(created.IsSuccessStatusCode);
            Assert.False(updated.IsSuccessStatusCode);
        }
        finally
        {
            await api.InDb(db => db.Database.ExecuteSqlRawAsync("ALTER TABLE \"AspNetUserRoles\" DROP CONSTRAINT no_new_roles"));
        }

        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        Assert.Equal(new UserDto(user.Id, "halfway", Roles.Employee, false, false), Assert.Single(users!, u => u.Username.StartsWith("halfway")));
    }

    [Fact]
    public async Task Update_own_account_is_forbidden()
    {
        var client = await api.LoginAsAdmin();
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        var me = users!.Single(u => u.Username == ApiFactory.AdminUsername);

        var response = await client.PutAsJsonAsync($"/api/users/{me.Id}", new UpdateUserRequest(me.Username, Roles.Guest, false));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_unknown_user_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync("/api/users/unknown", new UpdateUserRequest("unknown", Roles.Guest, false));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_with_unknown_role_returns_error_code()
    {
        var user = await api.CreateUser("keep-role", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PutAsJsonAsync($"/api/users/{user.Id}", new UpdateUserRequest("keep-role", "Owner", false));

        Assert.Contains("InvalidRole", await ApiFactory.ErrorCodes(response));
    }

    [Fact]
    public async Task Delete_removes_user()
    {
        var user = await api.CreateUser("delete-me", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.DeleteAsync($"/api/users/{user.Id}");
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.DoesNotContain(users!, u => u.Id == user.Id);
    }

    [Fact]
    public async Task Delete_guest_or_placer_of_an_order_returns_error_code_and_keeps_user()
    {
        var guest = await api.CreateUser("has-orders", Roles.Guest);
        var waiter = await api.CreateUser("placed-orders", Roles.Employee);
        await PlaceOrder(guest, waiter);
        var client = await api.LoginAsAdmin();

        foreach (var user in new[] { guest, waiter })
        {
            var response = await client.DeleteAsync($"/api/users/{user.Id}");

            Assert.Contains("HasOrders", await ApiFactory.ErrorCodes(response));
            await api.LoginAs(user.UserName!, "secret");
        }
    }

    [Fact]
    public async Task Delete_own_account_is_forbidden()
    {
        var client = await api.LoginAsAdmin();
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        var me = users!.Single(u => u.Username == ApiFactory.AdminUsername);

        var response = await client.DeleteAsync($"/api/users/{me.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_unknown_user_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.DeleteAsync("/api/users/unknown");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Set_password_lets_user_log_in_with_new_password()
    {
        var user = await api.CreateUser("forgot-password", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/users/{user.Id}/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await api.LoginAs("forgot-password", "new-secret");
    }

    [Fact]
    public async Task Set_password_shorter_than_6_returns_error_code()
    {
        var user = await api.CreateUser("short-reset", Roles.Guest);
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/users/{user.Id}/password", new SetPasswordRequest("12345"));

        Assert.Contains("PasswordTooShort", await ApiFactory.ErrorCodes(response));
        await api.LoginAs("short-reset", "secret");
    }

    [Fact]
    public async Task Set_password_lifts_lockout()
    {
        var user = await api.CreateUser("locked-out", Roles.Guest);
        using (var scope = api.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            await users.SetLockoutEndDateAsync((await users.FindByIdAsync(user.Id))!, DateTimeOffset.UtcNow.AddMinutes(5));
        }
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync($"/api/users/{user.Id}/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await api.LoginAs("locked-out", "new-secret");
    }

    [Fact]
    public async Task Set_own_password_is_forbidden()
    {
        var client = await api.LoginAsAdmin();
        var users = await client.GetFromJsonAsync<List<UserDto>>("/api/users");
        var me = users!.Single(u => u.Username == ApiFactory.AdminUsername);

        var response = await client.PostAsJsonAsync($"/api/users/{me.Id}/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Set_password_for_unknown_user_returns_404()
    {
        var client = await api.LoginAsAdmin();

        var response = await client.PostAsJsonAsync("/api/users/unknown/password", new SetPasswordRequest("new-secret"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
