using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Users;

public record UserDto(string Id, string Username, string Role, bool Is18Plus);

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").RequireAuthorization(Policies.Admin);

        group.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.Users
            .OrderBy(u => u.NormalizedUserName)
            .Select(u => new UserDto(
                u.Id,
                u.UserName!,
                db.UserRoles.Where(ur => ur.UserId == u.Id)
                    .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
                    .FirstOrDefault() ?? Roles.Guest,
                u.Is18Plus))
            .ToListAsync()));
    }
}
