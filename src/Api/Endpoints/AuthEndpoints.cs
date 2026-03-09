using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Api.Filters;
using Api.Models.DTOs;
using Api.Models.Responses;
using Api.Services;
using FluentValidation;

namespace Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/register", async (
            RegisterDto dto,
            IValidator<RegisterDto> validator,
            IAuthService authService) =>
        {
            var validationError = await ValidationFilter.ValidateAsync(dto, validator);
            if (validationError is not null) return validationError;

            var result = await authService.RegisterAsync(dto);
            return Results.Ok(ApiResponse.Ok(result, "Registration successful"));
        })
        .WithName("Register")
        .WithSummary("Register a new user account")
        .WithDescription("Creates a new user account and returns JWT tokens")
        .Produces<ApiResponse<AuthResponseDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .AllowAnonymous();

        group.MapPost("/login", async (
            LoginDto dto,
            IValidator<LoginDto> validator,
            IAuthService authService) =>
        {
            var validationError = await ValidationFilter.ValidateAsync(dto, validator);
            if (validationError is not null) return validationError;

            var result = await authService.LoginAsync(dto);
            return Results.Ok(ApiResponse.Ok(result, "Login successful"));
        })
        .WithName("Login")
        .WithSummary("Login to get JWT tokens")
        .WithDescription("Authenticates a user and returns access and refresh tokens")
        .Produces<ApiResponse<AuthResponseDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .AllowAnonymous();

        group.MapPost("/refresh", async (RefreshTokenRequest request, IAuthService authService) =>
        {
            var result = await authService.RefreshTokenAsync(request.RefreshToken);
            return Results.Ok(ApiResponse.Ok(result, "Token refreshed"));
        })
        .WithName("RefreshToken")
        .WithSummary("Refresh an access token")
        .WithDescription("Exchange a refresh token for new access and refresh tokens")
        .Produces<ApiResponse<AuthResponseDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .AllowAnonymous();

        group.MapGet("/me", async (ClaimsPrincipal user, IAuthService authService) =>
        {
            var userId = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId is null || !Guid.TryParse(userId, out var id))
                return Results.Unauthorized();

            var result = await authService.GetCurrentUserAsync(id);
            if (result is null) return Results.NotFound();

            return Results.Ok(ApiResponse.Ok(result));
        })
        .WithName("GetCurrentUser")
        .WithSummary("Get the current authenticated user")
        .WithDescription("Returns the profile of the currently authenticated user")
        .Produces<ApiResponse<UserDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .RequireAuthorization();
    }
}

public record RefreshTokenRequest(string RefreshToken);
