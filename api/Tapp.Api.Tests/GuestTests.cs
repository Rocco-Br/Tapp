using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tapp.Api.Auth;
using Tapp.Api.Users;

namespace Tapp.Api.Tests;

public class GuestTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData(Roles.Employee)]
    [InlineData(Roles.Admin)]
    public async Task List_returns_only_id_username_and_18plus_of_guests_alphabetically_for_staff(string role)
    {
        var zoe = await api.CreateUser($"Zoe-{role}", Roles.Guest, is18Plus: true);
        var bram = await api.CreateUser($"bram-{role}", Roles.Guest);
        await api.CreateUser($"staff-{role}", role);
        var client = await api.LoginAs($"staff-{role}", "secret");

        var guests = await client.GetFromJsonAsync<List<JsonElement>>("/api/guests");

        var names = guests!.Select(g => g.GetProperty("username").GetString()!).ToList();
        Assert.Equal(names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase), names);
        Assert.DoesNotContain($"staff-{role}", names);
        Assert.DoesNotContain(ApiFactory.AdminUsername, names);
        Assert.All(guests!, g => Assert.Equal(["id", "username", "is18Plus"], g.EnumerateObject().Select(p => p.Name)));
        Assert.Contains((zoe.Id, true), guests!.Select(g => (g.GetProperty("id").GetString()!, g.GetProperty("is18Plus").GetBoolean())));
        Assert.Contains((bram.Id, false), guests!.Select(g => (g.GetProperty("id").GetString()!, g.GetProperty("is18Plus").GetBoolean())));
    }

    [Fact]
    public async Task List_is_forbidden_for_a_guest_and_401_without_cookie()
    {
        await api.CreateUser("curious-guest", Roles.Guest);
        var client = await api.LoginAs("curious-guest", "secret");

        var guest = await client.GetAsync("/api/guests");
        var anonymous = await api.CreateClient().GetAsync("/api/guests");

        Assert.Equal(HttpStatusCode.Forbidden, guest.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }

    [Fact]
    public async Task Creating_a_user_is_forbidden_for_a_guest()
    {
        await api.CreateUser("creating-guest", Roles.Guest);
        var client = await api.LoginAs("creating-guest", "secret");

        var response = await client.PostAsJsonAsync("/api/users", new CreateUserRequest("made-by-guest", "secret", Roles.Admin, true));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
