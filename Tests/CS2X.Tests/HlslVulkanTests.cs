using System.Globalization;
using System.Text.RegularExpressions;
using CS2X.Core.Tools;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The shaders of the HLSL target built for Vulkan (AGENTS.md, "HLSL target"): dxc writes each
/// stage as a SPIR-V module, and the metadata has the descriptor set and the binding of each
/// buffer, texture and sampler and the location of each value a stage reads and writes.
///
/// What the metadata says is compared with the SPIR-V modules themselves, which are read here
/// (<see cref="SpirvModule"/>), and each module is checked by spirv-val of the Vulkan SDK
/// where the machine has it. A machine without a dxc that writes SPIR-V (the one of the
/// Windows SDK does not) skips the tests that compile, with what is missing; the tests of the
/// metadata and of the refusals need no compiler.
/// </summary>
public sealed class HlslVulkanTests
{
    private const string Platform = HlslTestEnvironment.VulkanStandardName;
    private const ShaderApi Vulkan = ShaderApi.Vulkan;

    /// <summary>
    /// The project Long without its one call of Sign with a 64-bit integer: dxc 1.10, the one
    /// of the Vulkan SDK 1.4.370, writes SPIR-V for it that it then refuses itself
    /// (<see cref="Sign_of_a_64_bit_integer_is_what_dxc_does_not_write_as_SPIR_V"/>).
    /// </summary>
    private const string LongProject = "Long-without-Sign";

    /// <summary>The shader projects of the tests that are shaders of HLSL 6.0.</summary>
    public static IEnumerable<TheoryDataRow<string>> Projects()
    {
        // (Buffers reads buffers of elements, which every device of Vulkan lets every function do. BuffersWritten is none of them: Vulkan promises
        // no pixel function that it may write. Compute has compute functions, which write on every device. Geometry has geometry
        // functions, for the devices with the feature: it is built with the extension of the target for them, and so is Tessellation,
        // which has hull and domain functions.)
        foreach (string project in new[] { "Arrays", "Buffers", "Compute", "ComputeRun", "Features", "Geometry", "Interstage", "Language", "Layers", "Locals", LongProject, "NativeCode", "NativeMembers", "NativeNames", "Simple", "Tessellation", "Textured" })
        {
            yield return new TheoryDataRow<string>(project);
        }
    }

    static HlslVulkanTests()
    {
        HlslTestEnvironment.ChangedProject("Long", LongProject, line => line.Replace(" + Sign(a);", ";"));
    }

    private static string? Tool(string name)
    {
        string? dxc = HlslToolchain.FindDxc(Vulkan);
        if (dxc == null) return null;
        string file = Path.Combine(Path.GetDirectoryName(dxc)!, OperatingSystem.IsWindows() ? name + ".exe" : name);
        return File.Exists(file) ? file : null;
    }

    private static SpirvModule Module(ShaderBinary binary, ShaderStage stage)
    {
        Assert.True(binary.TryGetProgram(stage, out byte[] code), $"{binary.Metadata.Name} has no {stage} stage");
        return new SpirvModule(code);
    }

    /// <summary>The module of a stage, or null for a shader without that stage.</summary>
    private static SpirvModule? ModuleOrNull(ShaderBinary binary, ShaderStage stage)
    {
        return binary.TryGetProgram(stage, out byte[] code) ? new SpirvModule(code) : null;
    }

    [Theory]
    [MemberData(nameof(Projects))]
    public void Every_shader_is_compiled_to_SPIR_V(string project)
    {
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        HlslBuildResult built = HlslTestEnvironment.Build(project, Platform, Vulkan);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));

        HlslEmitResult emit = HlslTestEnvironment.Emit(project, Platform, Vulkan);
        Assert.Equal(Vulkan, emit.Api);
        Assert.NotEmpty(emit.Shaders);
        string? validator = Tool("spirv-val");
        foreach (HlslShaderOutput shader in emit.Shaders)
        {
            ShaderBinary binary = ShaderBinaryReader.Read(shader.BinaryFile);
            Assert.Equal(Vulkan, binary.Metadata.Api);
            Assert.Equal("hlsl", binary.Metadata.Language);
            Assert.Equal("6.0", binary.Metadata.LanguageVersion);
            Assert.Equal(binary.Metadata.Stages.Length, binary.Programs.Length);

            foreach (ShaderStageInfo stage in binary.Metadata.Stages)
            {
                // The program of a stage is a SPIR-V module with that one stage in it, under the name the metadata has.
                SpirvModule module = Module(binary, stage.Stage);
                (int model, string name) = Assert.Single(module.EntryPoints);
                Assert.Equal(SpirvModule.ExecutionModelOf(stage.Stage), model);
                Assert.Equal(stage.EntryPoint, name);

                // A compute function says the threads of a group in its module, and the metadata says the same.
                if (stage.Stage == ShaderStage.Compute) Assert.Equal((stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ), module.LocalSize);

                if (validator == null) continue;
                Assert.True(binary.TryGetProgram(stage.Stage, out byte[] code));
                string file = Path.Combine(Path.GetDirectoryName(shader.BinaryFile)!, shader.Name + (stage.Stage switch { ShaderStage.Vertex => ".vs", ShaderStage.Pixel => ".ps", ShaderStage.Geometry => ".gs", ShaderStage.Hull => ".hs", ShaderStage.Domain => ".ds", _ => ".cs" }) + ".spv");
                File.WriteAllBytes(file, code);
                ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.0", file }, null, null, TimeSpan.FromMinutes(1));
                Assert.True(valid.Success, $"{shader.Name}, {stage.Profile}: spirv-val says\n{valid.Output}");
            }
        }
    }

    [Theory]
    [MemberData(nameof(Projects))]
    public void The_sets_and_bindings_of_the_metadata_are_those_of_the_SPIR_V(string project)
    {
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        foreach (HlslShaderOutput shader in HlslTestEnvironment.Emit(project, Platform, Vulkan).Shaders)
        {
            ShaderBinary binary = HlslTestEnvironment.Binary(project, shader.Name, Platform, Vulkan);
            ShaderMetadata metadata = binary.Metadata;

            // What the metadata says of everything the shader binds, by the name the SPIR-V has for it.
            var described = new Dictionary<string, (int Set, int Binding, ShaderStages Stages)>(StringComparer.Ordinal);
            if (metadata.Constants.Length > 0)
            {
                ShaderStages stages = metadata.Constants.Aggregate(ShaderStages.None, (all, constant) => all | constant.Stages);
                described.Add("$Globals", (metadata.ConstantsSet, metadata.ConstantsBinding, stages));
            }
            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers) described.Add(buffer.Name, (buffer.Set, buffer.Binding, buffer.Stages));
            foreach (ShaderTextureInfo texture in metadata.Textures) described.Add(texture.Name, (texture.Set, texture.Binding, texture.Stages));
            foreach (ShaderSamplerInfo sampler in metadata.Samplers) described.Add(sampler.Name, (sampler.Set, sampler.Binding, sampler.Stages));
            foreach (ShaderBufferInfo buffer in metadata.Buffers) described.Add(buffer.Name, (buffer.Set, buffer.Binding, buffer.Stages));

            // Vulkan has one number for one thing: no two share a binding of a set, and each has one.
            Assert.All(described, each => Assert.True(each.Value.Set >= 0 && each.Value.Binding >= 0, $"{shader.Name}: '{each.Key}' has no binding"));
            Assert.Equal(described.Count, described.Values.Select(each => (each.Set, each.Binding)).Distinct().Count());

            var found = new HashSet<string>(StringComparer.Ordinal);
            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                ShaderStages flag = (ShaderStages)(1u << (int)stage.Stage);
                foreach ((string name, (int set, int binding)) in Module(binary, stage.Stage).Bindings())
                {
                    Assert.True(described.TryGetValue(name, out var expected), $"{shader.Name}, {stage.Profile}: the SPIR-V binds '{name}', which the metadata does not have");
                    Assert.True((set, binding) == (expected.Set, expected.Binding),
                        $"{shader.Name}, {stage.Profile}: '{name}' is at set {set} binding {binding} in the SPIR-V, and at set {expected.Set} binding {expected.Binding} in the metadata");
                    found.Add(name);
                }

                // What the metadata says a stage uses, the module of the stage binds.
                foreach (string name in described.Where(each => (each.Value.Stages & flag) != 0).Select(each => each.Key))
                {
                    Assert.True(Module(binary, stage.Stage).Bindings().ContainsKey(name), $"{shader.Name}, {stage.Profile}: the metadata says the stage uses '{name}', and its SPIR-V does not bind it");
                }
            }
        }
    }

    private static readonly Regex Variable = new(@"^(?:in|out)\.var\.(?<name>.*?)(?<index>\d*)$", RegexOptions.Compiled);

    /// <summary>The locations of a module by semantic: "in.var.TEXCOORD1" at 2 is ("TEXCOORD", 1) at 2.</summary>
    private static Dictionary<(string Semantic, int Index), int> BySemantic(Dictionary<string, int> located)
    {
        var result = new Dictionary<(string, int), int>();
        foreach ((string name, int location) in located)
        {
            Match match = Variable.Match(name);
            Assert.True(match.Success, name);
            string index = match.Groups["index"].Value;
            result.Add((match.Groups["name"].Value.ToUpperInvariant(), index.Length > 0 ? int.Parse(index, CultureInfo.InvariantCulture) : 0), location);
        }
        return result;
    }

    private static Dictionary<(string Semantic, int Index), int> BySemantic(ShaderElement[] elements)
    {
        return elements.Where(element => element.Location >= 0).ToDictionary(element => (element.Semantic.ToUpperInvariant(), element.SemanticIndex), element => element.Location);
    }

    private static string Text(Dictionary<(string Semantic, int Index), int> located)
    {
        return string.Join(", ", located.OrderBy(each => each.Value).ThenBy(each => each.Key.Semantic, StringComparer.Ordinal).Select(each => $"{each.Key.Semantic}{each.Key.Index} at {each.Value}"));
    }

    [Theory]
    [MemberData(nameof(Projects))]
    public void The_locations_of_the_metadata_are_those_of_the_SPIR_V(string project)
    {
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        foreach (HlslShaderOutput shader in HlslTestEnvironment.Emit(project, Platform, Vulkan).Shaders)
        {
            ShaderBinary binary = HlslTestEnvironment.Binary(project, shader.Name, Platform, Vulkan);
            ShaderMetadata metadata = binary.Metadata;
            SpirvModule? vertex = ModuleOrNull(binary, ShaderStage.Vertex);
            SpirvModule? pixel = ModuleOrNull(binary, ShaderStage.Pixel);

            // A compute function reads and writes nothing by a location.
            if (metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo _))
            {
                Assert.True(vertex == null && pixel == null);
                Assert.Empty(metadata.VertexInputs.Concat(metadata.VertexOutputs).Concat(metadata.PixelOutputs));
                continue;
            }
            Assert.True(vertex != null || pixel != null);

            if (vertex != null)
            {
                // dxc leaves out what the vertex function does not read, so what it reads is compared.
                Dictionary<(string Semantic, int Index), int> described = BySemantic(metadata.VertexInputs);
                foreach (((string semantic, int index), int location) in BySemantic(vertex.Inputs()))
                {
                    Assert.True(described.TryGetValue((semantic, index), out int expected) && expected == location, $"{shader.Name}: the vertex function reads {semantic}{index} at location {location}; the metadata has {Text(described)}");
                }
                Assert.Equal(Text(BySemantic(metadata.VertexOutputs)), Text(BySemantic(vertex.Outputs())));
            }
            if (pixel != null) Assert.Equal(Text(BySemantic(metadata.PixelOutputs)), Text(BySemantic(pixel.Outputs())));

            // The pixel function reads each value where the vertex function wrote it: Vulkan hands it over by the location.
            // dxc leaves out what the pixel function does not read.
            Dictionary<(string Semantic, int Index), int> written = BySemantic(metadata.VertexOutputs);
            string writer = "vertex function";
            foreach ((ShaderStage between, string words) in new[] { (ShaderStage.Hull, "hull function"), (ShaderStage.Domain, "domain function"), (ShaderStage.Geometry, "geometry function") })
            {
                if (ModuleOrNull(binary, between) is not { } module) continue;

                // A stage between the two reads what the stage before it wrote, each value where that is, and the next one
                // reads what it writes: a hull function the control points and what is one for the patch, a domain function
                // its vertex, a geometry function what it appends.
                foreach (((string semantic, int index), int location) in BySemantic(module.Inputs()))
                {
                    Assert.True(written.TryGetValue((semantic, index), out int expected), $"{shader.Name}: the {words} reads {semantic}{index}, which the {writer} does not write");
                    Assert.True(location == expected, $"{shader.Name}: the {words} reads {semantic}{index} at location {location}, and the {writer} writes it at {expected}");
                }
                written = BySemantic(module.Outputs());
                Assert.Equal(written.Count, written.Values.Distinct().Count());
                writer = words;
            }
            foreach (((string semantic, int index), int location) in BySemantic(pixel?.Inputs() ?? new Dictionary<string, int>()))
            {
                Assert.True(written.TryGetValue((semantic, index), out int expected), $"{shader.Name}: the pixel function reads {semantic}{index}, which the {writer} does not write");
                Assert.True(location == expected, $"{shader.Name}: the pixel function reads {semantic}{index} at location {location}, and the {writer} writes it at {expected}");
            }

            // A value Vulkan keeps itself has no location; every other has one, and no two of a stage share one.
            foreach (ShaderElement[] elements in new[] { metadata.VertexInputs, metadata.VertexOutputs, metadata.PixelOutputs })
            {
                Assert.All(elements, element => Assert.Equal(element.Semantic.StartsWith("SV_", StringComparison.Ordinal) && element.Semantic != "SV_Target", element.Location < 0));
                Assert.Equal(elements.Count(element => element.Location >= 0), elements.Where(element => element.Location >= 0).Select(element => element.Location).Distinct().Count());
            }
        }
    }

    [Theory]
    [MemberData(nameof(Projects))]
    public void The_constants_are_where_the_SPIR_V_has_them(string project)
    {
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        foreach (HlslShaderOutput shader in HlslTestEnvironment.Emit(project, Platform, Vulkan).Shaders)
        {
            ShaderBinary binary = HlslTestEnvironment.Binary(project, shader.Name, Platform, Vulkan);
            ShaderMetadata metadata = binary.Metadata;
            var compared = new HashSet<string>(StringComparer.Ordinal);
            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                SpirvModule module = Module(binary, stage.Stage);
                foreach (string bound in module.Bindings().Keys)
                {
                    ShaderConstant[] constants;
                    Dictionary<string, int> members;
                    if (bound == "$Globals")
                    {
                        constants = metadata.Constants;
                        members = module.Members(bound);
                    }
                    else
                    {
                        int at = metadata.FindConstantBuffer(bound);
                        if (at < 0)
                        {
                            // A buffer of elements: every value of an element is where the SPIR-V has it, and the next element as far away.
                            int elements = metadata.FindBuffer(bound);
                            if (elements < 0) continue; // a texture or a sampler
                            ShaderBufferInfo buffer = metadata.Buffers[elements];
                            Dictionary<string, int>? inElement = module.Elements(bound, out int stride);
                            Assert.True(inElement != null, $"{shader.Name}, {stage.Profile}: '{bound}' is no array of elements in the SPIR-V");
                            Assert.True(stride == buffer.Stride, $"{shader.Name}, {stage.Profile}, {bound}: the elements are {stride} bytes apart in the SPIR-V and {buffer.Stride} in the metadata");
                            string fields = string.Join("\n", buffer.Fields.OrderBy(field => field.Offset).ThenBy(field => field.Name, StringComparer.Ordinal).Select(field => $"{field.Name} at {field.Offset}"));
                            string listed = string.Join("\n", inElement!.OrderBy(member => member.Value).ThenBy(member => member.Key, StringComparer.Ordinal).Select(member => $"{member.Key} at {member.Value}"));
                            Assert.True(fields == listed, $"{shader.Name}, {stage.Profile}, {bound}: the metadata has\n{fields}\nand the SPIR-V has\n{listed}");
                            compared.Add(bound);
                            continue;
                        }
                        members = module.Members(bound);

                        // A buffer holds its struct under its own name: "Scene.Sun.Power" is "Sun.Power" of the buffer Scene.
                        constants = metadata.ConstantBuffers[at].Constants;
                        Assert.All(members.Keys, name => Assert.StartsWith(bound + ".", name));
                        members = members.ToDictionary(each => each.Key.Substring(bound.Length + 1), each => each.Value);
                    }

                    // Every constant of the metadata is a member of the SPIR-V at the same place, and there is no other member.
                    string expected = string.Join("\n", constants.OrderBy(constant => constant.Offset).ThenBy(constant => constant.Name, StringComparer.Ordinal).Select(constant => $"{constant.Name} at {constant.Offset}"));
                    string actual = string.Join("\n", members.OrderBy(member => member.Value).ThenBy(member => member.Key, StringComparer.Ordinal).Select(member => $"{member.Key} at {member.Value}"));
                    Assert.True(expected == actual, $"{shader.Name}, {stage.Profile}, {bound}: the metadata has\n{expected}\nand the SPIR-V has\n{actual}");
                    compared.Add(bound);
                }
            }

            // Together the stages have every buffer of the shader.
            if (metadata.Constants.Any(constant => constant.Stages != ShaderStages.None)) Assert.Contains("$Globals", compared);
            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers.Where(buffer => buffer.Stages != ShaderStages.None)) Assert.Contains(buffer.Name, compared);
            foreach (ShaderBufferInfo buffer in metadata.Buffers.Where(buffer => buffer.Stages != ShaderStages.None)) Assert.Contains(buffer.Name, compared);
        }
    }

    [Fact]
    public void The_bindings_count_up_from_0_in_one_set()
    {
        // The loose constants first, then the buffers, the textures and the samplers, each kind by its slot.
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Features", "Features", Platform, Vulkan);
        Assert.Equal((0, 0), (metadata.ConstantsSet, metadata.ConstantsBinding));
        ShaderConstantBuffer scene = Assert.Single(metadata.ConstantBuffers);
        Assert.Equal((2, 0, 1), (scene.Slot, scene.Set, scene.Binding));
        Assert.Equal(new[] { ("Sky", 0, 0, 2), ("Albedo", 3, 0, 3) }, metadata.Textures.OrderBy(texture => texture.Binding).Select(texture => (texture.Name, texture.Slot, texture.Set, texture.Binding)));
        ShaderSamplerInfo linear = Assert.Single(metadata.Samplers);
        Assert.Equal((2, 0, 4), (linear.Slot, linear.Set, linear.Binding));

        // A shader without loose constants starts with its first buffer, or with its first texture.
        ShaderMetadata layers = HlslTestEnvironment.Metadata("Layers", "Layers", Platform, Vulkan);
        int next = 0;
        if (layers.Constants.Length > 0) Assert.Equal(next++, layers.ConstantsBinding);
        else Assert.Equal((-1, -1), (layers.ConstantsSet, layers.ConstantsBinding));
        foreach (ShaderConstantBuffer buffer in layers.ConstantBuffers.OrderBy(buffer => buffer.Slot)) Assert.Equal(next++, buffer.Binding);
        foreach (ShaderTextureInfo texture in layers.Textures.OrderBy(texture => texture.Slot)) Assert.Equal(next++, texture.Binding);
        foreach (ShaderSamplerInfo sampler in layers.Samplers.OrderBy(sampler => sampler.Slot)) Assert.Equal(next++, sampler.Binding);
    }

    [Fact]
    public void The_locations_count_the_rows_of_a_matrix()
    {
        // What the vertex function of Simple reads: three values, one location each.
        ShaderMetadata simple = HlslTestEnvironment.Metadata("Simple", "Simple", Platform, Vulkan);
        Assert.Equal(new[] { 0, 1, 2 }, simple.VertexInputs.Select(element => element.Location));

        // The position is a value of Vulkan itself, and the color the pixel function returns is at location 0.
        Assert.Equal(new[] { -1, 0, 1 }, simple.VertexOutputs.Select(element => element.Location));
        Assert.Equal(0, Assert.Single(simple.PixelOutputs).Location);

        // SV_Target1 is at location 1, wherever its field is in the struct.
        ShaderMetadata features = HlslTestEnvironment.Metadata("Features", "Features", Platform, Vulkan);
        Assert.All(features.PixelOutputs, element => Assert.Equal(element.SemanticIndex, element.Location));
    }

    [Theory]
    [MemberData(nameof(Projects))]
    public void The_HLSL_is_the_one_written_for_Direct3D(string project)
    {
        // One source for both: the registers are in it, and dxc is told the binding of each register.
        foreach (HlslShaderOutput shader in HlslTestEnvironment.Emit(project, Platform, Vulkan).Shaders)
        {
            // The one thing a Vulkan build adds is the format of a texture that is written, where the type of its texels does not
            // say it: an attribute in front of the texture, which Direct3D has no use for.
            string forVulkan = System.Text.RegularExpressions.Regex.Replace(HlslTestEnvironment.Source(project, shader.Name, Platform, Vulkan), @"\[\[vk::image_format\(""[a-z0-9]+""\)\]\] ", "");
            Assert.Equal(HlslTestEnvironment.Source(project, shader.Name, Platform), forVulkan);

            // For Direct3D the metadata has no set, no binding and no location.
            ShaderMetadata direct3D = HlslTestEnvironment.Metadata(project, shader.Name, Platform);
            Assert.Equal(ShaderApi.Direct3D, direct3D.Api);
            Assert.Equal((-1, -1), (direct3D.ConstantsSet, direct3D.ConstantsBinding));
            Assert.All(direct3D.ConstantBuffers, buffer => Assert.Equal((-1, -1), (buffer.Set, buffer.Binding)));
            Assert.All(direct3D.Textures, texture => Assert.Equal((-1, -1), (texture.Set, texture.Binding)));
            Assert.All(direct3D.Samplers, sampler => Assert.Equal((-1, -1), (sampler.Set, sampler.Binding)));
            Assert.All(direct3D.VertexInputs.Concat(direct3D.VertexOutputs).Concat(direct3D.PixelOutputs), element => Assert.Equal(-1, element.Location));
        }
    }

    [Theory]
    [InlineData("Features", "Features")]
    [InlineData("Textured", "Textured")]
    public void The_metadata_says_what_the_shader_exposes_to_Vulkan(string project, string shader)
    {
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), $"{shader}.{Platform}.vulkan.metadata.txt")));
        Assert.Equal(expected, ShaderText.Describe(HlslTestEnvironment.Metadata(project, shader, Platform, Vulkan)));
    }

    [Fact]
    public void Numbers_of_64_bits_ask_Vulkan_for_them()
    {
        // A device of Vulkan has doubles and 64-bit integers only where it says so (shaderFloat64, shaderInt64): the module names what it needs.
        ShaderBinary longs = HlslTestEnvironment.Binary(LongProject, "Long", Platform, Vulkan);
        Assert.Contains(SpirvModule.CapabilityInt64, Module(longs, ShaderStage.Pixel).Capabilities);

        ShaderBinary simple = HlslTestEnvironment.Binary("Simple", "Simple", Platform, Vulkan);
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            Assert.DoesNotContain(SpirvModule.CapabilityInt64, Module(simple, stage).Capabilities);
            Assert.DoesNotContain(SpirvModule.CapabilityFloat64, Module(simple, stage).Capabilities);
        }
    }

    [Fact]
    public void A_debug_build_is_SPIR_V_as_well()
    {
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Features-" + Platform + "-vulkan-debug");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(Platform), Api = Vulkan, Debug = true };
        HlslCompileResult compiled = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Features"), output, options);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        HlslBuildResult built = HlslBuilder.Build(compiled.Emit!, options);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));

        // The same bindings and locations, and more bytes: the names and lines of the source are in the module.
        ShaderBinary debug = ShaderBinaryReader.Read(Assert.Single(compiled.Emit!.Shaders, shader => shader.Name == "Features").BinaryFile);
        ShaderBinary release = HlslTestEnvironment.Binary("Features", "Features", Platform, Vulkan);
        Assert.Equal(ShaderText.Describe(release.Metadata), ShaderText.Describe(debug.Metadata));
        string? validator = Tool("spirv-val");
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            // Without optimization a stage keeps what it does not use: every binding of the release build is there, with the same numbers.
            Dictionary<string, (int Set, int Binding)> kept = Module(debug, stage).Bindings();
            Assert.All(Module(release, stage).Bindings(), each => Assert.Equal(each.Value, kept[each.Key]));
            Assert.Equal(kept.Count, kept.Values.Distinct().Count());
            Assert.True(debug.TryGetProgram(stage, out byte[] with) && release.TryGetProgram(stage, out byte[] without) && with.Length > without.Length);

            if (validator == null) continue;
            string file = Path.Combine(output, "Features." + stage + ".spv");
            File.WriteAllBytes(file, with);
            ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.0", file }, null, null, TimeSpan.FromMinutes(1));
            Assert.True(valid.Success, valid.Output);
        }
    }

    [Fact]
    public void Sign_of_a_64_bit_integer_is_what_dxc_does_not_write_as_SPIR_V()
    {
        // SPEC.md, "Shaders for Vulkan". When a dxc compiles it, this test fails: the note there and the changed project go then.
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        HlslBuildResult built = HlslTestEnvironment.Build("Long", Platform, Vulkan);
        Assert.False(built.Success);
        Assert.Contains(built.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == HlslCompiler.BuildErrorId
            && diagnostic.Message.Contains("did not compile the pixel function 'Pixel' of shader 'Long'", StringComparison.Ordinal)
            && diagnostic.Message.Contains("SSign", StringComparison.Ordinal));

        // Direct3D has it.
        HlslTestEnvironment.SkipWithoutCompiler(Platform);
        Assert.True(HlslTestEnvironment.Build("Long", Platform).Success);
    }

    [Fact]
    public void A_pixel_function_that_reads_the_values_in_another_order_is_refused_for_Vulkan()
    {
        // Direct3D finds each value by its semantic.
        Assert.True(HlslTestEnvironment.Transpile("InterstageMixed", Platform).Success);

        HlslCompileResult vulkan = HlslTestEnvironment.Transpile("InterstageMixed", Platform, Vulkan);
        Assert.False(vulkan.Success);
        Assert.Contains(vulkan.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == HlslCompiler.EmitErrorId
            && diagnostic.Message.Contains("Shader 'InterstageMixed.Mixed': for Vulkan the pixel function reads 'Color' (COLOR0) as float4 at location 0, and the vertex function returns it as float4 at location 1", StringComparison.Ordinal)
            && diagnostic.Message.Contains("Use one struct for both functions, or two with the same fields in the same order.", StringComparison.Ordinal));

        // Two structs with each value in the same place are taken: the project Interstage, which every test here builds.
        ShaderMetadata fewer = HlslTestEnvironment.Metadata("Interstage", "Fewer", Platform, Vulkan);
        Assert.Equal(new[] { -1, 0, 1, 2 }, fewer.VertexOutputs.Select(element => element.Location));
    }

    [Fact]
    public void What_cannot_be_compiled_for_Vulkan_is_refused_with_what_can()
    {
        // Only dxc writes SPIR-V, and it compiles HLSL 6.0.
        HlslCompileResult older = HlslTestEnvironment.Transpile("Simple", "hlsl-5.0", Vulkan);
        Assert.False(older.Success);
        Assert.Contains(older.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == HlslCompiler.PlatformErrorId
            && diagnostic.Message.Contains("HLSL 5.0 is not compiled for Vulkan", StringComparison.Ordinal) && diagnostic.Message.Contains("Give --compiler dxc and --arch hlsl-6.0.", StringComparison.Ordinal));

        var version = new HlslVersion(HlslTestEnvironment.Find(Platform));
        Assert.Null(HlslToolchain.CannotCompile(version, HlslCompilerChoice.Auto, Vulkan));
        Assert.Null(HlslToolchain.CannotCompile(version, HlslCompilerChoice.Dxc, Vulkan));
        Assert.Contains("fxc does not compile for Vulkan", HlslToolchain.CannotCompile(version, HlslCompilerChoice.Fxc, Vulkan));

        // HLSL is not the language of OpenGL.
        Assert.Contains("HLSL is not compiled for OpenGL", HlslToolchain.CannotCompile(version, HlslCompilerChoice.Auto, ShaderApi.OpenGL));
        Assert.False(HlslTestEnvironment.Transpile("Simple", Platform, ShaderApi.OpenGL).Success);
    }

    [Fact]
    public void A_dxc_without_SPIR_V_is_named_with_what_to_install()
    {
        // What the dxc of the Windows SDK says when it is asked for SPIR-V.
        string? message = HlslToolchain.CannotWriteSpirv(@"C:\Kits\dxc.exe", "dxc failed : SPIR-V CodeGen not available. Please recompile with -DENABLE_SPIRV_CODEGEN=ON.");
        Assert.NotNull(message);
        Assert.Contains(@"C:\Kits\dxc.exe", message);
        Assert.Contains("was built without SPIR-V", message);
        Assert.Contains(HlslToolchain.VulkanSdkVariable, message);
        Assert.Contains(HlslToolchain.DxcVariable, message);

        // Anything else a compiler says is an error of the shader.
        Assert.Null(HlslToolchain.CannotWriteSpirv(@"C:\Kits\dxc.exe", "Simple.hlsl(3,5): error: use of undeclared identifier 'x'"));

        // The message for a machine with no dxc for Vulkan names the Vulkan SDK, and not the Windows SDK as the place to get one.
        string missing = HlslToolchain.MissingMessage("ps_6_0", HlslCompilerChoice.Auto, Vulkan);
        Assert.Contains("Install the Vulkan SDK", missing);
    }

    [Fact]
    public void The_options_of_dxc_name_every_binding()
    {
        HlslShaderOutput shader = HlslTestEnvironment.Shader("Features", "Features", Platform, Vulkan);
        var build = new HlslStageBuild(shader.SourceFile, "ps_6_0", "Pixel", Path.ChangeExtension(shader.SourceFile, ".ps.spv")) { Vulkan = HlslVulkanBindings.Of(shader.Metadata) };
        string arguments = string.Join(" ", HlslToolchain.Arguments("dxc", build));
        Assert.Contains("-T ps_6_0 -E Pixel -spirv -fvk-use-gl-layout -fvk-bind-globals 0 0 -fvk-bind-register b2 0 1 0 -fvk-bind-register t3 0 3 0 -fvk-bind-register t0 0 2 0 -fvk-bind-register s2 0 4 0 -Fo ", arguments);

        // Direct3D gets none of them.
        var direct3D = new HlslStageBuild(shader.SourceFile, "ps_6_0", "Pixel", Path.ChangeExtension(shader.SourceFile, ".ps.dxil"));
        Assert.DoesNotContain("-spirv", HlslToolchain.Arguments("dxc", direct3D));
        Assert.DoesNotContain("-fvk-bind-register", HlslToolchain.Arguments("dxc", direct3D));
    }

    [Fact]
    public void The_command_line_builds_a_shader_for_Vulkan_with_dxc()
    {
        HlslTestEnvironment.SkipWithoutCompiler(Platform, Vulkan);
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-vulkan");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Textured"), "-o", output, "--compiler", "dxc", "--arch", "hlsl-6.0", "--target", "vulkan-1.0");
        Assert.True(built.ExitCode == 0, built.Output + built.Error);

        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Textured.shader"));
        Assert.Equal((ShaderApi.Vulkan, 1, 0), (shader.Metadata.Api, shader.Metadata.ApiMajor, shader.Metadata.ApiMinor));
        Assert.All(shader.Metadata.Textures, texture => Assert.Equal(0, texture.Set));
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            Assert.True(shader.TryGetProgram(stage, out byte[] code));
            Assert.Equal(0x07230203u, BitConverter.ToUInt32(code, 0)); // a SPIR-V module
            Assert.Equal(0x00010000u, BitConverter.ToUInt32(code, 4)); // of SPIR-V 1.0, the one of Vulkan 1.0
        }

        // The version of Vulkan is what dxc writes the SPIR-V for: its version is the word behind the first of a module.
        foreach ((string api, int minor, uint spirv) in new[] { ("vulkan-1.1", 1, 0x00010300u), ("vulkan-1.2", 2, 0x00010500u), ("vulkan-1.3", 3, 0x00010600u) })
        {
            string versioned = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-" + api);
            if (Directory.Exists(versioned)) Directory.Delete(versioned, recursive: true);
            built = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Textured"), "-o", versioned, "--compiler", "dxc", "--target", api, "-q");
            Assert.True(built.ExitCode == 0, built.Output + built.Error);
            shader = ShaderBinaryReader.Read(Path.Combine(versioned, "Textured.shader"));
            Assert.Equal((ShaderApi.Vulkan, 1, minor, "6.0"), (shader.Metadata.Api, shader.Metadata.ApiMajor, shader.Metadata.ApiMinor, shader.Metadata.LanguageVersion));
            foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
            {
                Assert.True(shader.TryGetProgram(stage, out byte[] code));
                Assert.Equal(spirv, BitConverter.ToUInt32(code, 4));
            }
        }

        // dxc writes SPIR-V for Vulkan up to 1.3. A shader for Vulkan 1.4 is refused and nothing is written: it is not built as one for 1.3.
        string refused = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-vulkan-1.4");
        if (Directory.Exists(refused)) Directory.Delete(refused, recursive: true);
        built = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Textured"), "-o", refused, "--compiler", "dxc", "--target", "vulkan-1.4", "-q");
        Assert.Equal(2, built.ExitCode);
        Assert.StartsWith("cs2x: graphics API 'vulkan-1.4' (--target), which is Vulkan 1.4, is not one the target hlsl can be built for: dxc, which compiles HLSL for Vulkan, writes SPIR-V for no Vulkan after 1.3", built.Error);
        Assert.False(Directory.Exists(refused));

        // Without the option the same command line is a shader for Direct3D.
        string direct = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-vulkan-not");
        if (Directory.Exists(direct)) Directory.Delete(direct, recursive: true);
        TestEnvironment.CommandLineResult plain = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Textured"), "-o", direct, "--compiler", "dxc", "--arch", "hlsl-6.0");
        Assert.True(plain.ExitCode == 0, plain.Output + plain.Error);
        ShaderMetadata direct3D = ShaderBinaryReader.Read(Path.Combine(direct, "Textured.shader")).Metadata;
        Assert.Equal((ShaderApi.Direct3D, 12, 0), (direct3D.Api, direct3D.ApiMajor, direct3D.ApiMinor));
    }

    [Theory]
    [InlineData("dxc", "hlsl-5.1", "cs2x: option '--arch hlsl-5.1' does not go with '--target vulkan-1.0': Vulkan 1.0 takes hlsl-6.0, hlsl-6.1, hlsl-6.2, hlsl-6.3, hlsl-6.4, hlsl-6.5, hlsl-6.6, hlsl-6.7, hlsl-6.8 and hlsl-6.9. hlsl-5.1 is for d3d-12.")]
    [InlineData("fxc", "hlsl-3.0", "cs2x: option '--arch hlsl-3.0' does not go with '--target vulkan-1.0': Vulkan 1.0 takes hlsl-6.0, hlsl-6.1, hlsl-6.2, hlsl-6.3, hlsl-6.4, hlsl-6.5, hlsl-6.6, hlsl-6.7, hlsl-6.8 and hlsl-6.9. hlsl-3.0 is for d3d-9.")]
    [InlineData("fxc", "hlsl", "cs2x: fxc does not compile for Vulkan: dxc does, which writes a shader of HLSL 6.0 or later as SPIR-V. Give --compiler dxc and --arch hlsl-6.0.")]
    [InlineData("fxc", "hlsl-6.0", "cs2x: fxc does not compile for Vulkan: dxc does, which writes a shader of HLSL 6.0 or later as SPIR-V. Give --compiler dxc and --arch hlsl-6.0.")]
    public void The_command_line_refuses_for_Vulkan_what_dxc_does_not_compile(string compiler, string architecture, string message)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-vulkan-refused-" + compiler + "-" + architecture);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output, "--compiler", compiler, "--arch", architecture, "--target", "vulkan-1.0");
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(message + "\n", refused.Error);
        Assert.False(Directory.Exists(output));
    }
}
