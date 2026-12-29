using System.Globalization;
using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Tools;
using CS2X.Emitter.GLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The shaders of the GLSL target built for Vulkan (AGENTS.md, "GLSL target"): the GLSL says
/// where everything is bound and where each value of a stage is, glslc of the Vulkan SDK
/// compiles each stage to a SPIR-V module, and the metadata has the same numbers.
///
/// What the metadata says is compared with SPIR-V modules, which are read here
/// (<see cref="SpirvModule"/>), and each module of a build is checked by spirv-val where the
/// machine has it. A build optimizes, and an optimized module has no names left, so the
/// comparisons compile the same GLSL once more with names. A machine without glslc skips the
/// tests that compile, with what is missing; the tests of the metadata and of the refusals
/// need no compiler.
/// </summary>
public sealed class GlslVulkanTests
{
    private const ShaderApi Vulkan = ShaderApi.Vulkan;
    private const string Version = GlslTestEnvironment.VulkanVersionName;

    /// <summary>Every shader project of the tests with every version that is compiled for Vulkan.</summary>
    public static IEnumerable<TheoryDataRow<string, string>> EveryProjectAndVersion()
    {
        foreach (GlslVersion version in GlslVersion.All.Where(version => version.IsForVulkan))
        {
            foreach (string project in GlslTestEnvironment.Projects(version, Vulkan)) yield return new TheoryDataRow<string, string>(project, version.Name);
        }
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<SpirvModule>> Named = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The module of one stage of a shader, compiled with its names.</summary>
    private static SpirvModule Module(GlslShaderOutput shader, ShaderStage stage)
    {
        GlslStageSource source = Assert.Single(shader.Sources, each => each.Stage == stage);
        return Named.GetOrAdd(source.File, _ => new Lazy<SpirvModule>(() =>
        {
            string glslc = GlslToolchain.FindGlslc()!;
            string file = source.File + ".named.spv";
            ProcessResult compiled = GlslToolchain.Compile(glslc, stage, source.File, file, debug: true);
            Assert.True(compiled.Success, compiled.CommandLine + "\n" + compiled.Output);
            return new SpirvModule(File.ReadAllBytes(file));
        })).Value;
    }

    private static SpirvModule? ModuleOrNull(GlslShaderOutput shader, ShaderStage stage)
    {
        return shader.Sources.Any(each => each.Stage == stage) ? Module(shader, stage) : null;
    }

    [Fact]
    public void The_versions_for_Vulkan_are_those_that_say_where_something_is_bound()
    {
        Assert.Equal(new[] { "glsl-4.20", "glsl-4.30", "glsl-4.40", "glsl-4.50", "glsl-4.60", "glsl-es-3.10", "glsl-es-3.20" }, GlslTestEnvironment.VulkanVersions());
        Assert.Equal("glsl-4.50", new GlslEmitterOptions { Api = Vulkan }.VersionOrDefault.Name);
        Assert.Equal("glsl-3.30", new GlslEmitterOptions().VersionOrDefault.Name);
    }

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void Every_shader_is_compiled_to_SPIR_V(string project, string version)
    {
        GlslTestEnvironment.SkipWithoutGlslc();
        GlslBuildResult built = GlslTestEnvironment.Build(project, version, Vulkan);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Empty(built.Diagnostics);

        GlslVersion language = GlslTestEnvironment.Find(version);
        GlslEmitResult emit = GlslTestEnvironment.Emit(project, version, Vulkan);
        Assert.Equal(Vulkan, emit.Api);
        Assert.NotEmpty(emit.Shaders);
        string? validator = GlslTestEnvironment.SdkTool("spirv-val");
        foreach (GlslShaderOutput shader in emit.Shaders)
        {
            ShaderBinary binary = ShaderBinaryReader.Read(shader.BinaryFile);
            Assert.Equal(Vulkan, binary.Metadata.Api);
            Assert.Equal(language.Language, binary.Metadata.Language);
            Assert.Equal(language.Text, binary.Metadata.LanguageVersion);
            Assert.Equal(binary.Metadata.Stages.Length, binary.Programs.Length);

            foreach (ShaderStageInfo stage in binary.Metadata.Stages)
            {
                // The program of a stage is a SPIR-V module with that one stage in it, under the name the metadata has.
                Assert.True(binary.TryGetProgram(stage.Stage, out byte[] code), $"{shader.Name} has no {stage.Stage} stage");
                var module = new SpirvModule(code);
                (int model, string name) = Assert.Single(module.EntryPoints);
                Assert.Equal(SpirvModule.ExecutionModelOf(stage.Stage), model);

                // A compute function says the threads of a group in its module, and the metadata says the same.
                if (stage.Stage == ShaderStage.Compute) Assert.Equal((stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ), module.LocalSize);
                Assert.Equal("main", stage.EntryPoint);
                Assert.Equal(stage.EntryPoint, name);

                if (validator == null) continue;
                string file = Path.Combine(Path.GetDirectoryName(shader.BinaryFile)!, shader.Name + GlslEmitter.StageExtension(stage.Stage) + ".spv");
                File.WriteAllBytes(file, code);
                ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.0", file }, null, null, TimeSpan.FromMinutes(1));
                Assert.True(valid.Success, $"{shader.Name}, {stage.Stage}, {version}: spirv-val says\n{valid.Output}");
            }
        }
    }

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_sets_and_bindings_of_the_metadata_are_those_of_the_SPIR_V(string project, string version)
    {
        GlslTestEnvironment.SkipWithoutGlslc();
        foreach (GlslShaderOutput shader in GlslTestEnvironment.Emit(project, version, Vulkan).Shaders)
        {
            ShaderMetadata metadata = GlslTestEnvironment.Metadata(project, shader.Name, version, Vulkan);

            // What the metadata says of everything the shader binds, by the name the GLSL has for it.
            var described = new Dictionary<string, (int Set, int Binding, ShaderStages Stages)>(StringComparer.Ordinal);
            if (metadata.Constants.Length > 0)
            {
                ShaderStages stages = metadata.Constants.Aggregate(ShaderStages.None, (all, constant) => all | constant.Stages);
                described.Add(GlslShaderWriterNames.GlobalsBlock, (metadata.ConstantsSet, metadata.ConstantsBinding, stages));
            }
            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers) described.Add(buffer.Name, (buffer.Set, buffer.Binding, buffer.Stages));
            foreach (ShaderTextureInfo texture in metadata.Textures) described.Add(texture.Name, (texture.Set, texture.Binding, texture.Stages));
            foreach (ShaderSamplerInfo sampler in metadata.Samplers) described.Add(sampler.Name, (sampler.Set, sampler.Binding, sampler.Stages));
            foreach (ShaderBufferInfo buffer in metadata.Buffers) described.Add(buffer.Name, (buffer.Set, buffer.Binding, buffer.Stages));

            // Vulkan has one number for one thing: no two share a binding of a set, and each has one.
            Assert.All(described, each => Assert.True(each.Value.Set >= 0 && each.Value.Binding >= 0, $"{shader.Name}: '{each.Key}' has no binding"));
            Assert.Equal(described.Count, described.Values.Select(each => (each.Set, each.Binding)).Distinct().Count());

            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                ShaderStages flag = (ShaderStages)(1u << (int)stage.Stage);
                Dictionary<string, (int Set, int Binding)> bound = Module(shader, stage.Stage).Bindings();
                foreach ((string name, (int set, int binding)) in bound)
                {
                    Assert.True(described.TryGetValue(name, out var expected), $"{shader.Name}, {stage.Stage}: the SPIR-V binds '{name}', which the metadata does not have");
                    Assert.True((set, binding) == (expected.Set, expected.Binding),
                        $"{shader.Name}, {stage.Stage}: '{name}' is at set {set} binding {binding} in the SPIR-V, and at set {expected.Set} binding {expected.Binding} in the metadata");
                    Assert.True((expected.Stages & flag) != 0, $"{shader.Name}, {stage.Stage}: the SPIR-V binds '{name}', which the metadata says the stage does not use");
                }

                // What the metadata says a stage uses, the module of the stage binds.
                foreach (string name in described.Where(each => (each.Value.Stages & flag) != 0).Select(each => each.Key))
                {
                    Assert.True(bound.ContainsKey(name), $"{shader.Name}, {stage.Stage}: the metadata says the stage uses '{name}', and its SPIR-V does not bind it");
                }
            }
        }
    }

    private static readonly Regex Interstage = new(@"^(?:io|go|ho|po|do)_(?<name>.*?)(?<index>\d*)$", RegexOptions.Compiled);

    /// <summary>
    /// The locations of the values one stage hands to the next, by semantic: "io_TEXCOORD1" at
    /// 2 is ("TEXCOORD", 1) at 2. What each stage behind the vertex stage writes has names of
    /// its own: "ho_" what a hull function returns and "po_" what is one for its patch, "do_"
    /// what a domain function returns, "go_" what a geometry function appends.
    /// </summary>
    private static Dictionary<(string Semantic, int Index), int> BySemantic(Dictionary<string, int> located)
    {
        var result = new Dictionary<(string, int), int>();
        foreach ((string name, int location) in located)
        {
            Match match = Interstage.Match(name);
            Assert.True(match.Success, name);
            string index = match.Groups["index"].Value;
            result.Add((match.Groups["name"].Value, index.Length > 0 ? int.Parse(index, CultureInfo.InvariantCulture) : 0), location);
        }
        return result;
    }

    private static Dictionary<(string Semantic, int Index), int> BySemantic(ShaderElement[] elements)
    {
        return elements.Where(element => element.Location >= 0).ToDictionary(element => (element.Semantic.ToUpperInvariant(), element.SemanticIndex), element => element.Location);
    }

    private static string Text<T>(Dictionary<T, int> located) where T : notnull
    {
        return string.Join(", ", located.OrderBy(each => each.Value).ThenBy(each => each.Key.ToString(), StringComparer.Ordinal).Select(each => $"{each.Key} at {each.Value}"));
    }

    /// <summary>The locations of the metadata by the name the GLSL gives a field: "in_Position", "out_Color".</summary>
    private static Dictionary<string, int> ByName(ShaderElement[] elements, string prefix)
    {
        return elements.Where(element => element.Location >= 0).ToDictionary(element => prefix + element.Name, element => element.Location);
    }

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_locations_of_the_metadata_are_those_of_the_SPIR_V(string project, string version)
    {
        GlslTestEnvironment.SkipWithoutGlslc();
        foreach (GlslShaderOutput shader in GlslTestEnvironment.Emit(project, version, Vulkan).Shaders)
        {
            ShaderMetadata metadata = GlslTestEnvironment.Metadata(project, shader.Name, version, Vulkan);
            SpirvModule? vertex = ModuleOrNull(shader, ShaderStage.Vertex);
            SpirvModule? pixel = ModuleOrNull(shader, ShaderStage.Pixel);

            // A compute function reads and writes nothing by a location.
            if (metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo _))
            {
                Assert.True(vertex == null && pixel == null);
                Assert.Empty(metadata.VertexInputs.Concat(metadata.VertexOutputs).Concat(metadata.PixelOutputs));
                continue;
            }
            Assert.True(vertex != null || pixel != null);

            // The compiler leaves out what a stage does not read, so what it reads is compared, and what it writes is all there.
            if (vertex != null)
            {
                Dictionary<string, int> described = ByName(metadata.VertexInputs, "in_");
                foreach ((string name, int location) in vertex.Inputs())
                {
                    Assert.True(described.TryGetValue(name, out int expected) && expected == location, $"{shader.Name}: the vertex function reads '{name}' at location {location}; the metadata has {Text(described)}");
                }
                Assert.Equal(Text(BySemantic(metadata.VertexOutputs)), Text(BySemantic(vertex.Outputs())));
            }
            if (pixel != null) Assert.Equal(Text(ByName(metadata.PixelOutputs, "out_")), Text(pixel.Outputs()));

            // The pixel function reads each value where the vertex function wrote it: Vulkan hands it over by the location.
            Dictionary<(string Semantic, int Index), int> written = BySemantic(metadata.VertexOutputs);
            string writer = "vertex function";
            foreach ((ShaderStage between, string words) in new[] { (ShaderStage.Hull, "hull function"), (ShaderStage.Domain, "domain function"), (ShaderStage.Geometry, "geometry function") })
            {
                if (ModuleOrNull(shader, between) is not { } module) continue;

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
                if (vertex == null) continue;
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
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_constants_are_where_the_SPIR_V_has_them(string project, string version)
    {
        GlslTestEnvironment.SkipWithoutGlslc();
        foreach (GlslShaderOutput shader in GlslTestEnvironment.Emit(project, version, Vulkan).Shaders)
        {
            ShaderMetadata metadata = GlslTestEnvironment.Metadata(project, shader.Name, version, Vulkan);
            var compared = new HashSet<string>(StringComparer.Ordinal);
            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                SpirvModule module = Module(shader, stage.Stage);
                foreach (string bound in module.Bindings().Keys)
                {
                    ShaderConstant[] constants;
                    Dictionary<string, int> members;
                    if (bound == GlslShaderWriterNames.GlobalsBlock)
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
                            ShaderBufferInfo elements = metadata.Buffers.FirstOrDefault(buffer => buffer.Name == bound);
                            if (elements.Name == null) continue; // a texture or a sampler
                            Dictionary<string, int>? inElement = module.Elements(bound, out int stride);
                            Assert.True(inElement != null, $"{shader.Name}, {stage.Stage}: '{bound}' is no array of elements in the SPIR-V");
                            Assert.True(stride == elements.Stride, $"{shader.Name}, {stage.Stage}, {bound}: the elements are {stride} bytes apart in the SPIR-V and {elements.Stride} in the metadata");
                            string fields = string.Join("\n", elements.Fields.OrderBy(field => field.Offset).ThenBy(field => field.Name, StringComparer.Ordinal).Select(field => $"{field.Name} at {field.Offset}"));
                            string listed = string.Join("\n", inElement!.OrderBy(member => member.Value).ThenBy(member => member.Key, StringComparer.Ordinal).Select(member => $"{member.Key} at {member.Value}"));
                            Assert.True(fields == listed, $"{shader.Name}, {stage.Stage}, {bound}: the metadata has\n{fields}\nand the SPIR-V has\n{listed}");
                            compared.Add(bound);
                            continue;
                        }

                        // A buffer holds its struct as its one member: "Scene_.Sun.Power" is "Sun.Power" of the buffer Scene.
                        constants = metadata.ConstantBuffers[at].Constants;
                        members = module.Members(bound).ToDictionary(each => each.Key.Substring(each.Key.IndexOf('.') + 1), each => each.Value);
                    }

                    // Every constant of the metadata is a member of the SPIR-V at the same place, and there is no other member.
                    string expected = string.Join("\n", constants.OrderBy(constant => constant.Offset).ThenBy(constant => constant.Name, StringComparer.Ordinal).Select(constant => $"{constant.Name} at {constant.Offset}"));
                    string actual = string.Join("\n", members.OrderBy(member => member.Value).ThenBy(member => member.Key, StringComparer.Ordinal).Select(member => $"{member.Key} at {member.Value}"));
                    Assert.True(expected == actual, $"{shader.Name}, {stage.Stage}, {bound}: the metadata has\n{expected}\nand the SPIR-V has\n{actual}");
                    compared.Add(bound);
                }
            }

            // Together the stages have every buffer of the shader that a stage reads.
            if (metadata.Constants.Any(constant => constant.Stages != ShaderStages.None)) Assert.Contains(GlslShaderWriterNames.GlobalsBlock, compared);
            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers.Where(buffer => buffer.Stages != ShaderStages.None)) Assert.Contains(buffer.Name, compared);
            foreach (ShaderBufferInfo buffer in metadata.Buffers.Where(buffer => buffer.Stages != ShaderStages.None)) Assert.Contains(buffer.Name, compared);
        }
    }

    [Theory]
    [InlineData("Features")]
    [InlineData("Arrays")]
    [InlineData("Simple")]
    [InlineData("Textured")]
    [InlineData("Layers")]
    public void A_shader_is_laid_out_for_Vulkan_as_the_HLSL_target_lays_it_out(string project)
    {
        // The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: the same bindings, locations and offsets.
        foreach (GlslShaderOutput shader in GlslTestEnvironment.Emit(project, Version, Vulkan).Shaders)
        {
            ShaderMetadata glsl = GlslTestEnvironment.Metadata(project, shader.Name, Version, Vulkan);
            ShaderMetadata hlsl = HlslTestEnvironment.Metadata(project, shader.Name, HlslTestEnvironment.VulkanStandardName, Vulkan);

            Assert.Equal(hlsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.ArrayLength)),
                glsl.Constants.Select(constant => (constant.Name, constant.Type, constant.Offset, constant.Size, constant.ArrayLength)));
            Assert.Equal((hlsl.ConstantsSet, hlsl.ConstantsBinding, hlsl.ConstantsSize), (glsl.ConstantsSet, glsl.ConstantsBinding, glsl.ConstantsSize));
            Assert.Equal(hlsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Set, buffer.Binding, buffer.Size)), glsl.ConstantBuffers.Select(buffer => (buffer.Name, buffer.Set, buffer.Binding, buffer.Size)));
            foreach (ShaderConstantBuffer buffer in glsl.ConstantBuffers)
            {
                Assert.Equal(hlsl.ConstantBuffers[hlsl.FindConstantBuffer(buffer.Name)].Constants.Select(constant => (constant.Name, constant.Offset, constant.Size)), buffer.Constants.Select(constant => (constant.Name, constant.Offset, constant.Size)));
            }
            Assert.Equal(hlsl.Textures.Select(texture => (texture.Name, texture.Kind, texture.Set, texture.Binding)), glsl.Textures.Select(texture => (texture.Name, texture.Kind, texture.Set, texture.Binding)));
            Assert.Equal(hlsl.Samplers.Select(sampler => (sampler.Name, sampler.Set, sampler.Binding)), glsl.Samplers.Select(sampler => (sampler.Name, sampler.Set, sampler.Binding)));
            foreach ((ShaderElement[] ofHlsl, ShaderElement[] ofGlsl) in new[] { (hlsl.VertexInputs, glsl.VertexInputs), (hlsl.VertexOutputs, glsl.VertexOutputs), (hlsl.PixelOutputs, glsl.PixelOutputs) })
            {
                Assert.Equal(ofHlsl.Select(element => (element.Name, element.Semantic, element.SemanticIndex, element.Type, element.Location)),
                    ofGlsl.Select(element => (element.Name, element.Semantic, element.SemanticIndex, element.Type, element.Location)));
            }
        }
    }

    [Theory]
    [InlineData("glsl-3.30")]
    [InlineData("glsl-4.10")]
    [InlineData("glsl-es-3.00")]
    public void A_version_without_bindings_is_refused_for_Vulkan_with_those_that_work(string version)
    {
        GlslCompileResult compiled = GlslTestEnvironment.Transpile("Simple", version, Vulkan);
        Assert.False(compiled.Success);
        CompilerDiagnostic error = Assert.Single(compiled.Diagnostics);
        Assert.Equal(GlslCompiler.PlatformErrorId, error.Id);
        Assert.Contains(GlslTestEnvironment.Find(version).DisplayName + " is not compiled for Vulkan", error.Message);
        Assert.EndsWith("The versions for Vulkan are: glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20.", error.Message);
    }

    [Fact]
    public void A_pixel_function_that_reads_the_values_in_another_order_is_refused_for_Vulkan()
    {
        // OpenGL hands a value over by its name, so there the same shader is written.
        Assert.True(GlslTestEnvironment.Transpile("InterstageMixed").Success);

        GlslCompileResult compiled = GlslTestEnvironment.Transpile("InterstageMixed", Version, Vulkan);
        Assert.False(compiled.Success);
        CompilerDiagnostic error = Assert.Single(compiled.Diagnostics);
        Assert.Equal(GlslCompiler.EmitErrorId, error.Id);
        Assert.Contains("for Vulkan the pixel function reads 'Color' (COLOR0) at location 0, and the vertex function returns it at location 1", error.Message);
    }

    [Fact]
    public void A_texture_and_its_sampler_are_two_things_for_Vulkan_and_one_for_OpenGL()
    {
        string vulkan = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel, Version, Vulkan);
        Assert.Matches(@"layout\(set = 0, binding = \d+\) uniform texture2D \w+;", vulkan);
        Assert.Matches(@"layout\(set = 0, binding = \d+\) uniform sampler \w+;", vulkan);
        Assert.Matches(@"texture\(sampler2D\(\w+, \w+\), ", vulkan);

        string openGl = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel);
        Assert.Matches(@"uniform sampler2D \w+;", openGl);
        Assert.DoesNotContain("texture2D", openGl);
        Assert.DoesNotContain("binding", openGl);
    }

    [Fact]
    public void The_options_of_glslc_name_the_stage_and_Vulkan()
    {
        // The files are named whole: the compiler runs in the folder of the source.
        string source = Path.GetFullPath("a.vert");
        string output = Path.GetFullPath("a.spv");
        Assert.Equal(new[] { "-fshader-stage=vertex", "--target-env=vulkan1.0", "-O", "-o", output, source }, GlslToolchain.GlslcArguments(ShaderStage.Vertex, "a.vert", "a.spv", debug: false));
        Assert.Equal(new[] { "-fshader-stage=fragment", "--target-env=vulkan1.0", "-O0", "-g", "-o", output, source }, GlslToolchain.GlslcArguments(ShaderStage.Pixel, source, output, debug: true));
    }
}
