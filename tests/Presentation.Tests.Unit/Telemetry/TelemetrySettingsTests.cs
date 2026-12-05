namespace CleanMinimalApi.Presentation.Tests.Unit.Telemetry;

using Application.Versions.Entities;
using Microsoft.Extensions.Configuration;
using Presentation.Telemetry;
using Shouldly;
using Xunit;

public class TelemetrySettingsTests
{
    [Fact]
    public void FromConfiguration_ShouldReturn_DisabledDefaults_WhenNothingIsSet()
    {
        // Arrange
        var configuration = new ConfigurationBuilder().Build();
        var version = new VersionInfo { FileVersion = "1.2.3.0", InformationalVersion = "1.2.3+e30eba8" };

        // Act
        var result = TelemetrySettings.FromConfiguration(configuration, "Development", version);

        // Assert
        result.Enabled.ShouldBeFalse();
        result.ServiceName.ShouldBe(TelemetrySettings.DefaultServiceName);
        result.ServiceVersion.ShouldBe("1.2.3+e30eba8");
        result.EnvironmentName.ShouldBe("Development");
    }

    [Fact]
    public void FromConfiguration_ShouldReturn_EnabledSettings_WhenEndpointIsSet()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["OTEL_EXPORTER_OTLP_ENDPOINT"] = "http://aspire-dashboard:18889",
                ["OTEL_SERVICE_NAME"] = "movie-reviews"
            })
            .Build();

        // Act
        var result = TelemetrySettings.FromConfiguration(configuration, "docker", new VersionInfo { FileVersion = "1.2.3.0", InformationalVersion = "1.2.3" });

        // Assert
        result.Enabled.ShouldBeTrue();
        result.OtlpEndpoint.ShouldBe("http://aspire-dashboard:18889");
        result.ResourceAttributes["service.name"].ShouldBe("movie-reviews");
        result.ResourceAttributes["service.version"].ShouldBe("1.2.3");
        result.ResourceAttributes["deployment.environment.name"].ShouldBe("docker");
    }

    [Fact]
    public void FromConfiguration_ShouldReturn_UnknownVersion_WhenVersionIsEmpty()
    {
        // Arrange
        var configuration = new ConfigurationBuilder().Build();
        var version = VersionInfo.FromAssembly(null);

        // Act
        var result = TelemetrySettings.FromConfiguration(configuration, "Development", version);

        // Assert
        result.ServiceVersion.ShouldBe("unknown");
    }
}
