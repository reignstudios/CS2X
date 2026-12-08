namespace CS2X.IntermediateSyntax;

public abstract class IRStatement
{
    public IRSourceLocation? Location { get; set; }
}

public sealed class IRBlock : IRStatement
{
    public List<IRStatement> Statements { get; } = new();
}

public sealed class IREmptyStatement : IRStatement
{
}

public sealed class IRExpressionStatement : IRStatement
{
    public IRExpressionStatement(IRExpression expression) => Expression = expression;
    public IRExpression Expression { get; }
}

/// <summary>
/// Declares a source local. The local itself lives in <see cref="IRMethod.Locals"/>; this statement
/// only marks where it is initialized. Without an initializer it is a no-op for most targets.
/// </summary>
public sealed class IRLocalDeclaration : IRStatement
{
    public IRLocalDeclaration(IRLocal local, IRExpression? initializer)
    {
        Local = local;
        Initializer = initializer;
    }

    public IRLocal Local { get; }
    public IRExpression? Initializer { get; }
}

public sealed class IRIf : IRStatement
{
    public IRIf(IRExpression condition, IRStatement whenTrue, IRStatement? whenFalse)
    {
        Condition = condition;
        WhenTrue = whenTrue;
        WhenFalse = whenFalse;
    }

    public IRExpression Condition { get; }
    public IRStatement WhenTrue { get; }
    public IRStatement? WhenFalse { get; }
}

public sealed class IRWhile : IRStatement
{
    public IRWhile(IRExpression condition, IRStatement body)
    {
        Condition = condition;
        Body = body;
    }

    public IRExpression Condition { get; }
    public IRStatement Body { get; }
}

public sealed class IRDoWhile : IRStatement
{
    public IRDoWhile(IRStatement body, IRExpression condition)
    {
        Body = body;
        Condition = condition;
    }

    public IRStatement Body { get; }
    public IRExpression Condition { get; }
}

public sealed class IRFor : IRStatement
{
    public List<IRStatement> Initializers { get; } = new();
    public IRExpression? Condition { get; set; }
    public List<IRExpression> Increments { get; } = new();
    public IRStatement Body { get; set; } = null!;
}

public sealed class IRSwitchSection
{
    /// <summary>Constant labels of this section. Empty when the section is only <c>default</c>.</summary>
    public List<IRLiteral> Labels { get; } = new();
    public bool IsDefault { get; set; }
    public List<IRStatement> Body { get; } = new();
}

/// <summary>A switch over an integral value. Sections never fall through.</summary>
public sealed class IRSwitch : IRStatement
{
    public IRSwitch(IRExpression value) => Value = value;
    public IRExpression Value { get; }
    public List<IRSwitchSection> Sections { get; } = new();
}

public sealed class IRBreak : IRStatement
{
}

public sealed class IRContinue : IRStatement
{
}

public sealed class IRReturn : IRStatement
{
    public IRReturn(IRExpression? value) => Value = value;
    public IRExpression? Value { get; }
}

public sealed class IRLabel : IRStatement
{
    public IRLabel(string name) => Name = name;
    public string Name { get; }
}

public sealed class IRGoto : IRStatement
{
    public IRGoto(string label) => Label = label;
    public string Label { get; }
}

/// <summary>Throws an exception object. A null value rethrows the exception of the enclosing catch.</summary>
public sealed class IRThrow : IRStatement
{
    public IRThrow(IRExpression? value) => Value = value;
    public IRExpression? Value { get; }
}

public sealed class IRCatch
{
    public IRCatch(IRType exceptionType, IRLocal? local, IRBlock body)
    {
        ExceptionType = exceptionType;
        Local = local;
        Body = body;
    }

    public IRType ExceptionType { get; }
    public IRLocal? Local { get; }
    public IRBlock Body { get; }
}

public sealed class IRTry : IRStatement
{
    public IRTry(IRBlock body) => Body = body;
    public IRBlock Body { get; }
    public List<IRCatch> Catches { get; } = new();
    public IRBlock? Finally { get; set; }
}
