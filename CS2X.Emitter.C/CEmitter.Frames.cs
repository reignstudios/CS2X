using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

// -------------------------------------------------------------------------------------------------
// Shadow stack: which locals are in the frame
//
// The frame of a function exists for the collector: a reference must be in it while something
// can collect and the function still needs it. A local that never holds a value across such a
// point needs no place there. It is then an ordinary C variable, which the C compiler keeps in
// a register; a member of the frame is memory it must write, because the frame is reachable
// from cs2x_shadow_top.
//
// That matters most for structs (tuples). A struct in the frame is written a member at a time
// and read as a whole, or the other way round, and GCC and Clang copy a small struct with one
// 16-byte load: the processor cannot forward the two 8-byte stores it has just made to that
// load and waits for them to reach the cache. On the treap benchmark that was half of the run
// time.
//
// LocalsOffFrame finds such locals with a rule that needs no flow analysis and errs on the
// side of the frame:
//
//   - Every use of the local is in an expression statement, a declaration or a return that is
//     directly in one block, and every statement of that block between the first and the last
//     of them is one of those three. So the uses run in the order they are written, each time
//     from the first: nothing jumps in between them, and a loop around the block starts over.
//   - Walking those statements in the order C# evaluates them, every read finds a value that
//     was assigned since the last point where something can collect (a whole assignment, or
//     an assignment of every field of a struct), and nothing can collect from the read to the
//     end of the statement it is in, where what was read has been stored or dropped.
//   - "Can collect" is everything but the few expressions that are known to be plain C:
//     constants, variables, fields, array elements, arithmetic and comparisons,
//     conversions that make no object, assignments, "?:" and sequences. A call, a new object
//     or array, a box and anything not in that list
//     count, before their operands as well as after: where the emitter puts what they do is
//     its own business. With threads a return in a function with a loop counts too (the yield
//     check or poll in front of it), and so does a return in a function with a try, using or
//     lock statement once its value is computed: the value is in a temporary of the frame by
//     then, and the finally blocks run.
//
// A local that is passed on (an argument, a receiver, by reference) is therefore never off the
// frame, and the rule of cs2x_gc_portable.h stands: what a function passes, it holds in its
// frame. The emitter checks the list it relies on where it emits (Statement): a statement the
// walk took for plain C must not have reached Safepoint().
// -------------------------------------------------------------------------------------------------
public sealed partial class CEmitter
{
    /// <summary>True when the local is a member of the frame of the function being emitted.</summary>
    private bool InFrame(IRLocal local)
    {
        return IsSlotType(local.Type) && !(_fn.OffFrame != null && _fn.OffFrame.Contains(local));
    }

    /// <summary>True when the expression is, or is part of, a local that is not in the frame though its type holds references.</summary>
    private bool IsOffFrame(IRExpression expression)
    {
        return _fn.OffFrame != null && IRWalk.Root(expression) is IRLocal local && _fn.OffFrame.Contains(local);
    }

    private static bool IsPlainStatement(IRStatement statement)
    {
        return statement is IRExpressionStatement or IRLocalDeclaration or IRReturn or IREmptyStatement;
    }

    /// <summary>
    /// The locals of a method that hold references but need no place in its frame, or null when
    /// there are none. <paramref name="quiet"/> receives the statements the answer relies on to
    /// contain nothing that can collect.
    /// </summary>
    private HashSet<IRLocal>? LocalsOffFrame(IRMethod method, out HashSet<IRStatement>? quiet)
    {
        quiet = null;
        if (!_shadow || method.Body == null) return null;

        var candidates = new HashSet<IRLocal>();
        foreach (IRLocal local in method.Locals)
        {
            if (IsSlotType(local.Type)) candidates.Add(local);
        }
        if (candidates.Count == 0) return null;

        // Every mention of a candidate anywhere in the method.
        var mentions = new Dictionary<IRLocal, int>();
        bool loops = false;
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            switch (statement)
            {
                case IRLocalDeclaration { Initializer: not null } declaration:
                    Count(mentions, candidates, declaration.Local);
                    break;
                case IRTry tryStatement:
                    // The variable of a catch block is assigned where the exception arrives.
                    foreach (IRCatch handler in tryStatement.Catches)
                    {
                        if (handler.Local != null) candidates.Remove(handler.Local);
                    }
                    break;
                case IRWhile or IRDoWhile or IRFor or IRGoto:
                    loops = true;
                    break;
            }
        }
        foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
        {
            if (expression is IRLocalReference reference) Count(mentions, candidates, reference.Local);
        }

        // The mentions in plain statements that are directly in a block, and where they are.
        var homes = new Dictionary<IRLocal, FrameHome>();
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            if (statement is not IRBlock block) continue;
            for (int i = 0; i < block.Statements.Count; i++)
            {
                IRStatement child = block.Statements[i];
                if (!IsPlainStatement(child)) continue;
                if (child is IRLocalDeclaration { Initializer: not null } declaration) Note(homes, candidates, declaration.Local, block, i);
                foreach (IRExpression expression in IRWalk.AllExpressions(child))
                {
                    if (expression is IRLocalReference reference) Note(homes, candidates, reference.Local, block, i);
                }
            }
        }

        var blocks = new Dictionary<IRBlock, List<IRLocal>>();
        foreach (IRLocal local in method.Locals)
        {
            if (!candidates.Contains(local) || !homes.TryGetValue(local, out FrameHome? home)) continue;
            if (home.Mixed || home.Mentions != mentions[local]) continue;
            bool plain = true;
            for (int i = home.First; i <= home.Last && plain; i++) plain = IsPlainStatement(home.Block.Statements[i]);
            if (!plain) continue;
            if (!blocks.TryGetValue(home.Block, out List<IRLocal>? list)) blocks.Add(home.Block, list = new List<IRLocal>());
            list.Add(local);
        }
        if (blocks.Count == 0) return null;

        HashSet<IRLocal>? result = null;
        bool returnCollects = Yields && loops;
        foreach (KeyValuePair<IRBlock, List<IRLocal>> entry in blocks)
        {
            var walk = new FrameWalk(entry.Value, returnCollects, method.HasTry || method.HasUsing || method.HasLock);
            int first = entry.Value.Min(local => homes[local].First);
            int last = entry.Value.Max(local => homes[local].Last);
            var calm = new List<IRStatement>();
            for (int i = first; i <= last; i++)
            {
                IRStatement statement = entry.Key.Statements[i];
                if (!IsPlainStatement(statement))
                {
                    // Not between the uses of any local that is left, but between those of two of them.
                    walk.Collect();
                    walk.EndOfStatement();
                    continue;
                }
                if (walk.Statement(statement)) calm.Add(statement);
            }
            foreach (IRLocal local in entry.Value)
            {
                if (walk.Failed(local)) continue;
                (result ??= new HashSet<IRLocal>()).Add(local);
            }
            if (calm.Count > 0) (quiet ??= new HashSet<IRStatement>()).UnionWith(calm);
        }
        if (result == null) quiet = null;
        return result;
    }

    private static void Count(Dictionary<IRLocal, int> mentions, HashSet<IRLocal> candidates, IRLocal local)
    {
        if (!candidates.Contains(local)) return;
        mentions.TryGetValue(local, out int count);
        mentions[local] = count + 1;
    }

    private static void Note(Dictionary<IRLocal, FrameHome> homes, HashSet<IRLocal> candidates, IRLocal local, IRBlock block, int index)
    {
        if (!candidates.Contains(local)) return;
        if (!homes.TryGetValue(local, out FrameHome? home))
        {
            homes.Add(local, new FrameHome { Block = block, First = index, Last = index, Mentions = 1 });
            return;
        }
        home.Mentions++;
        if (!ReferenceEquals(home.Block, block)) home.Mixed = true;
        else if (index > home.Last) home.Last = index;
        else if (index < home.First) home.First = index;
    }

    /// <summary>Where the plain statements that mention a local are.</summary>
    private sealed class FrameHome
    {
        public IRBlock Block = null!;
        public int First;
        public int Last;
        public int Mentions;

        /// <summary>They are in more than one block.</summary>
        public bool Mixed;
    }

    /// <summary>
    /// Walks the plain statements of one block in the order they are evaluated and keeps, for
    /// each local it was given, what of it holds a value assigned since the last point where
    /// something can collect.
    /// </summary>
    private sealed class FrameWalk
    {
        private sealed class State
        {
            public bool Whole;
            public HashSet<IRField>? Fields;

            /// <summary>Read in the statement being walked: what was read is in use until the statement ends.</summary>
            public bool InUse;
            public bool Failed;
        }

        private readonly Dictionary<IRLocal, State> _states = new();
        private readonly bool _returnCollects;
        private readonly bool _returnUnwinds;
        private int _collections;

        public FrameWalk(IEnumerable<IRLocal> locals, bool returnCollects, bool returnUnwinds)
        {
            foreach (IRLocal local in locals) _states.Add(local, new State());
            _returnCollects = returnCollects;
            _returnUnwinds = returnUnwinds;
        }

        public bool Failed(IRLocal local) => _states[local].Failed;

        /// <summary>Walks one plain statement; true when nothing in it can collect.</summary>
        public bool Statement(IRStatement statement)
        {
            int before = _collections;
            switch (statement)
            {
                case IRExpressionStatement expression:
                    TopLevel(expression.Expression);
                    break;
                case IRLocalDeclaration { Initializer: { } initializer } declaration:
                    TopLevel(initializer);
                    Assigned(declaration.Local, null);
                    break;
                case IRReturn returned:
                    if (_returnCollects) Collect();
                    if (returned.Value != null) TopLevel(returned.Value);
                    if (_returnUnwinds)
                    {
                        EndOfStatement();
                        Collect();
                    }
                    break;
            }
            EndOfStatement();
            return _collections == before;
        }

        /// <summary>Something can collect here.</summary>
        public void Collect()
        {
            _collections++;
            foreach (State state in _states.Values)
            {
                if (state.InUse) state.Failed = true;
                Forget(state);
            }
        }

        public void EndOfStatement()
        {
            foreach (State state in _states.Values) state.InUse = false;
        }

        private static void Forget(State state)
        {
            state.Whole = false;
            state.Fields?.Clear();
        }

        /// <summary>
        /// The expression of a statement. The effects of a sequence there are statements of their
        /// own in C, one after the other, so what one of them read is no longer in use at the next.
        /// </summary>
        private void TopLevel(IRExpression expression)
        {
            while (expression is IRSequence sequence)
            {
                foreach (IRExpression effect in sequence.Effects)
                {
                    TopLevel(effect);
                    EndOfStatement();
                }
                expression = sequence.Value;
            }
            Visit(expression);
        }

        private void Read(IRLocal local, IRField? field)
        {
            if (!_states.TryGetValue(local, out State? state)) return;
            if (!state.Whole && !(field != null && state.Fields != null && state.Fields.Contains(field))) state.Failed = true;
            state.InUse = true;
        }

        private void Assigned(IRLocal local, IRField? field)
        {
            if (!_states.TryGetValue(local, out State? state)) return;
            if (field == null)
            {
                state.Whole = true;
                return;
            }
            state.Fields ??= new HashSet<IRField>();
            state.Fields.Add(field);
            if (state.Fields.Count == local.Type.Fields.Count) state.Whole = true;
        }

        private void Fail(IRLocal local)
        {
            if (_states.TryGetValue(local, out State? state)) state.Failed = true;
        }

        /// <summary>A part that is evaluated or not: an assignment in it counts for nothing afterwards.</summary>
        private void Conditional(IRExpression first, IRExpression? second)
        {
            var saved = new Dictionary<State, (bool Whole, HashSet<IRField>? Fields)>();
            foreach (State state in _states.Values) saved.Add(state, (state.Whole, state.Fields == null ? null : new HashSet<IRField>(state.Fields)));
            int before = _collections;

            Visit(first);
            if (second != null)
            {
                Restore(saved, copy: true);
                Visit(second);
            }

            if (_collections != before)
            {
                foreach (State state in _states.Values) Forget(state);
            }
            else
            {
                Restore(saved, copy: false);
            }
        }

        private static void Restore(Dictionary<State, (bool Whole, HashSet<IRField>? Fields)> saved, bool copy)
        {
            foreach (KeyValuePair<State, (bool Whole, HashSet<IRField>? Fields)> entry in saved)
            {
                entry.Key.Whole = entry.Value.Whole;
                entry.Key.Fields = entry.Value.Fields == null ? null : copy ? new HashSet<IRField>(entry.Value.Fields) : entry.Value.Fields;
            }
        }

        private void Visit(IRExpression expression)
        {
            switch (expression)
            {
                case IRLiteral:
                case IRDefault:
                case IRParameterReference:
                case IRThis:
                case IRFieldAccess { Instance: null }:
                    return;

                case IRLocalReference local:
                    Read(local.Local, null);
                    return;

                case IRFieldAccess { Instance: { } instance } field:
                    if (instance.Type.IsValueType && FieldOfLocal(field) is { } part) Read(part.Local, part.Field);
                    else Visit(instance);
                    return;

                case IRArrayElement element:
                    Visit(element.Array);
                    Visit(element.Index);
                    return;

                case IRUnary unary:
                    Visit(unary.Operand);
                    return;

                case IRBinary binary:
                    Visit(binary.Left);
                    if (binary.Operator is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr) Conditional(binary.Right, null);
                    else Visit(binary.Right);
                    return;

                case IRConditional conditional:
                    Visit(conditional.Condition);
                    Conditional(conditional.WhenTrue, conditional.WhenFalse);
                    return;

                case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast or IRCastKind.Downcast } cast:
                    Visit(cast.Operand);
                    return;

                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) Visit(effect);
                    Visit(sequence.Value);
                    return;

                case IRAssignment assignment:
                    Assignment(assignment);
                    return;

                default:
                    // A call, an allocation, a static field, or something this walk does not know.
                    Collect();
                    foreach (IRExpression child in IRWalk.Children(expression)) Visit(child);
                    Collect();
                    return;
            }
        }

        private void Assignment(IRAssignment assignment)
        {
            IRExpression target = assignment.Target;
            switch (target)
            {
                case IRLocalReference local:
                    Visit(assignment.Value);
                    Assigned(local.Local, null);
                    return;

                case IRFieldAccess { Instance: IRLocalReference { Type.IsValueType: true } local } field:
                    Visit(assignment.Value);
                    Assigned(local.Local, field.Field);
                    return;

                case IRFieldAccess { Instance: { Type.IsReferenceType: true } instance }:
                    Visit(instance);
                    Visit(assignment.Value);
                    return;

                case IRArrayElement element:
                    Visit(element.Array);
                    Visit(element.Index);
                    Visit(assignment.Value);
                    return;

                case IRParameterReference:
                    Visit(assignment.Value);
                    return;

                case IRFieldAccess { Instance: { Type.IsValueType: true } } field when StructHolder(field) is { } holder:
                    // A field of a struct that is "this", a parameter, in an object or in an array element.
                    Visit(holder);
                    Visit(assignment.Value);
                    return;

                default:
                    // A static field, a field deeper inside a struct local, a sequence: no local is assigned in a way this walk follows.
                    if (IRWalk.Root(target) is IRLocal root) Fail(root);
                    Collect();
                    foreach (IRExpression child in IRWalk.Children(target)) Visit(child);
                    Visit(assignment.Value);
                    Collect();
                    return;
            }
        }

        /// <summary>
        /// What a chain of struct fields that is assigned to starts at, when that is not a local:
        /// "this", a parameter, or the object or array element the struct is in. Null otherwise.
        /// </summary>
        private static IRExpression? StructHolder(IRFieldAccess access)
        {
            while (true)
            {
                switch (access.Instance)
                {
                    case IRThis or IRParameterReference or IRArrayElement:
                        return access.Instance;
                    case IRFieldAccess { Instance: { Type.IsReferenceType: true } } inner:
                        return inner;
                    case IRFieldAccess { Instance: { Type.IsValueType: true } } inner:
                        access = inner;
                        continue;
                    default:
                        return null;
                }
            }
        }

        /// <summary>The local a chain of struct fields starts at, and the first field of the chain; null when it starts elsewhere.</summary>
        private static (IRLocal Local, IRField Field)? FieldOfLocal(IRFieldAccess access)
        {
            while (true)
            {
                switch (access.Instance)
                {
                    case IRLocalReference { Type.IsValueType: true } local:
                        return (local.Local, access.Field);
                    case IRFieldAccess { Instance: { Type.IsValueType: true } } inner:
                        access = inner;
                        continue;
                    default:
                        return null;
                }
            }
        }
    }
}
