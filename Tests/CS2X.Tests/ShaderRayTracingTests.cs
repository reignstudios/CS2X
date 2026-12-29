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
/// The stages of ray tracing: a ray generation function, miss functions, the closest hit,
/// any hit and intersection functions of hit groups, and callable functions. A shader with
/// them is a pipeline of ray tracing by itself: it has no function of another stage, and any
/// number of functions of a kind. A function traces a ray with TraceRay, which runs the
/// functions of what the ray meets, and what the ray carries is a struct marked
/// [RayPayload]. HLSL has the stages from 6.3 on, for Direct3D 12 and for Vulkan 1.2 and
/// later; GLSL in 4.60, for Vulkan alone. The Metal core library has none of it, so the C#
/// compiler refuses such a shader for Metal. Direct3D 12 and Vulkan run the stages only on a
/// device that has the feature, so a build has them only with the extension of the target.
///
/// HLSL is one library for all the functions of a shader (profile lib_6_x), which is one
/// program of the file that every stage names. GLSL is a source, and a program, for each
/// function ("&lt;Class&gt;.&lt;Method&gt;.rgen").
///
/// Tests/Shaders/RayTracing has three shaders: Paint (every stage but an intersection
/// function, a ray traced from a closest hit function, two payloads, two callable functions),
/// Dusk (Paint with one function overridden) and Balls (a hit group with an intersection
/// function and what it reports). Tests/Shaders/Diagnostics/RayTracing is what the analyzers
/// refuse, the same lines for both targets. Tests/Shaders/RayTracingRun is the shader the
/// devices trace rays with (<see cref="ShaderDeviceTests"/>, <see cref="RayTracingRun"/>).
/// </summary>
public class ShaderRayTracingTests
{
    private const string Project = "RayTracing";
    private const string Hlsl = HlslTestEnvironment.RayTracingStandardName;
    private const string Glsl = "glsl-4.60";
    private const ShaderApi Vulkan = ShaderApi.Vulkan;

    /// <summary>The capabilities a SPIR-V module says it needs: the stages of ray tracing (SPV_KHR_ray_tracing) and ray queries (SPV_KHR_ray_query).</summary>
    private const int CapabilityRayQuery = 4472, CapabilityRayTracing = 4479;

    private static readonly (ShaderStage Stage, string Name)[] OfPaint =
    {
        (ShaderStage.RayGeneration, "Render"), (ShaderStage.Miss, "Beyond"), (ShaderStage.Miss, "Unshadowed"), (ShaderStage.ClosestHit, "Shade"),
        (ShaderStage.AnyHit, "Through"), (ShaderStage.Callable, "Plain"), (ShaderStage.Callable, "Checked")
    };

    /// <summary>The functions of the stages of each shader, in the order of the file: the order they are declared in, those of a base class first.</summary>
    private static readonly (string Shader, (ShaderStage Stage, string Name)[] Functions)[] All =
    {
        ("Paint", OfPaint),
        ("Dusk", OfPaint),
        ("Balls", new[] { (ShaderStage.RayGeneration, "Start"), (ShaderStage.Miss, "Nothing"), (ShaderStage.Intersection, "Around"), (ShaderStage.ClosestHit, "Nearest") })
    };

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    /// <summary>The ending of the source of a function of a stage, which the compilers of GLSL tell the stage by.</summary>
    private static string Word(ShaderStage stage) => stage switch
    {
        ShaderStage.RayGeneration => "rgen",
        ShaderStage.Miss => "rmiss",
        ShaderStage.ClosestHit => "rchit",
        ShaderStage.AnyHit => "rahit",
        ShaderStage.Intersection => "rint",
        _ => "rcall"
    };

    public static IEnumerable<TheoryDataRow<string>> Shaders() => All.Select(each => new TheoryDataRow<string>(each.Shader));

    private static (ShaderStage Stage, string Name)[] FunctionsOf(string shader) => All.Single(each => each.Shader == shader).Functions;

    /// <summary>The metadata of a shader in each language and for each graphics API it is written for.</summary>
    private static IEnumerable<(string Build, ShaderMetadata Metadata)> Builds(string shader)
    {
        yield return ("HLSL for Direct3D 12", HlslTestEnvironment.Metadata(Project, shader, Hlsl));
        yield return ("HLSL for Vulkan", HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan));
        yield return ("GLSL for Vulkan", GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan));
    }

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL: one source with every function, each function of a stage marked with its stage
    /// ("[shader("closesthit")]") and every other function static, so that the library shows
    /// the functions of the stages alone. The source for Vulkan is the same text.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_HLSL_of_a_shader_of_ray_tracing_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.3.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl));
        Assert.Equal(Expected($"{shader}.hlsl-6.3.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl, Vulkan));
    }

    /// <summary>GLSL: a source for each function of a stage, in the order of the stages of the metadata, with the words of GL_EXT_ray_tracing.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_GLSL_of_a_shader_of_ray_tracing_is_the_expected_one(string shader)
    {
        GlslShaderOutput written = GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan);
        Assert.Equal(FunctionsOf(shader).Select(each => (each.Stage, $"{shader}.{each.Name}.{Word(each.Stage)}")), written.Sources.Select(source => (source.Stage, Path.GetFileName(source.File))));
        foreach ((ShaderStage stage, string name) in FunctionsOf(shader))
        {
            Assert.Equal(Expected($"{shader}.{name}.{Glsl}.vulkan.{Word(stage)}"), GlslTestEnvironment.Source(Project, shader, name, Glsl, Vulkan));
        }
    }

    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_says_the_functions_and_the_hit_groups(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.3.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl)));
        Assert.Equal(Expected($"{shader}.hlsl-6.3.vulkan.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan)));
        Assert.Equal(Expected($"{shader}.{Glsl}.vulkan.metadata.txt"), ShaderText.Describe(GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan)));
    }

    /// <summary>
    /// A stage of the file is one function: its name in the C# of the shader, which is what a
    /// program finds it by, the name it has in its program (the function itself in the library
    /// of HLSL, "main" in a program of GLSL), and its program. The stages of HLSL all name the
    /// one library, and each stage of GLSL a program of its own.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_stage_of_the_file_is_one_function_of_the_shader(string shader)
    {
        foreach ((string build, ShaderMetadata metadata) in Builds(shader))
        {
            bool hlsl = metadata.Language == "hlsl";
            Assert.Equal(FunctionsOf(shader), metadata.Stages.Select(stage => (stage.Stage, stage.Name)));
            Assert.Equal(FunctionsOf(shader).Select(each => hlsl ? each.Name : "main"), metadata.Stages.Select(stage => stage.EntryPoint));
            Assert.All(metadata.Stages, stage => Assert.Equal(hlsl ? "lib_6_3" : "460 core", stage.Profile));
            Assert.All(metadata.Stages, stage => Assert.True("6.3" == stage.LanguageVersion || "4.60" == stage.LanguageVersion, build));
        }
        // The programs, as the emitters describe the file a build writes.
        Assert.All(HlslTestEnvironment.Shader(Project, shader, Hlsl).Metadata.Stages, stage => Assert.Equal(0, stage.Program));
        Assert.All(HlslTestEnvironment.Shader(Project, shader, Hlsl, Vulkan).Metadata.Stages, stage => Assert.Equal(0, stage.Program));
        Assert.Equal(Enumerable.Range(0, FunctionsOf(shader).Length), GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan).Metadata.Stages.Select(stage => stage.Program));
    }

    /// <summary>
    /// A hit group is a name on its functions: Paint has a group with a closest hit function
    /// alone and one with an any hit function alone, and Balls one with an intersection
    /// function. The sizes are the most bytes a ray carries (a callable function is given
    /// something else, which does not count) and the most that is known of a hit: the two
    /// weights of a triangle, or what an intersection function reports.
    /// </summary>
    [Fact]
    public void The_metadata_has_the_hit_groups_and_the_sizes()
    {
        foreach ((string build, ShaderMetadata metadata) in Builds("Paint").Concat(Builds("Dusk")))
        {
            Assert.Equal(new[] { ("Surface", "Shade", "", ""), ("Leaves", "", "Through", "") }, Groups(metadata));
            // Seen is three numbers and one, Shadow one; Material, which a callable function is given, is six.
            Assert.True((16, 8) == (metadata.MaxPayloadSize, metadata.MaxAttributeSize), build);
        }
        foreach ((string build, ShaderMetadata metadata) in Builds("Balls"))
        {
            Assert.Equal(new[] { ("Balls", "Nearest", "", "Around") }, Groups(metadata));
            Assert.True((16, 12) == (metadata.MaxPayloadSize, metadata.MaxAttributeSize), build);
        }
    }

    private static (string Name, string ClosestHit, string AnyHit, string Intersection)[] Groups(ShaderMetadata metadata)
    {
        string Of(int stage) => stage < 0 ? "" : metadata.Stages[stage].Name;
        return metadata.HitGroups.Select(group => (group.Name, Of(group.ClosestHit), Of(group.AnyHit), Of(group.Intersection))).ToArray();
    }

    /// <summary>
    /// What a program gives the shader is listed for the stages whose functions read it, by
    /// kind and not by function: the scene of Paint for the ray generation and the closest
    /// hit stage, its texture for the any hit stage, and each constant for its own.
    /// </summary>
    [Fact]
    public void What_a_shader_is_given_is_listed_for_the_stages_that_read_it()
    {
        foreach ((string build, ShaderMetadata metadata) in Builds("Paint"))
        {
            ShaderAccelerationStructureInfo scene = Assert.Single(metadata.AccelerationStructures);
            Assert.True(("Scene", ShaderStages.RayGeneration | ShaderStages.ClosestHit) == (scene.Name, scene.Stages), build);
            Assert.Equal(new[] { ("Picture", ShaderStages.RayGeneration), ("Leaf", ShaderStages.AnyHit) }, metadata.Textures.Select(texture => (texture.Name, texture.Stages)));
            Assert.Equal(ShaderStages.AnyHit, Assert.Single(metadata.Samplers).Stages);
            Assert.Equal(new[] { ("Light", ShaderStages.ClosestHit), ("Sky", ShaderStages.Miss) }, metadata.Constants.Select(constant => (constant.Name, constant.Stages)));
            Assert.Equal(ShaderStages.RayGeneration, Assert.Single(metadata.ConstantBuffers).Stages);
        }
        // Dusk overrides the miss function that read Sky, so no stage reads it there; it is a constant of the shader all the same.
        foreach ((string build, ShaderMetadata metadata) in Builds("Dusk"))
        {
            Assert.True(metadata.Constants.Select(constant => (constant.Name, constant.Stages)).SequenceEqual(new[] { ("Light", ShaderStages.ClosestHit), ("Sky", (ShaderStages)0), ("Glow", ShaderStages.Miss) }), build);
        }
    }

    /// <summary>The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: everything at the same binding, and the same functions and hit groups.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_shader_of_ray_tracing_is_bound_for_Vulkan_by_GLSL_as_by_HLSL(string shader)
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Project, shader, Glsl, Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Project, shader, Hlsl, Vulkan);
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (glsl.Api, (int)glsl.ApiMajor, (int)glsl.ApiMinor));
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (hlsl.Api, (int)hlsl.ApiMajor, (int)hlsl.ApiMinor));
        Assert.Equal(hlsl.Stages.Select(stage => (stage.Stage, stage.Name)), glsl.Stages.Select(stage => (stage.Stage, stage.Name)));
        Assert.Equal(Groups(hlsl), Groups(glsl));
        Assert.Equal((hlsl.MaxPayloadSize, hlsl.MaxAttributeSize), (glsl.MaxPayloadSize, glsl.MaxAttributeSize));
        Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
        Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)), glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.Stages)));
        Assert.Equal(hlsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Slot, buffer.Set, buffer.Binding, buffer.Size, buffer.Stages)), glsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Slot, buffer.Set, buffer.Binding, buffer.Size, buffer.Stages)));
        Assert.Equal(hlsl.Buffers.Select(buffer => (buffer.Name, buffer.Stride, buffer.Slot, buffer.Set, buffer.Binding, buffer.Stages)), glsl.Buffers.Select(buffer => (buffer.Name, buffer.Stride, buffer.Slot, buffer.Set, buffer.Binding, buffer.Stages)));
        Assert.Equal(hlsl.Textures.Select(texture => (texture.Name, texture.Slot, texture.Set, texture.Binding, texture.Access, texture.Format, texture.Stages)), glsl.Textures.Select(texture => (texture.Name, texture.Slot, texture.Set, texture.Binding, texture.Access, texture.Format, texture.Stages)));
        Assert.Equal(hlsl.Samplers.Select(sampler => (sampler.Name, sampler.Slot, sampler.Set, sampler.Binding, sampler.Stages)), glsl.Samplers.Select(sampler => (sampler.Name, sampler.Slot, sampler.Set, sampler.Binding, sampler.Stages)));
        Assert.Equal(hlsl.AccelerationStructures.Select(scene => (scene.Name, scene.Slot, scene.Set, scene.Binding, scene.Stages)), glsl.AccelerationStructures.Select(scene => (scene.Name, scene.Slot, scene.Set, scene.Binding, scene.Stages)));
    }

    /// <summary>
    /// Each language says the stages in its own words. HLSL has the functions of a ray as
    /// they are in C#. GLSL has a global for what a function of a stage is given, which its
    /// "main" hands the function, and a function of the stage for each struct a ray carries, a
    /// callable function is given and a hit is reported with, since its words take a location
    /// and no value.
    /// </summary>
    [Fact]
    public void Each_language_says_the_stages_in_its_own_words()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Paint", Hlsl);
        Assert.Contains("[shader(\"raygeneration\")]\nvoid Render()\n", hlsl);
        Assert.Contains("[shader(\"miss\")]\nvoid Beyond(inout Seen seen)\n", hlsl);
        Assert.Contains("[shader(\"closesthit\")]\nvoid Shade(inout Seen seen, BuiltInTriangleIntersectionAttributes attributes)\n", hlsl);
        Assert.Contains("[shader(\"anyhit\")]\nvoid Through(inout Shadow shadow, BuiltInTriangleIntersectionAttributes attributes)\n", hlsl);
        Assert.Contains("[shader(\"callable\")]\nvoid Plain(inout Material material)\n", hlsl);
        // A function that is no stage is static, so the library does not show it; it has the name of the any hit function in C#, and another in the source.
        Assert.Contains("static RayDesc Through_2(uint3 pixel, uint3 size)\n", hlsl);
        Assert.Contains("    TraceRay(Scene, RayFlags_None, 255u, 0u, 1u, 0u, Through_2(pixel, DispatchRaysDimensions()), seen);\n", hlsl);
        Assert.Contains("    CallShader(InstanceID() & 1u, material);\n", hlsl);
        Assert.Contains("        IgnoreHit();\n", hlsl);
        Assert.Contains("    AcceptHitAndEndSearch();\n", hlsl);
        // The struct of a triangle is the one HLSL has, so the source declares none.
        Assert.DoesNotContain("struct BuiltInTriangleIntersectionAttributes", hlsl);
        Assert.Contains("[shader(\"intersection\")]\nvoid Around()\n", HlslTestEnvironment.Source(Project, "Balls", Hlsl));
        Assert.Contains("ReportHit(at, PrimitiveIndex(), ball)", HlslTestEnvironment.Source(Project, "Balls", Hlsl));

        string start = GlslTestEnvironment.Source(Project, "Paint", "Render", Glsl, Vulkan);
        Assert.StartsWith("#version 460 core\n// Paint: the ray generation function 'Render' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Paint.\n#extension GL_EXT_ray_tracing : require\n", start);
        Assert.Contains("layout(location = 0) rayPayloadEXT Seen cs2x_traced_Seen;\n", start);
        Assert.Contains("    traceRayEXT(scene, uint(flags), mask, offset, stride, miss, ray.Origin, ray.TMin, ray.Direction, ray.TMax, 0);\n", start);
        Assert.Contains("    uvec3 pixel = uvec3(gl_LaunchIDEXT);\n", start);
        Assert.Contains("void main()\n{\n    Render();\n}\n", start);
        // A ray generation function is given nothing, and asks for no ray query.
        Assert.DoesNotContain("cs2x_payload", start);
        Assert.DoesNotContain("GL_EXT_ray_query", start);

        string shade = GlslTestEnvironment.Source(Project, "Paint", "Shade", Glsl, Vulkan);
        Assert.Contains("rayPayloadInEXT Seen cs2x_payload;\nhitAttributeEXT BuiltInTriangleIntersectionAttributes cs2x_attributes;\n", shade);
        // What a ray carries and what a callable function is given are counted apart, each from 0.
        Assert.Contains("layout(location = 0) callableDataEXT Material cs2x_called_Material;\n", shade);
        Assert.Contains("layout(location = 0) rayPayloadEXT Shadow cs2x_traced_Shadow;\n", shade);
        Assert.Contains("    executeCallableEXT(index, 0);\n", shade);
        // The number the program gave an instance is InstanceID of HLSL.
        Assert.Contains("    cs2x_CallShader_Material(uint(gl_InstanceCustomIndexEXT) & 1u, material);\n", shade);
        Assert.Contains("void main()\n{\n    Shade(cs2x_payload, cs2x_attributes);\n}\n", shade);

        // An any hit function ends where it leaves the hit or takes it, so what the ray carries is handed back first.
        string through = GlslTestEnvironment.Source(Project, "Paint", "Through", Glsl, Vulkan);
        Assert.Contains("        cs2x_payload = shadow;\n        ignoreIntersectionEXT;\n", through);
        Assert.Contains("    cs2x_payload = shadow;\n    terminateRayEXT;\n", through);

        Assert.Contains("callableDataInEXT Material cs2x_parameter;\n", GlslTestEnvironment.Source(Project, "Paint", "Plain", Glsl, Vulkan));
        Assert.Contains("void main()\n{\n    Plain(cs2x_parameter);\n}\n", GlslTestEnvironment.Source(Project, "Paint", "Plain", Glsl, Vulkan));

        string around = GlslTestEnvironment.Source(Project, "Balls", "Around", Glsl, Vulkan);
        Assert.Contains("hitAttributeEXT OnBall cs2x_attributes;\n\nbool cs2x_ReportHit_OnBall(float distance, uint kind, OnBall attributes)\n{\n    cs2x_attributes = attributes;\n    return reportIntersectionEXT(distance, kind);\n}\n", around);
        Assert.Contains("        if (cs2x_ReportHit_OnBall(at, uint(gl_PrimitiveID), ball))\n", around);
    }

    /// <summary>
    /// A source of GLSL has what its function uses and nothing else of the shader: the miss
    /// function of Paint that sets one number names no scene, no texture and no constant, and
    /// the one that reads Sky names the constants alone.
    /// </summary>
    [Fact]
    public void A_source_of_GLSL_has_what_its_function_uses()
    {
        string unshadowed = GlslTestEnvironment.Source(Project, "Paint", "Unshadowed", Glsl, Vulkan);
        Assert.DoesNotContain("uniform", unshadowed);
        Assert.DoesNotContain("struct Seen", unshadowed);
        Assert.Contains("rayPayloadInEXT Shadow cs2x_payload;\n", unshadowed);

        string beyond = GlslTestEnvironment.Source(Project, "Paint", "Beyond", Glsl, Vulkan);
        Assert.Contains("layout(std140, row_major, set = 0, binding = 0) uniform Globals\n", beyond);
        Assert.DoesNotContain("accelerationStructureEXT", beyond);
        Assert.DoesNotContain("texture2D", beyond);

        // Dusk overrides Beyond, and its source is the override.
        string dusk = GlslTestEnvironment.Source(Project, "Dusk", "Beyond", Glsl, Vulkan);
        Assert.Contains("    seen.Color = vec3(1.0, 0.5, 0.25) * Glow;\n", dusk);
        Assert.DoesNotContain("Sky *", dusk);
    }

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach ((string shader, _) in All)
        {
            // HLSL 6.7 and later have qualifiers for what a ray carries, which dxc is told to leave out (-disable-payload-qualifiers).
            foreach (string standard in new[] { "hlsl-6.3", "hlsl-6.5", "hlsl-6.6", "hlsl-6.7", "hlsl-6.8" }) yield return new TheoryDataRow<string, string>(shader, standard);
        }
    }

    /// <summary>dxc compiles the functions of a shader of ray tracing for Direct3D 12 as one library, the one program of the file (a DXIL container), which every stage names.</summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compiler_of_Direct3D_12_makes_one_library_of_the_stages_of_ray_tracing(string shader, string standard)
    {
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Assert.Equal((ShaderApi.Direct3D, 12), (binary.Metadata.Api, (int)binary.Metadata.ApiMajor));
        Assert.Equal(FunctionsOf(shader), binary.Metadata.Stages.Select(stage => (stage.Stage, stage.Name)));
        ShaderProgram library = Assert.Single(binary.Programs);
        Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(library.Code, 0, 4));
        Assert.All(binary.Metadata.Stages, stage => Assert.Equal((0, "lib_" + standard.Substring(5).Replace('.', '_')), (stage.Program, stage.Profile)));
        // The library names each function of a stage, which is how Direct3D 12 finds it.
        string text = System.Text.Encoding.Latin1.GetString(library.Code);
        Assert.All(binary.Metadata.Stages, stage => Assert.Contains(stage.EntryPoint, text));
    }

    public static IEnumerable<TheoryDataRow<string, bool>> ForVulkan()
    {
        foreach ((string shader, _) in All)
        {
            yield return new TheoryDataRow<string, bool>(shader, true);
            yield return new TheoryDataRow<string, bool>(shader, false);
        }
    }

    /// <summary>
    /// Vulkan, from both languages. From HLSL the one module has an entry point for each
    /// function of a stage, under the name of the function; from GLSL each function is a
    /// module with the entry point "main". Each says the execution model of its stage and that
    /// it needs the stages of ray tracing (the capability RayTracingKHR), is written for
    /// Vulkan 1.2 (SPIR-V 1.5), and has the scene at the set and the binding of the metadata.
    /// spirv-val takes each module for Vulkan 1.2.
    ///
    /// dxc 1.10 also names the capability of ray queries (RayQueryKHR) in a module of ray
    /// tracing that names a scene, which is why such a build needs the extension
    /// "vulkan-ray-query" too. A module from GLSL does not name it. The test fails when a dxc
    /// stops: the rule of the HLSL writer goes away then.
    /// </summary>
    [Theory]
    [MemberData(nameof(ForVulkan))]
    public void The_SPIR_V_of_a_shader_of_ray_tracing_says_what_the_metadata_says(string shader, bool hlsl)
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
        Assert.Equal(FunctionsOf(shader), metadata.Stages.Select(stage => (stage.Stage, stage.Name)));
        Assert.Equal(hlsl ? 1 : metadata.Stages.Length, binary.Programs.Length);

        string? validator = GlslTestEnvironment.SdkTool("spirv-val");
        for (int index = 0; index < binary.Programs.Length; index++)
        {
            byte[] code = binary.Programs[index].Code;
            var module = new SpirvModule(code);
            ShaderStageInfo[] stages = metadata.Stages.Where(stage => stage.Program == index).ToArray();
            Assert.Equal(stages.Select(stage => (SpirvModule.ExecutionModelOf(stage.Stage), stage.EntryPoint)).OrderBy(each => each.EntryPoint, StringComparer.Ordinal),
                module.EntryPoints.OrderBy(each => each.Name, StringComparer.Ordinal));
            Assert.Equal(0x00010500u, module.Version);
            Assert.Contains(CapabilityRayTracing, module.Capabilities);
            Assert.True(hlsl == module.Capabilities.Contains(CapabilityRayQuery), $"{shader}, program {index}: the module {(hlsl ? "does not say" : "says")} that it needs ray queries.");

            // The names of what a stage reads are in a module only when it was compiled with them: dxc keeps them, and glslc as a build runs it does not,
            // so the source of the GLSL is compiled once more with them, for the binding alone.
            SpirvModule named = module;
            if (!hlsl)
            {
                string source = GlslTestEnvironment.Shader(Project, shader, Glsl, Vulkan).Sources[index].File;
                string withNames = Path.Combine(folder, shader + "." + stages[0].Name + ".named.spv");
                ProcessResult compiled = GlslToolchain.Compile(GlslToolchain.FindGlslc()!, stages[0].Stage, source, withNames, debug: true, vulkanMinor: 2);
                Assert.True(compiled.Success, compiled.Output);
                named = new SpirvModule(File.ReadAllBytes(withNames));
            }
            Dictionary<string, (int Set, int Binding)> bindings = named.Bindings();
            foreach (ShaderAccelerationStructureInfo scene in metadata.AccelerationStructures)
            {
                // From GLSL only the function that traces names the scene; a stage of the metadata is a kind, of which there may be several functions.
                if (hlsl || stages[0].Stage == ShaderStage.RayGeneration) Assert.Equal((scene.Set, scene.Binding), bindings[scene.Name]);
                else if (bindings.TryGetValue(scene.Name, out (int Set, int Binding) found)) Assert.Equal((scene.Set, scene.Binding), found);
            }

            if (validator == null) continue;
            string file = Path.Combine(folder, shader + ".program-" + index + ".spv");
            File.WriteAllBytes(file, code);
            ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.2", file }, null, null, TimeSpan.FromMinutes(1));
            Assert.True(valid.Success, $"{shader}, program {index}: spirv-val says\n{valid.Output}");
        }
    }

    /// <summary>The command line builds the shaders of a project of ray tracing for each language: a source for a shader as HLSL, and one for each function as GLSL.</summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.3 --target-extension d3d-ray-tracing", "Paint.hlsl", "Balls.hlsl", 3)]
    [InlineData("dxc", "--arch hlsl-6.6 --target d3d-12 --target-extension D3D-Ray-Tracing", "Dusk.hlsl", "Balls.hlsl", 3)]
    [InlineData("dxc", "--arch hlsl-6.3 --target vulkan-1.2 --target-extension vulkan-ray-tracing,vulkan-ray-query", "Paint.hlsl", "Balls.hlsl", 3)]
    [InlineData("dxc", "--arch hlsl-6.8 --target vulkan-1.3 --target-extension vulkan-ray-tracing --target-extension vulkan-ray-query", "Paint.hlsl", "Dusk.hlsl", 3)]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.2 --target-extension vulkan-ray-tracing", "Paint.Render.rgen", "Balls.Around.rint", 18)]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.4 --target-extension vulkan-ray-tracing", "Dusk.Through.rahit", "Paint.Checked.rcall", 18)]
    public void The_command_line_writes_the_sources_of_a_shader_of_ray_tracing(string compiler, string more, string one, string other, int files)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "ray-tracing-command-line-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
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

    /// <summary>
    /// A build writes the file of each shader, and one that is built again after a function
    /// was renamed leaves no source of the old name: the sources of GLSL are named after the
    /// functions.
    /// </summary>
    [Fact]
    public void A_build_of_GLSL_leaves_no_source_of_a_function_that_is_gone()
    {
        string output = Path.Combine(GlslTestEnvironment.ArtifactsDirectory, "ray-tracing-renamed");
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(Glsl), Api = Vulkan, ApiVersion = GlslTestEnvironment.MeshVulkan };
        options.Extensions.Add(GlslExtensions.VulkanRayTracing);
        Assert.True(GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), output, options).Success);
        Assert.True(File.Exists(Path.Combine(output, "Balls.Nothing.rmiss")));

        string renamed = HlslTestEnvironment.ChangedProject(Project, "RayTracing-renamed", line => line.Replace("public void Nothing(ref Seen seen)", "public void Empty(ref Seen seen)"));
        Assert.True(GlslCompiler.Compile(renamed, output, options).Success);
        Assert.True(File.Exists(Path.Combine(output, "Balls.Empty.rmiss")));
        Assert.False(File.Exists(Path.Combine(output, "Balls.Nothing.rmiss")), "The source of a function that is gone was left.");
        Assert.True(File.Exists(Path.Combine(output, "Balls.Start.rgen")));
    }

    private const string RenderOfPaint = "Shader 'Demo.Paint': it has a ray generation function ('Render')";

    private const string ForVulkanDevices = "Vulkan runs the stages of ray tracing only on a device that has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure, which not all graphics hardware has. " +
        "To build it, add '--target-extension vulkan-ray-tracing', which builds it for the devices that have the feature: the program has to ask the device for it.";

    private const string VulkanExtensionAllows = "It allows the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]), " +
        "which a Vulkan device runs only where it has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure: ";

    /// <summary>
    /// What the command line refuses: a build without the extension of its graphics API, a
    /// build of HLSL for Vulkan without the extension of ray queries, which the modules dxc
    /// writes need, the extension of another API or of a version without the stages, a Vulkan
    /// before 1.2, OpenGL, which traces no rays, and Metal, whose core library has none of it.
    /// </summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.3",
        RenderOfPaint + ". Direct3D 12 runs the stages of ray tracing only on a device with DirectX Raytracing (RaytracingTier of D3D12_FEATURE_D3D12_OPTIONS5 is D3D12_RAYTRACING_TIER_1_0 or more), which not all graphics hardware has. " +
        "To build it, add '--target-extension d3d-ray-tracing', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("dxc", "--arch hlsl-6.3 --target vulkan-1.2", RenderOfPaint + ". " + ForVulkanDevices)]
    [InlineData("dxc", "--arch hlsl-6.3 --target vulkan-1.2 --target-extension vulkan-ray-tracing",
        "Shader 'Demo.Paint': it traces rays in the scene 'Scene'. dxc names the capability of ray queries (RayQueryKHR) in every SPIR-V module of ray tracing that names a scene, so Vulkan takes the module only on a device that also has the extension VK_KHR_ray_query. " +
        "To build it, add '--target-extension vulkan-ray-query', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("dxc", "--arch hlsl-6.3 --target vulkan-1.1 --target-extension vulkan-ray-tracing --target-extension vulkan-ray-query",
        RenderOfPaint + ", and the build is for Vulkan 1.1. dxc writes the stages of ray tracing for Vulkan 1.2 and later (--target vulkan-1.2).")]
    [InlineData("dxc", "--arch hlsl-6.2 --target-extension d3d-ray-tracing",
        "extension 'd3d-ray-tracing' (--target-extension) is for hlsl-6.3 and later alone, and the build is for hlsl-6.2. It allows the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]) " +
        "and, from hlsl-6.5 on, a ray a function traces itself (RayQuery), which a Direct3D 12 device does only where it has DirectX Raytracing (RaytracingTier: 1.0 for the stages, 1.1 for a ray query): " +
        "HLSL traces no rays before 6.3, and the names for Vulkan are vulkan-ray-tracing and vulkan-ray-query.")]
    [InlineData("dxc", "--arch hlsl-6.2 --target vulkan-1.2 --target-extension vulkan-ray-tracing",
        "extension 'vulkan-ray-tracing' (--target-extension) is for hlsl-6.3 and later alone, and the build is for hlsl-6.2. " + VulkanExtensionAllows + "HLSL has no stages of ray tracing before 6.3, and the name for Direct3D is d3d-ray-tracing.")]
    [InlineData("dxc", "--arch hlsl-6.3 --target-extension vulkan-ray-tracing",
        "extension 'vulkan-ray-tracing' (--target-extension) is for Vulkan alone, and the build is for d3d-12 (Direct3D 12). " + VulkanExtensionAllows + "HLSL has no stages of ray tracing before 6.3, and the name for Direct3D is d3d-ray-tracing.")]
    [InlineData("dxc", "--arch hlsl-6.3 --target vulkan-1.2 --target-extension d3d-ray-tracing",
        "extension 'd3d-ray-tracing' (--target-extension) is for Direct3D alone, and the build is for vulkan-1.2 (Vulkan 1.2).")]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.2", RenderOfPaint + ". " + ForVulkanDevices)]
    [InlineData("glslc", "--arch glsl-4.60 --target-extension vulkan-ray-tracing",
        RenderOfPaint + ", and the build is for Vulkan 1.0. The stages of ray tracing are built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_tracing_pipeline asks for (--target vulkan-1.2).")]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.1 --target-extension vulkan-ray-tracing",
        RenderOfPaint + ", and the build is for Vulkan 1.1. The stages of ray tracing are built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_tracing_pipeline asks for (--target vulkan-1.2).")]
    [InlineData("glslc", "--target vulkan-1.2 --target-extension vulkan-ray-tracing",
        "extension 'vulkan-ray-tracing' (--target-extension) is for glsl-4.60 alone, and the build is for glsl-4.50. " + VulkanExtensionAllows + "GLSL has the stages of ray tracing in 4.60 and GLSL ES has none, and OpenGL and OpenGL ES trace no rays.")]
    [InlineData("driver", "--target opengl-4.6",
        RenderOfPaint + ", and the build is for OpenGL, which traces no rays in any version. CS2X writes the stages of ray tracing of GLSL for Vulkan (--compiler glslc --arch glsl-4.60 --target vulkan-1.2).")]
    [InlineData("driver", "--arch glsl-4.60 --target-extension vulkan-ray-tracing",
        "extension 'vulkan-ray-tracing' (--target-extension) is for Vulkan alone, and the build is for opengl-4.6 (OpenGL 4.6). " + VulkanExtensionAllows + "GLSL has the stages of ray tracing in 4.60 and GLSL ES has none, and OpenGL and OpenGL ES trace no rays.")]
    // Metal has no such stages, and its core library none of their attributes and functions: the C# compiler says so.
    [InlineData("metal", "--arch msl-3.0", "error CS0246: The type or namespace name 'RayGenerationAttribute' could not be found")]
    [InlineData("metal", "--arch msl-4.1", "error CS0246: The type or namespace name 'BuiltInTriangleIntersectionAttributes' could not be found")]
    [InlineData("metal", "--arch msl-2.4 --target-extension vulkan-ray-tracing", "option '--target-extension vulkan-ray-tracing' is not for the target 'metal', which has no extensions")]
    public void The_command_line_refuses_the_stages_of_ray_tracing_where_the_build_has_none(string compiler, string more, string message)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "ray-tracing-refused-" + compiler + more.Replace(' ', '-').Replace('.', '-').Replace(',', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(message, result.Output + result.Error);
        Assert.False(Directory.Exists(output) && Directory.GetFiles(output).Length > 0, "something was written");
    }

    // ---------------------------------------------------------------------------------------------
    // The versions and the graphics APIs with the stages
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// HLSL 6.3 is the first with the stages of ray tracing, and GLSL 4.60 (no version of
    /// GLSL ES): an older version is an error that says so, where an attribute of a stage, a
    /// function of a ray, the scene or the ray is named.
    /// </summary>
    [Fact]
    public void A_version_without_the_stages_of_ray_tracing_is_refused_with_the_first_that_has_them()
    {
        string[] named = { "A ray generation function ([RayGeneration])", "A miss function ([Miss])", "A closest hit function ([ClosestHit])", "An any hit function ([AnyHit])",
            "An intersection function ([Intersection])", "A callable function ([Callable])", "What a ray carries ([RayPayload])",
            "'Shader.TraceRay<T>(RaytracingAccelerationStructure, RayFlags, uint, uint, uint, uint, RayDesc, ref T)'", "'Shader.CallShader<T>(uint, ref T)'", "'Shader.ReportHit<T>(float, uint, T)'",
            "'Shader.IgnoreHit()'", "'Shader.AcceptHitAndEndSearch()'", "'Shader.DispatchRaysIndex()'", "'Shader.HitKind()'", "'BuiltInTriangleIntersectionAttributes'", "'RaytracingAccelerationStructure'", "'RayDesc'" };

        void Check(IEnumerable<CompilerDiagnostic> diagnostics, string needs)
        {
            CompilerDiagnostic[] errors = diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
            Assert.NotEmpty(errors);
            Assert.All(errors, error => Assert.Equal("CS2X1054", error.Id));
            Assert.All(errors, error => Assert.Contains(needs, error.Message));
            foreach (string name in named)
            {
                Assert.True(errors.Any(error => error.Message.StartsWith(name + needs, StringComparison.Ordinal)), name + needs + "\n" + string.Join("\n", errors.Select(error => error.Message).Distinct()));
            }
        }

        foreach (string standard in new[] { "hlsl-6.0", "hlsl-6.2" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            Check(hlsl.Diagnostics, " needs HLSL 6.3, and the shaders are built for HLSL " + standard.Substring(5));
        }
        foreach ((string version, string name) in new[] { ("glsl-4.30", "GLSL 4.30"), ("glsl-4.50", "GLSL 4.50"), ("glsl-es-3.10", "GLSL ES 3.10"), ("glsl-es-3.20", "GLSL ES 3.20") })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version, version is "glsl-es-3.10" or "glsl-4.50" ? Vulkan : ShaderApi.OpenGL);
            Assert.Null(glsl.Emit);
            Check(glsl.Diagnostics, " needs GLSL 4.60 (no version of GLSL ES has it), and the shaders are built for " + name);
        }
    }

    /// <summary>
    /// Every version with the stages writes the shaders, for every graphics API that has
    /// them: HLSL 6.3 and later for Direct3D 12 and for Vulkan 1.2 and 1.3, and GLSL 4.60 for
    /// Vulkan 1.2 to 1.4. The versions of HLSL differ in the profile of the library alone.
    /// </summary>
    [Fact]
    public void Every_version_with_the_stages_of_ray_tracing_writes_the_shaders()
    {
        string[] names = All.Select(each => each.Shader).ToArray();
        Assert.Equal(new[] { "hlsl-6.3", "hlsl-6.4", "hlsl-6.5", "hlsl-6.6", "hlsl-6.7", "hlsl-6.8", "hlsl-6.9" }, HlslTestEnvironment.StandardsFrom(6, 3));
        foreach (string standard in HlslTestEnvironment.StandardsFrom(6, 3))
        {
            HlslCompileResult direct3D = HlslTestEnvironment.Transpile(Project, standard);
            Assert.True(direct3D.Success, standard + "\n" + string.Join("\n", direct3D.Diagnostics));
            Assert.Equal(names, direct3D.Emit!.Shaders.Select(shader => shader.Name));
            Assert.Equal(HlslTestEnvironment.Source(Project, "Paint", Hlsl).Replace("HLSL 6.3", "HLSL " + standard.Substring(5)).Replace("_6_3)", "_" + standard.Substring(5).Replace('.', '_') + ")"), HlslTestEnvironment.Source(Project, "Paint", standard));

            foreach (string api in new[] { "vulkan-1.2", "vulkan-1.3" })
            {
                var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(standard), ApiVersion = HlslCompiler.GraphicsApis.Single(each => each.Name == api) };
                options.Extensions.Add(HlslExtensions.VulkanRayTracing);
                options.Extensions.Add(HlslExtensions.VulkanRayQuery);
                HlslCompileResult vulkan = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, $"RayTracing-{standard}-{api}"), options);
                Assert.True(vulkan.Success, standard + ", " + api + "\n" + string.Join("\n", vulkan.Diagnostics));
                Assert.Equal(names, vulkan.Emit!.Shaders.Select(shader => shader.Name));
            }
        }

        Assert.Equal(new[] { "glsl-4.60" }, GlslVersion.All.Where(version => version.HasRayTracing).Select(version => version.Name));
        foreach (string api in new[] { "vulkan-1.2", "vulkan-1.3", "vulkan-1.4" })
        {
            var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(Glsl), ApiVersion = GlslCompiler.GraphicsApis.Single(each => each.Name == api) };
            options.Extensions.Add(GlslExtensions.VulkanRayTracing);
            GlslCompileResult glsl = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(Project), Path.Combine(GlslTestEnvironment.ArtifactsDirectory, $"RayTracing-{Glsl}-{api}"), options);
            Assert.True(glsl.Emit != null, api + "\n" + string.Join("\n", glsl.Diagnostics));
            Assert.Equal(names, glsl.Emit!.Shaders.Select(shader => shader.Name));
            Assert.All(glsl.Emit.Shaders, shader => Assert.Equal(FunctionsOf(shader.Name).Select(each => each.Stage), shader.Sources.Select(source => source.Stage)));
        }
    }

    /// <summary>
    /// The extensions are rows of their targets: "d3d-ray-tracing" of HLSL for Direct3D, from
    /// 6.3 on (it is also the name of a ray query, from 6.5 on); "vulkan-ray-tracing" of HLSL
    /// and of GLSL for Vulkan; and "vulkan-ray-query" of HLSL from 6.3 on, since a module of
    /// ray tracing dxc writes names ray queries. Metal has none.
    /// </summary>
    [Fact]
    public void The_extensions_of_the_stages_of_ray_tracing_are_rows_of_their_targets()
    {
        TargetExtension direct3D = Assert.Single(HlslCompiler.Target.Extensions, extension => extension.Name == HlslExtensions.Direct3DRayTracing);
        Assert.Equal(new[] { "d3d" }, direct3D.Apis);
        Assert.Contains("hlsl-6.3", direct3D.Standards);
        Assert.DoesNotContain("hlsl-6.2", direct3D.Standards);
        TargetExtension fromHlsl = Assert.Single(HlslCompiler.Target.Extensions, extension => extension.Name == HlslExtensions.VulkanRayTracing);
        Assert.Equal(new[] { "vulkan" }, fromHlsl.Apis);
        Assert.Contains("hlsl-6.3", fromHlsl.Standards);
        Assert.Contains("hlsl-6.9", fromHlsl.Standards);
        Assert.DoesNotContain("hlsl-6.2", fromHlsl.Standards);
        TargetExtension queries = Assert.Single(HlslCompiler.Target.Extensions, extension => extension.Name == HlslExtensions.VulkanRayQuery);
        Assert.Contains("hlsl-6.3", queries.Standards);
        Assert.DoesNotContain("hlsl-6.2", queries.Standards);
        TargetExtension fromGlsl = Assert.Single(GlslCompiler.Target.Extensions, extension => extension.Name == GlslExtensions.VulkanRayTracing);
        Assert.Equal(new[] { "vulkan" }, fromGlsl.Apis);
        Assert.Equal(new[] { "glsl-4.60" }, fromGlsl.Standards);
        Assert.Equal("vulkan-ray-tracing", HlslExtensions.VulkanRayTracing);
        Assert.Equal(HlslExtensions.VulkanRayTracing, GlslExtensions.VulkanRayTracing);
        Assert.Empty(MetalCompiler.Target.Extensions);
    }

    // ---------------------------------------------------------------------------------------------
    // What the emitters refuse
    // ---------------------------------------------------------------------------------------------

    private const string Common = "using CS2X;\n\nnamespace Refused\n{\n" +
        "    [RayPayload] public struct Carried { public Float3 Color; }\n" +
        "    public struct Given { public float Value; }\n" +
        "    public struct OnBall { public Float3 Normal; }\n";

    private const string Start = "        public RaytracingAccelerationStructure Scene;\n\n" +
        "        private void Trace()\n        {\n            RayDesc ray = new RayDesc();\n            ray.Direction = new Float3(0f, 0f, 1f);\n            ray.TMax = 1f;\n" +
        "            Carried carried = new Carried();\n            TraceRay(Scene, RayFlags.None, 0xFFu, 0u, 1u, 0u, ray, ref carried);\n        }\n\n" +
        "        [RayGeneration] public void Start() { Trace(); }\n\n";

    /// <summary>A shader project of one shader, "Shown", that a test writes: the types it adds to the common ones, and the members of the shader behind its ray generation function.</summary>
    private static string Shown(string name, string types, string members)
    {
        string project = "RayTracing-" + name;
        HlslTestEnvironment.WrittenProject(project, Common + types + "\n    [ShaderEmit]\n    public class Shown : Shader\n    {\n" + Start + members + "    }\n}\n");
        return project;
    }

    /// <summary>The one error each of the two emitters has for a project, after its message was seen to be the emitter's own.</summary>
    private static (string Hlsl, string Glsl) Refusals(string project)
    {
        HlslCompileResult hlsl = HlslTestEnvironment.Transpile(project, Hlsl);
        Assert.False(hlsl.Success, project + " was written as HLSL");
        CompilerDiagnostic ofHlsl = Assert.Single(hlsl.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.True(HlslCompiler.EmitErrorId == ofHlsl.Id, ofHlsl.ToString());

        GlslCompileResult glsl = GlslTestEnvironment.Transpile(project, Glsl, Vulkan);
        Assert.True(glsl.Emit == null, project + " was written as GLSL");
        CompilerDiagnostic ofGlsl = Assert.Single(glsl.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.True(GlslCompiler.EmitErrorId == ofGlsl.Id, ofGlsl.ToString());
        return (ofHlsl.Message, ofGlsl.Message);
    }

    private static void RefusedByBoth(string project, string message)
    {
        (string hlsl, string glsl) = Refusals(project);
        Assert.Equal("Shader 'Refused.Shown': " + message, hlsl);
        Assert.Equal("Shader 'Refused.Shown': " + message, glsl);
    }

    /// <summary>
    /// A function of a stage calls only what its stage has, whether it calls it itself or a
    /// function it runs does: the two emitters say the same, with the stages the function is
    /// for.
    /// </summary>
    [Fact]
    public void A_function_of_a_stage_calls_only_what_its_stage_has()
    {
        // A callable function traces no ray, and here a function it runs does.
        RefusedByBoth(Shown("callable-traces", "", "        [Callable] public void Called(ref Given given) { Trace(); }\n"),
            "the callable function 'Called' calls TraceRay (in 'Trace', which it runs). TraceRay is for a ray generation function, a closest hit function and a miss function.");

        // A miss function is told of no hit.
        RefusedByBoth(Shown("miss-hit-kind", "", "        [Miss] public void Nothing(ref Carried carried) { carried.Color.X = HitKind(); }\n"),
            "the miss function 'Nothing' calls HitKind. HitKind is for an any hit function and a closest hit function.");

        // Only an intersection function reports a hit.
        RefusedByBoth(Shown("closest-reports", "",
                "        [ClosestHit(\"Surface\")] public void Nearest(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)\n        {\n            OnBall ball = new OnBall();\n            ReportHit(1f, 0u, ball);\n        }\n"),
            "the closest hit function 'Nearest' calls ReportHit. ReportHit is for an intersection function.");

        // A ray generation function is told of no ray.
        RefusedByBoth(Shown("start-reads-ray", "", "        [Miss] public void Nothing(ref Carried carried) { }\n\n        [Callable] public void Called(ref Given given) { given.Value = RayTCurrent(); }\n"),
            "the callable function 'Called' calls RayTCurrent. RayTCurrent is for an intersection function, an any hit function, a closest hit function and a miss function.");

        // An intersection function is told of the instance, and traces no ray.
        RefusedByBoth(Shown("intersection-calls", "", "        [Intersection(\"Balls\")] public void Around()\n        {\n            Given given = new Given();\n            CallShader(0u, ref given);\n            OnBall ball = new OnBall();\n            ReportHit(1f, 0u, ball);\n        }\n"),
            "the intersection function 'Around' calls CallShader. CallShader is for a ray generation function, a closest hit function, a miss function and a callable function.");
    }

    /// <summary>
    /// The functions of a hit group are given what its intersection function reports: one
    /// struct for the group, BuiltInTriangleIntersectionAttributes in a group without an
    /// intersection function, and an intersection function reports hits.
    /// </summary>
    [Fact]
    public void The_functions_of_a_hit_group_are_given_what_its_intersection_function_reports()
    {
        const string around = "        [Intersection(\"Balls\")] public void Around()\n        {\n            OnBall ball = new OnBall();\n            ReportHit(1f, 0u, ball);\n        }\n\n";

        RefusedByBoth(Shown("group-other-struct", "", around + "        [ClosestHit(\"Balls\")] public void Nearest(ref Carried carried, in Given given) { }\n"),
            "the closest hit function 'Nearest' of the hit group 'Balls' is given a 'Given', and the intersection function of the group ('Around') reports hits with a 'OnBall'. The two are one struct.");

        RefusedByBoth(Shown("group-triangles", "", around + "        [AnyHit(\"Balls\")] public void Maybe(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes) { }\n"),
            "the any hit function 'Maybe' of the hit group 'Balls' is given a 'BuiltInTriangleIntersectionAttributes', and the intersection function of the group ('Around') reports hits with a 'OnBall'. The two are one struct.");

        RefusedByBoth(Shown("group-without", "", "        [ClosestHit(\"Surface\")] public void Nearest(ref Carried carried, in OnBall ball) { }\n"),
            "the closest hit function 'Nearest' of the hit group 'Surface' is given a 'OnBall', and the hit group has no intersection function. Such a hit group is for triangles, and what is known of a hit there is BuiltInTriangleIntersectionAttributes.");

        RefusedByBoth(Shown("group-silent", "", "        [Intersection(\"Balls\")] public void Around() { }\n"),
            "the intersection function 'Around' of the hit group 'Balls' reports no hit. An intersection function says where a ray meets its geometry: ReportHit.");

        RefusedByBoth(Shown("group-two-structs", "",
                "        [Intersection(\"Balls\")] public void Around()\n        {\n            OnBall ball = new OnBall();\n            if (ReportHit(1f, 0u, ball)) return;\n            Given given = new Given();\n            ReportHit(2f, 1u, given);\n        }\n"),
            "the intersection function 'Around' of the hit group 'Balls' reports hits with 'OnBall' and with 'Given'. The hits of one hit group are known by one struct.");
    }

    /// <summary>What is known of a hit is 32 bytes at most, which is what Direct3D 12 takes and Vulkan promises.</summary>
    [Fact]
    public void What_is_known_of_a_hit_is_32_bytes_at_most()
    {
        string project = Shown("large-attributes", "    public struct Large { public Float4 A; public Float4 B; public float C; }\n",
            "        [Intersection(\"Balls\")] public void Around()\n        {\n            Large large = new Large();\n            ReportHit(1f, 0u, large);\n        }\n");
        (string hlsl, string glsl) = Refusals(project);
        Assert.Equal("Shader 'Refused.Shown': what is known of a hit ('Large') is 36 bytes. It is 32 bytes at most (D3D12_RAYTRACING_MAX_ATTRIBUTE_SIZE_IN_BYTES of Direct3D 12, and what Vulkan promises as maxRayHitAttributeSize).", hlsl);
        Assert.Equal("Shader 'Refused.Shown': what is known of a hit ('Large') is 36 bytes. It is 32 bytes at most (what Vulkan promises as maxRayHitAttributeSize).", glsl);
    }

    /// <summary>A function of the stages of ray tracing is called in a shader that has them: a shader of another stage traces a ray with a ray query.</summary>
    [Fact]
    public void A_function_of_ray_tracing_is_for_a_shader_with_the_stages()
    {
        const string source = "using CS2X;\n\nnamespace Refused\n{\n    [ShaderEmit]\n    public class Shown : Shader\n    {\n        public RWStructuredBuffer<uint> Seen;\n\n" +
            "        [Compute(1, 1, 1)] public void Cs() { Seen[0] = DispatchRaysIndex().X; }\n    }\n}\n";
        HlslTestEnvironment.WrittenProject("RayTracing-in-compute", source);
        RefusedByBoth("RayTracing-in-compute", "in 'Shown.Cs': DispatchRaysIndex is called, a function of the stages of ray tracing, and the shader has no such stage. " +
            "It is called in a shader with a ray generation function ([RayGeneration]); a function of another stage traces a ray with a ray query (RayQuery).");
    }
}
