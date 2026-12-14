namespace CS2X.IntermediateSyntax;

/// <summary>
/// The labels of one list of statements and the jumps to them, or the jumps into the sections of
/// one switch (<c>goto case</c>, <c>goto default</c>): <c>goto</c>, in both forms an emitter can
/// read (<see cref="IRLowering"/>).
///
/// <see cref="Direct"/> is the form in the method body: <see cref="IRLabel"/> statements in the
/// list and <see cref="IRGoto"/> statements that name them. A target that has goto writes
/// exactly that (C).
///
/// <see cref="Lowered"/> is the same list without goto, for a language that has none but can
/// leave a block and repeat a loop. What a jump becomes depends on where its label is:
///
///   forward, to a label later in the list (or out of statements nested in the list): the
///   statements from the jump up to the label are an <see cref="IRJumpBlock"/>, and the jump
///   leaves it.
///
///   backward: the statements from the label on are an <see cref="IRJumpBlock"/> that is a loop
///   and runs once, and the jump starts it again.
///
///   Blocks and loops of several labels must nest. A block is made to begin early enough for
///   that, so jumps forward always nest, and so does a jump forward out of a loop. Where they
///   still do not (a jump into the statements a backward jump repeats), the whole list is one
///   <see cref="IRJumpStates"/>: it is cut into parts at its labels, and a jump continues at a
///   part.
///
///   <c>goto case</c> and <c>goto default</c>: the label is the start of a switch section. The
///   place is the switch (<see cref="Switch"/>), which stays the statement it is, and the jump
///   names the switch and the section: the switch runs again as if its value selected it. An
///   emitter that then takes the switch as a chain of tests (<see cref="IRSwitchChain"/>) gets
///   the jump as a store of a value of that section and a jump that starts the chain again.
///
/// In the lowered form the labels that are jumped to are gone and every jump says what it does
/// (<see cref="IRGoto.Target"/>). A label's scope is the block it is in, so every jump to it is
/// in that list or nested in it, and its target is always around it. The one jump that has no
/// lowered form is one into another section of a switch to a label that is not at its start:
/// it keeps no target, and an emitter that needs one refuses the method.
///
/// Both forms always exist. The loader does not choose between them and knows no target: an
/// emitter does, place by place, with <see cref="UseLowered(IRProgram, Func{IRJumps, bool})"/>.
/// A place it does not name stays as it is. The places of a method are found when
/// <see cref="IRMethod.Jumps"/> is first read.
/// </summary>
public sealed class IRJumps : IRLowering
{
    private readonly List<IRStatement>? _list;
    private readonly List<Resolved> _resolved;

    private IRJumps(
        IRMethod method, List<IRStatement>? list, IRSwitch? switchStatement, IReadOnlyList<IRStatement> direct, IReadOnlyList<IRStatement> lowered,
        IReadOnlyList<IRJumpBlock> blocks, IRJumpStates? states, List<Resolved> resolved)
        : base(method, Array.Empty<IRLocal>())
    {
        _list = list;
        _resolved = resolved;
        Switch = switchStatement;
        Direct = direct;
        Lowered = lowered;
        Blocks = blocks;
        States = states;
    }

    private readonly record struct Resolved(IRGoto Jump, IRStatement Target, int Part, IRSwitchSection? Section);

    /// <summary>The statements as the program has them, with their labels. For a switch, the switch.</summary>
    public IReadOnlyList<IRStatement> Direct { get; }

    /// <summary>The same statements in blocks, loops or parts that the jumps name. For a switch, the switch.</summary>
    public IReadOnlyList<IRStatement> Lowered { get; }

    /// <summary>
    /// The list of the method body the place is, which holds <see cref="Direct"/> or
    /// <see cref="Lowered"/>: the statements of a block or of a switch section. Null for a switch.
    /// </summary>
    public IReadOnlyList<IRStatement>? Statements => _list;

    /// <summary>The switch whose sections are jumped into, or null for the labels of a list.</summary>
    public IRSwitch? Switch { get; }

    /// <summary>
    /// The blocks and loops of the lowered form, in the order their first jump stands in the
    /// list (a block that a loop is nested in can come after the loop). Empty for a switch and
    /// where the lowered form is one <see cref="IRJumpStates"/>.
    /// </summary>
    public IReadOnlyList<IRJumpBlock> Blocks { get; }

    /// <summary>The parts the list is cut into where its jumps do not nest, or null.</summary>
    public IRJumpStates? States { get; }

    /// <summary>The jumps of the place: the ones the lowered form gives a target.</summary>
    public IEnumerable<IRGoto> Gotos => _resolved.Select(resolved => resolved.Jump);

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every such place of the program
    /// that <paramref name="useLowered"/> names, and returns how many that were. An emitter for a
    /// language without goto calls it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRJumps, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the places in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRJumps, bool> useLowered)
    {
        int count = 0;
        foreach (IRJumps jumps in method.Jumps)
        {
            if (jumps.IsLowered || !useLowered(jumps)) continue;
            jumps.Apply();
            count++;
        }
        return count;
    }

    private void Apply()
    {
        // A switch that is a chain already stands in the lists as its tests, and its jumps name the chain.
        foreach (IRSwitchChain chain in Method.SwitchChains)
        {
            if (chain.IsLowered) throw new InvalidOperationException($"The jumps of '{Method.Name}' are lowered before one of its switches is read as a chain of tests.");
        }

        // The same for a try, using or lock statement in its form without try and catch: what a jump out of it is was decided there.
        foreach (IRWithoutCatch place in Method.WithoutCatch)
        {
            if (place.IsLowered) throw new InvalidOperationException($"The jumps of '{Method.Name}' are lowered before one of its try, using or lock statements is read in the form without try and catch.");
        }

        IsLowered = true;
        if (_list != null)
        {
            _list.Clear();
            _list.AddRange(Lowered);
        }
        if (Switch != null)
        {
            Switch.IsReentered = true;

            // The chain of a switch that runs again holds its value in a local and is a loop.
            Switch.Chain?.Reset();
        }
        foreach (Resolved resolved in _resolved)
        {
            resolved.Jump.Target = resolved.Target;
            resolved.Jump.Part = resolved.Part;
            resolved.Jump.Section = resolved.Section;
        }
    }

    internal static IReadOnlyList<IRJumps> Find(IRMethod method)
    {
        var found = new List<IRJumps>();
        if (method.Body == null) return found;
        bool any = false;
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            if (statement is not IRGoto) continue;
            any = true;
            break;
        }
        if (any) new Finder(method, found).List(method.Body.Statements, new HashSet<string>(StringComparer.Ordinal));
        return found;
    }

    private sealed class Interval
    {
        public int Start;
        public int End;
        public bool IsLoop;
        public IRJumpBlock Block = null!;
    }

    /// <summary>
    /// Walks the lists of statements of a method the way an emitter writes them, the outer ones
    /// first. A label belongs to the list it stands in, or to the switch whose section it starts.
    /// </summary>
    private sealed class Finder
    {
        private readonly IRMethod _method;
        private readonly List<IRJumps> _found;

        public Finder(IRMethod method, List<IRJumps> found)
        {
            _method = method;
            _found = found;
        }

        /// <summary>The statements of a list, with a labeled statement (a block of a label and its statement) taken apart so the label is in the list.</summary>
        private static List<IRStatement> Flatten(IReadOnlyList<IRStatement> statements)
        {
            var result = new List<IRStatement>(statements.Count);
            void Add(IRStatement statement)
            {
                if (statement is IRBlock { Statements.Count: 2 } block && block.Statements[0] is IRLabel)
                {
                    result.Add(block.Statements[0]);
                    Add(block.Statements[1]);
                }
                else
                {
                    result.Add(statement);
                }
            }
            foreach (IRStatement statement in statements) Add(statement);
            return result;
        }

        /// <summary>
        /// True when <paramref name="b"/> begins inside <paramref name="a"/> and does not end inside
        /// it. A block leads to the statement after its end, so a block that ends where a loop ends
        /// leads out of the loop: it is not inside it either.
        /// </summary>
        private static bool Crosses(Interval a, Interval b)
        {
            if (!(a.Start < b.Start && b.Start <= a.End)) return false;
            return a.End < b.End || (a.End == b.End && a.IsLoop && !b.IsLoop);
        }

        /// <param name="taken">The labels a switch around the list took as the start of one of its sections.</param>
        public void List(List<IRStatement> owner, HashSet<string> taken)
        {
            List<IRStatement> list = Flatten(owner);
            var positions = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is IRLabel label && !taken.Contains(label.Name)) positions[label.Name] = i;
            }

            var intervals = new List<Interval>();
            var blocks = new Dictionary<string, Interval>(StringComparer.Ordinal);
            var loops = new Dictionary<string, Interval>(StringComparer.Ordinal);
            if (positions.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    foreach (IRStatement nested in IRWalk.StatementsAndSelf(list[i]))
                    {
                        if (nested is not IRGoto jump || !positions.TryGetValue(jump.Label, out int position)) continue;
                        if (i < position)
                        {
                            if (!blocks.ContainsKey(jump.Label))
                            {
                                var forward = new Interval { Start = i, End = position - 1 };
                                blocks.Add(jump.Label, forward);
                                intervals.Add(forward);
                            }
                        }
                        else
                        {
                            if (!loops.TryGetValue(jump.Label, out Interval? backward))
                            {
                                backward = new Interval { Start = position, End = i, IsLoop = true };
                                loops.Add(jump.Label, backward);
                                intervals.Add(backward);
                            }
                            backward.End = Math.Max(backward.End, i);
                        }
                    }
                }
            }

            if (intervals.Count > 0)
            {
                // A block may begin earlier than the first jump out of it: where it crosses something
                // that begins before it (another block, or a loop the jump leaves), it begins there
                // instead, and the two nest. Jumps forward alone therefore always nest. What is left
                // crossing is a jump into a loop of a backward jump, which only parts express.
                bool moved = true;
                while (moved)
                {
                    moved = false;
                    foreach (Interval a in intervals)
                    {
                        foreach (Interval b in intervals)
                        {
                            if (b.IsLoop || !Crosses(a, b)) continue;
                            b.Start = a.Start;
                            moved = true;
                        }
                    }
                }

                bool nests = true;
                foreach (Interval a in intervals)
                {
                    foreach (Interval b in intervals)
                    {
                        if (Crosses(a, b)) nests = false;
                    }
                }

                _found.Add(nests ? Nested(owner, list, positions, intervals, blocks, loops) : States(owner, list, positions, blocks, loops));
            }

            foreach (IRStatement statement in list) Inside(statement, taken);
        }

        private IRJumps Nested(
            List<IRStatement> owner, List<IRStatement> list, Dictionary<string, int> positions,
            List<Interval> intervals, Dictionary<string, Interval> blocks, Dictionary<string, Interval> loops)
        {
            foreach (Interval interval in intervals) interval.Block = new IRJumpBlock(interval.IsLoop);
            var resolved = new List<Resolved>();
            var open = new HashSet<Interval>();
            var lowered = new List<IRStatement>();

            void Range(int from, int to, List<IRStatement> into)
            {
                int i = from;
                while (i <= to)
                {
                    Interval? next = null;
                    foreach (Interval interval in intervals)
                    {
                        if (interval.Start != i || open.Contains(interval)) continue;

                        // The longest first; of a block and a loop with the same end the block, which leads out of the loop.
                        if (next == null || interval.End > next.End || (interval.End == next.End && next.IsLoop && !interval.IsLoop)) next = interval;
                    }

                    if (next == null)
                    {
                        IRStatement statement = list[i];

                        // A label that is jumped to is where its block ends or its loop begins.
                        if (!(statement is IRLabel label && (blocks.ContainsKey(label.Name) || loops.ContainsKey(label.Name)))) into.Add(statement);

                        // Which jump means what depends on where it is: before the label it leaves the block, after it it starts the loop again.
                        foreach (IRStatement nested in IRWalk.StatementsAndSelf(statement))
                        {
                            if (nested is not IRGoto jump || !positions.TryGetValue(jump.Label, out int position)) continue;
                            resolved.Add(new Resolved(jump, (i < position ? blocks[jump.Label] : loops[jump.Label]).Block, 0, null));
                        }
                        i++;
                        continue;
                    }

                    open.Add(next);
                    Range(next.Start, next.End, next.Block.Statements);
                    into.Add(next.Block);
                    i = next.End + 1;
                }
            }

            Range(0, list.Count - 1, lowered);
            return new IRJumps(_method, owner, null, owner.ToArray(), lowered, intervals.Select(interval => interval.Block).ToArray(), null, resolved);
        }

        private IRJumps States(
            List<IRStatement> owner, List<IRStatement> list, Dictionary<string, int> positions,
            Dictionary<string, Interval> blocks, Dictionary<string, Interval> loops)
        {
            List<string> labels = blocks.Keys.Concat(loops.Keys).Distinct().OrderBy(name => positions[name]).ToList();
            var parts = new Dictionary<string, int>(StringComparer.Ordinal);
            var starts = new HashSet<int>();
            for (int i = 0; i < labels.Count; i++)
            {
                parts[labels[i]] = i + 1;
                starts.Add(positions[labels[i]]);
            }

            var states = new IRJumpStates();
            var current = new IRBlock();
            states.Parts.Add(current);
            var resolved = new List<Resolved>();
            for (int i = 0; i < list.Count; i++)
            {
                if (starts.Contains(i))
                {
                    current = new IRBlock();
                    states.Parts.Add(current);
                    continue;
                }

                current.Statements.Add(list[i]);
                foreach (IRStatement nested in IRWalk.StatementsAndSelf(list[i]))
                {
                    if (nested is IRGoto jump && parts.TryGetValue(jump.Label, out int part)) resolved.Add(new Resolved(jump, states, part, null));
                }
            }
            return new IRJumps(_method, owner, null, owner.ToArray(), new IRStatement[] { states }, Array.Empty<IRJumpBlock>(), states, resolved);
        }

        private void Switch(IRSwitch switchStatement, HashSet<string> taken)
        {
            // The labels at the start of a section that something in the switch jumps to: "goto case" and "goto default".
            var used = new HashSet<string>(StringComparer.Ordinal);
            foreach (IRStatement nested in IRWalk.StatementsAndSelf(switchStatement))
            {
                if (nested is IRGoto jump) used.Add(jump.Label);
            }

            var entries = new Dictionary<string, IRSwitchSection>(StringComparer.Ordinal);
            foreach (IRSwitchSection section in switchStatement.Sections)
            {
                List<IRStatement> body = Flatten(section.Body);
                for (int i = 0; i < body.Count && body[i] is IRLabel label; i++)
                {
                    if (used.Contains(label.Name) && !taken.Contains(label.Name)) entries[label.Name] = section;
                }
            }

            if (entries.Count > 0)
            {
                var resolved = new List<Resolved>();
                foreach (IRStatement nested in IRWalk.StatementsAndSelf(switchStatement))
                {
                    if (nested is IRGoto jump && entries.TryGetValue(jump.Label, out IRSwitchSection? section)) resolved.Add(new Resolved(jump, switchStatement, 0, section));
                }
                var only = new IRStatement[] { switchStatement };
                _found.Add(new IRJumps(_method, null, switchStatement, only, only, Array.Empty<IRJumpBlock>(), null, resolved));

                taken = new HashSet<string>(taken, StringComparer.Ordinal);
                taken.UnionWith(entries.Keys);
            }

            foreach (IRSwitchSection section in switchStatement.Sections) List(section.Body, taken);
        }

        /// <summary>The lists of statements inside a statement.</summary>
        private void Inside(IRStatement? statement, HashSet<string> taken)
        {
            switch (statement)
            {
                case IRBlock block:
                    List(block.Statements, taken);
                    break;
                case IRIf conditional:
                    Inside(conditional.WhenTrue, taken);
                    Inside(conditional.WhenFalse, taken);
                    break;
                case IRWhile loop:
                    Inside(loop.Body, taken);
                    break;
                case IRDoWhile loop:
                    Inside(loop.Body, taken);
                    break;
                case IRFor loop:
                    Inside(loop.Body, taken);
                    break;
                case IRSwitch switchStatement:
                    Switch(switchStatement, taken);
                    break;
                case IRTry tryStatement:
                    Inside(tryStatement.Body, taken);
                    foreach (IRCatch handler in tryStatement.Catches) Inside(handler.Body, taken);
                    Inside(tryStatement.Finally, taken);
                    break;
                case IRUsing usingStatement:
                    Inside(usingStatement.Body, taken);
                    Inside(usingStatement.Dispose, taken);
                    break;
                case IRLock lockStatement:
                    Inside(lockStatement.Body, taken);
                    break;
            }
        }
    }
}
