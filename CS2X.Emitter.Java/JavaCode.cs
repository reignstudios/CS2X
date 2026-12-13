using System.Globalization;
using System.Text;

namespace CS2X.Emitter.Java;

/// <summary>Indenting line builder for Java source.</summary>
internal sealed class JavaWriter
{
    private readonly StringBuilder _text = new();
    private int _indent;

    public void Indent() => _indent++;

    public void Unindent()
    {
        if (_indent > 0) _indent--;
    }

    public void Line()
    {
        _text.Append('\n');
    }

    public void Line(string text)
    {
        if (text.Length > 0) _text.Append(' ', _indent * 4).Append(text);
        _text.Append('\n');
    }

    public void Open(string header)
    {
        Line(header + " {");
        Indent();
    }

    public void Close(string suffix = "")
    {
        Unindent();
        Line("}" + suffix);
    }

    /// <summary>Ends a block and begins the one that follows it: "} else {", "} catch (E e) {".</summary>
    public void Reopen(string header)
    {
        Unindent();
        Line("} " + header + " {");
        Indent();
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

        // "\u" begins a Unicode escape everywhere in a Java source, in a comment too.
        return builder.ToString().Replace("*/", "* /").Replace("/*", "/ *").Replace("\\u", "\\ u");
    }

    public override string ToString() => _text.ToString();
}

// -------------------------------------------------------------------------------------------------
// The statements of a method
//
// The statements of a method are a tree before they are text, for one reason: Java refuses a
// method that has a statement it can prove is never reached, and one whose end can be reached
// without a result (the Java Language Specification, 14.22). What C# calls reachable is not
// what Java calls reachable once a method is lowered (a goto is a labeled block or a loop, a
// switch over a long is a chain of ifs), so the emitter writes what the code means, and this
// tree decides by Java's own rules what of it Java will accept:
//
//   * a statement Java cannot reach is taken out (it never runs);
//   * the caller is told whether the end of the method can be reached, and writes a "return"
//     there when it can.
//
// The rules are those of 14.22, for the statements the emitter writes. A loop condition is
// "constant true" only when the emitter wrote the literal: it never writes any other constant
// expression as a condition.
// -------------------------------------------------------------------------------------------------

internal abstract class JStatement
{
}

/// <summary>A statement that is one line: an expression statement.</summary>
internal sealed class JLine : JStatement
{
    public JLine(string text) => Text = text;
    public string Text { get; }
}

/// <summary>A comment on a line of its own.</summary>
internal sealed class JComment : JStatement
{
    public JComment(string text) => Text = text;
    public string Text { get; }
}

internal enum JJumpKind
{
    Break,
    Continue,
    Return,
    Throw
}

/// <summary>break, continue, return and throw: statements that do not complete.</summary>
internal sealed class JJump : JStatement
{
    public JJump(JJumpKind kind, string? value, JTarget? target)
    {
        Kind = kind;
        Value = value;
        Target = target;
    }

    public JJumpKind Kind { get; }

    /// <summary>What is returned or thrown.</summary>
    public string? Value { get; }

    /// <summary>What a break leaves or a continue continues. The label is written when Java would mean something else without it.</summary>
    public JTarget? Target { get; }
}

internal sealed class JBlock : JStatement
{
    public List<JStatement> Statements { get; } = new();

    /// <summary>
    /// True for a block that is a statement and is written with braces: a block the program
    /// wrote between other statements, or a scope the emitter needs for a variable it declares.
    /// </summary>
    public bool Braces { get; set; }

    public void Add(JStatement statement) => Statements.Add(statement);
    public void Add(string line) => Statements.Add(new JLine(line));
}

/// <summary>A statement a break can leave or a continue can continue.</summary>
internal abstract class JTarget : JStatement
{
    public JBlock Body { get; } = new();

    /// <summary>True when a break that Java can reach leaves this statement.</summary>
    public bool Broken;

    /// <summary>True when a continue that Java can reach continues this loop.</summary>
    public bool Continued;

    public bool NeedsLabel;
    public string? Label;
}

internal sealed class JIf : JStatement
{
    public JIf(string condition) => Condition = condition;
    public string Condition { get; }
    public JBlock Then { get; } = new();
    public JBlock? Else { get; set; }
}

internal enum JLoopKind
{
    While,
    DoWhile,
    For
}

internal sealed class JLoop : JTarget
{
    public JLoop(JLoopKind kind, string? condition)
    {
        Kind = kind;
        Condition = condition;
    }

    public JLoopKind Kind { get; }

    /// <summary>The condition, or null for a loop that only a jump leaves ("constant true").</summary>
    public string? Condition { get; }

    /// <summary>What "for" does after each round.</summary>
    public string Update { get; set; } = "";

    /// <summary>A "for": what its header starts with ("i = 0"); empty where the initializers are statements in front of the loop.</summary>
    public string Initializers { get; set; } = "";
}

/// <summary>A block with a label: what a goto forward leaves.</summary>
internal sealed class JLabeled : JTarget
{
}

internal sealed class JCase
{
    public List<string> Labels { get; } = new();
    public bool IsDefault { get; set; }
    public JBlock Body { get; } = new();
}

/// <summary>
/// A switch. With arrows no case falls into the next (a switch of C#); without, every case does
/// (the states of a goto).
/// </summary>
internal sealed class JSwitch : JTarget
{
    public JSwitch(string value, bool arrows)
    {
        Value = value;
        Arrows = arrows;
    }

    public string Value { get; }
    public bool Arrows { get; }
    public List<JCase> Cases { get; } = new();
}

internal sealed class JTry : JStatement
{
    public JBlock Body { get; } = new();
    public List<(string Header, JBlock Body)> Catches { get; } = new();
    public JBlock? Finally { get; set; }
}

internal sealed class JSynchronized : JStatement
{
    public JSynchronized(string monitor) => Monitor = monitor;
    public string Monitor { get; }
    public JBlock Body { get; } = new();
}

/// <summary>Decides what Java can reach, and writes the statements.</summary>
internal static class JavaCode
{
    // ---------------------------------------------------------------------------------------------
    // 14.22: what can complete normally
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Takes out of a block what Java cannot reach, and says whether the block can complete
    /// normally: whether what follows it can be reached.
    /// </summary>
    public static bool Prune(JBlock block)
    {
        return Completes(block, new List<object>());
    }

    /// <summary>A try statement whose finally block cannot complete: no jump out of it arrives.</summary>
    private sealed class Barrier
    {
    }

    private static bool Completes(JBlock block, List<object> scopes)
    {
        for (int i = 0; i < block.Statements.Count; i++)
        {
            if (Completes(block.Statements[i], scopes)) continue;
            block.Statements.RemoveRange(i + 1, block.Statements.Count - i - 1);
            return false;
        }
        return true;
    }

    private static bool Completes(JStatement statement, List<object> scopes)
    {
        switch (statement)
        {
            case JLine:
            case JComment:
                return true;

            case JJump jump:
                if (jump.Target != null)
                {
                    // A jump through a finally block that cannot complete does not arrive.
                    int target = scopes.LastIndexOf(jump.Target);
                    bool blocked = false;
                    for (int i = scopes.Count - 1; i > target; i--) blocked |= scopes[i] is Barrier;
                    if (!blocked)
                    {
                        if (jump.Kind == JJumpKind.Break) jump.Target.Broken = true;
                        else jump.Target.Continued = true;
                    }
                }
                return false;

            case JBlock block:
                return Completes(block, scopes);

            case JIf conditional:
                {
                    bool then = Completes(conditional.Then, scopes);
                    if (conditional.Else == null) return true;
                    bool otherwise = Completes(conditional.Else, scopes);
                    return then || otherwise;
                }

            case JLoop loop:
                {
                    scopes.Add(loop);
                    bool body = Completes(loop.Body, scopes);
                    scopes.RemoveAt(scopes.Count - 1);
                    if (loop.Kind == JLoopKind.DoWhile) return ((body || loop.Continued) && loop.Condition != null) || loop.Broken;
                    return loop.Condition != null || loop.Broken;
                }

            case JLabeled labeled:
                {
                    scopes.Add(labeled);
                    bool body = Completes(labeled.Body, scopes);
                    scopes.RemoveAt(scopes.Count - 1);
                    return body || labeled.Broken;
                }

            case JSwitch choice:
                {
                    scopes.Add(choice);
                    bool any = false;
                    bool hasDefault = false;
                    bool last = true;
                    foreach (JCase each in choice.Cases)
                    {
                        // Every case can be reached: it has a label.
                        last = Completes(each.Body, scopes);
                        any |= last;
                        hasDefault |= each.IsDefault;
                    }
                    scopes.RemoveAt(scopes.Count - 1);
                    if (choice.Broken || !hasDefault || choice.Cases.Count == 0) return true;
                    return choice.Arrows ? any : last;
                }

            case JTry attempt:
                {
                    // The finally block first: whether it completes decides what the jumps of the others mean.
                    bool final = attempt.Finally == null || Completes(attempt.Finally, scopes);
                    if (!final) scopes.Add(new Barrier());
                    bool any = Completes(attempt.Body, scopes);
                    foreach ((string _, JBlock handler) in attempt.Catches) any |= Completes(handler, scopes);
                    if (!final) scopes.RemoveAt(scopes.Count - 1);
                    return any && final;
                }

            case JSynchronized locked:
                return Completes(locked.Body, scopes);

            default:
                throw new JavaEmitException($"Internal error: the statement '{statement.GetType().Name}' is not known.");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Labels
    //
    // A break without a label leaves the innermost loop or switch, a continue continues the
    // innermost loop. Where that is not what the jump means, its target gets a label. A labeled
    // block always has one.
    // ---------------------------------------------------------------------------------------------

    private static void FindLabels(JBlock block, List<JTarget> enclosing)
    {
        foreach (JStatement statement in block.Statements) FindLabels(statement, enclosing);
    }

    private static void FindLabels(JStatement statement, List<JTarget> enclosing)
    {
        switch (statement)
        {
            case JJump { Target: { } target } jump:
                {
                    JTarget? plain = null;
                    for (int i = enclosing.Count - 1; i >= 0 && plain == null; i--)
                    {
                        if (enclosing[i] is JLoop || (jump.Kind == JJumpKind.Break && enclosing[i] is JSwitch)) plain = enclosing[i];
                    }
                    if (!ReferenceEquals(plain, target)) target.NeedsLabel = true;
                    break;
                }
            case JBlock block:
                FindLabels(block, enclosing);
                break;
            case JIf conditional:
                FindLabels(conditional.Then, enclosing);
                if (conditional.Else != null) FindLabels(conditional.Else, enclosing);
                break;
            case JSwitch choice:
                enclosing.Add(choice);
                foreach (JCase each in choice.Cases) FindLabels(each.Body, enclosing);
                enclosing.RemoveAt(enclosing.Count - 1);
                break;
            case JTarget target:
                enclosing.Add(target);
                FindLabels(target.Body, enclosing);
                enclosing.RemoveAt(enclosing.Count - 1);
                break;
            case JTry attempt:
                FindLabels(attempt.Body, enclosing);
                foreach ((string _, JBlock handler) in attempt.Catches) FindLabels(handler, enclosing);
                if (attempt.Finally != null) FindLabels(attempt.Finally, enclosing);
                break;
            case JSynchronized locked:
                FindLabels(locked.Body, enclosing);
                break;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Text
    // ---------------------------------------------------------------------------------------------

    /// <summary>Writes the statements of a method. <see cref="Prune"/> has run on them.</summary>
    public static void Write(JBlock block, JavaWriter w)
    {
        FindLabels(block, new List<JTarget>());
        int labels = 0;
        Write(block, w, ref labels);
    }

    private static void Write(JBlock block, JavaWriter w, ref int labels)
    {
        foreach (JStatement statement in block.Statements) Write(statement, w, ref labels);
    }

    private static string Prefix(JTarget target, ref int labels)
    {
        if (!target.NeedsLabel) return "";
        target.Label = "$j" + (++labels).ToString(CultureInfo.InvariantCulture);
        return target.Label + ": ";
    }

    private static bool IsEmpty(JBlock? block) => block == null || block.Statements.All(statement => statement is JBlock nested && IsEmpty(nested));

    private static void Write(JStatement statement, JavaWriter w, ref int labels)
    {
        switch (statement)
        {
            case JLine line:
                w.Line(line.Text);
                break;

            case JComment comment:
                w.Comment(comment.Text);
                break;

            case JJump jump:
                switch (jump.Kind)
                {
                    case JJumpKind.Return:
                        w.Line(jump.Value == null ? "return;" : $"return {jump.Value};");
                        break;
                    case JJumpKind.Throw:
                        w.Line($"throw {jump.Value};");
                        break;
                    default:
                        {
                            string word = jump.Kind == JJumpKind.Break ? "break" : "continue";
                            w.Line(jump.Target is { NeedsLabel: true, Label: { } label } ? $"{word} {label};" : word + ";");
                            break;
                        }
                }
                break;

            case JBlock block:
                if (block.Braces && !IsEmpty(block))
                {
                    w.Line("{");
                    w.Indent();
                    Write(block, w, ref labels);
                    w.Unindent();
                    w.Line("}");
                    break;
                }
                // No braces: the statements are where they would be without the block.
                Write(block, w, ref labels);
                break;

            case JIf conditional:
                {
                    w.Open($"if ({conditional.Condition})");
                    Write(conditional.Then, w, ref labels);
                    JBlock? other = conditional.Else;
                    while (!IsEmpty(other))
                    {
                        // "else if" where the else part is one if statement.
                        if (other!.Statements.Count == 1 && other.Statements[0] is JIf chained)
                        {
                            w.Reopen($"else if ({chained.Condition})");
                            Write(chained.Then, w, ref labels);
                            other = chained.Else;
                            continue;
                        }
                        w.Reopen("else");
                        Write(other, w, ref labels);
                        break;
                    }
                    w.Close();
                    break;
                }

            case JLoop loop:
                {
                    string prefix = Prefix(loop, ref labels);
                    switch (loop.Kind)
                    {
                        case JLoopKind.While:
                            w.Open($"{prefix}while ({loop.Condition ?? "true"})");
                            Write(loop.Body, w, ref labels);
                            w.Close();
                            break;
                        case JLoopKind.DoWhile:
                            w.Open(prefix + "do");
                            Write(loop.Body, w, ref labels);
                            w.Close($" while ({loop.Condition ?? "true"});");
                            break;
                        default:
                            w.Open($"{prefix}for ({loop.Initializers};{(loop.Condition == null ? "" : " " + loop.Condition)};{(loop.Update.Length == 0 ? "" : " " + loop.Update)})");
                            Write(loop.Body, w, ref labels);
                            w.Close();
                            break;
                    }
                    break;
                }

            case JLabeled labeled:
                if (!labeled.NeedsLabel)
                {
                    // Nothing leaves it: its statements are where they would be without it.
                    Write(labeled.Body, w, ref labels);
                    break;
                }
                w.Open(Prefix(labeled, ref labels).TrimEnd());
                Write(labeled.Body, w, ref labels);
                w.Close();
                break;

            case JSwitch choice:
                {
                    w.Open($"{Prefix(choice, ref labels)}switch ({choice.Value})");
                    foreach (JCase each in choice.Cases)
                    {
                        if (choice.Arrows)
                        {
                            // "default" takes every value no other case has, so the labels next to it say nothing.
                            w.Open((each.IsDefault ? "default" : "case " + string.Join(", ", each.Labels)) + " ->");
                            Write(each.Body, w, ref labels);
                            w.Close();
                        }
                        else
                        {
                            foreach (string name in each.Labels) w.Line($"case {name}:");
                            if (each.IsDefault) w.Line("default:");
                            w.Indent();
                            Write(each.Body, w, ref labels);
                            w.Unindent();
                        }
                    }
                    w.Close();
                    break;
                }

            case JTry attempt:
                w.Open("try");
                Write(attempt.Body, w, ref labels);
                foreach ((string header, JBlock handler) in attempt.Catches)
                {
                    w.Reopen($"catch ({header})");
                    Write(handler, w, ref labels);
                }
                if (attempt.Finally != null)
                {
                    w.Reopen("finally");
                    Write(attempt.Finally, w, ref labels);
                }
                w.Close();
                break;

            case JSynchronized locked:
                w.Open($"synchronized ({locked.Monitor})");
                Write(locked.Body, w, ref labels);
                w.Close();
                break;

            default:
                throw new JavaEmitException($"Internal error: the statement '{statement.GetType().Name}' is not known.");
        }
    }
}
