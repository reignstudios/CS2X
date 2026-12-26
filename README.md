# <a href="https://disboard.org/s/bgESoIRL"><image src="https://theme.zdassets.com/theme_assets/678183/cc59daa07820943e943c2fc283b9079d7003ff76.svg"/></a>
<a href="https://reign-studios.com/">reign-studios.com</a>

# CS2X
C# subset compiled to non .NET languages or platforms. (Powered by Roslyn)<br>
NOTE: <a href="https://github.com/reignstudios/IL2X">IL2X</a> is a feature rich .NET AOT runtime if you're looking for that.<br>
See [Docs](DOCS.md) for usage, and the [Spec](SPEC.md) for how the CS2X runtime differs from the other C# runtimes!

## Support

If CS2X is useful to you, consider sponsoring the project. This project along with IL2X costs a lot to make and maintain.<br>
Sponsorships help cover development time, infrastructure, and ongoing maintenance.

[Sponsor Reign-Studios on GitHub](https://github.com/sponsors/reignstudios)

## CS2X Subset & Runtime differences
This applies to the main runtime feature set
* Interfaces are compiled and considered as Type Classes only where methods generate permutations based on whats passed into them similar to generics (no casting to them).
* A property without accessor bodies is compiled as a field; one with accessor bodies is methods.
* All source must be avaliable to compile an executable
* Only a single binary is produced (with the exception of Clang => IR => LLVM-JIT)
* CS2X.IntermediateSyntax loads Roslyn C# syntax only into a pre-processed language subset and custom object model
* Emitters like CS2X.Emitter.C, CS2X.Emitter.JS etc, take CS2X.IntermediateSyntax and lower it if needed depending on language target
* CS2X.CoreLib.C, CS2X.CoreLib.JS etc target their emitter specific requirements and are highly optimized for that language target
* C89+ target has a plugable GC supporting PortableGC, EmbeddedGC or BoehmGC
* Advanced C# features are not supported. Only the basics. No async, Linq, pattern-matching, record structs or lambdas etc.
* Common features are supported like operators, extension methods, delegates, closures, virtual methods, threads, try/catch/finally/using etc
* For capable targets, C# features will include SIMD, pointers, stackalloc etc
* Targets that don't support Native Threads support a limited Thread Emulation system
* Targets that don't support unsafe code like JS, Java or Python will give compiler errors if unsafe is used
* Emitters for C89+ supports producing a single .c file or multiple .c files with headers
* Embedded support to store/read string literals from ROM
* Primitives like byte, int etc can represent other bit-sizes for special targets. Example: 16-bit, 12-bit or 10-bit bytes
* Primitive fields like short can have attributes to configure memory pool they live in if embedded/legacy platform have more than one. Or if memory pool masks bits in storage etc, such as the Intellivision

## CS2X Micro Subset & Runtime differences
This applies to the Micro runtime feature set (everything here is a subset of the normal CS2X runtime)
* Micro is a C89+ only subset for ultra low end systems or zero overhead situations and uses a special
* No GC: Allocate as normal "new" but to free you must use GC.Free(...) method
* The Micro CoreLib specifically deals with GC.Free(...) situations for you, like with strings etc
* try/catch/finally are not supported. Any exception crashes the executable
* Targets that don't support Native Threads support a limited Thread Emulation system

## Shader Langs
This applies to the Shader runtime features (everything here is a special feature set)

## Goals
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

### How to use
* All C# source must be avaliable (App.csproj or App.sln/slnx)
* Look at DOCS.md for more commands
```sh
cs2x App -c auto                         #build an executable for this machine with the first compiler found (SIMD stays off by default)
cs2x App -c auto --simd-level x86-64-v1  #the same, with SSE2 (every x64 processor)
cs2x App -c auto --simd-level x86-64-v3  #the same, with AVX2
cs2x App -c auto --simd-level x86-64-v4  #the same, with AVX-512
cs2x App -c auto --simd-level armv8-a    #the same, with NEON (every ARM64 processor)
cs2x App -c auto --simd-level armv9-a    #the same, for a processor of ARMv9 (still NEON; SVE is an extension)
cs2x App -c auto --simd-level armv8-a --simd-extension sve2            #the same, with SVE2, which a processor may lack
cs2x App -c auto --simd-level x86-64-v3 --simd-extension aes,sha       #a level with instructions a processor of it may lack
cs2x App -c auto --simd-level x86-64-v3 --simd-vector vector128=sse2   #one vector type on another instruction set than the level gives it
cs2x App -c auto --simd-level rv64gcv    #the same, with the RISC-V vector extension
cs2x App -c clang                        #build it with Clang
cs2x App -c msvc                         #build it with Visual C++
cs2x App --run                           #build it with the first compiler found, and run it
cs2x App -c clang --run             	   #build it with specific compiler
cs2x App --platform win-11 --arch arm64 -c msvc   #what it runs on, what it is made for, and the compiler: the same three options for every output
cs2x App -c javac                        #write Java and build MyApp.jar (the compiler names the output)
cs2x App -c javac --run                  #build MyApp.jar and run it
cs2x App -c javac --source-only          #write the Java source and build nothing
cs2x App -c js                           #write JavaScript (one .js file and a page that loads it)
cs2x App -c js --run                     #write JavaScript and run it with node.js
cs2x App -c js-chrome-41                 #write JavaScript for Chrome 41 and later only
cs2x App -c cpython                      #write Python 3 (one .py file)
cs2x App -c cpython-2.7 --run            #write Python 2.7 and run it
cs2x App -c brightscript                 #write a Roku channel (manifest, source/MyApp.brs and MyApp.zip)
cs2x App -c brightscript --run           #write the channel and run it in brs-node
cs2x Shaders -c fxc --arch hlsl-3.0      #write the shaders of a project as HLSL 3.0 and compile them with fxc
cs2x Shaders -c dxc --arch hlsl-6.0 --target d3d   #HLSL 6.0, compiled with dxc for Direct3D
cs2x Shaders -c dxc --arch hlsl-6.0 --target vulkan   #the same HLSL, compiled with dxc to SPIR-V for Vulkan
cs2x Shaders -c driver --arch glsl-3.30 --target opengl   #write the shaders as GLSL 3.30, which the OpenGL driver compiles
cs2x Shaders -c driver --arch glsl-es-3.00 --target opengl   #GLSL ES 3.00, for OpenGL ES and WebGL 2
cs2x Shaders -c glslc --arch glsl-4.50 --target vulkan   #GLSL 4.50, compiled with glslc to SPIR-V for Vulkan
```
* Configure .csproj to be CS2X compatible targeting the language emitter of choice
* For existing code bases, simply create a new project and link files
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <NoStdLib>true</NoStdLib>
    <DisableImplicitFrameworkReferences>true</DisableImplicitFrameworkReferences>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\CS2X\CS2X.CoreLib.C\CS2X.CoreLib.C.csproj" />
    <ProjectReference Include="..\CS2X\CS2X.Analyzer.C\CS2X.Analyzer.C.csproj"
                      OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```