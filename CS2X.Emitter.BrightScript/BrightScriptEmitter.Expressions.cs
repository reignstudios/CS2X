using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

/// <summary>A BrightScript expression, with how tightly its outermost operator binds.</summary>
internal readonly struct Brs
{
    public Brs(string text, int prec)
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
// An expression is written as text with the precedence of its outermost operator (Brs). An
// operation that is an operand of another operation is in parentheses, whatever the two bind
// like: "(a * b) + c", "(a > 0) and (b > 0)", "not (a = b)". That is how C# reads its own
// code, every target writes it so, and nobody has to know the precedence of BrightScript to
// check the order of operations against the program. What stands alone has none: the right
// side of "=", an argument, an index, a condition.
//
// Statements. An assignment is a statement in BrightScript, and so is everything that needs
// more than one line: a store, "++", a call that is followed by something, a choice between
// two values (BrightScript has no conditional expression: "c ? a : b" is an if statement that
// stores one of the two). Whoever writes an expression hands over a block ("pre"), and what
// the expression needs done first is added to it; the block is written before the statement
// the expression is in.
//
// Evaluation order. BrightScript evaluates operands from left to right, as C# does. A statement
// of one operand runs before everything in the text of the statement, so an operand that C#
// evaluates earlier is moved into a temporary before it where that can be seen: always when
// the earlier operand does something itself, and when the statement does something and the
// earlier operand reads what it could change (Operands). Most statements only keep a value
// ("quiet" ones), and nothing has to move for them.
//
// Structs. A struct is an associative array that nothing shares: a variable, a field and an
// array element each own one, and the object of a field or an element is never replaced.
//
//   - Reading a struct gives the object it is in.
//   - Storing copies the fields into the object of the place: "S_copy(place, value)".
//   - What is kept by something else is a new object ("S_clone(value)"), unless the value is
//     one that nothing else has (the result of a call, "new S(...)"): an argument passed by
//     value, an element of a new array (Own).
//   - An argument of a function that only reads it is the caller's object, without a copy
//     (BrightScriptEmitter.Borrow.cs).
//   - A local that is only ever assigned new values takes the object of each instead of
//     copying it; it has no object before (BrightScriptEmitter.Statements.cs, Analyze).
//   - Passed by reference (ref, out, in, and "this" of its methods) it is the object itself.
public sealed partial class BrightScriptEmitter
{
    // From the loosest to the tightest, as BrightScript has them. They only say whether text is
    // an operation (P): every operation that is an operand is in parentheses.
    internal const int PrecOr = 2;
    internal const int PrecAnd = 3;
    internal const int PrecNot = 4;
    internal const int PrecCompare = 5;
    internal const int PrecShift = 9;
    internal const int PrecAdd = 10;
    internal const int PrecMul = 11;
    internal const int PrecUnary = 12;
    internal const int PrecAtom = 15;

    /// <summary>
    /// The text of an expression where an operator takes it as an operand: in parentheses unless
    /// it is a name, a number, a call or a member of one. <paramref name="min"/> is the
    /// precedence of the operator, which says what BrightScript would need; it is not asked, so
    /// that the parentheses are the same wherever an operation is an operand.
    /// </summary>
    private static string P(Brs value, int min) => value.Prec >= PrecAtom ? value.Text : "(" + value.Text + ")";

    private static Brs Atom(string text) => new Brs(text, PrecAtom);

    /// <summary>True for the text of a number: "5", "-5", "5&amp;", "1.5#", "1D+20", "&amp;hFF".</summary>
    private static bool IsNumberText(string text)
    {
        if (text.Length == 0) return false;
        bool number = char.IsAsciiDigit(text[0]) || (text[0] == '-' && text.Length > 1 && char.IsAsciiDigit(text[1])) || (text[0] == '&' && text.Length > 2 && text[1] == 'h');
        if (!number) return false;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c is '.' or '+' or '-' or '&' or '!' or '#')) return false;
        }
        return true;
    }

    /// <summary>True for a name and for a number: text that costs nothing to write twice and that no statement changes the meaning of, a local aside.</summary>
    private static bool IsSimpleText(Brs value)
    {
        string text = value.Text;
        if (text.Length == 0) return false;
        if (IsNumberText(text)) return true;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_')) return false;
        }
        return true;
    }

    /// <summary>True for text nothing can change: a number, a constant of BrightScript, a temporary of the emitter.</summary>
    private bool IsConstantText(Brs value)
    {
        string text = value.Text;
        if (!IsSimpleText(value)) return false;
        if (IsNumberText(text)) return true;
        if (text is "invalid" or "true" or "false" or "self") return true;
        return _fn.Temporaries.Contains(text);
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
                // A reference in BrightScript, of a struct too.
                return true;
            case IRDefault:
                // The default of a struct is a new object each time it is written.
                return earlier.Type.Kind != IRTypeKind.Struct;
            case IRLocalReference local when _fn.Held.Contains(local.Local):
            case IRParameterReference reference when IsHolder(reference.Parameter) || _fn.Held.Contains(reference.Parameter):
                // In an array of one element, which a call that has it can write.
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
            public Brs Value;
            public bool Kept;
        }

        private readonly BrightScriptEmitter _owner;
        private readonly List<Operand> _items = new();

        public Operands(BrightScriptEmitter owner, PBlock pre)
        {
            _owner = owner;
            Pre = pre;
        }

        public PBlock Pre { get; }

        /// <summary>The text of an operand. It is only final when every operand was added.</summary>
        public Brs this[int index] => _items[index].Value;

        /// <summary>The expression an operand was made from; null for one that was added as text.</summary>
        public IRExpression? Source(int index) => _items[index].Source;

        public int Add(IRExpression expression) => Add(expression, _owner.Expr);

        public int Add(IRExpression expression, Func<IRExpression, PBlock, Brs> emit)
        {
            int mark = Pre.Count;
            int loud = Pre.Loud;
            Brs value = emit(expression, Pre);
            if (Pre.Count > mark) Spill(_items.Count, mark, Pre.Loud > loud, expression);
            _items.Add(new Operand { Source = expression, Value = value });
            return _items.Count - 1;
        }

        /// <summary>An operand that is text already and that nothing can change: a new object.</summary>
        public int AddText(Brs value)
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
                if (item.Kept || item.Source == null || _owner.IsConstantText(item.Value) || _owner.IsSettled(item.Source)) continue;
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
        public Brs Name(int index)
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
        /// The operand is evaluated before the operands after it even where BrightScript evaluates
        /// those first (the place of a store comes after the value): it is kept in a temporary
        /// unless the order of the two cannot be seen.
        /// </summary>
        public void Before(int index, IRExpression later)
        {
            Operand item = _items[index];
            if (item.Kept || item.Source == null || _owner.IsConstantText(item.Value) || _owner.IsSettled(item.Source)) return;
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
                    if (later.Kept || _owner.IsConstantText(later.Value) || (later.Source != null && IsTrivial(later.Source))) continue;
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
    /// The BrightScript expression for the value of an IR expression. Statements that have to run
    /// before it go to <paramref name="pre"/>.
    /// </summary>
    private Brs Expr(IRExpression expression, PBlock pre)
    {
        if (_fn.Kept.Count > 0 && _fn.Kept.TryGetValue(expression, out string? kept)) return Atom(kept);
        if (_fn.Inlined.Count > 0 && expression is IRLocalReference held && _fn.Inlined.TryGetValue(held.Local, out IRExpression? found)) return Expr(found, pre);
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
                return Unary(unary, pre);

            case IRBinary binary:
                return Binary(binary, pre);

            case IRAssignment assignment:
                return Assignment(assignment, pre, used: true);

            case IRCompoundAssignment:
            case IRIncrement:
                throw new BrightScriptEmitException($"A compound assignment, \"++\" or \"--\" whose value is used has no lowered form (in '{_fn.Method.DisplayName}').");

            case IRConditional conditional:
                return Conditional(conditional, pre);

            case IRCast cast:
                return Cast(cast, pre);

            case IRIsInstance isInstance:
                return TypeTest(Expr(isInstance.Operand, pre), isInstance.Operand.Type, isInstance.TargetType);

            case IRAsInstance asInstance:
                return AsInstance(asInstance, pre);

            case IRDelegateCreation creation:
                return DelegateCreation(creation, pre);

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effect(effect, pre);
                return Expr(sequence.Value, pre);

            default:
                throw new BrightScriptEmitException($"Expression '{expression.GetType().Name}' is not handled by the BrightScript emitter.");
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
                    Brs value = Expr(expression, block);
                    if (value.Text.Length == 0 || IsSimpleText(value) || !IRAnalysis.HasSideEffects(expression)) return;

                    // Only a call is a statement in BrightScript: anything else that does something is stored, and the value is not used.
                    bool call = value.Prec >= PrecAtom && value.Text[^1] == ')' && char.IsAsciiLetter(value.Text[0]);
                    block.Add(call ? value.Text : $"{NewTemporary()} = {value.Text}");
                    return;
                }
        }
    }

    private Brs Conditional(IRConditional conditional, PBlock pre, string? into = null) => Choice(IRChoice.Of(conditional)!, pre, into);

    private Brs Logical(IRBinary binary, PBlock pre) => Choice(IRChoice.Of(binary)!, pre);

    /// <summary>
    /// "&amp;&amp;", "||" and "c ? a : b", from the parts IntermediateSyntax takes them apart into
    /// (<see cref="IRChoice"/>). "and" and "or" of BrightScript evaluate their right operand only
    /// when the left one asks for it, as C# does, so they are written where the right operand is
    /// an expression. Where it needs statements of its own, and for every "c ? a : b"
    /// (BrightScript has no expression that chooses), the statements of the lowered form store
    /// the value into <paramref name="into"/>, or into a temporary.
    /// </summary>
    private Brs Choice(IRChoice choice, PBlock pre, string? into = null)
    {
        Brs test = Expr(choice.Test, pre);
        var first = new PBlock();
        Brs chosen = Expr(choice.Chosen, first);

        if (choice.TestIsValue)
        {
            if (first.Count == 0)
            {
                int prec = choice.ChosenWhen ? PrecAnd : PrecOr;
                return new Brs($"{P(test, prec)} {(choice.ChosenWhen ? "and" : "or")} {P(chosen, prec + 1)}", prec);
            }

            string value = into ?? NewTemporary();
            pre.Add($"{value} = {test.Text}");
            var evaluated = new PIf(choice.ChosenWhen ? value : "not " + value);
            evaluated.Then.Append(first);
            evaluated.Then.Add($"{value} = {chosen.Text}");
            pre.Add(evaluated);
            return Atom(value);
        }

        var second = new PBlock();
        Brs otherwise = Expr(choice.Otherwise!, second);

        string result = into ?? NewTemporary();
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

    /// <summary>
    /// A static field: a key of the global associative array. That is "m" in a function that is
    /// called by its name. In one that is called from an associative array (a virtual method, a
    /// method a delegate holds) "m" is that array, so the function gets the global one when it
    /// begins (WriteMethod).
    /// </summary>
    private string StaticPlace(IRField field)
    {
        string name = _names.StaticField(field);

        // A [ThreadStatic] field of a program that can start a thread: a key of the array the running thread has for them.
        if (IsPerThread(field)) name = ThreadStatics + "." + name;
        if (!_fn.Indirect) return "m." + name;
        _fn.UsesGlobal = true;
        return _fn.Global + "." + name;
    }

    /// <summary>The value of a variable, a field or an element.</summary>
    private Brs Read(IRExpression expression, PBlock pre)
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
                return Atom(StaticPlace(access.Field));

            case IRFieldAccess { Instance: { } owner, Field.NativeName: { Length: > 0 } native } access:
                {
                    // A field the core library says is BrightScript text: the length of an array and of a string.
                    Brs value = NotNull(owner, pre);
                    if (!native.Contains('$')) return new Brs($"{P(value, PrecAtom)}.{native}", PrecAtom);
                    NativeUses(access.Field.ToString(), native, 1);
                    return Atom(ExpandNative(native, (index, asString) => value));
                }

            case IRFieldAccess { Instance: { } owner } access:
                return new Brs($"{P(NotNull(owner, pre), PrecAtom)}.{_names.Field(access.Field)}", PrecAtom);

            case IRArrayElement element:
                {
                    var operands = new Operands(this, pre);
                    int array = operands.Add(element.Array);
                    int index = operands.Add(element.Index, Expr);
                    return Element(operands, array, index);
                }

            default:
                throw new BrightScriptEmitException($"Expression '{expression.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Assignment
    // ---------------------------------------------------------------------------------------------

    /// <summary>The name of a variable of the function that is assigned as a name of BrightScript; null for any other place.</summary>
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

    private void StoreVariable(string name, IRExpression value, PBlock pre)
    {
        if (value is IRConditional conditional && !IRWalk.DescendantsAndSelf(conditional).Any(node => node is IRAssignment or IRCompoundAssignment or IRIncrement))
        {
            // "x = c ? a : b" is the if statement that stores a or b into x.
            Conditional(conditional, pre, name);
            return;
        }
        Brs text = Expr(value, pre);
        if (text.Text != name) pre.Add($"{name} = {text.Text}");
    }

    /// <summary>
    /// Notes what this emitter does of its own with the compound assignments, "++" and "--" of
    /// the method that are in their lowered form (NeedsPlainWrite and NeedsWrittenValue,
    /// BrightScriptEmitter.cs). The local such a form takes its value from is settled. And where the
    /// place is a field of a struct that is itself in a field or an array element, the lowered
    /// form names that struct twice, to read the place and to write it, because in
    /// IntermediateSyntax a local of a struct type is a copy. In BrightScript a struct is an object,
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
                // taken, in the same order, and BrightScript stores one local less.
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
        Brs value = Expr(place.First, pre);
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
    private Brs Assignment(IRAssignment assignment, PBlock pre, bool used)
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
                StoreVariable(variable, value, pre);
            }
            else if (target is IRLocalReference adopting && _fn.Adopting.Contains(adopting.Local))
            {
                // A local that takes over new objects gets the object of the value.
                pre.Add($"{variable} = {Own(value, pre).Text}");
            }
            else
            {
                // The object of the variable stays; the value is copied into it.
                Brs copied = Expr(value, pre);
                if (copied.Text != variable) pre.Add($"{_names.OfType(assignment.Type, "copy")}({variable}, {copied.Text})");
            }
            return Atom(variable);
        }

        if (target is IRFieldAccess { Instance: IRLocalReference { Local: var made } } first && _fn.Made.TryGetValue(made, out IRAssignment? start) && ReferenceEquals(start, assignment))
        {
            // The first store of a tuple literal: its temporary gets a new object, and every field of it is stored.
            pre.Add($"{LocalName(made)} = {{}}");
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
                    string name = StaticPlace(access.Field);
                    place = () => name;
                    break;
                }

            case IRFieldAccess { Instance: { } instance } access:
                {
                    int owner = operands.Add(instance);
                    int stored = operands.Add(value, Expr);
                    if (!isStruct)
                    {
                        operands.Before(owner, value);

                        // The test of the object comes after the value, whichever of the two sides of a store BrightScript evaluates first.
                        if (NeedsNullCheck(instance) && !IsTrivial(value)) operands.Name(stored);
                    }

                    // A struct is copied by a call, which takes the place first.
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
                    if (ElementChecks(element.Array) && !IsTrivial(value))
                    {
                        // The checks of the element come after the value, whichever of the two sides of a store BrightScript evaluates first.
                        operands.Name(stored);
                    }
                    return Store(() => Element(operands, array, index).Text, operands, stored, assignment.Type, pre, used);
                }

            default:
                throw new BrightScriptEmitException($"Expression '{target.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }

        int only = operands.Add(value, Expr);
        return Store(place, operands, only, assignment.Type, pre, used);
    }

    /// <summary>The statement that stores an operand into a place that is not a plain name, and the value of the assignment.</summary>
    private Brs Store(Func<string> place, Operands operands, int value, IRType type, PBlock pre, bool used)
    {
        if (type.Kind == IRTypeKind.Struct)
        {
            // The object of the place stays; the value is copied into it. BrightScript evaluates the place first, as C# does.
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

        Brs stored = used ? operands.Name(value) : operands[value];
        pre.Add($"{place()} = {stored.Text}");
        return stored;
    }

    /// <summary>
    /// A compound assignment, "++" or "--" this emitter keeps in its direct form: a statement
    /// that the statement of BrightScript does as C# does (IsBrightScriptWrite,
    /// BrightScriptEmitter.cs), so "total += x" is "total += x" and "i++;" is "i++". Every other
    /// one reaches this emitter in its lowered form, as plain assignments.
    /// </summary>
    private void CounterStep(IRExpression direct, PBlock pre)
    {
        if (!IsBrightScriptWrite(direct, isValueUsed: false))
        {
            throw new BrightScriptEmitException($"A compound assignment, \"++\" or \"--\" to '{direct.GetType().Name}' has no lowered form (in '{_fn.Method.DisplayName}').");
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
            case IRFieldAccess { Instance: null } access:
                place = StaticPlace(access.Field);
                break;
            case IRFieldAccess { Instance: { } instance } access:
                {
                    // BrightScript may evaluate the place of such a statement twice (once to read it, once to store): what it is found with is a name.
                    var operands = new Operands(this, pre);
                    int owner = operands.Add(instance);
                    Brs named = operands.Name(owner);
                    operands.NotNull(owner, afterLater: false);
                    place = $"{P(operands[owner], PrecAtom)}.{_names.Field(access.Field)}";
                    break;
                }
            default:
                {
                    var element = (IRArrayElement)target;
                    var operands = new Operands(this, pre);
                    int array = operands.Add(element.Array);
                    int index = operands.Add(element.Index);
                    operands.Name(array);
                    operands.Name(index);
                    place = Element(operands, array, index).Text;
                    break;
                }
        }

        if (direct is IRIncrement increment)
        {
            pre.Add($"{place}{(increment.IsDecrement ? "--" : "++")}");
            return;
        }
        var compound = (IRCompoundAssignment)direct;
        string symbol = compound.Operator switch
        {
            IRBinaryOperator.Add => "+",
            IRBinaryOperator.Subtract => "-",
            IRBinaryOperator.Multiply => "*",
            _ => "/"
        };

        // The place keeps its kind of number: the value has it, or a narrower one (IsBrightScriptWrite).
        pre.Add($"{place} {symbol}= {Loose(compound.Value, pre).Text}");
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
    private Brs Own(IRExpression expression, PBlock pre)
    {
        Brs value = Expr(expression, pre);
        if (expression.Type.Kind != IRTypeKind.Struct || IsFresh(expression)) return value;
        return Atom($"{_names.OfType(expression.Type, "clone")}({value.Text})");
    }

    /// <summary>The result of a method. The object of a local dies with the method, so it is handed over as it is.</summary>
    private Brs ReturnValue(IRExpression value, PBlock pre)
    {
        // A function that says what kind of number it returns converts a narrower one itself (Numbers).
        if (value.Type.Kind != IRTypeKind.Struct) return DeclaredAs(_fn.Method.ReturnType) != null ? Loose(value, pre) : Expr(value, pre);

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

    /// <summary>What is written back after a call: the variables that were passed by reference as a copy in an array.</summary>
    private sealed class CopyBack
    {
        public List<string> Copies { get; } = new();
    }

    private Brs Call(IRCall call, PBlock pre)
    {
        IRMethod method = call.Method;
        if (method.Kind == IRMethodKind.DelegateInvoke)
        {
            // A delegate is its function and the object the function is called with: "d.f(d.t, ...)".
            var copies = new CopyBack();
            var operands = new Operands(this, pre);
            int target = operands.Add(call.Instance!);
            operands.Name(target);
            List<int> parts = Arguments(method, call.Arguments, operands, copies, loose: false);
            if (NeedsNullCheck(call.Instance!))
            {
                operands.NotNull(target, afterLater: true);
                operands.Name(target);
            }
            string held = operands[target].Text;
            string rest = parts.Count > 0 ? ", " + operands.Join(parts) : "";
            return Finish(Atom($"{held}.f({held}.t{rest})"), method.ReturnType, pre, copies);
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
    /// text (<paramref name="rawReceiver"/>). BrightScript evaluates the receiver and the
    /// arguments from left to right, as C# does.
    /// </summary>
    private Brs CallText(IRMethod method, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, bool isVirtual, PBlock pre)
    {
        IRMethod target = BindCall(method, receiver?.Type, isVirtual, out bool dispatch);
        var copies = new CopyBack();
        var operands = new Operands(this, pre);
        var parts = new List<int>();
        Brs text;

        if (dispatch && IsOpaque(receiver!.Type))
        {
            if (ReferenceEquals(receiver.Type, _program.ObjectType))
            {
                // The object can be something that has no table of a class: a string, an array, a delegate.
                parts.Add(operands.Add(receiver));
                parts.AddRange(Arguments(target, arguments, operands, copies, loose: false));
                return Finish(Atom($"{VirtualHelper(target)}({operands.Join(parts)})"), target.ReturnType, pre, copies);
            }

            // It is one: the method of its type is known.
            target = Implementation(receiver.Type, target.VirtualSlot)
                ?? throw new BrightScriptEmitException($"'{target.DisplayName}' is called on a '{receiver.Type.FullName}', which has no implementation of it (in '{_fn.Method.DisplayName}').");
            dispatch = false;
        }

        if (target.IsExtern && !dispatch)
        {
            text = NativeCall(target, receiver, rawReceiver, arguments, operands, copies);
        }
        else if (dispatch)
        {
            // Through the table of the class of the object: "o.vt.Area_v3(o, ...)".
            int self = operands.Add(receiver!);
            operands.Name(self);
            parts.AddRange(Arguments(target, arguments, operands, copies, loose: !target.IsExtern));
            if (NeedsNullCheck(receiver!))
            {
                operands.NotNull(self, afterLater: true);
                operands.Name(self);
            }
            string held = operands[self].Text;
            string rest = parts.Count > 0 ? ", " + operands.Join(parts) : "";
            text = Atom($"{held}.vt.{_names.Slot(target)}({held}{rest})");
        }
        else
        {
            if (target.Kind == IRMethodKind.Constructor && receiver is IRThis && IsTrivialConstructor(target)) return Atom("");

            // A function of the file; the receiver is its first argument. A constructor returns the object.
            if (receiver != null) parts.Add(operands.Add(receiver));
            else if (rawReceiver != null) parts.Add(operands.AddText(Atom(rawReceiver)));
            parts.AddRange(Arguments(target, arguments, operands, copies, loose: true, known: true));
            text = Atom($"{_names.Method(target)}({operands.Join(parts)})");
        }

        IRType result = target.Kind == IRMethodKind.Constructor || target.IsNativeFactory ? target.DeclaringType : target.ReturnType;
        return Finish(text, result, pre, copies);
    }

    /// <summary>
    /// A call that passed a field, a static or an array element by reference: the callee worked
    /// on a copy in an array of one element, and the copy is written back when the call returns.
    /// The call becomes a statement before the one it is in, and its value a temporary. (A call
    /// that throws does not write back: a try statement around every such call would cost every
    /// one of them.)
    /// </summary>
    private Brs Finish(Brs value, IRType resultType, PBlock pre, CopyBack copies)
    {
        if (copies.Copies.Count == 0) return value;
        string result = "";
        if (resultType.IsVoid)
        {
            pre.Add(value.Text);
        }
        else
        {
            result = NewTemporary();
            pre.Add($"{result} = {value.Text}");
        }
        foreach (string copy in copies.Copies) pre.Add(copy);
        return Atom(result);
    }

    /// <summary>
    /// Array.Copy: the function of the runtime for what the arrays hold, where the call says it.
    /// Elements of a struct type are copied into the objects of the destination, with the
    /// function that copies one, which the call passes; anything else is stored as it is.
    /// Array.Clone is the same: the elements of a struct type each get a new object, from the
    /// function that makes one, and anything else is appended to a new array as it is.
    /// </summary>
    private string ArrayFunction(string native, IRExpression? receiver, IReadOnlyList<IRExpression> arguments, out string? extra)
    {
        extra = null;
        bool clone = native == "cs2x_array_clone";
        if (!clone && native is not ("cs2x_array_copy" or "cs2x_array_copy_checked")) return native;
        IRExpression? array = clone ? receiver : arguments.Count > 0 ? arguments[0] : null;
        if (array == null) return native;
        IRExpression bare = StripSequences(array);
        while (bare is IRCast { Kind: IRCastKind.Upcast } cast) bare = StripSequences(cast.Operand);

        // Arrays of the type Array: the function of that name finds out when it runs whether the elements are structs.
        if (bare.Type.Kind != IRTypeKind.Array) return native;
        if (bare.Type.ElementType!.Kind != IRTypeKind.Struct)
        {
            return clone ? "cs2x_array_clone_plain" : native == "cs2x_array_copy" ? "cs2x_array_copy_plain" : "cs2x_array_copy_plain_checked";
        }
        extra = _names.OfType(bare.Type.ElementType, clone ? "clone" : "copy");
        return clone ? "cs2x_array_clone_structs" : native == "cs2x_array_copy" ? "cs2x_array_copy_structs" : "cs2x_array_copy_structs_checked";
    }

    /// <summary>The call of an extern method: a function of the BrightScript runtime, or its BrightScript text with the operands in it.</summary>
    private Brs NativeCall(IRMethod target, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, Operands operands, CopyBack copies)
    {
        string native = NativeText(target);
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
            parts.AddRange(Arguments(target, arguments, operands, copies, loose: false));
            if (receiver != null) operands.NotNull(parts[0], afterLater: true);
            string function = RuntimeFunction(target.DisplayName, ArrayFunction(native, receiver, arguments, out string? extra));
            return Atom($"{function}({operands.Join(parts)}{(extra != null ? ", " + extra : "")})");
        }

        for (int i = 0; i < arguments.Count; i++)
        {
            if (i < target.Parameters.Count && target.Parameters[i].IsByReference)
            {
                throw new BrightScriptEmitException($"'{target.DisplayName}' is BrightScript text and takes a parameter by reference.");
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
            Brs value = operands[parts[index]];
            if (!asString || (sources[index] != null && IsNeverNull(sources[index]!))) return value;
            return Atom($"cs2x_str({value.Text})");
        });

        // Text in parentheses needs them only where something binds to it.
        return IsWrapped(text) ? new Brs(text.Substring(1, text.Length - 2), PrecOr) : Atom(text);
    }

    /// <summary>True when the whole text is inside one pair of parentheses.</summary>
    private static bool IsWrapped(string text)
    {
        if (text.Length < 2 || text[0] != '(' || text[^1] != ')') return false;
        int depth = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '"')
            {
                // A string: what is in it is no parenthesis. ("" in a string ends one string and begins the next, which is the same here.)
                for (i++; i < text.Length && text[i] != '"'; i++)
                {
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
    /// <param name="loose">
    /// True when the parameters are declared with their kind of number, so that BrightScript
    /// converts a narrower number itself: the conversion of C# is not written (Numbers).
    /// </param>
    /// <param name="known">True when <paramref name="target"/> is the function that runs, and not a slot or a delegate that leads to one.</param>
    private List<int> Arguments(IRMethod target, IReadOnlyList<IRExpression> arguments, Operands operands, CopyBack copies, bool loose, bool known = false)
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
                // The callee only reads it: it gets the object of the caller's value (BrightScriptEmitter.Borrow.cs).
                parts.Add(operands.Add(argument));
            }
            else if (loose && parameter != null && DeclaredAs(parameter.Type) != null)
            {
                parts.Add(operands.Add(argument, Loose));
            }
            else
            {
                // By value: a struct as an object that is the callee's.
                parts.Add(operands.Add(argument, Own));
            }
        }
        return parts;
    }

    /// <summary>
    /// A variable passed by reference (ref, out), as the array of one element the callee reads
    /// and writes. A local or a parameter that is passed by reference anywhere lives in such an
    /// array for the whole function. A field, a static and an array element cannot: a new array
    /// gets its value, and the value is written back after the call (<see cref="Finish"/>).
    /// </summary>
    private Brs ReferenceArgument(IRExpression argument, PBlock pre, CopyBack copies)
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

            case IRFieldAccess { Instance: null } access:
                {
                    string name = StaticPlace(access.Field);
                    string holder = NewTemporary();
                    pre.AddQuiet($"{holder} = [{name}]");
                    copies.Copies.Add($"{name} = {holder}[0]");
                    return Atom(holder);
                }

            case IRFieldAccess { Instance: { } instance } access when string.IsNullOrEmpty(access.Field.NativeName):
                {
                    var order = new Operands(this, pre);
                    Brs owner = order.Name(order.Add(instance));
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
                // A value that has no storage: an array of its own.
                return Atom($"[{Expr(expression, pre).Text}]");
        }
    }

    private Brs NewObject(IRNewObject creation, PBlock pre)
    {
        IRType type = creation.Type;
        IRMethod? constructor = creation.Constructor;
        if (constructor == null) return Atom(NewInstance(type));

        // An extern constructor makes the object itself (a string from characters).
        if (constructor.IsNativeFactory) return CallText(constructor, null, null, creation.Arguments, false, pre);

        // A constructor is a function that takes the new object and returns it.
        string instance = NewInstance(type);
        if (creation.Arguments.Count == 0 && IsTrivialConstructor(constructor)) return Atom(instance);
        return CallText(constructor, null, instance, creation.Arguments, false, pre);
    }

    private Brs NewArray(IRNewArray array, PBlock pre)
    {
        IRType element = array.Type.ElementType!;
        if (array.Elements is { Count: > 0 } elements)
        {
            var operands = new Operands(this, pre);
            var items = new List<int>();
            foreach (IRExpression item in elements) items.Add(operands.Add(item, Own));
            return Atom($"[{operands.Join(items)}]");
        }

        Brs length = ArrayLength(array.Length, pre);
        if (length.Text == "0") return Atom("[]");

        // Every element of an array of structs has its object from the start; any other element is the zero of its type.
        if (element.Kind == IRTypeKind.Struct) return Atom($"cs2x_array_of({length.Text}, {_names.OfType(element, "new")})");
        return Atom($"cs2x_array({length.Text}, {ZeroText(element)})");
    }

    /// <summary>
    /// A delegate: an associative array with the function ("f") and what it is called with
    /// ("t"), since BrightScript has no closure and no bound method. A call is "d.f(d.t, ...)".
    /// A method of an object is its function, which takes the object first. A static method has
    /// no object, so the delegate holds a function made for it that takes one and leaves it out.
    /// </summary>
    private Brs DelegateCreation(IRDelegateCreation creation, PBlock pre)
    {
        IRMethod method = creation.Method;
        if (creation.Target == null || !method.HasThis)
        {
            return Atom($"{{f: {Thunk(method, bound: false)}, t: invalid}}");
        }

        IRType receiverType = creation.Target.Type;
        IRMethod target = BindCall(method, receiverType, creation.IsVirtual, out bool dispatch);
        bool helper = false;
        if (dispatch && IsOpaque(receiverType))
        {
            if (ReferenceEquals(receiverType, _program.ObjectType))
            {
                helper = true;
            }
            else
            {
                target = Implementation(receiverType, target.VirtualSlot)
                    ?? throw new BrightScriptEmitException($"A delegate over '{target.DisplayName}' of a '{receiverType.FullName}', which has no implementation of it (in '{_fn.Method.DisplayName}').");
            }
            dispatch = false;
        }

        // The object is evaluated now and kept by the delegate; a struct as an object of the delegate's own.
        Brs receiver = Own(creation.Target, pre);
        if (NeedsNullCheck(creation.Target)) receiver = Atom($"cs2x_not_null({receiver.Text})");
        if (helper) return Atom($"{{f: {VirtualHelper(target)}, t: {receiver.Text}}}");
        if (dispatch)
        {
            // The method the object has now: looked up once, when the delegate is made.
            if (!IsSimpleText(receiver))
            {
                string held = NewTemporary();
                pre.Add($"{held} = {receiver.Text}");
                receiver = Atom(held);
            }
            return Atom($"{{f: {receiver.Text}.vt.{_names.Slot(target)}, t: {receiver.Text}}}");
        }
        if (!target.IsExtern) return Atom($"{{f: {_names.Method(target)}, t: {receiver.Text}}}");

        string text = NativeText(target);
        string function = IsIdentifier(text) ? RuntimeFunction(target.DisplayName, text) : Thunk(target, bound: true);
        return Atom($"{{f: {function}, t: {receiver.Text}}}");
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions and type tests
    // ---------------------------------------------------------------------------------------------

    private Brs Cast(IRCast cast, PBlock pre)
    {
        switch (cast.Kind)
        {
            case IRCastKind.Numeric:
                return NumericCast(cast, pre);

            case IRCastKind.Upcast:
                return Expr(cast.Operand, pre);

            case IRCastKind.Downcast:
                return Downcast(cast, pre);

            default:
                throw new BrightScriptEmitException($"Cast kind '{cast.Kind}' is not handled by the BrightScript emitter.");
        }
    }

    /// <summary>
    /// What is known of the values of a type when a program tests for it: an object of a class of
    /// the program (it has the table of its class, which has a key for the class and for every
    /// base class), a string, an array, a delegate.
    /// </summary>
    private enum Tested
    {
        Class,
        String,
        Array,
        Delegate
    }

    private Tested TestedAs(IRType type)
    {
        if (IsString(type)) return Tested.String;
        if (IsDelegate(type)) return Tested.Delegate;

        // An array of BrightScript does not say what it is an array of: every array is an array of every type (SPEC.md, "What BrightScript cannot tell apart").
        if (ReferenceEquals(type, _program.ArrayType) || type.Kind == IRTypeKind.Array) return Tested.Array;
        return Tested.Class;
    }

    /// <summary>"is": whether the object <paramref name="value"/> (text that is used once) is an instance of a type.</summary>
    private Brs TypeTest(Brs value, IRType from, IRType type)
    {
        if (ReferenceEquals(type, _program.ObjectType)) return new Brs($"{P(value, PrecCompare + 1)} <> invalid", PrecCompare);
        switch (TestedAs(type))
        {
            case Tested.String: return Atom($"cs2x_is_string({value.Text})");
            case Tested.Array: return Atom($"cs2x_is_array({value.Text})");
            case Tested.Delegate: return Atom($"cs2x_is_delegate({value.Text})");
            default:
                // What is known to be an object of a class of the program, or null, need not be asked what it is.
                return Atom($"{(IsOpaque(from) ? "cs2x_is" : "cs2x_is_object")}({value.Text}, \"{_names.TypeKey(type)}\")");
        }
    }

    private Brs AsInstance(IRAsInstance asInstance, PBlock pre)
    {
        IRType type = asInstance.Type;
        if (ReferenceEquals(type, _program.ObjectType)) return Expr(asInstance.Operand, pre);

        Brs operand = Expr(asInstance.Operand, pre);
        switch (TestedAs(type))
        {
            case Tested.String: return Atom($"cs2x_as_string({operand.Text})");
            case Tested.Array: return Atom($"cs2x_as_array({operand.Text})");
            case Tested.Delegate: return Atom($"cs2x_as_delegate({operand.Text})");
            default: return Atom($"cs2x_as({operand.Text}, \"{_names.TypeKey(type)}\")");
        }
    }
}
