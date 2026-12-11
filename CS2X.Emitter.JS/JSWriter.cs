using System.Text;

namespace CS2X.Emitter.JS;

/// <summary>
/// Indenting line builder for JavaScript source. Lines are kept apart until the text is asked
/// for, so a line that is already written can still get a label in front of it: whether a loop
/// needs one is only known after its body has been written (see "goto" in JSEmitter.Statements.cs).
/// </summary>
internal sealed class JSWriter
{
    private readonly List<(int Indent, string Text)> _lines = new();
    private int _indent;

    public int Count => _lines.Count;

    public void Indent() => _indent++;

    public void Unindent()
    {
        if (_indent > 0) _indent--;
    }

    public void Line()
    {
        _lines.Add((0, ""));
    }

    /// <summary>Writes a line and returns its number, for <see cref="Prefix"/>.</summary>
    public int Line(string text)
    {
        _lines.Add((_indent, text));
        return _lines.Count - 1;
    }

    /// <summary>Puts text in front of a line that was written earlier.</summary>
    public void Prefix(int line, string text)
    {
        (int indent, string old) = _lines[line];
        _lines[line] = (indent, text + old);
    }

    public int Open(string header)
    {
        int line = Line(header + " {");
        Indent();
        return line;
    }

    public void Close(string suffix = "")
    {
        Unindent();
        Line("}" + suffix);
    }

    /// <summary>Ends a block and begins the one that follows it: "} else {", "} catch (e) {".</summary>
    public void Reopen(string header)
    {
        Unindent();
        Line("} " + header + " {");
        Indent();
    }

    /// <summary>Appends the lines of another writer, indented to the current level.</summary>
    public void Append(JSWriter other)
    {
        foreach ((int indent, string text) in other._lines) _lines.Add((text.Length == 0 ? 0 : indent + _indent, text));
    }

    /// <summary>Appends text that is already formatted (the runtime file) as it is.</summary>
    public void Raw(string text)
    {
        foreach (string line in text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n')) _lines.Add((0, line.Length == 0 ? "" : new string(' ', _indent * 4) + line));
    }

    public void Comment(string text)
    {
        Line("/* " + SafeComment(text) + " */");
    }

    public static string SafeComment(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            if (c == '\r' || c == '\n') builder.Append(' ');
            else if (c < ' ' || c > '~') builder.Append('?');
            else builder.Append(c);
        }
        return builder.ToString().Replace("*/", "* /").Replace("/*", "/ *");
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        foreach ((int indent, string text) in _lines)
        {
            if (text.Length > 0) builder.Append(' ', indent * 4).Append(text);
            builder.Append('\n');
        }
        return builder.ToString();
    }
}