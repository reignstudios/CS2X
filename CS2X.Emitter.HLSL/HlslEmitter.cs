using System.Text;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

public sealed class HlslEmitException : Exception
{
    public HlslEmitException(string message) : base(message)
    {
    }
}

/// <summary>One shader that was written: a class marked [ShaderEmit].</summary>
public sealed class HlslShaderOutput
{
    public HlslShaderOutput(string name, string sourceFile, string binaryFile, ShaderMetadataDesc metadata)
    {
        Name = name;
        SourceFile = sourceFile;
        BinaryFile = binaryFile;
        Metadata = metadata;
    }

    /// <summary>The name of the shader: the name of its class.</summary>
    public string Name { get; }

    /// <summary>The HLSL source: both stages in one file.</summary>
    public string SourceFile { get; }

    /// <summary>
    /// The file of the shader (CS2X.Shaders, <see cref="ShaderBinaryFormat"/>), next to the
    /// source: one binary with a header, the metadata and the compiled program of each stage.
    /// <see cref="HlslBuilder"/> writes it once every stage is compiled; before that, and for a
    /// shader with a stage that was not compiled, there is no such file.
    /// </summary>
    public string BinaryFile { get; }

    /// <summary>What the shader exposes: the metadata its file holds.</summary>
    public ShaderMetadataDesc Metadata { get; }

    /// <summary>
    /// What <see cref="HlslBuilder"/> wrote as <see cref="BinaryFile"/>: the metadata with the
    /// compiled program of each stage. Null before the shader is built, and for a shader with
    /// a stage that was not compiled.
    /// </summary>
    public ShaderBinaryDesc? Binary { get; internal set; }
}

public sealed class HlslEmitResult
{
    public HlslEmitResult(string outputDirectory, HlslVersion version, ShaderApi api, IReadOnlyList<HlslShaderOutput> shaders)
    {
        OutputDirectory = outputDirectory;
        Version = version;
        Api = api;
        Shaders = shaders;
    }

    public string OutputDirectory { get; }
    public HlslVersion Version { get; }

    /// <summary>The graphics API the shaders were written for, which their stages are compiled for.</summary>
    public ShaderApi Api { get; }

    public IReadOnlyList<HlslShaderOutput> Shaders { get; }
}

/// <summary>
/// Writes the shaders of a program as HLSL.
///
/// A program of this target has no Main: it is the classes that derive from CS2X.Shader and
/// are marked [ShaderEmit] (<see cref="IRProgram.Roots"/>). Each is written as one file of
/// HLSL, "&lt;Class&gt;.hlsl", with everything of the classes it derives from as if it were one
/// class (<see cref="HlslShaderWriter"/>), and what it exposes is described
/// (<see cref="HlslShaderOutput.Metadata"/>). The file a program loads, "&lt;Class&gt;.shader",
/// is written by <see cref="HlslBuilder"/>, which compiles the stages.
/// </summary>
public static class HlslEmitter
{
    /// <summary>The conditional compilation symbol of the version a build is for: CS2X_HLSL_5_0, and CS2X_HLSL_2_A for hlsl-2.a.</summary>
    public static string VersionSymbol(HlslStandard platform) => $"{HlslCompiler.TargetSymbol}_{platform.Major}_{(platform.Letter.Length > 0 ? platform.Letter.ToUpperInvariant() : platform.Minor.ToString(System.Globalization.CultureInfo.InvariantCulture))}";

    /// <summary>
    /// The symbols of a build: CS2X_HLSL, which every HLSL build has (the core library is its
    /// extern declarations with it and plain C# without it), the symbol of the version, which
    /// the analyzer reads and a shader can test (#if CS2X_HLSL_5_0), and one symbol for that
    /// version and for each one before it (#if CS2X_HLSL_4_0_OR_GREATER), so that a shader can
    /// use what a version added wherever it exists. And the version of each stage
    /// (CS2X_HLSL_VS_3_0, CS2X_HLSL_PS_2_0), which is the one of the build but where the two
    /// stages are built for different versions ("cs2x --arch-vs", "--arch-ps"): the version of
    /// the build is then the lower of the two, what both have.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(HlslEmitterOptions? options)
    {
        HlslVersion version = HlslCompiler.VersionOf(options);
        HlslStandard chosen = version.Standard;
        var symbols = new Dictionary<string, bool> { [HlslCompiler.TargetSymbol] = true };
        foreach (HlslStandard platform in LanguageStandards.All.OfType<HlslStandard>())
        {
            symbols[VersionSymbol(platform)] = platform.Name == chosen.Name;
            symbols[VersionSymbol(platform) + "_OR_GREATER"] = chosen.IsAtLeast(platform);
            symbols[StageSymbol(platform, vertex: true)] = platform.Name == version.VertexStandard.Name;
            symbols[StageSymbol(platform, vertex: false)] = platform.Name == version.PixelStandard.Name;
        }
        return symbols;
    }

    /// <summary>The conditional compilation symbol of the version one stage of a build is for: CS2X_HLSL_VS_3_0, CS2X_HLSL_PS_2_0.</summary>
    public static string StageSymbol(HlslStandard platform, bool vertex)
    {
        return HlslCompiler.TargetSymbol + (vertex ? "_VS" : "_PS") + VersionSymbol(platform).Substring(HlslCompiler.TargetSymbol.Length);
    }

    /// <summary>Writes the shaders of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static HlslEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, HlslEmitterOptions? options = null)
    {
        options ??= new HlslEmitterOptions();
        HlslVersion version = HlslCompiler.VersionOf(options);
        GraphicsApi api = HlslCompiler.GraphicsApiOf(options);
        // Which compiler compiles what, and what the version of the API takes: a version it does not is refused, and so are different versions for the two stages but for Direct3D 9.
        if (HlslCompiler.CannotBuild(options) is string refusal) throw new HlslEmitException(refusal);
        if (program.Roots.Count == 0)
        {
            throw new HlslEmitException($"Project '{project.Name}' has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit].");
        }

        // A ref local: HLSL has no reference to storage, so every use is the storage itself, found again (IRRefLocal).
        IRRefLocal.UseLowered(program, refLocal => true);

        // HLSL has a switch over an integer from 4.0 on. Every other switch is the chain of tests.
        IRSwitchChain.UseLowered(program, chain => !version.HasSwitch || !HlslShaderWriter.IsSwitchValue(chain.Switch.Value.Type));

        var written = new List<(HlslShaderOutput Output, string Source)>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (IRRoot root in program.Roots)
        {
            var writer = new HlslShaderWriter(program, root, version, options.Api, api, options.Extensions);
            string source = writer.Write();
            string name = HlslNames.Identifier(root.Type.Name);
            if (!names.Add(name))
            {
                throw new HlslEmitException($"Two shaders are named '{name}' ('{root.Type.FullName}' is one of them): the files of a shader are named after its class, so every class marked [ShaderEmit] needs a name of its own.");
            }
            string sourceFile = Path.Combine(outputDirectory, name + ".hlsl");
            string binaryFile = Path.Combine(outputDirectory, name + ShaderBinaryFormat.FileExtension);
            written.Add((new HlslShaderOutput(name, sourceFile, binaryFile, writer.Metadata()), source));
        }

        // Nothing is written until every shader of the program could be.
        Directory.CreateDirectory(outputDirectory);
        var encoding = new UTF8Encoding(false);
        foreach ((HlslShaderOutput output, string source) in written)
        {
            File.WriteAllText(output.SourceFile, source, encoding);

            // The file of the shader from an earlier build is not of this source.
            File.Delete(output.BinaryFile);
        }
        return new HlslEmitResult(outputDirectory, version, options.Api, written.Select(each => each.Output).ToList());
    }
}
