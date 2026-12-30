# CS2X command line and core library

This file lists every command and argument of `cs2x` as they are now, and then what the core library does differently from the library of .NET. It is changed together with the command line, so it should always match `cs2x --help`. What the language does differently from C# is in `SPEC.md`.

`cs2x` is the program the project `CS2X.CLI` builds: `dotnet build CS2X.CLI -c Release` writes it to `CS2X.CLI/bin/Release/net10.0`, as `cs2x.exe` on Windows and `cs2x` elsewhere. It runs from that folder, which also holds the libraries it needs; to call it as `cs2x` from anywhere, put the folder on `PATH`.

## Commands

| Command | What it does |
|---|---|
| `cs2x <project.csproj \| solution.sln \| solution.slnx \| directory> [options] [-- program arguments]` | Transpiles a C# project to C, or to what the compiler named with `--compiler` takes: JavaScript with `--compiler js`, Java with `--compiler javac`, Python with `--compiler cpython`, BrightScript with `--compiler brightscript`, and the shaders of a project to HLSL with `--compiler fxc` or `dxc`, to GLSL with `--compiler driver` or `glslc`, or to the Metal Shading Language with `--compiler metal`. A C compiler also builds an executable from the C, `javac` a `.jar` from the Java, and `fxc`, `dxc`, `glslc` and `metal` compile the shaders. With `--output-type exe-source` (for shaders `--output-type source`) the source is written and nothing is built, and with `--run` the program is run. |
| `cs2x toolchains` | Lists the C compilers found on this machine, what each can build for, which compiler builds for which platform, the compilers by their version (what `--compiler gcc-14` or `msvc-14.44` names), the BoehmGC source, the JDK, the Pythons, brs-node, and the compilers of HLSL (with every fxc and dxc by its version: what `--compiler fxc-10.0.22621` or `dxc-1.9` names), of GLSL and of the Metal Shading Language. |
| `cs2x targets` | Lists the targets (the outputs), and for each the compiler that names it, its architecture and the versions of its language. |
| `cs2x platforms` | Lists the platforms, each with its processors, and says which one a command line without `--platform` gets. |
| `cs2x --version` | Prints the version. |
| `cs2x --help` | Prints the help. `-h`, `help` and `/?` do the same. |

- `cs2x` without any argument prints the help and ends with exit code 2.
- `toolchains`, `targets`, `platforms`, `--version` and the help words are only read as the first argument.
- The project is a `.csproj` file, a solution file (`.sln` or `.slnx`), or a directory. A directory is the one `.csproj` file in it, or, when it has none, the one solution file in it. Only one can be given.
- A run builds one program, so a solution has to lead to one project. See "A solution".
- Everything after `--` is passed to the program when it is run with `--run`.

## What a build does

1. The project and the projects it references are transpiled to C, written to the output directory. With `--output-type exe-source` that is all, and no compiler is looked for.
2. A C compiler builds an executable from that C: the one `--compiler` names, and without the option the first that builds for the platform (`auto`). The executable is `<output>/<project>-<compiler>.exe` (the name of the compiler alone, also where it is named with its version: `--compiler msvc-14.44` builds `<project>-msvc.exe`). A run builds with one compiler; another compiler is another run of `cs2x`. For a hosted platform it is the program in the form of that platform (see "Platforms").
3. With `--run`, the executable is run. What it prints is passed on, and so is its exit code. A program for a hosted platform is run by what runs such a program on this machine (see "Platforms"); an `asmjs` program is built and not run, because only a browser runs it.

A command line with a project and nothing else gives: the target `c`, the platform of this machine, one `.c` file, PortableGC, no checks, the configuration `release`, and the executable, built by the first C compiler of this machine that builds for it. Without a C compiler the C is written and the build ends with exit code 3.

The compiler names the output, and no option names the target: `--compiler javac` is a Java program, `--compiler js` a JavaScript program, and a command line without `--compiler`, or with a C compiler, a C program. `--output-type` says what a run writes: a program (`exe`, the default), its source alone (`exe-source`), which runs no compiler, or, for a shader build, the built shaders (`binary`) or their sources (`source`). Three options mean the same for every target: `--platform` is what the program runs on, `--compiler` the tool that takes the output, and `--arch` what the output is made for.

With `--compiler js` a build is one step: the project and the projects it references are written as one JavaScript file, `<output>/<project>.js`, and next to it a page that loads it in a browser, `<output>/<project>.html`. Nothing is compiled. With `--run` node.js runs the JavaScript file. Without `--platform` the program is for `es6`, and it has no checks, as with C. See "The JavaScript target".

With `--compiler javac` the project and the projects it references are written as Java source: one `.java` file for each C# type, below `<output>/src` in the folders of their packages, and `<output>/<project>.sources.txt`, which lists them. Then the Java compiler of a JDK builds them into one file, `<output>/<project>.jar` (the classes it is made of are in `<output>/classes`). With `--output-type exe-source` the Java source is all that is written, and no JDK is needed. With `--run` the Java virtual machine of the same JDK runs the `.jar`. The program is written for Java SE 25 (`javac` is `javac-25`) and for the system of this machine without `--platform`, and it has no checks, as with C. See "The Java target".

With `--compiler cpython` a build is one step: the project and the projects it references are written as one Python file, `<output>/<project>.py`. Nothing is compiled. With `--run` the Python of the version runs the file: a Python 3 for `cpython-3.4`, which `cpython` alone means, and a Python 2.7 for `cpython-2.7`. Without `--platform` the program is for the system of this machine, and it has no checks, as with C. See "The Python target".

With `--compiler brightscript` a build is one step: the project and the projects it references are written as a Roku channel. That is a folder with a `manifest` and one source file, `<output>/source/<project>.brs`, and the two again as `<output>/<project>.zip`, which is what a Roku device takes. Nothing is compiled. With `--run` the program runs in brs-node, which simulates Roku OS on node.js. Without `--platform` the program is for `roku-11.5`, and it has no checks, as with C. See "The BrightScript target".

With `--compiler fxc` or `--compiler dxc` the project is a library of shaders and has no `Main`. Every class that derives from `CS2X.Shader` and is marked `[ShaderEmit]` is written as one HLSL file, `<output>/<Class>.hlsl`, with its vertex function and its pixel function. Then the compiler compiles each stage, and the shader is saved as one binary file, `<output>/<Class>.shader`: a header, the metadata of the shader, which says what the shader reads and writes, and the compiled program of each stage. With `--output-type source` the HLSL is all that is written. Nothing runs: `--run` is refused. The version of HLSL is the architecture: without `--arch` the shaders are HLSL 5.0 (`--arch hlsl`, which is `hlsl-5.0`). They are compiled for a graphics API in one of its versions (`--target d3d-11`); without the option that is the oldest Direct3D that takes the version of HLSL, Direct3D 11 for HLSL 5.0. See "The HLSL target" and "Graphics APIs".

Messages of `cs2x` and errors in the C# program go to standard error. Standard output has the lines "cs2x: wrote …" and "cs2x: built …" (not with `--quiet`) and what the program prints.

## A solution

A program is its project and the projects that one references, so a solution adds no source to it. `cs2x` reads a solution to find the project of the program, and it reads both forms itself, without MSBuild.

- **Which project is the program.** A project of the solution is a program of the target (which the compiler names) when it references the core library of the target (`CS2X.CoreLib.C` or `CS2X.CoreLib.C.Micro` for `c`, `CS2X.CoreLib.JS` for `js`, and so on) and is an executable (`<OutputType>Exe</OutputType>`). For the target `hlsl`, whose projects have no `Main`, it is every project that references `CS2X.CoreLib.HLSL`. Class libraries, tests, tools and the programs of other targets in the same solution are none of them.
- **One program.** A solution with one such project builds it: `cs2x App.slnx`. With several, `cs2x` names them and builds nothing, and `--project <name>` says which one: `cs2x App.slnx --project Game`. Another program is another run of `cs2x`.
- **`--project`** names any C# project of the solution, by the name of its project file, with or without `.csproj`, or by its path where two projects have the same name. A project that is no program gets the error that says why.
- **What a project file sees.** `$(SolutionDir)`, `$(SolutionPath)`, `$(SolutionFileName)`, `$(SolutionName)` and `$(SolutionExt)` are set in every project of the program, as MSBuild sets them. They are empty when the command line names a project.
- **What is not read.** The folders of the solution and its projects of other languages. Of its configurations the names are read, so that `--configuration` can name one; which configuration of a project the solution builds for one of its own is not read, and every project is read with the one name. A project of the solution that cannot be read is no program; named with `--project`, it is the error of the run.
- The output directory without `-o` is the one of the project: `<project>/obj/cs2x`.

## Options

Options and their values are written in lower case. The names of platforms, architectures, compilers, graphics APIs and collectors are also accepted in upper case. An option with a value that is given twice has the last value, except `--compiler`, which is refused when it is given twice.

### Compiler, platform, architecture and output

`--platform`, `--compiler` and `--arch` mean the same for every target: what the program runs on, the tool that takes the output, and what the output is made for.

| Option | Values | Default | What it does |
|---|---|---|---|
| `-c <name>`, `--compiler <name>` | `gcc`, `clang`, `msvc`, each alone or with a version (`gcc-14`, `clang-20`, `msvc-14.44`), `auto`; `js`, `js-chrome-41`, `js-firefox-40`, `js-safari-9`, `js-node-4`; `javac`, `javac-25`; `cpython`, `cpython-3.4`, `cpython-2.7`; `brightscript`; `fxc`, `dxc`, each alone or with a version (`fxc-10.0.22621`, `fxc-9.29`, `dxc-1.9`); `driver`, `glslc`; `metal` | `auto` | The tool that takes the output, which is also what says what the output is: no option names the target (see "Targets"). A run builds with one compiler: a list of names (`clang,msvc`) and the option given twice are refused, and another compiler is another run of `cs2x`. **C:** `gcc`, `clang` or `msvc` builds an executable from the C, and so does a command line without the option, which is `auto`; with `--output-type exe-source` the compiler only names the target and none is looked for. Each may have the version of the compiler behind it, in numbers (`gcc-14`, `clang-20.1`, `msvc-14`, `msvc-14.44`): that names one compiler of the machine, by as many numbers as are given, the newest that builds for the platform, and when the machine has none of that version the build ends with the versions it has and uses no other (see "A compiler of one version" under "Compilers"). `auto` is the first of `gcc`, `clang`, `msvc` that can build for the platform. For a Windows platform the compilers are `clang` and `msvc`: `gcc` is not supported for Windows, is refused there, and is never what `auto` picks (see "Compilers"). A hosted platform has one compiler of its own (`emcc`, `emcc-fastcomp`, `nacl-gcc` or `pnacl-clang`): `auto` is that one, and no other compiler builds for it. A name that is none of the compilers is refused before anything is written, with the compilers there are; the name of a target (`--compiler python`) is answered with the compiler that names it (`--compiler cpython`). A C compiler this machine does not have is an error after the C is written. **JavaScript:** `js` is a program for every engine that has the level of the platform, and `js-chrome-41`, `js-firefox-40`, `js-safari-9` and `js-node-4` each a program for that engine from that version on and for no other. Nothing is compiled. **Java:** `javac`, the Java compiler of a JDK, builds `<project>.jar`. The release of Java the program is written for is part of the name: `javac-25`, which `javac` alone means. **Python:** `cpython` is the Python that runs the program, and its version is part of the name: `cpython-3.4` (Python 3, version 3.4 and later), which `cpython` alone means, and `cpython-2.7`. Nothing is compiled. **BrightScript:** `brightscript`. Nothing is compiled: a Roku device compiles a channel itself. **HLSL:** `fxc` and `dxc` compile the stages of every shader, `fxc` up to `hlsl-5.1` and `dxc` for `hlsl-6.0`; the compiler that does not compile the version (`--arch`) is refused. **GLSL:** `driver` is the OpenGL driver of the machine a program runs on, which compiles the GLSL of a shader when the program loads it, so the build compiles nothing; `glslc` compiles each stage to SPIR-V for Vulkan. Each is of one graphics API (`--target`): `driver` of `opengl`, `glslc` of `vulkan`. **Metal:** `metal` is Apple's compiler of the Metal Shading Language, the one compiler of the target: with `metallib` it compiles each stage into a library of Metal when the shader is built, as `fxc` compiles HLSL, so no driver compiles the source and there is no second name. A name with a version CS2X does not have (`javac-17`, `cpython-3.3`, `js-ie-6`) is refused with the names there are. See "Compilers". |
| `--output-type <type>` | `exe`, `library`, `exe-source`, `library-source`; for a shader build `binary`, `source` | `exe`; `binary` for a shader build | What the run writes. **`exe`**: a program that starts at `Main`. **`exe-source`**: the source of the program, and the compiler is not run: the C source without the executable (no C compiler is needed), the `.java` files without the `.jar` (no JDK is needed). The compiler still names the output: `--compiler javac --output-type exe-source`. For `js`, `cpython` and `brightscript` nothing is compiled, so it writes what `exe` writes. **`library`** and **`library-source`**: the program as a library a host application loads, and the source of one. The target `c` has both for Windows, Linux and macOS, and `library-source` for the hosted platforms, which have no library file of their own ("A library of the C target"). For the target `java` both write the same: the `.java` files without a `main`, which a host compiles with its own ("A library of the Java target"). For the target `python` both write the same too: the `.py` file as a module that starts nothing when a host imports it ("A library of the Python target"). For the target `js` a library is its source: `library-source` writes the `.js` file so that it starts nothing when it is loaded and gives its host one object ("A library of the JavaScript target"), and `library` is refused. For the target `brightscript` it is the same: `library-source` writes the one `.brs` file without the `Main` of a channel, which a host has in the folder `source` of its own channel ("A library of the BrightScript target"), and `library` is refused. A program of the Micro runtime is a program of the target `c` and has what that target has. **`binary`**, for the targets `hlsl`, `glsl` and `metal`: the shaders, compiled, each as one `.shader` file. **`source`**: the sources of the shaders alone (the `.hlsl` files, the `.vert` and `.frag` files, the `.vert.metal` and `.frag.metal` files), and the compiler is not run. A type of a program is an error for a shader build, and a type of a shader build for a program. `--run` is for `exe` alone, and `--llvm-jit` is refused with `library` and `library-source`. The option given twice is refused: another output is another run of `cs2x`. |
| `--output-library <kind>` | `dynamic`, `static` | `dynamic`; `static` for a hosted platform | The kind of a library (`--output-type library` or `library-source`), for the target `c`: one a host loads when it runs (`.dll`, `.so`, `.dylib`), or one that is linked into the host (`.lib` on Windows, `.a` elsewhere). A hosted platform has `static` alone. An error without a library, and for the targets `js`, `java`, `python` and `brightscript`, whose library has one form. |
| `--configuration <name>` | `release`, `debug`, or a configuration the program defines | `release` | The configuration of C# the projects are read in: the value of `$(Configuration)` in every project file of the program, the referenced projects included, so the conditions of that configuration hold and its symbols are defined. `release` and `debug` are configurations of every project. In `debug` every project defines `DEBUG`, as the .NET SDK does (not with `<DisableImplicitConfigurationDefines>true`). Any other name has to be one the program defines: in the `Configurations` property of its project, in a condition of its project file (or of a file it imports, `Directory.Build.props` included) that compares `$(Configuration)` with it, or as a configuration of the solution the program was found in. A name that is none of them is an error that lists the configurations. The option says nothing about how the output is built, which is the same in every configuration. |
| `--platform <name>` | see "Platforms", or `auto` | `auto`: the system of this machine; `es6` for the target `js`; `roku-11.5` for the target `brightscript` | What the program runs on: a system or a host, without its processor. It is never the version of a language, which is part of the name of the compiler (`javac-25`, `cpython-2.7`) or of the architecture (`hlsl-3.0`); the one exception is JavaScript, whose platform is the level of the language (`es6`), since an engine and not a system runs it. For C it decides the C standard, the CPU features the compiler may use, and the oldest system the executable starts on. For Java, Python, HLSL, GLSL and Metal it is the system the program or the shaders are for, as for C; the output names it in its first lines, and nothing else depends on it so far. For JavaScript it decides what of the language the program may use. For BrightScript it is the Roku OS release whose BrightScript the program may use. |
| `--arch <architecture>` | `x64`, `x86`, `arm64`, `riscv64`; `none`; `hlsl`, or `hlsl-1.1` to `hlsl-6.9`; `glsl`, or `glsl-1.10` to `glsl-4.60` and `glsl-es-1.00` to `glsl-es-3.20`; `msl`, or `msl-1.1` to `msl-4.1` | the processor of this machine; `none` for a platform without a processor and for the target `python`; `hlsl` for the target `hlsl`; `glsl` for the target `glsl`; `msl` for the target `metal` | What the output is made for. **A processor**, where the programs of the platform are machine code, and for the target `java` as for the target `c`: `--platform win-11 --arch arm64`. A platform name is a system and never says the processor. Also taken: `amd64`, `x86-64`, `x86_64` for `x64`; `i386`, `i686`, `win32` for `x86`; `aarch64` for `arm64`; `rv64` for `riscv64`. **`none`**, where no processor runs the output: the platforms `wasm-2.0`, `asmjs`, `pnacl-37`, `es6` and the Roku ones, and every platform of the target `python` (Python runs the source, on any processor). It is what they have without the option. **`hlsl`**, for the target `hlsl`, whose shaders graphics hardware runs, or one version of HLSL: `hlsl-3.0` (see "HLSL versions"). `hlsl` alone, and no `--arch`, is `hlsl-5.0` with `--compiler fxc` and `hlsl-6.0` with `--compiler dxc`, unless `--target` names a graphics API, whose own version it then is (`--target d3d-9`: `hlsl-3.0`). **`glsl`**, for the target `glsl`, or one version of GLSL (`glsl-3.30`) or of GLSL ES (`glsl-es-3.00`), which are two languages with version numbers of their own (see "GLSL versions"). `glsl` alone, and no `--arch`, is `glsl-3.30` with `--compiler driver` and `glsl-4.50` with `--compiler glslc`, unless `--target` names OpenGL or OpenGL ES in a version, whose own GLSL it then is (`--target opengl-2.1`: `glsl-1.20`). There is no `glsl-3.00`: the message names `glsl-es-3.00`. **`msl`**, for the target `metal`, or one version of the Metal Shading Language (`msl-2.3`; see "Metal versions"). `msl` alone, and no `--arch`, is `msl-2.3`, unless `--target` names Metal in a version, whose own language it then is (`--target metal-3.1`: `msl-3.1`). There is no `msl-1.0`, the language of the first Metal of iOS. An error for a processor the platform does not have (`win-11` with `x86`), for a processor where there is none (`--compiler cpython --arch x64`), for `none` where there is a processor (`--platform win-11 --arch none` for C and for Java), and for `hlsl`, `glsl` or `msl` with a target other than its own. |
| `--arch-vs <version>`, `--arch-ps <version>` | a version of HLSL: `hlsl-3.0` | the version of `--arch` | For the target `hlsl` alone: the version of HLSL of the vertex functions (`--arch-vs`) and of the pixel functions (`--arch-ps`), where the two differ. Direct3D 9 runs a vertex shader of one version with a pixel shader of another, and some of its hardware has only such a pair: `--arch-vs hlsl-3.0 --arch-ps hlsl-2.0`. A stage that is not named has the version of `--arch`, and without `--arch` the version of the other stage. Different versions are built for `--target d3d-9` alone, which is also what such a build is for without `--target`; with any other graphics API they are an error. A pixel shader of `hlsl-3.0` with a vertex shader of an older version is an error too: Direct3D 9 does not run that pair. So is `--arch-vs` with a version that has no vertex shader of its own (`hlsl-1.2`, `hlsl-1.3`, `hlsl-1.4`, `hlsl-2.b`): the vertex shaders of Direct3D 9 are `hlsl-1.1`, `hlsl-2.0`, `hlsl-2.a` and `hlsl-3.0`. See "HLSL versions". |
| `--target <api>` | a graphics API with its version: `d3d-8`, `d3d-8.1`, `d3d-9`, `d3d-10`, `d3d-10.1`, `d3d-11`, `d3d-12`; `vulkan-1.0` to `vulkan-1.4`; `opengl-2.0` to `opengl-4.6`; `gles-2.0` to `gles-3.2`; `metal-1.1` to `metal-4.1` | the oldest graphics API of the compiler that takes the version of the language: `d3d-11` with `fxc`, `d3d-12` with `dxc`, `opengl-3.3` with `driver`, `vulkan-1.0` with `glslc`, `metal-2.3` with `metal` | The graphics API the shaders of a shader build are compiled for, always with its version, which says what the shaders may be written in: `--target d3d-9` takes `hlsl-1.1` to `hlsl-3.0`, `--target opengl-2.1` takes `glsl-1.10` and `glsl-1.20`. The whole table is under "Graphics APIs", and `cs2x targets` prints it. **With `--compiler fxc` or `dxc`:** Direct3D (`d3d-8` to `d3d-12`; `d3d-8` and `d3d-8.1` only when they are named) or Vulkan (`vulkan-1.0` to `vulkan-1.3`), for which dxc writes a shader of HLSL 6.0 or later as SPIR-V (`--compiler dxc --target vulkan-1.2`). `vulkan-1.4` is refused with HLSL, because dxc writes SPIR-V for no Vulkan after 1.3; nothing is built for another version than the one that is named. **With `--compiler driver`:** OpenGL (`opengl-3.3`) or OpenGL ES (`gles-3.0`). **With `--compiler glslc`:** Vulkan (`vulkan-1.0` to `vulkan-1.4`). **With `--compiler metal`:** Metal (`metal-2.3`), each version of which takes the language of its own number and every one before it. **Without `--arch`** the version of the language is the one of the API: `--target d3d-9` is `hlsl-3.0`, `--target opengl-2.1` is `glsl-1.20`; for Direct3D 12 and Vulkan it is the version the compiler has without the option (`hlsl-6.0` with dxc, `hlsl-5.0` with fxc, `glsl-4.50`). **Without `--target`** the API is the oldest one of the compiler that takes the version: `--arch hlsl-3.0` is for `d3d-9`, `--arch glsl-es-3.00` for `gles-3.0`. A name without a version (`d3d`, `vulkan`, `opengl`, `gles`, `metal`) is refused with the versions it has; a version of the language the API does not take (`--target d3d-9 --arch hlsl-4.0`) is refused with what the API takes and with the APIs the version is for; an API the compiler does not compile for is refused with the compiler that does. An error with every other compiler: the option does not name the output, the compiler does, and `--target java` is refused with the compiler that stands in its place (`--compiler javac`). |
| `--target-extension <name>[,<name>...]` | an extension of the target: the targets `glsl` and `hlsl` have some, the target `metal` has none (see "Target extensions") | none: every extension is off | What the target writes only when it is named: a part of a language or of a graphics API that its specification lets an implementation leave out. Without the option a build has only what every implementation takes, and what an extension allows is a compiler error that names the extension. Several names are separated by commas, and the option can be given more than once. A name the target does not have, one for another version of the language or another graphics API than the build has, and the option with a target that has no extensions are errors. See "Target extensions". |
| `--project <name>` | a project of the solution | the one program of the solution | For a solution with several programs: the project to build. Only with a solution. See "A solution". |
| `-o <dir>`, `--output <dir>` | a directory | `<project>/obj/cs2x` | Where the C, JavaScript, Java, Python, BrightScript, HLSL, GLSL or Metal Shading Language code is written, and the executable, the `.jar` or the compiled shaders when they are built. |
| `--single-file` | | on | The whole program is one `.c` file. A JavaScript program is one `.js` file, a Python program one `.py` file and a BrightScript program one `.brs` file, with or without it. The target `hlsl` writes one `.hlsl` file for each shader, the target `glsl` one `.vert` and one `.frag` file for each, and the target `metal` one `.vert.metal` and one `.frag.metal` file for each, with or without it. Refused for the target `java`: a Java program is one `.java` file for each type. |
| `--multi-file` | | off | One header and one `.c` file per C# type, and the native runtime as separate files. Only for the target `c`: it is refused for the targets `js`, `python` and `brightscript`, whose programs are always one file, and that will not change. The target `java` takes it and writes what it writes without it: one `.java` file for each C# type. Refused for the targets `hlsl`, `glsl` and `metal`: a shader is always one file, or one for each stage. |

The output directory of the target `c` also gets `cs2x-output.txt`, which lists the files that were written. For the target `java` that list is `<project>.sources.txt`.

### Building and running

| Option | Values | Default | What it does |
|---|---|---|---|
| `--run` | | off | Runs the executable after building it. For `--output-type exe` alone: refused with any other output type. A program that runs longer than 10 minutes is stopped. An `asmjs` program is built and not run: only a browser runs it (see "Platforms"). For the target `js` it runs the program with node.js. For the target `java` it runs the `.jar` with the Java virtual machine of the JDK that built it. For the target `python` it runs the program with the Python of its version (`cpython-3.4`: a Python 3; `cpython-2.7`: a Python 2.7). For the target `brightscript` it runs the program in brs-node, a simulator of Roku OS (see "Compilers"). Refused for the target `hlsl`: a shader does not run by itself. |
| `--debug` | | off | Builds without optimization and with debug information. Without it the build is optimized (`-O2`, `/O2`; another level with `--optimization-level`; a Visual C++ that is given less is under "Compilers"). For the target `js` the generated code is the same; a program then says once for each method of `GC` it calls, on standard error, what that method does not do there. For the target `java` the classes keep the names of locals and parameters (`javac -g`), and an exception of the program records where it was thrown, for a debugger. For the target `python` what is made from the C# is the same; a program then says once for each method of `GC` it calls, on standard error, what Python cannot answer. For the target `brightscript` what is made from the C# is the same as well; a program then says once for each method of `GC` it calls what BrightScript cannot answer: on the debug console of the device, and on standard error with `--run`. For the target `hlsl` the HLSL is the same; its stages are compiled without optimization and with debug information (`/Od /Zi`). |
| `--optimization-level <level>` | `0`, `1`, `2`, `3` | `2` | The level the C compiler optimizes a program at. GCC and Clang are given `-O0`, `-O1`, `-O2` or `-O3`; Visual C++ `/Od`, `/O1` or `/O2`, and a Visual C++ that is given less than `/O2` ("Compilers") is given `/O1` without the same part. `--optimization-level 2` is the default written out. For the target `c` and a Windows, Linux or macOS platform. Level `0` is not a debug build: it has no debug information, which is `--debug`. `3` is refused with Visual C++, which has no level above `/O2`. `0`, `1` and `3` are refused for a hosted platform, whose compiler is given `-O2`. `1` and `3` are refused with `--debug`, which builds without optimization; `0` and `2` next to `--debug` change nothing. BoehmGC is built as it always is. Refused for the targets `js`, `java`, `python`, `brightscript`, `hlsl`, `glsl` and `metal`. Levels `0` and `1` are options and nothing more: no program is tested or measured at them. See "Compilers" for what `-O3` gained where it was measured. |
| `--llvm-jit` | | off | Builds the program as LLVM IR with a launcher that compiles it where it is started, and caches the result on that machine. For Clang and Windows x64 platforms; without `--compiler` it uses `clang`. See "A program as LLVM IR". |
| `-q`, `--quiet` | | off | Prints only diagnostics and what the program prints. |

### A program as LLVM IR (`--llvm-jit`)

With `--llvm-jit` a program is not compiled to machine code where it is built. Clang writes the generated C, which is the C of a build without the option, as LLVM IR, and the program compiles itself for the processor it is started on. The build makes three files that belong together:

| File | What it is |
|---|---|
| `<program>-clang.bc` | The whole program as LLVM IR in its binary form (bitcode). A multi-file build has one too: the bitcode of its C files is joined. |
| `<program>-clang.exe` | The launcher: a small program that knows nothing of CS2X. |
| `LLVM-C.dll` | The LLVM library of the Clang that wrote the bitcode, copied as it is (about 70 MB). The bitcode and the library are of one LLVM, so a program is shipped with the library it was built with. |

When the program is started, the launcher reads the bitcode and looks in the cache of the machine for the machine code made of it. Without it, it compiles the bitcode with LLVM for the processor it runs on and stores the result; then it links the machine code in memory and calls `Main`. So the first start on a machine compiles, and every later start takes the cache.

- **The processor is the one of the machine.** The bitcode is optimized at the level of the build (`-O2`, another level with `--optimization-level`, nothing with `--debug`), but for the steps that make vector instructions out of loops, which the launcher runs with the instructions the processor has. No option is needed for that and nothing can crash from it, since the code is made on the processor that runs it. A ray tracer measured here took 1.80 s built with `-O3` and 1.65 s built with `--llvm-jit` at the same level. `--simd-level`, `--simd-vector` and `--simd-extension` still decide what the program is built for and how the vector types are computed, as in every build, and a level above the processor of a machine crashes there as before.
- **The cache** is `%LOCALAPPDATA%\CS2X\JitCache`, or the folder the environment variable `CS2X_JIT_CACHE` names when the program is started. A program has one file there for each processor it was started on (`<program>-clang-<key>.obj`). The key is made of the bitcode, the processor and its instructions, the version of LLVM and the level, so a program that is built again, or moved to another machine, compiles again and never runs what was made of something else. A file that is cut short or changed is compiled again. Files of programs that no longer exist stay until someone deletes them: nothing cleans the cache. Where the cache cannot be written the program compiles at every start.
- **`CS2X_JIT_LOG`**, set to anything when the program is started, makes the launcher say on standard error whether it compiled or took the cache, and which file.
- **What it costs.** Loading the LLVM library takes about 0.05 s at every start. The first start also compiles: 0.2 s for a small program, more for a large one. The launcher itself ends with exit code 70 and a message that starts with `cs2x-jit:` when it cannot run the program (no bitcode next to it, a bitcode of another LLVM).
- **What it is for.** Clang, and Windows x64 platforms, built on Windows with the Clang that Microsoft provides with Visual Studio, which comes with the LLVM library. PortableGC and the Micro runtime; threads, exceptions and every option of the C target work as in a build without it. It is refused with another compiler, for another platform and with `--gc boehm`, which is a library of machine code (exit code 3). A program needs Windows 10 or later, whose C library (`ucrtbase.dll`) it calls.

```
cs2x MyApp.csproj --llvm-jit --run
cs2x MyApp.csproj --llvm-jit --optimization-level 3 -o out
```

### A library of the C target (`--output-type library`)

With `--output-type library` the program is not an executable. It is a library that the program of a host loads or is linked with: a game, an editor, an application written in C or in any language that calls C. The C# is the same, `Main` included; the host starts it.

| System | `--output-library dynamic` (the default) | `--output-library static` |
|---|---|---|
| Windows | `<program>.dll`, with its import library `<program>.lib` | `<program>.lib` |
| Linux | `lib<program>.so` | `lib<program>.a` |
| macOS | `lib<program>.dylib` | `lib<program>.a` |

The library is written to the directory of its compiler in the output directory (`<output>/clang`, `<output>/msvc`, `<output>/gcc`), since it has the name a host links it by, which is the same with every compiler. `cs2x_library.h` is copied next to it. `--output-type library-source` writes the C of the library and `cs2x_library.h` into the output directory and runs no compiler; whoever compiles it defines `CS2X_LIBRARY`, and `CS2X_LIBRARY_DYNAMIC` for a dynamic library, which a program in one file has in the file. For a hosted platform that source is the library ("A library for a hosted platform", below).

**`cs2x_library.h`** declares three functions, and they are all a host needs of CS2X:

| Function | What it does |
|---|---|
| `int CS2X_Main(int argc, char** argv)` | Runs the program: it starts the runtime, runs the static constructors and `Main`, waits for the foreground threads of the program, and returns what `Main` returned (0 for a `Main` without a result). It does not return before the program has ended, so a host usually calls it on a thread of its own. `argv[0]` is the name of the program and is not one of the arguments `Main` gets, as in an executable. It is called once. |
| `void CS2X_Shutdown(void)` | Asks the program to end, and returns at once. It sets the flag `Environment.HasShutdownStarted` reads and does nothing else: the program looks at the property and returns from `Main`. Any thread calls it, at any time, also before `CS2X_Main`, and as often as it likes. |
| `void cs2x_thread_detach(void)` | For a thread of the host that has called exported methods and will call no more: it gives back what the program keeps for that thread (see "Calls from the threads of the host", below). A host need not call it. |

```csharp
public static int Main()
{
    while (!Environment.HasShutdownStarted) Step();
    return 0;
}
```

**Exported methods.** A static method with `[UnmanagedCallersOnly(EntryPoint = "name")]` is a function of the library under that name (`SPEC.md`, "A program built as a library"). No header is written for it: the host declares the function itself, from the signature of the method.

| C# | C |
|---|---|
| `sbyte`, `short`, `int`, `long` | `signed char`, `short`, `int`, `long long` |
| `byte`, `ushort`, `uint`, `ulong` | `unsigned char`, `unsigned short`, `unsigned int`, `unsigned long long` |
| `float`, `double` | `float`, `double` |
| `bool` | `unsigned char` (0 or 1) |
| `char` | `unsigned short` |
| an enum | the number type of the enum (`int` unless the enum says another) |
| a struct of the program | a struct with the same fields in the same order, by value |

```csharp
[UnmanagedCallersOnly(EntryPoint = "game_add")]
public static int Add(int left, int right) { return left + right; }
```

```c
#include "cs2x_library.h"
int game_add(int left, int right);
```

- **An exported method is called only while `Main` runs**: after `CS2X_Main` was called and before it returned. A call at any other time is undefined behaviour, and nothing checks it. Nothing of the header says when `Main` runs: the program tells its host (below).
- **Any thread of the host calls it**, several at once (next part).
- **The name** is refused where the library is written when it is a word of C or C++, a name of the C library or of a header of a system that the generated C knows, or a name the generated C uses itself. Any other name the C library or the runtime has is an error of the C compiler.
- **A dynamic library shows its host those functions and no other name**: the three of the header and the exported methods. Everything else of the program and of its runtime, the collector included, stays inside. C of the project (`CS2XNativeSource`) adds a function of its own to them by writing it with the two macros of the header, and such a function is C that the host calls at any time:

```c
#include "cs2x_library.h"
static volatile int running;
void game_started(void) { running = 1; }                                    /* Main calls it: [CS2X.Native("game_started")] */
CS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL game_running(void) { return running; }   /* the host asks before its first call */
```

**Calls from the threads of the host.** While `Main` runs, the host calls an exported method from any of its threads, and from several at the same time. A library with an exported method is therefore built as a program with threads, whatever the program starts itself: its locks are taken, its `[ThreadStatic]` fields are those of each thread, and its collector stops threads. A library without an exported method stays the program it is as an executable.

- **A thread of the host is a thread to the program from its first call on.** `Thread.CurrentThread` is an object of its own for it, with `IsBackground` true (the program does not wait for the host when it ends; a method may set it to false) and a `ManagedThreadId` from 1073741824 on, where the threads the program makes count from 2. It has its own `[ThreadStatic]` fields, which are what they were at its next call.
- **A thread may simply end.** What the program keeps for it then stays until the process ends: its `Thread` object, its `[ThreadStatic]` fields and what they refer to, and some memory of the runtime. A host with many short threads calls `cs2x_thread_detach()` on a thread that is done: the thread has ended as far as the program can tell (a `Join` of its `Thread` object returns), and if it calls again it is a new thread to the program. `cs2x_thread_detach` does nothing on a thread that has not called, on a thread of the program, and inside a call.
- **While a thread is back in the host, the program leaves it alone**: it holds no object, since only numbers and structs of numbers cross, so the collector neither stops it nor reads its stack. While it runs a method it is stopped for a collection like every thread of the program.
- **An exception does not leave an exported method.** One that nothing in the method catches is an exception nothing caught, and ends the process, as in .NET.
- **What a call costs**: entering and leaving take the lock of the heap once each, so that no thread comes in while a collection is under way. With BoehmGC it is more: BoehmGC has to be told of a thread it did not start before the thread ends, so the thread is made known to it for each call and taken away again when the call returns.
- **A call that comes back in** (`Main`, or a method on any thread, calls a function of the host, which calls an exported method) is on a thread that is inside already, and costs nothing of the above.
- **Linux**: the collector stops a thread with a signal, and its handlers are those of the process: `SIGRTMIN+5` and `SIGRTMIN+6` with PortableGC, `SIGPWR` and `SIGXCPU` with BoehmGC. A host uses other signals for itself. A thread of the host gets the signal only while it runs a method.
- **With emulated threads** (`--thread-emulation`, where a platform takes it) every thread of the program runs on the thread that called `CS2X_Main`, and the host calls an exported method on that thread alone: from a function `Main` or a method calls. `cs2x_thread_detach` does nothing there.

**Building the host.** The header is found by its directory. A dynamic library is linked by its import library on Windows and has to be next to the program of the host, or on its search path, when that runs; on Linux and macOS it is linked by its name and found by the run path of the host (its name inside is `lib<program>.so`, and `@rpath/lib<program>.dylib`). A static library is linked as a file, and `cs2x` says in a line what the host links behind it: nothing on Windows and macOS, `-lm` on Linux, and `-pthread` in front of it for a program with threads, which every library with an exported method is.

```
cl host.c /Iout\msvc out\msvc\MyApp.lib                                  Windows, both kinds
cc host.c -Iout/gcc -Lout/gcc -lMyApp -Wl,-rpath,'$ORIGIN' -o host       Linux and macOS, dynamic (on macOS: -Wl,-rpath,@loader_path)
cc host.c -Iout/gcc out/gcc/libMyApp.a -pthread -lm -o host              Linux, static, with exported methods
```

- **A library is compiled as an executable is**, with every option of the build (the platform, the collector, the checks, a SIMD level), and with the C library an executable has: on Windows the static one (`/MT`), which a host that links a static library uses as well. A dynamic library for Windows then has a C library of its own, with its own `stdout`; what the program printed is written out before `CS2X_Main` returns.
- **The program runs on the stack of the thread that calls `CS2X_Main`**, which is as large as the host made it (a thread of macOS has 512 KB unless its maker says more).
- **What ends a program ends the host**: `Environment.Exit`, an exception nothing catches, and a fatal error of the runtime end the process, as they end an executable.
- **A library is not unloaded and not started twice.** Nothing gives back what the runtime holds, so the library stays loaded until the process ends.

**A library for a hosted platform (`--output-type library-source`).** `wasm-2.0`, `asmjs`, `nacl-37` and `pnacl-37` have no library file a host could load: a program there is one module, and the code of a host is compiled into it. So a library for them is its source. `--output-type library-source` writes the C of the library and `cs2x_library.h` into the output directory, and the compiler of the platform compiles it together with the C of the host into the program the platform runs. `--output-type library` is refused for them with that advice, and so is `--output-library dynamic`: the C is written as that of a static library.

```
cs2x MyApp --platform wasm-2.0 --output-type library-source -o out
emcc -std=c11 -O2 -pthread -D_POSIX_C_SOURCE=200809L -Iout host.c out/MyApp.c -o host.js -sPROXY_TO_PTHREAD=1 -sALLOW_MEMORY_GROWTH=1 -sEXIT_RUNTIME=1

cs2x MyApp --platform asmjs --output-type library-source -o out
emcc -std=c11 -O2 -Iout host.c out/MyApp.c -o host.js -s WASM=0 -s PRECISE_F32=1 -s EXIT_RUNTIME=1 -s INITIAL_MEMORY=268435456 --memory-init-file 0

cs2x MyApp --platform nacl-37 --arch x64 --output-type library-source -o out
x86_64-nacl-gcc -std=c99 -O2 -pthread -D_POSIX_C_SOURCE=200809L -Iout host.c out/MyApp.c -o host.nexe -lm

cs2x MyApp --platform pnacl-37 --output-type library-source -o out
pnacl-clang -std=c11 -O2 -pthread -D_POSIX_C_SOURCE=200809L -Iout host.c out/MyApp.c -o host.bc -lm
```

- **The C says what it was written for.** The file has the macros of its build in it (the shadow stack of WebAssembly and asm.js, the threads, the library), so the compiler is given none of them. The options above are the ones `cs2x` builds a program of the platform with: the C standard of the platform, and for a program with threads `-pthread` and `-D_POSIX_C_SOURCE=200809L`, since the C is compiled as standard C and the thread runtime uses POSIX threads. A `pnacl-37` program is then finished as every PNaCl program is (`pnacl-finalize`).
- **`CS2X_Main`, `CS2X_Shutdown`, `cs2x_thread_detach` and the exported methods are what they are in every library** (above). The host has the `main` of the program, or whatever the platform starts, and calls `CS2X_Main` from it or from a thread it starts.
- **`wasm-2.0`, `nacl-37`, `pnacl-37`: the threads of the host call the exported methods**, as on Windows, Linux and macOS, and a library with an exported method is built as a program with threads. No thread is stopped from outside on these platforms: a thread that runs a method stops for a collection when it is asked, at the checks a program with threads has in its loops, and a thread that is back in the host counts as stopped, so a collection never waits for the host. Entering and leaving take no lock there.
- **`wasm-2.0`** in a browser: the first thread of a page must not wait, and `CS2X_Main` does not return before the program has ended, so the program of the host is linked with `-sPROXY_TO_PTHREAD=1` (its `main` then runs on a thread of its own) or calls `CS2X_Main` on a thread it starts. The page needs the headers a program with threads needs ("Hosted platforms").
- **`asmjs`: one thread.** An asm.js program has no second thread, so the threads of the program take turns on the thread that called `CS2X_Main`, as in an executable, and the host calls an exported method on that thread alone: from a function `Main` or a method calls. `CS2X_Shutdown` is called from such a function too, or before `CS2X_Main`. The library is built without anything for the threads of a host.
- **What was tried**: a host in C, compiled with the C of the library by Emscripten 7.0.3 (`wasm-2.0`, run in node.js), Emscripten 1.40.1 (`asmjs`, run in Firefox 147), and the compilers of the Native Client SDK of Pepper 37 (`nacl-37` for x64 and `pnacl-37`, run by the loader of the SDK; `nacl-37` for x86 was built and not run). On `wasm-2.0`, `nacl-37` and `pnacl-37` with the program on a thread of the host, calls from four threads at once and from twenty short ones, and a collection at every allocation. Not tried: a host written in JavaScript that calls the functions of a WebAssembly module (they are functions of C, which Emscripten exports when it is told their names, `-sEXPORTED_FUNCTIONS`), and a Native Client library as a plugin of Chrome.
- **Windows XP**: a dynamic library of a program with threads, which every library with an exported method is, has to be loaded with the process (linked by its import library), not by `LoadLibrary`, because Windows XP gives a library that is loaded later no thread-local variables.
- BoehmGC is part of the library: linked into a dynamic one, and inside the archive of a static one. A static library is made with the archiver of its compiler (`lib`, `llvm-lib`, `ar`).
- A program of the Micro runtime is built as a library the same way, with the same options and the same three functions; what differs is under "The Micro runtime (C target)". `--llvm-jit` and `--run` are not for a library.

```
cs2x MyApp --output-type library -o out
cs2x MyApp --output-type library --output-library static -c msvc -o out
cs2x MyApp --output-type library-source -o out
```

### Garbage collector

| Option | Values | Default | What it does |
|---|---|---|---|
| `--gc <name>` | `portable`, `boehm` | `portable` | `portable` is PortableGC, which is part of the generated program. `boehm` is BoehmGC, which is built from its source and linked in. BoehmGC is only for Windows, Linux and macOS; every other platform, the hosted ones among them, has PortableGC only, and `--gc boehm` is refused for it. |
| `--bdwgc <dir>` | a directory | the directory the environment variable `CS2X_BDWGC` names, else `ThirdParty/bdwgc` | The BoehmGC source tree. Only used with `--gc boehm` and a compiler. `ThirdParty/fetch-bdwgc.ps1` puts the stable release of `https://github.com/bdwgc/bdwgc` there that CS2X is tested with; on Linux and macOS `sh ThirdParty/fetch-bdwgc.sh` does the same. |
| `--gc-min-allocation <KB>` | a whole number of kilobytes, `64` to `1048576` | `1024`, which is 1 MB, on Windows, Linux and macOS platforms; `64` on hosted platforms | The least a program allocates between two collections of PortableGC. A larger number is fewer collections and that much more garbage held in memory; a smaller one is a smaller heap and more collections. It is a lower bound and nothing else: PortableGC collects when the program has allocated as much as was in use after the last collection, and not before it has allocated this much. So a program with more live data than the number is not changed by it. The option writes its number into the generated C. The default is not in the generated C, which is the same for every platform: `cs2x` gives the megabyte of a Windows, Linux or macOS platform to the C compiler when it builds the program, so C that is compiled by hand has 64 KB unless the compiler is given the macro `CS2X_GC_MIN_BYTES_ALLOCD` (in bytes). Refused with `--gc boehm`: BoehmGC decides by its own rule, and no option of CS2X changes that. |

These options are for the target `c` and are refused for the targets `js`, `java`, `python` and `brightscript`: the collector of a JavaScript program is the one of the engine that runs it (see "The JavaScript target"), the collector of a Java program is the one of the Java virtual machine (see "The Java target"), the collector of a Python program is the one of the Python that runs it (see "The Python target"), and the collector of a BrightScript program is the one of the Roku device that runs it (see "The BrightScript target"). They are refused for the target `hlsl` as well: a shader allocates nothing and has no collector.

A program of the Micro runtime has no collector at all, and none of these options: see "The Micro runtime (C target)".

How PortableGC finds the references that running code holds is decided by the platform, and there is no option for it. It reads the stack and the registers of the program. Only on a platform where a program cannot read its own stack (`asmjs` and `wasm-2.0`) the generated code keeps those references in a list of its own, a shadow stack, which is slower.

### Checks (off by default)

A program is built for maximum performance by default. Nothing is checked in order to raise an exception, and what a check would have caught is undefined behaviour, as in C. These options turn checks on. There is no option that turns one off.

Each option applies to the whole build: every project, the core library included. They are not read from project files. `throw`, `try`, `catch` and `finally` work in every build but one without `try` and `catch` (see "A program without try and catch").

| Option | Default | With it |
|---|---|---|
| `--null-checks` | off | Using a null reference raises `NullReferenceException`. |
| `--bounds-checks` | off | An array or string index out of range raises `IndexOutOfRangeException`. A negative length of a new array raises `OverflowException`. |
| `--cast-checks` | off | A wrong cast raises `InvalidCastException`. `is` and `as` test the type in every build. |
| `--arithmetic-checks` | off | Integer division by zero raises `DivideByZeroException`. The smallest integer divided by -1 raises `OverflowException`. |
| `--argument-checks` | off | Library routines validate their arguments: `Substring`, `Array.Copy`, `new string(...)`, null passed to `Format` and `Parse`. |
| `--checks` | off | All five checks above, for debugging. It does not turn on `--stack-nulling`. |
| `--stack-nulling` | off | The locals of generated functions start as zero. Without it they start uninitialized. `[SkipLocalsInit]` in source has no effect either way. |

C# code can test these with `#if`. Each symbol is defined in every project exactly when its option is on: `CS2X_NULL_CHECKS`, `CS2X_BOUNDS_CHECKS`, `CS2X_CAST_CHECKS`, `CS2X_ARITHMETIC_CHECKS`, `CS2X_ARGUMENT_CHECKS`, `CS2X_STACK_NULLING`.

None of these options is for the targets `hlsl`, `glsl` and `metal`, which refuse each of them: a shader has no exceptions and no references, so there is nothing a check could report.

### A program without try and catch

| Option | Default | With it |
|---|---|---|
| `--no-try-catch` | off; on by itself for a platform whose language has no `try` and `catch` (`roku-7.1`) | The program is built without `try` and `catch`: nothing that is thrown is caught, and something thrown ends the program. |

- **For the target `brightscript` only.** It is refused for the targets `c`, `js`, `java`, `python`, `hlsl`, `glsl` and `metal`. A C program without `try` and `catch` is for embedded platforms, which do not exist yet: nothing of it is built.
- **The platform decides by itself.** A program for a platform whose language has no `try` and `catch` is built this way without the option: `roku-7.1`, since BrightScript has `try`, `catch` and `throw` from Roku OS 9.4 on. The option builds a program for a newer platform the same way.
- **A `catch` clause is never entered.** It is not in the program at all.
- **A `finally` block still runs** on every way out of its `try` that is no error: the end of the body, `return`, `break`, `continue` and `goto`. So does what is a `finally` block in C#: the `Dispose` of a `using` statement and of a `foreach`. A value that is returned is evaluated before the `finally` block runs, as in C#.
- **`throw` ends the program.** The exception is reported as one that nothing caught (`Unhandled exception. System.InvalidOperationException: the message`, on standard error with `--run` and on the debug console of a device), and the program ends there, with exit code 1 where it has one. No `finally` block runs for it, and nothing after it. A check that fails (`--bounds-checks` and the others) throws its exception the same way.
- Such a program is for code that throws only for what cannot go on. Code that throws and catches in order to go on (a parser that reports a wrong input with an exception) has to test for it instead.
- C# code can test for such a build with `#if`: the symbol `CS2X_NO_TRY_CATCH` is defined in every project of it, the core library included.

```csharp
static int Read(string name)                  // built without try and catch:
{                                             //
    using (var file = new Resource(name))     //   file = new Resource(name)
    {                                         //
        try                                   //
        {                                     //
            if (file.IsEmpty) return 0;       //   if file.IsEmpty: the result is 0, go on at "Count()"
            return file.Parse();              //   else: the result is file.Parse(); a throw in Parse ends the program
        }                                     //
        catch (FormatException)               //   (never entered, and not in the program)
        {                                     //
            return -1;                        //
        }                                     //
        finally                               //
        {                                     //
            Count();                          //   Count()
        }                                     //
    }                                         //   file.Dispose()
}                                             //   return the result
```

The test program is `Tests/BrightScript/NoTryCatch`, and the test applications run on `roku-7.1` to their end or to their first `throw`.

### Collection layout (speed or memory)

| Option | Values | Default | What it does |
|---|---|---|---|
| `--collections <layout>` | `speed`, `memory` | the platform's: `speed` on every platform so far | How the generic collections (`List<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>`) keep their items in a C program. `speed`: in an array with spare capacity that doubles when it is full, and the collection counts its items, so adding an item is a store and a count. `memory`: in an array exactly as long as the collection, resized by one item at a time, so nothing is kept spare and the collection has no count of its own. |

- **The default is the platform's.** A platform decides which layout its programs have, and the option overrides it. Every platform so far favors speed. `--collections speed` is that default written out.
- **What each costs**, measured on Windows with Visual C++ 14.52. 22 million `Add` calls and a `foreach` over the items: 37 ms with `speed` and 94 ms with `memory` (PortableGC; 45 and 87 ms with BoehmGC). 200,000 lists of 20 numbers each: 57 MB of heap with `speed` and 32 MB with `memory` (PortableGC; 53 and 29 MB with BoehmGC).
- **A dictionary and a set.** With `speed` the entries are in an array with spare room, each with its hash code, and a removed entry is kept for the next key. With `memory` the array is exactly as long as the dictionary, an entry has no hash code, a key that is added resizes the array by one entry, and a removal moves the last entry into the place of the removed one. A dictionary of 2 million numbers that is filled, read 10 million times and walked, on Windows with Visual C++ 14.52 and PortableGC: 177 ms and a heap of 63 MB with `speed`, 200 ms and 35 MB with `memory`.
- **What a program sees.** The same `List<T>`, `Dictionary<TKey, TValue>` and `HashSet<T>` with the same members. `GetBackingArray()` differs: the array is longer than the collection with `speed` and exactly as long with `memory`. With `memory` a dictionary or a set must not be removed from while a `foreach` walks it, and what is left after a removal is in another order (see "Collections" and "Dictionaries and sets").
- **For the target `c` only.** It is refused for the targets `js`, `java`, `python` and `brightscript`: their collections have one layout, the one of the target. It is refused for the targets `hlsl`, `glsl` and `metal`, which have no collections.
- C# code can test the layout with `#if`: `CS2X_COLLECTIONS_MEMORY` is defined in every project when the collections have the memory layout. The C core library has each layout of a collection in a file of its own (`List.cs` and `List.Memory.cs`, and the same for `Dictionary` and `HashSet`), each the whole class, and a build compiles one.

### Vectors and SIMD

| Option | Default | What it does |
|---|---|---|
| `--no-simd` | off | Computes the vector types of `System.Numerics` and `System.Runtime.Intrinsics` (`Vector<T>`, `Vector64<T>`, `Vector128<T>`, `Vector256<T>`, `Vector512<T>`, `Vector4`, `Quaternion`, `Matrix4x4`) with plain C that is the same for every processor. It is the master switch for SIMD: `--simd-level`, `--simd-vector` and `--simd-extension` are ignored next to it, and the build is the one without any of them. A build without those is that already, so the option changes something only next to one of them. |
| `--simd-level <none\|x86-64-v1\|x86-64-v2\|x86-64-v3\|x86-64-v4\|armv8-a\|armv9-a\|rv64gcv>` | `none` | The level of processors the whole program is built for: the C compiler may use its instructions everywhere, and the vector types are computed with them. x64: `x86-64-v1` to `x86-64-v4`; ARM64: `armv8-a` and `armv9-a`; 64-bit RISC-V: `rv64gcv`. `none`, the default, asks for nothing. |
| `--simd-vector <type>=<set>[,<type>=<set>...]` | what the level gives each type | Puts one vector type on an instruction set, in place of the one the level gives it. The types are `vector64`, `vector128`, `vector256`, `vector512` and `vector` (`Vector<T>`); the sets are `software`, `sse2`, `sse4.2`, `avx2`, `avx512`, `neon`, `rvv` and `rvv256`. The option can be given more than once; a type is named once. |
| `--simd-extension <name>[,<name>...]` | none | Instructions a processor of the level may lack: the C compiler may use them in the whole program. The option can be given more than once; a name is given once. |

The options, their names and their values are those of IL2X, so one build script is for both compilers.

- **SIMD is off until a build asks for it.** Without an option every vector type is plain C, on every platform: a vector is a struct of its elements and an operation is one statement for each element, written out (sixteen statements for the sixteen `int` of a `Vector512<int>`, and no loop that the C compiler would have to unroll), in plain C89. It is the same C for every compiler; one of them, Visual C++, makes slower programs of it than it would of loops ("Compilers"). The types work and give the same results; they are not computed with SIMD instructions, and `Vector.IsHardwareAccelerated` is false. That is the baseline a program is first built and tested with. A build asks for SIMD with a level (`--simd-level x86-64-v1` and up), or with a set for a vector type (`--simd-vector vector128=sse2`).
- **Where SIMD is used.** In a build that asks for it, when the C is compiled as C99 or later: on x64 with GCC, Clang and Visual C++, on ARM64 with GCC and Clang, and on 64-bit RISC-V with Clang, and with GCC from version 14 on. A vector is a SIMD register and an operation is one instruction, or a few. `--simd-level x86-64-v1` is SSE2, which is part of every x64 processor, and `--simd-level armv8-a` is NEON, which is part of every ARM64 processor, so those programs need nothing the platform does not promise. A platform with a higher baseline (`win-11` on x64: SSE4.1) lets GCC and Clang use it for the same code.
- **Where it is not.** Every build without a level and without a set for a type, every build with `--no-simd`, 32-bit x86, the hosted platforms, and a platform whose C is C89 (`win-xp`): plain C89. Two compilers get plain C whatever the build asks for: Visual C++ for ARM64 (`win-10` and `win-11` with `--arch arm64`; Clang computes the same program with NEON there), and a GCC older than 14 for RISC-V, which would compute the vectors without one instruction of the vector extension. `IsHardwareAccelerated` is false in those programs, and they print the same.
- **A level is what every processor of it has, and nothing more.** `--simd-level` names a level of processors as their makers and the C compilers do (`x86-64-v3`, `-march=armv8-a`, `-march=rv64gcv`). A level has only what its specification requires of every processor of the level. Anything a processor of the level may lack is an extension, which a build has only when `--simd-extension` names it, also where a C compiler switches it on with the name of the level: `armv9-a` is ARMv9.0-A, built without SVE and SVE2, which are options of such a processor; the registers of 256 bits of RISC-V are the extension `zvl256b`. There is one exception, and it is on purpose: `armv8-a` has NEON, which ARMv8.0-A lets a processor lack on paper, because no ARM64 processor a system runs on was ever made without it. A platform for a 32-bit ARM processor, if CS2X gets one, has NEON as an extension (`neon` on top of the level `armv7-a`, as in IL2X), not as part of the level.

  | Level | What the C compiler may use in the whole program | What it gives the vector types |
  |---|---|---|
  | `none` (the default) | nothing beyond the platform | plain C for each |
  | `x86-64-v1` | nothing beyond the platform: every x64 processor has SSE and SSE2 | `sse2` for each: registers of 128 bits |
  | `x86-64-v2` | CMPXCHG16B, LAHF-SAHF, POPCNT, SSE3, SSSE3, SSE4.1, SSE4.2 | `sse4.2` for each: registers of 128 bits |
  | `x86-64-v3` | those of `x86-64-v2`, and AVX, AVX2, BMI1, BMI2, F16C, FMA, LZCNT, MOVBE, XSAVE | `sse4.2` for `Vector64<T>` and `Vector128<T>`, `avx2` for `Vector256<T>`, `Vector512<T>` and `Vector<T>` |
  | `x86-64-v4` | those of `x86-64-v3`, and AVX-512 F, BW, CD, DQ and VL | as `x86-64-v3`, and `avx512` for `Vector512<T>`. `Vector<T>` stays on `avx2`, at 256 bits |
  | `armv8-a` | nothing beyond the platform: every ARM64 processor has NEON | `neon` for each: registers of 128 bits, and of 64 bits for a `Vector64<T>` |
  | `armv9-a` | what ARMv9.0-A requires, which is what ARMv8.5-A has. No SVE and no SVE2 | `neon` for each |
  | `rv64gcv` | the vector extension (V) | `rvv` for each: registers of 128 bits or more, as the processor has them. With the extension `zvl256b`: `rvv256` for `Vector256<T>`, `Vector512<T>` and `Vector<T>` |
- **What a level gives a type that has no set of its own.** The instructions of the level for registers as wide as the type, or the widest narrower ones: `Vector64<T>` and `Vector128<T>` get the instructions of 128 bits, `Vector256<T>` those of 256 bits where the level has them (`avx2` from `x86-64-v3` on, `rvv256` with `zvl256b`) and what `Vector128<T>` is on everywhere else, and `Vector512<T>` gets `avx512` at `x86-64-v4` and what `Vector256<T>` is on everywhere else. `Vector<T>` is as `Vector256<T>` where the level has registers of 256 bits and as `Vector128<T>` everywhere else. At `x86-64-v4` it stays at 256 bits, as in .NET; `--simd-vector vector=avx512` makes it 512 bits wide.
- **A set for one type.** `--simd-vector vector256=avx2` puts `Vector256<T>` on AVX2 whatever the level gives it. `vector128` is also `Vector4`, `Quaternion` and `Matrix4x4`, which are computed with `Vector128<T>`. `software` is plain C for that type. `sse2`, `sse4.2`, `avx2` and `avx512` are for an x64 processor, `neon` for ARM64, and `rvv` and `rvv256` for 64-bit RISC-V (the vector extension, and the same with registers of at least 256 bits, which needs `--simd-extension zvl256b`).
  - A set above the level raises the level the program is built for: `cs2x App --simd-vector vector256=avx2` without a level is a build for `x86-64-v3`, in which `Vector256<T>` is computed with AVX2, `Vector512<T>` with two halves of it and every other vector type with plain C. The level that was asked for is what the other types go by.
  - A set below the level takes instructions from that type alone: `cs2x App --simd-level x86-64-v3 --simd-vector vector128=software` computes `Vector128<T>` and `Vector4` with plain C, and the program is still built for `x86-64-v3`.
  - A set whose registers are wider than the type is an error (`vector128=avx2`). `Vector64<T>` takes the sets of 128 bits, and `Vector<T>` takes any set and is as wide as its registers.
  - A type is named once on a command line.
- **An extension.** `--simd-extension aes,sha` lets the C compiler use the AES and SHA instructions in the whole program. An extension is on only when it is named. It needs its level in the level the program is built for (an error below it: `The SIMD extension 'avxvnni' needs the level x86-64-v3, ...`) and never raises it, and it is one of a kind of processor. An extension that every processor with it has together with another brings that one (`vaes` brings `aes`, `sve2` brings `sve`). So far an extension changes what the C compiler may use and, for two of them, what the vector types do (below); the classes of `System.Runtime.Intrinsics` that call such instructions by name are not part of CS2X yet.

  | Processor | Level it needs | Extensions |
  |---|---|---|
  | x64 | `x86-64-v1` | `aes`, `pclmulqdq`, `serialize`, `sha` |
  | x64 | `x86-64-v2` | `gfni` |
  | x64 | `x86-64-v3` | `avxvnni`, `vpclmulqdq` (brings `pclmulqdq`), `avxvnniint8`, `avxvnniint16`, `vaes` (brings `aes`), `avxifma`, `avxneconvert`, `sha512`, `sm3`, `sm4` |
  | x64 | `x86-64-v4` | `avx512vbmi`, `avx512vbmi2` (brings `avx512vbmi`), `avx512vnni`, `avx512ifma`, `avx512bitalg`, `avx512vpopcntdq`, `avx512vp2intersect`, `avx512bf16` |
  | ARM64 | `armv8-a` | `aes`, `crc32`, `dp`, `sha`, `rdm`, `sha3`, `sm4`, `i8mm`, `bf16`, `fcma`, `jscvt`, `frintts`, `lut`, `faminmax`, `fp16`, `fp16fml` (brings `fp16`) |
  | ARM64 | `armv8-a` | SVE: `sve`, `sve2` (brings `sve`), `svesha3`, `svesm4`, `sveaes`, `svebitperm` (each brings `sve2` and `sve`), `svepmull128` (brings `sveaes`). For Linux and Windows, and not for Visual C++ |
  | ARM64 | `armv8-a` | SME: `sme2`, `smef64f64` (brings `sme2`). For macOS and Linux, and not for a build with SVE |
  | 64-bit RISC-V | `rv64gcv` | `zba`, `zbb`, `zbc`, `zbs`, `zvl256b` |
  - `zvl256b` is the one extension that gives vector types other instructions: with it `Vector256<T>`, `Vector512<T>` and `Vector<T>` are on `rvv256`, and a `Vector<T>` is 256 bits wide.
  - An extension with SVE leaves the types on NEON, also on a processor whose SVE registers are wider, and `Vector<T>` stays 128 bits. What changes is what the C compiler may use for them: SVE has instructions NEON lacks, and Clang uses them on a register of NEON. It divides integers in a register (not with `--arithmetic-checks`, which checks each division) and multiplies 64-bit integers in one instruction. GCC 12 makes the same code as without the extension. Measured on a Cortex-A720 with Clang 22, a division of two `Vector128<int>`: 17.2 ns with NEON alone, 3.5 ns with SVE; of two `Vector128<long>`: 11.9 and 5.5 ns; of two `Vector128<byte>`: 35.3 and 11.2 ns.
  - A program with SVE is built for SVE registers of 128 bits (`-msve-vector-bits=128`), as in IL2X.
  - `sm4` of ARM64 is refused for macOS: no processor of Apple has it. SVE is refused for macOS for the same reason, and SME for Windows.
- **What the C compiler is given.** The instructions of the level the program is built for and of its extensions, and it may use them anywhere in the program, not only for the vector types: GCC and Clang do not put a function into another one that is compiled for other instructions, so a type with instructions of its own would make every operation on it a call. That is so for a program without vector types too: `cs2x App --simd-level x86-64-v3` builds it for the processors of that level.
  - x64: GCC and Clang get one option for each feature of the level (`-mavx2` and so on) and one for each extension (`-maes`, `-mgfni`, `-mavx512vnni`). Visual C++ gets `/arch:SSE4.2`, `/arch:AVX2` or `/arch:AVX512` for the level, and has no option for an extension.
  - ARM64: NEON needs no option. For `armv9-a` GCC and Clang get `-march=armv9-a+dotprod+nosve` (the compilers switch SVE and SVE2 on with the name of the architecture, and a loop then becomes SVE code that a processor without SVE cannot run; the dot product of the level is named because Clang 14 has its functions only then), and Visual C++ from Visual Studio 2022 17.10 on gets `/arch:armv9.0`. An extension is a part of the `-march` option (`+aes`, `+crc`, `+dotprod`, `+sve2`), and some make it a later architecture: `fcma` and `jscvt` ARMv8.3, `frintts` ARMv8.5, `rdm` ARMv8.1 with Clang, and several ARMv8.2 with GCC, which has their functions only there. On a Mac nothing is named for what the first processor of Apple has, and what came later is added to that processor (`-mcpu=apple-m1+i8mm+bf16`).
  - RISC-V: GCC and Clang get `-march=rv64gcv`, with the extensions in its name (`-march=rv64gcv_zba_zbb_zvl256b`). A GCC from version 14.3 on also gets `-mrvv-max-lmul=m4` (`m2` with `zvl256b`): a vector type that is wider than a register is then a group of registers, where GCC by itself computes it in halves that go through memory. A Clang before version 23 gets `-fno-slp-vectorize` after `-O2`. (That Clang without its option, and GCC 14.1 and 14.2 with `-mrvv-max-lmul`, compile correct C wrongly for the vector extension; see "Compilers".)
- **What a type is computed in.** A type that is no wider than the registers of its set is one register. A wider type is two halves, each computed on the same set: a `Vector256<T>` on SSE2 is two registers of 128 bits, a `Vector512<T>` on SSE2 four, a `Vector512<T>` on AVX2 two of 256 bits. A `Vector64<T>` is half a register of 128 bits with GCC and Clang and plain C with Visual C++, which has nothing that narrow for x64. Visual C++ is given the intrinsics up to 256 bits, so with it a `Vector512<T>` on AVX-512 is two halves of AVX2. Where a set has no instruction for an operation (a division of integers, and with Visual C++ the product and the order of 64-bit integers before AVX-512) it is done element by element. `Vector64.IsHardwareAccelerated`, `Vector128.IsHardwareAccelerated`, `Vector256.IsHardwareAccelerated`, `Vector512.IsHardwareAccelerated` and `Vector.IsHardwareAccelerated` say whether the type is one register as wide as itself.
  - ARM64: NEON has registers of 128 and of 64 bits, so a `Vector64<T>` and a `Vector128<T>` are one register each, a `Vector256<T>` is two registers of 128 bits and a `Vector512<T>` four. Integers are divided element by element, as on x64, unless the build has SVE. Visual C++ gets plain C at every level of ARM64.
  - RISC-V: an instruction of the vector extension takes a group of two, four or eight registers as one, so every type is one vector, whatever its width: with `rvv` a `Vector256<T>` is a group of two registers and a `Vector512<T>` a group of four, with `rvv256` a `Vector256<T>` is one register and a `Vector512<T>` a group of two. A `Vector64<T>` and a `Vector128<T>` take a part of one register. `IsHardwareAccelerated` is true for each of the five types. The extension divides integers, so there the division of an integer vector is one instruction as well (element by element with `--arithmetic-checks`, which checks each division).
- **How wide a `Vector<T>` is.** As wide as the registers of its set: 128 bits (at `software`, so in every build without an option, and at `sse2`, `sse4.2`, `neon` and `rvv`), 256 bits with `avx2` and `rvv256`, 512 bits with `avx512`. So `Vector<T>` follows the level up to 256 bits, which is what makes it faster at a higher one, and `Vector<float>.Count` is 4, 8 or 16: a constant of the build. A program that depends on the count, or prints a whole `Vector<T>`, is another program at `x86-64-v3` than at `x86-64-v1`; `--simd-vector vector=sse2` keeps it at 128 bits at any level, and so does `--no-simd`, which turns the level off with it. The types of a fixed width never change their count.
- **What a program asks the processor when it starts.** Not whether it has the instructions of the level and the extensions. On a processor without them (a program built for `x86-64-v3` on a processor without AVX2) the program crashes at the first such instruction it reaches: the system ends it for an illegal instruction, and the program says nothing of its own. Build for the processors the program is to run on; `x86-64-v1` runs on every x64 processor and `armv8-a` on every ARM64 processor. `armv9-a` is for an ARM64 processor of ARMv9 (a Cortex-A510 or later, for example). Nothing is chosen while the program runs either: there is one way to compute each vector type, the one the build chose. Two things are asked, because no instruction would fail on them and the program would compute wrong values without a word. Both end the program before any of its code runs, with a message and exit code 70:
  - A program with `zvl256b` reads how wide the vector registers are, and ends where they have fewer than 256 bits. The compiler sets the length of a vector of 256 bits without asking, and a processor with registers of 128 bits would compute with the first half of each vector.
  - A program with SVE asks for SVE registers of 128 bits. On Linux it asks the system, which sets that width for the program on a processor with wider registers. On Windows, which has no such call, it reads the width from the processor and ends where it is not 128 bits. It ends on a processor or a system without SVE too.

  The check of the kind of processor and of the system ("Platforms") is another matter, and every native program has it.
- **`--no-simd` turns all of it off.** It is the master switch: a build with it is the build without a level, without a set for any type and without an extension, whatever `--simd-level`, `--simd-vector` and `--simd-extension` say next to it, before it or after it on the command line. Every vector type is plain C, the C compiler is given no instructions of a level, and a `Vector<T>` is 128 bits wide. `cs2x App --simd-level x86-64-v3 --no-simd` writes the same C, gives the C compiler the same command and builds the same program as `cs2x App`. The other options are ignored, not refused: next to `--no-simd` they are no error, also for a platform that has no such level (`--platform win-10 --arch arm64 --simd-level x86-64-v3 --no-simd` builds). So it is one switch in a build script that turns everything about SIMD off without taking the other options out, and in a build without them it changes nothing at all. A program that depends on how wide a `Vector<T>` is (it prints a whole one, or its `Count`) is another program with `--no-simd` than at `x86-64-v3`, as it is at another level. The C that `cs2x` generates is the same with and without every option here, but for the comment at its top, which names the level: a set is a number in a macro that the native header of the vector types reads (`CS2X_SIMD_VECTOR256=3`), a level and an extension are options of the C compiler, and `--no-simd` has no macro, because it is the build without them.
- **Where the options are allowed.** The three options are for the platforms of the target `c` that are a machine, and each level, set and extension for the platforms of its processor: `x86-64-v1` to `x86-64-v4`, `sse2`, `sse4.2`, `avx2` and `avx512` for an x64 platform; `armv8-a`, `armv9-a` and `neon` for a platform on ARM64 (`--arch arm64` with `win-10`, `win-11`, a Linux or a macOS platform); `rv64gcv`, `rvv` and `rvv256` for a platform on 64-bit RISC-V (`--arch riscv64` with a Linux platform). They are refused for a platform with another processor and for a hosted platform, except with `none` and `software`, which ask for nothing (`Option '--simd-level' sets the level of x64 processors a program is built for, and platform 'win-10 arm64' is for another kind of processor. ...`), and for the targets `js`, `java`, `python`, `brightscript` and `hlsl`. Next to `--no-simd` they are ignored, and so not refused for any platform of the target `c`. Visual C++ refuses to build a program with SVE: it has no SVE vectors (`Visual C++ cannot build a program with SVE ...`). It refuses `bf16` the same way: it has no functions for BFloat16 numbers. BoehmGC is built for the platform, not for the level.
- **Names that are gone.** The options `--simd-vector64`, `--simd-vector128`, `--simd-vector256` and `--simd-vector512`, the set `none` (it is `software`), the set `sve2` (SVE is the extensions `sve` and `sve2`) and the level `rv64gcv_zvl256b` (it is `rv64gcv` with the extension `zvl256b`) are unknown names like any other.
- **Floats are the same at every level.** From AVX2 on a processor can multiply and add in one instruction that rounds once (FMA), and every ARM64 and RISC-V processor can. GCC and Clang are told not to use it where the C# multiplies and then adds (`-ffp-contract=off`), so a program prints the same numbers at every level and on every processor. One compiler does it all the same: GCC 14 to 16 for the vector extension of RISC-V (a program built for `rv64gcv`) multiply and add float vectors in one instruction whatever they are told, and cs2x leaves them to. The last digit of a float can differ there: `d * d - d` for 0.1 in a `Vector128<double>` prints `-0.09000000000000001` where C# and every other compiler print `-0.09`. Clang keeps the two operations, so a program that needs the digits of C# on RISC-V is built with Clang ("Compilers").
- **The same results.** A program prints the same without an option, with SIMD and with `--no-simd`, at every level, with every extension and with every compiler, as long as its `Vector<T>` is as wide: an element is computed the same way in all of them, and a sum (`Vector.Sum`, `Vector.Dot`, `Vector4.Dot`) adds the elements from the first to the last in all of them.
- **What it costs a program that has no vectors.** The types and their native code are part of a program only when it uses them, and of the native code only the part of the types it uses (a program with `Vector4` alone has nothing of `Vector512<T>`). Its C is the same with and without every option here. A level is still about the whole program: with one, the C compiler builds it for the processors of that level.
- **What a level gains**, measured on Linux x64 with GCC 16.2 and Clang 23.1, PortableGC, as seconds with SIMD (`--simd-level x86-64-v1` where no level is named) and in plain C (measured with `--no-simd`, which is the build without options). 1024 `Vector4` moved by a `Matrix4x4`, 200,000 times: 0.18 and 0.27 (GCC), 0.18 and 0.36 (Clang). 30 million products of two `Matrix4x4`: 0.15 and 0.22, 0.12 and 0.19. The largest of 4096 `int` and a count of those above a limit with `Vector<int>`, 300,000 times: 0.20 and 0.13, 0.20 and 0.42. `left * right + one` over 4096 `float` with `Vector<float>`, 400,000 times: 0.19 and 0.19, 0.20 and 0.20; the same loop written with plain `float` takes 0.56 and 0.70, with or without the option. Where the two are close, or the plain C is the faster one, the C compiler turned the plain C into SIMD instructions by itself: plain C is written out element by element, with no loop, and both compilers make SIMD instructions of such statements where they can. With a level and the types of a fixed width, the same loops (GCC and Clang; a `Vector<T>` or a wider type does more in each pass): `Vector<float>` 0.19 and 0.20 at `x86-64-v1`, 0.17 and 0.17 at `x86-64-v3`. `Vector256<float>` 0.16 and 0.17 at every level (two registers of SSE2, or one of AVX2), and the same with `--no-simd`. `Vector128<int>` 0.20 and 0.20 at `x86-64-v1`, 0.13 and 0.07 at `x86-64-v2` and `x86-64-v3` (SSE4.1 has the larger of two `int` as one instruction), 0.13 and 0.42 with `--no-simd`. `Vector512<int>`, the largest and the count, 0.13 and 0.12 at `x86-64-v1` (four registers of SSE2), 0.04 and 0.04 at `x86-64-v3`, 0.13 and 0.26 with `--no-simd`. `x86-64-v4` could not be measured: the machine has no AVX-512.
  - Linux ARM64 (GCC 12.2 and Clang 14.0, PortableGC), seconds in plain C and with `--simd-level armv8-a`. 1024 `Vector4` moved by a `Matrix4x4`, 200,000 times: 1.05 and 0.33 (GCC), 0.59 and 0.33 (Clang). The largest of `int` with `Vector128<int>`: 0.12 and 0.49, 0.59 and 0.25. `left * right + one` with `Vector256<float>` and the largest of `int` with `Vector512<int>`, together: 0.31 and 0.38, 0.33 and 0.33. `left * right + one` with `Vector<float>`: 0.33 and 0.33, 0.34 and 0.34. Where plain C is as fast as NEON, or faster, the compiler made NEON of the plain C by itself; GCC 12.2 does that with the vectors of `int` and `float`, and computes the `Vector4` one float at a time.
  - Linux on 64-bit RISC-V (PortableGC, a processor with vector registers of 256 bits), seconds in plain C, with `--simd-level rv64gcv` and with `--simd-level rv64gcv --simd-extension zvl256b`, first with Clang 18.1, then with GCC 14.2 and then with GCC 15.2. `Vector<float>`: 6.9, 4.7 and 2.8; 6.4, 4.4 and 2.2; 7.0, 5.7 and 3.9. `Vector128<int>`: 2.5, 1.8 and 1.8; 2.5, 1.0 and 1.0; 2.5, 1.0 and 1.0. `Vector256<float>` and `Vector512<int>` together: 7.7, 4.7 and 3.1; 8.5, 24.5 and 9.9, because GCC 14.2 computes a type that is wider than a register in halves ("What the C compiler is given"), which is slower there than its plain C; 8.7, 5.1 and 4.1 with GCC 15.2, which is given the option against that. GCC 13.2 computes the vector types in plain C there ("Where it is not"): 6.4, 1.4 and 6.5 for the three programs without a level. A level gives it the instructions for that plain C and gains nothing: 6.5, 2.5 and 8.1 with `rv64gcv`.
  - One case is slower with the vector extension than without it on that machine, with every compiler measured: the 1024 `Vector4` moved by a `Matrix4x4` take 3.5 in plain C, 9.4 with `rv64gcv` and 8.6 with `zvl256b` as well with Clang, and 2.8, 3.9 and 3.5 with GCC 14.2 and with GCC 15.2. Two things add up with Clang. A `Vector4` that is a vector of the extension is slower on that processor than four floats computed one by one, with GCC as well; and that Clang is used without its SLP vectorizer in such a program ("Compilers"), with which the same build took 5.0. `--simd-vector vector128=software` next to the level, which leaves `Vector4`, `Quaternion` and `Matrix4x4` in plain C and the other types on the extension, takes 5.2 with Clang, which still uses the extension for the plain C, and 1.6 with GCC 14.2 and 2.1 with GCC 15.2, which make instructions of the extension of the plain C by themselves and are fastest that way. The product of two `Matrix4x4` goes the other way: 30 million of them take 3.8 in plain C, 2.3 with `rv64gcv` and 2.1 with `zvl256b` as well with Clang, and 2.4, 1.4 and 1.0 with GCC 14.2. So a program that mostly moves `Vector4` by a `Matrix4x4` is fastest there without a level with Clang and with `--simd-vector vector128=software` next to a level with GCC, and one that computes on arrays with `Vector<T>` or the wider types gains the most from one. cs2x does not choose that for a program: `Vector4`, `Quaternion` and `Matrix4x4` follow `vector128` of `--simd-vector` on RISC-V as everywhere, and `--simd-vector vector128=software` next to a level leaves them in plain C.
- **The options are for the target `c` only.** The targets `js`, `java`, `python` and `brightscript` have the same vector types and compute them in their own language, element by element: there is no SIMD there, so there is nothing for an option to choose, and `--no-simd`, `--simd-level`, `--simd-vector` and `--simd-extension` are refused for them ("Vectors on the other targets" under "The core library: differences from .NET"). The target `hlsl` has neither the types nor the options: a program that uses the types is refused there by the C# compiler ("The type or namespace name 'Numerics' does not exist").
- None of these options has a symbol for `#if`, `--no-simd` included: `Vector<T>.Count` and the `IsHardwareAccelerated` of each type are constants of the build that say what it got.
- **An extension also switches its intrinsics class on.** `Aes.IsSupported` is true in a build with `--simd-extension aes`, and `Avx2.IsSupported` in a build for `x86-64-v3`: "The intrinsics classes (C target)" under "The core library: differences from .NET". An extension .NET has no class for has a class of CS2X: "The classes of `System.Runtime.Intrinsics.Extensions` (C target)" there.
- The types and what they do differently from .NET: "Vectors (C target)" and "Vectors on the other targets" under "The core library: differences from .NET".

### Threads

A program that starts threads gets threads of the system where the platform has them (every platform but `asmjs`), built for speed. On `asmjs`, which has no threads, the threads of a program take turns on one thread (the `nested` kind below). A program that cannot start a thread pays nothing for threads, with or without these options.

| Option | Default | What it does |
|---|---|---|
| `--thread-emulation` | off | Runs every thread of the program on one thread of the system, taking turns. A platform without threads gets this without asking; on other platforms it is for testing, and for a device whose Linux lacks what real threads need (`linux-embedded-6`, `linux-embedded-7`). Refused for a standard Linux (`linux-standard-6`, `linux-standard-7`), which every Linux machine is, and for the macOS platforms, with or without a kind. Emulated threads behave like real ones before they are fast. Without a kind it is `stackful` where the platform has it, and `nested` otherwise. |
| `--thread-emulation=stackful` | | Emulation where every thread has its own stack (fibers on Windows, the contexts of the C library on Linux). An error for a platform without a way to switch stacks. |
| `--thread-emulation=nested` | | Emulation in plain C89 without stack switching. A started thread runs to its end on top of another thread's stack, and a program that needs more than that stops with a message. |

The target `js` has no threads. A program that can start a thread is refused when it is transpiled, and these options are refused for it.

The target `java` has the threads of Java: every thread of a program is a thread of the Java virtual machine. These options are refused for it: it does not emulate threads.

The target `python` has the threads of Python: every thread of a program is a thread of the Python that runs it, and Python lets one of them run at a time. These options are refused for it: it does not emulate threads.

The target `brightscript` has no threads either: the code of a Roku channel runs on one thread. A program that can start a thread always gets the `nested` kind of emulation, written in BrightScript, with or without `--thread-emulation` or `--thread-emulation=nested`. `--thread-emulation=stackful` is refused for it: BrightScript has no way to switch stacks. See "Threads (BrightScript target)".

The targets `hlsl`, `glsl` and `metal` have no threads, and these options are refused for them.

## Targets

A target is the output: what the program is transpiled to. No option names it. The compiler does: each compiler takes one kind of output, and no compiler is one of two targets.

| Target | What it is | Named by | For | `--arch` |
|---|---|---|---|---|
| `c` | C source with C89 as the baseline and, with a C compiler, a program built from it. | no `--compiler`, or `--compiler gcc`, `clang`, `msvc` or `auto` | native platforms and hosted platforms | the processor of the platform; `none` for `wasm-2.0`, `asmjs` and `pnacl-37` |
| `js` | JavaScript source: one file that a browser or node.js runs. | `--compiler js`, or the compiler of one engine: `js-chrome-41`, `js-firefox-40`, `js-safari-9`, `js-node-4` | JavaScript platforms (`es6`) | `none` |
| `java` | Java source: one `.java` file for each C# type and, built by the Java compiler of a JDK, one `.jar` that a Java virtual machine runs. | `--compiler javac`, which is `javac-25` | the systems of the native platforms (Windows, Linux, macOS) | the processor of the platform, as for `c` |
| `python` | Python source: one file that Python 3 or Python 2.7 runs. | `--compiler cpython`, which is `cpython-3.4`, or `cpython-2.7` | the systems of the native platforms | `none` |
| `brightscript` | BrightScript source: a Roku channel with one source file, which a Roku device runs. | `--compiler brightscript` | Roku platforms | `none` |
| `hlsl` | HLSL source: the shaders of a project, one file with a vertex and a pixel function for each, which fxc or dxc compiles into one binary file (`<Class>.shader`) with the metadata of the shader and the compiled program of each stage. | `--compiler fxc` or `dxc` | the systems of the native platforms | `hlsl`, or a version of it (`hlsl-3.0`) |
| `glsl` | GLSL source: the shaders of a project, one file for the vertex and one for the pixel function of each, built into one binary file (`<Class>.shader`) with the metadata of the shader and the program of each stage: its GLSL for OpenGL, which the driver compiles when a program loads it, or the SPIR-V glslc compiled it to for Vulkan. | `--compiler driver` or `glslc` | the systems of the native platforms | `glsl`, or a version of GLSL (`glsl-3.30`) or of GLSL ES (`glsl-es-3.00`) |
| `metal` | Metal Shading Language source: the shaders of a project, one file for the vertex and one for the pixel function of each, built into one binary file (`<Class>.shader`) with the metadata of the shader and, for each stage, the library of Metal that Apple's compiler made of it. | `--compiler metal` | the systems of the native platforms | `msl`, or a version of the Metal Shading Language (`msl-2.3`) |

- `c` is the default: a command line without `--compiler`.
- The compiler names the target and the platform does not: `--platform es6` without `--compiler js` is refused, and so are `--compiler js --platform win-11`, `--compiler brightscript --platform win-11` and `--compiler javac --platform roku-9.4`.
- The version of the language a target writes is part of the name of its compiler where a compiler takes one version (`javac-25`, `cpython-3.4`, `cpython-2.7`), and part of the architecture where one compiler takes several (`--arch hlsl-3.0`: fxc compiles HLSL 1.1 to 5.1; `--arch glsl-es-3.00`: a driver compiles GLSL and GLSL ES; `--arch msl-2.3`: Apple's compiler compiles every version of the Metal Shading Language). There is no option for the version, and it is never a platform. JavaScript is the exception: its platform is the level of the language (`es6`).
- `--target` does not name a target. It is the graphics API of a shader build (`--target d3d-11`), and an error with every other compiler.
- `--target-extension` turns on what a target leaves off until it is named, and is an error with a target that has no extensions. The targets `glsl` and `hlsl` have some (see "Target extensions"); the target `metal` has none.
- The name of a target is what messages and `cs2x targets` call it, and what a project file sees as the property `CS2XTarget`.

### The JavaScript target

- The program is one file, `<project>.js`, in strict mode and inside one function, so it adds no name to the page or the module that loads it. The syntax is the one of ES5; what it needs beyond that is typed arrays and a few functions of the ES2015 library, which "JavaScript platforms" lists.
- A project is compiled against `CS2X.CoreLib.JS`. A project file picks the core library by the property `CS2XTarget`, which `cs2x` sets to the name of the target, and every project of the build has the symbol `CS2X_JS`.
- `long` and `ulong` are two 32-bit numbers each: two variables, two fields, two arguments, two elements of an `Int32Array`. No object is made for a value and `BigInt` is not used, and every operation gives what it gives in C. The other integers, `char` and `float` are numbers of JavaScript: an `int` is kept a 32-bit integer, which is its fast form in an engine, and the others are in the range of their type where the program casts them (see "Numbers on each target" in `SPEC.md`). A string is a JavaScript string, and an array of numbers is a typed array.
- The garbage collector is the one of the engine, which cannot be told to run and reports nothing. No method of `GC` throws: `GC.Collect()` does nothing, and `GC.GetTotalMemory()` and `GC.CollectionCount()` return 0. They are silent; in a build with `--debug` each says so once on standard error.
- Next to the program `cs2x` writes a page, `<project>.html`, and names it. A browser that loads the page runs the program; the page shows what the program prints, and when the program ends the title of the page ends with its exit code: `(exit code 0)`. Everything is in the two files, so the page loads from a file as well as from a web server. `Main` runs while the page loads, so the page shows the output when `Main` has returned. A program built with `--compiler js-node-4` has no page.
- A page of its own loads the program with one `script` element. Before that it may define an object `cs2x_host` with any of `write(text)`, `error(text)`, `exit(code)` and `args` (an array of strings, the arguments of `Main`). Without it, what the program prints goes to the console of the browser.
- A `ref` local (`ref var p = ref items[i];`) is no variable of its own: where the program uses it, the storage it names is written again (`items[i].X` for `p.X`), and what that storage was found with and can change while the local is in use (the array, the index, the object) is held in a variable where the local is declared, so it is the storage .NET binds it to.
- Unsafe code and a program that can start a thread are refused when the program is transpiled. An `extern` member of a project is what its `[CS2X.Native("...")]` names in JavaScript, a function or text (`SPEC.md`, "Native code"); one without the attribute is refused (CS2X1040).
- Refused on the command line for this target: `--output-type library` (the JavaScript of a library is `library-source`), `--output-library`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--multi-file`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension`, `--thread-emulation`, `--target`, a processor (`--arch x64`: the architecture is `none`), and a platform that is no level of JavaScript.
- The vector types of `System.Numerics` and `System.Runtime.Intrinsics` are computed in software, an element at a time: there is no SIMD on this target ("Vectors on the other targets").
- The checks (`--null-checks` and the others) and `--stack-nulling` are the same options as for C.
- `--run` runs the program with node.js: the one `CS2X_NODE` names, else `node` on `PATH`. The exit code of the program is the one of `cs2x`.

#### A library of the JavaScript target (`--output-type library-source`)

A library of this target is its file, `<project>.js`, which the program of a host loads. `--output-type library-source` writes it, for every compiler of the target (`js`, `js-node-4`, `js-chrome-41` and the others); `--output-type library` is refused, since nothing is compiled. The C# is the same as for an executable, `Main` included. The file differs from the one of an executable in three things: loading it runs nothing of the program, it gives its host one object, and an engine it was not written for gets an `Error` when it loads the file, where an executable ends with exit code 70. No page is written next to it.

```
cs2x MyApp --compiler js --output-type library-source -o out
```

The object is what `require` returns in node.js, and anywhere else the global variable with the name of the file, which a page has once it has loaded the script:

```js
var MyApp = require("./out/MyApp.js");      // node.js
// <script src="out/MyApp.js"></script>     a page: the object is the global MyApp

global.host_ready = function () {            // a function of the host that the program calls
    var sum = MyApp.add(40, 2);               // an exported method
    MyApp.CS2X_Shutdown();
};
var code = MyApp.CS2X_Main(["first", "second"]);
```

| Function of the object | What it does |
|---|---|
| `CS2X_Main(args)` | Runs the program: the static constructors, then `Main` with an array of texts, or nothing, as its arguments. It returns what `Main` returned, and what the program printed is written out by then. It is called once. It does not end the engine. |
| `CS2X_Shutdown()` | Asks the program to end. It only sets what `Environment.HasShutdownStarted` reads, also before `CS2X_Main` is called. The program ends itself: it looks at the property and returns from `Main`. |
| an exported method | A static method with `[UnmanagedCallersOnly(EntryPoint = "name")]` is the function `name` of the object. |

- **JavaScript has one thread, so the host gets `CS2X_Main` back when the program has ended.** While `Main` runs, the one place a host can call an exported method or `CS2X_Shutdown` from is a function of its own that the program calls: an `extern` method with `[CS2X.Native("host_ready")]`, which is a global function of that name (`SPEC.md`, "Native code") that the host sets before it calls `CS2X_Main`. A program that waits for `Environment.HasShutdownStarted` in a loop therefore calls the host in that loop. Before `CS2X_Main` is called and after it has returned, a call of an exported method is undefined: nothing checks it.
- **What an exported method takes and returns** is what the method has in JavaScript: a number for every integer of 32 bits and less, for `float`, `double`, a `char` (its number, `"A".charCodeAt(0)`) and an enum; `true` or `false` for `bool`. A whole number has to be in the range of its C# type: nothing checks it. **A `long` or `ulong` is two numbers**, as everywhere on this target, its low and its high 32 bits, each a signed 32-bit integer: a parameter is two arguments, the low half first, and a result is an array of the two (`[low, high]`).
- **A struct is an object with its fields as properties** under their C# names, and a `long` in it is two of them, `Ticks` and `Ticks$hi`. The method gets a copy of the object it is given, so any object with those properties will do (`{ X: 3, Y: 4 }`) and the host's object is never changed. What a method returns is a new object, which is the host's.
- **An exception does not leave an exported method.** One that nothing in the method catches is reported as an exception nothing caught, and the program ends as after `Environment.Exit(1)`: node.js ends with exit code 1. A browser cannot be ended, so there the program is left the way `Environment.Exit` leaves it: the function of the host does not get its call back, and `CS2X_Main` returns 1. The same holds for an exception nothing catches in `Main`. An error of the engine itself (a null reference in a build without checks) is not caught: the host gets it as it is.
- **`Environment.Exit` ends node.js**, the host with it; in a browser `CS2X_Main` returns its code.
- **The name of an exported method** can be any name, a word of JavaScript included (`MyApp.delete`), but not a member every JavaScript object has already (`toString`, `constructor`, `hasOwnProperty`, `__proto__`), which is refused where the library is written.
- **What the program prints** goes where an executable writes it: to standard output in node.js, and in a browser to the functions the page gave in `cs2x_host` before it loaded the script, or to the console.
- Refused for a library of this target: `--output-type library`, `--output-library` (the library is its source), `--run` and `--llvm-jit`.
- What was tried: a host for node.js 24 that loads the library with `require`, and one that loads it as a page loads a script (in a context of its own, without `process`, `require` and `module`); calls of the exported methods from inside `Main`, among them one that runs a function of the program again while it is running; `CS2X_Shutdown` before `CS2X_Main`; an exception that leaves an exported method, in both; and programs of the tests run as libraries. No browser has loaded a library.

### The Java target

- The program is Java source for Java SE 25 (`--compiler javac`, which is `javac-25`), one `.java` file for each C# type. A namespace is a package in lower case: `MyApp.Models.Item` is `src/myapp/models/Item.java`. A type without a namespace is in the package `program`. What CS2X adds is in the package `cs2x`: `cs2x.Start` has `main` (in a library, what a host calls in its place: "A library of the Java target"), and `cs2x.runtime` is the runtime of the core library. A namespace `CS2X` is the package `cs2x_`.
- A project is compiled against `CS2X.CoreLib.Java`. A project file picks the core library by the property `CS2XTarget`, which `cs2x` sets to the name of the target, and every project of the build has the symbol `CS2X_JAVA`.
- Generic types and generic methods are one class or one method for each combination of types they are used with. The generated code uses no generics of Java.
- The integers, `char`, `bool`, `float` and `double` are the primitive types of Java; an unsigned integer is the signed type of its size with unsigned operations. A string is a `java.lang.String`. A struct is a final class whose objects are copied where C# copies the value. A `ref` or `out` parameter is passed in a small holder object; a field or an array element that is passed by reference is copied into the holder and copied back when the call ends. An operator is a static method. A `ref` local (`ref var p = ref items[i];`) is no variable of its own: where the program uses it, the storage it names is written again (`items[i].X` for `p.X`), and what that storage was found with and can change while the local is in use (the array, the index, the object) is held in a variable where the local is declared, so it is the storage .NET binds it to.
- The garbage collector is the one of the Java virtual machine. `GC.Collect()` asks it for a collection, `GC.GetTotalMemory()` is what the heap holds, and `GC.CollectionCount()` is what the collectors of the virtual machine have counted.
- Threads are threads of Java. `lock` is the monitor of the Java object; in a program that calls `Monitor.Enter`, `Monitor.Exit` or `Monitor.TryEnter` itself, every lock of an object is a lock the runtime keeps for it. A `System.Threading.Lock` is a `ReentrantLock`. `Interlocked` and `Volatile` are atomic operations on the variable itself, and a `[ThreadStatic]` field is a field of each thread. A program ends when `Main` has returned and its foreground threads have ended; `IsBackground` counts as it is when the thread is started. A program that cannot start a thread has none of this: `lock` is its body alone.
- The checks (`--null-checks` and the others) and `--stack-nulling` are the same options as for C, and a check raises the same exception at the same point. Without them, what Java itself finds (a null reference, an index out of range, a wrong cast, an integer division by zero) is an error of Java: no `catch` of the C# program sees it, `finally` blocks run, and a program it ends prints the stack of Java and ends with exit code 1.
- Unsafe code is refused when the program is transpiled. An `extern` member of a project is what its `[CS2X.Native("...")]` names in Java, a function or text (`SPEC.md`, "Native code"); one without the attribute is refused (CS2X1040).
- Refused on the command line for this target: `--single-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension`, `--thread-emulation`, `--target`, `--arch none` (the architecture is the processor of the platform, as for C), a platform that is no system (`--platform wasm-2.0`), and a release of Java other than 25 (`--compiler javac-17`).
- The vector types of `System.Numerics` and `System.Runtime.Intrinsics` are computed in software, an element at a time: there is no SIMD on this target ("Vectors on the other targets").
- A build and `--run` need a JDK 25 or later (`--output-type exe-source` needs none): the one `CS2X_JDK` names, else the one `JAVA_HOME` names, else the one whose `javac` is on `PATH`. `cs2x` finds a JDK and never installs or changes one. A JDK says which Java it is in the file `release` of its folder (a `javac` on `PATH` that is a link, as `/usr/bin/javac` on Linux, is the JDK the link leads to), and one without that file is asked with `javac -version`. An older JDK is found and not used: the build ends with exit code 3 and a message that names its folder and its version, and `cs2x toolchains` says the same. The `.jar` is run outside `cs2x` with `java -jar <project>.jar`; what follows are the arguments of `Main`.
- A method of Java can hold 64 KB of code. A C# method that needs more is refused by `javac`, with exit code 3.
- The platform is the system the program is for (`--platform win-11`, `linux-standard-6`, `macos-26`) and `--arch` its processor (`--arch arm64`), under the names, with the processors and with the errors of the target `c`; without the options it is this machine and its processor. The first lines of `cs2x/Start.java` name both and the compiler (`Platform: win-11 x64 (Windows 11, x64).`). Nothing else of the program depends on them so far: the same `.jar` runs wherever such a Java virtual machine is, and a program does not check the system or the processor it is started on.
- Older Java releases and Android are not supported yet: `javac-25` is the one compiler.

#### A library of the Java target (`--output-type library`)

A library of this target is its Java source: the `.java` files of the program, which the host compiles with its own files. `--output-type library` and `--output-type library-source` write the same, no `.jar` is built, and no JDK is needed to write them. The C# is the same as for an executable, `Main` included.

```
cs2x MyApp --compiler javac --output-type library -o out
javac --release 25 -encoding UTF-8 -d classes @out/MyApp.sources.txt host/Host.java
```

`out/MyApp.sources.txt` lists the files of the library, by their paths from the output directory, so `javac` is run there or given the files another way.

The class `cs2x.Start`, which has `main` in an executable, has none in a library. It has what a host calls, each a public static method:

| Method | What it does |
|---|---|
| `int CS2X_Main(String[] args)` | Runs the program: the static constructors, then `Main` with these arguments (the arguments alone, as `Main` gets them; `null` is no arguments). It returns what `Main` returned, once `Main` has returned and the foreground threads the program started have ended, and what the program printed is written out by then. It blocks for as long as the program runs, so a host usually calls it on a thread of its own. It is called once. It does not end the Java virtual machine. |
| `void CS2X_Shutdown()` | Asks the program to end. It only sets what `Environment.HasShutdownStarted` reads and returns at once, from any thread, also before `CS2X_Main` is called. The program ends itself: it looks at the property and returns from `Main`. |
| an exported method | A static method with `[UnmanagedCallersOnly(EntryPoint = "name")]` is `cs2x.Start.name`, with the types the method has in Java. |

- **The types of an exported method** are those of Java for the types of C#: `int`, `long`, `short`, `float`, `double`, `boolean` and `char` for the types of those names in C#; `byte` for `byte` and `sbyte`, `char` for `ushort`, `int` for `uint` and `long` for `ulong`, each with the bits of the C# number (a `byte` of 200 is `(byte) 200`, which Java prints as -56); for an enum the type of its numbers (`int` unless the enum names another). A struct is an object of its class (`myapp.Point`, with its fields as public fields), which the host makes with `new`. The method gets a copy of a struct it is given, so the host's object is never changed, and the object it returns is the host's.
- **While `Main` runs, the host calls an exported method from any of its threads**, and from several at once. A library with an exported method is therefore written as a program with threads, whatever the program starts itself: `lock` takes its lock, and a `[ThreadStatic]` field is a field of each thread, the threads of the host included. A thread of the host needs nothing done for it. To the program it is a background thread with a `ManagedThreadId` from 1073741824 on, and nothing has to give it back: there is no `cs2x_thread_detach`. Before `CS2X_Main` is called and after it has returned, a call of an exported method is undefined: nothing checks it.
- **An exception does not leave an exported method.** One that nothing in the method catches is reported as an exception nothing caught, and the program ends the Java virtual machine with exit code 1, as an executable does. So does an exception nothing catches in `Main` or on a thread of the program.
- **`Environment.Exit` ends the Java virtual machine**, the host with it.
- **The name of an exported method** is refused where the library is written when a method of a Java class cannot have it: a word of Java (`int`, `synchronized`) or a method every class has (`wait`, `hashCode`, `getClass`).
- **A function of the host the program calls** is an `extern` method with `[CS2X.Native("host.Host.started")]`: the static method of that name, which the host has in its own files.
- A library without an exported method is the program it is as an executable, with `CS2X_Main` in place of `main`.
- Refused for a library of this target: `--output-library` (the library is its source), `--run` and `--llvm-jit`.
- What was tried: a host in Java, compiled with the files of the library by JDK 25 on Windows, that runs `CS2X_Main` on a thread of its own, calls the exported methods from four threads at once while a thread of the program works, and ends the program with `CS2X_Shutdown`; an exception that leaves an exported method; and programs of the tests run as libraries.

### The Python target

- The program is one file, `<project>.py`, which needs nothing but the standard library of Python. It has three parts: a check of the Python that runs it, the runtime of the core library, and below the line `# ---- The program ----` what is made from the C#. That last part is the same text for both versions (`cpython-3.4` and `cpython-2.7`), in the syntax Python 2.7 and Python 3 share; only the runtime above it has parts for one or the other.
- A project is compiled against `CS2X.CoreLib.Python`. A project file picks the core library by the property `CS2XTarget`, which `cs2x` sets to the name of the target, and every project of the build has the symbol `CS2X_PYTHON`.
- Generic types and generic methods are one class or one function for each combination of types they are used with. A class of C# is a class of Python with `__slots__`, and a method is a function of the module, so a call that is not virtual looks nothing up in a class.
- An integer is the integer of Python, which has no size: a sum or a product that leaves the range of its C# type is that number, and a cast of the program brings it back (see "Numbers on each target" in `SPEC.md`). `char` is an integer, `bool` is `True` or `False`, and `double` and `float` are the `float` of Python (see "Floating point (Python target)" in `SPEC.md`). A string is the Unicode string of Python with the UTF-16 units of .NET as its characters. An array is a `list`. A struct is a class whose objects are copied where C# copies the value. A `ref` or `out` parameter is passed in a list of one element; a field or an array element that is passed by reference is copied into it and copied back when the call ends. A delegate is a function, or a method bound to its object. A `ref` local (`ref var p = ref items[i];`) is no variable of its own: where the program uses it, the storage it names is written again (`items[i].X` for `p.X`), and what that storage was found with and can change while the local is in use (the array, the index, the object) is held in a variable where the local is declared, so it is the storage .NET binds it to.
- The garbage collector is the one of Python: reference counts, and a collector for objects that refer to each other. No method of `GC` throws. `GC.Collect()` asks Python for a collection. `GC.CollectionCount()` is what Python 3 has counted, and 0 on Python 2.7, which does not count. `GC.GetTotalMemory()` returns 0: Python does not say how much memory is in use. They are silent; in a build with `--debug` a method that returns 0 for that reason says so once on standard error.
- Threads are threads of Python. `lock` is a lock the runtime keeps for the object while it is used, and a `System.Threading.Lock` has its own. `Interlocked` works on the variable itself, and a `[ThreadStatic]` field is a field of each thread. A program ends when `Main` has returned and its foreground threads have ended. A program that cannot start a thread has none of this: `lock` is its body alone.
- The checks (`--null-checks` and the others) are the same options as for C, and a check raises the same exception at the same point. A check is written into the program where the C# has the operation, so a build without checks has none. Without them, what a check would have caught is not undefined: it is an error of Python, or the answer Python gives (see "Without the checks (Python target)" in `SPEC.md`).
- `--single-file` and `--stack-nulling` are taken and change nothing: the program is always one file, and a local of Python has no value before it is assigned.
- Unsafe code is refused when the program is transpiled. An `extern` member of a project is what its `[CS2X.Native("...")]` names in Python, a function or text (`SPEC.md`, "Native code"); one without the attribute is refused (CS2X1040).
- Refused on the command line for this target: `--multi-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension`, `--thread-emulation`, `--target`, a processor (`--arch x64`: Python runs the source on any processor, and the architecture is `none` on every platform), and a version of Python other than the two (`--compiler cpython-3.3`).
- The vector types of `System.Numerics` and `System.Runtime.Intrinsics` are computed in software, an element at a time: there is no SIMD on this target ("Vectors on the other targets").
- The platform is the system the program is for (`--platform win-11`, `linux-standard-6`, `macos-26`), or this machine without the option. The first lines of the file name it and the compiler. Nothing else of the program depends on it so far: the same file runs wherever such a Python is, and a program does not check the system it is started on.
- `--run` needs the Python of the version (see "Compilers"). `cs2x` finds a Python and never installs or changes one, and it runs it so that Python writes no cache files (`-B`). The program is run outside `cs2x` with `python <project>.py`; what follows are the arguments of `Main`. Its exit code is the one `Main` returns, 1 after an exception nothing caught, and 70 when the wrong Python started it.
- `Main` runs on a thread with a large stack (255 MB, and 64 MB in a 32-bit Python), so calls can nest about 1,000,000 deep in Python 3.11 and later and about 130,000 deep in an older Python 3 and in Python 2.7 (65,000 in a 32-bit one). Deeper than that is an error of Python that ends the program. A thread the program starts has a stack of 16 MB (4 MB in a 32-bit Python), which is good for 20,000 nested calls.
- Python runs a program far slower than the C target does: it is for where Python is what there is. The target is tested with CPython 3.7, 3.14 and 2.7.18. Other implementations of Python and versions of Python 3 before 3.4 are not supported yet: the compilers are `cpython-3.4` and `cpython-2.7`.

#### A library of the Python target (`--output-type library`)

A library of this target is its file, `<project>.py`, as a module the program of a host imports. `--output-type library` and `--output-type library-source` write the same, for either compiler (`cpython`, `cpython-2.7`), and no Python is needed to write it. The C# is the same as for an executable, `Main` included. The file differs from the one of an executable at its two ends: a Python it was not written for cannot load it (`ImportError`, where an executable ends with exit code 70), and it has no last line that starts the program, so importing the module runs nothing of the program.

```
cs2x MyApp --compiler cpython --output-type library -o out
```

```python
import sys, threading
sys.path.insert(0, "out")
import MyApp

program = threading.Thread(target=MyApp.CS2X_Main, args=(["first", "second"],))
program.start()
...
MyApp.CS2X_Shutdown()
program.join()
```

What a host calls are functions of the module:

| Function | What it does |
|---|---|
| `CS2X_Main(arguments=None)` | Runs the program: the static constructors, then `Main` with a list of texts as its arguments (the arguments alone, as `Main` gets them). It returns what `Main` returned, once `Main` has returned and the foreground threads the program started have ended, and what the program printed is written out by then. It blocks for as long as the program runs, so a host usually calls it on a thread of its own. It is called once. It does not end Python. |
| `CS2X_Shutdown()` | Asks the program to end. It only sets what `Environment.HasShutdownStarted` reads and returns at once, from any thread, also before `CS2X_Main` is called. The program ends itself: it looks at the property and returns from `Main`. |
| an exported method | A static method with `[UnmanagedCallersOnly(EntryPoint = "name")]` is the function `name` of the module. |

- **What an exported method takes and returns** is what the method has in Python: an `int` for every integer and for an enum, which has to be in the range of its C# type (nothing checks it), a `float` for `float` and `double`, `True` or `False` for `bool`, and for a `char` its number (`ord("A")`). A struct is an object of its class with its fields as attributes under their C# names; the host makes one with the function of the module for it, `<Namespace>_<Struct>_new()`, which gives every field its zero. The method gets a copy of a struct it is given, so the host's object is never changed, and the object it returns is the host's.
- **`Main` runs on a thread `CS2X_Main` starts**, with the stack a program has ("The Python target": 255 MB), and `CS2X_Main` waits for it. What a program needs of Python that Python has once for all its threads is set while `CS2X_Main` runs and put back when it returns: how deep calls can nest (`sys.setrecursionlimit`), how often Python looks for objects that refer to each other (`gc.set_threshold`), and the stack of a thread that is started (`threading.stack_size`, 16 MB while the program runs, which a thread the host starts in that time gets too).
- **While `Main` runs, the host calls an exported method from any of its threads**, and from several at once. A library with an exported method is therefore written as a program with threads, whatever the program starts itself: `lock` takes its lock, and a `[ThreadStatic]` field is a field of each thread, the threads of the host included. A thread of the host needs nothing done for it. To the program it is a background thread with a `ManagedThreadId` from 1073741824 on, and nothing has to give it back: there is no `cs2x_thread_detach`. An exported method runs on the thread that calls it, with the stack that thread has. Before `CS2X_Main` is called and after it has returned, a call of an exported method is undefined: nothing checks it.
- **An exception does not leave an exported method.** One that nothing in the method catches is reported as an exception nothing caught, and the program ends Python with exit code 1, as an executable does. So does an exception nothing catches in `Main` or on a thread of the program, and an error of Python itself in any of them (a null reference in a build without checks), which Python reports with its stack.
- **`Environment.Exit` ends Python**, the host with it.
- **The name of an exported method** is refused where the library is written when a function of a module cannot have it: a word of Python (`def`, `lambda`) or a name of Python the file uses itself (`len`, `print`, `sys`). No name made from the C# gets the name of an exported method: a function of the program that would have it gets a number at its end.
- **A function of the host the program calls** is an `extern` method with `[CS2X.Native("host_started")]`: a name of the module, which the host sets before it calls `CS2X_Main` (`MyApp.host_started = started`).
- **The output of the program** goes to the standard output of Python as bytes, in pieces, and all of it is written out when `CS2X_Main` returns. A host that prints as well flushes its own output (`sys.stdout.flush()`) where the order matters. On Windows a module for Python 2.7 sets standard output and standard error to binary mode when it is imported.
- A library without an exported method is the program it is as an executable, with `CS2X_Main` in place of its last line.
- Refused for a library of this target: `--output-library` (the library is its source), `--run` and `--llvm-jit`.
- What was tried: a host in Python, the same file for Python 3.15 and Python 2.7 on Windows, that runs `CS2X_Main` on a thread of its own, calls the exported methods from four threads at once while a thread of the program works, and ends the program with `CS2X_Shutdown`; an exception that leaves an exported method; and programs of the tests run as libraries.

### The BrightScript target

- The program is a Roku channel: a folder with a `manifest`, one source file, `source/<project>.brs`, and both as `<project>.zip`, which is what is sideloaded onto a Roku device. The source file is plain ASCII and has two parts: the runtime of the core library, and below the line `' ---- The program ----` what is made from the C#. A channel starts at `sub Main`, which runs the static constructors and then the `Main` of the program.
- A project is compiled against `CS2X.CoreLib.BrightScript`. A project file picks the core library by the property `CS2XTarget`, which `cs2x` sets to the name of the target, and every project of the build has the symbol `CS2X_BRIGHTSCRIPT`.
- BrightScript has functions, numbers, strings, arrays and associative arrays. An object of a class is an associative array with its fields and the table of its class, and a method is a function of the file that takes the object first, so a call that is not virtual looks nothing up. A struct is an associative array that nothing shares: it is copied where C# copies the value. A delegate is an associative array with the function and the object it is called with. A `ref` or `out` parameter is passed in an array of one element; a field or an array element that is passed by reference is copied into it and copied back when the call ends, and a struct is passed as it is. A `ref` local (`ref var p = ref items[i];`) is no variable of its own: where the program uses it, the storage it names is written again (`items[i].X` for `p.X`), and what that storage was found with and can change while the local is in use (the array, the index, the object) is held in a variable where the local is declared, so it is the storage .NET binds it to. Generic types and generic methods are one type or one function for each combination of types they are used with.
- `int`, `char`, `byte`, `sbyte`, `short`, `ushort` and an enum are the `Integer` of BrightScript (32 bits), `uint`, `long` and `ulong` are its `LongInteger` (64 bits, signed), `float` is its `Float` and `double` its `Double` (see "Numbers on each target" in `SPEC.md`). A string is the `String` of BrightScript and null is `invalid`. An array is an `roArray`.
- BrightScript does not tell upper case from lower case in a name. Two names of a program that differ in case only, and a name that is a word or a function of BrightScript (`end`, `step`, `rem`, `m`, `Len`, `Count`), are other names in the file (`Count_2`, `step_2`, `f_count`). A program sees nothing of it.
- `try`, `catch`, `finally` and `throw` are those of BrightScript; `finally`, a `catch` for one type and `switch` are written as statements, since BrightScript has none. BrightScript has `try`, `catch` and `throw` from Roku OS 9.4 on: a program for an older platform (`roku-7.1`), or one built with `--no-try-catch`, has none of them (see "A program without try and catch").
- `continue` is the `continue for` and `continue while` of BrightScript, which it has from Roku OS 11.5 on. A program for an older platform (`roku-9.4`, `roku-7.1`) has no such statement: what follows an `if` that continues is written as the other branch of that `if`, and where that is not enough the round of the loop is a loop of one round, which `continue` leaves. It runs the same, and a little slower in such a loop.
- The garbage collector is the one of the Roku device: reference counts, and a collector for objects that refer to each other. No method of `GC` throws. `GC.Collect()` asks BrightScript for a collection (`RunGarbageCollector`). `GC.GetTotalMemory()` and `GC.CollectionCount()` return 0: BrightScript does not say how much memory is in use and does not count its collections. They are silent; in a build with `--debug` a method that returns 0 for that reason says so once.
- BrightScript has no threads, so the threads of a program are emulated on the one thread a Roku channel runs its code on, without a stack per thread (the `nested` kind of the C target, here in BrightScript): see "Threads (BrightScript target)". A program that cannot start a thread has nothing of it: `lock` is its body alone, `Interlocked` and `Volatile` are their C# code, a `[ThreadStatic]` field is a static field, `Thread.Sleep` waits, and `Thread.Yield()` returns false. It is the program it was before the target had threads, unless it names something only the thread runtime has (an event, `Monitor.Wait`, `Pulse` or `IsEntered`, a lock entered by a call), which adds that runtime and nothing else.
- The checks (`--null-checks` and the others) are the same options as for C, and a check raises the same exception at the same point. A check is written into the program where the C# has the operation, so a build without checks has none. Without them, what a check would have caught is not undefined: it is the answer BrightScript gives, or an error of BrightScript (see "Without the checks (BrightScript target)" in `SPEC.md`).
- `--single-file` and `--stack-nulling` are taken and change nothing: the program is always one source file, and a local of BrightScript has no value before it is assigned.
- Unsafe code is refused when the program is transpiled. An `extern` member of a project is what its `[CS2X.Native("...")]` names in BrightScript, a function or text (`SPEC.md`, "Native code"); one without the attribute is refused (CS2X1040).
- Refused on the command line for this target: `--multi-file`, `--target`, a processor (`--arch x64`: the architecture is `none`), `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension` and `--thread-emulation=stackful`. `--thread-emulation` and `--thread-emulation=nested` are taken and change nothing: they name what the target does by itself. `--no-try-catch` is an option of this target alone.
- The vector types of `System.Numerics` and `System.Runtime.Intrinsics` are computed in software, an element at a time: there is no SIMD on this target ("Vectors on the other targets").
- On a device a program has no command line, no standard error and no exit code: `Main` gets no arguments, everything the program writes is on the debug console of the device (port 8085), and the channel ends when `Main` returns. `cs2x` does not talk to a device: sideload the `.zip` file with the developer page of the device.
- `--run` runs the program on this machine, in brs-node (see "Compilers"). There it has all three: what follows `--` are the arguments of `Main`, the message of an exception nothing caught is on standard error, and the exit code is the one `Main` returns, 1 after an exception nothing caught, and 1 after an error of BrightScript.
- Calls can nest 1024 deep on a Roku OS before 16.0, and 8192 deep from it on. Deeper than that is an error of BrightScript that ends the program. The threads of a program share that depth: a thread begins on top of the calls of the thread that was running, so the calls of every thread that has begun and not ended count together.
- The target is tested in brs-node 2.7.3 only, which simulates Roku OS 16.0 and interprets a program far slower than a device runs it. Nothing was run on a Roku device. What a device may do differently is under "What was only run in the simulator (BrightScript target)". The simulator has the whole language whatever the platform is, so a run there does not show that a program for `roku-9.4` or `roku-7.1` has nothing its Roku OS lacks: the tests read the program for the statements the platform lacks, and run it for what it does. Roku OS before 7.1, SceneGraph, and everything of a channel beyond its `Main` (screens, the remote control, the store) are not part of the target.
#### A library of the BrightScript target (`--output-type library-source`)

A library of this target is one BrightScript file, `source/<project>.brs`, which the channel of a host has in its folder `source` next to its own files. `--output-type library-source` writes it, for every Roku platform; `--output-type library` is refused, since nothing is compiled. The C# is the same as for a channel, `Main` included. The file differs from the one of a channel in its end alone: it has no `sub Main`, which the host has, and it has `CS2X_Main`, `CS2X_Shutdown` and a function for each exported method. No `manifest` and no `.zip` are written: the channel is the host's.

```
cs2x MyApp --compiler brightscript --output-type library-source -o out
```

```brightscript
' The Main of the host, in a file of its own next to MyApp.brs.
sub Main(args as dynamic)
    code = CS2X_Main(["first", "second"])
end sub

' A function of the host that the program calls.
sub host_ready()
    sum = add(40, 2)          ' an exported method
    CS2X_Shutdown()
end sub
```

| Function | What it does |
|---|---|
| `CS2X_Main(args)` | Runs the program: the static constructors, then `Main` with an array of strings, or `invalid`, as its arguments. It returns what `Main` returned, when the foreground threads of the program have ended. It is called once. It does not end the channel. |
| `CS2X_Shutdown()` | Asks the program to end. It only sets what `Environment.HasShutdownStarted` reads, also before `CS2X_Main` is called. The program ends itself: it looks at the property and returns from `Main`. |
| an exported method | A static method with `[UnmanagedCallersOnly(EntryPoint = "name")]` is the function `name`. |

- **A channel runs its code on one thread, so the host gets `CS2X_Main` back when the program has ended.** While `Main` runs, the one place a host can call an exported method or `CS2X_Shutdown` from is a function of its own that the program calls: an `extern` method with `[CS2X.Native("host_ready")]`, which is the function of that name in a file of the host (`SPEC.md`, "Native code"). A program that waits for `Environment.HasShutdownStarted` in a loop therefore calls the host in that loop. Before `CS2X_Main` is called and after it has returned, a call of an exported method is undefined: nothing checks it. The threads of a program are emulated inside `CS2X_Main`, as in a channel ("Threads (BrightScript target)").
- **What an exported method takes and returns** is what the method has in BrightScript: an `Integer` for every integer of 32 bits and less, for a `char` (its number, `Asc("A")`) and for an enum; a `LongInteger` for `uint`, `long` and `ulong` (`5&`); a `Float`, a `Double`, a `Boolean`. A whole number has to be in the range of its C# type: nothing checks it.
- **A struct is an associative array with its fields** under their C# names (`{X: 3, Y: 4}`). The method gets a copy of the one it is given, so the host's is never changed, and what a method returns is a new one, which is the host's.
- **An exception does not leave an exported method.** One that nothing in the method catches is reported as an exception nothing caught and the channel ends, as after `Environment.Exit(1)`: the host does not get its call back. The same holds for an exception nothing catches in `Main`. An error of BrightScript itself (a null reference in a build without checks) is not caught: it ends the channel as it does in any channel. In a build without `try` and `catch` (`roku-7.1`, `--no-try-catch`) a `throw` ends the channel where it is thrown, as in a channel built that way.
- **`Environment.Exit` ends the channel**, the host with it.
- **The functions of all the files of a channel are one set of names, which BrightScript compares without case.** So the name of an exported method cannot be a word or a function of BrightScript (`print`, `Len`), a name a channel starts with (`Main`, `RunUserInterface`) or the name of another exported method in another case; each is refused where the library is written. A function of the program that would have the name of an exported method gets another one. Every other function of the file is the runtime (`cs2x_...`) or has the name of its type in front (`MyApp_Program_Run`); a host keeps its own names clear of those, and a channel has one library of CS2X, since two would both bring the runtime.
- **The file keeps its values in the global associative array** (`GetGlobalAA()`), under keys that begin with `cs2x_` and, for the static fields of the program, with the name of their type. A host that keeps its own values there uses other keys.
- **What the program prints** is on the debug console of the device, as in a channel. The marks `--run` reads (the exit code, the lines of standard error) are not written: a library is not run by `cs2x`.
- Refused for a library of this target: `--output-type library`, `--output-library` (the library is its source), `--run` and `--llvm-jit`.
- What was tried, in brs-node 2.7.3 alone: a channel of the library and a host with its own `Main`; calls of the exported methods from inside `Main`, among them one that runs a function of the program again while it is running; `CS2X_Shutdown` before `CS2X_Main`; an exception that leaves an exported method; the same for `roku-9.4`, for `roku-7.1` and with `--no-try-catch`; and programs of the tests, some with threads, run as libraries. Nothing was run on a Roku device.

### The HLSL target

- A shader project is a C# library without `Main`, compiled against `CS2X.CoreLib.HLSL`. Every class that derives from `CS2X.Shader` and is marked `[ShaderEmit]` is one shader. Each shader is written as `<output>/<Class>.hlsl` and built into one binary file, `<output>/<Class>.shader`. A shader of the stages of ray tracing is compiled once, as a library with all its functions ("Ray tracing stages"). A class that is not marked writes nothing, so a base class that shaders only derive from is not a shader of its own. A project without a marked class is an error.
- A shader project references `CS2X.CoreLib.HLSL` in source and nothing of .NET. Every project of the build has the symbol `CS2X_HLSL` and the symbols of its version (see "HLSL versions"), and `cs2x` sets the property `CS2XTarget` to `hlsl`.
- The method marked `[Vertex]` is the vertex function and the method marked `[Pixel]` the pixel function. A shader has one of each at most, and at least one of the two. A shader with a method marked `[Compute(x, y, z)]` has that function alone ("Compute functions"). A shader with a vertex function may have a geometry function between the two, a method marked `[Geometry(MaxVertexCount = n)]` ("Geometry functions"), and may tessellate, with a hull, a patch constant and a domain function between the two ("Hull and domain functions"). A shader with a mesh function, a method marked `[Mesh(x, y, z)]`, has no vertex function: it has the mesh function, a pixel function and optionally an amplification function ("Mesh and amplification functions").
- A shader can derive from another shader. It is written as one program: the fields and methods of the classes it derives from are part of it, as if it were one class. A virtual method is the override of the class that is written; there is no table of methods. `base.Method()` calls the method of the base class, which is a function of its own (`Base_Method`).
- A class is a shader or a static class, and nothing else. A static class is functions and constants under its name (`Colors_Brightness`). No class is the type of a value: a shader has no objects, no references and no `new` of a class.
- A struct is an HLSL struct. Its methods and constructors are functions that take the struct (`Light_Shade`, `Light_new`); a method that changes the struct takes it as `inout`. An interface is a type class and a generic method is unfolded, as on every target: one function for each type it is called with.
- An enum is one `#define` for each member (`#define Fog_Linear 1`), and a value of it is an `int`, or a `uint` for an enum of `uint`.
- The structs of a stage are marked, and each of their fields says what it is:

| Attribute on the struct | What the struct is |
|---|---|
| `[VertexIn]` | What the vertex function reads: one vertex. A field names the vertex buffer it comes from with `[Stream(n)]`; without it that is stream 0. |
| `[VertexOutPixelIn]` | What the vertex function returns and the pixel function reads. |
| `[PixelOut]` | What the pixel function returns. A pixel function may also return the color itself, as a `Float4`. |

| Attribute on a field | HLSL 4.0 and later | Before HLSL 4.0 |
|---|---|---|
| `[Position]` | `SV_Position`; `POSITIONn` in a `[VertexIn]` struct | `POSITIONn` |
| `[Normal]`, `[Tangent]`, `[Binormal]`, `[TexCoord(n)]`, `[Color(n)]`, `[BlendWeight]`, `[BlendIndices]` | `NORMALn`, `TANGENTn`, `BINORMALn`, `TEXCOORDn`, `COLORn`, `BLENDWEIGHTn`, `BLENDINDICESn` | the same |
| `[Target(n)]` | `SV_Targetn` | `COLORn` |
| `[Depth]` | `SV_Depth` | `DEPTH` |
| `[Semantic("NAME", n)]` | `NAMEn` | `NAMEn` |

- The fields of a shader are what a program gives it. A shader reads them and never writes them, but for the buffers and the textures that are made to be written (the last two rows; "Buffers of elements and textures a shader writes"):

| Field of a shader | What it is | HLSL 4.0 and later | Before HLSL 4.0 |
|---|---|---|---|
| a number, a vector, a matrix, a struct of those, or an array of any of those with `[ArrayLength(n)]` | a constant of its own (a loose constant), which a program sets one by one | a global, which Direct3D keeps in the buffer `$Globals`, at slot 0 | a global at float registers: `register(cN)` |
| a struct marked `[ConstantBuffer]` | a constant buffer, which a program sets as one block | `cbuffer Name : register(bN)`; `[ConstantBuffer(n)]` gives the slot, and without it the buffers are numbered from 1 where the shader has loose constants, from 0 where it has none | the fields of the struct at float registers, one after the other from `register(cN)` |
| `Texture2D`, `Texture3D`, `TextureCube`, `Texture2DArray` | a texture; `[Slot(n)]` gives its slot | `Texture2D Name : register(tN)` | `sampler2D Name : register(sN)` (`sampler3D`, `samplerCUBE`), read with `tex2D`. `Texture2DArray` is refused: HLSL has it from 4.0 on |
| `SamplerState` | a sampler; `[Slot(n)]` gives its slot | `SamplerState Name : register(sN)` | nothing: a texture is its own sampler. The metadata names the sampler each texture is read with, at the slot of the texture. A texture that is read with two samplers is an error. |
| `StructuredBuffer<T>`, `RWStructuredBuffer<T>` | a buffer of elements of one type, read (and with `RW` written) by index; `[Slot(n)]` gives its slot | from HLSL 5.0 on: `StructuredBuffer<T> Name : register(tN)`, `RWStructuredBuffer<T> Name : register(uN)` | refused, as in HLSL 4.0 and 4.1 (CS2X1054) |
| `RWTexture2D<T>`, `RWTexture3D<T>`, `RWTexture2DArray<T>` | a texture a shader writes, texel by texel; `[Slot(n)]` gives its slot and `[Format]` what a texel is | from HLSL 5.0 on: `RWTexture2D<float4> Name : register(uN)` | refused, as in HLSL 4.0 and 4.1 (CS2X1054) |
| `RaytracingAccelerationStructure` | the scene the functions of the shader trace rays in ("Ray queries"); `[Slot(n)]` gives its slot | from HLSL 6.5 on: `RaytracingAccelerationStructure Name : register(tN)` | refused, as in every version before 6.5 (CS2X1054) |

- A field may have a value where it is declared (`public float Fade = 0.25f;`), made of numbers. It is written in the HLSL for fxc, which keeps it as the default of the constant, and it is in the metadata for every version. HLSL 6.0 has it in the metadata alone: dxc ignores a value written in the HLSL.
- Before HLSL 4.0 the constants the pixel function reads get the first registers, since a pixel shader of HLSL 1.x has eight. A constant of any type is set through float registers there: an `int` or a `bool` constant is a float in its register.
- `long` and `ulong` are the 64-bit integers of HLSL 6.0, `int64_t` and `uint64_t`: as constants, in structs, in constant buffers, in arrays, and as locals, parameters and return values. A number of that type is written with its suffix (`5000000000LL`, `7ULL`), and `Abs`, `Sign`, `Min`, `Max` and `Clamp` take them. They are 8 bytes in a buffer, at an offset that is a multiple of 8, as `double` is. No version before 6.0 has them, and there they are an error (CS2X1054). HLSL has no vector of them, a struct of a stage cannot hold one, and an enum cannot be one. **A device computes with them, and with `double`, only where it has a feature for it**, so a build has those types only when the command line names the feature: `--target-extension d3d-int64` and `d3d-double` for Direct3D, `vulkan-int64` and `vulkan-double` for Vulkan (see "Target extensions"). Without the name the type is an error of the build (CS2X8001).
- An array has one dimension, a length that is a constant, and elements that are numbers, vectors, matrices or structs of those. It is one of two things:
  - A field with `[ArrayLength(n)]`: of a shader (a constant), of a struct, or of the struct of a constant buffer. `[ArrayLength(3)] public Light[] Lights;` is `Light Lights[3];`. From HLSL 4.0 on every element of an array in a buffer starts at a multiple of 16 bytes; before 4.0 the elements are at registers that follow each other. The metadata names each value of an array of structs with its element: `Lights[1].Color`.
  - A local that is made where it is declared: `float[] w = new float[3];` is `float w[3] = (float[3])0;`, an array of zeros, and `float[] w = { 0.25f, 0.5f, 0.25f };` is `float w[3] = { 0.25, 0.5, 0.25 };`. The length is a number, or the length of another array (`new float[Table.Length]`). Every version of HLSL has both.
- `array.Length` is the length as a number in the HLSL.
- An array of C# is a reference and an array of HLSL is a value, so what would show the difference is an error: storing an array in another variable, an array as a parameter or as a return value, and comparing two arrays. `new` of an array stands where a local is declared and nowhere else, except that it sets the array of a struct to zeros (`kernel.Weights = new float[3];`, with the length of the field). `foreach` over an array is not part of the target: count with `for`.
- An element is read at any index (in a pixel function before HLSL 1.4 only at an index the compiler knows). It is written at an index the compiler of HLSL knows (a number, the counter of a loop, and what is computed from those) in every version. At an index that is computed when the shader runs (a constant of the shader, a parameter, the result of a call) it is written from HLSL 4.0 on where the variable itself is the array (`weights[Pick] = 1f;`, `lights[Pick].Power = 1f;`), and from HLSL 6.0 on where the array is part of a struct (`kernel.Weights[Pick] = 1f;`) or the element a component of a vector or a row of a matrix (`color[Pick] = 1f;`). Before that it is an error that names the version (CS2X1054): the compilers of those versions refuse it. What a compiler still cannot resolve is its own error, and the build ends with exit code 3.
- `Texture2DArray` is textures of one size that are one texture, from HLSL 4.0 on. It is read at x, y and the number of the texture: `Sheets.Sample(Linear, new Float3(uv, layer))`, and `SampleLevel`, `SampleBias`, `SampleGrad` and `Load` (x, y, the number of the texture, the mip level). Before 4.0 the type is an error (CS2X1054). The metadata has it as the texture kind `Texture2DArray`.
- `CS2X.CoreLib.HLSL` has what C# needs to compile and the types of HLSL: the vectors `Float2` to `Float4`, `Int2` to `Int4`, `UInt2` to `UInt4`, `Bool2` to `Bool4`, the matrices `Float2x2` to `Float4x4`, the textures, the sampler and the attributes. The functions of HLSL are static methods of `Shader` under their HLSL names in C# case (`lerp` is `Lerp`, `saturate` is `Saturate`), so a shader calls them by name. A swizzle is a property (`color.XYZ`, `uv.YX`). The source of the core library is one for the three shader targets (the folder `CS2X.CoreLib.Shaders`, which `CS2X.CoreLib.HLSL`, `CS2X.CoreLib.GLSL` and `CS2X.CoreLib.Metal` compile), and a type or a member says what it is in each language side by side: `[Hlsl("lerp"), Glsl("mix"), Msl("mix")]`, or `[Native("abs")]` where the three have one text for it. A build for HLSL reads `[Hlsl]`, and `[Native]` where there is none. It has none of the vector types of `System.Numerics` and `System.Runtime.Intrinsics` (`Vector4`, `Vector<T>`, `Vector128<T>` and the others), which the other targets have: a shader uses the vectors of HLSL, and a program that names one of those types is refused by the C# compiler.
- With the symbol `CS2X_SHADER`, which the project of each shader core library defines, the members of the core library are `extern`: each is the HLSL function, type or operator itself, and CS2X writes it and adds nothing. Without the symbol, built by .NET, the same members have C# bodies (the operators, the swizzles, the functions), so that a shader can be run and debugged on the CPU. What needs the graphics hardware throws `NotSupportedException` there: reading a texture, `Ddx`, `Ddy`, `Fwidth`, `Clip` and `Discard`; so do `FirstBitHigh`, `FirstBitLow` and `ReverseBits`, which have no body yet. `cs2x` has no command that builds a project that way.
- A built shader is one binary file, `<Class>.shader`, with three parts: a header, the metadata, and the compiled program of each stage (the bytes the compiler wrote, unchanged: for Direct3D what `CreateVertexShader` and `CreatePixelShader` take, for Vulkan the SPIR-V module `vkCreateShaderModule` takes; the one program that is changed is the vertex program of a shader for Direct3D 8, see "Graphics APIs"). The header starts with the text `CSXS` and the version of the format (6) and says where the metadata and each program lie and how long they are, so a loader reads the whole file once and takes what it needs. The metadata and every program start at a multiple of 8 bytes, and numbers are little-endian. The intermediate files of the stages are not kept.
- The file is written and read by `CS2X.Shaders`, a .NET library without a dependency that a game or a tool references to load a shader and to learn what it exposes without the reflection API of a platform. It knows no emitter and no shader language: a program fills in a `ShaderBinaryDesc` (a `ShaderMetadataDesc` and the compiled programs, each a `ShaderProgram`; a stage names its own by its index, `ShaderStageInfo.Program`, and -1 says it has none) and `ShaderBinaryWriter.Write` saves it, and `ShaderBinaryReader.Read` returns a `ShaderBinary` with its `Metadata` and its `Programs` (`TryGetProgram(ShaderStage.Vertex, out byte[] code)`). `ShaderBinaryReader.ReadMetadata` reads the metadata alone, and `TryRead` returns false where `Read` throws `ShaderBinaryException` (a file that is no shader, that is cut short or damaged, or of a format version the library does not read). The metadata has the graphics API the shader was built for (`ShaderApi.Direct3D`, `Vulkan`, `OpenGL` or `OpenGLES`) with its version (`ApiMajor`, `ApiMinor`: 11 and 0 for Direct3D 11, 10 and 1 for Direct3D 10.1, 1 and 2 for Vulkan 1.2), the language and its version (`Language`, `LanguageVersion`), the stages (function, profile, `Name` where a shader has several functions of one kind of stage ("Ray tracing stages", "Work graphs"), and the version of the language the stage was built for, which differs from the one of the shader only in a build with `--arch-vs` and `--arch-ps`; the version of the shader is then the lower of the two), the vertex stream (name, semantic, type, stream, offset), what the vertex function returns and what the pixel function writes, the constant buffers and the loose constants (name, type, offset or register, size, the stages that read it, the value it starts with), the textures (name, kind, slot, and for a texture the shader writes what it does with it, `Access`, and the `Format` of a texel), the samplers, and the buffers of elements (`Buffers`: name, `Access`, slot, `Stride` and the `Fields` of an element; "Buffers of elements and textures a shader writes"). It also has what the other stages say, each in the section of its stage: the sizes of a compute, a mesh and an amplification group, the primitives and the limits of a geometry and a mesh function, what a hull function says, the scenes rays are traced in (`AccelerationStructures`), and for the stages of ray tracing the hit groups (`HitGroups`) with `MaxPayloadSize` and `MaxAttributeSize`. A shader of the nodes of a work graph has a stage for each node (`ShaderStage.Node`; "Work graphs"). For Vulkan every buffer, texture and sampler also has its descriptor set and its binding (`Set`, `Binding`), and every value a stage reads or writes its location (`Location`); they are -1 for Direct3D, which has none. A shader for Direct3D 8 has two things more, which its vertex program does not say itself: `Location` of an element of the vertex stream is the input register the program reads it from, and the vertex stage has the numbers the program has to put into constant registers (`ShaderStageInfo.Literals`: a register and four floats each). A program reads `Metadata.Api` first: the programs of a file are for that API alone, in that version or a later one. A value inside an array of structs has the name of its element (`Lights[1].Color`).
- The binary file is the one form `CS2X.Shaders` saves a shader in and loads it from: the library has no text format and writes no shader as text. Its source is C# 2.0 (no `var`, no lambdas, no LINQ, no object initializers, no `in` parameters and nothing else a later C# added), so that a program built with an old compiler or runtime can take the source as it is, and the build holds it to that (`LangVersion` `ISO-2` in the project: a newer feature is a compile error). The project itself is built for the .NET of CS2X like every other; only the language is the old one. `ShaderBinaryWriter.Write` takes its `ShaderBinaryDesc` by value.
- The stages of every shader are compiled by the compiler that is named (`--compiler fxc` or `dxc`), unless the build is one with `--output-type source`. A shader gets its `.shader` file when all of its stages compiled. Without the compiler of the version, or with a stage the compiler refuses, the HLSL is written, that shader has no `.shader` file, and the build ends with exit code 3 (see "Compilers").
- What a shader does not have is an error when the project is transpiled (CS2X1050 to CS2X1058). `SPEC.md` lists each under "HLSL shaders". The rules of every target apply as well (no lambdas, no pattern matching, no unsafe code). An `extern` method of a project is the HLSL function its `[Hlsl("...")]` names, or its `[Native("...")]` where it has no `[Hlsl]`, and one with neither is refused (CS2X1040). A project that is built for more than one shader language writes `[Hlsl("frac"), Glsl("fract"), Msl("fract")]` on the method, as the core library does (`SPEC.md`, "Native code").
- A shader has no garbage collector, no threads, no exceptions and no checks. Refused on the command line for this target: `--run`, `--multi-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension`, `--no-try-catch`, `--null-checks`, `--bounds-checks`, `--cast-checks`, `--arithmetic-checks`, `--argument-checks`, `--checks`, `--stack-nulling`, `--thread-emulation`, a processor and `none` (`--arch x64`: the architecture is `hlsl`), and a graphics API of the target `glsl` (`--target opengl-3.3`). `--single-file` is taken and changes nothing.
- A name of a program that HLSL keeps for itself (`half`, `float4`, `lerp`) is another name in the file (`half_`). Two methods of one name are two functions (`Square`, `Square_2`).
- The HLSL is written to be read and debugged, and nothing in it is packed: one statement or declaration on a line, four spaces for each level, every brace on a line of its own, and a blank line between structs, constant buffers, the constants, the textures with their samplers, and functions. The names are those of the program.
- Not part of the target: vectors of 64-bit integers, arrays as parameters (but for the vertices a geometry function reads and the control points of a patch) and return values, `foreach`, and textures other than the four above and the three that are written. Nothing lowers an array to something else for a shader language or a version that has no arrays: that is later work, and HLSL needs none.

### HLSL versions

The architecture of the target `hlsl` is `hlsl`, or one version of HLSL, which Direct3D calls a shader model: `--arch hlsl-3.0`. The version decides what a shader may use, how it is written, and what its stages are compiled as.

| `--arch` | `--target` | Compiled as | Symbols | What it has that the version before it lacks |
|---|---|---|---|---|
| `hlsl-6.9` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_9`, `ps_6_9`, by dxc | `CS2X_HLSL_6_9`, `CS2X_HLSL_6_9_OR_GREATER`, `CS2X_HLSL_VS_6_9`, `CS2X_HLSL_PS_6_9` | nothing a shader of CS2X can use |
| `hlsl-6.8` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_8`, `ps_6_8`, by dxc | `CS2X_HLSL_6_8`, `CS2X_HLSL_6_8_OR_GREATER`, `CS2X_HLSL_VS_6_8`, `CS2X_HLSL_PS_6_8` | nothing a shader of CS2X can use |
| `hlsl-6.7` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_7`, `ps_6_7`, by dxc | `CS2X_HLSL_6_7`, `CS2X_HLSL_6_7_OR_GREATER`, `CS2X_HLSL_VS_6_7`, `CS2X_HLSL_PS_6_7` | nothing a shader of CS2X can use |
| `hlsl-6.6` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_6`, `ps_6_6`, by dxc | `CS2X_HLSL_6_6`, `CS2X_HLSL_6_6_OR_GREATER`, `CS2X_HLSL_VS_6_6`, `CS2X_HLSL_PS_6_6` | nothing a shader of CS2X can use |
| `hlsl-6.5` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_5`, `ps_6_5`, by dxc | `CS2X_HLSL_6_5`, `CS2X_HLSL_6_5_OR_GREATER`, `CS2X_HLSL_VS_6_5`, `CS2X_HLSL_PS_6_5` | a mesh and an amplification function ("Mesh and amplification functions"), and a ray a function traces ("Ray queries") |
| `hlsl-6.4` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_4`, `ps_6_4`, by dxc | `CS2X_HLSL_6_4`, `CS2X_HLSL_6_4_OR_GREATER`, `CS2X_HLSL_VS_6_4`, `CS2X_HLSL_PS_6_4` | nothing a shader of CS2X can use |
| `hlsl-6.3` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_3`, `ps_6_3`, by dxc | `CS2X_HLSL_6_3`, `CS2X_HLSL_6_3_OR_GREATER`, `CS2X_HLSL_VS_6_3`, `CS2X_HLSL_PS_6_3` | nothing a shader of CS2X can use |
| `hlsl-6.2` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_2`, `ps_6_2`, by dxc | `CS2X_HLSL_6_2`, `CS2X_HLSL_6_2_OR_GREATER`, `CS2X_HLSL_VS_6_2`, `CS2X_HLSL_PS_6_2` | nothing a shader of CS2X can use |
| `hlsl-6.1` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_1`, `ps_6_1`, by dxc | `CS2X_HLSL_6_1`, `CS2X_HLSL_6_1_OR_GREATER`, `CS2X_HLSL_VS_6_1`, `CS2X_HLSL_PS_6_1` | nothing a shader of CS2X can use |
| `hlsl-6.0` | `d3d-12`, `vulkan-1.0` to `vulkan-1.3` | `vs_6_0`, `ps_6_0`, by dxc | `CS2X_HLSL_6_0`, `CS2X_HLSL_6_0_OR_GREATER`, `CS2X_HLSL_VS_6_0`, `CS2X_HLSL_PS_6_0` | `long` and `ulong` (`int64_t`, `uint64_t`), and writing an element of an array that is part of a struct, or a component of a vector, at an index that is computed when the shader runs. The value a constant starts with is in the metadata only, since dxc ignores it in the HLSL |
| `hlsl-5.1` | `d3d-12` | `vs_5_1`, `ps_5_1`, by fxc | `CS2X_HLSL_5_1`, `CS2X_HLSL_5_1_OR_GREATER`, `CS2X_HLSL_VS_5_1`, `CS2X_HLSL_PS_5_1` | nothing a shader of CS2X can use |
| `hlsl-5.0` | `d3d-11`, `d3d-12` | `vs_5_0`, `ps_5_0`, by fxc | `CS2X_HLSL_5_0`, `CS2X_HLSL_5_0_OR_GREATER`, `CS2X_HLSL_VS_5_0`, `CS2X_HLSL_PS_5_0` | `double`, and `CountBits`, `FirstBitHigh`, `FirstBitLow`, `ReverseBits`, `Mad`, `Rcp` |
| `hlsl-4.1` | `d3d-10.1`, `d3d-11` | `vs_4_1`, `ps_4_1`, by fxc | `CS2X_HLSL_4_1`, `CS2X_HLSL_4_1_OR_GREATER`, `CS2X_HLSL_VS_4_1`, `CS2X_HLSL_PS_4_1` | nothing a shader of CS2X can use |
| `hlsl-4.0` | `d3d-10`, `d3d-10.1`, `d3d-11` | `vs_4_0`, `ps_4_0`, by fxc | `CS2X_HLSL_4_0`, `CS2X_HLSL_4_0_OR_GREATER`, `CS2X_HLSL_VS_4_0`, `CS2X_HLSL_PS_4_0` | constant buffers and `$Globals`, textures apart from their samplers, the semantics `SV_Position`, `SV_Target` and `SV_Depth`, `switch`, `uint` and its vectors, the operators `&`, `\|`, `^`, `~`, `<<` and `>>`, `Load` of a texture, `Texture2DArray`, `SampleGrad` in a vertex function, writing an element of an array at an index that is computed when the shader runs, `AsFloat`, `AsInt` and `AsUInt` |
| `hlsl-3.0` | `d3d-9` | `vs_3_0`, `ps_3_0`, by fxc | `CS2X_HLSL_3_0`, `CS2X_HLSL_3_0_OR_GREATER`, `CS2X_HLSL_VS_3_0`, `CS2X_HLSL_PS_3_0` | `SampleLevel` of a texture, in both functions, and far longer functions |
| `hlsl-2.a` | `d3d-9` | `vs_2_a`, `ps_2_a`, by fxc | `CS2X_HLSL_2_A`, `CS2X_HLSL_2_A_OR_GREATER`, `CS2X_HLSL_VS_2_A`, `CS2X_HLSL_PS_2_A` | in a pixel function: `Ddx`, `Ddy`, `Fwidth` and `SampleGrad` of a texture (the hardware of the GeForce FX) |
| `hlsl-2.b` | `d3d-9` | `vs_2_0`, `ps_2_b`, by fxc | `CS2X_HLSL_2_B`, `CS2X_HLSL_2_B_OR_GREATER`, `CS2X_HLSL_VS_2_B`, `CS2X_HLSL_PS_2_B` | longer pixel functions than `hlsl-2.0` has, and nothing else a shader of CS2X can name (the hardware of the Radeon X700 and X800); there is no vertex shader 2.b |
| `hlsl-2.0` | `d3d-9` | `vs_2_0`, `ps_2_0`, by fxc | `CS2X_HLSL_2_0`, `CS2X_HLSL_2_0_OR_GREATER`, `CS2X_HLSL_VS_2_0`, `CS2X_HLSL_PS_2_0` | in a pixel function: `Sin`, `Cos`, `Sqrt`, `Pow`, `Normalize`, `Length`, `Floor`, `Frac`, `Exp`, `Log` and the like (see below) |
| `hlsl-1.4` | `d3d-9`, `d3d-8.1` | `vs_1_1`, `ps_1_4`, the pixel function by the fxc of the DirectX SDK of June 2010 | `CS2X_HLSL_1_4`, `CS2X_HLSL_1_4_OR_GREATER`, `CS2X_HLSL_VS_1_4`, `CS2X_HLSL_PS_1_4` | in a pixel function: `Min`, `Max`, `Clamp`, `Sign`, `Step`, and reading an element of an array at an index that is computed when the shader runs |
| `hlsl-1.3` | `d3d-9`, `d3d-8.1` | `vs_1_1`, `ps_1_3`, the same way | `CS2X_HLSL_1_3`, `CS2X_HLSL_1_3_OR_GREATER`, `CS2X_HLSL_VS_1_3`, `CS2X_HLSL_PS_1_3` | nothing a shader of CS2X can use |
| `hlsl-1.2` | `d3d-9`, `d3d-8.1` | `vs_1_1`, `ps_1_2`, the same way | `CS2X_HLSL_1_2`, `CS2X_HLSL_1_2_OR_GREATER`, `CS2X_HLSL_VS_1_2`, `CS2X_HLSL_PS_1_2` | nothing a shader of CS2X can use |
| `hlsl-1.1` | `d3d-9`, `d3d-8.1`, `d3d-8` | `vs_1_1`, `ps_1_1`, the same way | `CS2X_HLSL_1_1`, `CS2X_HLSL_1_1_OR_GREATER`, `CS2X_HLSL_VS_1_1`, `CS2X_HLSL_PS_1_1` | the oldest HLSL |

- `hlsl-5.0` is what a shader build with `--compiler fxc` gets without `--arch` and without `--target`, and what `--arch hlsl` means there. With `--compiler dxc` it is `hlsl-6.0`: the default follows the compiler. With `--target` and no `--arch` it is the version of the API (`--target d3d-9`: `hlsl-3.0`; `--target d3d-10.1`: `hlsl-4.1`).
- The version is in the architecture and not in the name of the compiler because one compiler takes several: fxc compiles HLSL 1.1 to 5.1, dxc HLSL 6.0 to 6.9. The compiler has to be the one of the version: `--compiler fxc` up to `hlsl-5.1`, `--compiler dxc` from `hlsl-6.0` on.
- The versions are in the order of what they have: `hlsl-2.0`, `hlsl-2.b`, `hlsl-2.a`, `hlsl-3.0`. 2.a and 2.b are the two extended forms of shader model 2.0 that Direct3D 9 has for the hardware of its time, and of what a shader of CS2X can name, 2.a has everything 2.b has.
- The platform of a shader build is a system (`--platform win-11`), or this machine without the option. A platform that is named has to have the graphics API of the build (see "Graphics APIs"); nothing else of a shader depends on it so far.
- The graphics API the stages are compiled for is `--target`, with its version, and each takes the versions of HLSL the second column names (see "Graphics APIs"). Without the option it is the oldest that takes the version: `d3d-9` up to `hlsl-3.0`, `d3d-10` for `hlsl-4.0`, `d3d-10.1` for `hlsl-4.1`, `d3d-11` for `hlsl-5.0`, `d3d-12` from `hlsl-5.1` on. `--compiler dxc --target vulkan-1.2` builds each shader for Vulkan from the same HLSL, with a SPIR-V module for each stage in its `.shader` file. Only dxc compiles for Vulkan, and only HLSL 6.0 and later. What a program goes by for Vulkan is in `SPEC.md`: "Shaders for Vulkan (HLSL target)". An API of the target `glsl` (`--target opengl-3.3`) is refused with the compilers of that target.
- **A vertex function and a pixel function of different versions** are `--arch-vs` and `--arch-ps`: `--compiler fxc --arch-vs hlsl-3.0 --arch-ps hlsl-2.0` compiles every vertex function as `vs_3_0` and every pixel function as `ps_2_0`. Only Direct3D 9 runs such a pair, so the build is for `--target d3d-9`, with the option or without it, and any other `--target` with different versions is an error, as is a version Direct3D 9 does not take. There is no warning: the pair is one Direct3D 9 runs. The one pair it does not run is a pixel shader of 3.0 with a vertex shader of an older version, which is an error as well. `--arch-vs` names a version Direct3D 9 has a vertex shader of (`hlsl-1.1`, `hlsl-2.0`, `hlsl-2.a`, `hlsl-3.0`): `hlsl-1.2` to `hlsl-1.4` and `hlsl-2.b` are versions of the pixel shader, whose vertex functions `--arch hlsl-2.b` compiles as `vs_2_0`, and `--arch-vs hlsl-2.b` is an error and not a vertex shader of 2.0. One of the two options alone leaves the other stage at the version of `--arch`, and without `--arch` gives both stages that version. Each function may use what the version of its own stage has: with the pair above a vertex function reads a texture with `SampleLevel` and a pixel function is refused `Ddx`. The file of the shader says the version of each stage, and its `LanguageVersion` is the lower of the two.
- Something a shader uses that its version lacks is an error that names the version (CS2X1054): "'uint' needs HLSL 4.0 (before it HLSL has no unsigned integer), and the shaders are built for HLSL 3.0". Nothing is emulated for an older version.
- A shader can be written for several versions with `#if`. Every project of a build has `CS2X_HLSL`, the symbol of its version (`CS2X_HLSL_5_0`, `CS2X_HLSL_2_A`), and for its version and every older one the symbol that ends in `_OR_GREATER`: a build with `--arch hlsl-5.0` has `CS2X_HLSL_4_0_OR_GREATER` and not `CS2X_HLSL_5_1_OR_GREATER`, and a build with `--arch hlsl-2.b` has `CS2X_HLSL_2_0_OR_GREATER` and not `CS2X_HLSL_2_A_OR_GREATER`. It also has the symbol of the version of each stage, `CS2X_HLSL_VS_3_0` and `CS2X_HLSL_PS_3_0`, which are of the same version unless the build names them apart: with `--arch-vs hlsl-3.0 --arch-ps hlsl-2.0` the build has `CS2X_HLSL_VS_3_0` and `CS2X_HLSL_PS_2_0`, and the symbols of the build as a whole are those of the lower version (`CS2X_HLSL_2_0`, `CS2X_HLSL_2_0_OR_GREATER`).
- Before HLSL 4.0 a shader is written the Direct3D 9 way: constants at registers and no constant buffer, a texture as its sampler (`sampler2D`, read with `tex2D`), the semantics `POSITION`, `COLOR` and `DEPTH`, and a `switch` as a chain of `if`. The C# is the same. See "The HLSL target".
- Every HLSL 1.x has the vertex shaders of 1.1; the versions differ in their pixel shaders. A pixel function before HLSL 2.0 has no `Sin`, `Cos`, `Tan`, `Asin`, `Acos`, `Atan`, `Atan2`, `Sinh`, `Cosh`, `Tanh`, `Sqrt`, `Rsqrt`, `Pow`, `Exp`, `Exp2`, `Log`, `Log2`, `Log10`, `Floor`, `Ceil`, `Round`, `Trunc`, `Frac`, `Fmod`, `Modf`, `Ldexp`, `Normalize`, `Length`, `Distance`, `Refract`, `Lit`, `Determinant`, `Degrees`, `Radians`, `IsNan` and `IsInf`: using one there, also through a function the pixel function calls, is the same error. A vertex function has them in every version.
- The derivatives are instructions of the pixel shaders 2.a, and of 3.0 and later: `Ddx`, `Ddy`, `Fwidth` and `SampleGrad` of a texture are refused in a pixel function of `hlsl-2.0` and `hlsl-2.b` and of every version before them. No vertex function has a derivative; it reads a texture with `SampleLevel` from `hlsl-3.0` on and with `SampleGrad` from `hlsl-4.0` on.
- How much a function may do is the limit of its shader model, and CS2X does not count it: a pixel function too long for `ps_2_0` (64 instructions) or with more than the few texture reads and operations of `ps_1_1` is an error of the compiler of HLSL, and the build ends with exit code 3.

### The GLSL target

A shader project is written as GLSL in place of HLSL from the same C#: the classes, the attributes and the functions are those of "The HLSL target", and so is the one `.shader` file a shader is built into. This section has what differs.

- The compiler names the target and its graphics API: `--compiler driver` is GLSL for OpenGL, which the OpenGL driver compiles when a program loads the shader, and `--compiler glslc` is GLSL for Vulkan, which `glslc` compiles to SPIR-V in the build. `--target` names the API in its version: OpenGL (`opengl-3.3`) or OpenGL ES (`gles-3.0`) with `driver`, Vulkan (`vulkan-1.1`) with `glslc`, and the API of the other compiler is refused. The version of the language is the architecture: `--compiler driver --arch glsl-3.30 --target opengl-3.3`, `--compiler glslc --arch glsl-4.50 --target vulkan-1.0`. One of the two is enough: `--target opengl-2.1` alone is `glsl-1.20`, the GLSL that OpenGL came with, and `--arch glsl-es-3.00` alone is for `gles-3.0`. See "Graphics APIs".

- The project is compiled against `CS2X.CoreLib.GLSL`, which has the types and members of `CS2X.CoreLib.HLSL` under the same names: the two compile one source, and a build for GLSL reads what `[Glsl("...")]` says a declaration is, or `[Native("...")]` where it has no `[Glsl]`. Every project of the build has the symbol `CS2X_GLSL` and the symbols of its version (see "GLSL versions"), and `cs2x` sets the property `CS2XTarget` to `glsl`. A project that is built both ways picks its core library by that property and tests the language with `#if CS2X_HLSL` and `#if CS2X_GLSL`.
- A shader is one source for each stage: `<output>/<Class>.vert` for the vertex function, `<output>/<Class>.frag` for the pixel function, `<output>/<Class>.geom` for a geometry function ("Geometry functions"), `<output>/<Class>.tesc` for a hull function with its patch constant function and `<output>/<Class>.tese` for a domain function ("Hull and domain functions"), `<output>/<Class>.comp` for a compute function ("Compute functions"), and `<output>/<Class>.mesh` for a mesh function and `<output>/<Class>.task` for an amplification function ("Mesh and amplification functions"). A shader of the stages of ray tracing is one source for each function of a stage, `<output>/<Class>.<Method>.rgen`, `.rmiss`, `.rchit`, `.rahit`, `.rint` or `.rcall` ("Ray tracing stages"). Each has everything its stage uses and a `main` that CS2X writes: it reads the values of the stage, calls the function, and hands out what it returns.
- Only what the specification of the version says is written: the core profile where the version has profiles, and no extension, of a vendor or of Khronos. A conversion is written out (`float(i)`), a number has its type (`1.0`, `1u`), and what GLSL has no operator for is a function of the shader with the prefix `cs2x_`. GLSL ES names the precision of everything (`highp`).
- The values of a stage are variables of the shader:

| Value | In GLSL |
|---|---|
| a field of the `[VertexIn]` struct | `layout(location = n) in ... in_<Field>;`, with the locations in the order of the struct (a matrix takes one for each row) |
| a field of the `[VertexOutPixelIn]` struct | `out ... io_<SEMANTIC><n>;` in the vertex stage and `in ... io_<SEMANTIC><n>;` in the pixel stage (`io_TEXCOORD0`); an integer is `flat` |
| `[Position]` in what the vertex function returns | `gl_Position` |
| `[Position]` in what the pixel function reads | `gl_FragCoord` |
| `[Target(n)]`, or the `Float4` a pixel function returns | `layout(location = n) out vec4 out_<Field>;` (`out_Target`) |
| `[Depth]` | `gl_FragDepth` |

- The fields of a shader:

| Field of a shader | In GLSL for OpenGL | In GLSL for Vulkan |
|---|---|---|
| a loose constant | a member of the uniform block `Globals`, at slot 0 | the same block, with `layout(set = 0, binding = n)` |
| a struct marked `[ConstantBuffer]` | a uniform block named after the field, which holds the struct as its one member: `uniform Frame { PerFrame Frame_; };`. `[ConstantBuffer(n)]` gives the slot; without it the blocks are numbered from 1 where the shader has loose constants, from 0 where it has none | the same block, with its set and binding |
| a texture | `uniform sampler2D Name;` (`sampler3D`, `samplerCube`, `sampler2DArray`): the texture with its sampler, at the texture unit that is its slot | `uniform texture2D Name;` with its set and binding |
| `SamplerState` | nothing: a texture is read with one sampler, which a program binds to the unit of the texture. The metadata lists the sampler once for each texture it is read with. A texture that is read with two samplers is an error | `uniform sampler Name;` with its set and binding; a read is `texture(sampler2D(Name, Sampler), uv)` |
| `StructuredBuffer<T>`, `RWStructuredBuffer<T>` | a shader storage block, from GLSL 4.30 on: `layout(std430, row_major, binding = n) readonly buffer Name { T Name_[]; };` ("Buffers of elements and textures a shader writes") | the same block, with its set and binding (also GLSL ES from 3.10 on) |
| `RWTexture2D<T>`, `RWTexture3D<T>`, `RWTexture2DArray<T>` | an image, from GLSL 4.20 on: `layout(rgba32f, binding = n) uniform image2D Name;` | refused in a vertex and in a pixel function |
| `RaytracingAccelerationStructure` | refused: OpenGL and OpenGL ES trace no rays ("Ray queries") | in GLSL 4.60: `uniform accelerationStructureEXT Name;` with its set and binding |

- A uniform block has the layout `std140`, by rows (`layout(std140, row_major)`). The offsets and sizes of the metadata are those of that layout, and they are the ones the HLSL target has for Vulkan.
- A matrix of C# is the matrix of GLSL with rows and columns exchanged: `Float3x4`, three rows of four numbers, is `mat3x4`, three columns of four. `M12` is `[0][1]`, and `Mul(a, b)` is written `b * a`. A program fills a matrix as it does for HLSL, row after row.
- A value of a field (`public float Fade = 0.25f;`) is in the metadata only: GLSL has no value a member of a uniform block starts with.
- An enum is one constant for each member (`const int Fog_Linear = 1;`).
- `Clip` and `Discard` are `discard`, which only a pixel function has: in what a vertex function calls they are an error (CS2X9001).
- **For OpenGL the slots are in the metadata, and from GLSL 4.20 and GLSL ES 3.10 on in the source as well** (`layout(binding = n)`). Before those versions GLSL has no words for them, and a program sets them once it has linked the shader: `glUniformBlockBinding` for each constant buffer and `glUniform1i` for each texture, with the names and the slots of the metadata. The sets and bindings of Vulkan are -1.
- **For OpenGL the `.shader` file holds the GLSL of each stage** as UTF-8 text, since the driver compiles a shader when a program runs: `TryGetProgram(ShaderStage.Vertex, out byte[] code)` returns what `glShaderSource` takes. The entry point of the metadata is `main`, and its profile the version line of the source (`330 core`, `300 es`). The API of the metadata is `ShaderApi.OpenGL` for a version of GLSL and `ShaderApi.OpenGLES` for a version of GLSL ES, each with the version the build was for, so a program knows which kind of context the shader needs.
- **For Vulkan the file holds the SPIR-V module of each stage**, which `glslc` compiles. Everything has its set, binding and location in the source, and they are the ones the HLSL target gives the same shader: set 0, the bindings counted from 0 (the loose constants, the constant buffers, the textures, the samplers), the locations in the order of the struct. A value goes from the vertex function to the pixel function by its location, so a pixel function that reads another struct than the vertex function returns has each value at the same place in both, or the shader is refused (CS2X9001). For OpenGL the values go by name, and the structs may differ.
- What a version of GLSL does not have is an error when the project is transpiled, as for HLSL (CS2X1054, CS2X1055). `SPEC.md` lists each under "GLSL shaders".

### GLSL versions

GLSL and GLSL ES are two languages, each with version numbers of its own, so each version has a name that says which language it is: `glsl-3.30` is GLSL 3.30 of OpenGL 3.3, `glsl-es-3.00` is GLSL ES 3.00 of OpenGL ES 3.0. There is no `glsl-3.00`.

| `--arch` | Of | First line of a shader | For Vulkan | Symbols | What it has that the version before it lacks |
|---|---|---|---|---|---|
| `glsl-4.60` | OpenGL 4.6 | `#version 460 core` | yes | `CS2X_GLSL_4_60`, `CS2X_GLSL_4_60_OR_GREATER` | a ray a function traces, for Vulkan alone ("Ray queries") |
| `glsl-4.50` | OpenGL 4.5 | `#version 450 core` | yes | `CS2X_GLSL_4_50`, `CS2X_GLSL_4_50_OR_GREATER` | a mesh and an amplification function, for Vulkan alone ("Mesh and amplification functions") |
| `glsl-4.40` | OpenGL 4.4 | `#version 440 core` | yes | `CS2X_GLSL_4_40`, `CS2X_GLSL_4_40_OR_GREATER` | nothing a shader of CS2X can use |
| `glsl-4.30` | OpenGL 4.3 | `#version 430 core` | yes | `CS2X_GLSL_4_30`, `CS2X_GLSL_4_30_OR_GREATER` | nothing a shader of CS2X can use |
| `glsl-4.20` | OpenGL 4.2 | `#version 420 core` | yes | `CS2X_GLSL_4_20`, `CS2X_GLSL_4_20_OR_GREATER` | the slot of a block and of a texture in the source (`layout(binding = n)`) |
| `glsl-4.10` | OpenGL 4.1 | `#version 410 core` | no | `CS2X_GLSL_4_10`, `CS2X_GLSL_4_10_OR_GREATER` | nothing a shader of CS2X can use |
| `glsl-4.00` | OpenGL 4.0 | `#version 400 core` | no | `CS2X_GLSL_4_00`, `CS2X_GLSL_4_00_OR_GREATER` | `double`, and `CountBits`, `FirstBitHigh`, `FirstBitLow`, `ReverseBits` |
| `glsl-3.30` | OpenGL 3.3 | `#version 330 core` | no | `CS2X_GLSL_3_30`, `CS2X_GLSL_3_30_OR_GREATER` | the number of an input and of a color in the source (`layout(location = n)`), and a constant that is no number or one without an end |
| `glsl-1.50` | OpenGL 3.2 | `#version 150 core` | no | `CS2X_GLSL_1_50`, `CS2X_GLSL_1_50_OR_GREATER` | `Determinant` |
| `glsl-1.40` | OpenGL 3.1 | `#version 140` | no | `CS2X_GLSL_1_40`, `CS2X_GLSL_1_40_OR_GREATER` | uniform blocks, so constant buffers with a slot, and `SV_InstanceID` |
| `glsl-1.30` | OpenGL 3.0 | `#version 130` | no | `CS2X_GLSL_1_30`, `CS2X_GLSL_1_30_OR_GREATER` | `uint`, the operators of bits, `switch`, integers from the vertex to the pixel function, `Texture2DArray`, `SampleLevel`, `SampleGrad` and `Load`, `Round`, `Trunc`, `Sinh`, `Cosh`, `Tanh`, `Modf`, `IsNaN`, `IsInf`, `Abs`, `Sign`, `Min`, `Max` and `Clamp` of integers, `SV_VertexID`, `in` and `out` in place of `attribute` and `varying`, and colors under their own names |
| `glsl-1.20` | OpenGL 2.1 | `#version 120` | no | `CS2X_GLSL_1_20`, `CS2X_GLSL_1_20_OR_GREATER` | an array as a value (a struct with an array is copied and returned), matrices that are not square, a matrix made of another matrix, `Transpose` |
| `glsl-1.10` | OpenGL 2.0 | `#version 110` | no | `CS2X_GLSL_1_10`, `CS2X_GLSL_1_10_OR_GREATER` | the oldest GLSL |
| `glsl-es-3.20` | OpenGL ES 3.2 | `#version 320 es` | yes | `CS2X_GLSL_ES_3_20`, `CS2X_GLSL_ES_3_20_OR_GREATER` | nothing a shader of CS2X can use |
| `glsl-es-3.10` | OpenGL ES 3.1 | `#version 310 es` | yes | `CS2X_GLSL_ES_3_10`, `CS2X_GLSL_ES_3_10_OR_GREATER` | the slot of a block and of a texture in the source, and `CountBits`, `FirstBitHigh`, `FirstBitLow`, `ReverseBits` |
| `glsl-es-3.00` | OpenGL ES 3.0 and WebGL 2 | `#version 300 es` | no | `CS2X_GLSL_ES_3_00`, `CS2X_GLSL_ES_3_00_OR_GREATER` | everything GLSL 3.30 has that GLSL 1.10 lacks, but `double` |
| `glsl-es-1.00` | OpenGL ES 2.0 and WebGL 1 | `#version 100` | no | `CS2X_GLSL_ES_1_00`, `CS2X_GLSL_ES_1_00_OR_GREATER` | the oldest GLSL ES: what GLSL 1.10 has and a matrix made of another matrix, without `Texture3D`, `Ddx`, `Ddy`, `Fwidth`, `SV_Depth` and a second color |

- `glsl-3.30` is the default for OpenGL, what `--compiler driver` has without `--arch` and with `--arch glsl`: it is the oldest version with everything a shader of CS2X can use but `double` and the functions of bits, and every driver for OpenGL 3.3 or later compiles it. `glsl-4.50` is the default for Vulkan, what `--compiler glslc` has without `--arch`: it is the version the GLSL of Vulkan was written for.
- A shader for Vulkan says in its source where everything is bound, and GLSL has the words for that from 4.20 on, GLSL ES from 3.10 on. Any other version is refused for Vulkan with the versions that work: by the command line (`--compiler glslc --arch glsl-3.30`, exit code 2), and as CS2X9002 where the emitter is used as a library.
- No version has `long` and `ulong` (CS2X1055). GLSL ES has no `double`, and GLSL has it from 4.00 on (CS2X1054); for Vulkan a build has it only with `--target-extension vulkan-double`. What the last column names is refused the same way in every version before it (CS2X1054), with the version that has it, apart from what an extension of GLSL gives the version (`Ddx` in `glsl-es-1.00`, the operators of bits in `glsl-1.10`): the build refuses that where it writes the shader (CS2X9001), with the name of the extension that turns it on (see "Target extensions").
- Every project of a build has `CS2X_GLSL`; a build for GLSL ES has `CS2X_GLSL_ES` as well. The symbol of the version and those that end in `_OR_GREATER` are of one language: a build for `glsl-es-3.10` has `CS2X_GLSL_ES_3_00_OR_GREATER` and none of the symbols `CS2X_GLSL_1_10` to `CS2X_GLSL_4_60_OR_GREATER`.
- A driver for a desktop compiles GLSL ES too, in a context of OpenGL ES (`WGL_EXT_create_context_es2_profile` on Windows). A version of GLSL ES is therefore not tied to a phone: it is the smaller, stricter language, wherever the shader runs.
- **Before GLSL 3.30 the source has no numbers for the inputs of a vertex function and the colors of a pixel function**, and a program gives them, with the names and the numbers of the metadata, before it links the shader: `glBindAttribLocation(program, location, "in_<Name>")` for each vertex input, and from GLSL 1.30 on `glBindFragDataLocation(program, location, "out_<Name>")` for each color. In GLSL 1.10 and 1.20 and in GLSL ES 1.00 a color has no name: one color is `gl_FragColor`, and several are `gl_FragData[n]` by the number of the target (GLSL ES 1.00 has one).
- **Before GLSL 1.40 and GLSL ES 3.00 there are no uniform blocks, and every constant is a uniform a program sets by its name** (`glGetUniformLocation`, `glUniform...`). A loose constant has its own name (`Tint`), and a constant buffer is one uniform of its struct under the name of the buffer, so one of its constants is `Scene.Sun.Power`, and an element of an array `Scene.Offsets[1]`. The metadata has the same constants with the offsets and sizes of the other versions, which are then the layout of a block of bytes a program may keep them in, and no slot (`ConstantsSlot` is -1). A matrix is kept by rows there as everywhere: `glUniformMatrix4fv` takes it with `transpose` set, and OpenGL ES 2.0, which wants `transpose` clear, takes the matrix with rows and columns exchanged.
- **GLSL ES 1.00 names the precision in both stages alike**: `highp` where the pixel stage of the hardware has it (`GL_FRAGMENT_PRECISION_HIGH`), `mediump` where not, since a uniform both stages read has to have one precision. Its specification lets hardware refuse a loop that does not count to a constant, `while` and `do`, and an index that is computed (its appendix A, which WebGL 1 holds every shader to): a build for it has each of those only with its extension (`--target-extension`, see "Target extensions").

### The Metal target

A shader project is written in the Metal Shading Language (MSL) from the same C#: the classes, the attributes and the functions are those of "The HLSL target", and so is the one `.shader` file a shader is built into. This section has what differs.

- The compiler names the target: `--compiler metal`, Apple's compiler of the language. It compiles each stage into a library of Metal when the shader is built, so a build that is not one with `--output-type source` needs it (see "Compilers"). `--target` names Metal in its version (`metal-2.3`), and the version of the language is the architecture: `--compiler metal --arch msl-2.3 --target metal-2.3`. One of the two is enough, and neither is `msl-2.3` for `metal-2.3`. See "Graphics APIs".
- **A platform that is named has to be a Mac with the Metal of the build** (`--platform macos-15`): Metal is of macOS alone, each version from the macOS it came with on, and any other platform is an error that says what the platform has (see "Graphics APIs"). Without `--platform` the build is held to no system, which is how a PC writes the sources. The target has no extensions, so `--target-extension` is an error with it.
- The project is compiled against `CS2X.CoreLib.Metal`, which has the types and members of `CS2X.CoreLib.HLSL` and `CS2X.CoreLib.GLSL` under the same names: the three compile one source, and a build for Metal reads what `[Msl("...")]` says a declaration is, or `[Native("...")]` where it has no `[Msl]`. Every project of the build has the symbol `CS2X_METAL` and the symbols of its version (see "Metal versions"), and `cs2x` sets the property `CS2XTarget` to `metal`. A project that is built for more than one of the three picks its core library by that property and tests the language with `#if CS2X_HLSL`, `#if CS2X_GLSL` and `#if CS2X_METAL`.
- A shader is one source for each stage: `<output>/<Class>.vert.metal` for the vertex function, `<output>/<Class>.frag.metal` for the pixel function, `<output>/<Class>.domain.metal` for a domain function, which stands in place of the vertex function ("Hull and domain functions"), `<output>/<Class>.comp.metal` for a compute function ("Compute functions"), and `<output>/<Class>.mesh.metal` for a mesh function and `<output>/<Class>.object.metal` for an amplification function, which Metal calls an object function ("Mesh and amplification functions"). Metal has no geometry function and no hull function, and the Metal core library has neither ("Geometry functions"). Each has everything its stage uses and the function Metal calls, which CS2X writes: `vertex_main`, `fragment_main`, `domain_main`, `compute_main`, `mesh_main` or `object_main`. It reads the values of the stage, calls the function of the shader, and hands out what that returns.
- Only what the specification of the language says is written. A conversion is written out (`float(i)`), a number has its type (`1.0f`, `1u`, `5L`), and what the language has no operator for is a function of the shader with the prefix `cs2x_`. The source of a shader is the same in every version: the version is what the compiler is told, and what decides which types and functions a shader may use.
- The values of a stage are the members of a struct the function of the stage takes or returns, each with its attribute:

| Value | In the Metal Shading Language |
|---|---|
| a field of the `[VertexIn]` struct | a member of `vertex_in` with `[[attribute(n)]]`, numbered in the order of the struct, which the function takes as `[[stage_in]]`. A vertex has 31 at most |
| `SV_VertexID`, `SV_InstanceID` in what the vertex function reads | an argument of the function: `uint ... [[vertex_id]]`, `[[instance_id]]` |
| a field of the `[VertexOutPixelIn]` struct | a member of `vertex_out` and of `fragment_in` with `[[user(<SEMANTIC><n>)]]` (`[[user(TEXCOORD0)]]`), by which Metal hands it from one stage to the other |
| `[Position]` in what the vertex function returns, and in what the pixel function reads | `[[position]]`. A vertex function returns one, or the shader is refused |
| `PSIZE` in what the vertex function returns | `[[point_size]]` |
| `SV_IsFrontFace` in what the pixel function reads | an argument of the function: `bool ... [[front_facing]]` |
| `[Target(n)]`, or the `Float4` a pixel function returns | a member of `fragment_out` with `[[color(n)]]`, 0 to 7 |
| `[Depth]` | `[[depth(any)]]` |

- The language has no variable outside a function that a program sets. What a program gives a shader is an argument of the function of its stage, and CS2X hands each on to the functions of the shader that read it, in front of their own parameters: a function that reads the constant `Tint` takes `constant Globals& globals`, one that reads a texture takes the texture, and one that reads nothing takes nothing.

| Field of a shader | In the Metal Shading Language |
|---|---|
| a loose constant | a member of the struct `Globals`, which the function of a stage takes as `constant Globals& globals [[buffer(n)]]`. Its index is the lowest one no constant buffer asked for: 0 unless a buffer has `[ConstantBuffer(0)]` |
| a struct marked `[ConstantBuffer]` | an argument under the name of the field: `constant PerFrame& Frame [[buffer(n)]]`. `[ConstantBuffer(n)]` gives the index; without it the buffers take the free indexes from 0 on, after the loose constants |
| a texture | `texture2d<float> Name [[texture(n)]]` (`texture3d`, `texturecube`, `texture2d_array`), at the index that is its slot (`[Slot(n)]`), or the lowest free one |
| `SamplerState` | `sampler Name [[sampler(n)]]`, at its slot. A texture and a sampler are apart, as in HLSL: a texture is read with any sampler of the shader (`Diffuse.sample(Linear, uv)`) |
| `StructuredBuffer<T>`, `RWStructuredBuffer<T>` | `const device T* Name [[buffer(n)]]`, `device T* Name [[buffer(n)]]`: an index of the buffers, which the constant buffers share ("Buffers of elements and textures a shader writes") |
| `RWTexture2D<T>`, `RWTexture3D<T>`, `RWTexture2DArray<T>` | `texture2d<float, access::write> Name [[texture(n)]]` (`access::read_write` for a texture of one number): an index of the textures |
| `RaytracingAccelerationStructure` | from MSL 2.4 on: `raytracing::instance_acceleration_structure Name [[buffer(n)]]`, an index of the buffers ("Ray queries") |

- **The buffers, the textures and the samplers are counted apart, each from 0**, as Metal binds them (`setVertexBuffer`, `setFragmentTexture`, `setFragmentSamplerState`), and both stages have a field at the same index. `Slot` of the metadata is that index, and the set and binding of Vulkan are -1. A function of Metal takes 31 buffers, 128 textures and 16 samplers; a shader with more, or with a slot beyond them, is refused (CS2X9501).
- **The vertex data of a program takes buffer indexes of the vertex function too**: Metal has one table of buffers for a stage, and a vertex descriptor names an index of it for each stream. A program gives its streams indexes the shader does not use, which the metadata shows (the constant buffers and `ConstantsSlot`); counting down from 30 is the custom.
- **A buffer lies as the language lays out a struct**, which is the layout of C++ with its types and not `std140`: a `float`, an `int` and a `uint` are 4 bytes and start at a multiple of 4, a `bool` is 1 byte, a `long` 8 bytes at a multiple of 8, a vector of two is two numbers at a multiple of that, a vector of three or four is four numbers at a multiple of that (a `Float3` takes 16 bytes, and nothing is packed behind it), a matrix is its columns one after the other, an element of an array is as large as the value alone, and a struct starts at a multiple of the largest of what its members need and is filled up to one. The offsets and sizes of the metadata are those, so they differ from the ones the same shader has for the other targets.
- A matrix of C# is the matrix of the language with the same rows and columns, and the language names the columns first: `Float3x4`, three rows of four numbers, is `float4x3`, four columns of three. `M12` is `[1][0]`, `Mul(a, b)` is written `a * b`, and a row (`World[1]`) is read by a function of the shader, since a matrix of the language is its columns. In a buffer a matrix lies by its columns, each as a vector of the language: 16 bytes for a column of three or four numbers, which is where the other shader targets have it for Vulkan and OpenGL, and 8 bytes for a column of two, where they have 16.
- A static field that never changes and starts with a constant (`static readonly`, `const`) is a constant of the source (`constant float3 Colors_Luma = float3(...);`). Any other static field is a variable of the function of the stage, set again for every vertex and every pixel, which the functions that use it take by reference (`thread int& Maths_Calls`).
- A value of a field (`public float Fade = 0.25f;`) is in the metadata only: an argument of a function has no value it starts with.
- An enum is one constant for each member (`constant int Fog_Linear = 1;`).
- `Clip` and `Discard` are `discard_fragment()`, which only a pixel function has: in what a vertex function calls they are an error (CS2X9501).
- A struct of the program that has the name of a field of the shader is written under another name (`Scene_2` for the struct of the constant buffer `Scene`): Metal reports the argument of a function by its name, which stays the name of the field.
- **The `.shader` file holds the library of Metal of each stage**, as the compiler wrote it: `TryGetProgram(ShaderStage.Vertex, out byte[] code)` returns what `newLibraryWithData:` (`makeLibrary(data:)`) takes, and the function of the stage is the entry point of the metadata (`vertex_main`, `fragment_main`). The profile of a stage is what the compiler was told the language is (`macos-metal2.3`, `metal3.1`). The API of the metadata is `ShaderApi.Metal` with the version of Metal the build was for.
- What a version of the language does not have is an error when the project is transpiled, as for HLSL (CS2X1054, CS2X1055). `SPEC.md` lists each under "Metal shaders".

### Metal versions

The Metal Shading Language has a version for each Metal, under the same number. A version is named `msl-2.3`; the graphics API of that number is `metal-2.3`.

| `--arch` | Of | The compiler is told | Symbols | What it has that the version before it lacks |
|---|---|---|---|---|
| `msl-4.1` | Metal 4.1, macOS 27 | `-std=metal4.1` | `CS2X_METAL_4_1`, `CS2X_METAL_4_1_OR_GREATER` | nothing a shader of CS2X can use |
| `msl-4.0` | Metal 4.0, macOS 26 | `-std=metal4.0` | `CS2X_METAL_4_0`, `CS2X_METAL_4_0_OR_GREATER` | nothing a shader of CS2X can use |
| `msl-3.2` | Metal 3.2, macOS 15 | `-std=metal3.2` | `CS2X_METAL_3_2`, `CS2X_METAL_3_2_OR_GREATER` | nothing a shader of CS2X can use |
| `msl-3.1` | Metal 3.1, macOS 14 | `-std=metal3.1` | `CS2X_METAL_3_1`, `CS2X_METAL_3_1_OR_GREATER` | nothing a shader of CS2X can use |
| `msl-3.0` | Metal 3.0, macOS 13 | `-std=metal3.0` | `CS2X_METAL_3_0`, `CS2X_METAL_3_0_OR_GREATER` | a mesh and an amplification function ("Mesh and amplification functions") |
| `msl-2.4` | Metal 2.4, macOS 12 | `-std=macos-metal2.4` | `CS2X_METAL_2_4`, `CS2X_METAL_2_4_OR_GREATER` | a ray a function traces ("Ray queries") |
| `msl-2.3` | Metal 2.3, macOS 11 | `-std=macos-metal2.3` | `CS2X_METAL_2_3`, `CS2X_METAL_2_3_OR_GREATER` | `long` and `ulong` |
| `msl-2.2` | Metal 2.2, macOS 10.15 | `-std=macos-metal2.2` | `CS2X_METAL_2_2`, `CS2X_METAL_2_2_OR_GREATER` | nothing a shader of CS2X can use |
| `msl-2.1` | Metal 2.1, macOS 10.14 | `-std=macos-metal2.1` | `CS2X_METAL_2_1`, `CS2X_METAL_2_1_OR_GREATER` | `ReverseBits` |
| `msl-2.0` | Metal 2.0, macOS 10.13 | `-std=macos-metal2.0` | `CS2X_METAL_2_0`, `CS2X_METAL_2_0_OR_GREATER` | nothing a shader of CS2X can use |
| `msl-1.2` | Metal 1.2, macOS 10.12 | `-std=macos-metal1.2` | `CS2X_METAL_1_2`, `CS2X_METAL_1_2_OR_GREATER` | a domain function ("Hull and domain functions"), a pixel function that writes a buffer or a texture, and reading a texel of a texture a function writes |
| `msl-1.1` | Metal 1.1, OS X 10.11 | `-std=macos-metal1.1` | `CS2X_METAL_1_1`, `CS2X_METAL_1_1_OR_GREATER` | the oldest Metal Shading Language of the Mac |

- `msl-2.3` is the default, what `--compiler metal` has without `--arch` and with `--arch msl`: it is the first version with every type a shader of CS2X can use, and the language of the Metal of macOS 11, the oldest macOS CS2X has a platform for.
- **There is no `msl-1.0`.** It is the language of the first Metal of iOS, which no Mac has, and CS2X has no platform of iOS. The versions are those a Mac has (`MTLLanguageVersion` of the macOS SDK), and the libraries are compiled for macOS.
- No version has a `double` (CS2X1055). `long` and `ulong` are from `msl-2.3` on, `ReverseBits` from `msl-2.1` on, a domain function from `msl-1.2` on, a ray a function traces from `msl-2.4` on and a mesh and an amplification function from `msl-3.0` on (CS2X1054), each with the version that has it.
- Every project of a build has `CS2X_METAL`, the symbol of its version, and `CS2X_METAL_<version>_OR_GREATER` for its version and every one before it: a build for `msl-2.4` has `CS2X_METAL_2_3_OR_GREATER` and not `CS2X_METAL_3_0_OR_GREATER`.
- The source is the same in every version, and names none: what differs is what the analyzer lets a shader use, and what the compiler is told.

### Buffers of elements and textures a shader writes

A shader of every shader target has two more kinds of field beside its constants, textures and samplers. Both are types of the shared core library, under the names HLSL has for them:

- **A buffer of elements**: `StructuredBuffer<T>`, which a shader reads, and `RWStructuredBuffer<T>`, which it reads and writes. `T` is a number, a vector, a matrix, or a struct of those (with structs and `[ArrayLength]` arrays inside). An element is read and written whole, by its index, an `int` or a `uint`: `Particle first = Particles[i];`, `Hits[i] = hit;`. To change one value of an element a shader reads the element, changes the value and writes the element back.
- **A texture a shader writes**: `RWTexture2D<T>`, `RWTexture3D<T>` and `RWTexture2DArray<T>`. `T` is what a texel is to the shader: `Float4`, `Int4` or `UInt4`, or `float`, `int` or `uint` for a texture of one number. A texel is written at its place in whole numbers, an `Int2` or a `UInt2` (`Target[new Int2(x, y)] = color;`), and an `Int3` or a `UInt3` for the other two types (x, y and z, or x, y and the number of the texture). A texture of one number is read the same way (`float depth = Depths[place];`); one of four numbers is written and not read (below).
- Both are fields of a shader and nothing else: a struct does not hold one, a function does not take or return one, a local is none, and there is no array of them (CS2X1055, CS2X1058). `[Slot(n)]` gives the slot, as for a texture. How many elements a buffer has and how large a texture is is the program's: a shader that needs the number is given it as a constant.
- **`[Format(TextureFormat.Rgba16Float)]` says what a texel of a texture that is written is in memory.** Without it the format is the one of 32 bits for each number of `T`. A format holds what `T` is, floats for `Float4` and `float`, signed integers for `Int4` and `int`, unsigned ones for `UInt4` and `uint`, four numbers for a vector and one for a number, and any other is an error (CS2X1058). These are the formats every graphics API writes:

| `TextureFormat` | A texel | For a texture of |
|---|---|---|
| `Rgba32Float` | four floats of 32 bits | `Float4`, and what it is without `[Format]` |
| `Rgba16Float` | four floats of 16 bits | `Float4` |
| `Rgba8Unorm`, `Rgba8Snorm` | four bytes, each a number from 0 to 1, or from -1 to 1 | `Float4` |
| `R32Float` | one float of 32 bits | `float` |
| `Rgba32Int`, `Rgba16Int`, `Rgba8Int` | four signed integers of 32, 16 or 8 bits | `Int4` (`Rgba32Int` without `[Format]`) |
| `R32Int` | one signed integer of 32 bits | `int` |
| `Rgba32UInt`, `Rgba16UInt`, `Rgba8UInt` | four unsigned integers of 32, 16 or 8 bits | `UInt4` (`Rgba32UInt` without `[Format]`) |
| `R32UInt` | one unsigned integer of 32 bits | `uint` |

**What each is in each language.** HLSL has the types; GLSL and the Metal Shading Language have none, so the emitter writes what the language has:

| Field of a shader | HLSL, from 5.0 on | GLSL from 4.30 on, GLSL ES from 3.10 on | Metal Shading Language |
|---|---|---|---|
| `StructuredBuffer<T> Name` | `StructuredBuffer<T> Name : register(tN);` | a shader storage block with one array: `layout(std430, row_major, binding = n) readonly buffer Name { T Name_[]; };` | an argument of the function of the stage: `const device T* Name [[buffer(n)]]` |
| `RWStructuredBuffer<T> Name` | `RWStructuredBuffer<T> Name : register(uN);` | the same block without `readonly` | `device T* Name [[buffer(n)]]` |
| `RWTexture2D<T> Name` | `RWTexture2D<float4> Name : register(uN);`, and `RWTexture2D<unorm float4>` or `<snorm float4>` for `Rgba8Unorm` and `Rgba8Snorm` | an image with its format: `layout(rgba32f, binding = n) uniform image2D Name;` (`iimage2D`, `uimage2D` for integers, `image3D`, `image2DArray`), with `writeonly` where no function reads it. A texel is read with `imageLoad` and written with `imageStore` | `texture2d<float, access::write> Name [[texture(n)]]`, and `access::read_write` for a texture of one number. A texel is read with `read` and written with `write` |

Before those versions the types are an error that names the version (CS2X1054): HLSL before 5.0, GLSL before 4.30 (for a texture that is written: before 4.20) and GLSL ES before 3.10. Every version of the Metal Shading Language has the buffers.

**The slots.** `[Slot(n)]` is the number the program binds by, and a field without it takes the lowest free one. What shares its numbers differs between the graphics APIs, so the same shader has other slots for each, and the metadata says them:

| Graphics API | A buffer that is read | A buffer that is written | A texture that is written |
|---|---|---|---|
| Direct3D | a register of the textures (`t`), counted with them | a register of what is written (`u`) | a register of what is written (`u`), counted with the buffers that are written |
| OpenGL | a binding point of the shader storage blocks, which are counted by themselves | the same binding points | an image unit, which are counted by themselves |
| Metal | an index of the buffers, counted with the constant buffers | the same indexes | an index of the textures, counted with them |
| Vulkan, from HLSL and from GLSL | a binding of set 0 behind the samplers: first the buffers that are read, in the order of their slots, then those that are written, then the textures that are written | | |

In Direct3D 11 what a pixel function writes shares its slots with the colors the function returns, which have the first ones: with one color the first written buffer or texture has slot 1. Direct3D 12 counts them apart, from 0. For Vulkan the slots of the metadata are counted as Direct3D 12 counts them, and the bindings are what a program goes by.

**Where an element lies** is in the metadata (`ShaderBufferInfo`: `Stride`, how far one element is from the next, and `Fields`, each value of an element with its offset in the element; an element that is one value is one field without a name). It differs between the APIs, and a program fills a buffer by those offsets:

- Direct3D packs an element: a value starts at a multiple of the size of its numbers (4 bytes; 8 for `double`, `long` and `ulong`) and takes those numbers and nothing else, so a `Float3` is 12 bytes and the `float` behind it follows at once. A matrix is its columns one after the other, without anything between them. This is neither the layout of a constant buffer nor `std430`.
- Vulkan and OpenGL have the layout `std430`: the rules of `std140`, which the constant buffers have, but an array and a struct are not filled up to a multiple of 16 bytes. A `Float3` still starts at a multiple of 16 bytes, an element of an array of `float` takes 4 bytes, and a matrix lies as an array of its columns (8 bytes for a column of two numbers, 16 for one of three or four).
- Metal has the layout of a struct of the language, as its constant buffers have, and one element takes its size filled up to what its largest member needs.

The struct `Particle` of `Tests/Shaders/Buffers` is 248 bytes an element for Direct3D, 336 for Vulkan and OpenGL, and 352 for Metal.

**What a graphics API does not promise every device is refused when the shader is written**, with an error that says why (CS2X8001 for HLSL, CS2X9001 for GLSL, CS2X9501 for Metal). No `--target-extension` turns one of these on yet:

| Graphics API | A vertex function | A pixel function |
|---|---|---|
| Direct3D 11 (what `hlsl-5.0` is built for without `--target`) | reads buffers; writes nothing (that came with Direct3D 11.1) | reads buffers; writes buffers and textures at the slots 0 to 7, which its colors share |
| Direct3D 12 (`--target d3d-12`, and what `hlsl-5.1` and later are built for) | reads and writes | reads and writes, 64 slots |
| Vulkan, from HLSL and from GLSL | reads buffers; writing needs the feature `vertexPipelineStoresAndAtomics` of a device: only with `--target-extension vulkan-vertex-stores` | reads buffers; writing needs the feature `fragmentStoresAndAtomics`: only with `--target-extension vulkan-fragment-stores` |
| OpenGL (buffers from 4.3 on, written textures from 4.2 on) | OpenGL promises a vertex function none (`GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS` and `GL_MAX_VERTEX_IMAGE_UNIFORMS` may be 0): only with `--target-extension opengl-vertex-storage` | 8 buffers and 8 written textures, at the slots 0 to 7 |
| OpenGL ES 3.1 and later | none | none: OpenGL ES promises them to a compute function alone |
| Metal | reads buffers; writes nothing (a vertex function that returns a position writes nothing) | reads buffers; writes buffers and textures from MSL 1.2 on |

So a buffer that is read works in a pixel function of every API but OpenGL ES, and in a vertex function of Direct3D, Vulkan and Metal. Writing works in a pixel function of Direct3D, OpenGL and Metal, and in a vertex function of Direct3D 12. A compute function reads and writes both in every API that has compute functions ("Compute functions").

**Reading a texture that is written.** Direct3D, OpenGL ES and Metal read a texel of such a texture on every device only where the texel is one number of 32 bits (`RWTexture2D<float>`, `<int>`, `<uint>`). A texture of four numbers is written alone there, and reading a texel of it is refused; a shader reads those texels from a `Texture2D` of the same texture. OpenGL reads every format. The metadata says what a shader does with a texture (`ShaderTextureInfo.Access`: `Read`, `Write` or `ReadWrite`) and its `Format`, so a program makes and binds the texture to fit.

**What was tried.** Where each value of an element lies, and each slot, is compared in the tests with what fxc and dxc list, with the SPIR-V dxc and glslc write (which `spirv-val` checks), and with what the OpenGL driver reports for the linked program. On a Mac every value is compared with what Metal reports, a shader that reads four buffers is drawn with and the color it computes from them compared (`DrawBuffers` of `Tests/Shaders/Draw`, in every version of the language, on an Apple M6), and the shader that writes a buffer and six textures is drawn with under the checks of Metal, though what it wrote is not read back. On a Direct3D, Vulkan, OpenGL and OpenGL ES device the buffers and the textures that are written were run with by a compute function, whose results are read back ("Compute functions"). No vertex and no pixel function with a buffer or a written texture was drawn with on such a device so far: the programs of the tests that draw bind none.

### Compute functions

A compute function is a function of a shader that draws nothing: it runs as many threads as a program asks for, and each thread reads and writes buffers of elements and textures. It is a stage of every shader target.

```csharp
[ShaderEmit]
public class Blur : Shader
{
    public Float2 TexelSize;
    public Texture2D Source;
    public SamplerState Linear;
    public RWTexture2D<Float4> Target;

    [Compute(8, 8, 1)]
    public void Main([DispatchThreadId] UInt3 thread)
    {
        Float2 uv = ((Float2)thread.XY + new Float2(0.5f)) * TexelSize;
        Target[thread.XY] = Source.SampleLevel(Linear, uv, 0f);
    }
}
```

- **`[Compute(x, y, z)]` marks the compute function and says the threads of a group in each direction.** The threads run in groups, and a program says how many groups run in each direction: 100 by 50 groups of 8 by 8 threads are 800 by 400 threads. Each number is 1 at least, x and y 1024 at most, z 64 at most, and the three together 1024 threads at most, which is what Direct3D takes. The names are those of HLSL.
- **A shader with a compute function has that function and no vertex or pixel function**, and a class has one compute function. A program that needs both writes two classes; they may derive from one class with what they share. An override of a compute function may leave the attributes to the method it overrides.
- **The function returns nothing, and each parameter is one of the numbers a thread is told**, named by its attribute. A function takes those it needs, in any order:

| Parameter | What it is | HLSL | GLSL | Metal Shading Language |
|---|---|---|---|---|
| `[DispatchThreadId] UInt3` | the thread among all that run | `SV_DispatchThreadID` | `gl_GlobalInvocationID` | `[[thread_position_in_grid]]` |
| `[GroupThreadId] UInt3` | the thread in its group | `SV_GroupThreadID` | `gl_LocalInvocationID` | `[[thread_position_in_threadgroup]]` |
| `[GroupId] UInt3` | the group | `SV_GroupID` | `gl_WorkGroupID` | `[[threadgroup_position_in_grid]]` |
| `[GroupIndex] uint` | the thread in its group as one number: `z * sizeX * sizeY + y * sizeX + x` | `SV_GroupIndex` | `gl_LocalInvocationIndex` | `[[thread_index_in_threadgroup]]` |

- **It reads and writes what a shader has**: constants, constant buffers, textures and samplers, buffers of elements and textures that are written ("Buffers of elements and textures a shader writes"). A texture is read with `SampleLevel` or `Load`. What only a pixel function has is an error of the build here: `Discard` and `Clip` (CS2X9001, CS2X9501; for HLSL what the compiler says, CS2X8003), and `Ddx` and `Ddy`, which every compiler refuses. `Sample` is refused by fxc, and by dxc before HLSL 6.6; GLSL and the Metal Shading Language read the first level with it.
- **What is written**: HLSL has the function with `[numthreads(8, 8, 1)]` in `<Class>.hlsl`, compiled as `cs_5_0` and later. GLSL has `<Class>.comp` with `layout(local_size_x = 8, local_size_y = 8, local_size_z = 1) in;` and a `main` that hands the function its numbers. The Metal Shading Language has `<Class>.comp.metal` with `kernel void compute_main(...)`; it has no word for the threads of a group, which a program names when it runs the groups.
- **The file of the shader has one stage, `Compute`**, with the threads of a group (`ShaderStageInfo.GroupSizeX`, `GroupSizeY`, `GroupSizeZ`), its entry point and its program. A program for Metal takes the threads of a group from there (`dispatchThreadgroups:threadsPerThreadgroup:`).

**Which builds have compute functions.** A version or an API without them is an error that names it (CS2X1054):

| Graphics API | Compute functions | With |
|---|---|---|
| Direct3D 11 and 12 | yes | HLSL 5.0 and later (`fxc` up to 5.1, `dxc` from 6.0 on) |
| Direct3D 8 to 10.1 | no: their versions of HLSL end before 5.0 | |
| Vulkan 1.0 and later | yes | HLSL 6.0 and later with `dxc`; GLSL 4.30 and later and GLSL ES 3.10 and later with `glslc` |
| OpenGL 4.3 and later | yes | GLSL 4.30 and later |
| OpenGL ES 3.1 and later | yes | GLSL ES 3.10 and later |
| Metal, every version | yes | every version of the Metal Shading Language; a function that reads a texel of a texture it writes from MSL 1.2 on |

**What a graphics API does not promise every device is refused when the shader is written** (CS2X8001 for HLSL, CS2X9001 for GLSL), as for the other functions. No `--target-extension` turns one of these on yet:

| Graphics API | The threads of a group | Buffers of elements and written textures in one function |
|---|---|---|
| Direct3D 11 | 1024 | 8 slots of what is written (`u0` to `u7`); buffers that are read with the textures |
| Direct3D 12 | 1024 | 64 slots of what is written |
| Vulkan, from HLSL and from GLSL | 128 (`maxComputeWorkGroupInvocations`) | 4 buffers of elements and 4 written textures (`maxPerStageDescriptorStorageBuffers`, `maxPerStageDescriptorStorageImages`) |
| OpenGL | 1024 | 8 of each, at the slots 0 to 7 |
| OpenGL ES | 128 | 4 of each, at the slots 0 to 3 |
| Metal | what the device runs in a group of the function (`maxTotalThreadsPerThreadgroup`, which a program reads from its pipeline) | 31 buffers and 128 textures, which the constant buffers and the textures share |

Reading a texel of a written texture is as for the other functions: for Direct3D, OpenGL ES and Metal one number of 32 bits alone.

**What was tried.** Every compiler compiles the compute functions of the tests (`Tests/Shaders/Compute`: fxc for HLSL 5.0 and 5.1, dxc for 6.0 and later for Direct3D and for Vulkan, glslang and the OpenGL driver for every version of GLSL and GLSL ES that has them, glslc, and Apple's compiler for every version of the Metal Shading Language), and the threads of a group, the bindings and the formats of the written textures are compared with what fxc and dxc list, with the SPIR-V, and with what the driver and Metal report. **A compute function was run on a device of every API** (`Tests/Shaders/ComputeRun`): 32 threads in four groups read a constant buffer, loose constants, a buffer of elements and a texture and write two buffers and three textures, and every value that is read back is compared with what the test computes from the C# of the shader. It ran on an NVIDIA GeForce RTX 3060 with Direct3D 11 (the programs of both fxc) and Direct3D 12 (fxc and dxc), Vulkan 1.0 to 1.4 (from HLSL and from GLSL and GLSL ES, with the validation layer on), OpenGL 4.3 to 4.6 and OpenGL ES 3.1 and 3.2, and on an Apple M6 with every version of the Metal Shading Language from 1.2 on, under the checks of Metal. On the Mac a compute function also wrote a texture of three dimensions and an array of textures; on the other devices only textures of two dimensions were written.

### Geometry functions

A geometry function runs between the vertex function and the pixel function of its shader, once for each primitive that is drawn: it reads the vertices of that primitive as the vertex function returned them, and appends the vertices of the primitives that are drawn in its place, none included. It is a stage of the targets `hlsl` and `glsl`. Metal has no such stage.

```csharp
[VertexOutPixelIn]
public struct Moved
{
    [Position] public Float4 Position;
    [Color] public Float4 Color;
}

[ShaderEmit]
public class Outline : Shader
{
    public Float4x4 WorldViewProjection;

    [Vertex]
    public Moved Vertex(Corner input)
    {
        Moved output;
        output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
        output.Color = input.Color;
        return output;
    }

    // The three sides of each triangle, as one strip of lines.
    [Geometry(MaxVertexCount = 4)]
    public void Geometry([ArrayLength(3)] Moved[] input, LineStream<Moved> output)
    {
        output.Append(input[0]);
        output.Append(input[1]);
        output.Append(input[2]);
        output.Append(input[0]);
        output.RestartStrip();
    }

    [Pixel]
    public Float4 Pixel(Moved input)
    {
        return input.Color;
    }
}
```

- **`[Geometry(MaxVertexCount = n)]` marks the geometry function and says the most vertices one run of it appends**, 1 to 1024. What a run appends beyond it is not drawn: Direct3D drops it, and OpenGL says it may have no effect. The names are those of HLSL. A class has one geometry function, and a shader with one has a vertex function too; an override may leave the attributes to the method it overrides.
- **The function returns nothing and takes two or three parameters**, in any order:

| Parameter | What it is | HLSL | GLSL |
|---|---|---|---|
| `[ArrayLength(n)] T[]` | the vertices of the primitive, where `T` is the struct the vertex function returns | `triangle T input[3]` | `gl_in[i].gl_Position` and an array for each other value (`in vec4 io_COLOR0[];`), which `main` makes the array of |
| `PointStream<T>`, `LineStream<T>` or `TriangleStream<T>` | what the function appends to, where `T` is a struct marked `[VertexOutPixelIn]`: what the pixel function reads | `inout TriangleStream<T> output` | no parameter: `layout(triangle_strip, max_vertices = n) out;` |
| `[PrimitiveId] uint` (optional) | the number of the primitive among those that are drawn, from 0 | `SV_PrimitiveID` | `gl_PrimitiveIDIn` |

- **The length of the array says the primitive the function reads**, as HLSL says it:

| `[ArrayLength]` | The primitive | HLSL | GLSL | A program draws |
|---|---|---|---|---|
| 1 | a point | `point` | `points` | points |
| 2 | a line | `line` | `lines` | lines or a strip of lines |
| 3 | a triangle | `triangle` | `triangles` | triangles or a strip of triangles |
| 4 | a line with the two points beside it | `lineadj` | `lines_adjacency` | lines with adjacency |
| 6 | a triangle with the three points beside it | `triangleadj` | `triangles_adjacency` | triangles with adjacency |

- **The stream says what is drawn**: `PointStream<T>` points, `LineStream<T>` strips of lines, `TriangleStream<T>` strips of triangles. `Append(vertex)` appends a vertex to the strip, and `RestartStrip()` ends the strip, so that the next vertex begins a new one; three triangles that share nothing are three vertices and `RestartStrip()`, three times. A stream is the parameter of the geometry function and nothing else: it is not handed to another function, kept in a local or a field, or returned.
- **What it appends need not be what it reads.** The struct of the stream is what the pixel function reads, so each value the pixel function reads is one of that struct, with the same type, and it may be another struct than the vertex function returns. The array is always one of the struct the vertex function returns.
- **It reads what a shader has**: constants, constant buffers, textures (with `SampleLevel` or `Load`) and samplers, and it calls the functions of the shader. A buffer of elements and a texture that is written are in it what they are in a vertex function ("Buffers of elements and textures a shader writes").
- **What is written**: HLSL has the function with `[maxvertexcount(n)]` in `<Class>.hlsl`, compiled as `gs_4_0` and later. GLSL has a source of its own, `<Class>.geom`, with the two `layout` lines and a `main` that makes the array of the vertices and calls the function; `Append(v)` is a call of a function of that source, `cs2x_append`, which sets what the stage writes and calls `EmitVertex()`, and `RestartStrip()` is `EndPrimitive()`. The vertex stage writes its values under the names it always has (`io_COLOR0`), and what the geometry stage writes has names of its own (`go_COLOR0`), which the pixel stage of such a shader reads.
- **The file of the shader has three stages, the geometry function between the two others**, with its entry point and its program, the primitive it reads (`ShaderStageInfo.InputPrimitive`), what it writes (`OutputPrimitive`: `Points`, `LineStrip` or `TriangleStrip`) and the most vertices of a run (`MaxVertices`). A program draws with the primitives the function reads, which it takes from there.

**Which builds have geometry functions.** A version or an API without them is an error that names it (CS2X1054), and a build for Metal one of the C# compiler, since the Metal core library has neither the attribute nor the streams (a source for all three languages has them inside `#if !CS2X_METAL`):

| Graphics API | Geometry functions | With |
|---|---|---|
| Direct3D 10, 10.1, 11 and 12 | yes | HLSL 4.0 and later (`fxc` up to 5.1, `dxc` from 6.0 on) |
| Direct3D 8 and 9 | no: their versions of HLSL end before 4.0 | |
| Vulkan 1.0 and later | on a device with the feature `geometryShader`: only with `--target-extension vulkan-geometry` | HLSL 6.0 and later with `dxc`; GLSL 4.20 and later and GLSL ES 3.10 and later with `glslc` |
| OpenGL 3.2 and later | yes | GLSL 1.50 and later |
| OpenGL ES 3.2 | yes | GLSL ES 3.20 |
| OpenGL ES 3.1 | by the extension `GL_EXT_geometry_shader`: only with `--target-extension gles-geometry` | GLSL ES 3.10 |
| OpenGL before 3.2, OpenGL ES 2.0 and 3.0 | no | |
| Metal | no: Metal has no geometry stage, and nothing emulates one | |

**What a graphics API does not promise every device is refused when the shader is written** (CS2X8001 for HLSL, CS2X9001 for GLSL). No `--target-extension` turns one of these on yet:

| Graphics API | One run appends | In a geometry function |
|---|---|---|
| Direct3D 10 to 12 | 1024 numbers: the vertices times the numbers of one | Direct3D 11: no buffer and no texture that is written (Direct3D 12 has both) |
| Vulkan, from HLSL and from GLSL | 256 vertices and 1024 numbers (`maxGeometryOutputVertices`, `maxGeometryTotalOutputComponents`) | buffers that are read; one that is written only with `--target-extension vulkan-vertex-stores` (`vertexPipelineStoresAndAtomics`). From GLSL also not the size of a point (`shaderTessellationAndGeometryPointSize`) |
| OpenGL | 256 vertices and 1024 numbers | a buffer of elements and a texture that is written only with `--target-extension opengl-vertex-storage` |
| OpenGL ES | 256 vertices and 1024 numbers | no buffer of elements, no texture that is written, and not the size of a point (`GL_EXT_geometry_point_size`) |

**Not built yet**, each for a later step: a geometry function that runs several times for one primitive (`[instance(n)]`, `invocations`), one that says the layer or the viewport a primitive is drawn to, more than one stream, and a stream that is handed to another function.

**What was tried.** Every compiler compiles the geometry functions of the tests (`Tests/Shaders/Geometry`, one for each primitive that is read and each kind of stream: fxc for HLSL 4.0 to 5.1, dxc for 6.0 and later for Direct3D and for Vulkan, glslang and the OpenGL driver for every version of GLSL and GLSL ES that has them, and glslc), and the primitives and the most vertices of the metadata are compared with what fxc lists and with the SPIR-V of both languages, which `spirv-val` checks. **A geometry function was drawn with on a device of every API that has one** (`Tests/Shaders/GeometryDraw`): the vertex function leaves the triangle beside the target, the geometry function moves it back by a constant of a constant buffer and appends a color and two more numbers, one of them the number of the primitive, and the pixel that is read back is the color the test computes from the C# of the shader. It drew on an NVIDIA GeForce RTX 3060 with Direct3D 10, 10.1, 11 (the programs of both fxc) and 12 (fxc and dxc), Vulkan 1.0 to 1.4 (from HLSL and from GLSL and GLSL ES, with the validation layer on), OpenGL 3.2 to 4.6 and OpenGL ES 3.2 (GLSL ES 3.20, and GLSL ES 3.10 with its extension); every row was also tried with a changed scene, where it read another color. Only triangles were drawn there: the functions that read points, lines and primitives with adjacency are compiled and not drawn with. No OpenGL ES 3.1 context was at hand: the driver gave one of OpenGL ES 3.2 for it.

### Hull and domain functions

A shader tessellates with three functions that run between its vertex function and its pixel function. What a program draws is patches, each a number of control points. The **hull function** runs once for each control point of a patch and returns it, the **patch constant function** runs once for a patch and returns the tessellation factors, which say into how many parts the patch is divided, and the **domain function** runs once for each vertex the patch is divided into and returns that vertex, as a vertex function does. They are stages of the targets `hlsl` and `glsl`. Metal has the domain function alone ("A domain function of Metal", below).

```csharp
// A control point as the vertex function returns it.
[VertexOutPixelIn]
public struct Control
{
    [Position] public Float4 Position;
    [Color] public Float4 Color;
}

// What is one for the whole patch: the factors, and what else the domain function is to know.
[PatchConstant]
public struct TriangleFactors
{
    [TessFactor, ArrayLength(3)] public float[] Edges;
    [InsideTessFactor] public float Inside;
    [TexCoord(3)] public float Fade;
}

[ShaderEmit]
public class Triangles : Shader
{
    public Scene Frame;

    [Vertex]
    public Control Vertex(Corner input)
    {
        Control output;
        output.Position = new Float4(input.Position, 1f);
        output.Color = input.Color;
        return output;
    }

    [PatchConstant]
    public TriangleFactors PatchConstant([ArrayLength(3)] Control[] patch, [PrimitiveId] uint primitive)
    {
        TriangleFactors factors;
        factors.Edges = new float[3];
        factors.Edges[0] = Frame.Level;
        factors.Edges[1] = Frame.Level;
        factors.Edges[2] = Frame.Level;
        factors.Inside = Frame.Inner;
        factors.Fade = (float)primitive * 0.5f;
        return factors;
    }

    [Hull(Partitioning = Partitioning.FractionalOdd, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
    public Control Hull([ArrayLength(3)] Control[] patch, [OutputControlPointId] uint index)
    {
        return patch[index];
    }

    [Domain(PatchDomain.Triangle)]
    public Shaded Domain(TriangleFactors factors, [DomainLocation] Float3 location, [ArrayLength(3)] Control[] patch)
    {
        Shaded output;
        Float4 position = patch[0].Position * location.X + patch[1].Position * location.Y + patch[2].Position * location.Z;
        output.Position = Mul(position, Frame.ViewProjection);
        output.Color = patch[0].Color * location.X + patch[1].Color * location.Y + patch[2].Color * location.Z;
        output.Fade = factors.Fade;
        return output;
    }

    [Pixel]
    public Float4 Pixel(Shaded input)
    {
        return input.Color * input.Fade;
    }
}
```

The names are those of HLSL. A shader that tessellates has the three functions together, each once, and a vertex function; it has no compute function. An override may leave the attributes to the method it overrides.

- **`[Hull(Partitioning = ..., OutputTopology = ..., OutputControlPoints = n)]` marks the hull function, and says all three.** The function returns one control point, a struct marked `[VertexOutPixelIn]`, which need not be the struct it reads: a patch may leave the hull function with other control points, and with another number of them (`OutputControlPoints`, 1 to 32), than it had. Its parameters, in any order:

| Parameter | What it is | HLSL | GLSL |
|---|---|---|---|
| `[ArrayLength(n)] T[]` | the control points of the patch as the vertex function returned them, where `T` is the struct the vertex function returns and `n`, 1 to 32, how many a patch has | `InputPatch<T, n> patch` | `gl_in[i].gl_Position` and an array for each other value (`in vec4 io_COLOR0[];`), which `main` makes the array of |
| `[OutputControlPointId] uint` (optional) | which control point the run returns, from 0 | `SV_OutputControlPointID` | `gl_InvocationID` |
| `[PrimitiveId] uint` (optional) | the number of the patch among those that are drawn, from 0 | `SV_PrimitiveID` | `gl_PrimitiveID` |

- **`Partitioning` says how an edge is divided**: `Integer` into a whole number of equal parts, `FractionalEven` and `FractionalOdd` into an even or an odd number of parts of which two grow as the factor does, so that the division changes without a jump, and `Pow2` into a power of two, which Direct3D alone has (a build for Vulkan, OpenGL or OpenGL ES refuses it).
- **`OutputTopology` says what a patch is tessellated into**: `TriangleCW` or `TriangleCCW` for a triangle and a quad, `Line` for an isoline, and `Point` for any of the three, which draws the vertices as points.
- **`[PatchConstant]` marks the patch constant function**, which returns a struct marked `[PatchConstant]`, and takes the control points the hull function takes (the same array, optional) and optionally `[PrimitiveId] uint`.
- **A struct marked `[PatchConstant]` is what is one for the whole patch.** It has the tessellation factors, by the shape of the patch, and any number of other fields, each a number or a vector with a semantic of its own (`[TexCoord(3)]`, `[Color(1)]`, `[Semantic("NAME")]`), which the domain function reads:

| The patch | `[TessFactor]` | `[InsideTessFactor]` | What is tessellated |
|---|---|---|---|
| `PatchDomain.Triangle` | `[ArrayLength(3)] float[]`: the edges where the first, the second and the third weight of the location is 0 | `float` | the triangle |
| `PatchDomain.Quad` | `[ArrayLength(4)] float[]`: the edges where the first number of the location is 0, where the second is 0, where the first is 1 and where the second is 1 | `[ArrayLength(2)] float[]`: along the first and along the second number | the quad |
| `PatchDomain.Isoline` | `[ArrayLength(2)] float[]`: how many lines, and the parts of each | none | lines across the quad |

  A factor of 0 or less, or one that is no number, drops the patch: nothing of it is drawn. A graphics API takes factors up to 64.
- **`[Domain(PatchDomain.X)]` marks the domain function and says the shape of the patch.** It returns the vertex, a struct marked `[VertexOutPixelIn]`, which is what the pixel function reads (or a geometry function between the two). Its parameters, in any order, each optional:

| Parameter | What it is | HLSL | GLSL |
|---|---|---|---|
| `[DomainLocation] Float3` (a triangle) or `Float2` (a quad, an isoline) | where in the patch the vertex is: in a triangle the weights of the three corners, which add up to 1; in a quad and an isoline two numbers from 0 to 1 | `SV_DomainLocation` | `gl_TessCoord`, or `gl_TessCoord.xy` |
| `[ArrayLength(n)] T[]` | the control points as the hull function returned them: `T` is the struct it returns and `n` its `OutputControlPoints` | `const OutputPatch<T, n> patch` | an array for each value (`in vec4 ho_COLOR0[];`) |
| a struct marked `[PatchConstant]` | what the patch constant function returned | the struct, with `SV_TessFactor` and `SV_InsideTessFactor` | `gl_TessLevelOuter`, `gl_TessLevelInner` and a `patch in` variable for each other field |
| `[PrimitiveId] uint` | the number of the patch | `SV_PrimitiveID` | `gl_PrimitiveID` |

- **The functions are held together when the shader is written** (CS2X8001, CS2X9001): the hull and the patch constant function read the same patch, of the struct the vertex function returns; the domain function reads the control points the hull function returns, as many as it says, and the struct the patch constant function returns; that struct has the factors of the shape the domain function names; the topology goes with the shape; a geometry function behind the domain function reads the primitive the patch is tessellated into; and each value the pixel function reads is one the domain function returns (or the geometry function appends), with the same type.
- **Which way the triangles turn is the same on every graphics API.** With `TriangleCW` the triangles of a patch turn as its control points do, where the domain function places a vertex by its weights (`patch[0] * location.X + patch[1] * location.Y + patch[2] * location.Z` in a triangle; in a quad corner 0 at the location (0, 0), corner 1 at (1, 0), corner 2 at (1, 1) and corner 3 at (0, 1)); with `TriangleCCW` they turn the other way. So a patch whose control points turn clockwise on the screen is triangles that turn clockwise with `TriangleCW`, on Direct3D, Vulkan, OpenGL and OpenGL ES alike. The APIs do not use the word alike, so a build writes the word of its API: `triangle_cw` for Direct3D and, with dxc, for Vulkan, `cw` in GLSL for Vulkan, and `ccw` in GLSL for OpenGL and OpenGL ES, whose `cw` is the turn Direct3D calls counterclockwise. (For Vulkan that holds with the origin of the domain a pipeline has by itself, the upper left one.) The metadata says what the C# says (`ShaderStageInfo.Clockwise`).
- **What is written.** HLSL has the three functions in `<Class>.hlsl`: the hull function with `[domain]`, `[partitioning]`, `[outputtopology]`, `[outputcontrolpoints]` and `[patchconstantfunc]`, compiled as `hs_5_0` and later, and the domain function with `[domain]`, compiled as `ds_5_0` and later. The domain function of the HLSL always declares the control points and the factors, also where the C# function takes neither: fxc refuses a domain function without the factors, and dxc gives the values of a patch other locations for Vulkan when only one of the two programs names them. GLSL has two sources: `<Class>.tesc` with `layout(vertices = n) out;`, the hull and the patch constant function, and a `main` that runs the hull function for its control point (`gl_InvocationID`) and, in the run of control point 0, the patch constant function, whose factors it writes to `gl_TessLevelOuter` and `gl_TessLevelInner`; and `<Class>.tese` with the layout of the patch (`layout(triangles, fractional_odd_spacing, ccw) in;`, with `point_mode` for points) and a `main` that puts the patch together and calls the domain function. The vertex stage writes its values under the names it always has (`io_COLOR0`), the hull stage writes the control points as `ho_COLOR0` and what is one for the patch as `patch out po_TEXCOORD3`, and the domain stage writes `do_COLOR0`, which the pixel stage of such a shader reads.
- **The file of the shader has four stages** (five with a geometry function), each with its entry point and its program. The hull stage says the control points of a patch it reads and returns (`InputControlPoints`, `OutputControlPoints`), the shape (`PatchDomain`), the division (`Partitioning`), what the patch becomes (`OutputPrimitive`: `Triangles`, `Lines` or `Points`) and the turn (`Clockwise`); the domain stage the shape and the control points it reads. A program draws patches of `InputControlPoints` control points, which it takes from there: `D3D11_PRIMITIVE_TOPOLOGY_n_CONTROL_POINT_PATCHLIST`, `patchControlPoints` of a Vulkan pipeline with `VK_PRIMITIVE_TOPOLOGY_PATCH_LIST`, or `glPatchParameteri(GL_PATCH_VERTICES, n)` with `GL_PATCHES`.

**A domain function of Metal.** Metal has no hull stage: a program computes the factors of each patch itself (in a compute function, where it wants the graphics hardware to) and gives them to Metal in a buffer, and the domain function, which Metal calls a post-tessellation vertex function, stands in place of the vertex function of the pipeline. So for the target `metal` a shader has `[Domain]` alone, from MSL 1.2 on, and the Metal core library has no `[Hull]`, no `[PatchConstant]`, no `Partitioning` and no `OutputTopology`: a shader that names one is refused by the C# compiler, and a source for all three languages has them inside `#if !CS2X_METAL`.

```csharp
[ShaderEmit]
public class Triangles : Shader
{
    public Scene Frame;

    [Domain(PatchDomain.Triangle)]
    public Shaded Domain([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch, [PrimitiveId] uint primitive)
    {
        Shaded output;
        Float3 position = patch[0].Position * location.X + patch[1].Position * location.Y + patch[2].Position * location.Z;
        output.Position = Mul(new Float4(position, 1f), Frame.ViewProjection);
        output.Color = patch[0].Color * location.X + patch[1].Color * location.Y + patch[2].Color * location.Z;
        return output;
    }

    [Pixel]
    public Float4 Pixel(Shaded input)
    {
        return input.Color;
    }
}
```

- **The control points are what Metal reads from the vertex buffers of the program**: the array is one of a struct marked `[VertexIn]`, and its length, 1 to 32, is how many a patch has. The shape is `PatchDomain.Triangle` or `PatchDomain.Quad`; Metal has no isolines. The other parameters are `[DomainLocation]` (a `Float3` in a triangle, a `Float2` in a quad) and optionally `[PrimitiveId] uint`. A shader with a domain function has no vertex function.
- **What is written**: `<Class>.domain.metal`, with the function Metal calls, `domain_main`, marked `[[patch(triangle, 3)]]`; it reads the control points as `patch_control_point<domain_point>`, where each value of a control point has the `[[attribute(n)]]` the metadata lists it with, the location as `[[position_in_patch]]` and the number of the patch as `[[patch_id]]`.
- **The file of the shader has a domain stage and no vertex stage.** `VertexInputs` of the metadata are the values of one control point, and the stage says the shape and the control points of a patch (`PatchDomain`, `InputControlPoints`). A program makes the pipeline with the domain function as its vertex function and a vertex descriptor whose layouts step by control point (`MTLVertexStepFunctionPerPatchControlPoint`), gives Metal the factors (`setTessellationFactorBuffer`: `MTLTriangleTessellationFactorsHalf` or `MTLQuadTessellationFactorsHalf`) and draws with `drawPatches`. How an edge is divided and which way the triangles turn are settings of the pipeline there, not of the shader.
- **The word of Metal for the turn is the one of OpenGL**: with `MTLWindingCounterClockwise` the triangles of a patch turn as its control points do where the domain function places a vertex by its weights, which is what `OutputTopology.TriangleCW` is on the other targets, and with `MTLWindingClockwise`, which a pipeline has when a program says nothing, they turn the other way.

**Which builds tessellate.** A version or an API that does not is an error that names it (CS2X1054):

| Graphics API | Hull and domain functions | With |
|---|---|---|
| Direct3D 11 and 12 | yes | HLSL 5.0 and later (`fxc` up to 5.1, `dxc` from 6.0 on) |
| Direct3D 8 to 10.1 | no: their versions of HLSL end before 5.0 | |
| Vulkan 1.0 and later | on a device with the feature `tessellationShader`: only with `--target-extension vulkan-tessellation` | HLSL 6.0 and later with `dxc`; GLSL 4.20 and later and GLSL ES 3.10 and later with `glslc` |
| OpenGL 4.0 and later | yes | GLSL 4.00 and later |
| OpenGL ES 3.2 | yes | GLSL ES 3.20 |
| OpenGL ES 3.1 | by the extension `GL_EXT_tessellation_shader`: only with `--target-extension gles-tessellation` | GLSL ES 3.10 |
| OpenGL before 4.0, OpenGL ES 2.0 and 3.0 | no | |
| Metal 1.2 and later | the domain function alone | MSL 1.2 and later |

**What a graphics API does not promise every device is refused when the shader is written** (CS2X8001 for HLSL, CS2X9001 for GLSL). No `--target-extension` turns one of these on yet:

| Graphics API | In a hull or a domain function |
|---|---|
| Direct3D 11 | no buffer and no texture that is written (Direct3D 12 has both) |
| Vulkan, from HLSL and from GLSL | buffers that are read; one that is written only with `--target-extension vulkan-vertex-stores` (`vertexPipelineStoresAndAtomics`). From GLSL also not the size of a point (`PSIZE`) in what a hull or a domain function reads or returns (`shaderTessellationAndGeometryPointSize`) |
| OpenGL | a buffer of elements and a texture that is written only with `--target-extension opengl-vertex-storage` |
| OpenGL ES | no buffer of elements, no texture that is written, and not the size of a point in what a hull or a domain function reads or returns (`GL_EXT_tessellation_point_size`) |

**Not built yet**, each for a later step: the most a factor can be (`[maxtessfactor]`), a patch constant function that reads the control points the hull function returned (`OutputPatch` there), a hull function that writes the control points of other runs, and for Metal a value that is one for a patch. How many numbers a control point and a patch carry is not counted against what an API promises either: Direct3D takes 32 values for each, and a device of Vulkan or OpenGL ES may take fewer numbers than those add up to.

**What was tried.** Every compiler compiles the shaders of the tests (`Tests/Shaders/Tessellation`: a triangle, a quad, isolines and points, a patch that leaves the hull function with more control points than it had, an override, and a geometry function behind the domain function): fxc for HLSL 5.0 and 5.1, dxc for 6.0 and later for Direct3D and for Vulkan, glslang and the OpenGL driver for every version of GLSL and GLSL ES that tessellates, glslc, and Apple's compiler for MSL 1.2 to 4.1. The control points, the shape, the division and the turn of the metadata are compared with what fxc lists and with the SPIR-V of both languages, which `spirv-val` checks. **A patch was drawn on a device of every API that tessellates** (`Tests/Shaders/TessellationDraw`): the patch lies beside the target, only the domain function moves its vertices there, the hull function, the patch constant function and the domain function each leave a number in the color, and the pixel function halves one number of the color on the back of a triangle, so the pixel that is read back shows that every function ran with its constants, that the factors reach the domain function under the index they were written with, and which way the triangles turn. A triangle of three control points with `TriangleCW` and with `TriangleCCW` and a quad of four were drawn beside the same triangle without tessellation, on an Nvidia RTX 3060: with Direct3D 11 (both fxc) and Direct3D 12 (fxc, and dxc for HLSL 6.0 and 6.6), with Vulkan 1.0 to 1.3 from HLSL and Vulkan 1.0 to 1.4 from GLSL 4.20 to 4.60 and GLSL ES 3.10 and 3.20, under the validation layer, with OpenGL 4.0 to 4.6, and with OpenGL ES 3.1 and 3.2. A domain function of Metal was drawn with on an Apple M6 (MSL 1.2 to 4.1) and on an AMD Radeon Pro 580X (MSL 1.2 to 4.0), a triangle with every division and a quad, each with both turns, under the checks of Metal. Isolines and points were compiled and not drawn, and no shader with a geometry function behind a domain function was drawn with.

### Mesh and amplification functions

A shader may make its vertices itself, in place of reading them from the vertex buffers of a program. A **mesh function** runs in groups of threads, as a compute function does, and one group writes a small mesh: some vertices and the primitives made of them, which the pixel function is then drawn with. An **amplification function** may run in front of it, also in groups of threads: it decides how many groups of the mesh function run and hands them a struct of values. They are stages of all three shader targets, for the newest graphics APIs alone ("Which builds have mesh functions", below). The names are those of HLSL; Vulkan calls the amplification function a task shader and Metal an object function.

```csharp
// What the amplification function hands the mesh function.
public struct Meshlets
{
    public Float4 Tint;
    public uint Count;
}

// A vertex as the mesh function writes it and the pixel function reads it.
[VertexOutPixelIn]
public struct MeshVertex
{
    [Position] public Float4 Position;
    [Color] public Float4 Color;
}

// What the mesh function writes once for a whole primitive.
[PerPrimitive]
public struct Flat
{
    [TexCoord(3)] public float Fade;
}

// What the pixel function reads: the values of a vertex, and those of the primitive by their semantics.
[VertexOutPixelIn]
public struct Seen
{
    [Position] public Float4 Position;
    [Color] public Float4 Color;
    [TexCoord(3)] public float Fade;
}

[ShaderEmit]
public class Meshes : Shader
{
    public Scene Frame;

    [Amplification(1, 1, 1)]
    public void Amplify([GroupId] UInt3 group, ref Meshlets meshlets)
    {
        meshlets.Tint = new Float4(1f, 0.5f, 0.25f, 1f);
        meshlets.Count = group.X + 1u;
        DispatchMesh(1u, 1u, 1u);
    }

    [Mesh(3, 1, 1)]
    public void Mesh([GroupIndex] uint index, in Meshlets meshlets,
        [ArrayLength(64)] MeshVertex[] vertices, [ArrayLength(126)] UInt3[] triangles, [ArrayLength(126)] Flat[] primitives)
    {
        SetMeshOutputCounts(3u, 1u);

        // Each of the three threads writes one vertex.
        MeshVertex vertex;
        vertex.Position = new Float4(index == 1u ? 3f : -1f, index == 2u ? 3f : -1f, 0.5f, 1f) + Frame.Shift;
        vertex.Color = meshlets.Tint;
        vertices[(int)index] = vertex;

        if (index == 0u)
        {
            triangles[0] = new UInt3(0u, 1u, 2u);
            Flat flat;
            flat.Fade = Frame.Level;
            primitives[0] = flat;
        }
    }

    [Pixel]
    public Float4 Pixel(Seen input)
    {
        return input.Color * input.Fade;
    }
}
```

A shader with a mesh function has a pixel function, optionally an amplification function, and no other stage: no vertex, hull, domain, geometry or compute function. An amplification function without a mesh function is an error. An override may leave the attributes to the method it overrides.

- **`[Mesh(x, y, z)]` marks the mesh function and `[Amplification(x, y, z)]` the amplification function, and the three numbers are the threads of a group in each direction**, as for `[Compute]`. A group has 128 threads at most, which is what every graphics API with mesh functions takes. Both functions return nothing.
- **The parameters of the mesh function** are known by their types, in any order:

| Parameter | What it is | HLSL | GLSL | MSL |
|---|---|---|---|---|
| `[ArrayLength(n)] V[]` | the vertices the group writes: `V` is a struct marked `[VertexOutPixelIn]` with a `[Position]`, and `n`, 1 to 256, the most one group writes | `out vertices V vertices[n]` | `gl_MeshVerticesEXT[i].gl_Position` and an array for each other value (`out vec4 mo_COLOR0[];`) | `metal::mesh<...>`, `set_vertex` |
| `[ArrayLength(n)] UInt3[]` or `UInt2[]` | the primitives: three numbers of vertices for a triangle, two for a line, and `n`, 1 to 256, the most one group writes | `out indices uint3 triangles[n]`, with `[outputtopology("triangle")]` or `"line"` | `gl_PrimitiveTriangleIndicesEXT[i]`, `gl_PrimitiveLineIndicesEXT[i]` | `set_index` |
| `[ArrayLength(n)] P[]` (optional) | what is one for a whole primitive: `P` is a struct marked `[PerPrimitive]`, and `n` is the length of the primitives | `out primitives P primitives[n]` | `perprimitiveEXT out float mp_TEXCOORD3[];` | `set_primitive` |
| `in T` (optional) | what the amplification function handed on: `T` is a struct of numbers, vectors, matrices, and arrays and structs of those | `in payload T name` | `taskPayloadSharedEXT T name;` | `const object_data T& name [[payload]]` |
| `[DispatchThreadId] UInt3`, `[GroupThreadId] UInt3`, `[GroupId] UInt3`, `[GroupIndex] uint` (each optional) | the numbers a thread is told, as in a compute function ("Compute functions") | `SV_DispatchThreadID` and the like | `gl_GlobalInvocationID` and the like | `[[thread_position_in_grid]]` and the like |

- **The arrays are only written, one whole element at a time, as a statement of its own**: `vertices[i] = vertex;`, `triangles[i] = new UInt3(a, b, c);`, `primitives[i] = flat;`. Nothing is read back from them, no field or number of an element is set alone, and the arrays are not handed to another function. Which thread writes which element is the shader's to decide; each element is written by one thread.
- **`SetMeshOutputCounts(vertices, primitives)` says how many of each the group writes**, and what a thread writes beyond that is not drawn. A mesh function calls it exactly once, as a statement of its own body: not inside an `if` or a loop, and not in a function it calls. Every thread of the group has to say the same numbers.
- **The length of the arrays is the most a group writes**, so the attribute names no such number, and **the type of the primitives says what is drawn**: `UInt3` triangles, `UInt2` lines.
- **A struct marked `[PerPrimitive]` is what a mesh function writes once for a primitive.** Each field is a number or a vector with a semantic of its own (`[TexCoord(3)]`, `[Color(1)]`, `[Semantic("NAME")]`), no position, and no semantic a vertex of the function has. The pixel function reads one struct marked `[VertexOutPixelIn]`, as always; a field of it whose semantic is one of the primitive is the value of the primitive, the same for every pixel of it.
- **The parameters of the amplification function** are a struct that is passed with `ref`, which is what it hands on (optional), and the four numbers a thread is told. The struct is one for the whole group: every thread writes into the same one, and the mesh function names the same struct with `in`. It is 16,384 bytes at most. Neither function hands the struct, or a part of it, to another function with `ref`, `out` or `in`.
- **`DispatchMesh(x, y, z)` says how many groups of the mesh function run**, in each direction, and hands the struct on. An amplification function calls it exactly once, as the last statement of its own body. Zero in a direction runs none. Without an amplification function the program says how many groups run, when it draws.
- **A mesh and an amplification function read constants, textures and buffers as a compute function does, and may write a buffer of elements and a texture**, also for Vulkan and for Metal, where a vertex function may not. No device has run one that writes (see "What was tried").
- **What is written.** HLSL has the functions in `<Class>.hlsl`, the mesh function with `[numthreads]` and `[outputtopology]`, compiled as `ms_6_5` and later, and the amplification function with `[numthreads]`, compiled as `as_6_5` and later; what it hands on is a `groupshared` global, which is the fourth argument of the `DispatchMesh` of HLSL. GLSL has `<Class>.mesh` and `<Class>.task`, each with `#extension GL_EXT_mesh_shader : require` and `layout(local_size_x = ...) in;`; the mesh stage says `layout(triangles, max_vertices = 64, max_primitives = 126) out;`, an element is written by a function of the stage (`cs2x_set_vertex`, `cs2x_set_primitive`), `SetMeshOutputCounts` is `SetMeshOutputsEXT` and `DispatchMesh` is `EmitMeshTasksEXT`. Metal has `<Class>.mesh.metal` with `mesh_main`, marked `[[mesh, max_total_threads_per_threadgroup(n)]]`, which writes through a `metal::mesh` of the vertices, the primitives and the topology, and `<Class>.object.metal` with `object_main`, marked `[[object, ...]]`, where `DispatchMesh` is `set_threadgroups_per_grid` of the `mesh_grid_properties` Metal gives the function. Metal counts the vertices by itself, so `SetMeshOutputCounts` is `set_primitive_count` there.
- **The HLSL of a build for Vulkan differs from the one for Direct3D in two places, and only in a shader with a `[PerPrimitive]` struct**: the fields of the primitive in what the pixel function reads have `[[vk::ext_decorate(5271)]]` (the decoration `PerPrimitiveEXT` of SPIR-V), and the pixel function `[[vk::ext_extension("SPV_EXT_mesh_shader")]]` and `[[vk::ext_capability(5283)]]`. dxc has no word of HLSL for them, and Vulkan does not take the module of the pixel stage without them.
- **The file of the shader has a mesh stage and a pixel stage, and an amplification stage where the shader has the function.** Each of the two says the threads of its group (`GroupSizeX`, `GroupSizeY`, `GroupSizeZ`), and the mesh stage what it writes (`OutputPrimitive`: `Triangles` or `Lines`) and the most of it (`MaxVertices`, `MaxPrimitives`). `MaxPayloadSize` of the metadata is the bytes of what the amplification function hands on, 0 without one; a struct lies as its language lays it out, so the number differs between the targets. `VertexOutputs` are the values of a vertex and, behind them, those of a primitive. There are no `VertexInputs`.

**What a program does to draw with one.** It draws no vertices: it says how many groups run.

| Graphics API | The device | The pipeline | The draw |
|---|---|---|---|
| Direct3D 12 | `MeshShaderTier` of `D3D12_FEATURE_D3D12_OPTIONS7` is not `D3D12_MESH_SHADER_TIER_NOT_SUPPORTED` | a pipeline state stream with the amplification, the mesh and the pixel program (`ID3D12Device2::CreatePipelineState`), and no input layout | `ID3D12GraphicsCommandList6::DispatchMesh(x, y, z)` |
| Vulkan | the extension `VK_EXT_mesh_shader` with the feature `meshShader`, and `taskShader` for an amplification function, turned on when the device is made | the stages `VK_SHADER_STAGE_TASK_BIT_EXT`, `VK_SHADER_STAGE_MESH_BIT_EXT` and `VK_SHADER_STAGE_FRAGMENT_BIT`, without a vertex input and an input assembly state | `vkCmdDrawMeshTasksEXT(x, y, z)` |
| Metal | a device of `MTLGPUFamilyMetal3` | a `MTLMeshRenderPipelineDescriptor` with `objectFunction`, `meshFunction` and `fragmentFunction`, `payloadMemoryLength` (`MaxPayloadSize` of the metadata) and the most threads of a group of each function | `drawMeshThreadgroups:threadsPerObjectThreadgroup:threadsPerMeshThreadgroup:`, with the threads of a group as the metadata has them |

The numbers of the draw are the groups of the amplification function, or those of the mesh function in a shader without one. **For Vulkan 1.3 and later a program also turns the feature `maintenance4` on** (every device of Vulkan 1.3 has it): `glslc` names the threads of a group of a mesh and a task module in the way SPIR-V 1.6 has (`LocalSizeId`), which a device takes only with that feature. The validation layer says so where it is missing.

**Which builds have mesh functions.** A version or an API that has none is an error that names it (CS2X1054 for the version of a language, CS2X8001, CS2X9001 or CS2X9501 for the API):

| Graphics API | Mesh and amplification functions | With |
|---|---|---|
| Direct3D 12 | on a device with mesh shaders: only with `--target-extension d3d-mesh-shader` | HLSL 6.5 and later with `dxc` |
| Direct3D 8 to 11 | no | |
| Vulkan 1.2 and later | on a device with the extension `VK_EXT_mesh_shader`: only with `--target-extension vulkan-mesh-shader` | HLSL 6.5 and later with `dxc` (Vulkan 1.2 and 1.3); GLSL 4.50 and 4.60 with `glslc` |
| Vulkan 1.0 and 1.1 | no: the module of a mesh function is SPIR-V 1.4 or later, which the compilers write for Vulkan 1.2 and later | |
| OpenGL, OpenGL ES | no, in any version: CS2X writes the mesh functions of GLSL for Vulkan alone, and GLSL ES has none | |
| Metal 3.0 and later | yes, as mesh and object functions | MSL 3.0 and later |

Metal has no `--target-extension`: every Mac with Apple silicon has mesh functions, and a Mac with older graphics hardware (not of `MTLGPUFamilyMetal3`) makes no pipeline of them, which a program asks the device before it loads the shader.

**What is held to what every device with the feature takes** (CS2X1056 where the code analyzer sees it, else CS2X8001, CS2X9001 or CS2X9501), for every target alike, so that one shader is built for all three: 128 threads in a group, 256 vertices and 256 primitives from one group, and 16,384 bytes handed on. Those are the numbers of Direct3D 12 and what Vulkan promises with the extension. No `--target-extension` raises one of them. How many bytes the vertices and the primitives of a group take together is not counted: Direct3D 12 takes 32 KB, and Vulkan promises 32,768 bytes with the extension.

**Not built yet**, each for a later step: points as primitives, a primitive that is dropped (`SV_CullPrimitive`), the number, the layer and the viewport of a primitive (`SV_PrimitiveID`, `SV_RenderTargetArrayIndex`, `SV_ViewportArrayIndex` in a `[PerPrimitive]` struct), and an array that is written at one field of an element.

**What was tried.** Every compiler compiles the shaders of the tests (`Tests/Shaders/Mesh`: a mesh function with an amplification function and values of a primitive, an override, lines, and a group of threads in two directions that reads a buffer of elements): dxc for HLSL 6.5 and later, for Direct3D 12 and for Vulkan 1.2 and 1.3, glslc for GLSL 4.50 and 4.60, and Apple's compiler for MSL 3.0 to 4.1. The threads of a group, the topology, the most vertices and primitives, the locations and which values are of a primitive are compared with the SPIR-V of both languages, which `spirv-val` checks. **A mesh was drawn on a device of every API that has mesh functions** (`Tests/Shaders/MeshDraw`): no vertex is given, the three threads of one group each write a corner of a triangle that lies beside the target until a constant moves it there, the amplification function hands on a tint it read from a constant buffer, a loose constant and a number made of its group, the mesh function writes two values for the primitive, and the pixel function puts all of it into the color, so the pixel that is read back shows that each function ran with its constants, that what is handed on arrives, and that the values of a primitive reach the pixel function. The same was drawn with a mesh function alone. On an Nvidia RTX 3060: Direct3D 12 with HLSL 6.5 to 6.8, Vulkan 1.2 and 1.3 from HLSL 6.5 and 6.8, and Vulkan 1.2 to 1.4 from GLSL 4.50 and 4.60, under the validation layer. On an Apple M6: MSL 3.0 to 4.1 under the checks of Metal, and what Metal reports about the object, the mesh and the pixel function of every mesh shader of the tests (the buffers, the place of each constant, and the size of what is handed on) is what the metadata says. The AMD Radeon Pro 580X of the other test Mac has no mesh functions. Lines were compiled and not drawn, and **no mesh and no amplification function that writes a buffer or a texture was run on a device**: the compilers of all three targets take one that writes a buffer.

### Ray queries

A function of a shader may trace a ray itself and ask what it hit: whether anything lies between a place and a light, how far the next wall is, which thing a pixel looks at. That is a **ray query** (inline ray tracing). It is no stage: a function of any stage traces, in a shader that is otherwise what it was. The scene the rays are traced in is a field of the shader, which a program gives it as it gives a texture, and the query is a local of the function. All three shader targets have it, for the newest graphics APIs alone ("Which builds have ray queries", below). The types and their members are those of HLSL, under its names.

```csharp
[ShaderEmit]
public class Shadow : Shader
{
    public Float4x4 Transform;
    public Float3 Light;
    public RaytracingAccelerationStructure Scene;

    [Vertex]
    public Seen Vs(Vertex input)
    {
        Seen output = new Seen();
        output.Position = Mul(input.Position, Transform);
        output.World = input.Position.XYZ;
        return output;
    }

    // 1 where nothing is between the two places, and a quarter where something is.
    private float Reaches(Float3 from, Float3 to)
    {
        RayDesc ray = new RayDesc();
        ray.Origin = from;
        ray.TMin = 0.001f;
        ray.Direction = to - from;
        ray.TMax = 1.0f;

        RayQuery query = new RayQuery();
        query.TraceRayInline(Scene, RayFlags.AcceptFirstHitAndEndSearch | RayFlags.ForceOpaque, 0xFFu, ray);
        query.Proceed();
        return query.CommittedStatus() == CommittedStatus.Nothing ? 1.0f : 0.25f;
    }

    [Pixel]
    public Shaded Ps(Seen input)
    {
        Shaded output = new Shaded();
        float light = Reaches(input.World, Light);
        output.Color = new Float4(light, light, light, 1.0f);
        return output;
    }
}
```

- **`RaytracingAccelerationStructure` is the scene: what a program built of its triangles and boxes for rays to be traced in.** It is a field of a shader and nothing else, as a texture is: no local, no parameter, no field of a struct, no static field (CS2X1058) and no array (CS2X1055), and `[Slot(n)]` gives its slot. A shader may have several.
- **`RayDesc` is the ray**: `Origin`, `Direction`, and `TMin` and `TMax`, the part of it that is traced. A place on the ray is `Origin + Direction * t`, so a distance is counted in lengths of `Direction`, which need not be 1.
- **`RayFlags` say what the ray takes and what it leaves out**, and may be combined: `ForceOpaque` and `ForceNonOpaque` (take everything as opaque, or as not opaque, whatever the scene says), `AcceptFirstHitAndEndSearch` (end at the first hit, which need not be the nearest), `CullBackFacingTriangles` and `CullFrontFacingTriangles`, `CullOpaque` and `CullNonOpaque`. **Of `ForceOpaque`, `ForceNonOpaque`, `CullOpaque` and `CullNonOpaque` a ray has one at most**: Direct3D and Vulkan say that two of them together are not allowed, and a device then finds what it likes (an RTX 3060 found nothing where a ray with `ForceNonOpaque | CullOpaque` met an opaque triangle). Nothing checks it.
- **The mask** is eight bits: the ray meets an instance of the scene where the mask of the ray and the mask the program gave the instance have a bit in common. Only the low eight bits count.
- **`RayQuery` is a local of a function, and a function may have several**, also traced side by side. It is declared without a value, or with `new RayQuery()` or `default`, which is the same. It is nothing else: no field, no parameter, no return value, no element of an array, and it is not copied (`RayQuery other = query;`) or assigned (CS2X1058, CS2X1055, CS2X1052). The scene `TraceRayInline` is given is a field of the shader, named as it is.

**How a query goes.** `TraceRayInline(scene, flags, mask, ray)` starts it and traces nothing yet. `Proceed()` traces until the ray meets something the function has to decide on, and answers true; it answers false when the ray is done. What the function decides on is a triangle that is not opaque, and every box (a procedural primitive, whose shape only the shader knows), opaque or not. An opaque triangle is taken by the query itself and never stops it. So a scene of opaque triangles needs one `Proceed()`, as above, and any other scene a loop:

```csharp
RayQuery query = new RayQuery();
query.TraceRayInline(Scene, RayFlags.None, 0xFFu, ray);
while (query.Proceed())
{
    if (query.CandidateType() == CandidateType.NonOpaqueTriangle)
    {
        // A triangle that is not opaque, such as one with a texture that has holes: the shader says whether the ray hits it.
        Float2 weights = query.CandidateTriangleBarycentrics();
        if (weights.X + weights.Y <= Cover)
        {
            query.CommitNonOpaqueTriangleHit();
        }
    }
    else
    {
        // A box: the shader computes where the ray meets what is inside, with the ray as the thing itself sees it.
        float at = Ball(query.CandidateObjectRayOrigin(), query.CandidateObjectRayDirection());
        if (at >= query.RayTMin())
        {
            query.CommitProceduralPrimitiveHit(at);
        }
    }
}
if (query.CommittedStatus() != CommittedStatus.Nothing)
{
    float distance = query.CommittedRayT();
}
```

A hit that is committed is the nearest so far, and the ray is traced on only in front of it. `Abort()` ends a query where it is; what was committed stays.

| Member of `RayQuery` | What it is | GLSL | MSL |
|---|---|---|---|
| `TraceRayInline(scene, flags, mask, ray)` | starts the query | `rayQueryInitializeEXT` | `reset`, with the flags as `intersection_params` |
| `Proceed()` | traces to the next thing to decide on; false when the ray is done | `rayQueryProceedEXT` | `next()` |
| `Abort()` | ends the query | `rayQueryTerminateEXT` | `abort()` |
| `CandidateType()` | what the query stopped at: `NonOpaqueTriangle` or `ProceduralPrimitive` | `rayQueryGetIntersectionTypeEXT(q, false)` | `get_candidate_intersection_type()` |
| `CommitNonOpaqueTriangleHit()` | takes the triangle the query stopped at as a hit | `rayQueryConfirmIntersectionEXT` | `commit_triangle_intersection()` |
| `CommitProceduralPrimitiveHit(t)` | takes the box the query stopped at as a hit, at the distance the shader computed | `rayQueryGenerateIntersectionEXT` | `commit_bounding_box_intersection(t)` |
| `CandidateProceduralPrimitiveNonOpaque()` | whether the box the query stopped at is not opaque | `!rayQueryGetIntersectionCandidateAABBOpaqueEXT` | `is_candidate_non_opaque_bounding_box()` |
| `CommittedStatus()` | what the ray has hit: `Nothing`, `TriangleHit` or `ProceduralPrimitiveHit` | `rayQueryGetIntersectionTypeEXT(q, true)` | `get_committed_intersection_type()` |
| `CommittedRayT()`, `CandidateTriangleRayT()` | the distance of the hit, and of the triangle the query stopped at | `rayQueryGetIntersectionTEXT` | `get_committed_distance()`, `get_candidate_triangle_distance()` |
| `WorldRayOrigin()`, `WorldRayDirection()`, `RayTMin()` | the ray as it was given | `rayQueryGetWorldRayOriginEXT` and the like | `get_world_space_ray_origin()` and the like |
| `CommittedInstanceIndex()`, `CommittedInstanceID()` | which instance: its place in the order the program gave the instances, and the number the program gave it | `rayQueryGetIntersectionInstanceIdEXT`, `...InstanceCustomIndexEXT` | `get_committed_instance_id()`, `get_committed_user_instance_id()` |
| `CommittedGeometryIndex()`, `CommittedPrimitiveIndex()` | which geometry of the instance, and which triangle or box of the geometry | `...GeometryIndexEXT`, `...PrimitiveIndexEXT` | `get_committed_geometry_id()`, `get_committed_primitive_id()` |
| `CommittedObjectRayOrigin()`, `CommittedObjectRayDirection()` | the ray as the instance sees it, before the instance was moved into the scene | `...ObjectRayOriginEXT`, `...ObjectRayDirectionEXT` | `get_committed_ray_origin()`, `get_committed_ray_direction()` |
| `CommittedObjectToWorld3x4()`, `CommittedWorldToObject3x4()` | how the instance was moved into the scene, and back: a `Float3x4`, three rows of four | `transpose(...ObjectToWorldEXT)`, `transpose(...WorldToObjectEXT)` | `get_committed_object_to_world_transform()` and its counterpart |
| `CommittedTriangleBarycentrics()` | where on the triangle: the weights of its second and its third corner | `...BarycentricsEXT` | `get_committed_triangle_barycentric_coord()` |
| `CommittedTriangleFrontFace()` | whether the ray met the front of the triangle | `...FrontFaceEXT` | `is_committed_triangle_front_facing()` |

Each of the last six rows also has its `Candidate` form (`CandidateInstanceIndex()`, `CandidateTriangleBarycentrics()` and so on), for what the query stopped at. In HLSL every member has the name it has in C#. A member of a hit is asked only where there is one, and one of a triangle only for a triangle: what it says otherwise is undefined.

- **The front of a triangle** is the side from which its corners go clockwise, unless the program says otherwise where it puts the instance into the scene. That is the same on Direct3D 12, Vulkan and Metal (run on devices, see "What was tried").
- **Only what all three languages have is here.** So a query has no flags of its own (HLSL writes `RayQuery<RAY_FLAG_NONE>`), and there is no flag that skips all triangles or all boxes, which a Vulkan device has by another feature alone.
- **What is written.** HLSL: `RaytracingAccelerationStructure Scene : register(t0);`, at a register of the textures and of the buffers that are read: the one `[Slot(n)]` names, or the next free one. A query is `RayQuery<RAY_FLAG_NONE> query;`, the flags are the numbers of HLSL, and the HLSL of a build for Vulkan is the same text. GLSL: `layout(set = 0, binding = n) uniform accelerationStructureEXT Scene;` and `rayQueryEXT query;`, with `#extension GL_EXT_ray_query : require` in each stage that traces, and in no other; `RayDesc` is a struct the source declares, and `TraceRayInline` a function of the stage (`cs2x_TraceRayInline`). MSL: the scene is an argument of every function that traces or calls one that does, `raytracing::instance_acceleration_structure Scene [[buffer(n)]]` in the function of the stage, the query is a `raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data>`, and `TraceRayInline` a function that makes the `intersection_params` of the flags.
- **Where the scene is, as each graphics API counts.** Direct3D 12: the slot is a `t` register, which the textures and the buffers that are read share. Vulkan: a binding of its own in set 0, behind the constants, the textures, the samplers, the buffers and the written textures, so a shader without a scene keeps the bindings it had, and HLSL and GLSL give the same shader the same binding. Metal: an index of the buffers, which the constant buffers and the buffers of elements share (31 in a function). The metadata lists each scene in `AccelerationStructures`, with its `Name`, its `Slot`, its `Set` and `Binding` for Vulkan (-1 otherwise), and the `Stages` whose functions trace in it.

**What a program does.** It builds the scene with the graphics API, in two levels: structures of triangles or boxes, and one structure of instances of those, each instance with a matrix of three rows of four, a number and a mask. The structure of instances is what the shader is given.

| Graphics API | The device | What is given at the slot | Of an instance |
|---|---|---|---|
| Direct3D 12 | `RaytracingTier` of `D3D12_FEATURE_D3D12_OPTIONS5` is `D3D12_RAYTRACING_TIER_1_1` or more | the top level structure: a root parameter that is a shader resource view with the address of its buffer (`SetGraphicsRootShaderResourceView`, `SetComputeRootShaderResourceView`), or a view of the dimension `D3D12_SRV_DIMENSION_RAYTRACING_ACCELERATION_STRUCTURE` in a table | `InstanceID` (24 bits), `InstanceMask` |
| Vulkan | the extensions `VK_KHR_acceleration_structure`, `VK_KHR_ray_query` and `VK_KHR_deferred_host_operations`, with the features `accelerationStructure`, `rayQuery` and `bufferDeviceAddress` turned on when the device is made | a descriptor of the type `VK_DESCRIPTOR_TYPE_ACCELERATION_STRUCTURE_KHR` at the set and the binding of the metadata (`VkWriteDescriptorSetAccelerationStructureKHR`) | `instanceCustomIndex` (24 bits), `mask` |
| Metal | `supportsRaytracing` of the device | the instance acceleration structure, at the index of the buffers: `setAccelerationStructure:atBufferIndex:` of a compute encoder, `setVertexAccelerationStructure:atBufferIndex:` and `setFragmentAccelerationStructure:atBufferIndex:` of a render encoder, and `useResource` for each structure of primitives it is made of | `userID` of an `MTLAccelerationStructureUserIDInstanceDescriptor`, `mask` |

A geometry is opaque where the program says so when it builds it (`D3D12_RAYTRACING_GEOMETRY_FLAG_OPAQUE`, `VK_GEOMETRY_OPAQUE_BIT_KHR`, `opaque` of the geometry descriptor of Metal). A number of an instance stays below 2^24, which is what Direct3D and Vulkan keep of it.

**Which builds have ray queries.** A version or an API that has none is an error that names it (CS2X1054 for the version of a language, CS2X8001 or CS2X9001 for the API):

| Graphics API | Ray queries | With |
|---|---|---|
| Direct3D 12 | on a device with DirectX Raytracing 1.1: only with `--target-extension d3d-ray-tracing` | HLSL 6.5 and later with `dxc` |
| Direct3D 8 to 11 | no | |
| Vulkan 1.2 and later | on a device with the extensions `VK_KHR_ray_query` and `VK_KHR_acceleration_structure`: only with `--target-extension vulkan-ray-query` | HLSL 6.5 and later with `dxc` (Vulkan 1.2 and 1.3); GLSL 4.60 with `glslc` |
| Vulkan 1.0 and 1.1 | no: the extension asks for SPIR-V 1.4 or later, which the compilers write for Vulkan 1.2 and later. dxc itself compiles a query for Vulkan 1.0, so CS2X refuses it | |
| OpenGL, OpenGL ES | no, in any version: they trace no rays, and GLSL ES has no ray query | |
| Metal 2.4 and later | yes | MSL 2.4 and later |

Metal has no `--target-extension`: a Mac with Apple silicon traces rays, and one with older graphics hardware may not, which a program asks the device (`supportsRaytracing`) before it loads the shader.

**Not built yet**, each for a later step or to be decided when it is wanted: a query that is handed to another function, a query with flags of its own and the flags that skip all triangles or all boxes, a scene that is one structure of triangles without instances (Metal alone has it), and what only one language has of a hit (the motion and the curves of Metal). The stages of ray tracing (a ray generation function and the functions a hit runs) are another feature, which HLSL and GLSL shaders have ("Ray tracing stages").

**What was tried.** Every compiler compiles the shaders of the tests (`Tests/Shaders/RayQuery`: a pixel function that traces through a function it calls, a compute function that uses every member of a query, and one with two scenes and three queries, two of them traced side by side): dxc for HLSL 6.5 and later, for Direct3D 12 and for Vulkan 1.2 and 1.3, glslc for GLSL 4.60 and Vulkan 1.2 to 1.4, and Apple's compiler for MSL 2.4 to 4.1. The binding of the scene and the capability of each module are compared with the SPIR-V of both languages, which `spirv-val` checks. **Rays were traced on a device of every API that has them** (`Tests/Shaders/RayQueryRun`): a compute function traces 32 rays through a scene of five instances (opaque triangles of two geometries, a triangle that is not opaque, a box of each kind, one instance scaled and all of them moved) and writes every member of the query into a buffer, and the test computes by itself what each ray has to find: which instance, geometry and primitive, the distance, the weights, the side of the triangle, the ray as the instance sees it and both matrices, for rays with each flag, with masks, with a near and a far end, and with a direction that is not of length 1. That ran on an Nvidia RTX 3060 for Direct3D 12 (HLSL 6.5, 6.6 and 6.8), for Vulkan 1.2 and 1.3 from HLSL and for Vulkan 1.2 to 1.4 from GLSL, with the validation layer silent, and on an Apple M6 for MSL 2.4 to 4.1; a scene that is moved by one is reported as wrong in every row. The AMD Radeon Pro 580X of an Intel Mac traces no rays (`supportsRaytracing` is false), so nothing ran there; asked for a compute pipeline of a function that traces all the same, Metal does not refuse it there: its compiler ends ("Compilation failed due to an interrupted connection"), which is why a program asks the device first. On the Mac every shader of the two projects is also made a pipeline of, and what Metal reports about the scene is what the metadata says. **A vertex and a pixel function that trace were not checked for what they find**: the pixel function of the tests is compiled for every API and drawn with once on the Mac, with a scene of one triangle, and its color is not compared. No geometry, hull, domain, mesh or amplification function with a query was compiled.

### Ray tracing stages

A shader may be a whole ray tracer: a function that starts rays, and functions the graphics API runs for what each ray meets. Those are the **stages of ray tracing**, six of them, and a shader with them is a pipeline of its own that has no other stage. They are for Direct3D 12 and for Vulkan, from HLSL and from GLSL ("Which builds have the stages", below); the Metal target has none of it. The attributes and the functions are those of HLSL, under its names.

```csharp
[RayPayload]
public struct Seen
{
    public Float3 Color;
}

[ShaderEmit]
public class Picture : Shader
{
    public Float3 Eye;
    public Float3 Sky;
    public RaytracingAccelerationStructure Scene;
    public RWTexture2D<Float4> Image;

    [RayGeneration]
    public void Render()
    {
        UInt3 pixel = DispatchRaysIndex();
        UInt3 size = DispatchRaysDimensions();
        RayDesc ray = new RayDesc();
        ray.Origin = Eye;
        ray.TMin = 0.001f;
        ray.Direction = new Float3(((float)pixel.X / (float)size.X) - 0.5f, 0.5f - ((float)pixel.Y / (float)size.Y), 1.0f);
        ray.TMax = 1000.0f;

        Seen seen = new Seen();
        TraceRay(Scene, RayFlags.None, 0xFFu, 0u, 1u, 0u, ray, ref seen);
        Image[new UInt2(pixel.X, pixel.Y)] = new Float4(seen.Color, 1.0f);
    }

    [Miss]
    public void Beyond(ref Seen seen)
    {
        seen.Color = Sky;
    }

    [ClosestHit("Walls")]
    public void Shade(ref Seen seen, in BuiltInTriangleIntersectionAttributes attributes)
    {
        float front = HitKind() == HitKindTriangleFrontFace ? 1.0f : 0.5f;
        seen.Color = new Float3(attributes.Barycentrics, 1.0f) * front;
    }
}
```

| Attribute on a method | The stage | The method takes |
|---|---|---|
| `[RayGeneration]` | runs once for each place of the grid a program asks for, and traces rays | nothing |
| `[Miss]` | runs for a ray that hit nothing | `ref` what the ray carries |
| `[ClosestHit("group")]` | runs for the nearest hit of a ray | `ref` what the ray carries, `in` what is known of the hit |
| `[AnyHit("group")]` | runs for each hit of something that is not opaque, and may refuse it | the same two |
| `[Intersection("group")]` | runs for a ray that enters a box, and says where the ray meets what is inside | nothing |
| `[Callable]` | runs when another function calls it by its number | `ref` one struct, which the caller gives it |

- **Every function returns nothing**, and a shader may have several of each kind. A shader with any of them has a ray generation function, and no vertex, pixel, compute or other function of a stage (CS2X1056).
- **What a ray carries is a struct marked `[RayPayload]`**, of numbers, vectors, matrices, and arrays and structs of those. `TraceRay` is given it with `ref`, the functions that run for the ray read and write it, and the function that traced reads what they left. Rays of one shader may carry different structs; a miss, a closest hit and an any hit function says which it is for by its parameter, and the program has to put the functions a ray reaches where the ray looks for them (the tables, below): nothing checks that a function is given the struct it expects.
- **What is known of a hit** is `BuiltInTriangleIntersectionAttributes` for a triangle, with `Barycentrics`, the weights of the second and the third corner. For a box it is the struct the intersection function of the hit group reports, 32 bytes at most.
- **A hit group** is the functions that run for a hit of one kind of thing: at most one closest hit, one any hit and one intersection function, joined by the name in their attributes. A group without an intersection function is for triangles, and one with it for boxes; the closest hit and the any hit function of a group with one take the struct it reports with `ReportHit`.
- **A function of a stage may be virtual**, and a shader that derives from another has its functions; the override of the class that is written is the function of the stage.

**The functions**, static methods of `Shader`:

| Function | What it does | Which function calls it | GLSL |
|---|---|---|---|
| `TraceRay(scene, flags, mask, rayContribution, geometryMultiplier, missIndex, ray, ref payload)` | traces a ray in a scene, which is a field of the shader; the mask is that of a ray query ("Ray queries"), and the three numbers choose the functions (the tables, below) | ray generation, closest hit, miss | `traceRayEXT` |
| `CallShader(index, ref parameter)` | runs the callable function at a place of the callable table | ray generation, closest hit, miss, callable | `executeCallableEXT` |
| `ReportHit(distance, hitKind, attributes)` | says that the ray meets the thing at this distance; true where the hit is taken. `hitKind` is a number of the shader below 128, which `HitKind()` answers | intersection | `reportIntersectionEXT` |
| `IgnoreHit()` | refuses the hit: the ray goes on as if it had not met it, and the function ends | any hit, in its own body | `ignoreIntersectionEXT` |
| `AcceptHitAndEndSearch()` | takes the hit and ends the search of the ray; the function ends | any hit, in its own body | `terminateRayEXT` |
| `DispatchRaysIndex()`, `DispatchRaysDimensions()` | the place of this run in the grid, and the size of the grid, each a `UInt3` | all six | `gl_LaunchIDEXT`, `gl_LaunchSizeEXT` |
| `WorldRayOrigin()`, `WorldRayDirection()`, `RayTMin()`, `IncomingRayFlags()` | the ray as it was traced | intersection, any hit, closest hit, miss | `gl_WorldRayOriginEXT`, `gl_WorldRayDirectionEXT`, `gl_RayTminEXT`, `gl_IncomingRayFlagsEXT` |
| `RayTCurrent()` | the distance of the hit; in an intersection function the end of the part of the ray that is still traced, and in a miss function the far end of the ray | the same four | `gl_RayTmaxEXT` |
| `InstanceIndex()`, `InstanceID()` | which instance: its place in the order the program gave the instances, and the number the program gave it | intersection, any hit, closest hit | `gl_InstanceID`, `gl_InstanceCustomIndexEXT` |
| `GeometryIndex()`, `PrimitiveIndex()` | which geometry of the instance, and which triangle or box of the geometry. `GeometryIndex` is of HLSL 6.5 and later | the same three | `gl_GeometryIndexEXT`, `gl_PrimitiveID` |
| `ObjectRayOrigin()`, `ObjectRayDirection()` | the ray as the instance sees it | the same three | `gl_ObjectRayOriginEXT`, `gl_ObjectRayDirectionEXT` |
| `ObjectToWorld3x4()`, `WorldToObject3x4()` | how the instance was moved into the scene, and back: a `Float3x4` | the same three | `transpose(gl_ObjectToWorldEXT)`, `transpose(gl_WorldToObjectEXT)` |
| `HitKind()` | what the hit is: `HitKindTriangleFrontFace` (254) or `HitKindTriangleBackFace` (255), or the number the intersection function reported | any hit, closest hit | `gl_HitKindEXT` |

In HLSL every function has the name it has in C#, but `IncomingRayFlags`, which is `RayFlags()` there. A function is called where the table says, in the function of the stage or in a function it calls, and nowhere else (CS2X8001, CS2X9001, with the function that calls and the stage it is for); `IgnoreHit` and `AcceptHitAndEndSearch` end the any hit function, so they are called in the any hit function itself and in no function it calls. A ray has one more flag here: `RayFlags.SkipClosestHitShader`, with which no closest hit function runs for the ray, as for a ray that only asks whether anything is in the way. What the flags of a ray query say holds for these rays too, with the one opacity flag at most.

**The tables, and which function a ray reaches.** A program puts the functions of a shader into four tables when it traces: one ray generation function, the miss functions, the hit groups and the callable functions. A ray names its functions by places in those tables:

- the miss function is the one at `missIndex` of the miss table;
- the hit group is the one at `rayContribution + (geometryMultiplier * the number of the geometry in its structure) + the offset the program gave the instance` of the hit group table, as Direct3D 12 and Vulkan both count it;
- `CallShader(index, ...)` runs the function at `index` of the callable table.

So the shader does not say the order: the program does, and the numbers in the shader have to fit the tables of the program. The metadata names every function and every hit group, which is all a program needs to build them.

**What is written.**

- **HLSL: one library.** `<Class>.hlsl` has every function, each function of a stage with `[shader("raygeneration")]`, `[shader("miss")]`, `[shader("closesthit")]`, `[shader("anyhit")]`, `[shader("intersection")]` or `[shader("callable")]` in front of it and every other function `static`. dxc compiles it once, as `lib_6_3` (the version of the build), and the `.shader` file has that one program, which every stage names. A function is found in the library by its name, which is `EntryPoint` of its stage. The HLSL of a build for Vulkan is the same text.
- **GLSL: one source for each function of a stage**, since a GLSL source is one stage with one `main`: `<Class>.<Method>.rgen`, `.rmiss`, `.rchit`, `.rahit`, `.rint` and `.rcall`, each with `#extension GL_EXT_ray_tracing : require`, with only what its function uses, and compiled by glslc to a SPIR-V module of its own. What a ray carries into a function is the global `rayPayloadInEXT T cs2x_payload`, what is known of a hit `hitAttributeEXT T cs2x_attributes`, and what a callable function is given `callableDataInEXT T cs2x_parameter`; `main` hands them to the function. `TraceRay`, `CallShader` and `ReportHit` are functions of the source (`cs2x_TraceRay_<Struct>` and the like) that copy the struct into a global with a location, trace, and copy it back.
- **The metadata** has one stage for each function: its kind (`ShaderStage.RayGeneration`, `Miss`, `ClosestHit`, `AnyHit`, `Intersection`, `Callable`), `Name`, the name of the method in C#, `EntryPoint`, what the program is asked for (the name of the function in an HLSL library, `main` in a SPIR-V module of GLSL), and `Program`, the index of its program in the file. `HitGroups` lists each hit group with its name and the stages of its closest hit, any hit and intersection function (an index into the stages, -1 for none). `MaxPayloadSize` is the bytes of the largest struct a ray carries and `MaxAttributeSize` those of what is known of a hit, each counted as Direct3D counts them, its numbers one after the other; a Direct3D 12 program gives both to the pipeline. The constants, textures, buffers and scenes are listed as for every shader, each with the stages whose functions read it.
- **The file format has the version 6**: a stage has a name beside its entry point (`ShaderStageInfo.Name`; empty for the stages that are one function of a shader), and `CS2X.Shaders` reads no file of an older version.

**Where things are bound.** The registers, and for Vulkan the bindings, are those every shader has ("Buffers of elements and textures a shader writes", "Ray queries" for the scene), and they are one set for all the functions of the shader: Direct3D 12 calls it the global root signature, and CS2X uses no local one. HLSL and GLSL give the same shader the same Vulkan bindings.

**What a program does.**

| Graphics API | The device | The pipeline | Tracing |
|---|---|---|---|
| Direct3D 12 | `RaytracingTier` of `D3D12_FEATURE_D3D12_OPTIONS5` is `D3D12_RAYTRACING_TIER_1_0` or more | a state object (`CreateStateObject`, `D3D12_STATE_OBJECT_TYPE_RAYTRACING_PIPELINE`) with the program of the file as its DXIL library, a hit group for each `ShaderHitGroup` (`D3D12_HIT_GROUP_TYPE_TRIANGLES`, or `PROCEDURAL_PRIMITIVE` where the group has an intersection function), the two sizes of the metadata (`D3D12_RAYTRACING_SHADER_CONFIG`), how deep rays may nest (`D3D12_RAYTRACING_PIPELINE_CONFIG`) and the global root signature | the tables are buffers of the identifiers of the functions and hit groups (`GetShaderIdentifier`, 32 bytes each); `SetComputeRootSignature`, the resources as for a compute function, `SetPipelineState1` and `DispatchRays` |
| Vulkan | the extensions `VK_KHR_ray_tracing_pipeline`, `VK_KHR_acceleration_structure` and `VK_KHR_deferred_host_operations` with the features `rayTracingPipeline`, `accelerationStructure` and `bufferDeviceAddress`; from HLSL also `VK_KHR_ray_query` with `rayQuery` (below) | `vkCreateRayTracingPipelinesKHR` with a module for each stage (from GLSL one module each with the entry point `main`; from HLSL the one module, with the name of each function as its entry point) and a group for each function of the tables: a general group for a ray generation, a miss and a callable function, and for a hit group one of the type `TRIANGLES_HIT_GROUP` or `PROCEDURAL_HIT_GROUP` | the tables are one buffer of the handles of the groups (`vkGetRayTracingShaderGroupHandlesKHR`), each table at a multiple of `shaderGroupBaseAlignment`; the descriptors with the bind point `VK_PIPELINE_BIND_POINT_RAY_TRACING_KHR`, and `vkCmdTraceRaysKHR` |

A ray generation function alone traces rays one deep. A closest hit or a miss function that traces needs two, and the program says the depth when it makes the pipeline; a Vulkan device promises one (`maxRayRecursionDepth`), so a program asks before it relies on more. The scene is built as for a ray query; an instance also has its offset into the hit group table (`InstanceContributionToHitGroupIndex`, `instanceShaderBindingTableRecordOffset`).

**Which builds have the stages.** A version or an API that has none is an error that names it (CS2X1054 for the version of a language, CS2X8001 or CS2X9001 for the API and for a missing extension):

| Graphics API | The stages of ray tracing | With |
|---|---|---|
| Direct3D 12 | on a device with DirectX Raytracing: only with `--target-extension d3d-ray-tracing` | HLSL 6.3 and later with `dxc` |
| Direct3D 8 to 11 | no | |
| Vulkan 1.2 and later | on a device with the extensions `VK_KHR_ray_tracing_pipeline` and `VK_KHR_acceleration_structure`: only with `--target-extension vulkan-ray-tracing` | HLSL 6.3 and later with `dxc` (Vulkan 1.2 and 1.3), and then also with `--target-extension vulkan-ray-query` where a function names a scene; GLSL 4.60 with `glslc` |
| Vulkan 1.0 and 1.1 | no: the extension asks for SPIR-V 1.4 or later | |
| OpenGL, OpenGL ES | no, in any version | |
| Metal | no: the core library of the Metal target has none of the attributes and functions, so the C# compiler refuses a shader that names them (CS0246, CS0103). A function of a Metal shader traces with a ray query | |

- **An HLSL build for Vulkan needs two extensions where its functions trace.** dxc names ray queries (the capability `RayQueryKHR`) in every SPIR-V module of ray tracing that names a scene, although the shader has no query, so a Vulkan device takes the module only where it has `VK_KHR_ray_query` too. CS2X changes nothing in what dxc writes: such a build is refused until `--target-extension vulkan-ray-query` is named as well, and a program turns that extension on. A build from GLSL needs `vulkan-ray-tracing` alone.
- **dxc is told two things for a library**: for Direct3D that a resource without a register space is in space 0 (`-auto-binding-space 0`), and from HLSL 6.7 on not to ask for the qualifiers that say which stage reads and writes each field of what a ray carries (`-disable-payload-qualifiers`), which CS2X does not write.

**Not built yet**, each to be decided when it is wanted: a local root signature (resources that differ from one function of a table to the next), the qualifiers of what a ray carries, an array of scenes, a ray generation function that is told more than its place in the grid, and the stages for Metal, whose ray tracing has no stages of this kind.

**What was tried.** dxc compiles the shaders of the tests (`Tests/Shaders/RayTracing`: a picture with two kinds of rays, two miss functions, a closest hit function that traces a second ray and calls one of two callable functions, an any hit function that reads a texture, a shader that derives from it and overrides a miss function, and one with an intersection function) as a library for HLSL 6.3 and 6.5 to 6.8, for Direct3D 12 and for Vulkan 1.2 and 1.3, and glslc a module for each function for Vulkan 1.2 to 1.4. The kind and the entry point of each stage, the capabilities and the binding of each scene are compared with the SPIR-V of both languages, which `spirv-val` checks. **Rays were traced on a device of both APIs** (`Tests/Shaders/RayTracingRun`): the ray generation function traces 32 rays, one for each place of a grid of 8 by 4, through the scene of the ray query tests, whose boxes have a hit group with an intersection function at another place of the table than the triangles; the closest hit, any hit, intersection and miss functions write every value of the table above into what the ray carries, a callable function computes one more, and the test computes by itself what each ray has to find, and which of two miss functions has to run. That ran on an Nvidia RTX 3060 for Direct3D 12 (HLSL 6.3, 6.5, 6.6 and 6.8), for Vulkan 1.2 and 1.3 from HLSL and for Vulkan 1.2 to 1.4 from GLSL, with the validation layer silent; a scene that is moved by one is reported as wrong in every row. **Rays that nest were not run**: the closest hit function that traces a second ray is compiled and checked by `spirv-val`, and no device ran it. No ray tracing pipeline was made on another graphics card.

### Work graphs

A shader may be a **work graph**: functions that hand each other work. Each function is a **node**. A node is sent **records**, small structs, and sends records to other nodes; the graphics API runs every node for the records that reach it, in the order and on as many threads as it finds best, until no record is left. A program starts a graph by sending records to a node. Work graphs are of HLSL 6.8 and later and of Direct3D 12 alone ("Which builds have work graphs", below): the types and attributes are in the core library of the HLSL target and in no other, so the C# compiler refuses such a shader for GLSL and for Metal. The names are those of HLSL.

```csharp
public struct Tile
{
    public UInt2 Corner;
    public float Detail;
}

public struct Lit
{
    public UInt2 Pixel;
    public float Shade;
}

[ShaderEmit]
public class Tiles : Shader
{
    public float Threshold;
    [Format(TextureFormat.Rgba8Unorm)] public RWTexture2D<Float4> Image;

    // A program sends this node tiles. One group of 8 by 8 threads runs for a tile, and each thread sends one pixel on.
    [Node(NodeLaunch.Broadcasting, 8, 8, 1, IsProgramEntry = true), NodeDispatchGrid(1, 1, 1)]
    public void Split(DispatchNodeInputRecord<Tile> input,
        [MaxRecords(64)] NodeOutput<Lit> Shade,
        [MaxRecords(64), NodeId("Flat")] NodeOutput<Lit> plain,
        [GroupThreadId] UInt3 thread)
    {
        Tile tile = input.Get();
        Lit lit = new Lit();
        lit.Pixel = tile.Corner + thread.XY;
        lit.Shade = tile.Detail * (float)(thread.X + thread.Y);
        if (lit.Shade > Threshold)
        {
            ThreadNodeOutputRecords<Lit> records = Shade.GetThreadNodeOutputRecords(1u);
            records[0] = lit;
            records.OutputComplete();
        }
        else
        {
            ThreadNodeOutputRecords<Lit> records = plain.GetThreadNodeOutputRecords(1u);
            records[0] = lit;
            records.OutputComplete();
        }
    }

    // One thread for each record.
    [Node(NodeLaunch.Thread)]
    public void Shade(ThreadNodeInputRecord<Lit> input)
    {
        Lit lit = input.Get();
        Image[lit.Pixel] = new Float4(lit.Shade, lit.Shade, lit.Shade, 1.0f);
    }

    // Up to sixteen records a run.
    [Node(NodeLaunch.Coalescing, 1, 1, 1)]
    public void Flat([MaxRecords(16)] GroupNodeInputRecords<Lit> pixels)
    {
        uint count = pixels.Count();
        for (uint i = 0u; i < count; i++)
        {
            Lit lit = pixels[i];
            Image[lit.Pixel] = new Float4(0.0f, 0.0f, 0.0f, 1.0f);
        }
    }
}
```

**A node is a method of a shader marked `[Node]`**, which returns nothing. The first argument of the attribute is how the node is launched:

| Launch | The node runs | It is sent | The attribute |
|---|---|---|---|
| `NodeLaunch.Broadcasting` | a grid of groups of threads for each record, as a compute function runs | `DispatchNodeInputRecord<T>` | `[Node(NodeLaunch.Broadcasting, x, y, z)]`, with the threads of a group, and the grid: `[NodeDispatchGrid(x, y, z)]` for one grid for every record, or `[NodeMaxDispatchGrid(x, y, z)]` where each record says its own |
| `NodeLaunch.Coalescing` | one group of threads for several records at once | `GroupNodeInputRecords<T>`, or `EmptyNodeInput` for records without values | `[Node(NodeLaunch.Coalescing, x, y, z)]`, with the threads of the group |
| `NodeLaunch.Thread` | one thread for each record | `ThreadNodeInputRecord<T>` | `[Node(NodeLaunch.Thread)]` |

- **A shader with a node is a pipeline by itself**: it has any number of nodes, and no vertex, pixel, compute or other function of a stage (CS2X1056).
- **A record is a struct of the shader**, of numbers, vectors, matrices, and arrays and structs of those.
- **The parameters of a node stand in this order**, all by value: what the node is sent (one parameter, or none for a node that is sent records without values), the nodes it sends records to, and the numbers of its thread, which are those of a compute function (`[DispatchThreadId]`, `[GroupThreadId]`, `[GroupId]`, `[GroupIndex]`; "Compute functions"). A coalescing node runs one group, so it is told `[GroupThreadId]` and `[GroupIndex]` alone, and a thread node none.
- **A group has the threads a compute function has**: 1 to 1024 in the first two directions, 1 to 64 in the third, and 1024 together. A dispatch grid has 1 to 65,535 groups in a direction and 16,777,216 together.
- **A record that says its own grid** has a field marked `[DispatchGrid]`, a `UInt3`, a `UInt2` or a `uint`: the node it goes to has `[NodeMaxDispatchGrid]`, the most the field may say.
- **`[MaxRecords(n)]` on what a coalescing node is sent** is the most records one run is given, 1 to 256. Without it a run is given one.
- **Two named settings of `[Node]`**: `IsProgramEntry = true` lets a program start the graph at the node although another node sends to it (a node no node sends to is always a start), and `MaxRecursionDepth = n` is for a node that sends records to itself: how many times in a row a record may go round.
- **A node may be virtual**, and a shader that derives from another has its nodes; the override of the class that is written is the node, under the attributes of what it overrides.

**What a node is sent**, by the type of its first parameter:

| Type | Members |
|---|---|
| `DispatchNodeInputRecord<T>`, `ThreadNodeInputRecord<T>` | `Get()`, the record |
| `GroupNodeInputRecords<T>` | `Count()`, how many records this run has, and the record at an index: `records[i]`, or `Get(i)` |
| `EmptyNodeInput` | `Count()`, how many records without values this run has |

**Where a node sends records.** A parameter of the type `NodeOutput<T>` is a node this node sends records of the struct `T` to, and one of the type `EmptyNodeOutput` a node it sends records without values to. **The parameter is named as the node** (the method), or says the node with `[NodeId("Name")]` and has any name. Each has `[MaxRecords(n)]`: the most records one run of the node sends there (one run is one thread of a thread node, and one group of the others).

| Member | What it does |
|---|---|
| `output.GetThreadNodeOutputRecords(count)` | records this thread alone fills: a `ThreadNodeOutputRecords<T>` |
| `output.GetGroupNodeOutputRecords(count)` | records the threads of the group fill together: a `GroupNodeOutputRecords<T>`. Every thread of the group asks for the same count |
| `records[i] = value;` | writes a record, whole |
| `records.OutputComplete()` | sends the records. A node calls it for every set of records it asked for, when they are written |
| `empty.ThreadIncrementOutputCount(count)`, `empty.GroupIncrementOutputCount(count)` | sends so many records without values, of this thread or of the group |
| `output.IsValid()`, `empty.IsValid()` | false where the graph of the program has no node there, so nothing can be sent |
| `GetRemainingRecursionLevels()` | a function of `Shader`: how many more times in a row a record of this node may go to the node again; 0 where it may not |

- **Records are a local that is asked of the node they go to where it is declared** (`ThreadNodeOutputRecords<T> records = output.GetThreadNodeOutputRecords(1u);`): they are no field, no parameter of another function and no value that is copied (CS2X1058, CS2X1052), and the same holds for what a node is sent and for a `NodeOutput`, which are parameters of a node and nothing else.
- **What the build holds together** (CS2X8001): the node a parameter names is a node of the shader; it is sent the struct the parameter sends, or, for records without values, nothing or an `EmptyNodeInput`; a node that sends to itself says `MaxRecursionDepth`, and a node that says it sends to itself.
- **Nothing checks** that a node sends no more records than `[MaxRecords]` says, that it calls `OutputComplete`, or that the grid a record says is within `[NodeMaxDispatchGrid]`: Direct3D 12 says what happens then.

**What is written.** `<Class>.hlsl` is one library, as for the stages of ray tracing: every node has `[shader("node")]` in front of it with what it says of itself (`[NodeLaunch("broadcasting")]`, `[NodeDispatchGrid(...)]` or `[NodeMaxDispatchGrid(...)]`, `[numthreads(...)]`, `[NodeIsProgramEntry]`, `[NodeMaxRecursionDepth(n)]`), and every other function is `static`. A parameter that sends records has `[MaxRecords(n)]` and `[NodeID("...")]` with the name of the function of the node it sends to, the numbers of a thread have their `SV_` semantics, and the field of a record that says its grid has `SV_DispatchGrid`. dxc compiles the file once, as `lib_6_8` (the version of the build), and the `.shader` file has that one program.

**The metadata** has one stage for each node (`ShaderStage.Node`): `Name`, the name of the method in C#, `EntryPoint`, the name of the function in the library, which is the name of the node in the graph and what a program asks Direct3D 12 for, `Program` 0, and the threads of a group (`GroupSizeX`, `GroupSizeY`, `GroupSizeZ`; 0 for a thread node). The constants, textures, buffers and samplers are listed as for every shader, with `ShaderStages.Node` as the stages that read them. **The metadata does not say how a record is laid out**: a record lies as an element of a buffer of that struct does in Direct3D ("Buffers of elements and textures a shader writes"), each number at the next multiple of 4 bytes (8 for a number of 64 bits), and Direct3D 12 says the size of a record of a node a graph starts at (`GetEntrypointRecordSizeInBytes`).

**Where things are bound.** The registers are those every shader has, one set for all the nodes: the global root signature of Direct3D 12, which a program sets as the compute root signature. CS2X uses no local one.

**What a program does**, on Direct3D 12:

1. It asks the device: `WorkGraphsTier` of `D3D12_FEATURE_D3D12_OPTIONS21` is `D3D12_WORK_GRAPHS_TIER_1_0` or more.
2. It makes a state object (`CreateStateObject`, `D3D12_STATE_OBJECT_TYPE_EXECUTABLE`) with the program of the file as its DXIL library, a `D3D12_WORK_GRAPH_DESC` with a name of its own and `D3D12_WORK_GRAPH_FLAG_INCLUDE_ALL_AVAILABLE_NODES`, and the root signature (`D3D12_GLOBAL_ROOT_SIGNATURE`). Direct3D 12 checks here that the nodes fit each other.
3. It asks the state object how much memory the graph needs for the records that are on their way (`ID3D12WorkGraphProperties::GetWorkGraphMemoryRequirements`) and makes a buffer of that size.
4. On a command list (`ID3D12GraphicsCommandList10`) it sets the root signature and what the registers hold, sets the graph (`SetProgram` with `D3D12_PROGRAM_TYPE_WORK_GRAPH`, the identifier of the graph, the buffer, and `D3D12_SET_WORK_GRAPH_FLAG_INITIALIZE` the first time), and sends records to a node the graph starts at (`DispatchGraph` with `D3D12_DISPATCH_MODE_NODE_CPU_INPUT`, the index `GetEntrypointIndex` gives for the `EntryPoint` of the node, and the records one after the other).

**Which builds have work graphs.** A version or an API that has none is an error that names it:

| Build | Work graphs |
|---|---|
| HLSL 6.8 and later with `dxc`, for Direct3D 12 | on a device with work graphs: only with `--target-extension d3d-work-graphs` (CS2X8001 without it) |
| HLSL before 6.8 | no (CS2X1054) |
| HLSL for Vulkan | no (CS2X8001). Vulkan has no work graphs; what dxc writes of a node as SPIR-V is an experiment for the extension of one maker of graphics hardware, and CS2X does not build it |
| GLSL, the Metal Shading Language | no: their core libraries have none of the types and attributes, so the C# compiler refuses a shader that names them (CS0246) |

**Not built yet**, each to be decided when it is wanted: records a node changes for the threads of its group and for other nodes (`RWDispatchNodeInputRecord`, `RWThreadNodeInputRecord`, `RWGroupNodeInputRecords`), arrays of nodes (`NodeOutputArray`, `[NodeArraySize]`), a node that shares what another is sent (`[NodeShareInputOf]`), limits several outputs share (`[MaxRecordsSharedWith]`), a local root signature (`[NodeLocalRootArgumentsTableIndex]`), `Barrier`, nodes that draw (mesh nodes, which are a preview of Direct3D 12), and the layout of a record in the metadata.

**What was tried.** dxc 1.10 compiles the shaders of the tests (`Tests/Shaders/WorkGraphs`: a node of each launch, a shader that derives from it and overrides a node, and one with a node that sends to itself, a record that says its grid, records of a group, records without values to a node that is sent nothing and to one that counts them, a texture a node reads and one a node writes) as a library for HLSL 6.8 and 6.9. On the Nvidia RTX 3060 a graph of four nodes (`Tests/Shaders/WorkGraphRun`) ran on a Direct3D 12 device from HLSL 6.8: a program sent the first node two records, 32 threads of a broadcasting node sent records on to a thread node that sends to itself up to three times, to a coalescing node, and without values to a fourth node, and every element the nodes wrote was the one the test computes from the C# of the shader; other records were reported as wrong. Direct3D 12 said a record of the first node has the 20 bytes the test sends. `[NodeMaxDispatchGrid]`, records of a group and a coalescing node that counts records without values were compiled and not run.

### Graphics APIs

`--target` names the graphics API a shader build is for, always with its version. The version says which versions of the shader language the API takes, so a shader that is built for an API runs on every device and driver of that API. `cs2x targets` prints the same table.

| `--target` | API | Compiler | `--arch` it takes | `--arch` without the option |
|---|---|---|---|---|
| `d3d-8` | Direct3D 8 | `fxc` | `hlsl-1.1` | `hlsl-1.1` |
| `d3d-8.1` | Direct3D 8.1 | `fxc` | `hlsl-1.1`, `hlsl-1.2`, `hlsl-1.3`, `hlsl-1.4` | `hlsl-1.4` |
| `d3d-9` | Direct3D 9 | `fxc` | `hlsl-1.1`, `hlsl-1.2`, `hlsl-1.3`, `hlsl-1.4`, `hlsl-2.0`, `hlsl-2.b`, `hlsl-2.a`, `hlsl-3.0` | `hlsl-3.0` |
| `d3d-10` | Direct3D 10 | `fxc` | `hlsl-4.0` | `hlsl-4.0` |
| `d3d-10.1` | Direct3D 10.1 | `fxc` | `hlsl-4.0`, `hlsl-4.1` | `hlsl-4.1` |
| `d3d-11` | Direct3D 11 | `fxc` | `hlsl-4.0`, `hlsl-4.1`, `hlsl-5.0` | `hlsl-5.0` |
| `d3d-12` | Direct3D 12 | `fxc` up to `hlsl-5.1`, `dxc` from `hlsl-6.0` on | `hlsl-5.0`, `hlsl-5.1`, `hlsl-6.0` to `hlsl-6.9` | `hlsl-6.0` with `dxc`, `hlsl-5.0` with `fxc` |
| `vulkan-1.0`, `vulkan-1.1`, `vulkan-1.2`, `vulkan-1.3` | Vulkan | `dxc` | `hlsl-6.0` to `hlsl-6.9` | `hlsl-6.0` |
| `vulkan-1.0`, `vulkan-1.1`, `vulkan-1.2`, `vulkan-1.3`, `vulkan-1.4` | Vulkan | `glslc` | `glsl-4.20` to `glsl-4.60`, `glsl-es-3.10`, `glsl-es-3.20` | `glsl-4.50` |
| `opengl-2.0` | OpenGL 2.0 | `driver` | `glsl-1.10` | `glsl-1.10` |
| `opengl-2.1` | OpenGL 2.1 | `driver` | `glsl-1.10`, `glsl-1.20` | `glsl-1.20` |
| `opengl-3.0` | OpenGL 3.0 | `driver` | `glsl-1.10`, `glsl-1.20`, `glsl-1.30` | `glsl-1.30` |
| `opengl-3.1` | OpenGL 3.1 | `driver` | `glsl-1.30`, `glsl-1.40` | `glsl-1.40` |
| `opengl-3.2` | OpenGL 3.2 | `driver` | `glsl-1.40`, `glsl-1.50` | `glsl-1.50` |
| `opengl-3.3` | OpenGL 3.3 | `driver` | `glsl-1.40`, `glsl-1.50`, `glsl-3.30` | `glsl-3.30` |
| `opengl-4.0` | OpenGL 4.0 | `driver` | `glsl-1.40` to `glsl-4.00` | `glsl-4.00` |
| `opengl-4.1` | OpenGL 4.1 | `driver` | `glsl-1.40` to `glsl-4.10` | `glsl-4.10` |
| `opengl-4.2` | OpenGL 4.2 | `driver` | `glsl-1.40` to `glsl-4.20` | `glsl-4.20` |
| `opengl-4.3` | OpenGL 4.3 | `driver` | `glsl-1.40` to `glsl-4.30` | `glsl-4.30` |
| `opengl-4.4` | OpenGL 4.4 | `driver` | `glsl-1.40` to `glsl-4.40` | `glsl-4.40` |
| `opengl-4.5` | OpenGL 4.5 | `driver` | `glsl-1.40` to `glsl-4.50` | `glsl-4.50` |
| `opengl-4.6` | OpenGL 4.6 | `driver` | `glsl-1.40` to `glsl-4.60` | `glsl-4.60` |
| `gles-2.0` | OpenGL ES 2.0 | `driver` | `glsl-es-1.00` | `glsl-es-1.00` |
| `gles-3.0` | OpenGL ES 3.0 | `driver` | `glsl-es-1.00`, `glsl-es-3.00` | `glsl-es-3.00` |
| `gles-3.1` | OpenGL ES 3.1 | `driver` | `glsl-es-1.00`, `glsl-es-3.00`, `glsl-es-3.10` | `glsl-es-3.10` |
| `gles-3.2` | OpenGL ES 3.2 | `driver` | `glsl-es-1.00`, `glsl-es-3.00`, `glsl-es-3.10`, `glsl-es-3.20` | `glsl-es-3.20` |
| `metal-1.1` | Metal 1.1 of OS X 10.11 | `metal` | `msl-1.1` | `msl-1.1` |
| `metal-1.2` | Metal 1.2 of macOS 10.12 | `metal` | `msl-1.1`, `msl-1.2` | `msl-1.2` |
| `metal-2.0` | Metal 2.0 of macOS 10.13 | `metal` | `msl-1.1` to `msl-2.0` | `msl-2.0` |
| `metal-2.1` | Metal 2.1 of macOS 10.14 | `metal` | `msl-1.1` to `msl-2.1` | `msl-2.1` |
| `metal-2.2` | Metal 2.2 of macOS 10.15 | `metal` | `msl-1.1` to `msl-2.2` | `msl-2.2` |
| `metal-2.3` | Metal 2.3 of macOS 11 | `metal` | `msl-1.1` to `msl-2.3` | `msl-2.3` |
| `metal-2.4` | Metal 2.4 of macOS 12 | `metal` | `msl-1.1` to `msl-2.4` | `msl-2.4` |
| `metal-3.0` | Metal 3.0 of macOS 13 | `metal` | `msl-1.1` to `msl-3.0` | `msl-3.0` |
| `metal-3.1` | Metal 3.1 of macOS 14 | `metal` | `msl-1.1` to `msl-3.1` | `msl-3.1` |
| `metal-3.2` | Metal 3.2 of macOS 15 | `metal` | `msl-1.1` to `msl-3.2` | `msl-3.2` |
| `metal-4.0` | Metal 4.0 of macOS 26 | `metal` | `msl-1.1` to `msl-4.0` | `msl-4.0` |
| `metal-4.1` | Metal 4.1 of macOS 27 | `metal` | `msl-1.1` to `msl-4.1` | `msl-4.1` |

- **The name is always the API and its version**: `d3d-11`, `vulkan-1.2`, `opengl-3.3`, `gles-3.0`, `metal-2.3`. A name without a version (`--target d3d`) is refused with the versions the API has. OpenGL ES is an API of its own, `gles`, and not a kind of `opengl`.
- **A platform that is named has to have the API** (`--platform`): options that do not go together are an error, so `--platform linux-standard-6 --target d3d-11` is refused, and so is the API a build has without `--target` (`--platform linux-standard-6 --compiler dxc` is a build for `d3d-12`). The message says which systems have the API and what the compiler builds for the platform: "option '--target d3d-11' is not for the platform 'linux-standard-6' (...): Direct3D 11 is for Windows Vista and later. For linux-standard-6, the target hlsl builds: vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3. Without --platform a shader build is held to no system."

  | `--target` | The systems that have it |
  |---|---|
  | `d3d-8`, `d3d-8.1`, `d3d-9` | Windows (`win-xp` and later) |
  | `d3d-10`, `d3d-10.1`, `d3d-11` | Windows Vista and later (Direct3D 11 with the Platform Update of Windows Vista) |
  | `d3d-12` | Windows 10 and later |
  | `vulkan-1.0` to `vulkan-1.4` | Windows 7 and later, Linux, and macOS with MoltenVK, a library a program brings that runs Vulkan on Metal |
  | `opengl-2.0`, `opengl-2.1`, `opengl-3.2`, `opengl-3.3`, `opengl-4.0`, `opengl-4.1` | Windows, Linux and macOS |
  | `opengl-3.0`, `opengl-3.1`, `opengl-4.2` to `opengl-4.6` | Windows and Linux: macOS has OpenGL 2.1 and, in the core profile, 3.2 to 4.1 |
  | `gles-2.0` to `gles-3.2` | Windows and Linux, whose drivers have it, and macOS with ANGLE, a library a program brings |
  | `metal-1.1` to `metal-2.3` | macOS: each from an OS X or macOS before 11 on (10.11 to 10.15, and 11 for `metal-2.3`), so every macOS platform has them |
  | `metal-2.4`, `metal-3.0`, `metal-3.1`, `metal-3.2`, `metal-4.0`, `metal-4.1` | macOS 12, 13, 14, 15, 26 and 27 and later, in that order: `macos-12` has up to `metal-2.4`, `macos-27` all of them |

  A system has an API when a program of that system can use it there: in the system, in the drivers of its graphics hardware, or in a library made for the system that the program brings. **Without `--platform`, and with `--platform auto`, a shader build is held to no system**: the compilers of shaders build for the graphics hardware and not for the machine they run on, so dxc on Linux builds for Direct3D 12, and a PC writes the sources of a shader for Metal (`--compiler metal --output-type source`). Nothing of a shader depends on the platform besides this check.

  Metal is of macOS alone, so `--compiler metal` with a Windows or a Linux platform is refused whatever the version, also for the Metal a build has without `--target`: "the graphics API 'metal-2.3', which the build has without --target, is not for the platform 'linux-standard-6' (...): Metal 2.3 of macOS 11 is for macOS 11 and later. No graphics API of the target metal is for linux-standard-6." A Mac has the Metal of its macOS and every one before it: "option '--target metal-3.0' is not for the platform 'macos-12' (macOS 12): Metal 3.0 of macOS 13 is for macOS 13 and later. For macos-12, the target metal builds: metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3, metal-2.4."
- **A version of the language the API does not take is refused**, with what the API takes and with the APIs the version is for: "option '--arch hlsl-4.0' does not go with '--target d3d-9': Direct3D 9 takes hlsl-1.1, ... and hlsl-3.0. hlsl-4.0 is for d3d-10, d3d-10.1 and d3d-11."
- **With `--target` and without `--arch`** the version of the language is the last column. For Direct3D 12 and Vulkan that is the version the compiler has without any option (`hlsl-6.0` with dxc, `hlsl-5.0` with fxc, `glsl-4.50` with glslc), which every version of the API takes; for the others it is the newest the API takes.
- **Without `--target`** the API is the oldest one of the compiler that takes the version of the language: `--compiler fxc --arch hlsl-3.0` is for `d3d-9`, `--compiler fxc` alone for `d3d-11`, `--compiler dxc` alone for `d3d-12`, `--compiler driver --arch glsl-1.20` for `opengl-2.1`, `--compiler driver --arch glsl-es-3.00` for `gles-3.0`, `--compiler glslc` for `vulkan-1.0`, `--compiler metal` for `metal-2.3` and `--compiler metal --arch msl-3.0` for `metal-3.0`. A shader for the oldest API that takes it runs on the newer ones that take the same version. `d3d-8` and `d3d-8.1` are the exception: no command line without `--target` is for them, so `--arch hlsl-1.1` alone is a shader for `d3d-9`.
- What an OpenGL takes is what its specification asks every driver to compile: the GLSL it came with and the versions before it, down to GLSL 1.10 up to OpenGL 3.0, to GLSL 1.30 in OpenGL 3.1, and to GLSL 1.40 in the core profile from OpenGL 3.2 on, which is the profile a shader of CS2X is written for. An OpenGL ES takes its own GLSL ES and every one before it.
- Direct3D 11 takes HLSL 4.0 to 5.0; `hlsl-5.1` is of Direct3D 12 alone. Direct3D 12 takes HLSL 5.0 and later.
- **The version of Vulkan is what the compiler writes the SPIR-V for**: dxc is given `-fspv-target-env=vulkan1.1` and glslc its option `target-env` with `vulkan1.1`, and the module is SPIR-V 1.0 for Vulkan 1.0, 1.3 for Vulkan 1.1, 1.5 for Vulkan 1.2 and 1.6 for Vulkan 1.3 and 1.4. **dxc writes SPIR-V for Vulkan up to 1.3, so `--compiler dxc --target vulkan-1.4` is an error** that says so and names what is built (`vulkan-1.0` to `vulkan-1.3` from HLSL, `vulkan-1.4` with `--compiler glslc`). A shader is never built for another version of an API than the command line names. A Vulkan 1.4 device runs a shader built for `vulkan-1.3`.
- The file of a shader says the API and its version (`Metadata.Api`, `ApiMajor`, `ApiMinor`), in every build.
- **A version of Metal is the Metal of one macOS**, and it takes the language of its own number and every one before it, since a later Metal compiles every earlier Metal Shading Language. **The version of Metal is the oldest macOS the library of a stage is compiled for** (`-mmacosx-version-min`): a shader for `metal-2.3` is loaded by macOS 11 and every later one, and a shader for `metal-3.1` by macOS 14 and later, whatever version of the language it is written in. There is no `metal-1.0`: the first Metal of the Mac is 1.1.
- **Direct3D 8 (`d3d-8`, `d3d-8.1`) is built only when it is named, because its vertex program is not the one of Direct3D 9.** Direct3D 8 has the first shader model: vertex shaders 1.1 with pixel shaders 1.1 (`d3d-8`, `hlsl-1.1`), and from Direct3D 8.1 on the pixel shaders 1.2, 1.3 and 1.4 (`d3d-8.1`, `hlsl-1.1` to `hlsl-1.4`). The HLSL that is written is the same as for `d3d-9` and fxc compiles it the same way (`vs_1_1`, `ps_1_1` to `ps_1_4`); what differs is in the file of the shader:
  - **The vertex program has no `dcl` and no `def` instructions.** fxc writes the code of Direct3D 9, where the program itself names what each input register holds (`dcl_position v0`) and sets the constant registers that hold numbers of the source (`def c0, 1, 0, 0, 0`). A vertex shader of Direct3D 8 has neither instruction: both are part of the vertex declaration the program gives `CreateVertexShader`. CS2X takes them out and leaves every other token as fxc wrote it. The pixel program is the one of Direct3D 9, byte for byte.
  - **`Location` of each element of the vertex stream is its input register** (0 to 15), which is what the vertex declaration names for it (`D3DVSD_REG(register, type)`), and -1 for an element the vertex function does not read (the declaration skips its data: `D3DVSD_SKIP`).
  - **The vertex stage lists the numbers** (`ShaderStageInfo.Literals`: `Register`, `X`, `Y`, `Z`, `W`). The program puts them into the vertex declaration (`D3DVSD_CONST(register, 1)` and the four floats) or sets them once with `SetVertexShaderConstant`. A shader that is drawn without them computes with whatever the registers hold. A register of a literal is one no constant of the shader has in the vertex stage; a constant that only the pixel function reads can have the same number, since the two stages have registers of their own.
  - `--arch-vs` and `--arch-ps` with different versions are refused, as for every API but Direct3D 9. For `hlsl-1.4` on `d3d-8.1` both stages are named by `--arch` alone: the vertex shader is 1.1 for every `hlsl-1.x`.
  - **Run on Direct3D 8.** The tests build the shader `Simple` for `d3d-8` and for `d3d-8.1` with each of its versions, create both programs on a Direct3D 8 device of the machine (`CreateVertexShader` with a vertex declaration made of the file's registers and numbers, `CreatePixelShader`), draw a triangle with them and read the pixel back: it is the texture times the vertex color, faded to the tint, which is only so when the declaration, the matrix registers, the numbers and the constants of the pixel stage are all right. The same test draws the `d3d-9` builds of every version on a Direct3D 9 device, a vertex shader of 3.0 with a pixel shader of 2.0 among them. One more test hands the vertex program of the `d3d-9` build to Direct3D 8, which refuses it (`D3DERR_INVALIDCALL`): that is why the two differ. Run on Windows 11 x64 with a GeForce RTX 3060, where Direct3D 8 is the `d3d8.dll` of Windows on the Direct3D 9 driver. Direct3D 8 is for 32-bit programs alone, so the calls are made by a small program the 32-bit Windows PowerShell compiles and runs (`Tests/Tools/Direct3DLoader`). Its numbers for Direct3D 9 are those of `d3d9.h` of the DirectX SDK of June 2010, which a test compares where that SDK is installed; the SDK has no header of Direct3D 8, whose numbers are those of `d3d8.h` of the DirectX 8.1 SDK. **Windows gives no Direct3D 8 or 9 device while the desktop of the tests is not the one on the screen**: while the screen saver runs, while the session is locked, while a prompt of Windows is up (`CreateDevice` returns `D3DERR_NOTAVAILABLE`). The tests are then skipped with a reason that begins with `NOT DRAWN` and says which of these it was, so a run that ends with no failure has drawn only if its log has no such line.
- **Every other graphics API is drawn with on a real device too.** The tests build the shader `Simple` for Direct3D 10, 10.1, 11 and 12 (with fxc and with dxc), for Vulkan 1.0 to 1.4 (with dxc and with glslc, GLSL and GLSL ES) and for every OpenGL and OpenGL ES, read the file as a program does, and draw a triangle on a device of that API with what the metadata says and nothing else: the vertex stream by its semantics or its locations, the buffer of the constants at its slot or at its set and binding, the texture and its sampler at theirs, and for an OpenGL whose GLSL has no words for them by the names (`glBindAttribLocation`, `glUniformBlockBinding`, `glUniform...`). The pixel that is read back has to be the color the test computed: the texture times the vertex color, faded to the tint. For Vulkan the validation layer of the SDK is on and has to stay silent. Direct3D and Vulkan are called by two small programs in C++ that the test run compiles with Visual C++ (`Tests/Tools/DeviceCheck`), and OpenGL through WGL, so these tests are for Windows: on another system, without Visual C++, without the Vulkan SDK or without a device of the API they are skipped with a reason that begins with `NOT DRAWN`. Run on Windows 11 x64 with a GeForce RTX 3060. Metal has tests of its own on a Mac.

### The compiler a shader version needs

A version of a shader language needs a compiler that knows it, and so does the graphics API the version is for. A compiler named alone (`--compiler fxc`) is the newest one of the machine that compiles the version. A version behind the name (`fxc-9.29`, `dxc-1.9`) names one compiler, and when that one does not compile the version the build ends with that (see "Compilers"). `cs2x toolchains` lists what the machine has.

The last column says how a row is known. **Tried** was compiled on a test machine of CS2X. **From the vendor** is what the documents of the maker of the compiler say, and no test machine has such a compiler.

| `--target` | `--arch` | The compiler it needs | How that is known |
|---|---|---|---|
| `d3d-8`, `d3d-8.1` | `hlsl-1.1` to `hlsl-1.4` | fxc 9.29, the one of the DirectX SDK of June 2010: every shader has a pixel function, and no later fxc compiles a pixel function of HLSL 1.x | Tried, see the next row |
| `d3d-9` | `hlsl-1.1` to `hlsl-1.4` | fxc 9.29 for the pixel functions (`ps_1_1` to `ps_1_4`). Any fxc for the vertex functions (`vs_1_1`): plain `--compiler fxc` gives each stage to the fxc that compiles it | Tried: the fxc of the Windows SDKs 10.0.19041, 10.0.22621 and 10.0.26100 each refuse `ps_1_1` to `ps_1_4` ("ps_1_x is no longer supported") and compile `vs_1_1`; fxc 9.29 compiles both. From the vendor: the fxc of a DirectX SDK before June 2010 compiles them too, and CS2X looks for the one of June 2010 alone |
| `d3d-9` | `hlsl-2.0`, `hlsl-2.b`, `hlsl-2.a`, `hlsl-3.0` | any fxc, 9.29 or later | Tried with fxc 9.29, 10.0.19041, 10.0.22621 and 10.0.26100 |
| `d3d-10`, `d3d-10.1`, `d3d-11`, `d3d-12` | `hlsl-4.0`, `hlsl-4.1`, `hlsl-5.0` | any fxc, 9.29 or later | Tried with the same four. On Direct3D 10 and 11 the programs of fxc 9.29 and of fxc 10.0.26100 were drawn with |
| `d3d-12` | `hlsl-5.1` | fxc 10: the fxc of a Windows 10 SDK or a later one | Tried: fxc 9.29 refuses it ("unrecognized compiler target 'vs_5_1'"), fxc 10.0.19041, 10.0.22621 and 10.0.26100 compile it. An fxc of a Windows SDK before 10.0.19041 was not tried |
| `d3d-12` | `hlsl-6.0` to `hlsl-6.9` | dxc, of the version of the language or later: dxc 1.5 for `hlsl-6.5`, dxc 1.6 for `hlsl-6.6`, dxc 1.9 for `hlsl-6.9` | Tried: dxc 1.5 (of the Windows SDK 10.0.19041, whose file has the version of that SDK: `dxc-10.0.19041`) compiles `hlsl-6.0` to `hlsl-6.5` and refuses the rest; dxc 1.6 (Windows SDK 10.0.22621) compiles up to `hlsl-6.6`; dxc 1.9 (Windows SDK 10.0.26100) and dxc 1.10 (Vulkan SDK 1.4.370) compile all ten. From the vendor: `hlsl-6.0` to `hlsl-6.4` came with dxc 1.0 to 1.4, `hlsl-6.7` with dxc 1.7 and `hlsl-6.8` with dxc 1.8, none of which a test machine has |
| `vulkan-1.0` to `vulkan-1.3` | `hlsl-6.0` to `hlsl-6.9` | a dxc that writes SPIR-V, which is the one of the Vulkan SDK and not the one of a Windows SDK, of the version of the language or later | Tried: dxc 1.10 of the Vulkan SDK 1.4.370, for each of the four. No older dxc that writes SPIR-V was tried: one that does not know the version of Vulkan it is told (`-fspv-target-env=vulkan1.3`) ends the build with its own error |
| `vulkan-1.0` to `vulkan-1.4` | `glsl-4.20` to `glsl-4.60`, `glsl-es-3.10`, `glsl-es-3.20` | glslc, of a Vulkan SDK that knows the version of Vulkan | Tried: the glslc of the Vulkan SDK 1.4.370 (shaderc v2026.5), for each of the five and every version of the language. From the vendor: glslc knows Vulkan 1.4 from shaderc v2024.4 on, and an older one refuses `vulkan-1.4` with its own error |
| `opengl-2.0` to `opengl-4.6`, `gles-2.0` to `gles-3.2` | every `glsl-` and `glsl-es-` version | none in the build. The driver of the machine a program runs on compiles the shader, so that driver has to have the OpenGL of the build. glslang, which checks the shaders in the build, is optional | Tried: the driver of an NVIDIA GeForce RTX 3060 on Windows compiled and drew every one of them, and glslang 16.7.0 (Vulkan SDK 1.4.370) read them. No other driver was tried: the tests make their context through WGL, which is Windows |
| `metal-1.1` to `metal-4.1` | `msl-1.1` to `msl-4.1` | the `metal` of an Xcode that knows the version of the language: Xcode 26 up to `msl-4.0`, Xcode 27 for `msl-4.1` | Tried: Xcode 26.1 compiles `msl-1.1` to `msl-4.0` and refuses `msl-4.1`; Xcode 27.3 compiles all of them. From the vendor: each version came with the Xcode of its macOS (`msl-2.3` Xcode 12, `msl-2.4` Xcode 13, `msl-3.0` Xcode 14, `msl-3.1` Xcode 15, `msl-3.2` Xcode 16), and no older Xcode was tried |

- **Two versions need an older compiler than the newest**: the pixel functions of `hlsl-1.1` to `hlsl-1.4` need fxc 9.29, which is why Direct3D 8 and the oldest shaders of Direct3D 9 need the DirectX SDK of June 2010 beside a Windows SDK. Nothing else does: every later compiler of the table compiles every version before its own (fxc 10 down to `hlsl-2.0`, dxc down to `hlsl-6.0`, glslc down to `glsl-4.20`, Xcode 27.3 down to `msl-1.1`).
- **One version needs a newer compiler than the oldest**: `hlsl-5.1` needs fxc 10, so the fxc of June 2010 builds for Direct3D 8 to 11, and for Direct3D 12 only as `hlsl-5.0`. A machine that has that fxc and no Windows SDK builds all of those with plain `--compiler fxc`. That choice was tested by its rule alone (`HlslToolchain.FxcFor`): every test machine with the fxc of June 2010 has a Windows SDK too, and there the same builds were made with `--compiler fxc-9.29`.
- CS2X does not ask a compiler what it compiles. It knows two things itself: an fxc of a Windows SDK is never given a pixel function of HLSL 1.x, and fxc 9.29 is never given `hlsl-5.1`. Anything else a compiler is too old for, the compiler refuses itself: its error is passed on, and the build ends with exit code 3.
- **The stages of ray tracing are compiled as a library** (`lib_6_3` to `lib_6_9`, "Ray tracing stages"), by a dxc of the version of the language or later, as every shader of HLSL 6. Tried: dxc 1.10 of the Vulkan SDK 1.4.370, for Direct3D 12 and for Vulkan 1.2 and 1.3. The dxc of a Windows SDK was not tried with a library.
- **The nodes of a work graph are compiled as a library too** (`lib_6_8`, `lib_6_9`, "Work graphs"), by a dxc that knows HLSL 6.8: dxc 1.8 is the first, by the documents of Microsoft. Tried: dxc 1.10 of the Vulkan SDK 1.4.370, for Direct3D 12.

### Target extensions

`--target-extension <name>[,<name>...]` turns on what a target writes only when it is named. An extension is a part of a language or of a graphics API that its specification lets an implementation leave out: whether a shader with it runs depends on the hardware or its driver. So every extension is off without the option, a build without it runs wherever its target does, and what an extension allows is a compiler error that names it. `cs2x targets` lists the extensions of each target.

There are three kinds, and `cs2x targets` lists them all.

**The limits of GLSL ES 1.00** (target `glsl`, `--arch glsl-es-1.00`), which no `#extension` of GLSL stands for:

| `--target-extension` | What it allows |
|---|---|
| `gles-dynamic-loop` | A `for` loop of any form. Without it a `for` is the loop every OpenGL ES 2.0 runs: one counter of the type `int` or `float`, declared in the header with a constant (`int i = 0`), compared there with a constant (`<`, `<=`, `>`, `>=`, `==`, `!=`, the counter on the left), stepped there by `++`, `--`, `+= constant` or `-= constant`, and not assigned or passed as `ref` or `out` in the body. |
| `gles-while-loop` | `while` and `do` loops. |
| `gles-dynamic-index` | An index of an array, a vector or a matrix that is made of more than constants and counters of `for` loops of the form above (`weights[i + 1]` in such a loop is one of those; `weights[Pick]` with a constant of the shader is not). Without it only a constant of the shader (a uniform) takes any index, and only in what the vertex function alone runs. |

**Extensions of GLSL that give an old version what later versions have always** (target `glsl`). With the name, each stage that uses it asks for the extension (`#extension <name> : require`), so a driver without it refuses the shader when it is loaded:

| `--target-extension` | For | What it allows | Written with |
|---|---|---|---|
| `gles-derivatives` | `glsl-es-1.00` | `Ddx`, `Ddy`, `Fwidth` | `GL_OES_standard_derivatives` |
| `gles-texture-lod` | `glsl-es-1.00` | `SampleLevel` in what the pixel function runs, and `SampleGrad`, of a `Texture2D` and a `TextureCube` | `GL_EXT_shader_texture_lod`: `texture2DLodEXT`, `texture2DGradEXT`, `textureCubeLodEXT`, `textureCubeGradEXT` |
| `gles-frag-depth` | `glsl-es-1.00` | a pixel function that writes the depth (`SV_Depth`) | `GL_EXT_frag_depth`: `gl_FragDepthEXT` |
| `gles-draw-buffers` | `glsl-es-1.00` | a pixel function that writes more than one color | `GL_EXT_draw_buffers`: `gl_FragData[n]` |
| `gles-texture-3d` | `glsl-es-1.00` | `Texture3D`, with `Sample`, `SampleBias`, and `SampleLevel` in what the vertex function runs | `GL_OES_texture_3D`: `sampler3D`, `texture3D`, `texture3DLod` |
| `gles-geometry` | `glsl-es-3.10`, for OpenGL ES | a geometry function (`[Geometry]`; "Geometry functions") | `GL_EXT_geometry_shader`, in the geometry stage |
| `gles-tessellation` | `glsl-es-3.10`, for OpenGL ES | a hull and a domain function (`[Hull]`, `[PatchConstant]`, `[Domain]`; "Hull and domain functions") | `GL_EXT_tessellation_shader`, in the hull and the domain stage |
| `opengl-texture-lod` | `glsl-1.10`, `glsl-1.20` | `SampleLevel` in what the pixel function runs, and `SampleGrad`, of a `Texture2D`, a `Texture3D` and a `TextureCube` | `GL_ARB_shader_texture_lod`: `texture2DLod`, `texture2DGradARB` and those of the other kinds |
| `opengl-gpu-shader4` | `glsl-1.10`, `glsl-1.20` | `&`, `\|`, `^`, `~`, `<<`, `>>` of an `int`; `SV_VertexID` and `SV_InstanceID`; `Load` of a `Texture2D` and a `Texture3D` | `GL_EXT_gpu_shader4`: `gl_VertexID`, `gl_InstanceID`, `texelFetch2D`, `texelFetch3D` |

**Features a device may lack** (targets `hlsl` and `glsl`): a type the graphics API computes with, or a function it runs, only on a device that has a feature for it. The compilers take such a shader without a word, and a device without the feature does not create it. Nothing in the shader differs with the name: the program has to ask the device for the feature before it loads the shader.

| `--target-extension` | For | What it allows | The feature of the device |
|---|---|---|---|
| `d3d-double` | `hlsl`, Direct3D with HLSL 5.0 and later | `double` | Direct3D 11: `D3D11_FEATURE_DOUBLES`. Direct3D 12: `DoublePrecisionFloatShaderOps` |
| `d3d-int64` | `hlsl`, Direct3D with HLSL 6.0 and later | `long`, `ulong` | Direct3D 12: `Int64ShaderOps` |
| `vulkan-double` | `hlsl` with `dxc`, and `glsl` with `glslc` | `double` | `shaderFloat64`, which the program also turns on when it makes the device |
| `vulkan-int64` | `hlsl` with `dxc` | `long`, `ulong` | `shaderInt64`, the same way |
| `vulkan-geometry` | `hlsl` with `dxc`, and `glsl` with `glslc` | a geometry function (`[Geometry]`; "Geometry functions") | `geometryShader`, the same way |
| `vulkan-tessellation` | `hlsl` with `dxc`, and `glsl` with `glslc` | a hull and a domain function (`[Hull]`, `[PatchConstant]`, `[Domain]`; "Hull and domain functions") | `tessellationShader`, the same way |
| `d3d-mesh-shader` | `hlsl`, Direct3D 12 with HLSL 6.5 and later | a mesh and an amplification function (`[Mesh]`, `[Amplification]`; "Mesh and amplification functions") | `MeshShaderTier` of `D3D12_FEATURE_D3D12_OPTIONS7` |
| `vulkan-mesh-shader` | Vulkan 1.2 and later: `hlsl` with `dxc`, HLSL 6.5 and later, and `glsl` with `glslc`, GLSL 4.50 and 4.60 | a mesh and an amplification function, the same | the extension `VK_EXT_mesh_shader` with its features `meshShader` and `taskShader`, which the program turns on when it makes the device. The GLSL asks for `GL_EXT_mesh_shader` |
| `d3d-ray-tracing` | `hlsl`, Direct3D 12 with HLSL 6.3 and later | the stages of ray tracing (`[RayGeneration]`, `[Miss]`, `[ClosestHit]`, `[AnyHit]`, `[Intersection]`, `[Callable]`; "Ray tracing stages") and, from HLSL 6.5 on, a ray a function traces (`RayQuery`; "Ray queries") | `RaytracingTier` of `D3D12_FEATURE_D3D12_OPTIONS5`: `D3D12_RAYTRACING_TIER_1_0` or more for the stages, `D3D12_RAYTRACING_TIER_1_1` or more for a ray query |
| `vulkan-ray-query` | Vulkan 1.2 and later: `hlsl` with `dxc`, HLSL 6.3 and later, and `glsl` with `glslc`, GLSL 4.60 | a ray a function traces (`RayQuery`; from HLSL 6.5 on), and from HLSL every scene the stages of ray tracing name, in whose SPIR-V dxc names ray queries | the extensions `VK_KHR_ray_query` and `VK_KHR_acceleration_structure` with their features `rayQuery` and `accelerationStructure`, which the program turns on when it makes the device. The GLSL asks for `GL_EXT_ray_query` |
| `vulkan-ray-tracing` | Vulkan 1.2 and later: `hlsl` with `dxc`, HLSL 6.3 and later, and `glsl` with `glslc`, GLSL 4.60 | the stages of ray tracing ("Ray tracing stages") | the extensions `VK_KHR_ray_tracing_pipeline` and `VK_KHR_acceleration_structure` with their features `rayTracingPipeline` and `accelerationStructure`, which the program turns on when it makes the device. The GLSL asks for `GL_EXT_ray_tracing` in the source of each function |
| `d3d-work-graphs` | `hlsl`, Direct3D 12 with HLSL 6.8 and later | the nodes of a work graph (`[Node]`; "Work graphs") | `WorkGraphsTier` of `D3D12_FEATURE_D3D12_OPTIONS21` |
| `vulkan-vertex-stores` | Vulkan: `hlsl` with `dxc`, and `glsl` with `glslc` | a vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes ("Buffers of elements and textures a shader writes") | the feature `vertexPipelineStoresAndAtomics`, which the program turns on when it makes the device |
| `vulkan-fragment-stores` | Vulkan: `hlsl` with `dxc`, and `glsl` with `glslc` | a pixel function that uses a buffer or a texture the shader writes | the feature `fragmentStoresAndAtomics`, the same way |
| `opengl-vertex-storage` | `glsl` with `driver`, for OpenGL (not OpenGL ES) | a vertex, a hull, a domain or a geometry function that uses a buffer of elements or a texture the shader writes | no extension of OpenGL: the limit of the function is above 0 (`GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS`, `GL_MAX_VERTEX_IMAGE_UNIFORMS`, and `GL_MAX_TESS_CONTROL_...`, `GL_MAX_TESS_EVALUATION_...`, `GL_MAX_GEOMETRY_...` for the other stages), which `glGetIntegerv` says. Eight of a kind for a shader, at the slots 0 to 7, as for a pixel function. Tried with the compilers alone (dxc, glslc, glslang); no device has drawn with a vertex or a pixel function that writes |

- **They are the limits of GLSL ES 1.00.** Appendix A of its specification ("Limitations for ES 2.0") lists what OpenGL ES 2.0 hardware may refuse, and lets hardware take more "without the use of an extension": the language has no word for it, so CS2X has. WebGL 1 refuses all of it, and OpenGL ES 2.0 hardware may; the drivers of a desktop and glslang take all of it. A shader for WebGL 1 is built without these extensions.
- **The errors are of the build, not of the code analyzers**: the same C# is built for versions that have all of it always, so nothing is reported while the code is written. A build for `glsl-es-1.00` reports every use at once, each with its file and line (CS2X9001), and nothing is written:

  ```
  Shaders.cs(82,13): error CS2X9001: Shader 'Limits.Refused': in 'Refused.Whiles': a 'while' loop is used. GLSL ES 1.00 lets graphics hardware refuse 'while' and 'do' (appendix A of its specification): the one loop every OpenGL ES 2.0 runs is a 'for' that counts to a constant. Write the loop as such a 'for' with a 'break' in it, or add '--target-extension gles-while-loop', which builds it as it is, for the hardware that takes it.
  ```

- **What counts as a constant** is what the GLSL has as one: a number, a `const`, a `static readonly` field of a number (written as `const`), the length of an array (written as its number), and operators and conversions of those. A parameter and a local are no constants, whatever they hold.
- **With one of the three limits the shader is written as it is**, and the source names no `#extension`: these are extensions of CS2X, and the GLSL is still only what the specification of its version has.
- **Every other version has what an extension gives always, or never**, so an extension named for one of them is an error: "extension 'gles-while-loop' (--target-extension) is for glsl-es-1.00 alone, and the build is for glsl-3.30." The same for a feature of another graphics API: "extension 'd3d-double' (--target-extension) is for Direct3D alone, and the build is for vulkan-1.2 (Vulkan 1.2)". A name the target does not have is refused with the names it has, and the option with a target that has no extensions (`c`, `java`, `metal`, ...) with the targets that have some: "option '--target-extension vulkan-double' is not for the target 'metal', which has no extensions." The Metal target has none so far: it writes nothing a Mac of its version may lack.
- **A use without its extension is an error that names it**, in a build for the version the extension is for:

  ```
  Shaders.cs(74,19): error CS2X9001: Shader 'Extensions.Extended': in 'Extended.Pixel': 'Shader.Fwidth' is used, a slope. GLSL ES 1.00 has that by the extension GL_OES_standard_derivatives only, which not all graphics hardware has. Do without it, or add '--target-extension gles-derivatives', which writes it with '#extension GL_OES_standard_derivatives : require', for the hardware that has the extension.
  ```

- **A vertex function reads a level of a texture in every version** (`SampleLevel`: `texture2DLod` before GLSL 1.30 and GLSL ES 3.00), so that needs no extension. Whether the hardware reads a texture in a vertex function at all is its own matter (`GL_MAX_VERTEX_TEXTURE_IMAGE_UNITS` may be 0 in OpenGL ES 2.0).
- **What no extension CS2X writes gives**: in `glsl-es-1.00`, `SampleLevel` of a `Texture3D` in a pixel function and its `SampleGrad` (neither extension has the function); `Texture2DArray` before GLSL 1.30 and GLSL ES 3.00; and `uint` before them. `GL_EXT_gpu_shader4` has unsigned integers, but no conversion between them and any other type (its issue 6 leaves that for later), so a cast of C# could not be written by its specification. Those stay errors of the version.
- **glslang does not know every extension.** The one of the Vulkan SDK 1.4 knows neither `GL_EXT_gpu_shader4` nor `GL_EXT_draw_buffers` in GLSL ES 1.00. A shader that asks for one of them is written unchecked, and the build says so in a warning: the driver is then the first to compile it.
- **OpenGL has no name for `double`**: OpenGL 4.0 and later compute with doubles always, so a build for it needs none. `double` and `long` in a build for Direct3D or Vulkan without the name are errors of the build (the HLSL target reports the first one it writes).
- The loop CS2X writes for a function with several returns is a `for` that counts to 1 in GLSL ES 1.00, so it needs no extension.

### The Micro runtime (C target)

A C program without a garbage collector. An object is allocated with the C library (`calloc`) where the program makes it and lives until the program frees it with `GC.Free`. It is meant for small devices later, and it works on every platform of the C target today.

A program has it by referencing the core library `CS2X.CoreLib.C.Micro` in place of `CS2X.CoreLib.C`, and the analyzer `CS2X.Analyzer.C.Micro` to see its errors in an IDE. `cs2x` needs no option: it sees the core library, checks the program with the rules of the runtime (`SPEC.md`, "The Micro runtime (C target)") and builds it with the runtime's own native files. `Tests/Micro/Directory.Build.props` is a project file set up that way.

```
<ProjectReference Include="..\CS2X.CoreLib.C.Micro\CS2X.CoreLib.C.Micro.csproj" />
<ProjectReference Include="..\CS2X.Analyzer.C.Micro\CS2X.Analyzer.C.Micro.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
```

```
int[] numbers = new int[4];              // the program's: it stored the array
string text = 42.ToString();             // a new string, the program's to free
Console.WriteLine(text);
Console.WriteLine("sum: " + (1 + 2));    // the compiler's: nothing took the strings, so it frees them
GC.Free(text);
GC.Free(numbers);
```

An object has one of two owners. What the program stores (in a variable, a field, an element) is the program's, which frees it with `GC.Free`. What an expression makes and gives to no one (`a + b + c`, `Print(value.ToString())`, `Take(new Item())`, an interpolated string, the array of a `params` call) is the compiler's, which frees it when the expression has been evaluated. `SPEC.md` has the rules.

| Member | What it does |
|---|---|
| `GC.Free(object)` | Frees one object: an instance, an array, a string or a delegate. `null` and a string literal do nothing, so a string can be freed without knowing where it came from. Only the object itself is freed, not what its fields refer to. |
| `GC.GetLiveObjectCount()` | How many objects the program has made and not freed yet. A program that prints it before it ends shows what it leaked. |
| `[CS2X.ReturnsNew]` | On a method: it returns a new object, which the caller owns. |
| `[CS2X.Keeps]` | On a parameter: the method keeps the object it is given, or frees it. A new object written as that argument is not freed by the compiler. |

Nothing else is checked when the program runs. Freeing an object twice, using it after it was freed and freeing something that is no object the program made are undefined behaviour, as with `free` in C. An object the compiler owns is lent for its expression: a method that stores what it was lent, without `[CS2X.Keeps]` on the parameter, holds a freed object afterwards.

What is in its core library: the primitive types, `String` (every method that makes a string is marked `[CS2X.ReturnsNew]` and always returns a new one, `Concat` with an empty side and `Substring` of the whole text included; `String.Copy` makes a copy), arrays with `Array.Resize` (`realloc`), `Array.Copy` and `Clone`, `List<T>`, `Dictionary<TKey, TValue>`, `System.Threading`, delegates, tuples, nullable value types, `Math`, `Console`, `Environment.Exit` and the exceptions. An exception has a message and nothing else. Nothing catches one: the runtime has no `catch`, and a `throw` prints `Unhandled exception. <type>: <message>` on standard error and ends the program with exit code 1. `try` with `finally`, and `using`, are plain statements that run their block on every other way out, so the generated C has no `setjmp` and no exception frame. What is not there yet: `HashSet`, `Parallel`, the vector types, `Random`, `Stopwatch`, files, `Encoding` and `String.Format`.

`List<T>` is the list of the other core libraries without the interfaces: `Add`, `Insert`, `RemoveAt`, `Remove`, `Clear`, `Contains`, `IndexOf`, the indexer, `Count`, `ToArray` (a new array, the caller's), `GetBackingArray` and `foreach`. Its array has spare capacity that doubles. It owns its array and nothing else: `Dispose()` frees the array and the list itself, so a list is freed with `list.Dispose()` or by a `using` statement, and not with `GC.Free`, which would leave the array. Items that are objects are the program's, which frees them before the list; `Add` and `Insert` keep what they are given (`list.Add(new Item())`). `Tests/Micro/Lists` shows each case.

`Dictionary<TKey, TValue>` is the hash table of the C target in its speed layout: `Add`, `TryAdd`, the indexer, `ContainsKey`, `ContainsValue`, `TryGetValue`, `GetValueOrDefault`, `Remove`, `Clear`, `EnsureCapacity`, `TrimExcess`, `Count`, `Keys`, `Values`, `GetBackingArray` and `foreach`. It owns its two arrays and nothing else, and `Dispose()` frees them and the dictionary, as with a list. Keys and values that are objects are the program's:

- `Add`, `TryAdd` and the indexer keep the key and the value (`counts.Add("key" + i, i)`).
- A key that is only looked up is lent, and the compiler frees a new one after the call (`counts["key" + i]`, `ContainsKey(a + b)`).
- `Remove(key, out storedKey, out value)` gives the key and the value the dictionary had, so that both can be freed. A value that is replaced is read first and freed by the program.
- A new key written to `Add`, `TryAdd` or the indexer that the dictionary has already is stored nowhere and is left: make it in a variable, and free it when `TryAdd` returns false.
- Before `Dispose`, a program frees the keys and values that are objects (`foreach` over `Keys` or `Values`).

`Tests/Micro/Dictionaries` shows each case.

Threads are those of the platform, as on the C target: `Thread`, `lock`, `Lock`, `Monitor` (`Enter`, `Exit`, `TryEnter`, `Wait`, `Pulse`, `PulseAll`), `ManualResetEvent`, `AutoResetEvent`, `EventWaitHandle`, `ManualResetEventSlim`, `Interlocked`, `Volatile`, `volatile` fields and `[ThreadStatic]`. A program that cannot start a thread pays nothing for them.

- A `Thread` keeps the delegate it is made with. `thread.Dispose()` frees the delegate and the thread, once the thread has ended (`Join` has returned) or when it was never started. A thread that is freed while it runs is a mistake nothing finds.
- A `Lock` and an event are freed with `Dispose()`. The lock of any other object (`lock (x)`, `Monitor`) is kept by the runtime and costs the program nothing to free.
- What a thread allocates is the program's, whichever thread frees it. `GC.Free` and `GC.GetLiveObjectCount` may be called from every thread.
- What the thread runtime allocates for itself is not counted by `GC.GetLiveObjectCount`: the object of the first thread (`Thread.CurrentThread` there, which the program must not free) and the `[ThreadStatic]` fields of each thread, which are freed when the thread ends.
- Something a thread throws ends the program.
- On a platform without threads (`asmjs`) the threads of a program are emulated on one thread, in the nested kind, which reports at run time what it cannot run. That is the only kind of emulation this runtime has: `--thread-emulation` and `--thread-emulation=nested` give it on a platform that takes the option, and `--thread-emulation=stackful` is refused (`CS2X3001`).

`Tests/Micro/Threads` shows each case. It was run with Clang and Visual C++ on Windows, with real threads on `wasm-2.0`, `nacl-37` for x64 and `pnacl-37` (the last two also in Chrome), and with emulated threads on `asmjs` in Firefox. `nacl-37` for x86 is built and not run on a 64-bit machine. For `asmjs` a program is built in every test run and run in Firefox only, when `CS2X_FIREFOX` names one.

**A library.** A Micro program is built as a library as every C program is (`--output-type library` or `library-source`, `--output-library`; "A library of the C target"): `CS2X_Main`, `CS2X_Shutdown`, `cs2x_thread_detach` and the exported methods, with `cs2x_library.h` of this runtime, which declares the same three functions. What differs:

- **Something that is thrown in an exported method ends the program**, the host with it, as everywhere in this runtime.
- **A thread of the host has what a thread of the program has from its first call on**: its `[ThreadStatic]` fields, what it waits with and a `Thread` (`Thread.CurrentThread`, a background thread with a `ManagedThreadId` from 0x40000000 on). They are the runtime's, like those of the first thread: not counted by `GC.GetLiveObjectCount`, and not for the program to free. **Nothing frees them by itself**, since the runtime has no collector and nothing tells it that a thread of the host has ended: a host calls `cs2x_thread_detach` on a thread that will not call again, and what is kept for a thread that ends without it stays until the process ends. The `Thread` of a thread of the host is gone once that thread has detached; a program does not keep it.
- **An object an exported method makes is the program's**, whichever thread of the host the method ran on: it is freed by the program, on any thread.
- On `asmjs`, the one platform where the threads of a Micro program are emulated, the host calls on the thread that runs `CS2X_Main`.

`Tests/Libraries/MicroCalled` is such a library: a host in C calls it from four threads at once and from twenty short ones while a thread of the program works, and the program has no object left when it ends. It was run with Clang and Visual C++ on Windows as a dynamic and as a static library, and as strict C89 with Clang.

Every option of the C target works as before, the checks included. `--gc boehm`, `--bdwgc` and `--gc-min-allocation` are for a collector and are refused for a Micro program (`CS2X3001`). `--collections` changes nothing: `List<T>` and `Dictionary<TKey, TValue>` have one layout there.

## Platforms

A platform is what the program runs on: a system or a host, named with `--platform`. Where its programs are machine code, the processor is named beside it with `--arch`: `cs2x MyApp --platform win-11 --arch arm64`. A platform no processor runs the programs of has the architecture `none`, with `--arch none` or without the option.

The version of a language is not a platform. It is part of the name of the compiler (`--compiler javac-25`, `cpython-2.7`) or of the architecture (`--arch hlsl-3.0`, `--arch glsl-3.30`, `--arch msl-2.3`). The one exception is JavaScript, whose platform is the level of the language (`es6`): an engine runs a JavaScript program, not a system.

The systems of the first table are the platforms of the targets `c`, `java`, `python`, `hlsl`, `glsl` and `metal`. Its columns say what a C program gets. A Java program is for one of these systems and one of its processors, as a C program is. A Python program for one of these systems is for no processor (`--arch none`), and a shader has the architecture `hlsl`, `glsl` or `msl`.

| Platform | System | `--arch` | C standard | CPU features the compiler may use |
|---|---|---|---|---|
| `win-xp` | Windows XP | `x86` | C89 | none beyond x86 |
| `win-xp` | Windows XP Professional x64 Edition | `x64` | C89 | none beyond x64 |
| `win-vista` | Windows Vista | `x64`, `x86` | C89 | none beyond the processor |
| `win-7` | Windows 7 (with Service Pack 1) | `x64`, `x86` | C11 | none beyond the processor |
| `win-8` | Windows 8 | `x64`, `x86` | C11 | SSE2 |
| `win-10` | Windows 10 | `x64` | C11 | SSE2, CMPXCHG16b, LAHF/SAHF, PrefetchW |
| `win-10` | Windows 10 | `x86` | C11 | SSE2 |
| `win-10` | Windows 10 | `arm64` | C11 | none beyond ARM64 |
| `win-11` | Windows 11 | `x64` | C11 | SSE2, SSE4.1, CMPXCHG16b, LAHF/SAHF, PrefetchW |
| `win-11` | Windows 11 | `arm64` | C11 | ARMv8.1 atomics |
| `linux-standard-6` | Linux with a standard kernel and C library, as on a PC, kernel 6 and later | `x64`, `arm64`, `riscv64` | C11 | none beyond the processor (RISC-V: `rv64gc`) |
| `linux-standard-7` | the same, kernel 7 and later | `x64`, `arm64`, `riscv64` | C11 | the same |
| `linux-embedded-6` | Linux on an embedded device, kernel 6 and later | `x64`, `arm64`, `riscv64` | C11 | the same |
| `linux-embedded-7` | the same, kernel 7 and later | `x64`, `arm64`, `riscv64` | C11 | the same |
| `macos-11` | macOS 11 and later | `x64` (a Mac with an Intel processor), `arm64` (Apple silicon) | C11 | what Apple's Clang uses for every Mac with that processor |
| `macos-12` | macOS 12 and later | `x64`, `arm64` | C11 | the same |
| `macos-13` | macOS 13 and later | `x64`, `arm64` | C11 | the same |
| `macos-14` | macOS 14 and later | `x64`, `arm64` | C11 | the same |
| `macos-15` | macOS 15 and later | `x64`, `arm64` | C11 | the same |
| `macos-26` | macOS 26 and later | `x64`, `arm64` | C11 | the same |
| `macos-27` | macOS 27 and later | `arm64` | C11 | the same |

- **A name is a system and never says the processor.** `--arch` names it: `x64`, `x86`, `arm64` or `riscv64` (see the option for the other spellings it takes). Without `--arch` the program is for the processor of the machine that builds it. A platform and a processor it does not have are an error that lists its processors: `cs2x: platform 'win-11' is not for x86 (--arch). It is for x64, arm64.` Windows 11 has no 32-bit edition. `--arch` is an error for a platform whose programs are for no processor (`wasm-2.0`, `asmjs`, `pnacl-37`, and every platform of the other targets). `cs2x` writes the two together where it names one profile, as in `cs2x platforms` and in a message: `win-11 arm64`.
- **`--platform auto` is the default**: the platform of the machine that builds, which is the newest platform in the list that is not newer than its system. A command line without `--platform` means the same. With `--arch` it is that platform for the named processor. A Windows machine is the platform of its Windows (Windows 8.1 is `win-8`). A Linux machine is the standard Linux of its kernel (`linux-standard-6` with kernel 6.6, `linux-standard-7` with kernel 7.3). A Mac is the platform of its macOS (`macos-26` with macOS 26.7). A system newer than every platform of its kind is the newest one. `cs2x platforms` says which. Where the machine is none of the platforms (a system `cs2x` has no platform for, one older than every platform of it, or a processor its system has no platform for), the platform has to be named: `cs2x: the platform cannot be told from this machine (--platform auto): ... Name the platform with --platform`. For a target whose programs do not run on a machine (`js`, `java`, `python`, `brightscript`, `hlsl`), `auto` is the platform that target has for a program that names none.
  - Linux programs are built the same way for each processor, with `gcc` or `clang`. Linux on x64, on ARM64 (`aarch64`) and on 64-bit RISC-V (`riscv64`) are built and tested this way, with PortableGC and BoehmGC, with real threads, and with the SIMD of the processor where a build asks for it (SSE2 to AVX-512; NEON; the vector extension of RISC-V).
  - A Linux machine with a processor that has no platform in the list, or with a kernel before 6, is none of the platforms (`cs2x platforms` shows how it describes itself, such as `linux-6.6 x86` or `linux-5.15 x64`), and `cs2x` has no platform to build for it.
- **A version is the oldest system the program starts on, and what the program uses of the system.** Every Windows from XP to 11, every macOS from 11 to 27 and the Linux kernels 6 and 7 are platforms, so that a program can be built and tested for each. A version never limits which compiler builds it (see "Compilers").
  - A program calls the functions the system of its platform has. It does not look at run time for a function of a newer system to use it where it is there. A program for `win-xp` or `win-vista` counts the processors with `GetSystemInfo`, which counts 64 at most, and one for `win-7` or later with `GetActiveProcessorCount`, which counts all of them. So `Environment.ProcessorCount` of a program for `win-xp` is 64 on a machine with 128 processors, also when that machine runs Windows 11.
  - One function is still looked up by name, in a program for a Windows before 11: `IsWow64Process2`, which Windows has from Windows 10 version 1511 on. It is what tells a program that it was started on an ARM64 machine, and without it a program for `win-10` would run there, translated, which no CS2X program does (see below).
  - A program built with AVX (`--simd-level x86-64-v3` or `x86-64-v4`) is an error for `win-xp` and `win-vista`: Windows 7 with Service Pack 1 is the first Windows that keeps the AVX registers of a thread.
  - `win-7` is Windows 7 with Service Pack 1, which the C library of every Visual C++ that builds for Windows 7 needs as well.
  - A Linux program says so and ends, with exit code 70, on a kernel older than its platform: `CS2X: this program was built for Linux with kernel 7 or later and this system has kernel 6.6.36-generic. A CS2X program runs on the kernel version it was built for and on later ones. Build it for this kernel (cs2x --platform), or run it on a newer one.` A macOS program does the same on a macOS older than its platform (`CS2X: this program was built for macOS 27 or later and this system has macOS 26.7. ...`). Windows refuses to start such a program itself.
  - Nothing a program uses today differs between the two Linux kernels or between the macOS versions: those platforms are there for the day something does, and for the oldest system a program says it starts on.
- **Floats are the same on every processor.** ARM64 and RISC-V processors can multiply and add in one instruction that rounds once, which C# never does. `gcc` and `clang` are told not to use it (`-ffp-contract=off`) for every processor that is not x86 or x64, so a program prints the same numbers there as on x64.
- The generated C compiles as C89 for every platform. Where the table says C11, the compiler is asked for C11 and the native runtime may use it.
- A program for an older Windows, macOS or Linux kernel also starts on a newer one. An older Windows refuses to start a program made for a newer one, and a Linux or macOS program says that the system is older and ends (above).
- **A program runs only on the kind of processor it was built for.** Started on a machine with another kind (an x86 program on x64 or ARM64, an x64 program on ARM64), it says so and ends with exit code 70. No option changes that. Building for another processor is always allowed.
  - Windows, Linux and macOS programs have this check, for x86, x64 and ARM64, and Linux programs for 64-bit RISC-V. A Linux program asks the kernel (`uname`), so an x86 program started by a kernel for x64 ends this way, as it does on Windows.
  - A macOS program asks the same way. A Mac with Apple silicon can start an x64 program by translating it (Rosetta), and tells such a program that the processor is x64. So an x64 program also asks macOS whether it is being translated (`sysctl.proc_translated`), and ends this way when it is.
  - A Linux program also ends with exit code 70 on a system that says it is not Linux: `CS2X: this program was built for Linux and this system is FreeBSD. A CS2X program runs only on the system it was built for. Build it for this system (cs2x --platform), or run it on Linux.` A system that starts Linux programs and answers "Linux" is not noticed. A macOS program does the same on a system that does not say it is macOS (`uname` says "Darwin" there).
- With PortableGC a program allocates at least 1 MB between two garbage collections on Windows, Linux and macOS platforms, and at least 64 KB on hosted platforms; `--gc-min-allocation` sets another number. With BoehmGC it is 1 MB on Windows platforms and BoehmGC's own rule on Linux and macOS.
- Linux has two kinds of platform, standard and embedded, each named with the major version of the kernel (`linux-standard-6`, `linux-embedded-7`). There is no name without a version. A program for either is built with `gcc` or `clang`, as C11 and with no CPU features beyond its processor. A program that starts threads gets threads of the system (POSIX threads), PortableGC finds references by reading the stack and the registers, and `--gc boehm` is allowed.
  - `linux-standard-6` and `linux-standard-7` are a Linux with the kernel features and the C library a PC or a server has, for each processor a Linux program is built for (`--arch x64`, `arm64` or `riscv64`). Their programs always have real threads: `--thread-emulation`, of either kind, is refused for them, and the message names the embedded platform of the same kernel.
  - `linux-embedded-6` and `linux-embedded-7` are a Linux on a device, for each of those processors as well. They are the same as the standard Linux in everything but one thing: `--thread-emulation` is allowed, with both kinds. Without that option their programs have real threads too. The generated C and the build are the same for both kinds; only the comment that names the platform differs.
  - The two kinds are about what the system has and have nothing to do with processors: every processor has both, and a processor that is added gets both.
  - A Linux machine is never taken for an embedded platform, whatever its processor: a program is for one only when `--platform` names it (`--platform linux-embedded-6 --arch arm64`).
  - A program for a Linux platform of another processor than the machine's (`--platform linux-standard-6 --arch riscv64` on a machine with an x64 processor) needs a `gcc` or `clang` that builds for that processor (a cross compiler): one named with `CS2X_GCC` or `CS2X_CLANG`, or one found as `gcc` or `clang` on `PATH` ("Compilers"). `cs2x toolchains` shows which platforms each compiler it found builds for. When there is none, the compiler of the machine is refused for such a platform, with exit code 3, after the C is written. The program is then copied to a machine with that processor and run there: `--run` is for the processor of this machine.
  - Thread emulation on Linux is not tested at present: the tests that build a Linux program with emulated threads are skipped, as they are for a Windows program. They passed with `gcc` and `clang` when they last ran: for x64 before they were skipped, and for ARM64 and 64-bit RISC-V once, when the embedded platform got those processors. The hosted platforms that need thread emulation are tested with it.
- macOS has a platform for each of its versions from 11 on (`macos-11`, `macos-12`, `macos-13`, `macos-14`, `macos-15`, `macos-26`, `macos-27`; Apple went from version 15 to version 26), for each processor a Mac has: `--arch x64` for a Mac with an Intel processor and `--arch arm64` for a Mac with Apple silicon. macOS 11 is the first macOS for both, and macOS 26 is the last one for a Mac with an Intel processor, so `macos-27` is for `arm64` only. A program for a version starts on that macOS and on every later one.
  - A program for either is built with `clang`, the one of Apple's build tools, and with no other compiler (see "Compilers"). It is built as C11.
  - **A Mac builds for both.** The one Clang of Apple's build tools builds for either processor, on either Mac: `cs2x --platform macos-11 --arch arm64 -c clang` on a Mac with an Intel processor gives a program for a Mac with Apple silicon, and the other way round. The program is then copied to such a Mac and run there. `--run` is for the processor of this machine: an ARM64 program does not start on a Mac with an Intel processor, and an x64 program on a Mac with Apple silicon says that it was built for x64 and ends.
  - `cs2x` names no CPU feature for a Mac. Apple's Clang builds for what every Mac with that processor has, and `--simd-level` names more where a program is for newer ones.
  - A program that starts threads gets threads of the system (POSIX threads), PortableGC finds references by reading the stack and the registers, and `--gc boehm` is allowed, all as on Linux.
  - A program for macOS always has real threads: `--thread-emulation`, of either kind, is refused for it.
  - A Mac with a macOS older than 11 has no platform in the list: its programs are for that machine as it is, built the same way, and `cs2x platforms` shows what that is. That is not tested.
  - The macOS platforms differ in the version alone: the oldest macOS Clang is told the program is for, and the macOS the program compares with the one it is started on. They are tested on the two Macs there are, one with macOS 26 and an Intel processor and one with macOS 27 and Apple silicon: each builds every macOS platform, runs the programs of the platforms up to its own macOS, and a program for a newer macOS says there that the system is older.

### Hosted platforms

A program for a hosted platform runs inside a host: a browser, node.js, or the loader of the Native Client SDK. Pointers have 32 bits on all of them.

| Platform | What a program is | Compiler | What is built | Run here by | C standard | Threads | PortableGC finds references by |
|---|---|---|---|---|---|---|---|
| `wasm-2.0` | WebAssembly 2.0 with its JavaScript | `emcc` | `.js` and `.wasm` | node.js | C11 | threads of the host | a shadow stack |
| `asmjs` | JavaScript in the asm.js subset | `emcc-fastcomp` | `.js` | nothing: a browser runs it, from its page | C11 | none: they take turns on one | a shadow stack |
| `nacl-37` with `--arch x64` | Native Client machine code for x64, Pepper 37 | `nacl-gcc` | `.nexe` | the loader of the SDK | C99 | threads of the host | reading the stack and the registers |
| `nacl-37` with `--arch x86` | Native Client machine code for x86, Pepper 37 | `nacl-gcc` | `.nexe` | nothing on a 64-bit Windows: it is built only | C99 | threads of the host | reading the stack and the registers |
| `pnacl-37` | Portable Native Client bitcode, Pepper 37 | `pnacl-clang` | `.pexe`, and its translation for this machine (`.nexe`) | the loader of the SDK | C11 | threads of the host | reading the stack and the registers |

- `wasm-2.0` is named by the version of the WebAssembly specification. A program that starts threads needs a host with the threads feature (shared memory and atomics), which today's browsers and node.js have.
- `asmjs` has no version. Its heap has one size for the whole run: 256 MB.
- An `asmjs` program is for a browser that compiles asm.js ahead of time, which is Firefox, and Firefox OS with it; everywhere else WebAssembly (`wasm-2.0`) took its place. That is the one host the platform is for: `cs2x` runs an `asmjs` program in nothing, `--run` builds it with its page and says that a browser runs it (exit code 3), and the programs are tested in Firefox 147 and in no other runtime (not in node.js). Nothing is tuned for another engine. Firefox says in its console when it took a program as asm.js: `Successfully compiled asm.js code`.
- An `asmjs` program built with `--debug` is not asm.js. Emscripten writes a program without optimization as plain JavaScript, so Firefox runs it without its asm.js compiler. It prints the same.
- `nacl-37` and `pnacl-37` are named by the Pepper version, which is the oldest Chrome that runs the program. A Native Client program is machine code, so `nacl-37` takes `--arch`, as the native platforms do: `x64` or `x86`. `wasm-2.0`, `asmjs` and `pnacl-37` are for no processor: their architecture is `none`, with `--arch none` or without the option, and a processor is an error with them. `--arch none` is an error with a platform that has processors.
- The check of the processor at the start of a program is for native platforms. A hosted program has none: its host decides what it runs on.
- No hosted platform lets one thread stop another, so the threads of a program stop for a garbage collection themselves: a program that starts threads checks in its loops, and in functions that can call themselves, whether a collection is waiting for it. A program that cannot start a thread has no such checks.
- `--thread-emulation=stackful` is refused for every hosted platform: none has a way to switch stacks.
- A build (`-c`) also writes a page, `<program>.html`, next to the program, and `cs2x` names it. A browser that loads the page runs the program; the page shows what the program prints, and when the program ends the title of the page ends with its exit code: `(exit code 0)`. The page is meant to come from a web server (`http://`): a browser loads neither a WebAssembly module nor a Native Client program from a file.
- A `wasm-2.0` program that starts threads gets them in a browser only when the server sends the page with the headers `Cross-Origin-Opener-Policy: same-origin` and `Cross-Origin-Embedder-Policy: require-corp`.
- For `nacl-37` and `pnacl-37` the page loads a second build of the program, `<program>_pepper.nexe` or `<program>_pepper.pexe`, which `<program>.nmf` names. Chrome loads a Native Client program only as a plugin, and the loader of the SDK only a program that is none, so there is one of each. Chrome runs it when it is started with that turned on (`chrome --enable-nacl`), and a `pnacl-37` program only when that Chrome has its PNaCl component.
- A hosted platform has PortableGC only. BoehmGC (`--gc boehm`) is refused for it, and nothing is written.
- A hosted platform has no library file: a program that is embedded in another one is written as source (`--output-type library-source`) and compiled with the C of its host ("A library for a hosted platform"). `--output-type library` is refused.

### JavaScript platforms

The platform of the target `js` is a level of the language: the program runs in every browser and node.js that has it. It is the one platform that is the version of a language.

| Platform | What the program runs in | What it needs there |
|---|---|---|
| `es6` | any browser, and node.js, with JavaScript ES6 (ECMAScript 2015) | typed arrays, `Math.imul`, `Math.fround`, `Math.trunc`, `WeakMap`, `ArrayBuffer.isView`, and `repeat`, `includes`, `startsWith` and `endsWith` of a string |

- `es6` is what `--compiler js` gets without `--platform`. It is not this machine: JavaScript runs in an engine, not on a machine. Its architecture is `none`.
- An engine is not a platform. A program for one engine alone is built with the compiler of that engine (`--compiler js-chrome-41`; see "Compilers"), for the same platform.
- A program built with `--compiler js` checks where it runs before anything else. Where it cannot run it says why and ends with exit code 70: in node.js on standard error, in a browser as an error that is thrown, and the page `cs2x` wrote shows the message and the exit code: `CS2X: this program needs JavaScript ES2015 and cannot run here: Math.imul is missing.`
- Nothing a program uses is newer than ES6: a 64-bit integer is two numbers and not a `BigInt`. Older levels of JavaScript (ES5), for engines without the ES6 library, are not platforms yet.

### Roku platforms

The platforms of the target `brightscript`: each is a Roku OS release. The program may use the BrightScript of that release, and runs on a Roku device with that release or a later one.

| Platform | What the program runs on | What it needs there |
|---|---|---|
| `roku-11.5` | a Roku streaming player or television with Roku OS 11.5 or later | `try`, `catch` and `throw` (Roku OS 9.4), `continue for` and `continue while` (Roku OS 11.5), the 64-bit integer `LongInteger` (Roku OS 7.0), the operators `++` and `--` and the assignments `+=` to `>>=` (Roku OS 7.1), and the components `roArray` and `roAssociativeArray` |
| `roku-9.4` | a Roku device with Roku OS 9.4 or later | the same without `continue for` and `continue while`: the program has no such statement |
| `roku-7.1` | a Roku device with Roku OS 7.1 or later | the same without `continue for` and `continue while` and without `try`, `catch` and `throw`: the program is built as with `--no-try-catch` (see "A program without try and catch") |

- `roku-11.5` is what `--compiler brightscript` gets without `--platform`. It is not this machine: the same channel runs on every Roku device that has such a Roku OS. The architecture of a Roku platform is `none`.
- The name is a minimum. Nothing a program uses is newer than the Roku OS of its platform, so a program for `roku-7.1` runs on every newer Roku OS as well, without `try` and `catch` there too.
- The Roku OS release decides what the program is built with, and nothing else does: `try`, `catch` and `throw` from Roku OS 9.4 on, `continue for` and `continue while` from Roku OS 11.5 on. A platform for a release between two of these is the older of the two.
- `roku-7.1` is the oldest platform, and Roku OS 7.1 is the oldest Roku OS the target supports: the release that brought `++`, `--` and the assignments `+=` to `>>=`, which every program is written with, after Roku OS 7.0 brought `LongInteger`, which `long`, `ulong` and `uint` are. Older releases of Roku OS are not platforms, and nothing is built for them.
- What the older platforms have is taken from the release notes and the language reference of Roku. The library functions a program uses were not checked against each release one by one: Roku documents the release of few of them.

## Compilers

| Name | Compiler | How it is found |
|---|---|---|
| `gcc` | GCC, for Linux; not for Windows and not for macOS | `CS2X_GCC`, then `PATH`: the first `gcc` on it that builds for the platform |
| `clang` | Clang; on Windows the one Microsoft provides with Visual Studio; on macOS the one of Apple's build tools | On Windows: `CS2X_CLANG`, then the newest Visual Studio installation with the C++ tools. On macOS: `CS2X_CLANG`, then the build tools the Mac has selected (`xcode-select`). Elsewhere: `CS2X_CLANG`, then `PATH`: the first `clang` on it that builds for the platform |
| `msvc` | Visual C++ | `CS2X_VCVARS`, else every Visual Studio installation with the C++ tools |

- **A compiler of one version.** `gcc`, `clang` and `msvc` may have the version of the compiler behind the name, in numbers with points between them: `--compiler gcc-14`, `clang-20.1`, `msvc-14`, `msvc-14.44`. The name alone chooses a compiler as the rest of this section says. A version names the compiler: it is the tool, and nothing else of the build changes with it.
  - The version is compared with the one the compiler itself reports, number by number, for as many numbers as are given. `msvc-14` is any Visual C++ 14, `msvc-14.29` is any 14.29 (14.29.30133: the last number changes with every update of Visual Studio, so it is seldom worth naming), and `msvc-14.2` is 14.2 alone, not 14.20 to 14.29.
  - Of the compilers the version names, the newest one that builds for the platform is used. So `msvc-14` is the latest Visual C++ 14 of the machine for the platform, and `gcc-14` the newest GCC 14.
  - When the machine has no compiler of that version, there is no compiler: the build ends with exit code 3 and the versions of that name the machine has, and no other compiler is used in its place. `cs2x: C compiler 'msvc-14.30' was not found. The versions of Visual C++ on this machine are: 14.52.37025 (Visual Studio 2026); 14.44.35207 (Visual Studio 2022). The number is the version of the compiler toolset (14.44), not the one of Visual Studio (2022, 17) or of cl (19.44).` For GCC and Clang each version is listed with the file of its compiler.
  - **Visual C++.** The number is the version of the compiler toolset (14.44, the name of its folder under `VC\Tools\MSVC`), not the one of Visual Studio (2022, 17) and not the one of `cl` (19.44).
    - A version takes the choice of the platform away (the table "Built with" below): `--compiler msvc-14.44 --platform win-7` builds with Visual C++ 14.44, not with Visual Studio 2019, and no note says that a Visual Studio is missing.
    - Among the toolsets a version names, the platform still gets the one that is made for it: the newest for its processor whose libraries are made for its Windows. `msvc-14.16 --platform win-xp` is the Windows XP setup of that compiler, and `msvc-14.16 --platform win-10` the ordinary one.
    - A version whose libraries are made for a newer Windows than the platform builds it all the same, with the note of "A newer compiler is never refused for an older system" below (`msvc-14.52 --platform win-7`).
    - A version that has no compiler for the processor of the platform is refused, with exit code 3 and the processors that version has: `msvc cannot build for platform 'win-11 arm64': this compiler is set up for x64, the platform is arm64. No Visual C++ that msvc-14.29 names on this machine has the compiler and the C library for arm64 (found: Visual C++ 14.29.30133 (Visual Studio 2019) for x64 and x86). They are installed with the Visual Studio Installer.`
  - **GCC and Clang on Linux.** The compilers a version can name are every `gcc` (or `clang`) on `PATH`, and every file of the `PATH` directories that is the name with a version behind it (`gcc-14`, `clang-19`), as a distribution installs several side by side. Each is run once, and the version it reports decides, never the name of its file. Of two of one version it is the first in the order of `PATH`. Without `--platform` it is the newest one that builds for the machine. The lookup of a name alone does not look at those files and costs what it did.
  - **Clang on Windows** with a version is still the Clang of Visual Studio and no other, of any Visual Studio installation of the machine. **On macOS** it is the one Clang of Apple's build tools, by the version it reports (`Apple clang version 17.0.0` is `clang-17`), and any other version names nothing.
  - A compiler named with `CS2X_GCC`, `CS2X_CLANG` or `CS2X_VCVARS` is still the only one of its name. A version that is not its version names nothing, and the message names the variable and the version of that compiler.
  - `gcc` with a version is refused for a Windows and for a macOS platform as `gcc` is, before any compiler is looked for.
  - `auto` and the compilers of the hosted platforms take no version (`emcc-3` is no compiler). A compiler under another name (`riscv64-linux-gnu-gcc`) or at a path is named with a variable, as before.
  - The executable keeps the name of the compiler without the version (`<project>-msvc.exe`). The line that says what was built names the whole version that built it: `cs2x: built out\App-msvc.exe with msvc 14.29.30133`.
  - `cs2x toolchains` lists the versions the machine has, in its list "Compilers by version".
  - What was run: on Windows 11 x64, Visual C++ 14.16, 14.29, 14.44 and 14.52 and the Clang of Visual Studio (22.1), each named with its version. On Linux and on macOS no compiler was named with its version on a machine when this was written; the lookup on `PATH` is tested there with compilers that are scripts, and those tests had not run either.
- GCC is not supported for Windows platforms. The C compilers for a Windows platform are `clang` and `msvc`.
  - `-c gcc` for a Windows platform is an error that says so, with exit code 3, on a machine with a GCC and on one without.
  - A GCC that produces Windows programs (MinGW-w64, as MSYS2 installs it) is not looked for and not used, also when `CS2X_GCC` or `PATH` names it. `cs2x toolchains` then says why.
  - GCC stays the compiler of the platforms whose own toolchain it is: `nacl-gcc` of the Native Client SDK (the second table below), and `gcc` on Linux.
- On Windows, Clang is the one Microsoft provides: the LLVM that Visual Studio installs with its component "C++ Clang tools for Windows". It produces programs for the MSVC environment (its target ends in `windows-msvc`) and uses the Microsoft C libraries.
  - It is looked for in Visual Studio and nowhere else: not on `PATH`, not in `C:\Program Files\LLVM`, not in an MSYS2 installation.
  - Visual Studio has one for each processor it runs on, and each builds for its own. On a machine with an ARM64 processor it is the one for ARM64 (`VC\Tools\Llvm\ARM64`), which builds for `win-10` and `win-11` on ARM64; on an x64 machine the one for x64, which builds for the x64 platforms.
  - It is the only Clang that is supported and tested on Windows.
  - `CS2X_CLANG` may name any other Clang. It is used as it is, whatever it is; such a Clang is not supported and not tested, and using it is at your own risk.
- On macOS, Clang is the one of Apple's build tools: Xcode, or the Command Line Tools for Xcode. It is the only C compiler for a macOS platform.
  - It is found through the tools the Mac has selected (`xcode-select -p`, then `xcrun`), and nowhere else: not on `PATH`, not in a Homebrew or MacPorts installation. `cs2x` runs it with the macOS SDK of the same tools.
  - A Mac without the tools has no C compiler. `cs2x toolchains` then says so, and that `xcode-select --install` installs the Command Line Tools. `cs2x` never starts that installation itself.
  - It builds for both processors of a Mac, x64 and ARM64, whichever of them the Mac has. `cs2x` tells it which the platform is, and the oldest macOS the program starts on (as its target: `x86_64-apple-macos11.0` for `macos-11` with `--arch x64`, `arm64-apple-macos11.0` with `--arch arm64`). BoehmGC is built with the same.
  - **A newer Xcode builds the same platforms.** The SDK of each Xcode names an oldest macOS for itself, which rises with every release (macOS 12.0 in Xcode 27.3), and the platforms begin with macOS 11. The version of a platform is the oldest system the program is for, not a limit on the tools: Apple's Clang still takes the target, so `cs2x` builds `macos-11` for macOS 11 as the platform says and prints a note that the SDK names a newer macOS (`cs2x: note: platform 'macos-11 arm64' is older than ...`; not with `--quiet`). The program says of itself that it starts on macOS 11. Apple no longer tests such an SDK on a macOS that old, and no test machine has one, so that it does start there was not run.
  - GCC is not supported for macOS platforms. `-c gcc` for a macOS platform is an error that says so, with exit code 3. On a Mac no GCC is looked for, also when `CS2X_GCC` or `PATH` names one; the `gcc` of Apple's build tools is Clang under another name.
  - It is the only Clang that is supported and tested on macOS. `CS2X_CLANG` may name any other Clang. It is used as it is, whatever it is; such a Clang is not supported and not tested, and using it is at your own risk.
- BoehmGC for a macOS platform is built without memory that can be executed (its own build option `NO_EXECUTE_PERMISSION`). A Mac with Apple silicon does not give a program such memory, and BoehmGC built without the option ends the program when it starts.
- GCC and Clang are used as they are found, for the system and processor they were set up for. `cs2x` cannot select another processor for them. Apple's Clang on a Mac is the exception: it builds for both processors of a Mac.
- On Linux, `PATH` can have more than one `gcc` or `clang`, and the first one need not build for the machine: the system image of a board can put a Clang for another processor in front of the system's own.
  - The compiler of a name is the first one on `PATH` that builds for the processor of the machine. When none does, it is the first one.
  - For a platform that compiler cannot build for, `cs2x` looks further: it uses the first `gcc` or `clang` on `PATH`, in the order of `PATH`, that builds for the platform. That holds for `-c gcc`, for `-c clang` and for `-c auto`.
  - When no compiler of the name on `PATH` builds for the platform, the build is refused as before, with the message of the compiler of the machine and exit code 3.
  - A compiler named with `CS2X_GCC` or `CS2X_CLANG` is taken as given. It is the only one of its name: `PATH` is not looked at, and no other compiler is used in its place, whatever it builds for.
  - The lookup costs nothing more on a machine whose first compiler builds for it. A compiler is asked for its version and what it builds for only when the lookup gets to it, and each one once; the same compiler found a second time on `PATH` (through a link, or a folder named twice) is not asked again.
  - A file on `PATH` that does not run, or a `gcc` that is not GCC, is passed over, and `cs2x toolchains` says so.
  - Only the names `gcc` and `clang` are looked for, and for a compiler that is named with its version those names with a version behind them (`gcc-14`; "A compiler of one version" above). A cross compiler under another name (`riscv64-linux-gnu-gcc`) is named with `CS2X_GCC` or `CS2X_CLANG`.
  - On Windows and on macOS nothing changes: Clang is not looked up on `PATH` there, and Visual C++ is chosen by the platform (below).
- `msvc` is every Visual C++ on the machine. The platform picks the Visual C++ of its time. A version (`msvc-14.44`, "A compiler of one version" above) or `CS2X_VCVARS` names another one.

  | Platform | Built with |
  |---|---|
  | `win-xp` | Visual Studio 2017 (Visual C++ 14.1x), its Windows XP setup (the v141 tools with "C++ Windows XP Support", which brings Windows SDK 7.1A) |
  | `win-vista` | Visual Studio 2017 (Visual C++ 14.1x) |
  | `win-7`, `win-8` | Visual Studio 2019 (Visual C++ 14.2x) |
  | `win-10`, `win-11` | the newest Visual C++ on the machine |

  - That is the first choice, and a machine without it still builds the platform: with the newest Visual C++ whose libraries are made for that Windows (Visual Studio 2022 for `win-7` on a machine without Visual Studio 2019), and with the newest of all where there is none such. The build says which Visual Studio is missing: `cs2x: note: platform 'win-7' is built with Visual Studio 2019 (Visual C++ 14.2x), and this machine does not have it for x64: it is installed with the Visual Studio Installer. The program is built with Visual C++ 14.44.35207 (Visual Studio 2022) instead.` (not with `--quiet`). `cs2x toolchains` shows the Visual C++ each platform gets on the machine.
  - The oldest Windows the libraries of each Visual C++ are made for: Windows Vista for Visual Studio 2019 and older, Windows 7 for Visual Studio 2022, Windows 10 for Visual C++ 14.50 and later (Visual Studio 2026), and Windows XP for the Windows XP setup alone.
  - All six Windows platforms are built on Windows 11 and their x64 programs run there, which is how they are tested for now. A program for `win-xp`, `win-vista`, `win-7` or `win-8` has not been started on that Windows itself: no test machine has one yet.
- **A newer compiler is never refused for an older system.** The version of a platform is a hint: it is the oldest system the program is for, and `cs2x` uses it where systems differ (the Windows API level, the subsystem version, the oldest macOS in the target of Clang). It does not limit the compiler. Where a machine has no compiler whose libraries or SDK are made for the system of the platform (only Visual Studio 2026 and `--platform win-7`; the SDK of a new Xcode, below), the newest one builds the platform all the same and `cs2x` prints a note that says so (`cs2x: note: platform '...' is older than ...`; not with `--quiet`). `-c clang` uses the libraries of the newest Visual C++ and gets the same note.
- GCC and Clang are told that the math functions of the C library need not set `errno` (`-fno-math-errno`), in every build and for every platform, the hosted ones included. C# has no `errno` and nothing in a CS2X program reads it after a math function, so no result changes. Without the option a square root is the instruction of the processor and, for a negative number, a call of the library that sets `errno`, and the compiler keeps what it needs for that call. A ray tracer (SimpleRayBench, Clang 22.1, `win-11` on x64) took 11% less time with it (2.23 s to 1.99 s) where the function with the square root was called in its inner loop, and the same time with and without it where that function was inlined. Visual C++ has no such option: its `/fp:fast` does this and also changes what a float is computed to, and it is not given.
- The optimization level of GCC and Clang is `-O2`, and `-O3` in a build with `--optimization-level 3`. `-O2` is the default because `-O3` gained nothing in the one program that was measured: what it gained there was the inlining of one function, which `[MethodImpl(MethodImplOptions.AggressiveInlining)]` on its C# method gets at `-O2` ("`[MethodImpl]`" under "The core library: differences from .NET"). With it, `-O3` renders in the time of `-O2` (SimpleRayBench, Clang, `win-11` on x64: 1.79 s and 1.80 s, and 1.79 s and 1.76 s when it was measured again). Another program may gain from it, which is what the option is for. `-O3` makes a larger program. Visual C++ has no level above `/O2`, and the compilers of the hosted platforms are given `-O2`. The levels `0` and `1` (`-O0` and `-O1`, `/Od` and `/O1`) are there for whoever wants them, and nothing was measured or tested at them.
- A 64-bit integer (`long`, `ulong`, `nint`, `nuint`) as a `float` is the `float` nearest to it, rounded once, as in .NET. Generated C writes the conversion as `cs2x_single_of_int64(value)` or `cs2x_single_of_uint64(value)`, which is the cast of C with every compiler but Visual C++ before Visual Studio 2022. Those versions round some numbers above 2^53 twice (Visual Studio 2019 for x64 where the optimizer computes the conversion itself, Visual Studio 2017 for x64 for an unsigned number from 2^63 up, both for x86), so with them the runtime converts by hand. The programs for x86 were built and not run.
- An optimized build is `-O2` with GCC and Clang and `/O2` with Visual C++. A Visual C++ whose optimizer compiles correct C wrongly is the exception: it is used without the optimization that does, for every platform it builds for. Its programs run slower, and they are right. The rule goes by the version of the compiler, and two are known to need it: the family Visual C++ 14.10 to 14.16 (Visual Studio 2017, `cl` 19.10 to 19.16), and Visual C++ 14.52 where it builds for ARM64. First the family:
  - Where that compiler is used: for `win-xp` always (the Windows XP setup is that compiler), and for a newer Windows when Visual Studio 2017 is the only one on the machine or `CS2X_VCVARS` names it.
  - What it is given: `/Oi /Ot /Oy /Ob2 /GF /Gy`, which is `/O2` without `/Og`, the global optimizations. BoehmGC is built the same way by that compiler.
  - Why: with `/Og` that compiler compiles correct C wrongly. When a program has just stored a value in a field, the second of two `field++` in one statement gives the value after the increment: after `Number = 1`, `Rotate(Number++, Number++)` is called with 1 and 3. Two `field--` and three `field++` go wrong the same way. `/O1`, `/O2` and `/Ox` all contain `/Og`.
  - What was tested: Visual C++ 14.16.27023 (`cl` 19.16.27054), for x64 and x86, has the fault, and the whole 14.1x family is taken to have it. Visual C++ 14.29, 14.44 and 14.52 do not have it and keep `/O2`. Visual C++ older than 14.10 was not tested.
  - What it costs: a program for `win-xp` on x64 took 1.5 to 3.3 times as long in five measured programs, and about 70 times as long in one that does little but copy structs. The executable is 3% to 8% larger. The generated C is the same as for every other compiler.
  - `cs2x toolchains` says "optimized without /Og" for such a compiler.
- Visual C++ 14.52 for ARM64 (Visual Studio 2026, `cl` 19.52 "for ARM64") is used without three parts of its optimizer, for `win-10` and `win-11` on ARM64. Visual C++ is one compiler for each processor it builds for: the 14.52 for x64 and for x86 keeps `/O2`.
  - What it is given: `/O2 /d2slp-reductions- /d2loop-reroller- /d2ssa-bit-track-opt-`. Each switch turns off one part of the optimizer, and the rest of `/O2` stays. They are switches of the compiler's code generator that Microsoft does not document. BoehmGC is built the same way by that compiler.
  - Why: with each of those parts the compiler compiles correct C wrongly, in arithmetic on a few numbers that are next to each other in memory. That is what a vector type is with this compiler, which computes all of them in plain C ("Where it is not" under "Vectors and SIMD") and makes NEON instructions of that plain C by itself.
    - `/d2slp-reductions`: a sum of eight `short` or of sixteen `sbyte` is taken out of the NEON register without its sign, so a negative sum is a positive number where the program goes on with it as an `int`. `short sum = (short)(a[0] + a[1] + ... + a[7]); int wide = sum;` gave 42817 where -22719 is right. In a program it is `Vector.Sum` and `Vector.Dot` of a `Vector<short>` or a `Vector128<short>` (`dot(a, b) = -42817`), and any such sum a program writes itself.
    - `/d2loop-reroller`: `Vector256.Abs(a - b)` of a `Vector256<float>` gave 0 for an element that is 305.5. The compiler makes a loop of the eight statements that are written out, and reads half of a register before it is loaded.
    - `/d2ssa-bit-track-opt`: a `Vector64<sbyte>` or `Vector64<short>` divided by a vector whose first element is 3 gave 86 and 21846 for 1 / 3.
  - What was tested: Visual C++ 14.52.37025 (`cl` 19.52.37032) for ARM64, on two machines with Windows 11 for ARM64. With what it is given, every vector test program prints what it prints without optimization, and the tests of the C target pass. No other version for ARM64 was tested, as only the latest Visual C++ is, and the rule is for that one version: a code generator that does not know a switch stops with an error.
  - What else was tried. Turning off the whole newer optimizer (`/O2 /d2SSAOptimizer-`) makes the vector programs right and other programs wrong (integer arithmetic with `--arithmetic-checks`, and `long` arithmetic in a multi-file build). `/O1` has the first fault. `/O2` without `/Og`, which is what Visual C++ 14.1x is given, and no optimization at all are right, and 11 to 53 times slower. A few other switches make more lines of the vector programs wrong than `/O2` does, so this compiler is taken to have more such faults in places the tests do not reach: for vector arithmetic on ARM64 that has to be right, the Clang of Visual Studio (`-c clang`) is the compiler, and it is also the faster one there.
  - What it costs: of five measured programs, one took 1.2 times as long on one of the two machines and 1.5 times on the other (`left * right + one` with `Vector<float>`: 319 milliseconds for 257, and 665 for 444, from `/d2loop-reroller-`). The other four took the same time, within 4%. The generated C is the same as for every other compiler.
  - `cs2x toolchains` says "optimized without /d2slp-reductions, /d2loop-reroller and /d2ssa-bit-track-opt" for that compiler, and names ARM64 in the list of the Visual C++ of the machine.
- The same rule holds for two more compilers, both where they build a program for the vector extension of RISC-V (a program built for the level `rv64gcv`, which is also what a vector type on `rvv` or `rvv256` makes it). A program that is not built for that level is built as before, and so is BoehmGC. `cs2x toolchains` says it for such a compiler.
  - A Clang before version 23 is used without its SLP vectorizer.
    - What it is given: `-O2 -fno-slp-vectorize` next to `-march=rv64gcv`. That turns off the SLP vectorizer, the part of `-O2` that makes vector instructions out of neighbouring scalar ones. The vector types keep their instructions, and loops are still vectorized.
    - Why: with it that Clang compiles correct C wrongly. A struct of four floats that is passed by value arrives in two registers; where a function multiplies vectors by its second and fourth float, the compiler computes with the first and third in their place. `Vector4.Transform` of a `Vector4` that is plain C (`--simd-level rv64gcv --simd-vector vector128=software`) printed `<174.5, 187, 79.5, 84>` where `<73.75, 78.5, 83.25, 88>` is right.
    - What was tested: Clang 18.1.8 has the fault (with `-march=rv64gcv` and with `-march=rv64gcv_zvl256b`, which is the level with the extension `zvl256b`; not with `-fno-slp-vectorize`, not with `-O1`, and not without the vector extension). Clang 23.1.6 compiles the same function right. No version between them was tested, so every Clang before 23 is taken to have it, and so is one whose version cs2x cannot read. GCC 13.2 does not have it.
    - What it costs: the 1024 `Vector4` moved by a `Matrix4x4` took 9.4 s instead of 5.0 ("What a level gains").
  - GCC 14.1 and 14.2 are not told that a vector may take a group of registers.
    - What they are given: `-march=rv64gcv` or `-march=rv64gcv_zvl256b` and nothing more. A GCC from 14.3 on also gets `-mrvv-max-lmul=m4`, or `-mrvv-max-lmul=m2` with `zvl256b`, with which a `Vector256<T>` or a `Vector512<T>` is one group of registers.
    - Why: with that option GCC 14.1 and 14.2 compile correct C wrongly. Where the upper half of a vector in a group of registers is taken, they take the later registers of the group. Those are the upper half only on a processor whose registers are exactly as wide as the least the build names (128 bits for `rv64gcv`); on a processor with wider registers the program reads other bits. `Vector512<int>.GetUpper()` gave zeros on a processor with registers of 256 bits.
    - What was tested: GCC 14.2.0 has the fault (run on such a processor, with `-march=rv64gcv -mrvv-max-lmul=m4`; with `-march=rv64gcv_zvl256b -mrvv-max-lmul=m2` that processor computes right, and one with registers of 512 bits would not). The assembly of GCC 14.1 has the same instructions. GCC 15.2.0 computes right with the option (run on that processor, with both sets). The assembly of GCC 14.3, 14.4, 15.1 to 15.3, 16.1 and 16.2 moves the half down, which is right on every processor. A GCC whose version cs2x cannot read is not given the option.
    - What it costs: the vector types that are wider than a register are computed in halves that go through memory. The program with `Vector256<float>` and `Vector512<int>` took 22.8 s instead of 4.5 with `rv64gcv`, and 8.5 instead of 2.6 with `rv64gcv` and `zvl256b` (GCC 14.2, built by hand with the option for the second number; GCC 15.2 takes 11.5 without the option and 6.0 with it, and 7.9 and 4.5). `Vector<T>`, `Vector128<T>`, `Vector4` and `Matrix4x4` are computed the same.
- One thing a compiler does differently is left as it is: GCC 14 to 16 multiply and add float vectors in one instruction that rounds once (a fused multiply-add) in a program for the vector extension of RISC-V, although they are told not to (`-ffp-contract=off`).
  - What differs: the last digit of a float, where a product of float vectors is only added to another vector or subtracted from it. `d * d - d` for 0.1 in a `Vector128<double>` prints `-0.09000000000000001` where C#, Clang, and GCC without the vector extension print `-0.09`, and the sum of 1024 `Vector4` moved by a `Matrix4x4` printed `-523272.4` for `-523272.38`. It is so for the vector types and for plain C that GCC turns into vector instructions by itself (a loop of a fixed count over floats, the four floats of a struct). Scalar code keeps the two operations.
  - Why it is left: the fused instruction is faster (4.4 s against 5.1 and 2.3 against 2.6 in a loop that multiplies and adds, measured with GCC 14.2), only turning off a whole part of GCC's optimizer prevents it (`-fdisable-rtl-combine`), and most vector code is not where it shows. Clang keeps the two operations: a program that needs the digits of C# on RISC-V is built with Clang.
  - What was tested: GCC 14.2.0 and GCC 15.2.0 fuse (run, with `-march=rv64gcv` and with `-march=rv64gcv_zvl256b`). The assembly of GCC 14.1 to 14.4, 15.1 to 15.3, 16.1 and 16.2 has the fused instruction for the same C. GCC 13 makes no vector instruction. The development version that becomes GCC 17 keeps the two operations, so GCC 17 is taken not to fuse.
  - `cs2x toolchains` says it for such a GCC.
- One more thing is left as it is, and it costs speed with one compiler: Visual C++ makes slower programs of the plain C of the vector types (a build without a level or a set, "SIMD is off until a build asks for it") than it would of loops.
  - What differs: plain C is one statement for each element of a vector, written out, and the same for every compiler. GCC and Clang make SIMD instructions of such statements where they can. Visual C++ makes them of a loop over the elements, and of the same statements written out only in a few cases: not of the larger of four `int`, not of a comparison, not of the store of a vector to an array.
  - What it costs, measured on Windows x64 with Visual C++ 14.52 and PortableGC, as milliseconds for a whole run of the program with the plain C as it is, and with a form of it that has loops, which was measured and not taken. `left * right + one` with `Vector<float>`: 188 and 105. The largest of `int` with `Vector128<int>`: 163 and 87. 1024 `Vector4` moved by a `Matrix4x4`: 328 and 167. `Vector256<float>` and `Vector512<int>` together: 615 and 175. So about two times as long, and 3.5 times in the last. A program that adds and compares `Vector512<byte>` and `Vector512<short>` takes 1,934 and 474. The C compiler takes longer as well: 7.9 s and 5.0 for a program that uses every vector type (`Tests/Simd/Portable`).
  - Why it is left: statements that are written out do not depend on the optimizer of a C compiler, which is what makes plain C fast with a compiler that optimizes less, and they are the faster form with GCC and Clang (GCC's plain C was up to 18 times slower with loops). One compiler that does better with loops does not get a form of its own.
  - What avoids it: a level, or the Clang of Visual Studio. With `--simd-level x86-64-v2` Visual C++ takes 105, 76, 164 and 128 for the four programs: the vector types are SIMD instructions there, and no plain C. With `-c clang` the plain C takes 93, 98, 190 and 114. For ARM64, where Visual C++ gets plain C at every level ("Where it is not"), `-c clang` is the way; nothing was measured there.
- No C compiler is told that a signed integer wraps around: `-fwrapv` and the like are not passed, to GCC, to Clang or to the compiler of a hosted platform. In generated C a signed integer that leaves its range is undefined behaviour, as in any C ("Numbers on each target" in `SPEC.md`).
- A compiler that cannot build for the platform is refused with a message that says why, and nothing is compiled: a compiler for another system or another processor, and GCC for Windows or macOS. The version of the platform is never such a reason (above).
- `cs2x toolchains` shows what this machine has, and which compiler builds for which platform. Another `gcc` or `clang` on `PATH` that a build uses for a platform is listed after the compilers of the machine, and named with its file next to that platform: `clang (/usr/bin/clang)`. Its list "Compilers by version" has every GCC and Clang with the version it reports, and every Visual C++ toolset with its Visual Studio: what a version behind the name of a compiler names.

The compilers of the hosted platforms come with an SDK. `cs2x` finds an SDK and never installs or changes one. What it has to write for a compiler (Emscripten's settings file and cache) goes to its own cache directory.

| Name | Compiler | For | How it is found |
|---|---|---|---|
| `emcc` | Emscripten 2.0 or later | `wasm-2.0` | `CS2X_EMSCRIPTEN` (the directory of `emcc`), then `emcc` on `PATH`, then the emsdk that `EMSDK` names |
| `emcc-fastcomp` | Emscripten 1.x with the fastcomp backend (1.40.1 is the last) | `asmjs` | `CS2X_EMSCRIPTEN_FASTCOMP` (an emsdk, or the directory with `emscripten` and `fastcomp` in it), then the emsdk of `EMSDK` or `PATH`, then an emsdk next to that one |
| `nacl-gcc` | GCC of the Native Client SDK | `nacl-37` | `CS2X_NACL_SDK` (a `pepper_NN` directory), then `NACL_SDK_ROOT` |
| `pnacl-clang` | Clang of the Native Client SDK | `pnacl-37` | as `nacl-gcc`; it also needs Python 2.7 |

- Python 2.7, for `pnacl-clang`: `CS2X_PYTHON2`, then `python2` or `python` on `PATH` when it is 2.7, then the installation in the registry or `C:\Python27`.
- node.js, which runs a `wasm-2.0` program and which `emcc-fastcomp` needs to build an `asmjs` program (it runs none): `CS2X_NODE`, then the node.js of the Emscripten's own emsdk, then `node` on `PATH`. A program of the target `js` is run by the one `CS2X_NODE` names, then `node` on `PATH`, then the one `EMSDK_NODE` names.
- A compiler that is not found is an error only for a build that needs it. The message says what was looked for.

The target `java` has one compiler, which comes with a JDK, and the release of Java a program is written for is part of its name. `cs2x` finds a JDK and never installs or changes one.

| Name | Compiler | What the program is written for | How it is found |
|---|---|---|---|
| `javac-25`, and `javac`, which is the same | the Java compiler of a JDK 25 or later | Java SE 25: its language and its library (`java.base` and `java.management`). The program runs in a Java virtual machine of Java SE 25 or later | `CS2X_JDK` (the folder of the JDK), then `JAVA_HOME`, then `javac` on `PATH` |

- Another release of Java is another name. There is none yet: `javac-17` is refused, and a Java virtual machine older than 25 refuses the classes.

- The Java virtual machine of the same JDK (`java`) runs the program for `--run`.
- `cs2x toolchains` shows the JDK that was found, and its version.

The target `python` compiles nothing: its compiler is the Python that runs the program, CPython, and the version of Python the program is written in is part of the name. Python 2 and Python 3 are two languages to a program, so each is a name, and a program is for one of them. For `--run` that Python runs the program; `cs2x` finds a Python and never installs or changes one.

| Name | What the program runs in | What it needs there | How the Python is found |
|---|---|---|---|
| `cpython-3.4`, and `cpython`, which is the same | Python 3, version 3.4 or later | the standard library of Python 3.4 (`sys`, `os`, `math`, `struct`, `time`, `functools`, `gc`, `threading`) | `CS2X_PYTHON3` (the executable, or the folder it is in); without it the newest Python 3 that is registered on Windows (`Software\Python\PythonCore` in the registry), then `python3` and `python` on `PATH` |
| `cpython-2.7` | Python 2.7 | the standard library of Python 2.7 (the same modules) | `CS2X_PYTHON2` (the executable, or the folder it is in); without it a Python 2.7 that is registered on Windows, then `python2` and `python` on `PATH` |

- A program checks which Python runs it before anything else. Started by the other one, it says so on standard error and ends with exit code 70: `This program was built for cpython-3.4 and cannot run on Python 2.7.`
- What is made from the C# is the same text for both versions. A program for the other version is the same command line with the other `--compiler`.
- When the variable is set, nothing else is looked at, and a Python that is not the one the version needs is an error.
- `cs2x toolchains` shows the Python that was found for each version, and its version.
- Another implementation of Python would be another name (`pypy-…`). There is none yet, and `python` is no name of a compiler.

The target `js` compiles nothing either: its compiler is the engine the program is written for. `js` is every engine that has the level of the platform, and the compiler of one engine is that engine from a version on.

| Name | What the program runs in | What the name changes |
|---|---|---|
| `js` | any browser, and node.js, with the level of the platform (`es6`) | Before anything else the program checks that the engine has what it needs, and names what is missing. |
| `js-chrome-41` | Chrome 41 and later, and no other engine | Before anything else the program checks the engine and its version, in place of what the engine has. The first lines of the file name the compiler. |
| `js-firefox-40` | Firefox 40 and later, and no other engine | the same |
| `js-safari-9` | Safari 9 and later, and no other engine | the same |
| `js-node-4` | node.js 4 and later, and no other engine | the same, and no page (`<project>.html`) is written |

- The JavaScript of a program is the same for all five but for that check: the compiler of an engine may use what that engine has, and today no engine gets anything `js` does not. All of them are for the platform `es6`.
- A program for one engine refuses to run anywhere else, with exit code 70: `CS2X: this program was built for Chrome 41 or later and cannot run in Firefox 147. Build it for this browser (cs2x --compiler js-firefox-40) or for any browser (cs2x --compiler js).`
- An engine is named with its version, and the versions are those of the table: `js-chrome` and `js-chrome-40` are refused.
- `--run` runs a program with node.js, whichever compiler it was built with: a program for a browser then says that it was built for that browser, and ends with exit code 70.

The target `brightscript` has no compiler either: a Roku device compiles a channel itself when it starts. Roku has no emulator that runs on a PC, so for `--run` a program runs in brs-node, the command line of the BrightScript Simulation Engine (`https://github.com/lvcabral/brs-engine`), which is a node.js program. `cs2x` finds it and never installs or changes it.

| Name | Runs programs for | What runs them here | How it is found |
|---|---|---|---|
| `brightscript` | `roku-11.5`, `roku-9.4`, `roku-7.1` | brs-node (2.7.3 is the one CS2X is tested with), on node.js | `CS2X_BRS`: its script `brs.cli.js`, or the folder it was installed into (`npm install --prefix <folder> brs-node`). Without the variable, `brs-cli` on `PATH`. node.js: `CS2X_NODE`, then `node` on `PATH`, then the one `EMSDK_NODE` names |

- When `CS2X_BRS` is set, nothing else is looked at.
- brs-node has one output and no exit code of the program. With `--run` the runtime of a program marks what belongs on standard error and writes its exit code there, and `cs2x` takes the marks out again; on a device nothing is marked.
- `cs2x toolchains` shows the brs-node and the node.js that were found.

The target `hlsl` compiles the stages of every shader, with the compiler of Microsoft for the version. `cs2x` finds a compiler, runs it where it is, and never installs, copies or changes one.

| Name | Compiler | Compiles | How it is found |
|---|---|---|---|
| `fxc` | the HLSL compiler of the Windows SDK | `hlsl-2.0` to `hlsl-5.1` (with `hlsl-2.a` and `hlsl-2.b`), and the vertex functions of `hlsl-1.1` to `hlsl-1.4` | `CS2X_FXC` (the executable, or the folder it is in), then `PATH`, then the newest Windows SDK (`Windows Kits\10\bin\<version>\x64`) |
| `dxc` | the DirectX Shader Compiler of the Windows SDK | `hlsl-6.0` to `hlsl-6.9`, as far as the dxc that was found goes: a version it does not know is an error of dxc | `CS2X_DXC` (the executable, or the folder it is in), then `PATH`, then the newest Windows SDK |
| | the `fxc` of the DirectX SDK of June 2010, with its option `/LD` | the pixel functions of `hlsl-1.1` to `hlsl-1.4`, which no later compiler has | `CS2X_DXSDK` (the folder of that SDK), then `DXSDK_DIR`, which its installer sets, then `Microsoft DirectX SDK (June 2010)` under Program Files (x86) |

- **Which fxc compiles.** `--compiler fxc` is the latest fxc of the machine that compiles the version: the one of the Windows SDK, and the one of the DirectX SDK of June 2010 for the pixel functions of `hlsl-1.1` to `hlsl-1.4`, which no later fxc has. **On a machine that has no fxc of a Windows SDK, the one of June 2010 compiles everything it can**, `hlsl-1.1` to `hlsl-5.0`; `hlsl-5.1` then has no compiler, and the message says so. Where `CS2X_FXC` names the fxc, no other is taken in its place. That is so for every API, Direct3D 8 and 9 too: the fxc of the Windows SDK writes the same programs of shader model 1 to 3. dxc compiles HLSL 6.0 and later only, so it is no compiler for Direct3D 8 to 11.
- **A compiler of one version.** `fxc` and `dxc` may have the version of the compiler behind the name, in numbers with points between them, as the C compilers may: `--compiler fxc-10.0.22621`, `fxc-10`, `dxc-1.9`. A version names the compiler: it is the tool, and nothing that is written changes with it.
  - **`--compiler fxc-9.29` is the fxc of the DirectX SDK of June 2010**: 9.29 is its version, and it has no other name. It compiles every stage of `hlsl-1.1` to `hlsl-5.0`, so a shader of Direct3D 8 to 11 is compiled by that one compiler alone. `hlsl-5.1` came after it: `--compiler fxc-9.29 --arch hlsl-5.1` ends the build with that.
  - The version is the one of the file of the compiler, compared number by number for as many numbers as are given. For the fxc of a Windows SDK that is the version of the SDK (`10.0.26100`; its banner says "10.1" in every SDK and tells none apart), for dxc its own (`1.9.2602`), and for a dxc that is no Windows program what `dxc --version` says. The oldest dxc of a Windows SDK (10.0.19041) has the version of that SDK in its file.
  - Of the compilers the version names, the newest is used: `fxc-10` is the fxc of the newest Windows SDK. For Vulkan only a dxc that writes SPIR-V is looked at.
  - When the machine has no compiler of that version, there is none: the HLSL is written, nothing is compiled, and the build ends with exit code 3 and the versions the machine has. `fxc 11 was not found (--compiler fxc-11), and no other compiler is used in its place. The versions of fxc on this machine are: 10.0.26100.9457 (of the Windows SDK 10.0.26100.0: ...); 9.29.952.3111 (of the DirectX SDK of June 2010: ...).`
  - A version the named compiler does not compile ends the build the same way, and no other compiler is taken for the stage: an fxc of a Windows SDK that is named does not compile the pixel functions of `hlsl-1.1` to `hlsl-1.4` (`--compiler fxc-10 --arch hlsl-1.1`), which plain `fxc` hands to the fxc of June 2010; and the fxc of June 2010 that is named does not compile `hlsl-5.1`.
  - **The number is never the version of the language**, which is `--arch`: `--compiler fxc-5.0` asks for an fxc of the version 5.0, which no machine has, and the message adds that the version of HLSL is `--arch hlsl-5.0`.
  - `cs2x toolchains` lists every fxc and dxc of the machine with its version. `CS2X_FXC` and `CS2X_DXC` each name the only compiler of a Windows SDK there is, as without a version.
- `--compiler` names the compiler and `--arch` the version, and the two have to fit: `--compiler dxc --arch hlsl-5.0` and `--compiler fxc --arch hlsl-6.0` are refused. Without `--arch` and `--target` the version is the one of the compiler: `hlsl-5.0` with fxc, `hlsl-6.0` with dxc. The message names the compiler and the versions that fit.
- `--target` names the graphics API the stages are compiled for, with its version: Direct3D (`d3d-8` to `d3d-12`; `d3d-8` and `d3d-8.1` only when they are named), or Vulkan with `--compiler dxc` and HLSL 6.0 or later (`--target vulkan-1.2`; see "Graphics APIs").
- When a variable is set, nothing else is looked at.
- A compiler that is not found does not stop the HLSL from being written. The stage is then not compiled, its shader has no `.shader` file, the message says what was looked for, and the build ends with exit code 3. So does a stage the compiler refuses; its errors are passed on with the file and the line of the HLSL.
- `cs2x toolchains` shows the three compilers that were found, and their versions.

The GLSL target has two compilers of its own and uses a third to check, all of the Vulkan SDK. `cs2x` finds each, runs it where it is, and never installs, copies or changes one.

| Name | Compiler | What it does | How it is found |
|---|---|---|---|
| `driver` | the OpenGL driver of the machine a program runs on | compiles the GLSL of a shader for OpenGL when the program loads it. Nothing is compiled in the build: the `.shader` file holds the GLSL | it is not looked for |
| `glslc` | the GLSL compiler of the Vulkan SDK (shaderc) | compiles each stage of a shader for Vulkan to a SPIR-V module for the version of Vulkan `--target` names, Vulkan 1.0 without the option | `CS2X_GLSLC` (the executable, or the folder it is in), then the Vulkan SDK that `VULKAN_SDK` names, then `PATH` |
| | glslang, the reference compiler of GLSL | reads the shaders of a build for OpenGL, each stage and the stages linked, so that a shader the specification refuses is found in the build and not on a driver | `CS2X_GLSLANG`, then the Vulkan SDK that `VULKAN_SDK` names, then `PATH` (`glslang`, then `glslangValidator`) |

- A build for OpenGL needs no compiler. With glslang on the machine a shader it refuses has no `.shader` file, its errors are passed on with the file and the line of the GLSL, and the build ends with exit code 3. Without glslang the files are written unchecked. So is a shader that asks for an extension of GLSL glslang does not know (`--target-extension opengl-gpu-shader4`, `gles-draw-buffers`), with a warning that names the extension (CS2X9003).
- A build for Vulkan needs `glslc`. Without it the GLSL is written, no shader has a `.shader` file, the message says what was looked for, and the build ends with exit code 3. So does a stage `glslc` refuses.
- For Vulkan the HLSL target needs a dxc that writes SPIR-V, which is the one of the Vulkan SDK and not the one of the Windows SDK: `CS2X_DXC`, then the Vulkan SDK that `VULKAN_SDK` names, then `PATH`.
- The installer of the Vulkan SDK sets `VULKAN_SDK`. Its tools are in `Bin` of that folder on Windows and in `bin` elsewhere.

The Metal target has one compiler, Apple's. `cs2x` finds it, runs it where it is, and never installs, copies or changes it.

| Name | Compiler | What it does | How it is found |
|---|---|---|---|
| `metal` | Apple's compiler of the Metal Shading Language, which is two programs: `metal` and `metallib` | `metal` compiles the source of each stage for the version of the language (`-std=macos-metal2.3`) and for the oldest macOS that has the Metal of the build (`-mmacosx-version-min=11.0`), and `metallib` makes the library of Metal of it, which is what the `.shader` file holds for the stage | `CS2X_METAL` (the `metal` program, or the folder it is in, which has `metallib` too). Without it, on a Mac: the tools the Mac has selected (`xcrun -sdk macosx metal`). Anywhere else: a `metal` and a `metallib` in one folder of `PATH` |

- On a Mac the compiler is part of Xcode. Since Xcode 26 it is a component of its own, the Metal Toolchain, which Xcode downloads: `xcodebuild -downloadComponent MetalToolchain`. The Command Line Tools alone do not have it.
- A compiler takes the versions of the language it knows: the one of Xcode 26.1 compiles `msl-1.1` to `msl-4.0` and refuses `msl-4.1`, which the one of Xcode 27 compiles. A version the compiler refuses is an error of the build with what the compiler said, and exit code 3.
- Without the compiler the sources are written, no shader has a `.shader` file, the message says what was looked for, and the build ends with exit code 3. So does a stage the compiler refuses; its errors are passed on with the file and the line of the source. `--output-type source` writes the sources and runs no compiler, on any system.
- There is no build that puts the source of a stage into the `.shader` file for Metal to compile when a program runs: a shader of the Metal target is always built into libraries.
- Apple also has the two programs for Windows (the Metal Developer Tools for Windows), which `cs2x` would find on `PATH` or through `CS2X_METAL`. That was not tried: the shaders of the tests were built on Macs.
- What was run: every test shader was compiled for `msl-1.1` to `msl-4.1` with Xcode 27.3 on a Mac with an Apple M6, and for `msl-1.1` to `msl-4.0` with Xcode 26.1 on a Mac with an Intel processor and an AMD Radeon Pro 580X, and on both a program loaded the libraries from the `.shader` files, made a render pipeline of each shader, drew with it, and compared what Metal reports about its buffers, constants, textures, samplers and vertex values with the metadata. The libraries are built for macOS; nothing was built or run for iOS, iPadOS, tvOS or visionOS.
- `cs2x toolchains` shows the compiler that was found, and its version.

## Exit codes

| Code | Meaning |
|---|---|
| 0 | Success. |
| 1 | Errors in the C# program or its project. No C, JavaScript, Java, Python, BrightScript, HLSL, GLSL or Metal Shading Language code was written. |
| 2 | The command line is refused. Nothing was written. |
| 3 | The native build failed, a compiler was not found or cannot build for the platform, no node.js was found to run a JavaScript program with, no JDK was found to build a Java program with or `javac` refused it, no Python of the platform was found to run a Python program with, no node.js or no brs-node was found to run a BrightScript program with, a stage of a shader was not compiled (no compiler of HLSL for its version was found, no `glslc` was found for a shader of GLSL for Vulkan, no `metal` was found for a shader of the Metal Shading Language, or the compiler refused it), glslang refused a shader of GLSL for OpenGL, or the program ran past the time limit of `--run`. The C, JavaScript, Java, Python, BrightScript, HLSL, GLSL or Metal Shading Language code was written. A shader with a stage that was not compiled has no `.shader` file. |
| other | With `--run`: the exit code of the program, when it is not 0. |

`cs2x toolchains` ends with 3 when no C compiler was found.

## Command lines that are refused

All of these end with exit code 2 and a message on standard error.

| Command line | Why |
|---|---|
| no project, or two projects | One project is needed. |
| an option that does not exist | This includes `--help` and `--version` after a project. |
| an option without its value | `--platform`, `--arch`, `--arch-vs`, `--arch-ps`, `--compiler`, `--target`, `--output`, `--gc` and `--bdwgc` need one. |
| `--compiler` with a list of names, such as `--compiler clang,msvc`, or `--compiler` given twice | A run builds with one compiler. Another compiler is another run of `cs2x`. |
| `--compiler` with a name that is no compiler (`--compiler bsc`, `--compiler gcc-14x`), or with the name of a target (`--compiler python`) | The message lists the compilers of every target. For the name of a target it names the compiler that stands for it: `--compiler cpython`. For a GCC or Clang under another name or a path (`riscv64-linux-gnu-gcc`, `/usr/bin/clang-18`) it says how that one is picked: its full path in `CS2X_GCC` or `CS2X_CLANG`, with `--compiler gcc` or `clang`, and that one of a version is named by its numbers alone (`gcc-14`). For a word that begins with `msvc` and is no version (`msvc-v143`) it says that a Visual C++ is named by the numbers of its toolset ("Compilers"). A C compiler with a version in numbers is a compiler, whatever the numbers are: one the machine does not have is an error of the build, with exit code 3 ("Exit codes"). |
| `--platform` with a name that is no platform | When the name is a target, such as `--platform c` or `--platform java`, the message says which compiler names that target. When it is the version of a language or an engine (`--platform java-25`, `python-2.7`, `hlsl-5.0`, `es-2015`, `chrome-41`), the message says how it is given: `--compiler javac-25`, `--compiler cpython-2.7`, `--arch hlsl-5.0`, `--platform es6`, `--compiler js-chrome-41`. |
| a platform the target does not support | The target `c` supports native platforms and hosted platforms, the targets `java`, `python`, `hlsl`, `glsl` and `metal` support the systems of the native platforms, the target `js` supports JavaScript platforms, and the target `brightscript` supports Roku platforms: `--compiler js --platform win-11`, `--platform es6` without `--compiler js`, `--platform roku-11.5` without `--compiler brightscript`, and `--compiler javac --platform wasm-2.0` are refused. |
| `--arch` with a word that is no architecture; a processor the platform does not have (`--platform win-11 --arch x86`); a processor for a platform or a target without one (`--platform wasm-2.0 --arch x64`, `--compiler js --arch x64`, `--compiler cpython --arch arm64`, `--compiler fxc --arch x64`); `--arch none` for a platform with processors (`--platform win-11 --arch none`, and `--arch none` alone, for C and for Java); `--arch hlsl` or a version of it without `--compiler fxc` or `dxc`; `--arch glsl` or a version of it without `--compiler driver` or `glslc`; `--arch msl` or a version of it without `--compiler metal` | The message says what the architecture of the platform or the target is. |
| `--arch glsl-3.00`, or any number that is a version of the other language (`glsl-es-4.50`) | GLSL and GLSL ES count their versions apart. The message names the version that was meant: `glsl-es-3.00`. |
| `--compiler glslc` with a version before `glsl-4.20` or `glsl-es-3.10` | A shader for Vulkan says in its source where everything is bound, and older versions have no words for it. The message lists the versions for Vulkan. |
| `--compiler driver --target vulkan-1.1`, `--compiler glslc --target opengl-4.5` | Each compiler of GLSL compiles for its graphics APIs alone: `driver` for OpenGL and OpenGL ES, `glslc` for Vulkan. The message names the compiler of the other. |
| `--arch msl-1.0` | MSL 1.0 is the language of the first Metal of iOS, which no Mac has, and CS2X has no platform of iOS. The message says so and lists the versions. |
| `--compiler metal-2.3`, `--compiler metal-driver`, or any other word behind the name of the compiler | The target `metal` has one compiler, `metal`, and its name has no second part: the version of the language is the architecture (`--arch msl-2.3`). The message is the one every target has for such a word. |
| `--compiler metal --target vulkan-1.0`, `--compiler driver --target metal-2.3` | A graphics API of another shader target. The message names the compilers of the target, or targets, the API is of. |
| `--target` with a compiler that is none of `fxc`, `dxc`, `driver`, `glslc` and `metal`, or without a compiler | It is the graphics API of a shader build and does not name the output. With the name of a target (`--target java`) the message names the compiler that stands in its place (`--compiler javac`). |
| `--target` with a graphics API without its version (`--target d3d`, `vulkan`, `opengl`, `gles`) | The option names an API in one of its versions. The message lists the versions the API has. |
| `--target` with an API the compiler does not compile for (`--compiler dxc --target opengl-3.3`, `--compiler driver --target d3d-11`), or with a name that is no graphics API (`--target d3d11`, `--target vulkan-1.5`) | The message names the compilers of the target that is compiled for the API, and lists the APIs of the target of the command line. |
| `--target` with a version of the language the API does not take (`--target d3d-9 --arch hlsl-4.0`, `--target d3d-11 --arch hlsl-5.1`, `--target opengl-2.1 --arch glsl-3.30`, `--target gles-2.0 --arch glsl-es-3.00`, `--target vulkan-1.0 --arch hlsl-5.0`, `--target metal-2.2 --arch msl-2.3`) | The message names the versions the API takes and the APIs the version is for. See "Graphics APIs". |
| `--target d3d-8` with a version other than `hlsl-1.1`, `--target d3d-8.1` with one after `hlsl-1.4` | Direct3D 8 takes the first shader model alone; the message names what the API takes. |
| a Vulkan target with `--compiler fxc` | Only dxc compiles HLSL for Vulkan, from HLSL 6.0 on: `--compiler dxc --target vulkan-1.0`. |
| `--arch-vs` and `--arch-ps` with different versions and a `--target` other than `d3d-9` (`--arch-vs hlsl-3.0 --arch-ps hlsl-2.0 --target d3d-11`), or with versions of which no Direct3D 9 is one (`--arch-vs hlsl-5.0 --arch-ps hlsl-4.0`) | Direct3D 9 alone runs a vertex shader of one version with a pixel shader of another. Every other API takes one version for both: `--arch`. |
| `--arch-ps hlsl-3.0` with `--arch-vs` of an older version | Direct3D 9 runs a pixel shader of 3.0 with a vertex shader of 3.0 alone. The other way round is fine. |
| `--arch-vs hlsl-1.2`, `hlsl-1.3`, `hlsl-1.4` or `hlsl-2.b` with another version for `--arch-ps` | The version has no vertex shader of its own: its vertex functions are those of `hlsl-1.1` or `hlsl-2.0`, and the option is not built as one of those without a word. The message names the versions that have one. |
| `--platform` with a graphics API its system does not have (`--platform linux-standard-6 --target d3d-11`, `--platform win-8 --target d3d-12`, `--platform win-vista --compiler glslc`, `--platform macos-15 --target opengl-4.6`) | Options that do not go together. The message names the systems that have the API and the graphics APIs the compiler builds for the platform. It is the same for the API a build has without `--target`. See "Graphics APIs". |
| `--target vulkan-1.4` with `--compiler dxc` | dxc writes SPIR-V for Vulkan up to 1.3, and the shader is not built for 1.3 in place of 1.4. The message names `vulkan-1.0` to `vulkan-1.3`, and `--compiler glslc` for `vulkan-1.4`. |
| `--arch-vs` or `--arch-ps` with a word that is no version of HLSL (`--arch-vs 3.0`, `--arch-ps hlsl`), or with a compiler other than `fxc` and `dxc` | The options name a version of HLSL as `--arch` does (`hlsl-3.0`), and are for the target `hlsl` alone. |
| `--run` together with an output type other than `exe` (`--output-type exe-source`, `library`, `library-source`) | The source alone is not built, so nothing can be run, and a library is run by the host that loads it. |
| `--output-type` with a word that is no output type, with a type of a program for a shader build or a type of a shader build for a program (`--compiler fxc --output-type exe`, `--output-type source` for a C program), or given twice | The message lists the output types of the target. |
| `--output-type library` for a hosted platform (`wasm-2.0`, `asmjs`, `nacl-37`, `pnacl-37`), for `--compiler js` and for `--compiler brightscript` | No library is built there. The message names `--output-type library-source`. |
| `--output-library` without `--output-type library` or `library-source`, with a word other than `dynamic` and `static`, with `dynamic` for a hosted platform, or for the targets `js`, `java`, `python` and `brightscript` | The option is the kind of a library of the C target. |
| `--llvm-jit` together with `--output-type library` or `library-source` | A program as LLVM IR is started by a launcher, and a library is loaded by its host. |
| `--configuration` given twice, or with an empty name | A run reads its projects in one configuration. |
| `--compiler` with a version of a compiler CS2X does not have: `javac-17`, `cpython-3.3`, `js-ie-6`, `js-chrome-40`, `glslc-4.50`, `brightscript-9` | The message lists the names of that target. |
| `--gc`, `--bdwgc`, `--gc-min-allocation`, `--multi-file`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension` or `--thread-emulation` with `--compiler js` or the compiler of an engine | They are options of the target `c`. The message says why the option is not one of JavaScript. |
| `--single-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension` or `--thread-emulation` with `--compiler javac` | The message says why the option is not one of Java. |
| `--multi-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension` or `--thread-emulation` with `--compiler cpython` | The message says why the option is not one of Python. |
| `--multi-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension` or `--thread-emulation=stackful` with `--compiler brightscript` | The message says why the option is not one of BrightScript. |
| `--simd-level` with anything but `none`, `x86-64-v1`, `x86-64-v2`, `x86-64-v3`, `x86-64-v4`, `armv8-a`, `armv9-a` or `rv64gcv`; `--simd-vector` with anything but `<type>=<set>` entries of the types `vector64`, `vector128`, `vector256`, `vector512` and `vector` and the sets `software`, `sse2`, `sse4.2`, `avx2`, `avx512`, `neon`, `rvv` and `rvv256`; `--simd-extension` with a name that is no extension | The message lists the names. |
| `--simd-vector` with a type that is named more than once, or `--simd-extension` with a name that is given more than once, in one option or in two | A type has one set, and an extension is on or it is not. |
| `--simd-vector` with a set whose registers are wider than the type (`vector128=avx2`) | A type is computed in registers that are no wider than itself. `Vector64<T>` takes the sets of 128 bits, and `Vector<T>` any set. |
| `--simd-vector` with `rvv256` for a type, without `--simd-extension zvl256b` | Registers of 256 bits are an option of the vector extension of RISC-V, so a program is built for them only when the extension is named. |
| `--simd-level` with a level other than `none`, `--simd-vector` with a set other than `software`, or `--simd-extension`, for a platform with another processor than the level, the set or the extension is of, or for a hosted platform | A level, a set and an extension are those of one kind of processor: x64, ARM64 or 64-bit RISC-V. `--platform` names the platform; without it the program is for this machine. |
| `--simd-extension` with an extension whose level is above the level the program is built for (`--simd-extension avxvnni` without `--simd-level x86-64-v3`) | An extension needs its level and never raises it. The message names the level. |
| `--simd-extension` with `sve`, `sve2`, `svesha3`, `svesm4`, `sveaes`, `svepmull128` or `svebitperm` for macOS, or with Visual C++ (`--compiler msvc`) | No processor of Apple has SVE, and Visual C++ has no SVE vectors. With Visual C++ the build is refused where the compiler is chosen, after the C is written. |
| `--simd-extension sm4` for macOS on ARM64; `--simd-extension` with `sme2` or `smef64f64` for Windows, or next to an extension with SVE | No processor of Apple has the SM4 instructions. SME is for macOS and Linux, and a build with SVE is one for registers of 128 bits, which the streaming mode of SME does not have. |
| `--no-try-catch` with a target other than `brightscript` | A program without `try` and `catch` can only be built for the target `brightscript`. |
| `--run`, `--multi-file`, `--gc`, `--bdwgc`, `--gc-min-allocation`, `--collections`, `--optimization-level`, `--llvm-jit`, `--no-simd`, `--simd-level`, `--simd-vector`, `--simd-extension`, `--no-try-catch`, `--null-checks`, `--bounds-checks`, `--cast-checks`, `--arithmetic-checks`, `--argument-checks`, `--checks`, `--stack-nulling` or `--thread-emulation` with `--compiler fxc`, `dxc`, `driver`, `glslc` or `metal` | The message says why the option is not one of a shader. |
| `--compiler fxc` with `--arch hlsl-6.0`, or `--compiler dxc` with a version before it, which `--arch hlsl` and no `--arch` are too | The version of HLSL has one compiler: `fxc` up to `hlsl-5.1`, `dxc` for `hlsl-6.0`. |
| `--optimization-level` with anything but `0`, `1`, `2` or `3`, or `--optimization-level 1` or `3` together with `--debug` | A debug build is built without optimization. |
| `--gc` with anything but `portable` or `boehm` | |
| `--gc-min-allocation` with anything but a whole number from `64` to `1048576`, or together with `--gc boehm` | The message names the range and the defaults, or says that the option is one of PortableGC. |
| `--thread-emulation=` with anything but `stackful` or `nested` | |

Refused later, with another exit code:

| Command line | Exit code | Why |
|---|---|---|
| a project or a solution that does not exist, or a directory without a `.csproj` and without a solution file | 1 | |
| a directory with several `.csproj` files, or with no `.csproj` and several solution files | 1 | Pass the file. |
| a solution with no program for the target, or with several and no `--project` | 1 | The message names the programs. See "A solution". |
| `--project` with a name that is no C# project of the solution, with a name two of its projects have, or without a solution | 1 | |
| `--configuration` with a name other than `debug` and `release` that neither the project of the program nor its solution defines | 1 | The message lists the configurations. Nothing is compiled or written. |
| C# the subset does not have | 1 | The errors name the file and the line. |
| a project that turns nullable reference types on: `<Nullable>enable</Nullable>`, or any value but `disable` | 1 | CS2X has no nullable reference types (CS2X1009). The message names the project, and nothing is compiled or written. Remove the property, or set it to `disable`. |
| `--compiler js` for a program with unsafe code, with an `extern` member that has no `[CS2X.Native]`, or one that can start a thread | 1 | No JavaScript is written. |
| `--compiler js --run` and no node.js | 3 | The JavaScript was written before. |
| `--compiler javac` for a program with unsafe code or with an `extern` member that has no `[CS2X.Native]` | 1 | No Java is written. |
| `--compiler javac` with `--output-type exe`, and no JDK | 3 | The Java was written before. The message says what was looked for. |
| `--compiler cpython` for a program with unsafe code or with an `extern` member that has no `[CS2X.Native]` | 1 | No Python is written. |
| `--compiler cpython --run` and no Python of the version | 3 | The Python was written before. The message says what was looked for. |
| `--compiler brightscript` for a program with unsafe code or with an `extern` member that has no `[CS2X.Native]` | 1 | No BrightScript is written. |
| `--compiler brightscript --run` and no node.js or no brs-node | 3 | The BrightScript was written before. The message says what was looked for. |
| `--compiler fxc` or `dxc` for a project with something a shader does not have, with unsafe code or with an `extern` member that has neither `[Hlsl]` nor `[Native]` | 1 | No HLSL is written. See "The HLSL target". |
| `--compiler fxc` or `dxc` for a project without a class marked `[ShaderEmit]` | 1 | There is no shader to write. |
| `--compiler driver` or `glslc` for a project with something a shader does not have, or without a class marked `[ShaderEmit]` | 1 | No GLSL is written. See "The GLSL target". |
| `--compiler glslc` with `--output-type binary` when `glslc` is not on this machine, or a stage it refuses; `--compiler driver` for a shader glslang refuses | 3 | The GLSL was written before, and a shader that was not built has no `.shader` file. |
| `--compiler metal` for a project with something a shader does not have, or without a class marked `[ShaderEmit]` | 1 | No source of the Metal Shading Language is written. See "The Metal target". |
| `--compiler metal` with `--output-type binary` when Apple's compiler is not on this machine, or a stage it refuses | 3 | The sources were written before, and no shader that was not built has a `.shader` file. The message says what was looked for, and that `--output-type source` writes the sources alone. |
| `--compiler fxc` or `dxc` with `--output-type binary` when the compiler is not on this machine, or a stage the compiler refuses | 3 | The HLSL was written before, and a shader without all of its stages has no `.shader` file. The message says what was looked for. |
| `--run` for a program nothing on this machine runs: every `asmjs` program, which only a browser runs, and a `nacl-37` program for x86 on a 64-bit Windows | 3 | The program was built before, with its page. The message says why it is not run. |
| `--thread-emulation=stackful` for a platform without a way to switch stacks | 1 | Every hosted platform, and a machine that is neither Windows nor Linux. |
| `--thread-emulation`, with or without a kind, for a standard Linux (`linux-standard-6`, `linux-standard-7`) | 1 | A standard Linux has threads of its own. The message names the embedded platform of the same kernel (`linux-embedded-6`), where the option is allowed, and no C is written. A Linux machine is a standard Linux without `--platform`. |
| `--thread-emulation`, with or without a kind, for a macOS platform | 1 | macOS has threads of its own, and a program for it always uses them. No C is written. |
| `--gc boehm` for a platform BoehmGC is not allowed on | 1 | Every platform but Windows, Linux and macOS, so every hosted platform. The message names PortableGC, and no C is written. |
| `--compiler gcc`, `clang` or `msvc`, or the compiler of a hosted platform, when this machine does not have it; no `--compiler`, or `auto`, when this machine has no C compiler that builds for the platform | 3 | The C code was written before. The message says what was looked for, and that `--output-type exe-source` writes the C alone. |
| `--compiler gcc`, `clang` or `msvc` with a version no compiler of that name on this machine has (`--compiler msvc-14.30`, `gcc-15`, `msvc-2022`) | 3 | The C code was written before. The message lists the versions of that name the machine has, and no other compiler is used ("A compiler of one version"). |
| a compiler that cannot build for the platform, such as a `clang` for x64 with `--platform win-xp --arch x86` | 3 | The message says what the compiler builds for. |
| `--optimization-level 3` with Visual C++, or `--optimization-level 0`, `1` or `3` for a hosted platform | 3 | Visual C++ has no level above `/O2`, and the compiler of a hosted platform is given `-O2`. The C code was written before; the message for Visual C++ names `clang`. |
| `--llvm-jit` with a compiler other than Clang, for a platform other than a Windows x64 one, with `--gc boehm`, or with a Clang that has no LLVM library next to it | 3 | A program as LLVM IR is for Clang and Windows x64 so far. The C code was written before. |
| `--compiler gcc` for a Windows platform | 3 | GCC is not supported for Windows platforms. The C code was written before; the message names `clang` and `msvc`. |
| `--compiler gcc` for a macOS platform | 3 | GCC is not supported for macOS platforms. The C code was written before; the message names `clang`, the one of Apple's build tools. |
| `--gc boehm` in a build that is not the source alone, and no BoehmGC source | 3 | Run `ThirdParty/fetch-bdwgc.ps1` (on Linux and macOS `sh ThirdParty/fetch-bdwgc.sh`), or give the source with `--bdwgc` or `CS2X_BDWGC`. |

## Environment variables

| Variable | What it does |
|---|---|
| `CS2X_GCC` | Full path of the GCC executable to use. It is then the only GCC: no other is looked for, whatever platform is built for, and a version in `--compiler` (`gcc-14`) that is not its version names no compiler. A GCC that produces Windows programs is not used, and on a Mac the variable is not read. |
| `CS2X_CLANG` | Full path of the Clang executable to use. It is then the only Clang: no other is looked for, whatever platform is built for, and a version in `--compiler` (`clang-20`) that is not its version names no compiler. On Windows only the Clang that Microsoft provides with Visual Studio is supported and tested, and it is found without this variable; any other Clang named here is used as it is, unsupported and untested. On macOS the same holds for the Clang of Apple's build tools. |
| `CS2X_VCVARS` | Full path of `vcvars64.bat`. With it, that one Visual C++ is the only one, and a version in `--compiler` (`msvc-14.44`) that is not its version names no compiler. |
| `CS2X_BDWGC` | The BoehmGC source tree, when `--bdwgc` is not given. |
| `CS2X_LIBATOMIC_OPS` | The libatomic_ops source tree. Only BoehmGC with real threads and Visual C++ needs it. The default is `libatomic_ops` next to the BoehmGC source. |
| `CS2X_EMSCRIPTEN` | The directory of `emcc` of an Emscripten 2.0 or later, for `wasm-2.0`. |
| `CS2X_EMSCRIPTEN_FASTCOMP` | An Emscripten 1.x with the fastcomp backend, for `asmjs`: its emsdk, or the directory that has `emscripten` and `fastcomp` in it. |
| `CS2X_NACL_SDK` | A `pepper_NN` directory of the Native Client SDK, for `nacl-37` and `pnacl-37`. `NACL_SDK_ROOT`, the SDK's own variable, is read after it. |
| `CS2X_PYTHON2` | Full path of a Python 2.7, which the `pnacl-clang` tools are written in. It is also the Python 2.7 that runs a program built with `--compiler cpython-2.7`; for that it may be the folder the executable is in as well. |
| `CS2X_PYTHON3` | The Python 3 (3.4 or later) that runs a program built with `--compiler cpython-3.4`, which `cpython` alone means: the executable, or the folder it is in. |
| `CS2X_NODE` | Full path of the node.js that runs a `wasm-2.0` program, a program of the target `js`, or brs-node for a program of the target `brightscript`. It is also the node.js that `emcc-fastcomp` builds an `asmjs` program with. |
| `CS2X_BRS` | The brs-node that runs a program of the target `brightscript`: its script `brs.cli.js`, or the folder it was installed into with `npm install --prefix <folder> brs-node`. |
| `CS2X_JDK` | The folder of the JDK (25 or later) that builds and runs a program of the target `java`. `JAVA_HOME` is read after it, then `javac` on `PATH`. It is how a machine whose own JDK is older gets one for `cs2x`. |
| `CS2X_FXC` | The `fxc` that compiles the shaders of the target `hlsl` up to `hlsl-5.1`: the executable, or the folder it is in. |
| `CS2X_DXC` | The `dxc` that compiles the shaders of the target `hlsl` for `hlsl-6.0`: the executable, or the folder it is in. |
| `CS2X_DXSDK` | The folder of the DirectX SDK of June 2010, whose `fxc` compiles the pixel functions of `hlsl-1.1` to `hlsl-1.4`. `DXSDK_DIR`, the variable of its installer, is read after it. |
| `CS2X_GLSLC` | The `glslc` that compiles the shaders of the GLSL target for Vulkan: the executable, or the folder it is in. Without it the one of the Vulkan SDK is used (`VULKAN_SDK`, which the installer of the SDK sets), then the one on `PATH`. |
| `CS2X_GLSLANG` | The glslang that checks the shaders of the GLSL target for OpenGL: the executable, or the folder it is in. Without it the one of the Vulkan SDK is used, then the one on `PATH`. |
| `CS2X_METAL` | The `metal` that compiles the shaders of the Metal target: the program, or the folder it is in, which also has `metallib`. What it names is used or nothing is. Without it the compiler of the selected Xcode is used on a Mac (`xcrun`), and the one on `PATH` anywhere else. |
| `CS2X_CACHE` | Where `cs2x` keeps what a compiler of a hosted platform writes for itself. The default is the cache directory of the user (on Windows `%LOCALAPPDATA%\CS2X\cache`). |

## Examples

```
cs2x MyApp                                   write C for this machine to MyApp/obj/cs2x, and build it with the first compiler found
cs2x MyApp --output-type exe-source          the C alone; no C compiler is needed
cs2x MyApp --output-type library             a library a host loads (MyApp.dll, libMyApp.so, libMyApp.dylib), with cs2x_library.h
cs2x MyApp --output-type library --output-library static   a library that is linked into its host (MyApp.lib, libMyApp.a)
cs2x MyApp --run                             build with the first compiler found, and run
cs2x MyApp --configuration debug             the same program with the projects read in the configuration Debug (DEBUG is defined)
cs2x MyApp -c clang --run -- one two         build with Clang, and run with two arguments
cs2x MyApp --platform win-xp --arch x86 -c msvc  a program for Windows XP on 32-bit x86
cs2x MyApp --platform win-11 --arch arm64     a program for Windows 11 on ARM64 (exit code 3 after the C is written, unless this machine has that compiler)
cs2x MyApp --platform wasm-2.0 --run         WebAssembly, built with emcc and run by node.js
cs2x MyApp --platform nacl-37 --arch x64 -c auto   a Native Client program (.nexe)
cs2x MyApp --checks --debug --run            every check on, not optimized, for debugging
cs2x MyApp --gc boehm -c clang               BoehmGC instead of PortableGC
cs2x MyApp --multi-file -o out               one .c file per C# type, written to out
cs2x MyApp --platform wasm-2.0 --arch none   the same program, with the architecture it has anyway written out
cs2x MyApp --compiler js --run               JavaScript for any engine with ES6 (--platform es6), run by node.js
cs2x MyApp --compiler js-chrome-41           JavaScript for Chrome 41 and later only
cs2x MyApp --compiler javac                  Java source below MyApp/obj/cs2x/src, built into MyApp.jar with javac
cs2x MyApp --compiler javac --output-type exe-source   the Java source alone; no JDK is needed
cs2x MyApp --compiler javac-25 --platform linux-standard-6 --arch x64 --run   the same build, every word written out, and run
cs2x MyApp --compiler cpython --run          Python 3, one file (MyApp.py), run by the Python 3 that was found
cs2x MyApp --compiler cpython-2.7            the same program for Python 2.7
cs2x MyApp --compiler cpython --platform macos-26 --arch none   a Python program for macOS 26, every word written out
cs2x MyApp --compiler brightscript           a Roku channel: manifest, source/MyApp.brs and MyApp.zip
cs2x MyApp --compiler brightscript --platform roku-9.4 --run   the same for Roku OS 9.4, run on this machine in brs-node
cs2x Shaders --compiler fxc                  each shader as HLSL 5.0, built by fxc into one .shader file
cs2x Shaders --compiler fxc --arch hlsl-3.0  the same shaders for Direct3D 9 (shader model 3.0)
cs2x Shaders --compiler fxc --target d3d-9   the same: HLSL 3.0 is what Direct3D 9 has without --arch
cs2x Shaders --compiler fxc --arch-vs hlsl-3.0 --arch-ps hlsl-2.0   vertex shaders of 3.0 with pixel shaders of 2.0, for Direct3D 9
cs2x Shaders --compiler fxc --arch hlsl-2.a --target d3d-9          shader model 2.a
cs2x Shaders --compiler fxc --target d3d-8.1                        Direct3D 8.1: HLSL 1.4, and a vertex program without dcl and def
cs2x Shaders --compiler dxc --arch hlsl-6.0 --platform win-11 --target d3d-12   HLSL 6.0, built by dxc for Direct3D 12
cs2x Shaders --compiler fxc --output-type source   the HLSL alone
cs2x Shaders --compiler dxc --arch hlsl-6.0 --target vulkan-1.2              HLSL 6.0, built by dxc as SPIR-V for Vulkan 1.2
cs2x Shaders --compiler driver               each shader as GLSL 3.30 for OpenGL, which the driver compiles
cs2x Shaders --compiler driver --target opengl-2.1   GLSL 1.20, the one of OpenGL 2.1
cs2x Shaders --compiler driver --arch glsl-es-3.00 --platform win-11 --target gles-3.0   GLSL ES 3.00, for OpenGL ES 3.0 and WebGL 2
cs2x Shaders --compiler glslc --arch glsl-4.50 --platform win-11 --target vulkan-1.0     GLSL 4.50, built by glslc as SPIR-V for Vulkan 1.0
cs2x Shaders --compiler metal                each shader in MSL 2.3, built by Apple's compiler into one .shader file for Metal 2.3 (macOS 11)
cs2x Shaders --compiler metal --target metal-3.1   MSL 3.1, the one of Metal 3.1 (macOS 14)
cs2x Shaders --compiler metal --arch msl-2.0 --platform macos-15 --target metal-3.2   MSL 2.0, in libraries for macOS 15 and later
cs2x Shaders --compiler metal --output-type source   the .vert.metal and .frag.metal files alone, on any system
```

## The core library: differences from .NET

What the core library of a program built by CS2X does differently from the library of .NET when the program stays inside the subset: on every target, unless the heading names one. What the language does differently is in `SPEC.md`: when a static constructor runs, value types and nullable values, the numbers of each target, what a build without the checks does, what a target cannot tell apart, and what a shader does differently.

### `Array.Resize`

.NET always makes a new array, copies the items and leaves the old array as it was. CS2X resizes the array itself, the way the target resizes one, so growing an array item by item is cheap:

| Target | What `Array.Resize(ref array, n)` does |
|---|---|
| C | The garbage collector resizes the array, as `realloc` does: in place wherever the block of the array has the room, and as a new block with the items copied where it has not. With PortableGC and with BoehmGC. |
| JavaScript | An array of references or structs is resized in place. An array of numbers is a typed array, which has a fixed size: it is a new array with the items copied. |
| Java | A new array with the items copied: a Java array has a fixed size. |
| Python | The array is resized in place. |
| BrightScript | The array is resized in place. |

```csharp
int[] first = new int[4];
int[] second = first;
Array.Resize(ref first, 8);
second[0] = 1;             // .NET: the old array of 4 items. CS2X: the resized array, or an array that is no longer in use.
```

After the call only the variable that was passed is good to use. Any other reference to the array is to the resized array or to an array that is no longer in use, and a program must not rely on which. A negative size throws `ArgumentOutOfRangeException` only with `--argument-checks`.

### Collections

Collections are the generic ones of `System.Collections.Generic`. Nothing is boxed in CS2X, so a collection of objects could not hold a value type, and non-generic collections are not supported: naming a type of the namespace `System.Collections` (`IEnumerable`, `IEnumerator`) is an error when the program is built (CS2X1037).

- **`IEnumerable<T>` and `IEnumerator<T>`.** Modified from .NET: they have no non-generic base, and `IEnumerator<T>` is not an `IDisposable` and has no `object Current` and no `Reset`. What is left is `T Current { get; }` and `bool MoveNext()`, and `IEnumerator<T> GetEnumerator()`. Like every interface they are parameter types and constraints, never the type of a value.
- **`foreach` over a collection.** It calls the public `GetEnumerator()` of the collection and the `MoveNext()` of the enumerator directly and reads `Current`: no interface is called and nothing is allocated for an enumerator that is a struct. The enumerator is a struct or a class of its own, and one that is an `IDisposable` is disposed when the loop ends. A method with a parameter of the type `IEnumerable<T>` is compiled once for each type it is called with, and an array given for it is walked by index. `foreach` over a type without a public `GetEnumerator()` of its own (an extension method, or only the method of the interface) is an error when the program is built.
- **A collection of a program.** It needs the public `GetEnumerator()`, and implements the method of the interface only where it is to be passed as an `IEnumerable<T>`:

```csharp
public sealed class Ring<T> : IEnumerable<T>
{
    public Turn GetEnumerator() { return new Turn(this); }                      // what foreach calls
    IEnumerator<T> IEnumerable<T>.GetEnumerator() { return GetEnumerator(); }   // C# asks for it; never compiled

    public struct Turn : IEnumerator<T>
    {
        public T Current { get; private set; }                                  // a field
        public bool MoveNext() { ... }
    }
}
```

- **`List<T>`.** `Add`, `Insert`, `RemoveAt`, `Remove`, `Clear`, `Contains`, `IndexOf`, `ToArray`, `Count`, the indexer, and `foreach`. `Contains`, `IndexOf` and `Remove` compare with `EqualityComparer<T>.Default` (see "A value type is not an object" in `SPEC.md`). How a list keeps its items is the target's, and on C the layout's (`--collections`, see "Collection layout (speed or memory)"):

| Target | The array of a list | `Count` | `Add` |
|---|---|---|---|
| C (the default, `--collections speed`) | spare capacity, doubled when it is full | a field | stores the item and counts |
| C with `--collections memory` | exactly as long as the list | the length field of the array | resizes the array by one item (`Array.Resize`) |
| Python | exactly as long as the list | `len()` of the array | `append` of the array |
| BrightScript | exactly as long as the list | `Count()` of the array | `Push` of the array |
| JavaScript | spare capacity, doubled when it is full | a field | stores the item and counts |
| Java | spare capacity, doubled when it is full | a field | stores the item and counts |

- **A list that is changed while a `foreach` walks it.** .NET throws `InvalidOperationException` at the next step of the loop. CS2X checks nothing, on every target: the loop goes on over the list as it now is.
- **An index outside the list.** .NET throws `ArgumentOutOfRangeException`. CS2X checks nothing by default; with `--argument-checks` it throws `ArgumentOutOfRangeException` as well.
- **`GetBackingArray()`.** Not in .NET. It returns the array a collection keeps its items in, itself and not a copy: the fastest way to the items, and unsafe. What is written into it is written into the collection. On C by default, on JavaScript and on Java it is longer than the list, and only its first `Count` items are items of the list: its `Length` is not `Count`. On Python, on BrightScript, and on C with `--collections memory`, it is exactly as long as the list. It is the array of the collection only until the collection is next changed (`Array.Resize`): take it again after every change.
- **`[CS2X.NativeFieldName("path")]`.** Not in .NET. It makes a property written `{ get; }` another field under its own name: the property has no storage and no accessor, and reading it reads the field the path names. This is how `Count` of a list is the length field of its array on C with `--collections memory`:

```csharp
private T[] _items;

[CS2X.NativeFieldName("_items.length")]
public int Count { get; }
```

  Each part of the path is the name of a field, in C# or as `[CS2X.Native]` names it for the target. A property that has the attribute and is not an instance property written `{ get; }` is an error (CS2X1038), and so are a path that names no field and an assignment to the property.

The test programs are `Tests/Apps/Lists`, `Tests/Runtime/ListChanges` (with what .NET prints in `dotnet.txt`) and `Tests/Runtime/ListArrays`.

### Dictionaries and sets

`Dictionary<TKey, TValue>` and `HashSet<T>` are on every target but HLSL. A program writes them as in .NET:

```csharp
Dictionary<string, int> counts = new Dictionary<string, int>();
foreach (string word in words)
{
    int count;
    counts.TryGetValue(word, out count);
    counts[word] = count + 1;
}
foreach (KeyValuePair<string, int> pair in counts) Console.WriteLine(pair.Key + ": " + pair.Value);

HashSet<int> seen = new HashSet<int>();
if (seen.Add(number)) Console.WriteLine("first time");
```

- **`Dictionary<TKey, TValue>`.** `new Dictionary<TKey, TValue>()`, with a capacity, and with the pairs of another dictionary or of anything `foreach` gives pairs of. `Count`, the indexer, `Add`, `TryAdd`, `ContainsKey`, `ContainsValue`, `TryGetValue`, `GetValueOrDefault` (with and without a default), `Remove` (with and without the removed value), `Clear`, `EnsureCapacity`, `TrimExcess`, `Keys`, `Values`, and `foreach` over the pairs (`KeyValuePair<TKey, TValue>`), the keys and the values.
- **`HashSet<T>`.** `new HashSet<T>()`, with a capacity, and with the items of an array, a list, another set or anything else `foreach` walks. `Count`, `Add`, `Contains`, `TryGetValue`, `Remove`, `RemoveWhere`, `Clear`, `UnionWith`, `IntersectWith`, `ExceptWith`, `SymmetricExceptWith`, `IsSubsetOf`, `IsProperSubsetOf`, `IsSupersetOf`, `IsProperSupersetOf`, `Overlaps`, `SetEquals`, `CopyTo`, `EnsureCapacity`, `TrimExcess`, and `foreach`. A set operation is compiled once for each type it is called with (a set, a list, an array, the keys of a dictionary).
- **What they do not have.** Comparers: there is no constructor that takes an `IEqualityComparer<T>` and no `Comparer`. The interfaces `IDictionary<TKey, TValue>`, `ISet<T>`, `ICollection<T>` and the read-only ones. `Keys` and `Values` are collections of their own types with `Count`, `CopyTo` and `foreach` and nothing else. Using a member that is not there is an error of the C# compiler, before anything is built: no member throws to say it is not supported.
- **Keys.** A key is compared and hashed as `EqualityComparer<T>.Default` says (see "A value type is not an object" in `SPEC.md`), and nothing is boxed:

| Key | Equal when | Needs |
|---|---|---|
| a number, `bool`, `char`, an enum | `==` | nothing |
| `string` | the same text | nothing |
| a class | `Equals(object)` says so: the same object, unless the class overrides `Equals(object)` and `GetHashCode()` | nothing |
| a tuple | every element is equal | nothing |
| a struct | its `bool Equals(T other)` says so | the struct declares `bool Equals(T other)` and `int GetHashCode()` |

  A struct without the two methods cannot be a key: a value type has no `Equals(object)` in CS2X and inherits no `GetHashCode()`. It is an error when the program is built (CS2X1039 where the struct is written as the key type, and an error of the compiler where it arrives through a type parameter):

```csharp
public struct Cell
{
    public int Row, Column;
    public bool Equals(Cell other) { return Row == other.Row && Column == other.Column; }
    public override int GetHashCode() { return Row * 31 + Column; }
}

Dictionary<Cell, string> cells = new Dictionary<Cell, string>();   // without the two methods: CS2X1039
```

- **How each target keeps them.** Each core library has its own table, written for what its target does best:

| Target | An entry is found by | The entries |
|---|---|---|
| C (the default, `--collections speed`) | a hash table of CS2X: buckets, and a chain for each | one array of structs with spare room that doubles; an entry keeps its hash code |
| C with `--collections memory` | the same | one array of structs exactly as long as the dictionary; no hash code in an entry |
| JavaScript | the same | an array for each field of an entry (typed arrays for numbers), with spare room that doubles. `Map` and `Set` are not used: a `long` or a struct could not be their key |
| Java | the same | an array for each field of an entry (`int[]`, `long[]`, ...), with spare room that doubles. `HashMap` is not used: it would box every number |
| Python | a `dict` of Python | a list for each field of an entry |
| BrightScript | an `roAssociativeArray` | an `roArray` for each field of an entry |

  On Python a string, a number, a `bool`, a `char` or an enum is the key of the `dict` itself, and Python hashes it. On BrightScript the keys of an associative array are strings: a string is the key itself (the array tells upper case from lower case), and a `bool`, a `char`, an enum or a number without a fraction is the key as its text. Every other key is hashed by CS2X, the hash code is the key of the `dict` or the associative array, and the entries with one hash code are a chain. Which of the two a dictionary type does is decided when it is compiled.
- **A key that is not there, and a key that is there.** .NET throws `KeyNotFoundException` when the indexer reads a key the dictionary does not have, and `ArgumentException` when `Add` is given a key it has. CS2X checks nothing by default: the indexer returns the default of the value type (0, `false`, `null`, a struct of zeros), and `Add` replaces the value, as the indexer does. With `--argument-checks` both throw as in .NET. `TryGetValue`, `GetValueOrDefault`, `ContainsKey` and `TryAdd` are the ways to ask.
- **`null` as a key.** .NET throws `ArgumentNullException`. In CS2X `null` is a key like any other, for a class and for a string, with the checks and without them. On BrightScript a `null` string cannot be a key (an associative array has no such key): BrightScript ends the program with its own error.
- **The order of `foreach`.** .NET promises none. CS2X gives the entries in the order they were added as long as nothing was removed, on every target. After a removal the next key that is added takes the place of the last one removed. On C with `--collections memory` a removal moves the last entry into the place of the removed one.
- **Changed while a `foreach` walks it.** .NET throws `InvalidOperationException` when a dictionary or a set is added to during a `foreach`. CS2X checks nothing: what the loop then gives is not defined. `Remove` and `Clear` during a `foreach` are allowed, as in .NET. On C with `--collections memory` only `Clear` is: collect the keys and remove them after the loop.
- **Capacity.** A capacity is a number of entries the table has room for before it grows. On Python and BrightScript it is accepted and not used: their arrays grow themselves.
- **`double` and `float` keys.** They are compared with `==`: `0.0` and `-0.0` are one key, as in .NET, and a key that is `NaN` is never found and can be added more than once, where .NET finds it. On Python a `dict` looks at the object before it compares, so a `NaN` may be found there.
- **`--argument-checks` messages.** `KeyNotFoundException` has the message of .NET without the key ("The given key was not present in the dictionary."), and so has `ArgumentException` ("An item with the same key has already been added.").
- **The backing storage.** Not in .NET, and unsafe: the arrays a dictionary or a set keeps its entries in, themselves and not copies. Each target has its own, so code that uses them is written for one target (`#if CS2X_JS`, `CS2X_JAVA`, `CS2X_PYTHON`, `CS2X_BRIGHTSCRIPT`, and `CS2X_COLLECTIONS_MEMORY` for the layout of C):

| Target | `Dictionary<TKey, TValue>` | `HashSet<T>` |
|---|---|---|
| C | `Entry[] GetBackingArray()`: an entry has the fields `next`, `key` and `value` (and `hashCode` with `--collections speed`) | `Entry[] GetBackingArray()`: `next` and `value` (and `hashCode`) |
| JavaScript, Java, Python, BrightScript | `TKey[] GetBackingKeys()`, `TValue[] GetBackingValues()`, `int[] GetBackingNext()` | `T[] GetBackingArray()`, `int[] GetBackingNext()` |

  `GetBackingCount()` is the number of entries the arrays hold. An entry whose `next` is below -1 is free (its key was removed): skip it. C with `--collections memory` has no free entries. A value may be written; keys and `next` belong to the table. The arrays are those of the collection only until the collection is next changed.

```csharp
Dictionary<int, float>.Entry[] entries = weights.GetBackingArray();     // the C target
int used = weights.GetBackingCount();
for (int i = 0; i < used; i++)
{
    if (entries[i].next >= -1) entries[i].value *= 0.5f;
}
```

The test programs are `Tests/Apps/Dictionaries` and `Tests/Apps/HashSets`, which every target runs against what .NET prints, `Tests/Runtime/Tables` (what CS2X does and .NET does not), and `Tests/Diagnostics/Keys.cs` (CS2X1039).

### `[MethodImpl]`

`[MethodImpl(MethodImplOptions.AggressiveInlining)]` and the attribute with `NoInlining`, `NoOptimization`, `AggressiveOptimization` or no value are accepted on every target, so that code shared with .NET compiles. They ask something of a compiler and change nothing a program computes.

- **C target:** `AggressiveInlining` is passed on to the C compiler, on the function of the method, in single-file output. GCC and Clang get the `inline` of C99, which is a hint: the compiler weighs the function as one its author wants inlined and still decides by itself. Visual C++ gets its `__forceinline`, because its `inline` weighs too little. A build as C89 and multi-file output get nothing: C89 has no `inline`, and a function of multi-file output is called from other files, which do not see its body. The other values are ignored.
- **What it gains.** A method that is called in an inner loop and is too large for the compiler to inline by itself. SimpleRayBench has the attribute on such methods in its C# source, and its render time (the median of five runs, `win-11` on x64, 20 threads) is:

  | Compiler | Attribute ignored | `inline` | The compiler's "always inline" |
  |---|---|---|---|
  | Clang 22.1, `-O2` | 1.99 s | **1.80 s** | 1.82 s (`__attribute__((always_inline))`) |
  | Visual C++ 14.52, `/O2` | 2.60 s | 2.08 s | **1.88 s** (`__forceinline`) |

  The form in bold is the one the compiler gets. A program without the attribute is the same C as before.
- **JavaScript, Java, Python, BrightScript:** every value is ignored. These targets have nothing to pass the wish on to.
- The values of .NET that change what a method is (`Synchronized`, `InternalCall`, `ForwardRef`, `PreserveSig`, `Unmanaged`) are not there, so a program that names one does not compile.

### `Math` and `MathF`

- **`Math.Clamp`** is there for `byte`, `sbyte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `float` and `double`, on every target. A least value above the greatest throws `ArgumentException` only with `--argument-checks`; without it the result is one of the two.
- **`Math.Round(double)`, `Math.Round(double, int)`, `MathF.Round(float)` and `MathF.Round(float, int)`** round as .NET does without a `MidpointRounding`: to the nearest number, and a value halfway between two to the even one (`Math.Round(2.5)` is 2). A value from -0.5 up to zero gives the zero with the sign, as in .NET. The forms with `MidpointRounding` are not there. A number of digits outside 0 to 15 (`float`: 0 to 6) throws `ArgumentOutOfRangeException` only with `--argument-checks`.
- **`MathF` on the C target calls the float functions of C** (`sqrtf`, `floorf`, `ceilf`, `rintf`, `powf`, `sinf`, `cosf`) where the C standard of the build is C99 or later, which is every platform but Windows XP. That is what .NET calls, so a float is computed as a float: faster than as a double, and with the digits of .NET wherever the C library is the one .NET uses (SimpleRayBench writes the same image as .NET with it, byte for byte, and did not before). A build as C89 has no float functions: it computes with the double functions and makes the result a float again. `Sqrt`, `Floor`, `Ceiling` and `Round` give the same float both ways; `Pow`, `Sin` and `Cos` can differ in the last digit.
- **`MathF` on JavaScript, Java, Python and BrightScript** computes with the functions of `Math` and makes the result a `float` again, as before.

### `Array.Empty`, `Array.Clone`, `Random.NextSingle` and `Encoding.ASCII`

- **`Array.Empty<T>()`** is there on every target: an array without elements, the same one at every call for an element type, made when the program starts.
- **`Array.Clone()`** is there on every target: a new array of the same type with the same elements. The values of an array of numbers or structs are copied; the references of an array of objects refer to the same objects. It returns `object`, as in .NET, so a program casts it: `(Light[])lights.Clone()`. Each target copies in the way that is fastest for what the array is there:

  | Target | Numbers | References | Structs |
  |---|---|---|---|
  | C | one allocation and one copy of the memory | the same | the same |
  | JavaScript | a typed array made from the typed array (`new array.constructor(array)`), which the engine copies as one block | `array.slice()` | a new value for each element, copied from the element |
  | Java | `clone()` of the Java array | `clone()` of the Java array | `clone()` of the Java array, then an object of its own for each element |
  | Python | the slice of the whole list, `array[:]`, written where the call is | the same | `cs2x_array_clone_structs(array, Light_clone)`: a list comprehension that makes a new object for each element |
  | BrightScript | `cs2x_array_clone_plain(array)`: `Append` to a new `roArray`, one call of BrightScript | the same | `cs2x_array_clone_structs(array, Light_clone)`: a loop that makes a new object for each element |

  On JavaScript and Java one function of the runtime finds out what the array is when it runs (a typed array, the class of the Java array). On Python and BrightScript the emitter writes the copy for the element type the call names, and an array that is known as an `Array` only goes to a function that finds out (`cs2x_array_clone`). A Python program whose arrays say what they are (a build with `--cast-checks`, a program that tests for an array type) always goes to that function, which keeps the class of the array.

  What was measured for the choice: in node.js 24 the typed array made from a typed array was faster than `slice()` at every length (by 4 to 30 percent; 16, 1,000 and 100,000 elements of `int` and `double`) and as fast as `set` into a new array or faster, and `slice()` of a typed array is missing in Chrome before 45 and Safari before 10; `slice()` of an array of references was up to twice as fast as a loop. In Python 3.14 and 2.7 `array[:]` was as fast as `array.copy()`, which only Python 3 has, and faster than `list(array)` for a short array (16 elements: 40 ns against 48 ns in Python 3, 96 ns against 136 ns in Python 2.7), and a list comprehension was within a tenth of `map` (faster in Python 3, slower in Python 2.7 for a long array). In the BrightScript simulator `Append` was 13 times as fast as a loop that stores each element, and for structs a loop that stores each element a tenth faster than `for each` with `Push`; nothing was measured on a Roku device.
- **`Random.NextSingle()`** is there on every target. With a seed it gives the numbers .NET gives for that seed; without one it has 24 random bits.
- **`System.Text.Encoding.ASCII`** is there on every target, and it is the only encoding: `GetBytes(string)`, `GetBytes(string, int, int, byte[], int)`, `GetByteCount(string)`, `GetCharCount(byte[], int, int)`, `GetString(byte[])` and `GetString(byte[], int, int)`. A character above U+007F and a byte above 0x7F become a question mark, as in .NET. A null argument and a range outside a string or an array throw (`ArgumentNullException`, `ArgumentOutOfRangeException`, `ArgumentException`) only with `--argument-checks`. The other encodings of .NET (`UTF8`, `Unicode`, `GetEncoding`), the forms that take a `char[]` or a span, and encoders and decoders are not there.

The test programs of the members every target has are `Tests/Apps/LibraryMembers` and, for `Array.Clone`, `Tests/Apps/ArrayClone`, which every target runs against what .NET prints.

### Time, files and processors

`System.Diagnostics.Stopwatch` with `System.TimeSpan`, and `Environment.ProcessorCount`, are there on the C, JavaScript, Java, Python and BrightScript targets. `System.IO.FileStream` is there on the C target only: a program that names it on another target is refused by the C# compiler. On C each is native code of its own that a program has only when it uses the type (`cs2x_clock.c`, `cs2x_files.c`, `cs2x_processors.c`). On the other targets the clock and the number of processors are a few functions of the runtime of the target, and a `TimeSpan` is C# of the core library, its own copy on each target.

**`Stopwatch`** has `StartNew`, `Start`, `Stop`, `Reset`, `Restart`, `IsRunning`, `Elapsed`, `ElapsedMilliseconds`, `ElapsedTicks`, `Frequency`, `IsHighResolution`, `GetTimestamp` and `GetElapsedTime`, as in .NET. Its clock is one that never goes back, on C:

| Platform | Clock | `Stopwatch.Frequency` |
|---|---|---|
| Windows | `QueryPerformanceCounter` | what Windows says: 10,000,000 on a current one |
| Linux, macOS | `clock_gettime(CLOCK_MONOTONIC)` | 1,000,000,000 |
| `wasm-2.0`, `asmjs` | the clock of the host (`emscripten_get_now`) | 1,000,000; a browser may round what it gives |
| `nacl-37`, `pnacl-37` | none | the program does not build: the C compiler stops at an `#error` that says so |

and on the other targets the finest clock of that kind the target has:

| Target | Clock | `Stopwatch.Frequency` | `IsHighResolution` |
|---|---|---|---|
| JavaScript | `performance.now()` where the engine has it (a browser, node.js from version 16 on), else `process.hrtime()` of node.js, else `Date.now()`; chosen once when the program starts | 10,000,000 | true; false with `Date.now()` |
| Java | `System.nanoTime()` | 1,000,000,000 | true |
| Python 3 | `time.perf_counter()` | 10,000,000 | true |
| Python 2.7 | `time.clock()` on Windows; `time.time()` on every other system | 10,000,000 | true |
| BrightScript | one `roTimespan`, made at the first reading: `TotalMilliseconds()` | 1,000 | false |

What differs on those targets:

- **`Frequency` and `IsHighResolution` are constants** there (`IsHighResolution` of JavaScript is a property), where `Frequency` is a property that asks the system on C and both are fields in .NET.
- **JavaScript and Python count in ticks of 100 nanoseconds**, the ticks of a `TimeSpan`, so no count is ever converted: a `long` is two numbers in JavaScript, and a conversion would be a 64-bit division at every reading. A browser makes `performance.now()` coarser on purpose (5 microseconds to 1 millisecond, by browser and setting), and `Date.now()`, which only an engine without the two others gets, is the time of day in milliseconds and can be set back.
- **Python 2.7 off Windows has no clock that only goes forward** (`time.clock()` is the processor time of the program there), so a `Stopwatch` reads the time of day, which can be set back while it runs. Python 3 and Python 2.7 on Windows have the real one.
- **BrightScript counts milliseconds**, and a time shorter than that is 0. The count is a 32-bit integer of BrightScript and starts over after 24.8 days of a channel that runs that long. `TotalMicroseconds()` of a `roTimespan` is finer and not used: its 32-bit integer starts over after 35 minutes, and the functions that give a 64-bit integer are those of Roku OS 15.3.

**`TimeSpan`** is a value with one `long` of ticks of 100 nanoseconds, as in .NET: the constructors from ticks and from days, hours, minutes, seconds and milliseconds, `Ticks`, `Days`, `Hours`, `Minutes`, `Seconds`, `Milliseconds`, `TotalDays` to `TotalMilliseconds`, `FromTicks` and `FromDays` to `FromMilliseconds`, `Add`, `Subtract`, `Negate`, `Duration`, `+`, `-`, the comparisons, `Equals`, `CompareTo`, `GetHashCode`, and `ToString()`, which gives the text of .NET (`00:00:01.5000000`, `1.02:03:04`). What differs:

- `Zero`, `MinValue` and `MaxValue` are properties, where they are fields in .NET.
- Nothing is checked: a time outside the range of the type is a number that left its range, where .NET throws `OverflowException`.
- `ToString` takes no format, and there is no `Parse`. The units smaller than a millisecond (`Microseconds`, `Nanoseconds`) and the arithmetic with a number (`*`, `/`) are not there.
- On BrightScript the totals (`TotalDays` to `TotalMilliseconds`) are printed as BrightScript prints a `double`, with six digits, as every `double` there.

**`FileStream`** (C target only) reads and writes a file as bytes: the constructors with a `FileMode`, a `FileAccess` and a `FileShare`, `Read`, `ReadByte`, `Write`, `WriteByte`, `Flush`, `Seek`, `Position`, `Length`, `CanRead`, `CanWrite`, `CanSeek`, `Close` and `Dispose`, so `using` works. It is a file of the C library, with the buffer of the C library, and the same code on every platform. What differs from .NET:

- **It is no `Stream`.** There is no such base class, and no `StreamReader`, `StreamWriter` or `File`: a program reads and writes bytes, and makes them of text with `Encoding.ASCII`.
- **What the system refuses is an exception, as in .NET:** `FileNotFoundException` for a file that has to be there and is not (`Open`, `Truncate`), `IOException` for a file that must not be there and is (`CreateNew`), for one that cannot be opened, and for a write, a flush, a seek or a close that fails. The exceptions for a folder that is not there and for a file the program may not open (`DirectoryNotFoundException`, `UnauthorizedAccessException`) are `IOException` here.
- **What only a mistake of the program causes is checked with `--argument-checks` and not otherwise**, as everywhere: a `FileMode` and a `FileAccess` that do not go together, a buffer that is null or too short, reading a file that was opened to be written, and using a file after it was closed (`ObjectDisposedException`). Without the option the last one is undefined.
- **`FileShare`** is kept on Windows, but for `Delete`. Linux and macOS let every program open a file, and the value means nothing there.
- **A file that is opened to be written without being emptied** (`Open` or `OpenOrCreate` with `FileAccess.Write`) is opened for reading as well, which is the only way C has: the program needs the right to read it.
- **`Append`** writes at the end of the file wherever `Seek` went, where .NET refuses to seek before the end.
- **Whether a file exists** is found by opening it, so between that and making it (`CreateNew`) another program can make the file.
- **A file that is not closed** stays open until the program ends, and what is in its buffer is written then. Nothing closes a `FileStream` that the garbage collector frees.
- **The name** is given to Windows as it is (UTF-16) and to every other system in UTF-8. There are no asynchronous forms, no `SetLength`, no `Lock`, no buffer size and no `FileOptions`.
- **On the hosted platforms** a file is what the host gives the program. A program built with Emscripten (`wasm-2.0`, `asmjs`) has a file system in its own memory: what it writes is gone when it ends, unless the page or the command that runs it gives it another one. A place in a file is a `long` of C there, 2 GB at most.

**`Environment.HasShutdownStarted`** and the attribute `System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute` are there on the C target (the Micro runtime included) and on the JavaScript, Java, Python and BrightScript targets, for a program that is built as a library (`--output-type`). The attribute has `EntryPoint` and no `CallConvs`. The property is always false in a program built as an executable. `SPEC.md` ("A program built as a library") has the rules.

**`Environment.ProcessorCount`** is the number of processors the system has: `GetActiveProcessorCount` on Windows (all processor groups; a program for `win-xp` or `win-vista` asks `GetSystemInfo`, which counts 64 at most, since those systems do not have the function), `sysconf(_SC_NPROCESSORS_ONLN)` on Linux, macOS and the hosted platforms, and 1 where the system does not say. .NET takes from that number what a limit on the process takes (an affinity mask, the processor quota of a container, `DOTNET_PROCESSOR_COUNT`); a CS2X program gets the number of the system. That is the C target. On the other targets it is what the target says:

| Target | `Environment.ProcessorCount` |
|---|---|
| JavaScript | node.js: `os.availableParallelism()`, which takes off what an affinity mask takes, and the number of processors node.js lists before version 18.14. A browser: `navigator.hardwareConcurrency`, which a browser may make smaller than the truth. 1 where the engine does not say. Asked once, the first time. |
| Java | `Runtime.availableProcessors()`, asked at each call: made smaller by an affinity mask and by the limit of a container, as in .NET. |
| Python | `os.cpu_count()` on Python 3 and `multiprocessing.cpu_count()` on Python 2.7, asked at each call: the processors of the machine, whatever limit the process has. 1 where Python does not say. |
| BrightScript | 1, always: a channel runs on one thread whatever processor the device has, and BrightScript has nothing that says how many there are. |

The test programs are under `Tests/C`, run by `CoreLibraryTests`: `Stopwatch`, `Files`, `MathFloat`, `Inlining`, `Processors` and `TimedWorkers` (the clock, a file and the number of processors in a program with threads), each against what .NET prints, as one file and as many, as the C standard of the platform and as strict C89, and for `wasm-2.0`; `CheckedMembers` is what `--argument-checks` finds. `CoreLibraryTargetTests` runs `Stopwatch` and `Processors` on JavaScript, Java, Python 3, Python 2.7 and BrightScript as well (BrightScript prints its own numbers: `expected.brightscript.txt`), and reads the generated code of `Tests/Apps/ArrayClone` for the copy each target was said to make above.

### `Parallel`

`System.Threading.Tasks.Parallel` is there on the C, JavaScript, Java, Python and BrightScript targets, modified from .NET to fit CS2X. It has no task and no thread pool behind it, and `Task`, `async` and `await` are not part of it.

| Member | What it does |
| --- | --- |
| `Parallel.For(from, to, body)` | The body for every index from `from` up to, not including, `to`. With `int` indices and an `Action<int>`, or with `long` indices and an `Action<long>`. |
| `Parallel.ForEach(source, body)` | The body for every element of an array or every item of a `List<T>`. No other collection is taken: there is no overload for `IEnumerable<T>`. A list must not be changed while the loop runs, since the loop reads the array of the list (`GetBackingArray`). |
| `Parallel.Invoke(actions)` | Every `Action`, each once. |
| `ParallelOptions.MaxDegreeOfParallelism` | Each of the three takes a `ParallelOptions` in front of the body. The number is the most threads the loop runs on, the calling thread included; -1, the default, is one for each processor. |
| `ParallelLoopResult.IsCompleted` | What `For` and `ForEach` return. It is always true. |

What is different from .NET:

- The body is a method or a local function, never a lambda (`Parallel.For(0, n, Render)`), as everywhere in CS2X. A local function reads and writes the variables of its method as in C#.
- There is no `ParallelLoopState` (no `Break` and no `Stop`), no overload with a value for each thread (`localInit`, `localFinally`), no `Partitioner`, no `CancellationToken` and no `TaskScheduler`.
- A body that throws ends the loop: the rounds that were not begun are not run, the loop waits for the rounds that are running, and the caller gets an `AggregateException` whose `InnerException` is the first exception a body threw. It holds that one exception only: there is no `InnerExceptions`. In a build without `try` and `catch` (BrightScript) the exception ends the program where it is thrown, as every exception does there.
- Nothing of it is checked by default. With `--argument-checks` a body, a source or an array of actions that is null throws `ArgumentNullException`.

How a loop is run is decided by the target:

| Target | How |
| --- | --- |
| C, Java, Python | On threads. A loop starts its threads when it is called and waits for them before it returns, and the calling thread is one of them: with no thread pool, each call makes the threads again, so a loop is for work that takes much longer than starting a thread. There are as many threads as processors (`Environment.ProcessorCount`), no more than `MaxDegreeOfParallelism` and no more than rounds. The threads take the rounds in ranges, each from one shared position (a range is an eighth of the share of a thread, at least one round), so a thread whose rounds take longer leaves the rest to the others. A program that uses `Parallel` is a program that can start a thread, with everything that means for its target and platform ("Threads"). |
| JavaScript | In order, on the calling thread. A JavaScript program has one thread, and a program that uses `Parallel` is not refused as one that starts a thread is. |
| BrightScript | In order, on the calling thread: a Roku channel runs its code on one thread. The loop does not use the thread emulation, and a program that only uses `Parallel` has none of it. |

Running every round in order on the calling thread is one of the ways .NET may run such a loop, so a body that is right for .NET is right there. `MaxDegreeOfParallelism` changes nothing on those two targets.

On Python the threads of a loop are threads of the system, and whether two of them compute at the same time is up to the Python that runs the program: the usual Python lets one thread run Python code at a time (the interpreter lock), so a loop that only computes is not faster there than on one thread; a Python built without that lock (free-threaded, from 3.13 on) runs them at once.

The test program is `Tests/Threads/ThreadParallel`, which every target runs against what .NET prints.

### Vectors (C target)

The C target has the vector types of `System.Numerics` and `System.Runtime.Intrinsics`. It is the one target that computes them with SIMD: the JavaScript, the Java, the Python and the BrightScript target have the same types in their own language ("Vectors on the other targets", below), and the HLSL target has none of them. On the C target they are computed with plain C unless the build asks for SIMD, and then with SIMD instructions where the platform has them ("Vectors and SIMD" under "Options"); a program prints the same either way.

| Type | What it is in C | SIMD on x64, ARM64 and RISC-V, in a build that asks for it |
|---|---|---|
| `Vector<T>` | 128 bits of `T`: 16 `sbyte` or `byte`, 8 `short` or `ushort`, 4 `int`, `uint` or `float`, 2 `long`, `ulong` or `double`. 256 bits in a build that computes it with AVX2 or with `rvv256`, 512 bits with AVX-512 | every operation that its instruction set has an instruction for; the rest element by element |
| `Vector64<T>`, `Vector128<T>`, `Vector256<T>`, `Vector512<T>` | that many bits of `T`, in every build | the same; a type wider than the registers of its set is computed in halves (on RISC-V in a group of registers) |
| `Vector4`, `Quaternion` | the same C type as `Vector128<float>` | everything that computes with all four floats |
| `Matrix4x4` | sixteen `float` fields, the same in every build | `*` of two matrices and `Vector4.Transform`: a row at a time |
| `Vector2`, `Vector3` | a struct of two and of three `float` fields | none |

`Vector2` and `Vector3` stay plain structs on purpose. A SIMD register holds four floats, so a `Vector3` in one would take 16 bytes where it takes 12, or would have to be loaded and stored around every operation, and both cost more than they save. `System.MathF` (`Sqrt`, `Sin`, `Cos`, `Floor`, `Ceiling`, `Round`, `Pow`, `Abs`, `Min`, `Max`, `PI`, `E`) comes with the types; "`Math` and `MathF`" says what computes it.

What differs from .NET:

- **`Vector<T>` is as wide as the build makes it.** 128 bits on every platform and in every build without an option, 256 or 512 bits on x64 in a build that computes it with AVX2 or AVX-512 (`--simd-level x86-64-v3`, `--simd-vector vector=avx512`), and 256 bits on RISC-V with `rvv256` (`--simd-extension zvl256b`). `Vector<T>.Count` is a constant of the build; with `--no-simd` it is the count of 128 bits, whatever the level and `--simd-vector` say. In .NET it is as wide as the processor the program runs on allows (8 `float` with AVX2), so a .NET program must not assume a count, and neither should a program that is also run by .NET.
- **The element types.** `sbyte`, `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `float` and `double`, for `Vector<T>` and for the four types of a fixed width. A vector of anything else (`bool`, `char`, a struct) is an error when the program is built (CS2X2001), where .NET throws `NotSupportedException` when it runs.
- **`X`, `Y`, `Z` and `W` of a `Vector4` and a `Quaternion` are properties.** They are fields in .NET. A C compiler keeps a SIMD register as a whole, so an element is read and written through a function: `vector.X = 1` and `vector.X += 1` work, `ref vector.X` and `out vector.X` do not exist. The fields of `Vector2`, `Vector3` and `Matrix4x4` (`M11` to `M44`) are fields.
- **Size and alignment.** With SIMD a `Vector<T>`, a `Vector4`, a `Quaternion` and a vector of a fixed width are aligned to 16 bytes at most (a `Vector64<T>` to 8), also one of 256 or 512 bits, so a struct or a class that holds one after a smaller field has padding before it; without SIMD they are aligned like their elements. A program must not depend on either.
- **`Vector.Min` and `Vector.Max`, and those of `Vector4` and of the types of a fixed width**, give `left < right ? left : right` and `left > right ? left : right` for each element, which is what the SSE instructions do: when one of two floats is NaN the result is the right one, and of `-0.0` and `0.0` it is the right one. .NET gives NaN and orders the two zeros.
- **Sums are added in order.** `Vector.Sum`, `Vector.Dot`, `Vector4.Dot`, the lengths and `Sum` and `Dot` of the types of a fixed width add the elements from the first to the last, in every build. .NET adds them in pairs where it uses SIMD, so a sum of floats can differ from .NET in its last digits.
- **Integers wrap around** in `+`, `-`, `*`, unary `-`, `Vector.Abs`, `Vector.Sum` and `Vector.Dot`, as in .NET. `Vector.SquareRoot` of an integer vector is the square root of each element as a `double`, cut to an integer; of a negative element it is not defined.
- **Nothing is checked by default.** A vector made from an array that is too short, `CopyTo` into one, an element index outside the vector and an integer vector divided by a zero are undefined behaviour. `--bounds-checks` raises `IndexOutOfRangeException` for the first three (.NET: `IndexOutOfRangeException`, `ArgumentException` and `ArgumentOutOfRangeException`), `--null-checks` raises `NullReferenceException` for an array that is null, and `--arithmetic-checks` raises `DivideByZeroException` and `OverflowException` as for an `int`.
- **`Matrix4x4.Invert`** of a matrix that has no inverse returns false and a matrix of zeros (.NET: of NaN). `CreatePerspectiveFieldOfView` and the other `Create` methods do not validate their arguments.
- **A vector is a value type and no object**, as every value type in CS2X ("A value type is not an object" in `SPEC.md`): there is no `Equals(object)`, and `Console.WriteLine(vector)` is written `Console.WriteLine(vector.ToString())`. `ToString()` gives the form of .NET (`<1, 2, 3, 4>`, a quaternion as `{X:0 Y:0 Z:0 W:1}`), with the numbers as CS2X writes them, and takes no format.
- **`Vector.IsHardwareAccelerated`**, and `IsHardwareAccelerated` of `Vector64`, `Vector128`, `Vector256` and `Vector512`, are constants of the build: true where the type is one SIMD register as wide as itself (with the vector extension of RISC-V: one vector, in a register or a group of them), false where it is computed in halves or in plain C: in a build without a level and without a set for the type, with `--no-simd`, and on every platform and with every compiler without SIMD. In .NET they say what the processor the program runs on has.
- **The types of a fixed width** (`Vector64<T>`, `Vector128<T>`, `Vector256<T>`, `Vector512<T>`, and the static classes `Vector64`, `Vector128`, `Vector256` and `Vector512`) have the same members as each other, and each is there in every build and on every platform: a `Vector512<T>` works on a processor without AVX-512 and without SIMD, in halves or in plain C. What is said above about `Vector<T>` holds for them: the element types, the sums in order, `Min` and `Max`, the integers that wrap around, what a build checks, and that a vector is no object. They have no `IsSupported`: every one of the ten element types is supported, and another one does not compile.
- **What is there.** `Vector<T>`: `Count`, `Zero`, `One`, `AllBitsSet`, the constructors from a value, from an array and from an array and an index, the indexer, `CopyTo`, `+ - * /` (and `*` and `/` with a single value), unary `-`, `& | ^ ~`, `==`, `!=`, `Equals`, `GetHashCode`, `ToString`. `Vector`: `Add`, `Subtract`, `Multiply`, `Divide`, `Negate`, `BitwiseAnd`, `BitwiseOr`, `Xor`, `AndNot`, `OnesComplement`, `ConditionalSelect`, `Equals`, `LessThan`, `LessThanOrEqual`, `GreaterThan`, `GreaterThanOrEqual` and each of the five with `All` and `Any`, `Min`, `Max`, `Abs`, `SquareRoot`, `Sum`, `Dot`, and three that .NET spells otherwise: `WithElement(vector, index, value)`, `AsVector(Vector4)` (the four floats, and zeros after them in a wider vector) and `AsVector4(Vector<float>)` (its first four floats). `Vector64<T>`, `Vector128<T>`, `Vector256<T>` and `Vector512<T>`: `Count`, `Zero`, `One`, `AllBitsSet`, the indexer, `+ - * /` (and `*` and `/` with a single value), unary `-`, `& | ^ ~`, `==`, `!=`, `Equals`, `GetHashCode`, `ToString`. `Vector64`, `Vector128`, `Vector256` and `Vector512`: `IsHardwareAccelerated`, `Create` from a value, from an array and from an array and an index, `GetElement`, `WithElement`, `ToScalar`, `CopyTo` to an array and to an array and an index, `Add`, `Subtract`, `Multiply`, `Divide`, `Negate`, `BitwiseAnd`, `BitwiseOr`, `Xor`, `AndNot`, `OnesComplement`, `ConditionalSelect`, `Equals`, `LessThan`, `LessThanOrEqual`, `GreaterThan`, `GreaterThanOrEqual` and each of the five with `All` and `Any`, `Min`, `Max`, `Abs`, `Sqrt`, `Sum`, `Dot`; and for the three wider ones `Create(lower, upper)` from two vectors of half the width, `GetLower` and `GetUpper`. `Vector2`, `Vector3` and `Vector4`: the constructors, `Zero`, `One`, the unit vectors, the operators and their named forms, `Dot`, `Length`, `LengthSquared`, `Distance`, `DistanceSquared`, `Normalize`, `Min`, `Max`, `Abs`, `SquareRoot`, `Clamp`, `Lerp`, `CopyTo`, and for `Vector2` and `Vector3` `Reflect`, for `Vector3` `Cross`, `TransformNormal` and `Transform` by a `Matrix4x4` and by a `Quaternion`, for `Vector4` `Transform` by a `Matrix4x4`. `Quaternion`: the constructor of four numbers, `Identity`, `IsIdentity`, `+`, `-`, `==`, `!=`, `*` (two rotations, and a rotation and a number), `Concatenate`, `Dot`, `Length`, `LengthSquared`, `Normalize`, `Conjugate`, `Inverse`, `CreateFromAxisAngle`, `CreateFromYawPitchRoll`. `Matrix4x4`: the constructor of sixteen numbers, `Identity`, `IsIdentity`, `Translation`, `*` (two matrices, and a matrix and a number), `+`, `-`, `==`, `!=`, `Transpose`, `GetDeterminant`, `Invert`, `CreateTranslation`, `CreateScale`, `CreateRotationX`, `CreateRotationY`, `CreateRotationZ`, `CreateFromQuaternion`, `CreateLookAt`, `CreatePerspectiveFieldOfView`, `CreateOrthographic`.
- **What is not there.** Everything of .NET that is not in the list above, which is an error of the C# compiler where it is used: the shifts, the conversions between element types (`As...`, `Widen`, `Narrow`, `ConvertTo...`), `Ceiling`, `Floor` and `Round` of a vector, everything that takes a `Span<T>`, `Quaternion.Slerp` and `Lerp`, `Matrix3x2`, `Plane`. Of the types of a fixed width also `Create` from a list of elements, `CreateScalar` and `CreateSequence`, `WithLower` and `WithUpper`, `Shuffle`, `ExtractMostSignificantBits`, `Load` and `Store`, the conversions between the widths and to and from `Vector<T>`, `Vector2`, `Vector3` and `Vector4` (`AsVector128`, `ToVector256` and the like), and the SVE classes of `System.Runtime.Intrinsics.Arm` (`Sve`, `Sve2`). The other hardware classes are there: "The intrinsics classes (C target)", below.

The test programs are `Tests/Simd/Vectors` (`Vector<T>`), `Tests/Simd/Fixed` (the four types of a fixed width), `Tests/Simd/Geometry` and `Tests/Simd/Checks`. Each is built without an option, with SIMD (`--simd-level x86-64-v1`, `armv8-a` or `rv64gcv`, as the processor of the test machine is), with `--no-simd` (alone, and next to a level and sets, which must be the build without them), as strict C89, with the intrinsics that Visual C++ gets, at every level of the processor, with vector types on sets above and below the level and with extensions, and prints the same in all of them; `Vectors` prints whole `Vector<T>` and has an expected output for each width (`expected.txt`, `expected-256.txt`, `expected-512.txt`). `Tests/Simd/Registers` says what each type is computed in, and its test knows what every build must say. A build for more than the processor of the test machine has is built and not run: nothing checks the processor, so it would crash there, and its test reports as skipped. The builds of another kind of processor are not part of a test run. `Tests/Simd/Portable` and `Tests/Simd/FloatBits` are the programs every target with the types runs; the C target runs them with and without SIMD.

### The intrinsics classes (C target)

A class of `System.Runtime.Intrinsics.X86` or of `System.Runtime.Intrinsics.Arm` is the instructions of one instruction set, a method for each, as in .NET: `Sse2.Shuffle(value, 27)` is the instruction `PSHUFD`, and `AdvSimd.Add(left, right)` the instruction `ADD` of NEON. A program asks `IsSupported` of the class before it calls a method, and has other code for a build without the class:

```csharp
if (Avx2.IsSupported) sum = Avx2.Add(left, right);
else sum = left + right;
```

The C target has the 27 classes .NET has for x64, with their nested classes (`X64`, `VL`, `V256`, `V512`) and with the base classes of .NET, so `Avx2.Add` of vectors of 128 bits is `Sse2.Add`, as there: 2,290 methods. It has the ten classes .NET has for ARM64 without SVE (`ArmBase`, `AdvSimd`, `Aes`, `Crc32`, `Dp`, `Rdm`, `Sha1`, `Sha256`, `Sha3`, `Sm4`), each with its nested class `Arm64`: 2,219 methods. And it has the four SVE classes of .NET (`Sve`, `Sve2`, `SveSha3`, `SveSm4`): 1,834 methods ("The SVE classes" below). Instruction sets .NET has no class for have classes of CS2X's own: "The classes of `System.Runtime.Intrinsics.Extensions`" below.

- **`IsSupported` is a constant of the build**, like `IsHardwareAccelerated` of a vector type: true in a build for a level that has the class, false in every other one. It never asks the processor the program runs on, so the C compiler removes the branch that is not taken. .NET asks the processor.

  | Level the build needs | Classes |
  |---|---|
  | `x86-64-v1` | `X86Base`, `Sse`, `Sse2` |
  | `x86-64-v2` | `Sse3`, `Ssse3`, `Sse41`, `Sse42`, `Popcnt` |
  | `x86-64-v3` | `Avx`, `Avx2`, `Bmi1`, `Bmi2`, `Fma`, `Lzcnt` |
  | `x86-64-v4` | `Avx512F`, `Avx512BW`, `Avx512CD`, `Avx512DQ` |
  | an x64 level and an extension | `Aes` (`aes`), `Pclmulqdq` (`pclmulqdq`), `X86Serialize` (`serialize`), `Gfni` (`gfni`), `AvxVnni` (`avxvnni`), `AvxVnniInt8` (`avxvnniint8`), `AvxVnniInt16` (`avxvnniint16`), `Avx512Vbmi` (`avx512vbmi`), `Avx512Vbmi2` (`avx512vbmi2`) |
  | `armv8-a` | `ArmBase`, `AdvSimd` |
  | `armv8-a` and an extension | `Aes` (`aes`), `Crc32` (`crc32`), `Dp` (`dp`), `Rdm` (`rdm`), `Sha1` and `Sha256` (`sha`), `Sha3` (`sha3`), `Sm4` (`sm4`) |
  | `armv9-a` | those of `armv8-a`, and `Crc32`, `Dp` and `Rdm` without their extensions: ARMv9.0-A requires them. The others still need their extension there |
  | `armv8-a` or `armv9-a` and an SVE extension | `Sve` (`sve`), `Sve2` (`sve2`), `SveSha3` (`svesha3`), `SveSm4` (`svesm4`). An extension brings the ones it builds on, so a build with `svesha3` has `Sve2` and `Sve` too |

  A nested class goes with its class: `X64` and `Arm64` everywhere (every such program is a 64-bit one), `VL` with the AVX-512 class it is in. A class on wider registers is the extension of its class in a build whose level has those registers: `Gfni.V256` is `gfni` at `x86-64-v3`, `Gfni.V512` is `gfni` at `x86-64-v4`, `Pclmulqdq.V256` and `Pclmulqdq.V512` are `vpclmulqdq` at those levels. `AvxVnni.V512` is `avx512vnni`. `AvxVnniInt8.V512` and `AvxVnniInt16.V512` are instructions of AVX10.2, which no build has: they are always false.
- **Every class is false** in a build without a level, with `--no-simd`, in a program whose C is C89 (`win-xp`), on the hosted platforms and on every other kind of processor. The classes are there all the same, so one C# file builds for every platform.
- **A class does not depend on the set of a vector type.** `Sse2.Add` adds with SSE2 also in a build with `--simd-vector vector128=software`; what the option changes is what `+` of a `Vector128<T>` is computed with.
- **A method of a class the build does not have ends the program**: `CS2X fatal error: a method of an intrinsics class this program was not built for was called ...`, with exit code 70. .NET throws PlatformNotSupportedException, which a program can catch. A program that asks `IsSupported` first never gets there.
- **A method with a pointer is not there** (530 of .NET for x64 and 540 for ARM64: the loads and stores, the gathers and scatters, the prefetches): CS2X has no pointers. A vector is made of an array with `Vector128.Create(values, index)` and written to one with `CopyTo`. `X86Base.CpuId` returns its four numbers, and `Bmi2.MultiplyNoFlags` has the form that returns the upper half and the one that returns both halves as a tuple. The lookups of NEON in a table of two to four vectors take the table as a tuple, as in .NET.
- **The seven methods of .NET on `nint` and `nuint` are not there** (`ArmBase.LeadingZeroCount`, `ArmBase.ReverseElementBits`, `ArmBase.Arm64.LeadingSignCount`, `Crc32.ComputeCrc32` and `Crc32.ComputeCrc32C` on such a number): CS2X has neither type. The forms on `long` and `ulong` are the same instructions.
- **With Visual C++ on ARM64 the classes are there too**, although the vector types are plain C with that compiler: a method converts the vector to a register of NEON around the instruction.
- **An immediate operand has to be a constant.** The control of a shuffle, the mode of a comparison or the index of an element is part of the instruction, so the argument is a literal, a `const` or an expression of those; a variable is an error (`CS2X2001`: `The argument for 'control' of 'Sse2.Shuffle' has to be a constant: ...`). .NET takes a variable and decides while the program runs. The parameters are those with `[ConstantExpected]`. The count of a shift of the elements (`Sse2.ShiftLeftLogical(value, count)`) is none of them and takes any value.
- **A constant the instruction has no bits for is an error of the C compiler** with GCC and Clang (`argument value 177 is outside the valid range [0, 15]`). .NET lets the processor ignore the upper bits for most methods and throws ArgumentOutOfRangeException for some.
- **`[ConstantExpected]` has no `Min` and `Max`**: they are objects in .NET, and a value type is not an object in CS2X. A program can put the attribute on a parameter of an `extern` method of its own, and gets the same error for an argument that is no constant.
- **What a method computes is what the instruction computes**, with every compiler: each method was compared with .NET 11 on processors that have its instruction set (below). The estimates `Reciprocal`, `ReciprocalScalar`, `ReciprocalSqrt` and `ReciprocalSqrtScalar` of `Sse` and `Avx` differ between processors of Intel and AMD in their last bits, in .NET too.
- **Classes .NET has and CS2X does not**: `Avx10v1`, `Avx10v2` and `Avx512Bmm`, and the methods `X86Base.DivRem`, which are previews in .NET 11.
- **The SVE classes** (`Sve`, `Sve2`, `SveSha3`, `SveSm4`) follow the same rules, with these differences:
  - A vector is a `Vector<T>`, as in .NET, and it has 128 bits: a program with SVE is built for registers of that width and asks for it when it starts (above, "A program with SVE asks for SVE registers of 128 bits").
  - A mask is a vector, as in .NET. An element with any bit set is true, also of `float` and `double` (the bits count, so `-0.0` and NaN are true), and a method that returns a mask sets all bits of its true elements. An instruction that has no mask in .NET runs on all elements.
  - **An immediate operand is a number like any other**: a variable is allowed, and a value outside the range of the instruction throws ArgumentOutOfRangeException, as in .NET. The C has one case for each value, and the C compiler keeps the case of a constant.
  - **A method that takes a pointer or reads memory at addresses is not there**: 604 of .NET's with a pointer (loads, stores, gathers, scatters, prefetches, the first-fault loads) and 71 that take a vector of addresses. The other 1,834 are: 1,063 of `Sve`, 767 of `Sve2`, 2 of `SveSha3` and 2 of `SveSm4`.
  - **38 methods do what the instruction does where .NET 11 does not**, and are not held to .NET: 26 of the comparisons of a vector of narrow elements with one of 64 bit elements (`Sve.CompareGreaterThan(Vector<int>, Vector<long>)` and its like), the 8 forms of `Sve.SaturatingIncrementByActiveElementCount` and `SaturatingDecrementByActiveElementCount` on unsigned numbers, for which .NET 11 uses the signed instruction, and the 4 forms of `Sve2.AddCarryWideningEven` and `AddCarryWideningOdd`, which .NET 11 adds in another order than the instruction its documentation names.
  - The exclusive or of all elements (`Sve.XorAcross`) is computed with NEON instructions: LLVM 22.1 computes the SVE function for it as 0 where the mask is all elements.
  - For Linux and Windows with Clang or GCC, as every build with SVE: not for macOS and not for Visual C++.
- **With Clang, the methods need a level of at least what they use**, which the class already asks for; nothing else has to be set. Visual C++ has every function of `<immintrin.h>` in every build, and the classes are held to the level and the extensions there too, so a program is the same with each compiler.

The test programs are `Tests/Simd/IntrinsicsX86`, `Tests/Simd/IntrinsicsArm` and `Tests/Simd/IntrinsicsSve`: each calls every method of its classes with numbers that are the same everywhere and compares a number made of the results with the one .NET 11 computed for the same calls. Each is a plain .NET program too (`Tests/Simd/IntrinsicsX86.Record`, `Tests/Simd/IntrinsicsArm.Record` and `Tests/Simd/IntrinsicsSve.Record` build them for .NET), which is where the numbers come from. Those of x64 were recorded on a Core i7-12700K, on a Ryzen 7 9700X for AVX-512 and on a Core Ultra 7 265K for AVX-VNNI-INT8 and AVX-VNNI-INT16, each with and without the tiered JIT: 2,275 of the 2,287 methods have a number of .NET (the other 12 are the AVX10.2 forms). Those of ARM64 were recorded on a Cortex-A720, which has every one of the sets: all 2,195 methods have a number. Those of SVE were recorded on the same Cortex-A720: 1,796 of the 1,834 methods have a number, and the other 38 are the ones that follow the instruction. A program is built at every level with and without extensions, without a level, with `--no-simd`, as C89 and for the other kinds of processor, and says in each which classes the build has; a build for more than the processor of the test machine has is built and not run.

### The classes of `System.Runtime.Intrinsics.Extensions` (C target)

Instruction sets .NET has no class for have classes of CS2X's own, in three namespaces .NET does not have: `System.Runtime.Intrinsics.Extensions.X86`, `System.Runtime.Intrinsics.Extensions.Arm` and `System.Runtime.Intrinsics.Extensions.RiscV`. They are the classes IL2X has under the same names with the same methods, so one C# file builds with both compilers; where IL2X takes a pointer or a span, the method here takes something else (below). They follow every rule of "The intrinsics classes" above: `IsSupported` is a constant of the build, a method of a class the build does not have ends the program, and an immediate operand has to be a constant.

| Class | What the build needs |
|---|---|
| `X86.F16c` | `x86-64-v3`: the level has F16C |
| `X86.Sha` | an x64 level and `sha` |
| `X86.Vaes` | `x86-64-v3` and `vaes`; `Vaes.V512` at `x86-64-v4` |
| `X86.AvxIfma`, `X86.AvxNeConvert`, `X86.Sha512`, `X86.Sm3`, `X86.Sm4` | `x86-64-v3` and `avxifma`, `avxneconvert`, `sha512`, `sm3`, `sm4` |
| `X86.Avx512Ifma`, `X86.Avx512Bitalg`, `X86.Avx512Vpopcntdq`, `X86.Avx512Vp2intersect`, `X86.Avx512Bf16`, each with its `VL` | `x86-64-v4` and `avx512ifma`, `avx512bitalg`, `avx512vpopcntdq`, `avx512vp2intersect`, `avx512bf16` |
| `Arm.HalfConvert` | `armv8-a`: the conversions between half precision numbers and floats are instructions of ARMv8.0-A |
| `Arm.Fp16`, `Arm.Fp16Fml` | `fp16`; `fp16fml`, which brings `fp16` |
| `Arm.I8mm`, `Arm.Bf16`, `Arm.Lut`, `Arm.Faminmax` | `i8mm`, `bf16`, `lut`, `faminmax` |
| `Arm.Fcma`, `Arm.Jscvt`, `Arm.Frintts` | `fcma`, `jscvt`, `frintts`, or the level `armv9-a`, whose specification has them |
| `Arm.Sha512`, `Arm.Sm3` | `sha3` and `sm4`: a processor has SHA-512 with SHA-3 and SM3 with SM4, and the compilers have one option for each pair |
| `Arm.SveAes`, `Arm.SvePmull128`, `Arm.SveBitperm` | `sveaes`; `svepmull128`, which brings `sveaes`; `svebitperm` |
| `Arm.SveI8mm`, `Arm.SveBf16` | `sve` and `i8mm`; `sve` and `bf16` |
| `Arm.Sme`, `Arm.SmeF64f64` | `sme2`; `smef64f64`, which brings `sme2` |
| `RiscV.Zba`, `RiscV.Zbb`, `RiscV.Zbc`, `RiscV.Zbs` | `rv64gcv` and `zba`, `zbb`, `zbc`, `zbs` |

That is 13 classes with 101 methods for x64, 19 with 255 for ARM64 and 4 with 37 for RISC-V. `Sha512`, `Sm3` and `Sm4` are classes of both `X86` and `Arm` with other methods, because the instructions differ, so a file that uses one names its namespace. A class of `X86` has a nested `X64` and a class of `Arm` a nested `Arm64`, as the classes of .NET have, and each says what its class says.

- **A mask is a vector**, as in the AVX-512 classes: `Avx512Bitalg.ShuffleBits` and the two results of `Avx512Vp2intersect.Intersect`, which is a tuple (`Left`, `Right`), have all bits set in the elements that are true and none in the others.
- **A half precision number and a BFloat16 number are a `ushort`**, and a vector of them is a vector of `ushort` (`F16c`, `AvxNeConvert`, `Avx512Bf16`, `HalfConvert`, `Fp16`, `Fp16Fml`, `Bf16`, `SveBf16`): CS2X has no `System.Half`. `F16c.ConvertToVector128Half` takes the rounding as a constant: 0 to the nearest and to the even one of two, 1 down, 2 up, 3 toward zero, 4 the mode of the thread.
- **A method is its instruction**, with the results the processor gives. The half precision methods of ARM64 round to the nearest number and to the even one of two; `Fp16.Max` and `Min` give NaN where one operand is a NaN and take +0 for larger than -0, `MaxNumber` and `MinNumber` give the number where the other operand is a quiet NaN, a conversion to a whole number gives the nearest limit of the 16-bit type outside its range and 0 for a NaN, and a comparison sets all 16 bits of an element where it holds. The BFloat16 instructions of x64 go by their own rules and not by the mode of the thread: a conversion rounds to the nearest and makes zero of a number below the smallest normal one, and `Avx512Bf16.DotProduct` takes such a number for zero; `Arm.Bf16` is the instruction of ARM, which does neither. `Frintts` returns floating point numbers: the whole number that fits, or the lowest integer of the width (-2^31 or -2^63) for a number that does not fit, an infinity and a NaN.
- **`AvxNeConvert` takes the numbers, where IL2X takes their address**: CS2X has no pointers. `BroadcastBFloat16ToVector128Single(ushort value)` and its like take the one number, and `ConvertEvenBFloat16ToVector128Single(Vector128<ushort> value)` and its like the vector the instruction would read.
- **The classes for SVE registers** (`SveAes`, `SvePmull128`, `SveBitperm`, `SveI8mm`, `SveBf16`) work on `Vector<T>` of 128 bits under the rules of the SVE classes above: a build with one of them is a build with SVE. An index of `SveI8mm` and `SveBf16` does not have to be a constant, and a value outside its range throws ArgumentOutOfRangeException.
- **`Sme` and `SmeF64f64` are whole operations over arrays, not instructions.** The instructions of SME run in a mode of the processor (the streaming mode) in which, on a processor of Apple, no other code of a program can run, so each method enters the mode, works and leaves it. IL2X takes spans there, which CS2X does not have; an array is a span to IL2X, so the same call builds with both. What a method computes is fixed, and the same for every width of the registers of that mode:
  - `MatrixMultiply(left, right, destination, rows, inner, columns)`: `destination[row, column]` is the sum over `k` from 0 to `inner - 1`, in that order, of `left[row, k] * right[k, column]`, beginning at 0, where every product is added with one rounding (a fused multiply and add). `MatrixMultiplyAdd` begins each sum at the element of the destination. A matrix lies row by row at the start of its array, and the rest of a longer array is left alone.
  - `AddOuterProduct(left, right, destination)`: `destination[row, column]` becomes `left[row] * right[column] + destination[row, column]` with one rounding; `SubtractOuterProduct` the same with the product negated.
  - `DotProduct` of `float` keeps 16 running sums and of `double` 8: `left[i] * right[i]` is added to sum `i` modulo 16 (8) with one rounding, and at the end the sums are added in pairs (0 + 1, 2 + 3, ..., then those in pairs, and so on). So the result is not the one of a loop with one sum. `DotProduct` of `sbyte`, `byte`, `short` and `ushort` is the exact sum as a 64-bit number.
  - An array that is null throws ArgumentNullException, one that is too short for the counts and two arrays of different lengths for a dot product ArgumentException, and a negative count ArgumentOutOfRangeException. A destination must not be one of the arrays the method reads: what such a call gives is not defined.
  - `Sme.StreamingVectorBits` asks the processor the program runs on for the width of the registers of the mode. `IsSupported` is a constant of the build, as everywhere.
  - `sme2` and `smef64f64` are for Clang and GCC on macOS and Linux, and not for a build with SVE ("Vectors and SIMD").
- **The classes of RISC-V are instructions of the integer registers**: a method takes and returns numbers of 64 bits, or works on the lower 32. A count of a shift or a rotation and the index of a bit are taken modulo the width (`Zbs.BitSet(value, 64)` sets bit 0), `Zbb.LeadingZeroCount` and `TrailingZeroCount` give the width for 0, and `Zbc.CarrylessMultiplyHigh` and `CarrylessMultiplyReversed` are bits 64 to 127 and bits 63 to 126 of the product of 127 bits. With the extension in the build the C compiler also uses the instructions in the rest of the program. A compiler without `<riscv_bitmanip.h>` (GCC 13) gets `orc.b` and the three products of `Zbc` as the instruction itself.
- **Visual C++**: `bf16` is refused with it, as SVE is (`Visual C++ cannot build a program with the SIMD extension bf16: it has no functions for BFloat16 numbers. ...`). It has no functions for `jscvt` and `frintts` either, and there the methods are C code that computes what the instructions compute, held to the same numbers. Two faults of Visual C++ 14.52 are worked around in the native header: it reads an operand of a SHA instruction from memory at an address that is no multiple of 16, which ends the program, and it compiles the two message functions of SM3 wrongly.

**How they were checked.** .NET cannot say what these methods compute, so the numbers come from processors that have the instructions. The test programs are `Tests/Simd/IntrinsicsExtensionsX86`, `Tests/Simd/IntrinsicsExtensionsArm` and `Tests/Simd/IntrinsicsExtensionsRiscV`: each calls every method with numbers that are the same everywhere and compares a number made of the results with the recorded one, and says for each class how many methods are "as recorded". The recording is the same test files built by IL2X, whose classes were checked against plain code written from the manuals of the instructions: on a Ryzen 7 9700X and a Core Ultra 7 265K for x64 (Clang and Visual C++), on a Cortex-A720, an Nvidia N1X and an Apple M6 for ARM64 (GCC, Clang, Visual C++ and Apple Clang; the M6 alone has `lut`, `faminmax` and SME, the Cortex-A720 alone `svepmull128`), and on a SpacemiT X60 for RISC-V (GCC and Clang), each optimized and not. No two recordings differ, and every one of the 393 methods has a number. Every NaN counts as the same number in the results of the half precision classes of ARM64: which of two NaNs an instruction with a negated operand returns depends on the order the C compiler gives it the factors in. The programs of CS2X were then run on the same machines with every compiler it has there.

### The library `System.Runtime.Intrinsics.Extensions`

A program that uses these classes and also has to build for .NET references the library `CS2X.Libraries/System.Runtime.Intrinsics.Extensions`: an ordinary .NET library with the same classes and the same methods, where every `IsSupported` is false and every method throws PlatformNotSupportedException, as the methods of the intrinsics classes of .NET do on a processor without the instructions. So the program takes its other path on .NET, and the path with the instructions in a build of CS2X that has the extension.

- **CS2X does not compile the library.** A project reference to a project of that name (`System.Runtime.Intrinsics.Extensions.csproj`) is left out when CS2X loads the program: the program gets the classes of the core library, which are the same classes with the instructions behind them.
- It is for the C target, which is the one target with the classes.
- The library is written from the classes of the core library and has every public class and member they have; a test holds the two to each other.

### Vectors on the other targets

The JavaScript, the Java, the Python and the BrightScript target have the vector types of the C target with the same members: `Vector<T>`, `Vector64<T>`, `Vector128<T>`, `Vector256<T>`, `Vector512<T>`, `Vector2`, `Vector3`, `Vector4`, `Quaternion` and `Matrix4x4`, with `System.MathF`. So a program with vectors can be built for every target but HLSL, and "What is there" and "What is not there" of "Vectors (C target)" are the lists for these targets as well. The HLSL target has none of the types: the vectors of a shader are the ones of HLSL.

These four targets compute the types in software: in their own language, an element at a time. There is no SIMD on them and no option for it (`--no-simd`, `--simd-level`, `--simd-vector` and `--simd-extension` are refused, see "Vectors and SIMD" under "Options"). Each core library has the types as C# code of its own, and nothing is shared between two targets.

**A vector is not faster than a loop here: it is slower.** A `Vector<T>` and a vector of a fixed width is a struct that holds one array of its elements, and every operation makes a new array. `left * right + one` over 4096 `float`, with `Vector128<float>` and as a plain loop over the arrays, measured on Linux x64: 40,000 times with node.js 5.1 and 0.15 seconds, 40,000 times with Java 25 0.82 and 0.07 seconds, 400 times with Python 3 0.88 and 0.13 seconds. On these targets the types are there so that a program written for the C target builds and gives the same results; the part of a program that has to be fast here is written with arrays and plain numbers (`#if CS2X_C` chooses between the two).

What these targets do differently from the C target (what "Vectors (C target)" says about .NET holds here too: the element types, `Min` and `Max`, the sums in order, a vector is no object, `Matrix4x4.Invert`):

- **`Vector<T>` is 128 bits wide**, always: 16 `byte`, 4 `float`, 2 `double`. `Vector.IsHardwareAccelerated` and `IsHardwareAccelerated` of `Vector64`, `Vector128`, `Vector256` and `Vector512` are false.
- **What a vector is.** A `Vector<T>`, a `Vector64<T>`, a `Vector128<T>`, a `Vector256<T>` and a `Vector512<T>` are a struct with one field, an array of `T` as the target has it (`T[]`). No operation changes an array that a vector has: each makes a new one, so a copy of a vector is a copy of one reference. A vector that was never given a value (`default`, a field of a new object, an element of a new array) has no array and is all zeros. `Vector2`, `Vector3`, `Vector4` and `Quaternion` are structs of two, three and four `float` fields, and a `Matrix4x4` is sixteen.
- **`X`, `Y`, `Z` and `W` of a `Vector4` and a `Quaternion` are fields**, as in .NET, where they are properties on the C target. A program that is built for C as well does not take them by `ref` or `out`.
- **The element types** are the ten of the C target, and a vector of anything else (`bool`, `char`, a struct) is the same error when the program is built (CS2X2001).
- **Integer elements wrap around** as on the C target, in `+`, `-`, `*`, unary `-`, `Abs`, `Sum` and `Dot`, on all four targets, although a single `uint` or `byte` of these targets does not ("Numbers on each target" in `SPEC.md`): a program can write a cast for a number of its own, and has no place to write one for the elements of a vector, so the core library writes it. `&`, `|`, `^` and `~` of integer elements give the value of the type.
- **`float` and `double` elements are the numbers of the target.** Java computes a `float` in single precision, as C does, and prints what C prints. JavaScript and Python compute it in double precision ("Numbers on each target" in `SPEC.md`): `Sum`, `Dot` and the lengths add `float` elements as doubles, so where the digits of a sum do not fit a `float` the result differs from C (the sum of the four elements `1E+08f`, `1f`, `-1E+08f` and `1f` is 2 there and 1 in single precision). In JavaScript an element is rounded to single precision where it is stored in the vector; in Python it is not ("Floating point (Python target)" in `SPEC.md`).
- **A `float` or `double` element divided by zero on the Python target** is `ZeroDivisionError`, as for a single number there ("Floating point (Python target)" in `SPEC.md`). The other targets give infinity or NaN.
- **A comparison** (`Equals`, `LessThan`, `GreaterThan` and the like) gives an element with all bits set where it holds, as on the C target; for `float` and `double` that element is a NaN. A JavaScript engine, Java and Python do not promise to keep which NaN a number is, so `&`, `|`, `^`, `~`, `AndNot` and `ConditionalSelect` of `float` and `double` vectors take every NaN element as the one with all bits set. The result of a comparison works as a mask as it does in C; a NaN that a computation gave (`0f / 0f`) is such a mask too, which in C it is not.
- **BrightScript has no operators on the bits of a `float` or `double` vector.** The language cannot read the bits of a `Float` or a `Double`. `&`, `|`, `^`, `~`, `BitwiseAnd`, `BitwiseOr`, `Xor`, `AndNot` and `OnesComplement` of a vector of `float` or `double` elements are an error when the program is built (CS2X2001: `'CS2X.Numeric<float>.And': a 'float' has no operators on its bits. '&', '|', '^' and '~' of a vector of float or double elements are not available for this target.`); vectors of integer elements have them. `ConditionalSelect` of `float` and `double` vectors is there and takes whole elements: the left one where the element of the condition is a NaN (what a comparison gives where it holds) and the right one everywhere else.
- **64-bit elements on BrightScript** are `LongInteger`, which every Roku platform of CS2X has. A `ulong` element from 2^63 up prints as a negative number and a `float` or `double` element prints at most six digits, as every such number there ("Numbers on each target" in `SPEC.md`, "Number text (BrightScript target)" in `SPEC.md`).
- **What is checked.** An element index outside a vector, a vector made from an array that is too short and `CopyTo` into one do what an array of the target does without the checks ("Without the checks (Python target)" and "Without the checks (BrightScript target)" in `SPEC.md`), and an integer vector divided by a zero does what an integer of the target does. `--bounds-checks`, `--null-checks` and `--arithmetic-checks` are the checks of the arrays and the numbers of the target: with them `Tests/Simd/Checks` prints on JavaScript and on Java what it prints on C.

The test programs are those of `Tests/Simd`, run by `SoftwareVectorTests`. `Portable` has every vector type with every element type, in numbers that every target has, and one expected output for the C target (without an option, with SIMD and with `--no-simd`) and these four. `FloatBits` has the operators on the bits of `float` and `double` vectors: the same output on C, JavaScript, Java and Python, and the error on BrightScript. Of the programs of the C target, Java prints `expected.txt` of `Vectors`, `Fixed`, `Geometry` and `Checks`; JavaScript has its own output where a sum of `float` differs (`expected.js.txt` of `Vectors`, `Fixed` and `Geometry`); Python runs `Geometry` (`expected.python.txt`) and `Vectors` up to its first `float` divided by zero (`expected.python.txt`, `exitcode.python.txt`), and not `Fixed` and `Checks`, which divide by zero early. BrightScript runs `Portable`; `Geometry` and `Checks` are written as BrightScript and not run, and `Vectors` and `Fixed` use the bits of `float` vectors and are refused. `Elements` has the element types a vector cannot have, for all five targets.

### Threads (BrightScript target)

BrightScript has no threads that share objects, and no way to switch from one stack to another. The threads of a program are therefore emulated on the one thread that runs the channel, in the kind of emulation the C target calls `nested` and uses on `asmjs`, here written in BrightScript (`Native/cs2x_threads.brs` of `CS2X.CoreLib.BrightScript`). A program that can start a thread gets it without an option. Nothing of .NET is refused when the program is transpiled; what this kind cannot run ends the program when it gets there.

- `Thread.Start` only queues the thread. It begins later, and then runs to its end, on top of the calls of whichever thread is running at that time. It begins where the running thread waits (`Join`, `Sleep`, `Monitor.Wait`, an event, `Thread.Yield`, the end of `Main`) or at a yield check.
- A program that can start a thread has yield checks: every loop counts its rounds and asks every 1,024 rounds, and a function that can call itself counts its calls. A check begins a waiting thread when the running thread has had a time slice of one millisecond and holds no lock. A background thread does not begin at a yield check, only where a thread waits. This makes such a program a little slower, as on the C target; a program that cannot start a thread has no checks.
- `lock`, `Monitor` (`Enter`, `TryEnter`, `Exit`, `IsEntered`, `Wait`, `Pulse`, `PulseAll`), `System.Threading.Lock`, the events (`ManualResetEvent`, `AutoResetEvent`, `EventWaitHandle`, `ManualResetEventSlim`), `Join` with and without a time limit, `Sleep`, `IsAlive`, `IsBackground`, `Thread.CurrentThread` and `[ThreadStatic]` fields work as in .NET within that order of running. `Interlocked` and `Volatile` are their C# code: one thread runs at a time and changes only at a call of the thread runtime, so each is atomic.
- A thread that has begun and not ended is beneath the running one and goes on only after every thread above it has ended. A program in which a thread waits for something only a thread beneath it can do (a lock that thread holds, a pulse or an event only it gives, its end) cannot go on. It says which thread waits for what on standard error and ends with exit code 70, as on `asmjs`:

```text
CS2X: the program cannot go on with thread emulation that has no stack per thread (nested):
  thread 2 'worker' waits for a lock held by the main thread
  Every other thread that has begun is suspended beneath this one and can only go on after it has ended.
  The BrightScript target has no thread emulation with a stack per thread, which runs such a program.
```

- A wait with a time limit is never reported: when nothing can happen before the limit, the limit passes and the wait returns false. A program whose threads can never end (a deadlock, which hangs in .NET) gets the same report.
- The program ends when `Main` has returned and its foreground threads have ended. An exception that nothing in a thread catches is reported as an unhandled exception and ends the program with exit code 1.
- Calls of all threads that have begun and not ended count together toward the call depth of BrightScript (1024 on a Roku OS before 16.0, 8192 from it on): a thread begins on top of the calls of the running one.
- A lock on a string or on a boxed number is a lock on its text or its value: BrightScript has no two strings with the same text, so two strings that are two objects in .NET are one lock here. `lock (null)` and `Monitor.Enter(null)` throw only with `--argument-checks`, as `Monitor.Wait` and `Pulse` without the lock do.
- `Thread.Name` in a report is the name the thread had when it was started.
- On a platform without `try` and `catch` (`roku-7.1`), and with `--no-try-catch`, a `lock` is entered, its body runs, and it is left on every way out of the body that is no error ("A program without try and catch").

The test programs are those of the C target, `Tests/Threads` and `Tests/ThreadReports`, with the output and the reports of its `nested` kind (`expected.nested.txt`, `stderr.nested.txt`; the last line of a report is the one above), and `Tests/BrightScript/Threads`. Each runs with its threads taking turns by the clock and at every loop round, and all but the three that take the simulator longest (`ThreadGarbage`, `ThreadLocks`, `ThreadSystemCalls`) by count and with every check as well.

### What was only run in the simulator (BrightScript target)

Every test of this target ran in brs-node 2.7.3, which simulates Roku OS 16.0 on node.js. No program was run on a Roku device, so these are what the simulator does, and a device may differ:

- The length of a string and the index of a character count UTF-16 units, as in .NET. A device may count characters, which is another number for a character beyond U+FFFF.
- The text of a `double` and a `float`, and what an integer division by zero gives (`SPEC.md`: "Number text (BrightScript target)", "Without the checks (BrightScript target)").
- The order in which the operands of an operation and the arguments of a call are evaluated, where it is the order of BrightScript: left to right in the simulator.
- `>>` of a negative `int`.
- How deep calls can nest, and how long a chain of objects can be when its last reference is dropped: the simulator frees a chain one call deep for each object and fails beyond some tens of thousands of them. For that reason the test application `ArrayResize` is not run in the simulator with `--null-checks` or `--bounds-checks`.
- Speed. The simulator interprets a program in JavaScript; nothing was measured that says how fast a device runs it.
- Thread emulation: the clock a time slice is measured with (`roTimespan`), `Sleep`, and how many calls deep the threads of a program get on a device.
- A channel that is sideloaded: the `.zip` file was read back and run by the simulator, never installed.
