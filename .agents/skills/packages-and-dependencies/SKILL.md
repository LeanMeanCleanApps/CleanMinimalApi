---
name: packages-and-dependencies
description: How NuGet packages are managed with Central Package Management and a monthly update, and which packages are not allowed. Use when adding, updating or removing a package.
metadata:
  scope: shared
---

# Packages and dependencies

## The rule

Versions live in one file, `Directory.Packages.props`, and project files only name the package. Packages are updated once a month, all together in one pull request. If the repository has `.github/dependabot.yml`, Dependabot opens that pull request. If it doesn't, update by hand: `dotnet list package --outdated` lists what's behind. Every package must be free and open source, with no paid or commercial licence tier.

## Steps

1. Look for something already in the solution or in the .NET base libraries first.
2. Check the licence. MIT, Apache 2.0 and BSD are fine. Anything that needs a paid licence for some users is out.
3. Add `<PackageVersion Include="Name" Version="x.y.z" />` to `Directory.Packages.props`, in alphabetical order.
4. Add `<PackageReference Include="Name" />` (no version) to the project that needs it. Analysers and build-only tools get `PrivateAssets` `all`. An analyser every project in `src` needs, like `Microsoft.CodeAnalysis.BannedApiAnalyzers`, is referenced once in `Directory.Build.props` instead.
5. Build and test. The pipeline's dependency review fails on known vulnerabilities and disallowed licences.
<!--#if (false) -->
6. A package used by Application or Infrastructure is shared code; in the template repository it must be added to all five templates.
<!--#endif -->

## A vulnerable package you don't reference

`dotnet restore` fails with NU1901 to NU1904 when any package in the solution has a known vulnerability, including one that another package brings in.

1. Find what brings it in: `dotnet nuget why <project> <package>`.
2. Update that package if a version of it asks for the fixed one.
3. If none does, pin the fixed version. Add its `PackageVersion` to `Directory.Packages.props` with a comment that names the package bringing it in, the advisory, and when the pin can go. Set `CentralPackageTransitivePinningEnabled` to `true` in the same file if it isn't already. No `PackageReference` is needed.
4. Remove the pin once the package that brings it in asks for a fixed version itself.

## Don't

- Put `Version=` on a `PackageReference`.
- Add MediatR, MassTransit (v9 and later), AutoMapper, FluentAssertions (v8 and later), or any other library that moved to a commercial licence. Use `Mediator`, `Riok.Mapperly` and `Shouldly`.
- Add a package to quiet a warning or save a few lines.
- Update one package on its own between the monthly updates unless it fixes a vulnerability.
- Move a package to a newer .NET major than the solution targets. The `Microsoft.*` packages and Serilog's `Serilog.AspNetCore`, `Serilog.Extensions.Hosting` and `Serilog.Settings.Configuration` follow the .NET major, and a newer one brings that major's base libraries in with it.

## Check

``` bash
dotnet restore
dotnet build
dotnet list package --vulnerable
dotnet list package --outdated
```
