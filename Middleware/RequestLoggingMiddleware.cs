namespace UserManagementAPI.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log the incoming request
        _logger.LogInformation("Incoming Request: {Method} {Path}",
            context.Request.Method, context.Request.Path);

        await _next(context);

        // Log the outgoing response
        _logger.LogInformation("Outgoing Response: {Method} {Path} - Status: {StatusCode}",
            context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
}
