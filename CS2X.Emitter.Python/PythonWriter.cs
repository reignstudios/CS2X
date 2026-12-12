using System.Text;

namespace CS2X.Emitter.Python;

/// <summary>
/// Indenting line builder for Python source. In Python the indentation is the block, so every
/// line of a program goes through here.
/// </summary>
internal sealed class PythonWriter
{
    private readonly StringBuilder _text = new();
    private int _indent;

    /// <summary>How many lines were written.</summary>
    public int Count { get; private set; }

    /// <summary>How deep the line that is written next is indented.</summary>
    public int Depth => _indent;

    public void Indent() => _indent++;

    public void Unindent()
    {
        if (_indent > 0) _indent--;
    }

    public void Line()
    {
        _text.Append('\n');
        Count++;
    }

    public void Line(string text)
    {
        _text.Append(' ', _indent * 4).Append(text).Append('\n');
        Count++;
    }

    /// <summary>Begins a block: "header:" and what follows is indented.</summary>
    public void Open(string header)
    {
        Line(header + ":");
        Indent();
    }

    public void Close() => Unindent();

    /// <summary>Appends text that is already formatted (the runtime file) as it is.</summary>
    public void Raw(string text)
    {
        foreach (string line in text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n'))
        {
            if (line.Length == 0) Line();
            else Line(line);
        }
    }

    public void Comment(string text)
    {
        Line("# " + SafeComment(text));
    }

    /// <summary>Text for a comment: one line of ASCII.</summary>
    public static string SafeComment(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            if (c == '\r' || c == '\n') builder.Append(' ');
            else if (c < ' ' || c > '~') builder.Append('?');
            else builder.Append(c);
        }
        return builder.ToString();
    }

    public override string ToString() => _text.ToString();
}
