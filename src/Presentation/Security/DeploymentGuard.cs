namespace CleanMinimalApi.Presentation.Security;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
#if includeAuth
using Presentation.Authentication;
#endif

/// <summary>
/// Stops a deployed copy starting wide open by accident. <c>Development</c> (<c>dotnet run</c>) and <c>docker</c>
/// (Docker Compose) are a developer's machine; every other environment name counts as deployed.
/// </summary>
public static class DeploymentGuard
{
    /// <summary>The setting that lets a deployed copy run without authentication on purpose.</summary>
    public const string AllowAnonymousKey = "Authentication:AllowAnonymous";

    /// <summary>
    /// Whether the environment is a developer's machine rather than a deployment.
    /// </summary>
    /// <param name="environment">The host's environment.</param>
    /// <returns>True for <c>Development</c> and <c>docker</c>.</returns>
    public static bool IsLocal(IHostEnvironment environment)
    {
        return environment.IsDevelopment() || environment.IsEnvironment("docker");
    }

    /// <summary>
    /// Throws when the app shouldn't start: a deployed environment without authentication, unless
    /// <c>Authentication:AllowAnonymous</c> is true.
    /// </summary>
    /// <param name="environment">The host's environment.</param>
    /// <param name="configuration">The settings to check.</param>
    /// <exception cref="InvalidOperationException">The settings aren't safe to start with.</exception>
    public static void EnsureSafeToStart(IHostEnvironment environment, IConfiguration configuration)
    {
#if includeAuth
        var authentication = AuthenticationSettings.FromConfiguration(configuration);

        // dotnet user-jwts tokens replace the authority, so they're kept to the one environment they're made for.
        if (authentication.UsesDevelopmentTokens && !environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "Authentication:Schemes:Bearer:ValidIssuer is set, which switches the app to dotnet user-jwts development tokens. " +
                $"They're only for the Development environment, so remove it from the '{environment.EnvironmentName}' environment's settings.");
        }

        if (authentication.Enabled)
        {
            if (!string.IsNullOrWhiteSpace(authentication.Authority) &&
                (!Uri.TryCreate(authentication.Authority, UriKind.Absolute, out var authority) || authority.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException(
                    $"Authentication:Authority must be an absolute https URL, such as https://login.example.com, not '{authentication.Authority}'.");
            }

            // An authority's tokens are checked against the audience, so without one every token would be rejected.
            if (authentication.HasAuthority && string.IsNullOrWhiteSpace(authentication.Audience))
            {
                throw new InvalidOperationException(
                    "Authentication:Authority is set without Authentication:Audience, so every token would be rejected. " +
                    "Set Authentication:Audience to the audience your tokens are issued for, usually this app's own URL.");
            }

            return;
        }

#endif
        if (IsLocal(environment) || configuration.GetValue<bool>(AllowAnonymousKey))
        {
            return;
        }

#if includeAuth
        throw new InvalidOperationException(
            $"The '{environment.EnvironmentName}' environment has no authentication, so anyone could call it. Set Authentication:Authority, " +
            $"or set {AllowAnonymousKey} to true to run it open on purpose.");
#else
        throw new InvalidOperationException(
            $"The '{environment.EnvironmentName}' environment has no authentication, so anyone could call it. " +
            $"Set {AllowAnonymousKey} to true to run it open on purpose.");
#endif
    }
}
