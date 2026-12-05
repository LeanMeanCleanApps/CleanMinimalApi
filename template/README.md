# CleanMinimalApi

Built on .NET 10 with Clean Architecture: `Application` owns the domain rules and use cases, `Infrastructure` owns Entity Framework Core and data access, and `Presentation` is the entry point.

## Build and test

```bash
dotnet build
dotnet test
```

## Run locally

```bash
docker compose up -d --build
```

See [docs/RUN.md](docs/RUN.md) for the ports, the database and its migrations, the Aspire dashboard and the tests.

## Template updates

`.lmca.json` records the template release and options this solution was made with. When a new release comes out, the [upgrade guide](https://leanmeanclean.dev/minimalapi/guides/upgrade/) uses it to show you exactly what changed, so you can bring in the parts you want. Leave it be; the upgrade updates it for you.

## Docs and coding agents

- [AGENTS.md](AGENTS.md): architecture rules, project map and the skills in `.agents/skills/` for coding agents.
- [Template documentation](https://leanmeanclean.dev/minimalapi/): guides, reference pages and design decisions.
