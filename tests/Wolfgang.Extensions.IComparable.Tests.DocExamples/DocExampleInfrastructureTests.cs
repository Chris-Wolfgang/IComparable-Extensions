using Xunit.Sdk;

namespace Wolfgang.Extensions.IComparable.Tests.DocExamples;

/// <summary>
/// Exercises the paths of the doc-example harness that a green
/// <see cref="DocExampleRotTests"/> run never reaches on its own: the
/// "src project not found" failure, the one-line <c>&lt;code&gt;</c> failure, the Markdown
/// extraction and its compile failure, and the xunit serialization round-trip that a
/// discovery/execution split relies on.
/// </summary>
public sealed class DocExampleInfrastructureTests
{
    [Fact]
    public void FindSrcDirectory_when_no_ancestor_contains_the_src_project_throws_DirectoryNotFoundException()
    {
        // A directory that does not exist under the temp folder: DirectoryInfo walks
        // its parents without touching it, and no ancestor of the temp folder holds
        // src/Wolfgang.Extensions.IComparable/.
        var startDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        var exception = Assert.Throws<DirectoryNotFoundException>
        (
            () => DocExampleSource.FindSrcDirectory(startDirectory)
        );

        Assert.Contains(startDirectory, exception.Message, StringComparison.Ordinal);
    }



    [Theory]
    [InlineData("/// <example>", "/// <code>int x = 1;</code>", "/// </example>")]
    [InlineData("/// <summary>One line.</summary>", "/// <example><code>int x = 1;</code></example>", "public int X;")]
    public void A_code_element_that_opens_and_closes_on_one_line_fails_the_extraction(params string[] lines)
    {
        var exception = Assert.Throws<InvalidDataException>
        (
            () => DocExampleSource.ExtractFromLines("Sample.cs", lines).ToArray()
        );

        Assert.Contains("Sample.cs:2", exception.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void Only_csharp_fences_are_extracted_from_a_Markdown_page()
    {
        string[] lines =
        {
            "# Page",
            "```bash",
            "dotnet add package Example",
            "```",
            "Text.",
            "```csharp",
            "int x = 1;",
            "```",
        };

        var sample = Assert.Single(MarkdownSampleSource.ExtractFromLines("Page.md", lines));

        Assert.Equal
        (
            ("Page.md", 7, "int x = 1;"),
            (sample.File, sample.Line, sample.Code.Trim())
        );
    }



    [Fact]
    public void A_Markdown_sample_that_calls_a_member_the_library_does_not_have_fails_to_compile()
    {
        var sample = new DocExample("Page.md", 7, "bool gone = 5.IsNoLongerHere(1, 10);");

        var errors = DocExampleCompiler
            .CompileScript(sample)
            .Where(diagnostic => diagnostic.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error)
            .Select(diagnostic => diagnostic.ToString());

        Assert.Contains(errors, error => error.StartsWith("Page.md(7,", StringComparison.Ordinal));
    }



    [Fact]
    public void DocExample_when_round_tripped_through_xunit_serialization_preserves_every_property()
    {
        var original = new DocExample("IComparableExtensions.cs", 42, "var inRange = 5.IsInRange(1, 10);");

        var copy = SerializationHelper.Deserialize<DocExample>
        (
            SerializationHelper.Serialize(original)
        );

        Assert.Equal
        (
            (original.File, original.Line, original.Code),
            (copy.File, copy.Line, copy.Code)
        );
    }
}
