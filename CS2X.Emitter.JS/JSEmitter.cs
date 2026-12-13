using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

/// <summary>
/// Lowers IntermediateSyntax to JavaScript: one file that node.js runs and a page loads.
///
/// JavaScript lowering decisions (see also the comments next to each piece of code):
///
///  * The file. The whole program is inside one function in strict mode, so nothing of it is
///    visible to a page. It is written in the syntax of ECMAScript 5 (var, function), so that
///    an engine too old for the program can still read it and say so: the first thing the
///    program does is check that the engine is one the platform names.
///
///  * Values. bool is a boolean; char, the integers up to 32 bits and the enums over them are
///    numbers; float and double are numbers (a float is a double inside); a string is a
///    JavaScript string and null is null. An int is kept a 32-bit integer ("| 0", Math.imul),
///    because that is the fast form of a number; no other type is brought back into its range
///    but by a cast the program wrote (JSEmitter.Expressions.cs, "Numbers").
///
///  * long and ulong are two numbers, the low and the high 32 bits: two variables, two fields,
///    two array elements, two arguments. No object is made for a value, and BigInt is not
///    used (JSEmitter.Wide.cs).
///
///  * Classes. A class is a constructor function that sets every field, those of the base
///    classes included, to its zero value; the prototype of a class inherits from the prototype
///    of its base class. A C# constructor is a function Type__ctor($this, ...) that returns $this.
///    A method is a function Type_Method($this, ...), called directly. A virtual method is also
///    on the prototype, under the name of its slot, and a virtual call is o.Name$v3(o, ...).
///
///  * Structs. A struct value is an object, and every variable, field and array element of a
///    struct type has an object of its own, for as long as it exists. Assigning copies the
///    fields into that object (Type$copy), so assigning allocates nothing and a "ref" to a
///    struct is the object itself. A function that returns a struct, and a constructor of one,
///    writes into the object the caller gives it, which is the object the value is assigned
///    to; a value that is only needed for a moment is in an object that is made once
///    (JSEmitter.Results.cs). A function that only reads a struct parameter is given the
///    caller's object (JSEmitter.Borrow.cs). Only a value that is kept elsewhere (a box, an
///    element of a new array) is a new object (Type$clone).
///
///  * By reference. A "ref", "out" or "in" parameter of a type that is not a struct is two
///    JavaScript parameters, an object and a key: the storage is object[key]. A field is passed
///    as (owner, "name"), an array element as (array, index), and a local that is passed by
///    reference anywhere lives in a holder object from the start: (holder, "v"). A long or
///    ulong has a key for each half.
///
///  * Boxes. A boxed value is an object with the field "v" ("v" and "v$hi" for a long or
///    ulong), of a constructor per value type whose prototype has the virtual methods (they
///    take the value out of the box).
///
///  * Arrays. An array of numbers is the typed array of its element type (bool is Uint8Array,
///    char is Uint16Array; long and ulong are an Int32Array with two numbers for each
///    element), every other array a JavaScript array.
///
///  * Delegates are functions. One over an instance method is a closure that passes the object.
///
///  * Static constructors run when the program starts: each is called once, in the order of
///    IRProgram.StaticConstructorOrder, before Main. No code asks whether one has run.
///
///  * Evaluation order is that of C#, which JavaScript shares: left to right. What an
///    expression has to do first is written into it with the comma operator, and temporaries
///    ($t1) are variables of the function. All variables are declared at the top of a function.
///
///  * Exceptions are thrown and caught with throw and try. A catch clause tests the type and
///    throws on what it does not catch, so an error of the engine itself (a null reference is a
///    TypeError: nothing is checked by default) passes every catch clause of the program.
///
///  * goto. JavaScript has none, so the emitter takes the lowered form of every jump, which
///    IntermediateSyntax has (IRJumps). A jump forward is a "break" out of a labeled block, a jump
///    backward a "continue" of a labeled loop, where the jumps of a statement list nest. Where
///    they do not, that one list becomes a loop around a switch over a state variable. "goto
///    case" sets the value the switch is over and runs the switch again. A function without
///    goto has none of this (JSEmitter.Statements.cs).
///
///  * Native code. The emitter knows no member of the core library by name. A member marked
///    [CS2X.Native("...")] is either a function of the runtime file, called with the receiver
///    first, or JavaScript text with $0, $1 for the receiver and the arguments.
/// </summary>
public sealed partial class JSEmitter
{
    private readonly IRProgram _program;
    private readonly JSEmitterOptions _options;
    private readonly JavaScriptPlatform _platform;
    private readonly JSNames _names = new();
    private readonly List<IRType> _types;

    /// <summary>The functions of the runtime files, by name.</summary>
    private readonly HashSet<string> _runtimeFunctions = new(StringComparer.Ordinal);

    /// <summary>True when the program makes an array of long or ulong: Array.Length of a System.Array then asks the runtime.</summary>
    private bool _wideArrays;

    /// <summary>The value types the program boxes, unboxes or tests an object for: only these have a box.</summary>
    private readonly HashSet<IRType> _boxed = new();

    /// <summary>The array and delegate types the program tests an object for: values of these carry the name of their type.</summary>
    private readonly HashSet<IRType> _tagged = new();

    /// <summary>The static fields that are passed by reference somewhere: each lives in a holder object.</summary>
    private readonly HashSet<IRField> _heldStatics = new();

    /// <summary>Classes that have no instances of their own in JavaScript: the bases of delegate types (a delegate is a function).</summary>
    private readonly HashSet<IRType> _delegateBases = new();
    private readonly IRType? _delegateType;

    /// <summary>Functions the emitter writes for itself, as they are needed: binders of delegates, virtual calls on any object, native text as a function.</summary>
    private readonly JSWriter _helpers = new();
    private readonly HashSet<string> _helperNames = new(StringComparer.Ordinal);
    private readonly Dictionary<IRMethod, string> _nativeWrappers = new();

    private JSEmitter(IRProgram program, JSEmitterOptions options)
    {
        _program = program;
        _options = options;
        Platform platform = options.Platform ?? JSCompiler.DefaultPlatform;
        _platform = platform as JavaScriptPlatform
            ?? throw new JSEmitException($"Platform '{platform.Name}' is a {platform.KindName}; the JS target builds for JavaScript platforms only.");
        _types = OrderTypes(program);

        foreach (IRType type in _types)
        {
            if (type.Kind != IRTypeKind.Delegate) continue;
            _delegateType ??= type;
            for (IRType? ancestor = type.BaseType; ancestor != null && !ReferenceEquals(ancestor, program.ObjectType); ancestor = ancestor.BaseType)
            {
                _delegateBases.Add(ancestor);
            }
        }
    }

    // Each is a conditional compilation symbol of every project when the program is built with the option of that name.
    public const string NullChecksSymbol = "CS2X_NULL_CHECKS";
    public const string BoundsChecksSymbol = "CS2X_BOUNDS_CHECKS";
    public const string CastChecksSymbol = "CS2X_CAST_CHECKS";
    public const string ArithmeticChecksSymbol = "CS2X_ARITHMETIC_CHECKS";
    public const string ArgumentChecksSymbol = "CS2X_ARGUMENT_CHECKS";
    public const string StackNullingSymbol = "CS2X_STACK_NULLING";

    /// <summary>
    /// The symbols C# source of a JavaScript build is compiled with, each on or off: the target
    /// (CS2X_JS) and the build-wide options, so that code which only serves an option is left
    /// out of a build without it.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(JSEmitterOptions? options)
    {
        options ??= new JSEmitterOptions();
        return new Dictionary<string, bool>
        {
            [JSCompiler.TargetSymbol] = true,
            [NullChecksSymbol] = options.NullChecks,
            [BoundsChecksSymbol] = options.BoundsChecks,
            [CastChecksSymbol] = options.CastChecks,
            [ArithmeticChecksSymbol] = options.ArithmeticChecks,
            [ArgumentChecksSymbol] = options.ArgumentChecks,
            [StackNullingSymbol] = options.StackNulling
        };
    }

    /// <summary>Writes the JavaScript program for <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static JSEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, JSEmitterOptions? options = null)
    {
        options ??= new JSEmitterOptions();
        if (program.EntryPoint == null) throw new JSEmitException("The program has no entry point.");
        if (program.ObjectType == null || program.StringType == null) throw new JSEmitException("The program has no core library (System.Object and System.String are required).");

        IRWrittenOrder.UseLowered(program, NeedsWrittenOrder);
        IRAccessorWrite.UseLowered(program, NeedsSeparatedParts);
        IRNullTest.UseLowered(program, test => NeedsOneRead(test, program));
        IRDeconstruction.UseLowered(program, NeedsSeparatedTargets);
        IRAssignedValue.UseLowered(program, value => NeedsWrittenValue(value, program));

        // JavaScript has no goto: every label and every jump to it is taken in the lowered form
        // (IRJumps), blocks and loops that a jump leaves or repeats (JSEmitter.Statements.cs).
        IRJumps.UseLowered(program, jumps => true);

        // Every other compound assignment, "++" and "--" (IRCompoundWrite) keeps the direct form:
        // JavaScript has no operator that keeps an "int" a 32-bit integer, so the place is written
        // twice here as well, but by this emitter (CompoundAssignment, Increment, WideCompound),
        // which tests an index or a reference once and uses the tested index for the read and
        // the write, holds a 64-bit number in two halves, and writes a path that nothing changes
        // twice with no local. The lowered form runs as fast in node (95 and 95 ms, and 157 and
        // 156 ms with every check, for 40 million writes) and is longer, so it is not taken.
        var emitter = new JSEmitter(program, options);
        return emitter.Write(project, outputDirectory);
    }

    /// <summary>
    /// The choice, for one call, between the two forms of a call whose arguments are written in
    /// another order than the parameters (<see cref="IRWrittenOrder"/>); <see cref="Emit"/> asks
    /// it for every such call before anything reads the method bodies. JavaScript
    /// evaluates the receiver of a call and then its arguments from left to right, and this
    /// emitter writes them in parameter order.
    /// So the direct form is what C# does unless the program can tell parameter order from
    /// written order, and only a call where it can needs the lowered form, whose locals hold what
    /// the arguments written too early evaluate. Every other call keeps the direct form: the same
    /// JavaScript as for arguments written in parameter order, with no local added.
    /// </summary>
    private static bool NeedsWrittenOrder(IRWrittenOrder call) => call.ParameterOrderCanBeObserved;

    /// <summary>
    /// The choice of this emitter for a write through an indexer or a property with accessors that
    /// is more than one call (a compound assignment, <c>++</c>, <c>--</c>, an assignment whose value
    /// is used), which IntermediateSyntax offers in two forms (<see cref="IRAccessorWrite"/>). The
    /// direct form reads the receiver and the index arguments where they are, for the get call and
    /// again for the set call, and computes an assigned value before them. This emitter takes the
    /// lowered form, with the receiver and the index arguments in locals in the order of C#, where
    /// a program can tell the difference: a part changes what a part before it reads. Every other
    /// write keeps the direct form: the same JavaScript as it wrote before there were two forms, with no local added.
    /// </summary>
    private static bool NeedsSeparatedParts(IRAccessorWrite write) => write.OrderCanBeObserved;

    /// <summary>
    /// The choice of this emitter for a value that is tested for null and then used (<c>??</c>,
    /// <c>?.</c>, <c>?[]</c>, <c>??=</c>) and that another thread can reach, which
    /// IntermediateSyntax offers in two forms (<see cref="IRNullTest"/>). The direct form reads the
    /// field or the array element where it is, for the test and again for the use, and nothing is
    /// evaluated between the two reads. A JavaScript program has one
    /// thread, so nothing can change the value between them, and every test keeps the direct form:
    /// the same JavaScript as before for <c>??</c>, with no local added.
    /// </summary>
    private static bool NeedsOneRead(IRNullTest test, IRProgram program) => false;

    /// <summary>
    /// The choice of this emitter for a deconstruction into targets that are found with something
    /// (a field of an object, an array element, an indexer, a property with accessors), which
    /// IntermediateSyntax offers in two forms (<see cref="IRDeconstruction"/>). The direct form
    /// reads what a target is found with when the target is written, after the value was evaluated
    /// and the targets before it were written. This emitter takes the lowered form, with those
    /// parts in locals in the order of C#, where a program can tell the difference: the value, or
    /// a write to an earlier target, changes what a later target is found with. Every other
    /// deconstruction keeps the direct form, with no local added.
    /// </summary>
    private static bool NeedsSeparatedTargets(IRDeconstruction deconstruction) => deconstruction.OrderCanBeObserved;

    /// <summary>
    /// The choice of this emitter for a write to a place another thread can reach (a field, an
    /// array element, what a by-reference parameter refers to) whose value is used, which
    /// IntermediateSyntax offers in two forms (<see cref="IRAssignedValue"/>): an assignment, and
    /// with a built-in operator a compound assignment, "++" and "--". In C# the value is the one
    /// that was written, or for "place++" the one the new value was made from. A JavaScript
    /// program has one thread, and the value of an assignment in JavaScript is the value that
    /// was written, so every such write keeps the direct form: the same JavaScript as before,
    /// with no local added.
    /// </summary>
    private static bool NeedsWrittenValue(IRAssignedValue value, IRProgram program) => false;

    // ---------------------------------------------------------------------------------------------
    // The output file
    // ---------------------------------------------------------------------------------------------

    private static readonly Regex RuntimeFunction = new(@"^function\s+([A-Za-z_][A-Za-z0-9_]*)\s*\(", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    private JSEmitResult Write(ProjectInfo project, string outputDirectory)
    {
        // The native code of a JavaScript program is the runtime file of its core library and nothing else.
        var runtime = new List<string>();
        (ProjectInfo Project, string File)? foreign = null;
        foreach (ProjectInfo dependency in project.GetBuildOrder())
        {
            foreach (string file in dependency.NativeSources)
            {
                if (file.EndsWith(".js", StringComparison.OrdinalIgnoreCase)) runtime.Add(file);
                else foreign ??= (dependency, file);
            }
            foreach (string file in dependency.NativeHeaders.Concat(dependency.NativeGCSources.Values)) foreign ??= (dependency, file);
        }

        if (runtime.Count == 0)
        {
            throw new JSEmitException(foreign != null
                ? $"The program is built against a core library for another target: '{foreign.Value.Project.Name}' has native code that is not JavaScript ('{Path.GetFileName(foreign.Value.File)}'). " +
                  "A JavaScript program needs CS2X.CoreLib.JS: reference it in the project where the property CS2XTarget is 'js'."
                : "The core library of the program has no JavaScript runtime file. A JavaScript program needs CS2X.CoreLib.JS: reference it in the project where the property CS2XTarget is 'js'.");
        }
        if (foreign != null)
        {
            throw new JSEmitException(
                $"Project '{foreign.Value.Project.Name}' has native code ('{Path.GetFileName(foreign.Value.File)}'). " +
                "The JS target has native code in its core library only; a project cannot add its own yet.");
        }
        if (_program.CanStartThreads)
        {
            throw new JSEmitException(
                "The program starts a thread (System.Threading.Thread.Start). The JS target has no threads yet: a JavaScript program runs on one thread.");
        }

        var runtimeText = new StringBuilder();
        foreach (string file in runtime)
        {
            if (!File.Exists(file)) throw new JSEmitException($"Runtime file '{file}' does not exist.");
            string text = File.ReadAllText(file).Replace("\r\n", "\n");
            foreach (Match match in RuntimeFunction.Matches(text)) _runtimeFunctions.Add(match.Groups[1].Value);
            runtimeText.Append(text.TrimEnd('\n')).Append('\n');
        }

        Scan();
        FindReentrantFunctions();
        FindBorrowedParameters();
        AssignNames();
        GenerateCheckFailures();

        // Bodies first: emitting them discovers the helper functions.
        string code = GenerateCode();
        string types = GenerateTypes();
        string statics = GenerateStatics();
        string startup = GenerateStartup();
        string helpers = _helpers.ToString();
        string storage = _storage.ToString();

        string programName = JSNames.Sanitize(project.Name);
        var output = new StringBuilder();
        output.Append(FileComment(project));
        output.Append("(function () {\n\"use strict\";\n\n");
        output.Append(Banner("Can this engine run the program?"));
        output.Append(GenerateEngineCheck());
        output.Append(Banner("Build options"));
        output.Append("var cs2x_debug = ").Append(_options.Debug ? "true" : "false").Append(";\n\n");
        output.Append(Banner("Runtime"));
        output.Append(runtimeText).Append('\n');

        if (helpers.Length > 0) output.Append(Banner("Helpers")).Append(helpers);
        output.Append(Banner("Types"));
        output.Append(types);
        output.Append(Banner("Static fields"));
        output.Append(statics);
        if (storage.Length > 0) output.Append(Banner("Objects that are made once: temporaries and locals of struct types")).Append(storage).Append('\n');
        output.Append(Banner("Code"));
        output.Append(code);
        output.Append(Banner("Startup"));
        output.Append(startup);
        output.Append("})();\n");

        string directory = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, programName + ".js");
        File.WriteAllText(path, output.ToString(), new UTF8Encoding(false));
        var result = new JSEmitResult(directory, programName, _platform, path);

        // The page that loads the program in a browser; a program for node.js alone has none.
        string page = Path.Combine(directory, programName + ".html");
        if (JSHostPage.IsFor(_platform))
        {
            File.WriteAllText(page, JSHostPage.Text(programName), new UTF8Encoding(false));
            result.PageFile = page;
        }
        else if (File.Exists(page))
        {
            // Left by a build of the same program for a browser: it would load a program that refuses to run there.
            File.Delete(page);
        }
        return result;
    }

    private string FileComment(ProjectInfo project)
    {
        var builder = new StringBuilder();
        builder.Append("/*\n");
        builder.Append(" * ").Append(JSWriter.SafeComment(project.Name)).Append(" - generated by CS2X (JavaScript emitter).\n");
        builder.Append(" * Platform: ").Append(JSWriter.SafeComment(_platform.Name + " (" + _platform.Description + ")")).Append(".\n");
        builder.Append(" * This single file holds the whole program: the generated code and the JavaScript runtime of\n");
        builder.Append(" * the core library. node.js runs it, and a page loads it with a script element.\n");
        builder.Append(" * Do not edit; change the C# source instead.\n");

        var options = new List<string>();
        if (_options.Debug) options.Add("debug");
        if (_options.NullChecks) options.Add("null checks");
        if (_options.BoundsChecks) options.Add("bounds checks");
        if (_options.CastChecks) options.Add("cast checks");
        if (_options.ArithmeticChecks) options.Add("arithmetic checks");
        if (_options.ArgumentChecks) options.Add("argument checks");
        if (_options.StackNulling) options.Add("stack nulling");
        if (options.Count > 0) builder.Append(" * Built with: ").Append(string.Join(", ", options)).Append(".\n");
        builder.Append(" */\n");
        return builder.ToString();
    }

    private static string Banner(string title)
    {
        return "/* ==== " + JSWriter.SafeComment(title) + " " + new string('=', Math.Max(4, 86 - title.Length)) + " */\n\n";
    }

    // ---------------------------------------------------------------------------------------------
    // The check at the start of the program
    //
    // A program is built for a platform, and says so when it is started somewhere else, instead
    // of failing later in a way nobody understands. This runs before anything else, in the
    // syntax and with the library of ECMAScript 5 only.
    //
    //   general platform (es-2015)       every feature of the level is looked for; the first
    //                                    that is missing is named.
    //   engine platform (chrome-41)      the engine and its version are read (node.js says them
    //                                    itself, a browser in navigator.userAgent); another
    //                                    engine or an older version is refused, a newer one runs.
    //
    // node.js writes the message to standard error and ends with exit code 70, the code a C
    // program of CS2X ends with on a processor it was not built for. A page gets an Error, and
    // its host object, when it has one, the message and the code.
    // ---------------------------------------------------------------------------------------------

    /// <summary>The exit code of a program that was started in an engine it was not built for.</summary>
    public const int WrongEngineExitCode = 70;

    private static readonly (string Feature, string Test, string Name)[] FeatureTests =
    {
        (JavaScriptFeature.TypedArrays, "typeof Int32Array !== \"function\" || typeof Float64Array !== \"function\"", "Int32Array"),
        (JavaScriptFeature.MathImul, "typeof Math.imul !== \"function\"", "Math.imul"),
        (JavaScriptFeature.MathFround, "typeof Math.fround !== \"function\"", "Math.fround"),
        (JavaScriptFeature.Library2015, "typeof Math.trunc !== \"function\"", "Math.trunc"),
        (JavaScriptFeature.Library2015, "typeof String.prototype.repeat !== \"function\"", "String.prototype.repeat"),
        (JavaScriptFeature.Library2015, "typeof String.prototype.includes !== \"function\"", "String.prototype.includes"),
        (JavaScriptFeature.Library2015, "typeof ArrayBuffer.isView !== \"function\"", "ArrayBuffer.isView"),
        (JavaScriptFeature.Library2015, "typeof WeakMap !== \"function\"", "WeakMap")
    };

    private string GenerateEngineCheck()
    {
        var w = new JSWriter();
        w.Open("var cs2x_refusal = (function ()");
        if (_platform is JavaScriptEnginePlatform engine)
        {
            var platforms = PlatformCatalog.All.OfType<JavaScriptEnginePlatform>().ToList();
            string built = $"CS2X: this program was built for {engine.EngineName} {engine.MinimumVersion} or later and cannot run ";
            w.Line("var engine = null, version = 0, match = null, agent;");
            w.Line("var platforms = { " + string.Join(", ", platforms.Select(each => $"{StringLiteral(each.EngineName)}: {StringLiteral(each.Name)}")) + " };");
            w.Open("if (typeof process === \"object\" && process !== null && typeof process.versions === \"object\" && process.versions !== null && typeof process.versions.node === \"string\")");
            w.Line($"engine = {StringLiteral(JavaScriptEnginePlatform.NameOf(JavaScriptEngine.Node))};");
            w.Line("version = parseInt(process.versions.node, 10);");
            w.Close();
            w.Open("else if (typeof navigator === \"object\" && navigator !== null && typeof navigator.userAgent === \"string\")");
            w.Line("agent = navigator.userAgent;");
            w.Line("if ((match = /Firefox\\/(\\d+)/.exec(agent)) !== null) engine = \"Firefox\";");
            w.Line("else if ((match = /(?:Chrome|Chromium)\\/(\\d+)/.exec(agent)) !== null) engine = \"Chrome\";");
            w.Line("else if ((match = /Version\\/(\\d+)\\S* (?:Mobile\\/\\S+ )?Safari\\//.exec(agent)) !== null) engine = \"Safari\";");
            w.Line("if (match !== null) version = parseInt(match[1], 10);");
            w.Close();
            w.Line($"if (engine === {StringLiteral(engine.EngineName)} && version >= {engine.MinimumVersion}) return null;");
            w.Line($"if (engine === null) return {StringLiteral(built + "here. Build it for any browser (cs2x without --platform).")};");
            w.Line($"if (engine === {StringLiteral(engine.EngineName)}) return {StringLiteral(built + "in ")} + engine + \" \" + version + \".\";");
            w.Line($"return {StringLiteral(built + "in ")} + engine + \" \" + version + \". Build it for this \" + (engine === {StringLiteral(JavaScriptEnginePlatform.NameOf(JavaScriptEngine.Node))} ? \"engine\" : \"browser\") + \" (cs2x --platform \" + platforms[engine] + \") or for any browser (cs2x without --platform).\";");
        }
        else
        {
            string level = _platform is JavaScriptLanguagePlatform language ? language.LevelName : _platform.Name;
            w.Line("var missing = null;");
            bool first = true;
            foreach ((string feature, string test, string name) in FeatureTests)
            {
                if (!_platform.Has(feature)) continue;
                w.Line($"{(first ? "if" : "else if")} ({test}) missing = {StringLiteral(name)};");
                first = false;
            }
            w.Line($"return missing === null ? null : {StringLiteral($"CS2X: this program needs JavaScript {level} and cannot run here: ")} + missing + \" is missing.\";");
        }
        w.Close(")();");
        w.Line();
        w.Open("if (cs2x_refusal !== null)");
        w.Open("if (typeof process === \"object\" && process !== null && typeof process.versions === \"object\" && process.versions !== null && typeof process.versions.node === \"string\")");
        w.Comment("Written before the process ends, also where standard error is a pipe.");
        w.Line("try { require(\"fs\").writeSync(2, cs2x_refusal + \"\\n\"); } catch (error) { process.stderr.write(cs2x_refusal + \"\\n\"); }");
        w.Line($"process.exit({WrongEngineExitCode});");
        w.Close();
        w.Open("if (typeof cs2x_host === \"object\" && cs2x_host !== null)");
        w.Line("if (typeof cs2x_host.error === \"function\") cs2x_host.error(cs2x_refusal + \"\\n\");");
        w.Line($"if (typeof cs2x_host.exit === \"function\") cs2x_host.exit({WrongEngineExitCode});");
        w.Close();
        w.Line("throw new Error(cs2x_refusal);");
        w.Close();
        w.Line();
        return w.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // What the whole program says about its parts
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// One pass over every expression of the program, for what has to be known before the first
    /// function is written: which value types have a box, which array and delegate types are
    /// tested for, and which static fields are passed by reference.
    /// </summary>
    private void Scan()
    {
        foreach (IRMethod method in _program.AllMethods)
        {
            if (method.Body == null) continue;
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                switch (expression)
                {
                    case IRCast { Kind: IRCastKind.Box } box:
                        _boxed.Add(box.Operand.Type);
                        break;
                    case IRCast { Kind: IRCastKind.Unbox } unbox:
                        _boxed.Add(unbox.Type);
                        break;
                    case IRCast { Kind: IRCastKind.Downcast } downcast when _options.CastChecks:
                        NoteTest(downcast.Type);
                        break;
                    case IRIsInstance isInstance:
                        NoteTest(isInstance.TargetType);
                        break;
                    case IRAsInstance asInstance:
                        NoteTest(asInstance.Type);
                        break;
                    case IRCall call:
                        NoteHeldStatics(call.Method, call.Arguments);
                        break;
                    case IRNewArray array when IsWide(array.Type.ElementType!):
                        _wideArrays = true;
                        break;
                    case IRNewObject { Constructor: { } constructor } creation:
                        NoteHeldStatics(constructor, creation.Arguments);
                        break;
                }
            }
        }
    }

    private void NoteTest(IRType type)
    {
        if (type.IsValueType) _boxed.Add(type);
        else if (type.Kind is IRTypeKind.Array or IRTypeKind.Delegate) _tagged.Add(type);
    }

    private void NoteHeldStatics(IRMethod method, IReadOnlyList<IRExpression> arguments)
    {
        for (int i = 0; i < arguments.Count && i < method.Parameters.Count; i++)
        {
            if (!method.Parameters[i].IsByReference) continue;
            IRExpression argument = arguments[i];
            while (argument is IRSequence sequence) argument = sequence.Value;
            if (argument is IRFieldAccess { Instance: null } access && access.Type.Kind != IRTypeKind.Struct) _heldStatics.Add(access.Field);
        }
    }

    /// <summary>Orders types so that a base class comes before the classes that derive from it.</summary>
    private static List<IRType> OrderTypes(IRProgram program)
    {
        var result = new List<IRType>();
        var visited = new HashSet<IRType>();

        void Visit(IRType type)
        {
            if (!visited.Add(type)) return;
            if (type.BaseType != null) Visit(type.BaseType);
            if (type.Kind != IRTypeKind.Void) result.Add(type);
        }

        foreach (IRType type in program.Types) Visit(type);
        return result;
    }

    private void AssignNames()
    {
        foreach (IRType type in _types) _names.Type(type);
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields) _names.StaticField(field);
            foreach (IRMethod method in type.Methods)
            {
                if (!method.IsExtern) _names.Method(method);
            }
        }
    }

    private static bool HasBody(IRMethod method) => !method.IsExtern && !method.IsAbstract && method.Body != null;



    private bool IsString(IRType type) => ReferenceEquals(type, _program.StringType);

    /// <summary>True for a class that is a constructor function with a prototype: not a static class, not string, and not a base of arrays or delegates.</summary>
    private bool HasConstructor(IRType type)
    {
        return type.Kind == IRTypeKind.Class && !type.IsStatic && !IsString(type)
            && !ReferenceEquals(type, _program.ArrayType) && !_delegateBases.Contains(type);
    }

    /// <summary>
    /// True when a reference of this static type can be something that has no prototype of the
    /// program: a string, an array or a delegate. A virtual call on it cannot read the function
    /// from the object (<see cref="VirtualHelper"/>).
    /// </summary>
    private bool IsOpaque(IRType type)
    {
        return ReferenceEquals(type, _program.ObjectType) || IsString(type) || type.Kind is IRTypeKind.Array or IRTypeKind.Delegate
            || ReferenceEquals(type, _program.ArrayType) || _delegateBases.Contains(type);
    }

    // ---------------------------------------------------------------------------------------------
    // Types
    // ---------------------------------------------------------------------------------------------

    private string GenerateTypes()
    {
        var w = new JSWriter();
        foreach (IRType type in _types)
        {
            if (type.Kind == IRTypeKind.Struct) WriteStruct(w, type);
            else if (HasConstructor(type)) WriteClass(w, type);
        }
        foreach (IRType type in _types)
        {
            if (type.IsValueType && _boxed.Contains(type)) WriteBox(w, type);
        }
        return w.ToString();
    }

    /// <summary>The zero value a field, a static or an array element starts with. A long or ulong is two zeros, and is not asked for here.</summary>
    private string ZeroValue(IRType type)
    {
        if (type.IsReferenceType) return "null";
        if (type.Kind == IRTypeKind.Struct) return $"new {_names.Type(type)}()";
        if (IsWide(type)) throw new JSEmitException($"Internal error: the zero of the 64-bit type '{type.FullName}' was asked for as one value.");
        return Canon(type.ScalarPrimitive) == IRPrimitive.Boolean ? "false" : "0";
    }

    /// <summary>The statements that set a field of the object <paramref name="owner"/> to zero: two for a long or ulong.</summary>
    private IEnumerable<string> ZeroField(string owner, IRField field)
    {
        string member = _names.Field(field);
        if (IsWide(field.Type)) return WideFields(owner + ".", member, 0).Select(text => text + ";");
        return new[] { $"{owner}.{member} = {ZeroValue(field.Type)};" };
    }

    /// <summary>The instance fields of a class, those of its base classes first.</summary>
    private static List<IRField> AllFields(IRType type)
    {
        var chain = new List<IRType>();
        for (IRType? current = type; current != null; current = current.BaseType) chain.Add(current);
        chain.Reverse();
        return chain.SelectMany(each => each.Fields).ToList();
    }

    private void WriteClass(JSWriter w, IRType type)
    {
        string name = _names.Type(type);
        w.Comment(type.FullName);
        w.Open($"function {name}()");
        foreach (IRField field in AllFields(type))
        {
            foreach (string line in ZeroField("this", field)) w.Line(line);
        }
        w.Close();
        if (type.BaseType != null && HasConstructor(type.BaseType)) w.Line($"{name}.prototype = Object.create({_names.Type(type.BaseType)}.prototype);");
        w.Line($"{name}.prototype.$n = {StringLiteral(type.FullName)};");
        WriteSlots(w, type, name, boxed: false);
        w.Line();
    }

    /// <summary>A struct: the constructor makes the zero value, $copy copies one value into another, $clone makes a new one, $zero sets one to zero.</summary>
    private void WriteStruct(JSWriter w, IRType type)
    {
        string name = _names.Type(type);
        w.Comment(type.FullName);
        w.Open($"function {name}()");
        foreach (IRField field in type.Fields)
        {
            foreach (string line in ZeroField("this", field)) w.Line(line);
        }
        w.Close();
        w.Open($"function {_names.Copy(type)}(to, from)");
        foreach (IRField field in type.Fields)
        {
            string member = _names.Field(field);
            w.Line(field.Type.Kind == IRTypeKind.Struct
                ? $"{_names.Copy(field.Type)}(to.{member}, from.{member});"
                : $"to.{member} = from.{member};");
            if (IsWide(field.Type)) w.Line($"to.{High(member)} = from.{High(member)};");
        }
        w.Line("return to;");
        w.Close();
        w.Open($"function {_names.Clone(type)}(from)");
        w.Line($"return {_names.Copy(type)}(new {name}(), from);");
        w.Close();
        if (_zeroed.Contains(type))
        {
            w.Open($"function {name}$zero(to)");
            foreach (IRField field in type.Fields)
            {
                if (field.Type.Kind == IRTypeKind.Struct)
                {
                    w.Line($"{Zero(field.Type)}(to.{_names.Field(field)});");
                    continue;
                }
                foreach (string line in ZeroField("to", field)) w.Line(line);
            }
            w.Line("return to;");
            w.Close();
        }
        w.Line($"{name}.prototype.$copy = {_names.Copy(type)};");
        w.Line();
    }

    /// <summary>
    /// The box of a value type: an object that holds the value in "v" (a long or ulong in "v"
    /// and "v$hi") and has the virtual methods, which take the value out.
    /// </summary>
    private void WriteBox(JSWriter w, IRType type)
    {
        string name = _names.Box(type);
        w.Comment("boxed " + type.FullName);
        w.Open(IsWide(type) ? $"function {name}(v, v$hi)" : $"function {name}(v)");
        w.Line("this.v = v;");
        if (IsWide(type)) w.Line("this.v$hi = v$hi;");
        w.Close();
        if (type.BaseType != null && HasConstructor(type.BaseType)) w.Line($"{name}.prototype = Object.create({_names.Type(type.BaseType)}.prototype);");
        w.Line($"{name}.prototype.$n = {StringLiteral(type.FullName)};");
        if (type.Kind == IRTypeKind.Enum) w.Line($"{name}.prototype.$b = {Bits(Canon(type.ScalarPrimitive)) / 8};");
        WriteSlots(w, type, name, boxed: true);
        w.Line();
    }

    /// <summary>The name of a virtual slot on a prototype. No field has it: "$v" is in no name made from C#.</summary>
    private static string SlotName(IRMethod method)
    {
        IRMethod slotMethod = method.SlotMethod ?? method;
        return JSNames.Sanitize(slotMethod.Name) + "$v" + method.VirtualSlot.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Puts on a prototype the virtual methods the type implements itself; the others are inherited from the prototype of its base class.</summary>
    private void WriteSlots(JSWriter w, IRType type, string owner, bool boxed)
    {
        for (int slot = 0; slot < type.VirtualTable.Count; slot++)
        {
            IRMethod implementation = type.VirtualTable[slot];
            if (!ReferenceEquals(implementation.DeclaringType, type)) continue;
            if (!HasBody(implementation) && !implementation.IsExtern) continue;

            string function = FunctionReference(implementation);
            if (!boxed)
            {
                w.Line($"{owner}.prototype.{SlotName(implementation)} = {function};");
                continue;
            }

            // The method takes the value; a virtual call passes the box.
            var parameters = new List<string> { "box" };
            for (int i = 0; i < JSParameterCount(implementation); i++) parameters.Add("a" + i.ToString(CultureInfo.InvariantCulture));
            string arguments = (IsWide(type) ? "box.v, box.v$hi" : "box.v") + string.Concat(parameters.Skip(1).Select(parameter => ", " + parameter));
            w.Line($"{owner}.prototype.{SlotName(implementation)} = function ({string.Join(", ", parameters)}) {{ return {function}({arguments}); }};");
        }
    }

    /// <summary>
    /// The number of JavaScript parameters the parameters of a method are: two for one passed by
    /// reference, unless it is a struct, and one for the object the result of a struct type goes
    /// into. A long or ulong is two, and three by reference.
    /// </summary>
    private static int JSParameterCount(IRMethod method)
    {
        int count = ReturnsStruct(method) ? 1 : 0;
        foreach (IRParameter parameter in method.Parameters)
        {
            bool wide = IsWide(parameter.Type);
            if (parameter.IsByReference && parameter.Type.Kind != IRTypeKind.Struct) count += wide ? 3 : 2;
            else count += wide ? 2 : 1;
        }
        return count;
    }

    // ---------------------------------------------------------------------------------------------
    // Static fields
    // ---------------------------------------------------------------------------------------------

    private string StaticName(IRField field) => _heldStatics.Contains(field) ? _names.StaticField(field) + "$h" : _names.StaticField(field);

    private string GenerateStatics()
    {
        var w = new JSWriter();
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields)
            {
                if (IsWide(field.Type))
                {
                    long constant = field.ConstantInitializer is { Value: not null } initializer ? ToInt64(initializer.Value) : 0;
                    string halves = string.Join(", ", WideFields("", _heldStatics.Contains(field) ? "v" : StaticName(field), constant));
                    w.Line(_heldStatics.Contains(field) ? $"var {StaticName(field)} = {{ {halves.Replace(" =", ":", StringComparison.Ordinal)} }};" : $"var {halves};");
                    continue;
                }
                string value = field.ConstantInitializer != null ? Literal(field.ConstantInitializer) : ZeroValue(field.Type);
                w.Line(_heldStatics.Contains(field) ? $"var {StaticName(field)} = {{ v: {Unwrap(value)} }};" : $"var {StaticName(field)} = {Unwrap(value)};");
            }
        }
        w.Line();
        return w.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // Native code: functions of the runtime file, and JavaScript text
    // ---------------------------------------------------------------------------------------------

    /// <summary>The native name of an extern method, without the mark that says its result is never null.</summary>
    private static string NativeText(IRMethod method)
    {
        string? name = method.NativeName;
        if (string.IsNullOrEmpty(name))
        {
            throw new JSEmitException($"'{method.DisplayName}' is extern and has no [CS2X.Native] attribute that says what implements it in JavaScript.");
        }
        return name[0] == '!' ? name.Substring(1) : name;
    }

    /// <summary>JavaScript text has one operand for each operand of C#, so it cannot take or give a 64-bit value: such a method is a function of the runtime file.</summary>
    private static void RefuseWideText(IRMethod method)
    {
        if (IsWide(method.ReturnType) || (method.HasThis && IsWide(method.DeclaringType)) || method.Parameters.Any(parameter => IsWide(parameter.Type)))
        {
            throw new JSEmitException($"Internal error: '{method.DisplayName}' is JavaScript text and takes or returns a long or ulong. It has to be a function of the runtime file.");
        }
    }

    private static bool IsIdentifierText(string text)
    {
        if (text.Length == 0 || char.IsAsciiDigit(text[0])) return false;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_')) return false;
        }
        return true;
    }

    /// <summary>The runtime function that implements an extern method, when its native name is one.</summary>
    private string RuntimeFunctionName(IRMethod method, string name)
    {
        if (!_runtimeFunctions.Contains(name))
        {
            throw new JSEmitException($"'{method.DisplayName}' is implemented by the function '{name}', which the JavaScript runtime of the core library does not have. The JS target does not support it yet.");
        }
        return name;
    }

    /// <summary>
    /// Expands the JavaScript text of an extern method. "$0", "$1" ... stand for its operands
    /// (the receiver of an instance method first); "$s0" for an operand that is a string where
    /// null counts as the empty string. Every operand is used once and in order, so that the
    /// text evaluates them as a call would. An operand between two delimiters of the text stands
    /// alone, as an argument or an index does, and has no parentheses of its own; anywhere else
    /// it is an operand of the text and keeps them.
    /// </summary>
    private static string ExpandNative(IRMethod method, string template, int operandCount, Func<int, bool, string> operand)
    {
        var builder = new StringBuilder();
        int next = 0;
        for (int i = 0; i < template.Length; i++)
        {
            char c = template[i];
            int digits = i + 1;
            bool asString = c == '$' && digits < template.Length && template[digits] == 's';
            if (asString) digits++;
            if (c != '$' || digits >= template.Length || !char.IsAsciiDigit(template[digits]))
            {
                builder.Append(c);
                continue;
            }

            int end = digits;
            while (end < template.Length && char.IsAsciiDigit(template[end])) end++;
            int index = int.Parse(template.AsSpan(digits, end - digits), NumberStyles.None, CultureInfo.InvariantCulture);
            if (index != next || index >= operandCount)
            {
                throw new JSEmitException($"Internal error: the JavaScript of '{method.DisplayName}' ('{template}') must use each of its {operandCount} operands once, in order.");
            }
            int before = i - 1;
            while (before >= 0 && template[before] == ' ') before--;
            int after = end;
            while (after < template.Length && template[after] == ' ') after++;
            bool alone = before >= 0 && template[before] is '(' or '[' or ',' && after < template.Length && template[after] is ')' or ']' or ',';
            string value = operand(index, asString);
            builder.Append(alone ? Unwrap(value) : value);
            next++;
            i = end - 1;
        }
        if (next != operandCount)
        {
            throw new JSEmitException($"Internal error: the JavaScript of '{method.DisplayName}' ('{template}') must use each of its {operandCount} operands once, in order.");
        }
        return builder.ToString();
    }

    /// <summary>
    /// The function that is a method, for a virtual slot or a delegate: its own function, the
    /// runtime function of an extern method, or a function written around its JavaScript text.
    /// </summary>
    private string FunctionReference(IRMethod method)
    {
        if (!method.IsExtern) return _names.Method(method);
        if (method.ReturnType is { Kind: IRTypeKind.Struct })
        {
            throw new JSEmitException($"'{method.DisplayName}' is extern and returns a struct: the JS target cannot use it for a virtual call or a delegate, where the caller gives the object the result goes into.");
        }
        string native = NativeText(method);
        if (IsIdentifierText(native)) return RuntimeFunctionName(method, native);

        RefuseWideText(method);
        if (!_nativeWrappers.TryGetValue(method, out string? name))
        {
            name = _names.Type(method.DeclaringType) + "_" + JSNames.Sanitize(method.Name) + "$n" + (_nativeWrappers.Count + 1).ToString(CultureInfo.InvariantCulture);
            _nativeWrappers.Add(method, name);
            int count = (method.HasThis ? 1 : 0) + method.Parameters.Count;
            if (method.Parameters.Any(parameter => parameter.IsByReference))
            {
                throw new JSEmitException($"Internal error: '{method.DisplayName}' is JavaScript text and takes a parameter by reference.");
            }
            var parameters = Enumerable.Range(0, count).Select(i => "a" + i.ToString(CultureInfo.InvariantCulture)).ToList();
            string body = ExpandNative(method, native, count, (index, asString) => asString ? $"(({parameters[index]} === null) ? \"\" : {parameters[index]})" : parameters[index]);
            _helpers.Comment(method.DisplayName + " as a function");
            _helpers.Open($"function {name}({string.Join(", ", parameters)})");
            _helpers.Line(method.ReturnType.IsVoid && !method.IsNativeFactory ? $"{body};" : $"return {body};");
            _helpers.Close();
            _helpers.Line();
        }
        return name;
    }

    /// <summary>The function that makes a delegate over an instance method: a closure that passes the object first.</summary>
    private string Binder(int parameterCount)
    {
        string name = "$bind" + parameterCount.ToString(CultureInfo.InvariantCulture);
        if (_helperNames.Add(name))
        {
            string parameters = string.Join(", ", Enumerable.Range(0, parameterCount).Select(i => "a" + i.ToString(CultureInfo.InvariantCulture)));
            _helpers.Comment($"A delegate with {parameterCount} parameter(s) over a method of an object.");
            _helpers.Open($"function {name}(method, target)");
            _helpers.Line($"return function ({parameters}) {{ return method(target{(parameterCount > 0 ? ", " + parameters : "")}); }};");
            _helpers.Close();
            _helpers.Line();
        }
        return name;
    }

    /// <summary>The function that makes a delegate of its own over a static method, for a delegate that carries the name of its type.</summary>
    private string Wrapper(int parameterCount)
    {
        string name = "$wrap" + parameterCount.ToString(CultureInfo.InvariantCulture);
        if (_helperNames.Add(name))
        {
            string parameters = string.Join(", ", Enumerable.Range(0, parameterCount).Select(i => "a" + i.ToString(CultureInfo.InvariantCulture)));
            _helpers.Comment($"A delegate with {parameterCount} parameter(s) over a static method, as an object of its own.");
            _helpers.Open($"function {name}(method)");
            _helpers.Line($"return function ({parameters}) {{ return method({parameters}); }};");
            _helpers.Close();
            _helpers.Line();
        }
        return name;
    }

    /// <summary>
    /// The function that makes a virtual call on a reference that can be a string, an array or a
    /// delegate: those have no prototype of the program, so the function is not on the object.
    /// </summary>
    private string VirtualHelper(IRMethod method)
    {
        string slot = SlotName(method);
        string name = slot + "$any";
        if (!_helperNames.Add(name)) return name;

        int index = method.VirtualSlot;
        string Implementation(IRType? type)
        {
            if (type == null || index >= type.VirtualTable.Count) return "";
            IRMethod implementation = type.VirtualTable[index];
            return HasBody(implementation) || implementation.IsExtern ? FunctionReference(implementation) : "";
        }

        string forString = Implementation(_program.StringType);
        string forDelegate = Implementation(_delegateType);
        string forArray = Implementation(_program.ArrayType);
        var parameters = new List<string> { "o" };
        for (int i = 0; i < JSParameterCount(method.SlotMethod ?? method); i++) parameters.Add("a" + i.ToString(CultureInfo.InvariantCulture));
        string arguments = string.Join(", ", parameters);

        _helpers.Comment($"{(method.SlotMethod ?? method).DisplayName}, called on any object");
        _helpers.Open($"function {name}({arguments})");
        if (_options.NullChecks) _helpers.Line($"if (o === null) {ThrowNullReference}();");
        _helpers.Line($"var method = o.{slot};");
        _helpers.Line($"if (method !== undefined) return method({arguments});");
        if (forString.Length > 0) _helpers.Line($"if (typeof o === \"string\") return {forString}({arguments});");
        if (forDelegate.Length > 0) _helpers.Line($"if (typeof o === \"function\") return {forDelegate}({arguments});");
        if (forArray.Length > 0) _helpers.Line($"return {forArray}({arguments});");
        else _helpers.Line($"throw new TypeError({StringLiteral("CS2X: an object has no method " + (method.SlotMethod ?? method).Name + ".")});");
        _helpers.Close();
        _helpers.Line();
        return name;
    }

    // ---------------------------------------------------------------------------------------------
    // Startup: main
    // ---------------------------------------------------------------------------------------------

    private string GenerateStartup()
    {
        var w = new JSWriter();
        IRMethod entry = _program.EntryPoint!;
        string arguments = "";
        if (entry.Parameters.Count == 1)
        {
            IRType arrayType = entry.Parameters[0].Type;
            arguments = _tagged.Contains(arrayType) ? $"cs2x_tag(cs2x_arguments(), {StringLiteral(arrayType.FullName)})" : "cs2x_arguments()";
        }
        string call = $"{_names.Method(entry)}({arguments})";

        w.Comment("Main, and what the program ends with. Environment.Exit arrives here as a cs2x_exit_signal where the engine cannot end the program itself.");
        w.Line("var cs2x_exit_code = 0;");
        w.Open("try");
        // Every static constructor, once, in the order the program has for them (IRStartup).
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Method(type.StaticConstructor!)}();");
        w.Line(entry.ReturnType.IsVoid ? call + ";" : $"cs2x_exit_code = {call};");
        w.Reopen("catch (error)");
        w.Open("if (error instanceof cs2x_exit_signal)");
        w.Line("cs2x_exit_code = error.code;");
        if (_program.ExceptionType != null && HasConstructor(_program.ExceptionType))
        {
            w.Reopen($"else if (error instanceof {_names.Type(_program.ExceptionType)})");
            if (_program.RuntimeHooks.TryGetValue("UnhandledException", out IRMethod? hook) && HasBody(hook) && hook.Parameters.Count == 1)
            {
                w.Line($"{_names.Method(hook)}(error);");
            }
            else
            {
                w.Line("cs2x_console_error_write_line(\"Unhandled exception.\");");
            }
            w.Line("cs2x_exit_code = 1;");
        }
        w.Reopen("else");
        w.Comment("An error of the engine itself, such as the use of a null reference in a build without null checks.");
        w.Line("cs2x_flush();");
        w.Line("throw error;");
        w.Close();
        w.Close();
        w.Line("cs2x_finish(cs2x_exit_code);");
        w.Line();
        return w.ToString();
    }
}
