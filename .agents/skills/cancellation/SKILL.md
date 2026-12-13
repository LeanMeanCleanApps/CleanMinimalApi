---
name: cancellation
description: "Use when writing any async method, so the caller's cancellation token reaches every handler, repository and EF Core call."
metadata:
  scope: shared
---

# Cancellation

## The rule

Every async call that can be cancelled is given the token of the request that started it, all the way down to the database. When a caller goes away, the work stops.

| Layer | Where the token comes from |
| --- | --- |
<!--#if (lambda) -->
| Presentation | The framework: an endpoint or tool parameter, `HttpContext.RequestAborted`, or (in Lambda) a source built from `context.RemainingTime` |
<!--#else -->
| Presentation | The framework: an endpoint or tool parameter, or `HttpContext.RequestAborted` |
<!--#endif -->
| Application | `Handle(request, cancellationToken)` |
| Infrastructure | The last parameter of every repository method, passed to every EF Core `...Async` call |

## Steps

1. Add `CancellationToken cancellationToken` as the last parameter of any new async method.
2. Pass it to `sender.Send(request, cancellationToken)`, to every repository call, and to every EF Core method (`ToListAsync`, `CountAsync`, `ExecuteUpdateAsync`, `SaveChangesAsync`).
3. In tests, create a real token and assert it's the one that reached the mock (`testing`).

## Example

Pattern first: a handler takes the token as its last parameter and hands it to every call it makes. Sample: `tests/Application.Tests.Unit/Reviews/Commands/UpdateReview/UpdateReviewHandlerTests.cs` creates a `CancellationTokenSource` and checks the repository received that exact token. The paths here are in the sample movies, authors and reviews. Once you've replaced those with your own, copy the nearest file of yours that does the same job.

## Don't

- Use `CancellationToken.None` or `default` outside tests.
- Leave the token out of one call in a chain. Every hop needs it.
- Make the token optional (`= default`) on an interface method.

## Check

``` bash
dotnet build
dotnet test
```
