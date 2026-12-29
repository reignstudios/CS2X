using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

/// <summary>
/// Lowers IntermediateSyntax to BrightScript source for a Roku device: a channel, which is a
/// folder with a manifest and one file, "source/[Project].brs", and the same as "[Project].zip".
///
/// BrightScript has functions, numbers, strings, arrays and associative arrays, and nothing
/// else: no classes, no value types, no closures, no statement inside an expression, no
/// "switch", no "finally". What C# has is built from that:
///
///   class       an associative array with a key for each field and the key "vt", the table of
///               its class: an associative array that all objects of the class share, with a
///               function for each virtual method, a key for each class the object is an
///               instance of, and the name of the class. Methods are functions of the file
///               that take the object first ("Shape_Area(self)"); a call that is not virtual
///               is a plain call of that function, and a virtual call is "o.vt.Area_v3(o)".
///               A constructor is a function that takes the new object and returns it.
///   struct      an associative array that nothing shares: a variable, a field and an array
///               element of a struct type each own one, and assigning copies the fields into
///               it. See BrightScriptEmitter.Expressions.cs, "Structs".
///   primitive,  bool is Boolean, float is Float, double is Double, long and ulong are
///   enum        LongInteger, and every smaller integer, char and an enum are Integer, each used
///               as BrightScript has it (BrightScriptEmitter.Numbers.cs). A value type is not an
///               object and is never boxed.
///   string      the String of BrightScript, a char a number. Null is invalid.
///   object      a string, an array and a delegate in a variable of type object are the
///               BrightScript values themselves.
///   array       an roArray.
///   delegate    an associative array with the function ("f") and the object it is called
///               with ("t"): BrightScript has no closures.
///   generics    nothing of BrightScript's: IntermediateSyntax has one concrete type or method for
///               each combination of type arguments.
///   ref, out    a non-struct variable passed by reference lives in an array of one element,
///               which is what is passed.
///   statics     keys of the global associative array ("m" in a function that is called by
///               its name; see <see cref="_indirect"/>).
///   exceptions  "throw" of an associative array that carries the exception object; a catch
///               clause for a type and "finally" are statements (BrightScriptEmitter.Statements.cs).
///   threads     emulated on the one thread of a channel, without a stack per thread, in a
///               program that can start one; every other program has nothing of it
///               (BrightScriptEmitter.Threads.cs).
///
/// An expression with an effect inside is split into statements
/// (BrightScriptEmitter.Expressions.cs), and a jump out of more than one loop is carried by a
/// variable (BrightScriptCode.cs).
///
/// Names. BrightScript does not tell upper case from lower case, so every name is unique
/// without case (BrightScriptNames.cs).
/// </summary>
public sealed partial class BrightScriptEmitter
{
    /// <summary>The line of the file after which the code of the program begins: what is above it is the runtime.</summary>
    public const string ProgramMarker = "' ---- The program ----";

    private readonly IRProgram _program;
    private readonly BrightScriptEmitterOptions _options;
    private readonly RokuPlatform _platform;

    /// <summary>True when the program is written with try, catch and throw (<see cref="WritesTryCatch"/>).</summary>
    private readonly bool _tryCatch;

    /// <summary>True when the BrightScript of the platform has "continue while" (<see cref="HasContinue"/>).</summary>
    private readonly bool _continue;

    /// <summary>The types of the program, a base class before the classes that derive from it.</summary>
    private readonly List<IRType> _types;
    private readonly BrightScriptNames _names = new();

    /// <summary>System.Delegate and System.MulticastDelegate.</summary>
    private readonly HashSet<IRType> _delegateBases = new();

    /// <summary>The names the runtime part of the file defines.</summary>
    private readonly HashSet<string> _runtimeNames = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The functions that are not always called by their name: one that is in the table of a
    /// class (a virtual call is "o.vt.Slot(o)") and one a delegate holds ("d.f(d.t)"). In a
    /// function that is called from an associative array, "m" is that array and not the
    /// global one, so such a function gets the global array with GetGlobalAA() where it
    /// names a static. Every other function names a static as "m.Type_Field", which costs
    /// nothing.
    /// </summary>
    private readonly HashSet<IRMethod> _indirect = new();

    private BrightScriptEmitter(IRProgram program, BrightScriptEmitterOptions options)
    {
        _program = program;
        _options = options;
        Platform platform = options.Platform ?? BrightScriptCompiler.DefaultPlatform;
        _platform = platform as RokuPlatform
            ?? throw new BrightScriptEmitException($"Platform '{platform.FullName}' is a {platform.KindName}; the BrightScript target builds for Roku platforms only.");
        _tryCatch = WritesTryCatch(options);
        _continue = HasContinue(_platform);
        _types = OrderTypes(program);

        foreach (IRType type in _types)
        {
            if (type.Kind != IRTypeKind.Delegate) continue;
            for (IRType? ancestor = type.BaseType; ancestor != null && !ReferenceEquals(ancestor, program.ObjectType); ancestor = ancestor.BaseType)
            {
                _delegateBases.Add(ancestor);
            }
        }
        FindIndirectFunctions();
        FindBorrowedParameters();
    }

    private void FindIndirectFunctions()
    {
        foreach (IRType type in _types)
        {
            if (!IsEmittedClass(type) || type.IsStatic) continue;
            foreach (IRMethod method in type.VirtualTable)
            {
                if (method.VirtualSlot >= 0 && HasBody(method)) _indirect.Add(method);
            }
        }
        foreach (IRMethod method in _program.AllMethods)
        {
            if (method.Body == null) continue;
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                if (expression is IRDelegateCreation { Target: not null, Method: { HasThis: true } target }) _indirect.Add(target);
            }
        }
    }

    // ---------------------------------------------------------------------------------------------
    // What the BrightScript of a Roku OS has
    //
    // A Roku platform names the oldest Roku OS that runs the program, and the program is written
    // with what the BrightScript of that Roku OS has (BrightScript Language Reference and Roku OS
    // release notes, developer.roku.com):
    //
    //   try, catch, throw                 Roku OS 9.4. Before it, and with "--no-try-catch", the
    //                                     program is built without them (IRWithoutCatch, and
    //                                     "Exceptions" in BrightScriptEmitter.Statements.cs).
    //   continue for, continue while      Roku OS 11.5. Before it a loop is written so that the
    //                                     round ends where "continue" stood (BrightScriptCode.cs).
    //   ++, --, += to >>=, LongInteger    Roku OS 7.1 (LongInteger: 7.0). Every program is written
    //                                     with them, so no platform is older than Roku OS 7.1.
    //
    // The platform model has no such fields (it has no fields of any emitter): the version is all
    // it says, and what follows from it is here.
    // ---------------------------------------------------------------------------------------------

    private static bool IsAtLeast(RokuPlatform platform, int major, int minor) => platform.Major > major || (platform.Major == major && platform.Minor >= minor);

    /// <summary>True when the BrightScript of the platform has try, catch and throw: Roku OS 9.4 and later.</summary>
    public static bool HasTryCatch(RokuPlatform platform) => IsAtLeast(platform, 9, 4);

    /// <summary>True when the BrightScript of the platform has "continue for" and "continue while": Roku OS 11.5 and later.</summary>
    public static bool HasContinue(RokuPlatform platform) => IsAtLeast(platform, 11, 5);

    /// <summary>
    /// True when a build with these options is written with try, catch and throw: its platform
    /// has them, and the build was not asked to do without ("--no-try-catch").
    /// </summary>
    public static bool WritesTryCatch(BrightScriptEmitterOptions? options)
    {
        if (options?.NoTryCatch == true) return false;
        return (options?.Platform ?? BrightScriptCompiler.DefaultPlatform) is not RokuPlatform platform || HasTryCatch(platform);
    }

    /// <summary>A conditional compilation symbol of every project when the program is built without try, catch and throw.</summary>
    public const string NoTryCatchSymbol = "CS2X_NO_TRY_CATCH";

    // Each is a conditional compilation symbol of every project when the program is built with the option of that name.
    public const string NullChecksSymbol = "CS2X_NULL_CHECKS";
    public const string BoundsChecksSymbol = "CS2X_BOUNDS_CHECKS";
    public const string CastChecksSymbol = "CS2X_CAST_CHECKS";
    public const string ArithmeticChecksSymbol = "CS2X_ARITHMETIC_CHECKS";
    public const string ArgumentChecksSymbol = "CS2X_ARGUMENT_CHECKS";
    public const string StackNullingSymbol = "CS2X_STACK_NULLING";

    /// <summary>
    /// The symbols C# source of a BrightScript build is compiled with, each on or off: the target
    /// (CS2X_BRIGHTSCRIPT) and the build-wide options, so that code which only serves an option is
    /// left out of a build without it.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(BrightScriptEmitterOptions? options)
    {
        options ??= new BrightScriptEmitterOptions();
        return new Dictionary<string, bool>
        {
            [BrightScriptCompiler.TargetSymbol] = true,
            [NullChecksSymbol] = options.NullChecks,
            [BoundsChecksSymbol] = options.BoundsChecks,
            [CastChecksSymbol] = options.CastChecks,
            [ArithmeticChecksSymbol] = options.ArithmeticChecks,
            [ArgumentChecksSymbol] = options.ArgumentChecks,
            [StackNullingSymbol] = options.StackNulling,
            [NoTryCatchSymbol] = !WritesTryCatch(options)
        };
    }

    /// <summary>Writes the channel of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static BrightScriptEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, BrightScriptEmitterOptions? options = null)
    {
        options ??= new BrightScriptEmitterOptions();
        if (program.EntryPoint == null) throw new BrightScriptEmitException("The program has no entry point.");
        if (program.ObjectType == null || program.StringType == null) throw new BrightScriptEmitException("The program has no core library (System.Object and System.String are required).");

        // A ref local: the target has no pointer to storage, so every use is the storage itself, found again (IRRefLocal).
        // First: what the other places need depends on that storage.
        IRRefLocal.UseLowered(program, refLocal => true);
        IRWrittenOrder.UseLowered(program, NeedsWrittenOrder);
        IRAccessorWrite.UseLowered(program, NeedsSeparatedParts);
        IRNullTest.UseLowered(program, test => NeedsOneRead(test, program));
        IRDeconstruction.UseLowered(program, NeedsSeparatedTargets);
        IRAssignedValue.UseLowered(program, value => NeedsWrittenValue(value, program));
        IRCompoundWrite.UseLowered(program, NeedsPlainWrite);

        // A label may not stand inside a try block of BrightScript, so its goto cannot reach every
        // place: every label and every jump to it is taken in the lowered form (IRJumps), blocks
        // and loops that a jump leaves or repeats (BrightScriptEmitter.Statements.cs).
        IRJumps.UseLowered(program, jumps => true);

        // BrightScript has no switch: every switch is taken in the lowered form (IRSwitchChain), a chain of tests.
        IRSwitchChain.UseLowered(program, chain => true);

        // A build without try and catch: every try statement and every using statement is taken in the form
        // that has neither (IRWithoutCatch), after the jumps and the switches. A lock statement that takes
        // its lock is taken in that form too: no jump leaves its body then, and its exit is one place. One
        // that is its body alone stays as it is: nothing has to run when a jump leaves it.
        bool locks = TakesLocks(program);
        if (!WritesTryCatch(options)) IRWithoutCatch.UseLowered(program, place => locks || place.Statement is not IRLock);
        var emitter = new BrightScriptEmitter(program, options);
        return emitter.Write(project, outputDirectory);
    }

    /// <summary>
    /// The choice, for one call, between the two forms of a call whose arguments are written in
    /// another order than the parameters (<see cref="IRWrittenOrder"/>). BrightScript evaluates
    /// the arguments of a call from left to right, and this emitter writes them in parameter
    /// order. So the direct form is what C# does unless the program can tell parameter order
    /// from written order, and only a call where it can takes the lowered form.
    /// </summary>
    private static bool NeedsWrittenOrder(IRWrittenOrder call) => call.ParameterOrderCanBeObserved;

    /// <summary>
    /// The choice for a write through an indexer or a property with accessors that is more than
    /// one call (<see cref="IRAccessorWrite"/>): the lowered form, with the receiver and the
    /// index arguments in locals in the order of C#, where a program can tell the difference.
    /// </summary>
    private static bool NeedsSeparatedParts(IRAccessorWrite write) => write.OrderCanBeObserved;

    /// <summary>
    /// The choice for a value that is tested for null and then used (<see cref="IRNullTest"/>).
    /// Only another thread can tell one read from two. A program that cannot start a thread
    /// keeps the direct form, the same BrightScript as before. In one that can, another thread
    /// can run between the two reads (what is evaluated between them can reach a yield check),
    /// so the value is read once, into a local: the lowered form.
    /// </summary>
    private static bool NeedsOneRead(IRNullTest test, IRProgram program) => program.CanStartThreads;

    /// <summary>
    /// The choice for a deconstruction into targets that are found with something
    /// (<see cref="IRDeconstruction"/>): the lowered form where a program can tell the difference.
    /// </summary>
    private static bool NeedsSeparatedTargets(IRDeconstruction deconstruction) => deconstruction.OrderCanBeObserved;

    /// <summary>
    /// The choice for a write to a place another thread can reach whose value is used
    /// (<see cref="IRAssignedValue"/>). BrightScript has no assignment that is a value, so for
    /// an assignment this emitter writes the value into a temporary of its own, stores that and
    /// uses it: the direct form. It has no compound assignment that is a value either, so
    /// every compound assignment, "++" and "--" among these takes the lowered form: the place
    /// is read once, the new value is made in a local, and that local is stored and used.
    /// An assignment of a struct whose value is used takes the lowered form too in a program
    /// that can start a thread: the value of the direct form is the object of the place itself
    /// (the struct is copied into it), which another thread can write before the value is
    /// copied on. Only another thread can tell.
    /// </summary>
    private static bool NeedsWrittenValue(IRAssignedValue value, IRProgram program)
    {
        if (value.Kind != IRAssignedValueKind.Assignment) return true;
        return program.CanStartThreads && value.Direct.Type.Kind == IRTypeKind.Struct;
    }

    /// <summary>
    /// The choice for any other compound assignment, "++" or "--" with a built-in operator
    /// (<see cref="IRCompoundWrite"/>). BrightScript has "+=", "-=", "*=", "++" and "--" as
    /// statements. A write that is a statement keeps the direct form where the statement of
    /// BrightScript does what the one of C# does (IsBrightScriptWrite): "total += x" stays
    /// "total += x", and "i++;" is "i++". Every other one takes the lowered form, a read, the
    /// operation of C# and a plain assignment, with what the place is found with evaluated once.
    /// </summary>
    private static bool NeedsPlainWrite(IRCompoundWrite write) => !IsBrightScriptWrite(write.Direct, write.IsValueUsed);

    /// <summary>
    /// True for a compound assignment, "++" or "--" that is a statement and that the statement
    /// of BrightScript does as C# does: the operator is "+", "-" or "*" (and "/" of floating
    /// point numbers; BrightScript has no "%=", "&amp;=", "|=" and "^=", and "/" of two whole
    /// numbers is no whole number), the place is a variable of the method, a static field, or a
    /// field or an element that is found with variables alone, and the value is evaluated in
    /// the statement itself.
    /// </summary>
    private static bool IsBrightScriptWrite(IRExpression direct, bool isValueUsed)
    {
        if (isValueUsed) return false;
        IRExpression target;
        IRExpression? value;
        IRBinaryOperator op;
        switch (direct)
        {
            case IRIncrement increment:
                target = increment.Target;
                value = null;
                op = increment.IsDecrement ? IRBinaryOperator.Subtract : IRBinaryOperator.Add;
                break;
            case IRCompoundAssignment compound:
                target = compound.Target;
                value = compound.Value;
                op = compound.Operator;
                break;
            default:
                return false;
        }

        Number kind = Kind(target.Type);
        if (IsInteger(kind))
        {
            if (op is not (IRBinaryOperator.Add or IRBinaryOperator.Subtract or IRBinaryOperator.Multiply)) return false;
        }
        else if (IsReal(kind))
        {
            if (op is not (IRBinaryOperator.Add or IRBinaryOperator.Subtract or IRBinaryOperator.Multiply or IRBinaryOperator.Divide)) return false;
        }
        else
        {
            return false;
        }
        if (value != null && Kind(value.Type) is Number.None or Number.Bool) return false;

        // The place keeps its kind of number: an Integer added to a Double is a Double, but a
        // Double added to a Float or to an Integer would change what the place holds.
        if (value != null && StoredAs(Bare(value).Type) > StoredAs(kind)) return false;

        switch (target)
        {
            case IRLocalReference:
            case IRParameterReference { Parameter.IsByReference: false }:
                // Read when the statement runs, after everything the value needs in front of it: the same as
                // in C# where the value does not change the variable.
                return value == null || IRAnalysis.IsUnchangedBy(target, value);
            case IRFieldAccess { Instance: null, Field.IsThreadStatic: false }:
                return value == null || IsWrittenInline(value);
            case IRFieldAccess { Instance: IRThis or IRLocalReference or IRParameterReference { Parameter.IsByReference: false }, Field.NativeName: null or "" } access:
                return access.Instance!.Type.IsReferenceType && (value == null || (IsWrittenInline(value) && IRAnalysis.IsUnchangedBy(access.Instance, value)));
            case IRArrayElement { Array: IRLocalReference or IRParameterReference { Parameter.IsByReference: false }, Index: IRLocalReference or IRParameterReference { Parameter.IsByReference: false } or IRLiteral } element:
                return value == null || (IsWrittenInline(value) && IRAnalysis.IsUnchangedBy(element.Array, value) && IRAnalysis.IsUnchangedBy(element.Index, value));
            default:
                return false;
        }
    }


    /// <summary>True for an expression that does nothing but give a value and that this emitter writes as one expression, with no statement in front.</summary>
    private static bool IsWrittenInline(IRExpression expression)
    {
        if (IRAnalysis.HasSideEffects(expression)) return false;
        foreach (IRExpression part in IRWalk.DescendantsAndSelf(expression))
        {
            switch (part)
            {
                case IRLiteral:
                case IRLocalReference:
                case IRParameterReference:
                case IRThis:
                case IRArrayElement:
                    break;
                case IRUnary:
                    break;
                case IRFieldAccess access:
                    if (access.Field.IsThreadStatic || (access.Instance != null && !access.Instance.Type.IsReferenceType)) return false;
                    break;
                case IRCast { Kind: IRCastKind.Upcast }:
                    break;
                case IRCast { Kind: IRCastKind.Numeric, IsWritten: false }:
                    break;
                case IRBinary binary:
                    if (binary.Operator is not (IRBinaryOperator.Add or IRBinaryOperator.Subtract or IRBinaryOperator.Multiply)) return false;
                    break;
                default:
                    return false;
            }
        }
        return true;
    }

    // ---------------------------------------------------------------------------------------------
    // The file
    // ---------------------------------------------------------------------------------------------

    private static readonly Regex RuntimeName = new(@"^(?:function|sub)\s+(cs2x_[A-Za-z0-9_]*)\s*\(", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex RuntimeEnd = new(@"^end\s*(?:function|sub)\s*$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    /// <summary>The lines of a runtime file, without its comments.</summary>
    private static List<string> RuntimeLines(string file)
    {
        if (!File.Exists(file)) throw new BrightScriptEmitException($"Runtime file '{file}' does not exist.");
        var lines = new List<string>();
        foreach (string raw in File.ReadAllText(file).Replace("\r\n", "\n").Split('\n'))
        {
            string line = raw.TrimEnd();
            if (line.Length == 0 || line.TrimStart().StartsWith('\'')) continue;
            foreach (char c in line)
            {
                if (c > '~') throw new BrightScriptEmitException($"Runtime file '{file}' has a character outside ASCII.");
            }
            lines.Add(line);
        }
        return lines;
    }

    /// <summary>The names of the functions a runtime file defines.</summary>
    private static HashSet<string> RuntimeNames(IEnumerable<string> lines)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in lines)
        {
            Match name = RuntimeName.Match(line);
            if (name.Success) names.Add(name.Groups[1].Value);
        }
        return names;
    }

    /// <summary>
    /// The text of a runtime file, without its comments and without the functions whose names
    /// are in <paramref name="replaced"/>: a file that is only part of some programs (the
    /// thread runtime) has its own form of them.
    /// </summary>
    private string RuntimeText(List<string> lines, HashSet<string>? replaced)
    {
        var builder = new StringBuilder();
        bool skipping = false;
        foreach (string line in lines)
        {
            Match name = RuntimeName.Match(line);
            if (name.Success)
            {
                if (replaced != null && replaced.Contains(name.Groups[1].Value)) skipping = true;
                else _runtimeNames.Add(name.Groups[1].Value);
            }
            if (!skipping)
            {
                builder.Append(line).Append('\n');
            }
            else if (RuntimeEnd.IsMatch(line))
            {
                skipping = false;
            }
        }
        return builder.ToString();
    }

    /// <summary>
    /// True when the program names a function that only the thread runtime has: something of
    /// System.Threading that is implemented there. A program that can start a thread always does.
    /// </summary>
    private bool NamesThreadRuntime(HashSet<string> always, HashSet<string> threads)
    {
        if (_program.CanStartThreads) return true;
        foreach (IRMethod method in _program.AllMethods)
        {
            if (!method.IsExtern || string.IsNullOrEmpty(method.NativeName)) continue;
            string name = NativeText(method);
            if (threads.Contains(name) && !always.Contains(name)) return true;
        }
        return false;
    }

    private BrightScriptEmitResult Write(ProjectInfo project, string outputDirectory)
    {
        // The native files of a BrightScript program are the BrightScript runtime of its core library and nothing else.
        var runtime = new List<string>();
        var threads = new List<string>();
        (ProjectInfo Project, string File)? foreign = null;
        foreach (ProjectInfo dependency in project.GetBuildOrder())
        {
            foreach (string file in dependency.NativeSources)
            {
                if (file.EndsWith(".brs", StringComparison.OrdinalIgnoreCase)) runtime.Add(file);
                else foreign ??= (dependency, file);
            }
            foreach (string file in dependency.NativeHeaders.Concat(dependency.NativeGCSources.Values)) foreign ??= (dependency, file);

            // What System.Threading is made of: only a program that names something of it has this part.
            if (dependency.NativeFeatures.TryGetValue(ThreadsFeature, out NativeFeature? feature))
            {
                threads.AddRange(feature.Sources.Where(file => file.EndsWith(".brs", StringComparison.OrdinalIgnoreCase)));
            }
        }

        if (runtime.Count == 0)
        {
            throw new BrightScriptEmitException(foreign != null
                ? $"The program is built against a core library for another target: '{foreign.Value.Project.Name}' has native code that is not BrightScript ('{Path.GetFileName(foreign.Value.File)}'). " +
                  "A BrightScript program needs CS2X.CoreLib.BrightScript: reference it in the project where the property CS2XTarget is 'brightscript'."
                : "The core library of the program has no BrightScript runtime. A BrightScript program needs CS2X.CoreLib.BrightScript: reference it in the project where the property CS2XTarget is 'brightscript'.");
        }
        if (foreign != null)
        {
            throw new BrightScriptEmitException(
                $"Project '{foreign.Value.Project.Name}' has a native file ('{Path.GetFileName(foreign.Value.File)}'). " +
                "The BrightScript target takes native files from its core library only. A project names what it calls with [CS2X.Native(\"...\")] and cannot add a file of its own yet.");
        }

        var w = new BrightScriptWriter();
        w.Comment($"{project.Name}: generated by CS2X (BrightScript emitter). Do not edit; change the C# source instead.");
        w.Comment($"Platform: {_platform.Name} ({_platform.Description}).");
        List<List<string>> always = runtime.Select(RuntimeLines).ToList();
        List<List<string>> threaded = threads.Select(RuntimeLines).ToList();
        HashSet<string> threadNames = RuntimeNames(threaded.SelectMany(lines => lines));
        _threadsRuntime = NamesThreadRuntime(RuntimeNames(always.SelectMany(lines => lines)), threadNames);
        if (_program.CanStartThreads && threads.Count == 0)
        {
            throw new BrightScriptEmitException("The program starts a thread (System.Threading.Thread.Start), and the core library of the program has no thread runtime for BrightScript.");
        }

        // The thread runtime has its own form of some functions every program has (Thread.Sleep): a program with it has those.
        foreach (List<string> lines in always) w.Raw(RuntimeText(lines, _threadsRuntime ? threadNames : null));
        if (_threadsRuntime)
        {
            foreach (List<string> lines in threaded) w.Raw(RuntimeText(lines, null));
        }
        w.Line(ProgramMarker);

        string program = GenerateProgram();
        string text = w + program;
        foreach (char c in text)
        {
            if (c > '~' || (c < ' ' && c != '\n')) throw new BrightScriptEmitException("Internal error: the BrightScript emitter wrote a character outside ASCII.");
        }

        string programName = BrightScriptNames.Sanitize(project.Name);
        string directory = Path.GetFullPath(outputDirectory);
        string source = Path.Combine(directory, "source");
        Directory.CreateDirectory(source);
        string script = Path.Combine(source, programName + ".brs");
        File.WriteAllText(script, text, new UTF8Encoding(false));

        // A library is one file of the channel of its host, which has the manifest: no manifest and no package are written.
        if (_options.Library) return new BrightScriptEmitResult(directory, programName, _platform, script, null, null);

        string manifest = Path.Combine(directory, "manifest");
        string manifestText = ManifestText(project.Name);
        File.WriteAllText(manifest, manifestText, new UTF8Encoding(false));

        string package = Path.Combine(directory, programName + ".zip");
        WritePackage(package, manifestText, "source/" + programName + ".brs", text);
        return new BrightScriptEmitResult(directory, programName, _platform, script, manifest, package);
    }

    /// <summary>
    /// The manifest of the channel: the least a Roku device needs to take a sideloaded channel.
    /// A channel for the store also has icons and a splash screen, which are the program's own.
    /// </summary>
    private static string ManifestText(string title)
    {
        var builder = new StringBuilder();
        builder.Append("title=").Append(BrightScriptWriter.SafeComment(title)).Append('\n');
        builder.Append("major_version=1\n");
        builder.Append("minor_version=0\n");
        builder.Append("build_version=0\n");
        return builder.ToString();
    }

    /// <summary>The channel as a zip file, the same bytes for the same program: every entry has one fixed time.</summary>
    private static void WritePackage(string path, string manifest, string scriptName, string script)
    {
        if (File.Exists(path)) File.Delete(path);
        using FileStream stream = File.Create(path);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create);
        var time = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
        foreach ((string name, string text) in new[] { ("manifest", manifest), (scriptName, script) })
        {
            ZipArchiveEntry entry = archive.CreateEntry(name, CompressionLevel.Optimal);
            entry.LastWriteTime = time;
            using Stream content = entry.Open();
            byte[] bytes = new UTF8Encoding(false).GetBytes(text);
            content.Write(bytes, 0, bytes.Length);
        }
    }

    /// <summary>Everything below the runtime.</summary>
    private string GenerateProgram()
    {
        ReserveExports();
        AssignNames();

        var functions = new BrightScriptWriter();
        WriteFailures(functions);
        foreach (IRType type in _types) WriteFunctions(functions, type);

        var tables = new BrightScriptWriter();
        WriteTables(tables);
        WriteStatics(tables);
        WriteThreadFunctions(tables);

        // Written last, when everything that needs one of them is written.
        var late = new BrightScriptWriter();
        WriteLateFunctions(late);

        var start = new BrightScriptWriter();
        if (_options.Library) WriteLibraryStart(start);
        else WriteStart(start);
        return functions.ToString() + late + tables + start;
    }

    // ---------------------------------------------------------------------------------------------
    // What a type is in BrightScript
    // ---------------------------------------------------------------------------------------------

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
        // Every name of the file, before any code: a local must not get one of them.
        foreach (IRType type in _types)
        {
            if (type.Kind == IRTypeKind.Array) continue;
            _names.Type(type);
        }
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields) _names.StaticField(field);
            foreach (IRMethod method in type.Methods)
            {
                if (!method.IsExtern && method.Kind != IRMethodKind.DelegateInvoke) _names.Method(method);
            }

            if (type.Kind == IRTypeKind.Struct)
            {
                _names.OfType(type, "new");
                _names.OfType(type, "copy");
                _names.OfType(type, "clone");
            }
            else if (IsEmittedClass(type) && !type.IsStatic)
            {
                _names.OfType(type, "new");
                _names.OfType(type, "vt");
                _names.TypeKey(type);
            }
        }
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.Fields) _names.Field(field);
        }
    }

    /// <summary>True for a class the emitter writes whose objects are instances of it.</summary>
    private static bool IsEmittedClass(IRType type) => type.Kind == IRTypeKind.Class && type.NativeName == null;

    /// <summary>True for a type whose values are associative arrays with the fields of the type: such a class, and a struct.</summary>
    private static bool IsInstanceForm(IRType type) => IsEmittedClass(type) || type.Kind == IRTypeKind.Struct;

    /// <summary>
    /// True for a type whose variables can hold something that is no object of a class of the
    /// program: object (a string, an array, a delegate), and the types that are those values.
    /// A virtual call on such a receiver cannot go through the table of the object.
    /// </summary>
    private bool IsOpaque(IRType type)
    {
        return ReferenceEquals(type, _program.ObjectType) || type.NativeName != null || type.Kind is IRTypeKind.Array or IRTypeKind.Delegate;
    }

    private static bool HasBody(IRMethod method) => !method.IsExtern && !method.IsAbstract && method.Body != null;

    private bool IsString(IRType type) => ReferenceEquals(type, _program.StringType);

    private bool IsDelegate(IRType type) => type.Kind == IRTypeKind.Delegate || _delegateBases.Contains(type);

    /// <summary>
    /// True for a parameter that is a holder in BrightScript: "ref" and "out" of anything but a
    /// struct. A struct passed by reference is its object, which the callee changes in place,
    /// and "in" of any other type is passed by value: the callee cannot assign it.
    /// </summary>
    private static bool IsHolder(IRParameter parameter) => parameter.RefKind is IRRefKind.Ref or IRRefKind.Out && parameter.Type.Kind != IRTypeKind.Struct;

    // ---------------------------------------------------------------------------------------------
    // Native code: functions of the BrightScript runtime, and BrightScript text
    // ---------------------------------------------------------------------------------------------

    /// <summary>The native name of an extern method, without the mark that says its result is never null.</summary>
    private static string NativeText(IRMethod method)
    {
        string? name = method.NativeName;
        if (string.IsNullOrEmpty(name))
        {
            throw new BrightScriptEmitException($"'{method.DisplayName}' is extern and has no [CS2X.Native] attribute that says what implements it in BrightScript.");
        }
        return name[0] == '!' ? name.Substring(1) : name;
    }

    /// <summary>True for the name of a function: anything else is BrightScript text with operands in it.</summary>
    private static bool IsIdentifier(string text)
    {
        if (text.Length == 0 || char.IsAsciiDigit(text[0])) return false;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_')) return false;
        }
        return true;
    }

    /// <summary>The function of the runtime an extern member names. It must be there.</summary>
    private string RuntimeFunction(string member, string name)
    {
        if (name.StartsWith("cs2x_", StringComparison.Ordinal) && !_runtimeNames.Contains(name) && !name.StartsWith("cs2x_throw_", StringComparison.Ordinal))
        {
            throw new BrightScriptEmitException(
                $"'{member}' is implemented by '{name}', which the BrightScript runtime of the core library does not have: the BrightScript target does not support this member.");
        }
        return name;
    }

    /// <summary>How often each operand stands in the BrightScript text of an extern member.</summary>
    private static int[] NativeUses(string member, string template, int operandCount)
    {
        var uses = new int[operandCount];
        int highest = -1;
        for (int i = 0; i < template.Length; i++)
        {
            if (template[i] != '$') continue;
            int digits = i + 1;
            if (digits < template.Length && template[digits] == 's') digits++;
            if (digits >= template.Length || !char.IsAsciiDigit(template[digits])) continue;
            int end = digits;
            while (end < template.Length && char.IsAsciiDigit(template[end])) end++;
            int index = int.Parse(template.AsSpan(digits, end - digits), NumberStyles.None, CultureInfo.InvariantCulture);
            if (index >= operandCount || index > highest + 1)
            {
                throw new BrightScriptEmitException($"The BrightScript of '{member}' ('{template}') must use each of its {operandCount} operands, the first use of each in order.");
            }
            highest = Math.Max(highest, index);
            uses[index]++;
            i = end - 1;
        }
        if (highest != operandCount - 1)
        {
            throw new BrightScriptEmitException($"The BrightScript of '{member}' ('{template}') must use each of its {operandCount} operands, the first use of each in order.");
        }
        return uses;
    }

    /// <summary>
    /// Expands the BrightScript text of an extern member. "$0", "$1" ... stand for its operands (the
    /// receiver of an instance member first); "$s0" for an operand that is a string where null
    /// counts as the empty string. The first use of each operand is in order, so that the text
    /// evaluates them as a call would; an operand that is used twice is a name or a constant
    /// (the caller sees to that). The text is something that can stand anywhere: a call, an
    /// index, or an expression in parentheses.
    /// </summary>
    private static string ExpandNative(string template, Func<int, bool, Brs> operand)
    {
        var builder = new StringBuilder();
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
            Brs value = operand(index, asString);

            // Between two delimiters an expression stands alone, as an argument or an index does, and has no
            // parentheses of its own; anywhere else it is an operand: a name, a call or something in parentheses.
            int before = i - 1;
            while (before >= 0 && template[before] == ' ') before--;
            int after = end;
            while (after < template.Length && template[after] == ' ') after++;
            bool open = before < 0 || template[before] is '(' or '[' or ',';
            bool close = after >= template.Length || template[after] is ')' or ']' or ',';
            builder.Append(open && close ? value.Text : P(value, PrecAtom));
            i = end - 1;
        }
        return builder.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // What the runtime asks of the program, and its start
    // ---------------------------------------------------------------------------------------------

    /// <summary>The method of CS2X.RuntimeHooks with this name, when the build has it.</summary>
    private IRMethod? Hook(string name, int parameters)
    {
        return _program.RuntimeHooks.TryGetValue(name, out IRMethod? hook) && HasBody(hook) && hook.Parameters.Count == parameters ? hook : null;
    }

    /// <summary>What a build without try and catch calls where C# throws: it reports the exception and ends the program.</summary>
    private const string UnhandledFunction = "cs2x_unhandled";

    /// <summary>What such a build calls for a failed check that has no exception of C#.</summary>
    private const string StopFunction = "cs2x_stop";

    /// <summary>
    /// cs2x_throw_...: what a failed check calls. Each throws the exception of C# through the
    /// method of CS2X.RuntimeHooks, which a build only has with an option whose checks throw
    /// that exception; without it, an error of BrightScript with that text.
    /// </summary>
    private void WriteFailures(BrightScriptWriter w)
    {
        void Failure(string name, string hook, string fallback)
        {
            w.Open($"sub cs2x_throw_{name}()");
            if (Hook(hook, 0) is IRMethod method) w.Line($"{_names.Method(method)}()");
            w.Line(_tryCatch ? $"throw \"{fallback}\"" : $"{StopFunction}(\"{fallback}\")");
            w.Close("end sub");
        }

        if (!_tryCatch)
        {
            // What "throw" is in a build without try and catch: the exception is reported as one that nothing caught, and the program ends.
            w.Open($"sub {UnhandledFunction}(ex as object)");
            if (Hook("UnhandledException", 1) is IRMethod unhandled) w.Line($"{_names.Method(unhandled)}(ex)");
            else w.Line("cs2x_console_error_write_line(\"Unhandled exception.\")");
            w.Line("cs2x_environment_exit(1)");
            w.Close("end sub");

            // The same for a failed check in a build that has no exception of C# for it.
            w.Open($"sub {StopFunction}(text as string)");
            w.Line("cs2x_console_error_write_line(\"Unhandled error: \" + text)");
            w.Line("cs2x_environment_exit(1)");
            w.Close("end sub");
        }

        Failure("index_out_of_range", "ThrowIndexOutOfRange", "index out of range");
        Failure("null_reference", "ThrowNullReference", "null reference");
        Failure("invalid_cast", "ThrowInvalidCast", "invalid cast");
        Failure("divide_by_zero", "ThrowDivideByZero", "division by zero");
        Failure("overflow", "ThrowOverflow", "overflow");
    }

    /// <summary>
    /// Main, which a Roku device calls when the channel starts: the tables of the classes and
    /// the statics, every static constructor, and the Main of the program. In Main "m" is the
    /// global associative array.
    /// </summary>
    private void WriteStart(BrightScriptWriter w)
    {
        IRMethod entry = _program.EntryPoint!;
        string call = $"{_names.Method(entry)}({(entry.Parameters.Count == 1 ? "cs2x_arguments()" : "")})";
        w.Open("sub Main(args as dynamic)");
        w.Line($"cs2x_begin(args, {(_options.Debug ? "true" : "false")})");
        w.Line("code = 0");
        bool catches = _tryCatch && _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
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
            // An error of BrightScript itself (the use of a null reference in a build without null checks) is thrown on: the device reports it.
            w.Line("if e.ex = invalid then throw e");
            if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Method(hook)}(e.ex)");
            else w.Line("cs2x_console_error_write_line(\"Unhandled exception.\")");
            w.Line("code = 1");
            w.Close("end try");
        }
        w.Line("cs2x_end(code)");
        w.Close("end sub");
    }
}
