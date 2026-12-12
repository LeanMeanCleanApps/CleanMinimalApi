---
name: ci-pipeline
description: The Build Pipeline workflow - its jobs, the six required checks, which of them a change runs, the Summary comment, the monthly schedules, and how to fix a failing check without weakening it. Use when a check fails, when changing .github/workflows, or when explaining what CI does.
metadata:
  scope: repository
---

# CI pipeline

## The rule

One workflow, `.github/workflows/build-pipeline.yml`, runs on every pull request, every push to `main`, two monthly schedules and on demand. Jobs run as a chain, and these six are required checks:

| Check | What it does | Fails when |
| --- | --- | --- |
| Build | `dotnet format --verify-no-changes`, `docker build` of the runtime image, `dotnet pack` of the template, the report action's own tests | Style, a warning, a build error, or a template package over 1 MB |
| Test | Runs every test project inside the Dockerfile's `test` stage, reports results and coverage, then installs the packed template, generates a solution (its restore post action restores the `.slnx`), checks its format, tests it and checks it has `.github/workflows/ci.yml`, then does the same with `--include-auth` where the template has it | A failing test, coverage under 95%, or a template that doesn't generate, format and pass |
| Static Analysis (actions, csharp) | CodeQL `security-and-quality` on the workflows and the C#, which it builds first | A finding of medium severity or higher |
| Dependency Review | New or updated packages on a pull request | A high or critical vulnerability, or a licence other than MIT, Apache-2.0 or BSD |
| Container Scan | Starts the image and calls it, then Trivy scans the image and the Dockerfile and compose config | The smoke test fails, or a fixable high or critical finding |
| Summary | Posts one comment on the pull request with a row per check, built by `.github/actions/pipeline-report` | Any check above failed |

After those, Release Check and Publish only run on the monthly release (`releases`).

A first job, Changes, sorts the files a pull request or push touched with `dorny/paths-filter`, and each job runs only when the change needs it:

| A change that touches | Runs |
| --- | --- |
| Anything not listed below: `src/`, `tests/`, the build files, `Dockerfile`, `.template.config/`, `.github/workflows/`, `.github/actions/` | Everything |
| Only package content: `.agents/`, `AGENTS.md`, `CLAUDE.md`, `template/`, `docs/`, `NUGET.md`, `LICENSE.md`, `icon.png` | Build packs the template, Test verifies it, and Static Analysis |
| Only repository documents: `README.md`, the community files, the issue forms and the settings files in `.github/` | Static Analysis |

The Summary always runs, and shows a job the change didn't need as not run. A skipped job counts as passed for its required check. Scheduled and manual runs run everything. Static Analysis scans the workflows and the C# on every run, because the code scanning rule on `main` expects CodeQL results for both and fails a pull request that skipped either. The two lists in the Changes job name what's safe to skip, so a file nobody listed counts as code.

Static Analysis builds the C# before CodeQL reads it. Without a build, CodeQL can't see the code inside a template's `#if` blocks, so where the authorization sits in one it reports the endpoints as open. A build also scans what source generators write into `obj`, and CodeQL can't leave a path out of a C# scan, so the Filter Generated Code step removes those results before they're uploaded.

Actions from GitHub (`actions/*` and `github/*`) are referenced by their major version tag. Actions from anyone else are pinned to a commit SHA with the version in a comment beside it, because the CodeQL scan of the workflows reports an unpinned third-party action. Dependabot keeps both up to date.

A copy made with GitHub's "Use this template" gets this workflow with no secrets or setup. Outside the LeanMeanCleanApps organisation it runs only the format check, build and tests: Static Analysis, Dependency Review, Container Scan, the template's pack and verify steps, Release Check and Publish all check `github.repository_owner` and skip, and the Summary shows them as not run. Skipped jobs count as passed for required checks, so a private copy goes green without Advanced Security. A solution made with `dotnet new` gets the much smaller `template/ci.yml` as `.github/workflows/ci.yml` instead. `ci-for-your-solution` covers both. Keep any new job that needs Advanced Security, a secret or the template folders behind the same owner check.

## Steps

1. Read the Summary comment first; it names the unhappy check and links to its details.
2. Reproduce locally where you can (every command finds the `.slnx` in the root on its own): `dotnet format --verify-no-changes`, `dotnet build`, `dotnet test`, the coverage command in `coverage`, `docker build . --target run`.
3. Fix the cause in the code. For security findings, see `security-findings`.
4. Changing the workflow itself: keep each tool as an off-the-shelf action (`.github/actions/pipeline-report` is the only one of our own), keep the job names (they're the required check names), and keep everything working in someone else's copy of the template with no secrets or setup. A new job needs `changes` in its `needs` and a condition on `needs.changes.outputs.code` or `package`, written as `!= 'false'` so an empty output means run.

## Don't

- Skip, disable or mark a test as skipped to get green.
- Lower `COVERAGE_THRESHOLD`, raise `TEMPLATE_MAX_SIZE`, or relax a severity to pass.
- Rename a job without updating the repository's required checks.
- Add a pattern to the Filter Generated Code step to hide a finding. It only ever names `obj`, which holds no code we wrote.
- Add a path to the lists in the Changes job to get a failing job skipped. A path only goes there when nothing the skipped jobs check can read it.
- Add a step that needs an account, a paid service or a secret to pass on a fresh copy.
- Push an empty commit to re-run CI. Re-run the job from the Actions page.

## Check

Every required check is green on the pull request, and the Summary comment shows no red rows.
