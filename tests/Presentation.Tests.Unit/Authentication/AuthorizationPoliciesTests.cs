namespace CleanMinimalApi.Presentation.Tests.Unit.Authentication;

using System.Security.Claims;
using Presentation.Authentication;
using Shouldly;
using Xunit;

public class AuthorizationPoliciesTests
{
    [Theory]
    [InlineData("scope", "reviews.write")]
    [InlineData("scope", "openid reviews.write profile")]
    [InlineData("scp", "reviews.write")]
    [InlineData("scp", "reviews.read reviews.write")]
    public void HasScope_ShouldBeTrue_WhenClaimHoldsScope(string type, string value)
    {
        // Arrange
        var user = CreateUser(new Claim(type, value));

        // Act
        var result = user.HasScope(AuthorizationPolicies.WriteReviews);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void HasScope_ShouldBeTrue_WhenOneOfSeveralClaimsHoldsScope()
    {
        // Arrange
        var user = CreateUser(new Claim("scope", "openid"), new Claim("scope", "reviews.write"));

        // Act
        var result = user.HasScope(AuthorizationPolicies.WriteReviews);

        // Assert
        result.ShouldBeTrue();
    }

    [Theory]
    [InlineData("scope", "reviews.read")]
    [InlineData("scope", "reviews.writer")]
    [InlineData("scope", "Reviews.Write")]
    [InlineData("scope", "")]
    [InlineData("roles", "reviews.write")]
    public void HasScope_ShouldBeFalse_WhenNoClaimHoldsScope(string type, string value)
    {
        // Arrange
        var user = CreateUser(new Claim(type, value));

        // Act
        var result = user.HasScope(AuthorizationPolicies.WriteReviews);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasScope_ShouldBeFalse_WhenUserHasNoClaims()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var result = user.HasScope(AuthorizationPolicies.WriteReviews);

        // Assert
        result.ShouldBeFalse();
    }

    private static ClaimsPrincipal CreateUser(params Claim[] claims)
    {
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }
}
