namespace Service.Kanban.Study.ArchTests.SourceComments;

[TestFixture]
public sealed class SqlCommentScannerTests
{
    [Test]
    public void FindCommentLines_LineComment_ReturnsItsLine()
    {
        const string sql = "CREATE SCHEMA quadro;\n-- schema do quadro\nSELECT 1;";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public void FindCommentLines_LineCommentAfterCode_ReturnsItsLine()
    {
        const string sql = "SELECT 1; -- um\nSELECT 2;";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.EqualTo(new[] { 1 }));
    }

    [Test]
    public void FindCommentLines_BlockComment_ReturnsTheLineWhereItStarts()
    {
        const string sql = "SELECT 1;\n/* bloco\n   de duas linhas */\nSELECT 2;";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public void FindCommentLines_NestedBlockComment_EndsOnlyAtTheOuterClose()
    {
        const string sql = "/* fora /* dentro */ ainda fora -- nada aqui */\nSELECT 1; -- depois";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.EqualTo(new[] { 1, 2 }));
    }

    [Test]
    public void FindCommentLines_MarkersInsideStringLiteral_AreNotComments()
    {
        const string sql = "SELECT '-- nao', 'a /* b */ c', 'it''s -- ainda string';";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.Empty);
    }

    [Test]
    public void FindCommentLines_MarkersInsideQuotedIdentifier_AreNotComments()
    {
        const string sql = "SELECT 1 AS \"a--b\", 2 AS \"c\"\"/*d\";";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.Empty);
    }

    [Test]
    public void FindCommentLines_MarkersInsideDollarQuotedBody_AreNotComments()
    {
        const string sql = "CREATE FUNCTION f() RETURNS int AS $corpo$\n  SELECT 1; -- dentro do corpo\n$corpo$ LANGUAGE sql;\nDO $$ BEGIN /* x */ END $$;";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.Empty);
    }

    [Test]
    public void FindCommentLines_PositionalParameter_IsNotADollarQuote()
    {
        const string sql = "SELECT $1; -- parametro";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.EqualTo(new[] { 1 }));
    }

    [Test]
    public void FindCommentLines_SqlWithoutComments_ReturnsEmpty()
    {
        const string sql = "CREATE SCHEMA IF NOT EXISTS quadro;\nSELECT 10 - 1, 4 / 2 * 3;";

        Assert.That(SqlCommentScanner.FindCommentLines(sql), Is.Empty);
    }
}
