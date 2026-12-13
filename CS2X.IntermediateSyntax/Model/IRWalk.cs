namespace CS2X.IntermediateSyntax;

/// <summary>Tree walks over IR statements and expressions, for every emitter.</summary>
public static class IRWalk
{
    public static IEnumerable<IRExpression> Children(IRExpression expression)
    {
        switch (expression)
        {
            case IRFieldAccess field:
                if (field.Instance != null) yield return field.Instance;
                break;
            case IRArrayElement element:
                yield return element.Array;
                yield return element.Index;
                break;
            case IRCall call:
                if (call.Instance != null) yield return call.Instance;
                foreach (IRExpression argument in call.Arguments) yield return argument;
                break;
            case IRNewObject creation:
                foreach (IRExpression argument in creation.Arguments) yield return argument;
                break;
            case IRNewArray array:
                yield return array.Length;
                if (array.Elements != null)
                {
                    foreach (IRExpression element in array.Elements) yield return element;
                }
                break;
            case IRUnary unary:
                yield return unary.Operand;
                break;
            case IRBinary binary:
                yield return binary.Left;
                yield return binary.Right;
                break;
            case IRAssignment assignment:
                yield return assignment.Target;
                yield return assignment.Value;
                break;
            case IRCompoundAssignment compound:
                yield return compound.Target;
                yield return compound.Value;
                break;
            case IRIncrement increment:
                yield return increment.Target;
                break;
            case IRConditional conditional:
                yield return conditional.Condition;
                yield return conditional.WhenTrue;
                yield return conditional.WhenFalse;
                break;
            case IRCast cast:
                yield return cast.Operand;
                break;
            case IRIsInstance isInstance:
                yield return isInstance.Operand;
                break;
            case IRAsInstance asInstance:
                yield return asInstance.Operand;
                break;
            case IRDelegateCreation creation:
                if (creation.Target != null) yield return creation.Target;
                break;
            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) yield return effect;
                yield return sequence.Value;
                break;
        }
    }

    public static IEnumerable<IRExpression> DescendantsAndSelf(IRExpression expression)
    {
        yield return expression;
        foreach (IRExpression child in Children(expression))
        {
            foreach (IRExpression descendant in DescendantsAndSelf(child)) yield return descendant;
        }
    }

    /// <summary>The expressions directly owned by a statement and by every statement nested in it.</summary>
    public static IEnumerable<IRExpression> TopLevelExpressions(IRStatement? statement)
    {
        switch (statement)
        {
            case IRBlock block:
                foreach (IRStatement child in block.Statements)
                {
                    foreach (IRExpression expression in TopLevelExpressions(child)) yield return expression;
                }
                break;
            case IRJumpBlock block:
                foreach (IRStatement child in block.Statements)
                {
                    foreach (IRExpression expression in TopLevelExpressions(child)) yield return expression;
                }
                break;
            case IRJumpStates states:
                foreach (IRBlock part in states.Parts)
                {
                    foreach (IRExpression expression in TopLevelExpressions(part)) yield return expression;
                }
                break;
            case IRExpressionStatement expressionStatement:
                yield return expressionStatement.Expression;
                break;
            case IRLocalDeclaration declaration:
                if (declaration.Initializer != null) yield return declaration.Initializer;
                break;
            case IRIf conditional:
                yield return conditional.Condition;
                foreach (IRExpression expression in TopLevelExpressions(conditional.WhenTrue)) yield return expression;
                foreach (IRExpression expression in TopLevelExpressions(conditional.WhenFalse)) yield return expression;
                break;
            case IRWhile loop:
                yield return loop.Condition;
                foreach (IRExpression expression in TopLevelExpressions(loop.Body)) yield return expression;
                break;
            case IRDoWhile loop:
                foreach (IRExpression expression in TopLevelExpressions(loop.Body)) yield return expression;
                yield return loop.Condition;
                break;
            case IRFor loop:
                foreach (IRStatement initializer in loop.Initializers)
                {
                    foreach (IRExpression expression in TopLevelExpressions(initializer)) yield return expression;
                }
                if (loop.Condition != null) yield return loop.Condition;
                foreach (IRExpression increment in loop.Increments) yield return increment;
                foreach (IRExpression expression in TopLevelExpressions(loop.Body)) yield return expression;
                break;
            case IRSwitch switchStatement:
                yield return switchStatement.Value;
                foreach (IRSwitchSection section in switchStatement.Sections)
                {
                    foreach (IRStatement child in section.Body)
                    {
                        foreach (IRExpression expression in TopLevelExpressions(child)) yield return expression;
                    }
                }
                break;
            case IRReturn returned:
                if (returned.Value != null) yield return returned.Value;
                break;
            case IRThrow thrown:
                if (thrown.Value != null) yield return thrown.Value;
                break;
            case IRTry tryStatement:
                foreach (IRExpression expression in TopLevelExpressions(tryStatement.Body)) yield return expression;
                foreach (IRCatch handler in tryStatement.Catches)
                {
                    foreach (IRExpression expression in TopLevelExpressions(handler.Body)) yield return expression;
                }
                foreach (IRExpression expression in TopLevelExpressions(tryStatement.Finally)) yield return expression;
                break;
            case IRUsing usingStatement:
                yield return usingStatement.Resource;
                foreach (IRExpression expression in TopLevelExpressions(usingStatement.Body)) yield return expression;
                foreach (IRExpression expression in TopLevelExpressions(usingStatement.Dispose)) yield return expression;
                break;
            case IRLock lockStatement:
                yield return lockStatement.Resource;
                foreach (IRExpression expression in TopLevelExpressions(lockStatement.Body)) yield return expression;
                break;
        }
    }

    /// <summary>A statement and every statement nested in it.</summary>
    public static IEnumerable<IRStatement> StatementsAndSelf(IRStatement? statement)
    {
        if (statement == null) yield break;
        yield return statement;
        IEnumerable<IRStatement?> children = statement switch
        {
            IRBlock block => block.Statements,
            IRJumpBlock block => block.Statements,
            IRJumpStates states => states.Parts,
            IRIf conditional => new[] { conditional.WhenTrue, conditional.WhenFalse },
            IRWhile loop => new[] { loop.Body },
            IRDoWhile loop => new[] { loop.Body },
            IRFor loop => loop.Initializers.Append(loop.Body),
            IRSwitch switchStatement => switchStatement.Sections.SelectMany(section => section.Body),
            IRTry tryStatement => tryStatement.Catches.Select(handler => (IRStatement?)handler.Body).Prepend(tryStatement.Body).Append(tryStatement.Finally),
            IRUsing usingStatement => new[] { usingStatement.Body, usingStatement.Dispose },
            IRLock lockStatement => new[] { lockStatement.Body },
            _ => Array.Empty<IRStatement?>()
        };
        foreach (IRStatement? child in children)
        {
            foreach (IRStatement nested in StatementsAndSelf(child)) yield return nested;
        }
    }

    /// <summary>
    /// Replaces statements where they stand, in a list or as the body of an "if" or of a loop:
    /// <paramref name="replace"/> is asked for every statement of the list and for every
    /// statement nested in one, the nested ones first, and what it returns stands there.
    /// </summary>
    internal static void Replace(List<IRStatement> statements, Func<IRStatement, IRStatement> replace)
    {
        for (int i = 0; i < statements.Count; i++) statements[i] = Replace(statements[i], replace);
    }

    /// <summary>Replaces what is nested in a statement, then the statement itself.</summary>
    internal static IRStatement Replace(IRStatement statement, Func<IRStatement, IRStatement> replace)
    {
        switch (statement)
        {
            case IRBlock block:
                Replace(block.Statements, replace);
                break;
            case IRJumpBlock block:
                Replace(block.Statements, replace);
                break;
            case IRJumpStates states:
                foreach (IRBlock part in states.Parts) Replace(part.Statements, replace);
                break;
            case IRIf conditional:
                conditional.WhenTrue = Replace(conditional.WhenTrue, replace);
                if (conditional.WhenFalse != null) conditional.WhenFalse = Replace(conditional.WhenFalse, replace);
                break;
            case IRWhile loop:
                loop.Body = Replace(loop.Body, replace);
                break;
            case IRDoWhile loop:
                loop.Body = Replace(loop.Body, replace);
                break;
            case IRFor loop:
                Replace(loop.Initializers, replace);
                loop.Body = Replace(loop.Body, replace);
                break;
            case IRSwitch switchStatement:
                foreach (IRSwitchSection section in switchStatement.Sections) Replace(section.Body, replace);
                break;
            case IRTry tryStatement:
                Replace(tryStatement.Body.Statements, replace);
                foreach (IRCatch handler in tryStatement.Catches) Replace(handler.Body.Statements, replace);
                if (tryStatement.Finally != null) Replace(tryStatement.Finally.Statements, replace);
                break;
            case IRUsing usingStatement:
                Replace(usingStatement.Body.Statements, replace);
                break;
            case IRLock lockStatement:
                Replace(lockStatement.Body.Statements, replace);
                break;
        }
        return replace(statement);
    }

    public static IEnumerable<IRExpression> AllExpressions(IRStatement? statement)
    {
        foreach (IRExpression top in TopLevelExpressions(statement))
        {
            foreach (IRExpression expression in DescendantsAndSelf(top)) yield return expression;
        }
    }

    /// <summary>
    /// The variable (an <see cref="IRLocal"/> or <see cref="IRParameter"/>) whose storage an expression
    /// designates, looking through fields of value types. Null when the storage is not a variable.
    /// </summary>
    public static object? Root(IRExpression expression)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return local.Local;
            case IRParameterReference parameter:
                return parameter.Parameter;
            case IRFieldAccess { Instance: { } instance } when instance.Type.IsValueType:
                return Root(instance);
            case IRSequence sequence:
                return Root(sequence.Value);
            default:
                return null;
        }
    }

    /// <summary>True when evaluating the expression may change the given variable.</summary>
    public static bool Writes(IRExpression expression, object variable)
    {
        switch (expression)
        {
            case IRAssignment assignment:
                if (ReferenceEquals(Root(assignment.Target), variable)) return true;
                break;
            case IRCompoundAssignment compound:
                if (ReferenceEquals(Root(compound.Target), variable)) return true;
                break;
            case IRIncrement increment:
                if (ReferenceEquals(Root(increment.Target), variable)) return true;
                break;
            case IRCall call:
                if (PassesByReference(call.Method, call.Arguments, variable)) return true;
                if (call.Instance != null && call.Method.DeclaringType.Kind == IRTypeKind.Struct
                    && ReferenceEquals(Root(call.Instance), variable))
                {
                    return true;
                }
                break;
            case IRNewObject { Constructor: { } constructor } creation:
                if (PassesByReference(constructor, creation.Arguments, variable)) return true;
                break;
        }

        foreach (IRExpression child in Children(expression))
        {
            if (Writes(child, variable)) return true;
        }
        return false;
    }

    private static bool PassesByReference(IRMethod method, IReadOnlyList<IRExpression> arguments, object variable)
    {
        for (int i = 0; i < arguments.Count && i < method.Parameters.Count; i++)
        {
            if (method.Parameters[i].IsByReference && ReferenceEquals(Root(arguments[i]), variable)) return true;
        }
        return false;
    }
}
