using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Users;

public record UserDto(string Id, string Username, string Role, bool Is18Plus, bool HasOrders);

public record GuestDto(string Id, string Username, bool Is18Plus);

public record CreateUserRequest(string Username, string Password, string Role, bool Is18Plus);

public record UpdateUserRequest(string Username, string Role, bool Is18Plus);

public record SetPasswordRequest(string Password);

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/guests", async (AppDbContext db) => TypedResults.Ok(await db.Guests()
            .OrderBy(u => EF.Functions.Collate(u.NormalizedUserName!, "nl-x-icu"))
            .Select(u => new GuestDto(u.Id, u.UserName!, u.Is18Plus))
            .ToListAsync())).RequireAuthorization(Policies.Staff);

        var group = app.MapGroup("/api/users").RequireAuthorization(Policies.Admin);

        group.MapGet("/", async (AppDbContext db) => TypedResults.Ok(await db.Users
            .OrderBy(u => EF.Functions.Collate(u.NormalizedUserName!, "nl-x-icu"))
            .Select(u => new UserDto(
                u.Id,
                u.UserName!,
                db.UserRoles.Where(ur => ur.UserId == u.Id)
                    .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
                    .FirstOrDefault() ?? Roles.Guest,
                u.Is18Plus,
                db.Orders.Any(o => o.GuestId == u.Id || o.PlacedById == u.Id)))
            .ToListAsync()));

        group.MapPost("/", async Task<Results<Created<UserDto>, ValidationProblem>> (
            CreateUserRequest request, UserManager<AppUser> users, AppDbContext db) =>
        {
            if (!Roles.All.Contains(request.Role))
            {
                return InvalidRole();
            }

            var user = new AppUser { UserName = request.Username?.Normalize(), Is18Plus = request.Is18Plus };
            var password = request.Password ?? "";
            // CreateAsync skips the username when the password is wrong
            var errors = new List<IdentityError>();
            foreach (var validator in users.UserValidators)
            {
                errors.AddRange((await validator.ValidateAsync(users, user)).Errors);
            }
            foreach (var validator in users.PasswordValidators)
            {
                errors.AddRange((await validator.ValidateAsync(users, user, password)).Errors);
            }
            if (errors.Count > 0)
            {
                return Problem(IdentityResult.Failed([.. errors]));
            }

            await using var transaction = await db.Database.BeginTransactionAsync();
            var result = await users.CreateAsync(user, password);
            if (result.Succeeded)
            {
                result = await users.AddToRoleAsync(user, request.Role);
            }
            if (!result.Succeeded)
            {
                return Problem(result);
            }
            await transaction.CommitAsync();

            return TypedResults.Created($"/api/users/{user.Id}", new UserDto(user.Id, user.UserName!, request.Role, user.Is18Plus, false));
        });

        group.MapPut("/{id}", async Task<Results<Ok<UserDto>, NotFound, ForbidHttpResult, ValidationProblem>> (
            string id, UpdateUserRequest request, ClaimsPrincipal principal, UserManager<AppUser> users, AppDbContext db) =>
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

            await using var transaction = await db.Database.BeginTransactionAsync();
            user.Is18Plus = request.Is18Plus;
            var username = request.Username?.Normalize();
            var result = user.UserName == username
                ? await users.UpdateAsync(user)
                : await users.SetUserNameAsync(user, username);
            if (result.Succeeded)
            {
                result = await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
            }
            if (result.Succeeded)
            {
                result = await users.AddToRoleAsync(user, request.Role);
            }
            if (!result.Succeeded)
            {
                return Problem(result);
            }
            await transaction.CommitAsync();

            return TypedResults.Ok(new UserDto(user.Id, user.UserName!, request.Role, user.Is18Plus,
                await db.Orders.AnyAsync(o => o.GuestId == id || o.PlacedById == id)));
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

            try
            {
                var result = await users.DeleteAsync(user);
                return result.Succeeded ? TypedResults.NoContent() : Problem(result);
            }
            catch (DbUpdateException e) when (e.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.RestrictViolation,
            })
            {
                return Problem(IdentityResult.Failed(new IdentityError { Code = "HasOrders", Description = "User has orders." }));
            }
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
