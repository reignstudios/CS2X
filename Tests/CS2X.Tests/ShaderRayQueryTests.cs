using CS2X.Core;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Rays a function traces itself (inline ray queries). A shader has the scene the rays are
/// traced in as a field (RaytracingAccelerationStructure), which a program gives it as it
/// gives a texture, and a function of any stage traces a ray with a local of the type
/// RayQuery: TraceRayInline starts it, Proceed goes on to the next thing the function has to
/// decide on, and the query says what the ray hit. HLSL has it from 6.5 on, for Direct3D 12
/// and for Vulkan 1.2 and later; GLSL in 4.60, for Vulkan alone (OpenGL traces no rays, and
/// GLSL ES has none); the Metal Shading Language from 2.4 on. Direct3D 12 and Vulkan trace
/// rays only on a device that has the feature, so a build has them only with the extension
/// of the target.
///
/// Tests/Shaders/RayQuery has three shaders: Shadow (a pixel function that asks, through a
/// function it calls, whether anything lies between two places), Probe (a compute function
/// that uses every member of a query) and Both (two scenes, and three queries of which two
/// are traced at once). Tests/Shaders/Diagnostics/RayQuery is what
/// the analyzers refuse, the same lines for the three targets. Tests/Shaders/RayQueryRun is
/// the shader the devices trace rays with (<see cref="ShaderDeviceTests"/>,
/// <see cref="MetalDeviceTests"/>, <see cref="RayQueryRun"/>).
/// </summary>
public class ShaderRayQueryTests
{
    private const string Project = "RayQuery";
    private const string Hlsl = HlslTestEnvironment.RayQueryStandardName;
    private const string Glsl = "glsl-4.60";
    private const string Msl = "msl-2.4";
    private const ShaderApi Vulkan = ShaderApi.Vulkan;

    /// <summary>The capability a SPIR-V module that traces a ray in a function says it needs (SPV_KHR_ray_query).</summary>
    private const int CapabilityRayQuery = 4472;

    private static readonly (string Shader, ShaderStage[] Stages, ShaderStages Traces, string[] Scenes)[] All =
    {
        ("Shadow", new[] { ShaderStage.Vertex, ShaderStage.Pixel }, ShaderStages.Pixel, new[] { "Scene" }),
        ("Probe", new[] { ShaderStage.Compute }, ShaderStages.Compute, new[] { "Scene" }),
        ("Both", new[] { ShaderStage.Compute }, ShaderStages.Compute, new[] { "Walls", "Glass" })
    };

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    private static string Word(ShaderStage stage) => stage switch { ShaderStage.Vertex => "vert", ShaderStage.Pixel => "frag", _ => "comp" };

    public static IEnumerable<TheoryDataRow<string>> Shaders() => All.Select(each => new TheoryDataRow<string>(each.Shader));

    private static ShaderStage[] StagesOf(string shader) => All.Single(each => each.Shader == shader).Stages;

    private static ShaderStages TracesIn(string shader) => All.Single(each => each.Shader == shader).Traces;

    private static string[] ScenesOf(string shader) => All.Single(each => each.Shader == shader).Scenes;

    /// <summary>The metadata of a shader in each language and for each graphics API it is written for.</summary>
    private static IEnumerable<(string Build, ShaderMetadata Metadata)> Builds(string shader)
    {
        yield return ("HLSL for Direct3D 12", HlslTestEnvironment.Metadata(Project, shader, Hlsl));
        yield return ("HLSL for Vulkan", HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan));
        yield return ("GLSL for Vulkan", GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan));
        yield return ("Metal", MetalTestEnvironment.Metadata(Project, shader, Msl));
    }

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL: the scene has a register of the textures, a query is a local without a value
    /// ("RayQuery&lt;RAY_FLAG_NONE&gt;"), and its members are those of HLSL. The source for
    /// Vulkan is the same text: dxc is told the binding of the register.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_HLSL_of_a_shader_that_traces_rays_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.5.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl));
        Assert.Equal(Expected($"{shader}.hlsl-6.5.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl, Vulkan));
    }

    /// <summary>GLSL: the words of GL_EXT_ray_query, which each stage that traces a ray asks for, and the scene as a uniform with its binding.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_GLSL_of_a_shader_that_traces_rays_is_the_expected_one(string shader)
    {
        foreach (ShaderStage stage in StagesOf(shader))
        {
            Assert.Equal(Expected($"{shader}.{Glsl}.vulkan.{Word(stage)}"), GlslTestEnvironment.Source(Project, shader, stage, Glsl, Vulkan));
        }
    }

    /// <summary>The Metal Shading Language: an intersection query, and the scene as an argument of every function that reads it, with the index of a buffer.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_Metal_source_of_a_shader_that_traces_rays_is_the_expected_one(string shader)
    {
        foreach (ShaderStage stage in StagesOf(shader))
        {
            Assert.Equal(Expected($"{shader}.{Msl}.{Word(stage)}.metal"), MetalTestEnvironment.Source(Project, shader, stage, Msl));
        }
    }

    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_says_where_the_scene_is(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.5.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl)));
        Assert.Equal(Expected($"{shader}.hlsl-6.5.vulkan.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan)));
        Assert.Equal(Expected($"{shader}.{Glsl}.vulkan.metadata.txt"), ShaderText.Describe(GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan)));
        Assert.Equal(Expected($"{shader}.{Msl}.metadata.txt"), ShaderText.Describe(MetalTestEnvironment.Metadata(Project, shader, Msl)));
    }

    /// <summary>
    /// Each scene is listed in every language, in the order of the fields, for the stages
    /// whose functions trace a ray in it and for no other: the pixel stage of Shadow, whose
    /// vertex function traces none. A shader that traces rays has no stage it would not have
    /// otherwise.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_has_the_scene_in_every_language(string shader)
    {
        foreach ((string build, ShaderMetadata metadata) in Builds(shader))
        {
            Assert.Equal(StagesOf(shader), metadata.Stages.Select(stage => stage.Stage));
            Assert.Equal(ScenesOf(shader), metadata.AccelerationStructures.Select(scene => scene.Name));
            Assert.All(metadata.AccelerationStructures, scene => Assert.True(TracesIn(shader) == scene.Stages, build + ": " + scene.Name + ", " + scene.Stages));
            Assert.Empty(metadata.HitGroups);
            Assert.Equal((0, 0), (metadata.MaxPayloadSize, metadata.MaxAttributeSize));
        }
    }

    /// <summary>
    /// Where the scene is, as each graphics API counts. Direct3D: a register of the textures
    /// and the buffers that are read (t), the one [Slot] names or the next free one. Vulkan:
    /// the same slot, and a binding behind every other one of the shader. Metal: the index of
    /// a buffer, counted with the buffers.
    /// </summary>
    [Fact]
    public void The_scene_is_counted_as_each_graphics_API_counts_it()
    {
        // Probe names slot 3, and its buffer that is read has the first register of the textures.
        ShaderMetadata direct3D = HlslTestEnvironment.Metadata(Project, "Probe", Hlsl);
        Assert.Equal((3, -1, -1), (direct3D.AccelerationStructures[0].Slot, direct3D.AccelerationStructures[0].Set, direct3D.AccelerationStructures[0].Binding));
        Assert.Equal(0, Assert.Single(direct3D.Buffers, buffer => buffer.Access == ShaderAccess.Read).Slot);
        Assert.Contains("RaytracingAccelerationStructure Scene : register(t3);\n", HlslTestEnvironment.Source(Project, "Probe", Hlsl));
        Assert.Contains("StructuredBuffer<Asked> Rays : register(t0);\n", HlslTestEnvironment.Source(Project, "Probe", Hlsl));

        // Shadow names none: the first register of the textures.
        Assert.Equal(0, HlslTestEnvironment.Metadata(Project, "Shadow", Hlsl).AccelerationStructures[0].Slot);
        Assert.Contains("RaytracingAccelerationStructure Scene : register(t0);\n", HlslTestEnvironment.Source(Project, "Shadow", Hlsl));

        // Vulkan: the constants, the buffer that is read, the buffer that is written, and then the scene.
        foreach (ShaderMetadata vulkan in new[] { HlslTestEnvironment.Metadata(Project, "Probe", Hlsl, Vulkan), GlslTestEnvironment.Metadata(Project, "Probe", Glsl, Vulkan) })
        {
            Assert.Equal((0, 0), (vulkan.ConstantsSet, vulkan.ConstantsBinding));
            Assert.Equal(new[] { 1, 2 }, vulkan.Buffers.Select(buffer => buffer.Binding));
            Assert.Equal((3, 0, 3), (vulkan.AccelerationStructures[0].Slot, vulkan.AccelerationStructures[0].Set, vulkan.AccelerationStructures[0].Binding));
        }
        Assert.Contains("layout(set = 0, binding = 3) uniform accelerationStructureEXT Scene;\n", GlslTestEnvironment.Source(Project, "Probe", ShaderStage.Compute, Glsl, Vulkan));
        Assert.Contains("layout(set = 0, binding = 1) uniform accelerationStructureEXT Scene;\n", GlslTestEnvironment.Source(Project, "Shadow", ShaderStage.Pixel, Glsl, Vulkan));

        // Metal: the scene of Probe has the index it names, and the constants and the buffers of elements the others. In Shadow it follows the constants.
        ShaderMetadata metal = MetalTestEnvironment.Metadata(Project, "Probe", Msl);
        Assert.Equal((3, -1, -1), (metal.AccelerationStructures[0].Slot, metal.AccelerationStructures[0].Set, metal.AccelerationStructures[0].Binding));
        Assert.Equal(0, metal.ConstantsSlot);
        Assert.Equal(new[] { 1, 2 }, metal.Buffers.Select(buffer => buffer.Slot));
        Assert.Contains("raytracing::instance_acceleration_structure Scene [[buffer(3)]]", MetalTestEnvironment.Source(Project, "Probe", ShaderStage.Compute, Msl));
        Assert.Equal(1, MetalTestEnvironment.Metadata(Project, "Shadow", Msl).AccelerationStructures[0].Slot);
        Assert.Contains("raytracing::instance_acceleration_structure Scene [[buffer(1)]]", MetalTestEnvironment.Source(Project, "Shadow", ShaderStage.Pixel, Msl));
    }

    /// <summary>
    /// A shader may have several scenes, each at a slot of its own, and a function several
    /// queries, which are traced side by side: Both has one scene at the first free slot and
    /// one at the slot it names, two queries in its compute function and a third in a function
    /// that is called while the two are open.
    /// </summary>
    [Fact]
    public void A_shader_has_several_scenes_and_a_function_several_queries()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Both", Hlsl);
        Assert.Contains("RaytracingAccelerationStructure Walls : register(t0);\nRaytracingAccelerationStructure Glass : register(t5);\nRWStructuredBuffer<Depths> Hits : register(u0);\n", hlsl);
        Assert.Contains("    RayQuery<RAY_FLAG_NONE> first;\n    RayQuery<RAY_FLAG_NONE> second;\n    first.TraceRayInline(Walls, RayFlags_ForceOpaque, 255u, ray);\n    second.TraceRayInline(Glass, 17, 15u, ray);\n", hlsl);
        Assert.Contains("    glass.TraceRayInline(Glass, RayFlags_ForceOpaque, 255u, ray);\n", hlsl);
        Assert.Equal(new[] { ("Walls", 0), ("Glass", 5) }, HlslTestEnvironment.Metadata(Project, "Both", Hlsl).AccelerationStructures.Select(scene => (scene.Name, scene.Slot)));

        // Vulkan: the buffer that is written, and then the scenes in the order of their slots.
        foreach (ShaderMetadata vulkan in new[] { HlslTestEnvironment.Metadata(Project, "Both", Hlsl, Vulkan), GlslTestEnvironment.Metadata(Project, "Both", Glsl, Vulkan) })
        {
            Assert.Equal((0, 0), (vulkan.Buffers[0].Set, vulkan.Buffers[0].Binding));
            Assert.Equal(new[] { ("Walls", 0, 0, 1), ("Glass", 5, 0, 2) }, vulkan.AccelerationStructures.Select(scene => (scene.Name, scene.Slot, scene.Set, scene.Binding)));
        }
        string glsl = GlslTestEnvironment.Source(Project, "Both", ShaderStage.Compute, Glsl, Vulkan);
        Assert.Contains("layout(set = 0, binding = 1) uniform accelerationStructureEXT Walls;\nlayout(set = 0, binding = 2) uniform accelerationStructureEXT Glass;\n", glsl);
        Assert.Contains("    rayQueryEXT first;\n    rayQueryEXT second;\n    cs2x_TraceRayInline(first, Walls, RayFlags_ForceOpaque, 255u, ray);\n    cs2x_TraceRayInline(second, Glass, 17, 15u, ray);\n", glsl);

        // Metal: a function is given each scene it or a function it calls traces in, and the buffer takes the index the scenes leave free.
        string metal = MetalTestEnvironment.Source(Project, "Both", ShaderStage.Compute, Msl);
        Assert.Contains("static float Through(raytracing::instance_acceleration_structure Glass, float3 origin, float3 direction)\n", metal);
        Assert.Contains("static void Cs(raytracing::instance_acceleration_structure Walls, raytracing::instance_acceleration_structure Glass, device Depths* Hits, uint3 thread_)\n", metal);
        Assert.Contains("raytracing::instance_acceleration_structure Walls [[buffer(0)]], raytracing::instance_acceleration_structure Glass [[buffer(5)]], device Depths* Hits [[buffer(1)]])\n", metal);
        ShaderMetadata onMetal = MetalTestEnvironment.Metadata(Project, "Both", Msl);
        Assert.Equal(new[] { ("Walls", 0), ("Glass", 5) }, onMetal.AccelerationStructures.Select(scene => (scene.Name, scene.Slot)));
        Assert.Equal(1, onMetal.Buffers[0].Slot);
    }

    /// <summary>
    /// Each language says a query in its own words, and only a stage that traces a ray has
    /// any of them: the vertex stage of Shadow asks for no extension of GLSL, names no scene
    /// and is given none by Metal.
    /// </summary>
    [Fact]
    public void Each_language_says_a_query_in_its_own_words()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Probe", Hlsl);
        Assert.Contains("    RayQuery<RAY_FLAG_NONE> query;\n    query.TraceRayInline(Scene, RayFlags_CullBackFacingTriangles, Mask, ray);\n", hlsl);
        Assert.Contains("    while (query.Proceed())\n", hlsl);
        Assert.Contains("            query.Abort();\n", hlsl);
        Assert.Contains("                query.CommitNonOpaqueTriangleHit();\n", hlsl);
        Assert.Contains("                query.CommitProceduralPrimitiveHit(at);\n", hlsl);
        // The ray is the struct HLSL has, so the source declares none.
        Assert.DoesNotContain("struct RayDesc", hlsl);

        string glsl = GlslTestEnvironment.Source(Project, "Probe", ShaderStage.Compute, Glsl, Vulkan);
        Assert.StartsWith("#version 460 core\n", glsl);
        Assert.Contains("#extension GL_EXT_ray_query : require\n", glsl);
        Assert.Contains("struct RayDesc\n{\n    vec3 Origin;\n    float TMin;\n    vec3 Direction;\n    float TMax;\n};\n", glsl);
        Assert.Contains("void cs2x_TraceRayInline(rayQueryEXT t, accelerationStructureEXT x1, int x2, uint x3, RayDesc x4)\n{\n    rayQueryInitializeEXT(t, x1, uint(x2), x3, x4.Origin, x4.TMin, x4.Direction, x4.TMax);\n}\n", glsl);
        Assert.Contains("    rayQueryEXT query;\n    cs2x_TraceRayInline(query, Scene, RayFlags_CullBackFacingTriangles, Mask, ray);\n", glsl);
        Assert.Contains("    while (rayQueryProceedEXT(query))\n", glsl);
        Assert.Contains("            rayQueryTerminateEXT(query);\n", glsl);
        Assert.Contains("                rayQueryConfirmIntersectionEXT(query);\n", glsl);
        Assert.Contains("                rayQueryGenerateIntersectionEXT(query, at);\n", glsl);
        // A matrix of the query is three rows of four to C#, and GLSL has it as four columns of three.
        Assert.Contains("transpose(rayQueryGetIntersectionObjectToWorldEXT(query, true))", glsl);

        string metal = MetalTestEnvironment.Source(Project, "Probe", ShaderStage.Compute, Msl);
        Assert.Contains("    raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data> query;\n    cs2x_TraceRayInline(query, Scene, RayFlags_CullBackFacingTriangles, globals.Mask, ray_);\n", metal);
        Assert.Contains("static void cs2x_TraceRayInline(thread raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data>& t, raytracing::instance_acceleration_structure x1, int x2, uint x3, RayDesc x4)\n{\n    raytracing::intersection_params p;\n", metal);
        Assert.Contains("    t.reset(raytracing::ray(x4.Origin, x4.Direction, x4.TMin, x4.TMax), x1, x3, p);\n}\n", metal);
        Assert.Contains("    while (query.next())\n", metal);
        Assert.Contains("            query.abort();\n", metal);
        Assert.Contains("                query.commit_triangle_intersection();\n", metal);
        Assert.Contains("                query.commit_bounding_box_intersection(at);\n", metal);

        // A function that traces is given the scene by the function that calls it, since the language has no global a program sets.
        string shadow = MetalTestEnvironment.Source(Project, "Shadow", ShaderStage.Pixel, Msl);
        Assert.Contains("static float Reaches(raytracing::instance_acceleration_structure Scene, float3 from, float3 to)\n", shadow);
        Assert.Contains("    float light = Reaches(Scene, input.World, globals.Light);\n", shadow);

        // The vertex stage traces nothing.
        string vertex = GlslTestEnvironment.Source(Project, "Shadow", ShaderStage.Vertex, Glsl, Vulkan);
        Assert.DoesNotContain("GL_EXT_ray_query", vertex);
        Assert.DoesNotContain("accelerationStructureEXT", vertex);
        Assert.DoesNotContain("RayDesc", vertex);
        Assert.Contains("#extension GL_EXT_ray_query : require\n", GlslTestEnvironment.Source(Project, "Shadow", ShaderStage.Pixel, Glsl, Vulkan));
        Assert.DoesNotContain("raytracing::", MetalTestEnvironment.Source(Project, "Shadow", ShaderStage.Vertex, Msl));
    }

    /// <summary>The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: everything at the same binding, the scene included.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_shader_that_traces_rays_is_bound_for_Vulkan_by_GLSL_as_by_HLSL(string shader)
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan);
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (glsl.Api, (int)glsl.ApiMajor, (int)glsl.ApiMinor));
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (hlsl.Api, (int)hlsl.ApiMajor, (int)hlsl.ApiMinor));
        Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
        Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)), glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)));
        Assert.Equal(hlsl.Buffers.Select(buffer => (buffer.Name, buffer.Stride, buffer.Slot, buffer.Set, buffer.Binding, buffer.Stages)), glsl.Buffers.Select(buffer => (buffer.Name, buffer.Stride, buffer.Slot, buffer.Set, buffer.Binding, buffer.Stages)));
        Assert.Equal(hlsl.AccelerationStructures.Select(scene => (scene.Name, scene.Slot, scene.Set, scene.Binding, scene.Stages)), glsl.AccelerationStructures.Select(scene => (scene.Name, scene.Slot, scene.Set, scene.Binding, scene.Stages)));
        Assert.Equal(hlsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Type, element.Location)), glsl.VertexOutputs.Select(element => (element.Semantic, element.SemanticIndex, element.Type, element.Location)));
    }

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach ((string shader, _, _, _) in All)
        {
            foreach (string standard in new[] { "hlsl-6.5", "hlsl-6.6", "hlsl-6.8" }) yield return new TheoryDataRow<string, string>(shader, standard);
        }
    }

    /// <summary>dxc compiles each stage of a shader that traces rays for Direct3D 12, to a program of its own in the file of the shader (a DXIL container).</summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compiler_of_Direct3D_12_takes_a_function_that_traces_rays(string shader, string standard)
    {
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Assert.Equal((ShaderApi.Direct3D, 12), (binary.Metadata.Api, (int)binary.Metadata.ApiMajor));
        Assert.Equal(StagesOf(shader), binary.Metadata.Stages.Select(stage => stage.Stage));
        foreach (ShaderStage stage in StagesOf(shader))
        {
            Assert.True(binary.TryGetProgram(stage, out byte[] code));
            Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(code, 0, 4));
        }
    }

    public static IEnumerable<TheoryDataRow<string, bool>> ForVulkan()
    {
        foreach ((string shader, _, _, _) in All)
        {
            yield return new TheoryDataRow<string, bool>(shader, true);
            yield return new TheoryDataRow<string, bool>(shader, false);
        }
    }

    /// <summary>
    /// Vulkan, from both languages: the module of a stage that traces a ray says that it needs
    /// ray queries (the capability RayQueryKHR of SPV_KHR_ray_query) and a module of another
    /// stage does not, the modules are written for Vulkan 1.2 (SPIR-V 1.5), and each scene is
    /// at the set and the binding of the metadata. spirv-val takes each module for Vulkan 1.2.
    /// </summary>
    [Theory]
    [MemberData(nameof(ForVulkan))]
    public void The_SPIR_V_of_a_shader_that_traces_rays_says_what_the_metadata_says(string shader, bool hlsl)
    {
        ShaderBinary binary;
        string folder;
        if (hlsl)
        {
            HlslTestEnvironment.SkipWithoutCompiler(Hlsl, Vulkan);
            binary = HlslTestEnvironment.Binary(Project, shader, Hlsl, Vulkan);
            folder = Path.GetDirectoryName(HlslTestEnvironment.Shader(Project, shader, Hlsl, Vulkan).BinaryFile)!;
        }
        else
        {
            GlslTestEnvironment.SkipWithoutGlslc();
            binary = GlslTestEnvironment.Binary(Project, shader, Glsl, Vulkan);
            folder = Path.GetDirectoryName(GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan).BinaryFile)!;
        }
        ShaderMetadata metadata = binary.Metadata;
        Assert.Equal(StagesOf(shader), metadata.Stages.Select(stage => stage.Stage));
        Assert.Equal(ScenesOf(shader), metadata.AccelerationStructures.Select(scene => scene.Name));

        string? validator = GlslTestEnvironment.SdkTool("spirv-val");
        foreach (ShaderStageInfo stage in metadata.Stages)
        {
            Assert.True(binary.TryGetProgram(stage.Stage, out byte[] code));
            var module = new SpirvModule(code);
            Assert.Equal((SpirvModule.ExecutionModelOf(stage.Stage), stage.EntryPoint), Assert.Single(module.EntryPoints));
            Assert.Equal(0x00010500u, module.Version);
            bool traces = (TracesIn(shader) & (ShaderStages)(1 << (int)stage.Stage)) != 0;
            Assert.True(traces == module.Capabilities.Contains(CapabilityRayQuery), $"{shader}, {stage.Stage}: the module {(traces ? "does not say" : "says")} that it needs ray queries.");

            // The names of what a stage reads are in a module only when it was compiled with them: dxc keeps them, and glslc as a build runs it does not,
            // so the source of the GLSL is compiled once more with them, for the binding alone.
            SpirvModule named = module;
            if (!hlsl)
            {
                string source = GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan).Sources.Single(each => each.Stage == stage.Stage).File;
                string withNames = Path.Combine(folder, shader + "." + stage.Stage + ".named.spv");
                ProcessResult compiled = GlslToolchain.Compile(GlslToolchain.FindGlslc()!, stage.Stage, source, withNames, debug: true, vulkanMinor: 2);
                Assert.True(compiled.Success, compiled.Output);
                named = new SpirvModule(File.ReadAllBytes(withNames));
            }
            Dictionary<string, (int Set, int Binding)> bindings = named.Bindings();
            foreach (ShaderAccelerationStructureInfo scene in metadata.AccelerationStructures)
            {
                if (traces) Assert.Equal((scene.Set, scene.Binding), bindings[scene.Name]);
                else Assert.False(bindings.ContainsKey(scene.Name), $"{shader}, {stage.Stage}: a stage that traces no ray names the scene.");
            }

            if (validator == null) continue;
            string file = Path.Combine(folder, shader + "." + stage.Stage + ".spv");
            File.WriteAllBytes(file, code);
            ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.2", file }, null, null, TimeSpan.FromMinutes(1));
            Assert.True(valid.Success, $"{shader}, {stage.Stage}: spirv-val says\n{valid.Output}");
        }
    }

    /// <summary>The command line builds the shaders of a project that traces rays for each language.</summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.5 --target-extension d3d-ray-tracing", "Shadow.hlsl", "Probe.hlsl", 3)]
    [InlineData("dxc", "--arch hlsl-6.6 --target d3d-12 --target-extension D3D-Ray-Tracing", "Shadow.hlsl", "Both.hlsl", 3)]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.2 --target-extension vulkan-ray-query", "Shadow.hlsl", "Probe.hlsl", 3)]
    [InlineData("dxc", "--arch hlsl-6.8 --target vulkan-1.3 --target-extension vulkan-ray-query", "Shadow.hlsl", "Both.hlsl", 3)]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.2 --target-extension vulkan-ray-query", "Shadow.frag", "Probe.comp", 4)]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.4 --target-extension vulkan-ray-query", "Shadow.vert", "Both.comp", 4)]
    [InlineData("metal", "--arch msl-2.4", "Shadow.frag.metal", "Probe.comp.metal", 4)]
    [InlineData("metal", "--target metal-3.1", "Shadow.vert.metal", "Both.comp.metal", 4)]
    public void The_command_line_writes_the_sources_of_a_shader_that_traces_rays(string compiler, string more, string one, string other, int files)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "ray-query-command-line-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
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

    private const string SceneOfShadow = "Shader 'Demo.Shadow': field 'Scene' is a scene that rays are traced in (RaytracingAccelerationStructure)";

    private const string ForVulkanDevices = "Vulkan traces a ray in a function only on a device that has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure, which not all graphics hardware has. " +
        "To build it, add '--target-extension vulkan-ray-query', which builds it for the devices that have the feature: the program has to ask the device for it.";

    private const string VulkanExtensionAllows = "It allows a ray a function traces itself (RayQuery, RaytracingAccelerationStructure), which a Vulkan device does only where it has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure: ";

    /// <summary>
    /// What the command line refuses: a build without the extension of its graphics API, the
    /// extension of another API or of a version without ray queries, a Vulkan before 1.2, and
    /// OpenGL, which traces no rays.
    /// </summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.5",
        SceneOfShadow + ". Direct3D 12 traces a ray in a function only on a device with DirectX Raytracing 1.1 (RaytracingTier of D3D12_FEATURE_D3D12_OPTIONS5 is D3D12_RAYTRACING_TIER_1_1 or more), which not all graphics hardware has. " +
        "To build it, add '--target-extension d3d-ray-tracing', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.2", SceneOfShadow + ". " + ForVulkanDevices)]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.1 --target-extension vulkan-ray-query",
        SceneOfShadow + ", and the build is for Vulkan 1.1. A ray query is built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_query asks for (--target vulkan-1.2).")]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.0 --target-extension vulkan-ray-query",
        SceneOfShadow + ", and the build is for Vulkan 1.0. A ray query is built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_query asks for (--target vulkan-1.2).")]
    // The extension of Direct3D is also the one of the stages of ray tracing, which HLSL has from 6.3 on: with it, HLSL 6.4 is refused by the version of a ray query.
    [InlineData("dxc", "--arch hlsl-6.4 --target-extension d3d-ray-tracing", "error CS2X1054: 'RayQuery' needs HLSL 6.5, and the shaders are built for HLSL 6.4")]
    [InlineData("dxc", "--arch hlsl-6.2 --target-extension d3d-ray-tracing",
        "extension 'd3d-ray-tracing' (--target-extension) is for hlsl-6.3 and later alone, and the build is for hlsl-6.2. It allows the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]) " +
        "and, from hlsl-6.5 on, a ray a function traces itself (RayQuery), which a Direct3D 12 device does only where it has DirectX Raytracing (RaytracingTier: 1.0 for the stages, 1.1 for a ray query): " +
        "HLSL traces no rays before 6.3, and the names for Vulkan are vulkan-ray-tracing and vulkan-ray-query.")]
    [InlineData("dxc", "--arch hlsl-6.5 --target-extension vulkan-ray-query",
        "extension 'vulkan-ray-query' (--target-extension) is for Vulkan alone, and the build is for d3d-12 (Direct3D 12). It allows a ray a function traces itself (RayQuery, from hlsl-6.5 on), and every scene of the stages of ray tracing, " +
        "in whose SPIR-V dxc names ray queries; a Vulkan device takes either only where it has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure: HLSL traces no rays before 6.3, and the name for Direct3D is d3d-ray-tracing.")]
    [InlineData("dxc", "--arch hlsl-6.5 --target vulkan-1.2 --target-extension d3d-ray-tracing",
        "extension 'd3d-ray-tracing' (--target-extension) is for Direct3D alone, and the build is for vulkan-1.2 (Vulkan 1.2).")]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.2", SceneOfShadow + ". " + ForVulkanDevices)]
    [InlineData("glslc", "--arch glsl-4.60 --target-extension vulkan-ray-query",
        SceneOfShadow + ", and the build is for Vulkan 1.0. A ray query is built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_query asks for (--target vulkan-1.2).")]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.1 --target-extension vulkan-ray-query",
        SceneOfShadow + ", and the build is for Vulkan 1.1. A ray query is built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_query asks for (--target vulkan-1.2).")]
    [InlineData("glslc", "--target vulkan-1.2 --target-extension vulkan-ray-query",
        "extension 'vulkan-ray-query' (--target-extension) is for glsl-4.60 alone, and the build is for glsl-4.50. " + VulkanExtensionAllows + "GLSL has ray queries in 4.60 and GLSL ES has none, and OpenGL and OpenGL ES trace no rays.")]
    [InlineData("driver", "--target opengl-4.6",
        SceneOfShadow + ", and the build is for OpenGL, which traces no rays in any version. CS2X writes the ray queries of GLSL for Vulkan (--compiler glslc --arch glsl-4.60 --target vulkan-1.2).")]
    [InlineData("driver", "--arch glsl-4.60",
        SceneOfShadow + ", and the build is for OpenGL, which traces no rays in any version. CS2X writes the ray queries of GLSL for Vulkan (--compiler glslc --arch glsl-4.60 --target vulkan-1.2).")]
    [InlineData("driver", "--arch glsl-4.60 --target-extension vulkan-ray-query",
        "extension 'vulkan-ray-query' (--target-extension) is for Vulkan alone, and the build is for opengl-4.6 (OpenGL 4.6). " + VulkanExtensionAllows + "GLSL has ray queries in 4.60 and GLSL ES has none, and OpenGL and OpenGL ES trace no rays.")]
    [InlineData("metal", "--arch msl-2.4 --target-extension vulkan-ray-query", "option '--target-extension vulkan-ray-query' is not for the target 'metal', which has no extensions")]
    public void The_command_line_refuses_a_ray_query_where_the_build_has_none(string compiler, string more, string message)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "ray-query-refused-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(message, result.Output + result.Error);
        Assert.False(Directory.Exists(output) && Directory.GetFiles(output).Length > 0, "something was written");
    }

    // ---------------------------------------------------------------------------------------------
    // The versions and the graphics APIs with ray queries
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL 6.5 is the first with ray queries, GLSL 4.60 (and no version of GLSL ES), and the
    /// Metal Shading Language 2.4: an older version is an error that says so, where the scene,
    /// the ray and the query are named.
    /// </summary>
    [Fact]
    public void A_version_without_ray_queries_is_refused_with_the_first_that_has_them()
    {
        // Shadow and Probe name each of the three types once; Both has two scenes, two rays and three queries.
        string[] types = { "'RaytracingAccelerationStructure'", "'RayDesc'", "'RayQuery'" };
        int[] counts = { 4, 4, 5 };

        void Check(IEnumerable<CompilerDiagnostic> diagnostics, string needs, string? theQueryNeeds = null, bool theQueryAlone = false)
        {
            CompilerDiagnostic[] errors = diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
            Assert.All(errors, error => Assert.Equal("CS2X1054", error.Id));
            for (int i = theQueryAlone ? 2 : 0; i < types.Length; i++)
            {
                string expected = types[i] + (i == 2 && theQueryNeeds != null ? theQueryNeeds : needs);
                Assert.True(counts[i] == errors.Count(error => error.Message.Contains(expected, StringComparison.Ordinal)), expected + "\n" + string.Join("\n", errors.Select(error => error.Message)));
            }
            Assert.Equal(theQueryAlone ? counts[2] : counts.Sum(), errors.Length);
        }

        // HLSL has the scene and the ray from 6.3 on, with the stages of ray tracing, and a query from 6.5 on.
        HlslCompileResult before = HlslTestEnvironment.Transpile(Project, "hlsl-6.0");
        Assert.False(before.Success);
        Check(before.Diagnostics, " needs HLSL 6.3, and the shaders are built for HLSL 6.0", " needs HLSL 6.5, and the shaders are built for HLSL 6.0");
        foreach (string standard in new[] { "hlsl-6.3", "hlsl-6.4" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            Check(hlsl.Diagnostics, " needs HLSL 6.5, and the shaders are built for HLSL " + standard.Substring(5), theQueryAlone: true);
        }
        foreach ((string version, string name) in new[] { ("glsl-4.30", "GLSL 4.30"), ("glsl-4.50", "GLSL 4.50"), ("glsl-es-3.10", "GLSL ES 3.10"), ("glsl-es-3.20", "GLSL ES 3.20") })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version, version is "glsl-es-3.10" or "glsl-4.50" ? Vulkan : ShaderApi.OpenGL);
            Assert.Null(glsl.Emit);
            Check(glsl.Diagnostics, " needs GLSL 4.60 (no version of GLSL ES has it), and the shaders are built for " + name);
        }
        foreach (string version in new[] { "msl-1.2", "msl-2.2", "msl-2.3" })
        {
            var metal = MetalTestEnvironment.Transpile(Project, version);
            Assert.Null(metal.Emit);
            Check(metal.Diagnostics, " needs MSL 2.4, and the shaders are built for MSL " + version.Substring(4));
        }
    }

    /// <summary>
    /// Every version of the three languages with ray queries writes the shaders, for every
    /// graphics API that has them: HLSL 6.5 and later for Direct3D 12 and for Vulkan 1.2 and
    /// 1.3, GLSL 4.60 for Vulkan 1.2 to 1.4, and MSL 2.4 and later. The versions differ in
    /// nothing a ray query is written with.
    /// </summary>
    [Fact]
    public void Every_version_with_ray_queries_writes_the_shaders()
    {
        string[] names = All.Select(each => each.Shader).ToArray();
        foreach (string standard in HlslTestEnvironment.StandardsFrom(6, 5))
        {
            HlslCompileResult direct3D = HlslTestEnvironment.Transpile(Project, standard);
            Assert.True(direct3D.Success, standard + "\n" + string.Join("\n", direct3D.Diagnostics));
            Assert.Equal(names, direct3D.Emit!.Shaders.Select(shader => shader.Name));
            Assert.Equal(HlslTestEnvironment.Source(Project, "Probe", Hlsl).Replace("HLSL 6.5", "HLSL " + standard.Substring(5)).Replace("_6_5)", "_" + standard.Substring(5).Replace('.', '_') + ")"), HlslTestEnvironment.Source(Project, "Probe", standard));

            foreach (string api in new[] { "vulkan-1.2", "vulkan-1.3" })
            {
                var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(standard), ApiVersion = HlslCompiler.GraphicsApis.Single(each => each.Name == api) };
                options.Extensions.Add(HlslExtensions.VulkanRayQuery);
                HlslCompileResult vulkan = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, $"RayQuery-{standard}-{api}"), options);
                Assert.True(vulkan.Success, standard + ", " + api + "\n" + string.Join("\n", vulkan.Diagnostics));
                Assert.Equal(names, vulkan.Emit!.Shaders.Select(shader => shader.Name));
            }
        }

        Assert.Equal(new[] { "glsl-4.60" }, GlslVersion.All.Where(version => version.HasRayQuery).Select(version => version.Name));
        foreach (string api in new[] { "vulkan-1.2", "vulkan-1.3", "vulkan-1.4" })
        {
            var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(Glsl), ApiVersion = GlslCompiler.GraphicsApis.Single(each => each.Name == api) };
            options.Extensions.Add(GlslExtensions.VulkanRayQuery);
            GlslCompileResult glsl = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(GlslTestEnvironment.ArtifactsDirectory, $"RayQuery-{Glsl}-{api}"), options);
            Assert.True(glsl.Emit != null, api + "\n" + string.Join("\n", glsl.Diagnostics));
            Assert.Equal(names, glsl.Emit!.Shaders.Select(shader => shader.Name));
            Assert.All(glsl.Emit.Shaders, shader => Assert.Equal(StagesOf(shader.Name), shader.Sources.Select(source => source.Stage)));
        }

        Assert.Equal(new[] { "msl-2.4", "msl-3.0", "msl-3.1", "msl-3.2", "msl-4.0", "msl-4.1" }, MetalVersion.All.Where(version => version.IsAtLeast(2, 4)).Select(version => version.Name));
        foreach (MetalVersion version in MetalVersion.All.Where(each => each.IsAtLeast(2, 4)))
        {
            var metal = MetalTestEnvironment.Transpile(Project, version.Name);
            Assert.True(metal.Emit != null, version.Name + "\n" + string.Join("\n", metal.Diagnostics));
            Assert.Equal(names, metal.Emit!.Shaders.Select(shader => shader.Name));
            Assert.All(metal.Emit.Shaders, shader => Assert.Equal(StagesOf(shader.Name), shader.Sources.Select(source => source.Stage)));
            Assert.Equal(MetalTestEnvironment.Source(Project, "Probe", ShaderStage.Compute, Msl), MetalTestEnvironment.Source(Project, "Probe", ShaderStage.Compute, version.Name));
        }
    }

    /// <summary>
    /// The two extensions are rows of their targets: "d3d-ray-tracing" of HLSL for Direct3D,
    /// "vulkan-ray-query" of HLSL and of GLSL for Vulkan, and Metal has none.
    /// </summary>
    [Fact]
    public void The_extensions_of_a_ray_query_are_rows_of_their_targets()
    {
        TargetExtension direct3D = Assert.Single(HlslCompiler.Target.Extensions, extension => extension.Name == HlslExtensions.Direct3DRayTracing);
        Assert.Equal(new[] { "d3d" }, direct3D.Apis);
        // The row is also the one of the stages of ray tracing, which HLSL has from 6.3 on.
        Assert.Contains("hlsl-6.5", direct3D.Standards);
        Assert.Contains("hlsl-6.3", direct3D.Standards);
        Assert.DoesNotContain("hlsl-6.2", direct3D.Standards);
        TargetExtension fromHlsl = Assert.Single(HlslCompiler.Target.Extensions, extension => extension.Name == HlslExtensions.VulkanRayQuery);
        Assert.Equal(new[] { "vulkan" }, fromHlsl.Apis);
        Assert.Contains("hlsl-6.9", fromHlsl.Standards);
        TargetExtension fromGlsl = Assert.Single(GlslCompiler.Target.Extensions, extension => extension.Name == GlslExtensions.VulkanRayQuery);
        Assert.Equal(new[] { "vulkan" }, fromGlsl.Apis);
        Assert.Equal(new[] { "glsl-4.60" }, fromGlsl.Standards);
        Assert.Equal("vulkan-ray-query", HlslExtensions.VulkanRayQuery);
        Assert.Equal(HlslExtensions.VulkanRayQuery, GlslExtensions.VulkanRayQuery);
        Assert.Empty(MetalCompiler.Target.Extensions);
    }
}
