namespace CleanMinimalApi.Presentation.Tests.Integration.Security;

using System.Threading.Tasks;
using Shouldly;
using Xunit;

public class SecurityHeadersTests : IDisposable
{
    private readonly MinimalApiApplication application = new();

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/not-a-real-path")]
    public async Task Response_ShouldCarry_SecurityHeaders(string path)
    {
        // Arrange
        using var client = this.application.CreateClient();

        // Act
        using var response = await client.GetAsync(path);

        // Assert
        response.Headers.GetValues("X-Content-Type-Options").ShouldBe(["nosniff"]);
        response.Headers.GetValues("X-Frame-Options").ShouldBe(["DENY"]);
        response.Headers.GetValues("Referrer-Policy").ShouldBe(["no-referrer"]);
    }

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            this.application.Dispose();
        }
    }
}
