namespace Api.Models.Entities;

public class Todo : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid UserId { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
