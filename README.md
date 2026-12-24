# nddd

Non-Dogmatic Domain-Driven Design building blocks for .NET 11: entities, value objects, enumerations, periods, domain
events and persistence contracts, with no dependencies.

```sh
dotnet add package GMForce.NDDD
```

## Code analysis

`Deployment/code-analysis.yml` runs the shared
[toolkit analysis](https://github.com/typhoon41/toolkit/blob/main/analysis/README.md) on a schedule. Findings are in
[GitHub code scanning](https://github.com/typhoon41/nddd/security/code-scanning) and
[SonarQube Cloud](https://sonarcloud.io/dashboard?id=typhoon41_nddd), and each Azure DevOps run that analyses the code has
a summary and the test coverage. Weekly and manual runs add a mutation report; a week without code changes is skipped.

## Releases

Every release is listed on [GitHub releases](https://github.com/typhoon41/nddd/releases) with notes generated from the
commit messages. A release happens when a merged pull request bumps `<Version>` in `GMForce.NDDD/GMForce.NDDD.csproj`;
see the [commit convention](https://github.com/typhoon41/toolkit/blob/main/release/docs/CONTRIBUTING.md).
