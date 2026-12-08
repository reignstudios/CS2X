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

- **Target**: C89 only.  
  It is the most capable initial target and the foundation for later backends.  
  The C89 emitter supports producing either a single `.c` file or multiple `.c` files with headers.  
  When targeting MSVC, `/bigobj` is allowed.  
  Do not implement CC65, SDCC, z88dk, Intellivision, Java, JS, HLSL, GLSL, or any other emitter yet.

- **Garbage Collector**: BoehmGC only.  
  The C89 target is designed to have a pluggable GC. Implement and wire up BoehmGC.  
  PortableGC and EmbeddedGC are out of scope for now.

- **Language features**: Basic C# subset only.  
  Do **not** implement SIMD, `stackalloc`, advanced pointer features, or any other “capable target” extras yet.  
  These will be added later once the C89 + BoehmGC baseline is solid.

- **Libraries to focus on**:
  - `CS2X.Core` – compiler library
  - `CS2X.CLI` – command-line interface
  - `CS2X.IntermediateSyntax` – Roslyn → pre-processed subset
  - `CS2X.Analyzer.C` – C# syntax analyzer that limits unsupported features for the C emitter
  - `CS2X.CoreLib.C` – C89-specific core library (optimized for the C emitter)

## Architecture Rules

1. All compilation flows through `CS2X.IntermediateSyntax`.  
   Emitters never consume raw Roslyn syntax trees directly.

2. One binary output. No multi-binary generation.  
   The C89 emitter may produce either a single `.c` file or multiple `.c` files with corresponding headers.

3. Source must be fully available. Do not design for partial compilation or external libraries that cannot be seen by the compiler.

4. Type system modifications (Type Classes for interfaces, custom primitive sizes, memory-pool attributes, etc.) should be modeled in IntermediateSyntax so later emitters can reuse them.

5. The C89 emitter and `CS2X.CoreLib.C` must produce code that is portable C89 and works with BoehmGC.

6. When targeting MSVC, the C89 emitter may use `/bigobj` to support larger object files.

## What Agents Should Do

- Implement and stabilize the C89 emitter path end-to-end (IntermediateSyntax → C89 source → binary linked with BoehmGC).
- Keep the C analyzer (`CS2X.Analyzer.C`) strict: reject unsupported features early with clear errors.
- Prefer simple, correct, and debuggable C89 output over clever optimizations.
- Document any C89-specific lowering decisions inside the emitter or IntermediateSyntax comments.
- Write tests that compile small C# programs to C89 and verify they run correctly with BoehmGC.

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

## Build & Tooling

- .NET 10
- Visual Studio 2026, Passenger, Rider, or VS Code are acceptable.
- IDE output generation is supported for Visual Studio first. Support for other IDEs can be added later.
- Prefer clear project structure that matches the primary libraries listed above.

## When in Doubt

Stay inside the Phase 1 boundary: **C89 + BoehmGC + basic C# subset**.  
If a feature is not required for that baseline, defer it and note the deferral in a comment or issue rather than implementing it early.
