using CS2X.Core;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

public sealed class MetalBuildResult
{
    public MetalBuildResult(IReadOnlyList<CompilerDiagnostic> diagnostics, IReadOnlyList<string> files, bool compilerMissing)
    {
        Diagnostics = diagnostics;
        Files = files;
        CompilerMissing = compilerMissing;
    }

    /// <summary>What the compiler said: an error for a stage that was refused, a warning for what it only remarked.</summary>
    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The files of the shaders that were written.</summary>
    public IReadOnlyList<string> Files { get; }

    /// <summary>True when nothing was compiled because this machine has no compiler of the Metal Shading Language.</summary>
    public bool CompilerMissing { get; }

    public bool Success => !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>
/// Builds the shaders that were written: writes each as one file next to its sources,
/// "&lt;Class&gt;.shader" (CS2X.Shaders, <see cref="ShaderBinaryFormat"/>): a header, the
/// metadata, and the program of each stage. That file is all a program loads.
///
/// The program of a stage is a library of Metal with the one function of the stage
/// ("vertex_main", "fragment_main"), which a program gives Metal as it is
/// (MTLDevice.makeLibrary(data:)). Apple's compiler makes it in two steps
/// (<see cref="MetalToolchain"/>), each into a file of its own that is read and deleted again.
/// Metal does not compile the source of a shader in a file: a machine without the compiler
/// builds no shader, and writes the sources with --output-type source. A shader with a stage that was
/// not compiled gets no file: half a shader is none.
/// </summary>
public static class MetalBuilder
{
    public static MetalBuildResult Build(MetalEmitResult emit, MetalEmitterOptions? options = null)
    {
        options ??= new MetalEmitterOptions();
        var diagnostics = new List<CompilerDiagnostic>();
        var files = new List<string>();

        MetalToolchain? toolchain = MetalToolchain.Find();
        if (toolchain == null)
        {
            diagnostics.Add(CompilerDiagnostic.Error(MetalCompiler.BuildErrorId, MetalToolchain.Missing));
            return new MetalBuildResult(diagnostics, files, true);
        }

        string macOS = MetalToolchain.MacOSOf(MetalCompiler.GraphicsApiOf(options));
        foreach (MetalShaderOutput shader in emit.Shaders)
        {
            var programs = new List<ShaderProgram>();
            foreach (MetalStageSource source in shader.Sources)
            {
                if (Compile(toolchain, emit.Version, macOS, shader, source, options.Debug, diagnostics) is byte[] code) programs.Add(new ShaderProgram { Code = code });
            }

            if (programs.Count != shader.Sources.Count) continue;
            var binary = new ShaderBinaryDesc { Metadata = shader.Metadata, Programs = programs.ToArray() };
            ShaderBinaryWriter.Write(binary, shader.BinaryFile);
            shader.Binary = binary;
            files.Add(shader.BinaryFile);
        }
        return new MetalBuildResult(diagnostics, files, false);
    }

    private static string StageWords(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => "vertex",
        ShaderStage.Pixel => "pixel",
        ShaderStage.Domain => "domain",
        ShaderStage.Mesh => "mesh",
        ShaderStage.Amplification => "amplification",
        _ => "compute"
    };

    /// <summary>The library of one stage, or null with an error.</summary>
    private static byte[]? Compile(MetalToolchain toolchain, MetalVersion version, string macOS, MetalShaderOutput shader, MetalStageSource source, bool debug, List<CompilerDiagnostic> diagnostics)
    {
        // What the two steps write for the stage: read into the file of the shader, and not kept.
        string compiled = source.File + ".air";
        string library = source.File + ".metallib";
        try
        {
            ProcessResult result = toolchain.Compile(version, macOS, source.File, compiled, debug);
            if (!result.Success || !File.Exists(compiled))
            {
                string said = result.TimedOut ? "the compiler did not finish within the time limit" : result.Output.Trim();
                diagnostics.Add(CompilerDiagnostic.Error(MetalCompiler.BuildErrorId,
                    $"metal did not compile the {StageWords(source.Stage)} function of shader '{shader.Name}' ({Path.GetFileName(source.File)}) as {version.DisplayName}:{Environment.NewLine}{said}"));
                return null;
            }
            Remarks(result.Output, shader, source.Stage, diagnostics);

            ProcessResult linked = toolchain.Link(compiled, library);
            if (!linked.Success || !File.Exists(library))
            {
                string said = linked.TimedOut ? "metallib did not finish within the time limit" : linked.Output.Trim();
                diagnostics.Add(CompilerDiagnostic.Error(MetalCompiler.BuildErrorId,
                    $"metallib made no library of the {StageWords(source.Stage)} function of shader '{shader.Name}' ({Path.GetFileName(source.File)}):{Environment.NewLine}{said}"));
                return null;
            }
            Remarks(linked.Output, shader, source.Stage, diagnostics);
            return File.ReadAllBytes(library);
        }
        finally
        {
            File.Delete(compiled);
            File.Delete(library);
        }
    }

    /// <summary>What the compiler remarks about a source that it took: "file:3:5: warning: ...".</summary>
    private static void Remarks(string output, MetalShaderOutput shader, ShaderStage stage, List<CompilerDiagnostic> diagnostics)
    {
        foreach (string line in output.Split('\n'))
        {
            string text = line.Trim();
            if (!text.Contains(": warning:", StringComparison.Ordinal)) continue;
            diagnostics.Add(new CompilerDiagnostic(MetalCompiler.BuildErrorId, CompilerDiagnosticSeverity.Warning, $"the {StageWords(stage)} function of shader '{shader.Name}': {text}"));
        }
    }
}
