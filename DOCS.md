# CS2X command line

This file lists every command and argument of `cs2x` as they are now. It is changed together with the command line, so it should always match `cs2x --help`.

## Commands

| Command | What it does |
|---|---|
| `cs2x <project.csproj \| directory> [options] [-- program arguments]` | Transpiles a C# project to C. With `--compiler` it also builds an executable, and with `--run` it runs it. |
| `cs2x toolchains` | Lists the C compilers found on this machine, what each can build for, which compiler builds for which platform, and the BoehmGC source. |
| `cs2x targets` | Lists the targets (the outputs). |
| `cs2x platforms` | Lists the platforms, and says which one a command line without `--platform` gets. |
| `cs2x --version` | Prints the version. |
| `cs2x --help` | Prints the help. `-h`, `help` and `/?` do the same. |

- `cs2x` without any argument prints the help and ends with exit code 2.
- `toolchains`, `targets`, `platforms`, `--version` and the help words are only read as the first argument.
- The project is a `.csproj` file or a directory that contains one. Only one project can be given.
- Everything after `--` is passed to the program when it is run with `--run`.

## What a build does

1. The project and the projects it references are transpiled to C, written to the output directory. Without `--compiler` that is all.
2. With `--compiler`, each compiler named builds an executable from that C: `<output>/<project>-<compiler>.exe`. For a hosted platform it is the program in the form of that platform (see "Platforms").
3. With `--run`, each executable is run. What it prints is passed on, and so is its exit code. A program for a hosted platform is run by what runs such a program on this machine (see "Platforms").

A command line with a project and nothing else gives: the target `c`, the platform of this machine, one `.c` file, PortableGC, no checks, no executable.

Messages of `cs2x` and errors in the C# program go to standard error. Standard output has the lines "cs2x: wrote …" and "cs2x: built …" (not with `--quiet`) and what the program prints.

## Options

Options and their values are written in lower case. The names of targets, platforms, collectors and of `gcc`, `clang` and `msvc` are also accepted in upper case. An option with a value that is given twice has the last value, except `--compiler`, whose names add up.

### Target, platform and output

| Option | Values | Default | What it does |
|---|---|---|---|
| `--target <name>` | `c` | `c` | The output the program is transpiled to. See "Targets". |
| `--platform <name>` | see "Platforms" | the system of this machine | What the program runs on. It decides the C standard, the CPU features the compiler may use, and the oldest system the executable starts on. |
| `-o <dir>`, `--output <dir>` | a directory | `<project>/obj/cs2x` | Where the C code is written, and the executable when one is built. |
| `--single-file` | | on | The whole program is one `.c` file. |
| `--multi-file` | | off | One header and one `.c` file per C# type, and the native runtime as separate files. |

The output directory also gets `cs2x-output.txt`, which lists the files that were written.

### Building and running

| Option | Values | Default | What it does |
|---|---|---|---|
| `-c <names>`, `--compiler <names>` | `gcc`, `clang`, `msvc`, `all`, `auto`; several separated by commas | none: only C is written | Also builds an executable with each compiler named. `all` is every compiler found. `auto` is the first of `gcc`, `clang`, `msvc` that can build for the platform. A hosted platform has one compiler of its own (`emcc`, `emcc-fastcomp`, `nacl-gcc` or `pnacl-clang`): `auto` and `all` are that one, and no other compiler builds for it. |
| `--run` | | off | Runs each executable after building it. Without `--compiler` it uses `auto`. A program that runs longer than 10 minutes is stopped. |
| `--debug` | | off | Builds without optimization and with debug information. Without it the build is optimized (`-O2`, `/O2`). |
| `-q`, `--quiet` | | off | Prints only diagnostics and what the program prints. |

### Garbage collector

| Option | Values | Default | What it does |
|---|---|---|---|
| `--gc <name>` | `portable`, `boehm` | `portable` | `portable` is PortableGC, which is part of the generated program. `boehm` is BoehmGC, which is built from its source and linked in. BoehmGC is only for Windows, Linux, macOS, `nacl-37` and `nacl-37-x86`; every other platform has PortableGC only, and `--gc boehm` is refused for it. |
| `--bdwgc <dir>` | a directory | the directory the environment variable `CS2X_BDWGC` names, else `ThirdParty/bdwgc` | The BoehmGC source tree. Only used with `--gc boehm` and a compiler. |

How PortableGC finds the references that running code holds is decided by the platform, and there is no option for it. It reads the stack and the registers of the program. Only on a platform where a program cannot read its own stack (`asmjs` and `wasm-2.0`) the generated code keeps those references in a list of its own, a shadow stack, which is slower.

### Checks (off by default)

A program is built for maximum performance by default. Nothing is checked in order to raise an exception, and what a check would have caught is undefined behaviour, as in C. These options turn checks on. There is no option that turns one off.

Each option applies to the whole build: every project, the core library included. They are not read from project files. `throw`, `try`, `catch` and `finally` work in every build.

| Option | Default | With it |
|---|---|---|
| `--null-checks` | off | Using a null reference raises `NullReferenceException`. |
| `--bounds-checks` | off | An array or string index out of range raises `IndexOutOfRangeException`. A negative length of a new array raises `OverflowException`. |
| `--cast-checks` | off | A wrong cast or unboxing raises `InvalidCastException`. `is` and `as` test the type in every build. |
| `--arithmetic-checks` | off | Integer division by zero raises `DivideByZeroException`. The smallest integer divided by -1 raises `OverflowException`. |
| `--argument-checks` | off | Library routines validate their arguments: `Substring`, `Array.Copy`, `new string(...)`, null passed to `Format` and `Parse`. |
| `--checks` | off | All five checks above, for debugging. It does not turn on `--stack-nulling` or `--static-constructor-checks`. |
| `--stack-nulling` | off | The locals of generated functions start as zero. Without it they start uninitialized. `[SkipLocalsInit]` in source has no effect either way. |

C# code can test these with `#if`. Each symbol is defined in every project exactly when its option is on: `CS2X_NULL_CHECKS`, `CS2X_BOUNDS_CHECKS`, `CS2X_CAST_CHECKS`, `CS2X_ARITHMETIC_CHECKS`, `CS2X_ARGUMENT_CHECKS`, `CS2X_STACK_NULLING`.

### Threads

A program that starts threads gets threads of the system where the platform has them (every platform but `asmjs`), built for speed. On `asmjs`, which has no threads, the threads of a program take turns on one thread (the `nested` kind below). A program that cannot start a thread pays nothing for threads, with or without these options.

| Option | Default | What it does |
|---|---|---|
| `--static-constructor-checks` | off | With real threads: code of a type that runs on one thread while another thread still runs the type's static constructor waits for it when it uses a static member, as in .NET. Without the option such code sees the statics as they are. Emulated threads always wait. |
| `--thread-emulation` | off | Runs every thread of the program on one thread of the system, taking turns. A platform without threads gets this without asking; on other platforms it is for testing. Emulated threads behave like real ones before they are fast. Without a kind it is `stackful` where the platform has it, and `nested` otherwise. |
| `--thread-emulation=stackful` | | Emulation where every thread has its own stack (fibers on Windows). An error for a platform without a way to switch stacks. |
| `--thread-emulation=nested` | | Emulation in plain C89 without stack switching. A started thread runs to its end on top of another thread's stack, and a program that needs more than that stops with a message. |

## Targets

A target is the output: what the program is transpiled to.

| Target | What it is | For |
|---|---|---|
| `c` | C source with C89 as the baseline and, with a C compiler, a program built from it. | native platforms and hosted platforms |

`c` is the only target so far and the default.

## Platforms

A platform is what the program runs on.

| Platform | System | Processor | C standard | CPU features the compiler may use |
|---|---|---|---|---|
| `win-xp` | Windows XP | x86 | C89 | none beyond x86 |
| `win-xp-x64` | Windows XP Professional x64 Edition | x64 | C89 | none beyond x64 |
| `win-7` | Windows 7 | x64 | C11 | none beyond x64 |
| `win-7-x86` | Windows 7 | x86 | C11 | none beyond x86 |
| `win-10` | Windows 10 | x64 | C11 | SSE2, CMPXCHG16b, LAHF/SAHF, PrefetchW |
| `win-10-x86` | Windows 10 | x86 | C11 | SSE2 |
| `win-10-arm64` | Windows 10 | ARM64 | C11 | none beyond ARM64 |
| `win-11` | Windows 11 | x64 | C11 | SSE2, SSE4.1, CMPXCHG16b, LAHF/SAHF, PrefetchW |
| `win-11-arm64` | Windows 11 | ARM64 | C11 | ARMv8.1 atomics |

- A name without a processor means the processor most machines of that system have: x64, and x86 for `win-xp`. That processor may be spelled out: `win-11-x64` is `win-11`, and `win-xp-x86` is `win-xp`.
- There is no `win-11-x86`: Windows 11 has no 32-bit edition.
- Without `--platform` the program is for this machine: the newest platform in the list that is not newer than its system, for its processor. `cs2x platforms` says which.
- The generated C compiles as C89 for every platform. Where the table says C11, the compiler is asked for C11 and the native runtime may use it.
- A program for an older Windows also starts on a newer one. An older Windows refuses to start a program made for a newer one.
- **A program runs only on the kind of processor it was built for.** Started on a machine with another kind (an x86 program on x64 or ARM64, an x64 program on ARM64), it says so and ends with exit code 70. No option changes that. Building for another processor is always allowed.
- On Windows platforms a program allocates at least 1 MB between two garbage collections.

### Hosted platforms

A program for a hosted platform runs inside a host: a browser, node.js, or the loader of the Native Client SDK. Pointers have 32 bits on all of them.

| Platform | What a program is | Compiler | What is built | Run here by | C standard | Threads | PortableGC finds references by |
|---|---|---|---|---|---|---|---|
| `wasm-2.0` | WebAssembly 2.0 with its JavaScript | `emcc` | `.js` and `.wasm` | node.js | C11 | threads of the host | a shadow stack |
| `asmjs` | JavaScript in the asm.js subset | `emcc-fastcomp` | `.js` | node.js | C11 | none: they take turns on one | a shadow stack |
| `nacl-37` | Native Client machine code for x64, Pepper 37 | `nacl-gcc` | `.nexe` | the loader of the SDK | C99 | threads of the host | reading the stack and the registers |
| `nacl-37-x86` | Native Client machine code for x86, Pepper 37 | `nacl-gcc` | `.nexe` | nothing on a 64-bit Windows: it is built only | C99 | threads of the host | reading the stack and the registers |
| `pnacl-37` | Portable Native Client bitcode, Pepper 37 | `pnacl-clang` | `.pexe`, and its translation for this machine (`.nexe`) | the loader of the SDK | C11 | threads of the host | reading the stack and the registers |

- `wasm-2.0` is named by the version of the WebAssembly specification. A program that starts threads needs a host with the threads feature (shared memory and atomics), which today's browsers and node.js have.
- `asmjs` has no version. Its heap has one size for the whole run: 256 MB.
- `nacl-37` and `pnacl-37` are named by the Pepper version, which is the oldest Chrome that runs the program. `nacl-37-x64` is `nacl-37`.
- The check of the processor at the start of a program is for native platforms. A hosted program has none: its host decides what it runs on.
- No hosted platform lets one thread stop another, so the threads of a program stop for a garbage collection themselves: a program that starts threads checks in its loops, and in functions that can call themselves, whether a collection is waiting for it. A program that cannot start a thread has no such checks.
- `--thread-emulation=stackful` is refused for every hosted platform: none has a way to switch stacks.
- A build (`-c`) also writes a page, `<program>.html`, next to the program, and `cs2x` names it. A browser that loads the page runs the program; the page shows what the program prints, and when the program ends the title of the page ends with its exit code: `(exit code 0)`. The page is meant to come from a web server (`http://`): a browser loads neither a WebAssembly module nor a Native Client program from a file.
- A `wasm-2.0` program that starts threads gets them in a browser only when the server sends the page with the headers `Cross-Origin-Opener-Policy: same-origin` and `Cross-Origin-Embedder-Policy: require-corp`.
- For `nacl-37`, `nacl-37-x86` and `pnacl-37` the page loads a second build of the program, `<program>_pepper.nexe` or `<program>_pepper.pexe`, which `<program>.nmf` names. Chrome loads a Native Client program only as a plugin, and the loader of the SDK only a program that is none, so there is one of each. Chrome runs it when it is started with that turned on (`chrome --enable-nacl`), and a `pnacl-37` program only when that Chrome has its PNaCl component.
- Of the hosted platforms only `nacl-37` and `nacl-37-x86` have BoehmGC (`--gc boehm`). `wasm-2.0`, `asmjs` and `pnacl-37` have PortableGC only: `--gc boehm` is refused for them, and nothing is written.
- BoehmGC cannot stop the threads of a program on `nacl-37` and `nacl-37-x86`. A program that starts threads is refused with `--gc boehm` there. It builds with PortableGC, or with `--gc boehm --thread-emulation`, where its threads take turns on one thread.

## Compilers

| Name | Compiler | How it is found |
|---|---|---|
| `gcc` | GCC | `CS2X_GCC`, then `PATH`, then an MSYS2 installation |
| `clang` | Clang | `CS2X_CLANG`, then `PATH`, MSYS2, `C:\Program Files\LLVM`, Visual Studio |
| `msvc` | Visual C++ | `CS2X_VCVARS`, else every Visual Studio installation with the C++ tools |

- GCC and Clang are used as they are found, for the system and processor they were set up for. `cs2x` cannot select another processor for them.
- `msvc` is every Visual C++ on the machine. The platform picks: the newest one that can build for it.
  - Windows 10 and Windows 11: any toolset.
  - Windows 7: a toolset of Visual Studio 2022 or older.
  - Windows XP: the Windows XP setup of Visual Studio 2017 (the v141 tools with "C++ Windows XP Support", which brings Windows SDK 7.1A).
- A compiler that cannot build for the platform is refused with a message that says why. Nothing is compiled.
- `cs2x toolchains` shows what this machine has, and which compiler builds for which platform.

The compilers of the hosted platforms come with an SDK. `cs2x` finds an SDK and never installs or changes one. What it has to write for a compiler (Emscripten's settings file and cache) goes to its own cache directory.

| Name | Compiler | For | How it is found |
|---|---|---|---|
| `emcc` | Emscripten 2.0 or later | `wasm-2.0` | `CS2X_EMSCRIPTEN` (the directory of `emcc`), then `emcc` on `PATH`, then the emsdk that `EMSDK` names |
| `emcc-fastcomp` | Emscripten 1.x with the fastcomp backend (1.40.1 is the last) | `asmjs` | `CS2X_EMSCRIPTEN_FASTCOMP` (an emsdk, or the directory with `emscripten` and `fastcomp` in it), then the emsdk of `EMSDK` or `PATH`, then an emsdk next to that one |
| `nacl-gcc` | GCC of the Native Client SDK | `nacl-37`, `nacl-37-x86` | `CS2X_NACL_SDK` (a `pepper_NN` directory), then `NACL_SDK_ROOT` |
| `pnacl-clang` | Clang of the Native Client SDK | `pnacl-37` | as `nacl-gcc`; it also needs Python 2.7 |

- Python 2.7, for `pnacl-clang`: `CS2X_PYTHON2`, then `python2` or `python` on `PATH` when it is 2.7, then the installation in the registry or `C:\Python27`.
- node.js, which runs a `wasm-2.0` or `asmjs` program: `CS2X_NODE`, then the node.js of the Emscripten's own emsdk, then `node` on `PATH`.
- A compiler that is not found is an error only for a build that needs it. The message says what was looked for.

## Exit codes

| Code | Meaning |
|---|---|
| 0 | Success. |
| 1 | Errors in the C# program or its project. No C code was written. |
| 2 | The command line is refused. Nothing was written. |
| 3 | The native build failed, a compiler was not found or cannot build for the platform, or the program ran past the time limit of `--run`. The C code was written. |
| other | With `--run`: the exit code of the program, when it is not 0. With several compilers it is the one of the last program that did not end with 0. |

`cs2x toolchains` ends with 3 when no C compiler was found.

## Command lines that are refused

All of these end with exit code 2 and a message on standard error.

| Command line | Why |
|---|---|
| no project, or two projects | One project is needed. |
| an option that does not exist | This includes `--help` and `--version` after a project. |
| an option without its value | `--target`, `--platform`, `--output`, `--compiler`, `--gc` and `--bdwgc` need one. |
| `--target` with a name that is no target | When the name is a platform, such as `--target win-11`, the message names `--platform`. |
| `--platform` with a name that is no platform | When the name is a target, such as `--platform c`, the message names `--target`. |
| a platform the target does not support | The target `c` supports native platforms and hosted platforms, which is every platform so far. |
| `--gc` with anything but `portable` or `boehm` | |
| `--thread-emulation=` with anything but `stackful` or `nested` | |

Refused later, with another exit code:

| Command line | Exit code | Why |
|---|---|---|
| a project that does not exist, or a directory without a `.csproj` | 1 | |
| C# the subset does not have | 1 | The errors name the file and the line. |
| `--thread-emulation=stackful` for a platform without a way to switch stacks | 1 | Every hosted platform. |
| `--gc boehm` for a platform BoehmGC is not allowed on | 1 | Every platform but Windows, Linux, macOS, `nacl-37` and `nacl-37-x86`: today `wasm-2.0`, `asmjs` and `pnacl-37`. The message names PortableGC, and no C is written. |
| `--gc boehm` for a program that starts threads, on `nacl-37` or `nacl-37-x86`, without `--thread-emulation` | 1 | BoehmGC cannot stop threads there. The message names PortableGC and `--thread-emulation`. |
| `--compiler` with a name that is no compiler, or a compiler that was not found | 3 | The C code was written before. |
| a compiler that cannot build for the platform, such as a `gcc` for x64 with `--platform win-xp` | 3 | The message says what the compiler builds for. |
| `--gc boehm` with a compiler, and no BoehmGC source | 3 | Run `ThirdParty/fetch-bdwgc.ps1`, or give the source with `--bdwgc` or `CS2X_BDWGC`. |

## Environment variables

| Variable | What it does |
|---|---|
| `CS2X_GCC` | Full path of the GCC executable to use. |
| `CS2X_CLANG` | Full path of the Clang executable to use. |
| `CS2X_VCVARS` | Full path of `vcvars64.bat`. With it, that one Visual C++ is the only one. |
| `MSYS2_ROOT` | Where MSYS2 is installed, when it is not `C:\msys64`. |
| `CS2X_BDWGC` | The BoehmGC source tree, when `--bdwgc` is not given. |
| `CS2X_LIBATOMIC_OPS` | The libatomic_ops source tree. Only BoehmGC with real threads and Visual C++ needs it. The default is `libatomic_ops` next to the BoehmGC source. |
| `CS2X_EMSCRIPTEN` | The directory of `emcc` of an Emscripten 2.0 or later, for `wasm-2.0`. |
| `CS2X_EMSCRIPTEN_FASTCOMP` | An Emscripten 1.x with the fastcomp backend, for `asmjs`: its emsdk, or the directory that has `emscripten` and `fastcomp` in it. |
| `CS2X_NACL_SDK` | A `pepper_NN` directory of the Native Client SDK, for `nacl-37`, `nacl-37-x86` and `pnacl-37`. `NACL_SDK_ROOT`, the SDK's own variable, is read after it. |
| `CS2X_PYTHON2` | Full path of a Python 2.7, which the `pnacl-clang` tools are written in. |
| `CS2X_NODE` | Full path of the node.js that runs a `wasm-2.0` or `asmjs` program. |
| `CS2X_CACHE` | Where `cs2x` keeps what a compiler of a hosted platform writes for itself. The default is the cache directory of the user (on Windows `%LOCALAPPDATA%\CS2X\cache`). |

## Examples

```
cs2x MyApp                                   write C for this machine to MyApp/obj/cs2x
cs2x MyApp --run                             build with the first compiler found, and run
cs2x MyApp -c gcc,msvc --run -- one two      build with both, run both with two arguments
cs2x MyApp --platform win-xp -c msvc         a program for Windows XP
cs2x MyApp --platform wasm-2.0 --run         WebAssembly, built with emcc and run by node.js
cs2x MyApp --platform nacl-37 -c auto        a Native Client program (.nexe)
cs2x MyApp --checks --debug --run            every check on, not optimized, for debugging
cs2x MyApp --gc boehm -c clang               BoehmGC instead of PortableGC
cs2x MyApp --multi-file -o out               one .c file per C# type, written to out
```
