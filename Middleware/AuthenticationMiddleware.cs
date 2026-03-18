namespace UserManagementAPI.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    // A simple hardcoded token for demonstration purposes.
    // In production, use a proper token validation mechanism (e.g., JWT).
    private const string ValidToken = "TechHive2026-SecureToken";

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow Swagger endpoints without authentication
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        // Check for the Authorization header
        if (!context.Request.Headers.TryGetValue("Authorization", out var tokenHeader))
        {
            _logger.LogWarning("Unauthorized request: Missing Authorization header for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"error\": \"Unauthorized. Token is missing.\"}");
            return;
        }

        var token = tokenHeader.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();

        if (!string.Equals(token, ValidToken, StringComparison.Ordinal))
        {
            _logger.LogWarning("Unauthorized request: Invalid token for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"error\": \"Unauthorized. Invalid token.\"}");
            return;
        }

        await _next(context);
    }
}
