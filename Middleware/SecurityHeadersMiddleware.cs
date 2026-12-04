
namespace SafeVault.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            // Prevent browsers from guessing content types
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";

            // Prevent the page from being embedded in frames
            context.Response.Headers["X-Frame-Options"] = "DENY";

            // Enable browser XSS protection where supported
            context.Response.Headers["X-XSS-Protection"] = "0";

            // Restrict browser access to sensitive referrer information
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

            // Restrict browser resource loading
            context.Response.Headers["Content-Security-Policy"] =
                "default-src 'self'; object-src 'none'; frame-ancestors 'none';";

            return Task.CompletedTask;
        });

        await _next(context);
    }
}
