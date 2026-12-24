using CS2X.Core.Platforms;

namespace CS2X.Emitter.C;

public enum COutputMode
{
    /// <summary>One self-contained .c file: generated code plus the native runtime.</summary>
    SingleFile,

    /// <summary>One header plus several .c files, and the native runtime as separate files.</summary>
    MultipleFiles
}

/// <summary>Whether, and how, the threads of a program are emulated ("cs2x --thread-emulation").</summary>
public enum CThreadEmulation
{
    /// <summary>Not asked for: the threads become what the platform has, real threads where it has them. Emulated only on a platform without.</summary>
    None,

    /// <summary>"--thread-emulation": emulated, with a stack per thread where the platform has a stack switch and nested otherwise.</summary>
    Best,

    /// <summary>"--thread-emulation=stackful": emulated with a stack per thread. An error on a platform without a stack switch.</summary>
    Stackful,

    /// <summary>"--thread-emulation=nested": emulated without stack switching, in pure C89, with the limits that has.</summary>
    Nested
}

/// <summary>How the threads of an emitted program run. See cs2x_threads.h, which describes each model.</summary>
public enum CThreadModel
{
    /// <summary>The program uses nothing of System.Threading that needs the native thread runtime.</summary>
    None,

    /// <summary>
    /// Emulation without stack switching (CS2X_THREADS_NESTED). Also what a program gets that uses
    /// System.Threading and cannot start a thread: the runtime then never has a second thread.
    /// </summary>
    Nested,

    /// <summary>Emulation with a stack per thread (CS2X_THREADS_FIBERS).</summary>
    Stackful,

    /// <summary>Real threads: every thread of the program is a thread of the system (CS2X_THREADS_NATIVE).</summary>
    Native
}

/// <summary>
/// How the generic collections of the C core library keep their items ("cs2x --collections").
/// A collection that has both is two source files there, each the whole class: Name.cs for
/// speed and Name.Memory.cs for memory, and a build compiles the one of its layout
/// (CEmitter.CollectionsMemoryDefine).
/// </summary>
public enum CCollectionLayout
{
    /// <summary>
    /// The items are in an array with spare capacity that doubles when it is full, and the
    /// collection counts them: adding an item is a store and a count.
    /// </summary>
    Speed,

    /// <summary>
    /// The array is exactly as long as the collection and is resized by one item at a time
    /// (Array.Resize, which the collector does in place where it can): nothing is kept spare,
    /// and the collection has no count of its own.
    /// </summary>
    Memory
}

/// <summary>
/// A level of processors ("cs2x --simd-level"), as the processor makers, the Linux systems
/// and the C compilers name them: four of x64, each with the instructions of the one below,
/// two of ARM64 and two of 64-bit RISC-V. A level is a preset and nothing more: it is the
/// instruction set of every vector type that was not given one of its own
/// (CEmitterOptions.ApplySimdLevel), and after that only the sets of the types count. The
/// number of a level is the number of its set (<see cref="CSimdSet"/>).
/// </summary>
public enum CSimdLevel
{
    /// <summary>
    /// "none": no vector type is computed with SIMD instructions unless it was given a set of
    /// its own. The default: a build uses SIMD only where it asks for it, with a level or a
    /// set for a type.
    /// </summary>
    None = 0,

    /// <summary>x86-64-v1: what every x64 processor has, SSE2 at most.</summary>
    V1 = 1,

    /// <summary>x86-64-v2: CMPXCHG16B, LAHF-SAHF, POPCNT, SSE3, SSSE3, SSE4.1 and SSE4.2.</summary>
    V2 = 2,

    /// <summary>x86-64-v3: AVX, AVX2, BMI1, BMI2, F16C, FMA, LZCNT, MOVBE and OSXSAVE.</summary>
    V3 = 3,

    /// <summary>x86-64-v4: AVX-512 (F, BW, CD, DQ and VL).</summary>
    V4 = 4,

    /// <summary>armv8-a: what every ARM64 processor has, NEON among it.</summary>
    ArmV8A = 5,

    /// <summary>rv64gcv: a 64-bit RISC-V processor with the vector extension (V).</summary>
    Rv64Gcv = 6,

    /// <summary>rv64gcv_zvl256b: the same with vector registers of 256 bits or more (Zvl256b).</summary>
    Rv64GcvZvl256b = 7,

    /// <summary>armv9-a: an ARM64 processor of ARMv9, which has SVE2 (and so SVE) besides NEON.</summary>
    ArmV9A = 8
}

/// <summary>
/// The instructions a vector type of the core library is computed with ("cs2x --simd-vector"
/// and the options named after it). The numbers are the ones of the levels: a level gives
/// every vector type the set of its number (CEmitter.Simd.cs, cs2x_vectors.h), and the C
/// compiler may use the instructions of the level of that number for a program that has a
/// vector type on the set (CBuilder.SimdSetOptions). A set is one of a kind of processor
/// (CEmitter.SimdSetProcessor), and a build has sets of the processor of its platform only.
/// </summary>
public enum CSimdSet
{
    /// <summary>Plain C, as with "cs2x --no-simd".</summary>
    None = 0,

    /// <summary>SSE2: registers of 128 bits.</summary>
    Sse2 = 1,

    /// <summary>SSE3, SSSE3, SSE4.1 and SSE4.2: registers of 128 bits.</summary>
    Sse42 = 2,

    /// <summary>AVX and AVX2: registers of 256 bits.</summary>
    Avx2 = 3,

    /// <summary>AVX-512 (F, BW, CD, DQ and VL): registers of 512 bits.</summary>
    Avx512 = 4,

    /// <summary>NEON of ARM64: registers of 128 bits, and of 64 bits for a vector of 64.</summary>
    Neon = 5,

    /// <summary>The vector extension of RISC-V (V): registers of 128 bits or more, which an instruction takes in groups for a wider vector.</summary>
    Rvv = 6,

    /// <summary>The vector extension of RISC-V with registers of 256 bits or more (Zvl256b).</summary>
    Rvv256 = 7,

    /// <summary>
    /// SVE2 of ARM64, for a processor of ARMv9: the registers of NEON (128 bits, and 64 for a
    /// vector of 64), and the instructions of SVE where NEON has none (the division of integers).
    /// </summary>
    Sve2 = 8
}

public sealed class CEmitterOptions
{
    public COutputMode OutputMode { get; set; } = COutputMode.SingleFile;

    /// <summary>
    /// The layout of the generic collections, or null for the one the platform decides
    /// (<see cref="CPlatformSettings.Collections"/>). The option only overrides that default.
    /// </summary>
    public CCollectionLayout? Collections { get; set; }

    /// <summary>
    /// False is "cs2x --no-simd", the master switch that turns every SIMD option off: the build
    /// is the one without a level and without a set for a vector type, whatever
    /// <see cref="SimdLevel"/> and the five sets say (<see cref="ApplyNoSimd"/>). Nothing else
    /// reads this.
    ///
    /// True, the default, only allows SIMD, and a build has to ask for it: with a level ("none"
    /// by default) or with a set for a vector type. The native runtime (cs2x_vectors.h) then
    /// uses SIMD where the platform of the build has it: an x64, ARM64 or 64-bit RISC-V
    /// processor, and a C compiler that is not in C89 mode and has SIMD types. Everywhere else
    /// the vector types are plain C.
    /// </summary>
    public bool Simd { get; set; } = true;

    /// <summary>
    /// What "cs2x --no-simd" does, in the one place where it is done: with <see cref="Simd"/>
    /// off the level becomes "none" and no vector type has a set, so that everything after this
    /// sees an ordinary build without SIMD options. It is called when the options are complete,
    /// before <see cref="ApplySimdLevel"/>: by cs2x once it has read the command line, and by
    /// the emitter when it is given its options.
    /// </summary>
    public void ApplyNoSimd()
    {
        if (Simd) return;
        SimdLevel = CSimdLevel.None;
        SimdVector = null;
        SimdVector64 = null;
        SimdVector128 = null;
        SimdVector256 = null;
        SimdVector512 = null;
    }

    /// <summary>
    /// What "cs2x --simd-level" does, in the one place where it is done: the level is the set of
    /// every vector type that was not given one of its own, and a set that was given stays.
    /// Everything after this sees the five sets and nothing else: no later code asks what the
    /// level was. It is called after <see cref="ApplyNoSimd"/>, where that is called.
    /// </summary>
    public void ApplySimdLevel()
    {
        CSimdSet preset = (CSimdSet)(int)SimdLevel;
        SimdVector ??= preset;
        SimdVector64 ??= preset;
        SimdVector128 ??= preset;
        SimdVector256 ??= preset;
        SimdVector512 ??= preset;
    }

    /// <summary>
    /// A level of processors ("cs2x --simd-level"): a preset for the sets of the five vector
    /// types below, and nothing else (<see cref="ApplySimdLevel"/>). The default is "none": no
    /// vector type is computed with SIMD unless the build asks for it. A level is for the
    /// platforms of its kind of processor only; it is an error elsewhere (CEmitter.SimdProblem).
    /// </summary>
    public CSimdLevel SimdLevel { get; set; } = CSimdLevel.None;

    /// <summary>
    /// The instruction set of System.Numerics.Vector&lt;T&gt; ("cs2x --simd-vector"); null is the
    /// one of the level, which <see cref="ApplySimdLevel"/> puts here. It also decides how wide
    /// a Vector&lt;T&gt; is: 128 bits, 256 with AVX2 and with RVV 256, and 512 with AVX-512. Like
    /// the four below it counts only in a program that uses the type, and it is for the platforms
    /// of the processor of the set only. With <see cref="Simd"/> off all five are ignored, and
    /// so is the level.
    /// </summary>
    public CSimdSet? SimdVector { get; set; }

    /// <summary>The instruction set of Vector64&lt;T&gt; ("cs2x --simd-vector64"); null is the one of the level.</summary>
    public CSimdSet? SimdVector64 { get; set; }

    /// <summary>The instruction set of Vector128&lt;T&gt;, Vector4 and Quaternion ("cs2x --simd-vector128"); null is the one of the level.</summary>
    public CSimdSet? SimdVector128 { get; set; }

    /// <summary>The instruction set of Vector256&lt;T&gt; ("cs2x --simd-vector256"); null is the one of the level.</summary>
    public CSimdSet? SimdVector256 { get; set; }

    /// <summary>The instruction set of Vector512&lt;T&gt; ("cs2x --simd-vector512"); null is the one of the level.</summary>
    public CSimdSet? SimdVector512 { get; set; }

    /// <summary>
    /// Thread emulation: run every thread of the program on one thread of the system. It is what a
    /// platform without threads gets anyway; asking for it on a platform with threads is for testing
    /// that path. It changes nothing in a program that cannot start a thread.
    /// </summary>
    public CThreadEmulation ThreadEmulation { get; set; }

    /// <summary>
    /// Makes emulated threads take turns by counting instead of by the clock, so that a program
    /// runs the same way every time (CS2X_THREADS_DETERMINISTIC in cs2x_threads.h). For the
    /// tests of CS2X; cs2x has no switch for it.
    /// </summary>
    public bool DeterministicThreads { get; set; }

    /// <summary>
    /// How many loop rounds lie between two calls of the thread runtime in an emulated build
    /// (CS2X_YIELD_INTERVAL in cs2x_threads.h); 0 leaves the value of the runtime. With
    /// <see cref="DeterministicThreads"/> and 1 the threads of a program change at every loop
    /// round, which is how the tests of CS2X look for code that only works when it is not
    /// interrupted. For those tests; cs2x has no switch for it.
    /// </summary>
    public int YieldInterval { get; set; }

    /// <summary>
    /// Name of the garbage collector the program is built with ("cs2x --gc"): "portable", the
    /// collector of CS2X itself and the default, or "boehm". See CEmitter.Collector.cs.
    /// </summary>
    public string GarbageCollector { get; set; } = CEmitter.PortableCollector;

    /// <summary>
    /// True for a program without <c>try</c> and <c>catch</c>: nothing that is thrown is caught,
    /// a throw ends the program, and a finally block and the Dispose of a using statement run
    /// on every other way out of their body, as plain statements (IRWithoutCatch in
    /// CS2X.IntermediateSyntax). The generated C then has no exception frame and no setjmp, and
    /// the runtime it is built with must end the program in cs2x_throw. It is no option of the
    /// command line: a program of the Micro runtime has it (<see cref="CCompiler.MicroRuntime"/>),
    /// whose analyzer refuses a catch clause, and no other program does.
    /// </summary>
    public bool NoTryCatch { get; set; }


    /// <summary>
    /// With PortableGC, the least a program allocates between two collections, in bytes
    /// ("cs2x --gc-min-allocation", which takes kilobytes). Null is the platform's: 1 MB on
    /// Windows and Linux, 64 KB on a hosted platform (CPlatformSettings.PortableMinimumAllocation).
    /// It is a lower bound and nothing else: a program with more live data than this collects
    /// after it has allocated as much as was live after the last collection, whatever this says. Between
    /// <see cref="CEmitter.MinimumAllocationLeast"/> and <see cref="CEmitter.MinimumAllocationMost"/>.
    /// An error with BoehmGC, which has its own rule.
    /// </summary>
    public long? CollectorMinimumAllocation { get; set; }

    /// <summary>
    /// With PortableGC, for testing the collector and the code that shows it references: a
    /// number n above 0 makes every n-th allocation collect first (less often the longer the
    /// program runs), and what a collection finds unreachable is overwritten at once
    /// (CS2X_GC_STRESS in cs2x_gc_portable.c). A reference
    /// the collector was not shown then fails in every run. It is no option of the command
    /// line: a program built this way is many times slower.
    /// </summary>
    public int CollectorStress { get; set; }

    /// <summary>
    /// The platform the program is built for ("cs2x --platform"). Null means the machine CS2X runs
    /// on (<see cref="PlatformCatalog.Host"/>). What the C emitter makes of a platform is in
    /// <see cref="CPlatformSettings"/>.
    /// </summary>
    public Platform? Platform { get; set; }

    // Performance and size options (AGENTS.md). Maximum performance is the default: a program is
    // built without any check whose only purpose is to raise a C# exception, and what such a check
    // would have caught is undefined behaviour, as in C. Every option below is off by default and
    // can only be turned on. Each is one switch for the whole build: it covers the code of every
    // project, the core library included, and is deliberately not read from project files.
    // User-written throw, try, catch and finally work in every build.

    /// <summary>
    /// Check references before they are used (a field, an array element, a call, a delegate,
    /// "throw null"), so a null reference raises NullReferenceException.
    /// </summary>
    public bool NullChecks { get; set; }

    /// <summary>
    /// Check the index of array element access and string indexing, so an index outside the array
    /// or string raises IndexOutOfRangeException, and the length of a new array, so a negative
    /// length raises OverflowException.
    /// </summary>
    public bool BoundsChecks { get; set; }

    /// <summary>
    /// Check casts to a class, so a cast the object does not satisfy raises
    /// InvalidCastException. The operators "is" and "as" test the type in every build.
    /// </summary>
    public bool CastChecks { get; set; }

    /// <summary>
    /// Check integer division and remainder: dividing by zero raises DivideByZeroException and
    /// dividing the smallest integer by -1 raises OverflowException. Without it the C operators
    /// are used directly.
    /// </summary>
    public bool ArithmeticChecks { get; set; }

    /// <summary>
    /// Make library routines validate their arguments: Substring, Array.Copy, the String
    /// constructors, and null arguments of String.Format and the Parse methods.
    /// </summary>
    public bool ArgumentChecks { get; set; }

    /// <summary>
    /// Start every local variable and temporary of a generated function as zero / null, as .NET
    /// does. By default they start uninitialized; C# only reads a local after assigning it, so
    /// program behaviour does not change. [SkipLocalsInit] in source (the per-module switch of
    /// .NET) is accepted but has no effect either way.
    /// </summary>
    public bool StackNulling { get; set; }

    /// <summary>
    /// Turns every check on: what "cs2x --checks" does. Stack nulling is not a check that raises
    /// an exception and is left alone.
    /// </summary>
    public void EnableAllChecks()
    {
        NullChecks = true;
        BoundsChecks = true;
        CastChecks = true;
        ArithmeticChecks = true;
        ArgumentChecks = true;
    }
}

/// <summary>The files an emit produced.</summary>
public sealed class CEmitResult
{
    public CEmitResult(string outputDirectory, string programName, string garbageCollector, CPlatformSettings platformSettings)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        GarbageCollector = garbageCollector;
        PlatformSettings = platformSettings;
    }

    /// <summary>The platform the program was emitted for, with what the C emitter decided for it.</summary>
    public CPlatformSettings PlatformSettings { get; }

    public string OutputDirectory { get; }
    public string ProgramName { get; }
    public string GarbageCollector { get; }

    /// <summary>The C translation units to compile, as full paths.</summary>
    public List<string> SourceFiles { get; } = new();

    /// <summary>Headers written next to the sources, as full paths.</summary>
    public List<string> HeaderFiles { get; } = new();

    /// <summary>
    /// Preprocessor symbols every translation unit must be compiled with: the garbage collector and
    /// the build-wide options that are on. The macros of the platform are in <see cref="PlatformSettings"/>.
    /// </summary>
    public List<string> Defines { get; } = new();

    /// <summary>How the threads of the program run.</summary>
    public CThreadModel ThreadModel { get; set; }

    /// <summary>
    /// The highest instruction set a vector type of the program has (CEmitterOptions.SimdVector
    /// and the others): the C compiler is given the instructions for it
    /// (CBuilder.SimdSetOptions). "None" in a program without vector types and in one whose
    /// vector types are all plain C.
    /// </summary>
    public CSimdSet SimdSet { get; set; } = CSimdSet.None;

    /// <summary>
    /// Macros the garbage collector itself must be built with for this program, beyond the ones
    /// every program needs. Empty for most programs; emulated threads with a stack each need a
    /// collector built with ALWAYS_SMALL_CLEAR_STACK (see cs2x_gc_boehm_stacks.c), and real
    /// threads one built with GC_THREADS and THREAD_LOCAL_ALLOC (see cs2x_gc_boehm_threads.c).
    /// </summary>
    public List<string> CollectorDefines { get; } = new();
}
