using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = GetConnectionString(configuration);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }

    public static string GetConnectionString(IConfiguration configuration)
    {
        var databaseUrl = configuration["DATABASE_URL"];

        if (!string.IsNullOrEmpty(databaseUrl))
        {
            return ParseRailwayConnectionString(databaseUrl, configuration);
        }

        return configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "No database connection string found. Set DATABASE_URL or ConnectionStrings:DefaultConnection.");
    }

    private static string ParseRailwayConnectionString(string databaseUrl, IConfiguration configuration)
    {
        // Railway provides: postgres://user:pass@host:port/db or postgresql://user:pass@host:port/db
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':');

        // Railway sets RAILWAY_ENVIRONMENT — use SSL there, disable for local Docker
        var isRailway = configuration["RAILWAY_ENVIRONMENT"] is not null;
        var sslMode = isRailway ? "SSL Mode=Require;Trust Server Certificate=true;" : "";

        return $"Host={uri.Host};Port={uri.Port};Database={uri.LocalPath.Trim('/')};Username={userInfo[0]};Password={userInfo[1]};{sslMode}";
    }
}
