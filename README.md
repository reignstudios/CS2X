# <a href="https://discord.gg/QmJEGER9An"><image src="https://theme.zdassets.com/theme_assets/678183/cc59daa07820943e943c2fc283b9079d7003ff76.svg"/></a>

# CS2X
C# subset compiled to non .NET languages or platforms. (Powered by Roslyn)<br>
NOTE: <a href="https://github.com/reignstudios/IL2X">IL2X</a> is a feature rich .NET AOT runtime if you're looking for that.<br>
See [Docs](DOCS.md) for usage!

## Support

If CS2X is useful to you, consider sponsoring the project.  
Sponsorships help cover development time, infrastructure, and ongoing maintenance.

[Sponsor Reign-Studios on GitHub](https://github.com/sponsors/reignstudios)

## Goals
This project will focus on transpiling a C# subset with a modified type system.
* Interfaces are compiled and considered as Type Classes only where methods generate permutations based on whats passed into them similar to generics (no casting to them).
* Primitives like byte, int etc can represent other bit-sizes for special targets. Example: 16-bit, 12-bit or 10-bit bytes
* Primitives fields like short can have attributes to configure memory pool they live in if embedded/legacy platform have more than one. Or if memory pool masks bits in storage etc, such as the Intellivision
* Properties compile and are considered as fields and only support getter/setter as access modifiers only.
* All source must be avaliable to compile an executable
* Only a single binary is produced
* CS2X.IntermediateSyntax loads Roslyn C# syntax only into a pre-processed language subset
* Emitters like CS2X.Emitter.C etc, take CS2X.IntermediateSyntax and lower it if needed depending on language target.
* CS2X.CoreLib.C etc target their emitter specific requirements and highly optimized for that language target
* C89 target has a plugable GC supporting a BoehmGC, PortableGC or EmbeddedGC
* Advanced C# features are not supported. Only the basics. No async, Linq, pattern-matching, record structs or lambdas etc.
* Common features are supported like operators, extension methods, delegates, closures, virtual methods, threads, try/catch/finally/using etc
* For capable targets, C# features will include SIMD, pointers, stackalloc etc
* Targets that don't support unsafe code like JS, Java or Python will give compiler errors if unsafe is used
* Emitters for C89 supports producing a single .c file or multiple .c files with headers
* Embedded support to store/read string literals from ROM
---
* Native performance, faster or as close as we can get
* C89+: modern, legacy and embedded platforms (x86, x64, MIPS, SPARK, RISC-V, PPC, 68k, AVR, etc)
* CC65: 6502 platforms (Atari, C64, NES, Apple II, etc)
* SDCC: Many targets (ColecoVision, etc)
* z88dk: Z80 platforms
* Assembly: CP1610 (Intellivision)
* Retarget: Custom assembly targets (FPGA CPU, 16bit bytes, etc)
* Custom Standard lib(s) for various targets.
* Other lang targets: Java, JS, Python, ActionScript, etc (portability or framework targeting through CS2X.IntermediateSyntax)

* HLSL (DirectX Shader Assembly Language) [D3D9.0c +]
* ALS (DirectX Shader Assembly Language) [D3D8.0 - D3D9.0c]
* GLSL (OpenGL shading language) [OpenGL2.0 / GLES2 +]
* ARB (ARB assembly language) [legacy / homebrew systems]
* CG (Cg programming language) [PSVita, Nvidia / other]
* PSSL (PlayStation Shader Language) [PS4]
* MSL (Metal Shading Language) [macOS / iOS]
* AGAL (Adobe Graphics Assembly Language)

## Primary Project libraries
* CS2X.Core: Compiler lib
* CS2X.CLI: CLI interface for CS2X.Core
* CS2X.IntermediateSyntax: Agnostic pre-processed language subset
* CS2X.Emitter.C/JS/Java/Python: Emitter logic for CS2X.IntermediateSyntax
* CS2X.Analyzer.C/JS/Java/Python: C# syntax analyzer to limit unsupported features
* CS2X.CoreLib.C/JS/Java/Python: CoreLib subset for Emitters

## Building
* Prerequisites
	* VS 2026, Rider, Passenger, vscode, etc
	* .NET 10

### Pull-Requests
* I will only accept pull-requests that have been gone over with Claude Fable 5.2+ (this may change later)
* If you have a pull-request that seems good but no Claude Fable access, I can help review it if it seems like a good feature