---
name: paging
description: "Use when adding or changing anything that returns a list: offset, limit, totalCount, Page of T, its limits and stable ordering."
metadata:
  scope: shared
---

# Paging

## The rule

Every list is paged with an offset and a limit, and no endpoint returns an unbounded list. A repository is asked for a `PageRequest(Offset, Limit)` and returns a `Page<T>(Items, Offset, Limit, TotalCount)`, both from `src/Application/Common/Paging/`. Application owns that contract; Infrastructure turns it into `Skip` and `Take`, and each presentation maps it to and from its own wire shape. The default limit is `Paging.DefaultLimit` (10) and the maximum is `Paging.MaxLimit` (50). To get the next page, a caller adds the limit to the offset.

Lists return summaries (`MovieSummary`, `AuthorSummary`) worked out in SQL, not full entities with their children. A by-id query returns the full entity with all its children. That is a deliberate limit of the sample data model: when a parent can have many children, return its summary and page the children through their own list query instead.

When one response holds a page of parents and each one needs its children, ask for the children of the whole page in one trip with `GetReviewsForMoviesQuery` or `GetReviewsForAuthorsQuery`. They take at most `Paging.MaxLimit` ids, which is one page, and return an entry for every id.
<!--#if (templateKey == "graphql") -->
The DataLoaders use them.
<!--#elseif (templateKey == "mcp") -->
The tools use them for `includeReviews`.
<!--#else -->
Nothing calls them yet, because lists return summaries and a by-id query loads its children with the parent. Use them when a response needs the children of a whole page.
<!--#endif -->

## Steps

1. Give the query `Offset` (default 0) and `Limit` (default `Paging.DefaultLimit`) properties, plus an optional `Query` search term if the list can be searched.
2. Validate them with `ValidOffset()`, `ValidLimit()` and `ValidSearchTerm()` (`validation`).
3. Give the repository method a `PageRequest page` parameter after any filters, and have it return `Page<T>`. Count before you skip and take.
4. Order by something that makes a stable order, ending with the id, so a row never shows up on two pages.
5. The handler passes the page through: `return await repository.GetMovies(request.Query, new PageRequest(request.Offset, request.Limit), cancellationToken);`

## Example

- A paged, searchable query and its validator: `src/Application/Movies/Queries/GetMovies/`.
- The repository side, counting before `Skip` and `Take` and projecting a summary in SQL: `GetMovies` in `src/Infrastructure/Databases/MovieReviews/EntityFrameworkMovieReviewsRepository.cs`.
- The children of a whole page in one trip: `src/Application/Reviews/Queries/GetReviewsForMovies/`.

The paths below are in the sample movies, authors and reviews. Once you've replaced those with your own, copy the nearest file of yours that does the same job.

## Don't

- Add an endpoint or query that returns every row.
- Use cursors or page numbers. Offset and limit everywhere; a presentation layer that needs cursors wraps the offset.
- Return a tuple or a bare list and build the page in the handler.
- Order only by a column that can repeat, such as a title.
- `Include` child collections on a list just to count or average them. Project the numbers in SQL.

## Check

``` bash
dotnet test --filter "FullyQualifiedName~GetMovies|FullyQualifiedName~GetAuthors|FullyQualifiedName~GetReviews"
```
