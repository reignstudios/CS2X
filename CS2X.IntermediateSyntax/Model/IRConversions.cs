namespace CS2X.IntermediateSyntax;

/// <summary>Where the value of a conversion goes: what the language around it does with a number of another type.</summary>
public enum IRConversionUse
{
    /// <summary>Stored in something of the type of the conversion: a variable, a field, an element, what a method returns.</summary>
    Stored,

    /// <summary>An argument of a call or of an object creation (<see cref="IRImplicitConversion.Parent"/>).</summary>
    Argument,

    /// <summary>
    /// An operand of an operator: of an <see cref="IRBinary"/> (the other operand is
    /// <see cref="IRImplicitConversion.Other"/>; null for the left operand of a shift), of an
    /// <see cref="IRUnary"/>, or the right-hand value of an <see cref="IRCompoundAssignment"/>
    /// (the other operand is its target).
    /// </summary>
    Operand,

    /// <summary>The count of a shift.</summary>
    ShiftCount,

    /// <summary>An index of an array element, or the length of a new array.</summary>
    Index,

    /// <summary>One of the two values of a conditional expression (the other one is <see cref="IRImplicitConversion.Other"/>).</summary>
    Branch,

    /// <summary>The operand of another conversion (<see cref="IRImplicitConversion.Parent"/>).</summary>
    CastOperand,

    /// <summary>Anything else.</summary>
    Other
}

/// <summary>A conversion between numbers that C# made and the program did not write, and where its value goes.</summary>
public readonly struct IRImplicitConversion
{
    internal IRImplicitConversion(IRExpression expression, IRType from, IRConversionUse use, IRExpression? parent, IRExpression? other)
    {
        Expression = expression;
        From = from;
        Use = use;
        Parent = parent;
        Other = other;
    }

    /// <summary>The conversion: an <see cref="IRCast"/>, or an <see cref="IRLiteral"/> that C# converted (<see cref="IRLiteral.WrittenType"/>).</summary>
    public IRExpression Expression { get; }

    /// <summary>The type before the conversion: the one the value has when the conversion is not written.</summary>
    public IRType From { get; }

    /// <summary>The type C# converted to.</summary>
    public IRType To => Expression.Type;

    public IRConversionUse Use { get; }

    /// <summary>The expression the conversion is a part of; null where it is the whole expression of a statement.</summary>
    public IRExpression? Parent { get; }

    /// <summary>The other operand of the operator, or the other value of the conditional expression.</summary>
    public IRExpression? Other { get; }
}

/// <summary>
/// The conversions between numbers of a method body that C# made by itself (a <c>char</c> that is
/// added to an <c>int</c>, an <c>int</c> that is stored in a <c>long</c>), each with what is done
/// with its value.
///
/// A cast the program wrote is always emitted (<see cref="IRCast.IsWritten"/>). One it did not
/// write is not, where the target language makes the same conversion by itself and gives the
/// same value. Whether it does depends on the language and on where the value goes, so this
/// says where, for every emitter, and each emitter decides for its own language in its own code.
/// </summary>
public static class IRConversions
{
    /// <summary>True for a conversion between numbers that the program did not write.</summary>
    public static bool IsImplicit(IRExpression expression) => expression is IRCast { Kind: IRCastKind.Numeric, IsWritten: false };

    /// <summary>
    /// True where C# converts a number of the first type to the second by itself (its implicit
    /// numeric conversions): every value keeps its value, but for a large integer that becomes
    /// the nearest <c>float</c> or <c>double</c>.
    /// </summary>
    public static bool IsWidening(IRPrimitive from, IRPrimitive to)
    {
        switch (from)
        {
            case IRPrimitive.SByte:
                return to is IRPrimitive.Int16 or IRPrimitive.Int32 or IRPrimitive.Int64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.Byte:
                return to is IRPrimitive.Int16 or IRPrimitive.UInt16 or IRPrimitive.Int32 or IRPrimitive.UInt32 or IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.Int16:
                return to is IRPrimitive.Int32 or IRPrimitive.Int64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.UInt16:
                return to is IRPrimitive.Int32 or IRPrimitive.UInt32 or IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.Char:
                return to is IRPrimitive.UInt16 or IRPrimitive.Int32 or IRPrimitive.UInt32 or IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.Int32:
                return to is IRPrimitive.Int64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.UInt32:
                return to is IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.Int64:
            case IRPrimitive.UInt64:
                return to is IRPrimitive.Single or IRPrimitive.Double;
            case IRPrimitive.Single:
                return to == IRPrimitive.Double;
            default:
                return false;
        }
    }

    /// <summary>
    /// The type an expression had before C# converted it by itself, where a target language may
    /// make that conversion as well: the operand of a conversion the program did not write
    /// between two primitive types that C# widens, and the type a constant was written in
    /// (which C# converts only where the type it converts to has the value). Null for anything
    /// else.
    /// </summary>
    public static IRType? Unconverted(IRExpression expression)
    {
        if (expression is IRLiteral literal) return literal.WrittenType;
        return expression is IRCast { Kind: IRCastKind.Numeric, IsWritten: false } cast
            && cast.Type.Kind == IRTypeKind.Primitive && cast.Operand.Type.Kind == IRTypeKind.Primitive
            && IsWidening(cast.Operand.Type.ScalarPrimitive, cast.Type.ScalarPrimitive) ? cast.Operand.Type : null;
    }

    /// <summary>
    /// Every conversion in the body of a method that C# made by itself and that a target
    /// language may make as well (<see cref="Unconverted"/>).
    /// </summary>
    public static List<IRImplicitConversion> Implicit(IRMethod method)
    {
        var found = new List<IRImplicitConversion>();
        if (method.Body != null) new Finder(found, method).Statement(method.Body);
        return found;
    }

    private sealed class Finder
    {
        private readonly List<IRImplicitConversion> _found;
        private readonly IRMethod _method;

        public Finder(List<IRImplicitConversion> found, IRMethod method)
        {
            _found = found;
            _method = method;
        }

        private void Expression(IRExpression? expression, IRConversionUse use = IRConversionUse.Other, IRExpression? parent = null, IRExpression? other = null)
        {
            if (expression == null) return;
            if (Unconverted(expression) is { } from) _found.Add(new IRImplicitConversion(expression, from, use, parent, other));

            switch (expression)
            {
                case IRCast cast:
                    Expression(cast.Operand, cast.Kind == IRCastKind.Numeric ? IRConversionUse.CastOperand : IRConversionUse.Other, cast);
                    break;
                case IRBinary binary:
                    if (binary.Operator is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr)
                    {
                        Expression(binary.Left);
                        Expression(binary.Right);
                    }
                    else if (binary.Operator is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight)
                    {
                        Expression(binary.Left, IRConversionUse.Operand, binary);
                        Expression(binary.Right, IRConversionUse.ShiftCount, binary);
                    }
                    else
                    {
                        Expression(binary.Left, IRConversionUse.Operand, binary, binary.Right);
                        Expression(binary.Right, IRConversionUse.Operand, binary, binary.Left);
                    }
                    break;
                case IRUnary unary:
                    Expression(unary.Operand, IRConversionUse.Operand, unary);
                    break;
                case IRAssignment assignment:
                    Expression(assignment.Target);
                    Expression(assignment.Value, IRConversionUse.Stored, assignment);
                    break;
                case IRCompoundAssignment compound:
                    Expression(compound.Target);
                    if (compound.Operator is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight) Expression(compound.Value, IRConversionUse.ShiftCount, compound);
                    else Expression(compound.Value, IRConversionUse.Operand, compound, compound.Target);
                    break;
                case IRCall call:
                    Expression(call.Instance);
                    foreach (IRExpression argument in call.Arguments) Expression(argument, IRConversionUse.Argument, call);
                    break;
                case IRNewObject creation:
                    foreach (IRExpression argument in creation.Arguments) Expression(argument, IRConversionUse.Argument, creation);
                    break;
                case IRNewArray array:
                    Expression(array.Length, IRConversionUse.Index, array);
                    if (array.Elements != null)
                    {
                        foreach (IRExpression element in array.Elements) Expression(element, IRConversionUse.Stored, array);
                    }
                    break;
                case IRArrayElement element:
                    Expression(element.Array);
                    Expression(element.Index, IRConversionUse.Index, element);
                    break;
                case IRConditional conditional:
                    Expression(conditional.Condition);
                    Expression(conditional.WhenTrue, IRConversionUse.Branch, conditional, conditional.WhenFalse);
                    Expression(conditional.WhenFalse, IRConversionUse.Branch, conditional, conditional.WhenTrue);
                    break;
                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) Expression(effect);
                    // The value of the sequence goes where the sequence goes.
                    Expression(sequence.Value, use, parent, other);
                    break;
                default:
                    foreach (IRExpression child in IRWalk.Children(expression)) Expression(child);
                    break;
            }
        }

        public void Statement(IRStatement? statement)
        {
            switch (statement)
            {
                case IRBlock block:
                    foreach (IRStatement child in block.Statements) Statement(child);
                    break;
                case IRJumpBlock block:
                    foreach (IRStatement child in block.Statements) Statement(child);
                    break;
                case IRJumpStates states:
                    foreach (IRBlock part in states.Parts) Statement(part);
                    break;
                case IRExpressionStatement expressionStatement:
                    Expression(expressionStatement.Expression);
                    break;
                case IRLocalDeclaration declaration:
                    Expression(declaration.Initializer, IRConversionUse.Stored);
                    break;
                case IRIf conditional:
                    Expression(conditional.Condition);
                    Statement(conditional.WhenTrue);
                    Statement(conditional.WhenFalse);
                    break;
                case IRWhile loop:
                    Expression(loop.Condition);
                    Statement(loop.Body);
                    break;
                case IRDoWhile loop:
                    Statement(loop.Body);
                    Expression(loop.Condition);
                    break;
                case IRFor loop:
                    foreach (IRStatement initializer in loop.Initializers) Statement(initializer);
                    Expression(loop.Condition);
                    foreach (IRExpression increment in loop.Increments) Expression(increment);
                    Statement(loop.Body);
                    break;
                case IRSwitch switchStatement:
                    Expression(switchStatement.Value);
                    foreach (IRSwitchSection section in switchStatement.Sections)
                    {
                        foreach (IRStatement child in section.Body) Statement(child);
                    }
                    break;
                case IRReturn returned:
                    Expression(returned.Value, returned.Value != null && ReferenceEquals(returned.Value.Type, _method.ReturnType) ? IRConversionUse.Stored : IRConversionUse.Other);
                    break;
                case IRThrow thrown:
                    Expression(thrown.Value);
                    break;
                case IRTry tryStatement:
                    Statement(tryStatement.Body);
                    foreach (IRCatch handler in tryStatement.Catches) Statement(handler.Body);
                    Statement(tryStatement.Finally);
                    break;
                case IRUsing usingStatement:
                    Expression(usingStatement.Resource);
                    Statement(usingStatement.Body);
                    Statement(usingStatement.Dispose);
                    break;
                case IRLock lockStatement:
                    Expression(lockStatement.Resource);
                    Statement(lockStatement.Body);
                    break;
            }
        }
    }
}
