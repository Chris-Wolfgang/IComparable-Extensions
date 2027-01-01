# Wolfgang.Extensions.IComparable

Extension methods for `IComparable<T>` that make ordering and range checks read the way you'd say them — `value.IsBetween(low, high)` instead of `value.CompareTo(low) > 0 && value.CompareTo(high) < 0` — plus `Clamp`, `Min`, `Max` and `NearestTo` for any comparable type.

[![NuGet](https://img.shields.io/nuget/v/Wolfgang.Extensions.IComparable.svg?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Wolfgang.Extensions.IComparable)
[![NuGet downloads](https://img.shields.io/nuget/dt/Wolfgang.Extensions.IComparable.svg?logo=nuget&label=downloads)](https://www.nuget.org/packages/Wolfgang.Extensions.IComparable)
[![PR build](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IComparable-Extensions/pr.yaml?event=pull_request&label=PR%20build&logo=github)](https://github.com/Chris-Wolfgang/IComparable-Extensions/actions/workflows/pr.yaml)
[![Release](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IComparable-Extensions/release.yaml?event=release&label=release&logo=github)](https://github.com/Chris-Wolfgang/IComparable-Extensions/actions/workflows/release.yaml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-Multi--Targeted-purple.svg)](https://dotnet.microsoft.com/)
[![GitHub](https://img.shields.io/badge/GitHub-Repository-181717?logo=github)](https://github.com/Chris-Wolfgang/IComparable-Extensions)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/Chris-Wolfgang/IComparable-Extensions/badge)](https://scorecard.dev/viewer/?uri=github.com/Chris-Wolfgang/IComparable-Extensions)
[![Coverage](https://img.shields.io/endpoint?url=https://chris-wolfgang.github.io/IComparable-Extensions/versions/latest/coverage/badge.json&logo=github)](https://chris-wolfgang.github.io/IComparable-Extensions/versions/latest/coverage/)

---

## 📦 Installation

```bash
dotnet add package Wolfgang.Extensions.IComparable
```

**NuGet Package:** [Wolfgang.Extensions.IComparable](https://www.nuget.org/packages/Wolfgang.Extensions.IComparable)

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

## 📚 Documentation

- **GitHub Repository:** [https://github.com/Chris-Wolfgang/IComparable-Extensions](https://github.com/Chris-Wolfgang/IComparable-Extensions)
- **API Documentation:** https://Chris-Wolfgang.github.io/IComparable-Extensions/
- **CHANGELOG:** [CHANGELOG.md](CHANGELOG.md)
- **Contributing Guide:** [CONTRIBUTING.md](CONTRIBUTING.md)

---

## ✨ Methods

All methods are generic extension methods on `T where T : IComparable<T>`. Each throws `ArgumentNullException` when `value` is `null`. How the other arguments treat `null` depends on the method:

- `IsBetween`, `IsInRange`, `IsGreaterThan`, `IsGreaterThanOrEqualTo`, `IsLessThan` and `IsLessThanOrEqualTo` pass the bounds or `other` to `T.CompareTo` unchanged, so a `null` there follows that type's own rules.
- `Min`, `Max` and `NearestTo` ignore a `null` candidate. A `null` `IEnumerable<T>` of candidates, or a `null` `distance` function, throws `ArgumentNullException`. A `null` `params` array counts as no candidates: `Min` and `Max` return the result so far, and `NearestTo` throws `ArgumentException`, as it does for an empty list.
- `Clamp` compares a `null` bound like any other value, and `null` orders before every other value. A `null` `min` sets no lower limit. A `null` `max` is accepted only together with a `null` `min`, and the result is then `null`; a `null` `max` with a non-null `min` throws `ArgumentException`, because `min` is then greater than `max`.

| Method | Bound semantics | Returns `true` when |
|---|---|---|
| `value.IsBetween(lowerBound, upperBound)` | **Exclusive** on both ends | `lowerBound < value < upperBound` |
| `value.IsInRange(lowerBound, upperBound)` | **Inclusive** on both ends | `lowerBound ≤ value ≤ upperBound` |
| `value.IsInRange(lowerBound, upperBound, bounds)` | Set by `RangeBounds`: `IncludeBoth`, `ExcludeLower`, `ExcludeUpper` or `ExcludeBoth` | e.g. `ExcludeUpper`: `lowerBound ≤ value < upperBound` |
| `value.IsGreaterThan(other)` | Strict | `value > other` |
| `value.IsGreaterThanOrEqualTo(other)` | Inclusive | `value ≥ other` |
| `value.IsLessThan(other)` | Strict | `value < other` |
| `value.IsLessThanOrEqualTo(other)` | Inclusive | `value ≤ other` |
| `value.Min(other)`, `value.Min(other, more...)`, `value.Min(IEnumerable<T>)` | Null candidates ignored; ties return the earliest | The smallest value (`ArgumentException` for an empty sequence) |
| `value.Max(other)`, `value.Max(other, more...)`, `value.Max(IEnumerable<T>)` | Null candidates ignored; ties return the earliest | The largest value (`ArgumentException` for an empty sequence) |
| `value.NearestTo(candidates, distance)`, `value.NearestTo(distance, c1, c2, ...)` | You supply the distance (`(a, b) => Math.Abs(a - b)`); ties return the earliest candidate | The candidate closest to `value` (`ArgumentException` if there is none) |
| `value.Clamp(min, max)` | Inclusive; `ArgumentException` if `min > max` | Returns `min` if `value < min`, `max` if `value > max`, else `value` |

The distinction matters when `value` exactly equals one of the bounds: `IsBetween` returns `false`, `IsInRange` returns `true`. Pick the one whose contract you want. `IsBetween` is `IsInRange(..., RangeBounds.ExcludeBoth)` and the two-bound `IsInRange` is `IsInRange(..., RangeBounds.IncludeBoth)`.

---

## 🚀 Usage

### `IsBetween` — strict bounds

```csharp
using Wolfgang.Extensions.IComparable;

int score = 75;
bool inOpenRange = score.IsBetween(70, 80);   // true  — 70 < 75 < 80
bool atLower     = 70.IsBetween(70, 80);      // false — 70 is NOT > 70
bool atUpper     = 80.IsBetween(70, 80);      // false — 80 is NOT < 80
```

### `IsInRange` — inclusive bounds

```csharp
using Wolfgang.Extensions.IComparable;

DateTime today = DateTime.UtcNow.Date;
DateTime quarterStart = new DateTime(2026, 4, 1);
DateTime quarterEnd   = new DateTime(2026, 6, 30);

bool inQ2 = today.IsInRange(quarterStart, quarterEnd);   // true on any Q2 date,
                                                          // including the boundary days
```

### `IsInRange` with `RangeBounds` — half-open ranges

```csharp
using Wolfgang.Extensions.IComparable;

DateTime start = new DateTime(2026, 4, 1);
DateTime end   = new DateTime(2026, 7, 1);

// The start is in the range, the end is not: start <= day < end.
bool first = start.IsInRange(start, end, RangeBounds.ExcludeUpper);   // true
bool last  = end.IsInRange(start, end, RangeBounds.ExcludeUpper);     // false
```

`RangeBounds` is a `[Flags]` enum; `ExcludeBoth` is `ExcludeLower | ExcludeUpper`, and the zero value is `IncludeBoth`. Any other value throws `ArgumentOutOfRangeException`.

### Works with any `IComparable<T>`

```csharp
using Wolfgang.Extensions.IComparable;

// string
"banana".IsInRange("apple", "cherry");   // true — lexicographic ordering

// custom type — just implement IComparable<T>
public record Money(decimal Amount, string Currency) : IComparable<Money>
{
    public int CompareTo(Money? other) =>
        // Per the IComparable<T> contract, any non-null value is
        // greater than null. Returning Amount.CompareTo(other?.Amount ?? 0m)
        // would be wrong for negative Amount — a negative Money would
        // compare as "less than" null instead of greater.
        other is null ? 1 : Amount.CompareTo(other.Amount);
}

var price = new Money(19.99m, "USD");
price.IsBetween(new Money(10m, "USD"), new Money(50m, "USD"));   // true
```

### Null safety

```csharp
string? maybeNull = null;
// The `!` keeps the example warning-free under <Nullable>enable</Nullable>;
// IsBetween's T is non-null, so without it the compiler complains. The
// runtime behaviour we're demonstrating is still the same:
maybeNull!.IsBetween("a", "z");   // throws ArgumentNullException("value")
```

---

## 🔍 Verify the build

Every release can be checked independently: the package's assemblies are byte-for-byte
reproducible from the tagged source, each release attaches a `reproducible-build-manifest.json`
with their expected hashes, and packages carry a SLSA build-provenance attestation. See
[docs/REPRODUCIBLE-BUILD.md](docs/REPRODUCIBLE-BUILD.md) and the *Verifying the supply chain*
section of [SECURITY.md](SECURITY.md).

## 🎯 Supported Frameworks

This library targets:

- **.NET Framework:** 4.6.2
- **.NET Standard:** 2.0
- **.NET:** 8.0, 10.0, 11.0

See the [NuGet package page](https://www.nuget.org/packages/Wolfgang.Extensions.IComparable/) for the authoritative per-TFM compatibility matrix.

### Test matrix

Every pull request runs the test suite on five legs, each over the target frameworks that runtime supports there:

| Leg | Runner | Target frameworks tested |
|---|---|---|
| linux-x64 | `ubuntu-latest` (Stage 1, coverage gate) | net5.0 and later |
| windows-x64 | `windows-latest` (Stage 2) | every TFM, .NET Framework 4.6.2-4.8.1 included |
| macos-arm64 | `macos-latest` (Stage 3) | net6.0 and later |
| linux-arm64 | `ubuntu-24.04-arm` (Stage 4) | net6.0 and later |
| windows-arm64 | `windows-11-arm` (Stage 5) | net6.0 and later (.NET Framework runs on Stage 2) |

The Native AOT smoke test publishes and runs a native binary on linux-x64 and linux-arm64.



## Native AOT

This library is trim- and Native AOT-compatible. **.NET 10 is the lowest version on which Native
AOT is supported**: on every pull request the unit suite is compiled and run as a native binary
(`tests/Wolfgang.Extensions.IComparable.Tests.Aot`). The .NET 8 build passes the trim/AOT analyzers but is not executed
natively, so Native AOT on .NET 8 is not a supported scenario.



## 🛠️ Building from Source

### Prerequisites
- [.NET 11.0 SDK](https://dotnet.microsoft.com/download) or later (pinned by `global.json`) - a build-tool requirement only; see *Supported Frameworks* for the frameworks your own project can target
- [PowerShell 7](https://github.com/PowerShell/PowerShell) (`pwsh`) for the scripts under `scripts/`

### Build Steps

```bash
# Clone the repository
git clone https://github.com/Chris-Wolfgang/IComparable-Extensions.git
cd IComparable-Extensions

# Restore dependencies
dotnet restore

# Build the solution
dotnet build --configuration Release

# Run tests
dotnet test --configuration Release

# Run code formatting
pwsh ./scripts/format.ps1

# Run the PR workflow's Windows stage locally (build, tests on every TFM, coverage gates, DevSkim, gitleaks)
pwsh ./scripts/build-pr.ps1
```
