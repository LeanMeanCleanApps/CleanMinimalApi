namespace CleanMinimalApi.Presentation.Tests.Integration.RateLimiting;

using System.Net;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

public class RateLimitingTests
{
    private static readonly Dictionary<string, string?> TwoPerMinute = new()
    {
        ["RateLimiting:PermitLimit"] = "2",
        ["RateLimiting:Window"] = "00:01:00"
    };

    [Fact]
    public async Task Request_OverTheLimit_ShouldReturn_TooManyRequestsWithRetryAfter()
    {
        // Arrange
        using var application = new MinimalApiApplication(settings: TwoPerMinute);
        using var client = application.CreateClient();
        var path = new Uri("/not-a-real-path", UriKind.Relative);

        // Act
        using var first = await client.GetAsync(path);
        using var second = await client.GetAsync(path);
        using var third = await client.GetAsync(path);

        // Assert
        first.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
        second.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
        third.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        _ = third.Headers.RetryAfter.ShouldNotBeNull();
    }

    [Fact]
    public async Task Health_OverTheLimit_ShouldReturn_Healthy()
    {
        // Arrange
        using var application = new MinimalApiApplication(settings: TwoPerMinute);
        using var client = application.CreateClient();

        for (var i = 0; i < 3; i++)
        {
            using var _ = await client.GetAsync(new Uri("/not-a-real-path", UriKind.Relative));
        }

        // Act
        using var response = await client.GetAsync(new Uri("/health/live", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Request_WithoutALimit_ShouldNotReturn_TooManyRequests()
    {
        // Arrange
        using var application = new MinimalApiApplication();
        using var client = application.CreateClient();
        var statusCodes = new List<HttpStatusCode>();

        // Act
        for (var i = 0; i < 5; i++)
        {
            using var response = await client.GetAsync(new Uri("/not-a-real-path", UriKind.Relative));
            statusCodes.Add(response.StatusCode);
        }

        // Assert
        statusCodes.ShouldNotContain(HttpStatusCode.TooManyRequests);
    }
}
