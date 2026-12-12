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
    public IRExpression Expression { get; internal set; }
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
    public IRExpression? Initializer { get; internal set; }
}

public sealed class IRIf : IRStatement
{
    public IRIf(IRExpression condition, IRStatement whenTrue, IRStatement? whenFalse)
    {
        Condition = condition;
        WhenTrue = whenTrue;
        WhenFalse = whenFalse;
    }

    public IRExpression Condition { get; internal set; }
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

    public IRExpression Condition { get; internal set; }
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
    public IRExpression Condition { get; internal set; }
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
    public IRExpression Value { get; internal set; }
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
    public IRExpression? Value { get; internal set; }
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
    public IRExpression? Value { get; internal set; }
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

/// <summary>
/// A using statement, or a using declaration together with the rest of its block: whichever way
/// control leaves <see cref="Body"/> (falling out of it, return, break, continue, goto or an
/// exception), <see cref="Dispose"/> runs once, and an exception then continues on its way.
/// It means exactly "try { Body } finally { Dispose }", and a target may lower it so. It is a
/// statement of its own because a target can do better than that: what must run is one known
/// call on one value, which needs less than a finally block that can hold anything (the C
/// emitter enters no try statement for it).
///
/// The loader has resolved everything: <see cref="Resource"/> is storage that already holds the
/// resource (the variable of a declaration, or a temporary for "using (expression)") and that
/// nothing assigns while the body runs; <see cref="Dispose"/> is ordinary IR that calls
/// <see cref="DisposeMethod"/> on it, inside a null test when the resource is a reference that
/// may be null. Interfaces are Type Classes, so IDisposable.Dispose is bound here, at compile
/// time, to the implementation of the resource's static type: a direct call for a struct (on the
/// variable itself, nothing is boxed) and for a class whose implementation is not virtual or
/// that is sealed, a virtual call otherwise.
///
/// "using (A a = ..., b = ...)" is one IRUsing inside the other, so b is disposed before a.
/// </summary>
public sealed class IRUsing : IRStatement
{
    public IRUsing(IRExpression resource, IRMethod disposeMethod, bool isVirtualDispose, IRStatement dispose)
    {
        Resource = resource;
        DisposeMethod = disposeMethod;
        IsVirtualDispose = isVirtualDispose;
        Dispose = dispose;
    }

    /// <summary>The storage that holds the resource: a local, or a field of a closure environment.</summary>
    public IRExpression Resource { get; internal set; }

    /// <summary>The Dispose implementation of the resource's static type.</summary>
    public IRMethod DisposeMethod { get; }

    /// <summary>True when the call goes through the virtual table (a virtual Dispose of a class).</summary>
    public bool IsVirtualDispose { get; }

    public IRBlock Body { get; } = new();

    /// <summary>What runs when the body is left: the call of <see cref="DisposeMethod"/> on <see cref="Resource"/>, null-tested where needed.</summary>
    public IRStatement Dispose { get; }
}

/// <summary>
/// A lock statement: the lock of <see cref="Resource"/> is entered, <see cref="Body"/> runs, and
/// whichever way control leaves the body (falling out of it, return, break, continue, goto or an
/// exception) the lock is exited once. A thread that already holds the lock enters it again.
///
/// <see cref="Resource"/> is a temporary that already holds the object, so what is exited is what
/// was entered even when the body assigns the variable the object came from.
///
/// There are two kinds, as in C#. When the static type of the object is System.Threading.Lock
/// (<see cref="IsLockObject"/>), the lock is that object itself. For any other object it is the
/// monitor of the object (System.Threading.Monitor.Enter and Exit), which a target has to keep
/// somewhere outside the object, since CS2X objects have no room for it.
///
/// In a program that cannot start a thread (<see cref="IRProgram.CanStartThreads"/> is false) a
/// lock can never be contended, so a target may emit the body alone, unless the program looks at
/// who holds a lock (<see cref="IRProgram.ObservesLocks"/>).
/// </summary>
public sealed class IRLock : IRStatement
{
    public IRLock(IRExpression resource, bool isLockObject)
    {
        Resource = resource;
        IsLockObject = isLockObject;
    }

    /// <summary>The temporary that holds the locked object.</summary>
    public IRExpression Resource { get; internal set; }

    /// <summary>True when the object is a System.Threading.Lock, false when its monitor is used.</summary>
    public bool IsLockObject { get; }

    public IRBlock Body { get; } = new();
}
