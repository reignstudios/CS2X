namespace CS2X.IntermediateSyntax;

/// <summary>Small queries over IR trees shared by the loader and the emitters.</summary>
public static class IRAnalysis
{
    /// <summary>
    /// True when evaluating the expression has no side effects and reads no storage: its value cannot
    /// change no matter what is evaluated around it.
    /// </summary>
    public static bool IsConstant(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsConstant(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>
    /// True when the expression can be evaluated more than once with the same result and without side
    /// effects, as long as no assignment or call happens in between: literals, locals, parameters,
    /// <c>this</c> and field chains over those.
    /// </summary>
    public static bool IsRepeatable(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return true;
            case IRFieldAccess field:
                // A static field is read where it is: static constructors ran when the program started.
                return field.Instance == null || IsRepeatable(field.Instance);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsRepeatable(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>
    /// True when evaluating <paramref name="other"/> cannot change the value the expression gives:
    /// a constant, <c>this</c> where it is no struct (a reference, or the value of a primitive
    /// type, which no method of one assigns), or a local or by-value parameter of the method that
    /// <paramref name="other"/> does not write (it does not assign it, pass it by reference or
    /// call a method of a struct on it), also behind a numeric conversion or an upcast. Anything
    /// else can be changed by something this does not see.
    ///
    /// This is the question behind "one operand changes what another reads", asked wherever a
    /// part of an expression is evaluated at another moment than C# evaluates it: by the lowered
    /// forms of the loader, which hold a part in a local only where the answer is no, and by every
    /// emitter where its target evaluates in an order of its own or needs a statement for a
    /// later part. An emitter adds what only its target knows (a variable it keeps in a holder,
    /// a struct that is an object) and asks here for the rest.
    /// </summary>
    public static bool IsUnchangedBy(IRExpression expression, IRExpression other)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRThis:
                // "this" of a struct is storage of the caller.
                return expression.Type.Kind != IRTypeKind.Struct;
            case IRLocalReference local:
                // What a ref local refers to is storage that other code reaches as well, and a
                // local that a ref local is another name for is written without being named.
                return !local.Local.IsByReference && !local.Local.IsAliased && !IRWalk.Writes(other, local.Local);
            case IRParameterReference parameter:
                // What a by-reference parameter refers to is storage of the caller.
                return !parameter.Parameter.IsByReference && !parameter.Parameter.IsAliased && !IRWalk.Writes(other, parameter.Parameter);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsUnchangedBy(cast.Operand, other);
            default:
                return false;
        }
    }

    /// <summary>The same for everything in <paramref name="others"/>.</summary>
    public static bool IsUnchangedBy(IRExpression expression, IReadOnlyList<IRExpression> others)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRThis:
                return expression.Type.Kind != IRTypeKind.Struct;
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsUnchangedBy(cast.Operand, others);
            case IRLocalReference:
            case IRParameterReference:
                foreach (IRExpression other in others)
                {
                    if (!IsUnchangedBy(expression, other)) return false;
                }
                return true;
            default:
                return false;
        }
    }

    /// <summary>True when evaluating the expression may change program state or fail.</summary>
    public static bool HasSideEffects(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return false;
            case IRFieldAccess field:
                return field.Instance != null && HasSideEffects(field.Instance);
            case IRArrayElement element:
                return HasSideEffects(element.Array) || HasSideEffects(element.Index);
            case IRUnary unary:
                return HasSideEffects(unary.Operand);
            case IRBinary binary:
                return HasSideEffects(binary.Left) || HasSideEffects(binary.Right);
            case IRConditional conditional:
                return HasSideEffects(conditional.Condition) || HasSideEffects(conditional.WhenTrue) || HasSideEffects(conditional.WhenFalse);
            case IRCast cast:
                return cast.Kind is IRCastKind.Downcast || HasSideEffects(cast.Operand);
            case IRIsInstance isInstance:
                return HasSideEffects(isInstance.Operand);
            case IRAsInstance asInstance:
                return HasSideEffects(asInstance.Operand);
            default:
                return true;
        }
    }

    /// <summary>
    /// True when a call of the method changes nothing its caller can see afterwards: its body is
    /// known and writes only its own locals and by-value parameters, and what it calls
    /// (non-virtually) is of the same kind. It may create objects whose constructors do no more
    /// than fill in the new object, as <c>throw new ...</c> does.
    /// </summary>
    public static bool ChangesNothing(IRMethod method)
    {
        return ChangesNothing(method, new Dictionary<IRMethod, bool>());
    }

    private static bool ChangesNothing(IRMethod method, Dictionary<IRMethod, bool> known)
    {
        if (known.TryGetValue(method, out bool result)) return result;
        // A method that is reached again while it is looked into counts as changing something.
        known[method] = false;
        result = ComputeChangesNothing(method, known);
        known[method] = result;
        return result;
    }

    private static bool ComputeChangesNothing(IRMethod method, Dictionary<IRMethod, bool> known)
    {
        if (method.Body == null || method.Kind is IRMethodKind.StaticConstructor or IRMethodKind.DelegateInvoke) return false;
        // A constructor of a class fills in an object nothing else has seen yet, and nothing else
        // sees it unless something that is not the object is written, which is refused below.
        bool fillsThis = method.Kind == IRMethodKind.Constructor && method.DeclaringType.IsReferenceType;

        bool IsOwn(IRExpression storage)
        {
            switch (storage)
            {
                case IRLocalReference local:
                    return !local.Local.IsByReference;
                case IRParameterReference parameter:
                    return !parameter.Parameter.IsByReference;
                case IRFieldAccess { Instance: IRThis } when fillsThis:
                    return true;
                case IRFieldAccess { Instance: { } instance }:
                    return instance.Type.IsValueType && IsOwn(instance);
                default:
                    return false;
            }
        }


        foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
        {
            switch (expression)
            {
                case IRCall call:
                    if (call.IsVirtual) return false;
                    // A constructor called by a constructor (base, this) fills in the same new object.
                    if (call.Method.Kind == IRMethodKind.Constructor && !(fillsThis && call.Instance is IRThis)) return false;
                    if (!ChangesNothing(call.Method, known)) return false;
                    break;
                case IRNewObject creation:
                    if (!creation.Type.IsReferenceType) return false;
                    if (creation.Constructor != null && !ChangesNothing(creation.Constructor, known)) return false;
                    break;
                case IRAssignment assignment:
                    if (!IsOwn(assignment.Target)) return false;
                    break;
                case IRCompoundAssignment compound:
                    if (!IsOwn(compound.Target)) return false;
                    break;
                case IRIncrement increment:
                    if (!IsOwn(increment.Target)) return false;
                    break;

            }
        }
        return true;
    }

    /// <summary>
    /// True when the expression changes nothing but locals and by-value parameters of its own
    /// method, which are added to <paramref name="written"/>: it makes no call, creates nothing and
    /// writes no field, no array element and nothing a parameter refers to.
    /// </summary>
    private static bool WritesOnlyOwnVariables(IRExpression expression, List<object> written)
    {
        foreach (IRExpression node in IRWalk.DescendantsAndSelf(expression))
        {
            IRExpression? target = node switch
            {
                IRAssignment assignment => assignment.Target,
                IRCompoundAssignment compound => compound.Target,
                IRIncrement increment => increment.Target,
                _ => null
            };
            switch (node)
            {
                case IRCall:
                case IRNewObject:
                case IRNewArray:
                case IRDelegateCreation:
                    return false;
            }
            if (target == null) continue;
            // The variable itself, or a field of a struct that is in it.
            object? variable = target is IRSequence ? null : IRWalk.Root(target);
            if (variable is null or IRParameter { IsByReference: true } or IRLocal { IsByReference: true }) return false;
            written.Add(variable);
        }
        return true;
    }

    /// <summary>
    /// True when the expression only reads (no side effect, no way to fail) and
    /// <paramref name="other"/> changes nothing but variables of the method that the expression
    /// does not read: a field read next to <c>i++</c>.
    /// </summary>
    private static bool OnlyReadsBeside(IRExpression expression, IRExpression other)
    {
        if (HasSideEffects(expression) || FailuresOf(expression) != Failures.None) return false;
        var written = new List<object>();
        if (!WritesOnlyOwnVariables(other, written)) return false;
        foreach (IRExpression node in IRWalk.DescendantsAndSelf(expression))
        {
            object? variable = node switch
            {
                IRLocalReference local => local.Local,
                IRParameterReference parameter => parameter.Parameter,
                _ => null
            };
            if (variable is IRParameter { IsByReference: true } or IRLocal { IsByReference: true }) return false;
            if (variable != null && written.Contains(variable)) return false;
        }
        return true;
    }

    /// <summary>
    /// True when a program can tell which of two expressions is evaluated first. It cannot when one
    /// of them only computes with variables of its own method that the other does not change, when
    /// one only reads and the other changes nothing but variables of the method it does not read, or
    /// when neither changes anything and they cannot fail in two different ways.
    /// </summary>
    public static bool OrderMatters(IRExpression first, IRExpression second)
    {
        if (IsApart(first, second) || IsApart(second, first)) return false;
        if (OnlyReadsBeside(first, second) || OnlyReadsBeside(second, first)) return false;
        if (HasSideEffects(first) || HasSideEffects(second)) return true;

        Failures firstFailures = FailuresOf(first);
        Failures secondFailures = FailuresOf(second);
        if (firstFailures == Failures.None || secondFailures == Failures.None) return false;
        // Both can fail. The same single way gives the same failure whichever comes first.
        return firstFailures != secondFailures || (firstFailures & (firstFailures - 1)) != Failures.None;
    }

    /// <summary>
    /// True when the expression changes nothing, cannot fail, and reads only locals and by-value
    /// parameters that <paramref name="other"/> does not change: nothing <paramref name="other"/>
    /// does reaches it, and it does nothing <paramref name="other"/> can see.
    /// </summary>
    private static bool IsApart(IRExpression expression, IRExpression other)
    {
        var variables = new List<object>();
        if (!ReadsOnlyOwnVariables(expression, variables)) return false;
        foreach (object variable in variables)
        {
            if (IRWalk.Writes(other, variable)) return false;
        }
        return true;
    }

    private static bool ReadsOnlyOwnVariables(IRExpression expression, List<object> variables)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRLocalReference local:
                // What a ref local refers to is storage that other code reaches as well.
                if (local.Local.IsByReference) return false;
                variables.Add(local.Local);
                return true;
            case IRParameterReference parameter:
                // What a by-reference parameter refers to is storage of the caller.
                if (parameter.Parameter.IsByReference) return false;
                variables.Add(parameter.Parameter);
                return true;
            case IRThis:
                // The reference itself. "this" of a struct is storage of the caller.
                return expression.Type.IsReferenceType;
            case IRFieldAccess { Instance: { } instance }:
                return instance.Type.IsValueType && ReadsOnlyOwnVariables(instance, variables);
            case IRUnary unary:
                return ReadsOnlyOwnVariables(unary.Operand, variables);
            case IRBinary binary:
                return binary.Operator is not (IRBinaryOperator.Divide or IRBinaryOperator.Remainder)
                    && ReadsOnlyOwnVariables(binary.Left, variables) && ReadsOnlyOwnVariables(binary.Right, variables);
            case IRConditional conditional:
                return ReadsOnlyOwnVariables(conditional.Condition, variables)
                    && ReadsOnlyOwnVariables(conditional.WhenTrue, variables)
                    && ReadsOnlyOwnVariables(conditional.WhenFalse, variables);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return ReadsOnlyOwnVariables(cast.Operand, variables);
            default:
                return false;
        }
    }

    [Flags]
    private enum Failures
    {
        None = 0,
        Null = 1,
        Range = 2,
        Divide = 4
    }

    /// <summary>The ways an expression without side effects can fail: a null reference, an index out of range, a division by zero.</summary>
    private static Failures FailuresOf(IRExpression expression)
    {
        Failures result = Failures.None;
        foreach (IRExpression node in IRWalk.DescendantsAndSelf(expression))
        {
            switch (node)
            {
                case IRArrayElement:
                    result |= Failures.Null | Failures.Range;
                    break;
                case IRFieldAccess { Instance: { } instance } when instance.Type.IsReferenceType && instance is not IRThis:
                    result |= Failures.Null;
                    break;
                case IRBinary { Operator: IRBinaryOperator.Divide or IRBinaryOperator.Remainder }:
                    result |= Failures.Divide;
                    break;
            }
        }
        return result;
    }
}
