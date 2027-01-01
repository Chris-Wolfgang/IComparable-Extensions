# Introduction

Welcome to Wolfgang.Extensions.IComparable!

## Overview

**Wolfgang.Extensions.IComparable** is a lightweight .NET library that provides extension methods for types implementing the `IComparable<T>` interface. It simplifies common comparison operations, making range checks read the way you'd say them — `value.IsBetween(low, high)` instead of `value.CompareTo(low) > 0 && value.CompareTo(high) < 0`. It also brings `Clamp`, `Min`, `Max` and `NearestTo` to every comparable type.

## Why Use This Library?

Without the library, range checks are verbose and easy to get wrong:

```csharp
int value = 5, min = 1, max = 10;

// Without Wolfgang.Extensions.IComparable
if (value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0)
{
    // Value is in range
}

// With Wolfgang.Extensions.IComparable
if (value.IsInRange(min, max))
{
    // Value is in range — much clearer
}
```

## Key Features

- **`IsBetween`** — strict (exclusive) range check: `value > lower && value < upper`
- **`IsInRange`** — inclusive range check: `value >= lower && value <= upper`
- **`IsInRange(lower, upper, bounds)`** — the bounds' treatment as a `RangeBounds` argument, for half-open ranges such as `lower <= value < upper`
- **`IsGreaterThan`, `IsGreaterThanOrEqualTo`, `IsLessThan`, `IsLessThanOrEqualTo`** — single comparisons without reading the sign of `CompareTo`
- **`Clamp`** — constrains a value to an inclusive range, like `Math.Clamp` but for any `IComparable<T>`. Values are ordered by `CompareTo`, so `double.NaN` orders first and the result can differ from `Math.Clamp` (see the method's remarks)
- **`Min` / `Max`** — the smallest or largest of two values, several values or a sequence
- **`NearestTo`** — the candidate closest to a value, using a distance you supply
- **Type-safe** — works with any type that implements `IComparable<T>`
- **No package dependencies** — the package references nothing at run time
- **Multi-target** — runs on .NET Framework 4.6.2+, .NET Standard 2.0+, and .NET 8.0+

## Available Extension Methods

### IsBetween

Determines if a value is **strictly between** two bounds (exclusive):

```csharp
int value = 5;
bool result = value.IsBetween(1, 10); // true — 5 > 1 AND 5 < 10
```

### IsInRange

Determines if a value is **within the range** of two bounds (inclusive):

```csharp
int value = 5;
bool result = value.IsInRange(5, 10); // true — 5 >= 5 AND 5 <= 10
```

Pass a `RangeBounds` value to say which bounds are in the range:

```csharp
var start = new DateTime(2026, 4, 1);
var end = new DateTime(2026, 7, 1);

bool first = start.IsInRange(start, end, RangeBounds.ExcludeUpper); // true — the start is in the range
bool last = end.IsInRange(start, end, RangeBounds.ExcludeUpper);    // false — the end is not
```

### IsGreaterThan, IsGreaterThanOrEqualTo, IsLessThan, IsLessThanOrEqualTo

Compare a value with **one other value**:

```csharp
var installed = new Version(2, 1);
bool newer = installed.IsGreaterThan(new Version(2, 0));              // true
bool supported = installed.IsGreaterThanOrEqualTo(new Version(2, 1)); // true — equal counts
bool outdated = installed.IsLessThan(new Version(2, 1));              // false — equal is not less
bool notNewer = installed.IsLessThanOrEqualTo(new Version(2, 1));     // true — equal counts
```

### Clamp

Returns the value **constrained to an inclusive range**. It throws `ArgumentException` when the minimum is greater than the maximum:

```csharp
int high = 15.Clamp(1, 10); // 10
int low = 0.Clamp(1, 10);   // 1
int same = 5.Clamp(1, 10);  // 5
```

### Min and Max

Return the **smallest** or **largest** of two values, several values or a sequence. Null candidates are ignored, ties return the earliest value, and an empty sequence throws `ArgumentException`:

```csharp
var deadline = new DateTime(2026, 9, 30);
DateTime capped = deadline.Min(new DateTime(2026, 6, 30)); // 2026-06-30

int highest = 7.Max(3, 9, 5); // 9

var readings = new List<int> { 12, 4, 30 };
int lowest = 10.Min(readings); // 4
```

### NearestTo

Returns the **candidate closest to the value**. `IComparable<T>` orders values but does not say how far apart they are, so you supply the distance. Null candidates are ignored, ties return the earliest candidate, and `ArgumentException` is thrown when there is no candidate to return:

```csharp
int snapped = 5.NearestTo((a, b) => Math.Abs(a - b), 1, 3, 8, 12); // 3

var milestones = new List<DateTime> { new DateTime(2026, 1, 15), new DateTime(2026, 3, 1) };
var target = new DateTime(2026, 3, 15);
DateTime nearest = target.NearestTo(milestones, (a, b) => (a - b).Duration()); // 2026-03-01
```

## Supported Types

Any type implementing `IComparable<T>` works, including:

- Numeric types — `int`, `double`, `decimal`, `float`, `long`, etc.
- Date/time types — `DateTime`, `DateTimeOffset`, `TimeSpan`
- `string` and `char`
- Custom types that implement `IComparable<T>`

## Getting Help

If you need help with Wolfgang.Extensions.IComparable, please:

- Check the [Getting Started](getting-started.md) guide
- Review the [API Reference](https://chris-wolfgang.github.io/IComparable-Extensions/versions/latest/api/Wolfgang.Extensions.IComparable.html)
- Visit the [GitHub repository](https://github.com/Chris-Wolfgang/IComparable-Extensions)
- Open an issue on [GitHub Issues](https://github.com/Chris-Wolfgang/IComparable-Extensions/issues)
