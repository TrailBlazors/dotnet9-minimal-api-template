using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Api.Filters;
using Api.Models.DTOs;
using Api.Models.Responses;
using Api.Services;
using FluentValidation;

namespace Api.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/todos")
            .WithTags("Todos")
            .RequireAuthorization();

        group.MapGet("/", async (
            ClaimsPrincipal user,
            ITodoService todoService,
            int page = 1,
            int pageSize = 10) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var result = await todoService.GetAllAsync(userId.Value, page, pageSize);
            return Results.Ok(result);
        })
        .WithName("GetTodos")
        .WithSummary("Get all todos for the authenticated user")
        .WithDescription("Returns a paginated list of todos belonging to the current user")
        .Produces<PaginatedResponse<TodoDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, ITodoService todoService) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var result = await todoService.GetByIdAsync(id, userId.Value);
            if (result is null) return Results.NotFound(ApiResponse.Error("Todo not found"));

            return Results.Ok(ApiResponse.Ok(result));
        })
        .WithName("GetTodoById")
        .WithSummary("Get a single todo by ID")
        .WithDescription("Returns a specific todo if it belongs to the authenticated user")
        .Produces<ApiResponse<TodoDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            CreateTodoDto dto,
            ClaimsPrincipal user,
            IValidator<CreateTodoDto> validator,
            ITodoService todoService) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var validationError = await ValidationFilter.ValidateAsync(dto, validator);
            if (validationError is not null) return validationError;

            var result = await todoService.CreateAsync(dto, userId.Value);
            return Results.Created($"/api/todos/{result.Id}", ApiResponse.Ok(result, "Todo created successfully"));
        })
        .WithName("CreateTodo")
        .WithSummary("Create a new todo")
        .WithDescription("Creates a new todo item for the authenticated user")
        .Produces<ApiResponse<TodoDto>>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateTodoDto dto,
            ClaimsPrincipal user,
            ITodoService todoService) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var result = await todoService.UpdateAsync(id, dto, userId.Value);
            if (result is null) return Results.NotFound(ApiResponse.Error("Todo not found"));

            return Results.Ok(ApiResponse.Ok(result, "Todo updated successfully"));
        })
        .WithName("UpdateTodo")
        .WithSummary("Update an existing todo")
        .WithDescription("Updates a todo item if it belongs to the authenticated user")
        .Produces<ApiResponse<TodoDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal user, ITodoService todoService) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var deleted = await todoService.DeleteAsync(id, userId.Value);
            if (!deleted) return Results.NotFound(ApiResponse.Error("Todo not found"));

            return Results.Ok(ApiResponse.Ok<object?>(null, "Todo deleted successfully"));
        })
        .WithName("DeleteTodo")
        .WithSummary("Delete a todo")
        .WithDescription("Deletes a todo item if it belongs to the authenticated user")
        .Produces<ApiResponse<object>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/search", async (
            string query,
            ClaimsPrincipal user,
            ITodoService todoService,
            int page = 1,
            int pageSize = 10) =>
        {
            var userId = GetUserId(user);
            if (userId is null) return Results.Unauthorized();

            var result = await todoService.SearchAsync(userId.Value, query, page, pageSize);
            return Results.Ok(result);
        })
        .WithName("SearchTodos")
        .WithSummary("Search todos by title or description")
        .WithDescription("Searches the authenticated user's todos by title or description")
        .Produces<PaginatedResponse<TodoDto>>(StatusCodes.Status200OK);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userId = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return userId is not null && Guid.TryParse(userId, out var id) ? id : null;
    }
}
