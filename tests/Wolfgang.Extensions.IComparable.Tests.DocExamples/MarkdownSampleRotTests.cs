using System.Text;
using Microsoft.CodeAnalysis;

namespace Wolfgang.Extensions.IComparable.Tests.DocExamples;

/// <summary>
/// Compiles every fenced <c>csharp</c> block in README.md and the documentation site's pages
/// against the real library assembly, so a sample that names a renamed or removed API fails
/// the build instead of misleading a reader.
/// </summary>
public sealed class MarkdownSampleRotTests
{
    /// <summary>
    /// The number of fenced <c>csharp</c> blocks in README.md and docfx_project/docs. Raise it
    /// when a sample is added, so that losing any one of them fails the build.
    /// </summary>
    private const int SampleFloor = 19;



    public static IEnumerable<object[]> Samples() =>
        MarkdownSampleSource.Extract().Select(sample => new object[] { sample });



    [Theory]
    [MemberData(nameof(Samples))]
    public void Markdown_sample_compiles(DocExample sample)
    {
        ArgumentNullException.ThrowIfNull(sample);

        var errors = DocExampleCompiler
            .CompileScript(sample)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

        Assert.Empty(errors);
    }



    [Fact]
    public void The_extractor_finds_at_least_as_many_samples_as_the_pages_are_known_to_hold()
    {
        // A scan that loses samples yields fewer theory cases, and the rest still pass.
        Assert.InRange(MarkdownSampleSource.Extract().Count(), SampleFloor, int.MaxValue);
    }
}



/// <summary>
/// Enumerates the fenced <c>csharp</c> blocks of README.md and docfx_project/docs/*.md.
/// </summary>
internal static class MarkdownSampleSource
{
    /// <summary>
    /// Namespaces every sample may use without a <c>using</c> directive. The first sample on
    /// each page shows the library's own directive; the later ones do not repeat it.
    /// </summary>
    internal static readonly string[] ImplicitUsings =
    {
        "System",
        "System.Collections.Generic",
        "Wolfgang.Extensions.IComparable",
    };



    public static IEnumerable<DocExample> Extract()
    {
        var srcDir = DocExampleSource.FindSrcDirectory(AppContext.BaseDirectory);
        var repoRoot = Path.GetFullPath(Path.Combine(srcDir, "..", ".."));
        var files = Directory
            .EnumerateFiles(Path.Combine(repoRoot, "docfx_project", "docs"), "*.md")
            .OrderBy(path => path, StringComparer.Ordinal)
            .Prepend(Path.Combine(repoRoot, "README.md"));

        return files.SelectMany(file => ExtractFromLines(file, File.ReadAllLines(file)));
    }



    internal static IEnumerable<DocExample> ExtractFromLines(string file, string[] lines)
    {
        var inSample = false;
        var sampleStartLine = 0;
        var buffer = new StringBuilder();

        for (var i = 0; i < lines.Length; i++)
        {
            var trimmed = lines[i].Trim();

            if (!inSample)
            {
                // Only a csharp fence opens a sample; any other fence, and its closing line,
                // falls through here and is skipped. A C# fence spelled another way would be
                // skipped the same way, and never compiled, so refuse it.
                if (trimmed.Equals("```cs", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.Equals("```c#", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException
                    (
                        $"{file}:{i + 1} opens a C# fence as '{trimmed}', which is not compiled. Use ```csharp."
                    );
                }

                inSample = trimmed.Equals("```csharp", StringComparison.OrdinalIgnoreCase);
                sampleStartLine = i + 2; // 1-based, first content line follows the fence
                buffer.Clear();
                continue;
            }

            if (trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                yield return new DocExample(file, sampleStartLine, buffer.ToString());
                inSample = false;
                continue;
            }

            buffer.AppendLine(lines[i]);
        }

        if (inSample)
        {
            throw new InvalidDataException
            (
                $"{file}:{sampleStartLine - 1} opens a csharp fence that is never closed, so the sample would not be compiled."
            );
        }
    }
}
