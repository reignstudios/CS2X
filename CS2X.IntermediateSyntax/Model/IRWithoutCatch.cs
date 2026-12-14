using System.Globalization;

namespace CS2X.IntermediateSyntax;

/// <summary>
/// A try statement, a using statement or a lock statement, as the program has it and as a
/// program has it that is built without <c>try</c> and <c>catch</c>: a build for a platform
/// whose language has no exception handling, or a build that was asked to do without it.
///
/// This is a form for a kind of build and not a lowering (<see cref="IRLowering"/>): the two
/// forms do not mean the same. In a build without <c>try</c> and <c>catch</c> nothing that is
/// thrown is caught. A <see cref="IRThrow"/> stays in the method body, and the emitter writes
/// it as the end of the program: the error is reported and the program ends there. So:
///
///   A <c>catch</c> clause is never entered, and is not in the form at all.
///
///   The code of a <c>finally</c> block, the <c>Dispose</c> of a <c>using</c> and the exit of a
///   <c>lock</c> still run on every way out of the body that is no error: its end, and a jump
///   out of it (<c>return</c>, <c>break</c>, <c>continue</c>, <c>goto</c>). They do not run
///   for something thrown: the program has ended by then.
///
/// <see cref="Direct"/> is the form in the method body: the <see cref="IRTry"/>, the
/// <see cref="IRUsing"/> or the <see cref="IRLock"/>.
///
/// <see cref="Lowered"/> is one statement, a block of plain statements:
///
///   A try statement without a finally block is its body.
///
///   Where no jump leaves the body, the body and then <see cref="After"/> (the finally block,
///   or the Dispose of a using statement). A lock statement stays the statement it is.
///
///   Where one jump leaves the body and it is the last statement of the body, the body without
///   it, <see cref="After"/>, and the jump. A <c>return</c> of a value that is no constant
///   first stores the value to <see cref="Result"/>, in the body, where the program evaluated
///   it, and returns that local.
///
///   Otherwise the body stands in an <see cref="IRJumpBlock"/> (<see cref="Block"/>). A jump
///   out of the body stores which jump it is to <see cref="Left"/> (and what a <c>return</c>
///   returns to <see cref="Result"/>) and leaves that block. After <see cref="After"/> a chain
///   of tests of <see cref="Left"/> carries the jump out, where it means what it meant: it can
///   be a jump out of the body of another such statement around this one.
///
///       try                               left0 = 0;
///       {                                 block: {
///           if (Skip(i)) continue;            if (Skip(i)) { left0 = 1; break block; }
///           if (Done(i)) return i;            if (Done(i)) { result0 = i; left0 = 2; break block; }
///           Work(i);                          Work(i);
///       }                                 }
///       catch (Exception) { ... }         Count();
///       finally { Count(); }              if (left0 == 1) continue;
///                                         else if (left0 == 2) return result0;
///
///   A lock statement stays a lock statement around that block: no jump leaves its body any
///   more, so its exit is one place, after the body.
///
/// Both forms always exist, and the loader does not choose between them and knows no target.
/// An emitter does, statement by statement, with
/// <see cref="UseLowered(IRProgram, Func{IRWithoutCatch, bool})"/>, after it chose for the
/// jumps (<see cref="IRJumps"/>) and the switches (<see cref="IRSwitchChain"/>) of the
/// program: what a jump out of a body is depends on the form those have. A statement the
/// emitter does not name stays as it is, with no local added.
/// <see cref="IRLowering.UseLowered(IRProgram, Func{IRLowering, bool})"/> never takes this form.
/// </summary>
public sealed class IRWithoutCatch
{
    private readonly IRType _boolean;
    private readonly IRType _int32;
    private IRStatement? _lowered;
    private IRJumpBlock? _block;
    private IRLocal? _left;
    private IRLocal? _result;
    private bool _usesLeft;
    private bool _usesResult;

    internal IRWithoutCatch(IRMethod method, IRStatement statement, IRType boolean, IRType int32)
    {
        Method = method;
        Statement = statement;
        _boolean = boolean;
        _int32 = int32;
    }

    /// <summary>The method whose body contains the statement.</summary>
    public IRMethod Method { get; }

    /// <summary>The statement: an <see cref="IRTry"/>, an <see cref="IRUsing"/> or an <see cref="IRLock"/>.</summary>
    public IRStatement Statement { get; }

    /// <summary>The statement as the program has it.</summary>
    public IRStatement Direct => Statement;

    /// <summary>The body of the statement.</summary>
    public IRBlock Body => Statement switch
    {
        IRTry tryStatement => tryStatement.Body,
        IRUsing usingStatement => usingStatement.Body,
        _ => ((IRLock)Statement).Body
    };

    /// <summary>
    /// What runs when the body is left: the finally block of a try statement or the Dispose of
    /// a using statement. Null for a try statement without a finally block, and for a lock
    /// statement, whose exit the emitter writes.
    /// </summary>
    public IRStatement? After => Statement switch
    {
        IRTry tryStatement => tryStatement.Finally,
        IRUsing usingStatement => usingStatement.Dispose,
        _ => null
    };

    /// <summary>
    /// The statement for a build without <c>try</c> and <c>catch</c>. Until the form is used it
    /// is only shown: the jumps out of the body still stand in the body.
    /// </summary>
    public IRStatement Lowered
    {
        get
        {
            if (_lowered == null) Build();
            return _lowered!;
        }
    }

    /// <summary>The block around the body that a jump out of the body leaves, or null where no jump has to.</summary>
    public IRJumpBlock? Block
    {
        get
        {
            if (_lowered == null) Build();
            return _block;
        }
    }

    /// <summary>The local that says which jump left the body (0 for none), or null where no jump has to say it.</summary>
    public IRLocal? Left
    {
        get
        {
            if (_lowered == null) Build();
            return _usesLeft ? _left : null;
        }
    }

    /// <summary>The local that holds what a <c>return</c> in the body returns until <see cref="After"/> has run, or null.</summary>
    public IRLocal? Result
    {
        get
        {
            if (_lowered == null) Build();
            return _usesResult ? _result : null;
        }
    }

    /// <summary>The locals only the lowered form uses. They are not in <see cref="IRMethod.Locals"/> until that form is used.</summary>
    public IReadOnlyList<IRLocal> Locals
    {
        get
        {
            if (_lowered == null) Build();
            var locals = new List<IRLocal>(2);
            if (Left is { } left) locals.Add(left);
            if (Result is { } result) locals.Add(result);
            return locals;
        }
    }

    /// <summary>True once the lowered form has taken the place of the statement in the method body.</summary>
    public bool IsLowered { get; private set; }

    /// <summary>
    /// Puts the form without <c>try</c> and <c>catch</c> in the place of every such statement
    /// of the program that <paramref name="useLowered"/> names, and returns how many that were.
    /// An emitter calls it once, after it chose for the jumps and the switches and before it
    /// reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRWithoutCatch, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the statements in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRWithoutCatch, bool> useLowered)
    {
        if (method.WithoutCatch.Count == 0 || method.Body == null) return 0;

        // The jumps of the method are found on the statements as the program wrote them.
        _ = method.Jumps;

        Dictionary<IRStatement, IRWithoutCatch>? taken = null;
        foreach (IRWithoutCatch place in method.WithoutCatch)
        {
            if (place.IsLowered || !useLowered(place)) continue;
            taken ??= new Dictionary<IRStatement, IRWithoutCatch>(ReferenceEqualityComparer.Instance);
            taken.Add(place.Statement, place);
        }
        if (taken == null) return 0;

        // A statement nested in another is replaced first: what the outer one finds in its body are plain statements.
        IRWalk.Replace(method.Body.Statements, statement => taken.TryGetValue(statement, out IRWithoutCatch? place) ? place.Apply() : statement);

        // What the body contains now.
        bool hasTry = false;
        bool hasUsing = false;
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            hasTry |= statement is IRTry;
            hasUsing |= statement is IRUsing;
        }
        method.HasTry = hasTry;
        method.HasUsing = hasUsing;
        return taken.Count;
    }

    // ---------------------------------------------------------------------------------------------
    // The jumps that leave the body
    // ---------------------------------------------------------------------------------------------

    /// <summary>What a jump out of the body is: jumps that are the same jump share one number.</summary>
    private readonly record struct Kind(int Statement, object? Target, string? Label, int Part, object? Section);

    private static Kind KindOf(IRStatement jump)
    {
        return jump switch
        {
            IRReturn => new Kind(0, null, null, 0, null),
            IRBreak leave => new Kind(1, leave.Target, null, 0, null),
            IRContinue => new Kind(2, null, null, 0, null),
            IRGoto { Target: null } direct => new Kind(3, null, direct.Label, 0, null),
            IRGoto lowered => new Kind(4, lowered.Target, null, lowered.Part, lowered.Section),
            _ => throw new InvalidOperationException($"'{jump.GetType().Name}' is no jump.")
        };
    }

    private sealed class Search
    {
        /// <summary>The blocks, parts and switches inside the body: a jump that names one of them stays inside.</summary>
        public HashSet<IRStatement> Inside { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>The labels inside the body, for a goto in its direct form.</summary>
        public HashSet<string> Labels { get; } = new(StringComparer.Ordinal);

        public List<IRStatement> Found { get; } = new();
    }

    /// <summary>The jumps in the body that leave it, in the order they stand in it.</summary>
    private List<IRStatement> Leaving()
    {
        var search = new Search();
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(Body))
        {
            switch (statement)
            {
                case IRJumpBlock or IRJumpStates or IRSwitch:
                    search.Inside.Add(statement);
                    break;
                case IRLabel label:
                    search.Labels.Add(label.Name);
                    break;
            }
        }
        Find(Body, inLoop: false, inBreakable: false, search);
        return search.Found;
    }

    /// <param name="inLoop">True inside a loop of the body: "continue" means that loop.</param>
    /// <param name="inBreakable">True inside a loop or a switch of the body: "break" means that.</param>
    private static void Find(IRStatement? statement, bool inLoop, bool inBreakable, Search search)
    {
        switch (statement)
        {
            case IRReturn:
                search.Found.Add(statement);
                break;
            case IRBreak leave:
                if (leave.Target != null ? !search.Inside.Contains(leave.Target) : !inBreakable) search.Found.Add(leave);
                break;
            case IRContinue:
                if (!inLoop) search.Found.Add(statement);
                break;
            case IRGoto jump:
                if (jump.Target != null ? !search.Inside.Contains(jump.Target) : !search.Labels.Contains(jump.Label)) search.Found.Add(jump);
                break;
            case IRBlock block:
                foreach (IRStatement child in block.Statements) Find(child, inLoop, inBreakable, search);
                break;
            case IRJumpBlock block:
                foreach (IRStatement child in block.Statements) Find(child, inLoop, inBreakable, search);
                break;
            case IRJumpStates states:
                foreach (IRBlock part in states.Parts) Find(part, inLoop, inBreakable, search);
                break;
            case IRIf conditional:
                Find(conditional.WhenTrue, inLoop, inBreakable, search);
                Find(conditional.WhenFalse, inLoop, inBreakable, search);
                break;
            case IRWhile loop:
                Find(loop.Body, true, true, search);
                break;
            case IRDoWhile loop:
                Find(loop.Body, true, true, search);
                break;
            case IRFor loop:
                Find(loop.Body, true, true, search);
                break;
            case IRSwitch switchStatement:
                foreach (IRSwitchSection section in switchStatement.Sections)
                {
                    foreach (IRStatement child in section.Body) Find(child, inLoop, true, search);
                }
                break;
            case IRTry tryStatement:
                Find(tryStatement.Body, inLoop, inBreakable, search);
                foreach (IRCatch handler in tryStatement.Catches) Find(handler.Body, inLoop, inBreakable, search);
                Find(tryStatement.Finally, inLoop, inBreakable, search);
                break;
            case IRUsing usingStatement:
                Find(usingStatement.Body, inLoop, inBreakable, search);
                break;
            case IRLock lockStatement:
                Find(lockStatement.Body, inLoop, inBreakable, search);
                break;
        }
    }

    /// <summary>The list that ends the body and its last statement: the one of a block that is the last statement, and so on.</summary>
    private static (List<IRStatement> List, IRStatement? Last) End(IRBlock body)
    {
        List<IRStatement> list = body.Statements;
        while (list.Count > 0 && list[^1] is IRBlock nested) list = nested.Statements;
        return (list, list.Count > 0 ? list[^1] : null);
    }

    // ---------------------------------------------------------------------------------------------
    // The form
    // ---------------------------------------------------------------------------------------------

    private int Index(Func<IRWithoutCatch, IRLocal?> local)
    {
        int count = 0;
        foreach (IRWithoutCatch place in Method.WithoutCatch)
        {
            if (local(place) != null) count++;
        }
        return count;
    }

    private IRLocal LeftLocal()
    {
        _usesLeft = true;
        return _left ??= new IRLocal("left" + Index(place => place._left).ToString(CultureInfo.InvariantCulture), _int32, isTemporary: true);
    }

    private IRLocal ResultLocal()
    {
        _usesResult = true;
        return _result ??= new IRLocal("result" + Index(place => place._result).ToString(CultureInfo.InvariantCulture), Method.ReturnType, isTemporary: true);
    }

    private static IRStatement Store(IRLocal local, IRExpression value) => new IRExpressionStatement(new IRAssignment(new IRLocalReference(local), value));

    private IRLiteral Number(int value) => new(_int32, value);

    /// <summary>What a jump out of the body is once the body has been left: the jump, or for a value that was stored the return of it.</summary>
    private IRStatement Carried(IRStatement jump, bool stored)
    {
        return stored ? new IRReturn(new IRLocalReference(ResultLocal())) { Location = jump.Location } : jump;
    }


    /// <summary>The steps of the form that change the body, which are taken when the form is used.</summary>
    private Action? _change;

    private void Build()
    {
        _block = null;
        _change = null;
        _usesLeft = false;
        _usesResult = false;
        IRBlock body = Body;
        IRStatement? after = After;

        if (Statement is IRTry && after == null)
        {
            _lowered = body;
            return;
        }

        List<IRStatement> leaving = Leaving();
        var result = new IRBlock();
        if (leaving.Count == 0)
        {
            if (Statement is IRLock)
            {
                _lowered = Statement;
                return;
            }
            result.Statements.Add(body);
            result.Statements.Add(after!);
            _lowered = result;
            return;
        }

        (List<IRStatement> end, IRStatement? last) = End(body);
        if (leaving.Count == 1 && ReferenceEquals(leaving[0], last))
        {
            // The one jump out of the body is where the body ends: what runs after the body runs there, and then the jump.
            IRStatement jump = last!;
            // A constant is returned as it stands; any other value is evaluated in the body, where the program evaluated it.
            bool stored = jump is IRReturn { Value: not (null or IRLiteral) };
            IRStatement? held = stored ? Store(ResultLocal(), ((IRReturn)jump).Value!) : null;
            _change = () =>
            {
                end.RemoveAt(end.Count - 1);
                if (held != null) end.Add(held);
            };
            result.Statements.Add(Statement is IRLock ? Statement : body);
            if (after != null) result.Statements.Add(after);
            result.Statements.Add(Carried(jump, stored));
            _lowered = result;
            return;
        }

        var block = new IRJumpBlock(isLoop: false);
        block.Statements.Add(body);
        _block = block;
        IRLocal left = LeftLocal();

        // The jumps that are the same jump, in the order the first of each stands in the body.
        var kinds = new List<Kind>();
        var first = new List<IRStatement>();
        var replaced = new Dictionary<IRStatement, IRStatement>(ReferenceEqualityComparer.Instance);
        foreach (IRStatement jump in leaving)
        {
            Kind kind = KindOf(jump);
            int number = kinds.IndexOf(kind);
            if (number < 0)
            {
                number = kinds.Count;
                kinds.Add(kind);
                first.Add(jump);
            }

            var leave = new IRBlock();
            if (jump is IRReturn { Value: { } value }) leave.Statements.Add(Store(ResultLocal(), value));
            leave.Statements.Add(Store(left, Number(number + 1)));
            leave.Statements.Add(new IRBreak { Target = block, Location = jump.Location });
            replaced.Add(jump, leave);
        }
        _change = () => IRWalk.Replace(body.Statements, statement => replaced.TryGetValue(statement, out IRStatement? leave) ? leave : statement);

        result.Statements.Add(Store(left, Number(0)));
        if (Statement is IRLock locked)
        {
            // The lock statement around the block: nothing leaves its body by a jump.
            var guarded = new IRLock(locked.Resource, locked.IsLockObject) { Location = locked.Location, WithoutCatch = this };
            guarded.Body.Statements.Add(block);
            result.Statements.Add(guarded);
        }
        else
        {
            result.Statements.Add(block);
            result.Statements.Add(after!);
        }

        // From the last jump back: each test has the tests after it as its "else".
        IRStatement? rest = null;
        for (int i = first.Count - 1; i >= 0; i--)
        {
            var carried = new IRBlock();
            carried.Statements.Add(Carried(first[i], stored: first[i] is IRReturn { Value: not null }));
            rest = new IRIf(new IRBinary(_boolean, IRBinaryOperator.Equal, new IRLocalReference(left), Number(i + 1)), carried, rest);
        }
        result.Statements.Add(rest!);
        _lowered = result;
    }

    private IRStatement Apply()
    {
        // The form that was shown may be of the statement as it was before what is nested in it was replaced.
        _lowered = null;
        Build();
        IsLowered = true;
        _change?.Invoke();
        _change = null;
        foreach (IRLocal local in Locals) Method.Locals.Add(local);
        return _lowered!;
    }
}
