using System.Reflection;
using FsCheck.Xunit;

namespace Wolfgang.Extensions.IComparable.Tests.Fuzz;

public class FuzzPropertyAttributeTests
{
    [Theory]
    [InlineData(null, FuzzPropertyAttribute.DefaultMaxTest)]
    [InlineData("", FuzzPropertyAttribute.DefaultMaxTest)]
    [InlineData("abc", FuzzPropertyAttribute.DefaultMaxTest)]
    [InlineData("0", FuzzPropertyAttribute.DefaultMaxTest)]
    [InlineData("-5", FuzzPropertyAttribute.DefaultMaxTest)]
    [InlineData("1", 1)]
    [InlineData("100000", 100_000)]
    public void ResolveMaxTest_when_value_is_given_returns_expected_case_count(string? value, int expected)
    {
        Assert.Equal(expected, FuzzPropertyAttribute.ResolveMaxTest(value));
    }



    [Fact]
    public void Constructor_when_called_takes_MaxTest_from_FSCHECK_MAX_TESTS()
    {
        Assert.Equal
        (
            FuzzPropertyAttribute.ResolveMaxTest(Environment.GetEnvironmentVariable("FSCHECK_MAX_TESTS")),
            new FuzzPropertyAttribute().MaxTest
        );
    }



    [Fact]
    public void Every_property_in_this_project_takes_its_case_count_from_FSCHECK_MAX_TESTS()
    {
        // A plain [Property] ignores FSCHECK_MAX_TESTS, so the weekly fuzz.yaml run would
        // silently leave it at FsCheck's default of 100 cases.
        const BindingFlags anyMethod = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            | BindingFlags.Static | BindingFlags.DeclaredOnly;

        var properties = typeof(FuzzPropertyAttribute).Assembly
            .GetTypes()
            .SelectMany(type => type.GetMethods(anyMethod))
            .Select(method => (Method: method, Attribute: method.GetCustomAttribute<PropertyAttribute>()))
            .Where(property => property.Attribute is not null)
            .ToArray();

        Assert.NotEmpty(properties);

        var plain = properties
            .Where(property => property.Attribute is not FuzzPropertyAttribute)
            .Select(property => $"{property.Method.DeclaringType?.Name}.{property.Method.Name}")
            .ToArray();

        Assert.True
        (
            plain.Length == 0,
            $"{plain.Length} method(s) use [Property] instead of [FuzzProperty]:\n{string.Join("\n", plain)}"
        );
    }
}
