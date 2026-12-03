# 0006. `IsInRange` takes a `RangeBounds` argument for half-open ranges; `IsBetween` stays

- **Date:** 2026-12-03
- **Status:** Accepted. Amends [0001](0001-two-methods-not-one-with-a-flag.md).

## Context

[ADR 0001](0001-two-methods-not-one-with-a-flag.md) gave the library two named methods, `IsBetween` (both bounds
excluded) and `IsInRange` (both included), and rejected a `bool` inclusivity flag because `IsBetween(low, high, true)`
says nothing at the call site.

That left no way to check a half-open range, one bound included and the other not. It is the most common range in
practice: a date range `start <= day < end`, a weekly window, a page of keys. Callers had to write the two `CompareTo`
calls by hand.

Wolfgang.Extensions.IQueryable met the same gap and settled it with a `RangeBounds` enum
(Chris-Wolfgang/IQueryable-Extensions, ADR 0003): `WhereInRange(..., RangeBounds bounds)` plus include-both and
exclude-both shorthands.

## Decision

We will add `IsInRange(lowerBound, upperBound, RangeBounds bounds)` with a `[Flags]` enum that names which bounds are
excluded:

| `RangeBounds` | Value | Check |
|---|---|---|
| `IncludeBoth` | 0 | `lowerBound <= value <= upperBound` |
| `ExcludeLower` | 1 | `lowerBound < value <= upperBound` |
| `ExcludeUpper` | 2 | `lowerBound <= value < upperBound` |
| `ExcludeBoth` | `ExcludeLower \| ExcludeUpper` (3) | `lowerBound < value < upperBound` |

- The names and values match IQueryable's `RangeBounds`, so the same word means the same range in both libraries. The
  packages do not reference each other, so each declares its own copy.
- An enum value names the treatment at the call site (`RangeBounds.ExcludeUpper`), which is what 0001 required of a
  flag and a `bool` could not do.
- The argument has no default value, so the treatment is always written at the call site.
- The flags exclude a bound, so the zero value, which `default(RangeBounds)` and an unset field hold, is
  `IncludeBoth`, the same range as the two-bound `IsInRange`.
- Any value outside the four throws `ArgumentOutOfRangeException`.
- `IsBetween` and the two-bound `IsInRange` stay, unchanged in behaviour, as the shorthands. They call the new overload
  with `ExcludeBoth` and `IncludeBoth`. `IsBetween` is not made obsolete: it shipped in 1.x, and its name already says
  how it treats the bounds in this library.
- Null bounds keep the behaviour 0001 and #490 describe: they are passed to `T.CompareTo` unchanged. Whether a null
  bound should throw is still open in #490 and would be a breaking change.

## Consequences

- Half-open ranges are one call: `day.IsInRange(start, end, RangeBounds.ExcludeUpper)`.
- One public enum and one public method are added, an additive (MINOR) change.
- The check is bitwise on the enum rather than `Enum.HasFlag`, which boxes on .NET Framework, so the value-type path
  still allocates nothing.
- A future change to `RangeBounds` here should be made to IQueryable's copy too.
