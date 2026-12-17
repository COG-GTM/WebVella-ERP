using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace WebVella.Erp.WebAssembly.Services;

public interface IAuthenticationService
{
	ValueTask<bool> HasTokenAsync();
	ValueTask<bool> LoginAsync(string returnUrl = null);
	ValueTask<bool> LogoutAsync();
}

public class AuthenticationService : IAuthenticationService
{
	private readonly AuthenticationStateProvider _authenticationStateProvider;
	private readonly NavigationManager _navManager;

	public AuthenticationService(
		AuthenticationStateProvider authenticationStateProvider,
		NavigationManager navManager)
	{
		_authenticationStateProvider = authenticationStateProvider;
		_navManager = navManager;
	}

	public async ValueTask<bool> HasTokenAsync()
	{
		var state = await _authenticationStateProvider.GetAuthenticationStateAsync();
		return state.User?.Identity?.IsAuthenticated == true;
	}

	//Sign-in happens at the OIDC provider (authorization code + PKCE); tokens are validated and kept by the OIDC library
	public ValueTask<bool> LoginAsync(string returnUrl = null)
	{
		_navManager.NavigateToLogin("authentication/login", new InteractiveRequestOptions
		{
			Interaction = InteractionType.SignIn,
			ReturnUrl = string.IsNullOrWhiteSpace(returnUrl) ? _navManager.BaseUri : _navManager.ToAbsoluteUri(returnUrl).ToString()
		});
		return ValueTask.FromResult(true);
	}

	public ValueTask<bool> LogoutAsync()
	{
		_navManager.NavigateToLogout("authentication/logout", _navManager.BaseUri);
		return ValueTask.FromResult(true);
	}
}
