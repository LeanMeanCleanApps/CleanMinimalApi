namespace CleanMinimalApi.Presentation.RateLimiting;

using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Adds ASP.NET Core's built-in rate limiter when <c>RateLimiting:PermitLimit</c> is set. Each client IP address gets
/// its own fixed window; a client over its limit gets a 429 with a <c>Retry-After</c> header. Health checks are never
/// limited, so probes keep working when a client is being turned away.
/// </summary>
public static class RateLimitingExtensions
{
    /// <summary>
    /// Registers the limiter, if it's switched on.
    /// </summary>
    /// <param name="services">The services to add the limiter to.</param>
    /// <param name="configuration">The settings to read <c>RateLimiting</c> from.</param>
    /// <returns>The services, for chaining.</returns>
    public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = RateLimitingSettings.FromConfiguration(configuration);

        if (!settings.Enabled)
        {
            return services;
        }

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                context.Request.Path.StartsWithSegments("/health")
                    ? RateLimitPartition.GetNoLimiter("health")
                    : RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions { PermitLimit = settings.PermitLimit, Window = settings.Window }));
            options.OnRejected = (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };
        });
    }

    /// <summary>
    /// Puts the limiter in the pipeline, if it's switched on.
    /// </summary>
    /// <param name="app">The application to add the limiter to.</param>
    /// <param name="configuration">The settings to read <c>RateLimiting</c> from.</param>
    /// <returns>The application, for chaining.</returns>
    public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder app, IConfiguration configuration)
    {
        return RateLimitingSettings.FromConfiguration(configuration).Enabled ? app.UseRateLimiter() : app;
    }
}
