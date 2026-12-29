using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

/// <summary>
/// Lowers IntermediateSyntax to Python source: one file, "[Project].py", that Python 3 or
/// Python 2.7 runs as it is. The text of the program is the same for both; the runtime part at
/// the top of the file is the one of the platform.
///
/// What C# has is built from what Python has:
///
///   class       a Python class with __slots__ for its fields. Its methods are functions of the
///               file that take the object first ("Shape_Area(self)"), and a call that is not
///               virtual is a plain call of that function. A virtual method is also an
///               attribute of the class ("Shape.Area_v3 = Shape_Area"), and a virtual call is
///               "o.Area_v3()": Python's lookup through the base classes is the virtual table.
///               A constructor is a function that takes the new object and returns it.
///   struct      a class whose objects are never shared: a variable, a field and an array
///               element of a struct type each own one object, and assigning copies the fields
///               into it. See PythonEmitter.Expressions.cs, "Structs".
///   primitive,  bool is bool, double and float are float (a float is a double inside), and
///   enum        every integer type is an int that the code keeps in the range of its C# type
///               (PythonEmitter.Numbers.cs). A value type is not an object and is never boxed.
///   string      the text type of Python (str, or unicode on Python 2.7), a char a number.
///   object      the root class of the program. A string, an array and a delegate in a
///               variable of type object are the Python values themselves.
///   array       a list.
///   delegate    a callable: the function of a static method, a method bound to its object.
///   generics    nothing of Python's: IntermediateSyntax has one concrete type or method for
///               each combination of type arguments.
///   ref, out    a non-struct variable passed by reference lives in a list of one element,
///               which is what is passed.
///   statics     variables of the file.
///
/// Python has no statement inside an expression, so an expression with an effect inside is
/// split into statements (PythonEmitter.Expressions.cs), and no jump out of more than one loop
/// (PythonCode.cs).
/// </summary>
public sealed partial class PythonEmitter
{
    /// <summary>The exit code of a program that was started on a Python it was not built for.</summary>
    public const int WrongPythonExitCode = 70;

    /// <summary>The line of the file after which the code of the program begins: what is above it is the runtime of the platform.</summary>
    public const string ProgramMarker = "# ---- The program ----";

    private const string ThreadsFeature = "threads";

    private readonly IRProgram _program;
    private readonly PythonEmitterOptions _options;
    private readonly Platform _platform;
    private readonly PythonStandard _standard;

    /// <summary>The types of the program, a base class before the classes that derive from it.</summary>
    private readonly List<IRType> _types;
    private readonly PythonNames _names = new();

    /// <summary>System.Delegate and System.MulticastDelegate.</summary>
    private readonly HashSet<IRType> _delegateBases = new();
    private readonly IRType? _enumType;

    /// <summary>The names the runtime part of the file defines.</summary>
    private readonly HashSet<string> _runtimeNames = new(StringComparer.Ordinal);

    /// <summary>What is written after the functions of the program: attributes of classes, and functions the code turned out to need.</summary>
    private readonly PythonWriter _late = new();

    private PythonEmitter(IRProgram program, PythonEmitterOptions options)
    {
        _program = program;
        _options = options;
        // Without a platform the program is for this machine, as a C program is.
        _platform = options.Platform ?? PlatformCatalog.Host();
        if (PythonCompiler.Target.CannotBuildFor(_platform) is string refusal) throw new PythonEmitException(refusal);
        _standard = options.Standard ?? PythonCompiler.DefaultStandard;
        _types = OrderTypes(program);

        foreach (IRType type in _types)
        {
            if (type.FullName == "System.Enum") _enumType = type;
            if (type.Kind != IRTypeKind.Delegate) continue;
            for (IRType? ancestor = type.BaseType; ancestor != null && !ReferenceEquals(ancestor, program.ObjectType); ancestor = ancestor.BaseType)
            {
                _delegateBases.Add(ancestor);
            }
        }
        FindArrayTests();
        FindBorrowedParameters();
    }

    // Each is a conditional compilation symbol of every project when the program is built with the option of that name.
    public const string NullChecksSymbol = "CS2X_NULL_CHECKS";
    public const string BoundsChecksSymbol = "CS2X_BOUNDS_CHECKS";
    public const string CastChecksSymbol = "CS2X_CAST_CHECKS";
    public const string ArithmeticChecksSymbol = "CS2X_ARITHMETIC_CHECKS";
    public const string ArgumentChecksSymbol = "CS2X_ARGUMENT_CHECKS";
    public const string StackNullingSymbol = "CS2X_STACK_NULLING";

    /// <summary>
    /// The symbols C# source of a Python build is compiled with, each on or off: the target
    /// (CS2X_PYTHON) and the build-wide options, so that code which only serves an option is
    /// left out of a build without it.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(PythonEmitterOptions? options)
    {
        options ??= new PythonEmitterOptions();
        return new Dictionary<string, bool>
        {
            [PythonCompiler.TargetSymbol] = true,
            [NullChecksSymbol] = options.NullChecks,
            [BoundsChecksSymbol] = options.BoundsChecks,
            [CastChecksSymbol] = options.CastChecks,
            [ArithmeticChecksSymbol] = options.ArithmeticChecks,
            [ArgumentChecksSymbol] = options.ArgumentChecks,
            [StackNullingSymbol] = options.StackNulling
        };
    }

    /// <summary>Writes the Python file of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static PythonEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, PythonEmitterOptions? options = null)
    {
        options ??= new PythonEmitterOptions();
        if (program.EntryPoint == null) throw new PythonEmitException("The program has no entry point.");
        if (program.ObjectType == null || program.StringType == null) throw new PythonEmitException("The program has no core library (System.Object and System.String are required).");

        // A ref local: the target has no pointer to storage, so every use is the storage itself, found again (IRRefLocal).
        // First: what the other places need depends on that storage.
        IRRefLocal.UseLowered(program, refLocal => true);
        IRWrittenOrder.UseLowered(program, NeedsWrittenOrder);
        IRAccessorWrite.UseLowered(program, NeedsSeparatedParts);
        IRNullTest.UseLowered(program, test => NeedsOneRead(test, program, options));
        IRDeconstruction.UseLowered(program, NeedsSeparatedTargets);
        IRAssignedValue.UseLowered(program, value => NeedsWrittenValue(value, program, options));
        IRCompoundWrite.UseLowered(program, NeedsPlainWrite);

        // Python has no goto: every label and every jump to it is taken in the lowered form
        // (IRJumps), blocks and loops that a jump leaves or repeats (PythonEmitter.Statements.cs).
        IRJumps.UseLowered(program, jumps => true);

        // Python has no switch that is in every version: every switch is taken in the lowered
        // form (IRSwitchChain), a chain of tests.
        IRSwitchChain.UseLowered(program, chain => true);
        var emitter = new PythonEmitter(program, options);
        return emitter.Write(project, outputDirectory);
    }

    /// <summary>
    /// The choice, for one call, between the two forms of a call whose arguments are written in
    /// another order than the parameters (<see cref="IRWrittenOrder"/>); <see cref="Emit"/> asks
    /// it for every such call before anything reads the method bodies. Python
    /// evaluates the receiver of a call and then its arguments from left to right, and this
    /// emitter writes them in parameter order, as positional arguments.
    /// So the direct form is what C# does unless the program can tell parameter order from
    /// written order, and only a call where it can needs the lowered form, whose locals hold what
    /// the arguments written too early evaluate. Every other call keeps the direct form: the same
    /// Python as for arguments written in parameter order, with no local added.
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
    /// write keeps the direct form: the same Python as it wrote before there were two forms, with no local added.
    /// </summary>
    private static bool NeedsSeparatedParts(IRAccessorWrite write) => write.OrderCanBeObserved;

    /// <summary>
    /// The choice of this emitter for a value that is tested for null and then used (<c>??</c>,
    /// <c>?.</c>, <c>?[]</c>, <c>??=</c>) and that another thread can reach, which
    /// IntermediateSyntax offers in two forms (<see cref="IRNullTest"/>). The direct form reads the
    /// field or the array element where it is, for the test and again for the use, and nothing is
    /// evaluated between the two reads. Only another thread can change
    /// the value between them, so this emitter takes the lowered form, which reads the value once
    /// into a local, in a program that can start a thread, and nowhere else: a program with one
    /// thread keeps the direct form, the same Python as before for <c>??</c>, with no local added.
    /// </summary>
    private static bool NeedsOneRead(IRNullTest test, IRProgram program, PythonEmitterOptions options) => HasThreads(program, options);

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
    /// that was written, or for "place++" the one the new value was made from. Python has no
    /// assignment that is a value, so for a number or a reference this emitter already writes
    /// the value into a temporary of its own, stores that and uses it. A struct is an object in
    /// Python: assigning
    /// one copies its fields into the object of the place, the value of that is the place, and
    /// the place is read again when the value is copied on, which only another thread can tell
    /// from the value that was written. So this emitter takes the lowered form, whose value comes
    /// from a local or from the variable that was written, for the assignment of a struct in a
    /// program that can start a thread: every other assignment keeps the direct form, the same
    /// Python as before, with no local added. Python has no compound assignment that is a
    /// value and no "++" at all, so every compound assignment, "++" and "--" among these takes
    /// the lowered form: the place is read once, the new value is made in a local, and that
    /// local is stored and used, which is what this emitter wrote for itself before.
    /// </summary>
    private static bool NeedsWrittenValue(IRAssignedValue value, IRProgram program, PythonEmitterOptions options)
    {
        if (value.Kind != IRAssignedValueKind.Assignment) return true;
        return HasThreads(program, options) && value.Direct.Type.Kind == IRTypeKind.Struct;
    }

    /// <summary>
    /// The choice of this emitter for any other compound assignment, "++" or "--" with a
    /// built-in operator, which IntermediateSyntax offers in two forms
    /// (<see cref="IRCompoundWrite"/>). Python has "+=" as a statement only, with the arithmetic
    /// of Python (an integer division that rounds down), and no "++". A write that is a
    /// statement keeps the direct form where the statement of Python does what the one of C#
    /// does and costs no more (IsPythonWrite): "total += x" stays "total += x", and "i++;" is "i += 1". For every
    /// other one this emitter takes the lowered form, a read, the operation of C# and a plain
    /// assignment, with what the place is found with evaluated once: it writes that with what
    /// it has for an assignment and builds nothing of its own.
    /// </summary>
    private static bool NeedsPlainWrite(IRCompoundWrite write) => !IsPythonWrite(write.Direct, write.IsValueUsed);

    /// <summary>
    /// True for a compound assignment, "++" or "--" that is a statement and that the augmented
    /// assignment of Python does as C# does and as fast as a plain assignment: the operator is
    /// one Python has with the same result ("/" and "%" of integers are not, and "%" of
    /// floating point numbers), the place is a variable of the method or a static field, and
    /// the value is evaluated in the statement itself. A field of an object, an element of an
    /// array and a whole number added to a floating-point place are slower as "+=" in Python
    /// (measured), so they are written in the lowered form, as they were.
    /// </summary>
    private static bool IsPythonWrite(IRExpression direct, bool isValueUsed)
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
            if (op is not (IRBinaryOperator.Add or IRBinaryOperator.Subtract or IRBinaryOperator.Multiply or IRBinaryOperator.BitwiseAnd
                or IRBinaryOperator.BitwiseOr or IRBinaryOperator.ExclusiveOr or IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight)) return false;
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

        // A whole number added to a floating-point place: "real += k" is slower in Python than "real = real + k"
        // (3.5 ns of 13 in Python 3.14, which has a fast path for the second only), so that one stays a plain write.
        if (value != null && IsReal(kind) && IsConvertedInteger(value)) return false;

        // A variable of the method is read when the statement runs, after everything the value needs in front
        // of it: the same as in C# where the value does not change the variable.
        if (target is IRLocalReference or IRParameterReference { Parameter.IsByReference: false }) return value == null || IRAnalysis.IsUnchangedBy(target, value);

        // A static field is a variable of the module. A field of an object and an element are not written with
        // "+=": Python finds the place once for it, but the statement is slower than "place = place + value" (in
        // Python 3.14 by 1 ns for a field and 2.5 ns for an element, in 2.7 by as much or more).
        return target is IRFieldAccess { Instance: null, Field.IsThreadStatic: false } && (value == null || IsWrittenInline(value));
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
                case IRUnary:
                    break;
                case IRFieldAccess access:
                    if (access.Field.IsThreadStatic || (access.Instance != null && !access.Instance.Type.IsReferenceType)) return false;
                    break;
                case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast }:
                    break;
                case IRBinary binary:
                    if (IsLogical(binary.Operator) || (binary.Operator is IRBinaryOperator.Divide or IRBinaryOperator.Remainder && !IsReal(Kind(binary.Type)))) return false;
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

    private static readonly Regex SectionLine = new(@"^# \[(python2|python3|both)\]\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex RuntimeName = new(@"^(?:def\s+(cs2x_[A-Za-z0-9_]*)\s*\(|(cs2x_[A-Za-z0-9_]*)\s*=[^=])", RegexOptions.CultureInvariant);

    /// <summary>The lines of a runtime file that are for the platform, without its comments.</summary>
    private string RuntimeText(string file)
    {
        if (!File.Exists(file)) throw new PythonEmitException($"Runtime file '{file}' does not exist.");
        var builder = new StringBuilder();
        string own = _standard.Major == 2 ? "python2" : "python3";
        bool keep = true;
        foreach (string raw in File.ReadAllText(file).Replace("\r\n", "\n").Split('\n'))
        {
            string line = raw.TrimEnd();
            Match section = SectionLine.Match(line);
            if (section.Success)
            {
                keep = section.Groups[1].Value == "both" || section.Groups[1].Value == own;
                continue;
            }
            if (!keep || line.Length == 0 || line.TrimStart().StartsWith('#')) continue;
            foreach (char c in line)
            {
                if (c > '~') throw new PythonEmitException($"Runtime file '{file}' has a character outside ASCII; Python 2 reads a file as ASCII.");
            }
            Match name = RuntimeName.Match(line);
            if (name.Success) _runtimeNames.Add(name.Groups[1].Success ? name.Groups[1].Value : name.Groups[2].Value);
            builder.Append(line).Append('\n');
        }
        return builder.ToString();
    }

    private PythonEmitResult Write(ProjectInfo project, string outputDirectory)
    {
        // The native files of a Python program are the Python runtime of its core library and nothing else.
        var runtime = new List<string>();
        (ProjectInfo Project, string File)? foreign = null;
        foreach (ProjectInfo dependency in project.GetBuildOrder())
        {
            foreach (string file in dependency.NativeSources)
            {
                if (file.EndsWith(".py", StringComparison.OrdinalIgnoreCase)) runtime.Add(file);
                else foreign ??= (dependency, file);
            }
            foreach (string file in dependency.NativeHeaders.Concat(dependency.NativeGCSources.Values)) foreign ??= (dependency, file);
        }

        if (runtime.Count == 0)
        {
            throw new PythonEmitException(foreign != null
                ? $"The program is built against a core library for another target: '{foreign.Value.Project.Name}' has native code that is not Python ('{Path.GetFileName(foreign.Value.File)}'). " +
                  "A Python program needs CS2X.CoreLib.Python: reference it in the project where the property CS2XTarget is 'python'."
                : "The core library of the program has no Python runtime. A Python program needs CS2X.CoreLib.Python: reference it in the project where the property CS2XTarget is 'python'.");
        }
        if (foreign != null)
        {
            throw new PythonEmitException(
                $"Project '{foreign.Value.Project.Name}' has a native file ('{Path.GetFileName(foreign.Value.File)}'). " +
                "The Python target takes native files from its core library only. A project names what it calls with [CS2X.Native(\"...\")] and cannot add a file of its own yet.");
        }
        if (HasThreadsRuntime)
        {
            // What System.Threading is made of: only a program that uses it has this part.
            foreach (ProjectInfo dependency in project.GetBuildOrder())
            {
                if (dependency.NativeFeatures.TryGetValue(ThreadsFeature, out NativeFeature? feature)) runtime.AddRange(feature.Sources);
            }
        }

        var w = new PythonWriter();
        string major = _standard.Major.ToString(CultureInfo.InvariantCulture);
        string minor = _standard.Minor.ToString(CultureInfo.InvariantCulture);
        w.Comment($"{project.Name}: generated by CS2X (Python emitter). Do not edit; change the C# source instead.");
        w.Comment($"Platform: {_platform.Name} ({_platform.SystemDescription}).");
        w.Comment($"Compiler: {PythonCompiler.Target.WordOf(_standard)} ({_standard.Description}).");
        w.Line("import sys");
        w.Open($"if sys.version_info[0] != {major} or sys.version_info < ({major}, {minor})");
        if (_options.Library)
        {
            // A library does not end the program of its host: the module cannot be loaded.
            w.Line($"raise ImportError(\"This library was built for {PythonCompiler.Target.WordOf(_standard)} and cannot run on Python %d.%d.\" % (sys.version_info[0], sys.version_info[1]))");
        }
        else
        {
            w.Line($"sys.stderr.write(\"This program was built for {PythonCompiler.Target.WordOf(_standard)} and cannot run on Python %d.%d.\\n\" % (sys.version_info[0], sys.version_info[1]))");
            w.Line($"sys.exit({WrongPythonExitCode.ToString(CultureInfo.InvariantCulture)})");
        }
        w.Close();
        w.Line($"cs2x_debug = {(_options.Debug ? "True" : "False")}");
        foreach (string file in runtime) w.Raw(RuntimeText(file));
        w.Line(ProgramMarker);

        string program = GenerateProgram();
        string text = w + program;
        foreach (char c in text)
        {
            if (c > '~' || (c < ' ' && c != '\n')) throw new PythonEmitException("Internal error: the Python emitter wrote a character outside ASCII.");
        }

        string programName = PythonNames.Sanitize(project.Name);
        string directory = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, programName + ".py");
        File.WriteAllText(path, text, new UTF8Encoding(false));
        return new PythonEmitResult(directory, programName, _platform, _standard, path);
    }

    /// <summary>Everything below the runtime: the same text for every Python platform.</summary>
    private string GenerateProgram()
    {
        // The names a host calls the library by are taken first: no name made from C# gets one of them.
        ReserveExports();
        AssignNames();

        var classes = new PythonWriter();
        var functions = new PythonWriter();
        var statics = new PythonWriter();

        WriteFailures(classes);
        foreach (IRType type in _types) WriteClass(classes, type);
        foreach (IRType type in _types) WriteFunctions(functions, type);
        foreach (IRType type in _types) WriteStatics(statics, type);
        foreach (IRType type in _types) WriteSlots(_late, type);
        WriteLateFunctions(_late);

        var start = new PythonWriter();
        if (_options.Library) WriteLibraryStart(start);
        else WriteStart(start);
        return classes.ToString() + functions + statics + _late + start;
    }

    // ---------------------------------------------------------------------------------------------
    // What a type is in Python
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
            if (type.Kind == IRTypeKind.Array && WiderArray(program.Types, type) is { } wider) Visit(wider);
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
            if (type.Kind == IRTypeKind.Array && !_tagsArrays) continue;
            _names.Type(type);
        }
        foreach (IRType type in _types)
        {
            foreach (IRMethod method in type.VirtualTable)
            {
                if (method.VirtualSlot >= 0) _names.Slot(method);
            }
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
            }
        }
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.Fields) _names.Field(field);
        }
    }

    /// <summary>True for a class the emitter writes whose objects are instances of it.</summary>
    private static bool IsEmittedClass(IRType type) => type.Kind == IRTypeKind.Class && type.NativeName == null;

    /// <summary>True for a type whose values are objects of a class of the program: such a class, and a struct.</summary>
    private static bool IsInstanceForm(IRType type) => IsEmittedClass(type) || type.Kind == IRTypeKind.Struct;

    /// <summary>
    /// True for a type whose variables can hold something that is no object of a class of the
    /// program: object (a string, an array, a delegate), and the types that are those values.
    /// A virtual call on such a receiver cannot be an attribute of the object.
    /// </summary>
    private bool IsOpaque(IRType type)
    {
        return ReferenceEquals(type, _program.ObjectType) || type.NativeName != null || type.Kind is IRTypeKind.Array or IRTypeKind.Delegate;
    }

    private static bool HasBody(IRMethod method) => !method.IsExtern && !method.IsAbstract && method.Body != null;


    private bool IsString(IRType type) => ReferenceEquals(type, _program.StringType);

    /// <summary>
    /// True for a parameter that is a holder in Python: "ref" and "out" of anything but a
    /// struct. A struct passed by reference is its object, which the callee changes in place,
    /// and "in" of any other type is passed by value: the callee cannot assign it.
    /// </summary>
    private static bool IsHolder(IRParameter parameter) => parameter.RefKind is IRRefKind.Ref or IRRefKind.Out && parameter.Type.Kind != IRTypeKind.Struct;

    // ---------------------------------------------------------------------------------------------
    // Native code: functions of the Python runtime, and Python text
    // ---------------------------------------------------------------------------------------------

    /// <summary>The native name of an extern method, without the mark that says its result is never null.</summary>
    private static string NativeText(IRMethod method)
    {
        string? name = method.NativeName;
        if (string.IsNullOrEmpty(name))
        {
            throw new PythonEmitException($"'{method.DisplayName}' is extern and has no [CS2X.Native] attribute that says what implements it in Python.");
        }
        return name[0] == '!' ? name.Substring(1) : name;
    }

    /// <summary>True for the name of a function: anything else is Python text with operands in it.</summary>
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
            throw new PythonEmitException($"'{member}' is implemented by '{name}', which the Python runtime of the core library does not have.");
        }
        return name;
    }

    /// <summary>How often each operand stands in the Python text of an extern member.</summary>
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
                throw new PythonEmitException($"The Python of '{member}' ('{template}') must use each of its {operandCount} operands, the first use of each in order.");
            }
            highest = Math.Max(highest, index);
            uses[index]++;
            i = end - 1;
        }
        if (highest != operandCount - 1)
        {
            throw new PythonEmitException($"The Python of '{member}' ('{template}') must use each of its {operandCount} operands, the first use of each in order.");
        }
        return uses;
    }

    /// <summary>
    /// Expands the Python text of an extern member. "$0", "$1" ... stand for its operands (the
    /// receiver of an instance member first); "$s0" for an operand that is a string where null
    /// counts as the empty string. The first use of each operand is in order, so that the text
    /// evaluates them as a call would; an operand that is used twice is a name or a constant
    /// (the caller sees to that). The text is something that can stand anywhere: a call, an
    /// index, or an expression in parentheses.
    /// </summary>
    private static string ExpandNative(string template, Func<int, bool, Py> operand)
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
            Py value = operand(index, asString);

            // Between two delimiters an expression stands alone, as an argument or an index does, and has no
            // parentheses of its own; anywhere else it is an operand: a name, a call or something in parentheses.
            int before = i - 1;
            while (before >= 0 && template[before] == ' ') before--;
            int after = end;
            while (after < template.Length && template[after] == ' ') after++;
            bool open = before < 0 || template[before] is '(' or '[' or ',' or ':';
            bool close = after >= template.Length || template[after] is ')' or ']' or ',' or ':';
            builder.Append(open && close && value.Prec >= PrecConditional ? value.Text : P(value, PrecAtom));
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

    /// <summary>
    /// cs2x_throw_...: what a failed check calls. Each raises the exception of C# through the
    /// method of CS2X.RuntimeHooks, which a build only has with an option whose checks raise
    /// that exception; without it, the error of Python that stands for the failure.
    /// </summary>
    private void WriteFailures(PythonWriter w)
    {
        void Failure(string name, string hook, string fallback)
        {
            w.Open($"def cs2x_throw_{name}()");
            if (Hook(hook, 0) is IRMethod method) w.Line($"{_names.Method(method)}()");
            w.Line($"raise {fallback}");
            w.Close();
        }

        Failure("index_out_of_range", "ThrowIndexOutOfRange", "IndexError(\"index out of range\")");
        Failure("null_reference", "ThrowNullReference", "AttributeError(\"null reference\")");
        Failure("invalid_cast", "ThrowInvalidCast", "TypeError(\"invalid cast\")");
        Failure("divide_by_zero", "ThrowDivideByZero", "ZeroDivisionError(\"division by zero\")");
        Failure("overflow", "ThrowOverflow", "OverflowError(\"overflow\")");
    }

    /// <summary>cs2x_main, which calls Main and gives its exit code, and the line that starts the program.</summary>
    private void WriteStart(PythonWriter w)
    {
        IRMethod entry = _program.EntryPoint!;
        string call = $"{_names.Method(entry)}({(entry.Parameters.Count == 1 ? "cs2x_arguments()" : "")})";
        WriteThreadEntry(w);
        w.Open("def cs2x_main()");
        w.Line("code = 0");
        if (HasThreadsRuntime) w.Line("cs2x_threads_begin()");
        bool catches = _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
        if (catches) w.Open("try");
        // Every static constructor, once, in the order the program has for them (IRStartup). No code asks whether one has run.
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Method(type.StaticConstructor!)}()");
        w.Line(entry.ReturnType.IsVoid ? call : $"code = {call}");

        // Main has returned: the program ends when its foreground threads have.
        if (HasThreadsRuntime) w.Line("cs2x_threads_wait()");
        if (catches)
        {
            // An error of Python itself (the use of a null reference in a build without null checks) is not caught: Python reports it.
            w.Close();
            w.Open($"except {_names.Type(_program.ExceptionType!)} as error");
            if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Method(hook)}(error)");
            else w.Line("cs2x_console_error_write_line(u\"Unhandled exception.\")");
            w.Line("code = 1");
            w.Close();
        }
        w.Line("return code");
        w.Close();
        w.Line("cs2x_start(cs2x_main)");
    }
}
