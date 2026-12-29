using System.Text;
using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

// -------------------------------------------------------------------------------------------------
// Building for a hosted platform (CS2X.Core.Platforms.HostedPlatform)
//
// The generated C is the same as for any platform; what differs is the compiler, what it is told,
// and what comes out. Each platform has one compiler (CToolchainLocator.HostedName):
//
//   platform   compiler        what is built                      what runs it here
//   wasm       emcc            NAME-emcc.js and NAME-emcc.wasm    node.js
//   asmjs      emcc-fastcomp   NAME-emcc-fastcomp.js              nothing: it is for the asm.js
//                                                                 compiler of a browser (Firefox),
//                                                                 which loads its page
//   nacl       nacl-gcc        NAME-nacl-gcc.nexe                 the loader of the SDK (sel_ldr)
//   pnacl      pnacl-clang     NAME-pnacl-clang.pexe, and that    the loader of the SDK, with the
//                              translated to machine code of      translated program
//                              this machine, NAME-pnacl-clang.nexe
//
// What each compiler is told beyond what GCC and Clang get for a native platform:
//
//   emcc            -sALLOW_MEMORY_GROWTH=1   the heap grows as the program needs; without it a
//                                             program has 16 MB and no more
//                   -sEXIT_RUNTIME=1          the program ends when Main returns, with its exit
//                                             code, and what it printed is flushed
//                   -sSTACK_SIZE=1048576      1 MB of stack, what a Windows program has. The
//                                             default of Emscripten is 64 KB
//   emcc-fastcomp   -s WASM=0                 asm.js
//                   -s PRECISE_F32=1          a C# float is a 32-bit float (Math.fround); without
//                                             it float arithmetic is done in double
//                   -s INITIAL_MEMORY=...     the heap of an asm.js program has one size for its
//                                             whole run: a heap that can grow is no asm.js to an
//                                             engine. 256 MB (AsmJsHeap); memory the program does
//                                             not touch costs nothing
//                   --memory-init-file 0      one file: the program's data is in the .js
//                   -s EXIT_RUNTIME=1         as above
//   nacl-gcc        -lm                       the math functions are a library of their own
//                   -s                        no symbol table in an optimized program
//   pnacl-clang     -lm                       as above; pnacl-finalize then makes the stable
//                                             .pexe of its output, and pnacl-translate the
//                                             machine code
//
// With CBuildOptions.HostFiles the build also writes what the host of the platform loads: a
// page for WebAssembly and asm.js; for Native Client a second program linked as a Pepper plugin
// (HostedPepperSource), its manifest and a page. A Native Client program that Chrome loads has
// to be such a plugin, and one that the SDK's loader runs must not be.
// -------------------------------------------------------------------------------------------------
public static partial class CBuilder
{
    /// <summary>The size of the heap of an asm.js program, in bytes; see above.</summary>
    public const long AsmJsHeap = 256L * 1024 * 1024;

    /// <summary>The name a Native Client program's main gets when the program is linked as a Pepper plugin.</summary>
    private const string PepperMain = "cs2x_program_main";

    /// <summary>
    /// The file that makes a Pepper plugin of a program: ppapi_simple of the Native Client SDK
    /// starts the program's main on a thread of its own and gives it standard input and output.
    /// </summary>
    private const string HostedPepperSource =
        "/* Written by CS2X (CBuilder.BuildHosted): the program as a Pepper plugin, the form Chrome loads. */\n" +
        "#include \"ppapi_simple/ps_main.h\"\n" +
        "\n" +
        "extern int " + PepperMain + "(int argc, char* argv[]);\n" +
        "\n" +
        "PPAPI_SIMPLE_REGISTER_MAIN(" + PepperMain + ")\n";

    private static CBuildResult BuildHosted(CEmitResult emit, CToolchain toolchain, CBuildOptions options, CStandard standard, StringBuilder log)
    {
        CPlatformSettings settings = emit.PlatformSettings;
        HostedCode code = toolchain.Hosted!.Value;
        HostedTools tools = toolchain.Tools ?? new HostedTools();
        string directory = emit.OutputDirectory;
        TimeSpan limit = TimeSpan.FromMinutes(15);

        var compile = new List<string>();
        compile.AddRange(StandardOptions(toolchain, standard));
        compile.AddRange(new[]
        {
            "-Wall", "-Wextra", "-Wno-unused-parameter", "-Wno-unused-variable", "-Wno-unused-function",
            "-fno-strict-aliasing", options.Optimize ? "-O2" : "-O0"
        });
        compile.AddRange(MathOptions(toolchain));

        // The Clang of Emscripten 1.x (6.0) and of PNaCl (3.4) do not know this warning, and say so on every build.
        if (code is HostedCode.WebAssembly or HostedCode.NativeClient) compile.Add("-Wno-unused-but-set-variable");
        if (!options.Optimize) compile.Add("-g");
        compile.AddRange(ThreadOptions(toolchain, settings.Platform, emit.ThreadModel));

        foreach (string define in toolchain.Defines.Concat(settings.Defines).Concat(emit.Defines)) compile.Add("-D" + define);

        // The collector is PortableGC, which is among the source files of the program.
        List<string> sources = SourceArguments(emit, toolchain).Select(toolchain.PathArgument).ToList();

        // The C of a library with the program of its host (CBuildOptions.HostSources), which finds cs2x_library.h next to that C.
        if (emit.Library != null)
        {
            compile.Add("-I" + toolchain.PathArgument(directory));
            sources.AddRange(options.HostSources.Select(toolchain.PathArgument));
        }

        var link = new List<string>();
        string extension;
        switch (code)
        {
            case HostedCode.WebAssembly:
                extension = ".js";
                link.AddRange(new[] { "-sALLOW_MEMORY_GROWTH=1", "-sEXIT_RUNTIME=1", "-sSTACK_SIZE=1048576" });
                if (emit.ThreadModel == CThreadModel.Native) link.AddRange(new[] { "-sPROXY_TO_PTHREAD=1", "-sDEFAULT_PTHREAD_STACK_SIZE=1048576" });
                break;
            case HostedCode.AsmJs:
                extension = ".js";
                link.AddRange(new[]
                {
                    "-s", "WASM=0", "-s", "PRECISE_F32=1", "-s", "EXIT_RUNTIME=1",
                    "-s", "INITIAL_MEMORY=" + AsmJsHeap.ToString(System.Globalization.CultureInfo.InvariantCulture), "--memory-init-file", "0"
                });
                break;
            case HostedCode.NativeClient:
                extension = ".nexe";
                link.Add("-lm");
                if (options.Optimize) link.Add("-s");
                break;
            default:
                extension = ".bc";
                link.Add("-lm");
                break;
        }

        string stem = options.ExecutablePath != null
            ? Path.Combine(Path.GetDirectoryName(options.ExecutablePath)!, Path.GetFileNameWithoutExtension(options.ExecutablePath))
            : Path.Combine(directory, emit.ProgramName + "-" + toolchain.Name);
        Directory.CreateDirectory(Path.GetDirectoryName(stem)!);
        string output = stem + extension;

        var arguments = new List<string>(compile);
        arguments.AddRange(sources);
        arguments.Add("-o");
        arguments.Add(toolchain.PathArgument(output));
        arguments.AddRange(link);
        if (!RunStep(log, toolchain.Run(arguments, directory, limit), output)) return new CBuildResult(false, null, log.ToString());

        string program = output;
        if (code == HostedCode.PortableNativeClient)
        {
            // The stable form of the bitcode, which is what a host accepts; then the machine code of this machine, to run it here.
            string pexe = stem + ".pexe";
            if (!RunStep(log, RunTool(tools.Finalize, new[] { output, "-o", pexe }, toolchain, directory, limit), pexe)) return new CBuildResult(false, null, log.ToString());
            program = pexe;
            if (tools.TranslateArchitecture.Length > 0)
            {
                string nexe = stem + ".nexe";
                var translate = new List<string> { "-arch", tools.TranslateArchitecture, pexe, "-o", nexe };
                if (!options.Optimize) translate.Insert(0, "-O0");

                if (!RunStep(log, RunTool(tools.Translate, translate, toolchain, directory, limit), nexe)) return new CBuildResult(false, null, log.ToString());
                program = nexe;
            }
        }

        string? page = null;
        if (options.HostFiles)
        {
            page = stem + ".html";
            string name = Path.GetFileName(stem);
            switch (code)
            {
                case HostedCode.WebAssembly:
                case HostedCode.AsmJs:
                    File.WriteAllText(page, EmscriptenPage(emit.ProgramName, name + ".js"), new UTF8Encoding(false));
                    break;
                default:
                    {
                        // The same program once more, as a Pepper plugin: its main under another name, and ppapi_simple calls it.
                        string pepperSource = Path.Combine(directory, "cs2x_pepper.c");
                        File.WriteAllText(pepperSource, HostedPepperSource, new UTF8Encoding(false));
                        bool portable = code == HostedCode.PortableNativeClient;
                        string pepper = stem + "_pepper" + (portable ? ".bc" : ".nexe");
                        string pepperObject = Path.Combine(directory, "cs2x_pepper" + (portable ? ".bc.o" : ".o"));

                        // The SDK's headers are not C89, so this file is compiled on its own, as whatever the compiler's default is.
                        var stub = new List<string> { options.Optimize ? "-O2" : "-O0", "-I" + toolchain.PathArgument(tools.IncludeDirectory), "-c", toolchain.PathArgument(pepperSource), "-o", toolchain.PathArgument(pepperObject) };
                        if (!RunStep(log, toolchain.Run(stub, directory, limit), pepperObject)) return new CBuildResult(false, null, log.ToString());

                        var plugin = new List<string>(compile) { "-Dmain=" + PepperMain };
                        plugin.AddRange(sources);
                        plugin.Add(toolchain.PathArgument(pepperObject));
                        plugin.Add("-o");
                        plugin.Add(toolchain.PathArgument(pepper));
                        plugin.Add("-L" + toolchain.PathArgument(tools.LibraryDirectory));

                        // The Pepper libraries are C++: the C++ library of the toolchain, which is libstdc++ for GCC and libc++ for PNaCl.
                        plugin.AddRange(new[] { "-lppapi_simple", "-lnacl_io", "-lppapi_cpp", "-lppapi", "-lpthread", portable ? "-lc++" : "-lstdc++", "-lm" });
                        if (!portable && options.Optimize) plugin.Add("-s");
                        if (!RunStep(log, toolchain.Run(plugin, directory, limit), pepper)) return new CBuildResult(false, null, log.ToString());

                        string manifest = stem + ".nmf";
                        if (portable)
                        {
                            string pepperPexe = stem + "_pepper.pexe";
                            if (!RunStep(log, RunTool(tools.Finalize, new[] { pepper, "-o", pepperPexe }, toolchain, directory, limit), pepperPexe)) return new CBuildResult(false, null, log.ToString());
                            File.WriteAllText(manifest, "{ \"program\": { \"portable\": { \"pnacl-translate\": { \"url\": \"" + Path.GetFileName(pepperPexe) + "\" } } } }\n", new UTF8Encoding(false));
                        }
                        else
                        {
                            string architecture = toolchain.Architecture == CpuArchitecture.X86 ? "x86-32" : "x86-64";
                            File.WriteAllText(manifest, "{ \"program\": { \"" + architecture + "\": { \"url\": \"" + Path.GetFileName(pepper) + "\" } } }\n", new UTF8Encoding(false));
                        }
                        File.WriteAllText(page, NativeClientPage(emit.ProgramName, Path.GetFileName(manifest), portable), new UTF8Encoding(false));
                        break;
                    }
            }
        }

        bool runs = tools.RunCommand.Count > 0 && (code != HostedCode.PortableNativeClient || program.EndsWith(".nexe", StringComparison.Ordinal));
        return new CBuildResult(true, program, log.ToString())
        {
            RunCommand = runs ? tools.RunCommand.Append(program).ToList() : Array.Empty<string>(),
            CannotRun = runs ? null : tools.RunNote.Length > 0 ? tools.RunNote : "Nothing on this machine runs a program for this platform.",
            HostPage = page
        };
    }

    /// <summary>Runs a tool of the SDK that is given with its interpreter (pnacl-finalize, pnacl-translate).</summary>
    private static ProcessResult RunTool(IReadOnlyList<string> tool, IEnumerable<string> arguments, CToolchain toolchain, string directory, TimeSpan limit)
    {
        return ProcessRunner.Run(tool[0], tool.Skip(1).Concat(arguments.Select(toolchain.PathArgument)).ToList(), directory, toolchain.Environment, limit);
    }

    /// <summary>Appends a step of the build to the log; false when it failed or did not write its file.</summary>
    private static bool RunStep(StringBuilder log, ProcessResult result, string file)
    {
        Append(log, result);
        if (result.Success && File.Exists(file)) return true;
        if (result.Success) log.Append("The tool reported success but did not write '").Append(file).Append("'.\n");
        return false;
    }

    /// <summary>A page that loads a WebAssembly or asm.js program and shows what it prints.</summary>
    private static string EmscriptenPage(string title, string script)
    {
        return
            "<!doctype html>\n" +
            "<html>\n" +
            "<head><meta charset=\"utf-8\"><title>" + title + "</title></head>\n" +
            "<body>\n" +
            "<pre id=\"output\"></pre>\n" +
            "<script>\n" +
            "// Module is the only global of this page: the program's own script has globals too (out, err), and a page's must not meet them.\n" +
            "var Module = (function () {\n" +
            "    var output = document.getElementById('output');\n" +
            "    return {\n" +
            "        print: function (text) { output.textContent += text + '\\n'; },\n" +
            "        printErr: function (text) { output.textContent += text + '\\n'; },\n" +
            "        onExit: function (code) { document.title += ' (exit code ' + code + ')'; }\n" +
            "    };\n" +
            "})();\n" +
            "</script>\n" +
            "<script src=\"" + script + "\"></script>\n" +
            "</body>\n" +
            "</html>\n";
    }

    /// <summary>
    /// A page that loads a Native Client program and shows what it prints. ppapi_simple sends
    /// what the program writes to /dev/tty to the page as messages with the prefix given here,
    /// and the exit code as "exit:code".
    /// </summary>
    private static string NativeClientPage(string title, string manifest, bool portable)
    {
        return
            "<!doctype html>\n" +
            "<html>\n" +
            "<head><meta charset=\"utf-8\"><title>" + title + "</title></head>\n" +
            "<body>\n" +
            "<pre id=\"output\"></pre>\n" +
            "<div id=\"host\"></div>\n" +
            "<script>\n" +
            "var output = document.getElementById('output');\n" +
            "var host = document.getElementById('host');\n" +
            "host.addEventListener('message', function (event) {\n" +
            "    var text = String(event.data);\n" +
            "    if (text.indexOf('tty:') === 0) output.textContent += text.substring(4);\n" +
            "    else if (text.indexOf('exit:') === 0) document.title += ' (exit code ' + text.substring(5) + ')';\n" +
            "}, true);\n" +
            "host.addEventListener('error', function () { output.textContent += 'The program did not load: ' + host.firstChild.lastError + '\\n'; }, true);\n" +
            "host.addEventListener('crash', function () { output.textContent += 'The program crashed (exit status ' + host.firstChild.exitStatus + ').\\n'; }, true);\n" +
            "var embed = document.createElement('embed');\n" +
            "embed.setAttribute('width', 0);\n" +
            "embed.setAttribute('height', 0);\n" +
            "embed.setAttribute('src', '" + manifest + "');\n" +
            "embed.setAttribute('type', '" + (portable ? "application/x-pnacl" : "application/x-nacl") + "');\n" +
            "embed.setAttribute('ps_stdout', '/dev/tty');\n" +
            "embed.setAttribute('ps_stderr', '/dev/tty');\n" +
            "embed.setAttribute('ps_tty_prefix', 'tty:');\n" +
            "embed.setAttribute('ps_exit_message', 'exit');\n" +
            "host.appendChild(embed);\n" +
            "</script>\n" +
            "</body>\n" +
            "</html>\n";
    }
}
