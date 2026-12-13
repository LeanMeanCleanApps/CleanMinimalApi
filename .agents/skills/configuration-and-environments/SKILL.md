---
name: configuration-and-environments
description: "Use when adding a setting, connection string or environment variable, or changing how appsettings files and environments layer."
metadata:
  scope: shared
---

# Configuration and environments

## The rule

<!--#if (templateKey == "lambda") -->
This function has no appsettings files or environments. Its startup builds configuration from environment variables alone, so the same keys are set as `ConnectionStrings__MovieReviews` and `Database__SeedSampleData`, and the defaults live in `Startup`.
<!--#else -->
Settings come from `appsettings.json`, then `appsettings.<environment>.json`, then environment variables (`Section__Key`). The base file holds safe defaults for anywhere; the environment files hold what's only true for that environment.
<!--#endif -->

<!--#if (templateKey != "lambda") -->
| Environment | Set by | Used for |
| --- | --- | --- |
| `Development` | `launchSettings.json` (`DOTNET_ENVIRONMENT=Development`) | `dotnet run` on a developer machine: console logs, sample data on |
| `docker` | `docker-compose.yml` | `docker compose up`: telemetry over OTLP through the collector to the Aspire dashboard, database in `/app/data`, sample data on |
| anything else | the host, or `Production`, the image's default | Real deployments: base settings only, sample data off, HSTS on. The app refuses to start here without authentication unless `Authentication:AllowAnonymous` is true (`security-defaults`) |
<!--#endif -->

Settings that exist today:

| Key | Meaning |
| --- | --- |
| `ConnectionStrings:MovieReviews` | SQLite connection string. `Data Source=Name;Mode=Memory;Cache=Shared` keeps everything in memory. |
| `Database:SeedSampleData` | Seed sample data into an empty database (`sample-data`). |
<!--#if (templateKey == "mcp") -->
| `Authentication:Authority`, `Authentication:Audience` | Only in a solution created with `--include-auth`: turn on token authentication (`optional-token-auth`). |
| `Authentication:Scopes` | Only with `--include-auth`: the scopes published in the protected resource metadata, starting with the `reviews.write` scope the write tools need. |
<!--#elseif (templateKey != "lambda") -->
| `Authentication:Authority`, `Authentication:Audience` | Only in a solution created with `--include-auth`: turn on token authentication (`optional-token-auth`). |
<!--#endif -->
<!--#if (templateKey != "lambda") -->
| `Authentication:AllowAnonymous` | Let a deployed environment run without authentication on purpose (`security-defaults`). Off by default. |
| `RateLimiting:PermitLimit`, `RateLimiting:Window` | Only in a solution created with `--include-rate-limiting`: requests each client IP address may make in each window. `0`, the default, leaves the limiter off (`security-defaults`). |
<!--#endif -->
| `Serilog:*` | Logging (`logging-and-telemetry`). |

## Steps

1. Put the safe default in `appsettings.json`. If the default is "off" or empty, still write the key so people can find it.
2. Override it only in the environment files that need a different value.
3. Read a single value with `configuration.GetValue<T>("Section:Key")`; read a group into a settings class with a `SectionName` constant and a `FromConfiguration(IConfiguration)` method, like `AuthenticationSettings` in a solution with authentication.
4. Document the key in `docs/RUN.md` if someone running the app might change it.
5. Tests override settings in memory (`testing`), never by editing the JSON.

## Don't

- Put secrets, passwords or tokens in any `appsettings*.json` file. Use environment variables or user secrets.
- Check `IsDevelopment()` or `IsEnvironment("docker")` for behaviour that should be a setting. Add a setting instead.
- Read `Environment.GetEnvironmentVariable` directly. Go through `IConfiguration`.

## Check

``` bash
dotnet test
```
