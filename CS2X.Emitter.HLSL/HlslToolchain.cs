using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using CS2X.Core.Targets;
using CS2X.Shaders;
using Microsoft.Win32;

namespace CS2X.Emitter.HLSL;

/// <summary>One stage of a shader that a compiler is asked to compile.</summary>
public sealed class HlslStageBuild
{
    public HlslStageBuild(string sourceFile, string profile, string entryPoint, string outputFile)
    {
        SourceFile = sourceFile;
        Profile = profile;
        EntryPoint = entryPoint;
        OutputFile = outputFile;
    }

    public string SourceFile { get; }
    public string Profile { get; }
    public string EntryPoint { get; }
    public string OutputFile { get; }

    /// <summary>Where the compiler writes the listing of the compiled stage (what it reads, where each constant lies), or null for none.</summary>
    public string? ListingFile { get; set; }

    public bool Debug { get; set; }

    /// <summary>
    /// For Vulkan: the binding of everything the shader binds, which makes dxc write the stage
    /// as SPIR-V. Null for Direct3D.
    /// </summary>
    public HlslVulkanBindings? Vulkan { get; set; }
}

/// <summary>
/// What dxc is told when it compiles a stage for Vulkan: the descriptor set and the binding of
/// each register of the shader, and of the buffer of its loose constants ("$Globals"). The
/// HLSL names registers, as for Direct3D, where b2, t2 and s2 are three things; Vulkan has one
/// number for one thing, so nothing is left to dxc, which would give all three the binding 2.
/// The numbers are those of the metadata (<see cref="ShaderConstantBuffer.Binding"/>).
/// </summary>
public sealed class HlslVulkanBindings
{
    private HlslVulkanBindings(IReadOnlyList<(string Register, int Set, int Binding)> registers, (int Set, int Binding)? globals, int minor)
    {
        Registers = registers;
        Globals = globals;
        Minor = minor;
    }

    /// <summary>The minor version of the Vulkan the shader is for ("cs2x --target vulkan-1.2": 2).</summary>
    public int Minor { get; }

    /// <summary>
    /// The newest Vulkan dxc knows by name ("-fspv-target-env=vulkan1.3"). A shader for a later
    /// one is not built from HLSL (<see cref="HlslCompiler.GraphicsApis"/> has it as a version
    /// that is not built): it is never written for this one in its place.
    /// </summary>
    public const int NewestEnvironmentOfDxc = 3;

    /// <summary>
    /// What dxc is told the SPIR-V is for: "vulkan1.2". Null for Vulkan 1.0, which is what dxc
    /// writes for without the option. The version of Vulkan decides the version of SPIR-V:
    /// 1.0 for Vulkan 1.0, 1.3 for 1.1, 1.5 for 1.2, 1.6 for 1.3 and later.
    /// </summary>
    public string? Environment => Minor <= 0 ? null
        : Minor <= NewestEnvironmentOfDxc ? "vulkan1." + Number(Minor)
        : throw new InvalidOperationException($"dxc writes SPIR-V for no Vulkan after 1.{NewestEnvironmentOfDxc}, and the shader is for Vulkan 1.{Minor}.");

    /// <summary>Each register of the shader ("b1", "t0", "s0") with its descriptor set and its binding.</summary>
    public IReadOnlyList<(string Register, int Set, int Binding)> Registers { get; }

    /// <summary>The descriptor set and the binding of the buffer of the loose constants, or null for a shader without any.</summary>
    public (int Set, int Binding)? Globals { get; }

    /// <summary>The bindings the metadata of a shader for Vulkan has.</summary>
    public static HlslVulkanBindings Of(in ShaderMetadataDesc metadata)
    {
        var registers = new List<(string, int, int)>();
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers ?? Array.Empty<ShaderConstantBuffer>()) registers.Add((Register('b', buffer.Slot), buffer.Set, buffer.Binding));
        // What a shader writes has a u register, and what it reads a t register.
        foreach (ShaderTextureInfo texture in metadata.Textures ?? Array.Empty<ShaderTextureInfo>()) registers.Add((Register(texture.Access == ShaderAccess.Read ? 't' : 'u', texture.Slot), texture.Set, texture.Binding));
        foreach (ShaderSamplerInfo sampler in metadata.Samplers ?? Array.Empty<ShaderSamplerInfo>()) registers.Add((Register('s', sampler.Slot), sampler.Set, sampler.Binding));
        foreach (ShaderBufferInfo buffer in metadata.Buffers ?? Array.Empty<ShaderBufferInfo>()) registers.Add((Register(buffer.Access == ShaderAccess.Read ? 't' : 'u', buffer.Slot), buffer.Set, buffer.Binding));
        foreach (ShaderAccelerationStructureInfo scene in metadata.AccelerationStructures ?? Array.Empty<ShaderAccelerationStructureInfo>()) registers.Add((Register('t', scene.Slot), scene.Set, scene.Binding));
        return new HlslVulkanBindings(registers, metadata.ConstantsBinding >= 0 ? (metadata.ConstantsSet, metadata.ConstantsBinding) : null, metadata.ApiMinor);
    }

    private static string Register(char kind, int slot) => kind + slot.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// The options of dxc: SPIR-V, the buffers in the layout every device of Vulkan takes
    /// (std140, which <see cref="HlslLayout"/> computes the metadata with; the layout dxc has
    /// by itself and the one of Direct3D each need a device that says it has it), and every
    /// binding.
    /// </summary>
    public IEnumerable<string> Arguments()
    {
        yield return "-spirv";
        if (Environment is string environment) yield return "-fspv-target-env=" + environment;
        yield return "-fvk-use-gl-layout";
        if (Globals is (int set, int binding))
        {
            yield return "-fvk-bind-globals";
            yield return Number(binding);
            yield return Number(set);
        }
        foreach ((string register, int registerSet, int registerBinding) in Registers)
        {
            // The register, its space (the HLSL names none, which is 0), the binding and the set.
            yield return "-fvk-bind-register";
            yield return register;
            yield return "0";
            yield return Number(registerBinding);
            yield return Number(registerSet);
        }
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}

/// <summary>
/// The compilers of HLSL on this machine, and how each is found. Nothing is installed, copied
/// or changed: a compiler is run where it is.
///
///   fxc      HLSL 2.0 to 5.1, and the vertex shaders of HLSL 1.x. The Windows SDK has it:
///            CS2X_FXC (the file or its folder), else PATH, else the newest
///            "Windows Kits\10\bin\&lt;version&gt;\x64".
///   dxc      HLSL 6.0. The Windows SDK has it as well: CS2X_DXC, else PATH, else next to fxc.
///            For Vulkan it has to be a dxc that writes SPIR-V, which the one of the Windows SDK
///            does not and the one of the Vulkan SDK does: CS2X_DXC, else the Vulkan SDK
///            (VULKAN_SDK, which its installer sets), else PATH.
///            Where the machine has no fxc of a Windows SDK, the fxc of the DirectX SDK of
///            June 2010 compiles what it can in its place: HLSL up to 5.0 (FxcFor).
///   fxc /LD  The pixel shaders of HLSL 1.1 to 1.4. Only the fxc of the DirectX SDK of June
///            2010 still compiles them, with its option /LD: CS2X_DXSDK (the folder of that
///            SDK), else DXSDK_DIR, which its installer sets, else
///            "Microsoft DirectX SDK (June 2010)" under Program Files (x86).
///
/// A compiler may be named with its version ("--compiler fxc-10.0.22621", "dxc-1.9";
/// <see cref="CompilerVersion"/>), as a C compiler may: the version is the one of the file of
/// the compiler, the newest compiler of this machine that has it compiles, and no other does
/// (<see cref="CompilerFor(string, HlslCompilerChoice, ShaderApi, CompilerVersion?, out string?)"/>).
/// The fxc of the DirectX SDK of June 2010 has no name of its own: it is named by its version,
/// which is 9.29 ("--compiler fxc-9.29").
/// </summary>
public static class HlslToolchain
{
    public const string FxcVariable = "CS2X_FXC";
    public const string DxcVariable = "CS2X_DXC";
    public const string LegacySdkVariable = "CS2X_DXSDK";

    /// <summary>The fxc of the Windows SDK, or null.</summary>
    public static string? FindFxc() => Find(FxcVariable, "fxc.exe");

    /// <summary>The variable the installer of the Vulkan SDK sets to the folder of that SDK.</summary>
    public const string VulkanSdkVariable = "VULKAN_SDK";

    /// <summary>The dxc of the Windows SDK, or null.</summary>
    public static string? FindDxc() => Find(DxcVariable, "dxc.exe");

    /// <summary>
    /// The dxc that compiles for a graphics API, or null. For Direct3D the one of
    /// <see cref="FindDxc()"/>. For Vulkan a dxc that writes SPIR-V is needed, which the one of
    /// the Windows SDK does not: the one <see cref="DxcVariable"/> names, else the one of the
    /// Vulkan SDK, else the first one on PATH. The Windows SDK is not looked in.
    /// </summary>
    public static string? FindDxc(ShaderApi api)
    {
        if (api != ShaderApi.Vulkan) return FindDxc();
        string fileName = OperatingSystem.IsWindows() ? "dxc.exe" : "dxc";
        if (Setting(DxcVariable) != null) return Named(DxcVariable, fileName);
        foreach (string sdk in VulkanSdkFolders())
        {
            // The SDK has its programs in "Bin" on Windows and in "bin" everywhere else.
            foreach (string bin in new[] { "Bin", "bin" })
            {
                string file = Path.Combine(sdk, bin, fileName);
                if (File.Exists(file)) return file;
            }
        }
        return OnPath(fileName);
    }

    private static IEnumerable<string> VulkanSdkFolders()
    {
        if (Setting(VulkanSdkVariable) is string installed) yield return installed;

        // The installer sets VULKAN_SDK for the machine; a process started before it ran does not have it yet.
        string? machine = null;
        try
        {
            if (OperatingSystem.IsWindows()) machine = Environment.GetEnvironmentVariable(VulkanSdkVariable, EnvironmentVariableTarget.Machine);
        }
        catch (System.Security.SecurityException)
        {
        }
        if (!string.IsNullOrWhiteSpace(machine)) yield return machine!;
    }

    /// <summary>The fxc of the DirectX SDK of June 2010, or null.</summary>
    public static string? FindLegacyFxc()
    {
        foreach (string folder in LegacySdkFolders())
        {
            foreach (string architecture in new[] { "x64", "x86" })
            {
                string file = Path.Combine(folder, "Utilities", "bin", architecture, "fxc.exe");
                if (File.Exists(file)) return file;
            }
        }
        return null;
    }

    private static IEnumerable<string> LegacySdkFolders()
    {
        if (Setting(LegacySdkVariable) is string named)
        {
            // What is named is used or nothing is: a wrong name does not fall back to another SDK.
            yield return named;
            yield break;
        }
        if (Setting("DXSDK_DIR") is string installed) yield return installed;

        // The installer sets DXSDK_DIR for the machine; a process started before it ran does not have it yet.
        string? machine = null;
        try
        {
            if (OperatingSystem.IsWindows()) machine = Environment.GetEnvironmentVariable("DXSDK_DIR", EnvironmentVariableTarget.Machine);
        }
        catch (System.Security.SecurityException)
        {
        }
        if (!string.IsNullOrWhiteSpace(machine)) yield return machine!;

        string programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        if (programs.Length > 0) yield return Path.Combine(programs, "Microsoft DirectX SDK (June 2010)");
    }

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    /// <summary>What a variable names: the file, or the file of that name in the folder. Null when it is neither: a wrong name does not fall back to another compiler.</summary>
    private static string? Named(string variable, string fileName)
    {
        string named = Setting(variable)!;
        if (File.Exists(named)) return Path.GetFullPath(named);
        string inFolder = Path.Combine(named, fileName);
        return File.Exists(inFolder) ? Path.GetFullPath(inFolder) : null;
    }

    private static string? OnPath(string fileName)
    {
        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                string file = Path.Combine(folder.Trim().Trim('"'), fileName);
                if (File.Exists(file)) return file;
            }
            catch (ArgumentException)
            {
            }
        }
        return null;
    }

    private static string? Find(string variable, string fileName)
    {
        if (Setting(variable) != null) return Named(variable, fileName);
        if (OnPath(fileName) is string onPath) return onPath;
        return InKits(fileName).Select(each => each.File).FirstOrDefault();
    }

    /// <summary>The program of that name in every Windows SDK of this machine, the newest SDK first, each with the version of its SDK ("10.0.26100.0").</summary>
    private static IEnumerable<(string File, string Sdk)> InKits(string fileName)
    {
        foreach (string kit in WindowsKits())
        {
            string bin = Path.Combine(kit, "bin");
            if (!Directory.Exists(bin)) continue;
            var versions = new List<(Version Version, string Folder)>();
            foreach (string folder in Directory.GetDirectories(bin))
            {
                if (Version.TryParse(Path.GetFileName(folder), out Version? version)) versions.Add((version, folder));
            }
            foreach ((Version _, string folder) in versions.OrderByDescending(each => each.Version))
            {
                foreach (string architecture in new[] { "x64", "x86" })
                {
                    string file = Path.Combine(folder, architecture, fileName);
                    if (!File.Exists(file)) continue;
                    yield return (file, Path.GetFileName(folder));
                    break;
                }
            }
        }
    }

    // ---------------------------------------------------------------------------------------------
    // A compiler of one version
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A compiler of HLSL of this machine: its file, the numbers of its version (none where
    /// neither the file nor the compiler says one) and where it was found, for a message.
    /// </summary>
    public sealed record Installed(string File, IReadOnlyList<int> Version, string Origin)
    {
        /// <summary>True for an fxc of a DirectX SDK (9.29: the one of June 2010), which is before every fxc of a Windows SDK (10.0).</summary>
        public bool IsOfDirectXSdk => Version.Count > 0 && Version[0] < 10;

        /// <summary>"10.0.26100.9457", or "of an unknown version".</summary>
        public string VersionText => Version.Count > 0 ? CompilerVersion.TextOf(Version) : "of an unknown version";
    }

    /// <summary>
    /// Every fxc of this machine a version can name: the one <see cref="FxcVariable"/> names
    /// and no other of a Windows SDK, else the one on PATH and the one of every Windows SDK;
    /// and the one of the DirectX SDK of June 2010.
    /// </summary>
    public static IReadOnlyList<Installed> InstalledFxc()
    {
        var found = new List<Installed>();
        if (Setting(FxcVariable) != null)
        {
            Add(found, Named(FxcVariable, "fxc.exe"), "the variable " + FxcVariable + " names it");
        }
        else
        {
            Add(found, OnPath("fxc.exe"), "on PATH");
            foreach ((string file, string sdk) in InKits("fxc.exe")) Add(found, file, "of the Windows SDK " + sdk);
        }
        Add(found, FindLegacyFxc(), "of the DirectX SDK of June 2010");
        return found;
    }

    /// <summary>
    /// Every dxc of this machine a version can name for a graphics API: the places
    /// <see cref="FindDxc(ShaderApi)"/> looks in, and for Direct3D every Windows SDK.
    /// </summary>
    public static IReadOnlyList<Installed> InstalledDxc(ShaderApi api = ShaderApi.Direct3D)
    {
        var found = new List<Installed>();
        string fileName = OperatingSystem.IsWindows() ? "dxc.exe" : "dxc";
        if (Setting(DxcVariable) != null)
        {
            Add(found, Named(DxcVariable, fileName), "the variable " + DxcVariable + " names it");
            return found;
        }
        if (api == ShaderApi.Vulkan)
        {
            foreach (string sdk in VulkanSdkFolders())
            {
                foreach (string bin in new[] { "Bin", "bin" }) Add(found, Path.Combine(sdk, bin, fileName), "of the Vulkan SDK");
            }
            Add(found, OnPath(fileName), "on PATH");
            return found;
        }
        Add(found, OnPath("dxc.exe"), "on PATH");
        foreach ((string file, string sdk) in InKits("dxc.exe")) Add(found, file, "of the Windows SDK " + sdk);
        return found;
    }

    private static void Add(List<Installed> found, string? file, string origin)
    {
        if (file == null || !File.Exists(file)) return;
        string full = Path.GetFullPath(file);
        if (found.Any(each => string.Equals(each.File, full, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))) return;
        found.Add(new Installed(full, VersionNumbersOf(full), origin));
    }

    private static readonly ConcurrentDictionary<string, IReadOnlyList<int>> VersionNumbers = new(StringComparer.Ordinal);

    /// <summary>
    /// The numbers of the version of a compiler: those its file has (a Windows program:
    /// "10.0.26100.9457", "1.9.2602.17"), else, for a dxc, the longest number it says when it
    /// is asked ("dxc --version": "libdxcompiler.so: 1.8 - 1.8.0.4775 (...)"). None where
    /// neither says one.
    /// </summary>
    public static IReadOnlyList<int> VersionNumbersOf(string compiler)
    {
        return VersionNumbers.GetOrAdd(compiler, static file =>
        {
            if (VersionOf(file) is string ofFile && Regex.Match(ofFile, @"^\s*(\d+(?:\.\d+)*)") is { Success: true } leading
                && CompilerVersion.PartsOf(leading.Groups[1].Value) is { } parts && parts.Any(part => part != 0))
            {
                return parts;
            }
            if (!Path.GetFileNameWithoutExtension(file).Equals("dxc", StringComparison.OrdinalIgnoreCase)) return Array.Empty<int>();
            try
            {
                ProcessResult said = ProcessRunner.Run(file, new[] { "--version" }, null, null, TimeSpan.FromSeconds(30));
                IReadOnlyList<int> longest = Array.Empty<int>();
                foreach (Match match in Regex.Matches(said.Output, @"\d+(?:\.\d+)+"))
                {
                    if (CompilerVersion.PartsOf(match.Value) is { } numbers && numbers.Count > longest.Count) longest = numbers;
                }
                return longest;
            }
            catch (Exception exception) when (exception is IOException or System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                return Array.Empty<int>();
            }
        });
    }

    /// <summary>
    /// The compiler that compiles a profile, as <see cref="CompilerFor(string, HlslCompilerChoice, ShaderApi)"/>
    /// finds it, or, where the compiler was named with a version, the newest compiler of this
    /// machine that has that version. Null when there is none, and then with
    /// <paramref name="problem"/> where a version was named: no compiler of the version, or
    /// one that does not compile the profile. No other compiler is used in its place.
    /// </summary>
    public static string? CompilerFor(string profile, HlslCompilerChoice choice, ShaderApi api, CompilerVersion? version, out string? problem)
    {
        problem = null;
        if (version == null || choice == HlslCompilerChoice.Auto) return CompilerFor(profile, choice, api);

        bool dxc = choice == HlslCompilerChoice.Dxc;
        string name = dxc ? "dxc" : "fxc";
        IReadOnlyList<Installed> all = dxc ? InstalledDxc(api) : InstalledFxc();
        Installed? named = all.Where(each => each.Version.Count > 0 && version.Matches(each.Version))
            .OrderByDescending(each => each.Version, Comparer<IReadOnlyList<int>>.Create(CompilerVersion.Compare)).FirstOrDefault();
        if (named == null)
        {
            bool vulkan = api == ShaderApi.Vulkan;
            problem = $"{name} {version} was not found (--compiler {name}-{version}), and no other compiler is used in its place. " + (all.Count == 0
                ? $"This machine has no {name}{(vulkan ? " that compiles for Vulkan" : "")}."
                : $"The versions of {name} on this machine{(vulkan ? " that compile for Vulkan" : "")} are: {string.Join("; ", all.Select(each => $"{each.VersionText} ({each.Origin}: {each.File})"))}.");

            // The number behind the name is the version of the compiler. Who wrote the version of the language there is told where that goes.
            if (HlslCompiler.Target.Standards.FirstOrDefault(each => each.Version == version.Text) is LanguageStandard language)
            {
                problem += $" The number behind {name} is the version of the compiler; the version of HLSL is {HlslCompiler.Target.OptionOf(language)}.";
            }
            return null;
        }

        // What the compiler of that version does not compile: it is the one that was named, so the build ends.
        if (!dxc && IsLegacyPixelProfile(profile) && !named.IsOfDirectXSdk)
        {
            problem = $"fxc {named.VersionText} (--compiler fxc-{version}) does not compile {profile}: the pixel shaders of HLSL 1.1 to 1.4 are compiled by the fxc of the DirectX SDK of June 2010 alone. " +
                "Give the version of that one (--compiler fxc-9.29), or --compiler fxc, which takes that one for them.";
            return null;
        }
        if (!dxc && named.IsOfDirectXSdk && IsAfterLegacyFxc(profile))
        {
            problem = $"fxc {named.VersionText} (--compiler fxc-{version}) does not compile {profile}: the fxc of the DirectX SDK of June 2010 compiles HLSL 1.1 to 5.0, and the fxc of a Windows SDK compiles HLSL 5.1. " +
                "Give --compiler fxc, or a version up to --arch hlsl-5.0.";
            return null;
        }
        return named.File;
    }

    private static IEnumerable<string> WindowsKits()
    {
        if (OperatingSystem.IsWindows() && KitsRoot() is string root) yield return root;
        string programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        if (programs.Length > 0) yield return Path.Combine(programs, "Windows Kits", "10");
    }

    [SupportedOSPlatform("windows")]
    private static string? KitsRoot()
    {
        try
        {
            foreach (string key in new[] { @"SOFTWARE\Microsoft\Windows Kits\Installed Roots", @"SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots" })
            {
                using RegistryKey? roots = Registry.LocalMachine.OpenSubKey(key);
                if (roots?.GetValue("KitsRoot10") is string root && root.Length > 0) return root;
            }
        }
        catch (Exception exception) when (exception is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
        }
        return null;
    }

    /// <summary>True when the profile is a pixel shader of HLSL 1.x, which only "fxc /LD" of the DirectX SDK of June 2010 compiles.</summary>
    public static bool IsLegacyPixelProfile(string profile) => profile.StartsWith("ps_1_", StringComparison.Ordinal);

    /// <summary>The compiler that compiles a profile for this choice and this graphics API, or null when the machine has none.</summary>
    public static string? CompilerFor(string profile, HlslCompilerChoice choice = HlslCompilerChoice.Auto, ShaderApi api = ShaderApi.Direct3D)
    {
        if (api == ShaderApi.Vulkan) return FindDxc(api);
        if (IsLegacyPixelProfile(profile)) return FindLegacyFxc();
        bool dxc = choice == HlslCompilerChoice.Dxc || (choice == HlslCompilerChoice.Auto && IsDxcProfile(profile));
        return dxc ? FindDxc() : FxcFor(profile, FindFxc(), FindLegacyFxc(), Setting(FxcVariable) != null);
    }

    /// <summary>
    /// The fxc that compiles a profile when none is named by its version: the latest fxc of
    /// the machine that compiles it (a decision of the owner). That is the one of a Windows
    /// SDK, and the one of the DirectX SDK of June 2010 for the pixel shaders of HLSL 1.x,
    /// which no later fxc has, and for every profile it compiles (up to HLSL 5.0) on a machine
    /// that has no fxc of a Windows SDK. Where <see cref="FxcVariable"/> names the fxc,
    /// nothing is taken in its place.
    /// </summary>
    public static string? FxcFor(string profile, string? ofWindowsSdk, string? ofJune2010, bool named)
    {
        if (IsLegacyPixelProfile(profile)) return ofJune2010;
        if (ofWindowsSdk != null || named) return ofWindowsSdk;
        return IsAfterLegacyFxc(profile) ? null : ofJune2010;
    }

    /// <summary>True when the profile is of HLSL 5.1, which came after the fxc of the DirectX SDK of June 2010: that one compiles HLSL 1.1 to 5.0.</summary>
    public static bool IsAfterLegacyFxc(string profile) => profile.EndsWith("_5_1", StringComparison.Ordinal);

    private static bool IsDxcProfile(string profile)
    {
        // vs_6_0: the digit after the first underscore.
        int at = profile.IndexOf('_');
        return at >= 0 && at + 1 < profile.Length && profile[at + 1] >= '6';
    }

    /// <summary>Why a choice of compiler cannot compile a version of HLSL for a graphics API, or null when it can.</summary>
    public static string? CannotCompile(HlslVersion version, HlslCompilerChoice choice, ShaderApi api = ShaderApi.Direct3D)
    {
        if (api == ShaderApi.OpenGL)
        {
            return "HLSL is not compiled for OpenGL: its shaders are for Direct3D, and for Vulkan as SPIR-V.";
        }
        if (api == ShaderApi.Vulkan)
        {
            // Only dxc writes SPIR-V, and it compiles HLSL 6.0 and later.
            if (choice == HlslCompilerChoice.Fxc) return "fxc does not compile for Vulkan: dxc does, which writes a shader of HLSL 6.0 or later as SPIR-V. Give --compiler dxc and --arch hlsl-6.0.";
            if (!version.UsesDxc) return $"HLSL {version.Name} is not compiled for Vulkan: dxc compiles for it, which writes a shader as SPIR-V, and dxc compiles HLSL 6.0 and later. Give --compiler dxc and --arch hlsl-6.0.";
        }
        if (choice == HlslCompilerChoice.Dxc && !version.UsesDxc)
        {
            return $"dxc does not compile HLSL {version.Name}: it compiles HLSL 6.0 and later, and fxc compiles every version before it. Give --compiler fxc, or --arch hlsl-6.0.";
        }
        if (choice == HlslCompilerChoice.Fxc && version.UsesDxc)
        {
            return $"fxc does not compile HLSL {version.Name}: it compiles HLSL 1.1 to 5.1, and dxc compiles HLSL 6.0 and later. Give --compiler dxc, or a version up to --arch hlsl-5.1.";
        }
        return null;
    }

    /// <summary>What to do about a compiler that was not found, for the profile and the graphics API it was wanted for.</summary>
    public static string MissingMessage(string profile, HlslCompilerChoice choice = HlslCompilerChoice.Auto, ShaderApi api = ShaderApi.Direct3D)
    {
        if (api == ShaderApi.Vulkan)
        {
            return $"A dxc that compiles for Vulkan was not found: it has to write SPIR-V, which the dxc of the Vulkan SDK does and the one of the Windows SDK does not. " +
                $"Install the Vulkan SDK (its installer sets {VulkanSdkVariable}), put its dxc on PATH, or set {DxcVariable} to that dxc or its folder.";
        }
        if (IsLegacyPixelProfile(profile))
        {
            return $"No compiler for {profile} was found: the pixel shaders of HLSL 1.1 to 1.4 are compiled by the fxc of the DirectX SDK of June 2010 (fxc /LD), " +
                $"the last compiler that has them. Install that SDK (its installer sets DXSDK_DIR), or set {LegacySdkVariable} to its folder.";
        }
        bool dxc = choice == HlslCompilerChoice.Dxc || (choice == HlslCompilerChoice.Auto && IsDxcProfile(profile));
        if (dxc) return $"dxc was not found: it compiles HLSL 6.0 and later and is part of the Windows SDK. Install the Windows SDK, put dxc on PATH, or set {DxcVariable} to dxc.exe or its folder.";

        // The fxc of June 2010 stands in for the one of a Windows SDK up to HLSL 5.0. Who has it alone is told why it is not used here.
        string older = FindLegacyFxc() == null ? ""
            : Setting(FxcVariable) != null ? $" The fxc of the DirectX SDK of June 2010 is on this machine, and it is not used in place of the fxc {FxcVariable} names."
            : IsAfterLegacyFxc(profile) ? $" The fxc of the DirectX SDK of June 2010 is on this machine, and it compiles HLSL up to 5.0 and not {profile}."
            : "";
        return $"fxc was not found: it compiles HLSL up to 5.1 and is part of the Windows SDK. Install the Windows SDK, put fxc on PATH, or set {FxcVariable} to fxc.exe or its folder." + older;
    }

    /// <summary>What a dxc that was built without SPIR-V says when it is asked for it.</summary>
    private const string NoSpirvWords = "SPIR-V CodeGen not available";

    /// <summary>
    /// What to do when the compiler that was found cannot write SPIR-V, or null when what it
    /// said is about something else: the dxc of the Windows SDK is such a compiler.
    /// </summary>
    public static string? CannotWriteSpirv(string compiler, string said)
    {
        if (!said.Contains(NoSpirvWords, StringComparison.OrdinalIgnoreCase)) return null;
        return $"The dxc that was found, {compiler}, does not compile for Vulkan: it was built without SPIR-V, as the dxc of the Windows SDK is. " +
            $"The dxc of the Vulkan SDK writes SPIR-V: install that SDK (its installer sets {VulkanSdkVariable}), or set {DxcVariable} to its dxc or its folder.";
    }

    /// <summary>The command line that compiles a stage with a compiler.</summary>
    public static IReadOnlyList<string> Arguments(string compiler, HlslStageBuild stage)
    {
        bool dxc = stage.Vulkan != null || Path.GetFileNameWithoutExtension(compiler).Equals("dxc", StringComparison.OrdinalIgnoreCase);
        var arguments = new List<string>();
        if (dxc)
        {
            arguments.AddRange(new[] { "-nologo", "-T", stage.Profile });
            if (stage.EntryPoint.Length > 0) arguments.AddRange(new[] { "-E", stage.EntryPoint });
            if (IsLibraryProfile(stage.Profile))
            {
                // A library has no entry point. For Direct3D dxc gives the buffer of the loose constants no register in a library by
                // itself, so it is told to: the first free one, which is b0, where the metadata has it. From HLSL 6.7 on a payload says
                // which stage reads and writes each of its fields; the C# says no such thing, so every stage does both, as before 6.7.
                if (stage.Vulkan == null) arguments.AddRange(new[] { "-auto-binding-space", "0" });
                if (LibraryVersion(stage.Profile) >= 607) arguments.Add("-disable-payload-qualifiers");
            }
            if (stage.Vulkan != null)
            {
                arguments.AddRange(stage.Vulkan.Arguments());

                // The debug information of SPIR-V is part of the module: there is nothing to embed.
                if (stage.Debug) arguments.AddRange(new[] { "-Od", "-Zi" });
            }
            else if (stage.Debug)
            {
                arguments.AddRange(new[] { "-Od", "-Zi", "-Qembed_debug" });
            }
            arguments.AddRange(new[] { "-Fo", Path.GetFullPath(stage.OutputFile) });
            if (stage.ListingFile != null) arguments.AddRange(new[] { "-Fc", Path.GetFullPath(stage.ListingFile) });
        }
        else
        {
            arguments.Add("/nologo");

            // The pixel shaders of HLSL 1.x: the compiler of June 2010 has them in its older library only.
            if (IsLegacyPixelProfile(stage.Profile)) arguments.Add("/LD");
            arguments.AddRange(new[] { "/T", stage.Profile, "/E", stage.EntryPoint });
            if (stage.Debug) arguments.AddRange(new[] { "/Od", "/Zi" });
            arguments.AddRange(new[] { "/Fo", Path.GetFullPath(stage.OutputFile) });
            if (stage.ListingFile != null) arguments.AddRange(new[] { "/Fc", Path.GetFullPath(stage.ListingFile) });
        }
        arguments.Add(Path.GetFullPath(stage.SourceFile));
        return arguments;
    }

    /// <summary>True for the profile of a library ("lib_6_3"), which is what a shader with the stages of ray tracing is compiled as.</summary>
    public static bool IsLibraryProfile(string profile) => profile.StartsWith("lib_", StringComparison.Ordinal);

    /// <summary>The version of HLSL in the profile of a library as one number: 603 for "lib_6_3".</summary>
    private static int LibraryVersion(string profile)
    {
        string[] parts = profile.Split('_');
        return parts.Length == 3 && int.TryParse(parts[1], out int major) && int.TryParse(parts[2], out int minor) ? (major * 100) + minor : 0;
    }

    /// <summary>Compiles one stage. The compiler is run in the folder of the source.</summary>
    public static ProcessResult Compile(string compiler, HlslStageBuild stage)
    {
        return ProcessRunner.Run(compiler, Arguments(compiler, stage), Path.GetDirectoryName(Path.GetFullPath(stage.SourceFile)), null, TimeSpan.FromMinutes(5));
    }

    /// <summary>The version a compiler names itself with, or null: "10.0.26100.0" from the folder of a Windows SDK, else what the file says.</summary>
    public static string? VersionOf(string compiler)
    {
        try
        {
            System.Diagnostics.FileVersionInfo info = System.Diagnostics.FileVersionInfo.GetVersionInfo(compiler);
            return string.IsNullOrWhiteSpace(info.ProductVersion) ? info.FileVersion : info.ProductVersion;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
