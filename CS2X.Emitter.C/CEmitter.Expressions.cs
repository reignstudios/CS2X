using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

public sealed partial class CEmitter
{
    // ---------------------------------------------------------------------------------------------
    // Conventions
    //
    // Every piece of expression text is "atomic": an identifier, a literal, a call, a postfix chain
    // or something in parentheses. It can be used as an operand of any operator without more
    // parentheses.
    //
    // ValueCore(expression, effects) returns the text of an expression and appends to "effects" the
    // C expressions that must be evaluated first (assignments to temporaries, mostly). Callers either
    // write them as separate statements or join them with the comma operator (Value does that).
    // ---------------------------------------------------------------------------------------------

    private enum OperandMode
    {
        /// <summary>The operand's value is needed.</summary>
        Value,

        /// <summary>A pointer to the operand's storage is needed (by-reference argument, struct receiver).</summary>
        Address,

        /// <summary>The operand is assigned to.</summary>
        Target
    }

    private readonly struct Operand
    {
        public Operand(IRExpression expression, OperandMode mode = OperandMode.Value, bool repeatable = false, bool hoist = false)
        {
            Expression = expression;
            Mode = mode;
            Repeatable = repeatable;
            Hoist = hoist;
            RawText = null;
        }

        private Operand(string rawText)
        {
            Expression = null;
            Mode = OperandMode.Value;
            Repeatable = false;
            Hoist = false;
            RawText = rawText;
        }

        /// <summary>An operand that is already C text and needs no ordering care (a temporary).</summary>
        public static Operand Raw(string text) => new(text);

        public readonly IRExpression? Expression;
        public readonly OperandMode Mode;

        /// <summary>True when the text will be used more than once, so it must not have side effects.</summary>
        public readonly bool Repeatable;

        /// <summary>
        /// True when what the operand must do beforehand may be written as statements in front of the
        /// whole operation instead of inside its text. Only for the last operand (the value of a store).
        /// </summary>
        public readonly bool Hoist;
        public readonly string? RawText;
    }

    private static string Comma(List<string> effects, string value)
    {
        if (effects.Count == 0) return value;
        return "(" + string.Join(", ", effects.Select(Unwrap)) + ", " + value + ")";
    }

    /// <summary>
    /// Removes one pair of parentheses that encloses the whole text. A comma expression keeps its
    /// parentheses: without them it would fall apart as a call argument or the right side of "=".
    /// </summary>
    private static string Unwrap(string text)
    {
        if (text.Length < 2 || text[0] != '(' || text[^1] != ')') return text;
        int depth = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '(' || text[i] == '[') depth++;
            else if (text[i] == ']') depth--;
            else if (text[i] == ')' && --depth == 0 && i < text.Length - 1) return text;
            else if (text[i] == ',' && depth == 1) return text;
        }
        return text.Substring(1, text.Length - 2);
    }

    private string Value(IRExpression expression)
    {
        var effects = new List<string>();
        string value = ValueCore(expression, effects);
        return Comma(effects, value);
    }

    private string ValueCore(IRExpression expression, List<string> effects)
    {
        switch (expression)
        {
            case IRLiteral literal:
                return Literal(literal);

            case IRDefault defaultValue:
                return DefaultValue(defaultValue.Type);

            case IRLocalReference:
            case IRThis:
                return Place(expression, effects);

            case IRParameterReference:
            case IRArrayElement:
                return Load(expression, Place(expression, effects));

            case IRFieldAccess field:
                if (field.Instance != null && field.Instance.Type.IsValueType && !IsLValue(field.Instance))
                {
                    // A field of a struct value that has no storage, such as a call result.
                    return $"{ValueCore(field.Instance, effects)}.{_names.Field(field.Field)}";
                }
                return Load(expression, Place(expression, effects));

            case IRCall call:
                return Call(call, effects);

            case IRNewObject creation:
                return NewObject(creation, effects);

            case IRNewArray array:
                return NewArray(array, effects);

            case IRUnary unary:
                return Unary(unary, effects);

            case IRBinary binary:
                return Binary(binary, effects);

            case IRAssignment assignment:
                return Assignment(assignment, effects);

            case IRCompoundAssignment compound:
                return CompoundAssignment(compound, effects);

            case IRIncrement increment:
                {
                    if (IsVolatileFieldPlace(increment.Target)) return VolatileIncrement(increment.Target, increment.IsDecrement, increment.IsPostfix, effects);
                    string target = Place(increment.Target, effects);
                    string op = increment.IsDecrement ? "--" : "++";
                    return increment.IsPostfix ? $"({target}{op})" : $"({op}{target})";
                }

            case IRConditional conditional:
                if (conditional.Type.IsVoid)
                {
                    // Evaluated for what it does, where a statement cannot go (a for increment): C wants both sides void.
                    return $"({ValueCore(conditional.Condition, effects)} ? (void)({Unwrap(Value(conditional.WhenTrue))}) : (void)({Unwrap(Value(conditional.WhenFalse))}))";
                }
                return $"({ValueCore(conditional.Condition, effects)} ? {Value(conditional.WhenTrue)} : {Value(conditional.WhenFalse)})";

            case IRCast cast:
                return Cast(cast, effects);

            case IRIsInstance isInstance:
                return $"cs2x_is_instance({AsObject(isInstance.Operand.Type, ValueCore(isInstance.Operand, effects))}, {TypeInfo(isInstance.TargetType)})";

            case IRAsInstance asInstance:
                return $"(({CType(asInstance.Type)})cs2x_as({AsObject(asInstance.Operand.Type, ValueCore(asInstance.Operand, effects))}, {TypeInfo(asInstance.Type)}))";

            case IRDelegateCreation creation:
                return DelegateCreation(creation, effects);

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects)
                {
                    string text = ValueCore(effect, effects);
                    if (!IsIdentifier(text)) effects.Add(text);
                }
                return ValueCore(sequence.Value, effects);

            default:
                throw new CEmitException($"Expression '{expression.GetType().Name}' is not handled by the C emitter.");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Storage locations
    // ---------------------------------------------------------------------------------------------

    private static bool IsLValue(IRExpression expression)
    {
        switch (expression)
        {
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
            case IRArrayElement:
                return true;
            case IRFieldAccess field:
                return field.Instance == null || field.Instance.Type.IsReferenceType || IsLValue(field.Instance);
            case IRSequence sequence:
                return IsLValue(sequence.Value);
            default:
                return false;
        }
    }

    /// <summary>The C lvalue for a storage location. Anything that must be evaluated first goes to <paramref name="effects"/>.</summary>
    private string Place(IRExpression expression, List<string> effects)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return LocalName(local.Local);

            case IRParameterReference parameter:
                return parameter.Parameter.IsByReference ? $"(*{_fn.Scope.Parameters[parameter.Parameter]})" : ParameterText(parameter.Parameter);

            case IRThis instance:
                return instance.Type.Kind == IRTypeKind.Struct ? "(*self)" : "self";

            case IRFieldAccess field:
                return FieldPlace(field, effects);

            case IRArrayElement element:
                {
                    // C# checks the array and the index after it has evaluated both.
                    bool checkNull = NeedsNullCheck(element.Array);
                    string[] parts = Operands(new[] { ArrayOperand(element, checkNull), IndexOperand(element) }, effects, ElementChecks(checkNull));
                    return ElementText(parts[0], parts[1], checkNull);
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects)
                {
                    string text = ValueCore(effect, effects);
                    if (!IsIdentifier(text)) effects.Add(text);
                }
                return Place(sequence.Value, effects);

            default:
                throw new CEmitException($"Expression '{expression.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }
    }

    // The operands of an array element access, for Operands. With bounds checks CS2X_INDEX uses the
    // array and the index twice, so both must be repeatable. Without them the element is addressed
    // directly, as C would: the index is used once, and the array twice only when CS2X_NOT_NULL wraps
    // it. The null check of the array belongs to the null-check option, not to this one.

    private Operand ArrayOperand(IRArrayElement element, bool checkNull)
    {
        return new Operand(element.Array, OperandMode.Value, repeatable: _options.BoundsChecks || checkNull);
    }

    private Operand IndexOperand(IRArrayElement element)
    {
        return new Operand(element.Index, OperandMode.Value, repeatable: _options.BoundsChecks);
    }

    /// <summary>True when accessing an element of an array checks the array, the index or both.</summary>
    private bool ElementChecks(bool checkNull) => _options.BoundsChecks || checkNull;

    /// <summary>The C lvalue of an array element, from the text of the array and of the index.</summary>
    private string ElementText(string array, string index, bool checkNull)
    {
        if (_options.BoundsChecks) return $"{array}->items[CS2X_INDEX({array}, {index})]";
        if (checkNull) array = $"CS2X_NOT_NULL({Unwrap(array)})";
        return $"{array}->items[{Unwrap(index)}]";
    }

    private string FieldPlace(IRFieldAccess access, List<string> effects)
    {
        IRField field = access.Field;
        if (access.Instance == null)
        {
            if (NeedsStaticConstructor(field.DeclaringType, StaticUse.Field)) effects.Add(StaticConstructorTrigger(field.DeclaringType));
            return IsThreadStaticField(field) ? ThreadStaticPlace(field) : _names.StaticField(field);
        }

        IRExpression instance = access.Instance;
        string member = _names.Field(field);

        if (instance.Type.IsReferenceType)
        {
            string pointer = ValueCore(instance, effects);
            bool checkNull = NeedsNullCheck(instance);
            if (checkNull && !IRAnalysis.IsRepeatable(instance))
            {
                string temporary = NewTemporary(CType(instance.Type));
                effects.Add($"{temporary} = {Unwrap(pointer)}");
                pointer = temporary;
            }
            return ReferenceFieldText(access, pointer, checkNull);
        }

        if (instance is IRThis) return $"self->{member}";
        if (instance is IRParameterReference { Parameter.IsByReference: true } parameter) return $"{_fn.Scope.Parameters[parameter.Parameter]}->{member}";
        return $"{Place(instance, effects)}.{member}";
    }

    /// <summary>The C lvalue of a field of an object, from the text of the object reference.</summary>
    private string ReferenceFieldText(IRFieldAccess access, string pointer, bool checkNull)
    {
        if (checkNull) pointer = $"CS2X_NOT_NULL({Unwrap(pointer)})";

        // The field lives in the struct of its declaring class, reached through the nested "base" members.
        string member = _names.Field(access.Field);
        int depth = access.Instance!.Type.DepthTo(access.Field.DeclaringType);
        if (depth < 0) return $"(({CType(access.Field.DeclaringType)}){pointer})->{member}";
        return $"{pointer}->{string.Concat(Enumerable.Repeat("base.", depth))}{member}";
    }

    private string LValue(IRExpression expression)
    {
        var effects = new List<string>();
        string place = Place(expression, effects);
        return effects.Count == 0 ? place : $"(*{Comma(effects, "&" + place)})";
    }

    // A volatile field where threads are real (IsVolatileField) is read and written through
    // CS2X_VOLATILE_READ and CS2X_VOLATILE_WRITE of cs2x_threads.h. They are what C# promises of
    // such a field, which C's volatile is not: C keeps the order of volatile accesses among
    // themselves only, so a compiler may write an ordinary field after the volatile one that
    // tells another thread it has been written, or keep that ordinary field in a register past
    // the volatile read that waits for the other thread (GCC does both).

    /// <summary>True when the storage location is a volatile field of a program with real threads.</summary>
    private bool IsVolatileFieldPlace(IRExpression expression)
    {
        while (expression is IRSequence sequence) expression = sequence.Value;
        return expression is IRFieldAccess { Field: { } field } && IsVolatileField(field);
    }

    /// <summary>The C expression that reads a storage location, from its lvalue.</summary>
    private string Load(IRExpression source, string place)
    {
        if (IsVolatileFieldPlace(source)) return $"CS2X_VOLATILE_READ({CType(source.Type)}, {Unwrap(place)})";
        return _readOnce.Contains(source) ? $"CS2X_READ_ONCE({CType(source.Type)}, {Unwrap(place)})" : place;
    }

    /// <summary>
    /// The C expression that stores a value to a storage location, from its lvalue. Its value is
    /// the value stored, except for a place that is written once (below), where nothing uses it.
    /// </summary>
    private string Store(IRExpression target, string place, string value)
    {
        if (IsVolatileFieldPlace(target)) return $"CS2X_VOLATILE_WRITE({CType(target.Type)}, {Unwrap(place)}, {Unwrap(value)})";
        return _writtenOnce.Contains(target)
            ? $"CS2X_WRITE_ONCE({CType(target.Type)}, {Unwrap(place)}, {Unwrap(value)})"
            : $"({place} = {Unwrap(value)})";
    }

    // The read and the write of a compound assignment, a "++" or a "--" in its lowered form
    // (IRAssignedValue.Read and Write), which this emitter takes in a program that can start a
    // thread (NeedsWrittenValue, CEmitter.cs). In C# the place is read once and written once and
    // the value is the one that was written. The lowered form says exactly that, but a C
    // compiler need not do what ordinary accesses say: Visual C++ 14.44 makes of
    // "place = written0 = place + 1" an addition to the place where it is and then reads the sum
    // back from the place into written0, and the write of another thread lies between the two.
    // So where threads are real the two accesses are written through CS2X_READ_ONCE and
    // CS2X_WRITE_ONCE of cs2x_threads.h, accesses through a pointer to volatile, which the
    // compilers CS2X builds with make where the program says and once (see the comment there).
    // They add nothing on the processor (one move each), and C89 has them. A C# volatile field
    // is read and written through its own macros, which are volatile accesses as well. Where
    // threads are emulated one thread runs at a time and no other thread runs between the
    // read and the write, so the accesses stay ordinary.
    private readonly HashSet<IRExpression> _readOnce = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<IRExpression> _writtenOnce = new(ReferenceEqualityComparer.Instance);

    private void FindAccessesMadeOnce(IRProgram program)
    {
        if (!_threaded || !NativeThreads) return;
        foreach (IRMethod method in program.AllMethods)
        {
            foreach (IRAssignedValue value in method.AssignedValues)
            {
                if (!value.IsLowered || value.Read == null) continue;
                _readOnce.Add(value.Read);
                _writtenOnce.Add(value.Write.Target);
            }
        }
    }

    /// <summary>
    /// "field++" and its three relatives for a volatile field: a read and a write, as in C# (the
    /// two together are not atomic there either). The value is the field's before or after.
    /// </summary>
    private string VolatileIncrement(IRExpression target, bool decrement, bool postfix, List<string> effects)
    {
        string type = CType(target.Type);
        string pointer = NewTemporary(type + "*");
        string old = NewTemporary(type);
        effects.Add($"{pointer} = {Address(target, effects)}");
        effects.Add($"{old} = {Load(target, "*" + pointer)}");
        string changed = Store(target, "*" + pointer, $"(({type})({old} {(decrement ? "-" : "+")} 1))");
        if (!postfix) return changed;
        effects.Add(changed);
        return old;
    }


    /// <summary>
    /// A pointer to the storage of an expression. A value without storage is first copied to a
    /// temporary. With <paramref name="hoist"/> the preparatory effects are appended to that list;
    /// otherwise the result is self-contained.
    /// </summary>
    private string Address(IRExpression expression, List<string>? hoist = null)
    {
        if (expression is IRParameterReference { Parameter.IsByReference: true } parameter) return _fn.Scope.Parameters[parameter.Parameter];
        if (expression is IRThis { Type.Kind: IRTypeKind.Struct }) return "self";

        List<string> effects = hoist ?? new List<string>();
        string address;
        if (IsLValue(expression))
        {
            if (IsOffFrame(expression))
            {
                throw new CEmitException($"Internal error: the address of a local of '{_fn.Method.DisplayName}' that is not in the frame of the function is taken (CEmitter.Frames.cs).");
            }
            // No cast: nothing the emitter declares volatile has its address taken. A C# volatile
            // field is no C volatile member (CEmitter.Threads.cs, "volatile fields"), and a local
            // of a function with a try statement whose address is taken is not declared volatile
            // (CEmitter.Kept.cs). Using a volatile object through a plain pointer is undefined in C.
            address = "&" + Place(expression, effects);
            if (_fn.IsVolatile && IRWalk.Root(expression) is { } variable) _fn.AddressTaken.Add(variable);
        }
        else
        {
            string value = ValueCore(expression, effects);
            string temporary = NewTemporary(CType(expression.Type));
            effects.Add($"{temporary} = {Unwrap(value)}");
            address = "&" + temporary;
        }
        return hoist != null ? address : Comma(effects, address);
    }

    // ---------------------------------------------------------------------------------------------
    // Evaluation order
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Emits the operands of one operation so that they are evaluated left to right, as C# requires.
    /// C does not define the order in which the operands of a call or operator are evaluated, so an
    /// operand is copied to a temporary (in <paramref name="effects"/>, which are sequenced) whenever a
    /// later operand has side effects that it could observe or that must come after its own.
    ///
    /// Null and range checks take part in that order, because a failed check ends the evaluation and
    /// a program can see which side effects happened before it:
    ///
    ///   - A check made while an operand is evaluated (reading a field or an element, taking the
    ///     address of one for a by-reference argument or a struct receiver) comes before the side
    ///     effects of later operands and after those of earlier ones. Such an operand is never
    ///     "stable", so it is copied to a temporary when another operand has side effects.
    ///   - A check made by the operation itself comes after all of its operands in C#: storing to an
    ///     array element or to a field of an object checks when it stores, and a call checks its
    ///     receiver after the arguments are evaluated. The caller passes <paramref name="completeFirst"/>
    ///     for these, and every operand with side effects is then copied to a temporary first, so
    ///     that the C expression left over contains the check and nothing that could run before or
    ///     after it at the C compiler's choice.
    ///
    /// Operands without side effects are left in place. When two of them fail different checks in one
    /// expression (a null array on one side, an index out of range on the other), which exception is
    /// raised is therefore still the C compiler's choice.
    ///
    /// With a shadow stack and <paramref name="hold"/> the operands are those of a call, during
    /// which something can collect: an operand the function does not hold yet (HeldValue,
    /// HeldAddress) is copied to a temporary of its frame, like one that must be evaluated early.
    /// Such an operand is never one that IsStable accepts, so where it is evaluated is the same.
    /// </summary>
    private string[] Operands(IReadOnlyList<Operand> operands, List<string> effects, bool completeFirst = false, bool hold = false)
    {
        hold &= _shadow;
        int count = operands.Count;
        var result = new string[count];
        var forced = new bool[count];

        int last = -1;  // last operand with side effects
        int bound = -1; // operands before this index must not be left to C's unspecified order
        for (int i = 0; i < count; i++)
        {
            IRExpression? expression = operands[i].Expression;
            if (expression == null) continue;
            if (IRAnalysis.HasSideEffects(expression)) last = i;
            forced[i] = operands[i].Repeatable && !IRAnalysis.IsRepeatable(expression);
            if (forced[i]) bound = i;
        }
        if (last > bound) bound = last;

        bool spillLast = false;
        if (last >= 0 && last == bound)
        {
            var effect = new List<IRExpression> { operands[last].Expression! };
            for (int k = last + 1; k < count && !spillLast; k++)
            {
                if (operands[k].Expression != null && !IsStable(operands[k], effect)) spillLast = true;
            }
        }

        for (int i = 0; i < count; i++)
        {
            Operand operand = operands[i];
            if (operand.RawText != null)
            {
                result[i] = operand.RawText;
                continue;
            }

            IRExpression expression = operand.Expression!;
            bool spill = forced[i];
            if (!spill && i < bound)
            {
                var later = new List<IRExpression>();
                for (int k = i + 1; k < count; k++)
                {
                    if (operands[k].Expression != null) later.Add(operands[k].Expression!);
                }
                spill = IRAnalysis.HasSideEffects(expression) || !IsStable(operand, later);
            }
            if (!spill && i == last && i == bound) spill = spillLast;
            if (!spill && completeFirst) spill = IRAnalysis.HasSideEffects(expression);
            bool held = !hold || (operand.Mode == OperandMode.Value
                ? !IsSlotType(expression.Type) || HeldValue(expression, operands)
                : HeldAddress(expression, operands));
            if (!held) spill = true;

            // What the first operand must do beforehand may simply be done first. The same holds for
            // an operand that is copied to a temporary: every operand before it has been copied too
            // or cannot be affected, so its preparations are in order where the copy is made.
            List<string>? hoist = i == 0 || spill || operand.Hoist ? effects : null;

            switch (operand.Mode)
            {
                case OperandMode.Value:
                    {
                        int mark = _fn.Temporaries.Count;
                        string value = hoist != null ? ValueCore(expression, hoist) : Value(expression);
                        if (spill && !IsTemporarySince(value, mark) && (held || forced[i] || !IsHeldTemporary(value, mark)))
                        {
                            string temporary = NewTemporary(CType(expression.Type));
                            effects.Add($"{temporary} = {Unwrap(value)}");
                            value = temporary;
                        }
                        result[i] = value;
                        break;
                    }

                case OperandMode.Address:
                    {
                        string address = Address(expression, hoist);
                        if (spill)
                        {
                            string temporary = NewTemporary(CType(expression.Type) + "*");
                            effects.Add($"{temporary} = {address}");
                            address = temporary;
                        }
                        result[i] = address;
                        break;
                    }

                default:
                    if (spill)
                    {
                        string temporary = NewTemporary(CType(expression.Type) + "*");
                        effects.Add($"{temporary} = {Address(expression, hoist)}");
                        result[i] = $"(*{temporary})";
                    }
                    else
                    {
                        result[i] = hoist != null ? Place(expression, hoist) : LValue(expression);
                    }
                    break;
            }
        }
        return result;
    }

    /// <summary>
    /// True when the text is a temporary created after <paramref name="mark"/> temporaries existed:
    /// the result of an expression that already put its value into one (object creation, a sequence).
    /// </summary>
    private bool IsTemporarySince(string text, int mark)
    {
        for (int i = mark; i < _fn.Temporaries.Count; i++)
        {
            if (_fn.Temporaries[i].Text == text) return true;
        }
        return false;
    }

    /// <summary>
    /// True when the operand can be evaluated after the side effects of <paramref name="later"/> instead
    /// of before them without a visible difference: they cannot change what it yields, and it cannot fail.
    /// </summary>
    private bool IsStable(Operand operand, List<IRExpression> later)
    {
        if (!later.Any(IRAnalysis.HasSideEffects)) return true;
        if (operand.Mode == OperandMode.Value) return IsValueStable(operand.Expression!, later);
        return IsAddressStable(operand.Expression!, later) && !AddressChecks(operand.Expression!);
    }

    /// <summary>
    /// True when computing the address of a storage location checks something (C#: ldelema and ldflda
    /// fail on a null reference or an index out of range). Meant for locations that passed
    /// <see cref="IsAddressStable"/>, whose array, index and object are plain variables.
    /// </summary>
    private bool AddressChecks(IRExpression expression)
    {
        switch (expression)
        {
            case IRArrayElement element:
                return ElementChecks(NeedsNullCheck(element.Array));
            case IRFieldAccess { Instance: { } instance }:
                return instance.Type.IsReferenceType ? NeedsNullCheck(instance) : AddressChecks(instance);
            case IRSequence:
                return true;
            default:
                return false;
        }
    }

    /// <summary>True when the value read by the expression cannot be changed by evaluating <paramref name="later"/>.</summary>
    private static bool IsValueStable(IRExpression expression, List<IRExpression> later)
    {
        if (IRAnalysis.IsConstant(expression)) return true;
        switch (expression)
        {
            case IRLocalReference local:
                return !later.Any(other => IRWalk.Writes(other, local.Local));
            case IRParameterReference parameter:
                return !parameter.Parameter.IsByReference && !later.Any(other => IRWalk.Writes(other, parameter.Parameter));
            case IRThis instance:
                return instance.Type.Kind != IRTypeKind.Struct;
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsValueStable(cast.Operand, later);
            default:
                return false;
        }
    }

    /// <summary>True when the storage location the expression designates cannot be changed by evaluating <paramref name="later"/>.</summary>
    private static bool IsAddressStable(IRExpression expression, List<IRExpression> later)
    {
        switch (expression)
        {
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return true;
            case IRFieldAccess field:
                if (field.Instance == null) return true;
                return field.Instance.Type.IsValueType ? IsAddressStable(field.Instance, later) : IsValueStable(field.Instance, later);
            case IRArrayElement element:
                return IsValueStable(element.Array, later) && IsValueStable(element.Index, later);
            default:
                return false;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Null checks and static constructors
    // ---------------------------------------------------------------------------------------------

    private bool NeedsNullCheck(IRExpression instance)
    {
        if (!_options.NullChecks || !instance.Type.IsReferenceType) return false;
        switch (instance)
        {
            case IRThis:
            case IRNewObject:
            case IRNewArray:
            case IRDelegateCreation:
            case IRLiteral { Value: not null }:
            case IRCast { Kind: IRCastKind.Box }:
                return false;
            case IRCast { Kind: IRCastKind.Upcast } cast:
                return NeedsNullCheck(cast.Operand);
            case IRLocalReference local:
                // The closure environment of a method is created before anything else runs.
                return !(local.Local.IsTemporary && local.Local.Type.FullName.Contains("$Closure", StringComparison.Ordinal));
            default:
                return true;
        }
    }

    /// <summary>What code does with a static member of a type: reads or writes a field, calls a static method or a constructor, makes a delegate from a static method.</summary>
    private enum StaticUse
    {
        Field,
        Call,
        Delegate
    }

    /// <summary>
    /// True when code in the current method must make sure, at a use of a static member of
    /// <paramref name="type"/>, that the static constructor of the type has run.
    ///
    /// Code outside the type always asks. Code of the type itself does not: its static methods
    /// and constructors are only reached through a caller that asked. Its instance methods are
    /// the exception, in two cases (IRType.HasExplicitStaticConstructor has the rules of C#):
    ///
    ///   - The type is a value type. A value needs no constructor (default(T), an array element,
    ///     a field), so an instance method can be the first code of the type that runs at all.
    ///     With a declared static constructor the method asks on entry (OwnStaticConstructorTrigger)
    ///     and nothing in it has to; with initializers only it asks at every use.
    ///   - The program has threads and static constructor checks (StaticConstructorChecks): the
    ///     method can run on another thread while the static constructor still runs. See "Static
    ///     constructors" in CEmitter.Threads.cs for where .NET makes that thread wait.
    /// </summary>
    private bool NeedsStaticConstructor(IRType type, StaticUse use)
    {
        if (!HasStaticConstructor(type)) return false;
        IRMethod method = _fn.Method;
        if (!ReferenceEquals(type, method.DeclaringType)) return true;
        if (!method.HasThis || method.Kind == IRMethodKind.Constructor) return false;
        if (type.IsValueType) return !type.HasExplicitStaticConstructor;
        if (!StaticConstructorChecks) return false;

        // The static method a delegate is made from asks on entry.
        if (use == StaticUse.Delegate) return false;
        return use == StaticUse.Call || !type.HasExplicitStaticConstructor;
    }

    /// <summary>In a program that can start a thread the trigger is the one that waits for another thread (cs2x_threads.h).</summary>
    private string StaticConstructorTrigger(IRType type)
    {
        Safepoint();
        return $"{(_threaded ? "CS2X_CCTOR_THREADED" : "CS2X_CCTOR")}({_names.Type(type)})";
    }

    // ---------------------------------------------------------------------------------------------
    // Literals and defaults
    // ---------------------------------------------------------------------------------------------

    private string DefaultValue(IRType type)
    {
        if (type.IsReferenceType) return "NULL";
        if (type.Kind == IRTypeKind.Struct) return _names.DefaultValue(type);
        return "0";
    }

    private static long ToInt64(object value)
    {
        return value switch
        {
            char c => c,
            bool b => b ? 1 : 0,
            ulong u => unchecked((long)u),
            float f => (long)f,
            double d => (long)d,
            _ => System.Convert.ToInt64(value, CultureInfo.InvariantCulture)
        };
    }

    private static double ToDouble(object value)
    {
        return value switch
        {
            char c => c,
            bool b => b ? 1 : 0,
            float f => f,
            double d => d,
            _ => System.Convert.ToDouble(value, CultureInfo.InvariantCulture)
        };
    }

    private static string Int32Text(int value)
    {
        if (value == int.MinValue) return "(-2147483647 - 1)";
        string text = value.ToString(CultureInfo.InvariantCulture);
        return value < 0 ? "(" + text + ")" : text;
    }

    private static string RealText(double value, bool single)
    {
        if (double.IsNaN(value)) return single ? "((cs2x_single)cs2x_double_nan)" : "cs2x_double_nan";
        if (double.IsPositiveInfinity(value)) return single ? "((cs2x_single)cs2x_double_infinity)" : "cs2x_double_infinity";
        if (double.IsNegativeInfinity(value)) return single ? "((cs2x_single)-cs2x_double_infinity)" : "(-cs2x_double_infinity)";

        string text = single
            ? ((float)value).ToString("R", CultureInfo.InvariantCulture)
            : value.ToString("R", CultureInfo.InvariantCulture);
        if (text.IndexOfAny(new[] { '.', 'E', 'e' }) < 0) text += ".0";
        if (single) text += "f";
        return text[0] == '-' ? "(" + text + ")" : text;
    }

    private string Literal(IRLiteral literal)
    {
        object? value = literal.Value;
        IRType type = literal.Type;
        if (value == null) return type.IsScalar ? "0" : DefaultValue(type);
        if (value is string text) return StringLiteral(text);

        switch (type.ScalarPrimitive)
        {
            case IRPrimitive.Boolean:
                return ToInt64(value) != 0 ? "1" : "0";
            case IRPrimitive.Single:
                return RealText((float)ToDouble(value), single: true);
            case IRPrimitive.Double:
                return RealText(ToDouble(value), single: false);
            case IRPrimitive.SByte:
                return Int32Text(unchecked((sbyte)ToInt64(value)));
            case IRPrimitive.Byte:
                return Int32Text(unchecked((byte)ToInt64(value)));
            case IRPrimitive.Int16:
                return Int32Text(unchecked((short)ToInt64(value)));
            case IRPrimitive.UInt16:
            case IRPrimitive.Char:
                return Int32Text(unchecked((ushort)ToInt64(value)));
            case IRPrimitive.Int32:
                return Int32Text(unchecked((int)ToInt64(value)));
            case IRPrimitive.UInt32:
                return unchecked((uint)ToInt64(value)).ToString(CultureInfo.InvariantCulture) + "u";
            case IRPrimitive.UInt64:
            case IRPrimitive.UIntPtr:
                {
                    ulong number = unchecked((ulong)ToInt64(value));
                    string cType = PrimitiveName(type.ScalarPrimitive);
                    if (number <= uint.MaxValue) return $"(({cType}){number.ToString(CultureInfo.InvariantCulture)}u)";
                    string wide = $"CS2X_UINT64(0x{(uint)(number >> 32):X8}ul, 0x{(uint)number:X8}ul)";
                    return type.ScalarPrimitive == IRPrimitive.UInt64 ? wide : $"(({cType}){wide})";
                }
            default:
                {
                    long number = ToInt64(value);
                    string cType = PrimitiveName(type.ScalarPrimitive == IRPrimitive.None ? IRPrimitive.Int64 : type.ScalarPrimitive);
                    if (number >= int.MinValue && number <= int.MaxValue) return $"(({cType}){Int32Text((int)number)})";
                    ulong bits = unchecked((ulong)number);
                    string wide = $"CS2X_INT64(0x{(uint)(bits >> 32):X8}ul, 0x{(uint)bits:X8}ul)";
                    return type.ScalarPrimitive == IRPrimitive.Int64 ? wide : $"(({cType}){wide})";
                }
        }
    }

    private string AsObject(IRType type, string text)
    {
        return type.IsReferenceType && CType(type) == "cs2x_object*" ? text : $"((cs2x_object*){text})";
    }

    // ---------------------------------------------------------------------------------------------
    // Calls and object creation
    // ---------------------------------------------------------------------------------------------

    private string Call(IRCall call, List<string> effects)
    {
        IRMethod method = call.Method;
        bool hasReceiver = call.Instance != null && method.HasThis;
        return CallText(method, hasReceiver ? call.Instance : null, null, call.Arguments, call.IsVirtual, call.Type, effects);
    }

    /// <summary>
    /// Emits a call. The receiver is either an expression or, for a freshly created object, text
    /// (<paramref name="rawReceiver"/>) that needs no checks.
    /// </summary>
    private string CallText(
        IRMethod method,
        IRExpression? receiver,
        string? rawReceiver,
        IReadOnlyList<IRExpression> arguments,
        bool isVirtual,
        IRType resultType,
        List<string> effects)
    {
        IRMethod target = BindCall(method, receiver?.Type, isVirtual, out bool dispatch);

        if ((target.IsStatic || target.Kind == IRMethodKind.Constructor) && !target.IsExtern && NeedsStaticConstructor(target.DeclaringType, StaticUse.Call))
        {
            effects.Add(StaticConstructorTrigger(target.DeclaringType));
        }

        bool receiverIsReference = receiver != null && receiver.Type.IsReferenceType;
        bool checkNull = receiverIsReference && NeedsNullCheck(receiver!);
        var operands = new List<Operand>();
        if (receiver != null)
        {
            OperandMode mode = target.DeclaringType.Kind == IRTypeKind.Struct ? OperandMode.Address : OperandMode.Value;
            operands.Add(new Operand(receiver, mode, repeatable: receiverIsReference && (dispatch || checkNull)));
        }
        else if (rawReceiver != null)
        {
            operands.Add(Operand.Raw(rawReceiver));
        }

        int firstArgument = operands.Count;
        for (int i = 0; i < arguments.Count; i++)
        {
            bool byReference = i < target.Parameters.Count && target.Parameters[i].IsByReference;
            operands.Add(new Operand(arguments[i], byReference ? OperandMode.Address : OperandMode.Value));
        }

        // C# checks the receiver of a call after it has evaluated the arguments (callvirt), so a null
        // receiver does not keep their side effects from happening.
        // With real threads a method of Interlocked or Volatile is the atomic operation it names,
        // not its C# body (IRMethod.AtomicName; "Atomic operations" in cs2x_threads.h).
        bool atomic = IsAtomicOperation(target);
        if (!atomic) Safepoint();
        string[] texts = Operands(operands, effects, completeFirst: checkNull, hold: !atomic);
        var parts = new List<string>();

        string function = target.IsExtern ? target.NativeName ?? "cs2x_missing_native" : atomic ? target.AtomicName! : _names.Method(target);

        if (firstArgument == 1)
        {
            string self = texts[0];
            if (receiverIsReference)
            {
                string selfType = SelfCType(target);
                if (dispatch)
                {
                    string checkedSelf = checkNull ? $"CS2X_NOT_NULL({Unwrap(self)})" : self;
                    function = VirtualFunction(target, checkedSelf);
                }
                else if (checkNull)
                {
                    self = $"CS2X_NOT_NULL({Unwrap(self)})";
                }
                if (CType(receiver!.Type) != selfType) self = $"(({selfType}){self})";
            }
            parts.Add(self);
        }

        for (int i = 0; i < arguments.Count; i++)
        {
            string text = texts[firstArgument + i];
            IRParameter? parameter = i < target.Parameters.Count ? target.Parameters[i] : null;
            if (parameter != null && !parameter.IsByReference && parameter.Type.IsReferenceType && arguments[i] is not IRLiteral { Value: null })
            {
                string expected = target.IsExtern ? NativeCType(parameter.Type) : CType(parameter.Type);
                if (CType(arguments[i].Type) != expected) text = $"(({expected}){text})";
            }
            parts.Add(Unwrap(text));
        }

        string result = $"{function}({string.Join(", ", parts)})";
        if (target.IsExtern && resultType.IsReferenceType)
        {
            string native = NativeCType(target.IsNativeFactory ? target.DeclaringType : target.ReturnType);
            if (native != CType(resultType)) result = $"(({CType(resultType)}){result})";
        }
        else if (atomic && resultType.IsReferenceType)
        {
            // The operations on references take and return void*.
            result = $"(({CType(resultType)}){result})";
        }
        return result;
    }

    /// <summary>True when calls of the method are written as the atomic operation it names: only where threads are real.</summary>
    private bool IsAtomicOperation(IRMethod method) => NativeThreads && method.AtomicName != null && !method.IsExtern;

    /// <summary>
    /// The method a call on a receiver of a static type runs, and whether it must be looked up in
    /// the object's virtual table (<paramref name="dispatch"/>). The implementation is known at
    /// compile time when the call is not virtual, and also when the receiver's class is sealed.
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

    /// <summary>
    /// The function a virtual call binds to: the object's type record is the head of its virtual
    /// table, so it is cast to the table struct of the class that introduced the slot.
    /// </summary>
    private string VirtualFunction(IRMethod method, string receiver)
    {
        IRMethod slotMethod = method.SlotMethod ?? method;
        IRType owner = method.SlotDeclaringType ?? method.DeclaringType;
        return $"((const struct {_names.VTableStruct(owner)}*)((const cs2x_object*){receiver})->type)->{SlotName(slotMethod)}";
    }

    private string NewObject(IRNewObject creation, List<string> effects)
    {
        IRType type = creation.Type;
        if (type.IsValueType)
        {
            if (creation.Constructor == null) return DefaultValue(type);

            // A struct constructor runs on a zeroed temporary.
            string value = NewTemporary(CType(type));
            effects.Add($"{value} = {DefaultValue(type)}");
            string receiver = type.Kind == IRTypeKind.Struct ? "&" + value : value;
            effects.Add(CallText(creation.Constructor, null, receiver, creation.Arguments, false, creation.Constructor.ReturnType, effects));
            return value;
        }

        string cType = CType(type);
        string instance = NewTemporary(cType);
        Safepoint();
        effects.Add($"{instance} = ({cType})cs2x_object_new({TypeInfo(type)})");
        if (creation.Constructor != null)
        {
            effects.Add(CallText(creation.Constructor, null, instance, creation.Arguments, false, creation.Constructor.ReturnType, effects));
        }
        return instance;
    }

    private string NewArray(IRNewArray array, List<string> effects)
    {
        string cType = CType(array.Type);
        Safepoint();
        string allocation = $"(({cType})cs2x_array_new({TypeInfo(array.Type)}, {Unwrap(ValueCore(array.Length, effects))}))";
        if (array.Elements == null || array.Elements.Count == 0) return allocation;

        string instance = NewTemporary(cType);
        effects.Add($"{instance} = {Unwrap(allocation)}");
        for (int i = 0; i < array.Elements.Count; i++)
        {
            string value = ValueCore(array.Elements[i], effects);
            effects.Add($"{instance}->items[{i}] = {Unwrap(value)}");
        }
        return instance;
    }

    private string DelegateCreation(IRDelegateCreation creation, List<string> effects)
    {
        IRMethod method = creation.Method;
        string function = method.IsExtern ? method.NativeName ?? "cs2x_missing_native" : _names.Method(method);
        string target = "NULL";

        if (creation.Target == null)
        {
            // The method may run long after this point, from anywhere, so its statics are set up now.
            if (NeedsStaticConstructor(method.DeclaringType, StaticUse.Delegate)) effects.Add(StaticConstructorTrigger(method.DeclaringType));
        }
        else
        {
            bool checkNull = NeedsNullCheck(creation.Target);
            bool dispatch = creation.IsVirtual && method.VirtualSlot >= 0;
            string[] texts = Operands(new[] { new Operand(creation.Target, OperandMode.Value, repeatable: checkNull || dispatch) }, effects, hold: true);
            string instance = checkNull ? $"CS2X_NOT_NULL({Unwrap(texts[0])})" : texts[0];
            if (dispatch) function = VirtualFunction(method, instance);
            target = AsObject(creation.Target.Type, instance);
        }

        Safepoint();
        return $"(({CType(creation.Type)})cs2x_delegate_new({TypeInfo(creation.Type)}, {target}, (cs2x_function){function}))";
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions
    // ---------------------------------------------------------------------------------------------

    private string Cast(IRCast cast, List<string> effects)
    {
        IRExpression operand = cast.Operand;
        string cType = CType(cast.Type);
        switch (cast.Kind)
        {
            case IRCastKind.Numeric:
                {
                    string value = ValueCore(operand, effects);
                    return CType(operand.Type) == cType ? value : $"(({cType}){value})";
                }

            case IRCastKind.Upcast:
                {
                    string value = ValueCore(operand, effects);
                    if (operand is IRLiteral { Value: null } || CType(operand.Type) == cType) return value;
                    return $"(({cType}){value})";
                }

            case IRCastKind.Downcast:
                {
                    // Without cast checks this is a C pointer cast: a wrong cast is undefined behaviour.
                    string value = ValueCore(operand, effects);
                    if (!_options.CastChecks) return CType(operand.Type) == cType ? value : $"(({cType}){value})";
                    return $"(({cType})cs2x_cast({AsObject(operand.Type, value)}, {TypeInfo(cast.Type)}))";
                }

            case IRCastKind.Box:
                {
                    Safepoint();
                    string address;
                    if (_shadow && IsLValue(operand) && !HeldAddress(operand, Array.Empty<Operand>()))
                    {
                        // The value is in an object nothing holds while the box is allocated: a copy is boxed.
                        string copy = NewTemporary(CType(operand.Type));
                        effects.Add($"{copy} = {Unwrap(ValueCore(operand, effects))}");
                        address = "&" + copy;
                    }
                    else
                    {
                        address = Address(operand, effects);
                    }
                    string boxed = $"cs2x_box({TypeInfo(operand.Type)}, {address})";
                    return cType == "cs2x_object*" ? boxed : $"(({cType}){boxed})";
                }

            case IRCastKind.Unbox:
                {
                    // cs2x_unbox makes the null check and the type check that the build has enabled;
                    // with neither, the value is read straight out of the box.
                    string value = ValueCore(operand, effects);
                    string unbox = _options.CastChecks || NeedsNullCheck(operand) ? "cs2x_unbox" : "CS2X_BOX_VALUE";
                    return $"(*({cType}*){unbox}({AsObject(operand.Type, value)}, {TypeInfo(cast.Type)}))";
                }

            default:
                throw new CEmitException($"Cast kind '{cast.Kind}' is not handled by the C emitter.");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Operators
    // ---------------------------------------------------------------------------------------------

    private static bool IsSmall(IRType type)
    {
        return type.ScalarPrimitive is IRPrimitive.SByte or IRPrimitive.Byte or IRPrimitive.Int16 or IRPrimitive.UInt16 or IRPrimitive.Char;
    }

    /// <summary>C computes in int; a result whose C# type is narrower is cut back to it.</summary>
    private string Narrow(IRType type, string text) => IsSmall(type) ? $"(({CType(type)}){text})" : text;

    private string Unary(IRUnary unary, List<string> effects)
    {
        string operand = ValueCore(unary.Operand, effects);
        switch (unary.Operator)
        {
            case IRUnaryOperator.Negate:
                return Narrow(unary.Type, $"(-{operand})");
            case IRUnaryOperator.LogicalNot:
                return $"(!{operand})";
            case IRUnaryOperator.BitwiseNot:
                return Narrow(unary.Type, $"(~{operand})");
            default:
                return operand;
        }
    }

    private string Binary(IRBinary binary, List<string> effects)
    {
        if (binary.Operator is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr)
        {
            // && and || sequence their operands themselves.
            string op = binary.Operator == IRBinaryOperator.LogicalAnd ? "&&" : "||";
            return $"({ValueCore(binary.Left, effects)} {op} {Value(binary.Right)})";
        }

        string[] texts = Operands(new[] { new Operand(binary.Left), new Operand(binary.Right) }, effects);
        return BinaryText(binary.Operator, binary.Type, binary.Left.Type, binary.Right.Type, texts[0], texts[1], binary.Right);
    }

    /// <summary>
    /// A binary operation on C text. <paramref name="type"/> is the type the operation computes in for
    /// arithmetic, and the result type.
    /// </summary>
    private string BinaryText(IRBinaryOperator op, IRType type, IRType leftType, IRType rightType, string left, string right, IRExpression? rightExpression)
    {
        switch (op)
        {
            case IRBinaryOperator.Add:
                return Narrow(type, $"({left} + {right})");
            case IRBinaryOperator.Subtract:
                return Narrow(type, $"({left} - {right})");
            case IRBinaryOperator.Multiply:
                return Narrow(type, $"({left} * {right})");
            case IRBinaryOperator.BitwiseAnd:
                return Narrow(type, $"({left} & {right})");
            case IRBinaryOperator.BitwiseOr:
                return Narrow(type, $"({left} | {right})");
            case IRBinaryOperator.ExclusiveOr:
                return Narrow(type, $"({left} ^ {right})");

            case IRBinaryOperator.Divide:
            case IRBinaryOperator.Remainder:
                {
                    bool divide = op == IRBinaryOperator.Divide;
                    if (type.IsFloatingPoint)
                    {
                        if (divide) return $"({left} / {right})";
                        string remainder = $"cs2x_double_remainder({Unwrap(left)}, {Unwrap(right)})";
                        return type.ScalarPrimitive == IRPrimitive.Single ? $"((cs2x_single){remainder})" : remainder;
                    }

                    // Without arithmetic checks the C operators are used: dividing by zero and dividing
                    // the smallest integer by -1 are then undefined behaviour. (C89 leaves the rounding
                    // of a negative quotient to the implementation; every supported compiler truncates
                    // towards zero, as C# and C99 do.)
                    // A constant divisor other than 0 and -1 cannot fail, so plain C division is exact.
                    if (!_options.ArithmeticChecks
                        || (rightExpression is IRLiteral { Value: not null } divisor && ToInt64(divisor.Value) is not (0 or -1)))
                    {
                        return Narrow(type, $"({left} {(divide ? "/" : "%")} {right})");
                    }

                    string kind = type.ScalarPrimitive switch
                    {
                        IRPrimitive.UInt32 => "uint32",
                        IRPrimitive.Int64 or IRPrimitive.IntPtr => "int64",
                        IRPrimitive.UInt64 or IRPrimitive.UIntPtr => "uint64",
                        _ => "int32"
                    };
                    return Narrow(type, $"cs2x_{kind}_{(divide ? "divide" : "remainder")}({Unwrap(left)}, {Unwrap(right)})");
                }

            case IRBinaryOperator.ShiftLeft:
            case IRBinaryOperator.ShiftRight:
                {
                    // C# masks the shift count to the width of the left operand; C leaves larger counts undefined.
                    bool wide = leftType.ScalarPrimitive is IRPrimitive.Int64 or IRPrimitive.UInt64;
                    int mask = wide ? 63 : 31;
                    string count = rightExpression is IRLiteral { Value: not null } literal
                        ? (ToInt64(literal.Value) & mask).ToString(CultureInfo.InvariantCulture)
                        : $"({right} & {mask})";

                    if (op == IRBinaryOperator.ShiftRight) return Narrow(type, $"({left} >> {count})");

                    // Shifting a negative value left is undefined in C, so the shift is done on the unsigned type.
                    string? unsigned = leftType.ScalarPrimitive switch
                    {
                        IRPrimitive.Int64 => "cs2x_uint64",
                        IRPrimitive.UInt32 or IRPrimitive.UInt64 => null,
                        _ => "cs2x_uint32"
                    };
                    if (unsigned == null) return $"({left} << {count})";
                    return Narrow(type, $"(({CType(type)})(({unsigned}){left} << {count}))");
                }

            default:
                {
                    string symbol = op switch
                    {
                        IRBinaryOperator.Equal => "==",
                        IRBinaryOperator.NotEqual => "!=",
                        IRBinaryOperator.LessThan => "<",
                        IRBinaryOperator.LessThanOrEqual => "<=",
                        IRBinaryOperator.GreaterThan => ">",
                        IRBinaryOperator.GreaterThanOrEqual => ">=",
                        _ => throw new CEmitException($"Operator '{op}' is not handled by the C emitter.")
                    };

                    // Pointers to different struct types cannot be compared directly in C.
                    if (leftType.IsReferenceType && rightType.IsReferenceType && CType(leftType) != CType(rightType)
                        && left != "NULL" && right != "NULL")
                    {
                        return $"((void*){left} {symbol} (void*){right})";
                    }
                    return $"({left} {symbol} {right})";
                }
        }
    }

    private string Assignment(IRAssignment assignment, List<string> effects)
    {
        IRExpression target = assignment.Target;
        IRExpression value = assignment.Value;
        var later = new List<IRExpression> { value };

        // Storing to an array element or to a field of an object: C# evaluates the array and the index
        // (or the object), then the value, and only then checks and stores (stelem, stfld). So a value
        // with side effects is complete before the checked store is written. The same is done when the
        // value itself stores to an element or a field, which could be this one: C must not modify an
        // object twice in one expression.
        if (target is IRArrayElement element)
        {
            bool checkNull = NeedsNullCheck(element.Array);
            string[] parts = Operands(
                new[] { ArrayOperand(element, checkNull), IndexOperand(element), new Operand(value, hoist: true) },
                effects,
                ElementChecks(checkNull) || StoresInto(value, target));
            return Store(target, ElementText(parts[0], parts[1], checkNull), parts[2]);
        }

        if (target is IRFieldAccess { Instance: { Type.IsReferenceType: true } instance } access)
        {
            bool checkNull = NeedsNullCheck(instance);
            string[] parts = Operands(
                new[] { new Operand(instance, OperandMode.Value, repeatable: checkNull), new Operand(value, hoist: true) },
                effects,
                checkNull || StoresInto(value, target));
            return Store(target, ReferenceFieldText(access, parts[0], checkNull), parts[1]);
        }

        // What is left are variables, static fields and fields of structs. Nothing is checked when
        // they are stored to, but reaching a struct inside an array element or an object is (see
        // AddressChecks), and that check comes before the value in C#.

        // "x = ... x = 1 ..." modifies x twice without a sequence point in C: go through a temporary.
        if (IRWalk.Root(target) is { } variable && IRWalk.Writes(value, variable))
        {
            string temporary = NewTemporary(CType(value.Type));
            effects.Add($"{temporary} = {Unwrap(ValueCore(value, effects))}");
            return Store(target, Place(target, effects), temporary);
        }

        bool isStatic = target is IRFieldAccess { Instance: null };
        bool checkedFirst = IRAnalysis.HasSideEffects(value) && AddressChecks(target);
        bool storesInside = StoresInto(value, target);
        if (!storesInside && (isStatic || (!IRAnalysis.HasSideEffects(target) && IsAddressStable(target, later) && !checkedFirst)))
        {
            // The target is not affected by evaluating the value, so the value's own preparations may
            // simply run before the assignment.
            string place = Place(target, effects);
            string text = ValueCore(value, effects);
            return Store(target, place, text);
        }

        string[] texts = Operands(new[] { new Operand(target, OperandMode.Target), new Operand(value) }, effects, storesInside);
        return Store(target, texts[0], texts[1]);
    }

    /// <summary>
    /// True when evaluating the expression stores, in place (not inside a function it calls), to
    /// storage that may be the same as <paramref name="target"/>: "a[i] = a[j]++" with i equal to j.
    /// C# defines the result; in C the two stores must not be part of one expression.
    /// </summary>
    private static bool StoresInto(IRExpression expression, IRExpression target)
    {
        foreach (IRExpression part in IRWalk.DescendantsAndSelf(expression))
        {
            IRExpression? stored = part switch
            {
                IRAssignment assignment => assignment.Target,
                IRCompoundAssignment compound => compound.Target,
                IRIncrement increment => increment.Target,
                _ => null
            };
            if (stored != null && MayBeSameStorage(stored, target)) return true;
        }
        return false;
    }

    /// <summary>
    /// A coarse answer that errs on the side of "yes". Variables are left out: IRWalk.Writes covers them.
    /// Otherwise two locations can only be the same when both are the same static field, the same
    /// field of some object, or elements of arrays of the same type; what is reached through a
    /// by-reference parameter can be any of those.
    /// </summary>
    private static bool MayBeSameStorage(IRExpression first, IRExpression second)
    {
        object? a = StorageKey(first);
        object? b = StorageKey(second);
        if (a is IRLocal or IRParameter || b is IRLocal or IRParameter) return false;
        if (a == null || b == null) return true;
        return ReferenceEquals(a, b);
    }

    /// <summary>
    /// What a storage location belongs to, looking through fields of structs: the variable, the
    /// static or instance field, or the element type of the array. Null when it is reached through
    /// a pointer whose target is not known (a by-reference parameter, "this" of a struct).
    /// </summary>
    private static object? StorageKey(IRExpression expression)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return local.Local;
            case IRParameterReference parameter:
                return parameter.Parameter.IsByReference ? null : parameter.Parameter;
            case IRArrayElement element:
                return element.Type;
            case IRFieldAccess field:
                if (field.Instance == null || field.Instance.Type.IsReferenceType) return field.Field;
                return StorageKey(field.Instance);
            case IRSequence sequence:
                return StorageKey(sequence.Value);
            default:
                return null;
        }
    }

    private string CompoundAssignment(IRCompoundAssignment compound, List<string> effects)
    {
        IRExpression target = compound.Target;
        IRExpression value = compound.Value;
        IRType targetType = target.Type;
        IRBinaryOperator op = compound.Operator;
        bool isShift = op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;

        // The operation is computed in the type of the (already converted) right operand, then converted back.
        IRType operationType = value.Type.IsScalar && targetType.IsScalar && !isShift ? value.Type : targetType;
        string targetC = CType(targetType);
        string operationC = CType(operationType);

        string Combine(string current, string right)
        {
            if (operationC != targetC) current = $"(({operationC}){current})";
            string combined = BinaryText(op, operationType, operationType, value.Type, current, right, value);
            return operationC != targetC ? $"(({targetC}){combined})" : combined;
        }

        var later = new List<IRExpression> { value };
        object? root = IRWalk.Root(target);
        bool simple = IRAnalysis.IsRepeatable(target)
            && (!IRAnalysis.HasSideEffects(value) || (target is IRLocalReference or IRParameterReference && root != null && !IRWalk.Writes(value, root) && IsAddressStable(target, later)));

        if (simple)
        {
            string place = Place(target, effects);
            string right = Value(value);
            bool direct = operationC == targetC
                && op is IRBinaryOperator.Add or IRBinaryOperator.Subtract or IRBinaryOperator.Multiply
                    or IRBinaryOperator.BitwiseAnd or IRBinaryOperator.BitwiseOr or IRBinaryOperator.ExclusiveOr
                && !IsSmall(targetType);
            if (direct && !IsVolatileFieldPlace(target))
            {
                string symbol = op switch
                {
                    IRBinaryOperator.Add => "+=",
                    IRBinaryOperator.Subtract => "-=",
                    IRBinaryOperator.Multiply => "*=",
                    IRBinaryOperator.BitwiseAnd => "&=",
                    IRBinaryOperator.BitwiseOr => "|=",
                    _ => "^="
                };
                return $"({place} {symbol} {Unwrap(right)})";
            }
            return Store(target, place, Combine(Load(target, place), right));
        }

        // General case: fix the storage location, read it, then evaluate the right operand (C# order).
        string pointer = NewTemporary(targetC + "*");
        string old = NewTemporary(targetC);
        effects.Add($"{pointer} = {Address(target, effects)}");
        effects.Add($"{old} = {Load(target, "*" + pointer)}");
        string rightText = ValueCore(value, effects);
        string result = Combine(old, rightText);
        if (IRAnalysis.HasSideEffects(value))
        {
            // The right operand may itself write the target ("k += k++"); storing through the pointer in
            // the same expression would modify the target twice without a sequence point.
            string combined = NewTemporary(targetC);
            effects.Add($"{combined} = {Unwrap(result)}");
            result = combined;
        }
        return Store(target, "*" + pointer, result);
    }
}
