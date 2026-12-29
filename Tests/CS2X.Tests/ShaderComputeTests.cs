using System.Globalization;
using CS2X.Core;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Compute functions (<c>[Compute(x, y, z)]</c>), for every shader target: what is written of
/// one, what the metadata says, which compilers take it, and what each graphics API refuses.
///
/// Tests/Shaders/Compute has three shaders, each within what every graphics API promises a
/// compute function. Simulate reads and writes buffers of elements and takes every number a
/// thread is told. Filter reads a texture and writes four. Grow overrides the compute function
/// of the class it derives from. They are also projects of the tests that go through every
/// shader project: the SPIR-V in <see cref="HlslVulkanTests"/> and <see cref="GlslVulkanTests"/>,
/// the OpenGL driver in <see cref="GlslTargetTests"/>, Apple's compiler in
/// <see cref="MetalTargetTests"/>, and the registers and elements fxc and dxc report in
/// <see cref="ShaderBufferTests"/>. Tests/Shaders/Run is the shader the devices run
/// (<see cref="ShaderDeviceTests"/>, <see cref="MetalDeviceTests"/>).
/// </summary>
public class ShaderComputeTests
{
    private const string Project = "Compute";

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    public static IEnumerable<TheoryDataRow<string>> Shaders()
    {
        foreach (string shader in new[] { "Simulate", "Filter", "Grow" }) yield return new TheoryDataRow<string>(shader);
    }

    public static IEnumerable<TheoryDataRow<string, string, ShaderApi>> GlslShaders()
    {
        foreach (string shader in new[] { "Simulate", "Filter", "Grow" })
        {
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-4.30", ShaderApi.OpenGL);
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-4.50", ShaderApi.Vulkan);
            yield return new TheoryDataRow<string, string, ShaderApi>(shader, "glsl-es-3.10", ShaderApi.OpenGL);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>HLSL: "[numthreads(x, y, z)]" in front of the function, and each parameter with the semantic of the number of the thread it is.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_HLSL_of_a_compute_function_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-5.0.hlsl"), HlslTestEnvironment.Source(Project, shader, "hlsl-5.0"));
    }

    /// <summary>GLSL: one source, "&lt;Class&gt;.comp", whose "main" hands the function the variables GLSL keeps for a thread.</summary>
    [Theory]
    [MemberData(nameof(GlslShaders))]
    public void The_GLSL_of_a_compute_function_is_the_expected_one(string shader, string version, ShaderApi api)
    {
        Assert.Equal(Expected($"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.comp"), GlslTestEnvironment.Source(Project, shader, ShaderStage.Compute, version, api));
    }

    /// <summary>MSL: a kernel, "compute_main", which takes the numbers of the thread and what the shader reads and writes as arguments.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_Metal_source_of_a_compute_function_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.msl-2.3.comp.metal"), MetalTestEnvironment.Source(Project, shader, ShaderStage.Compute));
    }

    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_of_HLSL_says_what_a_compute_function_is(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-5.0.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, "hlsl-5.0")));
        Assert.Equal(Expected($"{shader}.hlsl-6.0.vulkan.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, "hlsl-6.0", ShaderApi.Vulkan)));
    }

    [Theory]
    [MemberData(nameof(GlslShaders))]
    public void The_metadata_of_GLSL_says_what_a_compute_function_is(string shader, string version, ShaderApi api)
    {
        Assert.Equal(Expected($"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.metadata.txt"), ShaderText.Describe(GlslTestEnvironment.Metadata(Project, shader, version, api)));
    }

    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_of_Metal_says_what_a_compute_function_is(string shader)
    {
        Assert.Equal(Expected($"{shader}.msl-2.3.metadata.txt"), ShaderText.Describe(MetalTestEnvironment.Metadata(Project, shader)));
    }

    /// <summary>
    /// A shader with a compute function has that one stage, with the threads of a group, in
    /// every language. Metal is told the threads of a group where a program dispatches, so its
    /// source does not say them, and the metadata is where a program reads them.
    /// </summary>
    [Fact]
    public void The_metadata_has_the_threads_of_a_group_in_every_language()
    {
        foreach ((string shader, int x, int y, int z) in new[] { ("Simulate", 64, 1, 1), ("Filter", 8, 8, 1), ("Grow", 4, 4, 4) })
        {
            ShaderMetadata[] all =
            {
                HlslTestEnvironment.Metadata(Project, shader, "hlsl-5.0"),
                HlslTestEnvironment.Metadata(Project, shader, "hlsl-6.0", ShaderApi.Vulkan),
                GlslTestEnvironment.Metadata(Project, shader, "glsl-4.30"),
                GlslTestEnvironment.Metadata(Project, shader, "glsl-es-3.10"),
                GlslTestEnvironment.Metadata(Project, shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan),
                MetalTestEnvironment.Metadata(Project, shader)
            };
            foreach (ShaderMetadata metadata in all)
            {
                ShaderStageInfo stage = Assert.Single(metadata.Stages);
                Assert.Equal((ShaderStage.Compute, x, y, z), (stage.Stage, stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ));
                Assert.Empty(metadata.VertexInputs);
                Assert.Empty(metadata.VertexOutputs);
                Assert.Empty(metadata.PixelOutputs);

                // Everything the shader has is what its one function uses.
                Assert.All(metadata.Constants, constant => Assert.Equal(ShaderStages.Compute, constant.Stages));
                Assert.All(metadata.Textures, texture => Assert.Equal(ShaderStages.Compute, texture.Stages));
                Assert.All(metadata.Buffers, buffer => Assert.Equal(ShaderStages.Compute, buffer.Stages));
            }
            Assert.Equal("cs_5_0", all[0].Stages[0].Profile);
            Assert.Equal("cs_6_0", all[1].Stages[0].Profile);
            Assert.Equal("main", all[2].Stages[0].EntryPoint);
            Assert.Equal("compute_main", all[5].Stages[0].EntryPoint);
        }

        Assert.DoesNotContain("64", MetalTestEnvironment.Source(Project, "Simulate", ShaderStage.Compute).Split('\n').First(line => line.StartsWith("kernel ", StringComparison.Ordinal)));
        Assert.Contains("[numthreads(64, 1, 1)]\nvoid Main(uint3 thread : SV_DispatchThreadID, uint3 inGroup : SV_GroupThreadID, uint3 group : SV_GroupID, uint index : SV_GroupIndex)\n", HlslTestEnvironment.Source(Project, "Simulate", "hlsl-5.0"));
        string glsl = GlslTestEnvironment.Source(Project, "Simulate", ShaderStage.Compute, "glsl-4.30");
        Assert.Contains("layout(local_size_x = 64, local_size_y = 1, local_size_z = 1) in;\n", glsl);
        Assert.EndsWith("void main()\n{\n    Main(gl_GlobalInvocationID, gl_LocalInvocationID, gl_WorkGroupID, gl_LocalInvocationIndex);\n}\n", glsl);
        Assert.Contains("kernel void compute_main(uint3 thread_ [[thread_position_in_grid]], uint3 inGroup [[thread_position_in_threadgroup]], uint3 group [[threadgroup_position_in_grid]], uint index [[thread_index_in_threadgroup]], ",
            MetalTestEnvironment.Source(Project, "Simulate", ShaderStage.Compute));
    }

    /// <summary>
    /// The compute function of a class that derives from another is the override of the class
    /// that is written, and what it overrides says the threads of a group and which number of
    /// the thread each parameter is: an override need not say either again.
    /// </summary>
    [Fact]
    public void An_override_is_the_compute_function_of_what_it_overrides()
    {
        string hlsl = HlslTestEnvironment.Source(Project, "Grow", "hlsl-5.0");
        Assert.Contains("void Volume_Fill(uint3 cell, uint index)\n", hlsl);
        Assert.Contains("[numthreads(4, 4, 4)]\nvoid Fill(uint3 cell : SV_DispatchThreadID, uint index : SV_GroupIndex)\n", hlsl);
        Assert.EndsWith("void main()\n{\n    Fill(gl_GlobalInvocationID, gl_LocalInvocationIndex);\n}\n", GlslTestEnvironment.Source(Project, "Grow", ShaderStage.Compute, "glsl-4.30"));

        // A static field that is a variable is a local of the kernel, which the functions take.
        string metal = MetalTestEnvironment.Source(Project, "Grow", ShaderStage.Compute);
        Assert.Contains("kernel void compute_main(uint3 cell [[thread_position_in_grid]], uint index [[thread_index_in_threadgroup]], ", metal);
        Assert.EndsWith("{\n    float Total = 0.0f;\n    Fill(globals, Cells, Slices, Total, cell, index);\n}\n", metal);
    }

    /// <summary>The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: everything at the same bindings, in groups of as many threads.</summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_compute_function_is_bound_for_Vulkan_by_GLSL_as_by_HLSL(string shader)
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Project, shader, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Project, shader, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
        Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size)), glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size)));
        Assert.Equal(hlsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding)), glsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Size, buffer.Set, buffer.Binding)));
        Assert.Equal(hlsl.Buffers.Select(buffer => (buffer.Name, buffer.Access, buffer.Stride, buffer.Set, buffer.Binding)), glsl.Buffers.Select(buffer => (buffer.Name, buffer.Access, buffer.Stride, buffer.Set, buffer.Binding)));
        Assert.Equal(hlsl.Textures.Select(texture => (texture.Name, texture.Kind, texture.Access, texture.Format, texture.Set, texture.Binding)),
            glsl.Textures.Select(texture => (texture.Name, texture.Kind, texture.Access, texture.Format, texture.Set, texture.Binding)));
        Assert.Equal(hlsl.Samplers.Select(sampler => (sampler.Name, sampler.Set, sampler.Binding)), glsl.Samplers.Select(sampler => (sampler.Name, sampler.Set, sampler.Binding)));
        Assert.Equal((hlsl.Stages[0].GroupSizeX, hlsl.Stages[0].GroupSizeY, hlsl.Stages[0].GroupSizeZ), (glsl.Stages[0].GroupSizeX, glsl.Stages[0].GroupSizeY, glsl.Stages[0].GroupSizeZ));
    }

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach (string shader in new[] { "Simulate", "Filter", "Grow" })
        {
            foreach (string standard in new[] { "hlsl-5.0", "hlsl-5.1", "hlsl-6.0", "hlsl-6.6" }) yield return new TheoryDataRow<string, string>(shader, standard);
        }
    }

    /// <summary>fxc compiles a compute function for cs_5_0 and cs_5_1 and dxc for cs_6_0 and later, and the file of the shader has that one program.</summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compilers_of_Direct3D_take_a_compute_function(string shader, string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Assert.Equal(ShaderBinaryFormat.Version, binary.FormatVersion);
        ShaderStageInfo stage = Assert.Single(binary.Metadata.Stages);
        Assert.Equal(ShaderStage.Compute, stage.Stage);
        Assert.Equal("cs_" + standard.Substring("hlsl-".Length).Replace('.', '_'), stage.Profile);
        Assert.NotEmpty(Assert.Single(binary.Programs).Code);
        Assert.True(binary.TryGetProgram(ShaderStage.Compute, out byte[] code));
        Assert.Same(binary.Programs[0].Code, code);

        // The listing of the compiler has the threads of a group the metadata has: fxc as a declaration of the program, dxc as metadata of the function.
        string listing = HlslTestEnvironment.Listing(Project, shader, standard, ShaderStage.Compute);
        string threads = $"{stage.GroupSizeX}, {stage.GroupSizeY}, {stage.GroupSizeZ}";
        if (HlslTestEnvironment.IsDxcListing(listing)) Assert.Contains($"i32 {stage.GroupSizeX}, i32 {stage.GroupSizeY}, i32 {stage.GroupSizeZ}", listing);
        else Assert.Contains("dcl_thread_group " + threads, listing);
    }

    private static readonly Dictionary<ShaderTextureFormat, int> SpirvFormats = new()
    {
        [ShaderTextureFormat.Rgba32Float] = SpirvModule.FormatRgba32f,
        [ShaderTextureFormat.Rgba16Float] = SpirvModule.FormatRgba16f,
        [ShaderTextureFormat.R32Float] = SpirvModule.FormatR32f,
        [ShaderTextureFormat.Rgba8Unorm] = SpirvModule.FormatRgba8,
        [ShaderTextureFormat.Rgba8Snorm] = SpirvModule.FormatRgba8Snorm,
        [ShaderTextureFormat.Rgba32Int] = SpirvModule.FormatRgba32i,
        [ShaderTextureFormat.Rgba16Int] = SpirvModule.FormatRgba16i,
        [ShaderTextureFormat.Rgba8Int] = SpirvModule.FormatRgba8i,
        [ShaderTextureFormat.R32Int] = SpirvModule.FormatR32i,
        [ShaderTextureFormat.Rgba32UInt] = SpirvModule.FormatRgba32ui,
        [ShaderTextureFormat.Rgba16UInt] = SpirvModule.FormatRgba16ui,
        [ShaderTextureFormat.Rgba8UInt] = SpirvModule.FormatRgba8ui,
        [ShaderTextureFormat.R32UInt] = SpirvModule.FormatR32ui
    };

    /// <summary>
    /// Vulkan. A texture that is written says its format in the SPIR-V, and a device holds the
    /// texture a program binds to it: the format of each is the one the metadata has, from
    /// both languages. dxc takes it from the type of the texels and, where that is not the
    /// format, from the attribute the HLSL of a Vulkan build has for it; glslc from the layout.
    /// </summary>
    [Theory]
    [InlineData("Filter", true)]
    [InlineData("Filter", false)]
    [InlineData("Grow", true)]
    [InlineData("Grow", false)]
    public void The_format_of_a_written_texture_is_the_one_of_the_SPIR_V(string shader, bool hlsl)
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
        Assert.True(binary.TryGetProgram(ShaderStage.Compute, out byte[] code));
        var module = new SpirvModule(code);
        Dictionary<int, int> images = module.StorageImages();
        ShaderTextureInfo[] written = binary.Metadata.Textures.Where(texture => texture.Access != ShaderAccess.Read).ToArray();
        Assert.NotEmpty(written);
        Assert.Equal(written.Select(texture => texture.Binding).OrderBy(binding => binding), images.Keys.OrderBy(binding => binding));
        foreach (ShaderTextureInfo texture in written)
        {
            Assert.True(SpirvFormats[texture.Format] == images[texture.Binding], $"{shader}, '{texture.Name}': the metadata has the format {texture.Format}, and the SPIR-V has the format {images[texture.Binding]}");
        }
        Assert.Equal((binary.Metadata.Stages[0].GroupSizeX, binary.Metadata.Stages[0].GroupSizeY, binary.Metadata.Stages[0].GroupSizeZ), module.LocalSize);
    }

    /// <summary>The command line builds the shaders of a project with compute functions for each language and writes one source for a shader: "&lt;Class&gt;.hlsl", "&lt;Class&gt;.comp", "&lt;Class&gt;.comp.metal".</summary>
    [Theory]
    [InlineData("fxc", "", "Filter.hlsl")]
    [InlineData("dxc", "--target vulkan-1.1", "Filter.hlsl")]
    [InlineData("driver", "--arch glsl-4.30", "Filter.comp")]
    [InlineData("driver", "--arch glsl-es-3.10", "Filter.comp")]
    [InlineData("glslc", "", "Filter.comp")]
    [InlineData("metal", "", "Filter.comp.metal")]
    public void The_command_line_writes_the_source_of_a_compute_function(string compiler, string more, string file)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "compute-command-line-" + compiler + more.Replace(' ', '-').Replace('.', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(result.ExitCode == 0, result.Output);
        Assert.True(File.Exists(Path.Combine(output, file)), string.Join(", ", Directory.GetFiles(output).Select(Path.GetFileName)));
        Assert.Equal(3, Directory.GetFiles(output).Length);
    }

    // ---------------------------------------------------------------------------------------------
    // The versions that have a compute function
    // ---------------------------------------------------------------------------------------------

    /// <summary>HLSL 5.0 is the first with a compute function, GLSL 4.30 and GLSL ES 3.10: an older version is an error that says so, where the attribute stands.</summary>
    [Fact]
    public void A_version_without_compute_functions_is_refused_with_the_first_that_has_them()
    {
        foreach (string standard in new[] { "hlsl-3.0", "hlsl-4.0", "hlsl-4.1" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            Assert.Equal(3, hlsl.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("A compute function ([Compute]) needs HLSL 5.0, and the shaders are built for HLSL " + standard.Substring(5), StringComparison.Ordinal)));
        }
        foreach ((string version, string name) in new[] { ("glsl-3.30", "GLSL 3.30"), ("glsl-4.20", "GLSL 4.20"), ("glsl-es-3.00", "GLSL ES 3.00") })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version);
            Assert.Null(glsl.Emit);
            Assert.Equal(3, glsl.Diagnostics.Count(diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("A compute function ([Compute]) needs GLSL 4.30 or GLSL ES 3.10, and the shaders are built for " + name, StringComparison.Ordinal)));
        }

        // GLSL 4.20 is a version for Vulkan, and has no compute function there either.
        GlslCompileResult vulkan = GlslTestEnvironment.Transpile(Project, "glsl-4.20", ShaderApi.Vulkan);
        Assert.Null(vulkan.Emit);
        Assert.Contains(vulkan.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("A compute function ([Compute])", StringComparison.Ordinal));
    }

    /// <summary>Every version of every language that has compute functions writes the three shaders: the versions differ in nothing a compute function is written with.</summary>
    [Fact]
    public void Every_version_with_compute_functions_writes_them()
    {
        foreach (string standard in HlslTestEnvironment.StandardsFrom(5, 0))
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.True(hlsl.Success, standard + "\n" + string.Join("\n", hlsl.Diagnostics));
        }
        foreach (GlslVersion version in GlslVersion.All.Where(version => version.HasCompute))
        {
            foreach (ShaderApi api in new[] { ShaderApi.OpenGL, ShaderApi.Vulkan })
            {
                GlslCompileResult glsl = GlslTestEnvironment.Transpile(Project, version.Name, api);
                Assert.True(glsl.Emit != null && !glsl.Diagnostics.Any(diagnostic => diagnostic.IsError), $"{version.Name}, {api}\n{string.Join("\n", glsl.Diagnostics)}");
                Assert.All(glsl.Emit!.Shaders, shader => Assert.EndsWith(".comp", Assert.Single(shader.Sources).File));
            }
        }
        foreach (MetalVersion version in MetalVersion.All.Where(version => version.IsAtLeast(1, 2)))
        {
            MetalCompileResult metal = MetalTestEnvironment.Transpile(Project, version.Name);
            Assert.True(metal.Emit != null && !metal.Diagnostics.Any(diagnostic => diagnostic.IsError), version.Name + "\n" + string.Join("\n", metal.Diagnostics));
            Assert.All(metal.Emit!.Shaders, shader => Assert.EndsWith(".comp.metal", Assert.Single(shader.Sources).File));
        }

        // MSL 1.1 has compute functions too. It has no texture that is read and written, which Filter and Grow have.
        string alone = Changed("Compute-buffers-alone", ("    [ShaderEmit]\n    public class Filter", "    public class Filter"), ("    [ShaderEmit]\n    public class Grow", "    public class Grow"));
        MetalCompileResult first = MetalTestEnvironment.Transpile(alone, "msl-1.1");
        Assert.True(first.Emit != null && !first.Diagnostics.Any(diagnostic => diagnostic.IsError), string.Join("\n", first.Diagnostics));
        Assert.Equal("Simulate", Assert.Single(first.Emit!.Shaders).Name);
    }

    // ---------------------------------------------------------------------------------------------
    // What each graphics API refuses
    // ---------------------------------------------------------------------------------------------

    /// <summary>The project with text of its source changed (<see cref="HlslTestEnvironment.ChangedProject"/>), under a name that says what was changed. The texts are of the whole file, so one can reach over lines.</summary>
    private static string Changed(string name, params (string Old, string New)[] changes)
    {
        string directory = HlslTestEnvironment.ProjectDirectory(Project);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Shaders.cs")));
        foreach ((string old, string replacement) in changes)
        {
            Assert.True(source.Contains(old, StringComparison.Ordinal), $"{Project} has no '{old}'");
            source = source.Replace(old, replacement);
        }
        string changed = HlslTestEnvironment.ChangedProject(Project, name, line => line);
        File.WriteAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(changed), "Shaders.cs"), source);
        return changed;
    }

    private static void AssertRefused(IReadOnlyList<CompilerDiagnostic> diagnostics, bool written, string id, params string[] parts)
    {
        Assert.False(written, "The shader was written.");
        Assert.True(diagnostics.Any(diagnostic => diagnostic.IsError && diagnostic.Id == id && parts.All(part => diagnostic.Message.Contains(part, StringComparison.Ordinal))),
            $"No error {id} with '{string.Join("' and '", parts)}' among:\n{string.Join("\n", diagnostics)}");
    }

    private static void HlslRefuses(string project, string standard, ShaderApi api, params string[] parts)
    {
        HlslCompileResult result = HlslTestEnvironment.Transpile(project, standard, api);
        AssertRefused(result.Diagnostics, result.Success, HlslCompiler.EmitErrorId, parts);
    }

    private static void GlslRefuses(string project, string version, ShaderApi api, params string[] parts)
    {
        GlslCompileResult result = GlslTestEnvironment.Transpile(project, version, api);
        AssertRefused(result.Diagnostics, result.Emit != null && !result.Diagnostics.Any(diagnostic => diagnostic.IsError), "CS2X9001", parts);
    }

    private static void MetalRefuses(string project, string version, params string[] parts)
    {
        MetalCompileResult result = MetalTestEnvironment.Transpile(project, version);
        AssertRefused(result.Diagnostics, result.Emit != null && !result.Diagnostics.Any(diagnostic => diagnostic.IsError), "CS2X9501", parts);
    }

    private static void HlslWrites(string project, string standard, ShaderApi api = ShaderApi.Direct3D)
    {
        HlslCompileResult result = HlslTestEnvironment.Transpile(project, standard, api);
        Assert.True(result.Success, $"{standard}, {api}\n{string.Join("\n", result.Diagnostics)}");
    }

    private static void GlslWrites(string project, string version, ShaderApi api = ShaderApi.OpenGL)
    {
        GlslCompileResult result = GlslTestEnvironment.Transpile(project, version, api);
        Assert.True(result.Emit != null && !result.Diagnostics.Any(diagnostic => diagnostic.IsError), $"{version}, {api}\n{string.Join("\n", result.Diagnostics)}");
    }

    private static void MetalWrites(string project, string version = MetalTestEnvironment.VersionName)
    {
        MetalCompileResult result = MetalTestEnvironment.Transpile(project, version);
        Assert.True(result.Emit != null && !result.Diagnostics.Any(diagnostic => diagnostic.IsError), version + "\n" + string.Join("\n", result.Diagnostics));
    }

    /// <summary>
    /// Direct3D, OpenGL and Metal have groups of 1024 threads. Vulkan and OpenGL ES promise every
    /// device 128: a larger group is for a device with higher limits, which no extension of the
    /// target asks for yet, so it is refused with the limit.
    /// </summary>
    [Fact]
    public void A_group_is_as_large_as_every_device_of_the_graphics_API_takes()
    {
        string large = Changed("Compute-large-group", ("[Compute(8, 8, 1)]", "[Compute(16, 16, 1)]"));
        HlslWrites(large, "hlsl-5.0");
        HlslWrites(large, "hlsl-6.0");
        GlslWrites(large, "glsl-4.30");
        MetalWrites(large);
        Assert.Equal(16, HlslTestEnvironment.Metadata(large, "Filter", "hlsl-5.0").Stages[0].GroupSizeX);

        HlslRefuses(large, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the compute function 'Main' has [Compute(16, 16, 1)], a group of 256 threads", "Vulkan promises every device a group of 128 threads", "maxComputeWorkGroupInvocations", "CS2X has no extension for it yet");
        GlslRefuses(large, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the compute function 'Main' has [Compute(16, 16, 1)], a group of 256 threads", "Vulkan promises every device a group of 128 threads", "maxComputeWorkGroupInvocations", "CS2X has no extension for it yet");
        GlslRefuses(large, "glsl-es-3.10", ShaderApi.OpenGL, "the compute function 'Main' has [Compute(16, 16, 1)], a group of 256 threads", "OpenGL ES promises every device a group of 128 threads", "GL_MAX_COMPUTE_WORK_GROUP_INVOCATIONS", "CS2X has no extension for it yet");

        // 128 threads in a row are the most both promise, and 129 in one direction are too many whatever the other two are.
        string row = Changed("Compute-row-of-128", ("[Compute(64, 1, 1)]", "[Compute(128, 1, 1)]"));
        HlslWrites(row, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        GlslWrites(row, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        GlslWrites(row, "glsl-es-3.10");
        string wide = Changed("Compute-row-of-129", ("[Compute(64, 1, 1)]", "[Compute(129, 1, 1)]"));
        HlslRefuses(wide, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "a group of 129 threads", "Vulkan promises every device a group of 128 threads");
        GlslRefuses(wide, "glsl-es-3.20", ShaderApi.OpenGL, "a group of 129 threads", "OpenGL ES promises every device a group of 128 threads");
        HlslWrites(wide, "hlsl-5.0");
        GlslWrites(wide, "glsl-4.60");
    }

    /// <summary>A fifth texture that Filter writes.</summary>
    private static string FiveWritten() => Changed("Compute-five-written",
        ("public RWTexture2D<uint> Hits;", "public RWTexture2D<uint> Hits; public RWTexture2D<int> Fifth;"),
        ("Hits[place] = Hits[place] + 1u;", "Hits[place] = Hits[place] + 1u; Fifth[place] = 1;"));

    /// <summary>Nine textures that Filter writes.</summary>
    private static string NineWritten() => Changed("Compute-nine-written",
        ("public RWTexture2D<uint> Hits;", "public RWTexture2D<uint> Hits; public RWTexture2D<int> A5; public RWTexture2D<int> A6; public RWTexture2D<int> A7; public RWTexture2D<int> A8; public RWTexture2D<int> A9;"),
        ("Hits[place] = Hits[place] + 1u;", "Hits[place] = Hits[place] + 1u; A5[place] = 1; A6[place] = 1; A7[place] = 1; A8[place] = 1; A9[place] = 1;"));

    /// <summary>Two more buffers that Simulate reads, which makes five buffers of elements.</summary>
    private static string FiveBuffers() => Changed("Compute-five-buffers",
        ("public RWStructuredBuffer<uint> Alive;", "public RWStructuredBuffer<uint> Alive; public StructuredBuffer<uint> Fourth; public StructuredBuffer<uint> Fifth;"),
        ("uint at = (group.X * 64u) + inGroup.X;", "uint at = (group.X * 64u) + inGroup.X + Fourth[0] + Fifth[0];"));

    /// <summary>
    /// What a compute function may write is counted as each graphics API counts it. Direct3D 11
    /// has 8 slots for what is written (Direct3D 11.1 and 12 have 64), OpenGL promises a
    /// compute function 8 shader storage blocks and 8 image units, OpenGL ES 4 and 4, and
    /// Vulkan promises each function 4 buffers of elements, read ones too, and 4 written
    /// textures. Metal counts written textures with the others, 128 of them.
    /// </summary>
    [Fact]
    public void A_compute_function_writes_as_much_as_every_device_of_the_graphics_API_takes()
    {
        string five = FiveWritten();
        HlslWrites(five, "hlsl-5.0");
        GlslWrites(five, "glsl-4.30");
        MetalWrites(five);
        HlslRefuses(five, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the compute function uses 5 textures that a shader writes ('Fifth' is one too many)", "Vulkan promises a function 4 (maxPerStageDescriptorStorageImages)", "CS2X has no extension for it yet");
        GlslRefuses(five, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the compute function uses 5 textures that a shader writes ('Fifth' is one too many)", "Vulkan promises a function 4 (maxPerStageDescriptorStorageImages)", "CS2X has no extension for it yet");
        GlslRefuses(five, "glsl-es-3.10", ShaderApi.OpenGL, "the compute function uses more than 4 textures that a shader writes ('Fifth' is one too many)", "OpenGL ES promises a compute function 4");

        string nine = NineWritten();
        HlslRefuses(nine, "hlsl-5.0", ShaderApi.Direct3D, "'A9' has slot 8 of what the shader writes", "Direct3D 11 has 8 of them (0 to 7)", "--target d3d-12");
        HlslWrites(nine, "hlsl-5.1");
        HlslWrites(nine, "hlsl-6.0");
        GlslRefuses(nine, "glsl-4.60", ShaderApi.OpenGL, "the compute function uses more than 8 textures that a shader writes ('A9' is one too many)", "OpenGL promises a compute function 8");
        MetalWrites(nine);

        string buffers = FiveBuffers();
        HlslWrites(buffers, "hlsl-5.0");
        GlslWrites(buffers, "glsl-4.30");
        MetalWrites(buffers);
        HlslRefuses(buffers, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the compute function uses 5 buffers of elements ('Fifth' is one too many)", "Vulkan promises a function 4 (maxPerStageDescriptorStorageBuffers)");
        GlslRefuses(buffers, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the compute function uses 5 buffers of elements ('Fifth' is one too many)", "Vulkan promises a function 4 (maxPerStageDescriptorStorageBuffers)");
        GlslRefuses(buffers, "glsl-es-3.20", ShaderApi.OpenGL, "the compute function uses more than 4 buffers of elements ('Fifth' is one too many)", "OpenGL ES promises a compute function 4");

        // A slot is one of those the API has.
        string slot = Changed("Compute-slot-4", ("public RWTexture2D<uint> Hits;", "[Slot(4)] public RWTexture2D<uint> Hits;"));
        GlslRefuses(slot, "glsl-es-3.10", ShaderApi.OpenGL, "'Hits' asks for slot 4", "OpenGL ES promises 4 image units, so the slots are 0 to 3");
        GlslWrites(slot, "glsl-4.30");
        HlslWrites(slot, "hlsl-5.0");
    }

    /// <summary>
    /// A compute function reads a texture it writes where every device of the API does: one
    /// number of 32 bits in Direct3D, OpenGL ES and Metal, and any format in OpenGL and Vulkan.
    /// </summary>
    [Fact]
    public void A_compute_function_reads_a_written_texture_where_every_device_does()
    {
        string read = Changed("Compute-four-read", ("Target[place] = color;", "Target[place] = Target[place] + color;"));
        HlslRefuses(read, "hlsl-5.0", ShaderApi.Direct3D, "a texel of the texture 'Target' is read, and the shader writes that texture", "Direct3D reads a texture that is written only where a texel is one number of 32 bits");
        GlslRefuses(read, "glsl-es-3.10", ShaderApi.OpenGL, "a texel of the texture 'Target' is read, and the shader writes that texture", "GLSL ES reads a texture that is written only where a texel is one number of 32 bits");
        MetalRefuses(read, MetalTestEnvironment.VersionName, "a texel of the texture 'Target' is read, and the shader writes that texture", "Metal reads a texture that is written on every device only where a texel is one number of 32 bits");
        GlslWrites(read, "glsl-4.30");
        GlslWrites(read, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        HlslWrites(read, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
    }

    /// <summary>Only a pixel function discards a pixel: GLSL and the Metal Shading Language have the statement in no other stage, and the emitters say so of a compute function.</summary>
    [Fact]
    public void A_compute_function_discards_nothing()
    {
        string discards = Changed("Compute-discards", ("Hits[place] = Hits[place] + 1u;", "Hits[place] = Hits[place] + 1u; Clip(color.X - 0.5f);"));
        GlslRefuses(discards, "glsl-4.30", ShaderApi.OpenGL, "a pixel is discarded (Discard, Clip) in what the compute function calls. Only a pixel function can discard.");
        MetalRefuses(discards, MetalTestEnvironment.VersionName, "a pixel is discarded (Discard, Clip) in what the compute function calls. Only a pixel function can discard.");
    }
}
