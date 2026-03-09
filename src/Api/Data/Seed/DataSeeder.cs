using Api.Models.Entities;

namespace Api.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Users.Any()) return;

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "demo@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo123!"),
            FirstName = "Demo",
            LastName = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);

        var todos = new List<Todo>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Explore the API",
                Description = "Check out all the endpoints using the Scalar documentation at /scalar/v1",
                IsCompleted = false,
                DueDate = DateTime.UtcNow.AddDays(7),
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Try JWT Authentication",
                Description = "Login with demo@example.com / Demo123! to get a JWT token",
                IsCompleted = false,
                DueDate = DateTime.UtcNow.AddDays(7),
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Build something awesome",
                Description = "Use this template as a starting point for your next .NET API project",
                IsCompleted = false,
                DueDate = DateTime.UtcNow.AddDays(30),
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        context.Todos.AddRange(todos);
        await context.SaveChangesAsync();
    }
}
