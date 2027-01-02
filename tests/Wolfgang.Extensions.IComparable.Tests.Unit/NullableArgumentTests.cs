using System;

namespace Wolfgang.Extensions.IComparable.Tests.Unit;

/// <summary>
/// Passes nullable variables, without the null-forgiving operator, to the parameters documented
/// to accept <see langword="null"/>. The project builds with nullable warnings as errors, so these
/// tests stop compiling if one of those parameters loses its nullable annotation.
/// </summary>
public class NullableArgumentTests
{
    [Fact]
    public void IsBetween_accepts_a_nullable_lower_bound_variable()
    {
        string? lower = null;

        Assert.True("m".IsBetween(lower, "z"));
    }



    [Fact]
    public void IsBetween_accepts_a_nullable_upper_bound_variable()
    {
        string? upper = null;

        Assert.False("m".IsBetween("a", upper));
    }



    [Fact]
    public void IsInRange_accepts_a_nullable_lower_bound_variable()
    {
        string? lower = null;

        Assert.True("m".IsInRange(lower, "z"));
    }



    [Fact]
    public void IsInRange_accepts_a_nullable_upper_bound_variable()
    {
        string? upper = null;

        Assert.False("m".IsInRange("a", upper));
    }



    [Fact]
    public void IsInRange_with_bounds_accepts_a_nullable_lower_bound_variable()
    {
        string? lower = null;

        Assert.True("m".IsInRange(lower, "z", RangeBounds.ExcludeUpper));
    }



    [Fact]
    public void IsInRange_with_bounds_accepts_a_nullable_upper_bound_variable()
    {
        string? upper = null;

        Assert.False("m".IsInRange("a", upper, RangeBounds.ExcludeLower));
    }



    [Fact]
    public void IsGreaterThan_accepts_a_nullable_other_variable()
    {
        string? other = null;

        Assert.True("m".IsGreaterThan(other));
    }



    [Fact]
    public void IsGreaterThanOrEqualTo_accepts_a_nullable_other_variable()
    {
        string? other = null;

        Assert.True("m".IsGreaterThanOrEqualTo(other));
    }



    [Fact]
    public void IsLessThan_accepts_a_nullable_other_variable()
    {
        string? other = null;

        Assert.False("m".IsLessThan(other));
    }



    [Fact]
    public void IsLessThanOrEqualTo_accepts_a_nullable_other_variable()
    {
        string? other = null;

        Assert.False("m".IsLessThanOrEqualTo(other));
    }



    [Fact]
    public void Clamp_accepts_a_nullable_minimum_variable()
    {
        string? minimum = null;

        string clamped = "m".Clamp(minimum, "z");

        Assert.Equal("m", clamped);
    }



    [Fact]
    public void Clamp_accepts_a_nullable_maximum_variable_and_rejects_a_null_maximum_above_a_minimum()
    {
        string? maximum = null;

        Assert.Throws<ArgumentException>(() => "m".Clamp("a", maximum));
    }
}
