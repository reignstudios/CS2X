using CS2X.Core;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

public sealed class HlslBuildResult
{
    public HlslBuildResult(IReadOnlyList<CompilerDiagnostic> diagnostics, IReadOnlyList<string> files, bool compilerMissing)
    {
        Diagnostics = diagnostics;
        Files = files;
        CompilerMissing = compilerMissing;
    }

    /// <summary>What the compilers said: an error for a stage that was not compiled, a warning for what a compiler only remarked.</summary>
    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The files of the shaders that were written: one for each shader whose stages were all compiled.</summary>
    public IReadOnlyList<string> Files { get; }

    /// <summary>True when a stage was not compiled because this machine has no compiler for it.</summary>
    public bool CompilerMissing { get; }

    public bool Success => !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>
/// Builds the shaders that were written: compiles the stages of each with the compiler of the
/// version (<see cref="HlslToolchain"/>) and writes the shader as one file next to its
/// source, "&lt;Class&gt;.shader" (CS2X.Shaders, <see cref="ShaderBinaryFormat"/>): a header,
/// the metadata, and the compiled program of each stage. That file is all a program loads.
///
/// A compiler writes a stage to a file of its own, which is read and deleted again. A shader
/// with a stage that was not compiled gets no file: half a shader is none.
/// </summary>
public static class HlslBuilder
{
    public static HlslBuildResult Build(HlslEmitResult emit, HlslEmitterOptions? options = null)
    {
        options ??= new HlslEmitterOptions();
        var diagnostics = new List<CompilerDiagnostic>();
        var files = new List<string>();
        bool missing = false;

        if (HlslToolchain.CannotCompile(emit.Version, options.Compiler, emit.Api) is string refusal)
        {
            diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.PlatformErrorId, refusal));
            return new HlslBuildResult(diagnostics, files, false);
        }

        var reported = new HashSet<string>(StringComparer.Ordinal);
        foreach (HlslShaderOutput shader in emit.Shaders)
        {
            ShaderStageInfo[] stages = shader.Metadata.Stages ?? Array.Empty<ShaderStageInfo>();
            var programs = new List<ShaderProgram>();
            HlslVulkanBindings? vulkan = emit.Api == ShaderApi.Vulkan ? HlslVulkanBindings.Of(shader.Metadata) : null;
            var compiled_ = new HashSet<int>();
            foreach (ShaderStageInfo stage in stages)
            {
                // Several stages can name one program of the file, a library with the stages of ray tracing, which is compiled once.
                if (!compiled_.Add(stage.Program)) continue;
                bool library = HlslToolchain.IsLibraryProfile(stage.Profile);
                string? compiler = HlslToolchain.CompilerFor(stage.Profile, options.Compiler, emit.Api, options.CompilerVersion, out string? notNamed);
                if (compiler == null)
                {
                    // A compiler that was named with its version and is not there, or does not compile the stage: no other one is used in its place.
                    missing = true;
                    string message = notNamed ?? HlslToolchain.MissingMessage(stage.Profile, options.Compiler, emit.Api);
                    if (reported.Add(message)) diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.BuildErrorId, message));
                    continue;
                }

                // What the compiler writes for the stage: read into the file of the shader, and not kept.
                string compiled = Path.Combine(emit.OutputDirectory, shader.Name + (library ? ".lib" : StageExtension(stage.Stage)) + ".compiled");
                try
                {
                    var build = new HlslStageBuild(shader.SourceFile, stage.Profile, library ? "" : stage.EntryPoint, compiled) { Debug = options.Debug, Vulkan = vulkan };
                    ProcessResult result = HlslToolchain.Compile(compiler, build);
                    if (!result.Success || !File.Exists(compiled))
                    {
                        string said = result.TimedOut ? "the compiler did not finish within the time limit" : result.Output.Trim();
                        if (vulkan != null && HlslToolchain.CannotWriteSpirv(compiler, said) is string noSpirv)
                        {
                            // The machine has a dxc, and it is not one for Vulkan: the same for every stage of every shader.
                            missing = true;
                            if (reported.Add(noSpirv)) diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.BuildErrorId, noSpirv));
                            continue;
                        }
                        diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.BuildErrorId,
                            library
                                ? $"{Path.GetFileName(compiler)} did not compile the library of the {(stage.Stage == ShaderStage.Node ? "nodes" : "stages of ray tracing")} of shader '{shader.Name}' for {stage.Profile}:{Environment.NewLine}{said}"
                                : $"{Path.GetFileName(compiler)} did not compile the {StageWords(stage.Stage)} function '{stage.EntryPoint}' of shader '{shader.Name}' for {stage.Profile}:{Environment.NewLine}{said}"));
                        continue;
                    }

                    foreach (string line in result.Output.Split('\n'))
                    {
                        // What a compiler remarks about HLSL that it compiled: "file(3,5): warning X3206: ...".
                        string text = line.Trim();
                        if (text.Contains("warning X", StringComparison.Ordinal) || text.Contains(": warning:", StringComparison.Ordinal))
                        {
                            diagnostics.Add(new CompilerDiagnostic(HlslCompiler.BuildErrorId, CompilerDiagnosticSeverity.Warning, $"{stage.Profile} of shader '{shader.Name}': {text}"));
                        }
                    }

                    byte[] code = File.ReadAllBytes(compiled);
                    if (stage.Stage == ShaderStage.Vertex && HlslDirect3D8.IsFor(shader.Metadata))
                    {
                        // Direct3D 8 has the registers of the vertex inputs and the numbers of the source in the vertex declaration, not in the code.
                        byte[]? ofDirect3D8 = HlslDirect3D8.VertexProgram(code, shader.Metadata.VertexInputs ?? Array.Empty<ShaderElement>(), out ShaderLiteral[] literals, out string? problem);
                        if (ofDirect3D8 == null)
                        {
                            diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.BuildErrorId,
                                $"the vertex function '{stage.EntryPoint}' of shader '{shader.Name}' was compiled for {stage.Profile}, and CS2X cannot make the vertex program of Direct3D 8 of it: {problem}."));
                            continue;
                        }
                        code = ofDirect3D8;
                        int index = Array.FindIndex(stages, each => each.Stage == ShaderStage.Vertex);
                        stages[index].Literals = literals;
                    }
                    programs.Add(new ShaderProgram { Code = code });
                }
                finally
                {
                    File.Delete(compiled);
                }
            }

            if (programs.Count != compiled_.Count) continue;
            var binary = new ShaderBinaryDesc { Metadata = shader.Metadata, Programs = programs.ToArray() };
            ShaderBinaryWriter.Write(binary, shader.BinaryFile);
            shader.Binary = binary;
            files.Add(shader.BinaryFile);
        }
        return new HlslBuildResult(diagnostics, files, missing);
    }

    /// <summary>What the file a compiler writes for a stage is named by, before it is read into the file of the shader.</summary>
    private static string StageExtension(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => ".vs",
        ShaderStage.Pixel => ".ps",
        ShaderStage.Geometry => ".gs",
        ShaderStage.Hull => ".hs",
        ShaderStage.Domain => ".ds",
        ShaderStage.Mesh => ".ms",
        ShaderStage.Amplification => ".as",
        _ => ".cs"
    };

    private static string StageWords(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => "vertex",
        ShaderStage.Pixel => "pixel",
        ShaderStage.Geometry => "geometry",
        ShaderStage.Hull => "hull",
        ShaderStage.Domain => "domain",
        ShaderStage.Mesh => "mesh",
        ShaderStage.Amplification => "amplification",
        _ => "compute"
    };
}
