using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The metadata the HLSL target saves next to a shader (AGENTS.md, "HLSL target"): what the
/// file says is what the HLSL declares, and where the compiler itself places it. The layout is
/// compared with the listing of fxc, which is the reflection of the compiled stage, so the
/// metadata is not checked against the rules it was computed with.
/// </summary>
public sealed class HlslMetadataTests
{
    private static string Expected(string project, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)));
    }

    [Theory]
    [InlineData("Simple", "Simple", "hlsl-5.0")]
    [InlineData("Simple", "Simple", "hlsl-3.0")]
    [InlineData("Textured", "Textured", "hlsl-5.0")]
    [InlineData("Textured", "Textured", "hlsl-3.0")]
    public void The_metadata_file_says_what_the_shader_exposes(string project, string shader, string platform)
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata(project, shader, platform);
        Assert.Equal(Expected(project, $"{shader}.{platform}.metadata.txt"), ShaderMetadataText.Describe(metadata));
    }

    [Fact]
    public void The_file_holds_what_the_emitter_described()
    {
        HlslShaderOutput shader = HlslTestEnvironment.Shader("Features", "Features");
        Assert.Equal(ShaderMetadataFormat.FileExtension, Path.GetExtension(shader.MetadataFile));
        Assert.Equal(Path.ChangeExtension(shader.SourceFile, ShaderMetadataFormat.FileExtension), shader.MetadataFile);

        ShaderMetadata read = ShaderMetadataReader.Read(shader.MetadataFile);
        ShaderMetadata described = ShaderMetadataReader.Read(ShaderMetadataWriter.Write(shader.Metadata));
        Assert.Equal(ShaderMetadataText.Describe(described), ShaderMetadataText.Describe(read));
        Assert.Equal("hlsl", read.Language);
        Assert.Equal("5.0", read.LanguageVersion);
    }

    [Fact]
    public void Loose_constants_are_apart_from_constant_buffers()
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Features", "Features");

        // The fields of the shader that are values: the constants Direct3D keeps in $Globals, at slot 0.
        Assert.Equal(0, metadata.ConstantsSlot);
        Assert.Contains(metadata.Constants, constant => constant.Name == "World");
        Assert.Contains(metadata.Constants, constant => constant.Name == "Lamp.Color");
        Assert.All(metadata.Constants, constant => Assert.Equal(-1, constant.Register));

        // The field whose type is a [ConstantBuffer] struct: a buffer of its own, at the slot the struct names.
        ShaderConstantBuffer buffer = Assert.Single(metadata.ConstantBuffers);
        Assert.Equal("Scene", buffer.Name);
        Assert.Equal(2, buffer.Slot);
        Assert.Equal(-1, buffer.Register);
        Assert.DoesNotContain(metadata.Constants, constant => constant.Name.StartsWith("Scene", StringComparison.Ordinal));
        Assert.Contains(buffer.Constants, constant => constant.Name == "Sun.Power");

        string source = HlslTestEnvironment.Source("Features", "Features");
        Assert.Contains("cbuffer Scene : register(b2)\n{\n    Scene_2 Scene;\n};\n", source);
        Assert.Contains("\nfloat4x4 World;\n", source);
        Assert.DoesNotContain("cbuffer Constants", source);
    }

    [Fact]
    public void A_buffer_without_a_slot_follows_the_loose_constants()
    {
        // Slot 0 is the one of the loose constants where a shader has them.
        ShaderMetadata textured = HlslTestEnvironment.Metadata("Textured", "Textured");
        Assert.Equal(0, textured.ConstantsSlot);
        Assert.Equal(1, Assert.Single(textured.ConstantBuffers).Slot);
        Assert.Contains("cbuffer Frame : register(b1)", HlslTestEnvironment.Source("Textured", "Textured"));
    }

    [Theory]
    [InlineData("hlsl-2.0")]
    [InlineData("hlsl-3.0")]
    public void Before_4_0_every_constant_has_registers(string platform)
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Textured", "Textured", platform);
        Assert.Equal(-1, metadata.ConstantsSlot);
        Assert.All(metadata.Constants, constant => Assert.True(constant.Register >= 0 && constant.RegisterCount > 0, constant.Name));

        ShaderConstantBuffer buffer = Assert.Single(metadata.ConstantBuffers);
        Assert.Equal(-1, buffer.Slot);
        Assert.True(buffer.Register >= 0);
        Assert.All(buffer.Constants, constant => Assert.True(constant.Register >= buffer.Register, constant.Name));

        // No two constants share a register.
        var taken = new Dictionary<int, string>();
        foreach (ShaderConstant constant in metadata.Constants.Concat(buffer.Constants))
        {
            for (int i = 0; i < constant.RegisterCount; i++)
            {
                Assert.True(taken.TryAdd(constant.Register + i, constant.Name), $"c{constant.Register + i}: {constant.Name} and {taken.GetValueOrDefault(constant.Register + i)}");
            }
        }

        // A texture is its sampler before 4.0: the metadata has one sampler for each texture, at the texture's slot.
        ShaderTextureInfo texture = Assert.Single(metadata.Textures);
        ShaderSamplerInfo sampler = Assert.Single(metadata.Samplers);
        Assert.Equal("Diffuse", texture.Name);
        Assert.Equal("Linear", sampler.Name);
        Assert.Equal("Diffuse", sampler.Texture);
        Assert.Equal(texture.Slot, sampler.Slot);
    }

    [Theory]
    [InlineData("hlsl-4.0")]
    [InlineData("hlsl-5.0")]
    public void The_layout_is_the_one_the_compiler_reports(string platform)
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Features", "Features", platform);
        string vertex = HlslTestEnvironment.Listing("Features", "Features", platform, ShaderStage.Vertex);
        string pixel = HlslTestEnvironment.Listing("Features", "Features", platform, ShaderStage.Pixel);

        foreach (string listing in new[] { vertex, pixel })
        {
            IReadOnlyList<HlslTestEnvironment.ListedConstant> listed = HlslTestEnvironment.ListedConstants(listing);
            Assert.NotEmpty(listed);
            int loose = 0;
            int inBuffer = 0;
            foreach (HlslTestEnvironment.ListedConstant each in listed)
            {
                ShaderConstant constant;
                if (each.Buffer == "$Globals")
                {
                    constant = Assert.Single(metadata.Constants, candidate => candidate.Name == each.Name);
                    loose++;
                }
                else
                {
                    ShaderConstantBuffer buffer = Assert.Single(metadata.ConstantBuffers, candidate => candidate.Name == each.Buffer);
                    string name = each.Name.Substring(each.Buffer.Length + 1);
                    constant = Assert.Single(buffer.Constants, candidate => candidate.Name == name);
                    inBuffer++;
                }
                Assert.True(each.Offset == constant.Offset, $"{each.Buffer} {each.Name}: fxc has it at {each.Offset}, the metadata at {constant.Offset}");
                if (each.Size is int size) Assert.True(size == constant.Size, $"{each.Buffer} {each.Name}: fxc gives it {size} bytes, the metadata {constant.Size}");
            }
            Assert.Equal(metadata.Constants.Length, loose);
            Assert.Equal(metadata.ConstantBuffers.Sum(buffer => buffer.Constants.Length), inBuffer);
        }

        // The size of each buffer, in registers of 16 bytes: a stage declares a buffer up to the last value it reads,
        // and the pixel function reads the last loose constant, the vertex function the last one of the buffer.
        Assert.Contains($"dcl_constantbuffer CB0[{(metadata.ConstantsSize + 15) / 16}]", pixel);
        Assert.Contains($"dcl_constantbuffer CB2[{(metadata.ConstantBuffers[0].Size + 15) / 16}]", vertex);

        IReadOnlyDictionary<string, string> bindings = HlslTestEnvironment.ListedBindings(pixel);
        Assert.Equal("cb" + metadata.ConstantsSlot, bindings["$Globals"]);
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers) Assert.Equal("cb" + buffer.Slot, bindings[buffer.Name]);
        foreach (ShaderTextureInfo texture in metadata.Textures) Assert.Equal("t" + texture.Slot, bindings[texture.Name]);
        foreach (ShaderSamplerInfo sampler in metadata.Samplers) Assert.Equal("s" + sampler.Slot, bindings[sampler.Name]);
        Assert.Equal(3, metadata.Textures.Single(texture => texture.Name == "Albedo").Slot);
        Assert.Equal(2, metadata.Samplers.Single(sampler => sampler.Name == "Linear").Slot);
    }

    [Fact]
    public void The_registers_are_the_ones_the_compiler_reports()
    {
        const string platform = "hlsl-3.0";
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Features", "Features", platform);
        int found = 0;
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            IReadOnlyDictionary<string, string> registers = HlslTestEnvironment.ListedRegisters(HlslTestEnvironment.Listing("Features", "Features", platform, stage));
            Assert.NotEmpty(registers);
            foreach (KeyValuePair<string, string> listed in registers)
            {
                string name = listed.Key;
                if (listed.Value[0] == 's')
                {
                    Assert.Equal(listed.Value, "s" + metadata.Textures.Single(texture => texture.Name == name).Slot);
                }
                else if (metadata.ConstantBuffers.Any(buffer => buffer.Name == name))
                {
                    Assert.Equal(listed.Value, "c" + metadata.ConstantBuffers.Single(buffer => buffer.Name == name).Register);
                }
                else
                {
                    // A struct is its members, one after the other: the listing has the struct, the metadata each member.
                    ShaderConstant[] parts = metadata.Constants.Where(constant => constant.Name == name || constant.Name.StartsWith(name + ".", StringComparison.Ordinal)).ToArray();
                    Assert.True(parts.Length > 0, name);
                    Assert.Equal(listed.Value, "c" + parts.Min(constant => constant.Register));
                }
                found++;
            }
        }
        Assert.True(found >= 12, $"Only {found} constants and samplers were listed.");
    }

    [Fact]
    public void The_vertex_stream_is_described_by_stream_and_offset()
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Features", "Features");
        string[] inputs = metadata.VertexInputs.Select(element => $"{element.Name} {element.Type} {element.Semantic}{element.SemanticIndex} stream {element.Stream} offset {element.Offset}").ToArray();
        Assert.Equal(new[]
        {
            "Position float3 POSITION0 stream 0 offset 0",
            "Normal float3 NORMAL0 stream 0 offset 12",
            "UV float2 TEXCOORD0 stream 0 offset 24",
            "Weights float4 BLENDWEIGHT0 stream 1 offset 0",
            "Fog float FOG0 stream 1 offset 16"
        }, inputs);

        Assert.Equal(new[] { "SV_Position0", "TEXCOORD0", "TEXCOORD1", "TEXCOORD2" }, metadata.VertexOutputs.Select(element => element.Semantic + element.SemanticIndex).ToArray());
        Assert.Equal(new[] { "SV_Target0", "SV_Target1" }, metadata.PixelOutputs.Select(element => element.Semantic + element.SemanticIndex).ToArray());

        // Before 4.0 the same values have the semantics of Direct3D 9.
        ShaderMetadata old = HlslTestEnvironment.Metadata("Features", "Features", "hlsl-3.0");
        Assert.Equal("POSITION0", old.VertexOutputs[0].Semantic + old.VertexOutputs[0].SemanticIndex);
        Assert.Equal(new[] { "COLOR0", "COLOR1" }, old.PixelOutputs.Select(element => element.Semantic + element.SemanticIndex).ToArray());
    }

    [Fact]
    public void A_value_a_constant_starts_with_is_in_the_metadata()
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Features", "Features");
        Assert.True(metadata.TryGetConstant("Pair", out int buffer, out ShaderConstant pair));
        Assert.Equal(-1, buffer);
        Assert.Equal(new byte[] { 0, 0, 0, 0x3F, 0, 0, 0, 0x40 }, pair.DefaultValue);
        Assert.True(metadata.TryGetConstant("Mode", out _, out ShaderConstant mode));
        Assert.Equal(new byte[] { 3, 0, 0, 0 }, mode.DefaultValue);
        Assert.True(metadata.TryGetConstant("Level", out _, out ShaderConstant level));
        Assert.Equal(new byte[] { 2, 0, 0, 0 }, level.DefaultValue);
        Assert.True(metadata.TryGetConstant("World", out _, out ShaderConstant world));
        Assert.Empty(world.DefaultValue);

        // HLSL 6.0: dxc ignores a value written in the HLSL, so it is in the metadata alone.
        ShaderMetadata newest = HlslTestEnvironment.Metadata("Features", "Features", "hlsl-6.0");
        Assert.True(newest.TryGetConstant("Pair", out _, out ShaderConstant newestPair));
        Assert.Equal(pair.DefaultValue, newestPair.DefaultValue);
        Assert.Contains("\nfloat2 Pair = float2(0.5, 2.0);\n", HlslTestEnvironment.Source("Features", "Features"));
        Assert.Contains("\nfloat2 Pair;\n", HlslTestEnvironment.Source("Features", "Features", "hlsl-6.0"));

        // Before 4.0 a constant is set through float registers, whatever its type: the bytes are the floats of its registers.
        ShaderMetadata old = HlslTestEnvironment.Metadata("Features", "Features", "hlsl-3.0");
        Assert.True(old.TryGetConstant("Mode", out _, out ShaderConstant oldMode));
        Assert.Equal(BitConverter.GetBytes(3f), oldMode.DefaultValue.Take(4).ToArray());
    }
}
