namespace WebVella.Erp.WebAssembly.ApiService;

public partial interface IApiService
{
    ValueTask<bool> HasTokenAsync();
    ValueTask<bool> LoginAsync(string returnUrl = null);
    ValueTask<bool> LogoutAsync();
}

public partial class ApiService : IApiService
{
    public async ValueTask<bool> HasTokenAsync()
    {
        return await _authenticationService.HasTokenAsync();
    }

    public async ValueTask<bool> LoginAsync(string returnUrl = null)
    {
        return await _authenticationService.LoginAsync(returnUrl);
    }
    public async ValueTask<bool> LogoutAsync()
    {
        return await _authenticationService.LogoutAsync();
    }

}