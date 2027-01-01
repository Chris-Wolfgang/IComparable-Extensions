# Review flow map — IComparable-Extensions

The thorough code review (`claude-sessions/standards/code-review.md`) uses this map. A **file pass** reads every file. A **flow pass** traces each flow below end to end, through every file it crosses, and checks the invariants listed against it. When a reviewer finds a flow that is missing, they add it here in the ledger PR.

The repository ships one package, `Wolfgang.Extensions.IComparable` (`net462;netstandard2.0;net8.0;net10.0;net11.0`): extension methods on `T : IComparable<T>` in the partial class `IComparableExtensions`, plus the `RangeBounds` enum. The public methods are grouped into flows by family, not one flow per method. The library is small, so the source, tests and docs form one area.

## Areas

A file belongs to the first area whose pattern it matches.

| # | Area | Paths | Files | Lines (approx.) |
|---|---|---|---|---|
| 1 | library | `src/`, `tests/`, `benchmarks/`, `examples/`, `docs/`, `docfx_project/`, `changelog/`, `assets/`, root `*.md`, `LICENSE` | 84 | 7.1k |
| 2 | ci-build | `.github/`, `scripts/`, `.githooks/`, `.config/`, and the root build and config files (`Directory.Build.*`, `.editorconfig`, `.globalconfig`, `BannedSymbols.txt`, `global.json`, `*.slnx`, `coverlet.runsettings`, `.gitleaks.toml`, `.gitattributes`, `.gitignore`, `.template-version`) | 64 | 14.6k |

## Invariants

| Id | Name | Meaning |
|---|---|---|
| I1 | null-handling | A null `value` (the `this` argument), `others`, `candidates` or `distance` throws `ArgumentNullException`. A null `other`, `lowerBound` or `upperBound` is passed to `CompareTo` unchanged and follows that type's contract. A null candidate in `Min` / `Max` / `NearestTo` is ignored, so the result is never null. `Clamp` orders a null bound the way `Comparer<T>.Default` does. |
| I2 | compareto-semantics | Every result depends only on the sign of `IComparable<T>.CompareTo`, never on its magnitude or on `==`. Culture sensitivity is whatever `T.CompareTo` does; the library adds none (ADR 0005). |
| I3 | range-bounds | `IsInRange(lower, upper)` is `RangeBounds.IncludeBoth`, `IsBetween` is `RangeBounds.ExcludeBoth`, and the four-argument `IsInRange` honours each `RangeBounds` value exactly; any other value throws `ArgumentOutOfRangeException` (ADR 0001, ADR 0006). |
| I4 | ties-and-empties | On a tie, `Min` / `Max` and `Clamp` return `value` itself, and `NearestTo` returns the first equally close candidate. `Clamp` with `min` greater than `max` throws `ArgumentException`. `Min` / `Max` over an empty `others` and `NearestTo` with no non-null candidate throw `ArgumentException`. The `params` and `IEnumerable` overloads agree. |
| I5 | allocation | The generic constraint `where T : IComparable<T>` keeps value types unboxed. The value-type paths through `IsBetween` / `IsInRange`, the four comparison methods, `Clamp` and the two-value `Min` / `Max` allocate zero bytes (`AllocationTests`, net5.0+); benchmarks track `IsBetween` and `IsInRange`. |
| I6 | tfm-parity | Behaviour is the same on every target framework, OS and culture (`CultureInvarianceTests`). `IsAotCompatible` / `IsTrimmable` are truthful. |
| I7 | api-stability | Every public-surface change is tracked in the `PublicAPI.*.txt` files (opt-in per project, ADR 0003), passes package validation against the baseline, and keeps AssemblyVersion pinned at 1.0.0.0 (ADR 0002). |
| I8 | fail-closed | A CI or release gate that cannot evaluate fails instead of passing. Coverage, mutation, fuzz and benchmark gates read real results. |

## Flows

| Id | Flow | Path | Invariants |
|---|---|---|---|
| F1 | Comparison predicates | `IsGreaterThan` / `IsLessThan` / `IsGreaterThanOrEqualTo` / `IsLessThanOrEqualTo` in `IComparableExtensions.Comparison.cs` → `CompareTo` | I1 I2 I5 I6 |
| F2 | Range checks | `IsBetween` and `IsInRange` (three- and four-argument) in `IComparableExtensions.cs` → `RangeBounds` (`RangeBounds.cs`) → `CompareTo` against each bound | I1 I2 I3 I5 I7 |
| F3 | Clamp | `Clamp(value, min, max)` in `IComparableExtensions.Clamp.cs` → `Comparer<T>.Default` bound check → `CompareTo` | I1 I2 I4 I6 |
| F4 | Min and Max | `Min` / `Max` (single `other`, `other` + `params`, `IEnumerable`) in `IComparableExtensions.MinMax.cs` → pairwise fold | I1 I2 I4 I5 |
| F5 | NearestTo | `NearestTo<T, TDistance>(candidates, distance)` in `IComparableExtensions.NearestTo.cs` → caller `distance` delegate → `TDistance.CompareTo` | I1 I2 I4 |
| F6 | Doc examples and docs site | XML `<example>` blocks → `Tests.DocExamples` (`DocExampleRotTests`); README and docs-site `csharp` fences → `Tests.DocExamples` (`MarkdownSampleRotTests`) → `examples/` (net462 and net8 consoles) → `docfx_project/` → `docfx.yaml` → `Validate-DocsDeploy.ps1` | I6 I8 |
| F7 | Packaging and release | `Directory.Build.props` / `.targets` → pack → PublicAPI analyzers → package validation baseline → SourceLink (`sourcelink.yaml`) → `reproducible-build.yaml` → `sbom.yaml` / `third-party-notices.ps1` → `release.yaml` | I6 I7 I8 |
| F8 | CI gates | `pr.yaml` stages and `build-pr.ps1` (`coverlet.runsettings`, `tfm-parity.ps1`) → `stryker.yaml`, `fuzz.yaml` (`Tests.Fuzz` properties), `aot-smoke.yaml` (`Tests.Aot`), `benchmarks.yaml` / `pr-benchmarks.yaml`, `build-all-versions.yaml`, `protected-files.yaml`, security scans (`codeql`, `semgrep`, `scorecard`, `actions-audit`, `license-audit`, `security-alerts`); repository tooling in `scripts/` and `.githooks/` | I8 I6 |
