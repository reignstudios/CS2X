using System.Text;

namespace CS2X.Emitter.BrightScript;

/// <summary>
/// Indenting line builder for BrightScript source. A block of BrightScript ends with a line of
/// its own ("end if", "end while", "end function"), so indentation is for the reader only.
/// </summary>
internal sealed class BrightScriptWriter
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

    /// <summary>Begins a block: the header, and what follows is indented.</summary>
    public void Open(string header)
    {
        Line(header);
        Indent();
    }

    /// <summary>Ends a block with its closing line ("end if").</summary>
    public void Close(string end)
    {
        Unindent();
        Line(end);
    }

    /// <summary>Ends a part of a block and begins the next ("else", "catch e").</summary>
    public void Next(string header)
    {
        Unindent();
        Line(header);
        Indent();
    }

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
        Line("' " + SafeComment(text));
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
