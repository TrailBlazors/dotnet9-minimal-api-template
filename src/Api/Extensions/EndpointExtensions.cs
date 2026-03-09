using Api.Endpoints;

namespace Api.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapAuthEndpoints();
        app.MapTodoEndpoints();
        app.MapUserEndpoints();
        app.MapHealthEndpoints();

        return app;
    }
}
