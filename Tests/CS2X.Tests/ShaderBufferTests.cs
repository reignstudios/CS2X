using System.Globalization;
using CS2X.Core;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The buffers of elements (<c>StructuredBuffer&lt;T&gt;</c>, <c>RWStructuredBuffer&lt;T&gt;</c>) and
/// the textures a shader writes (<c>RWTexture2D&lt;T&gt;</c> and its kind), for every shader target:
/// what is written of them, what the metadata says, and what each graphics API refuses.
///
/// Two projects have them. Tests/Shaders/Buffers reads buffers in a pixel function, which
/// every API but OpenGL ES lets it do. Tests/Shaders/BuffersWritten writes in a pixel
/// function, which Direct3D, OpenGL and Metal let it do. Where an element lies is asked of
/// the compilers: fxc and dxc here, the SPIR-V in <see cref="HlslVulkanTests"/> and
/// <see cref="GlslVulkanTests"/>, the OpenGL driver in <see cref="GlslTargetTests"/>, and
/// Metal in <see cref="MetalDeviceTests"/>, which also draws with a buffer.
/// </summary>
public class ShaderBufferTests
{
    private const string Read = "Buffers";
    private const string Written = "BuffersWritten";

    private static string Expected(string project, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)));
    }

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(Read, "hlsl-5.0")]
    [InlineData(Written, "hlsl-5.0")]
    public void The_HLSL_of_a_shader_with_buffers_is_the_expected_one(string project, string standard)
    {
        Assert.Equal(Expected(project, $"{project}.{standard}.hlsl"), HlslTestEnvironment.Source(project, project, standard));
    }

    [Theory]
    [InlineData(Read, "glsl-4.30", ShaderApi.OpenGL)]
    [InlineData(Read, "glsl-4.50", ShaderApi.Vulkan)]
    [InlineData(Written, "glsl-4.30", ShaderApi.OpenGL)]
    public void The_GLSL_of_a_shader_with_buffers_is_the_expected_one(string project, string version, ShaderApi api)
    {
        string name = $"{project}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}";
        Assert.Equal(Expected(project, name + ".vert"), GlslTestEnvironment.Source(project, project, ShaderStage.Vertex, version, api));
        Assert.Equal(Expected(project, name + ".frag"), GlslTestEnvironment.Source(project, project, ShaderStage.Pixel, version, api));
    }

    [Theory]
    [InlineData(Read)]
    [InlineData(Written)]
    public void The_Metal_source_of_a_shader_with_buffers_is_the_expected_one(string project)
    {
        Assert.Equal(Expected(project, $"{project}.msl-2.3.vert.metal"), MetalTestEnvironment.Source(project, project, ShaderStage.Vertex));
        Assert.Equal(Expected(project, $"{project}.msl-2.3.frag.metal"), MetalTestEnvironment.Source(project, project, ShaderStage.Pixel));
    }

    /// <summary>
    /// What the file of a shader says of its buffers and of the textures it writes: the slot,
    /// what a shader does with each, the format of a texture, and for a buffer how far its
    /// elements are apart and where each value of one lies. Direct3D 11 counts what a pixel
    /// function writes behind its color, Direct3D 12 from 0 (hlsl-5.1).
    /// </summary>
    [Theory]
    [InlineData(Read, "hlsl-5.0", ShaderApi.Direct3D)]
    [InlineData(Read, "hlsl-6.0", ShaderApi.Vulkan)]
    [InlineData(Written, "hlsl-5.0", ShaderApi.Direct3D)]
    [InlineData(Written, "hlsl-5.1", ShaderApi.Direct3D)]
    public void The_metadata_of_HLSL_says_what_the_buffers_are(string project, string standard, ShaderApi api)
    {
        string name = $"{project}.{standard}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.metadata.txt";
        Assert.Equal(Expected(project, name), ShaderText.Describe(HlslTestEnvironment.Metadata(project, project, standard, api)));
    }

    [Theory]
    [InlineData(Read, "glsl-4.30", ShaderApi.OpenGL)]
    [InlineData(Read, "glsl-4.50", ShaderApi.Vulkan)]
    [InlineData(Written, "glsl-4.30", ShaderApi.OpenGL)]
    public void The_metadata_of_GLSL_says_what_the_buffers_are(string project, string version, ShaderApi api)
    {
        string name = $"{project}.{version}{(api == ShaderApi.Vulkan ? ".vulkan" : "")}.metadata.txt";
        Assert.Equal(Expected(project, name), ShaderText.Describe(GlslTestEnvironment.Metadata(project, project, version, api)));
    }

    [Theory]
    [InlineData(Read)]
    [InlineData(Written)]
    public void The_metadata_of_Metal_says_what_the_buffers_are(string project)
    {
        Assert.Equal(Expected(project, $"{project}.msl-2.3.metadata.txt"), ShaderText.Describe(MetalTestEnvironment.Metadata(project, project)));
    }

    /// <summary>The file of a built shader has the same lists: they are written and read back (format version 5).</summary>
    [Fact]
    public void The_file_of_a_built_shader_has_its_buffers()
    {
        ShaderBinary binary = HlslTestEnvironment.Binary(Written, Written);
        Assert.Equal(Expected(Written, Written + ".hlsl-5.0.metadata.txt"), ShaderText.Describe(binary.Metadata));
        Assert.Equal(ShaderBinaryFormat.Version, binary.FormatVersion);
    }

    /// <summary>The same C# built as HLSL or as GLSL is one shader to a program that uses Vulkan: the buffers at the same bindings, with the same elements.</summary>
    [Fact]
    public void A_buffer_is_laid_out_for_Vulkan_by_GLSL_as_by_HLSL()
    {
        ShaderMetadata glsl = GlslTestEnvironment.Metadata(Read, Read, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        ShaderMetadata hlsl = HlslTestEnvironment.Metadata(Read, Read, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        Assert.NotEmpty(hlsl.Buffers);
        Assert.Equal(hlsl.Buffers.Select(buffer => (buffer.Name, buffer.Access, buffer.Stride, buffer.Slot, buffer.Set, buffer.Binding)),
            glsl.Buffers.Select(buffer => (buffer.Name, buffer.Access, buffer.Stride, buffer.Slot, buffer.Set, buffer.Binding)));
        foreach (ShaderBufferInfo buffer in glsl.Buffers)
        {
            Assert.Equal(hlsl.Buffers[hlsl.FindBuffer(buffer.Name)].Fields.Select(field => (field.Name, field.Type, field.Offset, field.Size, field.ArrayLength)),
                buffer.Fields.Select(field => (field.Name, field.Type, field.Offset, field.Size, field.ArrayLength)));
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Direct3D: what fxc and dxc report
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach (string project in new[] { Read, Written })
        {
            foreach (string standard in new[] { "hlsl-5.0", "hlsl-5.1", "hlsl-6.0" }) yield return new TheoryDataRow<string, string>(project, standard);
        }
    }

    /// <summary>
    /// Direct3D packs an element as C packs a struct of these types, which is neither the
    /// packing of a constant buffer nor std430: the compilers list one element of each buffer,
    /// and the metadata has every value where they have it, and the elements as far apart.
    /// </summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void An_element_is_where_the_compiler_places_it(string project, string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        ShaderMetadata metadata = HlslTestEnvironment.Metadata(project, project, standard);
        var compared = new HashSet<string>(StringComparer.Ordinal);
        foreach (ShaderStageInfo stage in metadata.Stages)
        {
            string listing = HlslTestEnvironment.Listing(project, project, standard, stage.Stage);
            string compiler = HlslTestEnvironment.IsDxcListing(listing) ? "dxc" : "fxc";
            IReadOnlyList<HlslTestEnvironment.ListedConstant> listed = HlslTestEnvironment.ListedElements(listing);
            foreach ((string name, int stride) in HlslTestEnvironment.ListedStrides(listing))
            {
                ShaderBufferInfo buffer = metadata.Buffers[metadata.FindBuffer(name)];
                Assert.True(stride == buffer.Stride, $"{name}: the elements are {stride} bytes apart to {compiler} and {buffer.Stride} in the metadata");

                // Of an array of structs the listing has the first element: the others follow at equal distances, and there are no values but these.
                int values = 0;
                foreach (HlslTestEnvironment.ListedConstant each in listed.Where(each => each.Buffer == name))
                {
                    ShaderConstant field = Assert.Single(buffer.Fields, candidate => candidate.Name == each.Name);
                    Assert.True(each.Offset == field.Offset, $"{name}, '{each.Name}': {compiler} has it at {each.Offset}, the metadata at {field.Offset}");
                    Assert.True(each.ArrayLength == field.ArrayLength, $"{name}, '{each.Name}': {compiler} has an array of {each.ArrayLength}, the metadata one of {field.ArrayLength}");
                    if (each.Size is int size) Assert.True(size == field.Size, $"{name}, '{each.Name}': {compiler} gives it {size} bytes, the metadata {field.Size}");
                    Assert.True(each.Lengths.Count <= 1, each.Name);
                    int count = each.Lengths.Count == 0 ? 1 : each.Lengths[0];
                    for (int index = 1; index < count; index++)
                    {
                        ShaderConstant next = Assert.Single(buffer.Fields, candidate => candidate.Name == each.Name.Replace("[0].", "[" + index.ToString(CultureInfo.InvariantCulture) + "]."));
                        ShaderConstant second = Assert.Single(buffer.Fields, candidate => candidate.Name == each.Name.Replace("[0].", "[1]."));
                        Assert.Equal(field.Offset + (index * (second.Offset - field.Offset)), next.Offset);
                    }
                    values += count;
                }
                Assert.True(values == buffer.Fields.Length, $"{name}: {compiler} lists {values} values of an element, and the metadata has {buffer.Fields.Length}");
                compared.Add(name);
            }
        }

        // Together the stages list every buffer a function uses.
        Assert.NotEmpty(metadata.Buffers);
        foreach (ShaderBufferInfo buffer in metadata.Buffers.Where(buffer => buffer.Stages != ShaderStages.None)) Assert.Contains(buffer.Name, compared);
    }

    /// <summary>
    /// A buffer that is read has a register of the textures (t), and what a shader writes, a
    /// buffer or a texture, one of its own kind (u): the slot of the metadata is that number,
    /// and a texture that is written has the kind and the numbers the compiler says.
    /// </summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_registers_are_those_the_compiler_reports(string project, string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        ShaderMetadata metadata = HlslTestEnvironment.Metadata(project, project, standard);
        foreach (ShaderStageInfo stage in metadata.Stages)
        {
            ShaderStages flag = stage.Stage == ShaderStage.Vertex ? ShaderStages.Vertex : ShaderStages.Pixel;
            string listing = HlslTestEnvironment.Listing(project, project, standard, stage.Stage);
            IReadOnlyDictionary<string, string> bound = HlslTestEnvironment.ListedBindings(listing);
            IReadOnlyDictionary<string, (string Numbers, string Kind)> written = HlslTestEnvironment.ListedWritten(listing);

            var expected = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (ShaderBufferInfo buffer in metadata.Buffers.Where(buffer => (buffer.Stages & flag) != 0))
            {
                expected.Add(buffer.Name, (buffer.Access == ShaderAccess.Read ? "t" : "u") + buffer.Slot.ToString(CultureInfo.InvariantCulture));
            }
            foreach (ShaderTextureInfo texture in metadata.Textures.Where(texture => (texture.Stages & flag) != 0))
            {
                expected.Add(texture.Name, (texture.Access == ShaderAccess.Read ? "t" : "u") + texture.Slot.ToString(CultureInfo.InvariantCulture));
            }
            var listed = new SortedDictionary<string, string>(bound.Where(each => each.Value[0] is 't' or 'u').ToDictionary(each => each.Key, each => each.Value), StringComparer.Ordinal);
            Assert.Equal(expected, listed);

            // What is written, and nothing else, is what the compiler lists as written.
            Assert.Equal(expected.Where(each => each.Value[0] == 'u').Select(each => each.Key), written.Keys.OrderBy(name => name, StringComparer.Ordinal));
            foreach (ShaderTextureInfo texture in metadata.Textures.Where(texture => (texture.Stages & flag) != 0 && texture.Access != ShaderAccess.Read))
            {
                (string numbers, string kind) = written[texture.Name];
                Assert.Equal((texture.Name, texture.Kind switch { ShaderTextureKind.Texture3D => "3d", ShaderTextureKind.Texture2DArray => "2darray", _ => "2d" }), (texture.Name, kind));

                // fxc says the type of a texel ("float4", "sint", "uint"), dxc the kind of its numbers ("f32", "i32", "u32").
                string format = texture.Format.ToString();
                bool one = format.StartsWith("R32", StringComparison.Ordinal);
                string scalar = format.EndsWith("UInt", StringComparison.Ordinal) ? "uint" : format.EndsWith("Int", StringComparison.Ordinal) ? "sint" : "float";
                string ofFxc = scalar + (one ? "" : "4");
                string ofDxc = scalar switch { "uint" => "u32", "sint" => "i32", _ => "f32" };
                Assert.True(numbers == ofFxc || numbers == ofDxc, $"{texture.Name}: the compiler says '{numbers}', and the metadata has the format {format}");
            }
            foreach (ShaderBufferInfo buffer in metadata.Buffers.Where(buffer => (buffer.Stages & flag) != 0 && buffer.Access != ShaderAccess.Read))
            {
                Assert.Equal((buffer.Name, "struct", "r/w"), (buffer.Name, written[buffer.Name].Numbers, written[buffer.Name].Kind));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compiler_takes_a_shader_with_buffers(string project, string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        ShaderBinary binary = HlslTestEnvironment.Binary(project, project, standard);
        Assert.Equal(2, binary.Programs.Length);
        Assert.All(binary.Programs, program => Assert.NotEmpty(program.Code));
    }

    // ---------------------------------------------------------------------------------------------
    // What each graphics API refuses
    // ---------------------------------------------------------------------------------------------

    /// <summary>A project of the tests with one line or more changed (<see cref="HlslTestEnvironment.ChangedProject"/>), under a name that says what was changed.</summary>
    private static string Changed(string project, string name, params (string Old, string New)[] changes)
    {
        string source = File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs"));
        foreach ((string old, string _) in changes) Assert.True(source.Contains(old, StringComparison.Ordinal), $"{project} has no '{old}'");
        HlslTestEnvironment.ChangedProject(project, name, line => changes.Aggregate(line, (text, change) => text.Replace(change.Old, change.New)));
        return name;
    }

    /// <summary>A vertex function that writes a texture.</summary>
    private static string VertexWrites() => Changed(Written, "Buffers-vertex-writes", ("output.UV = input.Position.XY;", "output.UV = input.Position.XY; Depths[new Int2(0, 0)] = 1f;"));

    /// <summary>A pixel function that writes eight things beside its color.</summary>
    private static string EightWritten() => Changed(Written, "Buffers-eight-written",
        ("public RWTexture2DArray<int> Layers;", "public RWTexture2DArray<int> Layers; public RWTexture2D<float> More;"),
        ("Count(new UInt2((uint)place.X, (uint)place.Y));", "Count(new UInt2((uint)place.X, (uint)place.Y)); More[place] = 1f;"));

    /// <summary>A texture of four numbers that is written and read.</summary>
    private static string FourNumbersRead() => Changed(Written, "Buffers-four-read", ("Half[place] = new Float4(old.Color, hit.Depth);", "Half[place] = Half[place] + new Float4(old.Color, hit.Depth);"));

    /// <summary>A vertex function that reads a buffer.</summary>
    private static string VertexReads() => Changed(Read, "Buffers-vertex-reads", ("output.UV = input.Position.XY;", "output.UV = input.Position.XY + Heights[0];"));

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

    [Fact]
    public void Direct3D_11_lets_no_vertex_function_write()
    {
        HlslRefuses(VertexWrites(), "hlsl-5.0", ShaderApi.Direct3D, "the vertex function uses the texture 'Depths', which a shader writes", "Direct3D 11 lets a pixel function write and no vertex function", "--target d3d-12");

        // Direct3D 12 does, which is what HLSL 5.1 is built for.
        HlslCompileResult newer = HlslTestEnvironment.Transpile(VertexWrites(), "hlsl-5.1");
        Assert.True(newer.Success, string.Join("\n", newer.Diagnostics));
        ShaderTextureInfo depths = Assert.Single(HlslTestEnvironment.Metadata(VertexWrites(), Written, "hlsl-5.1").Textures, texture => texture.Name == "Depths");
        Assert.Equal(ShaderStages.Vertex | ShaderStages.Pixel, depths.Stages);
    }

    [Fact]
    public void Direct3D_11_has_eight_slots_for_what_is_written_and_the_colors_have_the_first()
    {
        HlslRefuses(EightWritten(), "hlsl-5.0", ShaderApi.Direct3D, "'More' has slot 8 of what the shader writes", "Direct3D 11 has 8 of them (0 to 7), and the pixel function has the first one for its color", "--target d3d-12");

        // A slot a color has cannot be asked for.
        string asked = Changed(Written, "Buffers-slot-of-a-color", ("public RWTexture2D<float> Depths;", "[Slot(0)] public RWTexture2D<float> Depths;"));
        HlslRefuses(asked, "hlsl-5.0", ShaderApi.Direct3D, "'Depths' asks for slot 0, and the pixel function writes it and returns 1 color", "give 'Depths' slot 1 or a later one, or none");

        // Direct3D 12 has 64 slots and counts the colors apart: both are shaders of it.
        foreach (string project in new[] { EightWritten(), asked })
        {
            HlslCompileResult newer = HlslTestEnvironment.Transpile(project, "hlsl-5.1");
            Assert.True(newer.Success, string.Join("\n", newer.Diagnostics));
        }
        Assert.Equal(0, Assert.Single(HlslTestEnvironment.Metadata(asked, Written, "hlsl-5.1").Textures, texture => texture.Name == "Depths").Slot);
        Assert.Equal(7, Assert.Single(HlslTestEnvironment.Metadata(EightWritten(), Written, "hlsl-5.1").Textures, texture => texture.Name == "More").Slot);
    }

    [Theory]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void Direct3D_reads_a_texture_that_is_written_only_where_a_texel_is_one_number(string standard)
    {
        HlslRefuses(FourNumbersRead(), standard, ShaderApi.Direct3D, "a texel of the texture 'Half' is read, and the shader writes that texture", "Direct3D reads a texture that is written only where a texel is one number of 32 bits");
    }

    [Fact]
    public void Vulkan_promises_no_vertex_and_no_pixel_function_that_it_may_write()
    {
        HlslRefuses(Written, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the pixel function uses the buffer 'Hits', which a shader writes", "fragmentStoresAndAtomics", "A buffer the function only reads is a StructuredBuffer");
        GlslRefuses(Written, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the pixel function uses the buffer 'Hits', which a shader writes", "fragmentStoresAndAtomics", "A buffer the function only reads is a StructuredBuffer");

        // A vertex function that writes needs another feature of a device.
        string vertexAlone = Changed(Written, "Buffers-vertex-alone-writes", ("output.UV = input.Position.XY;", "output.UV = input.Position.XY; Hits[0] = Before[1];"), ("Hits[place.X] = hit;", ""), ("Hit old = Hits[0u];", "Hit old = hit;"));
        HlslRefuses(vertexAlone, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the vertex function uses the buffer 'Hits', which a shader writes", "vertexPipelineStoresAndAtomics");
        GlslRefuses(vertexAlone, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the vertex function uses the buffer 'Hits', which a shader writes", "vertexPipelineStoresAndAtomics");

        // A buffer that is read is for every function: a vertex function reads one too.
        Assert.True(HlslTestEnvironment.Transpile(VertexReads(), HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan).Success);
        GlslCompileResult glsl = GlslTestEnvironment.Transpile(VertexReads(), GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        Assert.True(glsl.Emit != null && !glsl.Diagnostics.Any(diagnostic => diagnostic.IsError), string.Join("\n", glsl.Diagnostics));
    }

    [Fact]
    public void OpenGL_promises_buffers_and_written_textures_to_a_pixel_function_alone()
    {
        GlslRefuses(VertexReads(), "glsl-4.30", ShaderApi.OpenGL, "the vertex function uses the buffer 'Heights'", "OpenGL promises", "to a pixel function and not to a vertex function", "GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS may be 0", "add '--target-extension opengl-vertex-storage'");
        GlslRefuses(VertexWrites(), "glsl-4.30", ShaderApi.OpenGL, "the vertex function uses the texture 'Depths'", "OpenGL promises", "to a pixel function and not to a vertex function", "GL_MAX_VERTEX_IMAGE_UNIFORMS may be 0", "add '--target-extension opengl-vertex-storage'");
    }

    /// <summary>A vertex function and a pixel function that each write a buffer, and a pixel function that writes a texture.</summary>
    private const string StoresSource = """
        using CS2X;

        namespace Demo
        {
            [VertexIn]
            public struct VertexInput
            {
                [Position] public Float3 Position;
            }

            [VertexOutPixelIn]
            public struct PixelInput
            {
                [Position] public Float4 Position;
                [TexCoord(0)] public Float2 UV;
            }

            public struct Hit
            {
                public Float3 Color;
                public float Depth;
            }

            [ShaderEmit]
            public class Stores : Shader
            {
                public StructuredBuffer<Hit> Before;
                public RWStructuredBuffer<Hit> Seen;
                public RWStructuredBuffer<Hit> Hits;
                public RWTexture2D<float> Depths;

                [Vertex]
                public PixelInput Vertex(VertexInput input)
                {
                    PixelInput output;
                    output.Position = new Float4(input.Position, 1f);
                    output.UV = input.Position.XY;
                    Seen[0] = Before[1];
                    return output;
                }

                [Pixel]
                public Float4 Pixel(PixelInput input)
                {
                    Int2 place = new Int2((int)input.Position.X, (int)input.Position.Y);
                    Hit hit = Before[place.X];
                    hit.Depth = Min(hit.Depth, Depths[place]);
                    Hits[place.X] = hit;
                    Depths[place] = hit.Depth;
                    return new Float4(hit.Color, 1f);
                }
            }
        }
        """;

    /// <summary>
    /// What a device may lack is built when the command line names it: a vertex and a pixel
    /// function of Vulkan that use what a shader writes ("vulkan-vertex-stores",
    /// "vulkan-fragment-stores": the features vertexPipelineStoresAndAtomics and
    /// fragmentStoresAndAtomics), and a vertex function of OpenGL with a buffer or a written
    /// texture ("opengl-vertex-storage": GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS and
    /// GL_MAX_VERTEX_IMAGE_UNIFORMS may be 0). Without a name the refusal says which one.
    /// </summary>
    [Fact]
    public void With_its_extension_a_vertex_and_a_pixel_function_use_what_a_shader_writes()
    {
        // The test environments build a project named "...-stores" with the names, and "...-vertex-stores" with the one of Vulkan for a vertex function alone.
        string named = HlslTestEnvironment.WrittenProject("Buffers-stores", StoresSource);
        HlslCompileResult hlsl = HlslTestEnvironment.Transpile(named, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        Assert.True(hlsl.Success, string.Join("\n", hlsl.Diagnostics));
        foreach ((string version, ShaderApi api) in new[] { (GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan), ("glsl-4.30", ShaderApi.OpenGL), ("glsl-4.60", ShaderApi.OpenGL) })
        {
            GlslCompileResult glsl = GlslTestEnvironment.Transpile(named, version, api);
            Assert.True(glsl.Emit != null && !glsl.Diagnostics.Any(diagnostic => diagnostic.IsError), version + ": " + string.Join("\n", glsl.Diagnostics));
        }
        // The metadata says which functions use each: the program asks the device for what they need.
        ShaderMetadata metadata = HlslTestEnvironment.Metadata(named, "Stores", HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        Assert.Equal(ShaderStages.Vertex, Assert.Single(metadata.Buffers, buffer => buffer.Name == "Seen").Stages);
        Assert.Equal(ShaderStages.Pixel, Assert.Single(metadata.Buffers, buffer => buffer.Name == "Hits").Stages);

        string unnamed = HlslTestEnvironment.WrittenProject("Buffers-unnamed", StoresSource);
        const string VertexHint = "To build it as it is, add '--target-extension vulkan-vertex-stores', which builds it for the devices that have the feature: the program has to ask the device for it.";
        const string PixelHint = "To build it as it is, add '--target-extension vulkan-fragment-stores', which builds it for the devices that have the feature: the program has to ask the device for it.";
        HlslRefuses(unnamed, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the vertex function uses the buffer 'Seen', which a shader writes", "vertexPipelineStoresAndAtomics", VertexHint);
        GlslRefuses(unnamed, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the vertex function uses the buffer 'Seen', which a shader writes", "vertexPipelineStoresAndAtomics", VertexHint);
        GlslRefuses(unnamed, "glsl-4.30", ShaderApi.OpenGL, "the vertex function uses the buffer 'Before'", "GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS may be 0", "To build it as it is, add '--target-extension opengl-vertex-storage', which builds it for the devices that have some: the program has to ask the device.");

        // Each feature has its own name: the one of a vertex function does not let a pixel function write.
        string vertexAlone = HlslTestEnvironment.WrittenProject("Buffers-vertex-stores", StoresSource);
        HlslRefuses(vertexAlone, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan, "the pixel function uses the buffer 'Hits', which a shader writes", "fragmentStoresAndAtomics", PixelHint);
        GlslRefuses(vertexAlone, GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan, "the pixel function uses the buffer 'Hits', which a shader writes", "fragmentStoresAndAtomics", PixelHint);

        // OpenGL ES has no name for it: a vertex and a pixel function have neither there.
        GlslRefuses(named, "glsl-es-3.10", ShaderApi.OpenGL, "the vertex function uses the buffer 'Before'", "OpenGL ES promises", "to a compute function alone");
    }

    /// <summary>
    /// The compilers take the shader that is built with the names: dxc and glslc write a SPIR-V
    /// module for each function, which spirv-val takes for Vulkan 1.0, and glslang reads the
    /// GLSL for OpenGL where the machine has it. No device has drawn with it.
    /// </summary>
    [Theory]
    [InlineData("hlsl")]
    [InlineData("glsl-vulkan")]
    [InlineData("glsl-opengl")]
    public void The_compilers_take_a_vertex_and_a_pixel_function_that_write(string build)
    {
        string project = HlslTestEnvironment.WrittenProject("Buffers-stores", StoresSource);
        ShaderBinary binary;
        if (build == "hlsl")
        {
            HlslTestEnvironment.SkipWithoutCompiler(HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
            binary = HlslTestEnvironment.Binary(project, "Stores", HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        }
        else if (build == "glsl-vulkan")
        {
            GlslTestEnvironment.SkipWithoutGlslc();
            binary = GlslTestEnvironment.Binary(project, "Stores", GlslTestEnvironment.VulkanVersionName, ShaderApi.Vulkan);
        }
        else
        {
            binary = GlslTestEnvironment.Binary(project, "Stores", "glsl-4.30");
        }
        Assert.True(binary.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(binary.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        if (build == "glsl-opengl") return;

        string? validator = GlslTestEnvironment.SdkTool("spirv-val");
        if (validator == null) return;
        string folder = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "stores-" + build);
        Directory.CreateDirectory(folder);
        foreach ((string name, byte[] code) in new[] { ("vertex", vertex), ("pixel", pixel) })
        {
            string file = Path.Combine(folder, name + ".spv");
            File.WriteAllBytes(file, code);
            ProcessResult valid = ProcessRunner.Run(validator, new[] { "--target-env", "vulkan1.0", file }, null, null, TimeSpan.FromMinutes(1));
            Assert.True(valid.Success, $"{build}, {name}: spirv-val says\n{valid.Output}");
        }
    }

    [Fact]
    public void OpenGL_promises_a_pixel_function_eight_buffers_and_eight_written_textures()
    {
        string nine = Changed(Read, "Buffers-nine-buffers",
            ("public StructuredBuffer<float> Heights;", "public StructuredBuffer<float> Heights; public StructuredBuffer<float> A1; public StructuredBuffer<float> A2; public StructuredBuffer<float> A3; public StructuredBuffer<float> A4; public StructuredBuffer<float> A5;"),
            ("float height = Heights[3]", "float height = Heights[3] + A1[0] + A2[0] + A3[0] + A4[0] + A5[0]"));
        GlslRefuses(nine, "glsl-4.30", ShaderApi.OpenGL, "the pixel function uses more than 8 buffers of elements ('A5' is one too many)", "OpenGL promises a pixel function 8");

        string slot = Changed(Read, "Buffers-slot-eight", ("[Slot(4)] public StructuredBuffer<Float3> Directions;", "[Slot(8)] public StructuredBuffer<Float3> Directions;"));
        GlslRefuses(slot, "glsl-4.30", ShaderApi.OpenGL, "'Directions' asks for slot 8", "OpenGL promises 8 binding points of shader storage blocks, so the slots are 0 to 7");

        // Direct3D and Metal have the room.
        Assert.True(HlslTestEnvironment.Transpile(nine, "hlsl-5.0").Success);
        Assert.True(HlslTestEnvironment.Transpile(slot, "hlsl-5.0").Success);
        MetalCompileResult metal = MetalTestEnvironment.Transpile(nine);
        Assert.True(metal.Emit != null && !metal.Diagnostics.Any(diagnostic => diagnostic.IsError), string.Join("\n", metal.Diagnostics));
    }

    [Theory]
    [InlineData("glsl-es-3.10")]
    [InlineData("glsl-es-3.20")]
    public void OpenGL_ES_promises_buffers_to_a_compute_function_alone(string version)
    {
        GlslRefuses(Read, version, ShaderApi.OpenGL, "the pixel function uses the buffer 'Particles'", "OpenGL ES promises", "to a compute function alone");

        // The same language for Vulkan reads them: every device of Vulkan has buffers for every function.
        GlslCompileResult vulkan = GlslTestEnvironment.Transpile(Read, version, ShaderApi.Vulkan);
        Assert.True(vulkan.Emit != null && !vulkan.Diagnostics.Any(diagnostic => diagnostic.IsError), string.Join("\n", vulkan.Diagnostics));
    }

    [Theory]
    [InlineData("glsl-4.20", "GLSL 4.30")]
    [InlineData("glsl-3.30", "GLSL 4.30")]
    [InlineData("glsl-es-3.00", "GLSL ES 3.10")]
    public void GLSL_has_buffers_of_elements_from_4_30_and_GLSL_ES_from_3_10(string version, string needs)
    {
        GlslCompileResult result = GlslTestEnvironment.Transpile(Read, version);
        Assert.Null(result.Emit);
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("StructuredBuffer", StringComparison.Ordinal) && diagnostic.Message.Contains(needs, StringComparison.Ordinal));
    }

    [Fact]
    public void A_vertex_function_of_Metal_writes_nothing()
    {
        MetalRefuses(VertexWrites(), MetalTestEnvironment.VersionName, "the vertex function uses the texture 'Depths', which a shader writes", "A vertex function of Metal that returns a position writes nothing");

        // It reads a buffer, in every version.
        foreach (string version in new[] { "msl-1.1", MetalTestEnvironment.VersionName })
        {
            MetalCompileResult reads = MetalTestEnvironment.Transpile(VertexReads(), version);
            Assert.True(reads.Emit != null && !reads.Diagnostics.Any(diagnostic => diagnostic.IsError), string.Join("\n", reads.Diagnostics));
        }
    }

    [Fact]
    public void A_pixel_function_of_Metal_writes_from_MSL_1_2_on()
    {
        // (The project also reads textures it writes, which MSL 1.1 has no word for: without that, what is refused is the writing.)
        MetalRefuses(Written, "msl-1.1", "MSL 1.1 has no texture that is read and written: MSL 1.2 is the first that has");
        string writesAlone = Changed(Written, "Buffers-writes-alone", ("hit.Depth = Min(hit.Depth, Depths[place]);", "hit.Depth = Min(hit.Depth, 1f);"), ("Counts[place] = Counts[place] + 1u;", "Counts[place] = 1u;"),
            ("Layers[new Int3(place.X, place.Y, 1)] = Layers[new Int3(place.X, place.Y, 0)] + 1;", "Layers[new Int3(place.X, place.Y, 1)] = 1;"));
        MetalRefuses(writesAlone, "msl-1.1", "the pixel function uses the buffer 'Hits', which a shader writes", "lets no pixel function write: MSL 1.2 is the first that does");
        foreach (string version in new[] { "msl-1.2", "msl-2.0", "msl-4.1" })
        {
            MetalCompileResult result = MetalTestEnvironment.Transpile(Written, version);
            Assert.True(result.Emit != null && !result.Diagnostics.Any(diagnostic => diagnostic.IsError), string.Join("\n", result.Diagnostics));
        }
    }

    /// <summary>
    /// Metal reads a texture that is written on every device only where a texel is one number:
    /// such a texture is read and written (<c>access::read_write</c>), one of four numbers
    /// written alone (<c>access::write</c>), and reading that one is refused.
    /// </summary>
    [Fact]
    public void Metal_reads_a_texture_that_is_written_only_where_a_texel_is_one_number()
    {
        MetalRefuses(FourNumbersRead(), MetalTestEnvironment.VersionName, "a texel of the texture 'Half' is read, and the shader writes that texture", "Metal reads a texture that is written on every device only where a texel is one number of 32 bits");

        ShaderMetadata metadata = MetalTestEnvironment.Metadata(Written, Written);
        var access = metadata.Textures.ToDictionary(texture => texture.Name, texture => texture.Access);
        Assert.Equal(ShaderAccess.ReadWrite, access["Depths"]);
        Assert.Equal(ShaderAccess.ReadWrite, access["Counts"]);
        Assert.Equal(ShaderAccess.ReadWrite, access["Layers"]);
        Assert.Equal(ShaderAccess.Write, access["Half"]);
        Assert.Equal(ShaderAccess.Write, access["Places"]);
        Assert.Equal(ShaderAccess.Write, access["Volume"]);

        string source = MetalTestEnvironment.Source(Written, Written, ShaderStage.Pixel);
        Assert.Contains("texture2d<float, access::read_write> Depths", source);
        Assert.Contains("texture2d<float, access::write> Half", source);
    }

    // ---------------------------------------------------------------------------------------------
    // The slots
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// What shares its slots differs between the APIs, and the metadata says the slot of each:
    /// Direct3D counts a buffer that is read with the textures, OpenGL the buffers by
    /// themselves, and Metal the buffers with the constant buffers. Tests/Shaders/Buffers
    /// has a texture at slot 0, a buffer that asks for slot 4, and three that ask for none.
    /// </summary>
    [Fact]
    public void The_slots_of_buffers_are_counted_as_each_API_counts_them()
    {
        static Dictionary<string, int> Slots(ShaderMetadata metadata) => metadata.Buffers.ToDictionary(buffer => buffer.Name, buffer => buffer.Slot);

        // Direct3D: the texture has t0, so the buffers have t1, t2 and t3 around the one that asked for t4.
        Dictionary<string, int> direct3D = Slots(HlslTestEnvironment.Metadata(Read, Read));
        Assert.Equal((1, 4, 2, 3), (direct3D["Particles"], direct3D["Directions"], direct3D["Bones"], direct3D["Heights"]));

        // OpenGL: the binding points of shader storage blocks are their own, so the first buffer has 0.
        Dictionary<string, int> openGL = Slots(GlslTestEnvironment.Metadata(Read, Read, "glsl-4.30"));
        Assert.Equal((0, 4, 1, 2), (openGL["Particles"], openGL["Directions"], openGL["Bones"], openGL["Heights"]));

        // Metal: the buffer of the loose constants is a buffer too, and has the lowest index nothing asked for.
        ShaderMetadata metal = MetalTestEnvironment.Metadata(Read, Read);
        Dictionary<string, int> ofMetal = Slots(metal);
        Assert.Equal(4, ofMetal["Directions"]);
        var indexes = new List<int>(ofMetal.Values) { metal.ConstantsSlot };
        indexes.Sort();
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, indexes);

        // Vulkan has one number for everything: the buffers follow the samplers, in the order of their slots.
        ShaderMetadata vulkan = HlslTestEnvironment.Metadata(Read, Read, HlslTestEnvironment.VulkanStandardName, ShaderApi.Vulkan);
        int last = Math.Max(vulkan.Samplers.Max(sampler => sampler.Binding), vulkan.Textures.Max(texture => texture.Binding));
        Assert.Equal(new[] { "Particles", "Bones", "Heights", "Directions" }, vulkan.Buffers.OrderBy(buffer => buffer.Binding).Select(buffer => buffer.Name));
        Assert.Equal(Enumerable.Range(last + 1, 4), vulkan.Buffers.Select(buffer => buffer.Binding).OrderBy(binding => binding));
    }
}
