using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

/// <summary>
/// Lowers IntermediateSyntax to Java source: one .java file for each C# type, in a package made
/// from its namespace, plus the Java runtime of the core library and two generated classes
/// (cs2x.Start, which has "main", and cs2x.runtime.Hooks).
///
/// Only the basic type system of Java is used to build what C# has:
///
///   class       a Java class. Its fields are public fields, its instance methods are Java
///               instance methods, so a virtual call is a Java virtual call. A constructor is
///               a static method ("$ctor") that takes the new object and returns it, because
///               a C# constructor can run before and after the constructor of its base class.
///   struct      a final Java class whose objects are never shared: a variable, a field and an
///               array element of a struct type each own one object, and assigning copies the
///               fields into it ("$set"). See JavaEmitter.Expressions.cs, "Structs".
///   primitive,  the Java primitive of the same size. Java has no unsigned types: byte, ushort,
///   enum        uint and ulong are the signed primitive with the same bits, and the operations
///               that differ (division, comparison, shift right, widening) are written for
///               that. A value type is not an object and is never boxed: the class the type
///               has in Java ("system.Int32") only holds its methods, as static methods.
///   string,     java.lang.String and java.lang.Object themselves. The classes "system.String"
///   object      and "system.Object" only hold their methods, as static methods that take the
///               receiver first ("static form").
///   array       a Java array of the Java type of its element.
///   delegate    a Java interface with one method, "Invoke". A delegate is a method reference
///               or a lambda.
///   generics    nothing of Java's: IntermediateSyntax has one concrete type or method for each
///               combination of type arguments, and each is a class or a method of its own.
///   ref, out    a non-struct variable passed by reference lives in a holder object
///               (cs2x.runtime.RefInt and the like), which is what is passed.
///
/// The Java type of every expression the emitter writes is exactly the Java type of its C#
/// type: a conversion is always a cast in the text, also where Java would convert by itself.
/// That is what keeps Java's own rules (which overload, what "+" means, what a ternary gives)
/// from deciding anything.
/// </summary>
public sealed partial class JavaEmitter
{
    /// <summary>The class "java" starts: it calls Main. In a library it has no "main", and what a host calls in its place.</summary>
    public const string MainClass = JavaNames.RuntimeRoot + ".Start";

    /// <summary>The package of the Java runtime of the core library.</summary>
    private const string Runtime = JavaNames.RuntimeRoot + ".runtime";

    private readonly IRProgram _program;
    private readonly JavaEmitterOptions _options;
    private readonly Platform _platform;

    /// <summary>The release of Java SE the sources are written for.</summary>
    private readonly JavaStandard _standard;

    /// <summary>The types that are a Java class or interface, a base class before the classes that derive from it.</summary>
    private readonly List<IRType> _types;
    private readonly JavaNames _names;

    /// <summary>System.Delegate and System.MulticastDelegate.</summary>
    private readonly HashSet<IRType> _delegateBases = new();

    private JavaEmitter(IRProgram program, JavaEmitterOptions options)
    {
        _program = program;
        _options = options;
        // Without a platform the program is for the machine that builds it, as a C program is.
        _platform = options.Platform ?? PlatformCatalog.Host();
        if (JavaCompiler.Target.CannotBuildFor(_platform) is string refusal) throw new JavaEmitException(refusal);
        _standard = options.Standard ?? JavaCompiler.DefaultStandard;
        _types = OrderTypes(program);
        _names = new JavaNames(program, IsStaticForm);

        foreach (IRType type in _types)
        {
            if (type.Kind != IRTypeKind.Delegate) continue;
            for (IRType? ancestor = type.BaseType; ancestor != null && !ReferenceEquals(ancestor, program.ObjectType); ancestor = ancestor.BaseType)
            {
                _delegateBases.Add(ancestor);
            }
        }
        FindThreadSettings();
    }

    // Each is a conditional compilation symbol of every project when the program is built with the option of that name.
    public const string NullChecksSymbol = "CS2X_NULL_CHECKS";
    public const string BoundsChecksSymbol = "CS2X_BOUNDS_CHECKS";
    public const string CastChecksSymbol = "CS2X_CAST_CHECKS";
    public const string ArithmeticChecksSymbol = "CS2X_ARITHMETIC_CHECKS";
    public const string ArgumentChecksSymbol = "CS2X_ARGUMENT_CHECKS";
    public const string StackNullingSymbol = "CS2X_STACK_NULLING";

    /// <summary>
    /// The symbols C# source of a Java build is compiled with, each on or off: the target
    /// (CS2X_JAVA) and the build-wide options, so that code which only serves an option is left
    /// out of a build without it.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(JavaEmitterOptions? options)
    {
        options ??= new JavaEmitterOptions();
        return new Dictionary<string, bool>
        {
            [JavaCompiler.TargetSymbol] = true,
            [NullChecksSymbol] = options.NullChecks,
            [BoundsChecksSymbol] = options.BoundsChecks,
            [CastChecksSymbol] = options.CastChecks,
            [ArithmeticChecksSymbol] = options.ArithmeticChecks,
            [ArgumentChecksSymbol] = options.ArgumentChecks,
            [StackNullingSymbol] = options.StackNulling
        };
    }

    /// <summary>Writes the Java sources of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static JavaEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, JavaEmitterOptions? options = null)
    {
        options ??= new JavaEmitterOptions();
        if (program.EntryPoint == null) throw new JavaEmitException("The program has no entry point.");
        if (program.ObjectType == null || program.StringType == null) throw new JavaEmitException("The program has no core library (System.Object and System.String are required).");

        // A ref local: the target has no pointer to storage, so every use is the storage itself, found again (IRRefLocal).
        // First: what the other places need depends on that storage.
        IRRefLocal.UseLowered(program, refLocal => true);
        IRWrittenOrder.UseLowered(program, NeedsWrittenOrder);
        IRAccessorWrite.UseLowered(program, NeedsSeparatedParts);
        IRNullTest.UseLowered(program, test => NeedsOneRead(test, program, options));
        IRDeconstruction.UseLowered(program, NeedsSeparatedTargets);
        IRAssignedValue.UseLowered(program, value => NeedsWrittenValue(value, program, options));
        IRCompoundWrite.UseLowered(program, write => HasNoJavaOperator(write.Direct, options));

        // Java has no goto: every label and every jump to it is taken in the lowered form
        // (IRJumps), blocks and loops that a jump leaves or repeats (JavaEmitter.Statements.cs).
        IRJumps.UseLowered(program, jumps => true);

        // Java has a switch over byte, short, char and int. Over anything else (long, bool) the
        // switch is taken in the lowered form (IRSwitchChain), a chain of tests.
        IRSwitchChain.UseLowered(program, chain => !HasJavaSwitch(chain.Switch.Value.Type));
        var emitter = new JavaEmitter(program, options);
        return emitter.Write(project, outputDirectory);
    }

    /// <summary>
    /// The choice, for one call, between the two forms of a call whose arguments are written in
    /// another order than the parameters (<see cref="IRWrittenOrder"/>); <see cref="Emit"/> asks
    /// it for every such call before anything reads the method bodies. Java evaluates
    /// the receiver of a call and then its arguments from left to right, and this emitter writes
    /// them in parameter order.
    /// So the direct form is what C# does unless the program can tell parameter order from
    /// written order, and only a call where it can needs the lowered form, whose locals hold what
    /// the arguments written too early evaluate. Every other call keeps the direct form: the same
    /// Java as for arguments written in parameter order, with no local added.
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
    /// write keeps the direct form: the same Java as it wrote before there were two forms, with no local added.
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
    /// thread keeps the direct form, the same Java as before for <c>??</c>, with no local added.
    /// </summary>
    private static bool NeedsOneRead(IRNullTest test, IRProgram program, JavaEmitterOptions options) => HasThreads(program, options);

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
    /// that was written, or for "place++" the one the new value was made from. The value of an
    /// assignment of a primitive or a reference in Java is the value that was written as well,
    /// and so are those of a compound assignment, "++" and "--", which are of primitives only:
    /// the class file reads the field once, keeps the value on the stack and stores a copy, and
    /// the field is not read again. A struct is an object in Java: assigning
    /// one copies its fields into the object of the place, the value of that is the place, and
    /// the place is read again when the value is copied on, which only another thread can tell
    /// from the value that was written. So this emitter takes the lowered form, whose value comes
    /// from a local or from the variable that was written, for the assignment of a struct in a
    /// program that can start a thread, and for a compound assignment Java has no operator for
    /// (HasNoJavaOperator), and nowhere else: every other write keeps the direct form, the same
    /// Java as before, with no local added.
    /// </summary>
    private static bool NeedsWrittenValue(IRAssignedValue value, IRProgram program, JavaEmitterOptions options)
    {
        if (HasNoJavaOperator(value.Direct, options)) return true;
        return HasThreads(program, options) && value.Direct.Type.Kind == IRTypeKind.Struct;
    }

    /// <summary>
    /// The choice of this emitter for any other compound assignment, "++" or "--" with a
    /// built-in operator, which IntermediateSyntax offers in two forms
    /// (<see cref="IRCompoundWrite"/>). Java has "op=", "++" and "--", which compute with the
    /// sign of the Java type and convert back to the type of the variable: the operation of C#,
    /// written as it is, the direct form. Java's operator is another operation only where the
    /// sign matters and Java has the other one: "/=" and "%=" on an unsigned type, which in Java
    /// are methods (Integer.divideUnsigned), ">>=" on a byte, and "/=" in a build that turns a
    /// division into the exception of C#. For those this emitter takes the lowered form, a
    /// read, the operation and a plain assignment, and writes it with what it has for each.
    /// </summary>
    private static bool HasNoJavaOperator(IRExpression direct, JavaEmitterOptions options)
    {
        if (direct is not IRCompoundAssignment compound) return false;
        IRBinaryOperator op = compound.Operator;
        IRType targetType = compound.Target.Type;
        IRExpression value = compound.Value;
        bool isShift = op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;

        // The operation is computed in the type of the (already converted) right operand, then converted back.
        IRType operationType = value.Type.IsScalar && targetType.IsScalar && !isShift ? value.Type : targetType;
        Number targetKind = Kind(targetType);
        Number operationKind = Kind(operationType);
        if (op == IRBinaryOperator.ShiftRight) return targetKind == Number.U8;
        if (op is not (IRBinaryOperator.Divide or IRBinaryOperator.Remainder)) return false;
        if (targetKind is Number.U8 or Number.U32 or Number.U64 || operationKind is Number.U32 or Number.U64) return true;
        return options.ArithmeticChecks && op == IRBinaryOperator.Divide && operationKind is Number.I32 or Number.I64
            && !(value is IRLiteral { Value: not null } constant && ToInt64(constant.Value) != -1);
    }

    // ---------------------------------------------------------------------------------------------
    // The output files
    //
    //   <output>/src/<package>/<Class>.java    one for each type, and the runtime
    //   <output>/<Program>.sources.txt         the list of them, which the Java compiler reads
    //
    // The list is also what the next emit into the same folder reads first: a source file of
    // the last build that this one does not write is removed, because the compiler would
    // compile it into the program. Nothing else in the folder is touched.
    // ---------------------------------------------------------------------------------------------

    private static readonly Regex PackageLine = new(@"^\s*package\s+([A-Za-z_][A-Za-z0-9_.]*)\s*;", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    private const string SourceFolder = "src";

    private JavaEmitResult Write(ProjectInfo project, string outputDirectory)
    {
        // The native files of a Java program are the Java runtime of its core library and nothing else.
        var runtime = new List<string>();
        (ProjectInfo Project, string File)? foreign = null;
        foreach (ProjectInfo dependency in project.GetBuildOrder())
        {
            foreach (string file in dependency.NativeSources)
            {
                if (file.EndsWith(".java", StringComparison.OrdinalIgnoreCase)) runtime.Add(file);
                else foreign ??= (dependency, file);
            }
            foreach (string file in dependency.NativeHeaders.Concat(dependency.NativeGCSources.Values)) foreign ??= (dependency, file);
        }

        if (runtime.Count == 0)
        {
            throw new JavaEmitException(foreign != null
                ? $"The program is built against a core library for another target: '{foreign.Value.Project.Name}' has native code that is not Java ('{Path.GetFileName(foreign.Value.File)}'). " +
                  "A Java program needs CS2X.CoreLib.Java: reference it in the project where the property CS2XTarget is 'java'."
                : "The core library of the program has no Java runtime. A Java program needs CS2X.CoreLib.Java: reference it in the project where the property CS2XTarget is 'java'.");
        }
        if (foreign != null)
        {
            throw new JavaEmitException(
                $"Project '{foreign.Value.Project.Name}' has a native file ('{Path.GetFileName(foreign.Value.File)}'). " +
                "The Java target takes native files from its core library only. A project names what it calls with [CS2X.Native(\"...\")] and cannot add a file of its own yet.");
        }
        if (Threaded || _program.UsesThreadingRuntime)
        {
            // What System.Threading is made of: only a program that uses it, or that the threads of a host call, has these files.
            foreach (ProjectInfo dependency in project.GetBuildOrder())
            {
                if (dependency.NativeFeatures.TryGetValue(ThreadsFeature, out NativeFeature? feature)) runtime.AddRange(feature.Sources);
            }
        }

        // Every file of the program, by its path below the source folder.
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        void Add(string path, string text, string what)
        {
            foreach (string existing in files.Keys)
            {
                if (string.Equals(existing, path, StringComparison.OrdinalIgnoreCase))
                {
                    throw new JavaEmitException($"Two source files of the program would have the same name: '{existing}' and '{path}' ({what}).");
                }
            }
            files.Add(path, text);
        }

        foreach (string file in runtime)
        {
            if (!File.Exists(file)) throw new JavaEmitException($"Runtime file '{file}' does not exist.");
            string text = File.ReadAllText(file).Replace("\r\n", "\n");
            Match package = PackageLine.Match(text);
            if (!package.Success) throw new JavaEmitException($"Runtime file '{file}' does not say which package it is in.");
            Add(package.Groups[1].Value.Replace('.', '/') + "/" + Path.GetFileName(file), text, "a file of the Java runtime");
        }

        AssignNames();
        foreach (IRType type in _types)
        {
            Add(_names.Package(type).Replace('.', '/') + "/" + _names.Class(type) + ".java", GenerateType(type), $"the type '{type.FullName}'");
        }
        if (GenerateHandles() is string handles) Add(HandlesClass.Replace('.', '/') + ".java", handles, "the fields of atomic operations");
        Add(Runtime.Replace('.', '/') + "/Hooks.java", GenerateHooks(), "the hooks of the runtime");
        CheckExports();
        Add(MainClass.Replace('.', '/') + ".java", _options.Library ? GenerateLibraryStart(project) : GenerateStart(project), "the class that starts the program");

        string programName = JavaNames.Sanitize(project.Name);
        string directory = Path.GetFullPath(outputDirectory);
        string source = Path.Combine(directory, SourceFolder);
        string list = Path.Combine(directory, programName + ".sources.txt");
        Directory.CreateDirectory(source);

        var written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var paths = new List<string>();
        var listText = new StringBuilder();
        var encoding = new UTF8Encoding(false);
        foreach (KeyValuePair<string, string> file in files)
        {
            string relative = SourceFolder + "/" + file.Key;
            string path = Path.Combine(directory, relative.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            // A file that is what it was is left alone.
            if (!File.Exists(path) || File.ReadAllText(path) != file.Value) File.WriteAllText(path, file.Value, encoding);
            written.Add(relative);
            paths.Add(path);
            listText.Append('"').Append(relative).Append("\"\n");
        }

        RemoveStaleSources(directory, list, written);
        File.WriteAllText(list, listText.ToString(), encoding);

        return new JavaEmitResult(directory, programName, _platform, _standard, source, paths) { SourceList = list, Debug = _options.Debug };
    }

    /// <summary>
    /// Removes the source files the last emit into this folder wrote and this one did not. Only
    /// files the list names are removed, and only .java files below the source folder.
    /// </summary>
    private static void RemoveStaleSources(string directory, string list, HashSet<string> written)
    {
        if (!File.Exists(list)) return;
        string root = Path.GetFullPath(Path.Combine(directory, SourceFolder)) + Path.DirectorySeparatorChar;
        foreach (string line in File.ReadAllLines(list))
        {
            string relative = line.Trim().Trim('"');
            if (relative.Length == 0 || written.Contains(relative)) continue;
            if (!relative.EndsWith(".java", StringComparison.OrdinalIgnoreCase)) continue;

            string path = Path.GetFullPath(Path.Combine(directory, relative.Replace('/', Path.DirectorySeparatorChar)));
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase) || !File.Exists(path)) continue;
            File.Delete(path);

            // The folder of a package that has no class left.
            string? folder = Path.GetDirectoryName(path);
            while (folder != null && (folder + Path.DirectorySeparatorChar).StartsWith(root, StringComparison.OrdinalIgnoreCase) && folder.Length >= root.Length
                && !Directory.EnumerateFileSystemEntries(folder).Any())
            {
                Directory.Delete(folder);
                folder = Path.GetDirectoryName(folder);
            }
        }
    }

    /// <summary>The head of cs2x/Start.java, which says what the program was written for.</summary>
    private string StartHeader(ProjectInfo project)
    {
        return FileHeader(JavaNames.RuntimeRoot, project.Name + ": the class that starts the program")
            + "/*\n * Platform: " + JavaWriter.SafeComment($"{_platform.FullName} ({_platform.Description})") + ".\n"
            + " * Compiler: " + JavaWriter.SafeComment($"{JavaCompiler.Target.WordOf(_standard)} ({_standard.Description})") + ".\n */\n";
    }

    private string FileHeader(string package, string what)
    {
        var builder = new StringBuilder();
        builder.Append("/* ").Append(JavaWriter.SafeComment(what)).Append(" - generated by CS2X (Java emitter). Do not edit; change the C# source instead. */\n");
        builder.Append("package ").Append(package).Append(";\n\n");
        return builder.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // What a type is in Java
    // ---------------------------------------------------------------------------------------------

    /// <summary>Orders types so that a base class comes before the classes that derive from it. Arrays have no class of their own.</summary>
    private static List<IRType> OrderTypes(IRProgram program)
    {
        var result = new List<IRType>();
        var visited = new HashSet<IRType>();

        void Visit(IRType type)
        {
            if (!visited.Add(type)) return;
            if (type.BaseType != null) Visit(type.BaseType);
            if (type.Kind is not (IRTypeKind.Void or IRTypeKind.Array)) result.Add(type);
        }

        foreach (IRType type in program.Types) Visit(type);
        return result;
    }

    private void AssignNames()
    {
        _names.AddTypes(_types);

        // A class first, then the classes that derive from it: a name is used once in a line of classes.
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.Fields) _names.Field(field);
            foreach (IRField field in type.StaticFields) _names.Field(field);
            foreach (IRMethod method in type.Methods)
            {
                if (!method.IsExtern && method.Kind != IRMethodKind.DelegateInvoke) _names.Method(method);
            }
        }
    }

    /// <summary>
    /// True for a type whose values are not objects of a class the emitter writes: a type the
    /// core library says is a class of Java (object, string, the bases of arrays, delegates and
    /// value types), a primitive and an enum. Its instance methods are static methods in Java
    /// that take the receiver as their first parameter, "$this".
    /// </summary>
    private static bool IsStaticForm(IRType type) => type.NativeName != null || type.Kind is IRTypeKind.Primitive or IRTypeKind.Enum;

    /// <summary>True for a class the emitter writes whose objects are instances of it: its instance methods are Java instance methods.</summary>
    private static bool IsEmittedClass(IRType type) => type.Kind == IRTypeKind.Class && type.NativeName == null;

    /// <summary>True for a type whose instance methods are Java instance methods: a class the emitter writes, and a struct.</summary>
    private static bool IsInstanceForm(IRType type) => IsEmittedClass(type) || type.Kind == IRTypeKind.Struct;

    /// <summary>True for a method that is an instance method in Java.</summary>
    private static bool IsInstanceMethod(IRMethod method) => !method.IsStatic && method.Kind == IRMethodKind.Ordinary && IsInstanceForm(method.DeclaringType);

    private static bool HasBody(IRMethod method) => !method.IsExtern && !method.IsAbstract && method.Body != null;



    private bool IsString(IRType type) => ReferenceEquals(type, _program.StringType);

    /// <summary>The Java type of a variable of a C# type.</summary>
    private string JType(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Void:
                return "void";
            case IRTypeKind.Primitive:
            case IRTypeKind.Enum:
                return JavaName(Kind(type));
            case IRTypeKind.Array:
                return JType(type.ElementType!) + "[]";
            case IRTypeKind.Class:
                return type.NativeName ?? _names.Type(type);
            default:
                return _names.Type(type);
        }
    }

    /// <summary>The class of the runtime that holds a variable of a type that is passed by reference: the variable is its field "v".</summary>
    private static string HolderClass(IRType type)
    {
        return Runtime + "." + Kind(type) switch
        {
            Number.Bool => "RefBoolean",
            Number.I8 or Number.U8 => "RefByte",
            Number.I16 => "RefShort",
            Number.U16 => "RefChar",
            Number.I32 or Number.U32 => "RefInt",
            Number.I64 or Number.U64 => "RefLong",
            Number.F32 => "RefFloat",
            Number.F64 => "RefDouble",
            _ => "RefObject"
        };
    }

    /// <summary>True when the holder of a variable of this type keeps it as a java.lang.Object, so reading it needs a cast.</summary>
    private static bool IsErased(IRType type) => Kind(type) == Number.None;

    /// <summary>
    /// True for a parameter that is a holder object in Java: "ref" and "out" of anything but a
    /// struct. A struct passed by reference is its object, which the callee changes in place,
    /// and "in" of any other type is passed by value: the callee cannot assign it.
    /// </summary>
    private static bool IsHolder(IRParameter parameter) => parameter.RefKind is IRRefKind.Ref or IRRefKind.Out && parameter.Type.Kind != IRTypeKind.Struct;

    private string ParameterType(IRParameter parameter) => IsHolder(parameter) ? HolderClass(parameter.Type) : JType(parameter.Type);

    // ---------------------------------------------------------------------------------------------
    // Static constructors
    //
    // A class of Java has an initializer of its own, which Java runs when the class is first
    // used. It is not what runs a static constructor of C#: Java initializes a base class
    // before a derived one and a struct when its first object is made, and turns an exception
    // into an error of its own. So a static constructor is a method, "$cctor", and "main"
    // calls each of them once, in the order of IRProgram.StaticConstructorOrder, before Main.
    // No code asks whether one has run: a static member is named through its class.
    // ---------------------------------------------------------------------------------------------

    /// <summary>The calls that run every static constructor of the program, in its order.</summary>
    private void WriteStaticConstructors(JavaWriter w)
    {
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Type(type)}.{_names.Method(type.StaticConstructor!)}();");
    }

    // ---------------------------------------------------------------------------------------------
    // Native code: static methods of the Java runtime, and Java text
    // ---------------------------------------------------------------------------------------------

    /// <summary>The native name of an extern method, without the mark that says its result is never null.</summary>
    private static string NativeText(IRMethod method)
    {
        string? name = method.NativeName;
        if (string.IsNullOrEmpty(name))
        {
            throw new JavaEmitException($"'{method.DisplayName}' is extern and has no [CS2X.Native] attribute that says what implements it in Java.");
        }
        return name[0] == '!' ? name.Substring(1) : name;
    }

    /// <summary>True for the qualified name of a static Java method ("cs2x.runtime.Strings.equal"): anything else is Java text with operands in it.</summary>
    private static bool IsQualifiedName(string text)
    {
        if (text.Length == 0 || char.IsAsciiDigit(text[0]) || text[0] == '.' || text[^1] == '.') return false;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_' || c == '.')) return false;
        }
        return true;
    }

    /// <summary>
    /// Expands the Java text of an extern member. "$0", "$1" ... stand for its operands (the
    /// receiver of an instance member first); "$s0" for an operand that is a string where null
    /// counts as the empty string. Every operand is used once and in order, so that the text
    /// evaluates them as a call would.
    /// </summary>
    private static string ExpandNative(string member, string template, int operandCount, Func<int, bool, string> operand)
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
                throw new JavaEmitException($"The Java of '{member}' ('{template}') must use each of its {operandCount} operands once, in order.");
            }
            builder.Append(operand(index, asString));
            next++;
            i = end - 1;
        }
        if (next != operandCount)
        {
            throw new JavaEmitException($"The Java of '{member}' ('{template}') must use each of its {operandCount} operands once, in order.");
        }
        return builder.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // Generated classes: the hooks of the runtime, and main
    // ---------------------------------------------------------------------------------------------

    /// <summary>The method of CS2X.RuntimeHooks with this name, when the build has it.</summary>
    private IRMethod? Hook(string name, int parameters)
    {
        return _program.RuntimeHooks.TryGetValue(name, out IRMethod? hook) && HasBody(hook) && hook.Parameters.Count == parameters ? hook : null;
    }

    /// <summary>
    /// cs2x.runtime.Hooks: what the hand-written runtime asks of the generated program. A failed
    /// check raises the exception of C# through the method of CS2X.RuntimeHooks, which a build
    /// only has with an option whose checks raise that exception.
    /// </summary>
    private string GenerateHooks()
    {
        var w = new JavaWriter();
        w.Open("public final class Hooks");
        w.Comment("True in a debug build (cs2x --debug): an exception records the stack it was made on.");
        w.Line($"public static final boolean DEBUG = {(_options.Debug ? "true" : "false")};");
        w.Line();
        w.Open("private Hooks()");
        w.Close();

        void Failure(string name, string hook, string fallback)
        {
            w.Line();
            w.Open($"public static void {name}()");
            if (Hook(hook, 0) is IRMethod method) w.Line($"{_names.Type(method.DeclaringType)}.{_names.Method(method)}();");
            w.Line($"throw new {fallback}();");
            w.Close();
        }

        Failure("indexOutOfRange", "ThrowIndexOutOfRange", "java.lang.IndexOutOfBoundsException");
        Failure("nullReference", "ThrowNullReference", "java.lang.NullPointerException");
        Failure("invalidCast", "ThrowInvalidCast", "java.lang.ClassCastException");
        Failure("divideByZero", "ThrowDivideByZero", "java.lang.ArithmeticException");
        Failure("overflow", "ThrowOverflow", "java.lang.ArithmeticException");
        GenerateTranslate(w);
        GenerateThreadHooks(w);
        w.Close();
        return FileHeader(Runtime, "The hooks of the runtime") + w;
    }

    /// <summary>cs2x.Start: "main", which calls Main of the program and ends it with its exit code.</summary>
    private string GenerateStart(ProjectInfo project)
    {
        IRMethod entry = _program.EntryPoint!;
        string call = $"{_names.Type(entry.DeclaringType)}.{_names.Method(entry)}({(entry.Parameters.Count == 1 ? "args" : "")})";

        var w = new JavaWriter();
        w.Open("public final class Start");
        w.Open("private Start()");
        w.Close();
        w.Line();
        w.Open("public static void main(java.lang.String[] args)");
        if (Threaded)
        {
            // The program ends when its foreground threads have, and an exception nothing catches ends it from any thread (cs2x.runtime.Threads).
            w.Line($"{Runtime}.Threads.begin();");
            w.Line("int code = 0;");
            w.Open("try");
            WriteStaticConstructors(w);
            w.Line(entry.ReturnType.IsVoid ? call + ";" : $"code = {call};");
            w.Reopen("catch (java.lang.Throwable error)");
            w.Line($"{Runtime}.Threads.unhandled(error);");
            w.Close();
            w.Line($"{Runtime}.Threads.exit(code);");
            w.Close();
            w.Close();
            return StartHeader(project) + w;
        }
        w.Line("int code = 0;");
        w.Open("try");
        bool translates = TranslatesErrors && _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
        if (translates) w.Open("try");
        WriteStaticConstructors(w);
        w.Line(entry.ReturnType.IsVoid ? call + ";" : $"code = {call};");
        if (translates)
        {
            w.Reopen("catch (java.lang.RuntimeException error)");
            w.Line($"throw {Runtime}.Hooks.translate(error);");
            w.Close();
        }
        if (_program.ExceptionType != null && IsEmittedClass(_program.ExceptionType))
        {
            // An error of Java itself (the use of a null reference in a build without null checks) is not caught: the virtual machine reports it.
            w.Reopen($"catch ({_names.Type(_program.ExceptionType)} error)");
            if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Type(hook.DeclaringType)}.{_names.Method(hook)}(error);");
            else w.Line($"{Runtime}.Console.errorWriteLine(\"Unhandled exception.\");");
            w.Line("code = 1;");
        }
        else
        {
            w.Reopen("finally");
        }
        w.Close();
        w.Line($"{Runtime}.Console.flush();");
        w.Line("if (code != 0) java.lang.System.exit(code);");
        w.Close();
        w.Close();
        return StartHeader(project) + w;
    }
}
