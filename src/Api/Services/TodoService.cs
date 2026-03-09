using Api.Data;
using Api.Models.DTOs;
using Api.Models.Entities;
using Api.Models.Responses;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TodoService> _logger;

    public TodoService(AppDbContext context, ILogger<TodoService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PaginatedResponse<TodoDto>> GetAllAsync(Guid userId, int page = 1, int pageSize = 10)
    {
        var query = _context.Todos.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => MapToDto(t))
            .ToListAsync();

        return new PaginatedResponse<TodoDto>
        {
            Data = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<TodoDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        return todo is null ? null : MapToDto(todo);
    }

    public async Task<TodoDto> CreateAsync(CreateTodoDto dto, Guid userId)
    {
        var todo = new Todo
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            UserId = userId
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Todo created: {TodoId} by user {UserId}", todo.Id, userId);

        return MapToDto(todo);
    }

    public async Task<TodoDto?> UpdateAsync(Guid id, UpdateTodoDto dto, Guid userId)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (todo is null) return null;

        if (dto.Title is not null) todo.Title = dto.Title;
        if (dto.Description is not null) todo.Description = dto.Description;
        if (dto.IsCompleted.HasValue) todo.IsCompleted = dto.IsCompleted.Value;
        if (dto.DueDate.HasValue) todo.DueDate = dto.DueDate.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Todo updated: {TodoId}", todo.Id);

        return MapToDto(todo);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (todo is null) return false;

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Todo deleted: {TodoId}", todo.Id);

        return true;
    }

    public async Task<PaginatedResponse<TodoDto>> SearchAsync(Guid userId, string query, int page = 1, int pageSize = 10)
    {
        var dbQuery = _context.Todos
            .Where(t => t.UserId == userId &&
                (t.Title.Contains(query) || (t.Description != null && t.Description.Contains(query))))
            .OrderByDescending(t => t.CreatedAt);

        var totalCount = await dbQuery.CountAsync();
        var items = await dbQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => MapToDto(t))
            .ToListAsync();

        return new PaginatedResponse<TodoDto>
        {
            Data = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    private static TodoDto MapToDto(Todo todo) => new(
        todo.Id,
        todo.Title,
        todo.Description,
        todo.IsCompleted,
        todo.DueDate,
        todo.CreatedAt,
        todo.UpdatedAt
    );
}
