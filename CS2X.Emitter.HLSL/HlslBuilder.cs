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

    /// <summary>The compiled stages that were written.</summary>
    public IReadOnlyList<string> Files { get; }

    /// <summary>True when a stage was not compiled because this machine has no compiler for it.</summary>
    public bool CompilerMissing { get; }

    public bool Success => !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>
/// Compiles the stages of the shaders that were written: "&lt;Class&gt;.vs.cso" and
/// "&lt;Class&gt;.ps.cso" next to the source, with the compiler of the version
/// (<see cref="HlslToolchain"/>). The metadata of a shader is written again once its stages
/// are compiled: it then names the compiled files.
/// </summary>
public static class HlslBuilder
{
    public static HlslBuildResult Build(HlslEmitResult emit, HlslEmitterOptions? options = null)
    {
        options ??= new HlslEmitterOptions();
        var diagnostics = new List<CompilerDiagnostic>();
        var files = new List<string>();
        bool missing = false;

        if (HlslToolchain.CannotCompile(emit.Version, options.Compiler) is string refusal)
        {
            diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.PlatformErrorId, refusal));
            return new HlslBuildResult(diagnostics, files, false);
        }

        var reported = new HashSet<string>(StringComparer.Ordinal);
        foreach (HlslShaderOutput shader in emit.Shaders)
        {
            ShaderMetadataDesc metadata = shader.Metadata;
            ShaderStageInfo[] stages = metadata.Stages ?? Array.Empty<ShaderStageInfo>();
            bool complete = true;
            for (int i = 0; i < stages.Length; i++)
            {
                ShaderStageInfo stage = stages[i];
                string? compiler = HlslToolchain.CompilerFor(stage.Profile, options.Compiler);
                if (compiler == null)
                {
                    missing = true;
                    complete = false;
                    string message = HlslToolchain.MissingMessage(stage.Profile, options.Compiler);
                    if (reported.Add(message)) diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.BuildErrorId, message));
                    continue;
                }

                string compiled = Path.Combine(emit.OutputDirectory, shader.Name + (stage.Stage == ShaderStage.Vertex ? ".vs.cso" : ".ps.cso"));
                var build = new HlslStageBuild(shader.SourceFile, stage.Profile, stage.EntryPoint, compiled) { Debug = options.Debug };
                ProcessResult result = HlslToolchain.Compile(compiler, build);
                if (!result.Success || !File.Exists(compiled))
                {
                    complete = false;
                    string said = result.TimedOut ? "the compiler did not finish within the time limit" : result.Output.Trim();
                    diagnostics.Add(CompilerDiagnostic.Error(HlslCompiler.BuildErrorId,
                        $"{Path.GetFileName(compiler)} did not compile the {(stage.Stage == ShaderStage.Vertex ? "vertex" : "pixel")} function '{stage.EntryPoint}' of shader '{shader.Name}' for {stage.Profile}:{Environment.NewLine}{said}"));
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

                files.Add(compiled);
                stage.CompiledFile = Path.GetFileName(compiled);
                stages[i] = stage;
                if (stage.Stage == ShaderStage.Vertex) shader.VertexFile = compiled;
                else shader.PixelFile = compiled;
            }

            metadata.Stages = stages;
            shader.Metadata = metadata;
            if (complete) ShaderMetadataWriter.Write(metadata, shader.MetadataFile);
        }
        return new HlslBuildResult(diagnostics, files, missing);
    }
}
