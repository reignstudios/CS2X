using System.Text;
using CS2X.Core.Platforms;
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
    public HlslShaderOutput(string name, string sourceFile, string metadataFile, ShaderMetadataDesc metadata)
    {
        Name = name;
        SourceFile = sourceFile;
        MetadataFile = metadataFile;
        Metadata = metadata;
    }

    /// <summary>The name of the shader: the name of its class.</summary>
    public string Name { get; }

    /// <summary>The HLSL source: both stages in one file.</summary>
    public string SourceFile { get; }

    /// <summary>The metadata of the shader (CS2X.Shaders), next to the source.</summary>
    public string MetadataFile { get; }

    /// <summary>What the metadata file holds. <see cref="HlslBuilder"/> adds the compiled files to it.</summary>
    public ShaderMetadataDesc Metadata { get; internal set; }

    /// <summary>The compiled vertex stage, once <see cref="HlslBuilder"/> has built it; null before, and for a shader without one.</summary>
    public string? VertexFile { get; internal set; }

    /// <summary>The compiled pixel stage, once <see cref="HlslBuilder"/> has built it; null before, and for a shader without one.</summary>
    public string? PixelFile { get; internal set; }
}

public sealed class HlslEmitResult
{
    public HlslEmitResult(string outputDirectory, HlslVersion version, IReadOnlyList<HlslShaderOutput> shaders)
    {
        OutputDirectory = outputDirectory;
        Version = version;
        Shaders = shaders;
    }

    public string OutputDirectory { get; }
    public HlslVersion Version { get; }
    public IReadOnlyList<HlslShaderOutput> Shaders { get; }
}

/// <summary>
/// Writes the shaders of a program as HLSL.
///
/// A program of this target has no Main: it is the classes that derive from CS2X.Shader and
/// are marked [ShaderEmit] (<see cref="IRProgram.Roots"/>). Each is written as one file of
/// HLSL, "&lt;Class&gt;.hlsl", with everything of the classes it derives from as if it were one
/// class, and its metadata next to it, "&lt;Class&gt;.shadermeta" (<see cref="HlslShaderWriter"/>).
/// </summary>
public static class HlslEmitter
{
    /// <summary>
    /// How a line of a written shader ends: carriage return and line feed, the line ending of
    /// Windows, where HLSL is written, compiled and read. A file whose lines end with a line
    /// feed alone is one long line in the editors and viewers that expect this one. What is
    /// written is meant to be read and debugged: one statement on a line, four spaces for each
    /// level, a blank line between declarations and between functions, and nothing packed.
    /// </summary>
    public const string NewLine = "\r\n";

    /// <summary>The conditional compilation symbol of the version a build is for: CS2X_HLSL_5_0.</summary>
    public static string VersionSymbol(HlslPlatform platform) => $"{HlslCompiler.TargetSymbol}_{platform.Major}_{platform.Minor}";

    /// <summary>
    /// The symbols of a build: CS2X_HLSL, which every HLSL build has (the core library is its
    /// extern declarations with it and plain C# without it), the symbol of the version, which
    /// the analyzer reads and a shader can test (#if CS2X_HLSL_5_0), and one symbol for that
    /// version and for each one before it (#if CS2X_HLSL_4_0_OR_GREATER), so that a shader can
    /// use what a version added wherever it exists.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(HlslEmitterOptions? options)
    {
        HlslPlatform chosen = options?.Platform as HlslPlatform ?? HlslCompiler.DefaultPlatform;
        var symbols = new Dictionary<string, bool> { [HlslCompiler.TargetSymbol] = true };
        foreach (HlslPlatform platform in PlatformCatalog.All.OfType<HlslPlatform>())
        {
            symbols[VersionSymbol(platform)] = platform.Name == chosen.Name;
            symbols[VersionSymbol(platform) + "_OR_GREATER"] = chosen.IsAtLeast(platform.Major, platform.Minor);
        }
        return symbols;
    }

    /// <summary>Writes the shaders of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static HlslEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, HlslEmitterOptions? options = null)
    {
        options ??= new HlslEmitterOptions();
        var version = new HlslVersion(options.Platform as HlslPlatform ?? HlslCompiler.DefaultPlatform);
        if (program.Roots.Count == 0)
        {
            throw new HlslEmitException($"Project '{project.Name}' has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit].");
        }

        // HLSL has a switch over an integer from 4.0 on. Every other switch is the chain of tests.
        IRSwitchChain.UseLowered(program, chain => !version.HasSwitch || !HlslShaderWriter.IsSwitchValue(chain.Switch.Value.Type));

        var written = new List<(HlslShaderOutput Output, string Source)>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (IRRoot root in program.Roots)
        {
            var writer = new HlslShaderWriter(program, root, version);
            string source = writer.Write();
            string name = HlslNames.Identifier(root.Type.Name);
            if (!names.Add(name))
            {
                throw new HlslEmitException($"Two shaders are named '{name}' ('{root.Type.FullName}' is one of them): the files of a shader are named after its class, so every class marked [ShaderEmit] needs a name of its own.");
            }
            string sourceFile = Path.Combine(outputDirectory, name + ".hlsl");
            string metadataFile = Path.Combine(outputDirectory, name + ShaderMetadataFormat.FileExtension);
            written.Add((new HlslShaderOutput(name, sourceFile, metadataFile, writer.Metadata(name)), source));
        }

        // Nothing is written until every shader of the program could be.
        Directory.CreateDirectory(outputDirectory);
        var encoding = new UTF8Encoding(false);
        foreach ((HlslShaderOutput output, string source) in written)
        {
            File.WriteAllText(output.SourceFile, source.Replace("\n", NewLine), encoding);
            ShaderMetadataWriter.Write(output.Metadata, output.MetadataFile);
        }
        return new HlslEmitResult(outputDirectory, version, written.Select(each => each.Output).ToList());
    }
}
