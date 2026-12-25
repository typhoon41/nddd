# AGENTS.md

This file provides guidance to agents when working with code in this repository.

## What this is

`GMForce.NDDD`: a zero-dependency NuGet library of Non-Dogmatic Domain-Driven Design building blocks for .NET 11. It
ships abstractions and base classes only: no framework assumptions, no enforced patterns.

NuGet: `https://www.nuget.org/packages/GMForce.NDDD`
Repo: `https://github.com/typhoon41/nddd`

## Commands

```sh
dotnet restore --locked-mode                          # fails when a packages.lock.json is out of date
dotnet build --configuration Release --no-restore     # warnings are errors
dotnet test --configuration Release --no-build        # NUnit, GMForce.NDDD.Tests
dotnet pack GMForce.NDDD --configuration Release      # local check only; CI packs the release
```

CI runs the same restore, build and test (`Deployment/Templates/build.yaml`) before the toolkit packs the package.
After a package change, run `dotnet restore` and commit both lock files.

## Architecture

```
GMForce.NDDD/
├── Concepts/       Base classes: Entity<T>, ValueObject, Enumeration<T>, DomainConflictException
├── Contracts/      Interfaces: IDomainEvent, IDispatchEvents, IHandleDomainEvents,
│                               IStoreEvents, IUnitOfWork, IPaginateRequest, IAuditUser
├── Abstractions/   Period (record, open to derived domain periods)
└── Persistance/    EntityDto (ORM base with domain event collection)
GMForce.NDDD.Tests/ Fixtures mirroring the library folders, with Models/, Sources/ and Outcomes/ beside them,
                    Codebooks/ and the ShouldEqual comparison in Comparison/
```

| Type | Purpose |
|------|---------|
| `Entity<T>` | Base entity; equality by ID + runtime type; `T` must be a struct |
| `ValueObject` | Structural equality via `GetAtomicValues()`, in order and count |
| `Enumeration<T>` | Type-safe enumeration with display name and `IComparable` |
| `Period` | Immutable UTC time range; `Duration`, `Overlaps` (touching periods don't overlap), `Within`/`Days` from wall-clock time in a `TimeZoneInfo`, `StartIn`/`EndIn` back to it; takes a `TimeProvider` for "now". Not sealed, so a domain can derive its own period |
| `DomainConflictException` | Base for a broken domain invariant; consumers map it to a conflict answer (409) |
| `EntityDto` | ORM mapping base; holds `IList<IDomainEvent>` (not persisted) |

Contracts consumers implement: `IDomainEvent` (`Name`, `Data`), `IDispatchEvents`, `IHandleDomainEvents`,
`IStoreEvents`, `IUnitOfWork` (`SaveChangesAsync`, `CancelSaving`), `IPaginateRequest`, `IAuditUser`.

## Editing

- Every public type and member is API of a published package. Renaming, removing or changing the behavior of one, or
  dropping a target framework, is a breaking change (`feat!:` / `fix!:`), released as a major version.
- Code and tests follow the `code-design`, `dotnet`, `testing` and `nunit` skills of the `conventions@toolkit` plugin.
  `.editorconfig` and the analyzers (every rule on, warnings as errors, banned symbols) enforce the style.
- `Directory.Build.props` below its project values, `Directory.Build.targets`, `.editorconfig` and `BannedSymbols*.txt`
  come from the toolkit template: change them there and run `/conventions:dotnet-build` here.
- Package versions live only in `Directory.Packages.props`; the library itself stays without dependencies.

## Code analysis

`Deployment/code-analysis.yml` only configures the shared template in
[toolkit `analysis/`](https://github.com/typhoon41/toolkit/blob/main/analysis/README.md), which documents the tools, the
parameters and where results show. It runs daily when `main` changed and weekly when code changed in the last 7 days.
Change a tool or its version in toolkit, not here. Mutation testing there covers only code changed in the last 7 days
and code covered by changed tests; `dotnet stryker` in `GMForce.NDDD.Tests` runs it on the whole library. SonarQube
Cloud runs on `main` only.

## Releasing

Released through the toolkit `release/` tooling (github.com/typhoon41/toolkit), configured by `release.json` and
`Deployment/azure-pipelines.yml`. Commit and PR conventions and the version-bump flow are owned by the
`conventional-commits` and `toolkit-release` skills of the `conventions@toolkit` plugin; follow them instead of a copy
here. In short: bump `<Version>` in `GMForce.NDDD/GMForce.NDDD.csproj` through a PR; after approval the pipeline
publishes to nuget.org and creates the `v<version>` tag and GitHub release.
