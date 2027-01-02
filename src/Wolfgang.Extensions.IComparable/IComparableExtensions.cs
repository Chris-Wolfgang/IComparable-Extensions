using System;

namespace Wolfgang.Extensions.IComparable;

/// <summary>
/// A collection of extension methods for types that implement <see cref="IComparable{T}"/>.
/// </summary>
// ReSharper disable once InconsistentNaming
public static partial class IComparableExtensions
{
    /// <summary>
    /// Determines if the specified <paramref name="value"/> is strictly greater than the
    /// <paramref name="lowerBound"/> and strictly less than the <paramref name="upperBound"/>.
    /// </summary>
    /// <remarks>
    /// The same as <see cref="IsInRange{T}(T, T, T, RangeBounds)"/> with
    /// <see cref="RangeBounds.ExcludeBoth"/>.
    /// </remarks>
    /// <typeparam name="T">The type of the values being compared.</typeparam>
    /// <param name="value">The value to compare.</param>
    /// <param name="lowerBound">The exclusive lower bound of the range. It is passed to
    /// <see cref="IComparable{T}.CompareTo(T)"/> unchanged, so a <see langword="null"/>
    /// <paramref name="lowerBound"/> follows that type's contract: for a type that orders
    /// <see langword="null"/> before every other value, such as <see cref="string"/>, it means
    /// no lower limit.</param>
    /// <param name="upperBound">The exclusive upper bound of the range. It is passed to
    /// <see cref="IComparable{T}.CompareTo(T)"/> unchanged, so a <see langword="null"/>
    /// <paramref name="upperBound"/> follows that type's contract: for a type that orders
    /// <see langword="null"/> before every other value, such as <see cref="string"/>, no
    /// value is in the range.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is greater than
    /// <paramref name="lowerBound"/> and less than <paramref name="upperBound"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// using Wolfgang.Extensions.IComparable;
    ///
    /// int score = 75;
    /// bool inOpenRange = score.IsBetween(70, 80);   // true  — 70 &lt; 75 &lt; 80
    /// bool atLower     = 70.IsBetween(70, 80);      // false — 70 is NOT &gt; 70
    /// bool atUpper     = 80.IsBetween(70, 80);      // false — 80 is NOT &lt; 80
    /// </code>
    /// </example>
    public static bool IsBetween<T>
    (
        this T value,
        T? lowerBound,
        T? upperBound
    ) where T : IComparable<T>
    {
        // Stryker disable once Statement,Block : the IsInRange overload called below throws the same ArgumentNullException for value, so removing this throw is not observable.
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return value.IsInRange(lowerBound, upperBound, RangeBounds.ExcludeBoth);
    }



    /// <summary>
    /// Determines if the specified <paramref name="value"/> is greater than or equal to the
    /// <paramref name="lowerBound"/> and less than or equal to the <paramref name="upperBound"/>.
    /// </summary>
    /// <remarks>
    /// The same as <see cref="IsInRange{T}(T, T, T, RangeBounds)"/> with
    /// <see cref="RangeBounds.IncludeBoth"/>.
    /// </remarks>
    /// <typeparam name="T">The type of the values being compared.</typeparam>
    /// <param name="value">The value to compare.</param>
    /// <param name="lowerBound">The inclusive lower bound of the range. It is passed to
    /// <see cref="IComparable{T}.CompareTo(T)"/> unchanged, so a <see langword="null"/>
    /// <paramref name="lowerBound"/> follows that type's contract: for a type that orders
    /// <see langword="null"/> before every other value, such as <see cref="string"/>, it means
    /// no lower limit.</param>
    /// <param name="upperBound">The inclusive upper bound of the range. It is passed to
    /// <see cref="IComparable{T}.CompareTo(T)"/> unchanged, so a <see langword="null"/>
    /// <paramref name="upperBound"/> follows that type's contract: for a type that orders
    /// <see langword="null"/> before every other value, such as <see cref="string"/>, no
    /// value is in the range.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is greater than or equal to
    /// <paramref name="lowerBound"/> and less than or equal to <paramref name="upperBound"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// using System;
    /// using Wolfgang.Extensions.IComparable;
    ///
    /// DateTime today = DateTime.UtcNow.Date;
    /// DateTime quarterStart = new DateTime(2026, 4, 1);
    /// DateTime quarterEnd   = new DateTime(2026, 6, 30);
    ///
    /// // True on any Q2 date, including the boundary days.
    /// bool inQ2 = today.IsInRange(quarterStart, quarterEnd);
    /// </code>
    /// </example>
    public static bool IsInRange<T>
    (
        this T value,
        T? lowerBound,
        T? upperBound
    ) where T : IComparable<T>
    {
        // Stryker disable once Statement,Block : the IsInRange overload called below throws the same ArgumentNullException for value, so removing this throw is not observable.
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return value.IsInRange(lowerBound, upperBound, RangeBounds.IncludeBoth);
    }



    /// <summary>
    /// Determines if the specified <paramref name="value"/> is within the range from
    /// <paramref name="lowerBound"/> to <paramref name="upperBound"/>, with <paramref name="bounds"/>
    /// saying whether each bound is in the range.
    /// </summary>
    /// <remarks>
    /// <see cref="IsInRange{T}(T, T, T)"/> is this method with <see cref="RangeBounds.IncludeBoth"/>,
    /// and <see cref="IsBetween{T}(T, T, T)"/> is this method with <see cref="RangeBounds.ExcludeBoth"/>.
    /// Use this overload for a half-open range, such as a date range that includes its start and
    /// excludes its end.
    /// </remarks>
    /// <typeparam name="T">The type of the values being compared.</typeparam>
    /// <param name="value">The value to compare.</param>
    /// <param name="lowerBound">The lower bound of the range. It is passed to
    /// <see cref="IComparable{T}.CompareTo(T)"/> unchanged, so a <see langword="null"/>
    /// <paramref name="lowerBound"/> follows that type's contract: for a type that orders
    /// <see langword="null"/> before every other value, such as <see cref="string"/>, it means
    /// no lower limit.</param>
    /// <param name="upperBound">The upper bound of the range. It is passed to
    /// <see cref="IComparable{T}.CompareTo(T)"/> unchanged, so a <see langword="null"/>
    /// <paramref name="upperBound"/> follows that type's contract: for a type that orders
    /// <see langword="null"/> before every other value, such as <see cref="string"/>, no
    /// value is in the range.</param>
    /// <param name="bounds">Which bounds are excluded from the range. <see cref="RangeBounds.IncludeBoth"/>
    /// keeps both, <see cref="RangeBounds.ExcludeLower"/> and <see cref="RangeBounds.ExcludeUpper"/>
    /// drop one, and <see cref="RangeBounds.ExcludeBoth"/> drops both.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is above <paramref name="lowerBound"/>
    /// (or equal to it, unless <see cref="RangeBounds.ExcludeLower"/> is set) and below
    /// <paramref name="upperBound"/> (or equal to it, unless <see cref="RangeBounds.ExcludeUpper"/>
    /// is set); otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="bounds"/> is not one of the four <see cref="RangeBounds"/> values.
    /// </exception>
    /// <example>
    /// <code>
    /// using System;
    /// using Wolfgang.Extensions.IComparable;
    ///
    /// DateTime start = new DateTime(2026, 4, 1);
    /// DateTime end   = new DateTime(2026, 7, 1);
    ///
    /// // A half-open range: the start is in it, the end is not.
    /// bool first = start.IsInRange(start, end, RangeBounds.ExcludeUpper);   // true
    /// bool last  = end.IsInRange(start, end, RangeBounds.ExcludeUpper);     // false
    /// </code>
    /// </example>
    public static bool IsInRange<T>
    (
        this T value,
        T? lowerBound,
        T? upperBound,
        RangeBounds bounds
    ) where T : IComparable<T>
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (bounds < RangeBounds.IncludeBoth || bounds > RangeBounds.ExcludeBoth)
        {
            throw new ArgumentOutOfRangeException
            (
                nameof(bounds),
                bounds,
                "Must be RangeBounds.IncludeBoth, ExcludeLower, ExcludeUpper or ExcludeBoth."
            );
        }

        // Bitwise tests, not Enum.HasFlag, which boxes on .NET Framework.
        var lower = value.CompareTo(lowerBound!);
        var aboveLower = (bounds & RangeBounds.ExcludeLower) == RangeBounds.IncludeBoth
            ? 0 <= lower
            : 0 < lower;

        if (!aboveLower)
        {
            return false;
        }

        var upper = value.CompareTo(upperBound!);

        return (bounds & RangeBounds.ExcludeUpper) == RangeBounds.IncludeBoth
            ? upper <= 0
            : upper < 0;
    }
}
