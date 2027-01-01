# Copilot Coding Agent Instructions

## Repository Summary

**Wolfgang.Extensions.IComparable** is a small, focused .NET library that ships extension methods (`IsBetween`, `IsInRange`, `IsGreaterThan` / `IsLessThan` and their `...OrEqualTo` forms, `Clamp`, `Min`, `Max`, `NearestTo`) for any type implementing `IComparable<T>`. It is a published NuGet package (`Wolfgang.Extensions.IComparable`), multi-targeted across .NET Framework and modern .NET.

**Repository Type**: Production library (NuGet-published)
**Primary Language**: C# (file-scoped namespaces, nullable enabled, multi-line argument lists in Allman style)
**Target Frameworks (src)**: `net462;netstandard2.0;net8.0;net10.0;net11.0`
**Target Frameworks (tests)**: `net462;net472;net48;net481;net5.0;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`
**Public surface**: the generic extension methods on `IComparable<T>` in the partial class `IComparableExtensions`, and the `RangeBounds` enum. `src/Wolfgang.Extensions.IComparable/PublicAPI.Shipped.txt` lists every member

## Build and Validation

### Prerequisites
- **.NET 11.0 SDK** (pinned by `global.json`) is needed to build the repo, including the `net11.0` src target. That is a build-tool requirement only: consumers can target any framework the package ships for.
- CI also installs **.NET 8.0 / 9.0 / 6.0 / 7.0 / 5.0 / 3.1** SDKs so the test project can build and run those TFMs; locally, you only need the ones whose TFMs you actually intend to test. See `.github/workflows/pr.yaml` for the canonical CI matrix.
- On Windows, the **.NET Framework 4.6.2 / 4.7.2 / 4.8 / 4.8.1 targeting packs** are needed for the `net462`/`net47x`/`net48x` builds of the test project. The .NET SDK ships reference assemblies for the netstandard2.0 src build, but the test project's framework TFMs require the Windows-installed targeting packs (install via Visual Studio's "Individual components → .NET Framework <version> targeting pack" or `scripts/build-pr.ps1` which mirrors the pr.yaml Windows job).
- The Release build enforces `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` via `Directory.Build.props` — any analyzer warning is a build error.

### Local commands

Always pass the solution manifest or a specific project so `dotnet`'s CLI doesn't fall back to directory auto-detection:

```bash
# Restore + build everything in Release (the only configuration that matters for CI parity)
dotnet build IComparable-Extensions.slnx -c Release

# Run every TFM of the test project (point at the csproj explicitly — `dotnet test`
# from a directory with no project/solution fails)
dotnet test tests/Wolfgang.Extensions.IComparable.Tests.Unit/Wolfgang.Extensions.IComparable.Tests.Unit.csproj -c Release --no-build

# Build a single TFM if you're iterating fast
dotnet build src/Wolfgang.Extensions.IComparable/Wolfgang.Extensions.IComparable.csproj -c Release -f net10.0
dotnet test  tests/Wolfgang.Extensions.IComparable.Tests.Unit/Wolfgang.Extensions.IComparable.Tests.Unit.csproj -c Release -f net10.0 --no-build
```

`scripts/build-pr.ps1` replicates the Windows portion of `pr.yaml` locally — useful for verifying CI parity before pushing.

### CI

| Workflow | Purpose | Triggers on |
|---|---|---|
| `.github/workflows/pr.yaml` | Multi-stage validation: gitleaks, changelog fragment check, InspectCode, Linux + Windows + macOS tests with coverage gates, Linux ARM64 + Windows ARM64 tests (Stages 4/5, net6.0+, in parallel), DevSkim | `pull_request` against `main` or `develop` + `push` to `main` |
| `.github/workflows/protected-files.yaml` | Protected Files Guard: refuses a PR that mixes protected config with other changes (never checks out PR code) | `pull_request_target` |
| `.github/workflows/release.yaml` | Validate, pack, SBOM, NuGet publish via Trusted Publishing (OIDC), docs deploy, release assets, then publishes the draft release | `v*` tag push |
| `.github/workflows/docfx.yaml` | DocFX site → `gh-pages` | `workflow_call` (from `release.yaml`) and `workflow_dispatch` |
| `.github/workflows/build-all-versions.yaml` | Builds every released tag's docs onto `gh-pages/versions/v<n>/` | `workflow_dispatch` |
| `.github/workflows/codeql.yaml` | CodeQL security-extended scan | PR + push + weekly |
| `.github/workflows/semgrep.yaml` | Semgrep SAST (hash-pinned install) | PR + push + `workflow_dispatch` |
| `.github/workflows/actions-audit.yaml` | actionlint + zizmor on the workflow files | PR + push + `workflow_dispatch` |
| `.github/workflows/scorecard.yaml` | OSSF Scorecard | push to `main` + weekly + branch-protection changes + `workflow_dispatch` |
| `.github/workflows/license-audit.yaml` | Transitive license allow-list + third-party notices | PR + push + weekly + `workflow_dispatch` |
| `.github/workflows/sbom.yaml` | CycloneDX SBOM artifact | PR + push + `workflow_dispatch` |
| `.github/workflows/sourcelink.yaml` | `dotnet sourcelink test` on the net10.0 PDB | PR + push + `workflow_dispatch` |
| `.github/workflows/reproducible-build.yaml` | Builds the same commit twice from clean and compares the output hashes | PR + `workflow_dispatch` |
| `.github/workflows/aot-smoke.yaml` | Native AOT publish + run of every `PublishAot` project (`Tests.Aot`) on linux-x64 and linux-arm64 | PR + `workflow_dispatch` + `workflow_call` from `release.yaml` |
| `.github/workflows/stryker.yaml` | Stryker.NET mutation testing + survivor issue | PR + weekly + `workflow_dispatch` |
| `.github/workflows/fuzz.yaml` | FsCheck properties (`Tests.Fuzz`) at 100,000 cases each; files or updates an issue when a property fails | weekly + `workflow_dispatch` |
| `.github/workflows/benchmarks.yaml` | BenchmarkDotNet → `gh-pages` chart | push to `main` + `workflow_dispatch` |
| `.github/workflows/pr-benchmarks.yaml` | BenchmarkDotNet delta table as a PR comment (advisory) | PR + `workflow_dispatch` |
| `.github/workflows/security-alerts.yml` | Files/updates issues for open security alerts | nightly + `workflow_dispatch` |

`pr.yaml` only fires for PRs targeting `main` or `develop`, and for members of a native PR stack based on one of them. Other PRs skip it, so run `scripts/build-pr.ps1` locally before stacking.

## Source layout

```
root/
├── IComparable-Extensions.slnx        # Solution (XML manifest format)
├── Directory.Build.props              # Canonical analyzers, nullable, package metadata
├── src/
│   └── Wolfgang.Extensions.IComparable/
│       ├── IComparableExtensions.cs            # IsBetween, IsInRange
│       ├── IComparableExtensions.Comparison.cs # IsGreaterThan, IsLessThan and the ...OrEqualTo forms
│       ├── IComparableExtensions.Clamp.cs      # Clamp
│       ├── IComparableExtensions.MinMax.cs     # Min, Max
│       ├── IComparableExtensions.NearestTo.cs  # NearestTo
│       ├── RangeBounds.cs                      # [Flags] enum for IsInRange
│       └── PublicAPI.Shipped.txt               # Tracked public surface
├── tests/
│   ├── .editorconfig                  # Test-specific analyzer relaxations
│   ├── Wolfgang.Extensions.IComparable.Tests.Unit/        # Unit, culture and allocation tests (net462-net11.0)
│   ├── Wolfgang.Extensions.IComparable.Tests.DocExamples/ # Compiles every XML-doc <example> (doc-rot gate)
│   ├── Wolfgang.Extensions.IComparable.Tests.Fuzz/        # FsCheck properties vs a manual CompareTo chain
│   └── Wolfgang.Extensions.IComparable.Tests.Aot/         # Native AOT xunit.v3 runner over the unit suite (aot-smoke.yaml)
├── benchmarks/
│   └── Wolfgang.Extensions.IComparable.Benchmarks/        # BenchmarkDotNet (benchmarks.yaml, pr-benchmarks.yaml)
├── examples/
│   ├── Wolfgang.Extensions.IComparable.DotNet462.Example1/   # legacy MSBuild
│   └── Wolfgang.Extensions.IComparable.DotNet8.Example1/     # SDK-style
├── assets/icon.png + icon.ico         # Package assets
├── docfx_project/                     # Docs site source
├── docs/                              # Hand-authored markdown (ADRs, release setup, workflow security)
├── changelog/unreleased/              # One fragment per src/ change; assembled at release time
└── scripts/                           # PowerShell helpers (build-pr, format, Setup-Labels, …)
```

## Coding conventions

These rules come from the repo's `.editorconfig`, `Directory.Build.props`, and `CONTRIBUTING.md` (the "Code Quality Standards" section). The Release-gate analyzers (Roslynator, Meziantou, SonarAnalyzer, Microsoft.VisualStudio.Threading.Analyzers, AsyncFixer, BannedApiAnalyzers, PublicApiAnalyzers) catch most violations automatically.

- **File-scoped namespaces** everywhere (`namespace X;`, not `namespace X { }`).
- **Allman brace style**, braces on their own line.
- **3 blank lines between** constructors, methods, and properties.
- **Multi-line argument lists** open with `(` on its own line:
  ```csharp
  return method
  (
      arg1,
      arg2,
      arg3
  );
  ```
- **Nullable reference types enabled** via `Directory.Build.props` (`<Nullable>enable</Nullable>` conditional on SDK-style C# projects).
- **`var` for locals** when the type is obvious from the right-hand side.
- **Test naming**: `MethodUnderTest_when_condition_expected_result`.
- **Assertions**: prefer `Assert.NotNull(x)` over `Assert.True(x != null)`, `Assert.Empty(coll)` over `Assert.True(coll.Count == 0)`, etc.
- **Public XML docs** required (`<GenerateDocumentationFile>True</GenerateDocumentationFile>` is on). Missing summaries fail the Release build under TWEA unless suppressed locally.

## Public API contract

- `Microsoft.CodeAnalysis.PublicApiAnalyzers` is referenced in `Directory.Build.props` and **activates per-src-project only when `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` exist alongside that project's csproj** (the `AdditionalFiles` include is conditional on `Exists(...)`). For projects that have those files, adding a public method without updating `Unshipped.txt` fails the build with RS0016 and removing one without removing the `Shipped.txt` entry fails with RS0017.
- For projects that don't have the baseline files committed yet, the analyzer is dormant — adding/removing public members compiles fine. Activating the analyzer on a new src project means committing both files (start `Shipped.txt` with `#nullable enable` and the current public surface, leave `Unshipped.txt` with just `#nullable enable`).
- **AssemblyVersion is pinned at `1.0.0.0`** for binding stability across the .NET Framework TFM. Bumping `<Version>` does not bump `AssemblyVersion`. `<FileVersion>` is auto-derived from `<Version>` via a regex-strip property function. See the v1.1.1 CHANGELOG entry for the rationale.

## Branch model

- `main` is the release branch.
- The latest release is the newest version section in `CHANGELOG.md`. A `vNext` integration branch is cut from `main` only when a release cycle needs one.
- Work lands as small PRs against `main` (or stacked on each other, merged bottom-up). Protected configuration files (workflows, `Directory.Build.*`, `.editorconfig`, `BannedSymbols.txt`, …) go in a PR of their own: the Protected Files Guard fails a PR that mixes them with other changes, and passes a configuration-only PR for review.
- Every PR that changes `src/` adds a fragment under `changelog/unreleased/` (or carries the `no-changelog` label).

## Don't

- **Don't add `<AssemblyVersion>` overrides** beyond the canonical pin — bumping it breaks binding-redirect-free upgrades for net462 consumers.
- **Don't switch `record` types in test code** without confirming net462/net47x/net48x compile — those TFMs lack `System.Runtime.CompilerServices.IsExternalInit`, which the `init` accessor needs.
- **Don't introduce `async void`** outside event handlers (`AsyncFixer` rule).
- **Don't use `string ==` for case-insensitive comparison** — `MA0006` will fail the build; use the `StringComparison`-aware overload.
- **Don't commit `*.user`, `obj/`, `bin/`, `StrykerOutput/`** — all gitignored, but worth double-checking with `git status` before committing.

## Maintenance framework

Ongoing improvement work is tracked under one evergreen parent issue per repo, `Maintenance: IComparable-Extensions` (label `maintenance`). The parent lists candidate work by category and is never closed.

- Actual work is a sub-issue created from the **Maintenance task** template (`.github/ISSUE_TEMPLATE/maintenance-task.yaml`). The template applies the `maintenance-task` label; add the matching `maintenance - <category>` label by hand after creating it (security, performance, testing, cleanup, docs, API or CI/CD).
- A PR that finishes a sub-issue says `Fixes #<n>` in its body. Close the sub-issue, never the parent.
- `scripts/Setup-Labels.ps1` creates the labels and `scripts/Setup-Maintenance.ps1` creates the parent issue; both are one-time setup.

## Trust these instructions

This file has been validated against the repository state after v1.2.1 (January 2027). If you find these instructions incomplete or wrong, prefer asking for an updated version over guessing — the authoritative in-repo sources are `.editorconfig`, `Directory.Build.props`, `CONTRIBUTING.md`, and the workflow files under `.github/workflows/`.
