using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Tapp.Api.Data;

namespace Tapp.Api.Auth;

public record LoginRequest(string Username, string Password);

public record MeResponse(string Username, string Role, bool Is18Plus);

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/login", async Task<Results<Ok<MeResponse>, BadRequest, UnauthorizedHttpResult, StatusCodeHttpResult>> (
            LoginRequest request, SignInManager<AppUser> signIn) =>
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return TypedResults.BadRequest();
            }

            var result = await signIn.PasswordSignInAsync(request.Username, request.Password, isPersistent: true, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                return TypedResults.StatusCode(StatusCodes.Status423Locked);
            }
            if (!result.Succeeded)
            {
                return TypedResults.Unauthorized();
            }

            var user = await signIn.UserManager.FindByNameAsync(request.Username);
            return TypedResults.Ok(await ToMeAsync(user!, signIn.UserManager));
        }).Produces(StatusCodes.Status423Locked);

        group.MapPost("/logout", async (SignInManager<AppUser> signIn) =>
        {
            await signIn.SignOutAsync();
            return TypedResults.NoContent();
        });

        group.MapGet("/me", async Task<Results<Ok<MeResponse>, UnauthorizedHttpResult>> (
            ClaimsPrincipal principal, UserManager<AppUser> users) =>
            await users.GetUserAsync(principal) is { } user
                ? TypedResults.Ok(await ToMeAsync(user, users))
                : TypedResults.Unauthorized())
            .RequireAuthorization();
    }

    private static async Task<MeResponse> ToMeAsync(AppUser user, UserManager<AppUser> users) =>
        new(user.UserName!, (await users.GetRolesAsync(user)).FirstOrDefault() ?? Roles.Guest, user.Is18Plus);
}
