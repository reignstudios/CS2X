# AGENTS.md

Instructions for AI agents working on CS2X.

## Project Overview

CS2X is a C# subset compiler (powered by Roslyn) that transpiles to non-.NET languages and platforms.  
It uses a modified type system and produces a single native binary. All source must be available at compile time.

**Primary long-term goals** (from README):
- Transpile a C# subset suitable for GPU programs and other non-.NET targets.
- Interfaces are treated as Type Classes: methods generate monomorphic permutations based on arguments (similar to generics). No casting to interfaces.
- Generic types and generic methods never use a target language's own generics: in every emitter they unfold into one concrete type or method per combination of caller types, as interface-typed parameters do.
- Primitives can represent non-standard bit widths on special targets (e.g. 10/12/16-bit bytes).
- Properties are compiled as fields (getter/setter only; no other accessors).
- Only basic C# features are supported. No async, LINQ, pattern matching, record structs, lambdas, etc.
- Supported basics include operators, extension methods, delegates, closures, virtual methods, foreach and try/catch/finally/using (implimented with jmp_buf, setjmp etc) etc.
- CS2X.IntermediateSyntax is the central, language-agnostic pre-processed representation loaded from Roslyn syntax.
- Emitters lower IntermediateSyntax to the target language.
- CS2X.CoreLib.* provides highly optimized, target-specific core libraries.

## Current Focus (Phase 1)

Agents must prioritize the following. Everything else is deferred.

- **Target languages**: C, with C89 as the baseline, JavaScript (see "JavaScript target"), Java (see "Java target") and Python (see "Python target").  
  It is the most capable initial target and the foundation for later backends.  
  The C emitter supports producing either a single `.c` file or multiple `.c` files with headers.  
  When targeting MSVC, `/bigobj` is allowed.  
  Do not implement CC65, SDCC, z88dk, Intellivision, HLSL, GLSL, or any other emitter yet.

- **Garbage Collector**: PortableGC is the default collector and BoehmGC is an option (`--gc boehm`).  
  The C emitter has a pluggable GC seam, and both collectors are adapters on it.  
  PortableGC is specified under "PortableGC".  
  EmbeddedGC is deferred.

- **Language features**: Basic C# subset only.  
  Do **not** implement SIMD, `stackalloc`, advanced pointer features, or any other “capable target” extras yet.  
  These will be added later once the C89 + BoehmGC baseline is solid.

- **Libraries to focus on**:
  - `CS2X.Core` – compiler library
  - `CS2X.CLI` – command-line interface
  - `CS2X.IntermediateSyntax` – Roslyn → pre-processed subset
  - `CS2X.Analyzer.C` – C# syntax analyzer that limits unsupported features for the C emitter
  - `CS2X.Emitter.C` – C emitter and native build (C compilers, BoehmGC)
  - `CS2X.CoreLib.C` – C-specific core library (optimized for the C emitter)
  - `CS2X.Analyzer.JS` – C# syntax analyzer that limits unsupported features for the JS emitter
  - `CS2X.Emitter.JS` – JavaScript emitter, and running a program with node.js
  - `CS2X.CoreLib.JS` – JavaScript-specific core library (optimized for the JS emitter)
 - `CS2X.Analyzer.Java` – C# syntax analyzer that limits unsupported features for the Java emitter
 - `CS2X.Emitter.Java` – Java emitter, and building and running a program with a JDK
 - `CS2X.CoreLib.Java` – Java-specific core library (for the Java emitter)
 - `CS2X.Analyzer.Python` – C# syntax analyzer that limits unsupported features for the Python emitter
 - `CS2X.Emitter.Python` – Python emitter, and running a program with Python 3 or Python 2.7
 - `CS2X.CoreLib.Python` – Python-specific core library (for the Python emitter)

## Architecture Rules

1. All compilation flows through `CS2X.IntermediateSyntax`.  
   Emitters never consume raw Roslyn syntax trees directly.

2. One binary output. No multi-binary generation.  
   The C emitter may produce either a single `.c` file or multiple `.c` files with corresponding headers.

3. Source must be fully available. Do not design for partial compilation or external libraries that cannot be seen by the compiler.

4. Type system modifications (Type Classes for interfaces, custom primitive sizes, memory-pool attributes, etc.) should be modeled in IntermediateSyntax so later emitters can reuse them.

5. The C emitter and `CS2X.CoreLib.C` must produce code that compiles as C89 (plus a 64-bit integer type) on every platform, may use newer C where the platform allows it, and works with PortableGC, and with BoehmGC on the platforms BoehmGC is allowed on (see "PortableGC", BoehmGC platforms).

6. When targeting MSVC, the C emitter may use `/bigobj` to support larger object files.

## What Agents Should Do

- Implement and stabilize the C emitter path end-to-end (IntermediateSyntax → C source → binary with PortableGC, or linked with BoehmGC).
- Keep the C analyzer (`CS2X.Analyzer.C`) strict: reject unsupported features early with clear errors.
- Prefer and impliment C89 compatability but allow C99 or higher for newer targets if it helps solve issues or performance. C89 will be needed for some legacy platforms, so the same generated C must still compile as C89 (newer C only behind macros).
- Document any C89-specific lowering decisions inside the emitter or IntermediateSyntax comments.
- Write tests that compile small C# programs to C and verify they run correctly with PortableGC, and with BoehmGC on the platforms BoehmGC is allowed on.

## What Agents Must Not Do (Yet)

- Do not remove the BoehmGC adapter. PortableGC is the default collector, specified under "PortableGC", and BoehmGC stays available as an option.
- Do not implement EmbeddedGC. It is deferred, and this file does not specify it.
- Do not implement SIMD, `stackalloc`, or other advanced unsafe features.
- Do not start other language backends beyond C, JavaScript, Java and Python (shader languages, 6502, Z80, Intellivision, etc.).
- Do not add async, LINQ, pattern matching, records, lambdas, or any other advanced C# feature.
- Do not optimize for platforms that require non-standard primitive sizes or multiple memory pools yet (those attributes can be parsed but should not drive special code generation).

## Performance & Size Options
   - Maximum performance is the default for all CS2X targets: checks and safety features are opt-in.
   - Bounds checks, null checks, stack nulling (memory zeroing) and other exception-throwing runtime checks are off by default. Only options to enable them exist, solution-wide, independent of project settings.
   - Exceptions on the C target are the one place where safety comes before speed: `try`/`catch`/`finally` are inherently slower and are not hyper-optimized. They, and what is lowered to them or passes them (`using`, `lock`, `foreach`), take the safe form on every C platform even where a faster one exists, and nothing in a method with `try` depends on undefined C or on what one compiler happens to do, so that the locals survive the jump and the garbage collectors always find what the method holds.
   - A target other than C (JavaScript, Java, Python and those added later) need not match C# on a primitive feature in a rare case, such as a division by zero: such a target is never made slower for one, and each difference is documented (`DOCS.md`, "Runtime differences from .NET"). The C target is different and matches C# more closely.
   - SIMD support: compile IL paths in multiple ways depending on target architecture compatibility. (Future work, not in scope yet: do not implement SIMD until it is removed from the excluded features listed above.)

## Targets and Platforms
   - A target is the output a program is transpiled to, and `--target <name>` names it. C (`--target c`) is the default, and JavaScript (`--target js`), Java (`--target java`) and Python (`--target python`) are the other targets. A platform is what the program runs on, and `--platform <name>` names it (`--platform win-11`). Without `--platform` the host machine is the platform, or the target's own default where its programs do not run on a machine (`es-2015` for JavaScript, `java-25` for Java, `python-3.4` for Python). Neither option takes the other's names: `--target win-11` is an error that names `--platform`.
   - CS2X is a platform targeter: every emitter chooses what is best for the platform a program is built for (language level, compiler flags, API use).
   - A platform is a name, a version and a kind (`win-11`, `win-10-x86`). The model lives in `CS2X.Core` and has no emitter-specific fields; OS and CPU facts belong to native platforms only. Platforms are not emitters, and a target says which platforms it supports. A platform the target does not support is an error.
   - Initial platforms: `win-xp`, `win-7`, `win-10`, `win-11`, defined from the platform's documentation. Hosted platforms, where a program runs inside a host (a browser, a script engine, a sandbox) and not on an operating system: `wasm-2.0`, `asmjs`, `nacl-37`, `nacl-37-x86`, `pnacl-37`. A hosted platform has its own compiler, found the way every compiler is, and a build for it that does not find the compiler says so; the tests of a hosted platform are skipped without it. The tests also run its programs in a browser (Firefox for `wasm-2.0` and `asmjs`, Chrome for `nacl-37` and `pnacl-37`) when the environment variable `CS2X_FIREFOX` or `CS2X_CHROME` names the executable of that browser, and are skipped without it.
   - For the C target the platform decides the C standard and the CPU baseline. The baseline is never raised above what the platform guarantees, and using it is not SIMD support.
 - A C compiler that compiles correct generated C wrongly with an optimization is never given that optimization, for any platform it builds for: its programs run slower, and the generated C stays as it is. The rule goes by the version of the compiler, and one list in `CS2X.Emitter.C` (`MsvcOptimizerFaults`) names the versions and what is turned off for each. Visual C++ 14.1x (Visual Studio 2017, which is also the compiler for Windows XP) is used without its global optimizations (`/Og`).
   - The platform also sets the least a program allocates between two garbage collections: 1 MB on Windows platforms, the collector's own rule elsewhere, so small platforms keep small heaps. The generated C does not depend on it.
   - A program runs on the kind of processor it was built for and on no other. Started on a machine with another kind (an x86 program on x64 or ARM64, an x64 program on ARM64, and so on for every platform added later), it says so and ends with exit code 70, and no option makes it run there. Building for another processor is never refused. The tests build the platforms of another processor and check that refusal; beyond it nothing is written, tested or measured for a program under processor emulation, and what such a program does when it runs is verified on a machine with its processor only.
   - Legacy platforms pin C89. Future examples: the platform `classic_mac-os9` (big-endian, 32-bit, strict C89, no Windows APIs), added as data, and shader languages such as `hlsl-5.0`, which are targets, each with its own emitter.

## Threads
   - Platforms that support threads get real threads: `System.Threading.Thread`, `lock`, `Interlocked`, `volatile` and `[ThreadStatic]`, with a collector that stops and scans every thread (PortableGC, or a thread-enabled BoehmGC). Where the system can suspend a thread (Windows) the collector suspends the others. Where it cannot (`wasm-2.0`, `nacl-37`, `nacl-37-x86`, `pnacl-37`) the others stop when the collector asks: a program that starts threads polls in its loops and in functions that can call themselves, where an emulated build has its yield checks, and a waiting thread counts as stopped.
   - Platforms without threads get a thread emulation fallback that runs every thread on a single thread: each thread has its own stack where the platform has a stack switch (fibers on Windows), and a limited pure C89 path otherwise (`asmjs`), which reports at run time what it cannot run.
   - `--thread-emulation[=stackful|nested]` forces emulation on any platform, for testing.
   - Emulated builds favour behaving like real threads over speed (a yield check on every loop). Programs that never start a thread keep the fast path: the same C as before, with no checks.
   - With real threads performance comes first: code of a type that another thread runs while the type's static constructor is still running does not wait for it unless `--static-constructor-checks` is given. Emulated builds always wait, as .NET does.
   - Threads wait for each other with `Monitor.Wait`/`Pulse`/`PulseAll` and with events (`ManualResetEvent`, `AutoResetEvent`, `EventWaitHandle`, `ManualResetEventSlim`), with real threads and in both kinds of emulation. `Wait` or `Pulse` without holding the lock throws only with `--argument-checks`; by default it does nothing.

## Tuples
   - Tuples are part of the basic subset: tuple types with or without element names, tuple literals, `default`, element access, deconstruction (`var (a, b) = t`, `(a, b) = (b, a)`, in `foreach`), `==` and `!=`, and conversions element by element.
   - A tuple is a plain value struct, `System.ValueTuple` of `CS2X.CoreLib.C`: no heap allocation, no checks. Element names exist only in C#; `(int a, int b)` and `(int, int)` are one type in IntermediateSyntax, so emitters see ordinary structs and need no tuple support.
   - A tuple has two to seven elements. Only tuples are deconstructed: a `Deconstruct` method is not called (CS2X1008).

## Named arguments
   - Named arguments are part of the basic subset, in any order and on every form of call: methods, constructors and constructor initializers, delegates, local functions, extension methods and indexers. No such call is refused on any target, whatever its arguments do.
   - C# evaluates the arguments in the order they are written and passes them in parameter order. For a call whose arguments are written in another order, `CS2X.IntermediateSyntax` has both forms: the direct one, an ordinary call with the arguments in parameter order, and a lowered one, where compiler-generated locals hold what is passed, evaluated in written order. It always offers the lowered form and never decides: each emitter chooses for each call, in its own code. A call that does not need the lowered form keeps the direct one, with the output and the speed of a call written in parameter order.

## Lowering helpers
   - Where C# writes in one piece what another language has to take apart to keep C#'s order of operations, `CS2X.IntermediateSyntax` provides the lowering help, for every emitter; no emitter works such a form out for itself. A helper has the place in both forms: the direct one, which stays in the method body, and a lowered one, where the parts are separated into compiler-generated locals in the order C# evaluates them. It always offers the lowered form, never decides and knows no target: each emitter chooses for each place, in its own code, and a place that does not need the lowered form keeps the direct one, with the output and the speed it had. Named arguments (above) are one such helper.
   - A write through an indexer or a property with accessors that is more than one call (a compound assignment, `++`, `--`, `??=`, an assignment whose value is used) is another. C# evaluates the receiver, the index arguments in the order they are written, the current value and the right-hand value, each once, and writes last; the lowered form holds the receiver and the index arguments in locals in that order.
   - A value that is tested for null and then used (`??`, `?.`, `?[]`, `??=`) is another. C# reads the value once. The direct form reads a field or an array element where it is, for the test and again for the use, which only another thread can tell from one read; the lowered form reads it once into a local, and an emitter takes it in a program that can start a thread. A variable of the method, and a value that is computed, have one form. `?.` and `?[]` on a member of a value type would give a nullable value type, which the subset does not have: such an expression is a statement or the left side of `??`, and is refused anywhere else (CS2X1010).
   - A deconstruction into targets that are found with something (a field of an object, an array element, an indexer, a property with accessors) is another. C# evaluates what every target is found with, target by target from the left, then the value, and writes the targets last, from the left; the lowered form holds what the targets are found with in locals in that order.
   - A write to a place another thread can reach (a field, an array element, what a by-reference parameter refers to) whose value is used is another: an assignment (`x = node.Count = v`, the write of `x = node.Next ??= v`), and with a built-in operator a compound assignment, `++` and `--` (`x = node.Count += v`, `x = ++node.Count`, `x = node.Count++`). In C# the value is the value that was written, and for `place++` the value the new one was made from: the place is read once at most, before the write. The direct form is the write itself, one node, and a target may take its value from the place or read the place twice (C may read the place again, and a struct that is an object in the target is copied from it), which only another thread can tell; the lowered form reads the place once and takes the value from a local, or from the constant or variable that was written, and an emitter takes it in a program that can start a thread, where its target reads the place. The lowered form of a compound assignment, `++` or `--` also names its one read and its one write of the place: where the target language may make more accesses than are written (an optimizing C compiler adds to the place where it is and reads the sum back), the emitter writes those two as accesses that are made exactly once.
   - A form that every emitter can write as it stands once it is taken apart has one form in `CS2X.IntermediateSyntax` and no choice. An object initializer inside an object initializer (`new Outer { Inner = { A = 1 } }`) is one: the member is read again for every member written into it, as C# does.
   - The value of a deconstruction (`x = (a, b) = t`) is one as well: the tuple of what was written, made after the writes from the values that were written, each held once. No target is read again for it, and it is the same in both forms of the deconstruction.
   - A `throw` that is an expression (`a ?? throw e`, `c ? a : throw e`) is one as well, in the form that costs nothing where nothing is thrown. Where the expression is the whole value of a declaration, of a `return` or of an assignment statement to a variable or to a member of `this`, the test is a statement of its own before it (`if (a == null) throw e;`), the code of a program written without the expression. Anywhere else the `throw` is a call of a method the loader makes, which throws and never returns: nothing is evaluated early, no local is added, and the C emitter tells the compiler that the method never returns (`CS2X_NORETURN`, C11).
   - Lowering is a fundamental part of transpiling. Whenever a C# form of the subset needs lowering help for a target, now or later, an agent adds the helper in `CS2X.IntermediateSyntax` without asking, with tests on every target, and names it in its report. The limit is the core subset principles of this file: a form they exclude gets no helper, and is reported with the line it conflicts with, not built.

## Third-party code
   - A program is compiled against the core library of its target (`CS2X.CoreLib.C`, `CS2X.CoreLib.JS` for JavaScript, `CS2X.CoreLib.Java` for Java, or `CS2X.CoreLib.Python` for Python), which its project references in source.
   - CS2X gains basic language features that fit the subset (tuples and the like). Code that relies on anything else of .NET (reflection, a large library surface, what the subset excludes) is changed to fit CS2X; CS2X is not widened for it.

## Code shared between targets
 - Every target has its own projects: `CS2X.Analyzer.<Target>`, `CS2X.CoreLib.<Target>` and `CS2X.Emitter.<Target>`.
 - Only analyzers share source. What they share lives in the folder `CS2X.Analyzer.Common` (a folder, not a project), and each analyzer project compiles those files as linked files. An analyzer keeps its own version of a file where its target differs too much, instead of bending the shared file with conditionals.
 - Core libraries and emitters share no source. Each `CS2X.CoreLib.<Target>` and each `CS2X.Emitter.<Target>` is complete on its own. A new one may copy from another and adapt the copy; after that the two are kept apart.
 - No project of one target references files inside a project folder of another target.
 - `CS2X.Core`, `CS2X.IntermediateSyntax` and `CS2X.CLI` belong to no target, and every target uses them.

## JavaScript target
 - `--target js` writes a program as one JavaScript file that a browser or node.js runs, with `CS2X.Analyzer.JS`, `CS2X.Emitter.JS` and `CS2X.CoreLib.JS`. It has the same subset and the same performance rule as C: nothing is checked unless an option asks for it.
 - JavaScript platforms are of two kinds. A general platform is a language level (`es-2015`, the default for `--target js`), and the program runs in every engine that has it. An engine platform is one engine from a version on (`chrome-41`, `firefox-40`, `safari-9`, `node-4`): the program runs in that version and in newer ones, and in no other engine. A program started where it cannot run says so and ends with exit code 70. The platform does not choose the target: a JavaScript platform without `--target js`, or any other platform with it, is an error.
 - The collector is the one of the engine. PortableGC and BoehmGC are for C only. No method of `GC` throws: one that returns nothing does nothing, and one that returns a value JavaScript cannot give returns the default of its type (0, false, null). Both are silent, and warn only with `--debug`. A method JavaScript can really support does what it says.
 - The program is always one file: `--multi-file` is refused for JavaScript, for good. For a platform a browser can run, a page that loads the program (`<project>.html`) is written next to it. `--gc`, `--bdwgc`, `--compiler` and the thread options are refused as well. Unsafe code and native code in a project are refused, and so is a program that can start a thread (thread emulation for JavaScript is deferred).
 - `long` and `ulong` are two 32-bit numbers each, wherever a value is: two locals, two fields, two arguments, two array elements. No object is made for a value, nothing needs `BigInt`, and every operation gives what it gives in C. A legacy JavaScript platform that cannot emulate wider integers may fall back to 32 bits (a rule for later: no such platform exists yet).
 - `goto` (labels, `goto case`, `goto default`) is supported: a state loop only in a function that uses `goto`, and a plain labeled `break` or `continue` where that maps.

## Java target
 - `--target java` writes a program as Java source for Java SE on a PC, with `CS2X.Analyzer.Java`, `CS2X.Emitter.Java` and `CS2X.CoreLib.Java`. It has the same subset as C, and nothing is checked unless an option asks for it.
 - Compatibility comes before speed on this target: some performance cost is accepted where it makes the target more compatible, and only minor optimizations that matter are done. Java output is not hyper-optimized, and where a choice is close the more compatible one is taken.
 - The one platform is `java-25` (Java SE 25 and later), the default for `--target java`, and what is built and tested is the installed JDK 25. Workarounds for older Java releases are later work, and so is Android, which is not considered yet. The platform does not choose the target: `java-25` without `--target java`, or any other platform with it, is an error.
 - Every C# type is a `.java` file of its own: `--multi-file` is the only form, and `--single-file` is refused for Java, for good. A namespace is a package in lower case. With `--compiler javac` or `--run` the program is built into one `.jar` with a JDK, found through `CS2X_JDK`, `JAVA_HOME` or `PATH` and never installed or changed by CS2X.
 - Generic types and generic methods are monomorphized from the C# types, as on every target: the generated code uses no Java generics. The primitive types of Java are used for the primitives of C#, and beyond them only the basic Java type system: a struct is a final class that is copied where C# copies the value, and an operator is a plain static method.
 - A `ref` or `out` parameter is boxed: the argument is passed in a small holder object. A field or an array element passed by reference is copied into the holder and copied back when the call ends.
 - The collector is the one of the Java virtual machine. PortableGC and BoehmGC are for C only: `--gc` and `--bdwgc` are refused. Unsafe code and native code in a project are refused.
 - Threads are real Java threads: `System.Threading.Thread`, `lock`, `Monitor`, `Interlocked`, `volatile`, `[ThreadStatic]` and the events. There is no thread emulation for Java, and a Java program always waits for a static constructor that another thread is running: `--thread-emulation` and `--static-constructor-checks` are refused. A program that cannot start a thread pays nothing for threads.
 - `goto` (labels, `goto case`, `goto default`) is supported as for JavaScript: a state loop only in a method that uses `goto`, and a plain labeled `break` or `continue` where that maps.

## Python target
 - `--target python` writes a program as one Python file that Python 3 or Python 2.7 runs, with `CS2X.Analyzer.Python`, `CS2X.Emitter.Python` and `CS2X.CoreLib.Python`. It has the same subset and the same performance rule as C: nothing is checked unless an option asks for it.
 - One emitter and one core library serve both languages. The platforms are `python-3.4` (Python 3 from version 3.4 on, the default for `--target python`) and `python-2.7` (Python 2.7), on a PC. What is made from the C# is the same text for both, in the syntax the two share; only the hand-written runtime has parts for one or the other. A program started by the other Python says so and ends with exit code 70. The platform does not choose the target: a Python platform without `--target python`, or any other platform with it, is an error.
 - Speed comes first, and exactness where programs rely on it. The rule for targets other than C applies ("Performance & Size Options"): no rare case of a primitive feature makes this target slower, and each difference is documented. So a `float` is a `double` inside, and a floating-point division by zero is Python's own error. Integer arithmetic is not a rare case: `int`, `long` and the others wrap as in C#.
 - The program is always one file: `--multi-file` is refused for Python, for good, and `--single-file` is taken and changes nothing. Python is not compiled: `--compiler` is refused, and `--run` runs the program with the Python of its platform, found through `CS2X_PYTHON3` or `CS2X_PYTHON2`, the registry of Windows or `PATH`, and never installed or changed by CS2X.
 - Generic types and generic methods are monomorphized from the C# types, as on every target. A struct is a class that is copied where C# copies the value. A `ref` or `out` parameter is passed in a list of one element; a field or an array element passed by reference is copied into it and copied back when the call ends.
 - The checks are explicit, as on JavaScript: an option writes its check where the C# has the operation, and a default build has none. Without a check, what Python finds by itself is an error of Python, which no `catch` of the program sees.
 - The collector is the one of Python. PortableGC and BoehmGC are for C only: `--gc` and `--bdwgc` are refused. No method of `GC` throws: `GC.Collect` asks Python for a collection, and a method that returns a value Python cannot give returns 0, silently, and warns only with `--debug`. Unsafe code and native code in a project are refused.
 - Threads are real Python threads: `System.Threading.Thread`, `lock`, `Monitor`, `Interlocked`, `volatile`, `[ThreadStatic]` and the events. There is no thread emulation for Python, and no option makes code of a type wait for the static constructor of its own type that another thread is running: `--thread-emulation` and `--static-constructor-checks` are refused. A program that cannot start a thread pays nothing for threads.
 - `goto` (labels, `goto case`, `goto default`) is supported: a state loop only in a function whose `goto` needs one, and a block or a loop that runs once where that maps.
 - The tests run every program for both platforms, each with its own Python, and are skipped for a platform whose Python is not found. Where a program prints something else on Python because of a documented difference, its folder has `expected.python.txt` (and `exitcode.python.txt`), used for this target only.

## PortableGC

PortableGC is the default collector. BoehmGC remains an option on the same `cs2x_gc_*` seam (`--gc boehm`).

PortableGC is a first-party collector with its own source in `CS2X.CoreLib.C`. It is another `cs2x_gc_<name>.c` adapter on the existing seam (`cs2x_gc_init`, `cs2x_gc_alloc`, `cs2x_gc_alloc_atomic`, `cs2x_gc_collect`, `cs2x_gc_heap_size`, `cs2x_gc_collection_count`, and the thread and stack hooks). BoehmGC stays a separate adapter. PortableGC does not call, wrap, configure, or compile against Boehm.

The heap is precise and does not move. How the roots in running code are found is decided by the platform: one way for each platform, and no option changes it. Registers and stacks are scanned conservatively on every platform whose programs can read them. A shadow stack is used only on a platform that cannot run without one (`asmjs` and `wasm-2.0`). EmbeddedGC is deferred and is not this design.

- **Heap.** Segregated free lists by size class, plus a large-object path for allocations that do not fit a class. Both `cs2x_gc_alloc` and `cs2x_gc_alloc_atomic` return zeroed memory. Each block has a mark bitmap, and the sweep rebuilds the free lists, one block at a time when cells of its size are needed. Mark-sweep only: reference stores stay plain stores, with no write barrier, read barrier, generation, or compaction. A non-moving heap keeps a stack root valid.
- **Precise mark.** Every object starts with a `cs2x_type*`. Objects marked `CS2X_TYPE_ATOMIC` (strings, primitive arrays, reference-free instances) are skipped. For every other type the emitter records a pointer bitmap with the type info it already emits: one bit per pointer-sized slot, set when that slot holds a heap reference. BoehmGC ignores the bitmap. Reference arrays are scanned by length: `length` pointers at `data_offset`. A delegate contributes its `target` slot. A box contributes the reference fields of its value. A pointer that falls outside a collected block is ignored, which leaves string literals (immortal static data with the layout of `cs2x_string`) and vtables in place. Static fields are C globals; the emitter records the addresses of those that hold references in a table, and they are roots.
- **Other roots.** The runtime's own reference globals (the current exception, the thread list, and monitors), plus the stacks below.
- **Register scanning: every platform that can.** A platform whose programs can read their own stack and registers is scanned this way and no other way, with one backend per CPU and OS, the simplest that fits it. Windows x86 and Windows x64 were the first backends, Native Client (`nacl-37`, `nacl-37-x86`, `pnacl-37`) has one, and each new CPU and OS gets its own. The thread that entered the collector is scanned from its stack pointer to its stack base. The C call has already spilled caller-saved registers. Callee-saved registers are captured with `setjmp` into a buffer inside that stack range, which is C89, and the stack scan sees them there. Another real thread is stopped. Where the system can suspend it (Windows), all its registers, the vector registers included, are read from that platform's thread context, and those registers and its stack are scanned. Where it cannot (Native Client), the thread stops itself when asked, at a poll or in a wait: it stores its registers on its own stack with `setjmp`, and the collector scans that stack from there to its base. An emulated thread keeps the stack range already reported through `cs2x_gc_scan`; the switch has spilled its registers onto that stack. A program that never starts a thread keeps the fast path: collection runs only inside an allocation or an explicit collect, with no lock and no shadow stack.
- **Shadow stack: only platforms that require it.** A platform whose programs cannot read their own stack (`asmjs` and `wasm-2.0`) traces a shadow stack and does not scan raw stack words or registers. The emitter stores each live heap reference into the shadow stack across every call that can collect. A slot is not cleared when its reference dies: it holds the object until it is written again or the function returns. `longjmp` does not restore the shadow-stack top, so each try frame saves it and restores it. With real threads (`wasm-2.0`) every thread has its own shadow stack, and all of them are traced once every thread has stopped. The platform turns it on, and it is PortableGC's: these platforms have no other collector. It is not a user option: there is no `--shadow-stack`, a platform that scans its stack never emits it, and it is tested only on the platforms that have it.
- **When to collect.** Honor the platform target's least allocation between collections: 1 MB on Windows targets, the collector's own rule elsewhere. Generated C does not depend on that number.
- **Threads.** Real-thread suspension reads the register context of the target's backend above. Windows x86 and Windows x64 are the first of those contexts. A platform that cannot suspend a thread (`wasm-2.0`, Native Client) has no context to read: its threads are asked to stop and stop themselves, at a poll in generated code or in a wait of the thread runtime, and the collector starts once all have. The build with no threads takes no lock on allocation and has no polls. Emulated threads share this collector and report their stacks as they do today.
- **C89.** The collector, and the shadow-stack spills on a platform that has them, compile as C89. CPU-specific context reads sit behind the target macros the runtime already uses.
- **Default.** A build uses PortableGC unless it asks for BoehmGC with `--gc boehm`. The BoehmGC adapter stays in place and unchanged, as that option, for the platforms BoehmGC is allowed on (next point). BoehmGC's source is the official repository `https://github.com/bdwgc/bdwgc` at a stable release tag, which `ThirdParty/fetch-bdwgc.ps1` names together with the commit of that tag. CS2X uses that release as it is: there is no fork of BoehmGC and no patch to it, and a bug in BoehmGC that blocks something is reported, not patched. To move to a newer stable release the script is given its tag and commit, CS2X is built and the suite is run under `CS2X_TEST_GC=boehm`.
- **BoehmGC platforms.** BoehmGC is for the PC only: the platforms of one list, `PlatformCatalog.AllowsBoehm`, which are Windows, macOS and Linux. Every hosted platform (`wasm-2.0`, `asmjs`, `nacl-37`, `nacl-37-x86`, `pnacl-37`) and every platform that is added has PortableGC only, until a rule here puts it on the list. `--gc boehm` is refused for such a platform before any C is written, with a message that names PortableGC, and nothing is written, built or tested for BoehmGC there.
- **Tests.** The whole suite runs under PortableGC. With the environment variable `CS2X_TEST_GC=boehm` it runs under BoehmGC for the platforms BoehmGC is allowed on, and the tests that build programs for any other platform are not part of that run: a new platform is tested with PortableGC only. `CS2X_TEST_GC_STRESS=n` builds the test programs with a collection every n allocations. The shadow stack is tested on `asmjs` and `wasm-2.0`, where every test application also runs with a collection at every allocation.

## Build & Tooling

- .NET 10
- Visual Studio 2026, Passenger, Rider, or VS Code are acceptable.
- IDE output generation is supported for Visual Studio first (planned, not yet implemented). Support for other IDEs can be added later.
- Prefer clear project structure that matches the primary libraries listed above.
- `DOCS.md` lists every `cs2x` command and argument. Update it, and the text of `cs2x --help`, in the same change whenever a command or argument is added, removed or changes meaning. `DocsTests` fails when the two and the code disagree.

## When in Doubt

Stay inside the Phase 1 boundary: **C (C89 baseline) + PortableGC and BoehmGC + basic C# subset**, the JavaScript target as "JavaScript target" specifies it, the Java target as "Java target" specifies it, and the Python target as "Python target" specifies it.  
PortableGC, specified under "PortableGC", is the default collector and BoehmGC remains an option. EmbeddedGC is deferred.  
If a feature is not required for the current step, defer it and note the deferral in a comment or issue rather than implementing it early.
