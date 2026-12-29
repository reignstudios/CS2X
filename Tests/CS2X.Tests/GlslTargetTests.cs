using System.Text;
using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.GLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The GLSL target (AGENTS.md, "GLSL target"): the shaders of a project written as GLSL, one
/// source for each stage, for OpenGL.
///
/// GLSL is written by its specification and nothing else, so what is written is read by the
/// reference compiler of GLSL (glslang), for every version of GLSL and of GLSL ES the target
/// has, and by the OpenGL driver of this machine, which is the compiler of a shader for OpenGL:
/// in a context of OpenGL for GLSL and in a context of OpenGL ES for GLSL ES. The driver also
/// says where it has each constant, which is compared with the metadata.
/// </summary>
public sealed class GlslTargetTests
{
    private static string Expected(string project, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)));
    }

    /// <summary>Every shader project of the tests with every version it is a shader of.</summary>
    public static IEnumerable<TheoryDataRow<string, string>> EveryProjectAndVersion()
    {
        foreach (GlslVersion version in GlslVersion.All)
        {
            foreach (string project in GlslTestEnvironment.Projects(version)) yield return new TheoryDataRow<string, string>(project, version.Name);
        }
    }

    public static IEnumerable<TheoryDataRow<string>> EveryVersion() => GlslTestEnvironment.Versions().Select(version => new TheoryDataRow<string>(version));

    // ---------------------------------------------------------------------------------------------
    // The compilers
    // ---------------------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_reference_compiler_takes_every_shader(string project, string version)
    {
        string glslang = GlslTestEnvironment.Glslang();
        GlslEmitResult emit = GlslTestEnvironment.Emit(project, version);
        Assert.Equal(ShaderApi.OpenGL, emit.Api);
        Assert.NotEmpty(emit.Shaders);
        foreach (GlslShaderOutput shader in emit.Shaders)
        {
            // glslang does not know every extension of GLSL: a stage that asks for one of those it refuses for that, and
            // the driver is what compiles the shader (The_driver_of_this_machine_compiles_every_shader...).
            string[] unknown = GlslTestEnvironment.UnknownToGlslang(shader);
            if (unknown.Length > 0)
            {
                foreach (GlslStageSource source in shader.Sources)
                {
                    string[] asked = GlslTestEnvironment.Asks(source.Text).Intersect(unknown).ToArray();
                    if (asked.Length == 0) continue;
                    ProcessResult refused = GlslTestEnvironment.RunGlslang(Array.Empty<string>(), source.File);
                    Assert.False(refused.Success, $"{shader.Name}, {source.Stage}, {version}: glslang knows {string.Join(", ", asked)} now, so the shader is one it reads");
                    Assert.All(asked, name => Assert.Contains("extension not supported: " + name, refused.Output));
                }
                continue;
            }

            // Each stage by itself, and the stages together as the program they are linked to. What it only remarks counts as well.
            foreach (GlslStageSource source in shader.Sources)
            {
                ProcessResult one = GlslTestEnvironment.RunGlslang(Array.Empty<string>(), source.File);
                Assert.True(one.Success, $"{shader.Name}, {source.Stage}, {version}: glslang says\n{one.Output}");
                Assert.DoesNotContain("WARNING", one.Output, StringComparison.OrdinalIgnoreCase);
            }
            ProcessResult linked = GlslTestEnvironment.RunGlslang(new[] { "-l" }, shader.Sources.Select(source => source.File).ToArray());
            Assert.True(linked.Success, $"{shader.Name}, {version}: glslang says\n{linked.Output}");
            Assert.DoesNotContain("WARNING", linked.Output, StringComparison.OrdinalIgnoreCase);
        }
        Assert.NotNull(glslang);
    }

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_file_of_a_shader_for_OpenGL_holds_the_source_of_each_stage(string project, string version)
    {
        // A build has glslang read the shaders where the machine has it, and writes the same files where it has not.
        GlslBuildResult built = GlslTestEnvironment.Build(project, version);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        // A shader that asks for an extension glslang does not know is written unchecked, and the build says so.
        // A machine without glslang checks no shader and says nothing of it.
        string? glslang = GlslToolchain.FindGlslang();
        string[] expected = glslang == null ? Array.Empty<string>() : GlslTestEnvironment.Emit(project, version).Shaders.Where(shader => GlslTestEnvironment.UnknownToGlslang(shader).Length > 0).Select(shader =>
                $"shader '{shader.Name}' is written unchecked: {Path.GetFileName(glslang)}, the reference compiler of GLSL, does not know the extension {Assert.Single(GlslTestEnvironment.UnknownToGlslang(shader))} " +
                "the shader asks for (--target-extension). The driver is the first to compile it.").ToArray();
        Assert.Equal(expected, built.Diagnostics.Select(diagnostic => { Assert.False(diagnostic.IsError); return diagnostic.Message; }).ToArray());
        Assert.False(built.CompilerMissing);

        GlslVersion language = GlslTestEnvironment.Find(version);
        foreach (GlslShaderOutput shader in GlslTestEnvironment.Emit(project, version).Shaders)
        {
            Assert.Contains(shader.BinaryFile, built.Files);
            ShaderBinary binary = ShaderBinaryReader.Read(shader.BinaryFile);
            // The file names OpenGL ES apart from OpenGL, each in the version the GLSL came with.
            Assert.Equal((language.Es ? ShaderApi.OpenGLES : ShaderApi.OpenGL, language.ApiMajor, language.ApiMinor), (binary.Metadata.Api, binary.Metadata.ApiMajor, binary.Metadata.ApiMinor));
            Assert.Equal(language.Language, binary.Metadata.Language);
            Assert.Equal(language.Text, binary.Metadata.LanguageVersion);
            Assert.Equal(shader.Sources.Select(source => source.Stage), binary.Metadata.Stages.Select(stage => stage.Stage));
            foreach (GlslStageSource source in shader.Sources)
            {
                // The driver compiles a stage when a program runs, so the program of the stage is its source, as UTF-8.
                Assert.True(binary.TryGetProgram(source.Stage, out byte[] code));
                Assert.Equal(source.Text, Encoding.UTF8.GetString(code));
                Assert.Equal(source.Text, File.ReadAllText(source.File));
                Assert.StartsWith("#version " + language.Directive + "\n", source.Text);
                Assert.DoesNotContain('\r', source.Text);

                ShaderStageInfo stage = Assert.Single(binary.Metadata.Stages, each => each.Stage == source.Stage);
                Assert.Equal("main", stage.EntryPoint);
                Assert.Equal(language.Directive, stage.Profile);
                Assert.EndsWith(source.Stage switch { ShaderStage.Vertex => ".vert", ShaderStage.Pixel => ".frag", ShaderStage.Geometry => ".geom", ShaderStage.Hull => ".tesc", ShaderStage.Domain => ".tese", _ => ".comp" }, source.File);
            }
        }
    }

    /// <summary>A name of a uniform as the driver lists it, as the metadata names the constant: an array is listed by its first element.</summary>
    private static string ConstantName(string listed) => listed.EndsWith("[0]", StringComparison.Ordinal) ? listed.Substring(0, listed.Length - 3) : listed;

    private static string Places(IEnumerable<(string Name, int Offset)> places)
    {
        return string.Join("\n", places.OrderBy(place => place.Offset).ThenBy(place => place.Name, StringComparer.Ordinal).Select(place => $"{place.Name} at {place.Offset}"));
    }

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_driver_of_this_machine_compiles_every_shader_and_has_the_constants_where_the_metadata_says(string project, string version)
    {
        GlslVersion language = GlslTestEnvironment.Find(version);
        GlslEmitResult emit = GlslTestEnvironment.Emit(project, version);
        var missing = new List<string>();
        var results = GlslTestEnvironment.WithDriver(language, driver =>
        {
            var built = new List<(GlslShaderOutput Shader, GlProgramResult Result, string Driver)>();
            foreach (GlslShaderOutput shader in emit.Shaders)
            {
                string? vertex = shader.Sources.FirstOrDefault(source => source.Stage == ShaderStage.Vertex)?.Text;
                string? pixel = shader.Sources.FirstOrDefault(source => source.Stage == ShaderStage.Pixel)?.Text;
                string? compute = shader.Sources.FirstOrDefault(source => source.Stage == ShaderStage.Compute)?.Text;
                string? geometry = shader.Sources.FirstOrDefault(source => source.Stage == ShaderStage.Geometry)?.Text;
                string? hull = shader.Sources.FirstOrDefault(source => source.Stage == ShaderStage.Hull)?.Text;
                string? domain = shader.Sources.FirstOrDefault(source => source.Stage == ShaderStage.Domain)?.Text;

                // Where the source of a version cannot give an input or a color its number, the program does, by the
                // name and the number the metadata has, before it links: what a program that draws with the shader does.
                (string Name, int Location)[] inputs = (shader.Metadata.VertexInputs ?? Array.Empty<ShaderElement>()).Select(input => ("in_" + input.Name, input.Location)).ToArray();
                (string Name, int Location)[] colors = Colors(shader.Metadata);
                GlProgramResult program = driver.Build(vertex, pixel, language.HasLocations ? null : inputs, language.HasLocations || !language.HasInAndOut ? null : colors, colors.Select(color => color.Name).ToArray(), compute, geometry, hull, domain);

                // A shader that asks for an extension is one for the hardware that has it, and this driver may not: one
                // it refuses is no failure where the driver does not name the extension. (A driver may take an extension
                // it does not name: the context NVIDIA gives for OpenGL ES 2.0 is one of OpenGL ES 3.2, which lists
                // neither GL_OES_texture_3D nor GL_EXT_draw_buffers and compiles a GLSL ES 1.00 shader that asks for them.)
                string[] lacks = shader.Sources.SelectMany(source => GlslTestEnvironment.Asks(source.Text)).Distinct().Where(name => !driver.Has(name)).ToArray();
                if (program.Error != null && lacks.Length > 0)
                {
                    missing.Add($"{shader.Name} asks for {string.Join(", ", lacks)}, which {driver.Renderer} ({driver.Version}) does not have: {program.Error}");
                    continue;
                }
                built.Add((shader, program, $"{driver.Renderer}, {driver.Version}"));
            }
            return built;
        });

        Assert.SkipWhen(missing.Count > 0, string.Join("; ", missing));
        foreach ((GlslShaderOutput shader, GlProgramResult result, string driver) in results)
        {
            Assert.True(result.Error == null, $"{shader.Name}, {version}, {driver}: {result.Error}");
            ShaderMetadataDesc metadata = shader.Metadata;
            if (metadata.Stages.FirstOrDefault(stage => stage.Stage == ShaderStage.Compute) is { EntryPoint: not null } computed)
            {
                // A compute function is a program by itself, and the driver has the threads of a group the metadata has.
                Assert.Equal(new[] { computed.GroupSizeX, computed.GroupSizeY, computed.GroupSizeZ }, result.WorkGroupSize);
            }
            else if (shader.Sources.Count < 2)
            {
                continue;
            }

            // Every input the program reads is at the number the metadata has for it, and every color at its target.
            foreach ((string name, int location) in result.Attributes)
            {
                ShaderElement input = Assert.Single(metadata.VertexInputs, each => "in_" + each.Name == name);
                Assert.True(input.Location == location, $"{shader.Name}, {version}: the input '{name}' is at {location} in the driver and at {input.Location} in the metadata");
            }
            if (language.HasInAndOut)
            {
                Assert.Equal(Colors(metadata).OrderBy(color => color.Location).Select(color => $"{color.Name} at {color.Location}"), result.Outputs.OrderBy(color => color.Value).Select(color => $"{color.Key} at {color.Value}"));
            }

            if (!language.HasUniformBlocks)
            {
                // A version without uniform blocks: every constant is a uniform the program sets by its name, and a
                // constant of a buffer has the name of the buffer in front. The driver lists those the stages read.
                var names = new HashSet<string>((metadata.Constants ?? Array.Empty<ShaderConstant>()).Select(constant => constant.Name), StringComparer.Ordinal);
                foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers ?? Array.Empty<ShaderConstantBuffer>())
                {
                    names.UnionWith(buffer.Constants.Select(constant => buffer.Name + "." + constant.Name));
                }
                names.UnionWith((metadata.Textures ?? Array.Empty<ShaderTextureInfo>()).Select(texture => texture.Name));
                Assert.Empty(result.Blocks);
                Assert.NotEmpty(result.Uniforms);
                Assert.All(result.Uniforms, uniform => Assert.True(names.Contains(ConstantName(uniform)), $"{shader.Name}, {version}: the driver ({driver}) has the uniform '{uniform}', and the metadata has\n{string.Join("\n", names.OrderBy(each => each, StringComparer.Ordinal))}"));
                Assert.Equal(-1, metadata.ConstantsSlot);
                continue;
            }

            // The blocks the linked program has are those the metadata says a stage reads, each as large as it says.
            var described = new Dictionary<string, (int Size, ShaderConstant[] Constants)>(StringComparer.Ordinal);
            ShaderConstant[] loose = metadata.Constants ?? Array.Empty<ShaderConstant>();
            if (loose.Any(constant => constant.Stages != ShaderStages.None)) described.Add(GlslShaderWriterNames.GlobalsBlock, (metadata.ConstantsSize, loose));
            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers ?? Array.Empty<ShaderConstantBuffer>())
            {
                if (buffer.Stages != ShaderStages.None) described.Add(buffer.Name, (buffer.Size, buffer.Constants));
            }
            Assert.Equal(described.Keys.OrderBy(name => name, StringComparer.Ordinal), result.Blocks.Keys.OrderBy(name => name, StringComparer.Ordinal));

            foreach ((string name, (int size, ShaderConstant[] constants)) in described)
            {
                GlBlock block = result.Blocks[name];
                Assert.True(block.Size == size, $"{shader.Name}, {version}: the block '{name}' has {block.Size} bytes in the driver and {size} in the metadata");

                // A constant buffer holds its struct as its one member: the driver lists "Scene_.Sun.Power" for "Sun.Power".
                bool isBuffer = name != GlslShaderWriterNames.GlobalsBlock;
                string expected = Places(constants.Select(constant => (constant.Name, constant.Offset)));
                string actual = Places(block.Offsets.Select(member => (ConstantName(isBuffer ? member.Key.Substring(member.Key.IndexOf('.') + 1) : member.Key), member.Value)));
                Assert.True(expected == actual, $"{shader.Name}, {version}, {name}: the metadata has\n{expected}\nand the driver ({driver}) has\n{actual}");
            }

            // What is left is the textures, those a shader writes too, under the names the metadata has.
            string[] textures = (metadata.Textures ?? Array.Empty<ShaderTextureInfo>()).Select(texture => texture.Name).ToArray();
            Assert.All(result.Uniforms, uniform => Assert.Contains(uniform, textures));

            // The buffers of elements are the shader storage blocks of the program: each at the binding point the metadata has as
            // its slot, with the elements as far apart and every value of an element where the metadata says.
            ShaderBufferInfo[] buffers = (metadata.Buffers ?? Array.Empty<ShaderBufferInfo>()).Where(buffer => buffer.Stages != ShaderStages.None).ToArray();
            Assert.Equal(buffers.Select(buffer => buffer.Name).OrderBy(name => name, StringComparer.Ordinal), result.StorageBlocks.Keys.OrderBy(name => name, StringComparer.Ordinal));
            foreach (ShaderBufferInfo buffer in buffers)
            {
                GlStorageBlock block = result.StorageBlocks[buffer.Name];
                Assert.True(block.Binding == buffer.Slot, $"{shader.Name}, {version}: the buffer '{buffer.Name}' is at binding point {block.Binding} in the driver and has slot {buffer.Slot} in the metadata");
                Assert.True(block.Stride == buffer.Stride, $"{shader.Name}, {version}: the elements of '{buffer.Name}' are {block.Stride} bytes apart in the driver and {buffer.Stride} in the metadata");

                // The driver lists the first element of the array of the block: "Particles_[0].Inside.Color" is "Inside.Color",
                // and "Heights_[0]" an element that is one value.
                string expected = Places(buffer.Fields.Select(field => (field.Name, field.Offset)));
                string actual = Places(block.Offsets.Select(member => (ConstantName(ElementPath(member.Key)), member.Value)));
                Assert.True(expected == actual, $"{shader.Name}, {version}, {buffer.Name}: the metadata has\n{expected}\nand the driver ({driver}) has\n{actual}");
            }
        }
    }

    /// <summary>The path to a value in an element, from the name a driver lists a variable of a shader storage block by: what follows the first element of the array of the block.</summary>
    private static string ElementPath(string listed)
    {
        int first = listed.IndexOf("[0]", StringComparison.Ordinal);
        Assert.True(first >= 0, listed);
        string path = listed.Substring(first + 3);
        return path.StartsWith(".", StringComparison.Ordinal) ? path.Substring(1) : path;
    }

    /// <summary>The colors a pixel function writes, as the names its stage has for them and the numbers of their targets.</summary>
    private static (string Name, int Location)[] Colors(ShaderMetadataDesc metadata)
    {
        return (metadata.PixelOutputs ?? Array.Empty<ShaderElement>()).Where(output => output.Location >= 0).Select(output => ("out_" + output.Name, output.Location)).ToArray();
    }

    [Fact]
    public void A_context_of_the_driver_is_of_the_API_the_version_is_the_language_of()
    {
        foreach (string version in new[] { "glsl-1.10", "glsl-1.50", "glsl-3.30", "glsl-4.60", "glsl-es-1.00", "glsl-es-3.00" })
        {
            GlslVersion language = GlslTestEnvironment.Find(version);
            string said = GlslTestEnvironment.WithDriver(language, driver => driver.Version + "|" + driver.LanguageVersion);
            Assert.Equal(language.Es, said.Contains("OpenGL ES", StringComparison.Ordinal));
        }
    }

    // ---------------------------------------------------------------------------------------------
    // What is written
    // ---------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("Simple", "Simple", "glsl-3.30")]
    [InlineData("Simple", "Simple", "glsl-es-3.00")]
    [InlineData("Simple", "Simple", "glsl-4.20")]
    [InlineData("Textured", "Textured", "glsl-3.30")]
    // The versions before uniform blocks, "in" and "out", and numbers in the source.
    [InlineData("Simple", "Simple", "glsl-1.10")]
    [InlineData("Simple", "Simple", "glsl-1.30")]
    [InlineData("Simple", "Simple", "glsl-es-1.00")]
    [InlineData("Textured", "Textured", "glsl-1.10")]
    [InlineData("Textured", "Textured", "glsl-es-1.00")]
    public void A_shader_is_written_as_expected(string project, string shader, string version)
    {
        Assert.Equal(Expected(project, $"{shader}.{version}.vert"), GlslTestEnvironment.Source(project, shader, ShaderStage.Vertex, version));
        Assert.Equal(Expected(project, $"{shader}.{version}.frag"), GlslTestEnvironment.Source(project, shader, ShaderStage.Pixel, version));
    }

    [Theory]
    [InlineData("Simple", "Simple", "glsl-4.50")]
    [InlineData("Simple", "Simple", "glsl-es-3.10")]
    public void A_shader_for_Vulkan_is_written_as_expected(string project, string shader, string version)
    {
        Assert.Equal(Expected(project, $"{shader}.{version}.vulkan.vert"), GlslTestEnvironment.Source(project, shader, ShaderStage.Vertex, version, ShaderApi.Vulkan));
        Assert.Equal(Expected(project, $"{shader}.{version}.vulkan.frag"), GlslTestEnvironment.Source(project, shader, ShaderStage.Pixel, version, ShaderApi.Vulkan));
    }

    [Theory]
    [InlineData("Simple", "Simple", "glsl-3.30", ShaderApi.OpenGL)]
    [InlineData("Textured", "Textured", "glsl-3.30", ShaderApi.OpenGL)]
    [InlineData("Features", "Features", "glsl-3.30", ShaderApi.OpenGL)]
    [InlineData("Features", "Features", "glsl-es-3.10", ShaderApi.OpenGL)]
    [InlineData("Features", "Features", "glsl-4.50", ShaderApi.Vulkan)]
    [InlineData("Textured", "Textured", "glsl-4.50", ShaderApi.Vulkan)]
    public void The_metadata_says_what_the_shader_exposes(string project, string shader, string version, ShaderApi api)
    {
        string name = $"{shader}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.metadata.txt";
        Assert.Equal(Expected(project, name), ShaderText.Describe(GlslTestEnvironment.Metadata(project, shader, version, api)));
    }

    [Fact]
    public void For_OpenGL_a_buffer_and_a_texture_have_a_slot_and_nothing_of_Vulkan()
    {
        foreach (string version in new[] { "glsl-3.30", "glsl-4.20" })
        {
            ShaderMetadata metadata = GlslTestEnvironment.Metadata("Features", "Features", version);
            Assert.Equal(ShaderApi.OpenGL, metadata.Api);

            // The slot of a buffer is the binding point of its uniform block, the slot of a texture is its texture unit.
            Assert.Equal(0, metadata.ConstantsSlot);
            Assert.Equal((-1, -1), (metadata.ConstantsSet, metadata.ConstantsBinding));
            Assert.All(metadata.ConstantBuffers, buffer => Assert.True(buffer.Slot > 0 && buffer.Set == -1 && buffer.Binding == -1, buffer.Name));
            Assert.Equal(metadata.ConstantBuffers.Length, metadata.ConstantBuffers.Select(buffer => buffer.Slot).Distinct().Count());
            Assert.All(metadata.Textures, texture => Assert.True(texture.Slot >= 0 && texture.Set == -1 && texture.Binding == -1, texture.Name));
            Assert.Equal(metadata.Textures.Length, metadata.Textures.Select(texture => texture.Slot).Distinct().Count());

            // A sampler of the shader is the sampler of the textures it reads: it has the unit of each.
            Assert.NotEmpty(metadata.Samplers);
            Assert.All(metadata.Samplers, sampler => Assert.Equal(metadata.Textures[metadata.FindTexture(sampler.Texture)].Slot, sampler.Slot));

            // OpenGL hands a value from stage to stage by its name, and a vertex and a color have a location.
            Assert.All(metadata.VertexInputs, element => Assert.True(element.Location >= 0, element.Name));
            Assert.All(metadata.PixelOutputs.Where(element => element.Semantic == "SV_Target"), element => Assert.True(element.Location >= 0, element.Name));
            Assert.All(metadata.VertexOutputs, element => Assert.Equal(-1, element.Location));
        }
    }

    [Fact]
    public void A_version_with_the_words_for_it_says_the_slots_in_the_source()
    {
        // GLSL has "binding" from 4.20 on and GLSL ES from 3.10 on: before that a program sets the slots the metadata names when it has linked the shader.
        foreach ((string version, bool said) in new[] { ("glsl-3.30", false), ("glsl-4.10", false), ("glsl-4.20", true), ("glsl-4.60", true), ("glsl-es-3.00", false), ("glsl-es-3.10", true) })
        {
            string pixel = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel, version);
            ShaderMetadata metadata = GlslTestEnvironment.Metadata("Simple", "Simple", version);
            int unit = Assert.Single(metadata.Textures).Slot;
            if (said)
            {
                Assert.Contains("layout(std140, row_major, binding = 0) uniform Globals", pixel);
                Assert.Contains($"layout(binding = {unit}) uniform sampler2D Diffuse;", pixel);
            }
            else
            {
                Assert.Contains("layout(std140, row_major) uniform Globals", pixel);
                Assert.Contains("\nuniform sampler2D Diffuse;", pixel);
                Assert.DoesNotContain("binding", pixel);
            }
        }
    }

    [Fact]
    public void A_matrix_is_the_matrix_of_GLSL_with_its_rows_as_columns()
    {
        // Float3x4 has three rows of four numbers, and "mat3x4" of GLSL three columns of four: a row of C# is a column of
        // GLSL. The block is laid out by rows, so the numbers are in memory where the HLSL target has them.
        string vertex = GlslTestEnvironment.Source("Features", "Features", ShaderStage.Vertex);
        Assert.Contains("    mat4 World;\n", vertex);
        Assert.Contains("    mat3x4 Wide;\n", vertex);
        Assert.Contains("    mat4x3 Tall;\n", vertex);
        Assert.Contains("layout(std140, row_major) uniform Globals", vertex);
        ShaderMetadata metadata = GlslTestEnvironment.Metadata("Features", "Features");
        ShaderConstant wide = Assert.Single(metadata.Constants, constant => constant.Name == "Wide");
        ShaderConstant tall = Assert.Single(metadata.Constants, constant => constant.Name == "Tall");
        Assert.Equal((ShaderValueType.Matrix(ShaderScalarType.Float, 3, 4), 64), (wide.Type, wide.Size));
        Assert.Equal((ShaderValueType.Matrix(ShaderScalarType.Float, 4, 3), 48), (tall.Type, tall.Size));

        // So a product is written the other way round: Mul(vector, matrix) of C#, a row times a matrix, is the matrix of GLSL
        // times the vector, and Mul(matrix, vector) the vector times the matrix.
        Assert.Contains("WorldViewProjection * vec4(input_.Position, 1.0)", GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Vertex));
        Assert.Contains("(input_.Normal * Tall)", vertex);

        // And a cell is found by its row first: M12 of C# is the second number of the first column of GLSL.
        Assert.Contains("Small[0][0] * Small[1][1]", GlslTestEnvironment.Source("Features", "Features", ShaderStage.Pixel));
    }

    [Fact]
    public void GLSL_ES_says_the_precision_of_what_it_names()
    {
        string pixel = GlslTestEnvironment.Source("Layers", "Layers", ShaderStage.Pixel, "glsl-es-3.00");
        Assert.StartsWith("#version 300 es\n", pixel);
        Assert.Contains("precision highp float;\nprecision highp int;\n", pixel);
        Assert.Contains("precision highp sampler2DArray;\n", pixel);
        Assert.DoesNotContain("precision", GlslTestEnvironment.Source("Layers", "Layers", ShaderStage.Pixel));

        // For Vulkan a texture and a sampler are types of their own, and each has a precision to say.
        string vulkan = GlslTestEnvironment.Source("Layers", "Layers", ShaderStage.Pixel, "glsl-es-3.10", ShaderApi.Vulkan);
        Assert.Contains("precision highp texture2DArray;\n", vulkan);
        Assert.Contains("precision highp sampler;\n", vulkan);
    }

    [Fact]
    public void The_same_project_is_written_the_same_way_twice()
    {
        var written = new List<string>();
        foreach (string name in new[] { "Features-first", "Features-again" })
        {
            string output = Path.Combine(GlslTestEnvironment.ArtifactsDirectory, name);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            GlslCompileResult compiled = GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Features"), output, new GlslEmitterOptions { Version = GlslTestEnvironment.Find(GlslTestEnvironment.VersionName) });
            Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
            written.Add(output);
        }
        foreach (string file in new[] { "Features.vert", "Features.frag", "Flat.frag" })
        {
            Assert.Equal(File.ReadAllBytes(Path.Combine(written[0], file)), File.ReadAllBytes(Path.Combine(written[1], file)));
        }
        Assert.Equal(GlslTestEnvironment.Source("Features", "Features", ShaderStage.Pixel), File.ReadAllText(Path.Combine(written[1], "Features.frag")));
    }

    // ---------------------------------------------------------------------------------------------
    // The versions
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void The_versions_are_those_of_GLSL_and_of_GLSL_ES_each_under_its_own_name()
    {
        Assert.Equal(new[]
        {
            "glsl-1.10", "glsl-1.20", "glsl-1.30", "glsl-1.40", "glsl-1.50", "glsl-3.30", "glsl-4.00", "glsl-4.10", "glsl-4.20", "glsl-4.30", "glsl-4.40", "glsl-4.50", "glsl-4.60",
            "glsl-es-1.00", "glsl-es-3.00", "glsl-es-3.10", "glsl-es-3.20"
        }, GlslTestEnvironment.Versions());

        GlslVersion desktop = GlslTestEnvironment.Find("glsl-3.30");
        Assert.False(desktop.Es);
        Assert.Equal(("330 core", "glsl", "3.30", "GLSL 3.30"), (desktop.Directive, desktop.Language, desktop.Text, desktop.DisplayName));
        GlslVersion es = GlslTestEnvironment.Find("glsl-es-3.00");
        Assert.True(es.Es);
        Assert.Equal(("300 es", "glsl-es", "3.00", "GLSL ES 3.00"), (es.Directive, es.Language, es.Text, es.DisplayName));

        // 3.00 is a version of GLSL ES only, and the name without "es" is not taken for it.
        Assert.Null(GlslVersion.Find("glsl-3.00"));
        string unknown = GlslVersion.Unknown("glsl-3.00");
        Assert.Contains("'glsl-3.00' is no version of GLSL: 3.00 is a version of GLSL ES", unknown);
        Assert.Contains("which is named 'glsl-es-3.00'", unknown);
        Assert.Null(GlslVersion.Find("glsl-2.00"));
        Assert.StartsWith("'glsl-2.00' is no version of GLSL that CS2X writes. The versions are: glsl-1.10, ", GlslVersion.Unknown("glsl-2.00"));

        // The oldest of each language, and the first line each has: a version before 1.50 has no profile to name, and GLSL ES 1.00 no "es".
        Assert.Equal(new[] { "110", "120", "130", "140", "150 core", "330 core" }, GlslVersion.All.Where(version => !version.Es).Take(6).Select(version => version.Directive));
        Assert.Equal(new[] { "100", "300 es" }, GlslVersion.All.Where(version => version.Es).Take(2).Select(version => version.Directive));

        // Each is the language of one version of its API.
        Assert.Equal(new[] { "2.0", "2.1", "3.0", "3.1", "3.2", "3.3", "4.0", "4.1", "4.2", "4.3", "4.4", "4.5", "4.6" }, GlslVersion.All.Where(version => !version.Es).Select(version => $"{version.ApiMajor}.{version.ApiMinor}"));
        Assert.Equal(new[] { "2.0", "3.0", "3.1", "3.2" }, GlslVersion.All.Where(version => version.Es).Select(version => $"{version.ApiMajor}.{version.ApiMinor}"));
    }

    // ---------------------------------------------------------------------------------------------
    // The versions before GLSL 3.30 and GLSL ES 3.00
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void The_oldest_versions_name_inputs_and_outputs_with_the_words_they_have()
    {
        // GLSL 1.10 and 1.20 and GLSL ES 1.00: attribute and varying, one color written to gl_FragColor, constants as uniforms by name.
        foreach (string version in new[] { "glsl-1.10", "glsl-1.20", "glsl-es-1.00" })
        {
            string vertex = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Vertex, version);
            string pixel = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel, version);
            Assert.Contains("\nattribute vec3 in_Position;\nattribute vec2 in_UV;\nattribute vec4 in_Color;\nvarying vec2 io_TEXCOORD0;\nvarying vec4 io_COLOR0;\n", vertex);
            Assert.Contains("\nuniform mat4 WorldViewProjection;\n", vertex);
            Assert.Contains("\nuniform vec4 Tint;\nuniform float Fade;\n", pixel);
            Assert.Contains("\nvarying vec2 io_TEXCOORD0;\nvarying vec4 io_COLOR0;\n", pixel);
            Assert.Contains("    gl_FragColor = Pixel(stage_input);\n", pixel);
            Assert.Contains("texture2D(Diffuse, input_.UV)", pixel);
            Assert.All(new[] { vertex, pixel }, source => Assert.DoesNotContain("layout", source));
            Assert.All(new[] { vertex, pixel }, source => Assert.DoesNotContain("Globals", source));

            // Without a block the constants have no slot; where each lies in the bytes a program keeps them in, the metadata still says.
            ShaderMetadata metadata = GlslTestEnvironment.Metadata("Simple", "Simple", version);
            Assert.Equal(-1, metadata.ConstantsSlot);
            Assert.Equal(96, metadata.ConstantsSize);
            Assert.Equal(new[] { 0, 1, 2 }, metadata.VertexInputs.Select(input => input.Location));
        }

        // GLSL 1.30: in and out, a color under its own name, the functions of textures without the kind in their names; still no block and no numbers.
        string vertex130 = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Vertex, "glsl-1.30");
        string pixel130 = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel, "glsl-1.30");
        Assert.StartsWith("#version 130\n", vertex130);
        Assert.Contains("\nin vec3 in_Position;\nin vec2 in_UV;\nin vec4 in_Color;\nout vec2 io_TEXCOORD0;\nout vec4 io_COLOR0;\n", vertex130);
        Assert.Contains("\nuniform vec4 Tint;\nuniform float Fade;\n", pixel130);
        Assert.Contains("\nout vec4 out_Target;\n", pixel130);
        Assert.Contains("texture(Diffuse, input_.UV)", pixel130);
        Assert.DoesNotContain("layout", vertex130 + pixel130);
        Assert.Equal(-1, GlslTestEnvironment.Metadata("Simple", "Simple", "glsl-1.30").ConstantsSlot);

        // GLSL 1.40 and 1.50: the blocks of every later version, and still no numbers in the source.
        foreach (string version in new[] { "glsl-1.40", "glsl-1.50" })
        {
            string vertex = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Vertex, version);
            string pixel = GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel, version);
            Assert.StartsWith(version == "glsl-1.40" ? "#version 140\n" : "#version 150 core\n", vertex);
            Assert.Contains("\nlayout(std140, row_major) uniform Globals\n", vertex);
            Assert.Contains("\nin vec3 in_Position;\n", vertex);
            Assert.Contains("\nout vec4 out_Target;\n", pixel);
            Assert.DoesNotContain("layout(location", vertex + pixel);
            Assert.Equal(0, GlslTestEnvironment.Metadata("Simple", "Simple", version).ConstantsSlot);
        }
    }

    [Fact]
    public void The_oldest_versions_write_what_they_have_no_word_for()
    {
        // Several colors: gl_FragData, which GLSL ES 1.00 has one element of.
        string colors = GlslTestEnvironment.Source("Features", "Features", ShaderStage.Pixel, "glsl-1.10");
        Assert.Contains("    gl_FragData[0] = stage_output.Color;\n    gl_FragData[1] = stage_output.Bright;\n", colors);

        // A buffer of constants is a uniform of its struct, under the name of the buffer.
        Assert.Contains("\nuniform Scene_2 Scene;\nuniform Light Lamp;\n", colors);
        ShaderMetadata metadata = GlslTestEnvironment.Metadata("Features", "Features", "glsl-1.10");
        Assert.Contains(metadata.ConstantBuffers, buffer => buffer.Name == "Scene");

        // An array is no value before GLSL 1.20 and GLSL ES 3.00: a local is declared and then set element by element, and so is a struct that holds one.
        foreach (string version in new[] { "glsl-1.10", "glsl-es-1.00" })
        {
            string locals = GlslTestEnvironment.Source("Locals", "Locals", ShaderStage.Pixel, version);
            Assert.Contains("    float weights[3];\n    weights[0] = 0.25;\n    weights[1] = 0.5;\n    weights[2] = 0.25;\n", locals);
            Assert.Contains("    Kernel kernel;\n    kernel.Weights[0] = 0.0;\n    kernel.Weights[1] = 0.0;\n    kernel.Weights[2] = 0.0;\n    kernel.Scale = Gain;\n", locals);
            Assert.DoesNotContain("float[3](", locals);
        }
        Assert.Contains("float[3](0.25, 0.5, 0.25)", GlslTestEnvironment.Source("Locals", "Locals", ShaderStage.Pixel, "glsl-1.20"));

        // The remainder of two floats as C# has it, without the function that cuts a number off, which is of GLSL 1.30.
        string language = GlslTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel, "glsl-1.20");
        Assert.Contains("    float q = x / y;\n    return x - y * (sign(q) * floor(abs(q)));\n", language);
        Assert.DoesNotContain("trunc(", language);
        string newer = GlslTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel, "glsl-1.30");
        Assert.Contains("    return x - y * trunc(x / y);\n", newer);

        // "a & b" and "a | b" of two bools compute both sides: with the bits of integers where the version has them, with a product and a sum where not.
        Assert.Contains("(int((int(found > 0.0) * int(limit > 0.0)) != 0) + int(n > 2)) != 0;", language);
        Assert.Contains("(int((int(found > 0.0) & int(limit > 0.0)) != 0) | int(n > 2)) != 0;", newer);

        // GLSL ES 1.00 names the precision in both stages alike, the highest the pixel stage of the hardware has.
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            string source = GlslTestEnvironment.Source("Simple", "Simple", stage, "glsl-es-1.00");
            Assert.StartsWith("#version 100\n", source);
            Assert.Contains("#ifdef GL_FRAGMENT_PRECISION_HIGH\nprecision highp float;\nprecision highp int;\n", source);
            Assert.Contains("#else\nprecision mediump float;\nprecision mediump int;\n", source);
        }
        Assert.DoesNotContain("precision", GlslTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel, "glsl-1.10"));

        // A loop that runs once, which a function with several returns is written as, is a "for" with constants in GLSL ES
        // 1.00: the one loop its specification makes every hardware compile (appendix A). The other versions have a "do".
        Assert.Contains("for (int once = 0; once < 1; once++)", GlslTestEnvironment.Source("Features", "Features", ShaderStage.Pixel, "glsl-es-1.00"));
        Assert.DoesNotContain("int once", GlslTestEnvironment.Source("Features", "Features", ShaderStage.Pixel, "glsl-1.10"));
    }

    [Fact]
    public void The_oldest_versions_refuse_what_they_lack()
    {
        const string project = "GlslDiagnostics/OldVersions";
        Match version = VersionLine.Match(File.ReadLines(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs")).First());
        Assert.True(version.Success);
        Assert.Equal("glsl-1.10", version.Groups["name"].Value);
        AssertReportsExactly(project, "glsl-1.10");

        AssertReports(project, "glsl-1.10", "CS2X1054", "'uint' needs GLSL 1.30 or GLSL ES 3.00 (before them GLSL has no unsigned integer), and the shaders are built for GLSL 1.10");
        AssertReports(project, "glsl-1.10", "CS2X1054", "'Float3x4' needs GLSL 1.20 or GLSL ES 3.00");
        AssertReports(project, "glsl-1.10", "CS2X1054", "'Float3x3.explicit operator Float3x3(Float4x4)' needs GLSL 1.20 or GLSL ES 1.00");
        AssertReports(project, "glsl-1.10", "CS2X1054", "Returning the struct 'Kernel', which has an array in it, needs GLSL 1.20 or GLSL ES 3.00");
        AssertReports(project, "glsl-1.10", "CS2X1054", "Copying the struct 'Kernel', which has an array in it, needs GLSL 1.20 or GLSL ES 3.00");
        AssertReports(project, "glsl-1.10", "CS2X1054", "A constant that is not a number, or is one without an end, needs GLSL 3.30 or GLSL ES 3.00");
        // What an extension of GLSL gives the version is no error of the analyzer: the build reports it where it writes,
        // with the name of the extension (An_old_version_refuses_what_an_extension_of_GLSL_gives_until_it_is_named).
        GlslCompileResult first = GlslTestEnvironment.Transpile(project, "glsl-1.10");
        Assert.DoesNotContain(first.Diagnostics, diagnostic => diagnostic.Message.Contains("SampleLevel", StringComparison.Ordinal) || diagnostic.Message.Contains("operator on the bits", StringComparison.Ordinal));
        AssertReports(project, "glsl-1.10", "CS2X1054", "'Shader.Determinant(Float4x4)' needs GLSL 1.50 or GLSL ES 3.00");

        // GLSL ES 1.00 makes a matrix of a matrix, and has the slope of a value only as an extension, which the analyzer
        // leaves to the build. No extension gives it the operators of bits.
        GlslCompileResult es = GlslTestEnvironment.Transpile(project, "glsl-es-1.00");
        Assert.DoesNotContain(es.Diagnostics, diagnostic => diagnostic.Message.Contains("explicit operator", StringComparison.Ordinal));
        Assert.DoesNotContain(es.Diagnostics, diagnostic => diagnostic.Message.Contains("Ddx", StringComparison.Ordinal) || diagnostic.Message.Contains("SampleLevel", StringComparison.Ordinal));
        AssertReports(project, "glsl-es-1.00", "CS2X1054", "An operator on the bits of an integer (&, |, ^, ~, <<, >>) needs GLSL 1.30 or GLSL ES 3.00");

        // GLSL 1.20 has arrays as values and every shape of matrix; 1.30 the integers with bits and the newer functions.
        GlslCompileResult second = GlslTestEnvironment.Transpile(project, "glsl-1.20");
        Assert.DoesNotContain(second.Diagnostics, diagnostic => diagnostic.Message.Contains("Kernel", StringComparison.Ordinal) || diagnostic.Message.Contains("Float3x4", StringComparison.Ordinal) || diagnostic.Message.Contains("Transpose", StringComparison.Ordinal));
        AssertReports(project, "glsl-1.20", "CS2X1054", "'uint' needs GLSL 1.30 or GLSL ES 3.00");
        Assert.Equal(new[] { 57, 75 }, GlslTestEnvironment.Transpile(project, "glsl-1.30").Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Line).OrderBy(line => line));
        Assert.Equal(new[] { 75 }, GlslTestEnvironment.Transpile(project, "glsl-1.50").Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Line));
        Assert.True(GlslTestEnvironment.Transpile(project, "glsl-3.30").Success);
        Assert.True(GlslTestEnvironment.Transpile(project, "glsl-es-3.00").Success);
    }

    [Fact]
    public void The_symbols_of_a_build_name_the_language_and_the_version()
    {
        IReadOnlyDictionary<string, bool> desktop = GlslEmitter.BuildSymbols(new GlslEmitterOptions { Version = GlslTestEnvironment.Find("glsl-4.10") });
        Assert.True(desktop["CS2X_GLSL"]);
        Assert.False(desktop["CS2X_GLSL_ES"]);
        Assert.True(desktop["CS2X_GLSL_4_10"]);
        Assert.False(desktop["CS2X_GLSL_4_00"]);
        Assert.True(desktop["CS2X_GLSL_3_30_OR_GREATER"]);
        Assert.True(desktop["CS2X_GLSL_4_10_OR_GREATER"]);
        Assert.False(desktop["CS2X_GLSL_4_20_OR_GREATER"]);
        Assert.False(desktop["CS2X_GLSL_ES_3_00_OR_GREATER"]);

        // GLSL ES is a language of its own: a build for it is no build for a version of GLSL.
        IReadOnlyDictionary<string, bool> es = GlslEmitter.BuildSymbols(new GlslEmitterOptions { Version = GlslTestEnvironment.Find("glsl-es-3.10") });
        Assert.True(es["CS2X_GLSL"]);
        Assert.True(es["CS2X_GLSL_ES"]);
        Assert.True(es["CS2X_GLSL_ES_3_10"]);
        Assert.True(es["CS2X_GLSL_ES_3_00_OR_GREATER"]);
        Assert.False(es["CS2X_GLSL_ES_3_20_OR_GREATER"]);
        Assert.False(es["CS2X_GLSL_3_30_OR_GREATER"]);
    }

    [Fact]
    public void A_version_symbol_chooses_what_is_compiled()
    {
        // The test shader Language has a double where the version has one, and a float where it has none.
        Assert.Contains("double", GlslTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel, "glsl-4.00"));
        Assert.DoesNotContain("double", GlslTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel, "glsl-3.30"));
        Assert.DoesNotContain("double", GlslTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel, "glsl-es-3.20"));
    }

    // ---------------------------------------------------------------------------------------------
    // What is refused
    // ---------------------------------------------------------------------------------------------

    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);
    private static readonly Regex VersionLine = new(@"^//\s*version:\s*(?<name>\S+)\s*$", RegexOptions.Compiled);

    /// <summary>
    /// A project CS2X must refuse: a line that must be reported ends with "// expect: ID [ID...]".
    /// The test fails when an expected error is missing and when an error is reported anywhere
    /// else.
    /// </summary>
    private static void AssertReportsExactly(string project, string version)
    {
        string file = Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs");
        string[] lines = File.ReadAllLines(file);
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)) expected.Add($"line {i + 1}: {id}");
        }
        Assert.True(expected.Count > 0, $"{project} has no '// expect:' comments.");

        GlslCompileResult result = GlslTestEnvironment.Transpile(project, version);
        var actual = new SortedSet<string>(StringComparer.Ordinal);
        foreach (CompilerDiagnostic diagnostic in result.Diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            bool inFile = diagnostic.File != null && string.Equals(Path.GetFullPath(diagnostic.File), file, StringComparison.OrdinalIgnoreCase);
            actual.Add(inFile ? $"line {diagnostic.Line}: {diagnostic.Id}" : $"{diagnostic.File}({diagnostic.Line}): {diagnostic.Id}");
        }
        Assert.True(expected.SetEquals(actual), $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\nAll diagnostics:\n{string.Join("\n", result.Diagnostics)}");
        Assert.Null(result.Emit);
    }

    private static void AssertReports(string project, string version, string id, string message)
    {
        GlslCompileResult result = GlslTestEnvironment.Transpile(project, version);
        Assert.True(result.Diagnostics.Any(diagnostic => diagnostic.IsError && diagnostic.Id == id && diagnostic.Message.Contains(message, StringComparison.Ordinal)),
            $"No error {id} with '{message}' among:\n{string.Join("\n", result.Diagnostics)}");
    }

    [Fact]
    public void The_version_decides_what_is_refused()
    {
        const string project = "GlslDiagnostics/Versions";
        Match version = VersionLine.Match(File.ReadLines(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs")).First());
        Assert.True(version.Success);
        AssertReportsExactly(project, version.Groups["name"].Value);

        AssertReports(project, "glsl-3.30", "CS2X1054", "'double' needs GLSL 4.00 (no version of GLSL ES has it), and the shaders are built for GLSL 3.30");
        AssertReports(project, "glsl-3.30", "CS2X1054", "'Shader.CountBits(uint)' needs GLSL 4.00 or GLSL ES 3.10, and the shaders are built for GLSL 3.30");
        AssertReports(project, "glsl-3.30", "CS2X1055", "Type 'long' is not supported by the CS2X GLSL target: GLSL has no integer of 64 bits; use int or uint");
        AssertReports(project, "glsl-3.30", "CS2X1055", "Type 'ulong' is not supported by the CS2X GLSL target: GLSL has no integer of 64 bits; use int or uint");

        // GLSL 4.00 has the double and the functions of bits; the integers of 64 bits no version has.
        foreach (string newer in new[] { "glsl-4.00", "glsl-4.60" })
        {
            GlslCompileResult result = GlslTestEnvironment.Transpile(project, newer);
            Assert.Equal(new[] { "CS2X1055" }, result.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Id).Distinct());
        }

        // GLSL ES has the functions of bits from 3.10 on, and no double in any version.
        AssertReports(project, "glsl-es-3.00", "CS2X1054", "'Shader.CountBits(uint)' needs GLSL 4.00 or GLSL ES 3.10, and the shaders are built for GLSL ES 3.00");
        GlslCompileResult es = GlslTestEnvironment.Transpile(project, "glsl-es-3.20");
        Assert.DoesNotContain(es.Diagnostics, diagnostic => diagnostic.Message.Contains("CountBits", StringComparison.Ordinal) || diagnostic.Message.Contains("FirstBit", StringComparison.Ordinal));
        AssertReports(project, "glsl-es-3.20", "CS2X1054", "'double' needs GLSL 4.00 (no version of GLSL ES has it), and the shaders are built for GLSL ES 3.20");
    }

    /// <summary>The projects the HLSL target refuses for what a shader is, which is the same for GLSL: the same lines, with the same errors.</summary>
    [Theory]
    [InlineData("Arrays")]
    [InlineData("Signatures")]
    [InlineData("Stages")]
    [InlineData("Statements")]
    public void What_no_shader_can_be_is_refused_as_the_HLSL_target_refuses_it(string name)
    {
        foreach (string version in new[] { "glsl-3.30", "glsl-es-3.00", "glsl-4.60" }) AssertReportsExactly("Diagnostics/" + name, version);
    }

    /// <summary>What a compute function cannot be, in the versions that have one: the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_compute_function_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "glsl-4.30", "glsl-es-3.10", "glsl-4.60" }) AssertReportsExactly("Diagnostics/Compute", version);
    }

    /// <summary>
    /// What a geometry function cannot be, in the versions that have one: the lines the HLSL target reports, with the same errors.
    /// GLSL ES 3.10 has one by an extension the build names, so the analyzer reports there what it reports for the other versions.
    /// </summary>
    [Fact]
    public void What_no_geometry_function_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "glsl-1.50", "glsl-es-3.10", "glsl-es-3.20", "glsl-4.60" }) AssertReportsExactly("Diagnostics/Geometry", version);
    }

    /// <summary>
    /// What a hull function, a patch constant function and a domain function cannot be, in the versions that have them: the lines the HLSL target reports, with the same errors.
    /// GLSL ES 3.10 has them by an extension the build names, so the analyzer reports there what it reports for the other versions.
    /// (One shader of the project has a compute function beside them, which GLSL has from 4.30 on.)
    /// </summary>
    [Fact]
    public void What_no_hull_and_no_domain_function_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "glsl-4.30", "glsl-es-3.10", "glsl-es-3.20", "glsl-4.60" }) AssertReportsExactly("Diagnostics/Tessellation", version);
    }

    /// <summary>What a mesh function and an amplification function cannot be, in the versions that have them (GLSL 4.50 and 4.60; GLSL ES has none): the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_mesh_and_no_amplification_function_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "glsl-4.50", "glsl-4.60" }) AssertReportsExactly("Diagnostics/Mesh", version);
    }

    /// <summary>What a ray query and the scene rays are traced in cannot be, in the version that has them (GLSL 4.60): the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_ray_query_and_no_scene_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        AssertReportsExactly("Diagnostics/RayQuery", "glsl-4.60");
    }

    /// <summary>What a function of a stage of ray tracing cannot be, in the version that has them (GLSL 4.60): the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_function_of_a_stage_of_ray_tracing_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        AssertReportsExactly("Diagnostics/RayTracing", "glsl-4.60");
    }

    /// <summary>What a buffer of elements and a texture that is written cannot be, in the versions that have them: the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_buffer_and_no_written_texture_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "glsl-4.30", "glsl-4.60", "glsl-es-3.10" }) AssertReportsExactly("Diagnostics/Buffers", version);
    }

    /// <summary>
    /// A member that says what it is in HLSL and in the Metal Shading Language alone has no name
    /// in GLSL: a build for GLSL reads [Glsl], and [Native] where a member has none.
    /// </summary>
    [Fact]
    public void A_name_for_the_other_languages_alone_is_no_name()
    {
        foreach (string version in new[] { "glsl-1.10", "glsl-3.30", "glsl-es-3.00" }) AssertReportsExactly("GlslDiagnostics/NativeNames", version);
        AssertReports("GlslDiagnostics/NativeNames", "glsl-3.30", "CS2X1040",
            "'Names.Other(float)' is extern and has neither a [CS2X.Glsl(\"...\")] nor a [CS2X.Native(\"...\")] attribute, so the CS2X GLSL target has nothing to write for it: name what it is in GLSL with [CS2X.Glsl], or in every shader language with [CS2X.Native], or give it a body");
        AssertReports("GlslDiagnostics/NativeNames", "glsl-3.30", "CS2X1041", "give the type a [CS2X.Glsl(\"...\")] or a [CS2X.Native(\"...\")] attribute that names what it is in GLSL");
    }

    [Fact]
    public void The_errors_name_GLSL()
    {
        AssertReports("Diagnostics/Classes", "glsl-3.30", "CS2X1050", "the CS2X GLSL target has a class only as a shader");
        AssertReports("Diagnostics/Statements", "glsl-3.30", "CS2X1052", "'try' is not supported by the CS2X GLSL target: a shader has no exceptions");
        AssertReports("Diagnostics/Statements", "glsl-3.30", "CS2X1053", "'Ping' calls itself (through Pong): GLSL has no recursion");
        AssertReports("Diagnostics/Signatures", "glsl-3.30", "CS2X1055", "Type 'float[]' is not supported by the CS2X GLSL target: an array cannot be the type of a parameter");
    }

    [Fact]
    public void A_project_without_a_marked_shader_has_nothing_to_write()
    {
        GlslCompileResult result = GlslTestEnvironment.Transpile("Unmarked");
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, error.Id);
        Assert.Contains("has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit]", error.Message);
        Assert.Null(result.Emit);
    }

    [Fact]
    public void A_texture_read_with_two_samplers_is_one_for_Vulkan_and_refused_for_OpenGL()
    {
        const string project = "Simple-two-samplers";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line
            .Replace("public SamplerState Linear;", "public SamplerState Linear; public SamplerState Point;")
            .Replace("return Lerp(color, Tint, Fade);", "return Lerp(color, Diffuse.Sample(Point, input.UV), Fade);"));

        // OpenGL has the sampler in the texture ("sampler2D"), so a texture is read with one.
        GlslCompileResult openGl = GlslTestEnvironment.Transpile(project);
        CompilerDiagnostic error = Assert.Single(openGl.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, error.Id);
        Assert.Contains("the texture 'Diffuse' is read with the sampler 'Point' and with 'Linear'. GLSL for OpenGL has one sampler for each texture.", error.Message);

        // Vulkan has the two apart, as HLSL does.
        string vulkan = GlslTestEnvironment.Source(project, "Simple", ShaderStage.Pixel, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        Assert.Contains("texture(sampler2D(Diffuse, Linear), input_.UV)", vulkan);
        Assert.Contains("texture(sampler2D(Diffuse, Point), input_.UV)", vulkan);
    }

    [Fact]
    public void Only_a_pixel_function_discards()
    {
        // Clip and Discard are the statement "discard" of GLSL, which the compilers take in a pixel function.
        const string discards = "Simple-discards";
        HlslTestEnvironment.ChangedProject("Simple", discards, line => line.Replace("return Lerp(color, Tint, Fade);",
            "Clip(color.W - 0.5f); Clip(color.XY); if (Fade > 2f) Discard(); float s; float c; SinCos(color.X + Fade, out s, out c); return Lerp(color, Tint, Fade * s * c);"));
        foreach (string version in new[] { "glsl-3.30", "glsl-es-3.00" })
        {
            string pixel = GlslTestEnvironment.Source(discards, "Simple", ShaderStage.Pixel, version);
            Assert.Contains("    if ((color.w - 0.5) < 0.0) discard;\n", pixel);
            Assert.Contains("    if (any(lessThan(color.xy, vec2(0.0)))) discard;\n", pixel);
            Assert.Contains("        discard;\n", pixel);

            // What GLSL has no function for is a function of the shader: an argument is computed once, and "out" is "out".
            Assert.Contains("void cs2x_SinCos(float x1, out float x2, out float x3)\n{\n    x2 = sin(x1);\n    x3 = cos(x1);\n}\n", pixel);
            Assert.Contains("    cs2x_SinCos(color.x + Fade, s, c);\n", pixel);
            GlslBuildResult built = GlslTestEnvironment.Build(discards, version);
            Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        }
        GlProgramResult linked = GlslTestEnvironment.WithDriver(GlslTestEnvironment.Find("glsl-3.30"), driver =>
        {
            GlslShaderOutput shader = GlslTestEnvironment.Shader(discards, "Simple");
            return driver.Build(shader.Sources[0].Text, shader.Sources[1].Text);
        });
        Assert.Null(linked.Error);

        const string project = "Simple-clip-in-vertex";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line.Replace("output.UV = input.UV;", "output.UV = input.UV; Clip(input.UV.X);"));
        GlslCompileResult result = GlslTestEnvironment.Transpile(project);
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, error.Id);
        Assert.Contains("a pixel is discarded (Discard, Clip) in what the vertex function calls. Only a pixel function can discard.", error.Message);
    }

    [Fact]
    public void A_pixel_function_reads_what_the_vertex_function_returns()
    {
        // The two structs of InterstageMixed have the same values in another order: OpenGL hands each over by its name.
        string vertex = GlslTestEnvironment.Source("InterstageMixed", "Mixed", ShaderStage.Vertex);
        string pixel = GlslTestEnvironment.Source("InterstageMixed", "Mixed", ShaderStage.Pixel);
        foreach (Match written in Regex.Matches(vertex, @"^out (?<type>\w+) (?<name>io_\w+);$", RegexOptions.Multiline))
        {
            Assert.Contains($"in {written.Groups["type"].Value} {written.Groups["name"].Value};", pixel);
        }
        Assert.NotEmpty(Regex.Matches(pixel, @"^in \w+ io_\w+;$", RegexOptions.Multiline));

        const string project = "Interstage-missing";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line.Replace("public SimplePixel Vertex(SimpleVertex input)", "public SimpleOther Vertex(SimpleVertex input)").Replace("SimplePixel output;", "SimpleOther output;")
            .Replace("namespace Demo", "namespace Demo { [CS2X.VertexOutPixelIn] public struct SimpleOther { [CS2X.Position] public CS2X.Float4 Position; [CS2X.TexCoord(3)] public CS2X.Float2 UV; [CS2X.Color] public CS2X.Float4 Color; } } namespace Demo"));
        GlslCompileResult result = GlslTestEnvironment.Transpile(project);
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(GlslCompiler.EmitErrorId, error.Id);
        Assert.Contains("the pixel function reads 'UV' (TEXCOORD0), which the vertex function does not return.", error.Message);
    }

    // ---------------------------------------------------------------------------------------------
    // The extensions (--target-extension): what GLSL ES 1.00 leaves to the graphics hardware
    // ---------------------------------------------------------------------------------------------

    private static readonly Regex Limit = new(@"//\s*limit:\s*(?<names>[a-z\- ]+?)\s*$", RegexOptions.Compiled);
    private static readonly Regex Hint = new(@"or add '--target-extension (?<name>[a-z\-]+)', which builds it as it is, for the hardware that takes it\.$", RegexOptions.Compiled);

    /// <summary>
    /// Appendix A of the GLSL ES 1.00 specification lists what OpenGL ES 2.0 hardware may refuse
    /// of the language. A build for that version has only what every hardware runs, and each
    /// thing the appendix leaves open is an extension that is off until it is named: every line
    /// of GlesLimits/Refused marked "limit:" is an error of a build without the extension the
    /// mark names, once for each time it names it, with the line, and no other line is.
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("gles-dynamic-loop")]
    [InlineData("gles-while-loop")]
    [InlineData("gles-dynamic-index")]
    [InlineData("gles-dynamic-loop,gles-while-loop")]
    [InlineData("gles-dynamic-loop,gles-dynamic-index")]
    [InlineData("gles-while-loop,gles-dynamic-index")]
    public void GLSL_ES_1_00_refuses_what_it_leaves_to_the_hardware_until_the_extension_is_named(string names)
    {
        const string project = "GlesLimits/Refused";
        string[] on = names.Split(',', StringSplitOptions.RemoveEmptyEntries);
        string file = Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs");
        string[] lines = File.ReadAllLines(file);
        var expected = new List<string>();
        var marked = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Limit.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string name in match.Groups["names"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                marked.Add(name);
                if (!on.Contains(name)) expected.Add($"line {i + 1}: {name}");
            }
        }
        // The project has every limit of GLSL ES 1.00 on some line.
        Assert.Equal(new[] { GlslExtensions.DynamicIndex, GlslExtensions.DynamicLoop, GlslExtensions.WhileLoop }, marked.OrderBy(name => name, StringComparer.Ordinal));
        Assert.NotEmpty(expected);

        GlslCompileResult result = GlslTestEnvironment.TranspileWith(project, GlslTestEnvironment.Es100, on);
        Assert.Null(result.Emit);
        var actual = new List<string>();
        foreach (CompilerDiagnostic diagnostic in result.Diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            Assert.Equal(GlslCompiler.EmitErrorId, diagnostic.Id);
            Assert.Equal(file, Path.GetFullPath(diagnostic.File!), ignoreCase: true);
            Assert.StartsWith("Shader 'Limits.Refused': in 'Refused.", diagnostic.Message);
            Assert.Contains("appendix A of its specification", diagnostic.Message);
            Match hint = Hint.Match(diagnostic.Message);
            Assert.True(hint.Success, diagnostic.Message);
            actual.Add($"line {diagnostic.Line}: {hint.Groups["name"].Value}");
        }
        expected.Sort(StringComparer.Ordinal);
        actual.Sort(StringComparer.Ordinal);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GLSL_ES_1_00_says_what_it_refuses_and_which_extension_allows_it()
    {
        const string project = "GlesLimits/Refused";
        GlslCompileResult result = GlslTestEnvironment.TranspileWith(project, GlslTestEnvironment.Es100);
        string[] messages = result.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message).ToArray();

        const string loop = ". GLSL ES 1.00 makes graphics hardware run only a 'for' that counts to a constant (appendix A of its specification): one counter that is an int or a float, " +
            "declared in the header with a constant, compared there with a constant, stepped there by ++, --, += or -= a constant, and not changed in the body. " +
            "Write the loop that way with a 'break' in it, or add '--target-extension gles-dynamic-loop', which builds it as it is, for the hardware that takes it.";
        foreach (string why in new[]
        {
            "has a condition that is not its counter compared with a constant ('i < 4')",
            "starts its counter 'i' with a value that is no constant",
            "does not declare one counter in its header ('for (int i = 0; ...')",
            "does not step its counter with 'i++', 'i--', 'i += constant' or 'i -= constant' alone",
            "changes its counter 'i' in its body"
        })
        {
            Assert.Contains($"Shader 'Limits.Refused': in 'Refused.Loops': a 'for' loop {why}{loop}", messages);
        }

        foreach (string word in new[] { "while", "do" })
        {
            Assert.Contains($"Shader 'Limits.Refused': in 'Refused.Whiles': a '{word}' loop is used. GLSL ES 1.00 lets graphics hardware refuse 'while' and 'do' (appendix A of its specification): " +
                "the one loop every OpenGL ES 2.0 runs is a 'for' that counts to a constant. Write the loop as such a 'for' with a 'break' in it, " +
                "or add '--target-extension gles-while-loop', which builds it as it is, for the hardware that takes it.", messages);
        }

        const string index = "Use such an index, or add '--target-extension gles-dynamic-index', which builds it as it is, for the hardware that takes it.";
        Assert.Contains("Shader 'Limits.Refused': in 'Refused.Indexes': the index 'at + 1' is used, which is made of more than constants and counters of 'for' loops. " +
            "GLSL ES 1.00 lets graphics hardware refuse any other index of an array, a vector or a matrix, apart from one of a constant of the shader in a vertex function (appendix A of its specification). " + index, messages);
        // A constant of the shader takes any index in what the vertex function alone runs (OfVertex), and not in what the pixel function runs.
        Assert.Contains("Shader 'Limits.Refused': in 'Refused.OfBoth': the index 'Pick + 1' is used, which is made of more than constants and counters of 'for' loops, on a constant of the shader, in what the pixel function runs. " +
            "GLSL ES 1.00 makes graphics hardware take such an index of a uniform in a vertex function alone (appendix A of its specification). " + index, messages);
        Assert.DoesNotContain(messages, message => message.Contains("in 'Refused.OfVertex'", StringComparison.Ordinal));
    }

    [Fact]
    public void GLSL_ES_1_00_writes_what_it_leaves_to_the_hardware_as_it_is_with_the_extensions()
    {
        // The test projects are built with the extensions they need, GlesLimits/Refused with all of them (GlslTestEnvironment.Extensions).
        string pixel = GlslTestEnvironment.Source("GlesLimits/Refused", "Refused", ShaderStage.Pixel, GlslTestEnvironment.Es100);
        Assert.Contains("    for (int i = 0; i < Count; i++)\n", pixel);
        Assert.Contains("    for (n = 0; n < 4; n++)\n", pixel);
        Assert.Contains("    while (left > 0)\n", pixel);
        Assert.Contains("    do\n", pixel);
        Assert.Contains("    while (left < 2);\n", pixel);
        Assert.Contains("weights[Pick]", pixel);
        Assert.Contains("    float total = Table[Pick];\n", pixel);
        // The extensions are of CS2X and not of GLSL: the source names none.
        Assert.DoesNotContain("#extension", pixel);

        // Every other version has all of it always, and is written the same without a name.
        Assert.Contains("    while (left > 0)\n", GlslTestEnvironment.Source("GlesLimits/Refused", "Refused", ShaderStage.Pixel, "glsl-1.10"));
        Assert.Contains("    while (left > 0)\n", GlslTestEnvironment.Source("GlesLimits/Refused", "Refused", ShaderStage.Pixel, "glsl-es-3.00"));
    }

    [Fact]
    public void GLSL_ES_1_00_takes_the_loops_that_count_to_a_constant_without_an_extension()
    {
        // GlesLimits/Counted has no extension (GlslTestEnvironment.Extensions): every form of loop and index appendix A makes hardware take.
        Assert.Empty(GlslTestEnvironment.Extensions("GlesLimits/Counted", GlslTestEnvironment.Es100));
        string pixel = GlslTestEnvironment.Source("GlesLimits/Counted", "Counted", ShaderStage.Pixel, GlslTestEnvironment.Es100);
        Assert.Contains("    for (int i = 0; i < 3; i++)\n", pixel);
        Assert.Contains("    for (int i_2 = 2; i_2 >= 0; i_2--)\n", pixel);
        Assert.Contains("    for (int i_3 = 0; i_3 != 4; i_3 += 2)\n", pixel);
        Assert.Contains("    for (float f = 0.0; f <= 1.0; f += 0.5)\n", pixel);
        Assert.Contains("    for (int i_4 = 3; i_4 > 0; i_4 -= 1)\n", pixel);
        // "++i" is written as the specification has the step, "i++": nothing reads its value. The length of an array is its number.
        Assert.Contains("    for (int i_5 = 0; i_5 < 3; i_5++)\n", pixel);
        Assert.Contains("    for (int i_5 = 0; i_5 < 3; ++i_5)\n", GlslTestEnvironment.Source("GlesLimits/Counted", "Counted", ShaderStage.Pixel, "glsl-1.10"));
        // An index of constants and counters, and of a field the source has as "const".
        Assert.Contains("ViewProjection[i_5][j]) + mask[(i_5 + j) / 2];\n", pixel);
        Assert.Contains("weights[Sizes_Last]", pixel);
        // A constant of the shader with any index, in what the vertex function alone runs.
        string vertex = GlslTestEnvironment.Source("GlesLimits/Counted", "Counted", ShaderStage.Vertex, GlslTestEnvironment.Es100);
        Assert.Contains("    return ((Bones[bone] * position) * Table[Pick]) + (Bones[Pick][bone] * ViewProjection[bone].x);\n", vertex);
    }

    [Fact]
    public void An_extension_is_refused_for_a_version_that_leaves_nothing_off()
    {
        foreach (TargetExtension extension in GlslExtensions.All.Take(3))
        {
            Assert.Equal(new[] { GlslTestEnvironment.Es100 }, extension.Standards);
            var fits = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(GlslTestEnvironment.Es100) };
            fits.Extensions.Add(extension.Name.ToUpperInvariant());
            Assert.Null(GlslCompiler.CannotBuild(fits));

            foreach (string version in GlslTestEnvironment.Versions().Where(each => each != GlslTestEnvironment.Es100))
            {
                var options = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(version) };
                options.Extensions.Add(extension.Name);
                Assert.Equal($"extension '{extension.Name}' (--target-extension) is for glsl-es-1.00 alone, and the build is for {version}. It allows {extension.Description}: " +
                    "only the specification of GLSL ES 1.00 lets graphics hardware refuse that (its appendix A), and every other version of GLSL and of GLSL ES has it without an extension.",
                    GlslCompiler.CannotBuild(options));
            }
        }
        Assert.Equal(ShaderExtensionTests.GlslNames, GlslCompiler.Target.Extensions.Select(each => each.Name));

        var unknown = new GlslEmitterOptions { Version = GlslTestEnvironment.Find(GlslTestEnvironment.Es100) };
        unknown.Extensions.Add("gles-loops");
        Assert.Equal($"unknown extension 'gles-loops' (--target-extension). The extensions of the target glsl are: {string.Join(", ", ShaderExtensionTests.GlslNames)}.", GlslCompiler.CannotBuild(unknown));
    }
}

/// <summary>The names the GLSL emitter writes of its own that a test names.</summary>
internal static class GlslShaderWriterNames
{
    /// <summary>The uniform block of the constants that are in no constant buffer.</summary>
    public const string GlobalsBlock = "Globals";
}
