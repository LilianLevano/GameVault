using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Headers;

namespace GameVault.App.Services
{
    /// <summary>
    /// Runs around every request of the protected API services and adds the token to it.
    /// </summary>
    public class AuthHeaderHandler(ITokenStorage tokenStorage) : DelegatingHandler    
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await tokenStorage.GetValidTokenAsync();

            if(token is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                tokenStorage.Clear();
            }

            return response;
        }
    }
}
