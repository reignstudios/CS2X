using System.Text;

namespace CS2X.Emitter.C;

/// <summary>Indenting text builder for C source.</summary>
internal sealed class CWriter
{
    private readonly StringBuilder _builder = new();
    private int _indent;

    /// <summary>
    /// The blocks that are open, innermost last: where the next declaration at the top of each
    /// goes, its indentation, and whether declarations go there at all.
    /// </summary>
    private readonly List<(int Offset, int Indent, bool Declares)> _blocks = new();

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

    /// <param name="declares">False for a block that <see cref="Declare"/> passes over: its declarations go to the block around it.</param>
    public void Open(bool declares = true)
    {
        Line("{");
        Indent();
        _blocks.Add((_builder.Length, _indent, declares));
    }

    public void Close(string suffix = "")
    {
        if (_blocks.Count > 0) _blocks.RemoveAt(_blocks.Count - 1);
        Unindent();
        Line("}" + suffix);
    }

    /// <summary>
    /// Writes a declaration at the top of the innermost block that is open and takes
    /// declarations, in front of what the block has so far and after the declarations written
    /// this way before: where C89 wants a declaration. False, and nothing is written, when no
    /// such block is open.
    /// </summary>
    public bool Declare(string text)
    {
        int at = _blocks.Count - 1;
        while (at >= 0 && !_blocks[at].Declares) at--;
        if (at < 0) return false;
        (int offset, int indent, bool _) = _blocks[at];
        string line = new string(' ', indent * 4) + text + "\n";
        _builder.Insert(offset, line);
        _blocks[at] = (offset + line.Length, indent, true);
        return true;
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
