using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// -------------------------------------------------------------------------------------------------
// A program written as a library (PythonEmitterOptions.Library; AGENTS.md, "Libraries")
//
// A library of the Python target is its file, as a module the program of a host imports. The
// program is the one an executable is, to the last function. What differs is the end of the
// file: it has no line that starts the program, so loading the module runs nothing, and it has
//
//   CS2X_Main(arguments)  what the last line of an executable does, as a function that
//                         returns: the static constructors, Main, the wait for the foreground
//                         threads (cs2x_library_main of the runtime, which runs them on a
//                         thread with the stack a program has). It returns what Main returned
//                         and does not end Python, which is the host's.
//   CS2X_Shutdown()       sets the flag Environment.HasShutdownStarted reads (cs2x_shutdown).
//   an exported method    one function under the name the program gave it (IRExport), which
//                         calls the method. The program has the method because the loader
//                         took it for a root, as it does Main.
//
// There is no cs2x_thread_detach: Python owns what a thread leaves behind.
//
// Threads of the host (HostThreads). A host calls an exported method from any of its threads
// while Main runs, and a thread of Python is a thread to the program without anything being
// done for it: the [ThreadStatic] fields are a threading.local, a lock is one of the runtime's.
// So a library with an exported method is a program that can have a second thread, whatever it
// starts itself (HasThreads), and nothing is written around a call for the thread it is on. A
// library without exported methods has no call from outside but CS2X_Main, and stays the
// program it is as an executable.
//
// An exception does not leave an exported method: one that nothing in the method catches is
// an exception nothing caught, and ends the program as it does on a thread of the program
// (cs2x_library_failed, written here; an error of Python itself is reported by Python).
//
// What a host passes and gets is what the method has in Python: a number, a bool, and for a
// struct the object of its class. The method owns a struct it is given, as every function of
// the program does, so the host's object is copied.
// -------------------------------------------------------------------------------------------------
public sealed partial class PythonEmitter
{
    /// <summary>The function of the module that runs the program of a library.</summary>
    public const string LibraryMainName = "CS2X_Main";

    /// <summary>The function of the module that asks the program of a library to end.</summary>
    public const string LibraryShutdownName = "CS2X_Shutdown";

    /// <summary>True for a library with an exported method: the threads of its host call it.</summary>
    private static bool HostThreads(IRProgram program, PythonEmitterOptions options) => options.Library && program.Exports.Count > 0;

    /// <summary>True when the program can have a second thread: it can start one, or the threads of its host call it.</summary>
    private static bool HasThreads(IRProgram program, PythonEmitterOptions options) => program.CanStartThreads || HostThreads(program, options);

    /// <summary>
    /// Takes the names a host calls the library by, before any name is made from C#, and
    /// refuses a name the program exports a method under that a function of a Python module
    /// cannot have: the analyzers and the loader know no target, so a word of Python is found
    /// here. (They have refused what is no identifier, the names of the runtime, which begin
    /// with cs2x, and a name two methods share.)
    /// </summary>
    private void ReserveExports()
    {
        if (!_options.Library) return;
        _names.Reserve(LibraryMainName);
        _names.Reserve(LibraryShutdownName);
        foreach (IRExport export in _program.Exports)
        {
            string where = export.Location is { } location ? $"{location.File}({location.Line}): " : "";
            string method = $"'{export.Method.DeclaringType.FullName}.{export.Method.Name}'";
            if (PythonNames.IsReserved(export.Name) || !_names.Reserve(export.Name))
            {
                throw new PythonEmitException(
                    $"{where}'{export.Name}' cannot be the name {method} is exported under (EntryPoint) in a library of the Python target: " +
                    "it is a word of Python, or a name of Python the file uses itself.");
            }
            if (!HasBody(export.Method))
            {
                throw new PythonEmitException($"{where}{method} cannot be exported (EntryPoint): it has no body of C#, so there is nothing the function of that name would call.");
            }
        }
    }

    /// <summary>The end of the file of a library: cs2x_main, CS2X_Main, CS2X_Shutdown and the exported methods. Nothing here runs when the module is loaded.</summary>
    private void WriteLibraryStart(PythonWriter w)
    {
        IRMethod entry = _program.EntryPoint!;
        string call = $"{_names.Method(entry)}({(entry.Parameters.Count == 1 ? "arguments" : "")})";
        bool catches = _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
        WriteThreadEntry(w);

        // What an exception that nothing caught does, in Main and in an exported method: the program ends, and the host with it.
        w.Open("def cs2x_library_failed(error)");
        if (catches)
        {
            w.Open($"if isinstance(error, {_names.Type(_program.ExceptionType!)})");
            if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Method(hook)}(error)");
            else w.Line("cs2x_console_error_write_line(u\"Unhandled exception.\")");
            w.Close();
            w.Open("else");
            w.Line("cs2x_library_python_error()");
            w.Close();
        }
        else
        {
            w.Line("cs2x_library_python_error()");
        }
        w.Line("cs2x_environment_exit(1)");
        w.Close();

        w.Open("def cs2x_main(arguments)");
        w.Line("code = 0");
        if (HasThreadsRuntime) w.Line("cs2x_threads_begin()");
        // Every static constructor, once, in the order the program has for them (IRStartup). No code asks whether one has run.
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Method(type.StaticConstructor!)}()");
        w.Line(entry.ReturnType.IsVoid ? call : $"code = {call}");

        // Main has returned: the program ends when its foreground threads have.
        if (HasThreadsRuntime) w.Line("cs2x_threads_wait()");
        w.Line("return code");
        w.Close();

        w.Comment("Runs the program: the static constructors and Main, with a list of texts as its arguments. It returns what Main returned, when the program has ended.");
        w.Open($"def {LibraryMainName}(arguments=None)");
        w.Line("return cs2x_library_main(cs2x_main, arguments, cs2x_library_failed)");
        w.Close();

        w.Comment("Asks the program to end: Environment.HasShutdownStarted is true from here on. It returns at once.");
        w.Open($"def {LibraryShutdownName}()");
        w.Line("cs2x_shutdown[0] = True");
        w.Close();

        foreach (IRExport export in _program.Exports)
        {
            IRMethod method = export.Method;
            var parameters = new List<string>();
            var arguments = new List<string>();
            var taken = new HashSet<string>(StringComparer.Ordinal) { "error" };
            foreach (IRParameter parameter in method.Parameters)
            {
                string name = PythonNames.Local(parameter.Name);
                while (_names.IsGlobal(name) || !taken.Add(name)) name += "_";
                parameters.Add(name);
                arguments.Add(parameter.Type.Kind == IRTypeKind.Struct ? $"{_names.OfType(parameter.Type, "clone")}({name})" : name);
            }

            w.Comment($"{method.DeclaringType.FullName}.{method.Name}, which the program exports under this name.");
            w.Open($"def {export.Name}({string.Join(", ", parameters)})");
            w.Open("try");
            w.Line($"{(method.ReturnType.IsVoid ? "" : "return ")}{_names.Method(method)}({string.Join(", ", arguments)})");
            w.Close();
            w.Open("except BaseException as error");
            w.Comment("An exception does not leave an exported method: the program ends here.");
            w.Line("cs2x_library_failed(error)");
            w.Close();
            w.Close();
        }
    }
}
