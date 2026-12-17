using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebVella.Erp.WebAssembly;
using WebVella.Erp.WebAssembly.ApiService;

var builder = WebAssemblyHostBuilder.CreateDefault(args);


builder.Configuration
	.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
	.AddJsonFile($"appsettings.{Environment.MachineName}.json", optional: true, reloadOnChange: true);

var config = builder.Configuration.Build();
var apiUrl = config["serverUrl"] + "api/";

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//OIDC issuer and client id come from the server's OIDC_ISSUER / OIDC_CLIENT_ID environment variables
using (var configClient = new HttpClient { BaseAddress = new Uri(apiUrl) })
{
	var oidcConfig = await configClient.GetFromJsonAsync<OidcClientConfig>("v3/en_US/auth/oidc/config");
	builder.Services.AddOidcAuthentication(options =>
	{
		options.ProviderOptions.Authority = oidcConfig.Authority;
		options.ProviderOptions.ClientId = oidcConfig.ClientId;
		options.ProviderOptions.ResponseType = "code";
		options.ProviderOptions.DefaultScopes.Add("email");
	});
}

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiUrl) });
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IApiService, ApiService>();

await builder.Build().RunAsync();
