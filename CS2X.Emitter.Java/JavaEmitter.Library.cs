using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

// -------------------------------------------------------------------------------------------------
// A program written as a library (JavaEmitterOptions.Library; AGENTS.md, "Libraries")
//
// A library of the Java target is its Java source: the files a program has, compiled by the
// host with its own. The program is the one an executable is, to the last method. What
// differs is the class that starts it, cs2x.Start, which has no "main" and has
//
//   CS2X_Main(String[])   "main" under another name, with the same body: the static
//                         constructors, Main, the wait for the foreground threads. It returns
//                         what Main returned and does not end the Java virtual machine, which
//                         is the host's.
//   CS2X_Shutdown()       sets the flag Environment.HasShutdownStarted reads
//                         (cs2x.runtime.Library).
//   an exported method    one public static method under the name the program gave it
//                         (IRExport), which calls the method. The program has the method
//                         because the loader took it for a root, as it does Main.
//
// There is no cs2x_thread_detach: the Java virtual machine owns what a thread leaves behind.
//
// Threads of the host (HostThreads). A host calls an exported method from any of its threads
// while Main runs, and a thread of Java is a thread to the program without anything being
// done for it: a [ThreadStatic] field is a ThreadLocal, a lock is a monitor of Java. So a
// library with an exported method is a program that can have a second thread, whatever it
// starts itself (HasThreads), and nothing is written around a call for the thread it is on.
// A library without exported methods has no call from outside but CS2X_Main, and stays the
// program it is as an executable.
//
// An exception does not leave an exported method: one that nothing in the method catches is
// an exception nothing caught, and ends the program as it does on a thread of the program
// (cs2x.runtime.Threads.unhandled).
//
// What a host passes and gets is what the method has in Java (JType): the primitive of Java
// for a number, a bool or a char, and for a struct the object of its class. The method owns
// a struct it is given, as every method of the program does, so the host's object is copied.
// -------------------------------------------------------------------------------------------------
public sealed partial class JavaEmitter
{
    /// <summary>The method of <see cref="MainClass"/> that runs the program of a library.</summary>
    public const string LibraryMainName = "CS2X_Main";

    /// <summary>The method of <see cref="MainClass"/> that asks the program of a library to end.</summary>
    public const string LibraryShutdownName = "CS2X_Shutdown";

    /// <summary>True for a library with an exported method: the threads of its host call it.</summary>
    private static bool HostThreads(IRProgram program, JavaEmitterOptions options) => options.Library && program.Exports.Count > 0;

    /// <summary>True when the program can have a second thread: it can start one, or the threads of its host call it.</summary>
    private static bool HasThreads(IRProgram program, JavaEmitterOptions options) => program.CanStartThreads || HostThreads(program, options);

    /// <summary>
    /// Refuses a name the program exports a method under that a method of a Java class cannot
    /// have: the analyzers and the loader know no target, so a word of Java is found here.
    /// (They have refused what is no identifier, the names of the runtime, and a name two
    /// methods share.)
    /// </summary>
    private void CheckExports()
    {
        if (!_options.Library) return;
        foreach (IRExport export in _program.Exports)
        {
            string where = export.Location is { } location ? $"{location.File}({location.Line}): " : "";
            string method = $"'{export.Method.DeclaringType.FullName}.{export.Method.Name}'";
            if (JavaNames.IsTakenInAClass(export.Name) || export.Name == LibraryMainName || export.Name == LibraryShutdownName || export.Name == "main")
            {
                throw new JavaEmitException(
                    $"{where}'{export.Name}' cannot be the name {method} is exported under (EntryPoint) in a library of the Java target: " +
                    "it is a word of Java, or a method every Java class has already.");
            }
            if (!HasBody(export.Method))
            {
                throw new JavaEmitException($"{where}{method} cannot be exported (EntryPoint): it has no body of C#, so there is nothing the method of that name would call.");
            }
        }
    }

    /// <summary>cs2x.Start of a library: CS2X_Main, CS2X_Shutdown and the exported methods.</summary>
    private string GenerateLibraryStart(ProjectInfo project)
    {
        IRMethod entry = _program.EntryPoint!;
        string call = $"{_names.Type(entry.DeclaringType)}.{_names.Method(entry)}({(entry.Parameters.Count == 1 ? "args" : "")})";

        var w = new JavaWriter();
        w.Open("public final class Start");
        w.Open("private Start()");
        w.Close();

        w.Line();
        w.Comment("Runs the program: the static constructors and Main. It returns what Main returned, when the program has ended.");
        w.Open($"public static int {LibraryMainName}(java.lang.String[] args)");
        w.Line("if (args == null) args = new java.lang.String[0];");
        w.Line("int code = 0;");
        if (Threaded)
        {
            // An exception nothing catches ends the program from any thread, and with it the host (cs2x.runtime.Threads).
            w.Line($"{Runtime}.Threads.begin();");
            w.Open("try");
            WriteStaticConstructors(w);
            w.Line(entry.ReturnType.IsVoid ? call + ";" : $"code = {call};");
            w.Reopen("catch (java.lang.Throwable error)");
            w.Line($"{Runtime}.Threads.unhandled(error);");
            w.Close();
            w.Line($"{Runtime}.Threads.waitForForeground();");
        }
        else
        {
            bool catches = _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
            bool translates = TranslatesErrors && catches;
            if (catches) w.Open("try");
            if (translates) w.Open("try");
            WriteStaticConstructors(w);
            w.Line(entry.ReturnType.IsVoid ? call + ";" : $"code = {call};");
            if (translates)
            {
                w.Reopen("catch (java.lang.RuntimeException error)");
                w.Line($"throw {Runtime}.Hooks.translate(error);");
                w.Close();
            }
            if (catches)
            {
                // An error of Java itself (the use of a null reference in a build without null checks) is not caught: it is the host's.
                w.Reopen($"catch ({_names.Type(_program.ExceptionType!)} error)");
                if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Type(hook.DeclaringType)}.{_names.Method(hook)}(error);");
                else w.Line($"{Runtime}.Console.errorWriteLine(\"Unhandled exception.\");");
                w.Line($"{Runtime}.Console.exit(1);");
                w.Close();
            }
        }
        w.Comment("A host goes on where a program ends: what the program printed is written out.");
        w.Line($"{Runtime}.Console.flush();");
        w.Line("return code;");
        w.Close();

        w.Line();
        w.Comment("Asks the program to end: Environment.HasShutdownStarted is true from here on. It returns at once.");
        w.Open($"public static void {LibraryShutdownName}()");
        w.Line($"{Runtime}.Library.shutdown = true;");
        w.Close();

        foreach (IRExport export in _program.Exports)
        {
            IRMethod method = export.Method;
            var parameters = new List<string>();
            var arguments = new List<string>();
            var taken = new HashSet<string>(StringComparer.Ordinal) { "error" };
            foreach (IRParameter parameter in method.Parameters)
            {
                string name = JavaNames.Sanitize(parameter.Name);
                while (!taken.Add(name)) name += "_";
                parameters.Add($"{JType(parameter.Type)} {name}");
                arguments.Add(parameter.Type.Kind == IRTypeKind.Struct ? name + ".$clone()" : name);
            }
            string target = $"{_names.Type(method.DeclaringType)}.{_names.Method(method)}({string.Join(", ", arguments)})";

            w.Line();
            w.Comment($"{method.DeclaringType.FullName}.{method.Name}, which the program exports under this name.");
            w.Open($"public static {JType(method.ReturnType)} {export.Name}({string.Join(", ", parameters)})");
            w.Open("try");
            w.Line(method.ReturnType.IsVoid ? target + ";" : $"return {target};");
            w.Reopen("catch (java.lang.Throwable error)");
            w.Comment("An exception does not leave an exported method: the program ends here.");
            w.Line($"{Runtime}.Threads.unhandled(error);");
            w.Line("throw new java.lang.IllegalStateException();");
            w.Close();
            w.Close();
        }
        w.Close();
        return StartHeader(project) + w;
    }
}
