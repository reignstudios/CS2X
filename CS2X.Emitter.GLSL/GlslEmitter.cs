using System.Text;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

public sealed class GlslEmitException : Exception
{
    public GlslEmitException(string message) : base(message)
    {
        Refusals = new[] { new GlslRefusal(message, null) };
    }

    /// <summary>Several things at once, each with its place: what a build leaves off without an extension is reported whole, not one use for each build.</summary>
    public GlslEmitException(IReadOnlyList<GlslRefusal> refusals) : base(string.Join("\n", refusals.Select(each => each.Message)))
    {
        Refusals = refusals;
    }

    /// <summary>What was refused: one thing, or several.</summary>
    public IReadOnlyList<GlslRefusal> Refusals { get; }
}

/// <summary>One thing the emitter refuses, and where the source has it, if that is known.</summary>
public sealed record GlslRefusal(string Message, IRSourceLocation? Location);

/// <summary>The source of one stage of a shader that was written.</summary>
public sealed class GlslStageSource
{
    public GlslStageSource(ShaderStage stage, string file, string text)
    {
        Stage = stage;
        File = file;
        Text = text;
    }

    public ShaderStage Stage { get; }

    /// <summary>The file of the source: "&lt;Class&gt;.vert", "&lt;Class&gt;.frag" or "&lt;Class&gt;.comp", the endings the compilers of GLSL tell a stage by.</summary>
    public string File { get; }

    /// <summary>The GLSL, with lines that end in a line feed.</summary>
    public string Text { get; }
}

/// <summary>One shader that was written: a class marked [ShaderEmit].</summary>
public sealed class GlslShaderOutput
{
    public GlslShaderOutput(string name, IReadOnlyList<GlslStageSource> sources, string binaryFile, ShaderMetadataDesc metadata)
    {
        Name = name;
        Sources = sources;
        BinaryFile = binaryFile;
        Metadata = metadata;
    }

    /// <summary>The name of the shader: the name of its class.</summary>
    public string Name { get; }

    /// <summary>The GLSL source of each stage, in the order of the stages of the metadata. A stage is a program of its own in GLSL, so each has a file.</summary>
    public IReadOnlyList<GlslStageSource> Sources { get; }

    /// <summary>
    /// The file of the shader (CS2X.Shaders, <see cref="ShaderBinaryFormat"/>), next to the
    /// sources: one binary with a header, the metadata and the program of each stage.
    /// <see cref="GlslBuilder"/> writes it.
    /// </summary>
    public string BinaryFile { get; }

    /// <summary>What the shader exposes: the metadata its file holds.</summary>
    public ShaderMetadataDesc Metadata { get; }

    /// <summary>What <see cref="GlslBuilder"/> wrote as <see cref="BinaryFile"/>. Null before the shader is built, and for a shader with a stage that was refused.</summary>
    public ShaderBinaryDesc? Binary { get; internal set; }
}

public sealed class GlslEmitResult
{
    public GlslEmitResult(string outputDirectory, GlslVersion version, ShaderApi api, IReadOnlyList<GlslShaderOutput> shaders)
    {
        OutputDirectory = outputDirectory;
        Version = version;
        Api = api;
        Shaders = shaders;
    }

    public string OutputDirectory { get; }
    public GlslVersion Version { get; }

    /// <summary>The graphics API the shaders were written for.</summary>
    public ShaderApi Api { get; }

    public IReadOnlyList<GlslShaderOutput> Shaders { get; }
}

/// <summary>
/// Writes the shaders of a program as GLSL.
///
/// A program of this target has no Main: it is the classes that derive from CS2X.Shader and
/// are marked [ShaderEmit] (<see cref="IRProgram.Roots"/>). Each is written as one file of
/// GLSL for each of its stages, "&lt;Class&gt;.vert" and "&lt;Class&gt;.frag", with everything
/// of the classes it derives from as if it were one class (<see cref="GlslShaderWriter"/>),
/// and what it exposes is described (<see cref="GlslShaderOutput.Metadata"/>). The file a
/// program loads, "&lt;Class&gt;.shader", is written by <see cref="GlslBuilder"/>.
/// </summary>
public static class GlslEmitter
{
    /// <summary>
    /// The symbols of a build: CS2X_GLSL, which every GLSL build has (the core library is its
    /// extern declarations with it and plain C# without it), the symbol of the version, which
    /// the analyzer reads and a shader can test (#if CS2X_GLSL_3_30, #if CS2X_GLSL_ES_3_00), and
    /// one symbol for that version and for each one before it in the same language
    /// (#if CS2X_GLSL_4_00_OR_GREATER), so that a shader can use what a version added wherever
    /// it exists. GLSL and GLSL ES count apart: a build for GLSL ES has no symbol of GLSL but
    /// CS2X_GLSL itself, and CS2X_GLSL_ES besides.
    /// </summary>
    public static IReadOnlyDictionary<string, bool> BuildSymbols(GlslEmitterOptions? options)
    {
        GlslVersion chosen = (options ?? new GlslEmitterOptions()).VersionOrDefault;
        var symbols = new Dictionary<string, bool> { [GlslCompiler.TargetSymbol] = true, [GlslCompiler.TargetSymbol + "_ES"] = chosen.Es };
        foreach (GlslVersion version in GlslVersion.All)
        {
            symbols[version.Symbol] = ReferenceEquals(version, chosen);
            symbols[version.Symbol + "_OR_GREATER"] = version.Es == chosen.Es && chosen.Number >= version.Number;
        }
        return symbols;
    }

    /// <summary>Why a version of GLSL cannot be written for a graphics API, or null when it can.</summary>
    public static string? CannotWrite(GlslVersion version, ShaderApi api)
    {
        switch (api)
        {
            case ShaderApi.OpenGL:
            case ShaderApi.OpenGLES:
                return null;
            case ShaderApi.Vulkan:
                if (version.IsForVulkan) return null;
                return $"{version.DisplayName} is not compiled for Vulkan: a shader for Vulkan says in its source where everything is bound, which GLSL has from 4.20 on and GLSL ES from 3.10 on. " +
                    $"The versions for Vulkan are: {string.Join(", ", GlslVersion.All.Where(each => each.IsForVulkan).Select(each => each.Name))}.";
            default:
                return "GLSL is not written for Direct3D: its shaders are for OpenGL, and for Vulkan as SPIR-V. HLSL is the language of Direct3D.";
        }
    }

    /// <summary>Writes the shaders of <paramref name="program"/> into <paramref name="outputDirectory"/>.</summary>
    public static GlslEmitResult Emit(IRProgram program, ProjectInfo project, string outputDirectory, GlslEmitterOptions? options = null)
    {
        options ??= new GlslEmitterOptions();
        GlslVersion version = options.VersionOrDefault;
        if (GlslCompiler.CannotBuild(options) is string refusal) throw new GlslEmitException(refusal);
        if (program.Roots.Count == 0)
        {
            throw new GlslEmitException($"Project '{project.Name}' has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit].");
        }

        // A ref local: GLSL has no reference to storage, so every use is the storage itself, found again (IRRefLocal).
        IRRefLocal.UseLowered(program, refLocal => true);

        // GLSL has a switch over an integer, from 1.30 on, and GLSL ES from 3.00 on. Every other switch is the chain of tests.
        IRSwitchChain.UseLowered(program, chain => !version.HasSwitch || !GlslShaderWriter.IsSwitchValue(chain.Switch.Value.Type));

        var written = new List<GlslShaderOutput>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var refused = new List<GlslRefusal>();
        foreach (IRRoot root in program.Roots)
        {
            var writer = new GlslShaderWriter(program, root, version, options.Api, GlslCompiler.GraphicsApiOf(options), options.Extensions);
            IReadOnlyList<(ShaderStage Stage, string? Function, string Source)> stages = writer.Write();
            refused.AddRange(writer.Refused);
            string name = GlslNames.Identifier(root.Type.Name);
            if (!names.Add(name))
            {
                throw new GlslEmitException($"Two shaders are named '{name}' ('{root.Type.FullName}' is one of them): the files of a shader are named after its class, so every class marked [ShaderEmit] needs a name of its own.");
            }
            var sources = new List<GlslStageSource>();
            foreach ((ShaderStage stage, string? function, string source) in stages)
            {
                // A shader of ray tracing has a source for each function of a stage, so the file says the function too.
                string file = function == null ? name : name + "." + GlslNames.Identifier(function);
                sources.Add(new GlslStageSource(stage, Path.Combine(outputDirectory, file + StageExtension(stage)), source));
            }
            written.Add(new GlslShaderOutput(name, sources, Path.Combine(outputDirectory, name + ShaderBinaryFormat.FileExtension), writer.Metadata()));
        }

        // What the version leaves to the graphics hardware and no extension asked for, of every shader at once.
        if (refused.Count > 0) throw new GlslEmitException(refused);

        // Nothing is written until every shader of the program could be.
        Directory.CreateDirectory(outputDirectory);
        var encoding = new UTF8Encoding(false);
        foreach (GlslShaderOutput output in written)
        {
            // The source of a stage the shader had in an earlier build and has no more is not of this source.
            foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Hull, ShaderStage.Domain, ShaderStage.Geometry, ShaderStage.Amplification, ShaderStage.Mesh, ShaderStage.Pixel, ShaderStage.Compute }) File.Delete(Path.Combine(outputDirectory, output.Name + StageExtension(stage)));
            foreach (ShaderStage stage in RayStages)
            {
                foreach (string old in Directory.GetFiles(outputDirectory, output.Name + ".*" + StageExtension(stage))) File.Delete(old);
            }
            foreach (GlslStageSource source in output.Sources) File.WriteAllText(source.File, source.Text, encoding);

            // Nor is the file of the shader from an earlier build.
            File.Delete(output.BinaryFile);
        }
        return new GlslEmitResult(outputDirectory, version, options.Api, written);
    }

    /// <summary>The endings of the sources of the stages of ray tracing, of which a shader has one source for each function ("&lt;Class&gt;.&lt;Method&gt;.rgen").</summary>
    private static readonly ShaderStage[] RayStages = { ShaderStage.RayGeneration, ShaderStage.Intersection, ShaderStage.AnyHit, ShaderStage.ClosestHit, ShaderStage.Miss, ShaderStage.Callable };

    /// <summary>
    /// ".vert", ".tesc", ".tese", ".geom", ".task", ".mesh", ".frag" and ".comp", and for the
    /// stages of ray tracing ".rgen", ".rint", ".rahit", ".rchit", ".rmiss" and ".rcall": what
    /// the compilers of GLSL tell the stage of a file by.
    /// </summary>
    public static string StageExtension(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => ".vert",
        ShaderStage.Pixel => ".frag",
        ShaderStage.Geometry => ".geom",
        ShaderStage.Hull => ".tesc",
        ShaderStage.Domain => ".tese",
        ShaderStage.Mesh => ".mesh",
        ShaderStage.Amplification => ".task",
        ShaderStage.RayGeneration => ".rgen",
        ShaderStage.Intersection => ".rint",
        ShaderStage.AnyHit => ".rahit",
        ShaderStage.ClosestHit => ".rchit",
        ShaderStage.Miss => ".rmiss",
        ShaderStage.Callable => ".rcall",
        _ => ".comp"
    };
}
