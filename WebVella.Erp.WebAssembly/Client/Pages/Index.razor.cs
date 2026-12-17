using Microsoft.AspNetCore.Components;
using WebVella.Erp.WebAssembly.ApiService;

namespace WebVella.Erp.WebAssembly.Pages;

public partial class Index : ComponentBase
{

    [Inject] private IAuthenticationService _authService { get; set; }
    [Inject] private IApiService _apiService { get; set; }

    private bool _isAuthenticated = false;
    private bool _hasProviderSession = false;
    private WvUser _user = null;
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            //Signed-out visitors stay on this page instead of being sent to sign-in;
            //a provider account with no enabled ERP user is treated as signed out
            _hasProviderSession = await _authService.HasTokenAsync();
            if (_hasProviderSession)
            {
                try { _user = await _apiService.GetCurrentUserAsync(); }
                catch (Exception) { _user = null; }
            }
            _isAuthenticated = _user is not null;
            await InvokeAsync(StateHasChanged);
        }
    }
    private async Task _login()
    {
        _isAuthenticated = await _authService.LoginAsync();
    }
    private async Task _logout()
    {
        await _authService.LogoutAsync();
        _isAuthenticated = false;
    }
}
