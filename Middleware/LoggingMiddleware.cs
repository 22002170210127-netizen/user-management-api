namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware #1 – Request / Response Logging.
///
/// Logs the following for every HTTP request:
///   • Timestamp (UTC)
///   • HTTP method
///   • Request path + query string
///   • Response status code
///   • Elapsed time (milliseconds)
///
/// This runs AFTER ExceptionHandlingMiddleware so the status code logged here
/// reflects the normalised error responses, not unhandled 500s.
/// </summary>
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        _logger.LogInformation(
            "[{Timestamp}] --> {Method} {Path}{QueryString}",
            startTime.ToString("yyyy-MM-dd HH:mm:ss"),
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString);

        // Hand control to the next middleware / endpoint
        await _next(context);

        stopwatch.Stop();

        _logger.LogInformation(
            "[{Timestamp}] <-- {Method} {Path} | Status: {StatusCode} | Duration: {ElapsedMs}ms",
            DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}
