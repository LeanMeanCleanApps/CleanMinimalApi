namespace CleanMinimalApi.Presentation.RateLimiting;

using Microsoft.Extensions.Configuration;

/// <summary>
/// The built-in rate limiter's settings: a fixed window per client IP address. Leave <see cref="PermitLimit"/> at 0 to
/// switch it off, which is the default.
/// </summary>
public class RateLimitingSettings
{
    public const string SectionName = "RateLimiting";

    /// <summary>How many requests one client IP address may make in each window. 0 switches the limiter off.</summary>
    public int PermitLimit { get; init; }

    /// <summary>How long each window lasts. One minute unless set.</summary>
    public TimeSpan Window { get; init; } = TimeSpan.FromMinutes(1);

    public bool Enabled => this.PermitLimit > 0 && this.Window > TimeSpan.Zero;

    public static RateLimitingSettings FromConfiguration(IConfiguration configuration)
    {
        return configuration.GetSection(SectionName).Get<RateLimitingSettings>() ?? new RateLimitingSettings();
    }
}
