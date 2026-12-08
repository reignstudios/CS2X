using System.Text;

namespace CS2X.Emitter.C;

/// <summary>Indenting text builder for C source.</summary>
internal sealed class CWriter
{
    private readonly StringBuilder _builder = new();
    private int _indent;

    public int Length => _builder.Length;

    public void Indent() => _indent++;

    public void Unindent()
    {
        if (_indent > 0) _indent--;
    }

    public void Line()
    {
        _builder.Append('\n');
    }

    public void Line(string text)
    {
        if (text.Length > 0)
        {
            _builder.Append(' ', _indent * 4);
            _builder.Append(text);
        }
        _builder.Append('\n');
    }

    /// <summary>A label or preprocessor line: written without indentation.</summary>
    public void Flush(string text)
    {
        _builder.Append(text).Append('\n');
    }

    public void Open()
    {
        Line("{");
        Indent();
    }

    public void Close(string suffix = "")
    {
        Unindent();
        Line("}" + suffix);
    }

    /// <summary>Appends already formatted text, indenting each line to the current level.</summary>
    public void Block(string text)
    {
        if (text.Length == 0) return;
        foreach (string line in text.TrimEnd('\n').Split('\n'))
        {
            Line(line.TrimEnd('\r'));
        }
    }

    public void Raw(string text)
    {
        _builder.Append(text);
        if (text.Length > 0 && text[^1] != '\n') _builder.Append('\n');
    }

    /// <summary>A C comment. Text that would end the comment early is defused.</summary>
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

    public override string ToString() => _builder.ToString();
}
