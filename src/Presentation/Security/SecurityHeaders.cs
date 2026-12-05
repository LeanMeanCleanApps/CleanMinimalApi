namespace CleanMinimalApi.Presentation.Security;

using Microsoft.AspNetCore.Builder;

/// <summary>
/// The response headers every response carries, errors included. No Content-Security-Policy, so the browser tools keep
/// working.
/// </summary>
public static class SecurityHeaders
{
    /// <summary>
    /// Adds <c>X-Content-Type-Options: nosniff</c>, <c>X-Frame-Options: DENY</c> and <c>Referrer-Policy: no-referrer</c>
    /// to every response.
    /// </summary>
    /// <param name="app">The application to add the headers to.</param>
    /// <returns>The application, for chaining.</returns>
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            // Set as the response starts, because the exception handler clears headers set earlier.
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.XContentTypeOptions = "nosniff";
                headers.XFrameOptions = "DENY";
                headers["Referrer-Policy"] = "no-referrer";
                return Task.CompletedTask;
            });

            await next(context);
        });
    }
}
