using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

// -------------------------------------------------------------------------------------------------
// A program written as a library (JSEmitterOptions.Library; AGENTS.md, "Libraries")
//
// The file is the file of the program with another end, and nothing else of what is made from
// the C# differs: where a program runs Main when the file is loaded, a library runs nothing and
// gives its host one object, with a function for everything a host calls:
//
//   CS2X_Main(args)      the static constructors and Main, with an array of texts or nothing as
//                        its arguments. It returns what Main returned.
//   CS2X_Shutdown()      sets what Environment.HasShutdownStarted reads (cs2x_shutdown in the
//                        runtime file).
//   <name>(...)          one for each exported method, under the name it is exported by.
//
// The object is module.exports where the file is loaded as a module of node.js (require), and
// anywhere else a global variable with the name of the file: a page that loads Game.js has the
// object Game.
//
// One thread. JavaScript runs Main to its end before the host gets CS2X_Main back, so the one
// time a host can call an exported method, or CS2X_Shutdown for a program that is running, is
// inside a function of the host that the program calls (an extern method of the program). That
// is why such a call is a call of every exported method to the emitter (IsOfTheHost,
// JSEmitter.Results.cs): a function that is running when the host is called can be entered
// again, and then has no objects that are made once.
//
// What a host passes and gets:
//
//   a number, a char, an enum   a number
//   bool                        true or false
//   long, ulong                 two numbers, as everywhere in this target (JSEmitter.Wide.cs): a
//                               parameter is two arguments, the low 32 bits first, and a result
//                               is an array of the two
//   a struct                    an object with the fields of the struct. The method gets a copy
//                               of what it is given, so any object with those fields will do,
//                               and what it returns is a new object, which is the host's.
//
// An exception does not leave an exported method (cs2x_library_failed, below): it is reported
// as an exception nothing caught and the program ends, as it does after Environment.Exit(1).
// node.js ends there. A browser cannot be ended, so there the program is left the way
// Environment.Exit leaves it: with a cs2x_exit_signal, which passes the function of the host and
// the code of the program that called it, and CS2X_Main returns 1.
// -------------------------------------------------------------------------------------------------
public sealed partial class JSEmitter
{
    /// <summary>The function of a library that runs the program.</summary>
    public const string LibraryMainName = "CS2X_Main";

    /// <summary>The function of a library that asks the program to end.</summary>
    public const string LibraryShutdownName = "CS2X_Shutdown";

    /// <summary>The variable of the file that holds the object a host gets.</summary>
    private const string LibraryObject = "cs2x_library";

    /// <summary>
    /// The names an exported method cannot have in a library of this target: a member every
    /// JavaScript object has already, which the object a host gets would lose. The analyzers
    /// and the loader know no target, so this is the place that refuses them.
    /// </summary>
    private void CheckExports()
    {
        foreach (IRExport export in _program.Exports)
        {
            if (!JSNames.IsMemberOfEveryObject(export.Name)) continue;
            string where = export.Location is { } location ? $"{location.File}({location.Line}): " : "";
            throw new JSEmitException(
                $"{where}'{export.Name}' cannot be the name '{export.Method.DeclaringType.FullName}.{export.Method.Name}' is exported under (EntryPoint) in a library of the JS target: " +
                "every JavaScript object has a member of that name already.");
        }
    }

    /// <summary>The end of the file of a library: the object a host gets, in place of the start of a program.</summary>
    private string GenerateLibrary(string programName)
    {
        var w = new JSWriter();
        IRMethod entry = _program.EntryPoint!;
        string arguments = "";
        if (entry.Parameters.Count == 1)
        {
            IRType arrayType = entry.Parameters[0].Type;
            arguments = _tagged.Contains(arrayType) ? $"cs2x_tag(cs2x_library_arguments(args), {StringLiteral(arrayType.FullName)})" : "cs2x_library_arguments(args)";
        }
        string call = $"{_names.Method(entry)}({arguments})";

        w.Comment("An exception that nothing caught, in Main or in an exported method. The result is what is thrown on, or what Main ends with.");
        w.Open("function cs2x_library_failed(error)");
        w.Comment("Environment.Exit, where the engine cannot end the program itself: it goes on to CS2X_Main.");
        w.Line("if (error instanceof cs2x_exit_signal) return error;");
        if (_program.ExceptionType != null && HasConstructor(_program.ExceptionType))
        {
            w.Open($"if (error instanceof {_names.Type(_program.ExceptionType)})");
            if (_program.RuntimeHooks.TryGetValue("UnhandledException", out IRMethod? hook) && HasBody(hook) && hook.Parameters.Count == 1)
            {
                w.Line($"{_names.Method(hook)}(error);");
            }
            else
            {
                w.Line("cs2x_console_error_write_line(\"Unhandled exception.\");");
            }
            w.Comment("The program ends, as after Environment.Exit(1).");
            w.Line("cs2x_flush();");
            w.Line("if (cs2x_node) process.exit(1);");
            w.Line("return new cs2x_exit_signal(1);");
            w.Close();
        }
        w.Comment("An error of the engine itself, such as the use of a null reference in a build without null checks: the host gets it as it is.");
        w.Line("cs2x_flush();");
        w.Line("return error;");
        w.Close();
        w.Line();

        w.Comment("What a host calls.");
        w.Line($"var {LibraryObject} = {{}};");
        w.Line();

        w.Comment("Runs the program: the static constructors and Main. It returns what Main returned, and does not end the engine.");
        w.Open($"{LibraryObject}.{LibraryMainName} = function (args)");
        w.Line("var cs2x_exit_code = 0;");
        w.Open("try");
        // Every static constructor, once, in the order the program has for them (IRStartup).
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Method(type.StaticConstructor!)}();");
        w.Line(entry.ReturnType.IsVoid ? call + ";" : $"cs2x_exit_code = {call};");
        w.Reopen("catch (error)");
        w.Line("error = cs2x_library_failed(error);");
        w.Line("if (!(error instanceof cs2x_exit_signal)) throw error;");
        w.Line("cs2x_exit_code = error.code;");
        w.Close();
        w.Line("cs2x_flush();");
        w.Line("return cs2x_exit_code;");
        w.Close(";");
        w.Line();

        w.Comment("Asks the program to end: Environment.HasShutdownStarted is true from now on.");
        w.Open($"{LibraryObject}.{LibraryShutdownName} = function ()");
        w.Line("cs2x_shutdown = true;");
        w.Close(";");
        w.Line();

        foreach (IRExport export in _program.Exports)
        {
            IRMethod method = export.Method;
            var parameters = new List<string>();
            var passed = new List<string>();

            // A struct result is written into an object the caller makes (JSEmitter.Results.cs): here a new one, which is the host's.
            if (ReturnsStruct(method)) passed.Add($"new {_names.Type(method.ReturnType)}()");
            var taken = new HashSet<string>(StringComparer.Ordinal) { "error" };
            foreach (IRParameter parameter in method.Parameters)
            {
                string name = JSNames.Sanitize(parameter.Name);
                while (JSNames.IsReserved(name) || name.StartsWith("cs2x_", StringComparison.Ordinal) || !taken.Add(name)) name += "_";
                parameters.Add(name);
                if (IsWide(parameter.Type))
                {
                    // Two numbers, the low half first, as every function of the program takes it.
                    parameters.Add(High(name));
                    passed.Add(name);
                    passed.Add(High(name));
                }
                else
                {
                    // The method owns a struct it is given, as every method of the program does: it gets a copy of the host's object.
                    passed.Add(parameter.Type.Kind == IRTypeKind.Struct ? $"{_names.Clone(parameter.Type)}({name})" : name);
                }
            }

            string exported = $"{_names.Method(method)}({string.Join(", ", passed)})";
            w.Comment(method.DisplayName);
            w.Open($"{LibraryObject}.{export.Name} = function ({string.Join(", ", parameters)})");
            w.Open("try");
            if (method.ReturnType.IsVoid) w.Line(exported + ";");
            else if (IsWide(method.ReturnType)) w.Line($"return [{exported}, {HighResult}];");
            else w.Line($"return {exported};");
            w.Reopen("catch (error)");
            w.Line("throw cs2x_library_failed(error);");
            w.Close();
            w.Close(";");
            w.Line();
        }

        w.Comment($"The object is what require gives in node.js, and the global variable {programName} anywhere else.");
        w.Line($"if (typeof module === \"object\" && module !== null && typeof module.exports === \"object\" && module.exports !== null) module.exports = {LibraryObject};");
        w.Line($"else cs2x_global.{programName} = {LibraryObject};");
        return w.ToString();
    }
}
