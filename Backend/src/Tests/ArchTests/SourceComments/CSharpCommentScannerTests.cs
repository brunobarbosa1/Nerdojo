namespace Service.Kanban.Study.ArchTests.SourceComments;

[TestFixture]
public sealed class CSharpCommentScannerTests
{
    [Test]
    public void FindCommentLines_EveryCommentKind_ReturnsTheLineWhereEachStarts()
    {
        const string code = """
            /// <summary>documentacao</summary>
            public class A
            {
                // linha
                private int _b; /* bloco
                                   continua */
                /** documentacao em bloco */
                public int C => _b;
            }
            """;

        Assert.That(CSharpCommentScanner.FindCommentLines(code), Is.EqualTo(new[] { 1, 4, 5, 7 }));
    }

    [Test]
    public void FindCommentLines_MarkersInsideStrings_AreNotComments()
    {
        const string code = """
            public class A
            {
                private const string Url = "https://exemplo.com";
                private const string Sql = "SELECT 1; -- nao e comentario de C#";
                private const string Bloco = "/* tambem nao */";
            }
            """;

        Assert.That(CSharpCommentScanner.FindCommentLines(code), Is.Empty);
    }
}
