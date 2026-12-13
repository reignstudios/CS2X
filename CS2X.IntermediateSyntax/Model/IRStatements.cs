namespace CS2X.IntermediateSyntax;

public abstract class IRStatement
{
    public IRSourceLocation? Location { get; set; }
}

public sealed class IRBlock : IRStatement
{
    public IRBlock() => Statements = new List<IRStatement>();

    /// <summary>A block over a list that something else holds as well: the body of a switch section as a branch of its chain (<see cref="IRSwitchChain"/>).</summary>
    internal IRBlock(List<IRStatement> statements) => Statements = statements;

    public List<IRStatement> Statements { get; }

    /// <summary>
    /// True for a block the program wrote as a statement of its own ("{ ... }" between other
    /// statements), which is a scope of its own in C#. False for the body of another statement
    /// and for a block the loader made. A target with block scope writes braces for it.
    /// </summary>
    public bool IsWritten { get; internal set; }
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
/// marks where the program declared it and where it is initialized. A target that declares its
/// variables at the top of a function writes nothing for one without an initializer; a target
/// with block scope can declare the local here (<see cref="IRLocalScope.Of"/>).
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
    public IRStatement WhenTrue { get; internal set; }
    public IRStatement? WhenFalse { get; internal set; }

    /// <summary>
    /// Where this is the test of a section of a switch that is a chain of tests
    /// (<see cref="IRSwitchChain"/>): the value and the constants <see cref="Condition"/>
    /// compares. Null for every other <c>if</c>.
    /// </summary>
    public IRSwitchTest? SwitchTest { get; internal set; }
}

public sealed class IRWhile : IRStatement
{
    public IRWhile(IRExpression condition, IRStatement body)
    {
        Condition = condition;
        Body = body;
    }

    public IRExpression Condition { get; internal set; }
    public IRStatement Body { get; internal set; }
}

public sealed class IRDoWhile : IRStatement
{
    public IRDoWhile(IRStatement body, IRExpression condition)
    {
        Body = body;
        Condition = condition;
    }

    public IRStatement Body { get; internal set; }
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

/// <summary>
/// A switch over an integral value. Sections never fall through. It is the direct form of its
/// place; the lowered form is a chain of tests (<see cref="Chain"/>), for a language that has no
/// switch, or none over the type of the value.
/// </summary>
public sealed class IRSwitch : IRStatement
{
    public IRSwitch(IRExpression value) => Value = value;
    public IRExpression Value { get; internal set; }
    public List<IRSwitchSection> Sections { get; } = new();

    /// <summary>
    /// The switch in both forms (<see cref="IRSwitchChain"/>). Null only for a switch that was
    /// not made by the loader.
    /// </summary>
    public IRSwitchChain? Chain { get; internal set; }

    /// <summary>
    /// True once the jumps into the sections of this switch ("goto case", "goto default") are in
    /// their lowered form (<see cref="IRJumps"/>): a goto then names this switch and the section
    /// it enters (<see cref="IRGoto.Target"/>, <see cref="IRGoto.Section"/>), which means that
    /// the switch runs again as if its value selected that section.
    /// </summary>
    public bool IsReentered { get; internal set; }
}

/// <summary>
/// Leaves the nearest loop or switch of C# around it. Once the switch it leaves is a chain of
/// tests (<see cref="IRSwitchChain"/>), which is nothing a break can leave, <see cref="Target"/>
/// names the block it leaves.
/// </summary>
public sealed class IRBreak : IRStatement
{
    /// <summary>
    /// Null for a break of a loop or of a switch that is a switch. For a break of a switch in
    /// its lowered form, the block around the chain: the break continues after that block.
    /// </summary>
    public IRJumpBlock? Target { get; internal set; }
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

/// <summary>
/// A jump to a label. In the direct form the label is an <see cref="IRLabel"/> somewhere in the
/// method. Once the place of the label is in its lowered form (<see cref="IRJumps"/>) the label
/// is gone and <see cref="Target"/> says what the jump does.
/// </summary>
public sealed class IRGoto : IRStatement
{
    public IRGoto(string label) => Label = label;
    public string Label { get; }

    /// <summary>
    /// Null in the direct form. In the lowered form the statement the jump is about, which is
    /// always around the jump: an <see cref="IRJumpBlock"/> that it leaves (or starts again when
    /// the block is a loop), an <see cref="IRJumpStates"/> that it continues at
    /// <see cref="Part"/>, or an <see cref="IRSwitch"/> that it runs again at <see cref="Section"/>.
    /// </summary>
    public IRStatement? Target { get; internal set; }

    /// <summary>The part of an <see cref="IRJumpStates"/> the jump continues at.</summary>
    public int Part { get; internal set; }

    /// <summary>The section of an <see cref="IRSwitch"/> the jump enters.</summary>
    public IRSwitchSection? Section { get; internal set; }
}

/// <summary>
/// Statements that a jump leaves or starts again: what a label is in the lowered form of its
/// jumps (<see cref="IRJumps"/>), and what a switch is in its lowered form, where its "break"
/// leaves the chain of tests and its "goto case" starts the chain again
/// (<see cref="IRSwitchChain"/>). It stands in a method body only where an emitter took that form.
///
/// A block that is not a loop runs its statements, and a goto whose <see cref="IRGoto.Target"/>
/// it is continues with the statement after the block: the label stood there. A block that is a
/// loop runs its statements once, and such a goto starts them again: the label stood at its
/// start. A "break" or "continue" of C# inside never means this block, unless it is a break
/// that names it (<see cref="IRBreak.Target"/>); it means the loop or the switch of C# it meant
/// before.
/// </summary>
public sealed class IRJumpBlock : IRStatement
{
    internal IRJumpBlock(bool isLoop) => IsLoop = isLoop;

    /// <summary>True when a jump to the block starts it again, false when a jump leaves it.</summary>
    public bool IsLoop { get; }

    public List<IRStatement> Statements { get; } = new();
}

/// <summary>
/// The lowered form of the labels of one list of statements whose jumps cannot be nested blocks
/// and loops (a jump into statements that a jump backward repeats). The list is cut at every
/// label into <see cref="Parts"/>: the first part is what stood before the first label, and part
/// n is what stood after the n-th label. The parts run one after the other, as the statements
/// did, and the statement ends after the last. A goto whose <see cref="IRGoto.Target"/> this is
/// continues at the start of the part <see cref="IRGoto.Part"/> says. A target writes it with a
/// variable for the part and a loop (a switch that falls through in a loop, or a chain of tests).
/// </summary>
public sealed class IRJumpStates : IRStatement
{
    internal IRJumpStates()
    {
    }

    public List<IRBlock> Parts { get; } = new();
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

    /// <summary>The statement in both forms: this one, and the one of a build without try and catch.</summary>
    public IRWithoutCatch? WithoutCatch { get; internal set; }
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

    /// <summary>The statement in both forms: this one, and the one of a build without try and catch.</summary>
    public IRWithoutCatch? WithoutCatch { get; internal set; }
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

    /// <summary>
    /// The statement in both forms: this one, and the one of a build without try and catch,
    /// where no jump leaves the body (the lock statement of that form names the same helper).
    /// </summary>
    public IRWithoutCatch? WithoutCatch { get; internal set; }
}
