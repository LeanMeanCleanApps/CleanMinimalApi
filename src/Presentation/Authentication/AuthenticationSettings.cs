namespace CleanMinimalApi.Presentation.Authentication;

using Microsoft.Extensions.Configuration;

/// <summary>
/// JWT bearer settings for protecting the API. Leave the authority empty to run the API without authentication.
/// </summary>
public class AuthenticationSettings
{
    public const string SectionName = "Authentication";

    /// <summary>The OAuth authorization server that issues access tokens, such as https://login.example.com.</summary>
    public string? Authority { get; init; }

    /// <summary>The audience access tokens must be issued for. This is usually the API's own URL.</summary>
    public string? Audience { get; init; }

    /// <summary>
    /// The issuer <c>dotnet user-jwts</c> writes to <c>appsettings.Development.json</c>, read from
    /// <c>Authentication:Schemes:Bearer:ValidIssuer</c>. When it's set, the app accepts the tokens that tool creates.
    /// </summary>
    public string? DevelopmentTokenIssuer { get; private set; }

    /// <summary>Whether requests need a token: true when an authority or <c>dotnet user-jwts</c> is set up.</summary>
    public bool Enabled => !string.IsNullOrWhiteSpace(this.Authority) || this.UsesDevelopmentTokens;

    /// <summary>
    /// Whether the tokens come from <c>dotnet user-jwts</c>. They win over the authority, so running the tool switches
    /// a <c>dotnet run</c> to them and clearing it switches back.
    /// </summary>
    public bool UsesDevelopmentTokens => !string.IsNullOrWhiteSpace(this.DevelopmentTokenIssuer);

    /// <summary>Whether a real authorization server issues the tokens.</summary>
    public bool HasAuthority => !string.IsNullOrWhiteSpace(this.Authority) && !this.UsesDevelopmentTokens;

    public static AuthenticationSettings FromConfiguration(IConfiguration configuration)
    {
        var settings = configuration.GetSection(SectionName).Get<AuthenticationSettings>() ?? new AuthenticationSettings();
        settings.DevelopmentTokenIssuer = configuration[$"{SectionName}:Schemes:Bearer:ValidIssuer"];

        return settings;
    }
}
