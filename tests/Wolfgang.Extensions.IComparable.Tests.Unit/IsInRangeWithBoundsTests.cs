using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Extensions.IComparable.Tests.Unit;

public class IsInRangeWithBoundsTests
{

    [Theory]
    [InlineData(0, RangeBounds.IncludeBoth, false)]
    [InlineData(1, RangeBounds.IncludeBoth, true)]
    [InlineData(5, RangeBounds.IncludeBoth, true)]
    [InlineData(10, RangeBounds.IncludeBoth, true)]
    [InlineData(11, RangeBounds.IncludeBoth, false)]
    [InlineData(0, RangeBounds.ExcludeLower, false)]
    [InlineData(1, RangeBounds.ExcludeLower, false)]
    [InlineData(5, RangeBounds.ExcludeLower, true)]
    [InlineData(10, RangeBounds.ExcludeLower, true)]
    [InlineData(11, RangeBounds.ExcludeLower, false)]
    [InlineData(0, RangeBounds.ExcludeUpper, false)]
    [InlineData(1, RangeBounds.ExcludeUpper, true)]
    [InlineData(5, RangeBounds.ExcludeUpper, true)]
    [InlineData(10, RangeBounds.ExcludeUpper, false)]
    [InlineData(11, RangeBounds.ExcludeUpper, false)]
    [InlineData(0, RangeBounds.ExcludeBoth, false)]
    [InlineData(1, RangeBounds.ExcludeBoth, false)]
    [InlineData(5, RangeBounds.ExcludeBoth, true)]
    [InlineData(10, RangeBounds.ExcludeBoth, false)]
    [InlineData(11, RangeBounds.ExcludeBoth, false)]
    public void IsInRange_when_called_with_bounds_on_integers_returns_expected_result(int value, RangeBounds bounds, bool expectedValue)
    {
        Assert.Equal(expectedValue, value.IsInRange(1, 10, bounds));
    }



    [Theory]
    [InlineData("2026/03/31", false)]
    [InlineData("2026/04/01", true)]
    [InlineData("2026/06/30", true)]
    [InlineData("2026/07/01", false)]
    public void IsInRange_when_bounds_is_ExcludeUpper_on_dates_keeps_the_start_and_drops_the_end(string day, bool expectedValue)
    {
        var value = DateTime.Parse(day, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expectedValue, value.IsInRange(new DateTime(2026, 4, 1), new DateTime(2026, 7, 1), RangeBounds.ExcludeUpper));
    }



    [Theory]
    [InlineData(RangeBounds.IncludeBoth, true)]
    [InlineData(RangeBounds.ExcludeLower, false)]
    [InlineData(RangeBounds.ExcludeUpper, false)]
    [InlineData(RangeBounds.ExcludeBoth, false)]
    public void IsInRange_when_value_equals_both_bounds_is_in_range_only_when_both_are_included(RangeBounds bounds, bool expectedValue)
    {
        Assert.Equal(expectedValue, 5.IsInRange(5, 5, bounds));
    }



    [Theory]
    [InlineData(RangeBounds.IncludeBoth)]
    [InlineData(RangeBounds.ExcludeLower)]
    [InlineData(RangeBounds.ExcludeUpper)]
    [InlineData(RangeBounds.ExcludeBoth)]
    public void IsInRange_when_bounds_are_inverted_returns_false(RangeBounds bounds)
    {
        Assert.False(5.IsInRange(10, 1, bounds));
    }



    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(int.MaxValue)]
    [InlineData(int.MinValue)]
    public void IsInRange_when_bounds_is_not_a_defined_value_throws_argument_out_of_range_exception(int bounds)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => 5.IsInRange(1, 10, (RangeBounds)bounds));

        Assert.Equal("bounds", ex.ParamName);
    }



    [Fact]
    public void IsInRange_when_bounds_is_not_a_defined_value_reports_the_value()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => 5.IsInRange(1, 10, (RangeBounds)4));

        Assert.Equal((RangeBounds)4, ex.ActualValue);
    }



    [Fact]
    public void IsInRange_when_bounds_is_not_a_defined_value_names_the_defined_values_in_the_message()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => 5.IsInRange(1, 10, (RangeBounds)4));

        Assert.StartsWith
        (
            "Must be RangeBounds.IncludeBoth, ExcludeLower, ExcludeUpper or ExcludeBoth.",
            ex.Message,
            StringComparison.Ordinal
        );
    }



    [Fact]
    public void IsInRange_when_value_is_null_throws_argument_null_exception()
    {
        string? value = null;

        var ex = Assert.Throws<ArgumentNullException>(() => value!.IsInRange("a", "z", RangeBounds.ExcludeUpper));

        Assert.Equal("value", ex.ParamName);
    }



    [Fact]
    public void IsInRange_when_value_is_null_and_bounds_is_undefined_throws_argument_null_exception()
    {
        string? value = null;

        Assert.Throws<ArgumentNullException>(() => value!.IsInRange("a", "z", (RangeBounds)4));
    }



    [Fact]
    public void IsInRange_when_bounds_is_default_includes_both_bounds()
    {
        Assert.True(1.IsInRange(1, 10, default));
    }



    [Theory]
    [InlineData(RangeBounds.IncludeBoth)]
    [InlineData(RangeBounds.ExcludeLower)]
    [InlineData(RangeBounds.ExcludeUpper)]
    [InlineData(RangeBounds.ExcludeBoth)]
    public void IsInRange_when_lowerBound_is_null_defers_to_CompareTo_contract(RangeBounds bounds)
    {
        // string.CompareTo(null) returns +1, so a null lower bound is no lower limit.
        Assert.True("m".IsInRange(null!, "z", bounds));
    }



    [Theory]
    [InlineData(RangeBounds.IncludeBoth)]
    [InlineData(RangeBounds.ExcludeLower)]
    [InlineData(RangeBounds.ExcludeUpper)]
    [InlineData(RangeBounds.ExcludeBoth)]
    public void IsInRange_when_upperBound_is_null_defers_to_CompareTo_contract(RangeBounds bounds)
    {
        // string.CompareTo(null) returns +1, so nothing is at or below a null upper bound.
        Assert.False("m".IsInRange("a", null!, bounds));
    }



    [Fact]
    public void IsInRange_when_value_is_below_the_lower_bound_does_not_compare_to_the_upper_bound()
    {
        var value = new CountingComparable(0);

        Assert.False(value.IsInRange(new CountingComparable(1), new CountingComparable(10), RangeBounds.IncludeBoth));
        Assert.Equal(1, value.CompareCount);
    }



    [Fact]
    public void IsBetween_is_IsInRange_with_ExcludeBoth()
    {
        for (var value = 0; value <= 11; value++)
        {
            Assert.Equal(value.IsInRange(1, 10, RangeBounds.ExcludeBoth), value.IsBetween(1, 10));
        }
    }



    [Fact]
    public void IsInRange_without_bounds_is_IsInRange_with_IncludeBoth()
    {
        for (var value = 0; value <= 11; value++)
        {
            Assert.Equal(value.IsInRange(1, 10, RangeBounds.IncludeBoth), value.IsInRange(1, 10));
        }
    }



    [SuppressMessage("Design", "MA0096:A class that implements IComparable<T> or IComparable should also implement IEquatable<T>", Justification = "Test-only helper; it only counts CompareTo calls.")]
    [SuppressMessage("Design", "MA0097:A class that implements IComparable<T> or IComparable should override comparison operators", Justification = "Test-only helper; comparison operators are never invoked.")]
    private sealed class CountingComparable : IComparable<CountingComparable>
    {
        private readonly int _value;



        public CountingComparable(int value)
        {
            _value = value;
        }



        public int CompareCount { get; private set; }



        public int CompareTo(CountingComparable? other)
        {
            CompareCount++;
            return _value.CompareTo(other!._value);
        }
    }
}
