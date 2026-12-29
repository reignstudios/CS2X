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
* The examples below are a quick tour: [DOCS.md](DOCS.md) and `cs2x --help` have every command and option
```sh
#C, the default output: write it, build it, run it
cs2x App                                 #write C for this machine to App/obj/cs2x and build an executable with the first C compiler found
cs2x App --output-type exe-source        #write the C and build nothing (no C compiler is needed)
cs2x App --run                           #the same, and run it
cs2x App -c clang --run -- one two       #build it with Clang (or gcc, msvc), and run it with two arguments
cs2x App -c msvc-14.44                   #a C compiler of one version: gcc-14, clang-20, msvc-14 (the newest 14.x), msvc-14.44; never another one
cs2x App --checks --debug --run          #every check on (null, bounds, casts, ...) and not optimized, for debugging
cs2x App -c clang --optimization-level 3 #-O3 in place of -O2 (GCC and Clang); the levels are 0 to 3
cs2x App -c auto --gc boehm              #BoehmGC in place of PortableGC (fetch its source first: ThirdParty/fetch-bdwgc.ps1 or .sh)
cs2x App --multi-file -o out             #one .c file and header per C# type in place of one .c file, written to out
cs2x App.slnx --project Game             #one program of a solution that has several
cs2x App --configuration debug           #read the projects in the C# configuration Debug (DEBUG is defined); the output is built the same

#C as LLVM IR, compiled by the LLVM JIT where the program is started (Clang, Windows x64)
cs2x App --llvm-jit --run                #build the bitcode, a launcher that compiles it for the processor it runs on and caches the result, and run it
cs2x App --llvm-jit --optimization-level 3 -o out   #the same at -O3, written to out

#What it runs on, what it is made for, and the compiler: the same three options for every output
cs2x App --platform win-11 --arch arm64 -c msvc      #Windows 11 on ARM64, built with Visual C++
cs2x App --platform win-xp --arch x86 -c msvc        #Windows XP on 32-bit x86 (C89)
cs2x App --platform linux-standard-6 --arch riscv64 --output-type exe-source  #C for another system and processor; leave --output-type out where a compiler for it is installed
cs2x App --platform wasm-2.0 --run                   #C compiled to WebAssembly with emcc (Emscripten), and run by node.js

#SIMD (off by default; nothing checks that the processor has what is named)
cs2x App -c auto --simd-level x86-64-v3  #AVX2 (x86-64-v1 is SSE2, x86-64-v4 is AVX-512)
cs2x App -c auto --simd-level armv8-a    #NEON, on ARM64 (armv9-a is ARMv9; rv64gcv is the RISC-V vector extension)
cs2x App -c auto --simd-level armv8-a --simd-extension sve2            #the same, with SVE2, which a processor may lack
cs2x App -c auto --simd-level x86-64-v3 --simd-extension aes,sha       #a level with instructions a processor of it may lack
cs2x App -c auto --simd-level x86-64-v3 --simd-vector vector128=sse2   #one vector type on another instruction set than the level gives it

#Java, JavaScript, Python and BrightScript: the compiler names the output
cs2x App -c javac                        #write Java and build App.jar (needs a JDK 25 or later)
cs2x App -c javac --run                  #build App.jar and run it
cs2x App -c javac --output-type exe-source #write the Java source and build nothing
cs2x App -c js                           #write JavaScript (App.js and a page that loads it)
cs2x App -c js --platform es6 --run      #the same with its platform written out (es6, the default and the only JavaScript platform so far), run with node.js
cs2x App -c js-chrome-41                 #write JavaScript for Chrome 41 and later only
cs2x App -c cpython --run                #write Python 3 (App.py) and run it
cs2x App -c cpython-2.7 --run            #write Python 2.7 and run it
cs2x App -c brightscript                 #write a Roku channel (manifest, source/App.brs and App.zip)
cs2x App -c brightscript --run           #write the channel and run it in brs-node

#Shaders: a project of shader classes; --target is the graphics API and its version, --arch the version of the shader language
cs2x Shaders -c fxc --target d3d-11                          #HLSL for Direct3D 11, compiled with fxc
cs2x Shaders -c fxc --arch hlsl-3.0 --target d3d-9           #HLSL 3.0 for Direct3D 9
cs2x Shaders -c fxc-9.29 --target d3d-9                      #the same with the fxc of the DirectX SDK of June 2010, named by its version as fxc-10.0.22621 and dxc-1.9 are
cs2x Shaders -c fxc --arch-vs hlsl-3.0 --arch-ps hlsl-2.0    #Direct3D 9 with one version for the vertex shaders and another for the pixel shaders
cs2x Shaders -c dxc --target vulkan-1.2                      #HLSL, compiled with dxc to SPIR-V for Vulkan 1.2
cs2x Shaders -c driver --target opengl-3.3                   #GLSL for OpenGL 3.3, which the driver compiles
cs2x Shaders -c driver --target gles-3.0                     #GLSL ES for OpenGL ES 3.0 and WebGL 2
cs2x Shaders -c glslc --target vulkan-1.0                    #GLSL, compiled with glslc to SPIR-V for Vulkan 1.0
cs2x Shaders -c metal --target metal-2.3                     #Metal Shading Language for Metal 2.3 (macOS 11), compiled with Apple's metal and metallib
cs2x Shaders -c fxc --target d3d-11 --output-type source     #write the HLSL and compile nothing

#What cs2x has, and what it found on this machine
cs2x targets                             #the outputs, and the compiler that names each
cs2x platforms                           #the platforms and their processors
cs2x toolchains                          #the C compilers and their versions, JDK, Pythons, brs-node and shader compilers that were found
cs2x --help                              #every option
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
* For the Micro runtime (no GC, objects are freed with GC.Free), reference CS2X.CoreLib.C.Micro and CS2X.Analyzer.C.Micro in place of the two above: `cs2x` needs no option for it
