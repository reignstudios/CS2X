# CS2X command line

This file lists every command and argument of `cs2x` as they are now. It is changed together with the command line, so it should always match `cs2x --help`.

## Commands

| Command | What it does |
|---|---|
| `cs2x <project.csproj \| directory> [options] [-- program arguments]` | Transpiles a C# project to C, to JavaScript with `--target js`, or to Java with `--target java`. With `--compiler` it also builds an executable from the C, or a `.jar` from the Java, and with `--run` it runs the program. |
| `cs2x toolchains` | Lists the C compilers found on this machine, what each can build for, which compiler builds for which platform, the BoehmGC source, and the JDK. |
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

With `--target js` a build is one step: the project and the projects it references are written as one JavaScript file, `<output>/<project>.js`, and next to it a page that loads it in a browser, `<output>/<project>.html`. Nothing is compiled. With `--run` node.js runs the JavaScript file. Without `--platform` the program is for `es-2015`, and it has no checks, as with C. See "The JavaScript target".

With `--target java` the project and the projects it references are written as Java source: one `.java` file for each C# type, below `<output>/src` in the folders of their packages, and `<output>/<project>.sources.txt`, which lists them. Without `--compiler` that is all. With `--compiler javac` the Java compiler of a JDK builds them into one file, `<output>/<project>.jar` (the classes it is made of are in `<output>/classes`). With `--run` the Java virtual machine of the same JDK runs the `.jar`. Without `--platform` the program is for `java-25`, and it has no checks, as with C. See "The Java target".

Messages of `cs2x` and errors in the C# program go to standard error. Standard output has the lines "cs2x: wrote …" and "cs2x: built …" (not with `--quiet`) and what the program prints.

## Options

Options and their values are written in lower case. The names of targets, platforms, collectors and of `gcc`, `clang` and `msvc` are also accepted in upper case. An option with a value that is given twice has the last value, except `--compiler`, whose names add up.

### Target, platform and output

| Option | Values | Default | What it does |
|---|---|---|---|
| `--target <name>` | `c`, `js`, `java` | `c` | The output the program is transpiled to. See "Targets". |
| `--platform <name>` | see "Platforms" | the system of this machine; `es-2015` for the target `js`; `java-25` for the target `java` | What the program runs on. For C it decides the C standard, the CPU features the compiler may use, and the oldest system the executable starts on. For JavaScript it decides what of the language the program may use and which engines run it. For Java it is the Java SE release whose language and library the program may use. |
| `-o <dir>`, `--output <dir>` | a directory | `<project>/obj/cs2x` | Where the C, JavaScript or Java code is written, and the executable or the `.jar` when one is built. |
| `--single-file` | | on | The whole program is one `.c` file. A JavaScript program is one `.js` file with or without it. Refused for the target `java`: a Java program is one `.java` file for each type. |
| `--multi-file` | | off | One header and one `.c` file per C# type, and the native runtime as separate files. Only for the target `c`: it is refused for the target `js`, whose program is always one file, and that will not change. The target `java` takes it and writes what it writes without it: one `.java` file for each C# type. |

The output directory of the target `c` also gets `cs2x-output.txt`, which lists the files that were written. For the target `java` that list is `<project>.sources.txt`.

### Building and running

| Option | Values | Default | What it does |
|---|---|---|---|
| `-c <names>`, `--compiler <names>` | `gcc`, `clang`, `msvc`, `all`, `auto`; several separated by commas; `javac` for the target `java` | none: only source is written | Also builds an executable with each compiler named. `all` is every compiler found. `auto` is the first of `gcc`, `clang`, `msvc` that can build for the platform. A hosted platform has one compiler of its own (`emcc`, `emcc-fastcomp`, `nacl-gcc` or `pnacl-clang`): `auto` and `all` are that one, and no other compiler builds for it. Refused for the target `js`: JavaScript is not compiled. For the target `java` the one compiler is `javac`, the Java compiler of a JDK, which builds `<project>.jar`; `auto` is the same, and any other name is refused. |
| `--run` | | off | Runs each executable after building it. Without `--compiler` it uses `auto`. A program that runs longer than 10 minutes is stopped. For the target `js` it runs the program with node.js. For the target `java` it runs the `.jar` with the Java virtual machine of the JDK that built it. |
| `--debug` | | off | Builds without optimization and with debug information. Without it the build is optimized (`-O2`, `/O2`). For the target `js` the generated code is the same; a program then says once for each method of `GC` it calls, on standard error, what that method does not do there. For the target `java` the classes keep the names of locals and parameters (`javac -g`), and an exception of the program records where it was thrown, for a debugger. |
| `-q`, `--quiet` | | off | Prints only diagnostics and what the program prints. |

### Garbage collector

| Option | Values | Default | What it does |
|---|---|---|---|
| `--gc <name>` | `portable`, `boehm` | `portable` | `portable` is PortableGC, which is part of the generated program. `boehm` is BoehmGC, which is built from its source and linked in. BoehmGC is only for Windows, Linux and macOS; every other platform, the hosted ones among them, has PortableGC only, and `--gc boehm` is refused for it. |
| `--bdwgc <dir>` | a directory | the directory the environment variable `CS2X_BDWGC` names, else `ThirdParty/bdwgc` | The BoehmGC source tree. Only used with `--gc boehm` and a compiler. `ThirdParty/fetch-bdwgc.ps1` puts the stable release of `https://github.com/bdwgc/bdwgc` there that CS2X is tested with. |

Both options are for the target `c` and are refused for the targets `js` and `java`: the collector of a JavaScript program is the one of the engine that runs it (see "The JavaScript target"), and the collector of a Java program is the one of the Java virtual machine (see "The Java target").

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

The target `js` has no threads. A program that can start a thread is refused when it is transpiled, and these three options are refused for it.

The target `java` has the threads of Java: every thread of a program is a thread of the Java virtual machine. These three options are refused for it. A Java program always waits for a static constructor that another thread is running, as in .NET, and it does not emulate threads.

## Targets

A target is the output: what the program is transpiled to.

| Target | What it is | For |
|---|---|---|
| `c` | C source with C89 as the baseline and, with a C compiler, a program built from it. | native platforms and hosted platforms |
| `js` | JavaScript source: one file that a browser or node.js runs. | JavaScript platforms |
| `java` | Java source: one `.java` file for each C# type and, with the Java compiler of a JDK, one `.jar` that a Java virtual machine runs. | Java platforms |

`c` is the default. A target has its own platforms, and the platform does not choose the target: `--platform es-2015` without `--target js` is refused, and so are `--target js --platform win-11` and `--target java --platform win-11`.

### The JavaScript target

- The program is one file, `<project>.js`, in strict mode and inside one function, so it adds no name to the page or the module that loads it. The syntax is the one of ES5; what it needs beyond that is typed arrays and a few functions of the ES2015 library, which "JavaScript platforms" lists.
- A project is compiled against `CS2X.CoreLib.JS`. A project file picks the core library by the property `CS2XTarget`, which `cs2x` sets to the name of the target, and every project of the build has the symbol `CS2X_JS`.
- `long` and `ulong` are two 32-bit numbers each: two variables, two fields, two arguments, two elements of an `Int32Array`. No object is made for a value and `BigInt` is not used, and every operation gives what it gives in C. The other integers and `char` are numbers, `float` is a number kept at single precision, a string is a JavaScript string, and an array of numbers is a typed array.
- The garbage collector is the one of the engine, which cannot be told to run and reports nothing. No method of `GC` throws: `GC.Collect()` does nothing, and `GC.GetTotalMemory()` and `GC.CollectionCount()` return 0. They are silent; in a build with `--debug` each says so once on standard error.
- Next to the program `cs2x` writes a page, `<project>.html`, and names it. A browser that loads the page runs the program; the page shows what the program prints, and when the program ends the title of the page ends with its exit code: `(exit code 0)`. Everything is in the two files, so the page loads from a file as well as from a web server. `Main` runs while the page loads, so the page shows the output when `Main` has returned. A program for `node-4` has no page.
- A page of its own loads the program with one `script` element. Before that it may define an object `cs2x_host` with any of `write(text)`, `error(text)`, `exit(code)` and `args` (an array of strings, the arguments of `Main`). Without it, what the program prints goes to the console of the browser.
- Unsafe code, native code in a project, and a program that can start a thread are refused when the program is transpiled.
- Refused on the command line for this target: `--compiler`, `--gc`, `--bdwgc`, `--multi-file`, `--static-constructor-checks` and `--thread-emulation`.
- The checks (`--null-checks` and the others) and `--stack-nulling` are the same options as for C.
- `--run` runs the program with node.js: the one `CS2X_NODE` names, else `node` on `PATH`. The exit code of the program is the one of `cs2x`.

### The Java target

- The program is Java source for Java SE 25, one `.java` file for each C# type. A namespace is a package in lower case: `MyApp.Models.Item` is `src/myapp/models/Item.java`. A type without a namespace is in the package `program`. What CS2X adds is in the package `cs2x`: `cs2x.Start` has `main`, and `cs2x.runtime` is the runtime of the core library. A namespace `CS2X` is the package `cs2x_`.
- A project is compiled against `CS2X.CoreLib.Java`. A project file picks the core library by the property `CS2XTarget`, which `cs2x` sets to the name of the target, and every project of the build has the symbol `CS2X_JAVA`.
- Generic types and generic methods are one class or one method for each combination of types they are used with. The generated code uses no generics of Java.
- The integers, `char`, `bool`, `float` and `double` are the primitive types of Java; an unsigned integer is the signed type of its size with unsigned operations. A string is a `java.lang.String`. A struct is a final class whose objects are copied where C# copies the value. A `ref` or `out` parameter is passed in a small holder object; a field or an array element that is passed by reference is copied into the holder and copied back when the call ends. An operator is a static method.
- The garbage collector is the one of the Java virtual machine. `GC.Collect()` asks it for a collection, `GC.GetTotalMemory()` is what the heap holds, and `GC.CollectionCount()` is what the collectors of the virtual machine have counted.
- Threads are threads of Java. `lock` is the monitor of the Java object; in a program that calls `Monitor.Enter`, `Monitor.Exit` or `Monitor.TryEnter` itself, every lock of an object is a lock the runtime keeps for it. A `System.Threading.Lock` is a `ReentrantLock`. `Interlocked` and `Volatile` are atomic operations on the variable itself, and a `[ThreadStatic]` field is a field of each thread. A program ends when `Main` has returned and its foreground threads have ended; `IsBackground` counts as it is when the thread is started. A program that cannot start a thread has none of this: `lock` is its body alone.
- The checks (`--null-checks` and the others) and `--stack-nulling` are the same options as for C, and a check raises the same exception at the same point. Without them, what Java itself finds (a null reference, an index out of range, a wrong cast, an integer division by zero) is an error of Java: no `catch` of the C# program sees it, `finally` blocks run, and a program it ends prints the stack of Java and ends with exit code 1.
- Unsafe code and native code in a project are refused when the program is transpiled.
- Refused on the command line for this target: `--single-file`, `--gc`, `--bdwgc`, `--static-constructor-checks`, `--thread-emulation`, and a compiler other than `javac`.
- `--compiler javac` and `--run` need a JDK 25 or later: the one `CS2X_JDK` names, else the one `JAVA_HOME` names, else the one whose `javac` is on `PATH`. `cs2x` finds a JDK and never installs or changes one. The `.jar` is run outside `cs2x` with `java -jar <project>.jar`; what follows are the arguments of `Main`.
- A method of Java can hold 64 KB of code. A C# method that needs more is refused by `javac`, with exit code 3.
- Older Java releases and Android are not platforms yet.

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
- A hosted platform has PortableGC only. BoehmGC (`--gc boehm`) is refused for it, and nothing is written.

### JavaScript platforms

The platforms of the target `js`. A general platform is a level of the language, and the program runs in every browser and node.js that has it. An engine platform is one engine from a version on: the program may use what that engine has, runs in that version and every newer one, and refuses to run anywhere else.

| Platform | What the program runs in | What it needs there |
|---|---|---|
| `es-2015` | any browser, and node.js, with JavaScript ES2015 | typed arrays, `Math.imul`, `Math.fround`, `Math.trunc`, `WeakMap`, `ArrayBuffer.isView`, and `repeat`, `includes`, `startsWith` and `endsWith` of a string |
| `chrome-41` | Chrome 41 and later, and no other engine | the same |
| `firefox-40` | Firefox 40 and later, and no other engine | the same |
| `safari-9` | Safari 9 and later, and no other engine | the same |
| `node-4` | node.js 4 and later, and no other engine | the same |

- `es-2015` is what `--target js` gets without `--platform`. It is not this machine: JavaScript runs in an engine, not on a machine.
- An engine may be named without its version: `--platform chrome` is `chrome-41`, the oldest Chrome there is a platform for.
- A program checks where it runs before anything else. Where it cannot run it says why and ends with exit code 70: in node.js on standard error, in a browser as an error that is thrown, and the page `cs2x` wrote shows the message and the exit code.
  - A general platform: `CS2X: this program needs JavaScript ES2015 and cannot run here: Math.imul is missing.`
  - An engine platform: `CS2X: this program was built for Chrome 41 or later and cannot run in Firefox 147. Build it for this browser (cs2x --platform firefox-40) or for any browser (cs2x without --platform).`
- Nothing a program uses is newer than ES2015: a 64-bit integer is two numbers and not a `BigInt`. Older levels of JavaScript, for engines without the ES2015 library, are not platforms yet.

### Java platforms

The platform of the target `java`: a Java SE release. The program may use the language and the library of that release, and runs in a Java virtual machine of that release or a later one.

| Platform | What the program runs in | What it needs there |
|---|---|---|
| `java-25` | a Java virtual machine of Java SE 25 or later, on a PC (Windows, Linux, macOS) | the language and the library of Java SE 25 (`java.base` and `java.management`) |

- `java-25` is what `--target java` gets without `--platform`. It is not this machine: the same `.jar` runs on every machine that has such a Java virtual machine.
- Older releases of Java are not platforms yet: a Java virtual machine older than 25 refuses the classes.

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
- node.js, which runs a `wasm-2.0` or `asmjs` program: `CS2X_NODE`, then the node.js of the Emscripten's own emsdk, then `node` on `PATH`. A program of the target `js` is run by the one `CS2X_NODE` names, then `node` on `PATH`, then the one `EMSDK_NODE` names.
- A compiler that is not found is an error only for a build that needs it. The message says what was looked for.

The target `java` has one compiler, which comes with a JDK. `cs2x` finds a JDK and never installs or changes one.

| Name | Compiler | For | How it is found |
|---|---|---|---|
| `javac` | the Java compiler of a JDK 25 or later | the target `java` | `CS2X_JDK` (the folder of the JDK), then `JAVA_HOME`, then `javac` on `PATH` |

- The Java virtual machine of the same JDK (`java`) runs the program for `--run`.
- `cs2x toolchains` shows the JDK that was found, and its version.

## Exit codes

| Code | Meaning |
|---|---|
| 0 | Success. |
| 1 | Errors in the C# program or its project. No C, JavaScript or Java code was written. |
| 2 | The command line is refused. Nothing was written. |
| 3 | The native build failed, a compiler was not found or cannot build for the platform, no node.js was found to run a JavaScript program with, no JDK was found to build a Java program with or `javac` refused it, or the program ran past the time limit of `--run`. The C, JavaScript or Java code was written. |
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
| a platform the target does not support | The target `c` supports native platforms and hosted platforms, the target `js` supports JavaScript platforms, and the target `java` supports Java platforms: `--target js --platform win-11`, `--platform es-2015` without `--target js` and `--platform java-25` without `--target java` are refused. |
| `--compiler`, `--gc`, `--bdwgc`, `--multi-file`, `--static-constructor-checks` or `--thread-emulation` with `--target js` | They are options of the target `c`. The message says why the option is not one of JavaScript. |
| `--single-file`, `--gc`, `--bdwgc`, `--static-constructor-checks` or `--thread-emulation` with `--target java` | The message says why the option is not one of Java. |
| `--compiler` with anything but `javac` or `auto` with `--target java` | A Java program is compiled by the Java compiler of a JDK. |
| `--gc` with anything but `portable` or `boehm` | |
| `--thread-emulation=` with anything but `stackful` or `nested` | |

Refused later, with another exit code:

| Command line | Exit code | Why |
|---|---|---|
| a project that does not exist, or a directory without a `.csproj` | 1 | |
| C# the subset does not have | 1 | The errors name the file and the line. |
| `--target js` for a program with unsafe code, with native code in a project, or one that can start a thread | 1 | No JavaScript is written. |
| `--target js --run` and no node.js | 3 | The JavaScript was written before. |
| `--target java` for a program with unsafe code or with native code in a project | 1 | No Java is written. |
| `--target java` with `--compiler javac` or `--run`, and no JDK | 3 | The Java was written before. The message says what was looked for. |
| `--thread-emulation=stackful` for a platform without a way to switch stacks | 1 | Every hosted platform. |
| `--gc boehm` for a platform BoehmGC is not allowed on | 1 | Every platform but Windows, Linux and macOS, so every hosted platform. The message names PortableGC, and no C is written. |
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
| `CS2X_NODE` | Full path of the node.js that runs a `wasm-2.0` or `asmjs` program, or a program of the target `js`. |
| `CS2X_JDK` | The folder of the JDK (25 or later) that builds and runs a program of the target `java`. `JAVA_HOME` is read after it, then `javac` on `PATH`. |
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
cs2x MyApp --target js --run                 JavaScript for any engine with ES2015, run by node.js
cs2x MyApp --target js --platform chrome-41  JavaScript for Chrome 41 and later only
cs2x MyApp --target java                     Java source, one .java file per C# type, below MyApp/obj/cs2x/src
cs2x MyApp --target java --run               Java, built into MyApp.jar with javac and run
```

## Runtime differences from .NET

What a program built by CS2X does differently from the same program on .NET when the program stays inside the subset: on every target, unless the heading names one.

### When a static constructor runs

.NET runs the static constructor of a type when the first member of the type is reached, which is after the arguments of that call, assignment or `new` have been evaluated. A CS2X program runs it before those arguments.

```csharp
Registry.Add(Argument());   // Registry has a static constructor, and this is the first use of Registry
// .NET:  Argument, the static constructor of Registry, Add
// CS2X:  the static constructor of Registry, Argument, Add
```

A program sees it only when the arguments and the static constructor both do something that can be told apart, such as writing to the console or changing the same static field. The test program is `Tests/Runtime/StaticConstructorOrder`.

### A 64-bit integer to `double` or `float` with an older Visual C++ (C target)

The C target writes a conversion between a 64-bit integer and a `double` or `float` as a plain C cast, which is the fastest form, and the C compiler decides what it does. Two older Visual C++ compilers give other results than .NET. `-c msvc` uses them for the older Windows platforms, because it takes the newest Visual C++ on the machine that builds for the platform (`cs2x toolchains` shows which). GCC, Clang, Visual C++ 14.52 (Visual Studio 2026), the compilers of `wasm-2.0`, `asmjs`, `nacl-37` and `pnacl-37`, the JavaScript target and the Java target give the results of .NET.

**Visual C++ 14.16 (Visual Studio 2017), the compiler for `win-xp-x64`: a `ulong` of 2^63 or more is rounded twice on its way to a `double` or a `float`.** With and without `--debug`. A `ulong` below 2^63 and every `long` are converted as in .NET.

```csharp
ulong value = 0x8000000000000401;   // 2^63 + 1025
double result = value;
// .NET:              9223372036854777856   (2^63 + 2048, the double nearest to the value)
// Visual C++ 14.16:  9223372036854775808   (2^63)
```

**Visual C++ 14.44 (Visual Studio 2022), the compiler for `win-7`: in some loops a `long` or `ulong` that is converted to `double` and straight back keeps its value**, where .NET gives the value rounded to the 53 bits a `double` holds. Only in an optimized build: with `--debug` the results are those of .NET. A conversion outside a loop was never seen to differ.

```csharp
int same = 0;
for (int k = 0; k < 1000; k++)
{
    long value = (long)Next();                  // 1000 random 64-bit values
    if ((long)(double)value == value) same++;   // true only for a value that a double holds exactly
}
// .NET:              same is 6
// Visual C++ 14.44:  same is 1000
```

`win-xp` and `win-7-x86` are built with the same two compilers for x86 processors. They were not checked: the machine these results come from runs no x86 program. The conversions are in the test program `Tests/JS/LongRounding`, which runs on the JavaScript target, and in its copy `Tests/Java/LongRounding`, which runs on the Java target.

### A field or an array element passed by reference (Java target)

Java has no reference to a variable. A `ref` or `out` argument that is a local is kept in a holder object, and the method works on the local itself. A field, a static field or an array element is copied into a holder for the call and copied back when the call ends, however it ends. A program sees it when the variable is read or written by another way while the call runs:

```csharp
static int total;
static void Add(ref int sum) { sum += 5; Console.WriteLine(total); }
Add(ref total);
// .NET:         prints 5: sum is total
// Java target:  prints 0: total is written when Add returns
```

`Interlocked` and `Volatile` are not such calls: they work on the field or the element itself. A method of the program that takes a `ref` parameter and passes it on to `Interlocked` works on the holder, so it is atomic for a local and not for a field of an object that several threads share.

### What Java cannot tell apart (Java target)

- An array of an unsigned integer type is the Java array of the signed type of that size: `object o = new int[1]; o is uint[]` is true, where .NET says false. The same holds for `byte[]` and `sbyte[]`, and for `long[]` and `ulong[]`. A `ushort[]` is the Java array of `char`, so it is a `char[]` as well, and not a `short[]`.
- Two delegates are equal when they are the same object. .NET also calls two delegates equal that were made from the same method and the same target.
