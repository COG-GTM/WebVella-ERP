using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using WebVella.Erp.Api;
using WebVella.Erp.Api.Models;
using WebVella.Erp.Api.Models.AutoMapper;
using WebVella.Erp.Database;
using WebVella.Erp.Eql;

namespace WebVella.Erp.Web.Security
{
	public static class ErpAuthenticationDefaults
	{
		public const string AuthenticationScheme = "JWT_OR_OIDC";
		public const string SessionScheme = "ErpOidcSession";
	}

	public static class ErpOidcAuthentication
	{
		public static AuthenticationBuilder AddErpOidcAuthentication(this IServiceCollection services, string sessionCookieName)
		{
			string issuer = RequiredEnv("OIDC_ISSUER");
			string clientId = RequiredEnv("OIDC_CLIENT_ID");
			string clientSecret = RequiredEnv("OIDC_CLIENT_SECRET");
			bool requireHttpsMetadata = !string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase);

			return services.AddAuthentication(options =>
			{
				options.DefaultScheme = ErpAuthenticationDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = ErpAuthenticationDefaults.AuthenticationScheme;
			})
			.AddCookie(ErpAuthenticationDefaults.SessionScheme, options =>
			{
				options.Cookie.HttpOnly = true;
				options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
				options.Cookie.Name = sessionCookieName;
				options.LogoutPath = new PathString("/logout");
				options.AccessDeniedPath = new PathString("/error?access_denied");
				options.ForwardChallenge = OpenIdConnectDefaults.AuthenticationScheme;
			})
			.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
			{
				options.SignInScheme = ErpAuthenticationDefaults.SessionScheme;
				options.Authority = issuer;
				options.RequireHttpsMetadata = requireHttpsMetadata;
				options.ClientId = clientId;
				options.ClientSecret = clientSecret;
				options.ResponseType = OpenIdConnectResponseType.Code;
				options.UsePkce = true;
				options.SaveTokens = true;
				options.GetClaimsFromUserInfoEndpoint = true;
				options.Scope.Clear();
				options.Scope.Add("openid");
				options.Scope.Add("profile");
				options.Scope.Add("email");
				options.Events = new OpenIdConnectEvents
				{
					OnRedirectToIdentityProvider = context =>
					{
						if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
						{
							context.Response.StatusCode = StatusCodes.Status401Unauthorized;
							context.HandleResponse();
						}
						return System.Threading.Tasks.Task.CompletedTask;
					},
					OnRedirectToIdentityProviderForSignOut = context =>
					{
						if (string.IsNullOrEmpty(context.ProtocolMessage.IssuerAddress))
						{
							context.Response.Redirect(context.Properties?.RedirectUri ?? "/");
							context.HandleResponse();
						}
						return System.Threading.Tasks.Task.CompletedTask;
					},
					//Runs after the ID token and UserInfo claims are both validated and merged
					OnTicketReceived = context =>
					{
						context.Principal = MapToErpPrincipal(context.Principal, ErpAuthenticationDefaults.SessionScheme);
						if (context.Principal == null)
						{
							context.Response.Redirect(SsoFailedUrl(context.ReturnUri));
							context.HandleResponse();
						}
						return System.Threading.Tasks.Task.CompletedTask;
					},
					OnRemoteFailure = context =>
					{
						context.Response.Redirect(SsoFailedUrl(context.Properties?.RedirectUri));
						context.HandleResponse();
						return System.Threading.Tasks.Task.CompletedTask;
					}
				};
			})
			.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
			{
				options.Authority = issuer;
				options.RequireHttpsMetadata = requireHttpsMetadata;
				options.Audience = clientId;
				options.TokenValidationParameters.ValidateIssuer = true;
				options.TokenValidationParameters.ValidateAudience = true;
				options.TokenValidationParameters.ValidateLifetime = true;
				options.TokenValidationParameters.ValidateIssuerSigningKey = true;
				options.Events = new JwtBearerEvents
				{
					OnTokenValidated = context =>
					{
						//ID tokens carry the nonce of the browser sign-in; only access tokens are API credentials
						if (context.Principal.HasClaim(c => c.Type == "nonce"))
						{
							context.Fail("ID tokens are not accepted as API credentials.");
							return System.Threading.Tasks.Task.CompletedTask;
						}

						context.Principal = MapToErpPrincipal(context.Principal, JwtBearerDefaults.AuthenticationScheme);
						if (context.Principal == null)
							context.Fail("No enabled ERP user matches the access token subject.");
						return System.Threading.Tasks.Task.CompletedTask;
					}
				};
			})
			.AddPolicyScheme(ErpAuthenticationDefaults.AuthenticationScheme, ErpAuthenticationDefaults.AuthenticationScheme, options =>
			{
				options.ForwardDefaultSelector = context =>
				{
					string authorization = context.Request.Headers[HeaderNames.Authorization];
					if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
						return JwtBearerDefaults.AuthenticationScheme;

					return ErpAuthenticationDefaults.SessionScheme;
				};
			});
		}

		//Maps the validated token claims to the matching ERP user, so AuthService.GetUser keeps resolving identity by user id
		private static ClaimsPrincipal MapToErpPrincipal(ClaimsPrincipal validatedPrincipal, string authenticationType)
		{
			string email = (validatedPrincipal?.FindFirst(ClaimTypes.Email) ?? validatedPrincipal?.FindFirst("email"))?.Value;
			if (string.IsNullOrWhiteSpace(email))
				return null;

			string emailVerified = validatedPrincipal.FindFirst("email_verified")?.Value;
			if (emailVerified != null && !string.Equals(emailVerified, "true", StringComparison.OrdinalIgnoreCase))
				return null;

			using (DbContext.CreateContext(ErpSettings.ConnectionString))
			{
				var user = FindUserByEmail(email.Trim());
				if (user == null || !user.Enabled)
					return null;

				var claims = new List<Claim>
				{
					new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
					new Claim(ClaimTypes.Email, user.Email)
				};
				user.Roles.ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role.Name)));

				string subject = (validatedPrincipal.FindFirst("sub") ?? validatedPrincipal.FindFirst(ClaimTypes.NameIdentifier))?.Value;
				if (!string.IsNullOrWhiteSpace(subject))
					claims.Add(new Claim("oidc_sub", subject));

				return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType));
			}
		}

		//Case-insensitive, like the email match of the former password login
		private static ErpUser FindUserByEmail(string email)
		{
			using (SecurityContext.OpenSystemScope())
			{
				string pattern = "^" + System.Text.RegularExpressions.Regex.Replace(email, @"[.^$*+?()\[\]{}|\\]", @"\$&") + "$";
				var result = new EqlCommand("SELECT *, $user_role.* FROM user WHERE email ~* @email",
					new List<EqlParameter> { new EqlParameter("email", pattern) }).Execute();
				var matches = result.Where(rec => string.Equals((string)rec["email"], email, StringComparison.OrdinalIgnoreCase)).ToList();
				var record = matches.Count == 1 ? matches[0] : matches.FirstOrDefault(rec => (string)rec["email"] == email);
				return record?.MapTo<ErpUser>();
			}
		}

		private static string SsoFailedUrl(string returnUrl)
		{
			if (string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith("/") || returnUrl.StartsWith("//") || returnUrl.StartsWith("/\\"))
				return "/login?error=sso_failed";
			return "/login?error=sso_failed&returnUrl=" + Uri.EscapeDataString(returnUrl);
		}

		private static string RequiredEnv(string name)
		{
			string value = Environment.GetEnvironmentVariable(name);
			if (string.IsNullOrWhiteSpace(value))
				throw new InvalidOperationException($"Environment variable '{name}' is required for OIDC authentication.");
			return value;
		}
	}
}
