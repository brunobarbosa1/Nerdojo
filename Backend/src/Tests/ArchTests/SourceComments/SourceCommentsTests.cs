namespace Service.Kanban.Study.ArchTests.SourceComments;

[TestFixture]
public sealed class SourceCommentsTests
{
    private static readonly string SourceRoot = Path.Combine(SolutionLayout.FindSolutionRoot(), "src");

    [Test]
    public void SourceFiles_HaveNoComments()
    {
        var comments = FindComments("*.cs", CSharpCommentScanner.FindCommentLines)
            .Concat(FindComments("*.sql", SqlCommentScanner.FindCommentLines))
            .ToList();

        Assert.That(
            comments,
            Is.Empty,
            $"Rule violated: code has no comments (ADR 0035). Rename or extract a method; decisions go to an ADR.{Environment.NewLine}Comments found:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", comments)}");
    }

    private static IEnumerable<string> FindComments(string pattern, Func<string, IReadOnlyList<int>> findCommentLines) =>
        Directory.EnumerateFiles(SourceRoot, pattern, SearchOption.AllDirectories)
            .Where(path => !IsBuildOutput(path))
            .Order(StringComparer.Ordinal)
            .SelectMany(path => findCommentLines(File.ReadAllText(path))
                .Select(line => $"{Path.GetRelativePath(SourceRoot, path)}:{line}"));

    private static bool IsBuildOutput(string path) =>
        Path.GetRelativePath(SourceRoot, path)
            .Split(Path.DirectorySeparatorChar)
            .Any(segment => segment is "bin" or "obj");
}
