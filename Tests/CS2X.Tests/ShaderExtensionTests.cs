using System.Text.RegularExpressions;
using CS2X.Analyzer.GLSL;
using CS2X.Core;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The extensions of the shader targets that stand for something outside CS2X
/// ("--target-extension"; AGENTS.md): an extension of GLSL that gives an old version what later
/// versions have always, and a type a device computes with only where it has a feature for it.
/// Each is off until it is named, a use without it is an error of the build that names it, and
/// with it the shader is written by the specification of the extension. The limits of GLSL ES
/// 1.00, the third kind, are in <see cref="GlslTargetTests"/>.
///
/// The shaders with an extension of GLSL are read by glslang where it knows the extension, and
/// compiled by the OpenGL driver of this machine where the driver has it
/// (<see cref="GlslTargetTests.The_reference_compiler_takes_every_shader"/> and the test of the
/// driver there, which have Extensions/Gles and Extensions/Old among their projects).
/// </summary>
public sealed class ShaderExtensionTests
{
    /// <summary>The extensions of the target glsl, in the order they are listed in. The owner agreed every name.</summary>
    public static readonly string[] GlslNames =
    {
        "gles-dynamic-loop", "gles-while-loop", "gles-dynamic-index",
        "gles-derivatives", "gles-texture-lod", "gles-frag-depth", "gles-draw-buffers", "gles-texture-3d", "gles-geometry", "gles-tessellation",
        "opengl-texture-lod", "opengl-gpu-shader4",
        "vulkan-double", "vulkan-geometry", "vulkan-tessellation", "vulkan-mesh-shader", "vulkan-ray-query", "vulkan-ray-tracing",
        "vulkan-vertex-stores", "vulkan-fragment-stores", "opengl-vertex-storage"
    };

    /// <summary>The extensions of the target hlsl.</summary>
    public static readonly string[] HlslNames = { "d3d-double", "d3d-int64", "vulkan-double", "vulkan-int64", "vulkan-geometry", "vulkan-tessellation", "d3d-mesh-shader", "vulkan-mesh-shader", "d3d-ray-tracing", "vulkan-ray-query", "vulkan-ray-tracing", "d3d-work-graphs", "vulkan-vertex-stores", "vulkan-fragment-stores" };

    /// <summary>The extension of GLSL each name of CS2X stands for.</summary>
    private static readonly Dictionary<string, string> OfGlsl = new(StringComparer.Ordinal)
    {
        ["gles-derivatives"] = "GL_OES_standard_derivatives",
        ["gles-texture-lod"] = "GL_EXT_shader_texture_lod",
        ["gles-frag-depth"] = "GL_EXT_frag_depth",
        ["gles-draw-buffers"] = "GL_EXT_draw_buffers",
        ["gles-texture-3d"] = "GL_OES_texture_3D",
        ["gles-geometry"] = "GL_EXT_geometry_shader",
        ["gles-tessellation"] = "GL_EXT_tessellation_shader",
        ["opengl-texture-lod"] = "GL_ARB_shader_texture_lod",
        ["opengl-gpu-shader4"] = "GL_EXT_gpu_shader4"
    };

    private static readonly Regex Mark = new(@"//\s*extension:\s*(?<names>[a-z0-9\- ]+?)\s*$", RegexOptions.Compiled);
    private static readonly Regex Hint = new(@" Do without it, or add '--target-extension (?<name>[a-z0-9\-]+)', which writes it with '#extension (?<gl>GL_\w+) : require', for the hardware that has the extension\.$", RegexOptions.Compiled);

    [Fact]
    public void The_shader_targets_have_the_extensions_that_were_agreed()
    {
        Assert.Equal(GlslNames, GlslExtensions.All.Select(each => each.Name));
        Assert.Equal(GlslNames, GlslCompiler.Target.Extensions.Select(each => each.Name));
        Assert.Equal(HlslNames, HlslExtensions.All.Select(each => each.Name));
        Assert.Equal(HlslNames, HlslCompiler.Target.Extensions.Select(each => each.Name));

        // The analyzer is silent for exactly what an extension gives the version of the build, so its table of the
        // versions (ShaderExtensions.IsFor) and the one of the command line (TargetExtension.Standards) say the same.
        foreach (string name in OfGlsl.Keys)
        {
            TargetExtension extension = Assert.Single(GlslExtensions.All, each => each.Name == name);
            Assert.EndsWith(", by " + OfGlsl[name], extension.Description);
            foreach (GlslVersion version in GlslVersion.All)
            {
                Assert.True(extension.Standards.Contains(version.Name) == ShaderExtensions.IsFor(name, version.Es, version.Number), $"{name}, {version.Name}");
            }
        }
        Assert.All(GlslVersion.All, version => Assert.False(ShaderExtensions.IsFor("gles-while-loop", version.Es, version.Number)));

        // A feature of a device is for one graphics API, and the two for Direct3D for the versions of HLSL that have the type.
        Assert.Equal(new[] { "vulkan" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-double").Apis);
        Assert.Equal(new[] { "vulkan" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-geometry").Apis);
        Assert.Equal(new[] { "gles" }, Assert.Single(GlslExtensions.All, each => each.Name == "gles-geometry").Apis);
        Assert.Equal(new[] { "vulkan" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-tessellation").Apis);
        Assert.Equal(new[] { "gles" }, Assert.Single(GlslExtensions.All, each => each.Name == "gles-tessellation").Apis);
        Assert.Equal(new[] { "vulkan" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-mesh-shader").Apis);
        Assert.Equal(new[] { "glsl-4.50", "glsl-4.60" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-mesh-shader").Standards);
        Assert.Equal(new[] { "vulkan" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-ray-query").Apis);
        Assert.Equal(new[] { "glsl-4.60" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-ray-query").Standards);
        Assert.Equal(new[] { "vulkan" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-ray-tracing").Apis);
        Assert.Equal(new[] { "glsl-4.60" }, Assert.Single(GlslExtensions.All, each => each.Name == "vulkan-ray-tracing").Standards);
        Assert.Equal(new[] { "d3d", "d3d", "vulkan", "vulkan", "vulkan", "vulkan", "d3d", "vulkan", "d3d", "vulkan", "vulkan", "d3d", "vulkan", "vulkan" }, HlslExtensions.All.Select(each => Assert.Single(each.Apis)));
        foreach (string name in new[] { "d3d-mesh-shader", "vulkan-mesh-shader" })
        {
            Assert.Equal(HlslTestEnvironment.StandardsFrom(6, 5).OrderBy(each => each, StringComparer.Ordinal), HlslExtensions.Find(name)!.Standards.OrderBy(each => each, StringComparer.Ordinal));
        }
        // HLSL 6.3 is the first that traces rays: the stages of ray tracing, and from 6.5 on a ray a function traces itself.
        foreach (string name in new[] { "d3d-ray-tracing", "vulkan-ray-tracing", "vulkan-ray-query" })
        {
            Assert.Equal(HlslTestEnvironment.StandardsFrom(6, 3).OrderBy(each => each, StringComparer.Ordinal), HlslExtensions.Find(name)!.Standards.OrderBy(each => each, StringComparer.Ordinal));
        }
        // HLSL 6.8 is the first with work graphs.
        Assert.Equal(HlslTestEnvironment.StandardsFrom(6, 8).OrderBy(each => each, StringComparer.Ordinal), HlslExtensions.Find("d3d-work-graphs")!.Standards.OrderBy(each => each, StringComparer.Ordinal));
        Assert.Equal(HlslTestEnvironment.StandardsFrom(5, 0).OrderBy(name => name, StringComparer.Ordinal), HlslExtensions.Find("d3d-double")!.Standards.OrderBy(name => name, StringComparer.Ordinal));
        Assert.Equal(HlslTestEnvironment.StandardsFrom(6, 0).OrderBy(name => name, StringComparer.Ordinal), HlslExtensions.Find("D3D-Int64")!.Standards.OrderBy(name => name, StringComparer.Ordinal));
        Assert.Empty(HlslExtensions.Find("vulkan-int64")!.Standards);
    }

    /// <summary>
    /// Every line of Extensions/Gles and Extensions/Old marked "extension:" is an error of a
    /// build for the old version without the extension the mark names, once for each time it
    /// names it, and no other line is. The error says which extension of GLSL has it and which
    /// name turns it on.
    /// </summary>
    [Theory]
    [InlineData("Extensions/Gles", "glsl-es-1.00", "")]
    [InlineData("Extensions/Gles", "glsl-es-1.00", "gles-derivatives")]
    [InlineData("Extensions/Gles", "glsl-es-1.00", "gles-texture-lod,gles-texture-3d")]
    [InlineData("Extensions/Gles", "glsl-es-1.00", "gles-frag-depth,gles-draw-buffers,gles-derivatives")]
    [InlineData("Extensions/Gles", "glsl-es-1.00", "gles-derivatives,gles-texture-lod,gles-frag-depth,gles-texture-3d")]
    [InlineData("Extensions/Old", "glsl-1.10", "")]
    [InlineData("Extensions/Old", "glsl-1.20", "")]
    [InlineData("Extensions/Old", "glsl-1.10", "opengl-texture-lod")]
    [InlineData("Extensions/Old", "glsl-1.20", "opengl-gpu-shader4")]
    public void An_old_version_refuses_what_an_extension_of_GLSL_gives_until_it_is_named(string project, string version, string names)
    {
        string[] on = names.Split(',', StringSplitOptions.RemoveEmptyEntries);
        string file = Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs");
        string[] lines = File.ReadAllLines(file);
        var expected = new List<string>();
        var marks = new Dictionary<int, string[]>();
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Mark.Match(lines[i]);
            if (!match.Success) continue;
            marks[i + 1] = match.Groups["names"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            expected.AddRange(marks[i + 1].Where(name => !on.Contains(name)));
        }
        // The project has every extension of its version on some line.
        Assert.Equal((project == "Extensions/Gles" ? GlslTestEnvironment.GlesExtensions : GlslTestEnvironment.OldExtensions).OrderBy(name => name, StringComparer.Ordinal),
            marks.Values.SelectMany(each => each).Distinct().OrderBy(name => name, StringComparer.Ordinal));
        Assert.NotEmpty(expected);

        GlslCompileResult result = GlslTestEnvironment.TranspileWith(project, version, on);
        Assert.Null(result.Emit);
        var actual = new List<string>();
        foreach (CompilerDiagnostic diagnostic in result.Diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            Assert.Equal(GlslCompiler.EmitErrorId, diagnostic.Id);
            Assert.StartsWith("Shader 'Extensions.", diagnostic.Message);
            Match hint = Hint.Match(diagnostic.Message);
            Assert.True(hint.Success, diagnostic.Message);
            string name = hint.Groups["name"].Value;
            Assert.Equal(OfGlsl[name], hint.Groups["gl"].Value);
            Assert.Contains($" {GlslTestEnvironment.Find(version).DisplayName} has that by the extension {OfGlsl[name]} only, which not all graphics hardware has.", diagnostic.Message);
            actual.Add(name);
            // What is used in a function is reported at its line; a field of a struct or of the shader has none.
            if (diagnostic.Line == 0) continue;
            Assert.Equal(file, Path.GetFullPath(diagnostic.File!), ignoreCase: true);
            Assert.True(marks.TryGetValue(diagnostic.Line, out string[]? marked) && marked.Contains(name), $"line {diagnostic.Line} is not marked for {name}: {diagnostic.Message}");
        }
        expected.Sort(StringComparer.Ordinal);
        actual.Sort(StringComparer.Ordinal);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GLSL_ES_1_00_asks_for_an_extension_in_the_stage_that_uses_it()
    {
        const string project = "Extensions/Gles";
        string vertex = GlslTestEnvironment.Source(project, "Extended", ShaderStage.Vertex, GlslTestEnvironment.Es100);
        string pixel = GlslTestEnvironment.Source(project, "Extended", ShaderStage.Pixel, GlslTestEnvironment.Es100);

        // The lines follow the version, before anything of the language, in the order of their names.
        Assert.Matches(@"^#version 100\n//[^\n]*\n#extension GL_EXT_frag_depth : require\n#extension GL_EXT_shader_texture_lod : require\n#extension GL_OES_standard_derivatives : require\n#extension GL_OES_texture_3D : require\n\n", pixel);
        Assert.Equal(new[] { "GL_EXT_frag_depth", "GL_EXT_shader_texture_lod", "GL_OES_standard_derivatives", "GL_OES_texture_3D" }, GlslTestEnvironment.Asks(pixel));
        // The vertex function reads levels, which GLSL ES 1.00 has for a vertex shader, and has the 3D texture.
        Assert.Equal(new[] { "GL_OES_texture_3D" }, GlslTestEnvironment.Asks(vertex));

        // What is written is what each extension names.
        Assert.Contains("    vec2 slope = dFdx(uv) + dFdy(uv);\n", pixel);
        Assert.Contains("    float width = fwidth(input_.UV.x);\n", pixel);
        Assert.Contains("    return texture2DGradEXT(Diffuse, uv, slope, slope);\n", pixel);
        Assert.Contains("texture2DLodEXT(Diffuse, input_.UV, 1.0);\n", pixel);
        Assert.Contains("textureCubeLodEXT(Sky, around, 2.0);\n", pixel);
        Assert.Contains("textureCubeGradEXT(Sky, around, around * width, around * width);\n", pixel);
        Assert.Contains("texture3D(Volume, around);\n", pixel);
        Assert.Contains("uniform sampler3D Volume;\n", pixel);
        Assert.Contains("precision highp sampler3D;\n", pixel);
        Assert.Contains("    gl_FragColor = stage_output.Color;\n    gl_FragDepthEXT = stage_output.Depth;\n", pixel);
        Assert.Contains("texture2DLod(Diffuse, input_.UV, 0.0).x + textureCubeLod(Sky, input_.Position, 1.0).x;\n", vertex);
        Assert.Contains("texture3DLod(Volume, vec3(input_.UV, 0.0), 0.0).x + Base(input_.UV);\n", vertex);
        Assert.DoesNotContain("EXT(", vertex);
        // A function both stages call is written for each with the function of its stage.
        Assert.Contains("float Base(vec2 uv)\n{\n    return texture2DLod(Diffuse, uv, 3.0).x;\n}\n", vertex);
        Assert.Contains("float Base(vec2 uv)\n{\n    return texture2DLodEXT(Diffuse, uv, 3.0).x;\n}\n", pixel);

        // More than one color is gl_FragData, and the stage that has none of it asks for nothing.
        string colors = GlslTestEnvironment.Source(project, "Buffers", ShaderStage.Pixel, GlslTestEnvironment.Es100);
        Assert.Equal(new[] { "GL_EXT_draw_buffers" }, GlslTestEnvironment.Asks(colors));
        Assert.Contains("    gl_FragData[0] = stage_output.Color;\n    gl_FragData[1] = stage_output.Bright;\n", colors);
        Assert.DoesNotContain("gl_FragColor", colors);
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(project, "Buffers", ShaderStage.Vertex, GlslTestEnvironment.Es100)));

        // GLSL ES 3.00 and GLSL 1.30 have all of it always: no extension is named, none is asked for, and the names are those of the language.
        foreach (string later in new[] { "glsl-es-3.00", "glsl-1.30", "glsl-4.50" })
        {
            Assert.Empty(GlslTestEnvironment.Extensions(project, later));
            string source = GlslTestEnvironment.Source(project, "Extended", ShaderStage.Pixel, later);
            Assert.DoesNotContain("#extension", source);
            Assert.DoesNotContain("EXT", source);
            Assert.Contains("    return textureGrad(Diffuse, uv, slope, slope);\n", source);
            Assert.Contains("textureLod(Sky, around, 2.0);\n", source);
            Assert.Contains("texture(Volume, around);\n", source);
            Assert.Contains("    gl_FragDepth = stage_output.Depth;\n", source);
            Assert.Contains("    out_Bright = stage_output.Bright;\n", GlslTestEnvironment.Source(project, "Buffers", ShaderStage.Pixel, later));
        }
    }

    [Theory]
    [InlineData("glsl-1.10", "110")]
    [InlineData("glsl-1.20", "120")]
    public void GLSL_1_10_and_1_20_ask_for_an_extension_in_the_stage_that_uses_it(string version, string number)
    {
        const string project = "Extensions/Old";
        Assert.Equal(GlslTestEnvironment.OldExtensions, GlslTestEnvironment.Extensions(project, version));
        string vertex = GlslTestEnvironment.Source(project, "Lod", ShaderStage.Vertex, version);
        string pixel = GlslTestEnvironment.Source(project, "Lod", ShaderStage.Pixel, version);
        Assert.Matches(@"^#version " + number + @"\n//[^\n]*\n#extension GL_ARB_shader_texture_lod : require\n\n", pixel);
        Assert.Equal(new[] { "GL_ARB_shader_texture_lod" }, GlslTestEnvironment.Asks(pixel));
        // The vertex function reads with slopes, which only the extension has; its levels are of the language.
        Assert.Equal(new[] { "GL_ARB_shader_texture_lod" }, GlslTestEnvironment.Asks(vertex));

        // GL_ARB_shader_texture_lod: the functions with a level keep their names, and those with slopes end in ARB.
        Assert.Contains("    vec4 color = texture2DLod(Diffuse, input_.UV, 1.0);\n", pixel);
        Assert.Contains("texture2DGradARB(Diffuse, input_.UV, slope, slope);\n", pixel);
        Assert.Contains("textureCubeLod(Sky, around, 2.0);\n", pixel);
        Assert.Contains("textureCubeGradARB(Sky, around, around, around);\n", pixel);
        Assert.Contains("texture3DLod(Volume, around, 0.0);\n", pixel);
        Assert.Contains("texture3DGradARB(Volume, around, around, around);\n", pixel);
        Assert.Contains("texture2DGradARB(Diffuse, input_.UV, input_.UV, input_.UV).x;\n", vertex);

        // GL_EXT_gpu_shader4: the operators of bits, the numbers of the vertex and the instance, and a texel by its number.
        string numbered = GlslTestEnvironment.Source(project, "Bits", ShaderStage.Vertex, version);
        string bits = GlslTestEnvironment.Source(project, "Bits", ShaderStage.Pixel, version);
        Assert.Equal(new[] { "GL_EXT_gpu_shader4" }, GlslTestEnvironment.Asks(numbered));
        Assert.Equal(new[] { "GL_EXT_gpu_shader4" }, GlslTestEnvironment.Asks(bits));
        Assert.Contains("(in_Position, in_UV, gl_VertexID, gl_InstanceID);\n", numbered);
        Assert.Contains("    return texelFetch2D(t, x1.xy, x1.z);\n", bits);
        Assert.Contains("    return texelFetch3D(t, x1.xyz, x1.w);\n", bits);
        Assert.Contains("    int low = value & Mask;\n    low |= value << 2;\n    return (low ^ (~value)) >> 1;\n", bits);
        // No unsigned integer: the extension has the type and no conversion to or from it.
        Assert.DoesNotContain("unsigned", bits);

        // GLSL 1.40 has all of it always.
        Assert.Empty(GlslTestEnvironment.Extensions(project, "glsl-1.40"));
        string later = GlslTestEnvironment.Source(project, "Bits", ShaderStage.Pixel, "glsl-1.40");
        Assert.DoesNotContain("#extension", later);
        Assert.Contains("    return texelFetch(t, x1.xy, x1.z);\n", later);
        Assert.Contains("texture3DGradARB".Replace("texture3DGradARB", "textureGrad(Volume, around, around, around)"), GlslTestEnvironment.Source(project, "Lod", ShaderStage.Pixel, "glsl-1.40"));
    }

    [Fact]
    public void A_shader_glslang_cannot_read_is_written_unchecked_with_a_warning()
    {
        // glslang knows neither GL_EXT_gpu_shader4 nor GL_EXT_draw_buffers in GLSL ES 1.00. A build has it read every
        // shader it can, writes the one it cannot as it is, and says so: the driver is then the first to compile it.
        string glslang = Path.GetFileName(GlslTestEnvironment.Glslang());
        GlslBuildResult gles = GlslTestEnvironment.Build("Extensions/Gles", GlslTestEnvironment.Es100);
        Assert.True(gles.Success, string.Join("\n", gles.Diagnostics));
        CompilerDiagnostic warning = Assert.Single(gles.Diagnostics);
        Assert.Equal(CompilerDiagnosticSeverity.Warning, warning.Severity);
        Assert.Equal(GlslCompiler.BuildErrorId, warning.Id);
        Assert.Equal($"shader 'Buffers' is written unchecked: {glslang}, the reference compiler of GLSL, does not know the extension GL_EXT_draw_buffers the shader asks for (--target-extension). The driver is the first to compile it.", warning.Message);
        foreach (string shader in new[] { "Extended", "Buffers" })
        {
            ShaderBinary binary = GlslTestEnvironment.Binary("Extensions/Gles", shader, GlslTestEnvironment.Es100);
            Assert.True(binary.TryGetProgram(ShaderStage.Pixel, out byte[] code));
            Assert.Equal(GlslTestEnvironment.Source("Extensions/Gles", shader, ShaderStage.Pixel, GlslTestEnvironment.Es100), System.Text.Encoding.UTF8.GetString(code));
        }

        GlslBuildResult old = GlslTestEnvironment.Build("Extensions/Old", "glsl-1.20");
        Assert.True(old.Success, string.Join("\n", old.Diagnostics));
        Assert.Equal($"shader 'Bits' is written unchecked: {glslang}, the reference compiler of GLSL, does not know the extension GL_EXT_gpu_shader4 the shader asks for (--target-extension). The driver is the first to compile it.",
            Assert.Single(old.Diagnostics).Message);
    }

    [Fact]
    public void What_no_extension_gives_an_old_version_stays_an_error_of_the_version()
    {
        // GL_OES_texture_3D has a level of a 3D texture for a vertex shader only, and GL_EXT_shader_texture_lod has no
        // function for a 3D texture: a level of one in a pixel function of GLSL ES 1.00 is in no extension.
        const string changed = "Gles-level-of-a-volume";
        HlslTestEnvironment.ChangedProject("Extensions/Gles", changed, line => line.Replace("Volume.Sample(Linear, around)", "Volume.SampleLevel(Linear, around, 0f)"));
        GlslCompileResult level = GlslTestEnvironment.TranspileWith(changed, GlslTestEnvironment.Es100, GlslTestEnvironment.GlesExtensions);
        Assert.Null(level.Emit);
        CompilerDiagnostic refused = Assert.Single(level.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, refused.Id);
        Assert.Equal("Shader 'Extensions.Extended': in 'Extended.Pixel': 'Texture3D.SampleLevel' is used in a pixel function. GLSL ES 1.00 does not have it in a pixel function, " +
            "and no extension CS2X writes gives it: GLSL has it from 1.30 on and GLSL ES from 3.00 on.", refused.Message);
        Assert.Equal(79, refused.Line);

        // Its slopes, the operators of bits and a texel by its number are in none either: the analyzer reports those, as
        // it does everything a version lacks. Extensions/Old has them.
        GlslCompileResult old = GlslTestEnvironment.TranspileWith("Extensions/Old", GlslTestEnvironment.Es100, GlslTestEnvironment.GlesExtensions);
        Assert.Null(old.Emit);
        string[] reported = old.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => { Assert.Equal("CS2X1054", diagnostic.Id); return diagnostic.Message; }).ToArray();
        Assert.Contains(reported, message => message.StartsWith("'Texture3D.SampleGrad(SamplerState, Float3, Float3, Float3)' needs GLSL 1.30 or GLSL ES 3.00", StringComparison.Ordinal));
        Assert.Contains(reported, message => message.StartsWith("An operator on the bits of an integer (&, |, ^, ~, <<, >>) needs GLSL 1.30 or GLSL ES 3.00", StringComparison.Ordinal));
        Assert.Contains(reported, message => message.StartsWith("'Texture2D.Load(Int3)' needs GLSL 1.30 or GLSL ES 3.00", StringComparison.Ordinal));
        Assert.DoesNotContain(reported, message => message.Contains("SampleLevel", StringComparison.Ordinal));

        // GLSL 1.30 has everything of GL_EXT_gpu_shader4 but the number of the instance, which is of GLSL 1.40.
        GlslCompileResult third = GlslTestEnvironment.TranspileWith("Extensions/Old", "glsl-1.30");
        Assert.Equal("Shader 'Extensions.Bits': the semantic 'SV_InstanceID' is used. GLSL 1.30 has no number of the instance: GLSL has gl_InstanceID from 1.40 on and GLSL ES from 3.00 on.",
            Assert.Single(third.Diagnostics, diagnostic => diagnostic.IsError).Message);

        // An unsigned integer is in no extension CS2X writes: GL_EXT_gpu_shader4 has no conversion to or from one.
        HlslTestEnvironment.ChangedProject("Extensions/Old", "Old-unsigned", line => line.Replace("public int Mask;", "public uint Mask;").Replace("int low = value & Mask;", "int low = value & (int)Mask;"));
        GlslCompileResult unsigned = GlslTestEnvironment.TranspileWith("Old-unsigned", "glsl-1.20", GlslTestEnvironment.OldExtensions);
        Assert.Null(unsigned.Emit);
        Assert.Contains(unsigned.Diagnostics, diagnostic => diagnostic.Id == "CS2X1054" && diagnostic.Message.StartsWith("'uint' needs GLSL 1.30 or GLSL ES 3.00", StringComparison.Ordinal));
    }

    [Fact]
    public void An_extension_of_another_version_or_another_API_is_refused()
    {
        foreach (string name in OfGlsl.Keys)
        {
            TargetExtension extension = GlslExtensions.Find(name)!;
            foreach (string version in GlslTestEnvironment.Versions())
            {
                var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(version) };
                options.Extensions.Add(name);
                string? problem = GlslCompiler.CannotBuild(options);
                if (extension.Standards.Contains(version))
                {
                    Assert.Null(problem);
                    continue;
                }
                // An extension of OpenGL ES alone (gles-geometry) is first of all none of a build for OpenGL.
                if (extension.Apis.Contains("gles") && !options.Version.Es)
                {
                    Assert.StartsWith($"extension '{name}' (--target-extension) is for OpenGL ES alone, and the build is for opengl-{options.Version.ApiMajor}.{options.Version.ApiMinor} (OpenGL {options.Version.ApiMajor}.{options.Version.ApiMinor}). It allows {extension.Description}: {extension.Elsewhere}.", problem);
                    continue;
                }
                string its = extension.Standards.Count == 1 ? extension.Standards[0] : "glsl-1.10 and glsl-1.20";
                Assert.Equal($"extension '{name}' (--target-extension) is for {its} alone, and the build is for {version}. It allows {extension.Description}: {extension.Elsewhere}.", problem);
            }
        }

        // A feature of a device of Vulkan is none of OpenGL, which has doubles always from OpenGL 4.0 on.
        var open = new GlslEmitterOptions { Version = GlslTestEnvironment.Find("glsl-4.50") };
        open.Extensions.Add("vulkan-double");
        Assert.Equal("extension 'vulkan-double' (--target-extension) is for Vulkan alone, and the build is for opengl-4.5 (OpenGL 4.5). It allows 'double', which a Vulkan device computes with only where it has the feature shaderFloat64: " +
            "OpenGL 4.0 and later compute with doubles always, and no version of OpenGL ES does.", GlslCompiler.CannotBuild(open));
        var vulkan = new GlslEmitterOptions { Version = GlslTestEnvironment.Find("glsl-4.50"), Api = ShaderApi.Vulkan };
        vulkan.Extensions.Add("Vulkan-Double");
        Assert.Null(GlslCompiler.CannotBuild(vulkan));

        // The target hlsl: each feature under the name of the graphics API of the build, and for the versions that have the type.
        string? Hlsl(string standard, ShaderApi api, string name)
        {
            var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(standard), Api = api };
            options.Extensions.Add(name);
            return HlslCompiler.CannotBuild(options);
        }
        Assert.Null(Hlsl("hlsl-5.0", ShaderApi.Direct3D, "d3d-double"));
        Assert.Null(Hlsl("hlsl-6.0", ShaderApi.Direct3D, "D3D-INT64"));
        Assert.Null(Hlsl("hlsl-6.0", ShaderApi.Vulkan, "vulkan-double"));
        Assert.Null(Hlsl("hlsl-6.0", ShaderApi.Vulkan, "vulkan-int64"));
        Assert.StartsWith("extension 'd3d-double' (--target-extension) is for hlsl-5.0 and later alone, and the build is for hlsl-4.1. ", Hlsl("hlsl-4.1", ShaderApi.Direct3D, "d3d-double"));
        Assert.StartsWith("extension 'd3d-int64' (--target-extension) is for hlsl-6.0 and later alone, and the build is for hlsl-5.1. ", Hlsl("hlsl-5.1", ShaderApi.Direct3D, "d3d-int64"));
        Assert.StartsWith("extension 'd3d-double' (--target-extension) is for Direct3D alone, and the build is for vulkan-1.0 (Vulkan 1.0). ", Hlsl("hlsl-6.0", ShaderApi.Vulkan, "d3d-double"));
        Assert.StartsWith("extension 'vulkan-int64' (--target-extension) is for Vulkan alone, and the build is for d3d-12 (Direct3D 12). ", Hlsl("hlsl-6.0", ShaderApi.Direct3D, "vulkan-int64"));
        Assert.Equal("unknown extension 'd3d-half' (--target-extension). The extensions of the target hlsl are: d3d-double, d3d-int64, vulkan-double, vulkan-int64, vulkan-geometry, vulkan-tessellation, d3d-mesh-shader, vulkan-mesh-shader, d3d-ray-tracing, vulkan-ray-query, vulkan-ray-tracing, d3d-work-graphs, vulkan-vertex-stores, vulkan-fragment-stores.", Hlsl("hlsl-6.0", ShaderApi.Direct3D, "d3d-half"));
    }

    // ---------------------------------------------------------------------------------------------
    // The features of a device: double and the integers of 64 bits
    // ---------------------------------------------------------------------------------------------

    private static HlslCompileResult Hlsl(string project, string standard, ShaderApi api, params string[] extensions)
    {
        var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(standard), Api = api };
        foreach (string extension in extensions) options.Extensions.Add(extension);
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, $"extensions-{project}-{standard}-{api}-{(extensions.Length == 0 ? "nothing" : string.Join("-", extensions))}".ToLowerInvariant());
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        return HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(project), output, options);
    }

    private const string AskTheDevice = ", which builds it for the devices that have the feature: the program has to ask the device for it.";

    [Fact]
    public void HLSL_has_a_double_only_with_the_extension_of_its_graphics_API()
    {
        // Arrays has a double from HLSL 5.0 on. fxc and dxc compile it without a word, and a device without the feature
        // does not create the shader: so a build has the type only when the command line asks for it.
        foreach (string standard in new[] { "hlsl-5.0", "hlsl-6.0" })
        {
            HlslCompileResult refused = Hlsl("Arrays", standard, ShaderApi.Direct3D);
            Assert.Null(refused.Emit);
            CompilerDiagnostic error = Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError);
            Assert.Equal(HlslCompiler.EmitErrorId, error.Id);
            Assert.Equal("Shader 'Demo.Arrays': a double is used. Direct3D computes with it only on a device that has the feature for doubles (D3D11_FEATURE_DOUBLES of Direct3D 11, DoublePrecisionFloatShaderOps of Direct3D 12), " +
                "which not all graphics hardware has. Use float, or add '--target-extension d3d-double'" + AskTheDevice, error.Message);

            HlslCompileResult built = Hlsl("Arrays", standard, ShaderApi.Direct3D, "d3d-double");
            Assert.True(built.Success, string.Join("\n", built.Diagnostics));
            Assert.Contains("double", File.ReadAllText(Assert.Single(built.Emit!.Shaders, shader => shader.Name == "Arrays").SourceFile));
        }

        // For Vulkan the feature is shaderFloat64, under its own name.
        HlslCompileResult vulkan = Hlsl("Arrays", "hlsl-6.0", ShaderApi.Vulkan);
        Assert.Equal("Shader 'Demo.Arrays': a double is used. Vulkan computes with it only on a device that has the feature shaderFloat64, which not all graphics hardware has. " +
            "Use float, or add '--target-extension vulkan-double'" + AskTheDevice, Assert.Single(vulkan.Diagnostics, diagnostic => diagnostic.IsError).Message);
        Assert.True(Hlsl("Arrays", "hlsl-6.0", ShaderApi.Vulkan, "vulkan-double").Success);

        // A version without the type has nothing to ask for: Arrays has a float there, and builds as it did.
        Assert.True(Hlsl("Arrays", "hlsl-4.0", ShaderApi.Direct3D).Success);
        Assert.True(Hlsl("Simple", "hlsl-6.0", ShaderApi.Direct3D).Success);
    }

    [Fact]
    public void HLSL_has_an_integer_of_64_bits_only_with_the_extension_of_its_graphics_API()
    {
        // Long is all about long and ulong, and has a double as well: each type needs its name.
        HlslCompileResult refused = Hlsl("Long", "hlsl-6.0", ShaderApi.Direct3D, "d3d-double");
        Assert.Null(refused.Emit);
        Assert.Equal("Shader 'Wide.Long': an integer of 64 bits is used (long, ulong). Direct3D computes with it only on a device that has the feature Int64ShaderOps, which not all graphics hardware has. " +
            "Use int or uint, or add '--target-extension d3d-int64'" + AskTheDevice, Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError).Message);
        Assert.Contains("add '--target-extension d3d-double'", Assert.Single(Hlsl("Long", "hlsl-6.0", ShaderApi.Direct3D, "d3d-int64").Diagnostics, diagnostic => diagnostic.IsError).Message);
        HlslCompileResult built = Hlsl("Long", "hlsl-6.0", ShaderApi.Direct3D, "d3d-int64", "d3d-double");
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Contains("int64_t", File.ReadAllText(Assert.Single(built.Emit!.Shaders).SourceFile));

        HlslCompileResult vulkan = Hlsl("Long", "hlsl-6.0", ShaderApi.Vulkan, "vulkan-double");
        Assert.Equal("Shader 'Wide.Long': an integer of 64 bits is used (long, ulong). Vulkan computes with it only on a device that has the feature shaderInt64, which not all graphics hardware has. " +
            "Use int or uint, or add '--target-extension vulkan-int64'" + AskTheDevice, Assert.Single(vulkan.Diagnostics, diagnostic => diagnostic.IsError).Message);
        Assert.True(Hlsl("Long", "hlsl-6.0", ShaderApi.Vulkan, "vulkan-double", "vulkan-int64").Success);
    }

    [Fact]
    public void GLSL_for_Vulkan_has_a_double_only_with_its_extension()
    {
        // OpenGL 4.0 and later compute with doubles always: Arrays is built for it without a name.
        Assert.Empty(GlslTestEnvironment.Extensions("Arrays", "glsl-4.50"));
        Assert.Contains("double", GlslTestEnvironment.Source("Arrays", "Arrays", ShaderStage.Pixel, "glsl-4.50"));

        // Vulkan has them as a feature of a device (shaderFloat64).
        var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find("glsl-4.50"), Api = ShaderApi.Vulkan };
        string output = Path.Combine(GlslTestEnvironment.ArtifactsDirectory, "extensions-arrays-vulkan-nothing");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        GlslCompileResult refused = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Arrays"), output, options);
        Assert.Null(refused.Emit);
        CompilerDiagnostic error = Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, error.Id);
        Assert.Equal("Shader 'Demo.Arrays': a double is used. Vulkan computes with it only on a device that has the feature shaderFloat64, which not all graphics hardware has. " +
            "Use float, or add '--target-extension vulkan-double'" + AskTheDevice, error.Message);

        Assert.Equal(new[] { "vulkan-double" }, GlslTestEnvironment.Extensions("Arrays", "glsl-4.50", ShaderApi.Vulkan));
        string source = GlslTestEnvironment.Source("Arrays", "Arrays", ShaderStage.Pixel, "glsl-4.50", ShaderApi.Vulkan);
        Assert.Contains("double", source);
        // Nothing in the shader differs: a feature of a device is no extension of GLSL.
        Assert.DoesNotContain("#extension", source);
    }
}
