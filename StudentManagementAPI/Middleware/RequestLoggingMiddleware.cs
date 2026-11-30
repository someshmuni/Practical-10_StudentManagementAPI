namespace StudentManagementAPI.Middleware
{
    // Logs each incoming request and the response status/time.
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            DateTime start = DateTime.UtcNow;

            _logger.LogInformation("Request -> {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await _next(context);

            TimeSpan elapsed = DateTime.UtcNow - start;
            _logger.LogInformation("Response <- {StatusCode} ({Elapsed} ms)",
                context.Response.StatusCode, (int)elapsed.TotalMilliseconds);
        }
    }
}
