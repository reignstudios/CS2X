using System.Text;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

public sealed class MetalEmitException : Exception
{
    public MetalEmitException(string message) : base(message)
    {
    }
}

/// <summary>The source of one stage of a shader that was written.</summary>
public sealed class MetalStageSource
{
    public MetalStageSource(ShaderStage stage, string file, string text)
    {
        Stage = stage;
        File = file;
        Text = text;
    }

    public ShaderStage Stage { get; }

    /// <summary>The file of the source: "&lt;Class&gt;.vert.metal", "&lt;Class&gt;.frag.metal" or "&lt;Class&gt;.comp.metal". Apple's compiler tells a source by the ending ".metal".</summary>
    public string File { get; }

    /// <summary>The source, with lines that end in a line feed.</summary>
    public string Text { get; }
}

/// <summary>One shader that was written: a class marked [ShaderEmit].</summary>
public sealed class MetalShaderOutput
{
    public MetalShaderOutput(string name, IReadOnlyList<MetalStageSource> sources, string binaryFile, ShaderMetadataDesc metadata)
    {
        Name = name;
        Sources = sources;
        BinaryFile = binaryFile;
        Metadata = metadata;
    }

    /// <summary>The name of the shader: the name of its class.</summary>
    public string Name { get; }

    /// <summary>The source of each stage, in the order of the stages of the metadata. A stage is a library of its own, so each has a file.</summary>
    public IReadOnlyList<MetalStageSource> Sources { get; }

    /// <summary>
    /// The file of the shader (CS2X.Shaders, <see cref="ShaderBinaryFormat"/>), next to the
    /// sources: one binary with a header, the metadata and the program of each stage.
    /// <see cref="MetalBuilder"/> writes it.
    /// </summary>
    public string BinaryFile { get; }

    /// <summary>What the shader exposes: the metadata its file holds.</summary>
    public ShaderMetadataDesc Metadata { get; }

    /// <summary>What <see cref="MetalBuilder"/> wrote as <see cref="BinaryFile"/>. Null before the shader is built, and for a shader with a stage that was refused.</summary>
    public ShaderBinaryDesc? Binary { get; internal set; }
}

public sealed class MetalEmitResult
{
    public MetalEmitResult(string outputDirectory, MetalVersion version, IReadOnlyList<MetalShaderOutput> shaders)
    {
        OutputDirectory = outputDirectory;
        Version = version;
        Shaders = shaders;
    }

    public string OutputDirectory { get; }
    public MetalVersion Version { get; }

    public IReadOnlyList<MetalShaderOutput> Shaders { get; }
}

/// <summary>
/// Writes the shaders of a program in the Metal Shading Language.
///
/// A program of this target has no Main: it is the classes that derive from CS2X.Shader and
/// are marked [ShaderEmit] (<see cref="IRProgram.Roots"/>). Each is written as one file for
/// each of its stages, "&lt;Class&gt;.vert.metal" and "&lt;Class&gt;.frag.metal", with
/// everything of the classes it derives from as if it were one class
/// (<see cref="MetalShaderWriter"/>), and what it exposes is described
/// (<see cref="MetalShaderOutput.Metadata"/>). The file a program loads,
/// "&lt;Class&gt;.shader", is written by <see cref="MetalBuilder"/>.
/// </summary>
public static class MetalEmitter
{
    /// <summary>
    /// The symbols of a build: CS2X_METAL, which every Metal build has (the core library is
    /// its extern declarations with it and plain C# without it), the symbol of the version,
    /// which the analyzer reads and a shader can test (#if CS2X_METAL_2_3), and one symbol for
    /// that version and for each one before it (#if CS2X_METAL_2_1_OR_GREATER), so that a
    /// shader can use what a version added wherever it exists.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(MetalEmitterOptions? options)
    {
        MetalVersion chosen = (options ?? new MetalEmitterOptions()).VersionOrDefault;
        var symbols = new Dictionary<string, bool> { [MetalCompiler.TargetSymbol] = true };
        foreach (MetalVersion version in MetalVersion.All)
        {
            symbols[version.Symbol] = ReferenceEquals(version, chosen);
            symbols[version.Symbol + "_OR_GREATER"] = chosen.Number >= version.Number;
        }
        return symbols;
    }

    /// <summary>Writes the shaders of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static MetalEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, MetalEmitterOptions? options = null)
    {
        options ??= new MetalEmitterOptions();
        MetalVersion version = options.VersionOrDefault;
        if (MetalCompiler.CannotBuild(options) is string refusal) throw new MetalEmitException(refusal);
        if (program.Roots.Count == 0)
        {
            throw new MetalEmitException($"Project '{project.Name}' has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit].");
        }

        // A ref local: every use is the storage itself, found again (IRRefLocal), as on the other shader targets.
        IRRefLocal.UseLowered(program, refLocal => true);

        // The Metal Shading Language has a switch over an integer. Every other switch is the chain of tests.
        IRSwitchChain.UseLowered(program, chain => !MetalShaderWriter.IsSwitchValue(chain.Switch.Value.Type));

        var written = new List<MetalShaderOutput>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (IRRoot root in program.Roots)
        {
            var writer = new MetalShaderWriter(program, root, version, MetalCompiler.GraphicsApiOf(options));
            IReadOnlyList<(ShaderStage Stage, string Source)> stages = writer.Write();
            string name = MetalNames.Identifier(root.Type.Name);
            if (!names.Add(name))
            {
                throw new MetalEmitException($"Two shaders are named '{name}' ('{root.Type.FullName}' is one of them): the files of a shader are named after its class, so every class marked [ShaderEmit] needs a name of its own.");
            }
            var sources = new List<MetalStageSource>();
            foreach ((ShaderStage stage, string source) in stages)
            {
                sources.Add(new MetalStageSource(stage, Path.Combine(outputDirectory, name + StageExtension(stage)), source));
            }
            written.Add(new MetalShaderOutput(name, sources, Path.Combine(outputDirectory, name + ShaderBinaryFormat.FileExtension), writer.Metadata()));
        }

        // Nothing is written until every shader of the program could be.
        Directory.CreateDirectory(outputDirectory);
        var encoding = new UTF8Encoding(false);
        foreach (MetalShaderOutput output in written)
        {
            // The source of a stage the shader had in an earlier build and has no more is not of this source.
            foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Domain, ShaderStage.Amplification, ShaderStage.Mesh, ShaderStage.Pixel, ShaderStage.Compute }) File.Delete(Path.Combine(outputDirectory, output.Name + StageExtension(stage)));
            foreach (MetalStageSource source in output.Sources) File.WriteAllText(source.File, source.Text, encoding);

            // Nor is the file of the shader from an earlier build.
            File.Delete(output.BinaryFile);
        }
        return new MetalEmitResult(outputDirectory, version, written);
    }

    /// <summary>".vert.metal", ".domain.metal", ".object.metal", ".mesh.metal", ".frag.metal" and ".comp.metal": the stage, and the ending Apple's compiler tells a source of the Metal Shading Language by.</summary>
    public static string StageExtension(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => ".vert.metal",
        ShaderStage.Pixel => ".frag.metal",
        ShaderStage.Domain => ".domain.metal",
        ShaderStage.Mesh => ".mesh.metal",
        ShaderStage.Amplification => ".object.metal",
        _ => ".comp.metal"
    };
}
