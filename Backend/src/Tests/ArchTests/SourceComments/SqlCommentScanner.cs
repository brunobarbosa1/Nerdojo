namespace Service.Kanban.Study.ArchTests.SourceComments;

internal static class SqlCommentScanner
{
    public static IReadOnlyList<int> FindCommentLines(string sql)
    {
        var commentLines = new List<int>();
        var line = 1;
        var position = 0;

        while (position < sql.Length)
        {
            if (StartsWith(sql, position, "--"))
            {
                commentLines.Add(line);
                position = SkipToEndOfLine(sql, position);
            }
            else if (StartsWith(sql, position, "/*"))
            {
                commentLines.Add(line);
                position = SkipNestedBlockComment(sql, position, ref line);
            }
            else if (sql[position] is '\'' or '"')
            {
                position = SkipQuoted(sql, position, sql[position], ref line);
            }
            else if (TryReadDollarQuoteTag(sql, position, out var tag))
            {
                position = SkipDollarQuoted(sql, position, tag, ref line);
            }
            else
            {
                line += sql[position] == '\n' ? 1 : 0;
                position++;
            }
        }

        return commentLines;
    }

    private static bool StartsWith(string sql, int position, string value) =>
        string.CompareOrdinal(sql, position, value, 0, value.Length) == 0;

    private static int SkipToEndOfLine(string sql, int position)
    {
        var endOfLine = sql.IndexOf('\n', position);
        return endOfLine < 0 ? sql.Length : endOfLine;
    }

    private static int SkipNestedBlockComment(string sql, int position, ref int line)
    {
        var depth = 0;
        while (position < sql.Length)
        {
            if (StartsWith(sql, position, "/*"))
            {
                depth++;
                position += 2;
            }
            else if (StartsWith(sql, position, "*/"))
            {
                depth--;
                position += 2;
                if (depth == 0)
                {
                    return position;
                }
            }
            else
            {
                line += sql[position] == '\n' ? 1 : 0;
                position++;
            }
        }

        return position;
    }

    private static int SkipQuoted(string sql, int position, char quote, ref int line)
    {
        position++;
        while (position < sql.Length)
        {
            if (sql[position] == quote)
            {
                var isEscapedQuote = position + 1 < sql.Length && sql[position + 1] == quote;
                position += isEscapedQuote ? 2 : 1;
                if (!isEscapedQuote)
                {
                    return position;
                }
            }
            else
            {
                line += sql[position] == '\n' ? 1 : 0;
                position++;
            }
        }

        return position;
    }

    private static bool TryReadDollarQuoteTag(string sql, int position, out string tag)
    {
        tag = string.Empty;
        if (sql[position] != '$' || (position > 0 && IsIdentifierCharacter(sql[position - 1])))
        {
            return false;
        }

        var end = position + 1;
        if (end < sql.Length && char.IsDigit(sql[end]))
        {
            return false;
        }

        while (end < sql.Length && IsIdentifierCharacter(sql[end]))
        {
            end++;
        }

        if (end >= sql.Length || sql[end] != '$')
        {
            return false;
        }

        tag = sql[position..(end + 1)];
        return true;
    }

    private static int SkipDollarQuoted(string sql, int position, string tag, ref int line)
    {
        var bodyStart = position + tag.Length;
        var closing = sql.IndexOf(tag, bodyStart, StringComparison.Ordinal);
        var end = closing < 0 ? sql.Length : closing + tag.Length;
        line += sql.AsSpan(position, end - position).Count('\n');
        return end;
    }

    private static bool IsIdentifierCharacter(char character) => char.IsLetterOrDigit(character) || character == '_';
}
