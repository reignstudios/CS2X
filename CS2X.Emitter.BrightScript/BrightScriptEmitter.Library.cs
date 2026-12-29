using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// -------------------------------------------------------------------------------------------------
// A program written as a library (BrightScriptEmitterOptions.Library; AGENTS.md, "Libraries")
//
// The file is the file of the program with another end, and nothing else of what is made from
// the C# differs. Where a program has the Main a Roku device calls when the channel starts, a
// library has none: its file is one more file in the folder "source" of the channel of a host,
// whose own Main calls what this file ends with:
//
//   CS2X_Main(args)      the tables, the statics, the static constructors and the Main of the
//                        program, with an array of strings or invalid as its arguments. It
//                        returns what Main returned.
//   CS2X_Shutdown()      sets what Environment.HasShutdownStarted reads (cs2x_shutdown of the
//                        global associative array).
//   <name>(...)          one function for each exported method, under the name it is exported by.
//
// All the files of a channel share one set of function names, which BrightScript compares
// without case. So the names a host calls are taken before any name is made from C#
// (ReserveExports), and one that is a word of BrightScript or a name of the file is refused.
//
// One thread. A channel runs Main of the program to its end before the host gets CS2X_Main
// back, so the host calls an exported method, or CS2X_Shutdown for a program that is running,
// from a function of its own that the program calls (an extern method of the program, which is
// the function its [CS2X.Native] names). The threads of a program are emulated inside CS2X_Main
// as they are in a channel.
//
// What a host passes and gets is what the method has in BrightScript: an Integer, a
// LongInteger, a Float, a Double or a Boolean, and for a struct an associative array with its
// fields. The method gets a copy of the array it is given, and what it returns is the host's.
//
// An exception does not leave an exported method: it is reported as an exception nothing
// caught and the channel ends (cs2x_library_failed, below), as after Environment.Exit(1). A
// build without try and catch has no function for it: there a throw ends the channel where it
// is (IRWithoutCatch).
// -------------------------------------------------------------------------------------------------
public sealed partial class BrightScriptEmitter
{
    /// <summary>The function of a library that runs the program.</summary>
    public const string LibraryMainName = "CS2X_Main";

    /// <summary>The function of a library that asks the program to end.</summary>
    public const string LibraryShutdownName = "CS2X_Shutdown";

    /// <summary>
    /// Takes the names a host calls before any name is made from C#, so that no function of the
    /// program gets one of them: such a function gets a number. A name that is taken already is
    /// a word of BrightScript, a name a channel starts with, or the name of another exported
    /// method in another case; the analyzers and the loader know no target, so this is the
    /// place that refuses it.
    /// </summary>
    private void ReserveExports()
    {
        if (!_options.Library) return;
        _names.Reserve(LibraryMainName);
        _names.Reserve(LibraryShutdownName);
        foreach (IRExport export in _program.Exports)
        {
            if (_names.Reserve(export.Name)) continue;
            string where = export.Location is { } location ? $"{location.File}({location.Line}): " : "";
            throw new BrightScriptEmitException(
                $"{where}'{export.Name}' cannot be the name '{export.Method.DeclaringType.FullName}.{export.Method.Name}' is exported under (EntryPoint) in a library of the BrightScript target: " +
                "it is a word of BrightScript, a function of BrightScript, a name a channel starts with, or the name of another exported method (BrightScript does not tell upper case from lower case).");
        }
    }

    /// <summary>The end of the file of a library: what a host calls, in place of the Main of a channel.</summary>
    private void WriteLibraryStart(BrightScriptWriter w)
    {
        IRMethod entry = _program.EntryPoint!;
        string call = $"{_names.Method(entry)}({(entry.Parameters.Count == 1 ? "cs2x_arguments()" : "")})";
        bool catches = _tryCatch && _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);

        if (catches)
        {
            w.Comment("An exception that nothing caught, in Main or in an exported method: it is reported, and the channel ends.");
            w.Open("sub cs2x_library_failed(e as object)");
            // An error of BrightScript itself (the use of a null reference in a build without null checks) is thrown on: the host or the device gets it.
            w.Line("if e.ex = invalid then throw e");
            if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Method(hook)}(e.ex)");
            else w.Line("cs2x_console_error_write_line(\"Unhandled exception.\")");
            w.Line("cs2x_environment_exit(1)");
            w.Close("end sub");
        }

        w.Comment("Runs the program: the static constructors and Main, with an array of strings or invalid as its arguments. It returns what Main returned.");
        w.Open($"function {LibraryMainName}(args as dynamic) as integer");
        w.Line($"cs2x_library_begin(args, {(_options.Debug ? "true" : "false")})");
        w.Line("code = 0");
        if (catches) w.Open("try");
        w.Line("cs2x_tables()");
        w.Line("cs2x_statics()");
        if (_threadsRuntime)
        {
            // The main thread, before anything of the program runs: a static constructor can start a thread.
            string interval = YieldInterval.ToString(CultureInfo.InvariantCulture);
            w.Line($"cs2x_threads_begin({interval}, {(_options.DeterministicThreads ? "true" : "false")}, {(_options.ArgumentChecks ? "true" : "false")})");
        }
        // Every static constructor, once, in the order the program has for them (IRStartup). No code asks whether one has run.
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Method(type.StaticConstructor!)}()");
        w.Line(entry.ReturnType.IsVoid ? call : $"code = {call}");

        // Main has returned: the program ends when its foreground threads have.
        if (_threadsRuntime) w.Line("cs2x_threads_exit()");
        if (catches)
        {
            w.Next("catch e");
            w.Line("cs2x_library_failed(e)");
            w.Close("end try");
        }
        w.Line("return code");
        w.Close("end function");

        w.Comment("Asks the program to end: Environment.HasShutdownStarted is true from now on.");
        w.Open($"sub {LibraryShutdownName}()");
        w.Line("GetGlobalAA().cs2x_shutdown = true");
        w.Close("end sub");

        foreach (IRExport export in _program.Exports)
        {
            IRMethod method = export.Method;
            var parameters = new List<string>();
            var passed = new List<string>();
            var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "cs2x_result", "cs2x_error" };
            foreach (IRParameter parameter in method.Parameters)
            {
                string name = BrightScriptNames.Local(parameter.Name);
                while (_names.IsGlobal(name) || !taken.Add(name)) name += "_";
                string? declared = DeclaredAs(parameter.Type);
                parameters.Add(declared != null ? $"{name} as {declared}" : name);

                // The method owns a struct it is given, as every method of the program does: it gets a copy of the host's object.
                passed.Add(parameter.Type.Kind == IRTypeKind.Struct ? $"{_names.OfType(parameter.Type, "clone")}({name})" : name);
            }

            string exported = $"{_names.Method(method)}({string.Join(", ", passed)})";
            string? result = DeclaredAs(method.ReturnType);
            bool sub = method.ReturnType.IsVoid;
            w.Comment(method.DisplayName);
            w.Open($"{(sub ? "sub" : "function")} {export.Name}({string.Join(", ", parameters)}){(result != null ? " as " + result : "")}");
            if (catches)
            {
                // BrightScript has no return inside a try block.
                w.Open("try");
                w.Line(sub ? exported : "cs2x_result = " + exported);
                w.Next("catch cs2x_error");
                w.Line("cs2x_library_failed(cs2x_error)");
                w.Close("end try");
                if (!sub) w.Line("return cs2x_result");
            }
            else
            {
                w.Line(sub ? exported : "return " + exported);
            }
            w.Close(sub ? "end sub" : "end function");
        }
    }
}
