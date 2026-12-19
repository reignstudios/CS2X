using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

/// <summary>A Python expression, with how tightly its outermost operator binds.</summary>
internal readonly struct Py
{
    public Py(string text, int prec)
    {
        Text = text;
        Prec = prec;
    }

    public string Text { get; }
    public int Prec { get; }

    public override string ToString() => Text;
}

// Expressions.
//
// An expression is written as text with the precedence of its outermost operator (Py). An
// operation that is an operand of another operation is in parentheses, whatever the two bind
// like: "(a * b) + c", "(a > 0) and (b > 0)", "x if (a > b) else y". That is how C# reads its
// own code, every target writes it so, and nobody has to know the precedence of Python to
// check the order of operations against the program. What stands alone has none: the right
// side of "=", an argument, an index, a condition.
//
// Statements. An assignment is a statement in Python, and so is everything that needs more
// than one line: a store, "++", a call that is followed by something, a choice between two
// values of which one needs a statement. Whoever writes an expression hands over a block
// ("pre"), and what the expression needs done first is added to it; the block is written
// before the statement the expression is in.
//
// Evaluation order. Python evaluates operands from left to right, as C# does. A statement of
// one operand runs before everything in the text of the statement, so an operand that C#
// evaluates earlier is moved into a temporary before it where that can be seen: always when
// the earlier operand does something itself, and when the statement does something and the
// earlier operand reads what it could change (Operands). Most statements only keep a value
// ("quiet" ones), and nothing has to move for them.
//
// Structs. A struct is an object in Python that nothing shares: a variable, a field and an
// array element each own one, and the object of a field or an element is never replaced.
//
//   - Reading a struct gives the object it is in.
//   - Storing copies the fields into the object of the place: "S_copy(place, value)".
//   - What is kept by something else is a new object ("S_clone(value)"), unless the value is
//     one that nothing else has (the result of a call, "new S(...)"): an argument passed by
//     value, an element of a new array (Own).
//   - An argument of a function that only reads it is the caller's object, without a copy
//     (PythonEmitter.Borrow.cs).
//   - A local that is only ever assigned new values takes the object of each instead of
//     copying it; it has no object before (PythonEmitter.Statements.cs, Analyze).
//   - Passed by reference (ref, out, in, and "this" of its methods) it is the object itself.
public sealed partial class PythonEmitter
{
    internal const int PrecLambda = 0;
    internal const int PrecConditional = 1;
    internal const int PrecOr = 2;
    internal const int PrecAnd = 3;
    internal const int PrecNot = 4;
    internal const int PrecCompare = 5;
    internal const int PrecBitOr = 6;
    internal const int PrecBitXor = 7;
    internal const int PrecBitAnd = 8;
    internal const int PrecShift = 9;
    internal const int PrecAdd = 10;
    internal const int PrecMul = 11;
    internal const int PrecUnary = 12;
    internal const int PrecAtom = 15;

    /// <summary>
    /// The text of an expression where an operator takes it as an operand: in parentheses unless
    /// it is a name, a number, a call or a member of one. <paramref name="min"/> is the
    /// precedence of the operator, which says what Python would need; it is not asked, so that
    /// the parentheses are the same wherever an operation is an operand.
    /// </summary>
    private static string P(Py value, int min) => value.Prec >= PrecAtom ? value.Text : "(" + value.Text + ")";

    private static Py Atom(string text) => new Py(text, PrecAtom);

    /// <summary>True for a name and for a number: text that costs nothing to write twice and that no statement changes the meaning of, a local aside.</summary>
    private static bool IsSimpleText(Py value)
    {
        string text = value.Text;
        if (text.Length == 0) return false;
        bool number = char.IsAsciiDigit(text[0]) || (text[0] == '-' && text.Length > 1 && char.IsAsciiDigit(text[1]));
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (char.IsAsciiLetterOrDigit(c) || c == '_') continue;
            if (number && (c == '.' || c == '+' || c == '-')) continue;
            return false;
        }
        return true;
    }

    /// <summary>True for text nothing can change: a number, a constant of Python, a temporary of the emitter.</summary>
    private static bool IsConstantText(Py value)
    {
        string text = value.Text;
        if (!IsSimpleText(value)) return false;
        if (char.IsAsciiDigit(text[0]) || text[0] == '-') return true;
        if (text is "None" or "True" or "False" or "self") return true;
        return text.Length > 2 && text[0] == '_' && text[1] == 't' && char.IsAsciiDigit(text[2]);
    }

    private static IRExpression StripSequences(IRExpression expression)
    {
        while (expression is IRSequence sequence) expression = sequence.Value;
        return expression;
    }

    // ---------------------------------------------------------------------------------------------
    // Order
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// True when a statement that belongs to <paramref name="later"/> can run before
    /// <paramref name="earlier"/> is evaluated although C# evaluates <paramref name="earlier"/>
    /// first: it is a constant, or a variable only this method can change and
    /// <paramref name="later"/> does not.
    /// </summary>
    private bool IsHoistSafe(IRExpression earlier, IRExpression later)
    {
        switch (earlier)
        {
            case IRThis:
                // A reference in Python, of a struct too.
                return true;
            case IRDefault:
                // The default of a struct is a new object each time it is written.
                return earlier.Type.Kind != IRTypeKind.Struct;
            case IRLocalReference local when _fn.Held.Contains(local.Local):
            case IRParameterReference reference when IsHolder(reference.Parameter) || _fn.Held.Contains(reference.Parameter):
                // In a list of one element, which a call that has it can write.
                return false;
            case IRParameterReference reference:
                // Also a struct passed by reference: the parameter is its object, whatever is done to the object.
                return !IRWalk.Writes(later, reference.Parameter);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                // A conversion that computes something is written where it stands.
                return (Kind(cast.Type) == Kind(cast.Operand.Type) || cast.Kind == IRCastKind.Upcast) && IsHoistSafe(cast.Operand, later);
            default:
                // The rule of IntermediateSyntax for the rest.
                return IRAnalysis.IsUnchangedBy(earlier, later);
        }
    }

    /// <summary>The operands of one expression, in the order C# evaluates them.</summary>
    private sealed class Operands
    {
        private sealed class Operand
        {
            public IRExpression? Source;
            public Py Value;
            public bool Kept;
        }

        private readonly PythonEmitter _owner;
        private readonly List<Operand> _items = new();

        public Operands(PythonEmitter owner, PBlock pre)
        {
            _owner = owner;
            Pre = pre;
        }

        public PBlock Pre { get; }

        /// <summary>The text of an operand. It is only final when every operand was added.</summary>
        public Py this[int index] => _items[index].Value;

        /// <summary>The expression an operand was made from; null for one that was added as text.</summary>
        public IRExpression? Source(int index) => _items[index].Source;

        public int Add(IRExpression expression) => Add(expression, _owner.Expr);

        public int Add(IRExpression expression, Func<IRExpression, PBlock, Py> emit)
        {
            int mark = Pre.Count;
            int loud = Pre.Loud;
            Py value = emit(expression, Pre);
            if (Pre.Count > mark) Spill(_items.Count, mark, Pre.Loud > loud, expression);
            _items.Add(new Operand { Source = expression, Value = value });
            return _items.Count - 1;
        }

        /// <summary>An operand that is text already and that nothing can change: a new object.</summary>
        public int AddText(Py value)
        {
            _items.Add(new Operand { Value = value, Kept = true });
            return _items.Count - 1;
        }

        /// <summary>
        /// Moves the first <paramref name="count"/> operands into temporaries before the statement at
        /// <paramref name="mark"/>, where a statement written for <paramref name="later"/> would
        /// otherwise run before them and that could be seen.
        /// </summary>
        private void Spill(int count, int mark, bool loud, IRExpression? later)
        {
            for (int i = 0; i < count; i++)
            {
                Operand item = _items[i];
                if (item.Kept || item.Source == null || IsConstantText(item.Value) || _owner.IsSettled(item.Source)) continue;
                bool effects = IRAnalysis.HasSideEffects(item.Source);
                bool move = loud ? later == null || !_owner.IsHoistSafe(item.Source, later) : effects;
                if (!move) continue;
                string temporary = _owner.NewTemporary();
                Pre.Insert(mark++, $"{temporary} = {item.Value.Text}", effects);
                item.Value = Atom(temporary);
                item.Kept = true;
            }
        }

        /// <summary>
        /// The operand as text that can be written more than once: a name or a number. Anything
        /// else is kept in a temporary, after the operands before it.
        /// </summary>
        public Py Name(int index)
        {
            Operand item = _items[index];
            if (IsSimpleText(item.Value)) return item.Value;
            bool effects = item.Source == null || IRAnalysis.HasSideEffects(item.Source);
            Spill(index, Pre.Count, effects, item.Source);
            string temporary = _owner.NewTemporary();
            if (effects) Pre.Add($"{temporary} = {item.Value.Text}");
            else Pre.AddQuiet($"{temporary} = {item.Value.Text}");
            item.Value = Atom(temporary);
            item.Kept = true;
            return item.Value;
        }

        /// <summary>
        /// The operand is evaluated before the operands after it even where Python evaluates
        /// those first (the place of a store comes after the value): it is kept in a temporary
        /// unless the order of the two cannot be seen.
        /// </summary>
        public void Before(int index, IRExpression later)
        {
            Operand item = _items[index];
            if (item.Kept || item.Source == null || IsConstantText(item.Value) || _owner.IsSettled(item.Source)) return;
            IRExpression earlier = item.Source;
            if (_owner.IsHoistSafe(earlier, later) || _owner.IsHoistSafe(later, earlier)) return;
            if (!IRAnalysis.HasSideEffects(earlier) && !IRAnalysis.HasSideEffects(later)) return;
            Name(index);
        }

        public string Join(IEnumerable<int> parts) => string.Join(", ", parts.Select(part => _items[part].Value.Text));

        /// <summary>
        /// In a build with null checks: the operand is a reference that the expression goes
        /// through, and it is tested where it stands. C# tests the receiver of a call, and the
        /// object a struct is stored into, after the operands that follow it were evaluated:
        /// with <paramref name="afterLater"/> those are evaluated first, into temporaries, unless
        /// that cannot be seen.
        /// </summary>
        public void NotNull(int index, bool afterLater)
        {
            Operand item = _items[index];
            if (item.Source == null || !_owner.NeedsNullCheck(item.Source)) return;
            if (afterLater)
            {
                for (int i = index + 1; i < _items.Count; i++)
                {
                    Operand later = _items[i];
                    if (later.Kept || IsConstantText(later.Value) || (later.Source != null && IsTrivial(later.Source))) continue;
                    Name(i);
                }
            }
            item.Value = Atom($"cs2x_not_null({item.Value.Text})");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Values
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The Python expression for the value of an IR expression. Statements that have to run
    /// before it go to <paramref name="pre"/>.
    /// </summary>
    private Py Expr(IRExpression expression, PBlock pre)
    {
        if (IsInteger(Kind(expression.Type))) return Int(expression, pre).Value;
        return ExprCore(expression, pre);
    }

    private Py ExprCore(IRExpression expression, PBlock pre)
    {
        if (_fn.Kept.Count > 0 && _fn.Kept.TryGetValue(expression, out string? kept)) return Atom(kept);
        if (_fn.Inlined.Count > 0 && expression is IRLocalReference held && _fn.Inlined.TryGetValue(held.Local, out IRExpression? found)) return ExprCore(found, pre);
        switch (expression)
        {
            case IRLiteral literal:
                return Literal(literal.Type, literal.Value);

            case IRDefault defaultValue:
                return Atom(ZeroText(defaultValue.Type));

            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
            case IRFieldAccess:
            case IRArrayElement:
                return Read(expression, pre);

            case IRCall call:
                return Call(call, pre);

            case IRNewObject creation:
                return NewObject(creation, pre);

            case IRNewArray array:
                return NewArray(array, pre);

            case IRUnary unary:
                if (IsInteger(Kind(unary.Type)) && IsInteger(Kind(unary.Operand.Type))) return Int(unary, pre).Value;
                return Unary(unary, pre);

            case IRBinary binary:
                return Binary(binary, pre);

            case IRAssignment assignment:
                return Assignment(assignment, pre, used: true);

            case IRCompoundAssignment:
            case IRIncrement:
                throw new PythonEmitException($"A compound assignment, \"++\" or \"--\" whose value is used has no lowered form (in '{_fn.Method.DisplayName}').");

            case IRConditional conditional:
                return Conditional(conditional, pre);

            case IRCast cast:
                return Cast(cast, pre);

            case IRIsInstance isInstance:
                return TypeTest(Expr(isInstance.Operand, pre), isInstance.TargetType);

            case IRAsInstance asInstance:
                return AsInstance(asInstance, pre);

            case IRDelegateCreation creation:
                return DelegateCreation(creation, pre);

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effect(effect, pre);
                return ExprCore(sequence.Value, pre);

            default:
                throw new PythonEmitException($"Expression '{expression.GetType().Name}' is not handled by the Python emitter.");
        }
    }

    /// <summary>Writes an expression that is evaluated for what it does, not for its value, as statements.</summary>
    private void Effect(IRExpression expression, PBlock block)
    {
        if (_fn.Skipped.Count > 0 && _fn.Skipped.Contains(expression)) return;
        switch (expression)
        {
            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effect(effect, block);
                Effect(sequence.Value, block);
                return;

            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return;

            case IRAssignment assignment:
                Assignment(assignment, block, used: false);
                return;

            case IRCompoundAssignment:
            case IRIncrement:
                CounterStep(expression, block);
                return;

            case IRConditional { Type.IsVoid: true } conditional:
                {
                    // A conditional that is evaluated for what it does ("?." or "??=" as a statement) is an if statement.
                    var choice = new PIf(Expr(conditional.Condition, block).Text);
                    Effect(conditional.WhenTrue, choice.Then);
                    var otherwise = new PBlock();
                    Effect(conditional.WhenFalse, otherwise);
                    if (otherwise.Count > 0) choice.Else = otherwise;
                    block.Add(choice);
                    return;
                }

            default:
                {
                    Py value = Expr(expression, block);
                    if (value.Text.Length == 0 || IsSimpleText(value) || !IRAnalysis.HasSideEffects(expression)) return;
                    block.Add(value.Text);
                    return;
                }
        }
    }

    private Py Conditional(IRConditional conditional, PBlock pre) => Choice(IRChoice.Of(conditional)!, pre);

    private Py Logical(IRBinary binary, PBlock pre) => Choice(IRChoice.Of(binary)!, pre);

    /// <summary>
    /// "&amp;&amp;", "||" and "c ? a : b", from the parts IntermediateSyntax takes them apart into
    /// (<see cref="IRChoice"/>). Python has all three as expressions ("and", "or",
    /// "a if c else b"), which are written where the parts that are not always evaluated are
    /// expressions. Where one of them needs statements of its own, which is known once it is
    /// written, the statements of the lowered form store the value into a temporary: what a part
    /// needs done first cannot stand before the choice.
    /// </summary>
    private Py Choice(IRChoice choice, PBlock pre)
    {
        Py test = Expr(choice.Test, pre);
        var first = new PBlock();
        Py chosen = Expr(choice.Chosen, first);

        if (choice.TestIsValue)
        {
            if (first.Count == 0)
            {
                int prec = choice.ChosenWhen ? PrecAnd : PrecOr;
                return new Py($"{P(test, prec)} {(choice.ChosenWhen ? "and" : "or")} {P(chosen, prec + 1)}", prec);
            }

            string value = NewTemporary();
            pre.Add($"{value} = {test.Text}");
            var evaluated = new PIf(choice.ChosenWhen ? value : "not " + value);
            evaluated.Then.Append(first);
            evaluated.Then.Add($"{value} = {chosen.Text}");
            pre.Add(evaluated);
            return Atom(value);
        }

        var second = new PBlock();
        Py otherwise = Expr(choice.Otherwise!, second);
        if (first.Count == 0 && second.Count == 0)
        {
            return new Py($"{P(chosen, PrecOr)} if {P(test, PrecOr)} else {P(otherwise, PrecConditional)}", PrecConditional);
        }

        string result = NewTemporary();
        var branches = new PIf(test.Text);
        branches.Then.Append(first);
        branches.Then.Add($"{result} = {chosen.Text}");
        branches.Else = new PBlock();
        branches.Else.Append(second);
        branches.Else.Add($"{result} = {otherwise.Text}");
        pre.Add(branches);
        return Atom(result);
    }
    // ---------------------------------------------------------------------------------------------
    // Storage locations
    // ---------------------------------------------------------------------------------------------

    private string LocalName(IRLocal local)
    {
        _fn.Used.Add(local);
        return _fn.Locals[local];
    }

    private string LocalPlace(IRLocal local)
    {
        string name = LocalName(local);
        return _fn.Held.Contains(local) ? _fn.Holders[local] + "[0]" : name;
    }

    private string ParameterPlace(IRParameter parameter)
    {
        string name = _fn.Parameters[parameter];
        if (IsHolder(parameter)) return name + "[0]";
        return _fn.Held.Contains(parameter) ? _fn.Holders[parameter] + "[0]" : name;
    }

    /// <summary>The variable of the file a static field is.</summary>
    private string StaticPlace(IRField field, bool stored)
    {
        string name = _names.StaticField(field);
        if (stored) _fn.Globals.Add(name);
        return name;
    }

    /// <summary>The value of a variable, a field or an element.</summary>
    private Py Read(IRExpression expression, PBlock pre)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return Atom(LocalPlace(local.Local));

            case IRParameterReference reference:
                return Atom(ParameterPlace(reference.Parameter));

            case IRThis:
                return Atom("self");

            case IRFieldAccess { Instance: null } access:
                if (IsPerThread(access.Field)) return PerThreadRead(access.Field, pre);
                return Atom(StaticPlace(access.Field, stored: false));

            case IRFieldAccess { Instance: { } owner, Field.NativeName: { Length: > 0 } native } access:
                {
                    // A field the core library says is Python text: the length of an array and of a string.
                    Py value = NotNull(owner, pre);
                    if (!native.Contains('$')) return new Py($"{P(value, PrecAtom)}.{native}", PrecAtom);
                    NativeUses(access.Field.ToString(), native, 1);
                    return Atom(ExpandNative(native, (index, asString) => value));
                }

            case IRFieldAccess { Instance: { } owner } access:
                return new Py($"{P(NotNull(owner, pre), PrecAtom)}.{_names.Field(access.Field)}", PrecAtom);

            case IRArrayElement element:
                {
                    var operands = new Operands(this, pre);
                    int array = operands.Add(element.Array);
                    int index = operands.Add(element.Index, Expr);
                    return Element(operands, array, index);
                }

            default:
                throw new PythonEmitException($"Expression '{expression.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Assignment
    // ---------------------------------------------------------------------------------------------

    /// <summary>Stores a value into a variable of the function that is a plain name.</summary>
    /// <summary>The name of a variable of the function that is assigned as a name of Python; null for any other place.</summary>
    private string? VariableName(IRExpression target)
    {
        return target switch
        {
            IRLocalReference local when !_fn.Held.Contains(local.Local) => LocalName(local.Local),
            IRParameterReference reference when !IsHolder(reference.Parameter) && !_fn.Held.Contains(reference.Parameter) => _fn.Parameters[reference.Parameter],
            IRThis => "self",
            _ => null
        };
    }

    /// <summary>
    /// "x = y = value" between variables of the function is the same statement in Python: the value is
    /// evaluated once and every name gets it (Python assigns the names from the left, C# from the right,
    /// which nothing can tell between names). False where the value is no such assignment.
    /// </summary>
    private bool StoreChained(string name, IRExpression value, PBlock pre)
    {
        var names = new List<string> { name };
        while (value is IRAssignment { Type.Kind: not IRTypeKind.Struct, Target: IRLocalReference or IRParameterReference } inner && VariableName(inner.Target) is string next && !names.Contains(next))
        {
            names.Add(next);
            value = inner.Value;
        }
        if (names.Count == 1) return false;
        pre.Add($"{string.Join(" = ", names)} = {Expr(value, pre).Text}");
        return true;
    }

    private void StoreVariable(string name, IRExpression value, PBlock pre)
    {
        Py text = Expr(value, pre);
        if (text.Text != name) pre.Add($"{name} = {text.Text}");
    }

    /// <summary>
    /// Notes what this emitter does of its own with the compound assignments, "++" and "--" of
    /// the method that are in their lowered form (NeedsPlainWrite and NeedsWrittenValue,
    /// PythonEmitter.cs). The local such a form takes its value from is settled. And where the
    /// place is a field of a struct that is itself in a field or an array element, the lowered
    /// form names that struct twice, to read the place and to write it, because in
    /// IntermediateSyntax a local of a struct type is a copy. In Python a struct is an object,
    /// which a temporary can hold, so this emitter finds it once (HoldStructPlace).
    /// </summary>
    private void FindLoweredWrites(IRMethod method)
    {
        void Note(IRExpression lowered, IRExpression read, IRAssignment write, IRLocal? value)
        {
            if (value != null) _fn.Settled.Add(value);
            if (write.Target is not IRFieldAccess { Instance: { Type.IsValueType: true } first } || first is not (IRFieldAccess or IRArrayElement)) return;
            if (read is not IRFieldAccess { Instance: { } second }) return;

            // "old0 = place" comes before the write of "place++" whose value is used.
            IRAssignment start = write;
            int before = 0;
            if (lowered is IRSequence sequence)
            {
                before = sequence.Effects.Count;
                for (int i = 0; i < sequence.Effects.Count; i++)
                {
                    if (sequence.Effects[i] is IRAssignment early && ReferenceEquals(early.Value, read))
                    {
                        start = early;
                        before = i;
                        break;
                    }
                    if (ReferenceEquals(sequence.Effects[i], write))
                    {
                        before = i;
                        break;
                    }
                }

                // What the struct is found with was put in locals just before ("place0 =
                // holder.Pairs", then the object of "place0[1]"). The object is taken once, so
                // those locals are read once: what they hold is written where the object is
                // taken, in the same order, and Python stores one local less.
                for (int i = before - 1; i >= 0; i--)
                {
                    if (sequence.Effects[i] is not IRAssignment { Target: IRLocalReference { Local: { IsTemporary: true } local } } fill) break;
                    if (CountReads(first, local) != 1 || CountReads(lowered, local) != 3) break;
                    _fn.Inlined[local] = fill.Value;
                    _fn.Skipped.Add(fill);
                }
            }
            _fn.StructPlaces[start] = (first, second);
        }

        // In the whole lowered form: the assignment that fills it, and the object in the read and in the write.
        static int CountReads(IRExpression expression, IRLocal local) => IRWalk.DescendantsAndSelf(expression).Count(node => node is IRLocalReference reference && reference.Local == local);

        foreach (IRCompoundWrite write in method.CompoundWrites)
        {
            if (write.IsLowered) Note(write.Lowered, write.Read, write.Write, write.Old);
        }
        foreach (IRAssignedValue value in method.AssignedValues)
        {
            if (value.IsLowered && value.Read != null) Note(value.Lowered, value.Read, value.Write, value.Held);
        }
    }

    /// <summary>True for the value of a lowered compound assignment, "++" or "--": a local nothing writes after it.</summary>
    private bool IsSettled(IRExpression source) => StripSequences(source) is IRLocalReference reference && _fn.Settled.Contains(reference.Local);

    /// <summary>Before the first assignment of a lowered compound write to a field of a struct in a field or an element: the object of that struct, in a temporary.</summary>
    private void HoldStructPlace(IRAssignment assignment, PBlock pre)
    {
        if (_fn.StructPlaces.Count == 0 || !_fn.StructPlaces.TryGetValue(assignment, out (IRExpression First, IRExpression Second) place)) return;
        Py value = Expr(place.First, pre);
        string temporary = NewTemporary();
        string line = $"{temporary} = {value.Text}";
        bool hasEffects = IRAnalysis.HasSideEffects(place.First);
        if (!hasEffects && _fn.Inlined.Count > 0)
        {
            hasEffects = IRWalk.DescendantsAndSelf(place.First).Any(node => node is IRLocalReference reference && _fn.Inlined.TryGetValue(reference.Local, out IRExpression? found) && IRAnalysis.HasSideEffects(found));
        }
        if (hasEffects) pre.Add(line);
        else pre.AddQuiet(line);
        _fn.Kept[place.First] = temporary;
        _fn.Kept[place.Second] = temporary;
    }

    /// <param name="used">False when the value of the assignment itself is not used.</param>
    private Py Assignment(IRAssignment assignment, PBlock pre, bool used)
    {
        HoldStructPlace(assignment, pre);
        IRExpression target = assignment.Target;
        while (target is IRSequence effects)
        {
            foreach (IRExpression effect in effects.Effects) Effect(effect, pre);
            target = effects.Value;
        }
        IRExpression value = assignment.Value;
        bool isStruct = assignment.Type.Kind == IRTypeKind.Struct;

        // A variable that is a name of the function.
        string? variable = VariableName(target);
        if (variable != null)
        {
            if (!isStruct)
            {
                if (!StoreChained(variable, value, pre)) StoreVariable(variable, value, pre);
            }
            else if (target is IRLocalReference adopting && _fn.Adopting.Contains(adopting.Local))
            {
                // A local that takes over new objects gets the object of the value.
                pre.Add($"{variable} = {Own(value, pre).Text}");
            }
            else
            {
                // The object of the variable stays; the value is copied into it.
                Py copied = Expr(value, pre);
                if (copied.Text != variable) pre.Add($"{_names.OfType(assignment.Type, "copy")}({variable}, {copied.Text})");
            }
            return Atom(variable);
        }

        if (target is IRFieldAccess { Instance: IRLocalReference { Local: var made } } first && _fn.Made.TryGetValue(made, out IRAssignment? start) && ReferenceEquals(start, assignment))
        {
            // The first store of a tuple literal: its temporary gets a new object, and every field of it is stored.
            pre.Add($"{LocalName(made)} = {_names.Type(made.Type)}()");
        }
        if (isStruct && target is IRFieldAccess { Instance: IRLocalReference { Local: var whole } } part && _fn.Made.ContainsKey(whole))
        {
            // A field of that object has no object of its own yet: it gets the one of its value.
            string field = $"{LocalName(whole)}.{_names.Field(part.Field)}";
            pre.Add($"{field} = {Own(value, pre).Text}");
            return Atom(used ? field : "");
        }

        var operands = new Operands(this, pre);
        Func<string> place;
        switch (target)
        {
            case IRLocalReference local:
                place = () => LocalPlace(local.Local);
                break;

            case IRParameterReference reference:
                place = () => ParameterPlace(reference.Parameter);
                break;

            case IRFieldAccess { Instance: null } access:
                {
                    if (IsPerThread(access.Field))
                    {
                        string slot = PerThreadPlace(access.Field, pre);
                        place = () => slot;
                        break;
                    }
                    string name = StaticPlace(access.Field, stored: !isStruct);
                    place = () => name;
                    break;
                }

            case IRFieldAccess { Instance: { } instance } access:
                {
                    int owner = operands.Add(instance);
                    int stored = operands.Add(value, Expr);
                    if (!isStruct) operands.Before(owner, value);

                    // Python evaluates the place of a store after the value; a struct is copied by a call, which takes the place first.
                    operands.NotNull(owner, afterLater: isStruct);
                    return Store(() => $"{P(operands[owner], PrecAtom)}.{_names.Field(access.Field)}", operands, stored, assignment.Type, pre, used);
                }

            case IRArrayElement element:
                {
                    int array = operands.Add(element.Array);
                    int index = operands.Add(element.Index, Expr);
                    int stored = operands.Add(value, Expr);
                    if (!isStruct)
                    {
                        operands.Before(array, value);
                        operands.Before(index, value);
                    }
                    else if (ElementChecks(element.Array) && !IsTrivial(value))
                    {
                        // The checks of the element come after the value.
                        operands.Name(stored);
                    }
                    return Store(() => Element(operands, array, index).Text, operands, stored, assignment.Type, pre, used);
                }

            default:
                throw new PythonEmitException($"Expression '{target.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }

        int only = operands.Add(value, Expr);
        return Store(place, operands, only, assignment.Type, pre, used);
    }

    /// <summary>The statement that stores an operand into a place that is not a plain name, and the value of the assignment.</summary>
    private Py Store(Func<string> place, Operands operands, int value, IRType type, PBlock pre, bool used)
    {
        if (type.Kind == IRTypeKind.Struct)
        {
            // The object of the place stays; the value is copied into it. Python evaluates the place first, as C# does.
            string copy = $"{_names.OfType(type, "copy")}({place()}, {operands[value].Text})";
            if (!used)
            {
                pre.Add(copy);
                return Atom("");
            }
            string result = NewTemporary();
            pre.Add($"{result} = {copy}");
            return Atom(result);
        }

        Py stored = used ? operands.Name(value) : operands[value];
        pre.Add($"{place()} = {stored.Text}");
        return stored;
    }

    /// <summary>
    /// A compound assignment, "++" or "--" this emitter keeps in its direct form: a statement
    /// on a variable or a static field that the augmented assignment of Python does as C# does
    /// (IsPythonWrite, PythonEmitter.cs), so "total += x" is "total += x" and "i++;" is
    /// "i += 1". Every other one reaches this emitter in its lowered form, as plain assignments.
    /// </summary>
    private void CounterStep(IRExpression direct, PBlock pre)
    {
        if (!IsPythonWrite(direct, isValueUsed: false))
        {
            throw new PythonEmitException($"A compound assignment, \"++\" or \"--\" to '{direct.GetType().Name}' has no lowered form (in '{_fn.Method.DisplayName}').");
        }
        IRExpression target = direct is IRIncrement step ? step.Target : ((IRCompoundAssignment)direct).Target;
        string place;
        switch (target)
        {
            case IRLocalReference local:
                place = LocalPlace(local.Local);
                break;
            case IRParameterReference reference:
                place = ParameterPlace(reference.Parameter);
                break;
            default:
                place = StaticPlace(((IRFieldAccess)target).Field, stored: true);
                break;
        }

        if (direct is IRIncrement increment)
        {
            pre.Add($"{place} {(increment.IsDecrement ? "-" : "+")}= 1");
            return;
        }
        var compound = (IRCompoundAssignment)direct;
        string symbol = compound.Operator switch
        {
            IRBinaryOperator.Add => "+",
            IRBinaryOperator.Subtract => "-",
            IRBinaryOperator.Multiply => "*",
            IRBinaryOperator.Divide => "/",
            IRBinaryOperator.BitwiseAnd => "&",
            IRBinaryOperator.BitwiseOr => "|",
            IRBinaryOperator.ExclusiveOr => "^",
            IRBinaryOperator.ShiftLeft => "<<",
            _ => ">>"
        };

        Py value = IsReal(Kind(target.Type)) ? RealOperand(compound.Value, pre, otherIsFloat: true) : Expr(compound.Value, pre);
        pre.Add($"{place} {symbol}= {value.Text}");
    }

    // ---------------------------------------------------------------------------------------------
    // Structs
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// True when a struct expression makes its value: a new value, the result of a call or a
    /// tuple literal. Any other struct value is the object of a variable, a field or an element.
    /// </summary>
    private bool IsFresh(IRExpression expression)
    {
        switch (expression)
        {
            case IRNewObject:
            case IRDefault:
            case IRCall:
            case IRLiteral:
                return true;
            case IRConditional conditional:
                return IsFresh(conditional.WhenTrue) && IsFresh(conditional.WhenFalse);
            case IRSequence sequence:
                // A tuple literal: its temporary has a new object each time (FunctionState.Made).
                return sequence.Value is IRLocalReference made ? _fn.Made.ContainsKey(made.Local) : IsFresh(sequence.Value);
            default:
                return false;
        }
    }

    /// <summary>A value that is kept by what it is handed to: a struct as an object nothing else has.</summary>
    private Py Own(IRExpression expression, PBlock pre)
    {
        Py value = Expr(expression, pre);
        if (expression.Type.Kind != IRTypeKind.Struct || IsFresh(expression)) return value;
        return Atom($"{_names.OfType(expression.Type, "clone")}({value.Text})");
    }

    /// <summary>The result of a method. The object of a local dies with the method, so it is handed over as it is.</summary>
    private Py ReturnValue(IRExpression value, PBlock pre)
    {
        if (value.Type.Kind != IRTypeKind.Struct) return Expr(value, pre);

        // A finally block can still change the local after the result was taken.
        bool keeps = _fn.Method.HasTry || _fn.Method.HasUsing;
        IRExpression bare = StripSequences(value);
        if (!keeps && bare is IRLocalReference) return Expr(value, pre);
        if (!keeps && bare is IRParameterReference { Parameter: { IsByReference: false } own } && !_borrowed.Contains(own)) return Expr(value, pre);
        return Own(value, pre);
    }

    // ---------------------------------------------------------------------------------------------
    // Calls and object creation
    // ---------------------------------------------------------------------------------------------

    /// <summary>What is written back after a call: the variables that were passed by reference as a copy in a list.</summary>
    private sealed class CopyBack
    {
        public List<string> Copies { get; } = new();
    }

    private Py Call(IRCall call, PBlock pre)
    {
        IRMethod method = call.Method;
        if (method.Kind == IRMethodKind.DelegateInvoke)
        {
            // A delegate is something Python calls.
            var copies = new CopyBack();
            var operands = new Operands(this, pre);
            int target = operands.Add(call.Instance!);
            List<int> parts = Arguments(method, call.Arguments, operands, copies);
            operands.NotNull(target, afterLater: true);
            return Finish(Atom($"{P(operands[target], PrecAtom)}({operands.Join(parts)})"), method.ReturnType, pre, copies);
        }

        bool hasReceiver = call.Instance != null && method.HasThis;
        return CallText(method, hasReceiver ? call.Instance : null, null, call.Arguments, call.IsVirtual, pre);
    }

    /// <summary>
    /// The method a call on a receiver of a static type runs, and whether it must be looked up
    /// in the object (<paramref name="dispatch"/>). The implementation is known at compile time
    /// when the call is not virtual, and also when the receiver's class is sealed.
    /// </summary>
    private static IRMethod BindCall(IRMethod method, IRType? receiverType, bool isVirtual, out bool dispatch)
    {
        dispatch = false;
        if (receiverType == null || !isVirtual || method.VirtualSlot < 0 || !receiverType.IsReferenceType) return method;

        IRMethod? known = receiverType.IsSealed && method.VirtualSlot < receiverType.VirtualTable.Count ? receiverType.VirtualTable[method.VirtualSlot] : null;
        if (known != null && (HasBody(known) || known.IsExtern) && known.DeclaringType.IsReferenceType) return known;
        dispatch = true;
        return method;
    }

    /// <summary>The method that implements a slot for the values of a type that is no class of the program: a string, an array, a delegate.</summary>
    private IRMethod? Implementation(IRType type, int slot)
    {
        for (IRType? current = type; current != null; current = current.BaseType ?? (current.Kind == IRTypeKind.Array && !ReferenceEquals(current, _program.ArrayType) ? _program.ArrayType : null))
        {
            if (slot >= current.VirtualTable.Count) continue;
            IRMethod method = current.VirtualTable[slot];
            if (method.IsExtern || HasBody(method)) return method;
        }
        return null;
    }

    private readonly Dictionary<IRMethod, bool> _trivial = new();

    /// <summary>True for a constructor that does nothing, of a class that has no fields of its own: a call of it is left out.</summary>
    private bool IsTrivialConstructor(IRMethod constructor)
    {
        if (_trivial.TryGetValue(constructor, out bool known)) return known;
        _trivial[constructor] = false;

        bool Trivial(IRStatement statement)
        {
            return statement switch
            {
                IREmptyStatement => true,
                IRReturn { Value: null } => true,
                IRBlock block => block.Statements.TrueForAll(Trivial),
                IRExpressionStatement { Expression: IRCall { Method: { Kind: IRMethodKind.Constructor } other, Instance: IRThis, Arguments.Count: 0 } } => IsTrivialConstructor(other),
                _ => false
            };
        }

        bool result = constructor.Kind == IRMethodKind.Constructor && !constructor.IsExtern && constructor.Body != null && constructor.Parameters.Count == 0
            && constructor.DeclaringType.Kind == IRTypeKind.Class && constructor.DeclaringType.Fields.Count == 0 && Trivial(constructor.Body);
        _trivial[constructor] = result;
        return result;
    }

    /// <summary>
    /// Emits a call. The receiver is an expression or, for an object that was just created,
    /// text (<paramref name="rawReceiver"/>). Python evaluates the receiver and the arguments
    /// from left to right, as C# does.
    /// </summary>
    private Py CallText(IRMethod method, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, bool isVirtual, PBlock pre)
    {
        IRMethod target = BindCall(method, receiver?.Type, isVirtual, out bool dispatch);
        var copies = new CopyBack();
        var operands = new Operands(this, pre);
        var parts = new List<int>();
        Py text;

        if (AtomicCall(target, arguments, pre) is Py atomic) return atomic;

        if (dispatch && IsOpaque(receiver!.Type))
        {
            if (ReferenceEquals(receiver.Type, _program.ObjectType))
            {
                // The object can be something that has no class of the program: a string, an array, a delegate.
                parts.Add(operands.Add(receiver));
                parts.AddRange(Arguments(target, arguments, operands, copies));
                return Finish(Atom($"{VirtualHelper(target)}({operands.Join(parts)})"), target.ReturnType, pre, copies);
            }

            // It is one: the method of its type is known.
            target = Implementation(receiver.Type, target.VirtualSlot)
                ?? throw new PythonEmitException($"'{target.DisplayName}' is called on a '{receiver.Type.FullName}', which has no implementation of it (in '{_fn.Method.DisplayName}').");
            dispatch = false;
        }

        if (target.IsExtern && !dispatch)
        {
            text = NativeCall(target, receiver, rawReceiver, arguments, operands, copies);
        }
        else if (dispatch)
        {
            int self = operands.Add(receiver!);
            parts.AddRange(Arguments(target, arguments, operands, copies));
            operands.NotNull(self, afterLater: true);
            text = Atom($"{P(operands[self], PrecAtom)}.{_names.Slot(target)}({operands.Join(parts)})");
        }
        else
        {
            if (target.Kind == IRMethodKind.Constructor && receiver is IRThis && IsTrivialConstructor(target)) return Atom("");

            // A function of the file; the receiver is its first argument. A constructor returns the object.

            if (receiver != null) parts.Add(operands.Add(receiver));
            else if (rawReceiver != null) parts.Add(operands.AddText(Atom(rawReceiver)));
            parts.AddRange(Arguments(target, arguments, operands, copies, known: true));
            text = Atom($"{_names.Method(target)}({operands.Join(parts)})");
        }

        IRType result = target.Kind == IRMethodKind.Constructor || target.IsNativeFactory ? target.DeclaringType : target.ReturnType;
        return Finish(text, result, pre, copies);
    }

    /// <summary>
    /// A call that passed a field, a static or an array element by reference: the callee worked
    /// on a copy in a list, and the copy is written back when the call ends, however it ends.
    /// The call becomes a statement before the one it is in, and its value a temporary.
    /// </summary>
    private Py Finish(Py value, IRType resultType, PBlock pre, CopyBack copies)
    {
        if (copies.Copies.Count == 0) return value;
        string call = value.Text;

        var attempt = new PTry();
        string result = "";
        if (resultType.IsVoid)
        {
            attempt.Body.Add(call);
        }
        else
        {
            result = NewTemporary();
            attempt.Body.Add($"{result} = {call}");
        }
        attempt.Finally = new PBlock();
        foreach (string copy in copies.Copies) attempt.Finally.Add(copy);
        pre.Add(attempt);
        return Atom(result);
    }

    /// <summary>
    /// Array.Copy: the function of the runtime for what the arrays hold, where the call says it.
    /// Elements of a struct type are copied into the objects of the destination; anything else
    /// is a slice.
    /// </summary>
    private string ArrayFunction(string native, IReadOnlyList<IRExpression> arguments)
    {
        if (native is not ("cs2x_array_copy" or "cs2x_array_copy_checked") || arguments.Count == 0) return native;
        IRExpression bare = StripSequences(arguments[0]);
        while (bare is IRCast { Kind: IRCastKind.Upcast } cast) bare = StripSequences(cast.Operand);
        if (bare.Type.Kind != IRTypeKind.Array) return native;
        string kind = bare.Type.ElementType!.Kind == IRTypeKind.Struct ? "structs" : "plain";
        return native == "cs2x_array_copy" ? "cs2x_array_copy_" + kind : $"cs2x_array_copy_{kind}_checked";
    }

    /// <summary>
    /// Array.Clone where the call says what the array holds, as Python text: the slice of the
    /// whole list, which is the fastest copy Python has, and for elements of a struct type a
    /// new object each. Null where the function of the runtime has to find out: the array is
    /// known as System.Array only, or the arrays of the program say what they are (a slice of
    /// such an array would be a plain list).
    /// </summary>
    private string? ArrayCloneText(IRExpression receiver)
    {
        if (_tagsArrays) return null;
        IRExpression bare = StripSequences(receiver);
        while (bare is IRCast { Kind: IRCastKind.Upcast } cast) bare = StripSequences(cast.Operand);
        if (bare.Type.Kind != IRTypeKind.Array) return null;
        IRType element = bare.Type.ElementType!;
        return element.Kind == IRTypeKind.Struct ? $"cs2x_array_clone_structs($0, {_names.OfType(element, "clone")})" : "$0[:]";
    }

    /// <summary>The call of an extern method: a function of the Python runtime, or its Python text with the operands in it.</summary>
    private Py NativeCall(IRMethod target, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, Operands operands, CopyBack copies)
    {
        string native = NativeText(target);
        if (native == "cs2x_array_clone" && receiver != null && ArrayCloneText(receiver) is { } clone) native = clone;
        var parts = new List<int>();
        var sources = new List<IRExpression?>();
        if (receiver != null)
        {
            parts.Add(operands.Add(receiver));
            sources.Add(receiver);
        }
        else if (rawReceiver != null)
        {
            parts.Add(operands.AddText(Atom(rawReceiver)));
            sources.Add(null);
        }

        if (IsIdentifier(native))
        {
            parts.AddRange(Arguments(target, arguments, operands, copies));
            if (receiver != null) operands.NotNull(parts[0], afterLater: true);
            return Atom($"{RuntimeFunction(target.DisplayName, ArrayFunction(native, arguments))}({operands.Join(parts)})");
        }

        for (int i = 0; i < arguments.Count; i++)
        {
            if (i < target.Parameters.Count && target.Parameters[i].IsByReference)
            {
                throw new PythonEmitException($"'{target.DisplayName}' is Python text and takes a parameter by reference.");
            }
            parts.Add(operands.Add(arguments[i], Own));
            sources.Add(arguments[i]);
        }

        // An operand the text names twice is evaluated once.
        int[] uses = NativeUses(target.DisplayName, native, parts.Count);
        for (int i = 0; i < parts.Count; i++)
        {
            if (uses[i] > 1) operands.Name(parts[i]);
        }
        if (receiver != null && NeedsNullCheck(receiver))
        {
            // The text can name the receiver more than once: it is tested once, when the arguments have their values.
            operands.Name(parts[0]);
            operands.NotNull(parts[0], afterLater: true);
            if (uses[0] > 1) operands.Name(parts[0]);
        }
        string text = ExpandNative(native, (index, asString) =>
        {
            Py value = operands[parts[index]];
            if (!asString || (sources[index] != null && IsNeverNull(sources[index]!))) return value;
            return Atom($"({P(value, PrecOr + 1)} or u\"\")");
        });

        // Text in parentheses needs them only where something binds to it.
        return IsWrapped(text) ? new Py(text.Substring(1, text.Length - 2), PrecLambda) : Atom(text);
    }

    /// <summary>True when the whole text is inside one pair of parentheses.</summary>
    private static bool IsWrapped(string text)
    {
        if (text.Length < 2 || text[0] != '(' || text[^1] != ')') return false;
        int depth = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '"' || c == '\'')
            {
                // A string: what is in it is no parenthesis.
                for (i++; i < text.Length && text[i] != c; i++)
                {
                    if (text[i] == '\\') i++;
                }
                continue;
            }
            if (c == '(')
            {
                depth++;
            }
            else if (c == ')')
            {
                depth--;
                if (depth == 0 && i < text.Length - 1) return false;
            }
        }
        return depth == 0;
    }

    /// <summary>True when the expression is a string that is never null: a literal, or the result of native text marked with "!".</summary>
    private static bool IsNeverNull(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral { Value: string }:
                return true;
            case IRCall { Method: { IsExtern: true, NativeName: { Length: > 0 } name } }:
                return name[0] == '!';
            case IRNewObject { Constructor: { IsExtern: true, NativeName: { Length: > 0 } name } }:
                return name[0] == '!';
            case IRSequence sequence:
                return IsNeverNull(sequence.Value);
            default:
                return false;
        }
    }

    /// <summary>The arguments of a call, in order.</summary>
    /// <param name="known">True when <paramref name="target"/> is the function that runs, and not a slot or a delegate that leads to one.</param>
    private List<int> Arguments(IRMethod target, IReadOnlyList<IRExpression> arguments, Operands operands, CopyBack copies, bool known = false)
    {
        var parts = new List<int>();
        for (int i = 0; i < arguments.Count; i++)
        {
            IRExpression argument = arguments[i];
            IRParameter? parameter = i < target.Parameters.Count ? target.Parameters[i] : null;
            if (parameter != null && IsHolder(parameter))
            {
                parts.Add(operands.Add(argument, (expression, pre) => ReferenceArgument(expression, pre, copies)));
            }
            else if (parameter is { IsByReference: true } && parameter.Type.Kind == IRTypeKind.Struct)
            {
                // A struct is passed as its object: the callee works on the caller's value.
                parts.Add(operands.Add(argument));
            }
            else if (known && argument.Type.Kind == IRTypeKind.Struct && CanBorrow(target, arguments, i))
            {
                // The callee only reads it: it gets the object of the caller's value (PythonEmitter.Borrow.cs).
                parts.Add(operands.Add(argument));
            }
            else
            {
                // By value: a struct as an object that is the callee's. (A sum that is an argument is wrapped where
                // it stands: the test of Tested needs statements, which cost what the test saves where the call is
                // in a choice between two values. Measured on Fib(37): no difference.)
                parts.Add(operands.Add(argument, Own));
            }
        }
        return parts;
    }

    /// <summary>
    /// A variable passed by reference (ref, out), as the list of one element the callee reads
    /// and writes. A local or a parameter that is passed by reference anywhere lives in such a
    /// list for the whole function. A field, a static and an array element cannot: a new list
    /// gets its value, and the value is written back after the call (<see cref="Finish"/>).
    /// </summary>
    private Py ReferenceArgument(IRExpression argument, PBlock pre, CopyBack copies)
    {
        IRExpression expression = argument;
        while (expression is IRSequence sequence)
        {
            foreach (IRExpression effect in sequence.Effects) Effect(effect, pre);
            expression = sequence.Value;
        }

        switch (expression)
        {
            case IRLocalReference local when _fn.Held.Contains(local.Local):
                LocalName(local.Local);
                return Atom(_fn.Holders[local.Local]);

            case IRParameterReference reference when IsHolder(reference.Parameter):
                return Atom(_fn.Parameters[reference.Parameter]);

            case IRParameterReference reference when _fn.Held.Contains(reference.Parameter):
                return Atom(_fn.Holders[reference.Parameter]);

            case IRFieldAccess { Instance: null } access when !IsPerThread(access.Field):
                {
                    string name = StaticPlace(access.Field, stored: true);
                    string holder = NewTemporary();
                    pre.AddQuiet($"{holder} = [{name}]");
                    copies.Copies.Add($"{name} = {holder}[0]");
                    return Atom(holder);
                }

            case IRFieldAccess { Instance: null } access:
                {
                    // A [ThreadStatic] field: the one of the thread that makes the call.
                    string place = PerThreadPlace(access.Field, pre);
                    string holder = NewTemporary();
                    pre.AddQuiet($"{holder} = [{place}]");
                    copies.Copies.Add($"{place} = {holder}[0]");
                    return Atom(holder);
                }

            case IRFieldAccess { Instance: { } instance } access when string.IsNullOrEmpty(access.Field.NativeName):
                {
                    var order = new Operands(this, pre);
                    Py owner = order.Name(order.Add(instance));
                    string holder = NewTemporary();
                    string place = $"{owner.Text}.{_names.Field(access.Field)}";

                    // The location is found when the argument is evaluated: a null reference fails here.
                    if (NeedsNullCheck(instance)) pre.Add($"{holder} = [cs2x_not_null({owner.Text}).{_names.Field(access.Field)}]");
                    else pre.AddQuiet($"{holder} = [{place}]");
                    copies.Copies.Add($"{place} = {holder}[0]");
                    return Atom(holder);
                }

            case IRArrayElement element:
                {
                    var order = new Operands(this, pre);
                    int array = order.Add(element.Array);
                    int index = order.Add(element.Index);
                    order.Name(array);
                    order.Name(index);
                    string holder = NewTemporary();
                    string place = Element(order, array, index).Text;
                    if (ElementChecks(element.Array)) pre.Add($"{holder} = [{place}]");
                    else pre.AddQuiet($"{holder} = [{place}]");
                    copies.Copies.Add($"{place} = {holder}[0]");
                    return Atom(holder);
                }

            default:
                // A value that has no storage: a list of its own.
                return Atom($"[{Expr(expression, pre).Text}]");
        }
    }

    private Py NewObject(IRNewObject creation, PBlock pre)
    {
        IRType type = creation.Type;
        IRMethod? constructor = creation.Constructor;
        if (constructor == null)
        {
            if (type.IsValueType) return Atom(ZeroText(type));
            return Atom(HasFields(type) ? NewFunction(type) + "()" : _names.Type(type) + "()");
        }

        // An extern constructor makes the object itself (a string from characters).
        if (constructor.IsNativeFactory) return CallText(constructor, null, null, creation.Arguments, false, pre);

        // A constructor is a function that takes the new object and returns it.
        string instance = type.Kind is IRTypeKind.Struct or IRTypeKind.Class ? _names.Type(type) + "()" : ZeroText(type);
        if (creation.Arguments.Count == 0 && IsTrivialConstructor(constructor))
        {
            return Atom(instance);
        }
        return CallText(constructor, null, instance, creation.Arguments, false, pre);
    }

    /// <summary>True when an object of the class has a field: its own, or one of a base class.</summary>
    private static bool HasFields(IRType type)
    {
        for (IRType? current = type; current != null; current = current.BaseType)
        {
            if (current.Fields.Count > 0) return true;
        }
        return false;
    }

    private Py NewArray(IRNewArray array, PBlock pre)
    {
        IRType element = array.Type.ElementType!;
        if (array.Elements is { Count: > 0 } elements)
        {
            var operands = new Operands(this, pre);
            var items = new List<int>();
            foreach (IRExpression item in elements) items.Add(operands.Add(item, Own));
            return TaggedArray(array.Type, Atom($"[{operands.Join(items)}]"));
        }

        Py length = ArrayLength(array.Length, pre);
        if (length.Text == "0") return TaggedArray(array.Type, Atom("[]"));

        // Every element of an array of structs has its object from the start.
        if (element.Kind == IRTypeKind.Struct) return TaggedArray(array.Type, Atom($"cs2x_new_array({_names.OfType(element, "new")}, {length.Text})"));
        return TaggedArray(array.Type, new Py($"[{ZeroText(element)}] * {P(length, PrecMul + 1)}", PrecMul));
    }

    /// <summary>
    /// A delegate: something Python calls. A static method is its function. A method of an
    /// object of a class of the program is the method bound to the object, which Python makes
    /// from an attribute of the class; for anything else the runtime binds the receiver.
    /// </summary>
    private Py DelegateCreation(IRDelegateCreation creation, PBlock pre)
    {
        IRMethod method = creation.Method;
        if (creation.Target == null || !method.HasThis)
        {
            if (!method.IsExtern)
            {
                return Atom(_names.Method(method));
            }
            string native = NativeText(method);
            if (IsIdentifier(native)) return Atom(RuntimeFunction(method.DisplayName, native));
            return new Py(Lambda(method, null), PrecLambda);
        }

        IRType receiverType = creation.Target.Type;
        IRMethod target = BindCall(method, receiverType, creation.IsVirtual, out bool dispatch);
        if (dispatch && IsOpaque(receiverType))
        {
            if (ReferenceEquals(receiverType, _program.ObjectType))
            {
                return Atom($"cs2x_bind({VirtualHelper(target)}, {Expr(creation.Target, pre).Text})");
            }
            target = Implementation(receiverType, target.VirtualSlot)
                ?? throw new PythonEmitException($"A delegate over '{target.DisplayName}' of a '{receiverType.FullName}', which has no implementation of it (in '{_fn.Method.DisplayName}').");
            dispatch = false;
        }

        // The object is evaluated now and kept by the delegate; a struct as an object of the delegate's own.
        Py receiver = Own(creation.Target, pre);
        if (NeedsNullCheck(creation.Target)) receiver = Atom($"cs2x_not_null({receiver.Text})");
        if (dispatch) return new Py($"{P(receiver, PrecAtom)}.{_names.Slot(target)}", PrecAtom);
        if (!target.IsExtern)
        {
            if (IsInstanceForm(receiverType) && IsInstanceForm(target.DeclaringType)) return new Py($"{P(receiver, PrecAtom)}.{BoundMethod(target)}", PrecAtom);
            return Atom($"cs2x_bind({_names.Method(target)}, {receiver.Text})");
        }

        string text = NativeText(target);
        if (IsIdentifier(text)) return Atom($"cs2x_bind({RuntimeFunction(target.DisplayName, text)}, {receiver.Text})");
        return Atom($"(lambda cs2x_c: {Lambda(target, "cs2x_c")})({receiver.Text})");
    }

    /// <summary>A lambda that is the Python text of an extern method, with its parameters and the receiver <paramref name="capture"/>.</summary>
    private static string Lambda(IRMethod target, string? capture)
    {
        var names = new List<string>();
        for (int i = 0; i < target.Parameters.Count; i++) names.Add("cs2x_a" + i.ToString(CultureInfo.InvariantCulture));
        var operands = new List<string>();
        if (capture != null) operands.Add(capture);
        operands.AddRange(names);
        string native = NativeText(target);
        NativeUses(target.DisplayName, native, operands.Count);
        string body = ExpandNative(native, (index, asString) => asString ? Atom($"({operands[index]} or u\"\")") : Atom(operands[index]));
        return $"lambda {string.Join(", ", names)}: {body}";
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions and type tests
    // ---------------------------------------------------------------------------------------------

    private Py Cast(IRCast cast, PBlock pre)
    {
        IRExpression operand = cast.Operand;
        switch (cast.Kind)
        {
            case IRCastKind.Numeric:
                if (IsInteger(Kind(cast.Type))) return IntCast(cast, pre).Value;
                return RealCast(cast, pre);

            case IRCastKind.Upcast:
                return Expr(operand, pre);

            case IRCastKind.Downcast:
                return Downcast(cast, pre);


            default:
                throw new PythonEmitException($"Cast kind '{cast.Kind}' is not handled by the Python emitter.");
        }
    }

    /// <summary>"is": whether the object <paramref name="value"/> (text that is used once) is an instance of a type.</summary>
    private Py TypeTest(Py value, IRType type)
    {
        if (ReferenceEquals(type, _program.ObjectType)) return new Py($"{P(value, PrecCompare + 1)} is not None", PrecCompare);
        return Atom($"{TestFunction(type, out string? kind)}({value.Text}{(kind == null ? "" : ", " + kind)})");
    }

    /// <summary>The function of Python that tests an object for a C# type, and the class it tests against (null for a function of one argument).</summary>
    private string TestFunction(IRType type, out string? kind)
    {
        kind = null;
        if (type.Kind == IRTypeKind.Delegate || _delegateBases.Contains(type)) return "callable";
        kind = TestClass(type);
        return "isinstance";
    }

    /// <summary>The class of Python the values of a C# type are instances of.</summary>
    private string TestClass(IRType type)
    {
        if (IsString(type)) return "cs2x_text";
        if (ReferenceEquals(type, _program.ArrayType)) return "list";
        if (type.Kind == IRTypeKind.Array) return ArrayClass(type) ?? "list";
        return _names.Type(type);
    }

    private Py AsInstance(IRAsInstance asInstance, PBlock pre)
    {
        IRType type = asInstance.Type;
        if (ReferenceEquals(type, _program.ObjectType)) return Expr(asInstance.Operand, pre);

        var operands = new Operands(this, pre);
        Py value = operands.Name(operands.Add(asInstance.Operand));
        return new Py($"{P(value, PrecOr)} if {P(TypeTest(value, type), PrecOr)} else None", PrecConditional);
    }
}
