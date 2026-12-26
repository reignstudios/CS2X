using System.Text.RegularExpressions;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The metadata the HLSL target saves in the file of a shader (AGENTS.md, "HLSL target"): what
/// it says is what the HLSL declares, and where the compiler itself places it. The layout is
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
    public void The_metadata_says_what_the_shader_exposes(string project, string shader, string platform)
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata(project, shader, platform);
        Assert.Equal(Expected(project, $"{shader}.{platform}.metadata.txt"), ShaderText.Describe(metadata));
    }

    [Theory]
    [InlineData("Simple", "Simple", "hlsl-5.0")]
    [InlineData("Simple", "Simple", "hlsl-3.0")]
    [InlineData("Textured", "Textured", "hlsl-5.0")]
    [InlineData("Textured", "Textured", "hlsl-3.0")]
    public void The_file_of_a_built_shader_says_the_same(string project, string shader, string platform)
    {
        // The metadata of the file a build writes is the one a test reads without building: no other test changes it.
        ShaderBinary binary = HlslTestEnvironment.Binary(project, shader, platform);
        Assert.Equal(Expected(project, $"{shader}.{platform}.metadata.txt"), ShaderText.Describe(binary.Metadata));
    }

    [Fact]
    public void The_file_holds_what_the_emitter_described()
    {
        HlslShaderOutput shader = HlslTestEnvironment.Shader("Features", "Features");
        Assert.Equal(ShaderBinaryFormat.FileExtension, Path.GetExtension(shader.BinaryFile));
        Assert.Equal(Path.ChangeExtension(shader.SourceFile, ShaderBinaryFormat.FileExtension), shader.BinaryFile);

        ShaderMetadata described = HlslTestEnvironment.Metadata("Features", "Features");
        Assert.Equal("hlsl", described.Language);
        Assert.Equal("5.0", described.LanguageVersion);

        // The file is one binary: the same metadata, and the compiled program of each stage.
        ShaderBinary binary = HlslTestEnvironment.Binary("Features", "Features");
        Assert.Equal(ShaderBinaryFormat.Version, binary.FormatVersion);
        Assert.Equal(ShaderText.Describe(described), ShaderText.Describe(binary.Metadata));
        Assert.Equal(binary.Metadata.Stages.Select(stage => stage.Stage), binary.Programs.Select(program => program.Stage));
        Assert.Equal(File.ReadAllBytes(shader.BinaryFile), ShaderBinaryWriter.Write(shader.Binary!.Value));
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

        AssertLayout(metadata, vertex);
        AssertLayout(metadata, pixel);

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

    /// <summary>
    /// Every constant of the metadata is where the listing of the compiler has it, and no
    /// constant is in one and not in the other. Of an array of structs the compilers list the
    /// first element; the others follow it at equal distances, which is checked against the
    /// size the compiler gives for the whole array where it gives one.
    /// </summary>
    private static void AssertLayout(ShaderMetadata metadata, params string[] listings)
    {
        // A stage lists the buffers it reads, each with all its members: together the stages list every constant.
        var all = new HashSet<string>(StringComparer.Ordinal);
        foreach (string listing in listings) all.UnionWith(ListedLayout(metadata, listing));
        Assert.Equal(metadata.Constants.Length + metadata.ConstantBuffers.Sum(buffer => buffer.Constants.Length), all.Count);
    }

    private static HashSet<string> ListedLayout(ShaderMetadata metadata, string listing)
    {
        string compiler = HlslTestEnvironment.IsDxcListing(listing) ? "dxc" : "fxc";
        IReadOnlyList<HlslTestEnvironment.ListedConstant> listed = HlslTestEnvironment.ListedConstants(listing);
        Assert.NotEmpty(listed);
        var found = new HashSet<string>(StringComparer.Ordinal);
        foreach (HlslTestEnvironment.ListedConstant each in listed)
        {
            ShaderConstant[] all;
            string name = each.Name;
            if (each.Buffer == "$Globals")
            {
                all = metadata.Constants;
            }
            else
            {
                all = Assert.Single(metadata.ConstantBuffers, candidate => candidate.Name == each.Buffer).Constants;
                name = name.Substring(each.Buffer.Length + 1);
            }
            ShaderConstant constant = Assert.Single(all, candidate => candidate.Name == name);
            Assert.True(found.Add(each.Buffer + " " + name), name);
            Assert.True(each.Offset == constant.Offset, $"{each.Buffer} {name}: {compiler} has it at {each.Offset}, the metadata at {constant.Offset}");
            if (each.Size is int size) Assert.True(size == constant.Size, $"{each.Buffer} {name}: {compiler} gives it {size} bytes, the metadata {constant.Size}");
            Assert.True(each.ArrayLength == constant.ArrayLength, $"{each.Buffer} {name}: {compiler} has an array of {each.ArrayLength}, the metadata one of {constant.ArrayLength}");

            // The elements after the first of an array of structs: "Lights[0].Color" stands for
            // "Lights[1].Color" and so on, each array of the path with elements at equal distances.
            if (each.Lengths.Count == 0) continue;
            string[] parts = name.Split("[0].");
            Assert.Equal(each.Lengths.Count + 1, parts.Length);
            string Named(int[] indices) => string.Concat(parts.Select((part, i) => i < indices.Length ? part + "[" + indices[i] + "]." : part));
            var strides = new int[each.Lengths.Count];
            for (int level = 0; level < strides.Length; level++)
            {
                Assert.True(each.Lengths[level] > 1, name);
                var second = new int[strides.Length];
                second[level] = 1;
                strides[level] = Assert.Single(all, candidate => candidate.Name == Named(second)).Offset - constant.Offset;
                Assert.True(strides[level] > 0 && strides[level] % 16 == 0, $"{Named(second)}: the elements are {strides[level]} bytes apart");
            }
            var index = new int[strides.Length];
            while (true)
            {
                int level = index.Length - 1;
                while (level >= 0 && ++index[level] == each.Lengths[level]) index[level--] = 0;
                if (level < 0) break;
                string elementName = Named(index);
                ShaderConstant element = Assert.Single(all, candidate => candidate.Name == elementName);
                Assert.True(found.Add(each.Buffer + " " + elementName), elementName);
                Assert.Equal(constant.Offset + index.Select((at, i) => at * strides[i]).Sum(), element.Offset);
                Assert.Equal(constant.Size, element.Size);
                Assert.Equal(constant.Type, element.Type);
                Assert.Equal(constant.ArrayLength, element.ArrayLength);
            }
        }
        return found;
    }

    [Theory]
    [InlineData("hlsl-4.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void An_array_of_structs_is_where_the_compiler_places_it(string platform)
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Arrays", "Arrays", platform);
        string vertex = HlslTestEnvironment.Listing("Arrays", "Arrays", platform, ShaderStage.Vertex);
        string pixel = HlslTestEnvironment.Listing("Arrays", "Arrays", platform, ShaderStage.Pixel);
        AssertLayout(metadata, vertex, pixel);

        // Every element is in the metadata under its index, with every member of the struct.
        string[] names = metadata.Constants.Select(constant => constant.Name).ToArray();
        foreach (string name in new[] { "Lights[0].Direction", "Lights[0].Color", "Lights[0].Power", "Lights[2].Power", "Rigs[0].Lights[0].Direction", "Rigs[1].Lights[1].Power", "Rigs[1].Gain" })
        {
            Assert.Contains(name, names);
        }
        Assert.DoesNotContain("Lights", names);
        ShaderConstantBuffer scene = Assert.Single(metadata.ConstantBuffers);
        Assert.Contains(scene.Constants, constant => constant.Name == "Lamps[1].Color");
        Assert.Contains(scene.Constants, constant => constant.Name == "Rigs[1].Lights[0].Power");

        // An element starts a register of 16 bytes; the last one is not filled up, and what follows packs after it.
        ShaderConstant At(string name) => Assert.Single(metadata.Constants, constant => constant.Name == name);
        Assert.Equal(0, At("Ambient").Offset);
        Assert.Equal(16, At("Lights[0].Direction").Offset);
        Assert.Equal(32, At("Lights[0].Color").Offset);
        Assert.Equal(44, At("Lights[0].Power").Offset);
        Assert.Equal(48, At("Lights[1].Direction").Offset);
        Assert.Equal(80, At("Lights[2].Direction").Offset);
        Assert.Equal(108, At("Lights[2].Power").Offset);
        Assert.Equal(112, At("After").Offset);
        Assert.Equal(128, At("Rigs[0].Lights[0].Direction").Offset);
        Assert.Equal(At("Rigs[0].Lights[1].Power").Offset + 4, At("Rigs[0].Gain").Offset);
        Assert.Equal(At("Rigs[1].Gain").Offset + 4, At("Tail").Offset);

        // The size the compiler gives for a whole array, where it gives one (fxc, for a constant that is in no buffer).
        if (!HlslTestEnvironment.IsDxcListing(pixel))
        {
            Assert.Matches(@"\} Lights\[3\];\s+// Offset:\s+16 Size:\s+96\b", pixel);
            Assert.Matches(@"\} Rigs\[2\];\s+// Offset:\s+128 Size:\s+" + (At("Rigs[1].Gain").Offset + 4 - 128) + @"\b", pixel);
        }

        // A double starts at a multiple of 8, after a float as well (from HLSL 5.0 on).
        if (HlslTestEnvironment.Find(platform).IsAtLeast(5, 0))
        {
            Assert.Equal(0, At("Wide").Offset % 8);
            Assert.Equal(At("Wide").Offset + 8, At("Last").Offset);
            Assert.NotEqual(0, (At("Last").Offset + 4) % 8); // the float ends between two multiples of 8, and the double moves to the next
            Assert.Equal(At("Last").Offset + 8, At("Deep").Offset);
        }
    }

    [Fact]
    public void An_array_of_structs_is_registers_that_follow_each_other_before_4_0()
    {
        const string platform = "hlsl-3.0";
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Arrays", "Arrays", platform);
        Assert.True(AssertRegisters(metadata, "Arrays", "Arrays", platform) >= 6);

        // A Light is three registers (a float3, a float3, a float), and a Rig is two of them and one more.
        ShaderConstant At(string name) => Assert.Single(metadata.Constants, constant => constant.Name == name);
        int lights = At("Lights[0].Direction").Register;
        Assert.Equal(lights + 3, At("Lights[1].Direction").Register);
        Assert.Equal(lights + 8, At("Lights[2].Power").Register);
        Assert.Equal(lights + 9, At("After").Register);
        int rigs = At("Rigs[0].Lights[0].Direction").Register;
        Assert.Equal(rigs + 6, At("Rigs[0].Gain").Register);
        Assert.Equal(rigs + 7, At("Rigs[1].Lights[0].Direction").Register);
        Assert.Equal(rigs + 14, At("Tail").Register);
    }

    /// <summary>
    /// The registers of the constants and samplers a stage uses are those in the listing of
    /// fxc, for both stages. Returns how many were listed.
    /// </summary>
    private static int AssertRegisters(ShaderMetadata metadata, string project, string shader, string platform)
    {
        int found = 0;
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            IReadOnlyDictionary<string, string> registers = HlslTestEnvironment.ListedRegisters(HlslTestEnvironment.Listing(project, shader, platform, stage));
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
                    // A stage that reads only later members of the buffer has it from the first register it reads.
                    ShaderConstantBuffer buffer = metadata.ConstantBuffers.Single(candidate => candidate.Name == name);
                    int register = int.Parse(listed.Value.Substring(1), System.Globalization.CultureInfo.InvariantCulture);
                    Assert.True(register == buffer.Register || buffer.Constants.Any(constant => constant.Register == register), $"{name}: fxc has it at {listed.Value}, the metadata from c{buffer.Register}");
                }
                else
                {
                    // A struct is its members, one after the other, and an array of structs its elements: the listing has the constant, the metadata each member.
                    ShaderConstant[] parts = metadata.Constants.Where(constant => constant.Name == name || constant.Name.StartsWith(name + ".", StringComparison.Ordinal) || constant.Name.StartsWith(name + "[", StringComparison.Ordinal)).ToArray();
                    Assert.True(parts.Length > 0, name);
                    int register = int.Parse(listed.Value.Substring(1), System.Globalization.CultureInfo.InvariantCulture);
                    Assert.True(parts.Any(constant => constant.Register == register), $"{name}: fxc has it at {listed.Value}, the metadata from c{parts.Min(constant => constant.Register)}");
                    found++;
                    continue;
                }
                found++;
            }
        }
        return found;
    }

    /// <summary>
    /// A Texture2DArray is in the metadata as that kind of texture, at the slot the compiler
    /// has it at: the listing of fxc and of dxc names the kind ("2darray") and the slot of
    /// every texture a stage reads.
    /// </summary>
    [Theory]
    [InlineData("hlsl-4.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void A_Texture2DArray_is_the_kind_and_the_slot_the_compiler_reports(string platform)
    {
        HlslTestEnvironment.SkipWithoutCompiler(platform);
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Layers", "Layers", platform);

        Assert.Equal(new[] { "Base", "Sheets", "Masks", "Sky" }, metadata.Textures.Select(texture => texture.Name).ToArray());
        Assert.Equal(new[] { ShaderTextureKind.Texture2D, ShaderTextureKind.Texture2DArray, ShaderTextureKind.Texture2DArray, ShaderTextureKind.TextureCube }, metadata.Textures.Select(texture => texture.Kind).ToArray());
        Assert.Equal(new[] { 0, 1, 4, 2 }, metadata.Textures.Select(texture => texture.Slot).ToArray());

        // The vertex function reads one of them, the pixel function all four.
        Assert.Equal(ShaderStages.Vertex | ShaderStages.Pixel, metadata.Textures.Single(texture => texture.Name == "Sheets").Stages);
        Assert.Equal(ShaderStages.Pixel, metadata.Textures.Single(texture => texture.Name == "Masks").Stages);

        var kinds = new Dictionary<ShaderTextureKind, string>
        {
            [ShaderTextureKind.Texture2D] = "2d", [ShaderTextureKind.Texture3D] = "3d", [ShaderTextureKind.TextureCube] = "cube", [ShaderTextureKind.Texture2DArray] = "2darray"
        };
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            string listing = HlslTestEnvironment.Listing("Layers", "Layers", platform, stage);
            IReadOnlyDictionary<string, string> listedKinds = HlslTestEnvironment.ListedTextureKinds(listing);
            IReadOnlyDictionary<string, string> bindings = HlslTestEnvironment.ListedBindings(listing);
            ShaderStages flag = stage == ShaderStage.Vertex ? ShaderStages.Vertex : ShaderStages.Pixel;
            ShaderTextureInfo[] read = metadata.Textures.Where(texture => (texture.Stages & flag) != 0).ToArray();

            Assert.Equal(read.Select(texture => texture.Name).OrderBy(name => name, StringComparer.Ordinal), listedKinds.Keys.OrderBy(name => name, StringComparer.Ordinal));
            foreach (ShaderTextureInfo texture in read)
            {
                Assert.Equal(kinds[texture.Kind], listedKinds[texture.Name]);
                Assert.Equal("t" + texture.Slot, bindings[texture.Name]);
            }
        }
    }

    [Fact]
    public void The_64_bit_integers_are_where_dxc_places_them()
    {
        const string platform = "hlsl-6.0";
        ShaderMetadata metadata = HlslTestEnvironment.Metadata("Long", "Long", platform);
        string pixel = HlslTestEnvironment.Listing("Long", "Long", platform, ShaderStage.Pixel);
        Assert.True(HlslTestEnvironment.IsDxcListing(pixel));
        AssertLayout(metadata, pixel);

        // A 64-bit integer is 8 bytes at a multiple of 8, as a double is.
        ShaderConstant ticks = Assert.Single(metadata.Constants, constant => constant.Name == "Ticks");
        Assert.Equal("int64_t", ticks.Type.ToString());
        Assert.Equal(ShaderScalarType.Int64, ticks.Type.Scalar);
        Assert.Equal(24, ticks.Offset);
        Assert.Equal(8, ticks.Size);
        ShaderConstant mask = Assert.Single(metadata.Constants, constant => constant.Name == "Mask");
        Assert.Equal("uint64_t", mask.Type.ToString());
        Assert.Equal(40, mask.Offset);
        Assert.Equal(8, Assert.Single(metadata.Constants, constant => constant.Name == "Wide").Offset);

        // An element of an array starts a register of 16 bytes, and the last one is not filled up.
        ShaderConstant many = Assert.Single(metadata.Constants, constant => constant.Name == "Many");
        Assert.Equal(3, many.ArrayLength);
        Assert.Equal(40, many.Size);

        // The size dxc gives for all the loose constants is up to the end of the last one; the metadata has whole registers of 16 bytes.
        Match globals = Regex.Match(pixel, @"\} \$Globals;\s+; Offset:\s+0 Size:\s+(?<size>\d+)");
        Assert.True(globals.Success);
        Assert.Equal((int.Parse(globals.Groups["size"].Value) + 15) / 16 * 16, metadata.ConstantsSize);

        IReadOnlyDictionary<string, string> bindings = HlslTestEnvironment.ListedBindings(pixel);
        Assert.Equal("cb" + metadata.ConstantsSlot, bindings["$Globals"]);
        Assert.Equal("cb" + Assert.Single(metadata.ConstantBuffers).Slot, bindings["Totals"]);

        // The value a constant starts with keeps all 64 bits.
        Assert.Equal(BitConverter.GetBytes(-5000000000L), ticks.DefaultValue);
        Assert.Equal(BitConverter.GetBytes(0xFFFFFFFF00000001UL), mask.DefaultValue);
        Assert.Equal(BitConverter.GetBytes(long.MinValue), Assert.Single(metadata.Constants, constant => constant.Name == "Lowest").DefaultValue);
        Assert.Equal(BitConverter.GetBytes(3), Assert.Single(metadata.Constants, constant => constant.Name == "Small").DefaultValue);

        // The file says the same after it is read back, and its text names the types.
        string text = ShaderText.Describe(metadata);
        Assert.Contains("int64_t", text);
        Assert.Contains("uint64_t", text);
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
        Assert.Equal(found, AssertRegisters(metadata, "Features", "Features", platform));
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
