# AGENTS.md

Instructions for AI agents working on CS2X.

## Project Overview

CS2X is a C# subset compiler (powered by Roslyn) that transpiles to non-.NET languages and platforms.  
It uses a modified type system and produces a single native binary. All source must be available at compile time.

**Primary long-term goals** (from README):
- Transpile a C# subset suitable for GPU programs and other non-.NET targets.
- Interfaces are treated as Type Classes: methods generate monomorphic permutations based on arguments (similar to generics). No casting to interfaces.
- Primitives can represent non-standard bit widths on special targets (e.g. 10/12/16-bit bytes).
- Properties are compiled as fields (getter/setter only; no other accessors).
- Only basic C# features are supported. No async, LINQ, pattern matching, record structs, lambdas, etc.
- Supported basics include operators, extension methods, delegates, closures, virtual methods, foreach and try/catch/finally/using (implimented with jmp_buf, setjmp etc) etc.
- CS2X.IntermediateSyntax is the central, language-agnostic pre-processed representation loaded from Roslyn syntax.
- Emitters lower IntermediateSyntax to the target language.
- CS2X.CoreLib.* provides highly optimized, target-specific core libraries.

## Current Focus (Phase 1)

Agents must prioritize the following. Everything else is deferred.

- **Target language**: C only, with C89 as the baseline.  
  It is the most capable initial target and the foundation for later backends.  
  The C emitter supports producing either a single `.c` file or multiple `.c` files with headers.  
  When targeting MSVC, `/bigobj` is allowed.  
  Do not implement CC65, SDCC, z88dk, Intellivision, Java, JS, HLSL, GLSL, or any other emitter yet.

- **Garbage Collector**: BoehmGC only.  
  The C emitter is designed to have a pluggable GC. Implement and wire up BoehmGC.  
  PortableGC and EmbeddedGC are out of scope for now.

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

## Architecture Rules

1. All compilation flows through `CS2X.IntermediateSyntax`.  
   Emitters never consume raw Roslyn syntax trees directly.

2. One binary output. No multi-binary generation.  
   The C emitter may produce either a single `.c` file or multiple `.c` files with corresponding headers.

3. Source must be fully available. Do not design for partial compilation or external libraries that cannot be seen by the compiler.

4. Type system modifications (Type Classes for interfaces, custom primitive sizes, memory-pool attributes, etc.) should be modeled in IntermediateSyntax so later emitters can reuse them.

5. The C emitter and `CS2X.CoreLib.C` must produce code that compiles as C89 (plus a 64-bit integer type) on every target, may use newer C where the platform target allows it, and works with BoehmGC.

6. When targeting MSVC, the C emitter may use `/bigobj` to support larger object files.

## What Agents Should Do

- Implement and stabilize the C emitter path end-to-end (IntermediateSyntax → C source → binary linked with BoehmGC).
- Keep the C analyzer (`CS2X.Analyzer.C`) strict: reject unsupported features early with clear errors.
- Prefer and impliment C89 compatability but allow C99 or higher for newer targets if it helps solve issues or performance. C89 will be needed for some legacy platforms, so the same generated C must still compile as C89 (newer C only behind macros).
- Document any C89-specific lowering decisions inside the emitter or IntermediateSyntax comments.
- Write tests that compile small C# programs to C and verify they run correctly with BoehmGC.

## What Agents Must Not Do (Yet)

- Do not implement other garbage collectors.
- Do not implement SIMD, `stackalloc`, or other advanced unsafe features.
- Do not start other language backends (Java, JS, shader languages, 6502, Z80, Intellivision, etc.).
- Do not add async, LINQ, pattern matching, records, lambdas, or any other advanced C# feature.
- Do not optimize for platforms that require non-standard primitive sizes or multiple memory pools yet (those attributes can be parsed but should not drive special code generation).

## Performance & Size Options
   - Maximum performance is the default for all CS2X targets: checks and safety features are opt-in.
   - Bounds checks, null checks, stack nulling (memory zeroing) and other exception-throwing runtime checks are off by default. Only options to enable them exist, solution-wide, independent of project settings.
   - SIMD support: compile IL paths in multiple ways depending on target architecture compatibility. (Future work, not in scope yet: do not implement SIMD until it is removed from the excluded features listed above.)

## Platform Targets
   - CS2X is a platform targeter: `--target <name>` names the platform a program is built for, and every emitter chooses what is best for that platform (language level, compiler flags, API use). Without `--target` the host machine is targeted.
   - A target is a name, a version and a kind (`win-11`, `win-10-x86`). The model lives in `CS2X.Core` and has no emitter-specific fields; OS and CPU facts belong to native-platform targets only. Platform targets are not emitters, and an emitter says which targets it supports.
   - Initial targets: `win-xp`, `win-7`, `win-10`, `win-11`, defined from the platform's documentation.
   - For the C emitter the target decides the C standard and the CPU baseline. The baseline is never raised above what the platform guarantees, and using it is not SIMD support.
   - The target also sets the least a program allocates between two garbage collections: 1 MB on Windows targets, the collector's own rule elsewhere, so small platforms keep small heaps. The generated C does not depend on it.
   - Legacy targets pin C89. Future examples: `classic_mac-os9` (big-endian, 32-bit, strict C89, no Windows APIs) and shader languages such as `hlsl-5.0`, each added as data plus, where needed, its own emitter.

## Threads
   - Targets that support threads get real threads: `System.Threading.Thread`, `lock`, `Interlocked`, `volatile` and `[ThreadStatic]`, with a thread-enabled BoehmGC.
   - Targets without threads get a thread emulation fallback that runs every thread on a single thread: each thread has its own stack where the platform has a stack switch (fibers on Windows), and a limited pure C89 path otherwise, which reports at run time what it cannot run.
   - `--thread-emulation[=stackful|nested]` forces emulation on any target, for testing.
   - Emulated builds favour behaving like real threads over speed (a yield check on every loop). Programs that never start a thread keep the fast path: the same C as before, with no checks.
   - With real threads performance comes first: code of a type that another thread runs while the type's static constructor is still running does not wait for it unless `--static-constructor-checks` is given. Emulated builds always wait, as .NET does.
   - Threads wait for each other with `Monitor.Wait`/`Pulse`/`PulseAll` and with events (`ManualResetEvent`, `AutoResetEvent`, `EventWaitHandle`, `ManualResetEventSlim`), with real threads and in both kinds of emulation. `Wait` or `Pulse` without holding the lock throws only with `--argument-checks`; by default it does nothing.

## Build & Tooling

- .NET 10
- Visual Studio 2026, Passenger, Rider, or VS Code are acceptable.
- IDE output generation is supported for Visual Studio first (planned, not yet implemented). Support for other IDEs can be added later.
- Prefer clear project structure that matches the primary libraries listed above.

## When in Doubt

Stay inside the Phase 1 boundary: **C (C89 baseline) + BoehmGC + basic C# subset**.  
If a feature is not required for that baseline, defer it and note the deferral in a comment or issue rather than implementing it early.
