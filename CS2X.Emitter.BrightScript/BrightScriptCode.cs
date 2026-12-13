using System.Globalization;

namespace CS2X.Emitter.BrightScript;

// The code of one function, before it is text.
//
// The emitter writes statements as a tree that still has what BrightScript has not: a block that a
// jump can leave from any depth (PLabeled), a "break" or "continue" that names the loop it
// means, and a loop with a part that runs at the end of every round (the step of a "for", the
// test of a "do"). BrightScriptCode then decides how each becomes BrightScript, where "exit while"
// and "continue while" mean the innermost loop:
//
//   * A jump that is the last thing its target does anyway is dropped. That is every "break"
//     at the end of a switch section, so a switch is a plain chain of "if" and "else if".
//   * A block that a jump still leaves is a loop of one round: "while true" with an "exit while"
//     at its end, and the jump is an "exit while".
//   * A jump out of several loops sets a variable of the function to a number and leaves the
//     innermost loop; after each loop on the way a test of that variable goes on to the next,
//     and the one that reaches the target clears it. A function without such a jump has no
//     variable and no test. (BrightScript has "goto", but no label may stand inside a try block,
//     so a goto could not reach every place; this form can.)
//   * "continue" of a loop with an end part writes that part before the "continue while". Where
//     that would be long, or the "continue" is inside a try statement, the body is a loop of one
//     round and "continue" leaves it.
//
// A try statement here is the one of BrightScript: a block, and one block that catches whatever
// was thrown. What C# has more (a catch clause for a type, finally) the emitter has written
// as statements already (BrightScriptEmitter.Statements.cs).
//
// Nothing here knows C#: the tree is BrightScript with those three additions.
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

    /// <summary>Takes the statements from <paramref name="index"/> on out of the block.</summary>
    public void RemoveFrom(int index) => Nodes.RemoveRange(index, Nodes.Count - index);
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

/// <summary>"while condition", or "while true" without one.</summary>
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
    public PTry(string variable) => Variable = variable;

    public PBlock Body { get; } = new();

    /// <summary>The variable of the function that gets what was thrown.</summary>
    public string Variable { get; }

    /// <summary>What runs when something was thrown in the body.</summary>
    public PBlock Catch { get; } = new();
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

    /// <summary>True for a "continue" the program wrote: it is written where BrightScript has it, also at the end of a loop.</summary>
    public bool IsWritten { get; set; }
}

internal sealed class BrightScriptCode
{
    private readonly PBlock _body;
    private readonly string _jumpVariable;
    private readonly string _method;

    /// <summary>The function that reports what is raised and ends the program, in a build without try and catch; null where "throw" is written.</summary>
    private readonly string? _unhandled;

    /// <summary>True when "continue while" can be written: the BrightScript of the platform has it.</summary>
    private readonly bool _hasContinue;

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

    public BrightScriptCode(PBlock body, string jumpVariable, string method, string? unhandled, bool hasContinue)
    {
        _body = body;
        _jumpVariable = jumpVariable;
        _method = method;
        _unhandled = unhandled;
        _hasContinue = hasContinue;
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
                        if (index < 0) throw new BrightScriptEmitException($"Internal error: a jump in '{_method}' names something it is not inside.");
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
                    Analyze(attempt.Catch, path);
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
    /// <param name="keepWritten">True where a jump the program wrote stays: it is the jump of BrightScript there.</param>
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
                // After either block comes the statement after the try: the same place.
                DropLast(attempt.Body, target, kind, keepWritten);
                DropLast(attempt.Catch, target, kind, keepWritten);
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
                    size += Size(attempt.Body) + Size(attempt.Catch) + 4;
                    break;
            }
        }
        return size;
    }

    private void Decide(PLoop loop)
    {
        if (!_hasContinue)
        {
            // No "continue while": the round has to end where "continue" stands. What follows an "if" that
            // continues goes into its other branch, and a "continue" that is then still followed by
            // something leaves a loop of one round that is the body.
            Rearrange(loop.Body, loop);
            DropLast(loop.Body, loop, PJumpKind.Continue);
            foreach ((PJump jump, _) in Jumps(loop))
            {
                if (jump.Kind != PJumpKind.Continue || _dropped.Contains(jump)) continue;
                _bodyLoops.Add(loop);
                break;
            }
            return;
        }

        // A "continue" at the end of the body is where the round ends anyway. One the program wrote stays where
        // it is the "continue" of BrightScript: in a loop with nothing to do after each round.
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

    /// <summary>True when the block has a "continue" of the loop that is not in a loop inside it.</summary>
    private static bool Continues(PBlock block, PLoop loop)
    {
        foreach (PNode node in block.Nodes)
        {
            switch (node)
            {
                case PJump jump:
                    if (jump.Kind == PJumpKind.Continue && ReferenceEquals(jump.Target, loop)) return true;
                    break;
                case PIf choice:
                    if (Continues(choice.Then, loop) || (choice.Else != null && Continues(choice.Else, loop))) return true;
                    break;
                case PTry attempt:
                    if (Continues(attempt.Body, loop) || Continues(attempt.Catch, loop)) return true;
                    break;
                case PLoop inner:
                    if (Continues(inner.Body, loop) || (inner.Tail != null && Continues(inner.Tail, loop))) return true;
                    break;
                case PLabeled labeled:
                    if (Continues(labeled.Body, loop)) return true;
                    break;
            }
        }
        return false;
    }

    /// <summary>True when the block never runs on into what follows it: its last statement is a jump that is written.</summary>
    private bool Leaves(PBlock block) => block.Nodes.Count > 0 && block.Nodes[^1] is PJump jump && !_dropped.Contains(jump);

    /// <summary>
    /// For a platform without "continue while". <paramref name="block"/> is where a round of
    /// the loop ends. An "if" in it with a "continue" of the loop in one branch, where that
    /// branch never runs on into what follows the "if": what follows is only reached from the
    /// other branch, and is put there. Nothing is written twice and nothing changes its order.
    ///
    ///       if skip then                      if not (skip) then
    ///           continue while                    ...
    ///       end if                            end if
    ///       ...
    /// </summary>
    private void Rearrange(PBlock block, PLoop loop)
    {
        for (int i = 0; i < block.Nodes.Count; i++)
        {
            if (block.Nodes[i] is not PIf choice) continue;
            bool then = Continues(choice.Then, loop);
            bool otherwise = choice.Else != null && Continues(choice.Else, loop);
            if (!then && !otherwise) continue;

            if (i < block.Nodes.Count - 1)
            {
                PBlock into;
                if (Leaves(choice.Then)) into = choice.Else ??= new PBlock();
                else if (choice.Else != null && Leaves(choice.Else)) into = choice.Then;
                else return;
                for (int k = i + 1; k < block.Nodes.Count; k++) into.Add(block.Nodes[k]);
                block.RemoveFrom(i + 1);
            }

            // The "if" is where the round ends now, and so is the end of each of its branches.
            Rearrange(choice.Then, loop);
            if (choice.Else != null) Rearrange(choice.Else, loop);
            return;
        }
    }

    /// <summary>The loop of BrightScript a jump means, as an index into <paramref name="frames"/>.</summary>
    private int TargetFrame(PJump jump, List<Frame> frames)
    {
        bool inner = jump.Kind == PJumpKind.Continue && jump.Target is PLoop loop && _bodyLoops.Contains(loop);
        for (int i = frames.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(frames[i].Node, jump.Target) && frames[i].Inner == inner) return i;
        }
        throw new BrightScriptEmitException($"Internal error: a jump in '{_method}' names something it is not inside.");
    }

    /// <summary>True when some jump leaves more than one loop of BrightScript.</summary>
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
                    if (FindsFarJump(attempt.Body, frames) || FindsFarJump(attempt.Catch, frames)) return true;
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

    public void Write(BrightScriptWriter w)
    {
        _frames.Clear();
        Statements(_body, w);
    }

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

    /// <summary>Writes a jump whose target is the innermost loop of BrightScript.</summary>
    private void Near(PJump jump, BrightScriptWriter w)
    {
        if (jump.Kind == PJumpKind.Break)
        {
            w.Line("exit while");
            return;
        }

        var loop = (PLoop)jump.Target!;
        if (_bodyLoops.Contains(loop))
        {
            // The body is a loop of one round; what follows it is the end of the round.
            w.Line("exit while");
            return;
        }
        if (loop.Tail != null) Statements(loop.Tail, w);
        w.Line("continue while");
    }

    private void Jump(PJump jump, BrightScriptWriter w)
    {
        switch (jump.Kind)
        {
            case PJumpKind.Return:
                w.Line(jump.Value == null ? "return" : "return " + jump.Value);
                return;
            case PJumpKind.Raise:
                w.Line(_unhandled != null ? $"{_unhandled}({jump.Value})" : "throw " + jump.Value);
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
        w.Line("exit while");
    }

    /// <summary>After a loop that jumps to loops further out leave: the test that hands each on, or carries it out.</summary>
    private void Dispatch(Frame left, BrightScriptWriter w)
    {
        if (left.Escapes.Count == 0) return;
        var arriving = new List<PJump>();
        bool passing = false;
        foreach (PJump jump in left.Escapes)
        {
            if (TargetFrame(jump, _frames) == _frames.Count - 1) arriving.Add(jump);
            else passing = true;
        }

        w.Open($"if {_jumpVariable} <> 0 then");
        if (arriving.Count == 0)
        {
            w.Line("exit while");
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
                string test = $"if {_jumpVariable} = {Code(arriving[i]).ToString(CultureInfo.InvariantCulture)} then";
                if (i == 0) w.Open(test);
                else w.Next("else " + test);
                w.Line($"{_jumpVariable} = 0");
                Near(arriving[i], w);
            }
            if (passing)
            {
                w.Next("else");
                w.Line("exit while");
            }
            w.Close("end if");
        }
        w.Close("end if");
    }

    private static bool EndsWithJump(PBlock block) => block.Nodes.Count > 0 && block.Nodes[^1] is PJump;

    private void Statements(PBlock block, BrightScriptWriter w)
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
                    If(choice, w);
                    break;

                case PLoop loop:
                    {
                        var frame = new Frame(loop, false);
                        _frames.Add(frame);
                        w.Open("while " + (loop.Condition ?? "true"));
                        if (_bodyLoops.Contains(loop))
                        {
                            var inner = new Frame(loop, true);
                            _frames.Add(inner);
                            w.Open("while true");
                            Statements(loop.Body, w);
                            if (!EndsWithJump(loop.Body) || _dropped.Contains((PJump)loop.Body.Nodes[^1])) w.Line("exit while");
                            w.Close("end while");
                            _frames.RemoveAt(_frames.Count - 1);
                            Dispatch(inner, w);
                            if (loop.Tail != null) Statements(loop.Tail, w);
                        }
                        else
                        {
                            Statements(loop.Body, w);
                            if (loop.Tail != null && !(EndsWithJump(loop.Body) && !_dropped.Contains((PJump)loop.Body.Nodes[^1]))) Statements(loop.Tail, w);
                        }
                        w.Close("end while");
                        _frames.RemoveAt(_frames.Count - 1);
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
                        var frame = new Frame(labeled, false);
                        _frames.Add(frame);
                        w.Open("while true");
                        Statements(labeled.Body, w);
                        if (!EndsWithJump(labeled.Body) || _dropped.Contains((PJump)labeled.Body.Nodes[^1])) w.Line("exit while");
                        w.Close("end while");
                        _frames.RemoveAt(_frames.Count - 1);
                        Dispatch(frame, w);
                    }
                    break;

                case PTry attempt:
                    w.Open("try");
                    Statements(attempt.Body, w);
                    w.Next("catch " + attempt.Variable);
                    Statements(attempt.Catch, w);
                    w.Close("end try");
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

    private void If(PIf choice, BrightScriptWriter w)
    {
        PIf current = choice;
        bool first = true;
        while (true)
        {
            bool thenEmpty = IsEmpty(current.Then);
            bool elseEmpty = current.Else == null || IsEmpty(current.Else);
            string keyword = first ? "if" : "else if";
            first = false;
            if (thenEmpty && !elseEmpty)
            {
                string negated = $"{keyword} not ({current.Condition}) then";
                if (keyword == "if") w.Open(negated);
                else w.Next(negated);
                Statements(current.Else!, w);
                break;
            }

            string header = $"{keyword} {current.Condition} then";
            if (keyword == "if") w.Open(header);
            else w.Next(header);
            Statements(current.Then, w);
            if (elseEmpty) break;

            // "else" with nothing but an "if" in it is "else if": a chain stays at one depth.
            if (current.Else!.Nodes.Count == 1 && current.Else.Nodes[0] is PIf next)
            {
                current = next;
                continue;
            }
            w.Next("else");
            Statements(current.Else, w);
            break;
        }
        w.Close("end if");
    }
}
