namespace CleanMinimalApi.Application.Tests.Unit.Architecture;

using Shouldly;
using Xunit;

public class DependencyRuleTests
{
    [Theory]
    [InlineData("Infrastructure")]
    [InlineData("Presentation")]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.AspNetCore")]
    public void Application_ShouldNotReference_OuterLayersOrFrameworks(string forbidden)
    {
        // Arrange
        var application = typeof(DependencyInjection).Assembly;

        // Act
        var references = application.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty);

        // Assert
        references.ShouldNotContain(
            name => name == forbidden || name.StartsWith(forbidden + ".", StringComparison.Ordinal),
            $"Application depends on {forbidden}. Dependencies point inwards: see the clean-architecture-layers skill.");
    }
}
