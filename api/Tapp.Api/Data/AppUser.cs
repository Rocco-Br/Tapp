using Microsoft.AspNetCore.Identity;
using Tapp.Api.Auth;

namespace Tapp.Api.Data;

public class AppUser : IdentityUser
{
    public bool Is18Plus { get; set; }
}

public static class UserQueries
{
    public static IQueryable<AppUser> Guests(this AppDbContext db) => db.Users.Where(u =>
        db.UserRoles.Any(ur => ur.UserId == u.Id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == Roles.Guest)));
}
