using Api.Models.DTOs;
using Api.Models.Responses;

namespace Api.Services;

public interface ITodoService
{
    Task<PaginatedResponse<TodoDto>> GetAllAsync(Guid userId, int page = 1, int pageSize = 10);
    Task<TodoDto?> GetByIdAsync(Guid id, Guid userId);
    Task<TodoDto> CreateAsync(CreateTodoDto dto, Guid userId);
    Task<TodoDto?> UpdateAsync(Guid id, UpdateTodoDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<PaginatedResponse<TodoDto>> SearchAsync(Guid userId, string query, int page = 1, int pageSize = 10);
}
