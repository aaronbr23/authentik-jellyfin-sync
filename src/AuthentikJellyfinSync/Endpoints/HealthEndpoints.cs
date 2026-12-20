namespace AuthentikJellyfinSync.Endpoints;

public class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
        return app;
    }
}