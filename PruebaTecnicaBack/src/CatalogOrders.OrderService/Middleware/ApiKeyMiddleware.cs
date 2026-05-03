namespace CatalogOrders.OrderService.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {

        if (!context.Request.Headers.TryGetValue("X-Api-Key", out var key) ||
            key != _config["InternalApiKey"])
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized: API Key inválida.");
            return;
        }

        await _next(context);
    }
}