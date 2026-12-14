using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of CS2X.Shaders, the library that reads and writes what a shader exposes (AGENTS.md,
/// "Shader targets"). It knows no emitter and no shader language: a program fills in a
/// ShaderMetadataDesc with the library's own structures, the writer saves it, and the reader
/// returns a ShaderMetadata.
/// </summary>
public sealed class ShaderMetadataTests
{
    private static ShaderMetadataDesc Sample()
    {
        return new ShaderMetadataDesc
        {
            Name = "Textured",
            Language = "hlsl",
            LanguageVersion = "5.0",
            Stages = new[]
            {
                new ShaderStageInfo { Stage = ShaderStage.Vertex, EntryPoint = "VS", Profile = "vs_5_0", SourceFile = "Textured.hlsl", CompiledFile = "Textured.vs.cso" },
                new ShaderStageInfo { Stage = ShaderStage.Pixel, EntryPoint = "PS", Profile = "ps_5_0", SourceFile = "Textured.hlsl" }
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
        ShaderMetadataDesc desc = Sample();
        ShaderMetadata metadata = ShaderMetadataReader.Read(ShaderMetadataWriter.Write(desc));

        Assert.Equal(ShaderMetadataFormat.Version, metadata.FormatVersion);
        Assert.Equal("Textured", metadata.Name);
        Assert.Equal("hlsl", metadata.Language);
        Assert.Equal("5.0", metadata.LanguageVersion);

        Assert.Equal(2, metadata.Stages.Length);
        Assert.Equal(ShaderStage.Vertex, metadata.Stages[0].Stage);
        Assert.Equal("VS", metadata.Stages[0].EntryPoint);
        Assert.Equal("vs_5_0", metadata.Stages[0].Profile);
        Assert.Equal("Textured.hlsl", metadata.Stages[0].SourceFile);
        Assert.Equal("Textured.vs.cso", metadata.Stages[0].CompiledFile);
        Assert.Equal(ShaderStage.Pixel, metadata.Stages[1].Stage);
        Assert.Equal("", metadata.Stages[1].CompiledFile);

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
    public void The_metadata_answers_by_name()
    {
        ShaderMetadata metadata = ShaderMetadataReader.Read(ShaderMetadataWriter.Write(Sample()));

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
        ShaderMetadata metadata = ShaderMetadataReader.Read(ShaderMetadataWriter.Write(default));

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
        byte[] first = ShaderMetadataWriter.Write(Sample());
        byte[] second = ShaderMetadataWriter.Write(Sample());

        Assert.Equal(first, second);
        Assert.Equal(new byte[] { (byte)'C', (byte)'S', (byte)'X', (byte)'M', 1, 0 }, first.Take(6).ToArray());
        Assert.Equal(".shadermeta", ShaderMetadataFormat.FileExtension);
    }

    [Fact]
    public void A_file_and_a_stream_hold_the_same_bytes()
    {
        ShaderMetadataDesc desc = Sample();
        byte[] bytes = ShaderMetadataWriter.Write(desc);

        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "shader-metadata");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "Textured" + ShaderMetadataFormat.FileExtension);
        ShaderMetadataWriter.Write(desc, path);
        Assert.Equal(bytes, File.ReadAllBytes(path));
        Assert.Equal("Textured", ShaderMetadataReader.Read(path).Name);

        using var stream = new MemoryStream();
        ShaderMetadataWriter.Write(desc, stream);
        Assert.Equal(bytes, stream.ToArray());
        stream.Position = 0;
        Assert.Equal(2, ShaderMetadataReader.Read(stream).ConstantBuffers.Length);
    }

    [Fact]
    public void Data_that_is_no_metadata_file_is_refused_with_the_reason()
    {
        var exception = Assert.Throws<ShaderMetadataException>(() => ShaderMetadataReader.Read(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
        Assert.Contains("is not a shader metadata file", exception.Message);

        Assert.Throws<ShaderMetadataException>(() => ShaderMetadataReader.Read(Array.Empty<byte>()));

        Assert.False(ShaderMetadataReader.TryRead(new byte[] { 0 }, out ShaderMetadata metadata, out string error));
        Assert.Contains("is not a shader metadata file", error);
        Assert.Null(metadata.Name);

        Assert.True(ShaderMetadataReader.TryRead(ShaderMetadataWriter.Write(Sample()), out metadata, out error));
        Assert.Null(error);
        Assert.Equal("Textured", metadata.Name);
    }

    [Fact]
    public void A_file_that_ends_too_early_is_refused_wherever_it_is_cut()
    {
        byte[] bytes = ShaderMetadataWriter.Write(Sample());
        for (int length = 6; length < bytes.Length; length++)
        {
            var exception = Assert.Throws<ShaderMetadataException>(() => ShaderMetadataReader.Read(bytes.Take(length).ToArray()));
            Assert.Contains("ends too early", exception.Message);
        }
    }

    [Fact]
    public void A_file_of_a_format_version_the_library_does_not_know_is_refused()
    {
        byte[] bytes = ShaderMetadataWriter.Write(Sample());
        bytes[4] = 2;

        var exception = Assert.Throws<ShaderMetadataException>(() => ShaderMetadataReader.Read(bytes));
        Assert.Contains("format version 2", exception.Message);
        Assert.Contains("reads version 1 only", exception.Message);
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
        var references = typeof(ShaderMetadata).Assembly.GetReferencedAssemblies().Select(name => name.Name).ToList();
        Assert.DoesNotContain(references, name => name != null && name.StartsWith("CS2X", StringComparison.Ordinal));
        Assert.DoesNotContain(references, name => name != null && name.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal));
    }
}
