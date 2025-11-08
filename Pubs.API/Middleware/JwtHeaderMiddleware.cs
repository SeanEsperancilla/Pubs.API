using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Pubs.API.Middleware
{
    public class JwtHeaderMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<JwtHeaderMiddleware> _logger;
        private const string AuthHeaderName = "Authorization";
        private const string QueryTokenName = "access_token";
        private const string CookieName = "AccessToken";

        public JwtHeaderMiddleware(RequestDelegate next, ILogger<JwtHeaderMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // If Authorization header already present, do nothing
            var authHeader = context.Request.Headers[AuthHeaderName].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader))
            {
                _logger.LogDebug("JwtHeaderMiddleware - Authorization header present");
                await _next(context);
                return;
            }

            // Try query string
            var tokenFromQuery = context.Request.Query[QueryTokenName].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(tokenFromQuery))
            {
                context.Request.Headers[AuthHeaderName] = $"Bearer {tokenFromQuery}";
                _logger.LogInformation("JwtHeaderMiddleware - Set Authorization header from query string");
                await _next(context);
                return;
            }

            // Try cookie
            if (context.Request.Cookies.TryGetValue(CookieName, out var tokenFromCookie) && !string.IsNullOrWhiteSpace(tokenFromCookie))
            {
                context.Request.Headers[AuthHeaderName] = $"Bearer {tokenFromCookie}";
                _logger.LogInformation("JwtHeaderMiddleware - Set Authorization header from cookie");
                await _next(context);
                return;
            }

            // No token found, continue without setting header (JwtBearer will challenge if endpoint requires auth)
            _logger.LogDebug("JwtHeaderMiddleware - no Authorization header, query token, or cookie found");
            await _next(context);
        }
    }
}
