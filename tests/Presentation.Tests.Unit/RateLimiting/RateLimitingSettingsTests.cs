namespace CleanMinimalApi.Presentation.Tests.Unit.RateLimiting;

using Microsoft.Extensions.Configuration;
using Presentation.RateLimiting;
using Shouldly;
using Xunit;

public class RateLimitingSettingsTests
{
    [Fact]
    public void FromConfiguration_ShouldReturn_DisabledSettings_WhenSectionIsMissing()
    {
        // Arrange
        var configuration = new ConfigurationBuilder().Build();

        // Act
        var result = RateLimitingSettings.FromConfiguration(configuration);

        // Assert
        result.Enabled.ShouldBeFalse();
        result.Window.ShouldBe(TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void FromConfiguration_ShouldReturn_EnabledSettings_WhenPermitLimitIsSet()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RateLimiting:PermitLimit"] = "100",
                ["RateLimiting:Window"] = "00:00:10"
            })
            .Build();

        // Act
        var result = RateLimitingSettings.FromConfiguration(configuration);

        // Assert
        result.Enabled.ShouldBeTrue();
        result.PermitLimit.ShouldBe(100);
        result.Window.ShouldBe(TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void FromConfiguration_ShouldReturn_DisabledSettings_WhenWindowIsZero()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RateLimiting:PermitLimit"] = "100",
                ["RateLimiting:Window"] = "00:00:00"
            })
            .Build();

        // Act
        var result = RateLimitingSettings.FromConfiguration(configuration);

        // Assert
        result.Enabled.ShouldBeFalse();
    }
}
