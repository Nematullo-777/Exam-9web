namespace WebApi.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;

        logger.LogInformation(
            "[REQUEST] {Method} {Path} started at {StartTime}",
            context.Request.Method,
            context.Request.Path,
            startTime.ToString("yyyy-MM-dd HH:mm:ss"));

        await next(context);

        var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;

        logger.LogInformation(
            "[RESPONSE] {Method} {Path} | Status: {StatusCode} | Duration: {Elapsed}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            elapsed.ToString("F2"));
    }
}
