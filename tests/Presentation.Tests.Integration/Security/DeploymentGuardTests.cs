namespace CleanMinimalApi.Presentation.Tests.Integration.Security;

using System.Net;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

public class DeploymentGuardTests
{
    [Theory]
    [InlineData("Production")]
    [InlineData("uat")]
    public void DeployedEnvironment_WithoutAuthentication_ShouldNotStart(string environment)
    {
        // Arrange
        using var application = new MinimalApiApplication(environment);

        // Act
        var exception = Should.Throw<InvalidOperationException>(application.CreateClient);

        // Assert
        exception.Message.ShouldContain($"'{environment}' environment has no authentication");
        exception.Message.ShouldContain("Authentication:AllowAnonymous");
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("docker")]
    public async Task LocalEnvironment_WithoutAuthentication_ShouldStart(string environment)
    {
        // Arrange
        using var application = new MinimalApiApplication(environment);
        using var client = application.CreateClient();

        // Act
        using var response = await client.GetAsync(new Uri("/health/live", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeployedEnvironment_WithAllowAnonymous_ShouldStart()
    {
        // Arrange
        using var application = new MinimalApiApplication("Production", new Dictionary<string, string?> { ["Authentication:AllowAnonymous"] = "true" });
        using var client = application.CreateClient();

        // Act
        using var response = await client.GetAsync(new Uri("/health/live", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
#if includeAuth

    [Fact]
    public async Task DeployedEnvironment_WithAuthority_ShouldStart()
    {
        // Arrange
        using var application = new MinimalApiApplication("Production", new Dictionary<string, string?>
        {
            ["Authentication:Authority"] = "https://login.example.com",
            ["Authentication:Audience"] = "https://api.example.com"
        });
        using var client = application.CreateClient();

        // Act
        using var response = await client.GetAsync(new Uri("/health/live", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public void AnyEnvironment_WithAuthorityButNoAudience_ShouldNotStart(string environment)
    {
        // Arrange
        using var application = new MinimalApiApplication(environment, new Dictionary<string, string?>
        {
            ["Authentication:Authority"] = "https://login.example.com",
            ["Authentication:Audience"] = string.Empty
        });

        // Act
        var exception = Should.Throw<InvalidOperationException>(application.CreateClient);

        // Assert
        exception.Message.ShouldContain("Authentication:Authority is set without Authentication:Audience");
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("docker")]
    public void EnvironmentOtherThanDevelopment_WithDevelopmentTokens_ShouldNotStart(string environment)
    {
        // Arrange
        using var application = new MinimalApiApplication(environment, new Dictionary<string, string?>
        {
            ["Authentication:Authority"] = "https://login.example.com",
            ["Authentication:Schemes:Bearer:ValidIssuer"] = "dotnet-user-jwts"
        });

        // Act
        var exception = Should.Throw<InvalidOperationException>(application.CreateClient);

        // Assert
        exception.Message.ShouldContain("development tokens");
        exception.Message.ShouldContain($"'{environment}' environment");
    }

    [Theory]
    [InlineData("http://login.example.com")]
    [InlineData("login.example.com")]
    public void AnyEnvironment_WithAuthorityThatIsNotHttps_ShouldNotStart(string authority)
    {
        // Arrange
        using var application = new MinimalApiApplication(settings: new Dictionary<string, string?> { ["Authentication:Authority"] = authority });

        // Act
        var exception = Should.Throw<InvalidOperationException>(application.CreateClient);

        // Assert
        exception.Message.ShouldContain("Authentication:Authority must be an absolute https URL");
    }
#endif
}
