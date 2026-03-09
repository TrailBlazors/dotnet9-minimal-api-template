using Api.Data;
using Api.Models.DTOs;
using Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;
    private readonly IConfiguration _configuration;

    public AuthService(
        AppDbContext context,
        IJwtService jwtService,
        ILogger<AuthService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _jwtService = jwtService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
        {
            throw new InvalidOperationException("A user with this email already exists");
        }

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User registered: {Email}", user.Email);

        return GenerateTokens(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Account is deactivated");
        }

        _logger.LogInformation("User logged in: {Email}", user.Email);

        return GenerateTokens(user);
    }

    public Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        // In production, you'd store and validate refresh tokens in the database
        if (string.IsNullOrEmpty(refreshToken))
        {
            throw new UnauthorizedAccessException("Invalid refresh token");
        }

        // Simplified refresh — in production, store refresh tokens in DB
        throw new UnauthorizedAccessException("Please login again to get new tokens");
    }

    public async Task<UserDto?> GetCurrentUserAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user is null) return null;

        return new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.IsActive,
            user.CreatedAt
        );
    }

    private AuthResponseDto GenerateTokens(User user)
    {
        var expirationMinutes = int.TryParse(
            _configuration["JWT__EXPIRATIONMINUTES"] ?? _configuration["Jwt:ExpirationMinutes"],
            out var minutes) ? minutes : 60;

        return new AuthResponseDto(
            AccessToken: _jwtService.GenerateAccessToken(user),
            RefreshToken: _jwtService.GenerateRefreshToken(),
            ExpiresIn: expirationMinutes * 60
        );
    }
}
