using System.Globalization;

namespace CS2X.IntermediateSyntax;

/// <summary>
/// A switch, in both forms an emitter can read (<see cref="IRLowering"/>).
///
/// <see cref="Direct"/> is the form in the method body: the <see cref="IRSwitch"/>. A target
/// that has a switch over the type of the value writes exactly that (C, JavaScript, and Java
/// for the types its switch takes).
///
/// <see cref="Lowered"/> is the same switch as a chain of tests, for a language that has no
/// switch (Python) or none over the type of the value (Java: <c>long</c>, <c>bool</c>):
///
///   One <see cref="IRIf"/> for each section in the order the program wrote them, each the
///   <c>else</c> of the one before, and the statements of <c>default</c> as the last
///   <c>else</c>, wherever <c>default</c> stood. The test of a section is its value compared
///   with <c>==</c>, and for several values those tests joined with <c>||</c>. A branch is the
///   list of statements of its section, the same list and not a copy.
///
///   Which values belong to one section is said beside its test (<see cref="IRIf.SwitchTest"/>,
///   and <see cref="Tests"/> for all of them): the value that is read and the constants of the
///   section, which are the nodes the <c>==</c> tests have. The tests joined with <c>||</c> are
///   always there, and an emitter whose language has one test for "one of these values" writes
///   that instead (Python: <c>value in (1, 2)</c>). The helper does not choose between the two.
///
///   The chain stands in an <see cref="IRJumpBlock"/> (<see cref="Block"/>), and a
///   <c>break</c> of the switch names that block and leaves it (<see cref="IRBreak.Target"/>).
///   A <c>break</c> or <c>continue</c> of a loop around the switch means that loop, as before.
///
///   The value is read once: where it is anything but a local or a parameter that is passed by
///   value, a local holds it (<see cref="Selector"/>), and the tests read the local. A local or
///   such a parameter is read by each test: no test changes it, and all tests come before the
///   first statement of a section.
///
///   <c>goto case</c> and <c>goto default</c>, once the jumps of the switch are lowered
///   (<see cref="IRJumps"/>, which then says that the switch runs again:
///   <see cref="IRSwitch.IsReentered"/>): the block stands in a second block that is a loop
///   (<see cref="Loop"/>), the value is always in the local, and the jump is a store of a value
///   of its section to the local and a jump that starts the loop again. For <c>default</c> that
///   is a value no section has. A switch that has a section for every value of its type and a
///   <c>goto default</c> has none: that jump keeps the switch as its target, and an emitter that
///   took the chain refuses the method.
///
///       switch (value)                    block: {
///       {                                     if ((value == 1) || (value == 2)) {
///           case 1:                               result = 10;
///           case 2:                               break block;
///               result = 10;                  } else if (value == 5) {
///               break;                            result = 50;
///           case 5:                               break block;
///               result = 50;                  } else {
///               break;                            result = -1;
///           default:                              break block;
///               result = -1;                  }
///               break;                    }
///       }
///
/// Both forms always exist. The loader does not choose between them and knows no target: an
/// emitter does, switch by switch, with <see cref="UseLowered(IRProgram, Func{IRSwitchChain, bool})"/>,
/// after it chose for the jumps (<see cref="IRJumps.UseLowered(IRProgram, Func{IRJumps, bool})"/>):
/// the jumps of a method cannot be lowered once one of its switches is a chain. A switch it
/// does not name stays the switch, with no local added.
/// </summary>
public sealed class IRSwitchChain : IRLowering
{
    private readonly IRType _boolean;
    private IRLocal? _selector;
    private IRStatement? _lowered;
    private IRJumpBlock? _block;
    private IRJumpBlock? _loop;
    private List<IRSwitchTest>? _tests;

    internal IRSwitchChain(IRMethod method, IRSwitch switchStatement, IRType boolean)
        : base(method, Array.Empty<IRLocal>())
    {
        _boolean = boolean;
        Switch = switchStatement;
    }

    /// <summary>The switch.</summary>
    public IRSwitch Switch { get; }

    /// <summary>The switch as the program has it.</summary>
    public IRStatement Direct => Switch;

    /// <summary>
    /// The switch as a chain of tests: one statement, which is <see cref="Block"/>,
    /// <see cref="Loop"/> around it where the switch runs again, and where there is a
    /// <see cref="Selector"/> a block of the store to it and that. Until the form is used it is
    /// only shown: the statements of the sections still mean the switch.
    /// </summary>
    public IRStatement Lowered
    {
        get
        {
            if (_lowered == null) Build();
            return _lowered!;
        }
    }

    /// <summary>The block around the chain, which a <c>break</c> of the switch leaves.</summary>
    public IRJumpBlock Block
    {
        get
        {
            if (_lowered == null) Build();
            return _block!;
        }
    }

    /// <summary>The loop around <see cref="Block"/> that <c>goto case</c> and <c>goto default</c> start again, or null for a switch that does not run again.</summary>
    public IRJumpBlock? Loop
    {
        get
        {
            if (_lowered == null) Build();
            return _loop;
        }
    }

    /// <summary>
    /// The tests of the chain in its order, one for each section that has a value: which values
    /// belong to one section. Each is also on its <c>if</c> (<see cref="IRIf.SwitchTest"/>).
    /// </summary>
    public IReadOnlyList<IRSwitchTest> Tests
    {
        get
        {
            if (_lowered == null) Build();
            return _tests!;
        }
    }

    /// <summary>The local that holds the value of the switch in the lowered form, or null where the tests read the value itself.</summary>
    public IRLocal? Selector
    {
        get
        {
            if (!NeedsSelector) return null;
            if (_selector == null)
            {
                int count = 0;
                foreach (IRSwitchChain chain in Method.SwitchChains)
                {
                    if (chain._selector != null) count++;
                }
                _selector = new IRLocal("selector" + count.ToString(CultureInfo.InvariantCulture), Switch.Value.Type, isTemporary: true);
            }
            return _selector;
        }
    }

    public override IReadOnlyList<IRLocal> Locals => Selector is { } selector ? new[] { selector } : Array.Empty<IRLocal>();

    private bool NeedsSelector =>
        _selector != null || Switch.IsReentered || Switch.Value is not (IRLocalReference or IRParameterReference { Parameter.IsByReference: false });

    /// <summary>
    /// Puts the chain in the place of the switch for every switch of the program that
    /// <paramref name="useLowered"/> names, and returns how many that were. An emitter for a
    /// language without a switch, or without one over some types, calls it once, after it chose
    /// for the jumps and before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRSwitchChain, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the switches in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRSwitchChain, bool> useLowered)
    {
        if (method.SwitchChains.Count == 0 || method.Body == null) return 0;

        // The jumps of the method are found on the switches as the program wrote them.
        _ = method.Jumps;

        HashSet<IRSwitch>? taken = null;
        foreach (IRSwitchChain chain in method.SwitchChains)
        {
            if (chain.IsLowered || !useLowered(chain)) continue;
            taken ??= new HashSet<IRSwitch>(ReferenceEqualityComparer.Instance);
            taken.Add(chain.Switch);
        }
        if (taken == null) return 0;

        // A switch nested in a section is replaced before the switch around it.
        Rewrite(method.Body, statement => statement is IRSwitch switchStatement && taken.Contains(switchStatement) ? switchStatement.Chain!.Apply() : statement);
        return taken.Count;
    }

    /// <summary>The shown form is made again: the switch runs again now, or its value was replaced.</summary>
    internal void Reset()
    {
        if (IsLowered) return;
        _lowered = null;
        _block = null;
        _loop = null;
        _tests = null;
    }

    private IRExpression Read() => Selector is { } selector
        ? new IRLocalReference(selector)
        : Switch.Value is IRLocalReference local ? new IRLocalReference(local.Local) : new IRParameterReference(((IRParameterReference)Switch.Value).Parameter);

    private void Build()
    {
        // From the last section back: each test has the tests after it as its "else".
        IRStatement? rest = null;
        foreach (IRSwitchSection section in Switch.Sections)
        {
            if (section.IsDefault) rest = new IRBlock(section.Body);
        }
        _tests = new List<IRSwitchTest>();
        for (int i = Switch.Sections.Count - 1; i >= 0; i--)
        {
            IRSwitchSection section = Switch.Sections[i];
            if (section.IsDefault) continue;
            IRExpression? condition = null;
            IRExpression? value = null;
            var values = new List<IRLiteral>();
            foreach (IRLiteral label in section.Labels)
            {
                IRExpression read = Read();
                var constant = new IRLiteral(label.Type, label.Value);
                IRExpression test = new IRBinary(_boolean, IRBinaryOperator.Equal, read, constant);
                condition = condition == null ? test : new IRBinary(_boolean, IRBinaryOperator.LogicalOr, condition, test);
                value ??= read;
                values.Add(constant);
            }
            if (condition == null) continue;
            var chosen = new IRIf(condition, new IRBlock(section.Body), rest);
            chosen.SwitchTest = new IRSwitchTest(chosen, section, value!, values);
            _tests.Insert(0, chosen.SwitchTest);
            rest = chosen;
        }

        _block = new IRJumpBlock(isLoop: false);
        if (rest != null) _block.Statements.Add(rest);
        IRStatement result = _block;
        if (Switch.IsReentered)
        {
            _loop = new IRJumpBlock(isLoop: true);
            _loop.Statements.Add(_block);
            result = _loop;
        }
        if (Selector is { } selector)
        {
            var held = new IRBlock();
            held.Statements.Add(new IRExpressionStatement(new IRAssignment(new IRLocalReference(selector), Switch.Value)));
            held.Statements.Add(result);
            result = held;
        }
        _lowered = result;
    }

    private IRStatement Apply()
    {
        // The form that was shown may be of the switch as it was before its jumps or its value were lowered.
        _lowered = null;
        Build();
        IsLowered = true;
        if (_selector != null) Method.Locals.Add(_selector);

        foreach (IRSwitchSection section in Switch.Sections) NameBreaks(section.Body);
        if (_loop != null)
        {
            foreach (IRSwitchSection section in Switch.Sections) Rewrite(section.Body, Enter);
        }
        return _lowered!;
    }

    /// <summary>The breaks of the switch: the ones no loop and no switch inside it is around.</summary>
    private void NameBreaks(IReadOnlyList<IRStatement> statements)
    {
        foreach (IRStatement statement in statements) NameBreaks(statement);
    }

    private void NameBreaks(IRStatement? statement)
    {
        switch (statement)
        {
            case IRBreak leave:
                // A break that names a block already is one of a switch inside this one that is a chain.
                leave.Target ??= _block;
                break;
            case IRBlock block:
                NameBreaks(block.Statements);
                break;
            case IRJumpBlock block:
                NameBreaks(block.Statements);
                break;
            case IRJumpStates states:
                foreach (IRBlock part in states.Parts) NameBreaks(part.Statements);
                break;
            case IRIf conditional:
                NameBreaks(conditional.WhenTrue);
                NameBreaks(conditional.WhenFalse);
                break;
            case IRTry tryStatement:
                NameBreaks(tryStatement.Body.Statements);
                foreach (IRCatch handler in tryStatement.Catches) NameBreaks(handler.Body.Statements);
                if (tryStatement.Finally != null) NameBreaks(tryStatement.Finally.Statements);
                break;
            case IRUsing usingStatement:
                NameBreaks(usingStatement.Body.Statements);
                break;
            case IRLock lockStatement:
                NameBreaks(lockStatement.Body.Statements);
                break;
        }
    }

    /// <summary>"goto case" and "goto default" of this switch: the local gets a value of the section, and the loop starts again.</summary>
    private IRStatement Enter(IRStatement statement)
    {
        if (statement is not IRGoto jump || !ReferenceEquals(jump.Target, Switch) || jump.Section == null) return statement;
        IRLiteral? value = jump.Section.Labels.Count > 0 ? new IRLiteral(jump.Section.Labels[0].Type, jump.Section.Labels[0].Value) : UnusedValue();
        if (value == null) return statement;

        jump.Target = _loop;
        var entered = new IRBlock();
        entered.Statements.Add(new IRExpressionStatement(new IRAssignment(new IRLocalReference(_selector!), value)));
        entered.Statements.Add(jump);
        return entered;
    }

    /// <summary>A value of the type the switch is over that no section has, which reaches "default"; null when there is none.</summary>
    private IRLiteral? UnusedValue()
    {
        IRType type = Switch.Value.Type;
        var taken = new HashSet<decimal>();
        foreach (IRSwitchSection section in Switch.Sections)
        {
            foreach (IRLiteral label in section.Labels)
            {
                taken.Add(label.Value switch
                {
                    bool value => value ? 1 : 0,
                    char value => value,
                    null => 0,
                    _ => Convert.ToDecimal(label.Value, CultureInfo.InvariantCulture)
                });
            }
        }

        (decimal least, decimal most) = type.ScalarPrimitive switch
        {
            IRPrimitive.Boolean => (0m, 1m),
            IRPrimitive.Char => (char.MinValue, char.MaxValue),
            IRPrimitive.SByte => (sbyte.MinValue, sbyte.MaxValue),
            IRPrimitive.Byte => (byte.MinValue, byte.MaxValue),
            IRPrimitive.Int16 => (short.MinValue, short.MaxValue),
            IRPrimitive.UInt16 => (ushort.MinValue, ushort.MaxValue),
            IRPrimitive.UInt32 => (uint.MinValue, uint.MaxValue),
            IRPrimitive.Int64 => (long.MinValue, long.MaxValue),
            IRPrimitive.UInt64 => (ulong.MinValue, ulong.MaxValue),
            _ => ((decimal)int.MinValue, (decimal)int.MaxValue)
        };

        // The values from 0 up, then the ones below 0: more sections than these are no program.
        const decimal Tried = 70000;
        decimal? unused = null;
        for (decimal candidate = 0; candidate <= most && candidate <= Tried && unused == null; candidate++)
        {
            if (!taken.Contains(candidate)) unused = candidate;
        }
        for (decimal candidate = -1; candidate >= least && candidate >= -Tried && unused == null; candidate--)
        {
            if (!taken.Contains(candidate)) unused = candidate;
        }
        if (unused is not { } found) return null;

        object boxed = type.ScalarPrimitive switch
        {
            IRPrimitive.Boolean => found != 0,
            IRPrimitive.Char => (char)(int)found,
            IRPrimitive.SByte => (sbyte)found,
            IRPrimitive.Byte => (byte)found,
            IRPrimitive.Int16 => (short)found,
            IRPrimitive.UInt16 => (ushort)found,
            IRPrimitive.UInt32 => (uint)found,
            IRPrimitive.Int64 => (long)found,
            IRPrimitive.UInt64 => (ulong)found,
            _ => (int)found
        };
        return new IRLiteral(type, boxed);
    }

    // ---------------------------------------------------------------------------------------------
    // Statements replaced where they stand: in a list, or as the body of an "if" or of a loop.
    // ---------------------------------------------------------------------------------------------
    private static void Rewrite(List<IRStatement> statements, Func<IRStatement, IRStatement> replace)
    {
        for (int i = 0; i < statements.Count; i++) statements[i] = Rewrite(statements[i], replace);
    }

    /// <summary>Replaces what is nested in a statement, then the statement itself.</summary>
    private static IRStatement Rewrite(IRStatement statement, Func<IRStatement, IRStatement> replace)
    {
        switch (statement)
        {
            case IRBlock block:
                Rewrite(block.Statements, replace);
                break;
            case IRJumpBlock block:
                Rewrite(block.Statements, replace);
                break;
            case IRJumpStates states:
                foreach (IRBlock part in states.Parts) Rewrite(part.Statements, replace);
                break;
            case IRIf conditional:
                conditional.WhenTrue = Rewrite(conditional.WhenTrue, replace);
                if (conditional.WhenFalse != null) conditional.WhenFalse = Rewrite(conditional.WhenFalse, replace);
                break;
            case IRWhile loop:
                loop.Body = Rewrite(loop.Body, replace);
                break;
            case IRDoWhile loop:
                loop.Body = Rewrite(loop.Body, replace);
                break;
            case IRFor loop:
                Rewrite(loop.Initializers, replace);
                loop.Body = Rewrite(loop.Body, replace);
                break;
            case IRSwitch switchStatement:
                foreach (IRSwitchSection section in switchStatement.Sections) Rewrite(section.Body, replace);
                break;
            case IRTry tryStatement:
                Rewrite(tryStatement.Body.Statements, replace);
                foreach (IRCatch handler in tryStatement.Catches) Rewrite(handler.Body.Statements, replace);
                if (tryStatement.Finally != null) Rewrite(tryStatement.Finally.Statements, replace);
                break;
            case IRUsing usingStatement:
                Rewrite(usingStatement.Body.Statements, replace);
                break;
            case IRLock lockStatement:
                Rewrite(lockStatement.Body.Statements, replace);
                break;
        }
        return replace(statement);
    }
}

/// <summary>
/// The test of one section of a switch that is a chain of tests (<see cref="IRSwitchChain"/>):
/// which values belong to the section. The condition of <see cref="If"/> says the same with
/// one <c>==</c> for each value, joined with <c>||</c>, and these are its nodes: an emitter
/// writes one of the two, the condition or a test of its own language for "the value is one of
/// these constants".
/// </summary>
public sealed class IRSwitchTest
{
    internal IRSwitchTest(IRIf test, IRSwitchSection section, IRExpression value, IReadOnlyList<IRLiteral> values)
    {
        If = test;
        Section = section;
        Value = value;
        Values = values;
    }

    /// <summary>The <c>if</c> of the chain that is this test.</summary>
    public IRIf If { get; }

    /// <summary>The section whose statements are the branch.</summary>
    public IRSwitchSection Section { get; }

    /// <summary>
    /// The value of the switch as the tests read it: the local that holds it, or the local or
    /// parameter the switch is over. It is the left side of the first <c>==</c> of the condition.
    /// </summary>
    public IRExpression Value { get; }

    /// <summary>
    /// The constants of the section in the order they are written, one or more: the right
    /// sides of the <c>==</c> tests of the condition.
    /// </summary>
    public IReadOnlyList<IRLiteral> Values { get; }
}
