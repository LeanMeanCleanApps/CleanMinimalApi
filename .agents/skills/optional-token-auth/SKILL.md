---
name: optional-token-auth
description: How optional JWT bearer authentication works - left out unless the solution was created with --include-auth, every endpoint asks for authorization, the scope a write needs, the few that stay anonymous, and how to add it later. Use when protecting a new endpoint, asking for a scope, making one public, adding authentication to a solution without it, or changing authentication settings.
metadata:
  scope: shared
---

# Optional token authentication

## The rule

Authentication is a choice made when the solution is created. With `--include-auth`, `--authority` and `--audience`, every request needs a valid JWT bearer token from that authority (an OAuth access token in the MCP server), and those options fill in `Authentication:Authority` and `Authentication:Audience`. Without `--include-auth` there's no authentication code at all: no settings, no package, no policy and nothing asking for authorization. If `AuthenticationSettings` isn't in the solution, it was created without `--include-auth`; see "Adding it later".

With `--include-auth`, endpoints always ask for authorization. An empty `Authentication:Authority` still runs everything open, because the default policy then lets every request through, which is how the tests run unless they set an authority. Only health checks and the API reference (where a template has them) are anonymous. The version endpoint is protected like everything else; telemetry carries `service.version` for anyone who needs to know what's deployed. The Lambda template has no token authentication; API Gateway or the caller's IAM role does that job.

A valid token is enough to read. Creating, changing or deleting a review also needs the `reviews.write` scope, through the `AuthorizationPolicies.WriteReviews` policy in `src/Presentation/Authentication/`. A policy is named after the scope it needs, and `HasScope` finds the scope whether the token carries one `scope` claim with spaces in it, one `scope` claim per scope, or the `scp` claim Microsoft Entra ID sends. A token without the scope is refused: `403` from the REST APIs, an `AUTH_NOT_AUTHORIZED` error in GraphQL, and in the MCP server the two tools that write aren't listed and can't be called. With no authority the policy lets every request through, like the default one.

The scope says a caller may change reviews, not which ones. Anyone with it can change any review, so checking who owns a review is yours to add once your data has owners.

Settings are read through `AuthenticationSettings.FromConfiguration`. `Enabled` is true when the authority isn't empty or `dotnet user-jwts` is set up.

For a token on a developer's machine, `dotnet user-jwts create --project src/Presentation` (add `--scope reviews.write` for one that can write) writes `Authentication:Schemes:Bearer` (issuer and audiences) into `appsettings.Development.json` and the signing key into user secrets. When that issuer is there, `UsesDevelopmentTokens` is true and wins over the authority: the JWT bearer handler gets no authority and reads the issuer, audiences and key from that section by itself. Both files only load in `Development`, and `DeploymentGuard` refuses to start with that issuer set in any other environment, so deployed copies keep using the authority. `DevelopmentTokenTests` sets the same keys in memory and signs a token with them.

Open is only fine on a developer's machine. In the web templates, with or without `--include-auth`, `DeploymentGuard` stops a deployed environment (anything but `Development` and `docker`) starting without authentication unless `Authentication:AllowAnonymous` is `true`, and checks that a set authority is an `https` URL and comes with an audience (`security-defaults`).

## Steps

1. In a solution with authentication, a new endpoint or group gets `.RequireAuthorization()` (or the presentation layer's equivalent). That's the default; don't skip it. Without it there's nothing to call.
2. Anything that changes data also asks for a scope. Use `AuthorizationPolicies.WriteReviews`, or for a new scope add a constant beside it and register its policy next to that one in startup, in both branches, so it stays open with no authority.
3. Only make something anonymous if it has to work without a token: health and the API reference. Say why in a comment.
4. When authentication is on, the template tells clients how to get a token: a bearer scheme in the OpenAPI document where a template has one, and the protected resource metadata in MCP, which lists the scopes in `Authentication:Scopes`.
5. Test both modes: one test with no authority (anonymous works), one with an authority and no token (401). A write gets two more: a token without the scope is refused, and a token with it gets through.

## Adding it later

A solution created without `--include-auth` can have it added by hand. The quickest way to see every line is to create a second solution with the same name and `--include-auth --authority https://login.example.com`, then diff the two. The difference is the authentication package reference in the Presentation project, the `Authentication` folder and its settings section in `appsettings.json`, the authentication regions in startup, the anonymous health checks, the call that asks every endpoint or group for authorization, the scope policy on the review writes, the OpenAPI or MCP metadata that tells clients how to get a token, and the authentication tests. Copy all of it, including the tests, so coverage stays at 95%.

## Don't

- Check `Enabled` inside an endpoint. The policy setup in startup handles both modes.
- Read the `scope` claim inside an endpoint or a handler. Ask for a policy.
- Put a real authority, client id or secret in `appsettings.json`.
- Use `[AllowAnonymous]` to get a test to pass.

## Check

``` bash
dotnet test --filter "FullyQualifiedName~Authentication"
```
