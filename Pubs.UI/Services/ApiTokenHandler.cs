using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Pubs.UI.Services
{
    public class ApiTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApiTokenHandler> _logger;
        private const string TokenCookieName = "PubsApiToken";

        public ApiTokenHandler(IHttpContextAccessor httpContextAccessor, ILogger<ApiTokenHandler> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var ctx = _httpContextAccessor.HttpContext;
                var token = ctx?.Request?.Cookies[TokenCookieName];

                if (!string.IsNullOrWhiteSpace(token))
                {
                    if (!request.Headers.Contains("Authorization"))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        _logger?.LogDebug("ApiTokenHandler added Authorization header (token present)");
                    }
                }
                else
                {
                    _logger?.LogDebug("ApiTokenHandler found no token cookie");
                }
            }
            catch (System.Exception ex)
            {
                _logger?.LogWarning(ex, "ApiTokenHandler failed to forward token");
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
