namespace CleanMinimalApi.Presentation.Authentication;

using System.Security.Claims;

/// <summary>
/// The authorization policies an endpoint can ask for on top of a valid token. Each policy is named after the
/// scope the token must carry to pass it.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>
    /// Needed to create, change or delete a review. Reading needs a valid token and no scope.
    /// </summary>
    public const string WriteReviews = "reviews.write";

    /// <summary>
    /// Whether the token grants a scope. Authorization servers send scopes in different shapes, so this reads all
    /// three: one "scope" claim with the scopes separated by spaces, one "scope" claim per scope as
    /// dotnet user-jwts writes them, and the "scp" claim Microsoft Entra ID uses.
    /// </summary>
    public static bool HasScope(this ClaimsPrincipal user, string scope)
    {
        return user.FindAll("scope")
            .Concat(user.FindAll("scp"))
            .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Contains(scope, StringComparer.Ordinal);
    }
}
