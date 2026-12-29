using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// -------------------------------------------------------------------------------------------------
// Threads
//
// A thread of the program is a thread of Python (threading.Thread, Native/cs2x_threads.py of
// the core library). What a program gets depends on the program, which the loader has looked
// at (IRProgram.CanStartThreads, ObservesLocks):
//
//   the program                     what is emitted
//   cannot start a thread           nothing of this file: "lock" is its body alone, a
//                                   [ThreadStatic] field is an ordinary static, a static
//                                   constructor runs behind a plain flag, Interlocked and
//                                   Volatile are their C# code. (A program that asks who holds
//                                   a lock, Monitor.IsEntered and the like, has real locks.)
//   can start a thread              everything below
//   a library with an exported      everything below as well: the threads of the host call
//   method                          its methods (PythonEmitter.Library.cs, HostThreads)
//
//   lock (x) { A }                  cs2x_monitor_enter(x), "try: A finally: cs2x_monitor_exit(x)".
//                                   An object of Python has no lock of its own: the runtime
//                                   keeps one in a table while a thread holds it or waits.
//   lock (x), x a Lock              cs2x_lock_enter(x), "try: A finally: cs2x_lock_exit(x)".
//   static constructors             nothing: they all run on the first thread before Main, so
//                                   no thread finds a type another thread is initializing.
//   [ThreadStatic] fields           attributes of one object for each type, which is a
//                                   threading.local of Python: every thread has its own. A
//                                   constant initializer applies on the main thread, as on
//                                   the C target.
//   volatile fields                 ordinary fields: Python stores and reads a value in one
//                                   step, and every thread sees a store at once.
//   Interlocked                     a call is the atomic operation the method names
//                                   ([CS2X.NativeAtomic], IRMethod.AtomicName) on the variable
//                                   itself: a function of the runtime that takes what holds the
//                                   variable and where (a list and an index, the names of the
//                                   file and a name, an object and the name of a field) and
//                                   works on it while it holds one lock. The variable is not
//                                   copied into a list as for any other "ref" parameter, which
//                                   would not be atomic.
//   Volatile, Interlocked.Read      a plain read or store of the variable itself.
//   the end of the program          cs2x_main waits for the foreground threads and ends the
//                                   program with what Main returned; an exception nothing
//                                   catches ends it at once, in whatever thread it happens.
// -------------------------------------------------------------------------------------------------
public sealed partial class PythonEmitter
{
    /// <summary>
    /// True when the program can have a second thread: it can start one, or it is a library
    /// whose exported methods the threads of its host call. Only then does anything in
    /// generated code differ.
    /// </summary>
    private bool Threaded => HasThreads(_program, _options);

    /// <summary>True when "lock" takes its lock: the program can have a second thread, or it asks who holds a lock.</summary>
    private bool RealLocks => Threaded || _program.ObservesLocks;

    /// <summary>True when the program has the part of the runtime that System.Threading is made of.</summary>
    private bool HasThreadsRuntime => Threaded || _program.UsesThreadingRuntime;

    // ---------------------------------------------------------------------------------------------
    // [ThreadStatic] fields
    // ---------------------------------------------------------------------------------------------

    /// <summary>True for a static that every thread has its own copy of.</summary>
    private bool IsPerThread(IRField field) => Threaded && field.IsThreadStatic;

    /// <summary>A [ThreadStatic] field as a storage location: an attribute of the object of its type that every thread has its own values in.</summary>
    private string PerThreadPlace(IRField field, PBlock pre)
    {
        return $"{_names.OfType(field.DeclaringType, "thread")}.{_names.StaticField(field)}";
    }

    private Py PerThreadRead(IRField field, PBlock pre) => Atom(PerThreadPlace(field, pre));

    /// <summary>The class of the [ThreadStatic] fields of a type, and its one object. Python sets a thread's values up when the thread first uses the object.</summary>
    private void WritePerThread(PythonWriter w, IRType type)
    {
        var fields = type.StaticFields.Where(IsPerThread).ToList();
        if (fields.Count == 0) return;

        string name = _names.OfType(type, "PerThread");
        w.Comment("The [ThreadStatic] fields: every thread has its own.");
        w.Open($"class {name}(threading.local)");
        w.Open("def __init__(self)");
        foreach (IRField field in fields) w.Line($"self.{_names.StaticField(field)} = {ZeroText(field.Type)}");
        var initial = fields.Where(field => field.ConstantInitializer != null).ToList();
        if (initial.Count > 0)
        {
            // An initial value is that of the main thread; every other thread starts with zero, as in .NET.
            w.Open("if cs2x_thread_is_main()");
            foreach (IRField field in initial) w.Line($"self.{_names.StaticField(field)} = {Literal(field.Type, field.ConstantInitializer!.Value).Text}");
            w.Close();
        }
        w.Close();
        w.Close();
        w.Line($"{_names.OfType(type, "thread")} = {name}()");
    }

    // ---------------------------------------------------------------------------------------------
    // lock
    // ---------------------------------------------------------------------------------------------

    private void WriteLock(IRLock statement, PBlock block)
    {
        if (!RealLocks)
        {
            // One thread, and nobody asks who holds a lock: only the body is left.
            StatementList(statement.Body.Statements, block);
            return;
        }

        string resource = Expr(statement.Resource, block).Text;
        string kind = statement.IsLockObject ? "cs2x_lock" : "cs2x_monitor";

        // Entered before the try statement: a lock that could not be entered is not left.
        block.Add($"{kind}_enter({resource})");
        var attempt = new PTry();
        StatementList(statement.Body.Statements, attempt.Body);
        attempt.Finally = new PBlock();
        attempt.Finally.Add($"{kind}_exit({resource})");
        block.Add(attempt);
    }

    // ---------------------------------------------------------------------------------------------
    // Interlocked and Volatile
    // ---------------------------------------------------------------------------------------------

    /// <summary>True for a variable an atomic operation can work on itself: decided before anything of the call is written.</summary>
    private bool HasAtomicPlace(IRExpression place)
    {
        return place switch
        {
            IRLocalReference local => _fn.Held.Contains(local.Local),
            IRParameterReference reference => IsHolder(reference.Parameter) || _fn.Held.Contains(reference.Parameter),
            IRFieldAccess { Instance: null } => true,
            IRFieldAccess { Instance: { } } access => string.IsNullOrEmpty(access.Field.NativeName),
            IRArrayElement => true,
            _ => false
        };
    }

    /// <summary>
    /// A call of a method of Interlocked or Volatile in a program with threads; null for any
    /// other call, and for a variable that is none of the kinds above (the call is then the
    /// ordinary one, of the C# body).
    /// </summary>
    private Py? AtomicCall(IRMethod target, IReadOnlyList<IRExpression> arguments, PBlock pre)
    {
        if (!Threaded || target.AtomicName == null || target.IsExtern) return null;
        string name = target.AtomicName;

        // Nothing to do: every store of Python is seen by every thread.
        if (name == "cs2x_memory_barrier") return Atom("");
        if (arguments.Count == 0 || target.Parameters.Count == 0 || !target.Parameters[0].IsByReference) return null;
        if (!HasAtomicPlace(StripSequences(arguments[0]))) return null;

        IRExpression place = arguments[0];
        while (place is IRSequence effects)
        {
            foreach (IRExpression effect in effects.Effects) Effect(effect, pre);
            place = effects.Value;
        }

        if (name.StartsWith("cs2x_interlocked_read_", StringComparison.Ordinal) || name.StartsWith("cs2x_volatile_read_", StringComparison.Ordinal))
        {
            return Expr(place, pre);
        }
        if (name.StartsWith("cs2x_volatile_write_", StringComparison.Ordinal))
        {
            return Assignment(new IRAssignment(place, arguments[1]), pre, used: false);
        }

        string operation;
        int values;
        string? last = null;
        IRType type = target.Parameters[0].Type;
        string half = Bits(Kind(type)) == 64 ? "0x8000000000000000" : "0x80000000";
        if (name.StartsWith("cs2x_interlocked_increment_", StringComparison.Ordinal)) (operation, values, last) = ("add", 0, "1, " + half);
        else if (name.StartsWith("cs2x_interlocked_decrement_", StringComparison.Ordinal)) (operation, values, last) = ("add", 0, "-1, " + half);
        else if (name.StartsWith("cs2x_interlocked_add_", StringComparison.Ordinal)) (operation, values, last) = ("add", 1, half);
        else if (name.StartsWith("cs2x_interlocked_exchange_", StringComparison.Ordinal)) (operation, values) = ("exchange", 1);
        else if (name == "cs2x_interlocked_compare_exchange_ref") (operation, values) = ("compare_exchange_ref", 2);
        else if (name.StartsWith("cs2x_interlocked_compare_exchange_", StringComparison.Ordinal)) (operation, values) = ("compare_exchange", 2);
        else throw new PythonEmitException($"'{target.DisplayName}' names the atomic operation '{name}', which the Python target does not have.");
        if (arguments.Count < values + 1) return null;

        // What holds the variable, and where in it: the operands of the place come first, as C# evaluates them.
        var operands = new Operands(this, pre);
        var parts = new List<int>();
        bool item = true;
        switch (place)
        {
            case IRLocalReference local:
                LocalName(local.Local);
                parts.Add(operands.AddText(Atom(_fn.Holders[local.Local])));
                parts.Add(operands.AddText(Atom("0")));
                break;

            case IRParameterReference reference:
                parts.Add(operands.AddText(Atom(IsHolder(reference.Parameter) ? _fn.Parameters[reference.Parameter] : _fn.Holders[reference.Parameter])));
                parts.Add(operands.AddText(Atom("0")));
                break;

            case IRFieldAccess { Instance: null } access when IsPerThread(access.Field):
                parts.Add(operands.AddText(Atom(_names.OfType(access.Field.DeclaringType, "thread"))));
                parts.Add(operands.AddText(Atom($"\"{_names.StaticField(access.Field)}\"")));
                item = false;
                break;

            case IRFieldAccess { Instance: null } access:
                // A static is a name of the file.
                parts.Add(operands.AddText(Atom("globals()")));
                parts.Add(operands.AddText(Atom($"\"{_names.StaticField(access.Field)}\"")));
                break;

            case IRFieldAccess { Instance: { } instance } access:
                {
                    int owner = operands.Add(instance);
                    operands.NotNull(owner, afterLater: false);
                    parts.Add(owner);
                    parts.Add(operands.AddText(Atom($"\"{_names.Field(access.Field)}\"")));
                    item = false;
                    break;
                }

            case IRArrayElement element:
                {
                    int array = operands.Add(element.Array);
                    int index = operands.Add(element.Index);
                    bool nulls = NeedsNullCheck(element.Array);
                    if (_options.BoundsChecks || nulls)
                    {
                        // The element is found when the argument is evaluated: a wrong index fails here.
                        Py list = operands.Name(array);
                        string check = !_options.BoundsChecks ? "cs2x_index_nn" : nulls ? "cs2x_element_nn" : "cs2x_element";
                        string checkedIndex = NewTemporary();
                        Py position = operands.Name(index);
                        pre.Add($"{checkedIndex} = {check}({list.Text}, {position.Text})");
                        parts.Add(array);
                        parts.Add(operands.AddText(Atom(checkedIndex)));
                    }
                    else
                    {
                        parts.Add(array);
                        parts.Add(index);
                    }
                    break;
                }

            default:
                throw new PythonEmitException($"Internal error: no atomic operation works on the variable of '{target.DisplayName}' in '{_fn.Method.DisplayName}'.");
        }

        for (int i = 1; i <= values; i++) parts.Add(operands.Add(arguments[i]));
        string text = $"cs2x_atomic_{operation}_{(item ? "item" : "field")}({operands.Join(parts)}{(last != null ? ", " + last : "")})";
        return Atom(RuntimeCheck(target.DisplayName, text));
    }

    /// <summary>A call of a function of the runtime that the emitter names itself: the function must be there.</summary>
    private string RuntimeCheck(string member, string call)
    {
        RuntimeFunction(member, call.Substring(0, call.IndexOf('(')));
        return call;
    }

    // ---------------------------------------------------------------------------------------------
    // What the runtime asks of the program
    // ---------------------------------------------------------------------------------------------

    /// <summary>Where a new thread begins: System.Threading.Thread.Run, and what the program says about an exception nothing caught.</summary>
    private void WriteThreadEntry(PythonWriter w)
    {
        if (_program.ThreadEntry is not IRMethod entry || !HasBody(entry)) return;
        bool catches = _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
        w.Open("def cs2x_thread_main(thread)");
        if (catches) w.Open("try");
        w.Line($"{_names.Method(entry)}(thread)");
        if (catches)
        {
            w.Close();
            w.Open($"except {_names.Type(_program.ExceptionType!)} as error");
            if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Method(hook)}(error)");
            else w.Line("cs2x_console_error_write_line(u\"Unhandled exception.\")");
            w.Line("cs2x_environment_exit(1)");
            w.Close();
        }
        w.Close();
    }
}
