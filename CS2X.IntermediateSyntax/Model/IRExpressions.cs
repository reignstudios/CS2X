namespace CS2X.IntermediateSyntax;

public abstract class IRExpression
{
    protected IRExpression(IRType type) => Type = type;

    /// <summary>The concrete type of the value this expression produces.</summary>
    public IRType Type { get; }

    /// <summary>
    /// Set on a node that IntermediateSyntax has in two forms, this node being the direct one
    /// (<see cref="IRLowering"/>): a call whose arguments are written in another order than the
    /// parameters, a write through accessors that is more than one call, the test of a value for
    /// null, a deconstruction, an assignment to a place another thread can reach whose value is
    /// used, a compound assignment, a "++" or a "--". Also set on the node that reads a tested value again
    /// (<see cref="IRNullTest.Use"/>), which is no place of its own and follows its test. Null on
    /// every other node.
    /// </summary>
    public IRExpressionLowering? Lowering { get; internal set; }

    /// <summary><see cref="Lowering"/> of a call whose arguments are written in another order than the parameters.</summary>
    public IRWrittenOrder? WrittenOrder => Lowering as IRWrittenOrder;

    /// <summary><see cref="Lowering"/> of a write through accessors that is more than one call.</summary>
    public IRAccessorWrite? AccessorWrite => Lowering as IRAccessorWrite;

    /// <summary><see cref="Lowering"/> of the test of a value for null, on the test and on the node that reads the value again.</summary>
    public IRNullTest? NullTest => Lowering as IRNullTest;

    /// <summary><see cref="Lowering"/> of a deconstruction into targets that are found with something.</summary>
    public IRDeconstruction? Deconstruction => Lowering as IRDeconstruction;

    /// <summary><see cref="Lowering"/> of an assignment, a compound assignment or a <c>++</c> to a place another thread can reach whose value is used.</summary>
    public IRAssignedValue? AssignedValue => Lowering as IRAssignedValue;

    /// <summary><see cref="Lowering"/> of any other compound assignment, <c>++</c> or <c>--</c> with a built-in operator.</summary>
    public IRCompoundWrite? CompoundWrite => Lowering as IRCompoundWrite;
}

/// <summary>
/// A constant. <see cref="Value"/> is null (null reference), bool, char, string, float, double or a boxed
/// integer; the IR type says how it must be represented.
/// </summary>
public sealed class IRLiteral : IRExpression
{
    public IRLiteral(IRType type, object? value) : base(type) => Value = value;
    public object? Value { get; }

    /// <summary>
    /// The type the program wrote the constant in, where C# converted it to <see cref="IRExpression.Type"/>
    /// by itself: int for the 1 of "wide + 1" (a long), char for the '0' of "c - '0'" (an int).
    /// Null for a constant that has the type it was written in. A target language that makes
    /// the same conversion by itself is given the constant as the program wrote it
    /// (<see cref="IRConversions"/>).
    /// </summary>
    public IRType? WrittenType { get; internal set; }
}

/// <summary>The zero value of a type (<c>default(T)</c>, or <c>new S()</c> for a struct without a constructor).</summary>
public sealed class IRDefault : IRExpression
{
    public IRDefault(IRType type) : base(type)
    {
    }
}

public sealed class IRLocalReference : IRExpression
{
    public IRLocalReference(IRLocal local) : base(local.Type) => Local = local;
    public IRLocal Local { get; }
}

public sealed class IRParameterReference : IRExpression
{
    public IRParameterReference(IRParameter parameter) : base(parameter.Type) => Parameter = parameter;
    public IRParameter Parameter { get; }
}

public sealed class IRThis : IRExpression
{
    public IRThis(IRType type) : base(type)
    {
    }
}

public sealed class IRFieldAccess : IRExpression
{
    public IRFieldAccess(IRExpression? instance, IRField field) : base(field.Type)
    {
        Instance = instance;
        Field = field;
    }

    /// <summary>Null for static fields.</summary>
    public IRExpression? Instance { get; internal set; }
    public IRField Field { get; }
}

public sealed class IRArrayElement : IRExpression
{
    public IRArrayElement(IRExpression array, IRExpression index) : base(array.Type.ElementType!)
    {
        Array = array;
        Index = index;
    }

    public IRExpression Array { get; internal set; }
    public IRExpression Index { get; internal set; }
}

public sealed class IRCall : IRExpression
{
    public IRCall(IRMethod method, IRExpression? instance, IReadOnlyList<IRExpression> arguments, bool isVirtual)
        : base(method.IsNativeFactory ? method.DeclaringType : method.ReturnType)
    {
        Method = method;
        Instance = instance;
        Arguments = arguments;
        IsVirtual = isVirtual;
    }

    public IRMethod Method { get; }

    /// <summary>The receiver. For value types it must be addressable or it is copied to a temporary.</summary>
    public IRExpression? Instance { get; internal set; }

    /// <summary>Arguments in parameter order. By-reference arguments are storage locations.</summary>
    public IReadOnlyList<IRExpression> Arguments { get; internal set; }

    /// <summary>True to dispatch through the receiver's virtual table.</summary>
    public bool IsVirtual { get; }
}

public sealed class IRNewObject : IRExpression
{
    public IRNewObject(IRType type, IRMethod? constructor, IReadOnlyList<IRExpression> arguments) : base(type)
    {
        Constructor = constructor;
        Arguments = arguments;
    }

    /// <summary>The constructor to run on the new instance, or null to only allocate a zeroed instance.</summary>
    public IRMethod? Constructor { get; }
    public IReadOnlyList<IRExpression> Arguments { get; internal set; }
}

public sealed class IRNewArray : IRExpression
{
    public IRNewArray(IRType arrayType, IRExpression length, IReadOnlyList<IRExpression>? elements) : base(arrayType)
    {
        Length = length;
        Elements = elements;
    }

    public IRExpression Length { get; internal set; }

    /// <summary>Initial element values, or null for a zeroed array.</summary>
    public IReadOnlyList<IRExpression>? Elements { get; internal set; }
}

public enum IRUnaryOperator
{
    Plus,
    Negate,
    LogicalNot,
    BitwiseNot
}

public sealed class IRUnary : IRExpression
{
    public IRUnary(IRType type, IRUnaryOperator op, IRExpression operand) : base(type)
    {
        Operator = op;
        Operand = operand;
    }

    public IRUnaryOperator Operator { get; }
    public IRExpression Operand { get; internal set; }
}

public enum IRBinaryOperator
{
    Add,
    Subtract,
    Multiply,
    Divide,
    Remainder,
    ShiftLeft,
    ShiftRight,
    BitwiseAnd,
    BitwiseOr,
    ExclusiveOr,

    /// <summary>Short-circuiting <c>&amp;&amp;</c>.</summary>
    LogicalAnd,

    /// <summary>Short-circuiting <c>||</c>.</summary>
    LogicalOr,
    Equal,
    NotEqual,
    LessThan,
    LessThanOrEqual,
    GreaterThan,
    GreaterThanOrEqual
}

public sealed class IRBinary : IRExpression
{
    public IRBinary(IRType type, IRBinaryOperator op, IRExpression left, IRExpression right) : base(type)
    {
        Operator = op;
        Left = left;
        Right = right;
    }

    public IRBinaryOperator Operator { get; }
    public IRExpression Left { get; internal set; }
    public IRExpression Right { get; internal set; }
}

public sealed class IRAssignment : IRExpression
{
    public IRAssignment(IRExpression target, IRExpression value) : base(target.Type)
    {
        Target = target;
        Value = value;
    }

    public IRExpression Target { get; internal set; }
    public IRExpression Value { get; internal set; }
}

/// <summary><c>target op= value</c> with a built-in operator; the result is converted back to the target type.</summary>
public sealed class IRCompoundAssignment : IRExpression
{
    public IRCompoundAssignment(IRBinaryOperator op, IRExpression target, IRExpression value) : base(target.Type)
    {
        Operator = op;
        Target = target;
        Value = value;
    }

    public IRBinaryOperator Operator { get; }
    public IRExpression Target { get; internal set; }
    public IRExpression Value { get; internal set; }
}

public sealed class IRIncrement : IRExpression
{
    public IRIncrement(IRExpression target, bool isDecrement, bool isPostfix) : base(target.Type)
    {
        Target = target;
        IsDecrement = isDecrement;
        IsPostfix = isPostfix;
    }

    public IRExpression Target { get; internal set; }
    public bool IsDecrement { get; }

    /// <summary>True where the value of the expression is the value before the step. A step whose value is not used is not one of those, however it was written.</summary>
    public bool IsPostfix { get; }

    /// <summary>True where the program wrote "x++" or "x--", and false for "++x" and "--x": how an emitter writes a step that is a statement.</summary>
    public bool IsWrittenPostfix { get; internal set; }
}

/// <summary>
/// <c>condition ? whenTrue : whenFalse</c>. One whose type is void is evaluated for what it does
/// and has no value (a <c>?.</c> or a <c>??=</c> that is a statement): the two sides can then be
/// of any type, and a side that does nothing is a literal.
/// </summary>
public sealed class IRConditional : IRExpression
{
    public IRConditional(IRType type, IRExpression condition, IRExpression whenTrue, IRExpression whenFalse) : base(type)
    {
        Condition = condition;
        WhenTrue = whenTrue;
        WhenFalse = whenFalse;
    }

    public IRExpression Condition { get; internal set; }
    public IRExpression WhenTrue { get; internal set; }
    public IRExpression WhenFalse { get; internal set; }
}

public enum IRCastKind
{
    /// <summary>Conversion between primitive/enum values.</summary>
    Numeric,

    /// <summary>Reference conversion to a base type. Never fails.</summary>
    Upcast,

    /// <summary>Reference conversion to a derived type. Fails at run time when the object is not an instance.</summary>
    Downcast,

    /// <summary>Value type to object.</summary>
    Box,

    /// <summary>Object to value type. Fails at run time when the object is not a boxed instance of the type.</summary>
    Unbox
}

public sealed class IRCast : IRExpression
{
    public IRCast(IRType type, IRExpression operand, IRCastKind kind) : base(type)
    {
        Operand = operand;
        Kind = kind;
    }

    public IRExpression Operand { get; internal set; }
    public IRCastKind Kind { get; }

    /// <summary>
    /// True for a conversion between numbers that the program wrote as a cast: "(byte)x", "(uint)x",
    /// and "(int)x" where x is an int already, which is kept for this (for every number type but
    /// double, which has no range to bring a value into). Every other one is a
    /// conversion of C# itself: a widening one, or the narrowing one C# puts around "x += y" and
    /// "x++" of a type smaller than int.
    ///
    /// No target makes its integers overflow as those of C# do, and a cast the program wrote is
    /// how a program says where it needs the value in the range of a type: on a target whose
    /// integers have no size (Python) only a written cast brings a value into range.
    /// </summary>
    public bool IsWritten { get; internal set; }
}

/// <summary><c>operand is T</c> for a reference operand. The result is a boolean.</summary>
public sealed class IRIsInstance : IRExpression
{
    public IRIsInstance(IRType booleanType, IRExpression operand, IRType targetType) : base(booleanType)
    {
        Operand = operand;
        TargetType = targetType;
    }

    public IRExpression Operand { get; internal set; }
    public IRType TargetType { get; }
}

/// <summary><c>operand as T</c> for a reference type T: the operand, or null when it is not an instance.</summary>
public sealed class IRAsInstance : IRExpression
{
    public IRAsInstance(IRExpression operand, IRType targetType) : base(targetType) => Operand = operand;
    public IRExpression Operand { get; internal set; }
}

/// <summary>Creates a delegate over a method, optionally bound to a target object.</summary>
public sealed class IRDelegateCreation : IRExpression
{
    public IRDelegateCreation(IRType delegateType, IRExpression? target, IRMethod method, bool isVirtual) : base(delegateType)
    {
        Target = target;
        Method = method;
        IsVirtual = isVirtual;
    }

    public IRExpression? Target { get; internal set; }
    public IRMethod Method { get; }

    /// <summary>True when the method must be looked up in the target's virtual table.</summary>
    public bool IsVirtual { get; }
}

/// <summary>
/// Evaluates <see cref="Effects"/> in order for their side effects, then produces <see cref="Value"/>.
/// Lowering uses this together with temporary locals to keep C#'s evaluation order.
/// </summary>
public sealed class IRSequence : IRExpression
{
    public IRSequence(IReadOnlyList<IRExpression> effects, IRExpression value) : base(value.Type)
    {
        Effects = effects;
        Value = value;
    }

    public IReadOnlyList<IRExpression> Effects { get; internal set; }
    public IRExpression Value { get; internal set; }
}
