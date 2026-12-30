using CS2X.Core;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Hull and domain functions, the two stages that tessellate a patch. HLSL and GLSL have both:
/// a hull function ([Hull]) returns the control points of a patch, a patch constant function
/// ([PatchConstant]) what is one for the patch, its tessellation factors first of all, and a
/// domain function ([Domain]) the vertices. The Metal Shading Language has the domain function
/// alone, which reads the control points from the vertex buffers, and a program gives Metal
/// the factors, so the Metal core library has neither [Hull] nor [PatchConstant].
///
/// Tests/Shaders/Tessellation has six shaders for HLSL and GLSL: Triangles (a triangle with
/// fractional factors, a texture the domain function reads), Finer (an override of the patch
/// constant function), Both (with a geometry function behind the domain function), Quads (a
/// quad whose hull function returns another struct than it reads, with values that are one for
/// the patch), Lines (isolines, a patch constant function without parameters and a domain
/// function that names no factors) and Dots (one control point in and three out, tessellated
/// into points). For Metal it has Triangles and Quads, each a domain and a pixel function.
/// They are also projects of the tests that go through every shader project: glslang and the
/// OpenGL driver in <see cref="GlslTargetTests"/>, the SPIR-V in <see cref="HlslVulkanTests"/>
/// and <see cref="GlslVulkanTests"/>, and Apple's compiler in <see cref="MetalTargetTests"/>.
/// Tests/Shaders/TessellationDraw is the shader the devices draw with (<see cref="ShaderDeviceTests"/>).
/// </summary>
public class ShaderTessellationTests
{
    private const string Project = "Tessellation";

    private sealed record Patch(string Shader, int Read, int Written, ShaderPatchDomain Domain, ShaderPartitioning Partitioning, ShaderPrimitive Into, bool Clockwise, bool Geometry = false);

    private static readonly Patch[] All =
    {
        new("Triangles", 3, 3, ShaderPatchDomain.Triangle, ShaderPartitioning.FractionalOdd, ShaderPrimitive.Triangles, true),
        new("Finer", 3, 3, ShaderPatchDomain.Triangle, ShaderPartitioning.FractionalOdd, ShaderPrimitive.Triangles, true),
        new("Both", 3, 3, ShaderPatchDomain.Triangle, ShaderPartitioning.FractionalOdd, ShaderPrimitive.Triangles, true, Geometry: true),
        new("Quads", 4, 4, ShaderPatchDomain.Quad, ShaderPartitioning.Integer, ShaderPrimitive.Triangles, false),
        new("Lines", 4, 4, ShaderPatchDomain.Isoline, ShaderPartitioning.FractionalEven, ShaderPrimitive.Lines, false),
        new("Dots", 1, 3, ShaderPatchDomain.Triangle, ShaderPartitioning.Integer, ShaderPrimitive.Points, false)
    };

    private static Patch Find(string shader) => All.Single(each => each.Shader == shader);

    private static ShaderStage[] StagesOf(Patch patch)
    {
        return patch.Geometry
            ? new[] { ShaderStage.Vertex, ShaderStage.Hull, ShaderStage.Domain, ShaderStage.Geometry, ShaderStage.Pixel }
            : new[] { ShaderStage.Vertex, ShaderStage.Hull, ShaderStage.Domain, ShaderStage.Pixel };
    }

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    /// <summary>The shaders whose sources and metadata are held to files of the project.</summary>
    public static IEnumerable<TheoryDataRow<string>> Written()
    {
        foreach (string shader in new[] { "Triangles", "Quads" }) yield return new TheoryDataRow<string>(shader);
    }

    public static IEnumerable<TheoryDataRow<string, string, ShaderApi>> GlslWritten()
    {
        foreach (string shader in new[] { "Triangles", "Quads" })
        {
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-4.00", ShaderApi.OpenGL);
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-4.50", ShaderApi.Vulkan);
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-es-3.10", ShaderApi.OpenGL);
        }
    }

    public static IEnumerable<TheoryDataRow<string>> Shaders() => All.Select(each => new TheoryDataRow<string>(each.Shader));

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL: the hull function has what its attribute says in front of it, with the shape of the
    /// patch from the domain function and the name of the patch constant function, and reads an
    /// InputPatch; the domain function reads an OutputPatch.
    /// </summary>
    [Theory]
    [MemberData(nameof(Written))]
    public void The_HLSL_of_a_shader_that_tessellates_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-5.0.hlsl"), HlslTestEnvironment.Source(Project, shader, "hlsl-5.0"));
    }

    /// <summary>
    /// GLSL: two sources of their own, "&lt;Class&gt;.tesc" with the hull and the patch constant
    /// function and "&lt;Class&gt;.tese" with the domain function. The "main" of each makes the
    /// array of the control points and hands on what the function returns, and the pixel stage
    /// reads the names the domain stage writes.
    /// </summary>
    [Theory]
    [MemberData(nameof(GlslWritten))]
    public void The_GLSL_of_a_shader_that_tessellates_is_the_expected_one(string shader, string version, ShaderApi api)
    {
        string name = $"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}";
        Assert.Equal(Expected(name + ".tesc"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Hull, version, api));
        Assert.Equal(Expected(name + ".tese"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Domain, version, api));
        Assert.Equal(Expected(name + ".frag"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Pixel, version, api));
    }

    /// <summary>The Metal Shading Language: one source, "&lt;Class&gt;.domain.metal", whose function Metal runs in place of a vertex function.</summary>
    [Theory]
    [MemberData(nameof(Written))]
    public void The_Metal_source_of_a_domain_function_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.msl-2.3.domain.metal"), MetalTestEnvironment.Source(Project, shader, ShaderStage.Domain));
    }

    [Theory]
    [MemberData(nameof(Written))]
    public void The_metadata_of_HLSL_says_what_the_tessellation_stages_are(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-5.0.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, "hlsl-5.0")));
        Assert.Equal(Expected($"{shader}.hlsl-6.0.vulkan.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, "hlsl-6.0", ShaderApi.Vulkan)));
    }

    [Theory]
    [MemberData(nameof(GlslWritten))]
    public void The_metadata_of_GLSL_says_what_the_tessellation_stages_are(string shader, string version, ShaderApi api)
    {
        Assert.Equal(Expected($"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.metadata.txt"), ShaderText.Describe(GlslTestEnvironment.Metadata(Project, shader, version, api)));
    }

    [Theory]
    [MemberData(nameof(Written))]
    public void The_metadata_of_Metal_says_what_a_domain_function_is(string shader)
    {
        Assert.Equal(Expected($"{shader}.msl-2.3.metadata.txt"), ShaderText.Describe(MetalTestEnvironment.Metadata(Project, shader)));
    }

    /// <summary>
    /// A shader that tessellates has four stages, the hull and the domain function between the
    /// vertex and the pixel function, and a geometry function behind the domain function. The
    /// hull stage says the control points a patch has when it is read and when it leaves, the
    /// shape of the patch, how its edges are divided, what it becomes and which way its
    /// triangles turn; the domain stage the control points it reads, the shape and what the
    /// patch becomes. In both languages and for every graphics API.
    /// </summary>
    [Fact]
    public void The_metadata_has_the_patch_in_both_languages()
    {
        foreach (Patch patch in All)
        {
            ShaderMetadata[] all =
            {
                HlslTestEnvironment.Metadata(Project, patch.Shader, "hlsl-5.0"),
                HlslTestEnvironment.Metadata(Project, patch.Shader, "hlsl-6.0", ShaderApi.Vulkan),
                GlslTestEnvironment.Metadata(Project, patch.Shader, "glsl-4.00"),
                GlslTestEnvironment.Metadata(Project, patch.Shader, "glsl-es-3.10"),
                GlslTestEnvironment.Metadata(Project, patch.Shader, "glsl-es-3.20"),
                GlslTestEnvironment.Metadata(Project, patch.Shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan)
            };
            foreach (ShaderMetadata metadata in all)
            {
                Assert.Equal(StagesOf(patch), metadata.Stages.Select(stage => stage.Stage));
                ShaderStageInfo hull = metadata.Stages[1];
                Assert.Equal((ShaderPrimitive.Patches, patch.Read, patch.Written, patch.Domain, patch.Partitioning, patch.Into, patch.Clockwise),
                    (hull.InputPrimitive, hull.InputControlPoints, hull.OutputControlPoints, hull.PatchDomain, hull.Partitioning, hull.OutputPrimitive, hull.Clockwise));
                ShaderStageInfo domain = metadata.Stages[2];
                Assert.Equal((ShaderPrimitive.Patches, patch.Written, 0, patch.Domain, ShaderPartitioning.None, patch.Into, false),
                    (domain.InputPrimitive, domain.InputControlPoints, domain.OutputControlPoints, domain.PatchDomain, domain.Partitioning, domain.OutputPrimitive, domain.Clockwise));

                // The vertex and the pixel stage say nothing of patches.
                Assert.All(new[] { metadata.Stages[0], metadata.Stages[^1] }, other => Assert.Equal((ShaderPrimitive.None, 0, 0, ShaderPatchDomain.None, ShaderPartitioning.None),
                    (other.InputPrimitive, other.InputControlPoints, other.OutputControlPoints, other.PatchDomain, other.Partitioning)));

                // A geometry function behind the domain function reads what the patch is tessellated into.
                if (patch.Geometry) Assert.Equal((ShaderPrimitive.Triangles, ShaderPrimitive.TriangleStrip, 3), (metadata.Stages[3].InputPrimitive, metadata.Stages[3].OutputPrimitive, metadata.Stages[3].MaxVertices));
            }
            Assert.Equal(("hs_5_0", "Hull", "ds_5_0", "Domain"), (all[0].Stages[1].Profile, all[0].Stages[1].EntryPoint, all[0].Stages[2].Profile, all[0].Stages[2].EntryPoint));
            Assert.Equal(("hs_6_0", "ds_6_0"), (all[1].Stages[1].Profile, all[1].Stages[2].Profile));
            Assert.Equal(("400 core", "main", "400 core", "main"), (all[2].Stages[1].Profile, all[2].Stages[1].EntryPoint, all[2].Stages[2].Profile, all[2].Stages[2].EntryPoint));
        }

        // What a function reads of the shader is marked as read by its stage, and the patch constant function is part of the hull stage.
        foreach (ShaderMetadata metadata in new[] { HlslTestEnvironment.Metadata(Project, "Triangles", "hlsl-5.0"), GlslTestEnvironment.Metadata(Project, "Triangles", "glsl-4.00") })
        {
            Assert.Equal(ShaderStages.Hull | ShaderStages.Domain, Assert.Single(metadata.ConstantBuffers).Stages);
            Assert.Equal(ShaderStages.Domain, Assert.Single(metadata.Constants, constant => constant.Name == "Height").Stages);
            Assert.Equal(ShaderStages.Domain, Assert.Single(metadata.Textures).Stages);
            Assert.All(metadata.Samplers, sampler => Assert.Equal(ShaderStages.Domain, sampler.Stages));

            // What the vertex function returns is what the metadata lists as that: the hull function reads it.
            Assert.Equal(new[] { "Position", "UV", "Color" }, metadata.VertexOutputs.Select(element => element.Name));
        }
        foreach (ShaderMetadata metadata in new[] { HlslTestEnvironment.Metadata(Project, "Quads", "hlsl-5.0"), GlslTestEnvironment.Metadata(Project, "Quads", "glsl-4.00") })
        {
            Assert.Equal(ShaderStages.Hull, Assert.Single(metadata.Constants, constant => constant.Name == "Tint").Stages);
        }
    }

    /// <summary>
    /// Metal: the domain function is the first stage, there is no vertex stage, and the vertex
    /// stream of the metadata is what Metal reads for each control point.
    /// </summary>
    [Theory]
    [InlineData("Triangles", 3, ShaderPatchDomain.Triangle)]
    [InlineData("Quads", 4, ShaderPatchDomain.Quad)]
    public void The_metadata_of_Metal_has_the_domain_function_in_place_of_a_vertex_function(string shader, int points, ShaderPatchDomain shape)
    {
        ShaderMetadata metadata = MetalTestEnvironment.Metadata(Project, shader);
        Assert.Equal(new[] { ShaderStage.Domain, ShaderStage.Pixel }, metadata.Stages.Select(stage => stage.Stage));
        ShaderStageInfo domain = metadata.Stages[0];
        Assert.Equal(("domain_main", ShaderPrimitive.Patches, points, 0, shape, ShaderPartitioning.None, ShaderPrimitive.Triangles),
            (domain.EntryPoint, domain.InputPrimitive, domain.InputControlPoints, domain.OutputControlPoints, domain.PatchDomain, domain.Partitioning, domain.OutputPrimitive));
        Assert.Equal(new[] { ("Position", 0), ("UV", 1), ("Color", 2) }, metadata.VertexInputs.Select(element => (element.Name, element.Location)));
        Assert.Equal(new[] { "Position", "UV", "Color", "Fade" }, metadata.VertexOutputs.Select(element => element.Name));
        Assert.Equal(ShaderStages.Domain, Assert.Single(metadata.ConstantBuffers).Stages);
        Assert.False(metadata.TryGetStage(ShaderStage.Vertex, out _));
    }

    /// <summary>What each language writes for the shape of a patch, the division of its edges, what it becomes and its control points.</summary>
    [Theory]
    [InlineData("Triangles", "[domain(\"tri\")]\n[partitioning(\"fractional_odd\")]\n[outputtopology(\"triangle_cw\")]\n[outputcontrolpoints(3)]\n[patchconstantfunc(\"PatchConstant\")]\n" +
        "Control Hull(InputPatch<Control, 3> patch, uint index : SV_OutputControlPointID)\n",
        "[domain(\"tri\")]\nShaded Domain(TriangleFactors factors, float3 location : SV_DomainLocation, const OutputPatch<Control, 3> patch)\n",
        "layout(vertices = 3) out;\n", "layout(triangles, fractional_odd_spacing, ccw) in;\n", "layout(triangles, fractional_odd_spacing, cw) in;\n")]
    [InlineData("Quads", "[domain(\"quad\")]\n[partitioning(\"integer\")]\n[outputtopology(\"triangle_ccw\")]\n[outputcontrolpoints(4)]\n[patchconstantfunc(\"PatchConstant\")]\n" +
        "Pinned Hull(InputPatch<Lifted, 4> patch, uint index : SV_OutputControlPointID, uint primitive : SV_PrimitiveID)\n",
        "[domain(\"quad\")]\nShaded Domain(const OutputPatch<Pinned, 4> patch, QuadFactors factors, float2 location : SV_DomainLocation, uint primitive : SV_PrimitiveID)\n",
        "layout(vertices = 4) out;\n", "layout(quads, equal_spacing, cw) in;\n", "layout(quads, equal_spacing, ccw) in;\n")]
    [InlineData("Lines", "[domain(\"isoline\")]\n[partitioning(\"fractional_even\")]\n[outputtopology(\"line\")]\n[outputcontrolpoints(4)]\n[patchconstantfunc(\"PatchConstant\")]\n" +
        "Control Hull(InputPatch<Control, 4> patch, uint index : SV_OutputControlPointID)\n",
        "[domain(\"isoline\")]\nShaded Domain(float2 location : SV_DomainLocation, const OutputPatch<Control, 4> patch, LineFactors factors)\n",
        "layout(vertices = 4) out;\n", "layout(isolines, fractional_even_spacing) in;\n", "layout(isolines, fractional_even_spacing) in;\n")]
    [InlineData("Dots", "[domain(\"tri\")]\n[partitioning(\"integer\")]\n[outputtopology(\"point\")]\n[outputcontrolpoints(3)]\n[patchconstantfunc(\"PatchConstant\")]\n" +
        "Lifted Hull(InputPatch<Lifted, 1> patch, uint index : SV_OutputControlPointID)\n",
        "[domain(\"tri\")]\nShaded Domain(float3 location : SV_DomainLocation, const OutputPatch<Lifted, 3> patch, TriangleFactors factors)\n",
        "layout(vertices = 3) out;\n", "layout(triangles, equal_spacing, point_mode) in;\n", "layout(triangles, equal_spacing, point_mode) in;\n")]
    public void Each_language_says_the_patch_in_its_own_words(string shader, string hull, string domain, string vertices, string openGl, string vulkan)
    {
        foreach (string standard in new[] { "hlsl-5.0", "hlsl-6.0" })
        {
            string hlsl = HlslTestEnvironment.Source(Project, shader, standard);
            Assert.Contains(hull, hlsl);
            Assert.Contains(domain, hlsl);
        }
        foreach (string version in new[] { "glsl-4.00", "glsl-4.60", "glsl-es-3.20" })
        {
            Assert.Contains(vertices, GlslTestEnvironment.Source(Project, shader, ShaderStage.Hull, version));
            Assert.Contains(openGl, GlslTestEnvironment.Source(Project, shader, ShaderStage.Domain, version));
        }
        Assert.Contains(vertices, GlslTestEnvironment.Source(Project, shader, ShaderStage.Hull, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Contains(vulkan, GlslTestEnvironment.Source(Project, shader, ShaderStage.Domain, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
    }

    /// <summary>
    /// OutputTopology.TriangleCW is clockwise as Direct3D sees a triangle. OpenGL has the
    /// vertical axis of a patch the other way up, so the GLSL for OpenGL and OpenGL ES says the
    /// opposite word; Vulkan has it as Direct3D, so the GLSL for Vulkan says the same word, as
    /// dxc does for the HLSL. The metadata says what the C# says.
    /// </summary>
    [Fact]
    public void The_winding_of_the_triangles_is_written_for_each_graphics_API()
    {
        foreach ((string shader, string direct3d, string openGl, bool clockwise) in new[] { ("Triangles", "cw", "ccw", true), ("Quads", "ccw", "cw", false) })
        {
            Assert.Contains($"[outputtopology(\"triangle_{direct3d}\")]", HlslTestEnvironment.Source(Project, shader, "hlsl-5.0"));
            foreach (string version in new[] { "glsl-4.00", "glsl-4.60", "glsl-es-3.10", "glsl-es-3.20" })
            {
                Assert.Contains($"_spacing, {openGl}) in;", GlslTestEnvironment.Source(Project, shader, ShaderStage.Domain, version));
                Assert.Equal(clockwise, GlslTestEnvironment.Metadata(Project, shader, version).Stages[1].Clockwise);
            }
            foreach (string version in new[] { "glsl-4.50", "glsl-es-3.20" })
            {
                Assert.Contains($"_spacing, {direct3d}) in;", GlslTestEnvironment.Source(Project, shader, ShaderStage.Domain, version, ShaderApi.Vulkan));
                Assert.Equal(clockwise, GlslTestEnvironment.Metadata(Project, shader, version, ShaderApi.Vulkan).Stages[1].Clockwise);
            }
        }
    }

    /// <summary>
    /// GLSL has no patch constant function: the "main" of the hull stage runs for each control
    /// point, writes that one, and calls the patch constant function once, for the first. The
    /// factors are gl_TessLevelOuter and gl_TessLevelInner, and every other value of the patch
    /// a "patch out" variable, which the domain stage reads as "patch in".
    /// </summary>
    [Fact]
    public void The_GLSL_of_the_hull_stage_runs_the_patch_constant_function_once()
    {
        string hull = GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Hull, "glsl-4.00");
        Assert.Contains("layout(vertices = 3) out;\nin vec2 io_TEXCOORD0[];\nin vec4 io_COLOR0[];\nout vec2 ho_TEXCOORD0[];\nout vec4 ho_COLOR0[];\npatch out float po_TEXCOORD3;\n", hull);
        Assert.Contains("TriangleFactors PatchConstant(Control patch_[3], uint primitive)\n", hull);
        Assert.Contains("Control Hull(Control patch_[3], uint index)\n", hull);
        Assert.EndsWith("void main()\n{\n    Control stage_input[3];\n    stage_input[0] = Control(gl_in[0].gl_Position, io_TEXCOORD0[0], io_COLOR0[0]);\n    stage_input[1] = Control(gl_in[1].gl_Position, io_TEXCOORD0[1], io_COLOR0[1]);\n" +
            "    stage_input[2] = Control(gl_in[2].gl_Position, io_TEXCOORD0[2], io_COLOR0[2]);\n    Control stage_output = Hull(stage_input, uint(gl_InvocationID));\n    gl_out[gl_InvocationID].gl_Position = stage_output.Position;\n" +
            "    ho_TEXCOORD0[gl_InvocationID] = stage_output.UV;\n    ho_COLOR0[gl_InvocationID] = stage_output.Color;\n    if (gl_InvocationID == 0)\n    {\n" +
            "        TriangleFactors stage_constants = PatchConstant(stage_input, uint(gl_PrimitiveID));\n        gl_TessLevelOuter[0] = stage_constants.Edges[0];\n        gl_TessLevelOuter[1] = stage_constants.Edges[1];\n" +
            "        gl_TessLevelOuter[2] = stage_constants.Edges[2];\n        gl_TessLevelInner[0] = stage_constants.Inside;\n        po_TEXCOORD3 = stage_constants.Fade;\n    }\n}\n", hull);

        // The domain stage puts the factors and the values of the patch back into the struct, and reads where in the patch the vertex is.
        string domain = GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Domain, "glsl-4.00");
        Assert.Contains("in vec2 ho_TEXCOORD0[];\nin vec4 ho_COLOR0[];\npatch in float po_TEXCOORD3;\nout vec2 do_TEXCOORD0;\nout vec4 do_COLOR0;\nout float do_TEXCOORD1;\n", domain);
        Assert.Contains("    TriangleFactors stage_constants;\n    stage_constants.Edges[0] = gl_TessLevelOuter[0];\n    stage_constants.Edges[1] = gl_TessLevelOuter[1];\n    stage_constants.Edges[2] = gl_TessLevelOuter[2];\n" +
            "    stage_constants.Inside = gl_TessLevelInner[0];\n    stage_constants.Fade = po_TEXCOORD3;\n    Shaded stage_output = Domain(stage_constants, gl_TessCoord, stage_input);\n    gl_Position = stage_output.Position;\n", domain);

        // The vertex stage writes its own names, and the pixel stage reads those of the domain stage.
        Assert.Contains("out vec2 io_TEXCOORD0;\nout vec4 io_COLOR0;\n", GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Vertex, "glsl-4.00"));
        string pixel = GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Pixel, "glsl-4.00");
        Assert.Contains("in vec2 do_TEXCOORD0;\nin vec4 do_COLOR0;\nin float do_TEXCOORD1;\n", pixel);
        Assert.DoesNotContain("io_", pixel);
        Assert.DoesNotContain("ho_", pixel);

        // A quad and an isoline are placed by two numbers; a quad has two factors of its inside, and the number of the patch is a value of the stage.
        string quads = GlslTestEnvironment.Source(Project, "Quads", ShaderStage.Domain, "glsl-4.00");
        Assert.Contains("    stage_constants.Edges[3] = gl_TessLevelOuter[3];\n    stage_constants.Inside[0] = gl_TessLevelInner[0];\n    stage_constants.Inside[1] = gl_TessLevelInner[1];\n    stage_constants.Tint = po_COLOR1;\n" +
            "    stage_constants.Bias = po_TEXCOORD4;\n    Shaded stage_output = Domain(stage_input, stage_constants, gl_TessCoord.xy, uint(gl_PrimitiveID));\n", quads);
        Assert.Contains("    Shaded stage_output = Domain(gl_TessCoord.xy, stage_input);\n", GlslTestEnvironment.Source(Project, "Lines", ShaderStage.Domain, "glsl-4.00"));

        // Control points without a position, one read and three written, and a patch constant function that reads no control points.
        string dots = GlslTestEnvironment.Source(Project, "Dots", ShaderStage.Hull, "glsl-4.00");
        Assert.EndsWith("void main()\n{\n    Lifted stage_input[1];\n    stage_input[0] = Lifted(io_WORLD[0], io_COLOR0[0]);\n    Lifted stage_output = Hull(stage_input, uint(gl_InvocationID));\n    ho_WORLD[gl_InvocationID] = stage_output.World;\n" +
            "    ho_COLOR0[gl_InvocationID] = stage_output.Color;\n    if (gl_InvocationID == 0)\n    {\n        TriangleFactors stage_constants = PatchConstant(uint(gl_PrimitiveID));\n        gl_TessLevelOuter[0] = stage_constants.Edges[0];\n" +
            "        gl_TessLevelOuter[1] = stage_constants.Edges[1];\n        gl_TessLevelOuter[2] = stage_constants.Edges[2];\n        gl_TessLevelInner[0] = stage_constants.Inside;\n        po_TEXCOORD3 = stage_constants.Fade;\n    }\n}\n", dots);
    }

    /// <summary>
    /// For Vulkan every value has its location: what the hull stage reads where the vertex
    /// stage wrote it, the values of a control point counted from 0 again, the values of the
    /// patch behind them, and what the domain stage writes counted from 0 again.
    /// </summary>
    [Fact]
    public void The_GLSL_for_Vulkan_has_a_location_for_every_value_of_a_patch()
    {
        string hull = GlslTestEnvironment.Source(Project, "Quads", ShaderStage.Hull, "glsl-4.50", ShaderApi.Vulkan);
        Assert.Contains("layout(vertices = 4) out;\nlayout(location = 0) in vec3 io_WORLD[];\nlayout(location = 1) in vec4 io_COLOR0[];\nlayout(location = 0) out vec3 ho_WORLD[];\nlayout(location = 1) out vec4 ho_COLOR0[];\n" +
            "layout(location = 2) out float ho_TEXCOORD2[];\nlayout(location = 3) patch out vec4 po_COLOR1;\nlayout(location = 4) patch out vec2 po_TEXCOORD4;\n", hull);
        string domain = GlslTestEnvironment.Source(Project, "Quads", ShaderStage.Domain, "glsl-4.50", ShaderApi.Vulkan);
        Assert.Contains("layout(quads, equal_spacing, ccw) in;\nlayout(location = 0) in vec3 ho_WORLD[];\nlayout(location = 1) in vec4 ho_COLOR0[];\nlayout(location = 2) in float ho_TEXCOORD2[];\nlayout(location = 3) patch in vec4 po_COLOR1;\n" +
            "layout(location = 4) patch in vec2 po_TEXCOORD4;\nlayout(location = 0) out vec2 do_TEXCOORD0;\nlayout(location = 1) out vec4 do_COLOR0;\nlayout(location = 2) out float do_TEXCOORD1;\n", domain);
    }

    /// <summary>
    /// HLSL: a domain function that names no control points or no factors still declares them.
    /// fxc refuses a domain function without the tessellation factors, and dxc gives what the
    /// hull stage writes and the domain stage reads the same locations only when both name the
    /// control points.
    /// </summary>
    [Fact]
    public void The_HLSL_of_a_domain_function_always_declares_the_factors_and_the_control_points()
    {
        // Lines: the C# names the location and the control points, and no factors.
        Assert.Contains("Shaded Domain(float2 location : SV_DomainLocation, const OutputPatch<Control, 4> patch, LineFactors factors)\n", HlslTestEnvironment.Source(Project, "Lines", "hlsl-5.0"));

        // A domain function that names the location alone.
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-location-alone", line => line
            .Replace("public Shaded Domain([DomainLocation] Float2 location, [ArrayLength(4)] Control[] patch)", "public Shaded Domain([DomainLocation] Float2 location)")
            .Replace("output.Position = patch[0].Position * (s * s * s) + patch[1].Position * (3f * s * s * t) + patch[2].Position * (3f * s * t * t) + patch[3].Position * (t * t * t);", "output.Position = new Float4(t, s, 0f, 1f);")
            .Replace("output.Color = Lerp(patch[0].Color, patch[3].Color, t);", "output.Color = new Float4(t, s, 0f, 1f);"));
        string hlsl = HlslTestEnvironment.Source("Tessellation-location-alone", "Lines", "hlsl-5.0");
        Assert.Contains("[domain(\"isoline\")]\nShaded Domain(float2 location : SV_DomainLocation, const OutputPatch<Control, 4> patch, LineFactors factors)\n", hlsl);
        Assert.Contains("    Shaded stage_output = Domain(gl_TessCoord.xy);\n", GlslTestEnvironment.Source("Tessellation-location-alone", "Lines", ShaderStage.Domain, "glsl-4.00"));
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-5.0");
        Assert.True(HlslTestEnvironment.Binary("Tessellation-location-alone", "Lines", "hlsl-5.0").TryGetProgram(ShaderStage.Domain, out byte[] code) && code.Length > 0);
    }

    /// <summary>
    /// The patch constant function of a class that derives from another is the override of the
    /// class that is written, and what it overrides is a function of its own that it calls.
    /// </summary>
    [Fact]
    public void An_override_is_the_patch_constant_function_of_what_it_overrides()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Finer", "hlsl-5.0");
        Assert.Contains("TriangleFactors Triangles_PatchConstant(InputPatch<Control, 3> patch, uint primitive : SV_PrimitiveID)\n", hlsl);
        Assert.Contains("TriangleFactors PatchConstant(InputPatch<Control, 3> patch, uint primitive : SV_PrimitiveID)\n{\n    TriangleFactors factors = Triangles_PatchConstant(patch, primitive);\n", hlsl);
        Assert.Contains("[patchconstantfunc(\"PatchConstant\")]\n", hlsl);
        string glsl = GlslTestEnvironment.Source(Project, "Finer", ShaderStage.Hull, "glsl-4.00");
        Assert.Contains("TriangleFactors Triangles_PatchConstant(Control patch_[3], uint primitive)\n", glsl);
        Assert.Contains("TriangleFactors PatchConstant(Control patch_[3], uint primitive)\n{\n    TriangleFactors factors = Triangles_PatchConstant(patch_, primitive);\n", glsl);
        Assert.Contains("        TriangleFactors stage_constants = PatchConstant(stage_input, uint(gl_PrimitiveID));\n", glsl);
        foreach (ShaderMetadata metadata in new[] { HlslTestEnvironment.Metadata(Project, "Finer", "hlsl-5.0"), GlslTestEnvironment.Metadata(Project, "Finer", "glsl-4.00") })
        {
            Assert.Equal(ShaderStages.Hull, Assert.Single(metadata.Constants, constant => constant.Name == "Boost").Stages);
        }
    }

    /// <summary>A geometry function behind a domain function reads the vertices the domain function returns, under the names the domain stage writes, and the pixel stage reads those of the geometry stage.</summary>
    [Fact]
    public void A_geometry_function_reads_what_the_domain_function_returns()
    {
        Assert.Contains("[maxvertexcount(3)]\nvoid Geometry(triangle Shaded input[3], inout TriangleStream<Shaded> output)\n", HlslTestEnvironment.Source(Project, "Both", "hlsl-5.0"));
        string geometry = GlslTestEnvironment.Source(Project, "Both", ShaderStage.Geometry, "glsl-4.00");
        Assert.Contains("layout(triangles) in;\nlayout(triangle_strip, max_vertices = 3) out;\nin vec2 do_TEXCOORD0[];\nin vec4 do_COLOR0[];\nin float do_TEXCOORD1[];\nout vec2 go_TEXCOORD0;\nout vec4 go_COLOR0;\nout float go_TEXCOORD1;\n", geometry);
        Assert.EndsWith("void main()\n{\n    Shaded stage_input[3];\n    stage_input[0] = Shaded(gl_in[0].gl_Position, do_TEXCOORD0[0], do_COLOR0[0], do_TEXCOORD1[0]);\n    stage_input[1] = Shaded(gl_in[1].gl_Position, do_TEXCOORD0[1], do_COLOR0[1], do_TEXCOORD1[1]);\n" +
            "    stage_input[2] = Shaded(gl_in[2].gl_Position, do_TEXCOORD0[2], do_COLOR0[2], do_TEXCOORD1[2]);\n    Geometry(stage_input);\n}\n", geometry);
        Assert.Contains("in vec2 go_TEXCOORD0;\nin vec4 go_COLOR0;\nin float go_TEXCOORD1;\n", GlslTestEnvironment.Source(Project, "Both", ShaderStage.Pixel, "glsl-4.00"));
    }

    /// <summary>
    /// Metal: the function Metal calls says the shape of the patch and its control points in
    /// front of it, reads the control points as one value of the stage, and copies them into
    /// the array the domain function of the shader reads.
    /// </summary>
    [Fact]
    public void The_Metal_source_reads_the_control_points_of_a_patch()
    {
        string triangles = MetalTestEnvironment.Source(Project, "Triangles", ShaderStage.Domain);
        Assert.Contains("static Shaded Domain(constant Globals& globals, constant Scene& Frame, texture2d<float> Heights, sampler Linear, float3 location, thread Corner (&patch)[3], uint primitive)\n", triangles);
        Assert.Contains("struct domain_point\n{\n    float3 Position [[attribute(0)]];\n    float2 UV [[attribute(1)]];\n    float4 Color [[attribute(2)]];\n};\n\nstruct domain_in\n{\n    patch_control_point<domain_point> points;\n};\n", triangles);
        Assert.Contains("[[patch(triangle, 3)]]\nvertex vertex_out domain_main(domain_in input [[stage_in]], float3 location [[position_in_patch]], uint primitive [[patch_id]], constant Globals& globals [[buffer(0)]], ", triangles);
        Assert.Contains("    Corner stage_patch[3];\n    stage_patch[0].Position = input.points[0].Position;\n    stage_patch[0].UV = input.points[0].UV;\n    stage_patch[0].Color = input.points[0].Color;\n", triangles);
        Assert.Contains("    Shaded stage_output = Domain(globals, Frame, Heights, Linear, location, stage_patch, primitive);\n", triangles);

        string quads = MetalTestEnvironment.Source(Project, "Quads", ShaderStage.Domain);
        Assert.Contains("[[patch(quad, 4)]]\nvertex vertex_out domain_main(domain_in input [[stage_in]], float2 location [[position_in_patch]], constant Globals& globals [[buffer(0)]], constant Scene& Frame [[buffer(1)]])\n", quads);
        Assert.Contains("    Shaded stage_output = Domain(globals, Frame, stage_patch, location);\n", quads);

        // The source is the same text in every version that has a domain function.
        foreach (string version in new[] { "msl-1.2", "msl-2.0", "msl-3.0", "msl-4.1" })
        {
            Assert.Equal(triangles.Split('\n').Skip(1), MetalTestEnvironment.Source(Project, "Triangles", ShaderStage.Domain, version).Split('\n').Skip(1));
        }
        MetalShaderOutput shader = MetalTestEnvironment.Shader(Project, "Triangles");
        Assert.Equal(new[] { "Triangles.domain.metal", "Triangles.frag.metal" }, shader.Sources.Select(source => Path.GetFileName(source.File)));
    }

    /// <summary>The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: every buffer at the same binding, every value of the vertex stream at the same location, and the same patch.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_shader_that_tessellates_is_bound_for_Vulkan_by_GLSL_as_by_HLSL(string shader)
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Project, shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Project, shader, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
        Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)), glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)));
        Assert.Equal(hlsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding, buffer.Stages)), glsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding, buffer.Stages)));
        Assert.Equal(hlsl.Textures.Select(texture => (texture.Name, texture.Set, texture.Binding, texture.Stages)), glsl.Textures.Select(texture => (texture.Name, texture.Set, texture.Binding, texture.Stages)));
        Assert.Equal(hlsl.VertexInputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)), glsl.VertexInputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)));
        Assert.Equal(hlsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)), glsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Location)));
        foreach (int stage in new[] { 1, 2 })
        {
            ShaderStageInfo one = hlsl.Stages[stage];
            ShaderStageInfo other = glsl.Stages[stage];
            Assert.Equal((one.Stage, one.InputPrimitive, one.InputControlPoints, one.OutputControlPoints, one.PatchDomain, one.Partitioning, one.OutputPrimitive, one.Clockwise),
                (other.Stage, other.InputPrimitive, other.InputControlPoints, other.OutputControlPoints, other.PatchDomain, other.Partitioning, other.OutputPrimitive, other.Clockwise));
        }
    }

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach (Patch patch in All)
        {
            foreach (string standard in new[] { "hlsl-5.0", "hlsl-5.1", "hlsl-6.0", "hlsl-6.6" }) yield return new TheoryDataRow<string, string>(patch.Shader, standard);
        }
    }

    private static readonly Dictionary<ShaderPatchDomain, string> FxcDomains = new()
    {
        [ShaderPatchDomain.Triangle] = "domain_tri",
        [ShaderPatchDomain.Quad] = "domain_quad",
        [ShaderPatchDomain.Isoline] = "domain_isoline"
    };

    private static readonly Dictionary<ShaderPartitioning, string> FxcPartitionings = new()
    {
        [ShaderPartitioning.Integer] = "partitioning_integer",
        [ShaderPartitioning.FractionalEven] = "partitioning_fractional_even",
        [ShaderPartitioning.FractionalOdd] = "partitioning_fractional_odd",
        [ShaderPartitioning.Pow2] = "partitioning_pow2"
    };

    private static string FxcOutput(ShaderStageInfo hull)
    {
        if (hull.OutputPrimitive == ShaderPrimitive.Points) return "output_point";
        if (hull.OutputPrimitive == ShaderPrimitive.Lines) return "output_line";
        return hull.Clockwise ? "output_triangle_cw" : "output_triangle_ccw";
    }

    private static string[] Declared(string listing)
    {
        return listing.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith("dcl_", StringComparison.Ordinal)).ToArray();
    }

    /// <summary>
    /// fxc compiles a hull and a domain function for hs_5_0 and ds_5_0, and 5.1, and dxc for
    /// 6.0 and later, and the file of the shader has their programs between the two others.
    /// The listings of fxc have the patch the metadata has.
    /// </summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compilers_of_Direct3D_take_a_hull_and_a_domain_function(string shader, string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        Patch patch = Find(shader);
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Assert.Equal(StagesOf(patch), binary.Metadata.Stages.Select(each => each.Stage));
        string numbers = standard.Substring("hlsl-".Length).Replace('.', '_');
        ShaderStageInfo hull = binary.Metadata.Stages[1];
        ShaderStageInfo domain = binary.Metadata.Stages[2];
        Assert.Equal(("hs_" + numbers, "ds_" + numbers), (hull.Profile, domain.Profile));
        Assert.Equal(Enumerable.Range(0, binary.Metadata.Stages.Length), binary.Metadata.Stages.Select(each => each.Program));
        Assert.Equal(binary.Metadata.Stages.Length, binary.Programs.Length);
        Assert.All(binary.Programs, program => Assert.NotEmpty(program.Code));
        Assert.True(binary.TryGetProgram(ShaderStage.Hull, out byte[] hullCode));
        Assert.Same(binary.Programs[1].Code, hullCode);
        Assert.True(binary.TryGetProgram(ShaderStage.Domain, out byte[] domainCode));
        Assert.Same(binary.Programs[2].Code, domainCode);

        string listing = HlslTestEnvironment.Listing(Project, shader, standard, ShaderStage.Hull);
        if (HlslTestEnvironment.IsDxcListing(listing)) return;
        string[] declared = Declared(listing);
        Assert.Contains("dcl_input_control_point_count " + hull.InputControlPoints, declared);
        Assert.Contains("dcl_output_control_point_count " + hull.OutputControlPoints, declared);
        Assert.Contains("dcl_tessellator_domain " + FxcDomains[hull.PatchDomain], declared);
        Assert.Contains("dcl_tessellator_partitioning " + FxcPartitionings[hull.Partitioning], declared);
        Assert.Contains("dcl_tessellator_output_primitive " + FxcOutput(hull), declared);

        declared = Declared(HlslTestEnvironment.Listing(Project, shader, standard, ShaderStage.Domain));
        Assert.Contains("dcl_input_control_point_count " + domain.InputControlPoints, declared);
        Assert.Contains("dcl_tessellator_domain " + FxcDomains[domain.PatchDomain], declared);
    }

    public static IEnumerable<TheoryDataRow<string, bool>> ForVulkan()
    {
        foreach (Patch patch in All)
        {
            yield return new TheoryDataRow<string, bool>(patch.Shader, true);
            yield return new TheoryDataRow<string, bool>(patch.Shader, false);
        }
    }

    /// <summary>
    /// Vulkan, from both languages: the modules of the hull and the domain function are a
    /// tessellation control and a tessellation evaluation stage, and between them they say the
    /// patch as the metadata does: its shape, how its edges are divided, which way its
    /// triangles turn (clockwise for TriangleCW, from GLSL as from HLSL), points where it
    /// becomes points, and the control points the hull stage writes. A device takes those from
    /// the modules. (glslang says the shape, the division and the turn in the module of the
    /// domain function, and dxc in the one of the hull function.)
    /// </summary>
    [Theory]
    [MemberData(nameof(ForVulkan))]
    public void The_SPIR_V_of_a_hull_and_a_domain_function_says_what_the_metadata_says(string shader, bool hlsl)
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
        Assert.True(binary.Metadata.TryGetStage(ShaderStage.Hull, out ShaderStageInfo hull));
        Assert.True(binary.Metadata.TryGetStage(ShaderStage.Domain, out ShaderStageInfo domain));
        Assert.True(binary.TryGetProgram(ShaderStage.Hull, out byte[] hullCode));
        Assert.True(binary.TryGetProgram(ShaderStage.Domain, out byte[] domainCode));
        var hullModule = new SpirvModule(hullCode);
        var domainModule = new SpirvModule(domainCode);
        Assert.Equal((SpirvModule.ExecutionModelTessellationControl, hull.EntryPoint), Assert.Single(hullModule.EntryPoints));
        Assert.Equal((SpirvModule.ExecutionModelTessellationEvaluation, domain.EntryPoint), Assert.Single(domainModule.EntryPoints));
        Assert.Equal(hull.OutputControlPoints, hullModule.OutputVertices);

        int[] modes = hullModule.Modes.Concat(domainModule.Modes).Distinct().ToArray();
        int shape = hull.PatchDomain == ShaderPatchDomain.Triangle ? SpirvModule.ModeTriangles : hull.PatchDomain == ShaderPatchDomain.Quad ? SpirvModule.ModeQuads : SpirvModule.ModeIsolines;
        Assert.Contains(shape, modes);
        Assert.Contains(shape, domainModule.Modes);
        foreach (int other in new[] { SpirvModule.ModeTriangles, SpirvModule.ModeQuads, SpirvModule.ModeIsolines }.Where(each => each != shape)) Assert.DoesNotContain(other, modes);

        int spacing = hull.Partitioning == ShaderPartitioning.Integer ? SpirvModule.ModeSpacingEqual : hull.Partitioning == ShaderPartitioning.FractionalEven ? SpirvModule.ModeSpacingFractionalEven : SpirvModule.ModeSpacingFractionalOdd;
        Assert.Contains(spacing, modes);
        foreach (int other in new[] { SpirvModule.ModeSpacingEqual, SpirvModule.ModeSpacingFractionalEven, SpirvModule.ModeSpacingFractionalOdd }.Where(each => each != spacing)) Assert.DoesNotContain(other, modes);

        Assert.Equal(hull.OutputPrimitive == ShaderPrimitive.Points, modes.Contains(SpirvModule.ModePointMode));
        if (hull.OutputPrimitive == ShaderPrimitive.Triangles)
        {
            Assert.Contains(hull.Clockwise ? SpirvModule.ModeVertexOrderCw : SpirvModule.ModeVertexOrderCcw, modes);
            Assert.DoesNotContain(hull.Clockwise ? SpirvModule.ModeVertexOrderCcw : SpirvModule.ModeVertexOrderCw, modes);
        }
    }

    /// <summary>
    /// The command line builds the shaders of a project that tessellates for each language:
    /// "&lt;Class&gt;.hlsl" has the functions, GLSL has two sources of their own for them,
    /// "&lt;Class&gt;.tesc" and "&lt;Class&gt;.tese", and Metal "&lt;Class&gt;.domain.metal".
    /// </summary>
    [Theory]
    [InlineData("fxc", "--arch hlsl-5.0 --target d3d-11", "Lines.hlsl", "Lines.hlsl", 6)]
    [InlineData("fxc", "", "Lines.hlsl", "Lines.hlsl", 6)]
    [InlineData("dxc", "--target d3d-12", "Lines.hlsl", "Lines.hlsl", 6)]
    [InlineData("dxc", "--target vulkan-1.1 --target-extension vulkan-tessellation,vulkan-geometry", "Lines.hlsl", "Lines.hlsl", 6)]
    [InlineData("driver", "--arch glsl-4.00", "Lines.tesc", "Lines.tese", 25)]
    [InlineData("driver", "--target opengl-4.6", "Lines.tesc", "Lines.tese", 25)]
    [InlineData("driver", "--target gles-3.2", "Lines.tesc", "Lines.tese", 25)]
    [InlineData("driver", "--arch glsl-es-3.10 --target-extension gles-tessellation,gles-geometry", "Lines.tesc", "Lines.tese", 25)]
    [InlineData("glslc", "--target-extension vulkan-tessellation,vulkan-geometry", "Lines.tesc", "Lines.tese", 25)]
    [InlineData("glslc", "--arch glsl-es-3.10 --target-extension VULKAN-TESSELLATION,vulkan-geometry", "Lines.tesc", "Lines.tese", 25)]
    [InlineData("metal", "", "Quads.domain.metal", "Quads.frag.metal", 4)]
    [InlineData("metal", "--arch msl-1.2", "Quads.domain.metal", "Quads.frag.metal", 4)]
    public void The_command_line_writes_the_sources_of_a_shader_that_tessellates(string compiler, string more, string one, string other, int files)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "tessellation-command-line-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        string written = string.Join(", ", Directory.GetFiles(output).Select(Path.GetFileName));
        Assert.True(File.Exists(Path.Combine(output, one)), written);
        Assert.True(File.Exists(Path.Combine(output, other)), written);
        Assert.Equal(files, Directory.GetFiles(output).Length);
    }

    // ---------------------------------------------------------------------------------------------
    // The versions and the graphics APIs that tessellate
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL 5.0 is the first with a hull and a domain function, GLSL 4.00 and GLSL ES 3.20, and
    /// the Metal Shading Language 1.2 with a domain function: an older version is an error that
    /// says so, where each of the functions stands.
    /// </summary>
    [Fact]
    public void A_version_that_does_not_tessellate_is_refused_with_the_first_that_does()
    {
        // Finer overrides the patch constant function and has no attribute of its own, and Both has those of Triangles.
        foreach (string standard in new[] { "hlsl-3.0", "hlsl-4.0", "hlsl-4.1" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            foreach (string function in new[] { "A hull function ([Hull])", "A patch constant function ([PatchConstant])", "A domain function ([Domain])" })
            {
                Assert.Equal(4, hlsl.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains(function + " needs HLSL 5.0, and the shaders are built for HLSL " + standard.Substring(5), StringComparison.Ordinal)));
            }
        }
        foreach ((string version, string name) in new[] { ("glsl-1.50", "GLSL 1.50"), ("glsl-3.30", "GLSL 3.30"), ("glsl-es-1.00", "GLSL ES 1.00"), ("glsl-es-3.00", "GLSL ES 3.00") })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version);
            Assert.Null(glsl.Emit);
            foreach (string function in new[] { "A hull function ([Hull])", "A patch constant function ([PatchConstant])", "A domain function ([Domain])" })
            {
                Assert.Equal(4, glsl.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains(function + " needs GLSL 4.00 or GLSL ES 3.20, and the shaders are built for " + name, StringComparison.Ordinal)));
            }
        }
        var metal = MetalTestEnvironment.Transpile(Project, "msl-1.1");
        Assert.Null(metal.Emit);
        Assert.Equal(2, metal.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("A domain function ([Domain]) needs MSL 1.2, and the shaders are built for MSL 1.1", StringComparison.Ordinal)));
    }

    /// <summary>Every version of the three languages that tessellates writes the shaders: the versions differ in nothing a hull or a domain function is written with.</summary>
    [Fact]
    public void Every_version_that_tessellates_writes_the_shaders()
    {
        foreach (string standard in HlslTestEnvironment.StandardsFrom(5, 0))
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
                Assert.All(glsl.Emit.Shaders, shader => Assert.Equal(StagesOf(Find(shader.Name)), shader.Sources.Select(source => source.Stage)));
            }
        }
        Assert.Equal(new[] { "glsl-4.00", "glsl-4.10", "glsl-4.20", "glsl-4.30", "glsl-4.40", "glsl-4.50", "glsl-4.60", "glsl-es-3.20" }, GlslVersion.All.Where(version => version.HasTessellation).Select(version => version.Name));
        foreach (MetalVersion version in MetalVersion.All.Where(each => each.Name != "msl-1.1"))
        {
            var metal = MetalTestEnvironment.Transpile(Project, version.Name);
            Assert.True(metal.Emit != null, version.Name + "\n" + string.Join("\n", metal.Diagnostics));
            Assert.All(metal.Emit!.Shaders, shader => Assert.Equal(new[] { ShaderStage.Domain, ShaderStage.Pixel }, shader.Sources.Select(source => source.Stage)));
            Assert.Equal(new[] { "Triangles", "Quads" }, metal.Emit.Shaders.Select(shader => shader.Name));
        }
    }

    /// <summary>
    /// GLSL ES 3.10 has tessellation shaders by an extension of GLSL, which a build writes only
    /// when the command line names it. The analyzer reports nothing: the build does, where the
    /// shader is written, with the name.
    /// </summary>
    [Fact]
    public void GLSL_ES_3_10_tessellates_by_an_extension_the_build_names()
    {
        GlslCompileResult without = GlslTestEnvironment.TranspileWith(Project, "glsl-es-3.10", GlslExtensions.GlesGeometry);
        Assert.Null(without.Emit);
        CompilerDiagnostic[] errors = without.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
        Assert.All(errors, error => Assert.Equal(GlslCompiler.EmitErrorId, error.Id));
        Assert.Contains(errors, error => error.Message == "Shader 'Demo.Triangles': it has a hull function ('Hull') and a domain function ('Domain'). GLSL ES 3.10 has that by the extension GL_EXT_tessellation_shader only, which not all graphics hardware has. " +
            "Do without it, or add '--target-extension gles-tessellation', which writes it with '#extension GL_EXT_tessellation_shader : require', for the hardware that has the extension.");

        // With the name the hull and the domain stage ask for the extension, a geometry stage for its own, and no other stage for anything.
        GlslCompileResult with = GlslTestEnvironment.TranspileWith(Project, "glsl-es-3.10", GlslExtensions.GlesTessellation, GlslExtensions.GlesGeometry);
        Assert.NotNull(with.Emit);
        foreach (GlslShaderOutput shader in with.Emit!.Shaders)
        {
            foreach (GlslStageSource source in shader.Sources)
            {
                string[] asks = source.Stage == ShaderStage.Hull || source.Stage == ShaderStage.Domain ? new[] { "GL_EXT_tessellation_shader" }
                    : source.Stage == ShaderStage.Geometry ? new[] { "GL_EXT_geometry_shader" } : Array.Empty<string>();
                Assert.Equal(asks, GlslTestEnvironment.Asks(source.Text));
            }
        }
        Assert.StartsWith("#version 310 es\n// Quads: the domain function 'Domain' as GLSL ES 3.10 for OpenGL, written by CS2X from the class Demo.Quads.\n#extension GL_EXT_tessellation_shader : require\n\nprecision highp float;\n",
            GlslTestEnvironment.Source(Project, "Quads", ShaderStage.Domain, "glsl-es-3.10"));

        // GLSL ES 3.20 and GLSL 4.00 tessellate always, and ask for nothing.
        foreach (string version in new[] { "glsl-es-3.20", "glsl-4.00" })
        {
            Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Hull, version)));
            Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Domain, version)));
        }
    }

    /// <summary>
    /// Vulkan runs a hull and a domain function only on a device with the feature
    /// tessellationShader, so a build for Vulkan, from either language, has them only with the
    /// extension of the target that names the feature. Direct3D 11 and later, OpenGL 4.0 and
    /// later and OpenGL ES 3.2 run them always.
    /// </summary>
    [Fact]
    public void Vulkan_tessellates_only_with_the_extension_that_names_the_feature()
    {
        const string expected = "Shader 'Demo.Triangles': it has a hull function ('Hull') and a domain function ('Domain'). Vulkan runs them only on a device that has the feature tessellationShader, which not all graphics hardware has. " +
            "Draw without them, or add '--target-extension vulkan-tessellation', which builds it for the devices that have the feature: the program has to ask the device for it.";

        var hlslOptions = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-6.0"), Api = ShaderApi.Vulkan };
        HlslCompileResult hlsl = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Tessellation-vulkan-without"), hlslOptions);
        Assert.False(hlsl.Success);
        Assert.Contains(hlsl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == HlslCompiler.EmitErrorId && diagnostic.Message == expected);

        var glslOptions = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(GlslTestEnvironment.VulkanVersionName), Api = ShaderApi.Vulkan };
        GlslCompileResult glsl = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(GlslTestEnvironment.ArtifactsDirectory, "Tessellation-vulkan-without"), glslOptions);
        Assert.Null(glsl.Emit);
        Assert.Contains(glsl.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == GlslCompiler.EmitErrorId && diagnostic.Message == expected);

        // With the name both languages write it, and GLSL ES 3.10 asks for the extension of GLSL that has the words.
        Assert.True(HlslTestEnvironment.Transpile(Project, "hlsl-6.0", ShaderApi.Vulkan).Success);
        Assert.NotNull(GlslTestEnvironment.Transpile(Project, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan).Emit);
        Assert.Equal(new[] { "GL_EXT_tessellation_shader" }, GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Hull, "glsl-es-3.10", ShaderApi.Vulkan)));
        Assert.Equal(new[] { "GL_EXT_tessellation_shader" }, GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Domain, "glsl-es-3.10", ShaderApi.Vulkan)));
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Hull, "glsl-es-3.20", ShaderApi.Vulkan)));
        Assert.Empty(GlslTestEnvironment.Asks(GlslTestEnvironment.Source(Project, "Triangles", ShaderStage.Domain, "glsl-4.50", ShaderApi.Vulkan)));
    }

    /// <summary>
    /// The Metal Shading Language has no hull function: Metal tessellates by factors a program
    /// gives it. So the Metal core library has neither [Hull] nor [PatchConstant] nor what
    /// belongs to them, and the C# compiler says so.
    /// </summary>
    [Fact]
    public void The_Metal_core_library_has_no_hull_function()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-hull-for-metal", line => line.Replace("#if !CS2X_METAL", "#if true"));
        var result = MetalTestEnvironment.Transpile("Tessellation-hull-for-metal");
        Assert.Null(result.Emit);
        CompilerDiagnostic[] errors = result.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
        foreach (string name in new[] { "'Hull'", "'PatchConstant'", "'OutputControlPointId'", "'TessFactor'", "'InsideTessFactor'" })
        {
            Assert.Contains(errors, error => error.Id == "CS0246" && error.Message.Contains(name, StringComparison.Ordinal));
        }
        Assert.Contains(errors, error => error.Id == "CS0103" && error.Message.Contains("'Partitioning'", StringComparison.Ordinal));
        Assert.Contains(errors, error => error.Id == "CS0103" && error.Message.Contains("'OutputTopology'", StringComparison.Ordinal));
        Assert.Contains(errors, error => error.Id == "CS0117" && error.Message.Contains("'Isoline'", StringComparison.Ordinal));
        Assert.All(errors, error => Assert.StartsWith("CS0", error.Id));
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

    private static string MetalError(string project)
    {
        var result = MetalTestEnvironment.Transpile(project);
        Assert.True(result.Emit == null, project + " was written");
        CompilerDiagnostic[] errors = result.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
        Assert.All(errors, error => Assert.Equal(MetalCompiler.EmitErrorId, error.Id));
        return string.Join("\n", errors.Select(error => error.Message));
    }

    /// <summary>For each emitter error of both languages: the same message from HLSL and from GLSL.</summary>
    private static void AssertBothRefuse(string project, string expected)
    {
        Assert.Equal(expected, HlslError(project, "hlsl-5.0"));
        Assert.Equal(expected, GlslError(project, "glsl-4.00"));
    }

    /// <summary>What a patch is tessellated into goes with its shape: a triangle and a quad become triangles or points, an isoline lines or points.</summary>
    [Fact]
    public void What_a_patch_becomes_goes_with_its_shape()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-triangle-to-lines", line => line.Replace("OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3", "OutputTopology = OutputTopology.Line, OutputControlPoints = 3"));
        AssertBothRefuse("Tessellation-triangle-to-lines", "Shader 'Demo.Triangles': the hull function 'Hull' tessellates into lines (OutputTopology.Line), and the domain function 'Domain' says the patch is a triangle, " +
            "which is tessellated into triangles: OutputTopology.TriangleCW or TriangleCCW, or Point.");

        HlslTestEnvironment.ChangedProject(Project, "Tessellation-isoline-to-triangles", line => line.Replace("OutputTopology = OutputTopology.Line, OutputControlPoints = 4", "OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 4"));
        AssertBothRefuse("Tessellation-isoline-to-triangles", "Shader 'Demo.Lines': the hull function 'Hull' tessellates into triangles (OutputTopology.TriangleCW), and the domain function 'Domain' says the patch is an isoline, " +
            "which is tessellated into lines: OutputTopology.Line, or Point.");
    }

    /// <summary>The tessellation factors are those of the shape the domain function says: three edges and one inside for a triangle, four and two for a quad, two and none for an isoline.</summary>
    [Fact]
    public void The_factors_are_those_of_the_shape_of_the_patch()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-other-factors", line => line.Replace("[Domain(PatchDomain.Isoline)]", "[Domain(PatchDomain.Quad)]")
            .Replace("OutputTopology = OutputTopology.Line, OutputControlPoints = 4", "OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 4"));
        AssertBothRefuse("Tessellation-other-factors", "Shader 'Demo.Lines': 'LineFactors', which the patch constant function returns, has not the tessellation factors of a quad, which is what the domain function 'Domain' says the patch is: " +
            "a quad has the factors of its four edges ([TessFactor, ArrayLength(4)] on an array of float) and the two factors of its inside ([InsideTessFactor, ArrayLength(2)] on an array of float).");

        // What the domain function is given as the constants of its patch is what the patch constant function returns.
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-other-constants", line => line.Replace("Domain(TriangleFactors factors, [DomainLocation]", "Domain(QuadFactors factors, [DomainLocation]")
            .Replace("output.Fade = factors.Fade + factors.Edges[1] * 0.125f;", "output.Fade = factors.Edges[1] * 0.125f;"));
        AssertBothRefuse("Tessellation-other-constants", "Shader 'Demo.Triangles': parameter 'factors' of the domain function 'Domain' is what the patch constant function returned: the struct 'TriangleFactors' that 'PatchConstant' returns, passed by value.");
    }

    /// <summary>
    /// The three functions read one patch: the hull and the patch constant function the control
    /// points the vertex function returns, as many in both, and the domain function those the
    /// hull function returns, as many as it says.
    /// </summary>
    [Fact]
    public void The_three_functions_read_the_same_patch()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-two-patches", line => line.Replace("PatchConstant([ArrayLength(3)] Control[] patch, [PrimitiveId]", "PatchConstant([ArrayLength(4)] Control[] patch, [PrimitiveId]"));
        AssertBothRefuse("Tessellation-two-patches", "Shader 'Demo.Triangles': the patch constant function 'PatchConstant' reads a patch of 4 control points, and the hull function 'Hull' one of 3. They read the same patch.");

        HlslTestEnvironment.ChangedProject(Project, "Tessellation-more-read", line => line.Replace("Float3 location, [ArrayLength(3)] Control[] patch)", "Float3 location, [ArrayLength(4)] Control[] patch)"));
        AssertBothRefuse("Tessellation-more-read", "Shader 'Demo.Triangles': the domain function 'Domain' reads a patch of 4 control points, and the hull function 'Hull' returns 3 ([Hull(OutputControlPoints = 3)]).");

        HlslTestEnvironment.ChangedProject(Project, "Tessellation-other-returned", line => line.Replace("Float2 location, [ArrayLength(4)] Control[] patch)", "Float2 location, [ArrayLength(4)] Shaded[] patch)"));
        AssertBothRefuse("Tessellation-other-returned", "Shader 'Demo.Lines': the domain function 'Domain' reads control points of 'Shaded', and the hull function returns 'Control'. " +
            "The domain function reads the control points as the hull function returns them: the array is one of that struct.");

        HlslTestEnvironment.ChangedProject(Project, "Tessellation-other-read", line => line.Replace("Lifted Hull([ArrayLength(1)] Lifted[] patch", "Lifted Hull([ArrayLength(1)] Pinned[] patch")
            .Replace("Lifted output = patch[0];", "Lifted output; output.World = patch[0].World; output.Color = patch[0].Color;"));
        AssertBothRefuse("Tessellation-other-read", "Shader 'Demo.Dots': the hull function 'Hull' reads control points of 'Pinned', and the vertex function returns 'Lifted'. " +
            "The hull function reads the control points as the vertex function returns them: the array is one of that struct.");
    }

    /// <summary>A geometry function behind a domain function reads what the patch is tessellated into.</summary>
    [Fact]
    public void A_geometry_function_reads_the_primitive_a_patch_becomes()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-geometry-of-lines", line => line.Replace("[ArrayLength(3)] Shaded[] input", "[ArrayLength(2)] Shaded[] input"));
        AssertBothRefuse("Tessellation-geometry-of-lines", "Shader 'Demo.Both': the geometry function 'Geometry' reads lines ([ArrayLength(2)]), and the hull function 'Hull' tessellates its patch into triangles: [ArrayLength(3)].");
    }

    /// <summary>The pixel function reads what the domain function returns, so every value it reads is one of that struct, with the same type. In Metal too, where the domain function stands in place of the vertex function.</summary>
    [Fact]
    public void The_pixel_function_reads_what_the_domain_function_returns()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-other-pixel", line => line.Replace("public Float4 Pixel(Shaded input)", "public Float4 Pixel(Wide input)")
            .Replace("    public struct Shaded", "    public struct Wide { [Position] public Float4 Position; [TexCoord] public Float2 UV; [Color] public Float4 Color; [TexCoord(1)] public float Fade; [TexCoord(5)] public float Extra; }\n\n    [VertexOutPixelIn]\n    public struct Shaded"));
        const string expected = "Shader 'Demo.Triangles': the pixel function reads 'Extra' (TEXCOORD5), which the domain function does not return.";
        Assert.Equal(expected, HlslError("Tessellation-other-pixel", "hlsl-5.0"));
        Assert.Equal(expected, HlslError("Tessellation-other-pixel", "hlsl-6.0", ShaderApi.Vulkan));
        Assert.Equal(expected, GlslError("Tessellation-other-pixel", "glsl-4.00"));
        Assert.Equal(expected, GlslError("Tessellation-other-pixel", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Equal("Shader 'Demo.Triangles': the pixel function reads 'Extra' of 'Wide' (TEXCOORD5), which the domain function does not return: 'Shaded' has no field with that semantic.", MetalError("Tessellation-other-pixel"));

        // The same value with another type.
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-other-type", line => line.Replace("public Float4 Pixel(Shaded input)", "public Float4 Pixel(Wide input)").Replace("new Float4(input.UV, 0f, 0f)", "new Float4(input.UV, 0f)")
            .Replace("    public struct Shaded", "    public struct Wide { [Position] public Float4 Position; [TexCoord] public Float3 UV; [Color] public Float4 Color; [TexCoord(1)] public float Fade; }\n\n    [VertexOutPixelIn]\n    public struct Shaded"));
        const string typed = "Shader 'Demo.Triangles': the pixel function reads 'UV' (TEXCOORD0) as float3, and the domain function returns it as float2.";
        Assert.Equal(typed, HlslError("Tessellation-other-type", "hlsl-5.0"));
        Assert.Equal(typed, GlslError("Tessellation-other-type", "glsl-4.00"));
        Assert.Equal("Shader 'Demo.Triangles': the pixel function reads 'UV' of 'Wide' (TEXCOORD0) as float3, and the domain function returns it as float2 ('UV' of 'Shaded'). Metal hands a value on only as the type it was written as.",
            MetalError("Tessellation-other-type"));
    }

    /// <summary>
    /// Partitioning.Pow2 is a division of an edge Direct3D alone has. A build for Direct3D
    /// writes it; a build for Vulkan, from either language, and one for OpenGL say so.
    /// </summary>
    [Fact]
    public void Pow2_is_for_Direct3D_alone()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-pow2", line => line.Replace("Partitioning.Integer, OutputTopology = OutputTopology.TriangleCCW", "Partitioning.Pow2, OutputTopology = OutputTopology.TriangleCCW"));
        Assert.Contains("[partitioning(\"pow2\")]\n", HlslTestEnvironment.Source("Tessellation-pow2", "Quads", "hlsl-5.0"));
        Assert.Equal(ShaderPartitioning.Pow2, HlslTestEnvironment.Metadata("Tessellation-pow2", "Quads", "hlsl-6.0").Stages[1].Partitioning);

        const string glsl = "Shader 'Demo.Quads': the hull function 'Hull' has Partitioning.Pow2, which Direct3D alone has: GLSL divides an edge into a whole number of parts (Integer, equal_spacing) or with two parts that grow (FractionalEven, FractionalOdd).";
        Assert.Equal(glsl, GlslError("Tessellation-pow2", "glsl-4.00"));
        Assert.Equal(glsl, GlslError("Tessellation-pow2", "glsl-es-3.20"));
        Assert.Equal(glsl, GlslError("Tessellation-pow2", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Equal("Shader 'Demo.Quads': the hull function 'Hull' has Partitioning.Pow2, which Direct3D alone has: Vulkan divides an edge into a whole number of parts (Integer) or with two parts that grow (FractionalEven, FractionalOdd).",
            HlslError("Tessellation-pow2", "hlsl-6.0", ShaderApi.Vulkan));

        // fxc says the same word in its listing.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-5.0");
        Assert.Contains("dcl_tessellator_partitioning partitioning_pow2", Declared(HlslTestEnvironment.Listing("Tessellation-pow2", "Quads", "hlsl-5.0", ShaderStage.Hull)));
    }

    /// <summary>
    /// A buffer of elements and a texture that is written in a hull or a domain function are
    /// what they are in a vertex function: Direct3D 11 lets neither write, Vulkan lets both
    /// write only on a device with a feature, and OpenGL promises neither a buffer of elements
    /// at all.
    /// </summary>
    [Fact]
    public void A_hull_and_a_domain_function_use_buffers_of_elements_as_a_vertex_function_does()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-writes", line => line
            .Replace("        public float Size = 0.5f;", "        public float Size = 0.5f;\n        public RWStructuredBuffer<float> Counts;")
            .Replace("                output.World.X += Size;", "                output.World.X += Size;\n                Counts[0] = Size;"));
        Assert.Contains("Shader 'Demo.Dots': the hull function uses the buffer 'Counts', which a shader writes. Direct3D 11 lets a pixel function write and no hull function (that came with Direct3D 11.1); " +
            "a hull function writes in a build for Direct3D 12 (--target d3d-12).", HlslError("Tessellation-writes", "hlsl-5.0"));
        Assert.Contains("Shader 'Demo.Dots': the hull function uses the buffer 'Counts', which a shader writes. Vulkan lets a hull function use one only on a device with the feature vertexPipelineStoresAndAtomics, " +
            "which not all graphics hardware has. A buffer the function only reads is a StructuredBuffer, which every device takes. To build it as it is, add '--target-extension vulkan-vertex-stores', which builds it for the devices that have the feature: the program has to ask the device for it.", HlslError("Tessellation-writes", "hlsl-6.0", ShaderApi.Vulkan));
        Assert.Contains("Shader 'Demo.Dots': the hull function uses the buffer 'Counts', which a shader writes. Vulkan lets a hull function use one only on a device with the feature vertexPipelineStoresAndAtomics, ",
            GlslError("Tessellation-writes", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));
        Assert.Contains("Shader 'Demo.Dots': the hull function uses the buffer 'Counts'. OpenGL promises a buffer of elements (a shader storage block) to a pixel function and not to a hull function, where a device may have none (GL_MAX_TESS_CONTROL_SHADER_STORAGE_BLOCKS may be 0). " +
            "To build it as it is, add '--target-extension opengl-vertex-storage', which builds it for the devices that have some: the program has to ask the device.", GlslError("Tessellation-writes", "glsl-4.30"));

        // Direct3D 12 lets every function write.
        var twelve = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-5.1"), ApiVersion = HlslCompiler.GraphicsApis.First(api => api.Name == "d3d-12") };
        HlslCompileResult written = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Tessellation-writes"), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Tessellation-writes-d3d-12"), twelve);
        Assert.True(written.Success, string.Join("\n", written.Diagnostics));
        Assert.Equal(ShaderStages.Hull, Assert.Single(written.Emit!.Shaders.Single(shader => shader.Name == "Dots").Metadata.Buffers).Stages);

        // A buffer a domain function only reads: Direct3D and Vulkan let every function read one, and OpenGL promises a domain function none.
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-reads", line => line
            .Replace("        public float Size = 0.5f;", "        public float Size = 0.5f;\n        public StructuredBuffer<float> Sizes;")
            .Replace("            output.Fade = factors.Fade;", "            output.Fade = factors.Fade + Sizes[0];"));
        Assert.True(HlslTestEnvironment.Transpile("Tessellation-reads", "hlsl-5.0").Success);
        Assert.Equal(ShaderStages.Domain, Assert.Single(HlslTestEnvironment.Metadata("Tessellation-reads", "Dots", "hlsl-5.0").Buffers).Stages);
        Assert.True(HlslTestEnvironment.Transpile("Tessellation-reads", "hlsl-6.0", ShaderApi.Vulkan).Success);
        Assert.NotNull(GlslTestEnvironment.Transpile("Tessellation-reads", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan).Emit);
        Assert.Contains("Shader 'Demo.Dots': the domain function uses the buffer 'Sizes'. OpenGL promises a buffer of elements (a shader storage block) to a pixel function and not to a domain function, where a device may have none (GL_MAX_TESS_EVALUATION_SHADER_STORAGE_BLOCKS may be 0). " +
            "To build it as it is, add '--target-extension opengl-vertex-storage', which builds it for the devices that have some: the program has to ask the device.", GlslError("Tessellation-reads", "glsl-4.30"));
    }

    /// <summary>
    /// The size of a point (PSIZE) in what a hull function returns is gl_PointSize in GLSL.
    /// OpenGL has it there. OpenGL ES has it by an extension of its own and Vulkan on a device
    /// with a feature, and neither has a name yet, so both are refused. From HLSL it is a value
    /// like any other for Vulkan, as dxc writes it.
    /// </summary>
    [Fact]
    public void The_size_of_a_point_in_a_hull_function_is_for_OpenGL_alone()
    {
        HlslTestEnvironment.ChangedProject(Project, "Tessellation-point-size", line => line.Replace("[TexCoord(2)] public float Weight;", "[Semantic(\"PSIZE\")] public float Weight;"));
        Assert.Contains("Shader 'Demo.Quads': the hull function returns the size of a point ('Weight', PSIZE). OpenGL ES has it there by the extension GL_EXT_tessellation_point_size only, which not all graphics hardware has, " +
            "and CS2X has no extension for it yet.", GlslError("Tessellation-point-size", "glsl-es-3.20"));
        Assert.Contains("Shader 'Demo.Quads': the hull function returns the size of a point ('Weight', PSIZE). Vulkan has it there only on a device with the feature shaderTessellationAndGeometryPointSize, " +
            "which not all graphics hardware has, and CS2X has no extension for it yet.", GlslError("Tessellation-point-size", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan));

        // OpenGL: the hull stage writes gl_out[gl_InvocationID].gl_PointSize, and the domain stage reads gl_in[i].gl_PointSize.
        GlslCompileResult openGl = GlslTestEnvironment.Transpile("Tessellation-point-size", "glsl-4.00");
        Assert.NotNull(openGl.Emit);
        Assert.Contains("    gl_out[gl_InvocationID].gl_PointSize = stage_output.Weight;\n", GlslTestEnvironment.Source("Tessellation-point-size", "Quads", ShaderStage.Hull, "glsl-4.00"));
        Assert.Contains("    stage_input[0] = Pinned(ho_WORLD[0], ho_COLOR0[0], gl_in[0].gl_PointSize);\n", GlslTestEnvironment.Source("Tessellation-point-size", "Quads", ShaderStage.Domain, "glsl-4.00"));

        // HLSL: PSIZE is a semantic like any other, for Direct3D and, as dxc writes it, for Vulkan.
        Assert.True(HlslTestEnvironment.Transpile("Tessellation-point-size", "hlsl-5.0").Success);
        Assert.True(HlslTestEnvironment.Transpile("Tessellation-point-size", "hlsl-6.0", ShaderApi.Vulkan).Success);
    }
}
