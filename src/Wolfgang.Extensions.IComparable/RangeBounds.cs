using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Extensions.IComparable;

/// <summary>
/// Which bounds of a range
/// <see cref="IComparableExtensions.IsInRange{T}(T, T, T, RangeBounds)"/> excludes.
/// </summary>
/// <remarks>
/// The two flags combine into the four ways to treat a range's bounds, so every combination of
/// them is valid. Any other value makes <c>IsInRange</c> throw
/// <see cref="ArgumentOutOfRangeException"/>. The zero value, which a field or deserialized
/// property holds when nothing set it, is <see cref="IncludeBoth"/>: the endpoints are in the
/// range, as they are for the three-argument <c>IsInRange</c>.
/// </remarks>
/// <example>
/// <code>
/// using System;
/// using Wolfgang.Extensions.IComparable;
///
/// DateTime day = new DateTime(2026, 5, 15);
///
/// // A half-open date range: from the start of April, up to but not including the start of July.
/// bool inQ2 = day.IsInRange(new DateTime(2026, 4, 1), new DateTime(2026, 7, 1), RangeBounds.ExcludeUpper);
/// </code>
/// </example>
[Flags]
[SuppressMessage
(
    "Minor Code Smell",
    "S2346:Flags enumerations zero-value members should be named \"None\"",
    Justification = "Zero means no bound is excluded, so IncludeBoth names the range it checks; None would read as no range at all. ADR 0006."
)]
public enum RangeBounds
{
    /// <summary>Both bounds are included: <c>lowerBound &lt;= value &lt;= upperBound</c>. The zero value.</summary>
    IncludeBoth = 0,

    /// <summary>The lower bound is excluded: <c>lowerBound &lt; value &lt;= upperBound</c>.</summary>
    ExcludeLower = 1,

    /// <summary>The upper bound is excluded: <c>lowerBound &lt;= value &lt; upperBound</c>.</summary>
    ExcludeUpper = 2,

    /// <summary>Neither bound is included: <c>lowerBound &lt; value &lt; upperBound</c>.</summary>
    ExcludeBoth = ExcludeLower | ExcludeUpper,
}
