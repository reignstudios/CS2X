using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

// Expressions.
//
// Every expression is written as text that can stand as an operand anywhere: a name, a
// literal, a call, a member, or something in parentheses. Unwrap takes the parentheses off
// where the text stands alone (an argument, the right side of "=", a statement).
//
// Evaluation order. Java evaluates operands from left to right, as C# does, so an expression
// is written where it is used. What Java has no expression for is a statement: the effects of
// an IR sequence, a call that is followed by something (a variable passed by reference is
// written back). Such statements go to the list "pre" of the caller, which writes them before
// the statement the expression is in. That is only right while nothing that can be seen is
// evaluated before the expression in that statement, so "pre" is handed on only to an operand
// that comes first, or that only locals come before (Sequencer). Any other operand gets a
// list of its own, and what is in it is written with the operand:
//
//     (switch (0) { default -> { statement; statement; yield (T) value; } })
//
// which is an expression of Java (a switch with a result) that runs the statements and then
// has the value. It is rare, and the Java compiler makes plain code of it.
//
// Structs. A struct is an object in Java that nothing shares: a variable, a field and an
// array element each own one, and the object of a field or an element is never replaced.
//
//   - Reading a struct gives the object it is in.
//   - Storing writes the fields into the object of the place: "place.$set(value)".
//   - What is kept by something else is a new object, unless the value is one that nothing
//     else has (the result of a call, "new S(...)"): an argument passed by value, a boxed
//     value, an element of a new array (Own).
//   - A local that is only ever assigned new values takes the object of each instead of
//     copying it; it has no object before (JavaEmitter.Statements.cs, Analyze).
//   - Passed by reference (ref, out, in, and "this" of its methods) it is the object itself.
public sealed partial class JavaEmitter
{
    /// <summary>True when the text the last call of <see cref="Expr"/> gave is an expression Java accepts as a statement: an assignment, ++ or --, a call.</summary>
    private bool _statement;

    // ---------------------------------------------------------------------------------------------
    // Text
    // ---------------------------------------------------------------------------------------------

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
                // A string or a character: what is in it is no parenthesis.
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

    private static string Unwrap(string text) => IsWrapped(text) ? text.Substring(1, text.Length - 2) : text;

    private static bool IsName(string text)
    {
        if (text.Length == 0 || char.IsAsciiDigit(text[0])) return false;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_' || c == '$')) return false;
        }
        return true;
    }

    private static IRExpression StripSequences(IRExpression expression)
    {
        while (expression is IRSequence sequence) expression = sequence.Value;
        return expression;
    }

    /// <summary>
    /// A value with the statements that have to run before it, as one expression. The result
    /// is written as a cast: after "yield" Java takes some texts for something else ("-1", a
    /// name in parentheses), and never a cast.
    /// </summary>
    private static string Wrap(List<string> before, string value, string javaType)
    {
        if (before.Count == 0) return value;
        return $"(switch (0) {{ default -> {{ {string.Join(" ", before)} yield ({javaType}) {value}; }} }})";
    }

    /// <summary>An expression that needs nothing written before the statement it is in.</summary>
    private string Val(IRExpression expression)
    {
        var before = new List<string>();
        string text = Expr(expression, before);
        return Wrap(before, text, JType(expression.Type));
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
            case IRLiteral:
            case IRThis:
                return true;
            case IRDefault:
                return earlier.Type.Kind != IRTypeKind.Struct;
            case IRLocalReference local:
                return !_fn.Held.Contains(local.Local) && !IRWalk.Writes(later, local.Local);
            case IRParameterReference reference:
                return !reference.Parameter.IsByReference && !_fn.Held.Contains(reference.Parameter) && !IRWalk.Writes(later, reference.Parameter);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsHoistSafe(cast.Operand, later);
            default:
                return false;
        }
    }

    /// <summary>The operands of one expression, in the order they are evaluated.</summary>
    private sealed class Sequencer
    {
        private readonly JavaEmitter _owner;
        private readonly List<string> _pre;
        private readonly List<IRExpression> _earlier = new();
        private bool _blocked;

        public Sequencer(JavaEmitter owner, List<string> pre)
        {
            _owner = owner;
            _pre = pre;
        }

        /// <summary>Something that can be seen is evaluated before the operands that follow: nothing of theirs may run earlier.</summary>
        public void Block() => _blocked = true;

        /// <summary>An operand that was written without <see cref="Add(IRExpression, Func{IRExpression, List{string}, string})"/>.</summary>
        public void Note(IRExpression earlier) => _earlier.Add(earlier);

        public string Add(IRExpression expression, Func<IRExpression, List<string>, string> emit)
        {
            return Add(expression, emit, null);
        }

        /// <param name="javaType">The Java type of the text <paramref name="emit"/> gives, when it is not the one of the expression.</param>
        public string Add(IRExpression expression, Func<IRExpression, List<string>, string> emit, string? javaType)
        {
            string text;
            if (!_blocked && _earlier.TrueForAll(earlier => _owner.IsHoistSafe(earlier, expression)))
            {
                text = emit(expression, _pre);
            }
            else
            {
                var own = new List<string>();
                text = emit(expression, own);
                text = Wrap(own, text, javaType ?? _owner.JType(expression.Type));
            }
            _earlier.Add(expression);
            return text;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Values
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The Java expression for the value of an IR expression. Statements that have to run
    /// before it go to <paramref name="pre"/>: the caller writes them before the statement the
    /// expression is in, and passes a list only where that keeps the order (see above).
    /// </summary>
    private string Expr(IRExpression expression, List<string> pre)
    {
        string text = ExprCore(expression, pre, out bool statement);
        _statement = statement;
        return text;
    }

    private string ExprCore(IRExpression expression, List<string> pre, out bool statement)
    {
        statement = false;
        switch (expression)
        {
            case IRLiteral literal:
                return Literal(literal);

            case IRDefault defaultValue:
                return DefaultValue(defaultValue.Type);

            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
            case IRFieldAccess:
            case IRArrayElement:
                return Read(expression, pre);

            case IRCall call:
                return Call(call, pre, out statement);

            case IRNewObject creation:
                return NewObject(creation, pre, out statement);

            case IRNewArray array:
                return NewArray(array, pre);

            case IRUnary unary:
                return UnaryText(unary.Operator, unary.Type, unary.Operand.Type, Expr(unary.Operand, pre));

            case IRBinary binary:
                return Binary(binary, pre);

            case IRAssignment assignment:
                return Assignment(assignment, pre, used: true, out statement);

            case IRCompoundAssignment compound:
                return CompoundAssignment(compound, pre, out statement);

            case IRIncrement increment:
                return Increment(increment, pre, out statement);

            case IRConditional conditional:
                {
                    // Only one of the two is evaluated: neither may write anything before the statement.
                    string condition = Expr(conditional.Condition, pre);
                    return $"({condition} ? {Val(conditional.WhenTrue)} : {Val(conditional.WhenFalse)})";
                }

            case IRCast cast:
                return Cast(cast, pre);

            case IRIsInstance isInstance:
                return TypeTest(Expr(isInstance.Operand, pre), isInstance.TargetType);

            case IRAsInstance asInstance:
                return AsInstance(asInstance, pre);

            case IRDelegateCreation creation:
                return DelegateCreation(creation, pre);

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effects(effect, pre);
                return ExprCore(sequence.Value, pre, out statement);

            default:
                throw new JavaEmitException($"Expression '{expression.GetType().Name}' is not handled by the Java emitter.");
        }
    }

    /// <summary>
    /// Writes an expression that is evaluated for what it does, not for its value, as
    /// statements. Java accepts only an assignment, ++, -- and a call as a statement; anything
    /// else is handed to a method of the runtime that does nothing with it.
    /// </summary>
    private void Effects(IRExpression expression, List<string> statements)
    {
        switch (expression)
        {
            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effects(effect, statements);
                Effects(sequence.Value, statements);
                return;

            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return;

            case IRConditional { Type.IsVoid: true } conditional:
                {
                    // A conditional that is evaluated for what it does ("?." or "??=" as a statement) is an if statement.
                    string condition = Unwrap(Expr(conditional.Condition, statements));
                    var whenTrue = new List<string>();
                    var whenFalse = new List<string>();
                    Effects(conditional.WhenTrue, whenTrue);
                    Effects(conditional.WhenFalse, whenFalse);
                    string text = $"if ({condition}) {{ {string.Join(" ", whenTrue)} }}";
                    if (whenFalse.Count > 0) text += $" else {{ {string.Join(" ", whenFalse)} }}";
                    statements.Add(text);
                    return;
                }

            default:
                {
                    bool statement;
                    string text = expression is IRAssignment assignment
                        ? Assignment(assignment, statements, used: false, out statement)
                        : ExprCore(expression, statements, out statement);
                    if (text.Length == 0 || IsName(text)) return;
                    statements.Add(statement ? Unwrap(text) + ";" : $"{Runtime}.Discard.of({Unwrap(text)});");
                    return;
                }
        }
    }

    private string Binary(IRBinary binary, List<string> pre)
    {
        IRBinaryOperator op = binary.Operator;
        if (op is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr)
        {
            // The right operand is only evaluated when the left one says so.
            return $"({Expr(binary.Left, pre)} {Symbol(op)} {Val(binary.Right)})";
        }

        var sequence = new Sequencer(this, pre);
        string left = sequence.Add(binary.Left, Expr);
        string right = sequence.Add(binary.Right, Expr);
        if (op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual && Kind(binary.Left.Type) == Number.None && Kind(binary.Right.Type) == Number.None)
        {
            // Two references: Java only compares what could be the same object by its types, C# has decided that already.
            if (left != "null" && right != "null") left = $"((java.lang.Object) {left})";
            return $"({left} {Symbol(op)} {right})";
        }
        if (Kind(binary.Left.Type) == Kind(binary.Right.Type) && ChecksDivision(op, binary.Left.Type, binary.Right))
        {
            return Convert(Kind(binary.Left.Type), Kind(binary.Type), $"{Runtime}.Checks.divide({Unwrap(left)}, {Unwrap(right)})");
        }
        return BinaryText(op, binary.Type, binary.Left.Type, binary.Right.Type, left, right);
    }

    /// <summary>
    /// True for a division that a build with arithmetic checks has to test itself: the smallest
    /// int or long divided by -1, which Java computes without complaint (the result is the
    /// dividend) and C# raises OverflowException for. A division by zero is an error of Java
    /// in every build, which such a build turns into DivideByZeroException.
    /// </summary>
    private bool ChecksDivision(IRBinaryOperator op, IRType type, IRExpression divisor)
    {
        if (!_options.ArithmeticChecks || op != IRBinaryOperator.Divide || Kind(type) is not (Number.I32 or Number.I64)) return false;
        return !(divisor is IRLiteral { Value: not null } constant && ToInt64(constant.Value) != -1);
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
        return _fn.Held.Contains(local) ? name + "$h.v" : name;
    }

    private string ParameterPlace(IRParameter parameter)
    {
        string name = _fn.Parameters[parameter];
        if (IsHolder(parameter)) return name + ".v";
        return _fn.Held.Contains(parameter) ? name + "$h.v" : name;
    }

    /// <summary>True for a variable that is the field of a holder that keeps it as a java.lang.Object: what is read from it is cast.</summary>
    private bool IsErasedPlace(IRExpression expression)
    {
        expression = StripSequences(expression);
        if (!IsErased(expression.Type) || expression.Type.Kind == IRTypeKind.Struct) return false;
        return expression switch
        {
            IRLocalReference local => _fn.Held.Contains(local.Local),
            IRParameterReference reference => IsHolder(reference.Parameter) || _fn.Held.Contains(reference.Parameter),
            _ => false
        };
    }

    /// <summary>
    /// The Java expression that is a storage location: it can stand left of "=". What has to
    /// happen before the statement goes to <paramref name="pre"/>.
    /// </summary>
    private string Place(IRExpression expression, List<string> pre)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return LocalPlace(local.Local);

            case IRParameterReference reference:
                return ParameterPlace(reference.Parameter);

            case IRThis:
                return _fn.This;

            case IRFieldAccess access:
                {
                    IRField field = access.Field;
                    if (access.Instance == null) return StaticField(field);
                    return $"{Expr(access.Instance, pre)}.{_names.Field(field)}";
                }

            case IRArrayElement element:
                {
                    var sequence = new Sequencer(this, pre);
                    string array = sequence.Add(element.Array, Expr);
                    string index = sequence.Add(element.Index, Index, "int");
                    return $"{array}[{Unwrap(index)}]";
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effects(effect, pre);
                return Place(sequence.Value, pre);

            default:
                throw new JavaEmitException($"Expression '{expression.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }
    }

    /// <summary>What a storage location evaluates before the value that is stored into it, for the order of the two.</summary>
    private void NotePlace(Sequencer sequence, IRExpression target)
    {
        switch (target)
        {
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                break;
            case IRFieldAccess { Instance: null } access:
                if (NeedsStaticConstructor(access.Field.DeclaringType, _fn.Method, StaticUse.Field)) sequence.Block();
                break;
            case IRFieldAccess { Instance: { } instance }:
                sequence.Note(instance);
                break;
            case IRArrayElement element:
                sequence.Note(element.Array);
                sequence.Note(element.Index);
                break;
            default:
                sequence.Block();
                break;
        }
    }

    /// <summary>An index or a length: an int, also where C# gives another integer.</summary>
    private string Index(IRExpression expression, List<string> pre)
    {
        return Convert(Kind(expression.Type), Number.I32, Expr(expression, pre));
    }

    /// <summary>The value of a variable, a field or an element.</summary>
    private string Read(IRExpression expression, List<string> pre)
    {
        if (expression is IRFieldAccess { Instance: { } owner, Field.NativeName: { Length: > 0 } native } access)
        {
            return NativeField(access.Field, owner, native, pre);
        }
        string place = Place(expression, pre);
        return IsErasedPlace(expression) ? $"(({JType(expression.Type)}) {place})" : place;
    }

    /// <summary>A field the core library says is a member of the Java class: the length of an array and of a string.</summary>
    private string NativeField(IRField field, IRExpression owner, string native, List<string> pre)
    {
        if (ReferenceEquals(field.DeclaringType, _program.ArrayType))
        {
            // Where the kind of array is known its length is a field; a System.Array is asked through the runtime.
            IRExpression bare = StripSequences(owner);
            while (bare is IRCast { Kind: IRCastKind.Upcast } cast) bare = StripSequences(cast.Operand);
            if (bare.Type.Kind == IRTypeKind.Array) return $"{Expr(owner, pre)}.length";
        }
        if (!native.Contains('$')) return $"{Expr(owner, pre)}.{native}";
        return ExpandNative(field.ToString(), native, 1, (index, asString) => Expr(owner, pre));
    }

    /// <summary>True for an expression that can be written twice and gives the same object or value both times, whatever is evaluated between.</summary>
    private bool IsFixed(IRExpression expression)
    {
        return expression switch
        {
            IRThis => true,
            IRLiteral => true,
            IRLocalReference local => !_fn.Held.Contains(local.Local) && local.Type.Kind != IRTypeKind.Struct,
            IRParameterReference reference => !reference.Parameter.IsByReference && !_fn.Held.Contains(reference.Parameter) && reference.Type.Kind != IRTypeKind.Struct,
            _ => false
        };
    }

    /// <summary>
    /// A storage location that is read and then written by text of the emitter (an operation
    /// Java's own "op=" does not have): what it is reached through is evaluated once.
    /// <paramref name="again"/> names the same location a second time.
    /// </summary>
    private string StablePlace(IRExpression target, List<string> pre, IRExpression between, out string again)
    {
        string Once(IRExpression expression, Func<IRExpression, List<string>, string> emit, string javaType, bool bracket, out string second)
        {
            string text = emit(expression, pre);
            if (IsFixed(expression) && (expression is not (IRLocalReference or IRParameterReference) || IsHoistSafe(expression, between)))
            {
                second = text;
                return text;
            }
            second = NewTemporary(javaType, "null");
            return bracket ? $"{second} = {Unwrap(text)}" : $"({second} = {Unwrap(text)})";
        }

        switch (target)
        {
            case IRFieldAccess { Instance: { } instance } access:
                {
                    string owner = Once(instance, Expr, JType(instance.Type), false, out string second);
                    again = $"{second}.{_names.Field(access.Field)}";
                    return $"{owner}.{_names.Field(access.Field)}";
                }

            case IRFieldAccess { Instance: null } access:
                again = StaticField(access.Field, ask: false);
                return StaticField(access.Field);

            case IRArrayElement element:
                {
                    string array = Once(element.Array, Expr, JType(element.Array.Type), false, out string secondArray);
                    string index = Once(element.Index, Index, "int", true, out string secondIndex);
                    again = $"{secondArray}[{Unwrap(secondIndex)}]";
                    return $"{array}[{Unwrap(index)}]";
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effects(effect, pre);
                return StablePlace(sequence.Value, pre, between, out again);

            default:
                again = Place(target, pre);
                return again;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Assignment
    // ---------------------------------------------------------------------------------------------

    /// <param name="used">False when the value of the assignment itself is not used.</param>
    private string Assignment(IRAssignment assignment, List<string> pre, bool used, out bool statement)
    {
        IRExpression target = assignment.Target;
        while (target is IRSequence effects)
        {
            foreach (IRExpression effect in effects.Effects) Effects(effect, pre);
            target = effects.Value;
        }
        statement = true;
        if (CheckedStructStore(assignment, target, pre) is string checkedStore) return checkedStore;

        var sequence = new Sequencer(this, pre);
        string place = Place(target, pre);
        if (target is IRFieldAccess { Instance: IRLocalReference { Local: var temporary } } first && _fn.Made.TryGetValue(temporary, out IRAssignment? start) && ReferenceEquals(start, assignment))
        {
            // The first store of a tuple literal: its temporary gets the object of this value.
            place = $"({_fn.Locals[temporary]} = new {JType(temporary.Type)}()).{_names.Field(first.Field)}";
        }
        NotePlace(sequence, target);
        IRExpression bare = target;

        if (assignment.Type.Kind == IRTypeKind.Struct)
        {
            // A local that takes over new objects gets the object of the value.
            if (bare is IRLocalReference local && _fn.Adopting.Contains(local.Local)) return $"({place} = {Unwrap(sequence.Add(assignment.Value, Own))})";

            // The object of the location stays; the value is written into it. The result is that object.
            return $"{place}.$set({Unwrap(sequence.Add(assignment.Value, Expr))})";
        }

        string value = Unwrap(sequence.Add(assignment.Value, Expr));
        if (used && IsErasedPlace(bare))
        {
            statement = false;
            return $"(({JType(assignment.Type)}) ({place} = {value}))";
        }
        return $"({place} = {value})";
    }

    /// <summary>
    /// A store of a struct into a field of an object or into an array element, in a build that
    /// turns the errors of Java into the exceptions of C# (JavaEmitter.Checks.cs). The store
    /// writes into the object the field or the element has, so Java reads that object first and
    /// fails there; C# evaluates the value first and fails afterwards. A static method of the
    /// struct takes the parts in the order of C#. Null for any other store.
    /// </summary>
    private string? CheckedStructStore(IRAssignment assignment, IRExpression target, List<string> pre)
    {
        if (assignment.Type.Kind != IRTypeKind.Struct) return null;
        string type = _names.Type(assignment.Type);
        switch (target)
        {
            case IRFieldAccess { Instance: { } owner } access when _options.NullChecks && CanBeNull(owner):
                {
                    var sequence = new Sequencer(this, pre);
                    string first = sequence.Add(owner, Expr);
                    string again = first;
                    if (!IsFixed(owner) || !IsHoistSafe(owner, assignment.Value))
                    {
                        again = NewTemporary(JType(owner.Type), "null");
                        first = $"{again} = {Unwrap(first)}";
                    }
                    string value = sequence.Add(assignment.Value, Expr);
                    return $"{type}.$store({Unwrap(first)}, {Unwrap(value)}, {again}.{_names.Field(access.Field)})";
                }

            case IRArrayElement element when _options.NullChecks || _options.BoundsChecks:
                {
                    var sequence = new Sequencer(this, pre);
                    string array = sequence.Add(element.Array, Expr);
                    string index = sequence.Add(element.Index, Index, "int");
                    string value = sequence.Add(assignment.Value, Expr);
                    return $"{type}.$put({Unwrap(array)}, {Unwrap(index)}, {Unwrap(value)})";
                }

            default:
                return null;
        }
    }

    /// <summary>True for a reference that can be null: anything but "this" and a new object.</summary>
    private static bool CanBeNull(IRExpression instance)
    {
        if (!instance.Type.IsReferenceType) return false;
        return instance switch
        {
            IRThis or IRNewObject or IRNewArray or IRDelegateCreation => false,
            IRLiteral { Value: not null } => false,
            IRCast { Kind: IRCastKind.Box } => false,
            IRCast { Kind: IRCastKind.Upcast } cast => CanBeNull(cast.Operand),
            IRSequence sequence => CanBeNull(sequence.Value),
            _ => true
        };
    }

    private string CompoundAssignment(IRCompoundAssignment compound, List<string> pre, out bool statement)
    {
        IRExpression target = compound.Target;
        IRExpression value = compound.Value;
        IRType targetType = target.Type;
        IRBinaryOperator op = compound.Operator;
        bool isShift = op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;

        // The operation is computed in the type of the (already converted) right operand, then converted back.
        IRType operationType = value.Type.IsScalar && targetType.IsScalar && !isShift ? value.Type : targetType;
        Number targetKind = Kind(targetType);
        Number operationKind = Kind(operationType);
        statement = true;

        // Java's "op=" computes with the sign of the Java type and converts back, which is the
        // operation of C# except where the sign matters and Java has the other one.
        bool unsigned = targetKind is Number.U32 or Number.U64 || operationKind is Number.U32 or Number.U64;
        bool own = op is IRBinaryOperator.Divide or IRBinaryOperator.Remainder ? targetKind == Number.U8 || unsigned || ChecksDivision(op, operationType, value)
            : op == IRBinaryOperator.ShiftRight && targetKind == Number.U8;

        var sequence = new Sequencer(this, pre);
        if (!own)
        {
            string symbol = op == IRBinaryOperator.ShiftRight && unsigned ? ">>>" : Symbol(op);
            string place = Place(target, pre);
            NotePlace(sequence, target);
            return $"({place} {symbol}= {Unwrap(sequence.Add(value, Expr))})";
        }

        // Java evaluates the location, then the right operand, then stores: the order of C#.
        string location = StablePlace(target, pre, value, out string again);
        sequence.Block();
        string current = Convert(targetKind, operationKind, again);
        string operand = sequence.Add(value, Expr);
        string combined = ChecksDivision(op, operationType, value)
            ? $"{Runtime}.Checks.divide({Unwrap(current)}, {Unwrap(Convert(Kind(value.Type), operationKind, operand))})"
            : BinaryText(op, operationType, operationType, value.Type, current, operand);
        return $"({location} = {Unwrap(Convert(operationKind, targetKind, combined))})";
    }

    private string Increment(IRIncrement increment, List<string> pre, out bool statement)
    {
        // ++ and -- of Java wrap around in the type of the variable, as C# does.
        statement = true;
        string place = Place(increment.Target, pre);
        string op = increment.IsDecrement ? "--" : "++";
        return increment.IsPostfix ? $"({place}{op})" : $"({op}{place})";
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
    private string Own(IRExpression expression, List<string> pre)
    {
        string text = Expr(expression, pre);
        return expression.Type.Kind == IRTypeKind.Struct && !IsFresh(expression) ? text + ".$clone()" : text;
    }

    /// <summary>The result of a method. The object of a local dies with the method, so it is handed over as it is.</summary>
    private string ReturnValue(IRExpression value, List<string> pre)
    {
        if (value.Type.Kind != IRTypeKind.Struct) return Expr(value, pre);

        // A finally block can still change the local after the result was taken.
        bool keeps = _fn.Method.HasTry || _fn.Method.HasUsing;
        IRExpression bare = StripSequences(value);
        if (!keeps && bare is IRLocalReference) return Expr(value, pre);
        if (!keeps && bare is IRParameterReference { Parameter.IsByReference: false }) return Expr(value, pre);
        return Own(value, pre);
    }

    // ---------------------------------------------------------------------------------------------
    // Calls and object creation
    // ---------------------------------------------------------------------------------------------

    /// <summary>What is written back after a call: the variables that were passed by reference as a copy in a holder.</summary>
    private sealed class CopyBack
    {
        public List<(string Holder, string Statement)> Copies { get; } = new();
    }

    private string Call(IRCall call, List<string> pre, out bool statement)
    {
        IRMethod method = call.Method;
        if (method.Kind == IRMethodKind.DelegateInvoke)
        {
            // A delegate is an object with one method.
            var copies = new CopyBack();
            var sequence = new Sequencer(this, pre);
            string target = sequence.Add(call.Instance!, Expr);
            var parts = new List<string>();
            Arguments(method, call.Arguments, parts, sequence, copies);
            statement = true;
            return Finish($"{target}.Invoke({string.Join(", ", parts)})", method.ReturnType, pre, copies, ref statement);
        }

        bool hasReceiver = call.Instance != null && method.HasThis;
        return CallText(method, hasReceiver ? call.Instance : null, null, call.Arguments, call.IsVirtual, pre, out statement);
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

    /// <summary>
    /// "super" for a call of a method of a base class that is not virtual (base.Method()), or
    /// null when the call is an ordinary one. Java only has "super" in an instance method; a
    /// constructor, which is a static method, calls a method of the class that does it.
    /// </summary>
    private string? BaseReceiver(IRMethod target, IRExpression? receiver, bool isVirtual)
    {
        if (isVirtual || receiver is not IRThis || !target.IsVirtual || !IsInstanceMethod(target)) return null;
        IRType owner = _fn.Method.DeclaringType;
        if (ReferenceEquals(target.DeclaringType, owner) || !owner.IsSubclassOf(target.DeclaringType)) return null;
        if (_fn.IsInstance) return "super." + _names.Method(target);
        if (!_bridges.TryGetValue(target, out string? bridge))
        {
            bridge = "$base$" + _names.Method(target);
            _bridges.Add(target, bridge);
        }
        return _fn.This + "." + bridge;
    }

    /// <summary>
    /// Emits a call. The receiver is an expression or, for an object that was just created,
    /// text (<paramref name="rawReceiver"/>). Java evaluates the receiver and the arguments from
    /// left to right, as C# does, so they are written where they are used.
    /// </summary>
    private string CallText(IRMethod method, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, bool isVirtual, List<string> pre, out bool statement)
    {
        IRMethod target = BindCall(method, receiver?.Type, isVirtual, out bool dispatch);
        var copies = new CopyBack();
        var sequence = new Sequencer(this, pre);
        var parts = new List<string>();
        statement = true;
        string text;

        // Interlocked and Volatile in a program with threads: the operation itself, on the variable itself.
        if (!dispatch && IsAtomicOperation(target) && AtomicCall(target, arguments, pre, out bool atomicStatement) is string atomic)
        {
            statement = atomicStatement;
            return atomic;
        }

        if (target.IsExtern && !dispatch)
        {
            text = NativeCall(target, receiver, rawReceiver, arguments, sequence, copies, out statement);
        }
        else if (dispatch && !IsInstanceForm(receiver!.Type))
        {
            // The object can be something that has no class of the program: a string, an array, a delegate.
            text = ObjectCall(target, receiver, arguments, sequence, copies);
        }
        else if (dispatch)
        {
            string self = sequence.Add(receiver!, Expr);
            Arguments(target, arguments, parts, sequence, copies);
            text = $"{self}.{_names.VirtualName(target)}({string.Join(", ", parts)})";
        }
        else if (IsInstanceMethod(target))
        {
            string function = BaseReceiver(target, receiver, isVirtual) ?? $"{sequence.Add(receiver!, Expr)}.{_names.Method(target)}";
            Arguments(target, arguments, parts, sequence, copies);
            text = $"{function}({string.Join(", ", parts)})";
        }
        else
        {
            // A static method. One of a type whose values are not its objects, and a constructor, takes the receiver first.
            bool asks = (target.IsStatic || target.Kind == IRMethodKind.Constructor) && NeedsStaticConstructor(target.DeclaringType, _fn.Method, StaticUse.Call);
            string owner = _names.Type(target.DeclaringType) + (asks ? ".$init()" : "");
            if (asks) sequence.Block();
            if (receiver != null) parts.Add(Unwrap(sequence.Add(receiver, Expr)));
            else if (rawReceiver != null) parts.Add(rawReceiver);
            Arguments(target, arguments, parts, sequence, copies);
            text = $"{owner}.{_names.Method(target)}({string.Join(", ", parts)})";
        }

        IRType result = target.Kind == IRMethodKind.Constructor || target.IsNativeFactory ? target.DeclaringType : target.ReturnType;
        return Finish(text, result, pre, copies, ref statement);
    }

    /// <summary>
    /// A call that passed a field, a static or an array element by reference: the callee worked
    /// on a copy in a holder, and the copy is written back when the call ends, however it ends.
    /// The call becomes a statement before the one it is in, and its value a temporary.
    /// </summary>
    private string Finish(string call, IRType resultType, List<string> pre, CopyBack copies, ref bool statement)
    {
        if (copies.Copies.Count == 0) return call;

        var back = new List<string>();
        foreach ((string holder, string copy) in copies.Copies)
        {
            // An argument that was not reached (one before it threw) has no holder.
            pre.Add($"{holder} = null;");
            back.Add($"if ({holder} != null) {copy};");
        }

        statement = false;
        if (resultType.IsVoid)
        {
            pre.Add($"try {{ {Unwrap(call)}; }} finally {{ {string.Join(" ", back)} }}");
            return "";
        }
        string result = NewTemporary(JType(resultType), ZeroText(resultType));
        pre.Add($"try {{ {result} = {Unwrap(call)}; }} finally {{ {string.Join(" ", back)} }}");
        return result;
    }

    /// <summary>
    /// A virtual call of ToString, Equals or GetHashCode on something whose class is not known
    /// to be one of the program. Every object of Java has the three methods, and the classes
    /// of the program override them; what Java says for the rest is not what C# says, so the
    /// runtime answers for a string, an array and a delegate.
    /// </summary>
    private string ObjectCall(IRMethod target, IRExpression receiver, IReadOnlyList<IRExpression> arguments, Sequencer sequence, CopyBack copies)
    {
        string self = sequence.Add(receiver, Expr);
        var parts = new List<string>();
        Arguments(target, arguments, parts, sequence, copies);
        switch (_names.ObjectSlotName(target))
        {
            case "toString":
                return $"{Runtime}.Types.text({Unwrap(self)})";
            case "hashCode":
                return $"{Runtime}.Types.hash({Unwrap(self)})";
            case "equals":
                return $"{self}.equals({string.Join(", ", parts)})";
            default:
                throw new JavaEmitException($"'{target.DisplayName}' is called on a '{receiver.Type.FullName}', which is not a class of the program in Java. The Java target does not support that call.");
        }
    }

    /// <summary>The call of an extern method: a static method of the Java runtime, or its Java text with the operands in it.</summary>
    private string NativeCall(IRMethod target, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, Sequencer sequence, CopyBack copies, out bool statement)
    {
        string native = NativeText(target);
        if (IsQualifiedName(native))
        {
            var parts = new List<string>();
            if (receiver != null) parts.Add(Unwrap(sequence.Add(receiver, Own)));
            else if (rawReceiver != null) parts.Add(rawReceiver);
            Arguments(target, arguments, parts, sequence, copies);
            statement = true;
            return $"{native}({string.Join(", ", parts)})";
        }

        // Text is a statement where it gives nothing: whoever wrote it made it one.
        statement = target.ReturnType.IsVoid && !target.IsNativeFactory;
        int first = receiver != null || rawReceiver != null ? 1 : 0;
        return ExpandNative(target.DisplayName, native, first + arguments.Count, (index, asString) =>
        {
            if (index < first && receiver == null) return rawReceiver!;
            IRExpression operand = index < first ? receiver! : arguments[index - first];
            IRParameter? parameter = index >= first && index - first < target.Parameters.Count ? target.Parameters[index - first] : null;
            if (parameter is { IsByReference: true })
            {
                throw new JavaEmitException($"Internal error: '{target.DisplayName}' is Java text and takes a parameter by reference.");
            }
            if (asString) return StringOperand(operand, sequence);

            // Java chooses a method by the types of the arguments; null alone has none.
            string text = sequence.Add(operand, Own);
            return text == "null" ? $"(({JType(operand.Type)}) null)" : text;
        });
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

    /// <summary>A string operand where null counts as the empty string ("$s0" in native text).</summary>
    private string StringOperand(IRExpression expression, Sequencer sequence)
    {
        string text = sequence.Add(expression, Expr);
        return IsNeverNull(expression) ? text : $"{Runtime}.Strings.text({Unwrap(text)})";
    }

    /// <summary>The arguments of a call, in order.</summary>
    private void Arguments(IRMethod target, IReadOnlyList<IRExpression> arguments, List<string> parts, Sequencer sequence, CopyBack copies)
    {
        for (int i = 0; i < arguments.Count; i++)
        {
            IRExpression argument = arguments[i];
            IRParameter? parameter = i < target.Parameters.Count ? target.Parameters[i] : null;
            if (parameter != null && IsHolder(parameter))
            {
                parts.Add(Unwrap(sequence.Add(argument, (expression, pre) => ReferenceArgument(expression, pre, copies), HolderClass(parameter.Type))));
            }
            else if (parameter is { IsByReference: true } && parameter.Type.Kind == IRTypeKind.Struct)
            {
                // A struct is passed as its object: the callee works on the caller's value.
                parts.Add(Unwrap(sequence.Add(argument, Expr)));
            }
            else
            {
                // By value: a struct as an object that is the callee's.
                parts.Add(Unwrap(sequence.Add(argument, Own)));
            }
        }
    }

    /// <summary>
    /// A variable passed by reference (ref, out), as the holder object the callee reads and
    /// writes. A local or a parameter that is passed by reference anywhere lives in a holder
    /// for the whole method. A field, a static and an array element cannot: a new holder gets
    /// its value, and the value is written back after the call (<see cref="Finish"/>).
    /// </summary>
    private string ReferenceArgument(IRExpression argument, List<string> pre, CopyBack copies)
    {
        IRExpression expression = argument;
        while (expression is IRSequence sequence)
        {
            foreach (IRExpression effect in sequence.Effects) Effects(effect, pre);
            expression = sequence.Value;
        }

        IRType type = expression.Type;
        string holderClass = HolderClass(type);
        string Back(string place, string holder) => IsErased(type) ? $"{place} = ({JType(type)}) {holder}.v" : $"{place} = {holder}.v";

        switch (expression)
        {
            case IRLocalReference local when _fn.Held.Contains(local.Local):
                return LocalName(local.Local) + "$h";

            case IRParameterReference reference when IsHolder(reference.Parameter):
                return _fn.Parameters[reference.Parameter];

            case IRParameterReference reference when _fn.Held.Contains(reference.Parameter):
                return _fn.Parameters[reference.Parameter] + "$h";

            case IRFieldAccess { Instance: null } access:
                {
                    string holder = NewTemporary(holderClass, "null");
                    copies.Copies.Add((holder, Back(StaticField(access.Field, ask: false), holder)));
                    return $"({holder} = new {holderClass}({StaticField(access.Field)}))";
                }

            case IRFieldAccess { Instance: { } instance, Field.NativeName: null } access:
                {
                    string holder = NewTemporary(holderClass, "null");
                    string owner = Expr(instance, pre);
                    string again = owner;
                    if (!IsFixed(instance))
                    {
                        again = NewTemporary(JType(instance.Type), "null");
                        owner = $"({again} = {Unwrap(owner)})";
                    }
                    copies.Copies.Add((holder, Back($"{again}.{_names.Field(access.Field)}", holder)));
                    return $"({holder} = new {holderClass}({owner}.{_names.Field(access.Field)}))";
                }

            case IRArrayElement element:
                {
                    string holder = NewTemporary(holderClass, "null");
                    string array = NewTemporary(JType(element.Array.Type), "null");
                    string index = NewTemporary("int", "0");
                    var order = new Sequencer(this, pre);
                    string arrayText = order.Add(element.Array, Expr);
                    string indexText = order.Add(element.Index, Index, "int");
                    copies.Copies.Add((holder, Back($"{array}[{index}]", holder)));
                    return $"({holder} = new {holderClass}(({array} = {Unwrap(arrayText)})[{index} = {Unwrap(indexText)}]))";
                }

            default:
                // A value that has no storage: a holder of its own.
                return $"new {holderClass}({Unwrap(Expr(expression, pre))})";
        }
    }

    private string NewObject(IRNewObject creation, List<string> pre, out bool statement)
    {
        IRType type = creation.Type;
        IRMethod? constructor = creation.Constructor;
        if (constructor == null)
        {
            statement = false;
            return type.IsValueType ? DefaultValue(type) : $"new {JType(type)}()";
        }

        // An extern constructor makes the object itself (a string from characters).
        if (constructor.IsNativeFactory) return CallText(constructor, null, null, creation.Arguments, false, pre, out statement);

        // A constructor is a static method that takes the new object and returns it.
        string instance = type.IsValueType && type.Kind != IRTypeKind.Struct ? DefaultValue(type) : $"new {JType(type)}()";
        return CallText(constructor, null, instance, creation.Arguments, false, pre, out statement);
    }

    private string NewArray(IRNewArray array, List<string> pre)
    {
        IRType element = array.Type.ElementType!;
        if (array.Elements is { Count: > 0 } elements)
        {
            var sequence = new Sequencer(this, pre);
            var items = new List<string>();
            foreach (IRExpression item in elements) items.Add(Unwrap(sequence.Add(item, Own)));
            return $"(new {JType(array.Type)} {{ {string.Join(", ", items)} }})";
        }

        string length = Unwrap(Index(array.Length, pre));

        // Every element of an array of structs has its object from the start.
        if (element.Kind == IRTypeKind.Struct) return $"{_names.Type(element)}.$array({length})";

        // "new int[n][]" for an array of arrays: the length goes in the first pair of brackets.
        IRType inner = element;
        string rest = "";
        while (inner.Kind == IRTypeKind.Array)
        {
            inner = inner.ElementType!;
            rest += "[]";
        }
        return $"(new {JType(inner)}[{length}]{rest})";
    }

    /// <summary>
    /// A delegate. A method that is a Java method is a method reference, with the object it is
    /// called on; anything else (a method of a string, text of the core library) is a lambda
    /// that calls it, over the receiver that is kept in a variable of its own.
    /// </summary>
    private string DelegateCreation(IRDelegateCreation creation, List<string> pre)
    {
        IRMethod method = creation.Method;
        string type = JType(creation.Type);

        if (creation.Target == null || !method.HasThis)
        {
            if (!method.IsExtern)
            {
                // The method may run long after this point, from anywhere, so its statics are set up now.
                if (NeedsStaticConstructor(method.DeclaringType, _fn.Method, StaticUse.Delegate)) pre.Add($"{_names.Type(method.DeclaringType)}.$init();");
                return $"(({type}) {_names.Type(method.DeclaringType)}::{_names.Method(method)})";
            }
            string native = NativeText(method);
            if (IsQualifiedName(native))
            {
                int dot = native.LastIndexOf('.');
                return $"(({type}) {native.Substring(0, dot)}::{native.Substring(dot + 1)})";
            }
            return $"(({type}) {Lambda(method, null, false)})";
        }

        IRMethod target = BindCall(method, creation.Target.Type, creation.IsVirtual, out bool dispatch);
        if (IsInstanceMethod(target) && (!dispatch || IsInstanceForm(creation.Target.Type)))
        {
            // The object is evaluated now and kept by the reference; a struct as an object of the delegate's own.
            string name = dispatch ? _names.VirtualName(target) : _names.Method(target);
            if (BaseReceiver(target, creation.Target, creation.IsVirtual) is string super)
            {
                return $"(({type}) {super.Replace("super.", "super::", StringComparison.Ordinal).Replace(_fn.This + ".", _fn.This + "::", StringComparison.Ordinal)})";
            }
            return $"(({type}) {Own(creation.Target, pre)}::{name})";
        }

        // A lambda may only use a variable that is never assigned again: the receiver gets one.
        string capture = "$c" + (++_fn.Captures).ToString(CultureInfo.InvariantCulture);
        string receiver = Unwrap(Own(creation.Target, pre));
        return $"(switch (0) {{ default -> {{ final {JType(creation.Target.Type)} {capture} = {receiver}; yield ({type}) {Lambda(target, capture, dispatch)}; }} }})";
    }

    /// <summary>A lambda that calls a method which is not a Java instance method, with its parameters and the receiver <paramref name="capture"/>.</summary>
    private string Lambda(IRMethod target, string? capture, bool dispatch)
    {
        var names = new List<string>();
        for (int i = 0; i < target.Parameters.Count; i++) names.Add("$a" + i.ToString(CultureInfo.InvariantCulture));
        var operands = new List<string>();
        if (capture != null) operands.Add(capture);
        operands.AddRange(names);

        string body;
        if (dispatch)
        {
            body = _names.ObjectSlotName(target) switch
            {
                "toString" => $"{Runtime}.Types.text({capture})",
                "hashCode" => $"{Runtime}.Types.hash({capture})",
                "equals" => $"{capture}.equals({string.Join(", ", names)})",
                _ => throw new JavaEmitException($"A delegate over '{target.DisplayName}' of an object that is not of a class of the program is not supported by the Java target.")
            };
        }
        else if (target.IsExtern)
        {
            string native = NativeText(target);
            body = IsQualifiedName(native)
                ? $"{native}({string.Join(", ", operands)})"
                : ExpandNative(target.DisplayName, native, operands.Count, (index, asString) => asString ? $"{Runtime}.Strings.text({operands[index]})" : operands[index]);
        }
        else
        {
            body = $"{_names.Type(target.DeclaringType)}.{_names.Method(target)}({string.Join(", ", operands)})";
        }
        return $"({string.Join(", ", names)}) -> {body}";
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions and type tests
    // ---------------------------------------------------------------------------------------------

    private string Cast(IRCast cast, List<string> pre)
    {
        IRExpression operand = cast.Operand;
        switch (cast.Kind)
        {
            case IRCastKind.Numeric:
                return Convert(Kind(operand.Type), Kind(cast.Type), Expr(operand, pre));

            case IRCastKind.Upcast:
                // The Java type of the operand is the type itself or a class that derives from it.
                return Expr(operand, pre);

            case IRCastKind.Downcast:
                {
                    // Java tests the cast; an object that is not of the class is an error of Java (ClassCastException).
                    string java = JType(cast.Type);
                    string value = Expr(operand, pre);
                    if (_options.CastChecks)
                    {
                        // A type of C# that is a wider type in Java (System.Array is java.lang.Object) is tested as what it is.
                        if (ReferenceEquals(cast.Type, _program.ArrayType)) return $"(({java}) {Runtime}.Checks.array({Unwrap(value)}))";
                        if (TestClass(cast.Type) is string test && test != java) return $"(({java}) ({test}) (java.lang.Object) {value})";
                    }
                    return $"(({java}) {value})";
                }

            case IRCastKind.Box:
                // A struct is boxed as an object of its own; a primitive or an enum as an object of its class.
                if (operand.Type.Kind == IRTypeKind.Struct) return Own(operand, pre);
                return $"new {_names.Type(operand.Type)}({Unwrap(Expr(operand, pre))})";

            case IRCastKind.Unbox:
                if (cast.Type.Kind == IRTypeKind.Struct) return $"(({_names.Type(cast.Type)}) {Expr(operand, pre)})";
                return $"(({_names.Type(cast.Type)}) {Expr(operand, pre)}).v";

            default:
                throw new JavaEmitException($"Cast kind '{cast.Kind}' is not handled by the Java emitter.");
        }
    }

    /// <summary>The Java class an object is tested against for a C# type; null for a type that is no single class.</summary>
    private string? TestClass(IRType type)
    {
        if (ReferenceEquals(type, _program.ValueTypeType)) return Runtime + ".Value";
        if (ReferenceEquals(type, _enumType)) return Runtime + ".EnumValue";
        if (_delegateBases.Contains(type)) return Runtime + ".Delegate";
        if (ReferenceEquals(type, _program.ArrayType) || ReferenceEquals(type, _program.ObjectType)) return null;
        return type.IsValueType ? _names.Type(type) : JType(type);
    }

    /// <summary>"is": whether the object <paramref name="value"/> (text that is used once) is an instance of a type.</summary>
    private string TypeTest(string value, IRType type)
    {
        if (ReferenceEquals(type, _program.ObjectType)) return $"({value} != null)";
        if (ReferenceEquals(type, _program.ArrayType)) return $"{Runtime}.Types.isArray({Unwrap(value)})";

        // Through java.lang.Object: Java refuses a test its types say can never hold.
        return $"(((java.lang.Object) {value}) instanceof {TestClass(type)})";
    }

    private string AsInstance(IRAsInstance asInstance, List<string> pre)
    {
        IRType type = asInstance.Type;
        string operand = Expr(asInstance.Operand, pre);
        if (ReferenceEquals(type, _program.ObjectType)) return operand;

        if (TestClass(type) is string test && test == JType(type))
        {
            // The test names the object as what it is.
            string name = "$p" + (++_fn.Captures).ToString(CultureInfo.InvariantCulture);
            return $"(((java.lang.Object) {operand}) instanceof {test} {name} ? {name} : null)";
        }

        string temporary = NewTemporary("java.lang.Object", "null");
        return $"({TypeTest($"({temporary} = {Unwrap(operand)})", type)} ? (({JType(type)}) {temporary}) : null)";
    }
}
