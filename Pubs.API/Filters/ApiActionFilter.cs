using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Pubs.API.Filters
{
    public class ApiActionFilter : IAsyncActionFilter
    {
        private readonly ILogger<ApiActionFilter> _logger;

        public ApiActionFilter(ILogger<ApiActionFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var sw = Stopwatch.StartNew();
            var user = context.HttpContext.User?.Identity?.Name ?? "anonymous";
            _logger.LogInformation("Starting {Method} {Path} by {User}", context.HttpContext.Request.Method, context.HttpContext.Request.Path, user);

            var executed = await next();

            sw.Stop();
            context.HttpContext.Response.Headers["X-Execution-Time-ms"] = sw.ElapsedMilliseconds.ToString();
            _logger.LogInformation("Finished {Method} {Path} in {Elapsed}ms (status {Status})", context.HttpContext.Request.Method, context.HttpContext.Request.Path, sw.ElapsedMilliseconds, context.HttpContext.Response.StatusCode);
        }
    }
}
