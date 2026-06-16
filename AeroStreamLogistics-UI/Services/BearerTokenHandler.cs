using System.Net.Http.Headers;
using Microsoft.Identity.Web;

namespace AeroStreamLogistics_UI.Services
{
    public class BearerTokenHandler(ITokenAcquisition tokenAcquisition, IConfiguration config, IHttpContextAccessor httpContextAccessor) : DelegatingHandler
    {
        private readonly string[] _scopes = config.GetSection("AzureAd:Scopes").Get<string[]>() ?? ["api://default/.default"];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var user = httpContextAccessor?.HttpContext?.User;
            var token = await tokenAcquisition.GetAccessTokenForUserAsync(_scopes, user: user);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
