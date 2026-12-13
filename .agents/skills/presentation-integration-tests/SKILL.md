---
name: presentation-integration-tests
description: How this Minimal API is tested end to end with WebApplicationFactory - the MinimalApiApplication host, a private database per test class, overriding settings and services, the JSON helper, asserting problem details, and testing with authentication on and off. Use when writing or fixing a test in tests/Presentation.Tests.Integration.
metadata:
  scope: presentation
---

# Presentation integration tests (Minimal API)

## The rule

`tests/Presentation.Tests.Integration` makes real HTTP requests to the whole application in memory. `MinimalApiApplication` (a `WebApplicationFactory<Program>`) starts the app with the `Development` environment, its own shared-cache in-memory SQLite database and the sample data on, so tests never touch a file or each other.

Each test class creates one `MinimalApiApplication` in its constructor and disposes it. The constructor takes three optional arguments:

| Argument | Use it to |
| --- | --- |
| `environment` | Run as another environment, such as `docker` |
| `settings` | Override configuration in memory, such as `Authentication:Authority` |
| `configureServices` | Replace or post-configure services, such as the JWT signing key |

Responses are read with the `Deserialize<T>()` helper in `Extensions/JsonSerializerExtensions.cs`, which uses the API's own JSON options (`json-serialization`).

## Steps

1. Create `<Feature>EndpointTests.cs` in `Endpoints/`, `IDisposable`, with `private readonly MinimalApiApplication application;` created in the constructor and disposed in `Dispose`.
2. In each test, `using var client = this.application.CreateClient();`, then send the request with `using var response = ...`.
3. Assert the status code first, then the body. Read success bodies as the Application entity, failures as `ProblemDetails` or `ValidationProblemDetails`, and check `Errors` or `Detail` exactly.
4. Find the rows you need through the API (list, then pick one with the property you need), not by hard-coded ids. Sample data ids are random.
5. Write one test per documented status code of the endpoint (`test-design`).
6. Authentication, in a solution that has it: tests that need it pass `Authentication:Authority` and `Authentication:Audience` in `settings`, and swap the signing key in `configureServices`. See `Authentication/AuthenticationTests.cs`.

## Example

Pattern first: each test creates a client from the shared application, sends a real request, reads the body with the shared JSON helpers and checks the status code and the body.

The paths below are in the sample movies, authors and reviews. Once you've replaced those with your own, copy the nearest file of yours that does the same job.

| What | Where |
| --- | --- |
| A validation failure returning `400` | `CreateReview_ShouldReturn_ValidationProblem` in `tests/Presentation.Tests.Integration/Endpoints/ReviewEndpointTests.cs` |
| Success, not found and the other status codes | The rest of the tests in `tests/Presentation.Tests.Integration/Endpoints` |
| Settings and a signing key for tests with tokens (only with `--include-auth`) | The `application` field in `tests/Presentation.Tests.Integration/Authentication/AuthenticationTests.cs` |

## Don't

- Share one application across test classes with `IClassFixture`. Each class gets its own database.
- Edit appsettings files for a test. Use `settings`.
- Build your own `JsonSerializerOptions` in a test.
- Assert only the status code when the endpoint returns a body.
- Depend on the order rows come back in unless the endpoint promises one.

## Check

``` bash
dotnet test tests/Presentation.Tests.Integration
```
