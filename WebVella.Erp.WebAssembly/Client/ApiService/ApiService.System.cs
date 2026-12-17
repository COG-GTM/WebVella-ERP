using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace WebVella.Erp.WebAssembly.ApiService;

public partial interface IApiService
{
    ValueTask<HttpClient> GetAuthorizedHttpClientAsync();
    HttpClient GetNotAuthorizedHttpClientAsync();
}

public partial class ApiService : IApiService
{
    public async ValueTask<HttpClient> GetAuthorizedHttpClientAsync()
    {
        //Access token issued by the OIDC provider; the server validates it against the provider's JWKS
        var tokenResult = await _accessTokenProvider.RequestAccessToken();
        if (!tokenResult.TryGetToken(out var accessToken))
        {
            _navManager.NavigateToLogin(tokenResult.InteractiveRequestUrl, tokenResult.InteractionOptions);
            return null;
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Value);
        return _httpClient;
    }

    public HttpClient GetNotAuthorizedHttpClientAsync()
    {
        return _httpClient;

    }
}