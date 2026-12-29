using System.Text;
using CS2X.Core.Projects;
using CS2X.Core.Platforms;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

public sealed class CEmitException : Exception
{
    public CEmitException(string message) : base(message)
    {
    }
}

/// <summary>
/// Lowers IntermediateSyntax to portable C89.
///
/// C89 lowering decisions (see also the comments next to each piece of code):
///
///  * Types. A class is a struct whose first member "base" is its base class struct, so a pointer to
///    an object is also a valid pointer to each of its bases. System.Object, String, Array and
///    Delegate use the layouts of the native runtime (cs2x_object, cs2x_string, ...). Structs are C
///    structs passed by value; enums are typedefs of their underlying integer; an array type T[] is
///    "struct { cs2x_array base; T items[1]; }".
///
///  * Run-time type information and virtual calls. Every type has one constant "T__vt" whose first
///    member is the cs2x_type record, followed by one function pointer per virtual slot. Virtual table
///    structs nest the same way object structs do, so the table of a derived class can be used as
///    the table of its base. An object header is just a pointer to that record.
///
///  * Value types are not objects. A struct, an enum or a primitive has no virtual table and no
///    type record, and a value of one is never on the heap by itself: there is no boxing. Its
///    methods, those it declares with "override" included, are plain functions.
///
///  * Methods are C functions named Type_Method. Instance methods take "self" first: a pointer for
///    classes and structs, the value itself for primitives and enums. An override takes "self" with
///    the type that introduced the virtual slot, so it can be stored in the table without a cast.
///
///  * Evaluation order. C leaves the order of operand evaluation open; C# evaluates left to right.
///    Where the difference could be observed, operands are first copied to temporaries, sequenced
///    with the comma operator. All locals and temporaries are declared at the top of the function.
///
///  * Numbers are those of C, which have the sizes of those of C#, and nothing is written to make
///    one behave like C# (AGENTS.md, "Numbers"). That includes what C leaves undefined: a signed
///    integer that leaves its range (no compiler is passed -fwrapv or the like), a shift by a
///    count outside the width of its type (no mask; a count that is a constant is the count C#
///    uses, which costs nothing) and a left shift of a signed integer into its sign (the shift
///    is written on the type the program has, not on the unsigned one). A program that relies
///    on such a number computes it on the unsigned type, "(int)((uint)hash * 31 + c)", which is
///    written as unsigned C arithmetic. Measured, best of 9 to 15 runs, before and after: loops
///    of sums, products, indexes and a hash took the same time without -fwrapv (GCC 16.2: 82/82,
///    28/28, 39/39 and 81/82 ms, Clang 22.1: 81/83, 21/21, 28/29 and 64/66 ms); a loop of
///    rotations and bit tests by a count that is no constant took 112/123 ms with GCC, which
///    recognised a rotation by the mask, 93/91 ms with Clang and 212/135 ms with Visual C++
///    14.52.
///
///  * Run-time checks. Performance comes first: by default nothing is checked in order to raise a
///    C# exception. A reference is used as a C pointer, an element is addressed as "a->items[i]",
///    a cast to a class is a C cast and integer division is the C operator; what a check would
///    have caught is undefined behaviour, as in C. CEmitterOptions turns groups of checks on
///    (CS2X_NOT_NULL, CS2X_INDEX, cs2x_cast, cs2x_int32_divide, ...), and the native runtime is
///    compiled with the same choice through the CS2X_*_CHECKS macros.
///
///  * 64-bit literals are built with CS2X_INT64(high, low) because C89 has no 64-bit literal suffix.
///
///  * Exceptions use setjmp/longjmp frames (cs2x_try_frame). So that the locals of a method that
///    contains a try statement survive the jump, the scalars are declared volatile, and the
///    structs and what the method takes the address of are kept in memory the try frame points
///    to, without volatile (CEmitter.Kept.cs).
///
///  * A using statement is no try statement: it pushes a frame without a jmp_buf that names the
///    Dispose call, and cs2x_throw makes that call on its way to the try statement it jumps to
///    (see "using" in CEmitter.Methods.cs). It costs no setjmp and no volatile locals.
///
///  * Static constructors run when the program starts: main calls each of them once, in the
///    order of IRProgram.StaticConstructorOrder, before Main. No code asks whether one has run,
///    so a static field is a plain C global and a static method a plain C function.
///
///  * Only C comments of the /* */ form are produced.
///
///  * Output files. Single-file output puts the runtime headers, the generated program and the
///    runtime sources into one translation unit and gives everything generated internal linkage
///    ("static"). Multi-file output writes one header with every declaration of the program, one
///    .c file per top-level C# type (its generic instances, nested types, closures and arrays go
///    with it), a "_main.c" with the string literals, the runtime hooks and main, and copies of
///    the native runtime files. There the generated functions and data have external linkage.
/// </summary>
public sealed partial class CEmitter
{
    private readonly IRProgram _program;
    private readonly CEmitterOptions _options;
    private readonly CPlatformSettings _settings;
    private readonly CNames _names = new();
    private readonly List<IRType> _types;
    private readonly Dictionary<IRMethod, Scope> _scopes = new();
    private readonly Dictionary<IRMethod, string> _slotNames = new();
    private readonly Dictionary<string, string> _stringLiterals = new(StringComparer.Ordinal);
    private readonly CWriter _literals = new();
    private readonly List<(string Name, int Size)> _literalObjects = new();
    private readonly List<string> _deferredStaticInitializers = new();

    /// <summary>Storage class of generated functions and data: "static " in a single file, nothing when they are shared between files.</summary>
    private readonly string _linkage;

    private CEmitter(IRProgram program, CEmitterOptions options, ProjectInfo project)
    {
        _program = program;
        _runtimeSwitchesStacks = project.GetBuildOrder().Any(dependency => dependency.NativeFeatures.ContainsKey(ThreadStacksFeature));
        options.ApplyNoSimd();
        options.ApplySimdLevel();
        _options = options;
        _settings = CPlatformSettings.For(options.Platform ?? PlatformCatalog.Host());
        if (string.Equals(options.GarbageCollector, BoehmCollector, StringComparison.OrdinalIgnoreCase) && !PlatformCatalog.AllowsBoehm(_settings.Platform))
        {
            throw new CEmitException(
                $"BoehmGC (--gc boehm) is not allowed for platform '{_settings.Platform.FullName}': BoehmGC is only for {PlatformCatalog.BoehmPlatforms}. " +
                "Build the program with PortableGC, which is the default.");
        }
        if (options.CollectorMinimumAllocation is { } minimumAllocation)
        {
            if (!string.Equals(options.GarbageCollector, PortableCollector, StringComparison.OrdinalIgnoreCase))
            {
                throw new CEmitException(
                    "The least allocation between two collections (--gc-min-allocation) is a setting of PortableGC, and the program is built with " +
                    $"'{options.GarbageCollector}', which decides by its own rule when to collect. Build the program without the option, or with PortableGC, which is the default.");
            }
            if (minimumAllocation < MinimumAllocationLeast || minimumAllocation > MinimumAllocationMost)
            {
                throw new CEmitException(
                    $"The least allocation between two collections (--gc-min-allocation) is from {MinimumAllocationLeast / 1024} KB to {MinimumAllocationMost / 1024} KB, " +
                    $"and {minimumAllocation} bytes is outside that range.");
            }
        }
        if (options.ThreadEmulation != CThreadEmulation.None && !_settings.AllowsThreadEmulation)
        {
            NativePlatform? embedded = _settings.Platform is NativePlatform native ? PlatformCatalog.EmbeddedLike(native) : null;
            bool macOS = _settings.Platform is NativePlatform { OperatingSystem: OperatingSystemFamily.MacOS };
            throw new CEmitException(
                $"Thread emulation (--thread-emulation) is not available for platform '{_settings.Platform.FullName}': " +
                (macOS ? "macOS" : "a standard Linux") + " has threads of its own, and a program for it always uses them. Build the program without the option" +
                (embedded != null ? $", or for an embedded Linux (--platform {embedded.Name}), where the option is allowed." : "."));
        }
        if (SimdProblem(options, _settings.Platform) is string simdProblem) throw new CEmitException(simdProblem);
        _types = OrderTypes(program);
        _linkage = options.OutputMode == COutputMode.MultipleFiles ? "" : "static ";
        _hostThreads = HostThreads(program, options);
        _threadModel = SelectThreadModel();
        _threaded = program.CanStartThreads || _hostThreads;
        _shadow = SelectShadowStack();
        // A ref local is a pointer to its storage. With a shadow stack the collector only sees what
        // the frame holds, and a function with a try statement keeps its locals in a safe form
        // (CEmitter.Kept.cs): there the storage is found again at each use instead (IRRefLocal).
        IRRefLocal.UseLowered(program, refLocal => _shadow || refLocal.Method.HasTry);
        FindAccessesMadeOnce(program);
        _threadStatics = _threaded
            ? _types.SelectMany(type => type.StaticFields).Where(field => field.IsThreadStatic).ToList()
            : new List<IRField>();
        if (options.Library != null) ReserveExportedNames();
    }

    /// <summary>Writes the C program for <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static CEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, CEmitterOptions? options = null)
    {
        options ??= new CEmitterOptions();
        if (program.EntryPoint == null) throw new CEmitException("The program has no entry point.");
        if (program.ObjectType == null || program.StringType == null) throw new CEmitException("The program has no core library (System.Object and System.String are required).");

        IRWrittenOrder.UseLowered(program, NeedsWrittenOrder);
        IRAccessorWrite.UseLowered(program, NeedsSeparatedParts);
        // A second thread is one the program starts, or a thread of the host of a library (CEmitter.Library.cs).
        bool threads = program.CanStartThreads || HostThreads(program, options);
        IRNullTest.UseLowered(program, test => NeedsOneRead(test, threads));
        IRDeconstruction.UseLowered(program, NeedsSeparatedTargets);
        IRAssignedValue.UseLowered(program, value => NeedsWrittenValue(value, threads));

        // A program without try and catch (the Micro runtime): every try, using and lock statement
        // is plain statements before anything reads the method bodies, so no function has a frame.
        // C keeps "goto" and "switch" as they are, so nothing else has to be chosen first.
        if (options.NoTryCatch) IRWithoutCatch.UseLowered(program, _ => true);

        // A program whose core library frees objects by hand (the Micro runtime) has the objects
        // nothing owns freed after the expression they stand in. Every other program is unchanged.
        IRTemporaryObjects.Free(program);

        // Every other compound assignment, "++" and "--" (IRCompoundWrite) keeps the direct form:
        // C has the operators, and they find the place once.
        var emitter = new CEmitter(program, options, project);
        return emitter.Write(project, outputDirectory);
    }

    /// <summary>
    /// The choice, for one call, between the two forms of a call whose arguments are written in
    /// another order than the parameters (<see cref="IRWrittenOrder"/>); <see cref="Emit"/> asks
    /// it for every such call before anything reads the method bodies. The C this
    /// emitter writes evaluates the receiver of a call and then its arguments in parameter order
    /// (what C leaves open between the arguments of a call is settled in Operands, CEmitter.Expressions.cs).
    /// So the direct form is what C# does unless the program can tell parameter order from
    /// written order, and only a call where it can needs the lowered form, whose locals hold what
    /// the arguments written too early evaluate. Every other call keeps the direct form: the same
    /// C as for arguments written in parameter order, with no local added.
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
    /// write keeps the direct form: the same C as it wrote before there were two forms, with no local added.
    /// </summary>
    private static bool NeedsSeparatedParts(IRAccessorWrite write) => write.OrderCanBeObserved;

    /// <summary>
    /// The choice of this emitter for a value that is tested for null and then used (<c>??</c>,
    /// <c>?.</c>, <c>?[]</c>, <c>??=</c>) and that another thread can reach, which
    /// IntermediateSyntax offers in two forms (<see cref="IRNullTest"/>). The direct form reads the
    /// field or the array element where it is, for the test and again for the use, and nothing is
    /// evaluated between the two reads. Only another thread can change
    /// the value between them, so this emitter takes the lowered form, which reads the value once
    /// into a local, in a program that can have a second thread (one it starts, or a thread of
    /// the host of a library), and nowhere else: a program with one thread keeps the direct form,
    /// the same C as before for <c>??</c>, with no local added.
    /// </summary>
    private static bool NeedsOneRead(IRNullTest test, bool threads) => threads;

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
    /// that was written, or for "place++" the one the new value was made from, and the place is
    /// read once. In C the value of "place = v", "place += v" and "++place" is the value of the
    /// place after the write, and a compiler may read the place again to get it, or read it once
    /// for the value of "place++" and once more for what it stores (Visual C++ 14.16 without /Og
    /// does both), which only another thread can tell from the value C# gives. So this emitter
    /// takes the lowered form, which reads the place once and whose value comes from a local or
    /// from the constant or variable that was written, in a program that can have a second thread
    /// (one it starts, or a thread of the host of a library), and
    /// nowhere else: a program with one thread keeps the direct form, the same C as before, with
    /// no local added. The read and the write of a lowered compound assignment, "++" or "--" are
    /// then accesses a compiler has to make once each (CS2X_READ_ONCE and CS2X_WRITE_ONCE: see
    /// Load and Store in CEmitter.Expressions.cs), because an optimizing compiler otherwise
    /// makes one instruction of the two and reads the place again all the same.
    /// </summary>
    private static bool NeedsWrittenValue(IRAssignedValue value, bool threads) => threads;

    // ---------------------------------------------------------------------------------------------
    // Output files
    // ---------------------------------------------------------------------------------------------

    private CEmitResult Write(ProjectInfo project, string outputDirectory)
    {
        var headers = new List<string>();
        var sources = new List<string>();
        string? collector = null;
        foreach (ProjectInfo dependency in project.GetBuildOrder())
        {
            headers.AddRange(dependency.NativeHeaders);
            sources.AddRange(dependency.NativeSources);
            if (dependency.NativeGCSources.TryGetValue(_options.GarbageCollector, out string? adapter)) collector = adapter;
        }

        if (collector == null)
        {
            throw new CEmitException($"No native adapter for garbage collector '{_options.GarbageCollector}' was found. A referenced core library must provide a CS2XNativeGC item for it.");
        }

        // The thread runtime is only part of a program that uses it; see CEmitter.Threads.cs.
        var collectorSources = new List<string> { collector };
        if (Portable) AddNativeFeature(project, GcPortableFeature, headers, sources, collectorSources);
        CheckNativeLayouts();
        if (_threadModel != CThreadModel.None) AddNativeFeature(project, ThreadsFeature, headers, sources, collectorSources);
        if (_threadModel is CThreadModel.Nested or CThreadModel.Stackful) AddNativeFeature(project, ThreadEmulationFeature, headers, sources, collectorSources);
        if (_threadModel == CThreadModel.Stackful) AddNativeFeature(project, ThreadStacksFeature, headers, sources, collectorSources);
        if (_threadModel == CThreadModel.Native) AddNativeFeature(project, ThreadsNativeFeature, headers, sources, collectorSources);
        if (_options.Library != null) AddNativeFeature(project, LibraryFeature, headers, sources, collectorSources);
        foreach (string feature in TypeFeatures()) AddNativeFeature(project, feature, headers, sources, collectorSources);

        // Parts of the collector's files, not files of their own.
        if (_shadow) _nativeFeatures.Add(ShadowStackFeature);
        if (CooperativeThreads) _nativeFeatures.Add(CooperativeThreadsFeature);
        if (_hostThreads) _nativeFeatures.Add(HostThreadsFeature);

        foreach (string file in headers.Concat(sources).Concat(collectorSources))
        {
            if (!File.Exists(file)) throw new CEmitException($"Native runtime file '{file}' does not exist.");
        }

        string programName = CNames.Sanitize(project.Name);
        string define = "CS2X_GC_" + CNames.Sanitize(_options.GarbageCollector).ToUpperInvariant();
        var result = new CEmitResult(Path.GetFullPath(outputDirectory), programName, _options.GarbageCollector, _settings);
        result.Defines.Add(define);

        // The enabled build-wide options are also visible to C code as macros, so the native runtime
        // follows them (see "Build options" in cs2x_runtime.h). A default build defines none.
        foreach (KeyValuePair<string, bool> symbol in BuildSymbols(_options))
        {
            if (symbol.Value) result.Defines.Add(symbol.Key);
        }
        if (_shadow) result.Defines.Add(ShadowStackDefine);
        if (CooperativeThreads) result.Defines.Add(CooperativeThreadsDefine);
        if (Portable && _options.CollectorMinimumAllocation is { } minimumAllocation)
        {
            result.Defines.Add(MinimumAllocationDefine + "=" + minimumAllocation.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        if (Portable && _options.CollectorStress > 0) result.Defines.Add("CS2X_GC_STRESS=" + _options.CollectorStress.ToString(System.Globalization.CultureInfo.InvariantCulture));
        AddThreadSettings(result);
        AddSimdSettings(result);
        AddLibrarySettings(result);
        Directory.CreateDirectory(result.OutputDirectory);

        AssignNames();
        sources.AddRange(collectorSources);

        if (_options.OutputMode == COutputMode.MultipleFiles) WriteMultipleFiles(project, result, headers, sources);
        else WriteSingleFile(project, result, headers, sources);
        if (_options.Library != null) WriteLibraryHeader(result, headers);

        UpdateManifest(result);
        return result;
    }

    /// <summary>The attribute of the core library that names the native feature a type needs: [CS2X.NativeFeature("name")].</summary>
    private const string NativeFeatureAttribute = "CS2X.NativeFeature";

    /// <summary>
    /// The native features the types of the program name ([CS2X.NativeFeature] on a type of the
    /// core library), each once, in the order the types are in. A type is only in the program
    /// when the program reaches it, so the native files of such a feature are part of the
    /// programs that use the type and of no other.
    /// </summary>
    private List<string> TypeFeatures()
    {
        var features = new List<string>();
        foreach (IRType type in _types)
        {
            foreach (IRAttribute attribute in type.Attributes)
            {
                if (attribute.Is(NativeFeatureAttribute) && attribute.Arguments.Count == 1 && attribute.Arguments[0] is string name
                    && !features.Contains(name, StringComparer.OrdinalIgnoreCase))
                {
                    features.Add(name);
                }
            }
        }
        return features;
    }

    // Each is defined for every translation unit when the program is built with the option of that name.
    public const string NullChecksDefine = "CS2X_NULL_CHECKS";
    public const string BoundsChecksDefine = "CS2X_BOUNDS_CHECKS";
    public const string CastChecksDefine = "CS2X_CAST_CHECKS";
    public const string ArithmeticChecksDefine = "CS2X_ARITHMETIC_CHECKS";
    public const string ArgumentChecksDefine = "CS2X_ARGUMENT_CHECKS";
    public const string StackNullingDefine = "CS2X_STACK_NULLING";

    /// <summary>
    /// Defined when the generic collections of the program have the memory layout
    /// (CCollectionLayout.Memory), by "--collections memory" or because the platform decides so.
    /// The core library has each layout of a collection in a file of its own and compiles one.
    /// </summary>
    public const string CollectionsMemoryDefine = "CS2X_COLLECTIONS_MEMORY";

    /// <summary>
    /// The layout the generic collections of a build have: the one the options ask for, or
    /// else the one the platform decides (CPlatformSettings.Collections).
    /// </summary>
    public static CCollectionLayout CollectionLayout(CEmitterOptions? options)
    {
        if (options?.Collections is CCollectionLayout asked) return asked;
        Platform platform = options?.Platform ?? PlatformCatalog.Host();
        return CPlatformSettings.Supports(platform) ? CPlatformSettings.For(platform).Collections : CCollectionLayout.Speed;
    }

    /// <summary>
    /// The build-wide options as symbols, each on or off. The same names reach C# source as
    /// conditional compilation symbols (through the front end, for every project) and C source as
    /// macros, so code on either side that only serves an option is left out of a build without it.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(CEmitterOptions? options)
    {
        options ??= new CEmitterOptions();
        return new Dictionary<string, bool>
        {
            [NullChecksDefine] = options.NullChecks,
            [BoundsChecksDefine] = options.BoundsChecks,
            [CastChecksDefine] = options.CastChecks,
            [ArithmeticChecksDefine] = options.ArithmeticChecks,
            [ArgumentChecksDefine] = options.ArgumentChecks,
            [StackNullingDefine] = options.StackNulling,
            [CollectionsMemoryDefine] = CollectionLayout(options) == CCollectionLayout.Memory
        };
    }

    /// <summary>
    /// Defines the symbols every translation unit of the program needs, unless the compiler command
    /// line already did. CBuilder passes the same symbols with -D, which is what reaches the native
    /// runtime files of multi-file output. The macros of the platform come first (for Windows, the
    /// oldest system the program must run on); they must be defined before any system header is read.
    /// </summary>
    private static string DefineBlock(CEmitResult result)
    {
        var builder = new StringBuilder();
        foreach (string define in result.PlatformSettings.Defines)
        {
            int equals = define.IndexOf('=');
            builder.Append("#ifndef ").Append(define, 0, equals).Append('\n');
            builder.Append("#define ").Append(define, 0, equals).Append(' ').Append(define, equals + 1, define.Length - equals - 1).Append('\n');
            builder.Append("#endif\n");
        }
        foreach (string define in result.Defines)
        {
            // "NAME" or "NAME=value", as on a compiler command line.
            int equals = define.IndexOf('=');
            string name = equals < 0 ? define : define.Substring(0, equals);
            string value = equals < 0 ? "1" : define.Substring(equals + 1);
            builder.Append("#ifndef ").Append(name).Append('\n');
            builder.Append("#define ").Append(name).Append(' ').Append(value).Append('\n');
            builder.Append("#endif\n");
        }
        return builder.Append('\n').ToString();
    }

    private void WriteSingleFile(ProjectInfo project, CEmitResult result, List<string> headers, List<string> sources)
    {
        // Bodies first: emitting them discovers the string literals and deferred initializers that
        // the data section needs.
        string code = GenerateCode();
        string data = GenerateData();
        string startup = GenerateStartup();
        string declarations = GenerateDeclarations();

        var headerNames = new HashSet<string>(headers.Select(Path.GetFileName)!, StringComparer.OrdinalIgnoreCase);
        var output = new StringBuilder();
        output.Append(FileComment(project,
            "This single file holds the whole program: the native runtime declarations, the generated",
            "code and the native runtime itself. Do not edit; change the C# source instead."));
        output.Append(DefineBlock(result));

        // The one translation unit also holds the native runtime; its header defines its small
        // functions here when the compiler is in C89 mode (see "Small functions" in cs2x_runtime.h).
        output.Append("#define CS2X_SINGLE_FILE 1\n\n");

        foreach (string header in headers)
        {
            output.Append(Banner("Native runtime: " + Path.GetFileName(header)));
            output.Append(ReadNative(header, headerNames));
            output.Append('\n');
        }

        output.Append(Banner("Types"));
        output.Append(declarations);
        output.Append(Banner("Data"));
        output.Append(data);
        output.Append(Banner("Code"));
        output.Append(code);
        output.Append(Banner("Startup"));
        output.Append(startup);

        foreach (string source in sources)
        {
            output.Append(Banner("Native runtime: " + Path.GetFileName(source)));
            output.Append(ReadNative(source, headerNames));
            output.Append('\n');
        }

        string path = Path.Combine(result.OutputDirectory, result.ProgramName + ".c");
        File.WriteAllText(path, output.ToString(), new UTF8Encoding(false));
        result.SourceFiles.Add(path);
    }

    private string FileComment(ProjectInfo project, params string[] lines)
    {
        var builder = new StringBuilder();
        builder.Append("/*\n");
        builder.Append(" * ").Append(CWriter.SafeComment(project.Name)).Append(" - generated by CS2X (C emitter, ").Append(CWriter.SafeComment(_options.GarbageCollector)).Append(" garbage collector).\n");
        builder.Append(" * Platform: ").Append(CWriter.SafeComment(_settings.Platform.FullName + " (" + _settings.Platform.Description + ")")).Append(". ");
        builder.Append(_settings.Standard == CStandard.C89
            ? "This is C89."
            : $"This is C89; a compiler in C{(int)_settings.Standard % 100:00} mode or later also gets what cs2x_runtime.h has for it.").Append('\n');
        foreach (string line in lines) builder.Append((" * " + CWriter.SafeComment(line)).TrimEnd()).Append('\n');

        // Only the options that were turned on are named, so default output is not cluttered.
        var options = new List<string>();
        if (_options.NullChecks) options.Add("null checks");
        if (_options.BoundsChecks) options.Add("bounds checks");
        if (_options.CastChecks) options.Add("cast checks");
        if (_options.ArithmeticChecks) options.Add("arithmetic checks");
        if (_options.ArgumentChecks) options.Add("argument checks");
        if (_options.StackNulling) options.Add("stack nulling");
        if (CollectionLayout(_options) == CCollectionLayout.Memory) options.Add("collections that favor memory");
        options.AddRange(SimdComment());
        if (_shadow) options.Add("a shadow stack");
        if (options.Count > 0) builder.Append(" * Built with: ").Append(string.Join(", ", options)).Append(".\n");
        if (ThreadComment() is { } threads) builder.Append(" * ").Append(threads).Append('\n');
        if (LibraryComment() is { } library) builder.Append(" * ").Append(library).Append('\n');
        builder.Append(" */\n");
        return builder.ToString();
    }

    private static string Banner(string title)
    {
        return "/* ==== " + CWriter.SafeComment(title) + " " + new string('=', Math.Max(4, 86 - title.Length)) + " */\n\n";
    }

    private const string FeatureMark = "/* cs2x-feature";

    /// <summary>The native features of the core libraries the program has (AddNativeFeature).</summary>
    private readonly HashSet<string> _nativeFeatures = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// A native file that every program gets may have a part that only programs with a native
    /// feature need: real threads make the frame chain of cs2x_runtime.h a thread-local variable.
    /// Such a part is written as
    ///
    ///     #if defined(CS2X_...) /* cs2x-feature: name */
    ///     ...for programs with the feature...
    ///     #else /* cs2x-feature */
    ///     ...for every other program...
    ///     #endif /* cs2x-feature */
    ///
    /// which is ordinary C, so the file can be compiled as it is. A program with the feature
    /// gets it that way. A program without gets the other part alone, without the three marked
    /// lines: nothing in its C tells that the feature exists, and adding a feature to the runtime
    /// leaves the C of every program that does not use it exactly as it was.
    ///
    /// A part may name several features, separated by commas. It is for the programs that have
    /// all of them. A part may also be without the "#else" line and what follows it, when the
    /// other programs get nothing in its place.
    ///
    /// Returns the text of the file for this program, or null when that is the file as it is.
    /// </summary>
    private string? WithoutFeatureParts(string path)
    {
        string text = File.ReadAllText(path);
        if (!text.Contains(FeatureMark, StringComparison.Ordinal)) return null;

        // Lines keep their own ends (a "\r" before the "\n" that is split at), so what is kept is kept byte for byte.
        var kept = new List<string>();
        bool changed = false;
        string? dropping = null;   // the feature whose part is being left out
        bool keepingOther = false; // in the part for programs without that feature
        bool inActive = false;     // in the parts of a feature the program has: all of it stays
        string[] lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            int mark = line.IndexOf(FeatureMark, StringComparison.Ordinal);
            if (mark < 0)
            {
                if (dropping == null || keepingOther) kept.Add(line);
                continue;
            }

            string directive = line.TrimStart();
            string rest = line.Substring(mark + FeatureMark.Length).Trim();
            bool outside = dropping == null && !inActive;
            if (rest.StartsWith(":", StringComparison.Ordinal) && rest.EndsWith("*/", StringComparison.Ordinal) && directive.StartsWith("#if", StringComparison.Ordinal) && outside)
            {
                string names = rest.Substring(1, rest.Length - 3).Trim();
                if (names.Split(',').All(name => _nativeFeatures.Contains(name.Trim()))) inActive = true;
                else dropping = names;
            }
            else if (directive.StartsWith("#else", StringComparison.Ordinal) && dropping != null && !keepingOther) keepingOther = true;
            else if (directive.StartsWith("#endif", StringComparison.Ordinal) && dropping != null)
            {
                dropping = null;
                keepingOther = false;
            }
            else if (directive.StartsWith("#endif", StringComparison.Ordinal) && inActive)
            {
                inActive = false;
                kept.Add(line);
                continue;
            }
            else if (!(inActive && directive.StartsWith("#else", StringComparison.Ordinal)))
            {
                throw new CEmitException($"Native runtime file '{path}', line {i + 1}: the '{FeatureMark} */' lines of a part for a feature must be '#if ... {FeatureMark}: name */', '#else {FeatureMark} */' (which may be left out) and '#endif {FeatureMark} */', in that order.");
            }

            if (inActive) kept.Add(line);
            else changed = true;
        }
        if (dropping != null || inActive) throw new CEmitException($"Native runtime file '{path}': a part for a feature ('{FeatureMark}') does not end.");
        return changed ? string.Join("\n", kept) : null;
    }

    /// <summary>Writes a native file next to the generated ones: a copy, or the file without the parts for features the program does not have.</summary>
    private void CopyNative(string file, string destination)
    {
        string? text = WithoutFeatureParts(file);
        if (text == null) File.Copy(file, destination, overwrite: true);
        else File.WriteAllText(destination, text, new UTF8Encoding(false));
    }

    /// <summary>Reads a native file, dropping the #include lines of headers that are already inlined and the parts for features the program does not have.</summary>
    private string ReadNative(string path, HashSet<string> inlinedHeaders)
    {
        var builder = new StringBuilder();
        using var reader = new StringReader(WithoutFeatureParts(path) ?? File.ReadAllText(path));
        for (string? line = reader.ReadLine(); line != null; line = reader.ReadLine())
        {
            string trimmed = line.TrimStart();
            if (trimmed.StartsWith("#", StringComparison.Ordinal))
            {
                string directive = trimmed.Substring(1).TrimStart();
                if (directive.StartsWith("include", StringComparison.Ordinal))
                {
                    int open = directive.IndexOf('"');
                    int close = open >= 0 ? directive.IndexOf('"', open + 1) : -1;
                    if (close > open && inlinedHeaders.Contains(Path.GetFileName(directive.Substring(open + 1, close - open - 1))))
                    {
                        continue;
                    }
                }
            }
            builder.Append(line.TrimEnd()).Append('\n');
        }
        return builder.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // Types
    // ---------------------------------------------------------------------------------------------

    /// <summary>Orders types so that everything a type's layout or virtual table needs comes first.</summary>
    private static List<IRType> OrderTypes(IRProgram program)
    {
        var result = new List<IRType>();
        var visited = new HashSet<IRType>();

        void Visit(IRType type)
        {
            if (!visited.Add(type)) return;
            if (type.BaseType != null) Visit(type.BaseType);
            if (type.ElementType is { Kind: IRTypeKind.Struct } element) Visit(element);
            foreach (IRField field in type.Fields)
            {
                if (field.Type.Kind == IRTypeKind.Struct) Visit(field.Type);
            }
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

    private static bool IsStaticClass(IRType type) => type.Kind == IRTypeKind.Class && type.IsStatic;

    /// <summary>True for types that own a virtual table struct (arrays share System.Array's).</summary>
    private static bool HasVTableStruct(IRType type)
    {
        // A value type is not an object: it has no virtual table and no type information.
        return type.Kind is IRTypeKind.Class or IRTypeKind.Delegate && !IsStaticClass(type);
    }

    private static bool HasTypeInfo(IRType type) => HasVTableStruct(type) || type.Kind == IRTypeKind.Array;

    private static string PrimitiveName(IRPrimitive primitive)
    {
        return primitive switch
        {
            IRPrimitive.Boolean => "cs2x_bool",
            IRPrimitive.Char => "cs2x_char",
            IRPrimitive.SByte => "cs2x_int8",
            IRPrimitive.Byte => "cs2x_uint8",
            IRPrimitive.Int16 => "cs2x_int16",
            IRPrimitive.UInt16 => "cs2x_uint16",
            IRPrimitive.Int32 => "cs2x_int32",
            IRPrimitive.UInt32 => "cs2x_uint32",
            IRPrimitive.Int64 => "cs2x_int64",
            IRPrimitive.UInt64 => "cs2x_uint64",
            IRPrimitive.Single => "cs2x_single",
            IRPrimitive.Double => "cs2x_double",
            IRPrimitive.IntPtr => "cs2x_intptr",
            IRPrimitive.UIntPtr => "cs2x_uintptr",
            _ => "int"
        };
    }

    /// <summary>The C type of a value of an IR type: reference types are pointers.</summary>
    private string CType(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Void:
                return "void";
            case IRTypeKind.Primitive:
                return PrimitiveName(type.Primitive);
            case IRTypeKind.Enum:
                return _names.Type(type);
            case IRTypeKind.Struct:
                return CStruct(type);
            default:
                return CStruct(type) + "*";
        }
    }

    /// <summary>
    /// The C type (typedef name) that lays out instances of a class or values of a struct: the
    /// one the emitter writes for the type, or the one of the native runtime where the type has
    /// a native layout ([CS2X.Native] on the type). The native runtime owns such a type whole:
    /// generated code declares, copies and passes its values, takes their addresses and zeroes
    /// them with "{0}", and reads only the members the C# type declares as fields.
    /// </summary>
    private string CStruct(IRType type) => type.NativeName ?? _names.Type(type);

    /// <summary>
    /// The C type native runtime functions use for a value: the nearest native layout for reference
    /// types (cs2x_array* for any array, cs2x_object* for ordinary classes).
    /// </summary>
    private string NativeCType(IRType type)
    {
        if (!type.IsReferenceType) return CType(type);
        for (IRType? current = type; current != null; current = current.BaseType)
        {
            if (current.NativeName != null) return current.NativeName + "*";
        }
        return "cs2x_object*";
    }

    private string TypeInfo(IRType type) => "((const cs2x_type*)&" + _names.VTableInstance(type) + ")";

    private static IRType VTableOwner(IRType type) => type.Kind == IRTypeKind.Array && type.BaseType != null ? type.BaseType : type;

    private static bool IsAtomic(IRType type)
    {
        if (type.IsValueType) return !type.ContainsReferences;
        if (type.Kind == IRTypeKind.Array) return !type.ElementType!.ContainsReferences;
        if (type.Kind == IRTypeKind.Delegate) return false;

        for (IRType? current = type; current != null; current = current.BaseType)
        {
            // A native layout other than the bare object header may hold references.
            if (current.NativeName != null && current.BaseType != null) return false;
            foreach (IRField field in current.Fields)
            {
                if (field.Type.ContainsReferences) return false;
            }
        }
        return true;
    }

    private static string CString(string text)
    {
        var builder = new StringBuilder("\"");
        foreach (char c in text)
        {
            if (c == '"' || c == '\\') builder.Append('\\').Append(c);
            else if (c == '?') builder.Append("\\?"); // no accidental trigraphs
            else if (c >= ' ' && c <= '~') builder.Append(c);
            else builder.Append('?');
        }
        return builder.Append('"').ToString();
    }

    private string GenerateDeclarations()
    {
        var w = new CWriter();

        w.Comment("Type names");
        foreach (IRType type in _types)
        {
            switch (type.Kind)
            {
                case IRTypeKind.Enum:
                    w.Line($"typedef {CType(type.EnumUnderlyingType!)} {_names.Type(type)};");
                    break;
                case IRTypeKind.Struct:
                    if (type.NativeName == null) w.Line($"typedef struct {_names.Type(type)} {_names.Type(type)};");
                    break;
                case IRTypeKind.Class:
                case IRTypeKind.Delegate:
                case IRTypeKind.Array:
                    if (type.NativeName == null && !IsStaticClass(type)) w.Line($"typedef struct {_names.Type(type)} {_names.Type(type)};");
                    break;
            }
        }
        w.Line();

        w.Comment("Type layouts");
        foreach (IRType type in _types)
        {
            switch (type.Kind)
            {
                case IRTypeKind.Struct:
                    if (type.NativeName != null) break;
                    w.Comment(type.FullName);
                    w.Line($"struct {_names.Type(type)}");
                    w.Open();
                    foreach (IRField field in type.Fields) w.Line($"{FieldCType(field)} {_names.Field(field)};");
                    if (type.Fields.Count == 0) w.Line("char cs2x_unused; /* C89 has no empty structs */");
                    w.Close(";");
                    w.Line();
                    break;

                case IRTypeKind.Class:
                case IRTypeKind.Delegate:
                    if (type.NativeName != null || IsStaticClass(type)) break;
                    w.Comment(type.FullName);
                    w.Line($"struct {_names.Type(type)}");
                    w.Open();
                    w.Line($"{BaseStruct(type)} base;");
                    foreach (IRField field in type.Fields) w.Line($"{FieldCType(field)} {_names.Field(field)};");
                    w.Close(";");
                    w.Line();
                    break;

                case IRTypeKind.Array:
                    if (type.NativeName != null) break;
                    w.Comment(type.FullName);
                    w.Line($"struct {_names.Type(type)}");
                    w.Open();
                    w.Line($"{BaseStruct(type)} base;");
                    w.Line($"{CType(type.ElementType!)} items[1];");
                    w.Close(";");
                    w.Line();
                    break;
            }
        }


        w.Comment("Virtual tables");
        foreach (IRType type in _types)
        {
            if (!HasVTableStruct(type)) continue;
            w.Line($"struct {_names.VTableStruct(type)}");
            w.Open();
            if (type.BaseType != null && HasVTableStruct(type.BaseType)) w.Line($"struct {_names.VTableStruct(type.BaseType)} base;");
            else w.Line("cs2x_type type;");
            for (int slot = InheritedSlotCount(type); slot < type.VirtualTable.Count; slot++)
            {
                IRMethod method = type.VirtualTable[slot].SlotMethod ?? type.VirtualTable[slot];
                w.Line($"{CType(method.ReturnType)} (*{SlotName(method)})({ParameterList(method, withNames: true)});");
            }
            w.Close(";");
            w.Line();
        }

        WriteThreadStaticsStruct(w);

        w.Comment("Functions");
        foreach (IRType type in _types)
        {
            foreach (IRMethod method in type.Methods)
            {
                if (HasBody(method) || method.Kind == IRMethodKind.DelegateInvoke) w.Line(Signature(method) + ";");
            }
        }
        foreach ((_, _, string name) in _disposerOrder) w.Line(DisposerSignature(name) + ";");
        w.Line();
        return w.ToString();
    }

    private string BaseStruct(IRType type) => type.BaseType != null ? CStruct(type.BaseType) : "cs2x_object";

    private static int InheritedSlotCount(IRType type) => type.BaseType?.VirtualTable.Count ?? 0;

    private static bool HasBody(IRMethod method) => !method.IsExtern && !method.IsAbstract && method.Body != null;


    /// <summary>The member name of a virtual slot inside the table struct of the type that introduced it.</summary>
    private string SlotName(IRMethod slotMethod)
    {
        if (_slotNames.TryGetValue(slotMethod, out string? name)) return name;

        IRType owner = slotMethod.SlotDeclaringType ?? slotMethod.DeclaringType;
        var taken = new HashSet<string>(StringComparer.Ordinal);
        for (int slot = InheritedSlotCount(owner); slot < owner.VirtualTable.Count; slot++)
        {
            IRMethod method = owner.VirtualTable[slot].SlotMethod ?? owner.VirtualTable[slot];
            string candidate = CNames.Local(method.Name);
            string unique = candidate;
            int counter = 2;
            while (!taken.Add(unique)) unique = candidate + "_" + counter++;
            _slotNames[method] = unique;
        }

        return _slotNames.TryGetValue(slotMethod, out name) ? name : CNames.Local(slotMethod.Name);
    }

    // ---------------------------------------------------------------------------------------------
    // Data: run-time type information, string literals, static fields
    // ---------------------------------------------------------------------------------------------

    private string GenerateData()
    {
        var w = new CWriter();

        w.Comment("Run-time type information and virtual tables");
        foreach (IRType type in _types) WriteTypeInfo(w, type);

        w.Comment("Zero values of structs (default(T))");
        foreach (IRType type in _types) WriteDefaultValue(w, type);
        w.Line();

        // Static fields are written to their own buffer first: their initializers can add string literals.
        var statics = new CWriter();
        statics.Comment("Static fields");
        foreach (IRType type in _types) WriteStaticFields(statics, type);
        DeferThreadStaticInitializers();
        statics.Line();

        if (_literals.Length > 0)
        {
            w.Comment("String literals");
            WriteLiteralStructs(w);
            w.Raw(_literals.ToString());
            w.Line();
        }

        w.Raw(statics.ToString());
        WriteStaticRoots(w);
        return w.ToString();
    }

    private void WriteTypeInfo(CWriter w, IRType type)
    {
        if (!HasTypeInfo(type))
        {
            // A struct is no object and has no type record. The table of its references is what
            // the record of an array of it names.
            if (type.Kind == IRTypeKind.Struct) WriteReferenceTable(w, type);
            return;
        }
        IRType owner = VTableOwner(type);
        WriteReferenceTable(w, type);
        w.Line($"{_linkage}const struct {_names.VTableStruct(owner)} {_names.VTableInstance(type)} =");
        WriteVTable(w, owner, type, ";");
        w.Line();

        if (LiteralsHaveTypeRecord && ReferenceEquals(type, _program.StringType))
        {
            // The type record of string literals: the one of System.String again, marked, with
            // System.String as its base, so a literal is a string to "is" and to every virtual call.
            _writesLiteralRecord = true;
            w.Line($"{_linkage}const struct {_names.VTableStruct(owner)} {LiteralRecordName} =");
            WriteVTable(w, owner, type, ";");
            _writesLiteralRecord = false;
            w.Line();
        }
    }

    /// <summary>
    /// True when string literals have a type record of their own, marked CS2X_TYPE_LITERAL, by
    /// which the runtime tells a literal, which is static data, from a string that was allocated.
    /// Only a runtime that gives memory back asks for it: without a collector GC.Free must leave
    /// a literal alone. Every other program has one record for all its strings.
    /// </summary>
    private bool LiteralsHaveTypeRecord => string.Equals(_options.GarbageCollector, NoCollector, StringComparison.OrdinalIgnoreCase);

    private bool _writesLiteralRecord;

    private string LiteralRecordName => _names.VTableInstance(_program.StringType!) + "_literal";

    /// <summary>The type record a string literal names.</summary>
    private string LiteralTypeInfo()
    {
        return LiteralsHaveTypeRecord ? "((const cs2x_type*)&" + LiteralRecordName + ")" : TypeInfo(_program.StringType!);
    }

    private void WriteDefaultValue(CWriter w, IRType type)
    {
        if (type.Kind == IRTypeKind.Struct) w.Line($"{_linkage}const {CType(type)} {_names.DefaultValue(type)} = {{0}};");
    }

    private void WriteStaticFields(CWriter w, IRType type)
    {
        foreach (IRField field in type.StaticFields)
        {
            if (IsThreadStaticField(field)) continue; // a member of cs2x_thread_static_fields instead
            string declaration = $"{_linkage}{FieldCType(field)} {_names.StaticField(field)}";
            string? initializer = field.ConstantInitializer != null ? StaticInitializer(field, field.ConstantInitializer) : null;
            w.Line(initializer != null ? $"{declaration} = {initializer};" : declaration + ";");
        }
    }

    /// <summary>
    /// Declarations of everything the data section defines, for the shared header of multi-file output.
    /// </summary>
    private string GenerateExternalData()
    {
        var w = new CWriter();

        w.Comment("Run-time type information and virtual tables");
        foreach (IRType type in _types)
        {
            if (HasTypeInfo(type)) w.Line($"extern const struct {_names.VTableStruct(VTableOwner(type))} {_names.VTableInstance(type)};");
            if (LiteralsHaveTypeRecord && ReferenceEquals(type, _program.StringType)) w.Line($"extern const struct {_names.VTableStruct(VTableOwner(type))} {LiteralRecordName};");
            if (HasReferenceTable(type)) w.Line($"extern const cs2x_uint32 {ReferenceTableName(type)}[];");
        }
        w.Line();

        w.Comment("Zero values of structs (default(T))");
        foreach (IRType type in _types)
        {
            if (type.Kind == IRTypeKind.Struct) w.Line($"extern const {CType(type)} {_names.DefaultValue(type)};");
        }
        w.Line();

        if (_literalObjects.Count > 0)
        {
            w.Comment("String literals");
            WriteLiteralStructs(w);
            foreach ((string name, int size) in _literalObjects) w.Line($"extern const struct {LiteralStruct(size)} {name};");
            w.Line();
        }

        w.Comment("Static fields");
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields)
            {
                if (!IsThreadStaticField(field)) w.Line($"extern {FieldCType(field)} {_names.StaticField(field)};");
            }
        }
        w.Line();
        return w.ToString();
    }

    /// <summary>
    /// The struct type of string literals with <paramref name="size"/> characters (terminator included).
    /// It has the layout of cs2x_string with the real array length, and a name so that a literal can be
    /// declared in a header and defined in another file.
    /// </summary>
    private static string LiteralStruct(int size) => "cs2x_literal_" + size;

    private void WriteLiteralStructs(CWriter w)
    {
        foreach (int size in _literalObjects.Select(literal => literal.Size).Distinct().OrderBy(size => size))
        {
            w.Line($"struct {LiteralStruct(size)} {{ cs2x_object object; cs2x_int32 length; cs2x_char chars[{size}]; }};");
        }
        w.Line();
    }

    /// <summary>
    /// The constant initializer of a static field, or null when the value is not a C constant
    /// expression (NaN and the infinities); those are assigned at startup instead.
    /// </summary>
    private string? StaticInitializer(IRField field, IRLiteral literal)
    {
        if (literal.Value is float single && !float.IsFinite(single) || literal.Value is double real && !double.IsFinite(real))
        {
            _deferredStaticInitializers.Add($"{_names.StaticField(field)} = {Literal(literal)};");
            return null;
        }
        return Literal(literal);
    }

    private void WriteVTable(CWriter w, IRType level, IRType actual, string terminator)
    {
        w.Open();
        bool hasBase = level.BaseType != null && HasVTableStruct(level.BaseType);
        int first = InheritedSlotCount(level);
        bool hasSlots = first < level.VirtualTable.Count;

        if (hasBase)
        {
            WriteVTable(w, level.BaseType!, actual, hasSlots ? "," : "");
        }
        else
        {
            w.Line(TypeInfoInitializer(actual) + (hasSlots ? "," : ""));
        }

        for (int slot = first; slot < level.VirtualTable.Count; slot++)
        {
            IRMethod implementation = slot < actual.VirtualTable.Count ? actual.VirtualTable[slot] : level.VirtualTable[slot];
            string entry;
            if (!HasBody(implementation) && !implementation.IsExtern) entry = "0";
            else if (implementation.IsExtern)
            {
                // A native function declares "self" with its native struct type; the slot wants the
                // class that introduced it. Both are object pointers, so the function is cast.
                IRMethod slotMethod = implementation.SlotMethod ?? implementation;
                entry = implementation.NativeName == null
                    ? "0"
                    : $"({CType(slotMethod.ReturnType)} (*)({ParameterList(slotMethod, withNames: false)})){implementation.NativeName}";
            }
            else entry = _names.Method(implementation);
            w.Line(entry + (slot + 1 < level.VirtualTable.Count ? "," : ""));
        }
        w.Close(terminator);
    }

    private string TypeInfoInitializer(IRType type)
    {
        string baseInfo = type.BaseType != null && HasTypeInfo(type.BaseType) ? TypeInfo(type.BaseType) : "NULL";
        string atomic = IsAtomic(type) ? " | CS2X_TYPE_ATOMIC" : "";
        string size;
        string offset = "0";
        string flags;

        if (type.Kind == IRTypeKind.Array)
        {
            size = $"(cs2x_uint32)sizeof({CType(type.ElementType!)})";
            offset = $"(cs2x_uint32)offsetof({_names.Type(type)}, items)";
            flags = "CS2X_TYPE_ARRAY";
        }
        else
        {
            size = $"(cs2x_uint32)sizeof({CStruct(type)})";
            flags = "CS2X_TYPE_CLASS";
        }

        if (_writesLiteralRecord)
        {
            baseInfo = TypeInfo(type);
            atomic += " | CS2X_TYPE_LITERAL";
        }

        string references = Portable ? ", " + ReferenceTable(type) : "";
        return $"{{ {baseInfo}, {CString(type.FullName)}, {size}, {offset}, {flags}{atomic}{references} }}";
    }

    /// <summary>
    /// A string literal is constant static data with the layout of cs2x_string, so using one costs no
    /// allocation. Equal literals share one object.
    /// </summary>
    private string StringLiteral(string value)
    {
        if (!_stringLiterals.TryGetValue(value, out string? name))
        {
            name = _names.Global("String_" + _stringLiterals.Count);
            _stringLiterals.Add(value, name);

            string preview = value.Length > 60 ? value.Substring(0, 60) + "..." : value;
            _literals.Comment("\"" + preview + "\"");
            var builder = new StringBuilder();
            _literalObjects.Add((name, value.Length + 1));
            _literals.Line($"{_linkage}const struct {LiteralStruct(value.Length + 1)} {name} =");
            _literals.Indent();
            builder.Append($"{{ {{ {LiteralTypeInfo()} }}, {value.Length}, {{ ");
            int column = 0;
            foreach (char c in value)
            {
                builder.Append((int)c).Append(", ");
                if (++column % 24 == 0)
                {
                    _literals.Line(builder.ToString().TrimEnd());
                    builder.Clear();
                    builder.Append("    ");
                }
            }
            builder.Append("0 } };");
            _literals.Line(builder.ToString());
            _literals.Unindent();
        }
        return "((cs2x_string*)&" + name + ")";
    }

    // ---------------------------------------------------------------------------------------------
    // Startup: runtime hooks, and main, which runs the static constructors and then Main
    // ---------------------------------------------------------------------------------------------

    private string GenerateStartup()
    {
        var w = new CWriter();
        WriteHooksAndMain(w);
        return w.ToString();
    }

    private void WriteHooksAndMain(CWriter w)
    {
        // The hooks that raise the exception of a failed check only exist in the core library of a
        // build that has the check (CS2X.RuntimeHooks is conditional on the build symbols), and
        // only then does the native runtime call them. A default build has none of them, and with
        // them none of the exception classes they create.
        w.Comment("Hooks the native runtime calls into managed code");
        WriteHook(w, "cs2x_throw_index_out_of_range", "ThrowIndexOutOfRange", false, required: false);
        WriteHook(w, "cs2x_throw_invalid_cast", "ThrowInvalidCast", false, required: false);
        WriteHook(w, "cs2x_throw_null_reference", "ThrowNullReference", false, required: false);
        WriteHook(w, "cs2x_throw_divide_by_zero", "ThrowDivideByZero", false, required: false);
        WriteHook(w, "cs2x_throw_overflow", "ThrowOverflow", false, required: false);
        WriteHook(w, "cs2x_unhandled_exception", "UnhandledException", true, required: true);
        WriteThreadHook(w);
        WriteThreadStaticsType(w);

        IRMethod entry = _program.EntryPoint!;
        bool takesArguments = entry.Parameters.Count == 1;

        // Where PortableGC reads the stack and the platform does not say where the stack ends, main is two
        // functions (CPlatformSettings.MarksStackInMain): this one is the program, and the one after it is main.
        // A library has no main: its host calls CS2X_Main, which is main under that name (CEmitter.Library.cs).
        // A library does the same for BoehmGC, whose own answer is the stack the process started on (cs2x_gc_boehm.c).
        bool boehmLibrary = _options.Library != null && _settings.MarksStackInMain && string.Equals(_options.GarbageCollector, BoehmCollector, StringComparison.OrdinalIgnoreCase);
        bool marksStack = (Portable && !_shadow && _settings.MarksStackInMain) || boehmLibrary;
        string main = _options.Library != null ? LibraryMainSignature : "int main(int argc, char** argv)";
        if (boehmLibrary)
        {
            w.Line("extern char* cs2x_gc_stack_cold;");
            w.Line();
        }
        w.Line(marksStack ? "static int cs2x_program(int argc, char** argv)" : main);
        w.Open();
        string arguments = _shadow ? RootsPrefix + "arguments" : "arguments";
        if (takesArguments)
        {
            // With a shadow stack the array is held by a frame of main, like a local of any function.
            w.Line(_shadow
                ? $"struct {{ cs2x_shadow_frame link; {CType(entry.Parameters[0].Type)} arguments; }} {Roots};"
                : $"{CType(entry.Parameters[0].Type)} arguments;");
            w.Line("int i;");
        }
        // A library returns to its host, where an executable ends: what the program printed is written out first.
        bool library = _options.Library != null;
        if ((_threaded || library) && !entry.ReturnType.IsVoid) w.Line("int result;");
        w.Line($"cs2x_runtime_init({TypeInfo(_program.StringType!)});");
        if (takesArguments && _shadow)
        {
            w.Line($"{arguments} = NULL;");
            w.Line($"CS2X_SHADOW_PUSH({Roots});");
        }
        WriteThreadsInit(w);
        foreach (string initializer in _deferredStaticInitializers) w.Line(initializer);
        if (takesArguments)
        {
            IRType arrayType = entry.Parameters[0].Type;
            w.Comment("Command line arguments are taken as they are; no character set conversion yet.");
            w.Line($"{arguments} = ({CType(arrayType)})cs2x_array_new({TypeInfo(arrayType)}, argc > 1 ? (cs2x_int32)(argc - 1) : 0);");
            w.Line($"for (i = 1; i < argc; i++) {arguments}->items[i - 1] = cs2x_string_from_ascii(argv[i]);");
        }
        else
        {
            w.Line("(void)argc;");
            w.Line("(void)argv;");
        }
        // Every static constructor, once, in the order the program has for them (IRStartup).
        foreach (IRType type in _program.StaticConstructorOrder) w.Line($"{_names.Method(type.StaticConstructor!)}();");

        string call = $"{_names.Method(entry)}({(takesArguments ? arguments : "")})";
        if (_threaded || library)
        {
            // As in .NET, the program ends when Main has returned and every foreground thread has ended.
            w.Line(entry.ReturnType.IsVoid ? call + ";" : $"result = (int){call};");
            if (_threaded) w.Line("cs2x_threads_exit();");
            if (library) w.Line("cs2x_library_returns();");
            w.Line(entry.ReturnType.IsVoid ? "return 0;" : "return result;");
        }
        else if (entry.ReturnType.IsVoid)
        {
            w.Line(call + ";");
            w.Line("return 0;");
        }
        else
        {
            w.Line($"return (int){call};");
        }
        w.Close();
        w.Line();

        if (marksStack)
        {
            w.Comment("Called through a pointer, so that it is a real call: the frame of the program lies below the frame of main.");
            w.Line("static int (* volatile cs2x_program_call)(int, char**) = cs2x_program;");
            w.Line();
            w.Line(main);
            w.Open();
            w.Comment("The collector reads the stack up to here, which is above everything the program holds.");
            w.Line("void* volatile cold = NULL;");
            w.Line("cs2x_gc_stack_cold = (char*)(&cold + 1);");
            w.Line("return cs2x_program_call(argc, argv);");
            w.Close();
            w.Line();
        }
        if (_options.Library != null) WriteLibraryFunctions(w);
    }

    private void WriteHook(CWriter w, string nativeName, string hookName, bool takesException, bool required)
    {
        _program.RuntimeHooks.TryGetValue(hookName, out IRMethod? hook);
        bool usable = hook != null && HasBody(hook) && hook.Parameters.Count == (takesException ? 1 : 0);
        if (!usable && !required) return;
        w.Line(takesException ? $"void {nativeName}(cs2x_object* exception)" : $"void {nativeName}(void)");
        w.Open();
        if (!usable)
        {
            if (takesException) w.Line("(void)exception;");
            w.Line($"cs2x_fatal({CString(hookName + " (the core library has no CS2X.RuntimeHooks." + hookName + " method)")});");
        }
        else if (takesException)
        {
            w.Line($"{_names.Method(hook!)}(({CType(hook!.Parameters[0].Type)})exception);");
        }
        else
        {
            w.Line($"{_names.Method(hook!)}();");
            // The runtime declares these hooks as functions that do not return (CS2X_NORETURN).
            w.Line($"cs2x_fatal({CString("CS2X.RuntimeHooks." + hookName + " returned; it must throw")});");
        }
        w.Close();
        w.Line();
    }
}
