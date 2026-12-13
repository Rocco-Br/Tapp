using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Users;

public record UserDto(string Id, string Username, string Role, bool Is18Plus);

public record CreateUserRequest(string Username, string Password, string Role, bool Is18Plus);

public record UpdateUserRequest(string Username, string Role, bool Is18Plus);

public record SetPasswordRequest(string Password);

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

        group.MapPost("/", async Task<Results<Created<UserDto>, ValidationProblem>> (
            CreateUserRequest request, UserManager<AppUser> users) =>
        {
            if (!Roles.All.Contains(request.Role))
            {
                return InvalidRole();
            }

            var user = new AppUser { UserName = request.Username, Is18Plus = request.Is18Plus };
            var result = await users.CreateAsync(user, request.Password ?? "");
            if (result.Succeeded)
            {
                result = await users.AddToRoleAsync(user, request.Role);
            }

            return result.Succeeded
                ? TypedResults.Created($"/api/users/{user.Id}", new UserDto(user.Id, user.UserName!, request.Role, user.Is18Plus))
                : Problem(result);
        });

        group.MapPut("/{id}", async Task<Results<Ok<UserDto>, NotFound, ForbidHttpResult, ValidationProblem>> (
            string id, UpdateUserRequest request, ClaimsPrincipal principal, UserManager<AppUser> users) =>
        {
            if (id == users.GetUserId(principal))
            {
                return TypedResults.Forbid();
            }
            if (!Roles.All.Contains(request.Role))
            {
                return InvalidRole();
            }
            if (await users.FindByIdAsync(id) is not { } user)
            {
                return TypedResults.NotFound();
            }

            user.Is18Plus = request.Is18Plus;
            var result = user.UserName == request.Username
                ? await users.UpdateAsync(user)
                : await users.SetUserNameAsync(user, request.Username);
            if (result.Succeeded)
            {
                result = await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
            }
            if (result.Succeeded)
            {
                result = await users.AddToRoleAsync(user, request.Role);
            }

            return result.Succeeded
                ? TypedResults.Ok(new UserDto(user.Id, user.UserName!, request.Role, user.Is18Plus))
                : Problem(result);
        });

        group.MapDelete("/{id}", async Task<Results<NoContent, NotFound, ForbidHttpResult, ValidationProblem>> (
            string id, ClaimsPrincipal principal, UserManager<AppUser> users) =>
        {
            if (id == users.GetUserId(principal))
            {
                return TypedResults.Forbid();
            }
            if (await users.FindByIdAsync(id) is not { } user)
            {
                return TypedResults.NotFound();
            }

            var result = await users.DeleteAsync(user);
            return result.Succeeded ? TypedResults.NoContent() : Problem(result);
        });

        group.MapPost("/{id}/password", async Task<Results<NoContent, NotFound, ForbidHttpResult, ValidationProblem>> (
            string id, SetPasswordRequest request, ClaimsPrincipal principal, UserManager<AppUser> users) =>
        {
            if (id == users.GetUserId(principal))
            {
                return TypedResults.Forbid();
            }
            if (await users.FindByIdAsync(id) is not { } user)
            {
                return TypedResults.NotFound();
            }

            var token = await users.GeneratePasswordResetTokenAsync(user);
            var result = await users.ResetPasswordAsync(user, token, request.Password ?? "");
            if (result.Succeeded && await users.IsLockedOutAsync(user))
            {
                result = await users.SetLockoutEndDateAsync(user, null);
            }
            return result.Succeeded ? TypedResults.NoContent() : Problem(result);
        });
    }

    private static ValidationProblem InvalidRole() =>
        Problem(IdentityResult.Failed(new IdentityError { Code = "InvalidRole", Description = "Unknown role." }));

    private static ValidationProblem Problem(IdentityResult result) =>
        TypedResults.ValidationProblem(result.Errors
            .GroupBy(e => e.Code)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()));
}
