using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Service.Kanban.Study.ArchTests.SourceComments;

internal static class CSharpCommentScanner
{
    private static readonly HashSet<SyntaxKind> CommentKinds =
    [
        SyntaxKind.SingleLineCommentTrivia,
        SyntaxKind.MultiLineCommentTrivia,
        SyntaxKind.SingleLineDocumentationCommentTrivia,
        SyntaxKind.MultiLineDocumentationCommentTrivia,
    ];

    public static IReadOnlyList<int> FindCommentLines(string code) =>
        CSharpSyntaxTree.ParseText(code)
            .GetRoot()
            .DescendantTrivia(descendIntoTrivia: true)
            .Where(trivia => CommentKinds.Contains(trivia.Kind()))
            .Select(trivia => trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1)
            .Distinct()
            .Order()
            .ToList();
}
