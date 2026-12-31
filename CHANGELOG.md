# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.2.1] - 2026-12-31

### Fixed

- `Min` and `Max` now accept nullable candidates (`params T?[]` and `IEnumerable<T?>`), so passing a `string?` variable or a `List<string?>` no longer produces nullable warnings; `null` candidates were already ignored. (#593)
- `NearestTo` now throws `InvalidOperationException` when the distance function returns `null`, instead of a `NullReferenceException` or a wrong result, and its documentation says that a `NaN` distance orders first. (#595)
- A lone trailing `null` argument to `Min`, `Max` or `NearestTo` (which C# binds to the `params` array itself) is now treated as no further candidates instead of throwing `ArgumentNullException`. (#594)

### Documentation

- The `Clamp` documentation now says what a `null` bound does: a `null` minimum sets no lower limit, and when both bounds are `null` the result is `null`. (#591)
- The NuGet package description and tags, the README and the documentation site now cover every method: the comparison methods, `Clamp`, `Min`, `Max` and `NearestTo` as well as `IsBetween` and `IsInRange`. The README also lists .NET 11 as a supported framework and says how each method treats `null` arguments. (#576)

### Internal

- `PackageValidationBaselineVersion` advances to 1.2.0 now that the release is on the NuGet CDN, so the next release validates its API surface against what actually shipped. (#519)
- The `params` overloads of `Min` and `Max` now check `value` for `null` themselves instead of relying on the two-value overload they call. The exception thrown is unchanged. (#608)

## [1.2.0] - 2026-12-07

### Added

- Add `Clamp(min, max)` for any `IComparable<T>` (including `DateTime`, `string`, `Version` and custom types), with `Math.Clamp`'s rule that `min` must not exceed `max`. (#32)
- Add `IsGreaterThan`, `IsGreaterThanOrEqualTo`, `IsLessThan` and `IsLessThanOrEqualTo` extension methods for any `IComparable<T>`. (#34)
- Add `Min` and `Max` for any `IComparable<T>`: two-value, several-value (`value.Min(a, b, c)`) and sequence (`value.Max(list)`) overloads; null candidates are ignored and ties return the earliest value. (#35)
- Add `NearestTo`, which returns the candidate closest to a value using a caller-supplied distance function (sequence and `params` overloads; ties return the earliest candidate). (#37)
- The package now ships a `net11.0` build, and the unit tests run on .NET 11. (#429)
- Add `IsInRange(lowerBound, upperBound, RangeBounds bounds)` and the `[Flags]` enum `RangeBounds` (`IncludeBoth`, `ExcludeLower`, `ExcludeUpper`, `ExcludeBoth`) for half-open ranges such as `start <= day < end`. `IsBetween` and the two-bound `IsInRange` are unchanged: they are this overload with `ExcludeBoth` and `IncludeBoth`. (#493)

### Documentation

- The XML docs for `IsBetween` and `IsInRange` now say what a `null` bound does: it is passed to `CompareTo` unchanged, so for `string` a null lower bound means no lower limit and a null upper bound matches nothing. (#491)
- The NuGet package description now says the methods require `IComparable<T>`; it previously also promised non-generic `IComparable` support, which the `where T : IComparable<T>` constraint never offered. (#336)

### Internal

- The hand-written AOT smoke console app is gone; the Native AOT check now runs the whole unit suite through `Tests.Aot` instead. (#468)
- The package now declares `IsAotCompatible` and `IsTrimmable` on net8.0 and net10.0, so the trim and native-AOT analyzers run on every build. (#266)
- The C# language version is set once, in `Directory.Build.props` (14); projects no longer override it. (#308)
- Tests now pin the message of the `ArgumentOutOfRangeException` that `IsInRange` throws for an undefined `RangeBounds`, and two unobservable mutants are annotated for Stryker. (#507)
- The NuGet package now carries search tags (`icomparable`, `range`, `between`, `extension-methods`, `comparison`). (#340)
- `IsInRange(lowerBound, upperBound, RangeBounds)` compares the masked flags with `RangeBounds.IncludeBoth` instead of the literal `0`; behaviour is unchanged. (#502)

## [1.1.2] - 2026-08-21

Infrastructure and quality-hardening round. No public API or runtime
behaviour change vs v1.1.1 — the shipped `Wolfgang.Extensions.IComparable.dll`
is functionally identical. All the value in this release is in
build-time gates, test coverage, and release-path security posture.

### Added

- **Architecture Decision Records** — `docs/adr/` bootstrapped with a
  Nygard template, an index, and 5 ADRs capturing non-obvious
  decisions (two methods vs. one bool flag; pinned `AssemblyVersion`;
  gated `PublicApiAnalyzers`; explicit `using System;` instead of
  `ImplicitUsings`; culture-sensitivity follows `T.CompareTo`).
- **Migration guide scaffold** — `docs/migrations/` with a template
  and process convention (migration guide lands in the same PR as
  a MAJOR bump, linked from the GitHub Release).
- **XML `<example>` blocks** on `IsBetween` and `IsInRange`, plus a
  Roslyn-hosted `.Tests.DocExamples` project that compiles every
  `<example><code>` block against the real library — doc drift now
  fails the build.
- **Globalization / CultureInfo invariance matrix** — 37 test cases
  under Invariant, en-US, tr-TR, de-DE, zh-CN, ar-SA, ja-JP, plus a
  dedicated Turkish dotted-I trap test.
- **Allocation-free hot-path verification** — 6 tests asserting
  `IsBetween` / `IsInRange` on int, long, double, DateTime allocate
  0 bytes per call.
- **Property-based fuzz tests** (`.Tests.Fuzz`) — FsCheck properties
  verifying the extensions agree with a hand-written `T.CompareTo`
  chain for every random input, across int / long / double / DateTime
  / string.
- **AOT smoke consumer** (`.Tests.AotSmoke`) — a `PublishAot=true` +
  `PublishTrimmed=true` console app that exercises every public method
  and gets published + executed on Linux in CI.
- **`PackageValidation` gate** — `dotnet pack` now fails on a
  binary-breaking change vs the last-published version (baseline
  currently 1.1.1). Intentional breaks require an explicit
  `CompatibilitySuppressions.xml` waiver.
- **Release path & compromise scope appendix** in `SECURITY.md`.
- **Test-assembly coverage instrumentation** — `IncludeTestAssembly`
  in `coverlet.runsettings` makes test-code coverage first-class.
- **New CI workflows**:
    - `aot-smoke.yaml` — Trim/AOT compatibility gate on Linux.
    - `reproducible-build.yaml` — twice-build sha256 diff.
    - `pr-benchmarks.yaml` — BDN delta table as PR comment (advisory).
    - `pull_request` trigger added to `stryker.yaml` — mutation-score
      gate on PRs that touch src / tests (break threshold at 80).

### Changed

- **Release path migrated to NuGet Trusted Publishing (OIDC)** —
  `release.yaml` now uses `NuGet/login@v1` to mint an ephemeral
  push key per run via GitHub's OIDC token. The long-lived
  `NUGET_API_KEY` secret is no longer referenced.
- **`ImplicitUsings` disabled on the src project** — `using System;`
  is uniformly required across all four target frameworks (net462,
  netstandard2.0, net8.0, net10.0). Eliminates a per-TFM analyzer
  mismatch. No compiled-output change.
- **`PublicApiAnalyzers` gate** in `Directory.Build.props` — the
  package reference and its `AdditionalFiles` are now both gated on
  `Exists('PublicAPI.Shipped.txt')`. Kills a ~500-alert false-positive
  flood in projects that don't publish an API surface.
- **README** — dead-link cleanup and Supported Frameworks section
  aligned with the canonical fleet shape.

### Security

- **Trusted Publishing** (see Changed) removes the long-lived
  `NUGET_API_KEY` from the release-path dependency chain. Every
  release now runs against a scoped ephemeral credential from GitHub
  OIDC.

## [1.1.1] - 2026-06-03

Canonical maintenance round + binding-stability fix. No public API or
runtime behavior change vs v1.1.0.

### Added

- **D8** — `verify-docs-build` job in `release.yaml` runs DocFX during
  the release pipeline before the NuGet push, so a docs build failure
  now blocks the package from shipping.
- **D8** — docs site version picker assets
  (`docfx_project/public/version-picker.js`,
  `docfx_project/versions.json`,
  `docs/DOCFX-VERSION-PICKER.md`).
- **A1** — `PublicApiAnalyzers` scaffolding (analyzers activate when
  `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt` are present
  alongside the csproj).
- **CI3** — canonical NuGet package metadata: `Authors`, `Copyright`,
  `RepositoryType`, SourceLink, snupkg symbol packages, deterministic
  CI build flag, and `EmbedUntrackedSources` hoisted to
  `Directory.Build.props`.
- **T3** — Stryker mutation-testing workflow (`stryker.yaml`).
- **T1** — coverage report published to docs site.
- **S1** — CodeQL `security-extended` query pack.
- **D6** — versions.json preservation guard on the docs deploy.

### Changed

- **C1** — fleet-wide template-drift sync: workflow files (`pr.yaml`,
  `release.yaml`, `docfx.yaml`, `codeql.yaml`,
  `build-all-versions.yaml`, `stryker.yaml`), `.editorconfig`,
  `BannedSymbols.txt`, `Directory.Build.props`, and per-context
  `tests/Directory.Build.props` consolidated to the canonical baseline.
- **Nullable** — `<Nullable>enable</Nullable>` consolidated into
  `Directory.Build.props` (was per-csproj); per-project opt-out via
  override still supported.
- **CI2** — Dependabot `github-actions` ecosystem added.
- **D3** — repo scripts hardened (`Setup-Labels.ps1`,
  `Fix-BranchRuleset.ps1`).
- `github/codeql-action/init` and `analyze` bumped v3 → v4 (Node.js
  20 → 24 deprecation).
- Analyzer/test-tool version bumps folded in from the in-flight
  Dependabot PRs:
  - `Meziantou.Analyzer` 3.0.85 → 3.0.98
  - `SonarAnalyzer.CSharp` 10.25.0 → 10.27.0
  - `coverlet.collector` 10.0.0 → 10.0.1

### Fixed

- **C4** — restored explicit `<AssemblyVersion>1.0.0.0</AssemblyVersion>`
  and added a prerelease-safe `<FileVersion>` (regex-strip property
  function) to the src csproj. The original C4 fanout had dropped
  these on the rationale that the hardcoded values were "stale"
  relative to released package versions — but that staleness was the
  correct binding-stability behaviour for libraries that ship a
  `net462` TFM. Without an explicit pin, SDK-derived `AssemblyVersion`
  would change on every minor/patch release, breaking .NET Framework
  consumers without a binding redirect. (See DateTime-Extensions v1.3.1
  for the post-mortem on what happens when this regression reaches a
  release.)

## [1.1.0] - 2026-04-28

Hardening and repository-standards release. Public API unchanged from v1.0.0
(`IsBetween<T>` and `IsInRange<T>`); one behaviour change, below.

### Changed

- **License changed from MPL-2.0 to MIT** (#5). The package metadata already
  declared `MIT`; the `LICENSE` file now matches it.
- **`IsBetween` / `IsInRange` throw `ArgumentNullException` for a null
  `value`** (#31). In v1.0.0 a null receiver failed with a
  `NullReferenceException` from `CompareTo`. Bounds are still passed
  straight to `T.CompareTo`. XML documentation was expanded at the same time.

### Added

- `SECURITY.md` (#28), documentation files (#8), and `scripts/build-pr.ps1`
  to run the PR checks locally (#27).
- Repository-template CI: gated `pr.yaml` (#25, #43), template `release.yaml`
  with a tag-vs-csproj version check (#26, #57), protected configuration file
  detection (#47, #58), and the template scripts (#24, #42, #55).

### Fixed

- `release.yaml` pack-and-validate restore/build arguments (#60) and the
  trusted-config fetch exit code (#30).

### Internal

- Test and analyzer dependency bumps (xunit runner, Test SDK, coverlet,
  Meziantou.Analyzer, SonarAnalyzer.CSharp), docfx single-commit deploy (#17),
  solution file renamed to `IComparable-Extensions` (#59).

## [1.0.0] - 2026-01-20

Initial release (#1, #4).

### Added

- `IsBetween<T>(this T value, T lowerBound, T upperBound)`: `true` when `value`
  is strictly between the bounds (exclusive).
- `IsInRange<T>(this T value, T lowerBound, T upperBound)`: `true` when `value`
  is within the bounds (inclusive).
- Both work for any `T : IComparable<T>` and target `net462`,
  `netstandard2.0`, `net8.0` and `net10.0`.

[Unreleased]: https://github.com/Chris-Wolfgang/IComparable-Extensions/compare/v1.2.1...HEAD
[1.2.1]: https://github.com/Chris-Wolfgang/IComparable-Extensions/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/Chris-Wolfgang/IComparable-Extensions/compare/v1.1.2...v1.2.0
[1.1.2]: https://github.com/Chris-Wolfgang/IComparable-Extensions/compare/v1.1.1...v1.1.2
[1.1.1]: https://github.com/Chris-Wolfgang/IComparable-Extensions/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/Chris-Wolfgang/IComparable-Extensions/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/Chris-Wolfgang/IComparable-Extensions/releases/tag/v1.0.0
