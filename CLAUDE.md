@AGENTS.md

## Skills index

Claude Code loads skills from `.claude/skills`, and ours live in `.agents/skills` so every tool can share them. This index is how you find them: open `.agents/skills/<name>/SKILL.md` before the task it covers.

| Skill | Use it when you |
| --- | --- |
| `clean-architecture-layers` | Decide where new code belongs |
| `add-a-use-case` | Add a command or query with its handler and validator |
| `mediator` | Add a pipeline behaviour or change how requests are sent |
| `validation` | Add or change validation rules |
| `errors-and-exceptions` | Report not found or invalid input |
| `paging` | Return a list |
| `data-access-ef-core` | Read or write the database |
| `database-migrations` | Change the data model |
| `sample-data` | Change the seed data or test data |
| `mapping-with-mapperly` | Map between database models and entities |
| `cancellation` | Pass a cancellation token anywhere |
| `time-provider` | Need the current date or time |
| `configuration-and-environments` | Add a setting or work with environments |
| `logging-and-telemetry` | Log something, add a span or metric, or change where logs and traces go |
| `health-checks` | Change what liveness or readiness checks |
| `optional-token-auth` | Protect an endpoint or change authentication |
| `xml-docs-and-openapi` | Document a public type, endpoint or model |
| `csharp-house-style` | Write any C# |
| `packages-and-dependencies` | Add, update or remove a package |
| `docker-and-compose` | Change the Dockerfile or compose file |
| `testing` | Write, review or fix any test, or check line coverage |
| `ci-for-your-solution` | Add a check to CI, or move it to another CI system |
| `writing-a-skill` | Add or change a skill, or build a feature with a new pattern |
| `planning-and-handoff` | Start work bigger than one sitting, or stop with work still open |

These are for this Minimal API's presentation layer. The other templates have their own, with the same names where the job is the same:

| Skill | Use it when you |
| --- | --- |
| `expose-a-use-case` | Put a use case on an endpoint |
| `api-conventions` | Choose a route, status code or response shape |
| `json-serialization` | Add a request or response type, or change how JSON looks |
| `openapi-and-scalar` | Change the API description, security scheme or Scalar |
| `presentation-integration-tests` | Write a test that makes a real HTTP request |
| `security-defaults` | Add a response header or other protection, or check what the app does to stay safe |
<!--#if (false) -->

These are for working on the template repository itself, and they aren't included in solutions created with `dotnet new`:

| Skill | Use it when you |
| --- | --- |
| `branches-and-pull-requests` | Name a branch or open a pull request |
| `ci-pipeline` | Read or fix a pipeline check |
| `security-findings` | Deal with a CodeQL, Trivy or dependency finding |
| `docs-and-voice` | Write a README, docs page or release note |
| `template-authoring` | Change `.template.config/` or the package |
| `family-sync` | Carry a shared change to all five templates |
| `releases` | Work with the monthly release |
<!--#endif -->
