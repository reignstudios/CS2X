using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

/// <summary>
/// What the compiler of a hosted platform needs besides itself. A program for a hosted platform
/// is not started by the system: something runs it (<see cref="RunCommand"/>).
/// </summary>
public sealed class HostedTools
{
    /// <summary>The directory of the SDK: of Emscripten, or the pepper_NN directory of the Native Client SDK.</summary>
    public string Root { get; init; } = "";

    /// <summary>The Pepper version of a Native Client SDK (37), or 0.</summary>
    public int Version { get; init; }

    /// <summary>
    /// What starts a program, before the program's file and its arguments: node.js for
    /// WebAssembly, the loader of the Native Client SDK (sel_ldr) for a .nexe.
    /// Empty when nothing on this machine can run a program of the compiler, and always for
    /// asm.js: its programs are for the asm.js compiler of a browser, and CS2X runs them in
    /// nothing else (<see cref="CToolchainLocator.AsmJsRunNote"/>).
    /// </summary>
    public IReadOnlyList<string> RunCommand { get; init; } = Array.Empty<string>();

    /// <summary>Why <see cref="RunCommand"/> is empty.</summary>
    public string RunNote { get; init; } = "";

    /// <summary>PNaCl: the command that makes a .pexe of the linker's output (pnacl-finalize), with its interpreter.</summary>
    public IReadOnlyList<string> Finalize { get; init; } = Array.Empty<string>();

    /// <summary>PNaCl: the command that translates a .pexe to machine code (pnacl-translate), with its interpreter.</summary>
    public IReadOnlyList<string> Translate { get; init; } = Array.Empty<string>();

    /// <summary>PNaCl: the architecture pnacl-translate is asked for, the one of this machine ("x86-64").</summary>
    public string TranslateArchitecture { get; init; } = "";

    /// <summary>Native Client: the SDK's headers (ppapi, ppapi_simple).</summary>
    public string IncludeDirectory { get; init; } = "";

    /// <summary>Native Client: the SDK's libraries for the toolchain and architecture (lib/newlib_x86_64/Release).</summary>
    public string LibraryDirectory { get; init; } = "";

    /// <summary>Native Client: the C++ driver of the toolchain, which links a program that uses the Pepper libraries.</summary>
    public IReadOnlyList<string> CxxLinker { get; init; } = Array.Empty<string>();
}

/// <summary>
/// The compilers of the hosted platforms. Each platform has one, and it is found through a
/// setting (an environment variable) first, then where its SDK normally announces itself:
///
///   platform   compiler        setting                      then
///   wasm       emcc            CS2X_EMSCRIPTEN              emcc on PATH; EMSDK (the emsdk sets it): upstream/emscripten
///   asmjs      emcc-fastcomp   CS2X_EMSCRIPTEN_FASTCOMP     "fastcomp" in the emsdk of EMSDK or PATH, or in an emsdk next to that one
///   nacl       nacl-gcc        CS2X_NACL_SDK                NACL_SDK_ROOT (the Native Client SDK's own variable)
///   pnacl      pnacl-clang     CS2X_NACL_SDK                NACL_SDK_ROOT
///
/// CS2X_EMSCRIPTEN is the directory of emcc. CS2X_EMSCRIPTEN_FASTCOMP is the directory that has
/// "emscripten" and "fastcomp" in it, or the emsdk that has it. CS2X_NACL_SDK is a pepper_NN
/// directory.
///
/// asm.js needs its own Emscripten: the fastcomp backend, which wrote asm.js, was removed from
/// Emscripten with version 2.0. What a current Emscripten writes for "-sWASM=0" is WebAssembly
/// translated to JavaScript (wasm2js): it runs, but it is not asm.js, and no JavaScript engine
/// compiles it ahead of time. It never falls back. The two Emscriptens are kept apart: see
/// "Emscripten" below.
///
/// Some of these are scripts, and need their interpreter:
///   Python       an Emscripten in an emsdk is run by the Python of that emsdk. Without one,
///                Emscripten 1.x and the PNaCl drivers of the Native Client SDK need a Python
///                2.7: CS2X_PYTHON2, python2 or python on PATH when it is 2.7, the installation
///                the registry names (Windows: Python\PythonCore\2.7\InstallPath), C:\Python27.
///   node.js      runs WebAssembly programs, and is used by Emscripten 1.x itself: the compiler
///                of asm.js needs it to build a program, and no asm.js program is run with it.
///                CS2X_NODE, the node.js of the Emscripten's own emsdk, node on PATH.
///
/// Nothing is installed, and nothing is written into an SDK. What an Emscripten builds on first
/// use (its C library) goes into a directory of CS2X: <see cref="CacheDirectory"/>.
/// </summary>
public static partial class CToolchainLocator
{
    public const string EmscriptenName = "emcc";
    public const string FastcompName = "emcc-fastcomp";
    public const string NativeClientName = "nacl-gcc";
    public const string PortableNativeClientName = "pnacl-clang";

    public static readonly IReadOnlyList<string> HostedNames = new[] { EmscriptenName, FastcompName, NativeClientName, PortableNativeClientName };

    private static readonly Dictionary<string, CToolchain?> HostedFound = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> HostedNotes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The name of the compiler that builds for a hosted platform.</summary>
    public static string HostedName(HostedPlatform platform) => platform.Code switch
    {
        HostedCode.WebAssembly => EmscriptenName,
        HostedCode.AsmJs => FastcompName,
        HostedCode.NativeClient => NativeClientName,
        _ => PortableNativeClientName
    };

    /// <summary>What that compiler is, in words.</summary>
    public static string HostedDescription(HostedPlatform platform) => platform.Code switch
    {
        HostedCode.WebAssembly => "Emscripten",
        HostedCode.AsmJs => "Emscripten 1.x with the fastcomp backend, the last that writes asm.js",
        HostedCode.NativeClient => "the GCC of the Native Client SDK",
        _ => "the PNaCl Clang of the Native Client SDK"
    };

    /// <summary>
    /// The compilers that can be asked for by name for a platform: the native ones (without gcc
    /// for a Windows platform, <see cref="NotFor"/>), or the one of a hosted platform.
    /// </summary>
    public static IReadOnlyList<string> NamesFor(Platform platform)
    {
        if (platform is HostedPlatform hosted) return new[] { HostedName(hosted) };
        return KnownNames.Where(name => NotFor(name, platform) == null).ToArray();
    }

    /// <summary>
    /// Every compiler on this machine that is a candidate for the platform: for a hosted platform
    /// its one compiler (none when it was not found), otherwise each native compiler as
    /// <see cref="Find(string, Platform)"/> returns it.
    /// </summary>
    public static IReadOnlyList<CToolchain> FindAllFor(Platform platform)
    {
        if (platform is HostedPlatform hosted)
        {
            CToolchain? toolchain = FindHosted(hosted);
            return toolchain == null ? Array.Empty<CToolchain>() : new[] { toolchain };
        }
        return FindAll().Select(each => Find(each.Name, platform) ?? each).ToList();
    }

    /// <summary>The compiler of a hosted platform, or null when it was not found (<see cref="HostedNote"/> says why).</summary>
    public static CToolchain? FindHosted(HostedPlatform platform)
    {
        lock (Gate)
        {
            if (HostedFound.TryGetValue(platform.FullName, out CToolchain? known)) return known;
            var notes = new List<string>();
            CToolchain? found = platform.Code switch
            {
                HostedCode.WebAssembly => FindEmscripten(notes),
                HostedCode.AsmJs => FindFastcomp(notes),
                HostedCode.NativeClient => FindNativeClient(platform, notes),
                _ => FindPortableNativeClient(notes)
            };
            HostedFound[platform.FullName] = found;
            HostedNotes[platform.FullName] = string.Join(" ", notes);
            return found;
        }
    }

    /// <summary>Why the compiler of a hosted platform was not found, or what it lacks; empty when there is nothing to say.</summary>
    public static string HostedNote(HostedPlatform platform)
    {
        FindHosted(platform);
        lock (Gate) return HostedNotes.TryGetValue(platform.FullName, out string? note) ? note : "";
    }

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    private static string? OnPath(params string[] names)
    {
        return FirstExisting(PathDirectories().SelectMany(directory => names.Select(name => Path.Combine(directory, name))));
    }

    // ---- Interpreters -----------------------------------------------------------------------------

    private static string? _python2;
    private static bool _python2Searched;
    private static string _python2Note = "";

    /// <summary>A Python 2.7, or null. <paramref name="note"/> then says where it was looked for.</summary>
    public static string? FindPython2(out string note)
    {
        lock (Gate)
        {
            if (!_python2Searched)
            {
                _python2Searched = true;
                var candidates = new List<string>();
                string? pinned = Setting("CS2X_PYTHON2");
                if (pinned != null) candidates.Add(Directory.Exists(pinned) ? Path.Combine(pinned, Executable("python")) : pinned);
                else
                {
                    foreach (string directory in PathDirectories())
                    {
                        candidates.Add(Path.Combine(directory, Executable("python2.7")));
                        candidates.Add(Path.Combine(directory, Executable("python2")));
                        candidates.Add(Path.Combine(directory, Executable("python")));
                    }
                    candidates.AddRange(RegisteredPython2());
                    if (IsWindows) candidates.Add(@"C:\Python27\python.exe");
                }

                foreach (string candidate in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (!File.Exists(candidate)) continue;

                    // "python" in the Windows Store folder is a stub that opens the Store; it prints nothing here.
                    ProcessResult version = ProcessRunner.Run(candidate, new[] { "-c", "import sys; sys.stdout.write('%d.%d' % sys.version_info[:2])" }, timeout: TimeSpan.FromSeconds(20));
                    if (version.Success && version.StandardOutput.Trim() == "2.7")
                    {
                        _python2 = Path.GetFullPath(candidate);
                        break;
                    }
                }
                if (_python2 == null)
                {
                    _python2Note = pinned != null
                        ? $"CS2X_PYTHON2 is '{pinned}', which is not a Python 2.7."
                        : "Python 2.7 was not found on PATH, in the registry or in C:\\Python27 (set CS2X_PYTHON2 to its python executable).";
                }
            }
            note = _python2Note;
            return _python2;
        }
    }

    /// <summary>The installations of Python 2.7 the registry of Windows names (its installer writes them).</summary>
    private static IEnumerable<string> RegisteredPython2()
    {
        if (!OperatingSystem.IsWindows()) yield break;
        foreach (Microsoft.Win32.RegistryHive hive in new[] { Microsoft.Win32.RegistryHive.CurrentUser, Microsoft.Win32.RegistryHive.LocalMachine })
        {
            foreach (Microsoft.Win32.RegistryView view in new[] { Microsoft.Win32.RegistryView.Registry64, Microsoft.Win32.RegistryView.Registry32 })
            {
                string? directory = null;
                try
                {
                    using Microsoft.Win32.RegistryKey root = Microsoft.Win32.RegistryKey.OpenBaseKey(hive, view);
                    using Microsoft.Win32.RegistryKey? key = root.OpenSubKey(@"SOFTWARE\Python\PythonCore\2.7\InstallPath");
                    directory = key?.GetValue(null) as string;
                }
                catch (Exception exception) when (exception is System.Security.SecurityException or UnauthorizedAccessException or IOException)
                {
                }
                if (!string.IsNullOrWhiteSpace(directory)) yield return Path.Combine(directory, "python.exe");
            }
        }
    }

    /// <summary>A node.js, or null.</summary>
    public static string? FindNode()
    {
        string? pinned = Setting("CS2X_NODE");
        if (pinned != null) return File.Exists(pinned) ? Path.GetFullPath(pinned) : null;
        return OnPath(Executable("node")) ?? (Setting("EMSDK_NODE") is string emsdk && File.Exists(emsdk) ? Path.GetFullPath(emsdk) : null);
    }

    // ---- Emscripten -------------------------------------------------------------------------------
    //
    // A machine can have two Emscriptens, a current one for WebAssembly and a 1.x one for asm.js,
    // and what one of them leaves in the environment must not reach the other. An emsdk puts
    // itself on PATH and sets EMSDK, EMSDK_NODE and EMSDK_PYTHON; older ones also EM_CONFIG and
    // a .emscripten file in the home directory, which every Emscripten reads when it is told
    // nothing else. So each is run by itself, told everything:
    //
    //   - its interpreter and its emcc.py by full path (the Python of its own emsdk when it has
    //     one), not the emcc that PATH finds. Emscripten starts itself again to build its C
    //     library, through a launcher that takes the interpreter from EMSDK_PYTHON or PATH, so
    //     both name this interpreter;
    //   - EM_CONFIG: its own configuration. The current one's is the .emscripten of its emsdk,
    //     which names everything relative to itself. The 1.x one gets a file written by CS2X,
    //     so that it needs no "emsdk activate" and never looks into the home directory;
    //   - EM_CACHE: a directory of CS2X for that one Emscripten (CacheDirectory), where it
    //     builds the C library on first use. Nothing is written into the SDK: its own cache is
    //     left alone, and Python is told not to leave compiled files next to the scripts;
    //   - no other variable of an Emscripten or an emsdk that the environment happens to have.
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A directory CS2X keeps what tools build on first use in (the C library of an Emscripten):
    /// CS2X_CACHE, or the cache directory of the user (on Windows %LOCALAPPDATA%\CS2X\cache,
    /// elsewhere $XDG_CACHE_HOME/cs2x or ~/.cache/cs2x). Never a directory of an SDK.
    /// </summary>
    public static string CacheDirectory(string name)
    {
        string? root = Setting("CS2X_CACHE");
        if (root == null)
        {
            root = IsWindows
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CS2X", "cache")
                : Path.Combine(Setting("XDG_CACHE_HOME") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache"), "cs2x");
        }
        return Path.Combine(Path.GetFullPath(root), name);
    }

    /// <summary>A name for the cache of the tool in a directory: the same for that directory every time, different for another.</summary>
    private static string CacheName(string kind, string version, string directory)
    {
        byte[] hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(directory).ToLowerInvariant()));
        return kind + "-" + version + "-" + Convert.ToHexString(hash).Substring(0, 8).ToLowerInvariant();
    }

    /// <summary>The environment an Emscripten is run in: nothing of any Emscripten or emsdk but its own configuration and cache.</summary>
    private static Dictionary<string, string> EmscriptenEnvironment(string python, string? config, string cache)
    {
        Dictionary<string, string> environment = WithPathPrefix(python);
        foreach (object? key in Environment.GetEnvironmentVariables().Keys)
        {
            string name = key?.ToString() ?? "";
            string upper = name.ToUpperInvariant();
            if (upper.StartsWith("EM_", StringComparison.Ordinal) || upper.StartsWith("EMCC_", StringComparison.Ordinal) || upper.StartsWith("EMSDK", StringComparison.Ordinal)
                || upper.StartsWith("EMMAKEN_", StringComparison.Ordinal) || upper.StartsWith("EMSCRIPTEN", StringComparison.Ordinal)
                || upper is "BINARYEN_ROOT" or "LLVM_ROOT" or "PYTHONHOME" or "PYTHONPATH")
            {
                // An empty value takes the variable out (ProcessRunner).
                environment[name] = "";
            }
        }
        environment["EMSDK_PYTHON"] = python;
        if (config != null) environment["EM_CONFIG"] = config;
        environment["EM_CACHE"] = cache;
        environment["PYTHONDONTWRITEBYTECODE"] = "1";
        return environment;
    }

    /// <summary>The newest file of this name in the version directories of a tool an emsdk installed (python/3.13.3_64bit/python.exe).</summary>
    private static string? EmsdkTool(string? emsdk, string tool, params string[] relativeNames)
    {
        if (emsdk == null) return null;
        string directory = Path.Combine(emsdk, tool);
        if (!Directory.Exists(directory)) return null;
        foreach (string version in Directory.GetDirectories(directory).OrderByDescending(path => path, StringComparer.OrdinalIgnoreCase))
        {
            foreach (string name in relativeNames)
            {
                string candidate = Path.Combine(version, name);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }

    private static string? EmsdkPython(string? emsdk) => EmsdkTool(emsdk, "python", "python.exe", Path.Combine("bin", "python3"), Path.Combine("bin", "python"));

    private static string? EmsdkNode(string? emsdk) => EmsdkTool(emsdk, "node", "node.exe", Path.Combine("bin", "node.exe"), Path.Combine("bin", "node"));

    /// <summary>What runs a WebAssembly program: CS2X_NODE, the node.js of the Emscripten's own emsdk, or the one FindNode finds.</summary>
    private static IReadOnlyList<string> NodeRunCommand(string? emsdk, List<string> notes, out string runNote)
    {
        string? pinned = Setting("CS2X_NODE");
        string? node = pinned != null ? (File.Exists(pinned) ? Path.GetFullPath(pinned) : null) : EmsdkNode(emsdk) ?? FindNode();
        runNote = node == null ? "node.js was not found (set CS2X_NODE to its executable); it runs the program." : "";
        if (node == null) notes.Add(EmscriptenName + ": " + runNote);
        return node == null ? Array.Empty<string>() : new[] { node };
    }

    /// <summary>
    /// Why no asm.js program is run by cs2x. asm.js is for the engines that compile it ahead of
    /// time, the asm.js compiler of Firefox and of Firefox OS; WebAssembly took its place
    /// everywhere else. So a program is run by the page written next to it, in such a browser,
    /// and by nothing else: node.js is not that engine, and nothing is run, tuned or tested
    /// for another one. node.js is still looked for, because Emscripten 1.x builds with it.
    /// </summary>
    public const string AsmJsRunNote = "An asm.js program is for the asm.js compiler of a browser (Firefox): the page written next to it loads it there.";

    private static CToolchain? FindEmscripten(List<string> notes)
    {
        var directories = new List<string>();
        string? pinned = Setting("CS2X_EMSCRIPTEN");
        if (pinned != null) directories.Add(File.Exists(pinned) ? Path.GetDirectoryName(pinned)! : pinned);
        else
        {
            directories.AddRange(PathDirectories());
            directories.AddRange(Emsdks().Select(each => Path.Combine(each, "upstream", "emscripten")));
        }

        // The first that is an Emscripten 2 or later: an Emscripten 1.x that comes before it (the one for asm.js, on PATH) is passed over.
        string? root = null;
        string? passedOver = null;
        Match number = Match.Empty;
        foreach (string directory in directories)
        {
            if (!File.Exists(Path.Combine(directory, "emcc.py"))) continue;
            Match found = EmscriptenVersion(directory);
            if (found.Success && int.Parse(found.Groups[1].Value) >= 2)
            {
                root = Path.GetFullPath(directory);
                number = found;
                break;
            }
            passedOver ??= $"'{directory}' is Emscripten {(found.Success ? found.Value : "of an unknown version")}; WebAssembly needs 2.0 or later (an Emscripten 1.x is the compiler of asm.js: CS2X_EMSCRIPTEN_FASTCOMP).";
        }
        if (root == null)
        {
            notes.Add("emcc: " + (passedOver ?? (pinned != null
                ? $"CS2X_EMSCRIPTEN is '{pinned}', which has no emcc.py."
                : "Emscripten was not found on PATH or in an emsdk (set CS2X_EMSCRIPTEN to the directory of emcc).")));
            return null;
        }
        string script = Path.Combine(root, "emcc.py");

        // In an emsdk it is <emsdk>/upstream/emscripten, and the emsdk has the configuration and the interpreter.
        string? emsdk = Path.GetDirectoryName(Path.GetDirectoryName(root));
        if (emsdk != null && !File.Exists(Path.Combine(emsdk, "emsdk.py"))) emsdk = null;
        string? config = FirstExisting(new[] { Path.Combine(root, ".emscripten") }.Concat(emsdk != null ? new[] { Path.Combine(emsdk, ".emscripten") } : Array.Empty<string>()));
        string? python = EmsdkPython(emsdk) ?? OnPath(Executable("python3"), Executable("python"));
        if (python == null)
        {
            notes.Add($"emcc: no Python was found for '{script}' (an emsdk has its own; otherwise python3 on PATH).");
            return null;
        }


        Dictionary<string, string> environment = EmscriptenEnvironment(python, config, CacheDirectory(CacheName("emscripten", number.Value, root)));
        ProcessResult banner = ProcessRunner.Run(python, new[] { script, "--version" }, null, environment, TimeSpan.FromMinutes(5));
        string? version = banner.Output.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.StartsWith("emcc", StringComparison.Ordinal) && line.Contains(number.Value, StringComparison.Ordinal));
        if (version == null)
        {
            notes.Add($"emcc: '{script}' did not run with '{python}': {banner.Output.Trim()}");
            return null;
        }

        IReadOnlyList<string> run = NodeRunCommand(emsdk, notes, out string runNote);
        return new CToolchain(CCompilerKind.Clang, python, version, environment)
        {
            HostedName = EmscriptenName,
            Hosted = HostedCode.WebAssembly,
            Triple = "wasm32-unknown-emscripten",
            CompilerArguments = new[] { script },
            Tools = new HostedTools { Root = root, RunCommand = run, RunNote = runNote }
        };
    }

    /// <summary>
    /// The directory of an Emscripten 1.x with the fastcomp backend: the one with "emscripten" and
    /// "fastcomp" in it, which in an emsdk is its "fastcomp" directory. The setting, then an
    /// Emscripten 1.x on PATH, then the emsdks (<see cref="Emsdks"/>).
    /// </summary>
    private static string? FindFastcompDirectory(out string? pinned)
    {
        static bool IsFastcomp(string directory) =>
            File.Exists(Path.Combine(directory, "emscripten", "emcc.py")) && File.Exists(Path.Combine(directory, "fastcomp", "bin", Executable("clang")));

        pinned = Setting("CS2X_EMSCRIPTEN_FASTCOMP");
        if (pinned != null)
        {
            // The directory itself, or the emsdk it is in.
            foreach (string candidate in new[] { pinned, Path.Combine(pinned, "fastcomp") })
            {
                if (IsFastcomp(candidate)) return Path.GetFullPath(candidate);
            }
            return null;
        }

        // An Emscripten 1.x on PATH (<directory>/emscripten), then the emsdks.
        var candidates = new List<string>();
        foreach (string directory in PathDirectories())
        {
            if (File.Exists(Path.Combine(directory, "emcc.py")) && Path.GetDirectoryName(directory.TrimEnd('\\', '/')) is string above) candidates.Add(above);
        }
        candidates.AddRange(Emsdks().Select(each => Path.Combine(each, "fastcomp")));
        foreach (string candidate in candidates)
        {
            if (IsFastcomp(candidate)) return Path.GetFullPath(candidate);
        }
        return null;
    }

    /// <summary>The version an Emscripten directory says it is (emscripten-version.txt), or no match.</summary>
    private static Match EmscriptenVersion(string directory)
    {
        string file = Path.Combine(directory, "emscripten-version.txt");
        return Regex.Match(File.Exists(file) ? File.ReadAllText(file) : "", @"(\d+)\.(\d+)\.(\d+)");
    }

    /// <summary>
    /// The emsdks of this machine that can be known without searching it: the one EMSDK names,
    /// those on PATH, and those that stand next to one of them (E:\SDK\WASM\emsdk and
    /// E:\SDK\asm.js\emsdk, or emsdk and emsdk-fastcomp in one directory). One emsdk has one
    /// active Emscripten, so two Emscriptens are two emsdks, and only one of them is on PATH.
    /// </summary>
    private static IReadOnlyList<string> Emsdks()
    {
        static bool IsEmsdk(string directory) => File.Exists(Path.Combine(directory, "emsdk.py"));

        var emsdks = new List<string>();
        if (Setting("EMSDK") is string variable && IsEmsdk(variable)) emsdks.Add(variable);
        emsdks.AddRange(PathDirectories().Where(IsEmsdk));
        foreach (string emsdk in emsdks.ToList())
        {
            try
            {
                string? parent = Path.GetDirectoryName(Path.GetFullPath(emsdk).TrimEnd('\\', '/'));
                string? above = parent == null ? null : Path.GetDirectoryName(parent);
                if (parent != null) emsdks.AddRange(Directory.GetDirectories(parent).OrderBy(path => path, StringComparer.OrdinalIgnoreCase).Where(IsEmsdk));
                if (above != null)
                {
                    emsdks.AddRange(Directory.GetDirectories(above).OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                        .Select(path => Path.Combine(path, Path.GetFileName(Path.GetFullPath(emsdk).TrimEnd('\\', '/')))).Where(IsEmsdk));
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
            }
        }
        return emsdks.Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static CToolchain? FindFastcomp(List<string> notes)
    {
        const string how = "Set CS2X_EMSCRIPTEN_FASTCOMP to the directory of an Emscripten 1.x with the fastcomp backend (the one with 'emscripten' and 'fastcomp' in it, " +
            "or the emsdk that has it: 'emsdk install 1.40.1-fastcomp' in an emsdk of 2020 or early 2021 makes one). A current Emscripten cannot write asm.js.";
        string? root = FindFastcompDirectory(out string? pinned);
        if (root == null)
        {
            notes.Add(pinned != null
                ? $"emcc-fastcomp: CS2X_EMSCRIPTEN_FASTCOMP is '{pinned}', which has no emscripten/emcc.py and fastcomp/bin/clang. " + how
                : "emcc-fastcomp: not found in the emsdk the environment names or in one next to it. " + how);
            return null;
        }

        string script = Path.Combine(root, "emscripten", "emcc.py");
        string? emsdk = Path.GetDirectoryName(root);
        if (emsdk != null && !File.Exists(Path.Combine(emsdk, "emsdk.py"))) emsdk = null;

        Match number = EmscriptenVersion(Path.Combine(root, "emscripten"));
        if (!number.Success || number.Groups[1].Value != "1")
        {
            notes.Add($"emcc-fastcomp: '{root}' is Emscripten {(number.Success ? number.Value : "of an unknown version")}; asm.js needs Emscripten 1.x. " + how);
            return null;
        }

        // The Python of its own emsdk (3.7 with those versions), or a Python 2.7: Emscripten 1.x runs on either, and not on a Python of today.
        string? python = EmsdkPython(emsdk);
        if (python == null)
        {
            python = FindPython2(out string pythonNote);
            if (python == null)
            {
                notes.Add("emcc-fastcomp: Emscripten 1.x needs the Python of its emsdk or a Python 2.7. " + pythonNote);
                return null;
            }
        }
        string? node = Setting("CS2X_NODE") is string pinnedNode && File.Exists(pinnedNode) ? pinnedNode : EmsdkNode(emsdk) ?? FindNode();
        if (node == null)
        {
            notes.Add("emcc-fastcomp: Emscripten 1.x needs node.js for its own work (its emsdk has one; otherwise set CS2X_NODE to its executable).");
            return null;
        }

        // The configuration "emsdk activate" would write, written here for this one Emscripten, with nothing relative to anything.
        static string Quoted(string path) => "'" + Path.GetFullPath(path).Replace('\\', '/') + "'";
        string cache = CacheDirectory(CacheName("emscripten-fastcomp", number.Value, root));
        string optimizer = Path.Combine(root, "bin", Executable("optimizer"));
        string config = string.Join("\n", new[]
        {
            "# Written by CS2X (CToolchainLocator.FindFastcomp) for the Emscripten in " + root.Replace('\\', '/'),
            "LLVM_ROOT = " + Quoted(Path.Combine(root, "fastcomp", "bin")),
            "BINARYEN_ROOT = " + Quoted(root),
            "NODE_JS = " + Quoted(node),
            "COMPILER_ENGINE = NODE_JS",
            "JS_ENGINES = [NODE_JS]"
        }.Concat(File.Exists(optimizer) ? new[] { "EMSCRIPTEN_NATIVE_OPTIMIZER = " + Quoted(optimizer) } : Array.Empty<string>())) + "\n";
        string configFile = Path.Combine(cache, "config");
        try
        {
            Directory.CreateDirectory(cache);
            if (!File.Exists(configFile) || File.ReadAllText(configFile) != config)
            {
                // Written beside and moved into place, so that another cs2x never reads half of it.
                string temporary = configFile + "." + Guid.NewGuid().ToString("N");
                File.WriteAllText(temporary, config, new System.Text.UTF8Encoding(false));
                File.Move(temporary, configFile, overwrite: true);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            notes.Add($"emcc-fastcomp: the cache directory '{cache}' cannot be written ({exception.Message}); set CS2X_CACHE to a directory that can.");
            return null;
        }

        Dictionary<string, string> environment = EmscriptenEnvironment(python, configFile, Path.Combine(cache, "cache"));
        ProcessResult banner = ProcessRunner.Run(python, new[] { script, "--version" }, null, environment, TimeSpan.FromMinutes(5));
        string? version = banner.Output.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.StartsWith("emcc", StringComparison.Ordinal) && Regex.IsMatch(line, @"\b1\.\d+\.\d+\b"));
        if (version == null)
        {
            notes.Add($"emcc-fastcomp: '{script}' did not run with '{python}': {banner.Output.Trim()}");
            return null;
        }

        // node.js is for the build alone (the configuration above): nothing here runs the program.
        return new CToolchain(CCompilerKind.Clang, python, version, environment)
        {
            HostedName = FastcompName,
            Hosted = HostedCode.AsmJs,
            Triple = "asmjs-unknown-emscripten",
            CompilerArguments = new[] { script },
            Tools = new HostedTools { Root = root, RunNote = AsmJsRunNote }
        };
    }

    // ---- Native Client ----------------------------------------------------------------------------

    /// <summary>The pepper_NN directory of a Native Client SDK and its version, or null.</summary>
    private static string? FindNativeClientSdk(string compiler, List<string> notes, out int version)
    {
        version = 0;
        string? pinned = Setting("CS2X_NACL_SDK");
        string? root = pinned ?? Setting("NACL_SDK_ROOT");
        if (root == null)
        {
            notes.Add($"{compiler}: the Native Client SDK was not found (set CS2X_NACL_SDK, or NACL_SDK_ROOT, to its pepper_NN directory).");
            return null;
        }
        if (!Directory.Exists(Path.Combine(root, "toolchain")) || !Directory.Exists(Path.Combine(root, "tools")))
        {
            notes.Add($"{compiler}: '{root}' is not the pepper_NN directory of a Native Client SDK (it has no 'toolchain' and 'tools').");
            return null;
        }

        // The SDK says which Pepper it is in its README ("Version: 37"); the directory name says it too.
        string readme = Path.Combine(root, "README");
        Match match = File.Exists(readme) ? Regex.Match(File.ReadAllText(readme), @"^Version:\s*(\d+)", RegexOptions.Multiline) : Match.Empty;
        if (!match.Success) match = Regex.Match(Path.GetFileName(root.TrimEnd('\\', '/')), @"^pepper_(\d+)$");
        if (match.Success) version = int.Parse(match.Groups[1].Value);
        return Path.GetFullPath(root);
    }

    /// <summary>"win", "linux" or "mac": how the SDK names the system its tools run on.</summary>
    private static string SdkHost => IsWindows ? "win" : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "mac" : "linux";

    /// <summary>The loader of the SDK with the runtime it needs, for the architecture of this machine; empty when it cannot run a program here.</summary>
    private static IReadOnlyList<string> LoaderRunCommand(string sdk, CpuArchitecture? programArchitecture, out string note)
    {
        note = "";
        string? name = RuntimeInformation.OSArchitecture switch
        {
            Architecture.X64 => "x86_64",
            Architecture.X86 => "x86_32",
            Architecture.Arm or Architecture.Arm64 => "arm",
            _ => null
        };
        CpuArchitecture? machine = RuntimeInformation.OSArchitecture switch
        {
            Architecture.X64 => CpuArchitecture.X64,
            Architecture.X86 => CpuArchitecture.X86,
            _ => null
        };
        if (name == null || (programArchitecture != null && programArchitecture != machine))
        {
            // The loader runs machine code of the processor it runs on itself, and nothing else.
            note = "The Native Client loader starts only programs made for the processor of this machine.";
            return Array.Empty<string>();
        }
        string loader = Path.Combine(sdk, "tools", Executable("sel_ldr_" + name));
        string runtime = Path.Combine(sdk, "tools", "irt_core_" + name + ".nexe");
        if (!File.Exists(loader) || !File.Exists(runtime))
        {
            note = $"The SDK has no loader for this machine ({loader}).";
            return Array.Empty<string>();
        }

        // -q: no banner; -l: what the loader has to say about itself goes nowhere, so that standard error is the
        // program's alone; -B: the runtime that gives the program its system calls.
        return new[] { loader, "-q", "-l", IsWindows ? "NUL" : "/dev/null", "-B", runtime, "--" };
    }

    private static CToolchain? FindNativeClient(HostedPlatform platform, List<string> notes)
    {
        string? sdk = FindNativeClientSdk(NativeClientName, notes, out int sdkVersion);
        if (sdk == null) return null;

        bool x86 = platform.Architecture == CpuArchitecture.X86;
        string prefix = x86 ? "i686-nacl-" : "x86_64-nacl-";
        string bin = Path.Combine(sdk, "toolchain", SdkHost + "_x86_newlib", "bin");
        string gcc = Path.Combine(bin, Executable(prefix + "gcc"));
        if (!File.Exists(gcc))
        {
            notes.Add($"nacl-gcc: the SDK in '{sdk}' has no {gcc}.");
            return null;
        }

        // The tools are Cygwin programs on Windows: without this they warn about every path with a drive letter.
        Dictionary<string, string> environment = WithPathPrefix(gcc);
        if (IsWindows) environment["CYGWIN"] = "nodosfilewarning";

        string? version = VersionLine(gcc, environment, "--version");
        if (version == null)
        {
            notes.Add($"nacl-gcc: '{gcc}' exists but did not run.");
            return null;
        }

        IReadOnlyList<string> run = LoaderRunCommand(sdk, platform.Architecture, out string runNote);
        if (runNote.Length > 0) notes.Add("nacl-gcc: " + runNote);
        return new CToolchain(CCompilerKind.Gcc, gcc, version, environment)
        {
            HostedName = NativeClientName,
            Hosted = HostedCode.NativeClient,
            Architecture = platform.Architecture ?? CpuArchitecture.X64,
            Triple = x86 ? "i686-nacl" : "x86_64-nacl",
            ForwardSlashes = IsWindows,
            Tools = new HostedTools
            {
                Root = sdk,
                Version = sdkVersion,
                RunCommand = run,
                RunNote = runNote,
                IncludeDirectory = Path.Combine(sdk, "include"),
                LibraryDirectory = Path.Combine(sdk, "lib", x86 ? "newlib_x86_32" : "newlib_x86_64", "Release"),
                CxxLinker = new[] { Path.Combine(bin, Executable(prefix + "g++")) }
            }
        };
    }

    private static CToolchain? FindPortableNativeClient(List<string> notes)
    {
        string? sdk = FindNativeClientSdk(PortableNativeClientName, notes, out int sdkVersion);
        if (sdk == null) return null;

        string bin = Path.Combine(sdk, "toolchain", SdkHost + "_pnacl", "bin");
        string loader = Path.Combine(bin, "pydir", "loader.py");
        if (!File.Exists(loader))
        {
            notes.Add($"pnacl-clang: the SDK in '{sdk}' has no PNaCl toolchain ({loader}).");
            return null;
        }
        string? python = FindPython2(out string pythonNote);
        if (python == null)
        {
            notes.Add("pnacl-clang: the PNaCl tools of the SDK are Python 2 scripts. " + pythonNote);
            return null;
        }

        // What the SDK's own pnacl-clang.bat runs: python -OO pydir/loader.py <tool> <arguments>.
        string[] Driver(string tool) => new[] { "-OO", loader, tool };
        // Python is told not to leave compiled scripts (.pyo) next to the drivers: nothing is written into the SDK.
        var environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["PYTHONDONTWRITEBYTECODE"] = "1" };
        if (IsWindows) environment["CYGWIN"] = "nodosfilewarning";

        ProcessResult banner = ProcessRunner.Run(python, Driver("pnacl-clang").Append("--version").ToList(), null, environment, TimeSpan.FromMinutes(1));
        string? version = banner.Output.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.StartsWith("clang version", StringComparison.Ordinal));
        if (version == null)
        {
            notes.Add($"pnacl-clang: '{loader}' did not run with '{python}': {banner.Output.Trim()}");
            return null;
        }

        string? translateTo = RuntimeInformation.OSArchitecture switch
        {
            Architecture.X64 => "x86-64",
            Architecture.X86 => "i686",
            Architecture.Arm or Architecture.Arm64 => "arm",
            _ => null
        };
        IReadOnlyList<string> run = LoaderRunCommand(sdk, null, out string runNote);
        if (runNote.Length > 0) notes.Add("pnacl-clang: " + runNote);
        return new CToolchain(CCompilerKind.Clang, python, version, environment)
        {
            HostedName = PortableNativeClientName,
            Hosted = HostedCode.PortableNativeClient,
            Triple = "le32-unknown-nacl",
            CompilerArguments = Driver("pnacl-clang"),
            Tools = new HostedTools
            {
                Root = sdk,
                Version = sdkVersion,
                RunCommand = translateTo == null ? Array.Empty<string>() : run,
                RunNote = runNote,
                Finalize = new[] { python }.Concat(Driver("pnacl-finalize")).ToList(),
                Translate = new[] { python }.Concat(Driver("pnacl-translate")).ToList(),
                TranslateArchitecture = translateTo ?? "",
                IncludeDirectory = Path.Combine(sdk, "include"),
                LibraryDirectory = Path.Combine(sdk, "lib", "pnacl", "Release"),
                CxxLinker = new[] { python }.Concat(Driver("pnacl-clang++")).ToList()
            }
        };
    }
}
