namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware #2 – API Key Authentication (simulated).
///
/// Every request must carry the header  X-API-KEY: demo-api-key-12345
/// Requests without the header, or with an incorrect key, receive 401 Unauthorized.
///
/// In a real production system you would:
///   • Store valid keys in a database / secrets manager
///   • Hash-compare them (timing-safe)
///   • Issue short-lived tokens (JWT) rather than static keys
/// </summary>
public class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "X-API-KEY";

    // In production this would come from IConfiguration / Azure Key Vault / AWS Secrets Manager
    private const string ValidApiKey = "demo-api-key-12345";

    private readonly RequestDelegate _next;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow Swagger UI and its JSON to pass without an API key
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
        {
            _logger.LogWarning(
                "Rejected request to {Path}: missing {Header} header.",
                context.Request.Path, ApiKeyHeaderName);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                statusCode = 401,
                message = $"Unauthorised: '{ApiKeyHeaderName}' header is missing."
            });
            return;
        }

        if (!string.Equals(extractedApiKey, ValidApiKey, StringComparison.Ordinal))
        {
            _logger.LogWarning(
                "Rejected request to {Path}: invalid API key supplied.",
                context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                statusCode = 401,
                message = "Unauthorised: invalid API key."
            });
            return;
        }

        // Valid key – continue down the pipeline
        await _next(context);
    }
}
