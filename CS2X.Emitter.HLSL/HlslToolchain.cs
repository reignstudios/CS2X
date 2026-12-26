using System.Runtime.Versioning;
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
}

/// <summary>
/// The compilers of HLSL on this machine, and how each is found. Nothing is installed, copied
/// or changed: a compiler is run where it is.
///
///   fxc      HLSL 2.0 to 5.1, and the vertex shaders of HLSL 1.x. The Windows SDK has it:
///            CS2X_FXC (the file or its folder), else PATH, else the newest
///            "Windows Kits\10\bin\&lt;version&gt;\x64".
///   dxc      HLSL 6.0. The Windows SDK has it as well: CS2X_DXC, else PATH, else next to fxc.
///   fxc /LD  The pixel shaders of HLSL 1.1 to 1.4. Only the fxc of the DirectX SDK of June
///            2010 still compiles them, with its option /LD: CS2X_DXSDK (the folder of that
///            SDK), else DXSDK_DIR, which its installer sets, else
///            "Microsoft DirectX SDK (June 2010)" under Program Files (x86).
/// </summary>
public static class HlslToolchain
{
    public const string FxcVariable = "CS2X_FXC";
    public const string DxcVariable = "CS2X_DXC";
    public const string LegacySdkVariable = "CS2X_DXSDK";

    /// <summary>The fxc of the Windows SDK, or null.</summary>
    public static string? FindFxc() => Find(FxcVariable, "fxc.exe");

    /// <summary>The dxc of the Windows SDK, or null.</summary>
    public static string? FindDxc() => Find(DxcVariable, "dxc.exe");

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

    private static string? Find(string variable, string fileName)
    {
        if (Setting(variable) is string named)
        {
            if (File.Exists(named)) return Path.GetFullPath(named);
            string inFolder = Path.Combine(named, fileName);
            return File.Exists(inFolder) ? Path.GetFullPath(inFolder) : null;
        }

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
                    if (File.Exists(file)) return file;
                }
            }
        }
        return null;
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

    /// <summary>The compiler that compiles a profile for this choice, or null when the machine has none.</summary>
    public static string? CompilerFor(string profile, HlslCompilerChoice choice = HlslCompilerChoice.Auto)
    {
        if (IsLegacyPixelProfile(profile)) return FindLegacyFxc();
        bool dxc = choice == HlslCompilerChoice.Dxc || (choice == HlslCompilerChoice.Auto && IsDxcProfile(profile));
        return dxc ? FindDxc() : FindFxc();
    }

    private static bool IsDxcProfile(string profile)
    {
        // vs_6_0: the digit after the first underscore.
        int at = profile.IndexOf('_');
        return at >= 0 && at + 1 < profile.Length && profile[at + 1] >= '6';
    }

    /// <summary>Why a choice of compiler cannot compile a version of HLSL, or null when it can.</summary>
    public static string? CannotCompile(HlslVersion version, HlslCompilerChoice choice)
    {
        if (choice == HlslCompilerChoice.Dxc && !version.UsesDxc)
        {
            return $"dxc does not compile HLSL {version.Name}: it compiles HLSL 6.0, and fxc compiles every version before it. Give --compiler fxc, or --arch hlsl-6.0.";
        }
        if (choice == HlslCompilerChoice.Fxc && version.UsesDxc)
        {
            return $"fxc does not compile HLSL {version.Name}: it compiles HLSL 1.1 to 5.1, and dxc compiles HLSL 6.0. Give --compiler dxc, or a version up to --arch hlsl-5.1.";
        }
        return null;
    }

    /// <summary>What to do about a compiler that was not found, for the profile it was wanted for.</summary>
    public static string MissingMessage(string profile, HlslCompilerChoice choice = HlslCompilerChoice.Auto)
    {
        if (IsLegacyPixelProfile(profile))
        {
            return $"No compiler for {profile} was found: the pixel shaders of HLSL 1.1 to 1.4 are compiled by the fxc of the DirectX SDK of June 2010 (fxc /LD), " +
                $"the last compiler that has them. Install that SDK (its installer sets DXSDK_DIR), or set {LegacySdkVariable} to its folder.";
        }
        bool dxc = choice == HlslCompilerChoice.Dxc || (choice == HlslCompilerChoice.Auto && IsDxcProfile(profile));
        return dxc
            ? $"dxc was not found: it compiles HLSL 6.0 and is part of the Windows SDK. Install the Windows SDK, put dxc on PATH, or set {DxcVariable} to dxc.exe or its folder."
            : $"fxc was not found: it compiles HLSL up to 5.1 and is part of the Windows SDK. Install the Windows SDK, put fxc on PATH, or set {FxcVariable} to fxc.exe or its folder.";
    }

    /// <summary>The command line that compiles a stage with a compiler.</summary>
    public static IReadOnlyList<string> Arguments(string compiler, HlslStageBuild stage)
    {
        bool dxc = Path.GetFileNameWithoutExtension(compiler).Equals("dxc", StringComparison.OrdinalIgnoreCase);
        var arguments = new List<string>();
        if (dxc)
        {
            arguments.AddRange(new[] { "-nologo", "-T", stage.Profile, "-E", stage.EntryPoint });
            if (stage.Debug) arguments.AddRange(new[] { "-Od", "-Zi", "-Qembed_debug" });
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
