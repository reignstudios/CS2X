using CS2X.Core;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Geometry functions: a method marked [Geometry(MaxVertexCount = n)] that reads the vertices of
/// one primitive, as the vertex function of its shader returns them, and appends the vertices of
/// new ones to a stream. HLSL and GLSL have them, and the Metal Shading Language has none, so
/// the Metal core library has neither the attribute nor the streams.
///
/// Tests/Shaders/Geometry has seven shaders, one for each primitive a geometry function reads
/// and each kind of stream it writes to: Twice (a triangle to two triangles, with a constant
/// buffer and a loose constant), Flipped (an override), Sprites (a point to a strip of four
/// vertices, with the number of the primitive and a function it calls), Sides (a triangle to a
/// strip of lines), Ends (a line to points), Bent (a line with the points beside it) and Fins
/// (a triangle with the points beside it). They are also projects of the tests that go through
/// every shader project: glslang and the OpenGL driver in <see cref="GlslTargetTests"/>, and
/// the SPIR-V in <see cref="HlslVulkanTests"/> and <see cref="GlslVulkanTests"/>.
/// Tests/Shaders/GeometryDraw is the shader the devices draw with (<see cref="ShaderDeviceTests"/>).
/// </summary>
public class ShaderGeometryTests
{
    private const string Project = "Geometry";

    private static readonly (string Shader, int Vertices, ShaderPrimitive Reads, ShaderPrimitive Writes, int Most)[] All =
    {
        ("Twice", 3, ShaderPrimitive.Triangles, ShaderPrimitive.TriangleStrip, 6),
        ("Flipped", 3, ShaderPrimitive.Triangles, ShaderPrimitive.TriangleStrip, 6),
        ("Sprites", 1, ShaderPrimitive.Points, ShaderPrimitive.TriangleStrip, 4),
        ("Sides", 3, ShaderPrimitive.Triangles, ShaderPrimitive.LineStrip, 4),
        ("Ends", 2, ShaderPrimitive.Lines, ShaderPrimitive.Points, 2),
        ("Bent", 4, ShaderPrimitive.LinesAdjacency, ShaderPrimitive.LineStrip, 2),
        ("Fins", 6, ShaderPrimitive.TrianglesAdjacency, ShaderPrimitive.TriangleStrip, 12)
    };

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    /// <summary>The shaders whose sources and metadata are held to files of the project.</summary>
    public static IEnumerable<TheoryDataRow<string>> Written()
    {
        foreach (string shader in new[] { "Twice", "Sprites" }) yield return new TheoryDataRow<string>(shader);
    }

    public static IEnumerable<TheoryDataRow<string, string, ShaderApi>> GlslWritten()
    {
        foreach (string shader in new[] { "Twice", "Sprites" })
        {
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-1.50", ShaderApi.OpenGL);
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-4.50", ShaderApi.Vulkan);
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-es-3.10", ShaderApi.OpenGL);
        }
    }

    public static IEnumerable<TheoryDataRow<string>> Shaders() => All.Select(each => new TheoryDataRow<string>(each.Shader));

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>HLSL: "[maxvertexcount(n)]" in front of the function, the primitive in front of the array of its vertices, and the stream as an "inout" parameter.</summary>
    [Theory]
    [MemberData(nameof(Written))]
    public void The_HLSL_of_a_geometry_function_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-4.0.hlsl"), HlslTestEnvironment.Source(Project, shader, "hlsl-4.0"));
    }

    /// <summary>
    /// GLSL: a source of its own, "&lt;Class&gt;.geom", which says once what the stage reads and
    /// writes. Its "main" makes the array of the vertices of what the vertex stage wrote, and a
    /// function of the stage appends a vertex. The pixel stage reads the names the geometry
    /// stage writes.
    /// </summary>
    [Theory]
    [MemberData(nameof(GlslWritten))]
    public void The_GLSL_of_a_geometry_function_is_the_expected_one(string shader, string version, ShaderApi api)
    {
        string name = $"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}";
        Assert.Equal(Expected(name + ".geom"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Geometry, version, api));
        Assert.Equal(Expected(name + ".frag"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Pixel, version, api));
    }

    [Theory]
    [MemberData(nameof(Written))]
    public void The_metadata_of_HLSL_says_what_a_geometry_function_is(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-4.0.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, "hlsl-4.0")));
        Assert.Equal(Expected($"{shader}.hlsl-6.0.vulkan.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, "hlsl-6.0", ShaderApi.Vulkan)));
    }

    [Theory]
    [MemberData(nameof(GlslWritten))]
    public void The_metadata_of_GLSL_says_what_a_geometry_function_is(string shader, string version, ShaderApi api)
    {
        Assert.Equal(Expected($"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.metadata.txt"), ShaderText.Describe(GlslTestEnvironment.Metadata(Project, shader, version, api)));
    }

    /// <summary>
    /// A shader with a geometry function has three stages, the geometry function between the
    /// two others, and the metadata says the primitive the function reads (which the length of
    /// its array says in C#), what it writes (the type of its stream) and the most vertices of
    /// one run, in both languages and for every graphics API.
    /// </summary>
    [Fact]
    public void The_metadata_has_the_primitives_and_the_most_vertices_in_both_languages()
    {
        foreach ((string shader, int _, ShaderPrimitive reads, ShaderPrimitive writes, int most) in All)
        {
            ShaderMetadata[] all =
            {
                HlslTestEnvironment.Metadata(Project, shader, "hlsl-4.0"),
                HlslTestEnvironment.Metadata(Project, shader, "hlsl-6.0", ShaderApi.Vulkan),
                GlslTestEnvironment.Metadata(Project, shader, "glsl-1.50"),
                GlslTestEnvironment.Metadata(Project, shader, "glsl-es-3.10"),
                GlslTestEnvironment.Metadata(Project, shader, "glsl-es-3.20"),
                GlslTestEnvironment.Metadata(Project, shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan)
            };
            foreach (ShaderMetadata metadata in all)
            {
                Assert.Equal(new[] { ShaderStage.Vertex, ShaderStage.Geometry, ShaderStage.Pixel }, metadata.Stages.Select(stage => stage.Stage));
                ShaderStageInfo stage = metadata.Stages[1];
                Assert.Equal((reads, writes, most), (stage.InputPrimitive, stage.OutputPrimitive, stage.MaxVertices));

                // The two other stages say nothing of primitives.
                Assert.All(new[] { metadata.Stages[0], metadata.Stages[2] }, other => Assert.Equal((ShaderPrimitive.None, ShaderPrimitive.None, 0), (other.InputPrimitive, other.OutputPrimitive, other.MaxVertices)));

                // What the vertex function returns is what the metadata lists as that: the geometry function reads it.
                Assert.Equal(new[] { "Position", "UV", "Color" }, metadata.VertexOutputs.Select(element => element.Name));
            }
            Assert.Equal(("gs_4_0", "Geometry"), (all[0].Stages[1].Profile, all[0].Stages[1].EntryPoint));
            Assert.Equal(("gs_6_0", "Geometry"), (all[1].Stages[1].Profile, all[1].Stages[1].EntryPoint));
            Assert.Equal(("150 core", "main"), (all[2].Stages[1].Profile, all[2].Stages[1].EntryPoint));
        }

        // What the geometry function reads of the shader is marked as read by that stage: a constant buffer, a loose constant.
        foreach (ShaderMetadata metadata in new[] { HlslTestEnvironment.Metadata(Project, "Twice", "hlsl-4.0"), GlslTestEnvironment.Metadata(Project, "Twice", "glsl-1.50") })
        {
            Assert.Equal(ShaderStages.Geometry | ShaderStages.Pixel, Assert.Single(metadata.Constants, constant => constant.Name == "Tint").Stages);
            Assert.Equal(ShaderStages.Vertex | ShaderStages.Geometry, Assert.Single(metadata.ConstantBuffers).Stages);
            Assert.Equal(ShaderStages.Pixel, Assert.Single(metadata.Textures).Stages);
        }
    }

    /// <summary>What each language writes for the primitive a function reads and for the stream it writes to.</summary>
    [Theory]
    [InlineData("Twice", "[maxvertexcount(6)]\nvoid Geometry(triangle Moved input[3], inout TriangleStream<Shaded> output)\n", "layout(triangles) in;\nlayout(triangle_strip, max_vertices = 6) out;\n", "void Geometry(Moved input_[3])\n")]
    [InlineData("Sprites", "[maxvertexcount(4)]\nvoid Geometry(point Moved input[1], inout TriangleStream<Shaded> output, uint primitive : SV_PrimitiveID)\n", "layout(points) in;\nlayout(triangle_strip, max_vertices = 4) out;\n",
        "void Geometry(Moved input_[1], uint primitive)\n")]
    [InlineData("Sides", "[maxvertexcount(4)]\nvoid Geometry(triangle Moved input[3], inout LineStream<Moved> output)\n", "layout(triangles) in;\nlayout(line_strip, max_vertices = 4) out;\n", "void Geometry(Moved input_[3])\n")]
    [InlineData("Ends", "[maxvertexcount(2)]\nvoid Geometry(line Moved input[2], inout PointStream<Moved> output)\n", "layout(lines) in;\nlayout(points, max_vertices = 2) out;\n", "void Geometry(Moved input_[2])\n")]
    [InlineData("Bent", "[maxvertexcount(2)]\nvoid Geometry(lineadj Moved input[4], inout LineStream<Moved> output)\n", "layout(lines_adjacency) in;\nlayout(line_strip, max_vertices = 2) out;\n", "void Geometry(Moved input_[4])\n")]
    [InlineData("Fins", "[maxvertexcount(12)]\nvoid Geometry(triangleadj Moved input[6], inout TriangleStream<Moved> output)\n", "layout(triangles_adjacency) in;\nlayout(triangle_strip, max_vertices = 12) out;\n", "void Geometry(Moved input_[6])\n")]
    public void Each_language_says_the_primitives_in_its_own_words(string shader, string hlsl, string layout, string function)
    {
        Assert.Contains(hlsl, HlslTestEnvironment.Source(Project, shader, "hlsl-4.0"));
        foreach (string version in new[] { "glsl-1.50", "glsl-4.60", "glsl-es-3.20" })
        {
            string glsl = GlslTestEnvironment.Source(Project, shader, ShaderStage.Geometry, version);
            Assert.Contains(layout, glsl);
            Assert.Contains(function, glsl);
        }
    }

    /// <summary>
    /// GLSL has no stream: Append(v) is a call of the function of the stage that sets the
    /// variables the stage writes and calls EmitVertex(), and RestartStrip() is EndPrimitive().
    /// "main" makes the array the function reads, a vertex for each element of the arrays the
    /// stage reads, and hands the function the number of the primitive where it asks for it.
    /// </summary>
    [Fact]
    public void The_GLSL_appends_through_a_function_of_the_stage()
    {
        string twice = GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-1.50");
        Assert.Contains("in vec2 io_TEXCOORD0[];\nin vec4 io_COLOR0[];\nout vec2 go_TEXCOORD0;\nout vec4 go_COLOR0;\nout float go_TEXCOORD1;\n", twice);
        Assert.Contains("void cs2x_append(Shaded vertex)\n{\n    gl_Position = vertex.Position;\n    go_TEXCOORD0 = vertex.UV;\n    go_COLOR0 = vertex.Color;\n    go_TEXCOORD1 = vertex.Copy;\n    EmitVertex();\n}\n", twice);
        Assert.Contains("            cs2x_append(vertex);\n        }\n        EndPrimitive();\n", twice);
        Assert.EndsWith("void main()\n{\n    Moved stage_input[3];\n    stage_input[0] = Moved(gl_in[0].gl_Position, io_TEXCOORD0[0], io_COLOR0[0]);\n    stage_input[1] = Moved(gl_in[1].gl_Position, io_TEXCOORD0[1], io_COLOR0[1]);\n" +
            "    stage_input[2] = Moved(gl_in[2].gl_Position, io_TEXCOORD0[2], io_COLOR0[2]);\n    Geometry(stage_input);\n}\n", twice);

        // The length of the array is a number of the source.
        Assert.Contains("for (int i = 0; i < 3; i++)", twice);

        // The vertex stage writes its own names, and the pixel stage reads those of the geometry stage.
        Assert.Contains("out vec2 io_TEXCOORD0;\nout vec4 io_COLOR0;\n", GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Vertex, "glsl-1.50"));
        string pixel = GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Pixel, "glsl-1.50");
        Assert.Contains("in vec2 go_TEXCOORD0;\nin vec4 go_COLOR0;\nin float go_TEXCOORD1;\n", pixel);
        Assert.DoesNotContain("io_", pixel);

        Assert.EndsWith("    Geometry(stage_input, uint(gl_PrimitiveIDIn));\n}\n", GlslTestEnvironment.Source(Project, "Sprites", ShaderStage.Geometry, "glsl-1.50"));

        // For Vulkan every value has its location: what the stage reads where the vertex stage wrote it, and what it writes counted from 0 again.
        string vulkan = GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        Assert.Contains("layout(location = 0) in vec2 io_TEXCOORD0[];\nlayout(location = 1) in vec4 io_COLOR0[];\nlayout(location = 0) out vec2 go_TEXCOORD0;\nlayout(location = 1) out vec4 go_COLOR0;\nlayout(location = 2) out float go_TEXCOORD1;\n", vulkan);
    }

    /// <summary>
    /// The geometry function of a class that derives from another is the override of the class
    /// that is written, and what it overrides says the most vertices and the primitive: an
    /// override need not say either again.
    /// </summary>
    [Fact]
    public void An_override_is_the_geometry_function_of_what_it_overrides()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Flipped", "hlsl-4.0");
        Assert.Contains("[maxvertexcount(6)]\nvoid Geometry(triangle Moved input[3], inout TriangleStream<Shaded> output)\n{\n    for (int i = 2; i >= 0; i--)\n", hlsl);
        Assert.Equal(1, hlsl.Split("maxvertexcount").Length - 1);
        string glsl = GlslTestEnvironment.Source(Project, "Flipped", ShaderStage.Geometry, "glsl-3.30");
        Assert.Contains("layout(triangles) in;\nlayout(triangle_strip, max_vertices = 6) out;\n", glsl);
        Assert.Contains("void Geometry(Moved input_[3])\n{\n    for (int i = 2; i >= 0; i--)\n", glsl);
    }

    /// <summary>The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: every buffer at the same binding, and every value of the vertex stream at the same location.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_shader_with_a_geometry_function_is_bound_for_Vulkan_by_GLSL_as_by_HLSL(string shader)
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Project, shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Project, shader, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
        Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)), glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)));
        Assert.Equal(hlsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding, buffer.Stages)), glsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding, buffer.Stages)));
        Assert.Equal(hlsl.Textures.Select(texture => (texture.Name, texture.Set, texture.Binding)), glsl.Textures.Select(texture => (texture.Name, texture.Set, texture.Binding)));
        Assert.Equal(hlsl.VertexInputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)), glsl.VertexInputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)));
        Assert.Equal(hlsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)), glsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)));
        Assert.Equal((hlsl.Stages[1].InputPrimitive, hlsl.Stages[1].OutputPrimitive, hlsl.Stages[1].MaxVertices), (glsl.Stages[1].InputPrimitive, glsl.Stages[1].OutputPrimitive, glsl.Stages[1].MaxVertices));
    }

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach ((string shader, int _, ShaderPrimitive _, ShaderPrimitive _, int _) in All)
        {
            foreach (string standard in new[] { "hlsl-4.0", "hlsl-4.1", "hlsl-5.0", "hlsl-5.1", "hlsl-6.0", "hlsl-6.6" }) yield return new TheoryDataRow<string, string>(shader, standard);
        }
    }

    private static readonly Dictionary<ShaderPrimitive, string> FxcWords = new()
    {
        [ShaderPrimitive.Points] = "point",
        [ShaderPrimitive.Lines] = "line",
        [ShaderPrimitive.Triangles] = "triangle",
        [ShaderPrimitive.LinesAdjacency] = "lineadj",
        [ShaderPrimitive.TrianglesAdjacency] = "triangleadj",
        [ShaderPrimitive.LineStrip] = "linestrip",
        [ShaderPrimitive.TriangleStrip] = "trianglestrip"
    };

    /// <summary>
    /// fxc compiles a geometry function for gs_4_0 to gs_5_1 and dxc for gs_6_0 and later, and
    /// the file of the shader has its program between the two others. The listing of fxc has
    /// the primitives and the most vertices the metadata has.
    /// </summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compilers_of_Direct3D_take_a_geometry_function(string shader, string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Assert.Equal(new[] { ShaderStage.Vertex, ShaderStage.Geometry, ShaderStage.Pixel }, binary.Metadata.Stages.Select(each => each.Stage));
        ShaderStageInfo stage = binary.Metadata.Stages[1];
        Assert.Equal("gs_" + standard.Substring("hlsl-".Length).Replace('.', '_'), stage.Profile);
        Assert.Equal(new[] { 0, 1, 2 }, binary.Metadata.Stages.Select(each => each.Program));
        Assert.Equal(3, binary.Programs.Length);
        Assert.All(binary.Programs, program => Assert.NotEmpty(program.Code));
        Assert.True(binary.TryGetProgram(ShaderStage.Geometry, out byte[] code));
        Assert.Same(binary.Programs[1].Code, code);

        string listing = HlslTestEnvironment.Listing(Project, shader, standard, ShaderStage.Geometry);
        if (HlslTestEnvironment.IsDxcListing(listing)) return;
        string[] declared = listing.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith("dcl_", StringComparison.Ordinal)).ToArray();
        Assert.Contains("dcl_inputprimitive " + FxcWords[stage.InputPrimitive], declared);
        Assert.Contains("dcl_outputtopology " + (stage.OutputPrimitive == ShaderPrimitive.Points ? "pointlist" : FxcWords[stage.OutputPrimitive]), declared);
        Assert.Contains("dcl_maxout " + stage.MaxVertices, declared);
    }

    private static readonly Dictionary<ShaderPrimitive, int> SpirvModes = new()
    {
        [ShaderPrimitive.Points] = SpirvModule.ModeInputPoints,
        [ShaderPrimitive.Lines] = SpirvModule.ModeInputLines,
        [ShaderPrimitive.Triangles] = SpirvModule.ModeTriangles,
        [ShaderPrimitive.LinesAdjacency] = SpirvModule.ModeInputLinesAdjacency,
        [ShaderPrimitive.TrianglesAdjacency] = SpirvModule.ModeInputTrianglesAdjacency,
        [ShaderPrimitive.LineStrip] = SpirvModule.ModeOutputLineStrip,
        [ShaderPrimitive.TriangleStrip] = SpirvModule.ModeOutputTriangleStrip
    };

    public static IEnumerable<TheoryDataRow<string, bool>> ForVulkan()
    {
        foreach ((string shader, int _, ShaderPrimitive _, ShaderPrimitive _, int _) in All)
        {
            yield return new TheoryDataRow<string, bool>(shader, true);
            yield return new TheoryDataRow<string, bool>(shader, false);
        }
    }

    /// <summary>
    /// Vulkan, from both languages: the module of the geometry function is a geometry stage,
    /// and it says the primitive it reads, what it writes and the most vertices of a run as the
    /// metadata does. A device takes those from the module.
    /// </summary>
    [Theory]
    [MemberData(nameof(ForVulkan))]
    public void The_SPIR_V_of_a_geometry_function_says_what_the_metadata_says(string shader, bool hlsl)
    {
        ShaderBinary binary;
        if (hlsl)
        {
            HlslTestEnvironment.SkipWithoutCompiler(HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
            binary = HlslTestEnvironment.Binary(Project, shader, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        }
        else
        {
            GlslTestEnvironment.SkipWithoutGlslc();
            binary = GlslTestEnvironment.Binary(Project, shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        }
        Assert.True(binary.Metadata.TryGetStage(ShaderStage.Geometry, out ShaderStageInfo stage));
        Assert.True(binary.TryGetProgram(ShaderStage.Geometry, out byte[] code));
        var module = new SpirvModule(code);
        (int model, string name) = Assert.Single(module.EntryPoints);
        Assert.Equal((SpirvModule.ExecutionModelGeometry, stage.EntryPoint), (model, name));
        Assert.Contains(SpirvModes[stage.InputPrimitive], module.Modes);
        Assert.Contains(stage.OutputPrimitive == ShaderPrimitive.Points ? SpirvModule.ModeOutputPoints : SpirvModes[stage.OutputPrimitive], module.Modes);
        Assert.Equal(stage.MaxVertices, module.OutputVertices);
    }

    /// <summary>The command line builds the shaders of a project with geometry functions for each language: "&lt;Class&gt;.hlsl" has the function, and GLSL has a source of its own for it, "&lt;Class&gt;.geom".</summary>
    [Theory]
    [InlineData("fxc", "--arch hlsl-4.0 --target d3d-10", "Fins.hlsl", 7)]
    [InlineData("fxc", "", "Fins.hlsl", 7)]
    [InlineData("dxc", "--target d3d-12", "Fins.hlsl", 7)]
    [InlineData("dxc", "--target vulkan-1.1 --target-extension vulkan-geometry", "Fins.hlsl", 7)]
    [InlineData("driver", "--arch glsl-1.50", "Fins.geom", 21)]
    [InlineData("driver", "", "Fins.geom", 21)]
    [InlineData("driver", "--target gles-3.2", "Fins.geom", 21)]
    [InlineData("driver", "--arch glsl-es-3.10 --target-extension gles-geometry", "Fins.geom", 21)]
    [InlineData("glslc", "--target-extension vulkan-geometry", "Fins.geom", 21)]
    [InlineData("glslc", "--arch glsl-es-3.10 --target-extension VULKAN-GEOMETRY", "Fins.geom", 21)]
    public void The_command_line_writes_the_source_of_a_geometry_function(string compiler, string more, string file, int files)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "geometry-command-line-" + compiler + more.Replace(' ', '-').Replace('.', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        Assert.True(File.Exists(Path.Combine(output, file)), string.Join(", ", Directory.GetFiles(output).Select(Path.GetFileName)));
        Assert.Equal(files, Directory.GetFiles(output).Length);
    }

    // ---------------------------------------------------------------------------------------------
    // The versions and the graphics APIs that have a geometry function
    // ---------------------------------------------------------------------------------------------

    /// <summary>HLSL 4.0 is the first with a geometry function, GLSL 1.50 and GLSL ES 3.20: an older version is an error that says so, where the attribute and the stream stand.</summary>
    [Fact]
    public void A_version_without_geometry_functions_is_refused_with_the_first_that_has_them()
    {
        foreach (string standard in new[] { "hlsl-2.0", "hlsl-3.0" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            // Flipped overrides the function and has no attribute of its own.
            Assert.Equal(6, hlsl.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("A geometry function ([Geometry]) needs HLSL 4.0, and the shaders are built for HLSL " + standard.Substring(5), StringComparison.Ordinal)));
            Assert.Contains(hlsl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("'TriangleStream<Shaded>' needs HLSL 4.0", StringComparison.Ordinal));
        }
        foreach ((string version, string name) in new[] { ("glsl-1.10", "GLSL 1.10"), ("glsl-1.40", "GLSL 1.40"), ("glsl-es-1.00", "GLSL ES 1.00"), ("glsl-es-3.00", "GLSL ES 3.00") })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version);
            Assert.Null(glsl.Emit);
            Assert.Equal(6, glsl.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("A geometry function ([Geometry]) needs GLSL 1.50 or GLSL ES 3.20, and the shaders are built for " + name, StringComparison.Ordinal)));
            Assert.Contains(glsl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("'LineStream<Moved>' needs GLSL 1.50 or GLSL ES 3.20", StringComparison.Ordinal));
        }
    }

    /// <summary>Every version of both languages that has geometry functions writes the seven shaders: the versions differ in nothing a geometry function is written with.</summary>
    [Fact]
    public void Every_version_with_geometry_functions_writes_them()
    {
        foreach (string standard in HlslTestEnvironment.StandardsFrom(4, 0))
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.True(hlsl.Success, standard + "\n" + string.Join("\n", hlsl.Diagnostics));
            Assert.Equal(All.Length, hlsl.Emit!.Shaders.Count);
        }
        foreach (GlslVersion version in GlslVersion.All)
        {
            foreach (ShaderApi api in new[] { ShaderApi.OpenGL, ShaderApi.Vulkan })
            {
                if (!GlslTestEnvironment.Projects(version, api).Contains(Project) || (api == ShaderApi.Vulkan && !version.IsForVulkan)) continue;
                GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version.Name, api);
                Assert.True(glsl.Emit != null, version.Name + ", " + api + "\n" + string.Join("\n", glsl.Diagnostics));
                Assert.Equal(All.Length, glsl.Emit!.Shaders.Count);
                Assert.All(glsl.Emit.Shaders, shader => Assert.Equal(new[] { ShaderStage.Vertex, ShaderStage.Geometry, ShaderStage.Pixel }, shader.Sources.Select(source => source.Stage)));
            }
        }
        Assert.Equal(new[] { "glsl-1.50", "glsl-3.30", "glsl-4.00", "glsl-4.10", "glsl-4.20", "glsl-4.30", "glsl-4.40", "glsl-4.50", "glsl-4.60", "glsl-es-3.20" }, GlslVersion.All.Where(version => version.HasGeometry).Select(version => version.Name));
    }

    /// <summary>
    /// GLSL ES 3.10 has geometry shaders by an extension of GLSL, which a build writes only
    /// when the command line names it. The analyzer reports nothing: the build does, where the
    /// shader is written, with the name.
    /// </summary>
    [Fact]
    public void GLSL_ES_3_10_has_a_geometry_function_by_an_extension_the_build_names()
    {
        GlslCompileResult without = GlslTestEnvironment.TranspileWith(Project, "glsl-es-3.10");
        Assert.Null(without.Emit);
        CompilerDiagnostic[] errors = without.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
        Assert.All(errors, error => Assert.Equal(GlslCompiler.EmitErrorId, error.Id));
        Assert.Contains(errors, error => error.Message == "Shader 'Demo.Twice': it has a geometry function ('Geometry'). GLSL ES 3.10 has that by the extension GL_EXT_geometry_shader only, which not all graphics hardware has. " +
            "Do without it, or add '--target-extension gles-geometry', which writes it with '#extension GL_EXT_geometry_shader : require', for the hardware that has the extension.");

        // With the name the geometry stage asks for the extension, and no other stage does.
        GlslCompileResult with = GlslTestEnvironment.TranspileWith(Project, "glsl-es-3.10", GlslExtensions.GlesGeometry);
        Assert.NotNull(with.Emit);
        foreach (GlslShaderOutput shader in with.Emit!.Shaders)
        {
            foreach (GlslStageSource source in shader.Sources)
            {
                Assert.Equal(source.Stage == ShaderStage.Geometry ? new[] { "GL_EXT_geometry_shader" } : Array.Empty<string>(), GlslTestEnvironment.Asks(source.Text));
            }
        }
        Assert.StartsWith("#version 310 es\n// Twice: the geometry function 'Geometry' as GLSL ES 3.10 for OpenGL, written by CS2X from the class Demo.Twice.\n#extension GL_EXT_geometry_shader : require\n\nprecision highp float;\n",
            GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-es-3.10"));

        // GLSL ES 3.20 has geometry shaders always, and asks for nothing.
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-es-3.20")));
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-1.50")));
    }

    /// <summary>
    /// Vulkan runs a geometry function only on a device with the feature geometryShader, so a
    /// build for Vulkan, from either language, has one only with the extension of the target
    /// that names the feature. Direct3D 10 and later, OpenGL 3.2 and later and OpenGL ES 3.2
    /// run one always.
    /// </summary>
    [Fact]
    public void Vulkan_has_a_geometry_function_only_with_the_extension_that_names_the_feature()
    {
        const string hint = "Vulkan runs one only on a device that has the feature geometryShader, which not all graphics hardware has. Draw without one, or add '--target-extension vulkan-geometry', " +
            "which builds it for the devices that have the feature: the program has to ask the device for it.";

        var hlslOptions = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-6.0"), Api = ShaderApi.Vulkan };
        HlslCompileResult hlsl = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Geometry-vulkan-without"), hlslOptions);
        Assert.False(hlsl.Success);
        Assert.Contains(hlsl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == HlslCompiler.EmitErrorId && diagnostic.Message.EndsWith("it has a geometry function ('Geometry'). " + hint, StringComparison.Ordinal));

        var glslOptions = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(GlslTestEnvironment.VulkanVersionName), Api = ShaderApi.Vulkan };
        GlslCompileResult glsl = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(GlslTestEnvironment.ArtifactsDirectory, "Geometry-vulkan-without"), glslOptions);
        Assert.Null(glsl.Emit);
        Assert.Contains(glsl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == GlslCompiler.EmitErrorId && diagnostic.Message.EndsWith("it has a geometry function ('Geometry'). " + hint, StringComparison.Ordinal));

        // With the name both languages write it, and GLSL ES 3.10 asks for the extension of GLSL that has the words.
        Assert.True(HlslTestEnvironment.Transpile(Project, "hlsl-6.0", ShaderApi.Vulkan).Success);
        Assert.NotNull(GlslTestEnvironment.Transpile(Project, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan).Emit);
        Assert.Equal(new[] { "GL_EXT_geometry_shader" }, GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-es-3.10", ShaderApi.Vulkan)));
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-es-3.20", ShaderApi.Vulkan)));
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Twice", ShaderStage.Geometry, "glsl-4.50", ShaderApi.Vulkan)));
    }

    /// <summary>The Metal Shading Language has no geometry function, so the Metal core library has neither the attribute nor the streams, and the C# compiler says so.</summary>
    [Fact]
    public void The_Metal_core_library_has_no_geometry_function()
    {
        MetalCompileResultView result = MetalCompileResultView.Of(Project);
        Assert.False(result.Emitted);
        Assert.Contains(result.Errors, error => error.Id == "CS0246" && error.Message.Contains("'Geometry'", StringComparison.Ordinal));
        Assert.Contains(result.Errors, error => error.Id == "CS0246" && error.Message.Contains("'TriangleStream<>'", StringComparison.Ordinal));
        Assert.All(result.Errors, error => Assert.StartsWith("CS0", error.Id));
    }

    private sealed record MetalCompileResultView(bool Emitted, CompilerDiagnostic[] Errors)
    {
        public static MetalCompileResultView Of(string project)
        {
            var result = MetalTestEnvironment.Transpile(project);
            return new MetalCompileResultView(result.Emit != null, result.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray());
        }
    }

    // ---------------------------------------------------------------------------------------------
    // What the emitters refuse
    // ---------------------------------------------------------------------------------------------

    private static string HlslError(string project, string standard, ShaderApi api = ShaderApi.Direct3D)
    {
        HlslCompileResult result = HlslTestEnvironment.Transpile(project, standard, api);
        Assert.False(result.Success, project + ", " + standard + " was written");
        CompilerDiagnostic[] errors = result.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
        Assert.All(errors, error => Assert.Equal(HlslCompiler.EmitErrorId, error.Id));
        return string.Join("\n", errors.Select(error => error.Message));
    }

    private static string GlslError(string project, string version, ShaderApi api = ShaderApi.OpenGL)
    {
        GlslCompileResult result = GlslTestEnvironment.Transpile(project, version, api);
        Assert.True(result.Emit == null, project + ", " + version + " was written");
        CompilerDiagnostic[] errors = result.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
        Assert.All(errors, error => Assert.Equal(GlslCompiler.EmitErrorId, error.Id));
        return string.Join("\n", errors.Select(error => error.Message));
    }

    /// <summary>
    /// One run of a geometry function writes 1024 numbers at most, vertices times the numbers of
    /// one: that is what Direct3D takes, and what Vulkan, OpenGL and OpenGL ES promise every
    /// device. The three also promise no more than 256 vertices.
    /// </summary>
    [Fact]
    public void A_run_that_writes_more_than_every_device_takes_is_refused()
    {
        // Fins appends vertices of ten numbers.
        string numbers = HlslTestEnvironment.ChangedProject(Project, "Geometry-200", line => line.Replace("[Geometry(MaxVertexCount = 12)]", "[Geometry(MaxVertexCount = 200)]"));
        Assert.True(Directory.Exists(numbers));
        foreach (string standard in new[] { "hlsl-4.0", "hlsl-5.0", "hlsl-6.0" })
        {
            Assert.Contains("Shader 'Demo.Fins': the geometry function 'Geometry' has [Geometry(MaxVertexCount = 200)], and a vertex it writes ('Moved') is 10 numbers: 2000 numbers a run. Direct3D takes 1024 numbers at most from one run of a geometry function",
                HlslError("Geometry-200", standard));
        }
        Assert.Contains("is 10 numbers: 2000 numbers a run. Vulkan promises every device 1024 numbers from one run of a geometry function (maxGeometryTotalOutputComponents); more work only on a device with a higher limit, and CS2X has no extension for it yet",
            HlslError("Geometry-200", "hlsl-6.0", ShaderApi.Vulkan));
        Assert.Contains("is 10 numbers: 2000 numbers a run. Vulkan promises every device 1024 numbers from one run of a geometry function (maxGeometryTotalOutputComponents); more work only on a device with a higher limit, and CS2X has no extension for it yet. " +
            "Append fewer vertices, or write less for each.", GlslError("Geometry-200", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Contains("is 10 numbers: 2000 numbers a run. OpenGL promises every device 1024 numbers from one run of a geometry function (GL_MAX_GEOMETRY_TOTAL_OUTPUT_COMPONENTS)", GlslError("Geometry-200", "glsl-3.30"));
        Assert.Contains("is 10 numbers: 2000 numbers a run. OpenGL ES promises every device 1024 numbers from one run of a geometry function (GL_MAX_GEOMETRY_TOTAL_OUTPUT_COMPONENTS)", GlslError("Geometry-200", "glsl-es-3.20"));

        HlslTestEnvironment.ChangedProject(Project, "Geometry-300", line => line.Replace("[Geometry(MaxVertexCount = 12)]", "[Geometry(MaxVertexCount = 300)]"));
        Assert.Contains("Shader 'Demo.Fins': the geometry function 'Geometry' has [Geometry(MaxVertexCount = 300)]. Vulkan promises every device 256 vertices from one run of a geometry function (maxGeometryOutputVertices); " +
            "more work only on a device with a higher limit, and CS2X has no extension for it yet. Append fewer vertices.", HlslError("Geometry-300", "hlsl-6.0", ShaderApi.Vulkan));
        Assert.Contains("Shader 'Demo.Fins': the geometry function 'Geometry' has [Geometry(MaxVertexCount = 300)]. Vulkan promises every device 256 vertices from one run of a geometry function (maxGeometryOutputVertices); ",
            GlslError("Geometry-300", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Contains("has [Geometry(MaxVertexCount = 300)]. OpenGL promises every device 256 vertices from one run of a geometry function (GL_MAX_GEOMETRY_OUTPUT_VERTICES); ", GlslError("Geometry-300", "glsl-1.50"));
        Assert.Contains("has [Geometry(MaxVertexCount = 300)]. OpenGL ES promises every device 256 vertices from one run of a geometry function (GL_MAX_GEOMETRY_OUTPUT_VERTICES); ", GlslError("Geometry-300", "glsl-es-3.20"));
    }

    /// <summary>A geometry function reads the vertices as the vertex function of its shader returns them: the struct of its array is the one that function returns.</summary>
    [Fact]
    public void A_geometry_function_reads_the_struct_the_vertex_function_returns()
    {
        HlslTestEnvironment.ChangedProject(Project, "Geometry-other-vertices", line => line
            .Replace("public void Geometry([ArrayLength(1)] Moved[] input, TriangleStream<Shaded> output, [PrimitiveId] uint primitive)", "public void Geometry([ArrayLength(1)] Shaded[] input, TriangleStream<Shaded> output, [PrimitiveId] uint primitive)")
            .Replace("private Shaded Corner(Moved center, Float2 corner, uint primitive)", "private Shaded Corner(Shaded center, Float2 corner, uint primitive)"));
        const string expected = "Shader 'Demo.Sprites': the geometry function 'Geometry' reads vertices of 'Shaded', and the vertex function 'Vertex' returns 'Moved'. " +
            "A geometry function reads the vertices as the vertex function returns them: the array is one of that struct.";
        Assert.Equal(expected, HlslError("Geometry-other-vertices", "hlsl-4.0"));
        Assert.Equal(expected, GlslError("Geometry-other-vertices", "glsl-3.30"));
    }

    /// <summary>The pixel function reads what the geometry function appends, so every value it reads is one of the struct of the stream, with the same type.</summary>
    [Fact]
    public void The_pixel_function_reads_what_the_geometry_function_appends()
    {
        // Sides, Ends, Bent and Fins append the struct the vertex function returns, which has no TEXCOORD1. (A build ends with the first shader it cannot write.)
        HlslTestEnvironment.ChangedProject(Project, "Geometry-other-pixel", line => line.Replace("public Float4 Pixel(Moved input)", "public Float4 Pixel(Shaded input)"));
        const string expected = "Shader 'Demo.Sides': the pixel function reads 'Copy' (TEXCOORD1), which the geometry function does not append.";
        Assert.Equal(expected, HlslError("Geometry-other-pixel", "hlsl-4.0"));
        Assert.Equal(expected, HlslError("Geometry-other-pixel", "hlsl-6.0", ShaderApi.Vulkan));
        Assert.Equal(expected, GlslError("Geometry-other-pixel", "glsl-3.30"));
        Assert.Equal(expected, GlslError("Geometry-other-pixel", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));

        // The same value with another type.
        HlslTestEnvironment.ChangedProject(Project, "Geometry-other-type", line => line.Replace("public Float4 Pixel(Moved input)", "public Float4 Pixel(Wide input)")
            .Replace("    public struct Shaded", "    public struct Wide { [Position] public Float4 Position; [TexCoord] public Float3 UV; [Color] public Float4 Color; }\n\n    [VertexOutPixelIn]\n    public struct Shaded"));
        const string typed = "Shader 'Demo.Sides': the pixel function reads 'UV' (TEXCOORD0) as float3, and the geometry function appends it as float2.";
        Assert.Equal(typed, HlslError("Geometry-other-type", "hlsl-4.0"));
        Assert.Equal(typed, GlslError("Geometry-other-type", "glsl-3.30"));
    }

    /// <summary>
    /// A buffer of elements and a texture that is written in a geometry function are what they
    /// are in a vertex function: Direct3D 11 lets neither write, Vulkan lets both write only
    /// on a device with a feature, and OpenGL promises neither a buffer of elements at all.
    /// </summary>
    [Fact]
    public void A_geometry_function_uses_buffers_of_elements_as_a_vertex_function_does()
    {
        HlslTestEnvironment.ChangedProject(Project, "Geometry-writes", line => line
            .Replace("        public float Pull = 0.5f;", "        public float Pull = 0.5f;\n        public RWStructuredBuffer<float> Counts;")
            .Replace("            Moved from = input[1];", "            Moved from = input[1];\n            Counts[0] = Pull;"));
        Assert.Contains("Shader 'Demo.Bent': the geometry function uses the buffer 'Counts', which a shader writes. Direct3D 11 lets a pixel function write and no geometry function (that came with Direct3D 11.1); " +
            "a geometry function writes in a build for Direct3D 12 (--target d3d-12).", HlslError("Geometry-writes", "hlsl-5.0"));
        Assert.Contains("Shader 'Demo.Bent': the geometry function uses the buffer 'Counts', which a shader writes. Vulkan lets a geometry function use one only on a device with the feature vertexPipelineStoresAndAtomics, " +
            "which not all graphics hardware has. A buffer the function only reads is a StructuredBuffer, which every device takes. To build it as it is, add '--target-extension vulkan-vertex-stores', which builds it for the devices that have the feature: the program has to ask the device for it.", HlslError("Geometry-writes", "hlsl-6.0", ShaderApi.Vulkan));
        Assert.Contains("Shader 'Demo.Bent': the geometry function uses the buffer 'Counts', which a shader writes. Vulkan lets a geometry function use one only on a device with the feature vertexPipelineStoresAndAtomics, ",
            GlslError("Geometry-writes", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Contains("Shader 'Demo.Bent': the geometry function uses the buffer 'Counts'. OpenGL promises a buffer of elements (a shader storage block) to a pixel function and not to a geometry function, where a device may have none (GL_MAX_GEOMETRY_SHADER_STORAGE_BLOCKS may be 0). " +
            "To build it as it is, add '--target-extension opengl-vertex-storage', which builds it for the devices that have some: the program has to ask the device.", GlslError("Geometry-writes", "glsl-4.30"));

        // Direct3D 12 lets every function write.
        var twelve = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-5.1"), ApiVersion = HlslCompiler.GraphicsApis.First(api => api.Name == "d3d-12") };
        HlslCompileResult written = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Geometry-writes"), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Geometry-writes-d3d-12"), twelve);
        Assert.True(written.Success, string.Join("\n", written.Diagnostics));
        Assert.Equal(ShaderStages.Geometry, Assert.Single(written.Emit!.Shaders.Single(shader => shader.Name == "Bent").Metadata.Buffers).Stages);

        // A buffer a geometry function only reads: Direct3D and Vulkan let every function read one, and OpenGL promises a vertex and a geometry function none.
        HlslTestEnvironment.ChangedProject(Project, "Geometry-reads", line => line
            .Replace("        public float Pull = 0.5f;", "        public float Pull = 0.5f;\n        public StructuredBuffer<float> Pulls;")
            .Replace("            from.Position = Lerp(input[1].Position, input[0].Position, Pull);", "            from.Position = Lerp(input[1].Position, input[0].Position, Pulls[0]);"));
        Assert.True(HlslTestEnvironment.Transpile("Geometry-reads", "hlsl-5.0").Success);
        Assert.True(HlslTestEnvironment.Transpile("Geometry-reads", "hlsl-6.0", ShaderApi.Vulkan).Success);
        Assert.NotNull(GlslTestEnvironment.Transpile("Geometry-reads", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan).Emit);
        Assert.Contains("Shader 'Demo.Bent': the geometry function uses the buffer 'Pulls'. OpenGL promises a buffer of elements (a shader storage block) to a pixel function and not to a geometry function, where a device may have none (GL_MAX_GEOMETRY_SHADER_STORAGE_BLOCKS may be 0). " +
            "To build it as it is, add '--target-extension opengl-vertex-storage', which builds it for the devices that have some: the program has to ask the device.", GlslError("Geometry-reads", "glsl-4.30"));
    }

    /// <summary>A geometry function reads a texture as a vertex function does, at a level it names or texel by texel, and the metadata says that the stage reads it.</summary>
    [Fact]
    public void A_geometry_function_reads_a_texture()
    {
        HlslTestEnvironment.ChangedProject(Project, "Geometry-texture", line => line
            .Replace("                    vertex.Copy = (float)copy;", "                    vertex.Copy = (float)copy + Diffuse.SampleLevel(Linear, input[i].UV, 0f).X + Diffuse.Load(new Int3(0, 0, 0)).Y;"));
        string hlsl = HlslTestEnvironment.Source("Geometry-texture", "Twice", "hlsl-4.0");
        Assert.Contains("vertex.Copy = (((float)(copy)) + Diffuse.SampleLevel(Linear, input[i].UV, 0.0).x) + Diffuse.Load(int3(0, 0, 0)).y;", hlsl);
        string glsl = GlslTestEnvironment.Source("Geometry-texture", "Twice", ShaderStage.Geometry, "glsl-1.50");
        Assert.Contains("uniform sampler2D Diffuse;\n", glsl);
        Assert.Contains("vertex.Copy = (float(copy) + textureLod(Diffuse, input_[i].UV, 0.0).x) + cs2x_Load(Diffuse, ivec3(0, 0, 0)).y;", glsl);
        foreach (ShaderMetadata metadata in new[]
        {
            HlslTestEnvironment.Metadata("Geometry-texture", "Twice", "hlsl-4.0"), HlslTestEnvironment.Metadata("Geometry-texture", "Twice", "hlsl-6.0", ShaderApi.Vulkan),
            GlslTestEnvironment.Metadata("Geometry-texture", "Twice", "glsl-1.50"), GlslTestEnvironment.Metadata("Geometry-texture", "Twice", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan)
        })
        {
            Assert.Equal(ShaderStages.Geometry | ShaderStages.Pixel, Assert.Single(metadata.Textures).Stages);
            Assert.All(metadata.Samplers, sampler => Assert.Equal(ShaderStages.Geometry | ShaderStages.Pixel, sampler.Stages));
        }

        // The compilers take it.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-4.0");
        Assert.True(HlslTestEnvironment.Binary("Geometry-texture", "Twice", "hlsl-4.0").TryGetProgram(ShaderStage.Geometry, out byte[] code) && code.Length > 0);
    }

    /// <summary>
    /// The size of a point (PSIZE) in what a geometry function reads or appends is gl_PointSize
    /// in GLSL. OpenGL has it there. OpenGL ES has it by an extension of its own and Vulkan on
    /// a device with a feature, and neither has a name yet, so both are refused. From HLSL it
    /// is a value like any other for Vulkan, as dxc writes it.
    /// </summary>
    [Fact]
    public void The_size_of_a_point_in_a_geometry_function_is_for_OpenGL_alone()
    {
        // The struct the vertex function returns gets the size of a point; Twice appends another struct and reads it.
        HlslTestEnvironment.ChangedProject(Project, "Geometry-point-size", line => line
            .Replace("    public struct Moved", "    public struct Moved { [Position] public Float4 Position; [TexCoord] public Float2 UV; [Color] public Float4 Color; [Semantic(\"PSIZE\")] public float PointSize; }\n\n    [VertexOutPixelIn]\n    public struct Unused")
            .Replace("            output.Color = input.Color;", "            output.Color = input.Color;\n            output.PointSize = 2f;")
            .Replace("                    vertex.Copy = (float)copy;", "                    vertex.Copy = (float)copy + input[i].PointSize;"));
        Assert.Contains("Shader 'Demo.Twice': the geometry function reads the size of a point ('PointSize', PSIZE). OpenGL ES has it there by the extension GL_EXT_geometry_point_size only, which not all graphics hardware has, " +
            "and CS2X has no extension for it yet.", GlslError("Geometry-point-size", "glsl-es-3.20"));
        Assert.Contains("Shader 'Demo.Twice': the geometry function reads the size of a point ('PointSize', PSIZE). Vulkan has it there only on a device with the feature shaderTessellationAndGeometryPointSize, " +
            "which not all graphics hardware has, and CS2X has no extension for it yet.", GlslError("Geometry-point-size", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));

        // OpenGL: the stage reads gl_in[i].gl_PointSize. (The other shaders of the project hand the size on to the pixel function, which no version of GLSL has a variable for.)
        GlslCompileResult openGl = GlslTestEnvironment.Transpile("Geometry-point-size", "glsl-3.30");
        Assert.DoesNotContain(openGl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Message.StartsWith("Shader 'Demo.Twice'", StringComparison.Ordinal));
        Assert.DoesNotContain(openGl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Message.StartsWith("Shader 'Demo.Flipped'", StringComparison.Ordinal));

        // HLSL: PSIZE is a semantic like any other, for Direct3D and, as dxc writes it, for Vulkan.
        Assert.True(HlslTestEnvironment.Transpile("Geometry-point-size", "hlsl-4.0").Success);
        Assert.True(HlslTestEnvironment.Transpile("Geometry-point-size", "hlsl-6.0", ShaderApi.Vulkan).Success);
    }
}
