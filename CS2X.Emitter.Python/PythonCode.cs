using System.Globalization;

namespace CS2X.Emitter.Python;

// The code of one function, before it is text.
//
// The emitter writes statements as a tree that still has what Python has not: a block that a
// jump can leave from any depth (PLabeled), a "break" or "continue" that names the loop it
// means, and a loop with a part that runs at the end of every round (the step of a "for", the
// test of a "do"). PythonCode then decides how each becomes Python, where only the innermost
// loop can be left or continued:
//
//   * A jump that is the last thing its target does anyway is dropped. That is every "break"
//     at the end of a switch section, so a switch is a plain chain of if and elif.
//   * A block that a jump still leaves is a loop of one round: "while True:" with a "break" at
//     its end, and the jump is a "break".
//   * A jump out of several loops sets a variable of the function to a number and leaves the
//     innermost loop; after each loop on the way a test of that variable goes on to the next,
//     and the one that reaches the target clears it. A function without such a jump has no
//     variable and no test.
//   * "continue" of a loop with an end part writes that part before the "continue". Where
//     that would be wrong (the "continue" is inside a try statement: its finally block comes
//     first) or long, the body is a loop of one round and "continue" leaves it.
//
// Nothing here knows C#: the tree is Python with those three additions.

internal abstract class PNode
{
}

/// <summary>One line: a simple statement.</summary>
internal sealed class PLine : PNode
{
    public PLine(string text) => Text = text;
    public string Text { get; }
}

/// <summary>A list of statements.</summary>
internal sealed class PBlock
{
    public List<PNode> Nodes { get; } = new();

    /// <summary>
    /// How many of the statements do something that can be seen from outside the expression they
    /// were written for. A statement that only keeps a value in a temporary is not counted
    /// (<see cref="AddQuiet"/>).
    /// </summary>
    public int Loud { get; private set; }

    public int Count => Nodes.Count;

    public void Add(string line)
    {
        Nodes.Add(new PLine(line));
        Loud++;
    }

    public void Add(PNode node)
    {
        Nodes.Add(node);
        Loud++;
    }

    /// <summary>Adds a statement that only computes a value from values that nothing changes.</summary>
    public void AddQuiet(string line) => Nodes.Add(new PLine(line));

    /// <summary>Puts a statement that keeps a value in a temporary before the statement at <paramref name="index"/>.</summary>
    public void Insert(int index, string line, bool loud)
    {
        Nodes.Insert(index, new PLine(line));
        if (loud) Loud++;
    }

    public void Append(PBlock other)
    {
        Nodes.AddRange(other.Nodes);
        Loud += other.Loud;
    }
}

internal sealed class PIf : PNode
{
    public PIf(string condition) => Condition = condition;
    public string Condition { get; }
    public PBlock Then { get; } = new();
    public PBlock? Else { get; set; }
}

/// <summary>Something a jump can name.</summary>
internal abstract class PTarget : PNode
{
    public PBlock Body { get; } = new();
}

/// <summary>"while condition:", or "while True:" without one.</summary>
internal sealed class PLoop : PTarget
{
    public PLoop(string? condition) => Condition = condition;
    public string? Condition { get; }

    /// <summary>What runs at the end of every round, also after "continue".</summary>
    public PBlock? Tail { get; set; }
}

/// <summary>A block that "break" with this target leaves.</summary>
internal sealed class PLabeled : PTarget
{
}

internal sealed class PTry : PNode
{
    public PBlock Body { get; } = new();

    /// <summary>The except clauses: what stands after "except", and the block.</summary>
    public List<(string Header, PBlock Body)> Handlers { get; } = new();
    public PBlock? Finally { get; set; }
}

internal enum PJumpKind
{
    Break,
    Continue,
    Return,
    Raise
}

internal sealed class PJump : PNode
{
    public PJump(PJumpKind kind, string? value, PTarget? target)
    {
        Kind = kind;
        Value = value;
        Target = target;
    }

    public PJumpKind Kind { get; }

    /// <summary>What is returned or raised.</summary>
    public string? Value { get; }

    /// <summary>What a break leaves or a continue continues.</summary>
    public PTarget? Target { get; }

    /// <summary>True for a "continue" the program wrote: it is written where Python has it, also at the end of a loop.</summary>
    public bool IsWritten { get; set; }
}

internal sealed class PythonCode
{
    /// <summary>How many loops and try statements Python accepts inside each other in one function.</summary>
    public const int MaximumNesting = 20;

    private readonly PBlock _body;
    private readonly string _jumpVariable;
    private readonly string _method;

    private readonly Dictionary<PTarget, List<(PJump Jump, bool ThroughTry)>> _jumps = new();
    private readonly HashSet<PJump> _dropped = new();
    private readonly HashSet<PLabeled> _loops = new();
    private readonly HashSet<PLoop> _bodyLoops = new();
    private readonly Dictionary<(PJumpKind, PTarget), int> _codes = new();

    private sealed class Frame
    {
        public Frame(PTarget node, bool inner)
        {
            Node = node;
            Inner = inner;
        }

        public PTarget Node { get; }

        /// <summary>True for the loop of one round that is the body of a loop with an end part.</summary>
        public bool Inner { get; }

        /// <summary>The jumps that leave this loop on their way to a loop further out.</summary>
        public List<PJump> Escapes { get; } = new();
    }

    private readonly List<Frame> _frames = new();
    private int _nesting;

    public PythonCode(PBlock body, string jumpVariable, string method)
    {
        _body = body;
        _jumpVariable = jumpVariable;
        _method = method;
        Analyze(body, new List<PNode>());
        UsesJumpVariable = FindsFarJump(body, new List<Frame>());
    }

    /// <summary>True when a jump of the function leaves more than one loop: the function then needs its jump variable, set to 0 at its start.</summary>
    public bool UsesJumpVariable { get; }

    // ---------------------------------------------------------------------------------------------
    // What each jump and each block becomes
    // ---------------------------------------------------------------------------------------------

    private void Analyze(PBlock block, List<PNode> path)
    {
        foreach (PNode node in block.Nodes)
        {
            switch (node)
            {
                case PJump { Target: { } target } jump:
                    {
                        int index = path.LastIndexOf(target);
                        if (index < 0) throw new PythonEmitException($"Internal error: a jump in '{_method}' names something it is not inside.");
                        bool throughTry = false;
                        for (int i = index + 1; i < path.Count; i++) throughTry |= path[i] is PTry;
                        if (!_jumps.TryGetValue(target, out List<(PJump, bool)>? list)) _jumps.Add(target, list = new List<(PJump, bool)>());
                        list.Add((jump, throughTry));
                        break;
                    }

                case PIf choice:
                    Analyze(choice.Then, path);
                    if (choice.Else != null) Analyze(choice.Else, path);
                    break;

                case PTry attempt:
                    path.Add(attempt);
                    Analyze(attempt.Body, path);
                    foreach ((string _, PBlock handler) in attempt.Handlers) Analyze(handler, path);
                    if (attempt.Finally != null) Analyze(attempt.Finally, path);
                    path.RemoveAt(path.Count - 1);
                    break;

                case PLoop loop:
                    path.Add(loop);
                    Analyze(loop.Body, path);
                    if (loop.Tail != null) Analyze(loop.Tail, path);
                    path.RemoveAt(path.Count - 1);
                    Decide(loop);
                    break;

                case PLabeled labeled:
                    path.Add(labeled);
                    Analyze(labeled.Body, path);
                    path.RemoveAt(path.Count - 1);
                    DropLast(labeled.Body, labeled, PJumpKind.Break);
                    if (Jumps(labeled).Any(jump => !_dropped.Contains(jump.Jump))) _loops.Add(labeled);
                    break;
            }
        }
    }

    private IEnumerable<(PJump Jump, bool ThroughTry)> Jumps(PTarget target)
    {
        return _jumps.TryGetValue(target, out List<(PJump, bool)>? list) ? list : Enumerable.Empty<(PJump, bool)>();
    }

    /// <summary>Drops the jumps to <paramref name="target"/> that stand where the block ends anyway.</summary>
    /// <param name="keepWritten">True where a jump the program wrote stays: it is the jump of Python there.</param>
    private void DropLast(PBlock block, PTarget target, PJumpKind kind, bool keepWritten = false)
    {
        if (block.Nodes.Count == 0) return;
        switch (block.Nodes[^1])
        {
            case PJump jump when ReferenceEquals(jump.Target, target) && jump.Kind == kind:
                if (!(keepWritten && jump.IsWritten)) _dropped.Add(jump);
                break;
            case PIf choice:
                DropLast(choice.Then, target, kind, keepWritten);
                if (choice.Else != null) DropLast(choice.Else, target, kind, keepWritten);
                break;
            case PTry attempt:
                // The finally block runs either way, and then the statement after the try: the same place.
                DropLast(attempt.Body, target, kind, keepWritten);
                foreach ((string _, PBlock handler) in attempt.Handlers) DropLast(handler, target, kind, keepWritten);
                break;
            case PLabeled labeled when !_loops.Contains(labeled):
                DropLast(labeled.Body, target, kind, keepWritten);
                break;
        }
    }

    private static int Size(PBlock block)
    {
        int size = 0;
        foreach (PNode node in block.Nodes)
        {
            size++;
            switch (node)
            {
                case PIf choice:
                    size += Size(choice.Then) + (choice.Else != null ? Size(choice.Else) : 0);
                    break;
                case PTarget target:
                    size += Size(target.Body) + 4;
                    break;
                case PTry attempt:
                    size += Size(attempt.Body) + 4;
                    break;
            }
        }
        return size;
    }

    private void Decide(PLoop loop)
    {
        // A "continue" at the end of the body is where the round ends anyway. One the program wrote stays where
        // it is the "continue" of Python: in a loop with nothing to do after each round.
        DropLast(loop.Body, loop, PJumpKind.Continue, keepWritten: loop.Tail == null || loop.Tail.Count == 0);
        if (loop.Tail == null || loop.Tail.Count == 0) return;

        int count = 0;
        bool throughTry = false;
        foreach ((PJump jump, bool through) in Jumps(loop))
        {
            if (jump.Kind != PJumpKind.Continue || _dropped.Contains(jump)) continue;
            count++;
            throughTry |= through;
        }
        if (count == 0) return;
        if (throughTry || count * Size(loop.Tail) > 12) _bodyLoops.Add(loop);
    }

    /// <summary>The loop of Python a jump means, as an index into <paramref name="frames"/>.</summary>
    private int TargetFrame(PJump jump, List<Frame> frames)
    {
        bool inner = jump.Kind == PJumpKind.Continue && jump.Target is PLoop loop && _bodyLoops.Contains(loop);
        for (int i = frames.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(frames[i].Node, jump.Target) && frames[i].Inner == inner) return i;
        }
        throw new PythonEmitException($"Internal error: a jump in '{_method}' names something it is not inside.");
    }

    /// <summary>True when some jump leaves more than one loop of Python.</summary>
    private bool FindsFarJump(PBlock block, List<Frame> frames)
    {
        foreach (PNode node in block.Nodes)
        {
            switch (node)
            {
                case PJump { Target: not null } jump when !_dropped.Contains(jump):
                    if (TargetFrame(jump, frames) != frames.Count - 1) return true;
                    break;
                case PIf choice:
                    if (FindsFarJump(choice.Then, frames) || (choice.Else != null && FindsFarJump(choice.Else, frames))) return true;
                    break;
                case PTry attempt:
                    if (FindsFarJump(attempt.Body, frames)) return true;
                    foreach ((string _, PBlock handler) in attempt.Handlers)
                    {
                        if (FindsFarJump(handler, frames)) return true;
                    }
                    if (attempt.Finally != null && FindsFarJump(attempt.Finally, frames)) return true;
                    break;
                case PLoop loop:
                    {
                        frames.Add(new Frame(loop, false));
                        bool body = _bodyLoops.Contains(loop);
                        if (body) frames.Add(new Frame(loop, true));
                        bool found = FindsFarJump(loop.Body, frames);
                        if (body) frames.RemoveAt(frames.Count - 1);
                        found |= loop.Tail != null && FindsFarJump(loop.Tail, frames);
                        frames.RemoveAt(frames.Count - 1);
                        if (found) return true;
                        break;
                    }
                case PLabeled labeled:
                    {
                        bool real = _loops.Contains(labeled);
                        if (real) frames.Add(new Frame(labeled, false));
                        bool found = FindsFarJump(labeled.Body, frames);
                        if (real) frames.RemoveAt(frames.Count - 1);
                        if (found) return true;
                        break;
                    }
            }
        }
        return false;
    }

    // ---------------------------------------------------------------------------------------------
    // Text
    // ---------------------------------------------------------------------------------------------

    public void Write(PythonWriter w)
    {
        _frames.Clear();
        _nesting = 0;
        Block(_body, w);
    }

    /// <summary>Writes a block that Python needs something in.</summary>
    private void Block(PBlock block, PythonWriter w)
    {
        int before = w.Count;
        Statements(block, w);
        if (w.Count == before) w.Line("pass");
    }

    private void Enter()
    {
        if (++_nesting > MaximumNesting)
        {
            throw new PythonEmitException(
                $"'{_method}' has more than {MaximumNesting} loops and try statements inside each other (a switch that is left from its middle, lock, using and foreach each count as one). " +
                "Python does not accept that in one function: move a part of the method into a method of its own.");
        }
    }

    private void Leave() => _nesting--;

    private int Code(PJump jump)
    {
        (PJumpKind, PTarget) key = (jump.Kind, jump.Target!);
        if (!_codes.TryGetValue(key, out int code))
        {
            code = _codes.Count + 1;
            _codes.Add(key, code);
        }
        return code;
    }

    /// <summary>Writes a jump whose target is the innermost loop of Python.</summary>
    private void Near(PJump jump, PythonWriter w)
    {
        if (jump.Kind == PJumpKind.Break)
        {
            w.Line("break");
            return;
        }

        var loop = (PLoop)jump.Target!;
        if (_bodyLoops.Contains(loop))
        {
            // The body is a loop of one round; what follows it is the end of the round.
            w.Line("break");
            return;
        }
        if (loop.Tail != null) Statements(loop.Tail, w);
        w.Line("continue");
    }

    private void Jump(PJump jump, PythonWriter w)
    {
        switch (jump.Kind)
        {
            case PJumpKind.Return:
                w.Line(jump.Value == null ? "return" : "return " + jump.Value);
                return;
            case PJumpKind.Raise:
                w.Line(jump.Value == null ? "raise" : "raise " + jump.Value);
                return;
        }

        if (_dropped.Contains(jump)) return;
        int target = TargetFrame(jump, _frames);
        if (target == _frames.Count - 1)
        {
            Near(jump, w);
            return;
        }

        // Out of several loops: this one is left, and each loop on the way hands the jump on.
        for (int i = target + 1; i < _frames.Count; i++)
        {
            if (!_frames[i].Escapes.Exists(other => other.Kind == jump.Kind && ReferenceEquals(other.Target, jump.Target))) _frames[i].Escapes.Add(jump);
        }
        w.Line($"{_jumpVariable} = {Code(jump).ToString(CultureInfo.InvariantCulture)}");
        w.Line("break");
    }

    /// <summary>After a loop that jumps to loops further out leave: the test that hands each on, or carries it out.</summary>
    private void Dispatch(Frame left, PythonWriter w)
    {
        if (left.Escapes.Count == 0) return;
        var arriving = new List<PJump>();
        bool passing = false;
        foreach (PJump jump in left.Escapes)
        {
            if (TargetFrame(jump, _frames) == _frames.Count - 1) arriving.Add(jump);
            else passing = true;
        }

        w.Open($"if {_jumpVariable}");
        if (arriving.Count == 0)
        {
            w.Line("break");
        }
        else if (arriving.Count == 1 && !passing)
        {
            w.Line($"{_jumpVariable} = 0");
            Near(arriving[0], w);
        }
        else
        {
            for (int i = 0; i < arriving.Count; i++)
            {
                w.Open($"{(i == 0 ? "if" : "elif")} {_jumpVariable} == {Code(arriving[i]).ToString(CultureInfo.InvariantCulture)}");
                w.Line($"{_jumpVariable} = 0");
                Near(arriving[i], w);
                w.Close();
            }
            if (passing)
            {
                w.Open("else");
                w.Line("break");
                w.Close();
            }
        }
        w.Close();
    }

    private static bool EndsWithJump(PBlock block) => block.Nodes.Count > 0 && block.Nodes[^1] is PJump;

    private void Statements(PBlock block, PythonWriter w)
    {
        foreach (PNode node in block.Nodes)
        {
            switch (node)
            {
                case PLine line:
                    w.Line(line.Text);
                    break;

                case PJump jump:
                    Jump(jump, w);
                    break;

                case PIf choice:
                    If(choice, "if", w);
                    break;

                case PLoop loop:
                    {
                        Enter();
                        var frame = new Frame(loop, false);
                        _frames.Add(frame);
                        w.Open("while " + (loop.Condition ?? "True"));
                        int before = w.Count;
                        if (_bodyLoops.Contains(loop))
                        {
                            Enter();
                            var inner = new Frame(loop, true);
                            _frames.Add(inner);
                            w.Open("while True");
                            Statements(loop.Body, w);
                            if (!EndsWithJump(loop.Body) || _dropped.Contains((PJump)loop.Body.Nodes[^1])) w.Line("break");
                            w.Close();
                            _frames.RemoveAt(_frames.Count - 1);
                            Leave();
                            Dispatch(inner, w);
                            Statements(loop.Tail!, w);
                        }
                        else
                        {
                            Statements(loop.Body, w);
                            if (loop.Tail != null && !(EndsWithJump(loop.Body) && !_dropped.Contains((PJump)loop.Body.Nodes[^1]))) Statements(loop.Tail, w);
                        }
                        if (w.Count == before) w.Line("pass");
                        w.Close();
                        _frames.RemoveAt(_frames.Count - 1);
                        Leave();
                        Dispatch(frame, w);
                        break;
                    }

                case PLabeled labeled:
                    if (!_loops.Contains(labeled))
                    {
                        Statements(labeled.Body, w);
                    }
                    else
                    {
                        Enter();
                        var frame = new Frame(labeled, false);
                        _frames.Add(frame);
                        w.Open("while True");
                        Statements(labeled.Body, w);
                        if (!EndsWithJump(labeled.Body) || _dropped.Contains((PJump)labeled.Body.Nodes[^1])) w.Line("break");
                        w.Close();
                        _frames.RemoveAt(_frames.Count - 1);
                        Leave();
                        Dispatch(frame, w);
                    }
                    break;

                case PTry attempt:
                    if (attempt.Handlers.Count == 0 && attempt.Finally == null)
                    {
                        Statements(attempt.Body, w);
                        break;
                    }
                    Enter();
                    if (attempt.Handlers.Count > 0 && attempt.Finally != null) Enter();
                    w.Open("try");
                    Block(attempt.Body, w);
                    w.Close();
                    foreach ((string header, PBlock handler) in attempt.Handlers)
                    {
                        w.Open("except " + header);
                        Block(handler, w);
                        w.Close();
                    }
                    if (attempt.Finally != null)
                    {
                        w.Open("finally");
                        Block(attempt.Finally, w);
                        w.Close();
                    }
                    if (attempt.Handlers.Count > 0 && attempt.Finally != null) Leave();
                    Leave();
                    break;
            }
        }
    }

    /// <summary>True when writing the block gives no line: it is empty, or all it has are jumps that were dropped.</summary>
    private bool IsEmpty(PBlock block)
    {
        foreach (PNode node in block.Nodes)
        {
            switch (node)
            {
                case PJump jump when jump.Target != null && _dropped.Contains(jump):
                    break;
                case PLabeled labeled when !_loops.Contains(labeled) && IsEmpty(labeled.Body):
                    break;
                default:
                    return false;
            }
        }
        return true;
    }

    private void If(PIf choice, string keyword, PythonWriter w)
    {
        bool thenEmpty = IsEmpty(choice.Then);
        bool elseEmpty = choice.Else == null || IsEmpty(choice.Else);
        if (thenEmpty && !elseEmpty)
        {
            w.Open($"{keyword} not ({choice.Condition})");
            Block(choice.Else!, w);
            w.Close();
            return;
        }

        w.Open($"{keyword} {choice.Condition}");
        Block(choice.Then, w);
        w.Close();
        if (elseEmpty) return;

        // "else" with nothing but an "if" in it is "elif": a chain stays at one depth.
        if (choice.Else!.Nodes.Count == 1 && choice.Else.Nodes[0] is PIf next)
        {
            If(next, "elif", w);
            return;
        }
        w.Open("else");
        Block(choice.Else, w);
        w.Close();
    }
}
