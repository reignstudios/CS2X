using System.Text;
using CS2X.Core;
using CS2X.Core.Targets;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

public sealed class GlslBuildResult
{
    public GlslBuildResult(IReadOnlyList<CompilerDiagnostic> diagnostics, IReadOnlyList<string> files, bool compilerMissing)
    {
        Diagnostics = diagnostics;
        Files = files;
        CompilerMissing = compilerMissing;
    }

    /// <summary>What the compilers said: an error for a stage that was refused, a warning for what a compiler only remarked.</summary>
    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The files of the shaders that were written.</summary>
    public IReadOnlyList<string> Files { get; }

    /// <summary>True when a stage was not compiled because this machine has no compiler for it.</summary>
    public bool CompilerMissing { get; }

    public bool Success => !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>
/// Builds the shaders that were written: writes each as one file next to its sources,
/// "&lt;Class&gt;.shader" (CS2X.Shaders, <see cref="ShaderBinaryFormat"/>): a header, the
/// metadata, and the program of each stage. That file is all a program loads.
///
/// OpenGL. The driver of the graphics hardware compiles GLSL when a program runs, so the
/// program of a stage is its source: the text as UTF-8, with nothing behind its last line.
/// Nothing has to be on the machine for it. Where the reference compiler of GLSL is found
/// (<see cref="GlslToolchain.FindGlslang"/>), it reads every shader first, and what it
/// refuses is an error of the build; a machine without it writes the same files unchecked.
///
/// Vulkan. glslc compiles each stage to SPIR-V, which is the program of the stage. A compiler
/// writes a stage to a file of its own, which is read and deleted again. A shader with a stage
/// that was not compiled gets no file: half a shader is none.
/// </summary>
public static class GlslBuilder
{
    public static GlslBuildResult Build(GlslEmitResult emit, GlslEmitterOptions? options = null)
    {
        options ??= new GlslEmitterOptions();
        var diagnostics = new List<CompilerDiagnostic>();
        var files = new List<string>();

        if (GlslEmitter.CannotWrite(emit.Version, emit.Api) is string refusal)
        {
            diagnostics.Add(CompilerDiagnostic.Error(GlslCompiler.PlatformErrorId, refusal));
            return new GlslBuildResult(diagnostics, files, false);
        }

        bool vulkan = emit.Api == ShaderApi.Vulkan;
        string? compiler = vulkan ? GlslToolchain.FindGlslc() : GlslToolchain.FindGlslang();
        if (vulkan && compiler == null)
        {
            diagnostics.Add(CompilerDiagnostic.Error(GlslCompiler.BuildErrorId, GlslToolchain.MissingGlslc));
            return new GlslBuildResult(diagnostics, files, true);
        }

        foreach (GlslShaderOutput shader in emit.Shaders)
        {
            var programs = new List<ShaderProgram>();
            if (vulkan)
            {
                foreach (GlslStageSource source in shader.Sources)
                {
                    if (Compile(compiler!, shader, source, options.Debug, shader.Metadata.ApiMinor, diagnostics) is byte[] code) programs.Add(new ShaderProgram { Code = code });
                }
            }
            else
            {
                if (compiler != null && !Check(compiler, shader, diagnostics)) continue;
                foreach (GlslStageSource source in shader.Sources)
                {
                    programs.Add(new ShaderProgram { Code = new UTF8Encoding(false).GetBytes(source.Text) });
                }
            }

            if (programs.Count != shader.Sources.Count) continue;
            var binary = new ShaderBinaryDesc { Metadata = shader.Metadata, Programs = programs.ToArray() };
            ShaderBinaryWriter.Write(binary, shader.BinaryFile);
            shader.Binary = binary;
            files.Add(shader.BinaryFile);
        }
        return new GlslBuildResult(diagnostics, files, false);
    }

    private static string StageWords(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => "vertex",
        ShaderStage.Pixel => "pixel",
        ShaderStage.Geometry => "geometry",
        ShaderStage.Hull => "hull",
        ShaderStage.Domain => "domain",
        ShaderStage.Mesh => "mesh",
        ShaderStage.Amplification => "amplification",
        ShaderStage.RayGeneration => "ray generation",
        ShaderStage.Intersection => "intersection",
        ShaderStage.AnyHit => "any hit",
        ShaderStage.ClosestHit => "closest hit",
        ShaderStage.Miss => "miss",
        ShaderStage.Callable => "callable",
        _ => "compute"
    };

    /// <summary>Vulkan: the SPIR-V of one stage, or null with an error.</summary>
    private static byte[]? Compile(string glslc, GlslShaderOutput shader, GlslStageSource source, bool debug, int vulkanMinor, List<CompilerDiagnostic> diagnostics)
    {
        // What the compiler writes for the stage: read into the file of the shader, and not kept.
        string compiled = source.File + ".compiled";
        try
        {
            ProcessResult result = GlslToolchain.Compile(glslc, source.Stage, source.File, compiled, debug, vulkanMinor);
            if (!result.Success || !File.Exists(compiled))
            {
                string said = result.TimedOut ? "the compiler did not finish within the time limit" : result.Output.Trim();
                diagnostics.Add(CompilerDiagnostic.Error(GlslCompiler.BuildErrorId,
                    $"{Path.GetFileName(glslc)} did not compile the {StageWords(source.Stage)} function of shader '{shader.Name}' ({Path.GetFileName(source.File)}):{Environment.NewLine}{said}"));
                return null;
            }
            Remarks(result.Output, shader, source.Stage, diagnostics);
            return File.ReadAllBytes(compiled);
        }
        finally
        {
            File.Delete(compiled);
        }
    }

    /// <summary>OpenGL: true when the reference compiler takes the sources of a shader, each by itself and all of them as one program.</summary>
    private static bool Check(string glslang, GlslShaderOutput shader, List<CompilerDiagnostic> diagnostics)
    {
        ProcessResult result = GlslToolchain.Check(glslang, shader.Sources.Select(source => source.File).ToList());
        if (result.Success)
        {
            Remarks(result.Output, shader, null, diagnostics);
            return true;
        }
        string said = result.TimedOut ? "the compiler did not finish within the time limit" : result.Output.Trim();
        if (!result.TimedOut && Unknown(said, shader) is { Count: > 0 } unknown)
        {
            // The reference compiler does not know every extension of GLSL (GL_EXT_gpu_shader4, GL_EXT_draw_buffers in GLSL ES 1.00).
            // A shader that asks for one of those cannot be read by it, and is written as it is: the build says so.
            diagnostics.Add(new CompilerDiagnostic(GlslCompiler.BuildErrorId, CompilerDiagnosticSeverity.Warning,
                $"shader '{shader.Name}' is written unchecked: {Path.GetFileName(glslang)}, the reference compiler of GLSL, does not know the extension{(unknown.Count > 1 ? "s" : "")} {string.Join(", ", unknown)} the shader asks for ({BuildSelection.ExtensionOption}). The driver is the first to compile it."));
            return true;
        }
        diagnostics.Add(CompilerDiagnostic.Error(GlslCompiler.BuildErrorId,
            $"{Path.GetFileName(glslang)}, the reference compiler of GLSL, refuses shader '{shader.Name}':{Environment.NewLine}{said}"));
        return false;
    }

    /// <summary>
    /// The extensions of GLSL a shader asks for ("#extension ... : require") that the reference
    /// compiler says it does not support, where that is all it refuses a stage for.
    /// </summary>
    private static List<string> Unknown(string said, GlslShaderOutput shader)
    {
        const string words = "extension not supported: ";
        var unknown = new List<string>();
        foreach (string line in said.Split('\n'))
        {
            int at = line.IndexOf(words, StringComparison.Ordinal);
            if (at < 0) continue;
            string name = line.Substring(at + words.Length).Trim();
            if (!shader.Sources.Any(source => source.Text.Contains("#extension " + name + " : require\n", StringComparison.Ordinal))) return new List<string>();
            if (!unknown.Contains(name)) unknown.Add(name);
        }
        return unknown;
    }

    /// <summary>What a compiler remarks about GLSL that it took: "WARNING: ...", "file:3: warning: ...".</summary>
    private static void Remarks(string output, GlslShaderOutput shader, ShaderStage? stage, List<CompilerDiagnostic> diagnostics)
    {
        foreach (string line in output.Split('\n'))
        {
            string text = line.Trim();
            if (!text.StartsWith("WARNING:", StringComparison.Ordinal) && !text.Contains(": warning:", StringComparison.Ordinal)) continue;
            string where = stage is ShaderStage known ? $"the {StageWords(known)} function of shader '{shader.Name}'" : $"shader '{shader.Name}'";
            diagnostics.Add(new CompilerDiagnostic(GlslCompiler.BuildErrorId, CompilerDiagnosticSeverity.Warning, $"{where}: {text}"));
        }
    }
}
