using System.Text;
using CS2X.Core.Targets;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A compiler of HLSL named with its version ("--compiler fxc-10.0.22621", "dxc-1.9", and
/// "fxc-9.29" for the fxc of the DirectX SDK of June 2010, which has no other name): the compiler
/// of that version compiles, and no other does in its place. What the words are is the same on
/// every machine; the builds are for a machine that has the compilers and are skipped elsewhere.
/// </summary>
public sealed class HlslCompilerVersionTests
{
    private static Target Hlsl => HlslCompiler.Target;

    [Fact]
    public void The_compilers_of_HLSL_take_a_version_behind_their_name()
    {
        Assert.True(Hlsl.CompilersHaveVersions);
        Assert.NotNull(Hlsl.CompilerVersionWords);

        Assert.True(Hlsl.TakesCompiler("fxc", out string compiler, out _, out CompilerVersion? version));
        Assert.Equal("fxc", compiler);
        Assert.Null(version);

        Assert.True(Hlsl.TakesCompiler("fxc-9.29", out compiler, out LanguageStandard? standard, out version));
        Assert.Equal("fxc", compiler);
        Assert.Null(standard);
        Assert.Equal("9.29", version!.Text);

        Assert.True(Hlsl.TakesCompiler("FXC-10.0.22621", out compiler, out _, out version));
        Assert.Equal("fxc", compiler);
        Assert.Equal(new[] { 10, 0, 22621 }, version!.Parts);

        Assert.True(Hlsl.TakesCompiler("dxc-1.9", out compiler, out _, out version));
        Assert.Equal("dxc", compiler);
        Assert.Equal(new[] { 1, 9 }, version!.Parts);

        foreach (string word in new[] { "fxc-", "fxc-2010x", "fxc-june-2010", "fxc-v10", "dxc-1..9", "fxc2010" })
        {
            Assert.False(Hlsl.TakesCompiler(word, out _, out _, out _), word);
            Assert.Null(BuildSelection.ResolveCompiler(Hlsl, word, namesAreOpen: false, out _, out version, out string? error));
            Assert.Contains("is not for target 'hlsl'", error);
        }

        Assert.Equal("fxc", BuildSelection.ResolveCompiler(Hlsl, "fxc-9.29", namesAreOpen: false, out _, out version, out string? none));
        Assert.Null(none);
        Assert.Equal(new[] { 9, 29 }, version!.Parts);

        // What the command line says about it.
        Assert.Contains("\nFor the target hlsl, --compiler fxc and dxc may each have the version of the compiler behind the name, in numbers (fxc-10.0.22621, dxc-1.9)", TestEnvironment.CommandLine("targets").Output);
        string help = string.Join(" ", TestEnvironment.CommandLine("--help").Output.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        Assert.Contains("fxc and dxc take a version the same way (the version of the file of the compiler: fxc-10.0.22621, dxc-1.9), and the fxc of the DirectX SDK of June 2010 is fxc-9.29.", help);

        // "cs2x toolchains" has every fxc and dxc a version can name, with the version it is named by.
        string[] toolchains = TestEnvironment.CommandLine("toolchains").Output.Split('\n').Select(line => line.TrimEnd('\r')).ToArray();
        int start = Array.FindIndex(toolchains, line => line.StartsWith("Compilers of HLSL by version (", StringComparison.Ordinal));
        var installed = HlslToolchain.InstalledFxc().Select(each => $"  fxc {each.VersionText}: {each.File}; ")
            .Concat(HlslToolchain.InstalledDxc().Select(each => $"  dxc {each.VersionText}: {each.File}; "))
            .Concat(HlslToolchain.InstalledDxc(ShaderApi.Vulkan).Select(each => $"  dxc {each.VersionText}: {each.File}; ")).ToArray();
        if (installed.Length == 0)
        {
            Assert.True(start < 0, "cs2x toolchains lists compilers of HLSL by version on a machine that has none.");
            return;
        }
        Assert.True(start >= 0, "cs2x toolchains has no list of the compilers of HLSL by version.");
        string[] listed = toolchains.Skip(start + 1).TakeWhile(line => line.StartsWith("  ", StringComparison.Ordinal)).ToArray();
        Assert.Equal(installed.Length, listed.Length);
        for (int index = 0; index < installed.Length; index++) Assert.StartsWith(installed[index], listed[index]);
    }

    [Fact]
    public void Plain_fxc_is_the_latest_fxc_that_compiles_the_profile()
    {
        const string windows = "windows-sdk-fxc", june2010 = "june-2010-fxc";
        foreach (HlslStandard standard in Hlsl.Standards.OfType<HlslStandard>())
        {
            var version = new HlslVersion(standard);
            if (version.UsesDxc) continue;
            foreach (string profile in new[] { version.VertexProfile, version.PixelProfile })
            {
                bool pixelOfOne = HlslToolchain.IsLegacyPixelProfile(profile);
                bool after = HlslToolchain.IsAfterLegacyFxc(profile);
                Assert.Equal(profile.StartsWith("ps_1_", StringComparison.Ordinal), pixelOfOne);
                Assert.Equal(standard.IsAtLeast(5, 1), after);

                // Both on the machine: the one of the Windows SDK, but for the pixel shaders of HLSL 1.x, which it does not have.
                Assert.Equal(pixelOfOne ? june2010 : windows, HlslToolchain.FxcFor(profile, windows, june2010, named: false));
                // The one of June 2010 alone: it compiles everything up to HLSL 5.0, and HLSL 5.1 has no compiler.
                Assert.Equal(after ? null : june2010, HlslToolchain.FxcFor(profile, null, june2010, named: false));
                // The one of a Windows SDK alone: everything but the pixel shaders of HLSL 1.x.
                Assert.Equal(pixelOfOne ? null : windows, HlslToolchain.FxcFor(profile, windows, null, named: false));
                Assert.Null(HlslToolchain.FxcFor(profile, null, null, named: false));
                // The variable names the fxc: where it names none, no other is taken in its place.
                Assert.Equal(pixelOfOne ? june2010 : null, HlslToolchain.FxcFor(profile, null, june2010, named: true));
                Assert.Equal(pixelOfOne ? june2010 : windows, HlslToolchain.FxcFor(profile, windows, june2010, named: true));
            }
        }

        // What this machine has is what the build takes.
        bool variable = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(HlslToolchain.FxcVariable));
        foreach (string profile in new[] { "vs_1_1", "ps_1_1", "ps_3_0", "vs_5_0", "ps_5_1" })
        {
            Assert.Equal(HlslToolchain.FxcFor(profile, HlslToolchain.FindFxc(), HlslToolchain.FindLegacyFxc(), variable), HlslToolchain.CompilerFor(profile, HlslCompilerChoice.Fxc));
        }
    }

    [Fact]
    public void A_version_names_the_newest_compiler_of_this_machine_that_has_it_and_no_other()
    {
        // Without a version the compiler is the one it was.
        Assert.Equal(HlslToolchain.CompilerFor("ps_5_0", HlslCompilerChoice.Fxc), HlslToolchain.CompilerFor("ps_5_0", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, null, out string? problem));
        Assert.Null(problem);

        // A version no compiler has: none, with the versions of the machine, and no other compiler.
        foreach ((HlslCompilerChoice choice, string name, string profile) in new[] { (HlslCompilerChoice.Fxc, "fxc", "ps_5_0"), (HlslCompilerChoice.Dxc, "dxc", "ps_6_0") })
        {
            Assert.Null(HlslToolchain.CompilerFor(profile, choice, ShaderApi.Direct3D, CompilerVersion.Parse("999.1"), out problem));
            Assert.Contains($"{name} 999.1 was not found (--compiler {name}-999.1), and no other compiler is used in its place.", problem);
            IReadOnlyList<HlslToolchain.Installed> all = choice == HlslCompilerChoice.Fxc ? HlslToolchain.InstalledFxc() : HlslToolchain.InstalledDxc();
            if (all.Count == 0) Assert.Contains($"This machine has no {name}.", problem);
            foreach (HlslToolchain.Installed each in all) Assert.Contains(each.File, problem);

            // Every compiler of the machine is named by its whole version, and by its first number the newest one that begins so.
            foreach (HlslToolchain.Installed each in all.Where(each => each.Version.Count > 0))
            {
                string compilerProfile = each.IsOfDirectXSdk ? "ps_3_0" : profile;
                string? whole = HlslToolchain.CompilerFor(compilerProfile, choice, ShaderApi.Direct3D, CompilerVersion.Parse(CompilerVersion.TextOf(each.Version)), out problem);
                Assert.True(whole != null, problem);
                Assert.Equal(each.Version, HlslToolchain.VersionNumbersOf(whole!));

                string? first = HlslToolchain.CompilerFor(compilerProfile, choice, ShaderApi.Direct3D, CompilerVersion.Parse(each.Version[0].ToString(System.Globalization.CultureInfo.InvariantCulture)), out problem);
                Assert.True(first != null, problem);
                IReadOnlyList<int> newest = all.Where(other => other.Version.Count > 0 && other.Version[0] == each.Version[0]).Select(other => other.Version)
                    .OrderByDescending(numbers => numbers, Comparer<IReadOnlyList<int>>.Create(CompilerVersion.Compare)).First();
                Assert.Equal(newest, HlslToolchain.VersionNumbersOf(first!));
            }
        }

        // The fxc of the DirectX SDK of June 2010 has no name of its own: the year of its SDK is a version no fxc has.
        Assert.Null(HlslToolchain.CompilerFor("vs_2_0", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, CompilerVersion.Parse("2010"), out problem));
        Assert.Contains("fxc 2010 was not found (--compiler fxc-2010), and no other compiler is used in its place.", problem);

        // It is fxc-9.29, its own version, whatever else the machine has.
        string? legacy = HlslToolchain.CompilerFor("vs_2_0", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, CompilerVersion.Parse("9.29"), out problem);
        if (HlslToolchain.FindLegacyFxc() == null)
        {
            Assert.Null(legacy);
            Assert.Contains("fxc 9.29 was not found (--compiler fxc-9.29), and no other compiler is used in its place.", problem);
            return;
        }
        Assert.Equal(Path.GetFullPath(HlslToolchain.FindLegacyFxc()!), legacy);
        Assert.Equal(new[] { 9, 29 }, HlslToolchain.VersionNumbersOf(legacy!).Take(2));

        // It compiles every stage up to HLSL 5.0, and not HLSL 5.1, which came after it.
        Assert.Equal(legacy, HlslToolchain.CompilerFor("ps_1_1", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, CompilerVersion.Parse("9.29"), out problem));
        Assert.Equal(legacy, HlslToolchain.CompilerFor("ps_5_0", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, CompilerVersion.Parse("9"), out problem));
        Assert.Null(HlslToolchain.CompilerFor("ps_5_1", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, CompilerVersion.Parse("9"), out problem));
        Assert.Contains("does not compile ps_5_1", problem);

        // An fxc of a Windows SDK that is named does not compile the pixel shaders of HLSL 1.x, and the one of June 2010 is not taken for it.
        HlslToolchain.Installed? ofWindows = HlslToolchain.InstalledFxc().FirstOrDefault(each => each.Version.Count > 0 && !each.IsOfDirectXSdk);
        if (ofWindows == null) return;
        Assert.Null(HlslToolchain.CompilerFor("ps_1_1", HlslCompilerChoice.Fxc, ShaderApi.Direct3D, CompilerVersion.Parse(CompilerVersion.TextOf(ofWindows.Version)), out problem));
        Assert.Contains("does not compile ps_1_1", problem);
        Assert.Contains("--compiler fxc-9.29", problem);
    }

    /// <summary>The text of the compiler a stage of Direct3D 9 was compiled by, which fxc writes into the program ("Microsoft (R) HLSL Shader Compiler 9.29.952.3111").</summary>
    private static string CompilerIn(string shaderFile, ShaderStage stage)
    {
        ShaderBinary shader = ShaderBinaryReader.Read(shaderFile);
        Assert.True(shader.TryGetProgram(stage, out byte[] program));
        string text = Encoding.Latin1.GetString(program);
        int at = text.IndexOf("Microsoft (R) HLSL Shader Compiler ", StringComparison.Ordinal);
        Assert.True(at >= 0, "The program does not name its compiler.");
        int end = text.IndexOf('\0', at);
        return text.Substring(at, end - at);
    }

    private static TestEnvironment.CommandLineResult Build(string name, out string output, params string[] arguments)
    {
        output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "compiler-version-" + name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        return TestEnvironment.CommandLine(new[] { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output }.Concat(arguments).ToArray());
    }

    [Fact]
    public void The_command_line_builds_with_the_fxc_that_is_named()
    {
        // A version the machine does not have: the HLSL is written, nothing is compiled, and no other fxc is used.
        TestEnvironment.CommandLineResult absent = Build("999", out string output, "--compiler", "fxc-999", "--arch", "hlsl-3.0");
        Assert.Equal(3, absent.ExitCode);
        Assert.Contains("fxc 999 was not found (--compiler fxc-999), and no other compiler is used in its place.", absent.Error);
        Assert.False(File.Exists(Path.Combine(output, "Simple.shader")));

        // The number behind the name is the version of the compiler. The version of the language written there names no compiler, and the message says where it goes.
        TestEnvironment.CommandLineResult language = Build("5.0", out output, "--compiler", "fxc-5.0");
        Assert.Equal(3, language.ExitCode);
        Assert.Contains("fxc 5.0 was not found (--compiler fxc-5.0), and no other compiler is used in its place.", language.Error);
        Assert.Contains("The number behind fxc is the version of the compiler; the version of HLSL is --arch hlsl-5.0.", language.Error);
        Assert.DoesNotContain("the version of HLSL is", absent.Error);

        Assert.SkipWhen(HlslToolchain.FindLegacyFxc() == null, HlslToolchain.MissingMessage("ps_1_1"));

        // The year of the SDK is no name of the compiler: it is a version no fxc has.
        TestEnvironment.CommandLineResult year = Build("2010", out output, "--compiler", "fxc-2010", "--arch", "hlsl-3.0");
        Assert.Equal(3, year.ExitCode);
        Assert.Contains("fxc 2010 was not found (--compiler fxc-2010), and no other compiler is used in its place.", year.Error);

        // fxc-9.29 compiles both stages; plain fxc is the latest fxc that builds the version, which is the one of a Windows SDK where the machine has one.
        TestEnvironment.CommandLineResult named = Build("9.29", out output, "--compiler", "fxc-9.29", "--arch", "hlsl-3.0");
        Assert.True(named.ExitCode == 0, named.Output + named.Error);
        Assert.Equal("Microsoft (R) HLSL Shader Compiler 9.29.952.3111", CompilerIn(Path.Combine(output, "Simple.shader"), ShaderStage.Vertex));
        Assert.Equal("Microsoft (R) HLSL Shader Compiler 9.29.952.3111", CompilerIn(Path.Combine(output, "Simple.shader"), ShaderStage.Pixel));

        // It builds for Direct3D 8 and for Direct3D 11 as well: the same options, another compiler.
        Assert.Equal(0, Build("9.29-d3d-8", out output, "--compiler", "fxc-9.29", "--target", "d3d-8").ExitCode);
        Assert.True(File.Exists(Path.Combine(output, "Simple.shader")));
        Assert.Equal(0, Build("9.29-d3d-11", out output, "--compiler", "fxc-9.29", "--target", "d3d-11").ExitCode);
        Assert.True(File.Exists(Path.Combine(output, "Simple.shader")));

        // HLSL 5.1 came after it: the HLSL is written, and the build ends with what the named compiler does not compile.
        TestEnvironment.CommandLineResult after = Build("9.29-5.1", out output, "--compiler", "fxc-9.29", "--arch", "hlsl-5.1");
        Assert.Equal(3, after.ExitCode);
        Assert.Contains("(--compiler fxc-9.29) does not compile", after.Error);
        Assert.Contains("_5_1: the fxc of the DirectX SDK of June 2010 compiles HLSL 1.1 to 5.0", after.Error);
        Assert.False(File.Exists(Path.Combine(output, "Simple.shader")));

        HlslToolchain.Installed? ofWindows = HlslToolchain.InstalledFxc().FirstOrDefault(each => each.Version.Count > 0 && !each.IsOfDirectXSdk);
        Assert.SkipWhen(ofWindows == null, HlslToolchain.MissingMessage("ps_3_0"));
        TestEnvironment.CommandLineResult plain = Build("plain", out output, "--compiler", "fxc", "--arch", "hlsl-3.0");
        Assert.True(plain.ExitCode == 0, plain.Output + plain.Error);
        Assert.DoesNotContain("9.29", CompilerIn(Path.Combine(output, "Simple.shader"), ShaderStage.Vertex));

        // The fxc of a Windows SDK by its version: it builds HLSL 3.0, and it is not given the pixel shaders of HLSL 1.x to compile.
        string version = CompilerVersion.TextOf(ofWindows!.Version.Take(3).ToArray());
        TestEnvironment.CommandLineResult byVersion = Build("windows", out output, "--compiler", "fxc-" + version, "--arch", "hlsl-3.0");
        Assert.True(byVersion.ExitCode == 0, byVersion.Output + byVersion.Error);
        Assert.DoesNotContain("9.29", CompilerIn(Path.Combine(output, "Simple.shader"), ShaderStage.Pixel));

        TestEnvironment.CommandLineResult old = Build("windows-1.1", out output, "--compiler", "fxc-" + version, "--arch", "hlsl-1.1", "--target", "d3d-9");
        Assert.Equal(3, old.ExitCode);
        Assert.Contains("does not compile ps_1_1", old.Error);
        Assert.False(File.Exists(Path.Combine(output, "Simple.shader")));
    }

    [Fact]
    public void The_command_line_builds_with_the_dxc_that_is_named()
    {
        TestEnvironment.CommandLineResult absent = Build("dxc-999", out string output, "--compiler", "dxc-999");
        Assert.Equal(3, absent.ExitCode);
        Assert.Contains("dxc 999 was not found (--compiler dxc-999), and no other compiler is used in its place.", absent.Error);
        Assert.False(File.Exists(Path.Combine(output, "Simple.shader")));

        // Every dxc of the machine that says its version builds when it is named by it: for Direct3D, and for Vulkan the ones that write SPIR-V.
        foreach (ShaderApi api in new[] { ShaderApi.Direct3D, ShaderApi.Vulkan })
        {
            foreach (HlslToolchain.Installed each in HlslToolchain.InstalledDxc(api).Where(each => each.Version.Count > 0))
            {
                // The oldest dxc of a Windows SDK has the version of that SDK in its file and knows less of the command line: not one this test builds with.
                if (each.Version[0] != 1) continue;
                string word = "dxc-" + CompilerVersion.TextOf(each.Version);
                var arguments = new List<string> { "--compiler", word };
                if (api == ShaderApi.Vulkan) arguments.AddRange(new[] { "--target", "vulkan-1.1" });
                TestEnvironment.CommandLineResult built = Build(word + "-" + api, out output, arguments.ToArray());
                if (api == ShaderApi.Vulkan && built.Error.Contains("does not compile for Vulkan", StringComparison.Ordinal)) continue;
                Assert.True(built.ExitCode == 0, word + " for " + api + ": " + built.Output + built.Error);
                Assert.True(File.Exists(Path.Combine(output, "Simple.shader")));
            }
        }
    }
}
