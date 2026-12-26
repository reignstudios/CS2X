using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of CS2X.Shaders, the library that reads and writes the file of a shader (AGENTS.md,
/// "HLSL target"): one binary with a header, the metadata and the compiled program of each
/// stage. It knows no emitter and no shader language: a program fills in a ShaderBinaryDesc
/// with the library's own structures, the writer saves it, and the reader returns a
/// ShaderBinary.
/// </summary>
public sealed class ShaderBinaryTests
{
    /// <summary>Bytes that stand for a compiled program: no test here needs a compiler.</summary>
    private static byte[] Code(int length, int seed)
    {
        var code = new byte[length];
        for (int i = 0; i < length; i++) code[i] = (byte)(seed + i * 7);
        return code;
    }

    private static ShaderBinaryDesc Sample()
    {
        return new ShaderBinaryDesc
        {
            Metadata = SampleMetadata(),
            Programs = new[]
            {
                new ShaderProgram { Stage = ShaderStage.Vertex, Code = Code(301, 1) },
                new ShaderProgram { Stage = ShaderStage.Pixel, Code = Code(96, 2) }
            }
        };
    }

    private static ShaderMetadataDesc SampleMetadata()
    {
        return new ShaderMetadataDesc
        {
            Name = "Textured",
            Language = "hlsl",
            LanguageVersion = "5.0",
            ApiMajor = 11,
            Stages = new[]
            {
                new ShaderStageInfo { Stage = ShaderStage.Vertex, EntryPoint = "VS", Profile = "vs_5_0" },
                new ShaderStageInfo { Stage = ShaderStage.Pixel, EntryPoint = "PS", Profile = "ps_5_0" }
            },
            VertexInputs = new[]
            {
                new ShaderElement { Name = "Position", Semantic = "POSITION", Type = ShaderValueType.Vector(ShaderScalarType.Float, 3) },
                new ShaderElement { Name = "UV", Semantic = "TEXCOORD", Type = ShaderValueType.Vector(ShaderScalarType.Float, 2), Offset = 12 },
                new ShaderElement { Name = "Color", Semantic = "COLOR", Type = ShaderValueType.Vector(ShaderScalarType.Float, 4), Stream = 1 }
            },
            VertexOutputs = new[]
            {
                new ShaderElement { Name = "Position", Semantic = "SV_Position", Type = ShaderValueType.Vector(ShaderScalarType.Float, 4) },
                new ShaderElement { Name = "UV", Semantic = "TEXCOORD", SemanticIndex = 3, Type = ShaderValueType.Vector(ShaderScalarType.Float, 2), Offset = 16 }
            },
            PixelOutputs = new[]
            {
                new ShaderElement { Name = "Color", Semantic = "SV_Target", SemanticIndex = 1, Type = ShaderValueType.Vector(ShaderScalarType.Float, 4) }
            },
            ConstantBuffers = new[]
            {
                new ShaderConstantBuffer
                {
                    Name = "PerFrame", Slot = 1, Register = -1, Size = 64, Stages = ShaderStages.Vertex,
                    Constants = new[] { new ShaderConstant { Name = "ViewProjection", Type = ShaderValueType.Matrix(ShaderScalarType.Float, 4, 4), Size = 64 } }
                },
                new ShaderConstantBuffer
                {
                    Name = "Material", Slot = 2, Register = -1, Size = 96, Stages = ShaderStages.All,
                    Constants = new[]
                    {
                        new ShaderConstant { Name = "World", Type = ShaderValueType.Matrix(ShaderScalarType.Float, 4, 4), Size = 64 },
                        new ShaderConstant
                        {
                            Name = "Tint", Type = ShaderValueType.Vector(ShaderScalarType.Float, 4), Offset = 64, Size = 16,
                            DefaultValue = new byte[] { 0, 0, 0x80, 0x3F, 0, 0, 0x80, 0x3F, 0, 0, 0x80, 0x3F, 0, 0, 0x80, 0x3F }
                        },
                        new ShaderConstant { Name = "Weights", Type = ShaderValueType.ScalarOf(ShaderScalarType.Int), Offset = 80, Size = 16, ArrayLength = 4 }
                    }
                }
            },
            Constants = new[]
            {
                new ShaderConstant { Name = "Model", Type = ShaderValueType.Matrix(ShaderScalarType.Float, 4, 4), Size = 64, Register = 4, RegisterCount = 4, Stages = ShaderStages.Vertex },
                new ShaderConstant
                {
                    Name = "Fade", Type = ShaderValueType.ScalarOf(ShaderScalarType.Float), Offset = 64, Size = 4, Register = 8, RegisterCount = 1, Stages = ShaderStages.Pixel,
                    DefaultValue = BitConverter.GetBytes(0.5f)
                }
            },
            ConstantsSlot = 0,
            ConstantsSize = 80,
            Textures = new[]
            {
                new ShaderTextureInfo { Name = "Diffuse", Kind = ShaderTextureKind.TextureCube, Slot = 2, Stages = ShaderStages.Pixel },
                new ShaderTextureInfo { Name = "Sheets", Kind = ShaderTextureKind.Texture2DArray, Slot = 5, Stages = ShaderStages.Vertex | ShaderStages.Pixel }
            },
            Samplers = new[] { new ShaderSamplerInfo { Name = "DiffuseSampler", Slot = 3, Stages = ShaderStages.Pixel, Texture = "Diffuse" } }
        };
    }

    [Fact]
    public void What_a_Desc_says_is_what_the_reader_returns()
    {
        ShaderMetadataDesc desc = SampleMetadata();
        ShaderBinary binary = ShaderBinaryReader.Read(ShaderBinaryWriter.Write(Sample()));
        ShaderMetadata metadata = binary.Metadata;

        Assert.Equal(ShaderBinaryFormat.Version, binary.FormatVersion);
        Assert.Equal("Textured", metadata.Name);
        Assert.Equal("hlsl", metadata.Language);
        Assert.Equal("5.0", metadata.LanguageVersion);

        Assert.Equal(2, metadata.Stages.Length);
        Assert.Equal(ShaderStage.Vertex, metadata.Stages[0].Stage);
        Assert.Equal("VS", metadata.Stages[0].EntryPoint);
        Assert.Equal("vs_5_0", metadata.Stages[0].Profile);
        Assert.Equal(ShaderStage.Pixel, metadata.Stages[1].Stage);
        Assert.Equal("PS", metadata.Stages[1].EntryPoint);

        Assert.Equal(3, metadata.VertexInputs.Length);
        Assert.Equal("UV", metadata.VertexInputs[1].Name);
        Assert.Equal("TEXCOORD", metadata.VertexInputs[1].Semantic);
        Assert.Equal(12, metadata.VertexInputs[1].Offset);
        Assert.Equal("float2", metadata.VertexInputs[1].Type.ToString());
        Assert.Equal(1, metadata.VertexInputs[2].Stream);
        Assert.Equal(3, metadata.VertexOutputs[1].SemanticIndex);
        Assert.Equal(16, metadata.VertexOutputs[1].Offset);
        Assert.Equal("SV_Target", metadata.PixelOutputs[0].Semantic);
        Assert.Equal(1, metadata.PixelOutputs[0].SemanticIndex);

        Assert.Equal(2, metadata.ConstantBuffers.Length);
        Assert.Equal("PerFrame", metadata.ConstantBuffers[0].Name);
        Assert.Equal(ShaderStages.Vertex, metadata.ConstantBuffers[0].Stages);
        Assert.Equal(64, metadata.ConstantBuffers[0].Size);
        Assert.Equal("float4x4", metadata.ConstantBuffers[0].Constants[0].Type.ToString());
        Assert.Equal(2, metadata.ConstantBuffers[1].Slot);
        Assert.Equal(-1, metadata.ConstantBuffers[1].Register);
        Assert.Equal(96, metadata.ConstantBuffers[1].Size);
        ShaderConstant tint = metadata.ConstantBuffers[1].Constants[1];
        Assert.Equal(64, tint.Offset);
        Assert.Equal(16, tint.Size);
        Assert.Equal(desc.ConstantBuffers[1].Constants[1].DefaultValue, tint.DefaultValue);
        Assert.Equal(1.0f, BitConverter.ToSingle(tint.DefaultValue, 12));
        Assert.Empty(metadata.ConstantBuffers[1].Constants[0].DefaultValue);
        Assert.Equal(4, metadata.ConstantBuffers[1].Constants[2].ArrayLength);
        Assert.Equal(new ShaderValueType(ShaderScalarType.Int, 1, 1), metadata.ConstantBuffers[1].Constants[2].Type);

        // The constants that are in no constant buffer, which a program sets one by one.
        Assert.Equal(2, metadata.Constants.Length);
        Assert.Equal("Model", metadata.Constants[0].Name);
        Assert.Equal(4, metadata.Constants[0].Register);
        Assert.Equal(4, metadata.Constants[0].RegisterCount);
        Assert.Equal(ShaderStages.Vertex, metadata.Constants[0].Stages);
        Assert.Equal(64, metadata.Constants[1].Offset);
        Assert.Equal(ShaderStages.Pixel, metadata.Constants[1].Stages);
        Assert.Equal(0.5f, BitConverter.ToSingle(metadata.Constants[1].DefaultValue, 0));
        Assert.Equal(0, metadata.ConstantsSlot);
        Assert.Equal(80, metadata.ConstantsSize);

        Assert.Equal(ShaderTextureKind.TextureCube, metadata.Textures[0].Kind);
        Assert.Equal(2, metadata.Textures[0].Slot);
        Assert.Equal(ShaderStages.Pixel, metadata.Textures[0].Stages);
        Assert.Equal(ShaderTextureKind.Texture2DArray, metadata.Textures[1].Kind);
        Assert.Equal(5, metadata.Textures[1].Slot);
        Assert.Equal(ShaderStages.Vertex | ShaderStages.Pixel, metadata.Textures[1].Stages);
        Assert.Equal("DiffuseSampler", metadata.Samplers[0].Name);
        Assert.Equal(3, metadata.Samplers[0].Slot);
        Assert.Equal("Diffuse", metadata.Samplers[0].Texture);
    }

    [Fact]
    public void The_programs_are_the_bytes_that_were_given_for_each_stage()
    {
        ShaderBinaryDesc desc = Sample();
        byte[] bytes = ShaderBinaryWriter.Write(desc);
        ShaderBinary binary = ShaderBinaryReader.Read(bytes);

        Assert.Equal(2, binary.Programs.Length);
        Assert.Equal(ShaderStage.Vertex, binary.Programs[0].Stage);
        Assert.Equal(desc.Programs[0].Code, binary.Programs[0].Code);
        Assert.Equal(ShaderStage.Pixel, binary.Programs[1].Stage);
        Assert.Equal(desc.Programs[1].Code, binary.Programs[1].Code);
        Assert.True(binary.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        Assert.Equal(desc.Programs[1].Code, pixel);

        // The header says where each part is: a program is found without reading the metadata.
        Assert.Equal(2, BitConverter.ToUInt16(bytes, 6));
        Assert.Equal(bytes.Length, BitConverter.ToInt32(bytes, 8));
        int metadataStart = BitConverter.ToInt32(bytes, 12);
        int metadataSize = BitConverter.ToInt32(bytes, 16);
        Assert.Equal(48, metadataStart); // 20 bytes, and 12 for each program, up to a multiple of 8
        int end = metadataStart + metadataSize;
        for (int i = 0; i < 2; i++)
        {
            int entry = 20 + i * 12;
            Assert.Equal((byte)desc.Programs[i].Stage, bytes[entry]);
            int start = BitConverter.ToInt32(bytes, entry + 4);
            int size = BitConverter.ToInt32(bytes, entry + 8);
            Assert.Equal(0, start % 8);
            Assert.True(start >= end && start < end + 8, $"program {i} starts at {start}, and what is before it ends at {end}");
            Assert.All(bytes.Skip(end).Take(start - end), each => Assert.Equal(0, each));
            Assert.Equal(desc.Programs[i].Code, bytes.Skip(start).Take(size).ToArray());
            end = start + size;
        }
        Assert.Equal(bytes.Length, end);
    }

    [Fact]
    public void A_shader_whose_stages_were_not_compiled_is_its_metadata_alone()
    {
        byte[] bytes = ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = SampleMetadata() });
        ShaderBinary binary = ShaderBinaryReader.Read(bytes);

        Assert.Empty(binary.Programs);
        Assert.False(binary.TryGetProgram(ShaderStage.Vertex, out byte[] code));
        Assert.Null(code);
        Assert.Equal(2, binary.Metadata.Stages.Length);
        Assert.Equal(bytes.Length, BitConverter.ToInt32(bytes, 8));

        // A program without bytes is one all the same.
        binary = ShaderBinaryReader.Read(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Programs = new[] { new ShaderProgram { Stage = ShaderStage.Pixel } } }));
        Assert.True(binary.TryGetProgram(ShaderStage.Pixel, out code));
        Assert.Empty(code);
    }

    [Fact]
    public void Two_programs_for_one_stage_are_refused()
    {
        var desc = new ShaderBinaryDesc
        {
            Programs = new[] { new ShaderProgram { Stage = ShaderStage.Pixel, Code = Code(8, 1) }, new ShaderProgram { Stage = ShaderStage.Pixel, Code = Code(8, 2) } }
        };
        var exception = Assert.Throws<ArgumentException>(() => ShaderBinaryWriter.Write(desc));
        Assert.Contains("two are for the stage Pixel", exception.Message);
    }

    [Fact]
    public void The_metadata_is_read_alone_and_is_the_same()
    {
        byte[] bytes = ShaderBinaryWriter.Write(Sample());
        Assert.Equal(ShaderText.Describe(ShaderBinaryReader.Read(bytes).Metadata), ShaderText.Describe(ShaderBinaryReader.ReadMetadata(bytes)));
        Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.ReadMetadata(new byte[] { 1, 2, 3, 4 }));
    }

    [Fact]
    public void The_text_of_a_file_names_its_format_and_its_programs()
    {
        ShaderBinary binary = ShaderBinaryReader.Read(ShaderBinaryWriter.Write(Sample()));
        string text = ShaderText.Describe(binary);
        Assert.StartsWith("shader file, format 4\nshader Textured (hlsl 5.0, Direct3D 11)\nstage vertex: VS, vs_5_0\nstage pixel: PS, ps_5_0\n", text);
        Assert.EndsWith("program vertex: 301 bytes\nprogram pixel: 96 bytes\n", text);
        Assert.Contains(ShaderText.Describe(binary.Metadata), text);
    }

    [Fact]
    public void The_metadata_answers_by_name()
    {
        ShaderMetadata metadata = ShaderBinaryReader.Read(ShaderBinaryWriter.Write(Sample())).Metadata;

        Assert.True(metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixel));
        Assert.Equal("PS", pixel.EntryPoint);
        Assert.Equal(1, metadata.FindConstantBuffer("Material"));
        Assert.Equal(-1, metadata.FindConstantBuffer("material"));
        Assert.True(metadata.TryGetConstant("Fade", out int loose, out ShaderConstant fade));
        Assert.Equal(-1, loose);
        Assert.Equal(8, fade.Register);
        Assert.True(metadata.TryGetConstant("Tint", out int buffer, out ShaderConstant tint));
        Assert.Equal(1, buffer);
        Assert.Equal(64, tint.Offset);
        Assert.False(metadata.TryGetConstant("Missing", out buffer, out _));
        Assert.Equal(-1, buffer);
        Assert.Equal(0, metadata.FindTexture("Diffuse"));
        Assert.Equal(0, metadata.FindSampler("DiffuseSampler"));
        Assert.Equal(-1, metadata.FindSampler("Diffuse"));
    }

    [Fact]
    public void An_empty_Desc_is_a_shader_with_nothing_and_nothing_of_it_is_null()
    {
        ShaderBinary binary = ShaderBinaryReader.Read(ShaderBinaryWriter.Write(default));
        ShaderMetadata metadata = binary.Metadata;

        Assert.Empty(binary.Programs);
        Assert.Equal("", metadata.Name);
        Assert.Equal("", metadata.Language);
        Assert.Equal("", metadata.LanguageVersion);
        Assert.Empty(metadata.Stages);
        Assert.Empty(metadata.VertexInputs);
        Assert.Empty(metadata.VertexOutputs);
        Assert.Empty(metadata.PixelOutputs);
        Assert.Empty(metadata.ConstantBuffers);
        Assert.Empty(metadata.Constants);
        Assert.Equal(0, metadata.ConstantsSize);
        Assert.Empty(metadata.Textures);
        Assert.Empty(metadata.Samplers);
        Assert.False(metadata.TryGetStage(ShaderStage.Vertex, out _));
    }

    [Fact]
    public void The_same_Desc_is_the_same_bytes_and_they_start_with_the_name_of_the_format()
    {
        byte[] first = ShaderBinaryWriter.Write(Sample());
        byte[] second = ShaderBinaryWriter.Write(Sample());

        Assert.Equal(first, second);
        Assert.Equal(new byte[] { (byte)'C', (byte)'S', (byte)'X', (byte)'S', 4, 0 }, first.Take(6).ToArray());
        Assert.Equal(".shader", ShaderBinaryFormat.FileExtension);
    }

    [Fact]
    public void A_file_and_a_stream_hold_the_same_bytes()
    {
        ShaderBinaryDesc desc = Sample();
        byte[] bytes = ShaderBinaryWriter.Write(desc);

        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-binary");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "Textured" + ShaderBinaryFormat.FileExtension);
        ShaderBinaryWriter.Write(desc, path);
        Assert.Equal(bytes, File.ReadAllBytes(path));
        Assert.Equal("Textured", ShaderBinaryReader.Read(path).Metadata.Name);

        using var stream = new MemoryStream();
        ShaderBinaryWriter.Write(desc, stream);
        Assert.Equal(bytes, stream.ToArray());
        stream.Position = 0;
        ShaderBinary read = ShaderBinaryReader.Read(stream);
        Assert.Equal(2, read.Metadata.ConstantBuffers.Length);
        Assert.Equal(desc.Programs[0].Code, read.Programs[0].Code);

        // A stream is read to its end, however much of it one read returns.
        desc.Programs[1].Code = Code(300000, 3);
        using var large = new MemoryStream(ShaderBinaryWriter.Write(desc));
        Assert.Equal(desc.Programs[1].Code, ShaderBinaryReader.Read(large).Programs[1].Code);
    }

    [Fact]
    public void Data_that_is_no_file_of_a_shader_is_refused_with_the_reason()
    {
        var exception = Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
        Assert.Contains("is not the file of a shader", exception.Message);

        Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(Array.Empty<byte>()));

        Assert.False(ShaderBinaryReader.TryRead(new byte[] { 0 }, out ShaderBinary binary, out string error));
        Assert.Contains("is not the file of a shader", error);
        Assert.Null(binary.Programs);

        Assert.True(ShaderBinaryReader.TryRead(ShaderBinaryWriter.Write(Sample()), out binary, out error));
        Assert.Null(error);
        Assert.Equal("Textured", binary.Metadata.Name);
    }

    [Fact]
    public void A_file_that_ends_too_early_is_refused_wherever_it_is_cut()
    {
        byte[] bytes = ShaderBinaryWriter.Write(Sample());
        for (int length = 4; length < bytes.Length; length++)
        {
            var exception = Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(bytes.Take(length).ToArray()));
            Assert.Contains("ends too early", exception.Message);
        }

        // What follows the file in the same data is not read.
        Assert.Equal("Textured", ShaderBinaryReader.Read(bytes.Concat(new byte[] { 9, 9, 9 }).ToArray()).Metadata.Name);
    }

    [Fact]
    public void A_file_whose_header_names_a_part_outside_of_it_is_refused()
    {
        byte[] bytes = ShaderBinaryWriter.Write(Sample());

        // The pixel program, the second entry of the header: its size, then where it starts.
        byte[] longer = (byte[])bytes.Clone();
        BitConverter.GetBytes(BitConverter.ToInt32(bytes, 20 + 12 + 8) + 1).CopyTo(longer, 20 + 12 + 8);
        var exception = Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(longer));
        Assert.Contains("is damaged", exception.Message);
        Assert.Contains("program of the stage Pixel", exception.Message);

        byte[] inHeader = (byte[])bytes.Clone();
        BitConverter.GetBytes(8).CopyTo(inHeader, 20 + 12 + 4);
        Assert.Contains("is damaged", Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(inHeader)).Message);

        // Metadata that is shorter than what it says it holds.
        byte[] shorter = (byte[])bytes.Clone();
        BitConverter.GetBytes(BitConverter.ToInt32(bytes, 16) - 1).CopyTo(shorter, 16);
        Assert.Contains("ends too early", Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(shorter)).Message);
    }

    [Fact]
    public void A_file_of_a_format_version_the_library_does_not_know_is_refused()
    {
        byte[] bytes = ShaderBinaryWriter.Write(Sample());
        bytes[4] = 5;

        var exception = Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(bytes));
        Assert.Contains("format version 5", exception.Message);
        Assert.Contains("reads version 4 only", exception.Message);

        // A file of a format before this one, which had no graphics API (1), no version of it (2) or no literals (3), is refused as well.
        foreach (byte older in new byte[] { 1, 2, 3 })
        {
            bytes[4] = older;
            exception = Assert.Throws<ShaderBinaryException>(() => ShaderBinaryReader.Read(bytes));
            Assert.Contains("format version " + older, exception.Message);
        }
    }

    /// <summary>The sample as a shader for Vulkan: every buffer, texture and sampler has a set and a binding, every element that is no value of the system a location.</summary>
    private static ShaderMetadataDesc VulkanMetadata()
    {
        ShaderMetadataDesc desc = SampleMetadata();
        desc.Language = "hlsl";
        desc.LanguageVersion = "6.0";
        desc.Api = ShaderApi.Vulkan;
        desc.ApiMajor = 1;
        desc.ApiMinor = 2;
        for (int i = 0; i < desc.VertexInputs.Length; i++) desc.VertexInputs[i].Location = i;
        desc.VertexOutputs[0].Location = -1;
        desc.VertexOutputs[1].Location = 0;
        desc.PixelOutputs[0].Location = 1;
        desc.ConstantsSet = 0;
        desc.ConstantsBinding = 0;
        for (int i = 0; i < desc.ConstantBuffers.Length; i++)
        {
            desc.ConstantBuffers[i].Set = 0;
            desc.ConstantBuffers[i].Binding = 1 + i;
        }
        for (int i = 0; i < desc.Textures.Length; i++)
        {
            desc.Textures[i].Set = 1;
            desc.Textures[i].Binding = 3 + i;
        }
        desc.Samplers[0].Set = 2;
        desc.Samplers[0].Binding = 5;
        return desc;
    }

    [Fact]
    public void The_graphics_API_and_its_sets_bindings_and_locations_are_read_back()
    {
        ShaderMetadata direct3D = ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(Sample()));
        Assert.Equal((ShaderApi.Direct3D, 11, 0), (direct3D.Api, direct3D.ApiMajor, direct3D.ApiMinor));
        // A stage that names no version of its own has the one of the shader.
        Assert.All(direct3D.Stages, stage => Assert.Equal("5.0", stage.LanguageVersion));

        ShaderMetadata metadata = ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = VulkanMetadata() }));
        Assert.Equal((ShaderApi.Vulkan, 1, 2), (metadata.Api, metadata.ApiMajor, metadata.ApiMinor));
        Assert.Equal(new[] { 0, 1, 2 }, metadata.VertexInputs.Select(each => each.Location));
        Assert.Equal(new[] { -1, 0 }, metadata.VertexOutputs.Select(each => each.Location));
        Assert.Equal(1, metadata.PixelOutputs[0].Location);
        Assert.Equal((0, 0), (metadata.ConstantsSet, metadata.ConstantsBinding));
        Assert.Equal(new[] { (0, 1), (0, 2) }, metadata.ConstantBuffers.Select(each => (each.Set, each.Binding)));
        Assert.Equal(new[] { (1, 3), (1, 4) }, metadata.Textures.Select(each => (each.Set, each.Binding)));
        Assert.Equal((2, 5), (metadata.Samplers[0].Set, metadata.Samplers[0].Binding));

        // The slots the shader was written with are still there: a program for Vulkan goes by the bindings.
        Assert.Equal(new[] { 1, 2 }, metadata.ConstantBuffers.Select(each => each.Slot));
        Assert.Equal(3, metadata.Samplers[0].Slot);

        ShaderMetadataDesc openGL = SampleMetadata();
        openGL.Api = ShaderApi.OpenGL;
        Assert.Equal(ShaderApi.OpenGL, ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = openGL })).Api);

        // OpenGL ES is an API of its own, and the version of an API is a byte each.
        ShaderMetadataDesc es = SampleMetadata();
        es.Api = ShaderApi.OpenGLES;
        es.ApiMajor = 3;
        es.ApiMinor = 2;
        ShaderMetadata read = ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = es }));
        Assert.Equal((ShaderApi.OpenGLES, 3, 2), (read.Api, read.ApiMajor, read.ApiMinor));
        Assert.StartsWith("shader Textured (hlsl 5.0, OpenGL ES 3.2)\n", ShaderText.Describe(read));
        es.ApiMinor = 256;
        Assert.Contains("minor version of the graphics API of the shader is 256", Assert.Throws<ShaderBinaryException>(() => ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = es })).Message);

        // A shader of Direct3D 9 whose stages were built for different versions: each stage says its own.
        ShaderMetadataDesc mixed = SampleMetadata();
        mixed.ApiMajor = 9;
        mixed.LanguageVersion = "2.0";
        mixed.Stages = new[]
        {
            new ShaderStageInfo { Stage = ShaderStage.Vertex, EntryPoint = "VS", Profile = "vs_3_0", LanguageVersion = "3.0" },
            new ShaderStageInfo { Stage = ShaderStage.Pixel, EntryPoint = "PS", Profile = "ps_2_0", LanguageVersion = "2.0" }
        };
        read = ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = mixed }));
        Assert.Equal(new[] { "3.0", "2.0" }, read.Stages.Select(stage => stage.LanguageVersion));
        Assert.StartsWith("shader Textured (hlsl 2.0, Direct3D 9)\nstage vertex: VS, vs_3_0, hlsl 3.0\nstage pixel: PS, ps_2_0\n", ShaderText.Describe(read));
        Assert.All(read.Stages, stage => Assert.Empty(stage.Literals));

        // A shader of Direct3D 8: the vertex stage has the numbers the program puts into constant registers, bit for bit,
        // and each element of the vertex stream the input register the code reads it from.
        ShaderMetadataDesc old = SampleMetadata();
        old.ApiMajor = 8;
        old.ApiMinor = 1;
        old.LanguageVersion = "1.4";
        old.Stages = new[]
        {
            new ShaderStageInfo
            {
                Stage = ShaderStage.Vertex, EntryPoint = "VS", Profile = "vs_1_1",
                Literals = new[]
                {
                    new ShaderLiteral { Register = 0, X = 1, Y = 0, Z = -0.5f, W = 0.1f },
                    new ShaderLiteral { Register = 95, X = float.NaN, Y = float.PositiveInfinity, Z = float.Epsilon, W = -0f }
                }
            },
            new ShaderStageInfo { Stage = ShaderStage.Pixel, EntryPoint = "PS", Profile = "ps_1_4" }
        };
        for (int i = 0; i < old.VertexInputs.Length; i++) old.VertexInputs[i].Location = i == 1 ? -1 : i;
        read = ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = old }));
        Assert.Equal((ShaderApi.Direct3D, 8, 1), (read.Api, read.ApiMajor, read.ApiMinor));
        ShaderLiteral[] literals = read.Stages[0].Literals;
        Assert.Equal(new[] { 0, 95 }, literals.Select(literal => literal.Register));
        Assert.Equal(new[] { 1f, 0f, -0.5f, 0.1f }, new[] { literals[0].X, literals[0].Y, literals[0].Z, literals[0].W });
        Assert.Equal(
            new[] { float.NaN, float.PositiveInfinity, float.Epsilon, -0f }.Select(BitConverter.SingleToInt32Bits),
            new[] { literals[1].X, literals[1].Y, literals[1].Z, literals[1].W }.Select(BitConverter.SingleToInt32Bits));
        Assert.Empty(read.Stages[1].Literals);
        Assert.Equal(new[] { 0, -1, 2 }, read.VertexInputs.Select(input => input.Location));
        string text = ShaderText.Describe(read);
        Assert.StartsWith("shader Textured (hlsl 1.4, Direct3D 8.1)\nstage vertex: VS, vs_1_1\n  literal: register 0 1 0 -0.5 0.1\n  literal: register 95 NaN Infinity 1E-45 -0\nstage pixel: PS, ps_1_4\n", text);
        Assert.Contains(", stream 0, offset 0, register 0\n", text);
    }

    [Fact]
    public void The_text_of_a_shader_names_its_graphics_API_and_what_that_API_binds_by()
    {
        string text = ShaderText.Describe(ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(new ShaderBinaryDesc { Metadata = VulkanMetadata() })));
        Assert.StartsWith("shader Textured (hlsl 6.0, Vulkan 1.2)\n", text);
        Assert.Contains("vertex input UV: float2 TEXCOORD0, stream 0, offset 12, location 1\n", text);
        Assert.Contains("vertex output Position: float4 SV_Position0, offset 0\n", text);
        Assert.Contains("vertex output UV: float2 TEXCOORD3, offset 16, location 0\n", text);
        Assert.Contains("pixel output Color: float4 SV_Target1, offset 0, location 1\n", text);
        Assert.Contains("constant buffer Material: slot 2, set 0 binding 2, 96 bytes, vertex and pixel\n", text);
        Assert.Contains("constants: slot 0, set 0 binding 0, 80 bytes\n", text);
        Assert.Contains("texture Sheets: Texture2DArray, slot 5, set 1 binding 4, vertex and pixel\n", text);
        Assert.Contains("sampler DiffuseSampler: slot 3, set 2 binding 5, pixel, of texture Diffuse\n", text);

        // Direct3D binds by the slots alone, and its text has nothing more.
        string direct3D = ShaderText.Describe(ShaderBinaryReader.ReadMetadata(ShaderBinaryWriter.Write(Sample())));
        Assert.DoesNotContain("binding", direct3D);
        Assert.DoesNotContain("location", direct3D);
    }

    [Fact]
    public void A_type_is_written_as_shader_languages_write_it()
    {
        Assert.Equal("float", ShaderValueType.ScalarOf(ShaderScalarType.Float).ToString());
        Assert.Equal("uint3", ShaderValueType.Vector(ShaderScalarType.UInt, 3).ToString());
        Assert.Equal("bool2", ShaderValueType.Vector(ShaderScalarType.Bool, 2).ToString());
        Assert.Equal("double", ShaderValueType.ScalarOf(ShaderScalarType.Double).ToString());
        Assert.Equal("float3x4", ShaderValueType.Matrix(ShaderScalarType.Float, 3, 4).ToString());
        Assert.Equal(12, ShaderValueType.Matrix(ShaderScalarType.Float, 3, 4).ComponentCount);
        Assert.True(ShaderValueType.Vector(ShaderScalarType.Int, 2) == new ShaderValueType(ShaderScalarType.Int, 1, 2));
        Assert.True(ShaderValueType.Vector(ShaderScalarType.Int, 2) != ShaderValueType.Vector(ShaderScalarType.Float, 2));
    }

    [Fact]
    public void The_library_depends_on_nothing_of_CS2X()
    {
        var references = typeof(ShaderBinary).Assembly.GetReferencedAssemblies().Select(name => name.Name).ToList();
        Assert.DoesNotContain(references, name => name != null && name.StartsWith("CS2X", StringComparison.Ordinal));
        Assert.DoesNotContain(references, name => name != null && name.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal));
    }

    /// <summary>
    /// The source of the library is C# 2.0 (AGENTS.md, "HLSL target"): the project names that
    /// language version, so the compiler refuses anything newer, and every file of it parses as
    /// C# 2.0. The project is still built for the .NET of CS2X.
    /// </summary>
    [Fact]
    public void The_library_is_written_in_CSharp_2()
    {
        string directory = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.Shaders");
        string project = File.ReadAllText(Path.Combine(directory, "CS2X.Shaders.csproj"));
        Assert.Contains("<LangVersion>ISO-2</LangVersion>", project);
        Assert.Contains("<TargetFramework>net10.0</TargetFramework>", project);

        var options = new Microsoft.CodeAnalysis.CSharp.CSharpParseOptions(Microsoft.CodeAnalysis.CSharp.LanguageVersion.CSharp2);
        string[] files = Directory.GetFiles(directory, "*.cs", SearchOption.TopDirectoryOnly);
        Assert.NotEmpty(files);
        foreach (string file in files)
        {
            var tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(File.ReadAllText(file), options, file);
            Assert.Empty(tree.GetDiagnostics().Select(diagnostic => diagnostic.ToString()));
        }
    }

    /// <summary>
    /// The binary file is the one form the library saves and loads: no public member of it
    /// writes a shader as text or reads one from text. (ShaderText, which prints a shader for
    /// the tests, is in the tests.)
    /// </summary>
    [Fact]
    public void The_library_has_the_binary_format_alone()
    {
        Type[] types = typeof(ShaderBinary).Assembly.GetExportedTypes();
        Assert.Null(typeof(ShaderBinary).Assembly.GetType("CS2X.Shaders.ShaderText"));
        Assert.Contains(typeof(ShaderBinaryWriter), types);
        Assert.Contains(typeof(ShaderBinaryReader), types);
        foreach (System.Reflection.MethodInfo method in typeof(ShaderBinaryWriter).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
        {
            Assert.NotEqual(typeof(string), method.ReturnType);
        }
    }
}
