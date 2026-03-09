using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Api.Data;
using Api.Models.Responses;
using Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        group.MapGet("/me", async (ClaimsPrincipal user, IAuthService authService) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var result = await authService.GetCurrentUserAsync(userId.Value);
            if (result is null) return Results.NotFound();

            return Results.Ok(ApiResponse.Ok(result));
        })
        .WithName("GetUserProfile")
        .WithSummary("Get user profile")
        .WithDescription("Returns the authenticated user's profile information")
        .Produces<ApiResponse<UserDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapPut("/me", async (
            UpdateProfileDto dto,
            ClaimsPrincipal user,
            AppDbContext context) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var dbUser = await context.Users.FindAsync(userId.Value);
            if (dbUser is null) return Results.NotFound();

            if (dto.FirstName is not null) dbUser.FirstName = dto.FirstName;
            if (dto.LastName is not null) dbUser.LastName = dto.LastName;

            await context.SaveChangesAsync();

            return Results.Ok(ApiResponse.Ok(new UserDto(
                dbUser.Id, dbUser.Email, dbUser.FirstName, dbUser.LastName, dbUser.IsActive, dbUser.CreatedAt
            ), "Profile updated"));
        })
        .WithName("UpdateUserProfile")
        .WithSummary("Update user profile")
        .WithDescription("Updates the authenticated user's profile information")
        .Produces<ApiResponse<UserDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/me/stats", async (ClaimsPrincipal user, AppDbContext context) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var stats = new
            {
                TotalTodos = await context.Todos.CountAsync(t => t.UserId == userId.Value),
                CompletedTodos = await context.Todos.CountAsync(t => t.UserId == userId.Value && t.IsCompleted),
                PendingTodos = await context.Todos.CountAsync(t => t.UserId == userId.Value && !t.IsCompleted),
                OverdueTodos = await context.Todos.CountAsync(t =>
                    t.UserId == userId.Value && !t.IsCompleted && t.DueDate < DateTime.UtcNow)
            };

            return Results.Ok(ApiResponse.Ok(stats));
        })
        .WithName("GetUserStats")
        .WithSummary("Get user todo statistics")
        .WithDescription("Returns statistics about the authenticated user's todos")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userId = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return userId is not null && Guid.TryParse(userId, out var id) ? id : null;
    }
}

public record UpdateProfileDto(string? FirstName, string? LastName);
