using Microsoft.Extensions.Caching.Memory;

namespace Api.Middleware;

public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;
    private readonly ILogger<RateLimitMiddleware> _logger;
    private readonly int _maxRequests;
    private readonly TimeSpan _timeWindow;

    public RateLimitMiddleware(
        RequestDelegate next,
        IMemoryCache cache,
        ILogger<RateLimitMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _cache = cache;
        _logger = logger;
        _maxRequests = int.TryParse(configuration["RATELIMIT__MAXREQUESTS"], out var max) ? max : 100;
        _timeWindow = TimeSpan.FromMinutes(
            int.TryParse(configuration["RATELIMIT__TIMEWINDOWMINUTES"], out var mins) ? mins : 1);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var key = $"ratelimit_{ipAddress}";

        if (!_cache.TryGetValue(key, out int requestCount))
        {
            requestCount = 0;
        }

        if (requestCount >= _maxRequests)
        {
            _logger.LogWarning("Rate limit exceeded for {IpAddress}", ipAddress);
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers["Retry-After"] = _timeWindow.TotalSeconds.ToString();
            await context.Response.WriteAsJsonAsync(new
            {
                success = false,
                message = "Too many requests. Please try again later."
            });
            return;
        }

        requestCount++;
        _cache.Set(key, requestCount, _timeWindow);

        context.Response.Headers["X-RateLimit-Limit"] = _maxRequests.ToString();
        context.Response.Headers["X-RateLimit-Remaining"] = (_maxRequests - requestCount).ToString();

        await _next(context);
    }
}
