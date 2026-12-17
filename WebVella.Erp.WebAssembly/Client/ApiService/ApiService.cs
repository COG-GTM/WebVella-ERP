using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace WebVella.Erp.WebAssembly.ApiService;

public partial interface IApiService { }

public partial class ApiService : IApiService
{
    private readonly string apiProjectRoot = "/api/v3.0/p/project/";
    private readonly HttpClient _httpClient;
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly NavigationManager _navManager;
    private readonly IAuthenticationService _authenticationService;

    public ApiService(
        HttpClient httpClient,
        IAccessTokenProvider accessTokenProvider,
        NavigationManager navManager,
        IAuthenticationService authenticationService
        )
    {
        _httpClient = httpClient;
        _accessTokenProvider = accessTokenProvider;
        _navManager = navManager;
        _authenticationService = authenticationService;
    }

}