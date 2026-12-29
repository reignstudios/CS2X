using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

// -------------------------------------------------------------------------------------------------
// A program written as a library (CEmitterOptions.Library; AGENTS.md, "Libraries")
//
// The program is the one an executable is, to the last function. What differs is its start:
//
//   CS2X_Main          main under another name, with the same body: the runtime, the static
//                      constructors, Main, the wait for the foreground threads. The host calls
//                      it, on any thread; on a platform where main says where the stack of
//                      the program ends, CS2X_Main says it for the thread it is called on.
//   CS2X_Shutdown      sets the flag Environment.HasShutdownStarted reads (cs2x_runtime.h).
//   cs2x_thread_detach gives back what the program keeps for the calling thread of the host
//                      (cs2x_host_detach), and is empty where no thread of the host has
//                      anything (below).
//   an exported method one function under the name the program gave it (IRExport), which
//                      calls the function of the method. The program has the method because
//                      the loader took it for a root, as it does Main.
//
// Threads of the host (HostThreads). A host calls an exported method from any of its threads
// while Main runs. Where the threads of the platform are real ones, a library with an exported
// method is therefore a program that can have a second thread, whatever it starts itself: it
// is built with the thread runtime for real threads and everything that goes with it (locks
// that are taken, [ThreadStatic] fields for each thread, atomic operations, a collector that
// stops threads). The function of an exported method is then
//
//     static R (* volatile cs2x_exported_0)(P) = Method;
//
//     R name(P p)
//     {
//         cs2x_host_call call;
//         R result;
//         cs2x_host_enter(&call);
//         result = cs2x_exported_0(p);
//         cs2x_host_leave(&call);
//         return result;
//     }
//
// cs2x_host_enter makes the calling thread one of the program for the time of the call, and
// "call" says where what it holds ends (cs2x_threads.h; cs2x_threads_native.c, "Threads of a
// host"). The method is called through a pointer, so that it is a real call and its frame
// lies below "call", as the program lies below main (WriteHooksAndMain).
//
// A library without exported methods has no call from outside but CS2X_Main, and stays the
// program it is as an executable. So does a library that is built with thread emulation:
// its threads all run on the thread that called CS2X_Main, and the host calls an exported
// method on that thread alone, from inside Main.
//
// The header of the core library, cs2x_library.h, declares the first three for the program
// and for the host alike, and has the two macros every one of these functions is written
// with: CS2X_LIBRARY_CALL, the calling convention of C, and CS2X_LIBRARY_EXPORT, which makes
// the name one a host sees in a dynamic library and is nothing in a static one. So the C is
// the same for both kinds but for one macro of the build (LibraryDynamicDefine), and it is C89.
// -------------------------------------------------------------------------------------------------
public sealed partial class CEmitter
{
    private const string LibraryFeature = "library";

    /// <summary>Defined in every translation unit of a program that is written as a library.</summary>
    public const string LibraryDefine = "CS2X_LIBRARY";

    /// <summary>Defined as well when the library is a dynamic one: the functions a host calls are then the names it sees (cs2x_library.h).</summary>
    public const string LibraryDynamicDefine = "CS2X_LIBRARY_DYNAMIC";

    /// <summary>The name of the header a host includes.</summary>
    public const string LibraryHeaderName = "cs2x_library.h";

    private const string LibraryMainSignature = "CS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL CS2X_Main(int argc, char** argv)";

    private const string HostThreadsFeature = "host-threads";

    /// <summary>Defined in every translation unit of a library that the threads of its host call (<see cref="HostThreads"/>).</summary>
    public const string HostThreadsDefine = "CS2X_HOST_THREADS";

    /// <summary>True when the program is a library whose exported methods the threads of its host call: see the head of this file.</summary>
    private readonly bool _hostThreads;

    /// <summary>
    /// True for a library with an exported method on a platform whose threads are real ones, in
    /// a build that does not ask for emulated threads: the host then calls from any of its
    /// threads. That is every platform but asmjs, whose programs have one thread.
    /// </summary>
    private static bool HostThreads(IRProgram program, CEmitterOptions options)
    {
        if (options.Library == null || program.Exports.Count == 0 || options.ThreadEmulation != CThreadEmulation.None) return false;
        CPlatformSettings settings = CPlatformSettings.For(options.Platform ?? PlatformCatalog.Host());
        return settings.Threads == ThreadSupport.Preemptive && settings.HasNativeThreads;
    }

    /// <summary>
    /// Keeps the names the program exports its methods under from every name the emitter makes,
    /// and refuses one that C or its library has: the analyzers and the loader know no target,
    /// so a word of C is found here. (They have refused what is no identifier, the names of
    /// the runtime, and a name two methods share.)
    /// </summary>
    private void ReserveExportedNames()
    {
        foreach (IRExport export in _program.Exports)
        {
            string where = export.Location is { } location ? $"{location.File}({location.Line}): " : "";
            if (CNames.IsReserved(export.Name))
            {
                throw new CEmitException(
                    $"{where}'{export.Name}' cannot be the name '{export.Method.DeclaringType.FullName}.{export.Method.Name}' is exported under (EntryPoint) in a library of the C target: " +
                    "it is a word of C or C++, a name of the C library or of a header of a system, or a name the generated C uses itself.");
            }
            if (!HasBody(export.Method))
            {
                throw new CEmitException(
                    $"{where}'{export.Method.DeclaringType.FullName}.{export.Method.Name}' cannot be exported (EntryPoint): it has no body of C#, so there is nothing the function of that name would call.");
            }
            _names.Reserve(export.Name);
        }
    }

    private void AddLibrarySettings(CEmitResult result)
    {
        if (_options.Library is not LibraryKind kind) return;
        result.Library = kind;
        result.Defines.Add(LibraryDefine);
        if (kind == LibraryKind.Dynamic) result.Defines.Add(LibraryDynamicDefine);
        foreach (IRExport export in _program.Exports) result.ExportedNames.Add(export.Name);
    }

    /// <summary>The line of the file comment that says the program is a library, or null for an executable.</summary>
    private string? LibraryComment()
    {
        if (_options.Library is not LibraryKind kind) return null;
        return kind == LibraryKind.Dynamic
            ? "A library: the host calls CS2X_Main (cs2x_library.h). Written as a dynamic library, in which only the functions a host calls are visible."
            : "A library: the host calls CS2X_Main (cs2x_library.h). Written as a static library.";
    }

    /// <summary>
    /// The header of the library next to its C, for the host. Multi-file output has copied it
    /// there with the other headers of the runtime; a single file holds its text and no file.
    /// </summary>
    private void WriteLibraryHeader(CEmitResult result, List<string> headers)
    {
        string destination = Path.Combine(result.OutputDirectory, LibraryHeaderName);
        if (!result.HeaderFiles.Contains(destination, StringComparer.OrdinalIgnoreCase))
        {
            string source = headers.First(file => string.Equals(Path.GetFileName(file), LibraryHeaderName, StringComparison.OrdinalIgnoreCase));
            CopyNative(source, destination);
            result.HeaderFiles.Add(destination);
        }
        result.LibraryHeader = destination;
    }

    /// <summary>What follows CS2X_Main in a library: CS2X_Shutdown, cs2x_thread_detach and a function for each exported method.</summary>
    private void WriteLibraryFunctions(CWriter w)
    {
        w.Comment("Asks the program to end: Environment.HasShutdownStarted is true from here on. Any thread calls it, at any time.");
        w.Line("CS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL CS2X_Shutdown(void)");
        w.Open();
        w.Line("cs2x_shutdown_flag = 1;");
        w.Close();
        w.Line();

        w.Comment(_hostThreads
            ? "Gives back what the program keeps for the calling thread of the host, which is done calling."
            : "Nothing is kept for a thread of the host.");
        w.Line("CS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)");
        w.Open();
        if (_hostThreads) w.Line("cs2x_host_detach();");
        w.Close();
        w.Line();

        if (_program.Exports.Count == 0) return;
        w.Comment(_hostThreads
            ? "The methods the program exports, each under the name the program gave it (EntryPoint). Any thread of the host calls one: it enters the program and leaves it. " +
              "The method is called through a pointer, so that it is a real call: its frame lies below the frame of the function the host called."
            : "The methods the program exports, each under the name the program gave it (EntryPoint)");
        for (int i = 0; i < _program.Exports.Count; i++)
        {
            IRExport export = _program.Exports[i];
            IRMethod method = export.Method;
            Scope scope = GetScope(method);
            var parameters = new List<string>();
            var types = new List<string>();
            var arguments = new List<string>();
            foreach (IRParameter parameter in method.Parameters)
            {
                string name = scope.Parameters[parameter];
                parameters.Add($"{ParameterCType(parameter)} {name}");
                types.Add(ParameterCType(parameter));
                arguments.Add(name);
            }
            string result = CType(method.ReturnType);
            string signature = $"CS2X_LIBRARY_EXPORT {result} CS2X_LIBRARY_CALL {export.Name}({(parameters.Count == 0 ? "void" : string.Join(", ", parameters))})";
            if (!_hostThreads)
            {
                w.Line(signature);
                w.Open();
                w.Line($"{(method.ReturnType.IsVoid ? "" : "return ")}{_names.Method(method)}({string.Join(", ", arguments)});");
                w.Close();
                w.Line();
                continue;
            }

            string pointer = ExportedPointerPrefix + i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            w.Line($"static {result} (* volatile {pointer})({(types.Count == 0 ? "void" : string.Join(", ", types))}) = {_names.Method(method)};");
            w.Line();
            w.Line(signature);
            w.Open();
            w.Line("cs2x_host_call call;");
            if (!method.ReturnType.IsVoid) w.Line($"{result} result;");
            w.Line("cs2x_host_enter(&call);");
            w.Line($"{(method.ReturnType.IsVoid ? "" : "result = ")}{pointer}({string.Join(", ", arguments)});");
            w.Line("cs2x_host_leave(&call);");
            if (!method.ReturnType.IsVoid) w.Line("return result;");
            w.Close();
            w.Line();
        }
    }

    /// <summary>The pointer an exported method is called through in a library the threads of a host call; a number follows.</summary>
    private const string ExportedPointerPrefix = "cs2x_exported_";
}
