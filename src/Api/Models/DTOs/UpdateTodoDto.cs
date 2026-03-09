namespace Api.Models.DTOs;

public record UpdateTodoDto(
    string? Title,
    string? Description,
    bool? IsCompleted,
    DateTime? DueDate
);
