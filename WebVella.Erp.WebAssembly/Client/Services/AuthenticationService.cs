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
			ReturnUrl = ToLocalUrl(_navManager, returnUrl)
		});
		return ValueTask.FromResult(true);
	}

	//Only same-origin http(s) URLs under the app base are allowed as post-login destinations
	public static string ToLocalUrl(NavigationManager navManager, string url)
	{
		if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(navManager.ToAbsoluteUri(navManager.BaseUri), url, out var uri))
			return navManager.BaseUri;
		if ((uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) || !uri.ToString().StartsWith(navManager.BaseUri, StringComparison.OrdinalIgnoreCase))
			return navManager.BaseUri;
		return uri.ToString();
	}

	public ValueTask<bool> LogoutAsync()
	{
		_navManager.NavigateToLogout("authentication/logout", _navManager.BaseUri);
		return ValueTask.FromResult(true);
	}
}
