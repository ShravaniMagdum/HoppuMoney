using System.Diagnostics;

namespace HoppuMoney.Api.Middleware
{
    public class LoggingMiddleware : IMiddleware
    {
        private readonly ILogger<LoggingMiddleware> _logger;
        public LoggingMiddleware(ILogger<LoggingMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var watch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid();
            using var requestIdScope = _logger.BeginScope("{requestId}", requestId);
            try
            {
                _logger.LogInformation("Starting call to endpoint {RequestEndpoint}", context.Request.Path);
                await next(context);
                _logger.LogInformation("Request finished after {RequestMiiseconds}ms with status code {RequestStatus}.", watch.ElapsedMilliseconds, context.Response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Request finished after {RequestMiliseconds}ms with error:{RequestException}", watch.ElapsedMilliseconds, ex.Message);
            }
            watch.Stop();
        }
    }
}
