using System.Diagnostics;

namespace AngularIntegration.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(
            RequestDelegate next,
            ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var request = context.Request;

            // Request Details
            var method = request.Method;

            // Exclude query string to avoid logging sensitive data
            var requestUrl =
                $"{request.Scheme}://{request.Host}{request.Path}";

            var sourceUrl =
                request.Headers.Origin.FirstOrDefault()
                ?? request.Headers.Referer.FirstOrDefault()
                ?? "Unknown";

            var clientIp = context.Connection.RemoteIpAddress?.ToString()
                           ?? "Unknown";

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "API Exception | Method: {Method} | URL: {RequestUrl} | Client IP: {ClientIP}",
                    method,
                    requestUrl,
                    clientIp);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                var statusCode = context.Response.StatusCode;

                _logger.LogInformation(
                    "API Request | Method: {Method} | URL: {RequestUrl} | Source: {SourceUrl} | Client IP: {ClientIP} | Status: {StatusCode} | Execution Time: {ElapsedMilliseconds} ms",
                    method,
                    requestUrl,
                    sourceUrl,
                    clientIp,
                    statusCode,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
