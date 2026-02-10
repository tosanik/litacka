using Microsoft.AspNetCore.Http;

namespace LitackaCardService.Services;

public sealed class ApiKeyAuth
{
    public const string HeaderName = "x-api-key";

    private readonly RequestDelegate _next;
    public ApiKeyAuth(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IConfiguration config)
    {
        // Nechráněné endpointy
        if (context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        var expected = config["Auth:ApiKey"];
        if (string.IsNullOrWhiteSpace(expected))
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("Missing server configuration: Auth:ApiKey");
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var provided) ||
            string.IsNullOrWhiteSpace(provided) ||
            !string.Equals(provided.ToString(), expected, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await _next(context);
    }
}
