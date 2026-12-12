using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

// -------------------------------------------------------------------------------------------------
// Threads
//
// A thread of the program is a thread of Java (cs2x.runtime.Threads). What a program gets
// depends on the program, which the loader has looked at (IRProgram.CanStartThreads,
// ObservesLocks):
//
//   the program                     what is emitted
//   cannot start a thread           nothing of this file: "lock" is its body alone, a
//                                   [ThreadStatic] field is an ordinary static field, a static
//                                   constructor runs behind a plain flag, Interlocked and
//                                   Volatile are their C# code. (A program that asks who holds
//                                   a lock, Monitor.IsEntered and the like, has real locks.)
//   can start a thread              everything below
//
//   lock (x) { A }                  "synchronized (x) { A }", the monitor of Java. A program that
//                                   calls Monitor.Enter, Exit or TryEnter itself cannot have
//                                   that, because Java has no way to enter a monitor in one
//                                   call and leave it in another: all its locks are locks of
//                                   the runtime, found through a table (cs2x.runtime.Monitors),
//                                   and "lock (x)" is enter, try { A } finally { exit }.
//   lock (x), x a Lock              x.lock(); try { A } finally { x.unlock(); }: a
//                                   System.Threading.Lock is a ReentrantLock of Java.
//   static constructors             a thread that needs a type whose static constructor another
//                                   thread is running waits for it, as in .NET. The use of an
//                                   initialized type costs the read of one volatile flag.
//   [ThreadStatic] fields           fields of one object for each thread and type, which a
//                                   ThreadLocal of the type holds. A constant initializer
//                                   applies on the main thread, as on the C target.
//   volatile fields                 volatile fields of Java.
//   Interlocked, Volatile           a call is the atomic operation the method names
//                                   ([CS2X.NativeAtomic], IRMethod.AtomicName) on the variable
//                                   itself, through a VarHandle of Java, in place of the
//                                   method's C# body. The variable is not copied into a holder
//                                   as for any other "ref" parameter, which would not be atomic.
//   the end of the program          "main" waits for the foreground threads and ends the
//                                   program with what Main returned; an exception nothing
//                                   catches ends it at once, in whatever thread it happens.
// -------------------------------------------------------------------------------------------------
public sealed partial class JavaEmitter
{
    /// <summary>The Java files of the runtime that only a program which uses System.Threading has (CS2XNativeSource items with this feature).</summary>
    private const string ThreadsFeature = "threads";

    /// <summary>The generated class that holds the VarHandles of the fields that atomic operations work on.</summary>
    private const string HandlesClass = JavaNames.RuntimeRoot + ".Handles";

    /// <summary>True when the program can start a thread: only then does anything in generated code differ.</summary>
    private bool Threaded => _program.CanStartThreads;

    /// <summary>True when "lock" takes its lock: the program can start a thread, or it asks who holds a lock.</summary>
    private bool RealLocks => _program.CanStartThreads || _program.ObservesLocks;

    /// <summary>
    /// True when the locks of objects are locks of the runtime, found through a table, and not
    /// the monitors of Java: the program calls Monitor.Enter, Exit or TryEnter itself.
    /// </summary>
    private bool _monitorTable;

    /// <summary>The fields atomic operations work on, with the name of the VarHandle of each.</summary>
    private readonly Dictionary<IRField, string> _handles = new();

    private void FindThreadSettings()
    {
        _monitorTable = _program.AllMethods.Any(method =>
            method.IsExtern && method.Name is "Enter" or "Exit" or "TryEnter" && method.DeclaringType.FullName == "System.Threading.Monitor");
    }

    // ---------------------------------------------------------------------------------------------
    // [ThreadStatic] fields
    // ---------------------------------------------------------------------------------------------

    /// <summary>True for a static field every thread has its own of.</summary>
    private bool IsPerThread(IRField field) => Threaded && field.IsThreadStatic;

    /// <summary>A static field as a storage location, with the call that runs the static constructor of its type where that is asked for.</summary>
    private string StaticField(IRField field, bool ask = true)
    {
        string owner = ask ? StaticOwner(field.DeclaringType) : _names.Type(field.DeclaringType);
        return IsPerThread(field) ? $"{owner}.$thread().{_names.Field(field)}" : $"{owner}.{_names.Field(field)}";
    }

    /// <summary>The class of the [ThreadStatic] fields of a type, and what gives the running thread its object of it.</summary>
    private void WritePerThread(JavaWriter w, IRType type, List<IRField> fields)
    {
        w.Line();
        w.Comment("The [ThreadStatic] fields: every thread has an object with its own.");
        w.Open("public static final class $PerThread");
        var initial = new List<string>();
        foreach (IRField field in fields)
        {
            string value = field.Type.Kind == IRTypeKind.Struct ? $" = new {_names.Type(field.Type)}()" : "";
            w.Line($"public {JType(field.Type)} {_names.Field(field)}{value};");
            if (field.ConstantInitializer != null) initial.Add($"this.{_names.Field(field)} = {Unwrap(Literal(field.Type, field.ConstantInitializer.Value))};");
        }
        if (initial.Count > 0)
        {
            w.Line();
            w.Comment("An initial value is that of the main thread; every other thread starts with zero, as in .NET.");
            w.Open("public $PerThread()");
            w.Open($"if ({Runtime}.Threads.isMain())");
            foreach (string line in initial) w.Line(line);
            w.Close();
            w.Close();
        }
        w.Close();
        w.Line();
        w.Open("public static final java.lang.ThreadLocal $perThread = new java.lang.ThreadLocal()");
        w.Open("protected java.lang.Object initialValue()");
        w.Line("return new $PerThread();");
        w.Close();
        w.Close(";");
        w.Line();
        w.Open("public static $PerThread $thread()");
        w.Line("return ($PerThread) $perThread.get();");
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Static constructors
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// "$init" of a type in a program that can start a thread. The static constructor runs
    /// once, inside a lock: another thread that needs the type waits there until it has run,
    /// and the thread that runs it passes (the lock is its own), so a cycle sees statics that
    /// are partly initialized, as in .NET. Once it has run, a use reads one volatile flag.
    /// </summary>
    private void WriteThreadedInit(JavaWriter w, IRType type)
    {
        w.Line();
        w.Line("public static boolean $ready;");
        w.Line("public static volatile boolean $done;");
        w.Line("public static final java.lang.Object $lock = new java.lang.Object();");
        w.Line();
        w.Comment("Runs the static constructor once; a thread that comes while another runs it waits. The result is null: a use of a static member is written through it.");
        w.Open($"public static {_names.Type(type)} $init()");
        w.Open("if (!$done)");
        w.Open("synchronized ($lock)");
        w.Open("if (!$ready)");
        w.Line("$ready = true;");
        w.Open("try");
        w.Line($"{_names.Method(type.StaticConstructor!)}();");
        w.Reopen("finally");
        w.Line("$done = true;");
        w.Close();
        w.Close();
        w.Close();
        w.Close();
        w.Line("return null;");
        w.Close();
    }

    /// <summary>
    /// The static methods a delegate is made from, of types with a static constructor. In a
    /// program with threads such a method asks for the static constructor when it is entered:
    /// the delegate may be made by the static constructor itself, which does not ask, and
    /// invoked by another thread while the static constructor still runs. .NET makes that
    /// thread wait at the call.
    /// </summary>
    private HashSet<IRMethod> DelegateTargets()
    {
        if (_delegateTargets != null) return _delegateTargets;
        var result = new HashSet<IRMethod>();
        foreach (IRMethod method in _types.SelectMany(type => type.Methods))
        {
            if (!HasBody(method)) continue;
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                if (expression is IRDelegateCreation { Target: null, Method: { IsStatic: true } target } && HasStaticConstructor(target.DeclaringType)) result.Add(target);
            }
        }
        _delegateTargets = result;
        return result;
    }

    private HashSet<IRMethod>? _delegateTargets;

    /// <summary>True for a method that makes sure, when it is entered, that the static constructor of its own type has run.</summary>
    private bool AsksOnEntry(IRMethod method)
    {
        IRType type = method.DeclaringType;
        if (!HasStaticConstructor(type) || ReferenceEquals(method, type.StaticConstructor)) return false;
        if (method.IsStatic) return Threaded && DelegateTargets().Contains(method);

        // An instance method of a value type can be the first code of the type that runs.
        return method.HasThis && method.Kind != IRMethodKind.Constructor && type.IsValueType && type.HasExplicitStaticConstructor;
    }

    // ---------------------------------------------------------------------------------------------
    // lock
    // ---------------------------------------------------------------------------------------------

    private void WriteLock(IRLock statement, JBlock block)
    {
        if (!RealLocks)
        {
            // One thread, and nobody asks who holds a lock: only the body is left.
            StatementList(statement.Body.Statements, block);
            return;
        }

        var before = new List<string>();
        string resource = Unwrap(Expr(statement.Resource, before));
        Lines(block, before);

        if (!statement.IsLockObject && !_monitorTable)
        {
            var locked = new JSynchronized(resource);
            StatementList(statement.Body.Statements, locked.Body);
            block.Add(locked);
            return;
        }

        // Entered before the try statement: a lock that could not be entered is not left.
        block.Add(statement.IsLockObject ? $"{resource}.lock();" : $"{Runtime}.Monitors.enter({resource});");
        var attempt = new JTry();
        StatementList(statement.Body.Statements, attempt.Body);
        attempt.Finally = new JBlock();
        attempt.Finally.Add(statement.IsLockObject ? $"{resource}.unlock();" : $"{Runtime}.Monitors.exit({resource});");
        block.Add(attempt);
    }

    // ---------------------------------------------------------------------------------------------
    // Interlocked and Volatile
    // ---------------------------------------------------------------------------------------------

    /// <summary>True for a call that is an atomic operation on its first argument, and not the C# body of the method.</summary>
    private bool IsAtomicOperation(IRMethod method) => Threaded && method.AtomicName != null && !method.IsExtern;

    /// <summary>The VarHandle of the fields "v" of the holders, by the class of the holder.</summary>
    private static string HolderHandle(IRType type)
    {
        return Runtime + ".Atomic." + Kind(type) switch
        {
            Number.Bool => "REF_BOOLEAN",
            Number.I32 or Number.U32 => "REF_INT",
            Number.I64 or Number.U64 => "REF_LONG",
            Number.None => "REF_OBJECT",
            _ => throw new JavaEmitException($"Internal error: no atomic operation works on a variable of type '{type.FullName}'.")
        };
    }

    private static string ArrayHandle(IRType element)
    {
        return Runtime + ".Atomic." + Kind(element) switch
        {
            Number.Bool => "BOOLEANS",
            Number.I32 or Number.U32 => "INTS",
            Number.I64 or Number.U64 => "LONGS",
            Number.None => "OBJECTS",
            _ => throw new JavaEmitException($"Internal error: no atomic operation works on an array of '{element.FullName}'.")
        };
    }

    private string FieldHandle(IRField field)
    {
        if (!_handles.TryGetValue(field, out string? name))
        {
            name = "h" + (_handles.Count + 1).ToString(CultureInfo.InvariantCulture) + "_" + JavaNames.Sanitize(field.Name);
            _handles.Add(field, name);
        }
        return HandlesClass + "." + name;
    }

    /// <summary>
    /// The variable an atomic operation works on, as the VarHandle that reaches it and the
    /// operands the handle takes (none for a static field, the object for a field, the array
    /// and the index for an element). False for a variable there is no handle for; the call is
    /// then the ordinary one, of the C# body.
    /// </summary>
    private bool AtomicPlace(IRExpression place, Sequencer sequence, List<string> pre, out string handle, List<string> operands)
    {
        handle = "";
        if (!HasAtomicPlace(StripSequences(place))) return false;
        while (place is IRSequence effects)
        {
            foreach (IRExpression effect in effects.Effects) Effects(effect, pre);
            place = effects.Value;
        }

        switch (place)
        {
            case IRLocalReference local when _fn.Held.Contains(local.Local):
                handle = HolderHandle(local.Type);
                operands.Add(LocalName(local.Local) + "$h");
                return true;

            case IRParameterReference reference when IsHolder(reference.Parameter):
                handle = HolderHandle(reference.Type);
                operands.Add(_fn.Parameters[reference.Parameter]);
                return true;

            case IRParameterReference reference when _fn.Held.Contains(reference.Parameter):
                handle = HolderHandle(reference.Type);
                operands.Add(_fn.Parameters[reference.Parameter] + "$h");
                return true;

            case IRFieldAccess { Instance: null } access when !IsPerThread(access.Field):
                if (NeedsStaticConstructor(access.Field.DeclaringType, _fn.Method, StaticUse.Field))
                {
                    pre.Add($"{_names.Type(access.Field.DeclaringType)}.$init();");
                    sequence.Block();
                }
                handle = FieldHandle(access.Field);
                return true;

            case IRFieldAccess { Instance: { } instance, Field.NativeName: null } access:
                handle = FieldHandle(access.Field);
                operands.Add(HandleOperand(Unwrap(sequence.Add(instance, Expr)), JType(instance.Type)));
                return true;

            case IRArrayElement element:
                handle = ArrayHandle(element.Type);
                operands.Add(HandleOperand(Unwrap(sequence.Add(element.Array, Expr)), JType(element.Array.Type)));
                operands.Add(HandleOperand(Unwrap(sequence.Add(element.Index, Index, "int")), "int"));
                return true;

            default:
                return false;
        }
    }

    /// <summary>
    /// An operand of a call of a VarHandle. Java types such a call by what is written, and an
    /// operand that is a block with a value (a switch expression) has no type of its own there:
    /// it is cast to what it is.
    /// </summary>
    private static string HandleOperand(string text, string javaType)
    {
        return text.Contains("(switch (0)", StringComparison.Ordinal) ? $"(({javaType}) {text})" : text;
    }

    /// <summary>True for a variable a VarHandle reaches: decided before anything of the call is written.</summary>
    private bool HasAtomicPlace(IRExpression place)
    {
        return place switch
        {
            IRLocalReference local => _fn.Held.Contains(local.Local),
            IRParameterReference reference => IsHolder(reference.Parameter) || _fn.Held.Contains(reference.Parameter),
            IRFieldAccess { Instance: null } access => !IsPerThread(access.Field),
            IRFieldAccess { Instance: { } } access => access.Field.NativeName == null,
            IRArrayElement => true,
            _ => false
        };
    }

    /// <summary>
    /// A call of a method of Interlocked or Volatile in a program with threads. Null when the
    /// variable is one there is no handle for (a [ThreadStatic] field, which no other thread
    /// reaches anyway).
    /// </summary>
    private string? AtomicCall(IRMethod target, IReadOnlyList<IRExpression> arguments, List<string> pre, out bool statement)
    {
        statement = false;
        string name = target.AtomicName!;
        if (name == "cs2x_memory_barrier")
        {
            statement = true;
            return "java.lang.invoke.VarHandle.fullFence()";
        }
        if (arguments.Count == 0 || target.Parameters.Count == 0 || !target.Parameters[0].IsByReference) return null;

        IRType type = target.Parameters[0].Type;
        string java = JType(type);
        string one = Kind(type) == Number.I64 ? "1L" : "1";
        var sequence = new Sequencer(this, pre);
        var operands = new List<string>();
        if (!AtomicPlace(arguments[0], sequence, pre, out string handle, operands)) return null;

        // An operand of a VarHandle is typed by what is written: null alone has no type.
        string Value(int index)
        {
            string text = Unwrap(sequence.Add(arguments[index], Expr));
            return text == "null" ? $"({java}) null" : HandleOperand(text, java);
        }
        string With(params string[] more) => string.Join(", ", operands.Concat(more));

        if (name.StartsWith("cs2x_interlocked_increment_", StringComparison.Ordinal)) return $"(({java}) {handle}.getAndAdd({With(one)}) + {one})";
        if (name.StartsWith("cs2x_interlocked_decrement_", StringComparison.Ordinal)) return $"(({java}) {handle}.getAndAdd({With("-" + one)}) - {one})";
        if (name.StartsWith("cs2x_interlocked_add_", StringComparison.Ordinal))
        {
            // The sum is what the variable was plus the value, which is therefore needed twice.
            string value = Value(1);
            if (arguments[1] is not IRLiteral)
            {
                string kept = NewTemporary(java, "0");
                return $"(({java}) {handle}.getAndAdd({With($"{kept} = {value}")}) + {kept})";
            }
            return $"(({java}) {handle}.getAndAdd({With(value)}) + {value})";
        }
        if (name.StartsWith("cs2x_interlocked_exchange_", StringComparison.Ordinal)) return $"(({java}) {handle}.getAndSet({With(Value(1))}))";
        if (name.StartsWith("cs2x_interlocked_compare_exchange_", StringComparison.Ordinal))
        {
            // C# takes the new value before the value to compare with; the handle takes them the other way round.
            string value = Value(1);
            string comparand = Value(2);
            if (arguments[1] is IRLiteral or IRLocalReference or IRParameterReference && arguments[2] is IRLiteral or IRLocalReference or IRParameterReference)
            {
                return $"(({java}) {handle}.compareAndExchange({With(comparand, value)}))";
            }
            string kept = NewTemporary(java, ZeroText(type));
            return $"(({java}) {handle}.compareAndExchange({With(HandleOperand(Wrap(new List<string> { $"{kept} = {value};" }, comparand, java), java), kept)}))";
        }
        if (name.StartsWith("cs2x_interlocked_read_", StringComparison.Ordinal) || name.StartsWith("cs2x_volatile_read_", StringComparison.Ordinal))
        {
            return $"(({java}) {handle}.getVolatile({With()}))";
        }
        if (name.StartsWith("cs2x_volatile_write_", StringComparison.Ordinal))
        {
            statement = true;
            return $"{handle}.setVolatile({With(Value(1))})";
        }
        throw new JavaEmitException($"'{target.DisplayName}' names the atomic operation '{name}', which the Java target does not have.");
    }

    /// <summary>cs2x.Handles: the VarHandle of every field an atomic operation works on. Null when there is none.</summary>
    private string? GenerateHandles()
    {
        if (_handles.Count == 0) return null;
        var w = new JavaWriter();
        w.Open("public final class Handles");
        w.Open("private Handles()");
        w.Close();
        foreach (KeyValuePair<IRField, string> handle in _handles)
        {
            IRField field = handle.Key;
            w.Line();
            w.Comment(field.DeclaringType.FullName + "." + field.Name);
            w.Line($"public static final java.lang.invoke.VarHandle {handle.Value} = {Runtime}.Atomic.{(field.IsStatic ? "staticField" : "field")}("
                + $"{_names.Type(field.DeclaringType)}.class, {StringLiteral(_names.Field(field))}, {JType(field.Type)}.class);");
        }
        w.Close();
        return FileHeader(JavaNames.RuntimeRoot, "The fields that Interlocked and Volatile work on") + w;
    }

    // ---------------------------------------------------------------------------------------------
    // What the runtime asks of the program
    // ---------------------------------------------------------------------------------------------

    private void GenerateThreadHooks(JavaWriter w)
    {
        w.Line();
        w.Comment("True when the locks of objects are locks of the runtime, found through a table: the program calls Monitor.Enter, Exit or TryEnter itself.");
        w.Line($"public static final boolean MONITOR_TABLE = {(_monitorTable ? "true" : "false")};");

        w.Line();
        w.Comment("Where a new thread begins: System.Threading.Thread.Run.");
        w.Open("public static void runThread(java.lang.Object thread)");
        if (_program.ThreadEntry is IRMethod entry && HasBody(entry))
        {
            w.Line($"{_names.Type(entry.DeclaringType)}.{_names.Method(entry)}(({JType(entry.Parameters[0].Type)}) thread);");
        }
        w.Close();

        w.Line();
        w.Comment("An exception of C# that nothing caught: what the program says about it.");
        w.Open("public static void unhandled(java.lang.Throwable error)");
        if (_program.ExceptionType != null && IsEmittedClass(_program.ExceptionType) && Hook("UnhandledException", 1) is IRMethod hook)
        {
            w.Line($"{_names.Type(hook.DeclaringType)}.{_names.Method(hook)}(({_names.Type(_program.ExceptionType)}) error);");
        }
        else
        {
            w.Line("Console.errorWriteLine(\"Unhandled exception.\");");
        }
        w.Close();
    }
}
