using System.Reflection;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the HLSL target (AGENTS.md, "HLSL target"): the shaders of a project are written
/// as HLSL that the compilers of every version take, with what the target promises of classes,
/// structs, stages and constants, and the analyzer refuses what a shader cannot have.
/// </summary>
public sealed class HlslTargetTests
{
    public static IEnumerable<TheoryDataRow<string>> EveryPlatform() => HlslTestEnvironment.Platforms().Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From20() => HlslTestEnvironment.PlatformsFrom(2, 0).Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From30() => HlslTestEnvironment.PlatformsFrom(3, 0).Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From40() => HlslTestEnvironment.PlatformsFrom(4, 0).Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From50() => HlslTestEnvironment.PlatformsFrom(5, 0).Select(name => new TheoryDataRow<string>(name));

    private static string Expected(string project, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)));
    }

    /// <summary>
    /// The file of a shader is the expected file, byte for byte: the text, and the end of
    /// every line. The text is compared first, so that a difference is shown as lines.
    /// </summary>
    private static void AssertWrittenAsExpected(string project, string shader, string platform)
    {
        string name = $"{shader}.{platform}.hlsl";
        Assert.Equal(Expected(project, name), HlslTestEnvironment.Source(project, shader, platform));
        Assert.Equal(File.ReadAllBytes(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)), HlslTestEnvironment.SourceBytes(project, shader, platform));
    }

    /// <summary>
    /// What CS2X writes is read and debugged by a person, so it is never packed: every line
    /// ends with CR LF, a line holds one statement or one declaration, a level is four spaces,
    /// and a blank line stands before every struct, constant buffer, group of constants and
    /// function. This holds for every shader of the tests, on the oldest and the newest
    /// way of writing HLSL.
    /// </summary>
    [Theory]
    [InlineData("Simple", "Simple", "hlsl-1.1")]
    [InlineData("Textured", "Textured", "hlsl-3.0")]
    [InlineData("Features", "Features", "hlsl-3.0")]
    [InlineData("Simple", "Simple", "hlsl-5.0")]
    [InlineData("Textured", "Textured", "hlsl-5.0")]
    [InlineData("Features", "Features", "hlsl-5.0")]
    [InlineData("Features", "Flat", "hlsl-5.0")]
    [InlineData("Language", "Probe", "hlsl-5.0")]
    [InlineData("Arrays", "Arrays", "hlsl-5.0")]
    [InlineData("Locals", "Locals", "hlsl-5.0")]
    [InlineData("Layers", "Layers", "hlsl-5.0")]
    [InlineData("Features", "Features", "hlsl-6.0")]
    [InlineData("Long", "Long", "hlsl-6.0")]
    public void A_shader_is_written_to_be_read(string project, string shader, string platform)
    {
        byte[] bytes = HlslTestEnvironment.SourceBytes(project, shader, platform);

        // Every line ends with CR LF, the file with the end of its last line, and nothing else is a control character.
        Assert.True(bytes.Length > 2 && bytes[^2] == (byte)'\r' && bytes[^1] == (byte)'\n', "The file does not end with CR LF.");
        for (int i = 0; i < bytes.Length; i++)
        {
            if (bytes[i] == (byte)'\n') Assert.True(i > 0 && bytes[i - 1] == (byte)'\r', $"A line feed without a carriage return at byte {i}.");
            else if (bytes[i] == (byte)'\r') Assert.True(i + 1 < bytes.Length && bytes[i + 1] == (byte)'\n', $"A carriage return without a line feed at byte {i}.");
            else Assert.True(bytes[i] >= 32, $"A control character ({bytes[i]}) at byte {i}: a level is four spaces, not a tab.");
        }

        string[] lines = HlslTestEnvironment.Source(project, shader, platform).Split('\n');
        Assert.True(lines.Length > 10, "A shader is more than a few lines.");
        Assert.Equal("", lines[^1]);
        // The blocks a line is in: for each, the level of what stands in it, and whether it is the block of a
        // "switch", where a "case" is at that level and what stands under it one deeper.
        var blocks = new Stack<(int Level, bool IsSwitch)>();
        string previous = "";
        for (int i = 0; i < lines.Length - 1; i++)
        {
            string line = lines[i];
            string where = $"{shader}.hlsl({i + 1}): {line}";
            if (line.Length == 0)
            {
                Assert.True(i > 0 && lines[i - 1].Length > 0, $"Two blank lines at line {i + 1}.");
                Assert.True(blocks.Count == 0, $"A blank line inside a block at line {i + 1}.");
                continue;
            }

            // No space at the end of a line, and four spaces for each level.
            Assert.False(line.EndsWith(' '), where);
            string text = line.TrimStart(' ');
            int indent = line.Length - text.Length;
            Assert.True(indent % 4 == 0, where);
            int level = indent / 4;
            bool label = text.StartsWith("case ", StringComparison.Ordinal) || text.StartsWith("default:", StringComparison.Ordinal);
            if (text.StartsWith('}'))
            {
                Assert.True(blocks.Count > 0, where);
                Assert.Equal(blocks.Pop().Level - 1, level);
            }
            else if (!text.StartsWith('#'))
            {
                int expected = blocks.Count == 0 ? 0 : blocks.Peek().Level + (blocks.Peek().IsSwitch && !label ? 1 : 0);
                Assert.True(level == expected, $"Level {level}, expected {expected}: {where}");
            }
            if (text == "{") blocks.Push((level + 1, previous.StartsWith("switch (", StringComparison.Ordinal)));

            // One statement on a line: a ";" ends the line, except in the head of a "for".
            int statements = text.Count(c => c == ';');
            if (text.StartsWith("for (", StringComparison.Ordinal)) Assert.Equal(2, statements);
            else if (!text.StartsWith("//", StringComparison.Ordinal)) Assert.True(statements <= 1 && (statements == 0 || text.EndsWith(';')), where);

            // A brace stands on a line of its own, so a block is seen as one ("};" ends a struct or a buffer, "{ a, b }" is a list of values).
            if (text.Contains('{') && !text.Contains('}')) Assert.Equal("{", text);
            if (text.Contains('}') && !text.Contains('{')) Assert.True(text is "}" or "};", where);

            // A blank line stands before what starts at the left edge with a block: a struct, a buffer, a function.
            if (indent == 0 && lines[i + 1] == "{") Assert.True(i == 0 || lines[i - 1].Length == 0, $"No blank line before: {where}");
            previous = text;
        }
        Assert.Empty(blocks);

        // A blank line stands between the constants and the textures with their samplers.
        for (int i = 1; i < lines.Length; i++)
        {
            bool resource = lines[i].Contains(" : register(t", StringComparison.Ordinal) || lines[i].Contains(" : register(s", StringComparison.Ordinal);
            bool before = lines[i - 1].Contains(" : register(t", StringComparison.Ordinal) || lines[i - 1].Contains(" : register(s", StringComparison.Ordinal);
            if (resource && !before && lines[i].Length - lines[i].TrimStart(' ').Length == 0) Assert.Equal("", lines[i - 1]);
        }
    }

    // ---- The compilers take what is written ----------------------------------------------------

    private static void AssertBuilds(string project, string platform, params string[] shaders)
    {
        HlslTestEnvironment.SkipWithoutCompiler(platform);
        HlslEmitResult emit = HlslTestEnvironment.Emit(project, platform);
        HlslBuildResult built = HlslTestEnvironment.Build(project, platform);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Empty(built.Diagnostics);
        Assert.Equal(shaders, emit.Shaders.Select(shader => shader.Name).ToArray());

        foreach (HlslShaderOutput shader in emit.Shaders)
        {
            ShaderMetadata metadata = ShaderMetadataReader.Read(shader.MetadataFile);
            Assert.NotEmpty(metadata.Stages);
            foreach (ShaderStageInfo stage in metadata.Stages)
            {
                // The metadata names the compiled stage, next to itself.
                Assert.Equal(shader.Name + (stage.Stage == ShaderStage.Vertex ? ".vs.cso" : ".ps.cso"), stage.CompiledFile);
                var file = new FileInfo(Path.Combine(emit.OutputDirectory, stage.CompiledFile));
                Assert.True(file.Exists && file.Length > 0, file.FullName);
                Assert.Equal(Path.GetFileName(shader.SourceFile), stage.SourceFile);
            }
        }
    }

    [Theory]
    [MemberData(nameof(EveryPlatform))]
    public void Every_version_compiles_the_simple_shader(string platform)
    {
        AssertBuilds("Simple", platform, "Simple");
    }

    [Theory]
    [MemberData(nameof(From20))]
    public void The_inherited_shader_compiles(string platform)
    {
        AssertBuilds("Textured", platform, "Textured");
    }

    [Theory]
    [MemberData(nameof(From30))]
    public void The_shader_with_every_feature_compiles(string platform)
    {
        AssertBuilds("Features", platform, "Features", "Flat");
    }

    [Theory]
    [MemberData(nameof(From50))]
    public void The_shader_with_the_rest_of_the_subset_compiles(string platform)
    {
        AssertBuilds("Language", platform, "Probe");
    }

    [Theory]
    [MemberData(nameof(From30))]
    public void The_shader_with_arrays_compiles(string platform)
    {
        AssertBuilds("Arrays", platform, "Arrays");
    }

    [Theory]
    [MemberData(nameof(From20))]
    public void The_shader_with_local_arrays_compiles(string platform)
    {
        AssertBuilds("Locals", platform, "Locals");
    }

    [Theory]
    [MemberData(nameof(From40))]
    public void The_shader_with_arrays_of_textures_compiles(string platform)
    {
        AssertBuilds("Layers", platform, "Layers");
    }

    [Fact]
    public void The_shader_with_64_bit_integers_compiles_for_6_0()
    {
        AssertBuilds("Long", "hlsl-6.0", "Long");
    }

    [Fact]
    public void The_pixel_shaders_of_1_x_are_compiled_by_the_legacy_compiler()
    {
        var version = new HlslVersion(HlslTestEnvironment.Find("hlsl-1.1"));
        Assert.Equal("vs_1_1", version.VertexProfile);
        Assert.Equal("ps_1_1", version.PixelProfile);
        Assert.Equal("vs_1_1", new HlslVersion(HlslTestEnvironment.Find("hlsl-1.4")).VertexProfile);
        Assert.True(HlslToolchain.IsLegacyPixelProfile("ps_1_4"));
        Assert.False(HlslToolchain.IsLegacyPixelProfile("ps_2_0"));

        // /LD is what makes the fxc of June 2010 load the compiler that still has ps_1_x.
        var stage = new HlslStageBuild("a.hlsl", "ps_1_1", "Pixel", "a.cso");
        Assert.Contains("/LD", HlslToolchain.Arguments("fxc.exe", stage));
        Assert.DoesNotContain("/LD", HlslToolchain.Arguments("fxc.exe", new HlslStageBuild("a.hlsl", "ps_2_0", "Pixel", "a.cso")));
        Assert.DoesNotContain("/LD", HlslToolchain.Arguments("fxc.exe", new HlslStageBuild("a.hlsl", "vs_1_1", "Vertex", "a.cso")));

        if (HlslToolchain.FindLegacyFxc() == null)
        {
            Assert.Null(HlslToolchain.CompilerFor("ps_1_1"));
            Assert.Contains("June 2010", HlslToolchain.MissingMessage("ps_1_1"));
        }
        else
        {
            Assert.Equal(HlslToolchain.FindLegacyFxc(), HlslToolchain.CompilerFor("ps_1_1"));
        }
    }

    // ---- What is written -------------------------------------------------------------------------

    [Theory]
    [InlineData("hlsl-1.1")]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void The_simple_shader_is_written_as_expected(string platform)
    {
        AssertWrittenAsExpected("Simple", "Simple", platform);
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    public void The_inherited_shader_is_written_as_expected(string platform)
    {
        AssertWrittenAsExpected("Textured", "Textured", platform);
    }

    [Fact]
    public void Only_a_class_marked_ShaderEmit_is_written()
    {
        // Unlit is a shader, and the class Textured derives from. It is not marked, so nothing is written for it.
        HlslEmitResult emit = HlslTestEnvironment.Emit("Textured");
        HlslShaderOutput shader = Assert.Single(emit.Shaders);
        Assert.Equal("Textured", shader.Name);
        string[] files = Directory.GetFiles(emit.OutputDirectory).Select(Path.GetFileName).Where(name => !name!.EndsWith(".cso", StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToArray()!;
        Assert.Equal(new[] { "Textured.hlsl", "Textured.shadermeta" }, files);
    }

    [Fact]
    public void A_shader_is_one_program_with_everything_of_its_base_classes()
    {
        string source = HlslTestEnvironment.Source("Textured", "Textured");

        // No class is left: the fields of both classes are the constants of the one program.
        Assert.DoesNotContain("this", source);
        Assert.DoesNotContain("Unlit.", source);
        Assert.Contains("\nfloat4x4 World;\n", source);
        Assert.Contains("\nfloat FogDensity = 0.5;\n", source);

        // A virtual method is the override of the class that is written. The method it overrides
        // is a function of its own, under the name of its class, and base.Shade() calls it.
        Assert.Contains(HlslTestEnvironment.Lines("""

            float4 Unlit_Shade(PixelInput input)
            {
                return input.Color;
            }

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""

            float4 Shade(PixelInput input)
            {
                float4 color = Unlit_Shade(input) * Diffuse.Sample(Linear, input.UV);

            """), source);

        // The pixel function of the base class calls the virtual method: that is the override. There is no table.
        Assert.Contains(HlslTestEnvironment.Lines("""

            PixelOutput Pixel(PixelInput input)
            {
                PixelOutput output;
                output.Color = Shade(input);
                return output;
            }

            """), source);

        // A function is written before the functions that call it.
        Assert.True(source.IndexOf("float4 Unlit_Shade(", StringComparison.Ordinal) < source.IndexOf("float4 Shade(", StringComparison.Ordinal));
        Assert.True(source.IndexOf("float4 Shade(", StringComparison.Ordinal) < source.IndexOf("PixelOutput Pixel(", StringComparison.Ordinal));
    }

    [Fact]
    public void Structs_of_a_stage_are_HLSL_structs_with_semantics()
    {
        string source = HlslTestEnvironment.Source("Textured", "Textured");
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct VertexInput
            {
                float3 Position : POSITION0;
                float3 Normal : NORMAL0;
                float2 UV : TEXCOORD0;
                float4 Color : COLOR0;
            };

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct PixelInput
            {
                float4 Position : SV_Position;
                float2 UV : TEXCOORD0;
                float3 Normal : TEXCOORD1;
                float4 Color : COLOR0;
            };

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct PixelOutput
            {
                float4 Color : SV_Target0;
            };

            """), source);

        // A struct that is no part of a stage has no semantics.
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct PerFrame
            {
                float4x4 ViewProjection;
                float3 LightDirection;
                float Ambient;
            };

            """), source);

        // Before 4.0 the semantics are those of Direct3D 9.
        string old = HlslTestEnvironment.Source("Textured", "Textured", "hlsl-3.0");
        Assert.Contains(HlslTestEnvironment.Lines("""
                float4 Position : POSITION0;
                float2 UV : TEXCOORD0;
            """), old);
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct PixelOutput
            {
                float4 Color : COLOR0;
            };

            """), old);
    }

    [Fact]
    public void An_intrinsic_is_the_HLSL_function_itself()
    {
        string source = HlslTestEnvironment.Source("Textured", "Textured");
        Assert.Contains("float light = saturate(dot(normalize(input.Normal), -Frame.LightDirection)) + Frame.Ambient;", source);
        Assert.Contains("output.Position = mul(world, Frame.ViewProjection);", source);
        Assert.Contains("color.xyz = lerp(color.xyz, (float3)(Colors_Brightness(color.xyz)), FogDensity);", source);

        // A texture is read with the function its version has.
        Assert.Contains("Diffuse.Sample(Linear, input.UV)", source);
        Assert.Contains("tex2D(Diffuse, input.UV)", HlslTestEnvironment.Source("Textured", "Textured", "hlsl-3.0"));
        Assert.Contains("texCUBE(Sky, ", HlslTestEnvironment.Source("Features", "Features", "hlsl-3.0"));
    }

    [Fact]
    public void An_enum_is_a_define_for_each_member()
    {
        string source = HlslTestEnvironment.Source("Textured", "Textured");
        Assert.Contains(HlslTestEnvironment.Lines("""
            #define Fog_None 0
            #define Fog_Linear 1
            #define Fog_Squared 2

            """), source);
        Assert.Contains("\nint FogMode;\n", source);
        Assert.Contains(HlslTestEnvironment.Lines("""
            switch (FogMode)
                {
                    case Fog_Linear:

            """), source);

        string features = HlslTestEnvironment.Source("Features", "Features");
        Assert.Contains(HlslTestEnvironment.Lines("""
            #define Quality_Low 1
            #define Quality_Medium 2
            #define Quality_High 4

            """), features);
        Assert.Contains("\nint Level = Quality_Medium;\n", features);
        Assert.Contains("if ((Level == Quality_High) || (Level == Quality_Medium))", features);

        // A shader that does not use an enum does not have its names.
        Assert.DoesNotContain("#define", HlslTestEnvironment.Source("Features", "Flat"));
    }

    [Fact]
    public void A_static_class_is_functions_and_constants_under_its_name()
    {
        string source = HlslTestEnvironment.Source("Features", "Features");
        Assert.Contains("\nstatic const float2 Maths_Unit = float2(1.0, 1.0);\n", source);
        Assert.Contains("\nstatic int Maths_Calls = 0;\n", source);
        Assert.Contains("\nvoid Maths_Split(float4 value, out float3 color, out float alpha)\n", source);
        Assert.Contains("\nvoid Maths_Scale(inout float3 value, float by)\n", source);
        Assert.Contains("Maths_Split(albedo, color, alpha);", source);
        Assert.Contains("Maths_Scale(color, Loops(input.Fog));", source);

        // A const of C# is its value where it is used.
        Assert.Contains("for (int i = 0; i < 4; i++)", source);

        // Two methods of one name are two functions.
        Assert.Equal(2, Regex.Matches(source, @"\n(float|float3) Maths_Square(_2)?\(").Count);
    }

    [Fact]
    public void A_struct_with_methods_is_a_struct_and_functions_that_take_it()
    {
        string source = HlslTestEnvironment.Source("Features", "Features");
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct Accumulator
            {
                float3 Sum;
                float Weight;
            };

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""

            Accumulator Accumulator_new(float3 start)
            {
                Accumulator self = (Accumulator)0;
                self.Sum = start;
                self.Weight = 1.0;
                return self;
            }

            """), source);

        // A method that changes the struct takes it as inout; one that only reads it takes a copy.
        Assert.Contains("\nvoid Accumulator_Add(inout Accumulator self, float3 value, float weight)\n", source);
        Assert.Contains("\nfloat3 Accumulator_Average(Accumulator self)\n", source);
        Assert.Contains("Accumulator total = Accumulator_new(Lit(normal, Lamp));", source);
        Assert.Contains("Accumulator_Add(total, Lit(normal, Scene.Sun), Scene.AfterStruct + AfterStruct);", source);
    }

    [Fact]
    public void What_the_subset_unfolds_is_plain_functions()
    {
        string source = HlslTestEnvironment.Source("Language", "Probe");

        // An interface is a type class: a method that takes one is written once for each struct it is called with.
        Assert.Contains(HlslTestEnvironment.Lines("""

            float Tools_Measure(Circle shape)
            {
                return Circle_Area(shape) * 2.0;
            }

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""

            float Tools_Measure_2(Box shape)
            {
                return Box_Area(shape) * 2.0;
            }

            """), source);
        Assert.Contains("float area = Tools_Measure(circle) + Tools_Measure_2(both);", source);

        // A generic method is written once for each type it is called with. HLSL has no generics.
        Assert.Contains("\nfloat Tools_Pick(bool first, float a, float b)\n", source);
        Assert.Contains("\nfloat3 Tools_Pick_2(bool first, float3 a, float3 b)\n", source);

        // An operator of a struct is a function.
        Assert.Contains("\nBox Box_op_Addition(Box left, Box right)\n", source);
        Assert.Contains("Box both = Box_op_Addition(box, unit);", source);

        // An object initializer is statements before the declaration it stands in.
        Assert.Contains(HlslTestEnvironment.Lines("""
                temp0 = (Box)0;
                temp0.Size = Tools_Unit;
                temp0.Count = 1;
                temp0.Solid = true;
                Box unit = temp0;

            """), source);

        // A name HLSL keeps for itself is changed, and an out variable is a local of the function.
        Assert.Contains("bool Tools_Try(float value, out float half_)", source);
        Assert.Contains("if (Tools_Try(area, half_))", source);

        // double is written as double, and an array of a struct is an HLSL array.
        Assert.Contains("double wide = (Precise * 6.283185307179586L) + 0.25L;", source);
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct Kernel
            {
                float Weights[3];
                float Scale;
            };

            """), source);
        Assert.Contains("found += Blur.Weights[x] * Blur.Scale;", source);
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void An_array_of_structs_is_an_HLSL_array(string platform)
    {
        string source = HlslTestEnvironment.Source("Arrays", "Arrays", platform);
        bool modern = HlslTestEnvironment.Find(platform).IsAtLeast(4, 0);

        // As a constant of the shader, with its length.
        Assert.Matches(modern ? @"\nLight Lights\[3\];\n" : @"\nLight Lights\[3\] : register\(c\d+\);\n", source);
        Assert.Matches(modern ? @"\nRig Rigs\[2\];\n" : @"\nRig Rigs\[2\] : register\(c\d+\);\n", source);

        // In a struct, and in the struct of a constant buffer. A struct is written after the structs its arrays are made of.
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct Rig
            {
                Light Lights[2];
                float Gain;
            };

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""
                float Lead;
                Light Lamps[2];
                float After;
                Rig Rigs[2];
                float End;
            };

            """), source);
        Assert.True(source.IndexOf("struct Light\n", StringComparison.Ordinal) < source.IndexOf("struct Rig\n", StringComparison.Ordinal));

        // An element is a struct like any other: a member of it is read, it is passed and it is copied.
        Assert.Contains("gain += (Scene.Lamps[i].Power * Scene.Rigs[i].Gain) + Scene.Rigs[i].Lights[1].Power;", source);
        Assert.Contains("color = color + Lit(normal, Lights[i]);", source);
        Assert.Contains("Light first = Rigs[0].Lights[0];", source);
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void An_array_that_is_a_local_is_an_HLSL_array(string platform)
    {
        string source = HlslTestEnvironment.Source("Locals", "Locals", platform);
        HlslPlatform version = HlslTestEnvironment.Find(platform);

        // "new T[n]" is an array of zeros, and a list of values is the list of HLSL. The length is in the type.
        Assert.Contains(HlslTestEnvironment.Lines("""
                float weights[3] = { 0.25, 0.5, 0.25 };
                float2 offsets[3] = (float2[3])0;
                Tap taps[3] = (Tap[3])0;

            """), source);
        Assert.Contains("    float2 corners[4] = { float2(0.0, 0.0), float2(1.0, 0.0), float2(0.0, 1.0), float2(1.0, 1.0) };\n", source);
        Assert.Contains("    int steps[3] = { 2, 1, 0 };\n", source);

        // The length of an array is a number: of a local, of a field of the shader, of a field of a struct.
        Assert.Contains(HlslTestEnvironment.Lines("""
                float scales[4] = (float[4])0;
                for (int i = 0; i < 4; i++)

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""
                for (int i = 0; i < 3; i++)
                {
                    sum += kernel.Weights[i];

            """), source);

        // Elements are read and written, and an element that is a struct is one like any other.
        Assert.Contains(HlslTestEnvironment.Lines("""
                    offsets[i] = float2(i - 1, 0.0) * Gain;
                    taps[i].Offset = offsets[i];
                    taps[i].Weight = weights[i];

            """), source);
        Assert.Contains("    weights[last] *= steps[0];\n", source);
        Assert.Contains("corners[Pick] * scales[Pick]", source);

        // The array of a struct is part of it: "new" sets it to zeros.
        Assert.Contains(HlslTestEnvironment.Lines("""
                Kernel kernel;
                kernel.Weights = (float[3])0;
                kernel.Scale = Gain;
                kernel.Weights[1] = weights[1];
                kernel.Weights[2] += taps[2].Weight;

            """), source);

        // An element is written at an index of the run from 4.0 on, and in a struct or a vector from 6.0 on.
        Assert.Equal(version.IsAtLeast(4, 0), source.Contains(HlslTestEnvironment.Lines("""
                weights[Pick] = Table[Pick];
                taps[Pick].Weight += 1.0;

            """), StringComparison.Ordinal));
        Assert.Equal(version.IsAtLeast(6, 0), source.Contains("    kernel.Weights[Pick] = 1.0;\n", StringComparison.Ordinal));
        Assert.Equal(version.IsAtLeast(6, 0), source.Contains("    mask[Pick] = 1.0;\n", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("hlsl-4.0")]
    [InlineData("hlsl-6.0")]
    public void A_Texture2DArray_is_the_texture_of_HLSL(string platform)
    {
        string source = HlslTestEnvironment.Source("Layers", "Layers", platform);

        // The texture, at the slot it is given or the next free one.
        Assert.Contains(HlslTestEnvironment.Lines("""

            Texture2D Base : register(t0);
            Texture2DArray Sheets : register(t1);
            Texture2DArray Masks : register(t4);
            TextureCube Sky : register(t2);

            """), source);

        // It is read at x, y and the number of the texture, with the functions HLSL has for it.
        Assert.Contains(HlslTestEnvironment.Lines("""
                float3 place = float3(input.UV, Layer);
                float4 color = Sheets.Sample(Linear, place);

            """), source);
        Assert.Contains("    color = color + Sheets.SampleLevel(Linear, place, 1.0);\n", source);
        Assert.Contains("    color = color + Sheets.SampleBias(Linear, place, 0.5);\n", source);
        Assert.Contains("    color = color + Sheets.SampleGrad(Linear, place, ddx(input.UV), ddy(input.UV));\n", source);
        Assert.Contains("    color = color + Sheets.Load(int4(1, 2, 3, 0));\n", source);
        Assert.Contains("    output.Height = Sheets.SampleLevel(Linear, float3(input.UV, Layer), 0.0).x;\n", source);

        // No version before 4.0 has it: the analyzer says so, and nothing is written.
        foreach (string older in new[] { "hlsl-1.1", "hlsl-2.0", "hlsl-3.0" })
        {
            HlslCompileResult refused = HlslTestEnvironment.Transpile("Layers", older);
            Assert.False(refused.Success);
            Assert.Null(refused.Emit);
            Assert.Contains(refused.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054"
                && diagnostic.Message.Contains("'Texture2DArray' needs HLSL 4.0, and the shaders are built for HLSL " + older.Substring(5), StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// The projects Diagnostics/Writes30 and Writes50 hold, next to what the analyzer refuses
    /// for their version, the forms it lets through. Without the refused lines the compiler of
    /// that version must take what is left: the analyzer refuses no more than the compiler does.
    /// </summary>
    [Theory]
    [InlineData("Writes30")]
    [InlineData("Writes50")]
    public void What_the_analyzer_lets_be_written_the_compiler_takes(string name)
    {
        string original = HlslTestEnvironment.ProjectDirectory("Diagnostics/" + name);
        string[] lines = File.ReadAllLines(Path.Combine(original, "Shaders.cs"));
        string platform = PlatformLine.Match(lines[0]).Groups["name"].Value;
        HlslTestEnvironment.SkipWithoutCompiler(platform);

        string project = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "accepted", name);
        if (Directory.Exists(project)) Directory.Delete(project, recursive: true);
        Directory.CreateDirectory(project);
        File.Copy(Path.Combine(original, name + ".csproj"), Path.Combine(project, name + ".csproj"));
        File.WriteAllLines(Path.Combine(project, "Shaders.cs"), lines.Where(line => !Expectation.IsMatch(line)));
        File.WriteAllText(Path.Combine(project, "Directory.Build.props"),
            File.ReadAllText(Path.Combine(HlslTestEnvironment.ShadersDirectory, "Directory.Build.props")).Replace(@"$(MSBuildThisFileDirectory)..\..\", TestEnvironment.RepositoryRoot + Path.DirectorySeparatorChar));

        var options = new HlslEmitterOptions { Platform = HlslTestEnvironment.Find(platform) };
        HlslCompileResult compiled = HlslCompiler.Compile(project, project + "-out", options);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        HlslBuildResult built = HlslBuilder.Build(compiled.Emit!, options);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));

        // HLSL 6.0 has every one of them: there the whole project is written and compiled.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-6.0");
        HlslBuildResult six = HlslTestEnvironment.Build("Diagnostics/" + name, "hlsl-6.0");
        Assert.True(six.Success, string.Join("\n", six.Diagnostics));
    }

    [Fact]
    public void long_and_ulong_are_the_64_bit_integers_of_6_0()
    {
        string source = HlslTestEnvironment.Source("Long", "Long", "hlsl-6.0");

        // The types, as constants, in a struct, in a constant buffer and as an array.
        Assert.Contains("\nint64_t Ticks;\n", source);
        Assert.Contains("\nuint64_t Mask;\n", source);
        Assert.Contains("\nint64_t Lowest;\n", source);
        Assert.Contains("\nint64_t Many[3];\n", source);
        Assert.Contains(HlslTestEnvironment.Lines("""
            struct Counters
            {
                float First;
                int64_t Big;
                uint64_t Bits;
                float After;
            };

            """), source);
        Assert.Contains("    uint64_t Masks[2];\n", source);

        // A number of 64 bits has the suffix of one, so the compiler does not read it as an int.
        Assert.Contains("int64_t a = (Ticks + 10000000LL) + 5000000000LL;", source);
        Assert.Contains("\nstatic const uint64_t Clock_All = 18446744073709551615ULL;\n", source);
        Assert.Contains("uint64_t d = max(b, 2ULL) % 7ULL;", source);

        // The operators and the functions are those of HLSL, and a switch over a long is a switch.
        Assert.Contains("uint64_t b = (Mask >> 3) ^ Clock_All;", source);
        Assert.Contains("int64_t c = clamp(max(abs(a), 7LL), 1LL, min(a, 9LL));", source);
        Assert.Contains("int e = ((int)(c % 10LL)) + sign(a);", source);
        Assert.Contains(HlslTestEnvironment.Lines("""
                switch (value)
                {
                    case 1LL:
                        return 1.0;
                    case 5000000000LL:

            """), source);
        Assert.Contains(HlslTestEnvironment.Lines("""

            int64_t Clock_Twice(int64_t value)
            {
                return value * 2LL;
            }

            """), source);

        // No version before 6.0 has them: the analyzer says so for each of them.
        foreach (string platform in new[] { "hlsl-1.1", "hlsl-3.0", "hlsl-4.0", "hlsl-5.0", "hlsl-5.1" })
        {
            HlslCompileResult older = HlslTestEnvironment.Transpile("Long", platform);
            Assert.False(older.Success);
            Assert.Null(older.Emit);
            Assert.Contains(older.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("'long' needs HLSL 6.0", StringComparison.Ordinal));
            Assert.Contains(older.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("'ulong' needs HLSL 6.0", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void A_switch_is_a_chain_of_tests_before_4_0()
    {
        string modern = HlslTestEnvironment.Source("Features", "Features");
        Assert.Contains(HlslTestEnvironment.Lines("""
            switch (mode)
                {
                    case 0:

            """), modern);
        Assert.Contains(HlslTestEnvironment.Lines("""
                    case 1:
                    case 2:

            """), modern);
        Assert.DoesNotContain("#pragma", modern);

        // A section that is left before its end needs something "break" can leave: a loop that runs once.
        string old = HlslTestEnvironment.Source("Features", "Features", "hlsl-3.0");
        Assert.DoesNotContain("switch", old);
        Assert.Contains(HlslTestEnvironment.Lines("""
                do
                {
                    if (mode == 0)
                    {
                        result = value;
                        break;
                    }
                    else if ((mode == 1) || (mode == 2))

            """), old);
        Assert.Contains("    while (false);\n", old);
        Assert.Contains("#pragma warning(disable : 3557)\n", old);

        // Where every section ends with its break, the chain needs no loop.
        string textured = HlslTestEnvironment.Source("Textured", "Textured", "hlsl-3.0");
        Assert.Contains("if (selector0 == Fog_Linear)", textured);
        Assert.Contains("else if (selector0 == Fog_Squared)", textured);
        Assert.DoesNotContain("while (false)", textured);
        Assert.DoesNotContain("#pragma", textured);
    }

    [Fact]
    public void A_version_symbol_chooses_what_is_compiled()
    {
        // The shader has bitwise operators under #if CS2X_HLSL_4_0_OR_GREATER.
        Assert.Contains("int bits = (Mode & 6) | ((Mode << 2) ^ (~Mode));", HlslTestEnvironment.Source("Features", "Features", "hlsl-4.0"));
        Assert.Contains("uint mask = ((uint)(bits)) >> 1;", HlslTestEnvironment.Source("Features", "Features", "hlsl-6.0"));
        Assert.DoesNotContain("bits", HlslTestEnvironment.Source("Features", "Features", "hlsl-3.0"));

        IReadOnlyDictionary<string, bool> symbols = HlslEmitter.BuildSymbols(new HlslEmitterOptions { Platform = HlslTestEnvironment.Find("hlsl-4.1") });
        Assert.True(symbols["CS2X_HLSL"]);
        Assert.True(symbols["CS2X_HLSL_4_1"]);
        Assert.False(symbols["CS2X_HLSL_4_0"]);
        Assert.False(symbols["CS2X_HLSL_5_0"]);
        Assert.True(symbols["CS2X_HLSL_1_1_OR_GREATER"]);
        Assert.True(symbols["CS2X_HLSL_4_0_OR_GREATER"]);
        Assert.True(symbols["CS2X_HLSL_4_1_OR_GREATER"]);
        Assert.False(symbols["CS2X_HLSL_5_0_OR_GREATER"]);
    }

    [Fact]
    public void The_same_project_is_written_the_same_way_twice()
    {
        var written = new List<string>();
        foreach (string name in new[] { "Features-first", "Features-again" })
        {
            string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, name);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            HlslCompileResult compiled = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Features"), output, new HlslEmitterOptions { Platform = HlslTestEnvironment.Find(HlslTestEnvironment.PlatformName) });
            Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
            written.Add(output);
        }
        foreach (string file in new[] { "Features.hlsl", "Features.shadermeta", "Flat.hlsl", "Flat.shadermeta" })
        {
            Assert.Equal(File.ReadAllBytes(Path.Combine(written[0], file)), File.ReadAllBytes(Path.Combine(written[1], file)));
        }
        Assert.Equal(HlslTestEnvironment.SourceBytes("Features", "Features"), File.ReadAllBytes(Path.Combine(written[1], "Features.hlsl")));
    }

    // ---- What the analyzer refuses ---------------------------------------------------------------

    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);
    private static readonly Regex PlatformLine = new(@"^//\s*platform:\s*(?<name>\S+)\s*$", RegexOptions.Compiled);

    public static IEnumerable<TheoryDataRow<string>> Refused()
    {
        foreach (string directory in Directory.GetDirectories(HlslTestEnvironment.ProjectDirectory("Diagnostics")).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            yield return new TheoryDataRow<string>(Path.GetFileName(directory));
        }
    }

    /// <summary>
    /// Every project under Tests/Shaders/Diagnostics is one CS2X must refuse. A line that must be
    /// reported ends with "// expect: ID [ID...]"; the test fails when an expected error is
    /// missing and when an error is reported anywhere else. The first line of the file names the
    /// version it is built for ("// platform: hlsl-3.0") where that is not the default.
    /// </summary>
    [Theory]
    [MemberData(nameof(Refused))]
    public void Reports_exactly_the_expected_errors(string name)
    {
        string project = "Diagnostics/" + name;
        string file = Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs");
        string[] lines = File.ReadAllLines(file);
        Match platform = PlatformLine.Match(lines[0]);

        var expected = new SortedSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)) expected.Add($"line {i + 1}: {id}");
        }
        Assert.True(expected.Count > 0, $"{name} has no '// expect:' comments.");

        HlslCompileResult result = HlslTestEnvironment.Transpile(project, platform.Success ? platform.Groups["name"].Value : HlslTestEnvironment.PlatformName);
        var actual = new SortedSet<string>(StringComparer.Ordinal);
        foreach (CompilerDiagnostic diagnostic in result.Diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            bool inFile = diagnostic.File != null && string.Equals(Path.GetFullPath(diagnostic.File), file, StringComparison.OrdinalIgnoreCase);
            actual.Add(inFile ? $"line {diagnostic.Line}: {diagnostic.Id}" : $"{diagnostic.File}({diagnostic.Line}): {diagnostic.Id}");
        }

        string details = "All diagnostics:\n" + string.Join("\n", result.Diagnostics);
        Assert.True(expected.SetEquals(actual), $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\n{details}");
        Assert.Null(result.Emit);
    }

    private static void AssertReports(string project, string platform, string id, string message)
    {
        HlslCompileResult result = HlslTestEnvironment.Transpile(project, platform);
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == id && diagnostic.Message.Contains(message, StringComparison.Ordinal));
    }

    [Fact]
    public void The_errors_say_what_a_shader_has_instead()
    {
        AssertReports("Diagnostics/Classes", "hlsl-5.0", "CS2X1050",
            "Class 'Helper' is neither a shader nor static: the CS2X HLSL target has a class only as a shader (a class that derives from CS2X.Shader) or as a static class of functions and constants; a value is a struct");
        AssertReports("Diagnostics/Classes", "hlsl-5.0", "CS2X1051", "'Helper' cannot be the type of a local: a shader has no objects and no references, so a class is never a value; use a struct");
        AssertReports("Diagnostics/Classes", "hlsl-5.0", "CS2X1058", "'Constant': a field of a shader cannot be written by the shader: it is a constant, which the program that draws with the shader sets");
        AssertReports("Diagnostics/Classes", "hlsl-5.0", "CS2X1058", "'Marked': an abstract class cannot be marked [ShaderEmit]");
        AssertReports("Diagnostics/Statements", "hlsl-5.0", "CS2X1052", "'try' is not supported by the CS2X HLSL target: a shader has no exceptions");
        AssertReports("Diagnostics/Statements", "hlsl-5.0", "CS2X1053", "'Ping' calls itself (through Pong): HLSL has no recursion");
        AssertReports("Diagnostics/Statements", "hlsl-5.0", "CS2X1053", "'Shade' calls itself (directly)");
        AssertReports("Diagnostics/Stages", "hlsl-5.0", "CS2X1056", "'PlainIn': a vertex function takes one parameter, the vertex it reads: a struct marked [VertexIn]");
        AssertReports("Diagnostics/Stages", "hlsl-5.0", "CS2X1056", "'Number': a pixel function returns what it writes: a struct marked [PixelOut], or the color itself as a Float4");
        AssertReports("Diagnostics/Stages", "hlsl-5.0", "CS2X1057", "'Unnamed': the field does not say what it is");
        AssertReports("Diagnostics/Arrays", "hlsl-5.0", "CS2X1058", "'Buffers': 'Frame' is marked [ConstantBuffer], and a constant buffer is one buffer: a shader has no array of them");
        AssertReports("Diagnostics/Arrays", "hlsl-5.0", "CS2X1058", "'Children': struct 'Node' holds itself through this array");
        AssertReports("Diagnostics/Arrays", "hlsl-5.0", "CS2X1055", "Type 'Texture2D[]' is not supported by the CS2X HLSL target: an array of a shader has one dimension and is an array of numbers, vectors, matrices or structs of those");
        AssertReports("Diagnostics/Locals", "hlsl-6.0", "CS2X1055", "Type 'float[]' is not supported by the CS2X HLSL target: an array that is a local is made where it is declared, with a length that is a constant: 'float[] sized = new float[3];'. HLSL has the length of an array in its type, and its array is a value, not a reference");
        AssertReports("Diagnostics/Locals", "hlsl-6.0", "CS2X1055", "an array cannot be the type of a parameter: HLSL has no array without a length, so an array is a local made where it is declared ('float[] w = new float[3];'), or a field of a shader or of a struct with [ArrayLength(n)]");
        AssertReports("Diagnostics/Locals", "hlsl-6.0", "CS2X1052", "An array made here is not supported by the CS2X HLSL target: HLSL has no array that is made when the shader runs");
        AssertReports("Diagnostics/Locals", "hlsl-6.0", "CS2X1052", "Storing an array in a variable is not supported by the CS2X HLSL target: an array of C# is a reference and an array of HLSL is a value");
        AssertReports("Diagnostics/Locals", "hlsl-6.0", "CS2X1052", "Comparing arrays is not supported by the CS2X HLSL target");
        AssertReports("Diagnostics/Locals", "hlsl-6.0", "CS2X1058", "'Weights': the array of the field has 3 elements and is part of the struct. 'new' can only set it to zeros, with that length and no values: '= new float[3]'");
    }

    [Fact]
    public void The_version_decides_what_is_refused()
    {
        AssertReports("Diagnostics/Version30", "hlsl-3.0", "CS2X1054", "A bitwise operator (&, |, ^, ~, <<, >>) needs HLSL 4.0 (before it the integers of HLSL are numbers without bits), and the shaders are built for HLSL 3.0");
        AssertReports("Diagnostics/Version30", "hlsl-3.0", "CS2X1054", "'uint' needs HLSL 4.0");
        AssertReports("Diagnostics/Version30", "hlsl-3.0", "CS2X1054", "'Texture2D.Load(Int3)' needs HLSL 4.0, and the shaders are built for HLSL 3.0");
        AssertReports("Diagnostics/Version30", "hlsl-3.0", "CS2X1054", "'double' needs HLSL 5.0");
        AssertReports("Diagnostics/Version30", "hlsl-3.0", "CS2X1054", "'Texture2DArray' needs HLSL 4.0, and the shaders are built for HLSL 3.0");

        // The same project for HLSL 4.0 has everything but double and rcp, which 5.0 has.
        HlslCompileResult four = HlslTestEnvironment.Transpile("Diagnostics/Version30", "hlsl-4.0");
        Assert.Equal(new[] { "'double' needs HLSL 5.0", "'Shader.Rcp(float)' needs HLSL 5.0" },
            four.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message.Substring(0, diagnostic.Message.IndexOf(", and the shaders", StringComparison.Ordinal))).ToArray());
        HlslCompileResult five = HlslTestEnvironment.Transpile("Diagnostics/Version30", "hlsl-5.0");
        Assert.True(five.Success, string.Join("\n", five.Diagnostics));

        // What a pixel function of 1.x reaches is found through its calls; the vertex function has every function.
        AssertReports("Diagnostics/Version14", "hlsl-1.4", "CS2X1054", "'Shader.Normalize(Float3)' needs HLSL 2.0 in a pixel function, and the shaders are built for HLSL 1.4");
        HlslCompileResult later = HlslTestEnvironment.Transpile("Diagnostics/Version14", "hlsl-2.0");
        Assert.True(later.Success, string.Join("\n", later.Diagnostics));

        // The 64-bit integers are those of 6.0, where the same project has no error.
        AssertReports("Diagnostics/Version51", "hlsl-5.1", "CS2X1054", "'long' needs HLSL 6.0 (before it the integers of HLSL are int and uint, of 32 bits), and the shaders are built for HLSL 5.1");
        AssertReports("Diagnostics/Version51", "hlsl-5.1", "CS2X1054", "'ulong' needs HLSL 6.0");
        HlslCompileResult six = HlslTestEnvironment.Transpile("Diagnostics/Version51", "hlsl-6.0");
        Assert.True(six.Success, string.Join("\n", six.Diagnostics));
        AssertReports("Diagnostics/Long", "hlsl-6.0", "CS2X1057", "'Id'");

        // An element is written at an index that is computed when the shader runs where the compiler of the version takes it.
        AssertReports("Diagnostics/Writes30", "hlsl-3.0", "CS2X1054", "Writing an element of an array at an index that is computed when the shader runs needs HLSL 4.0 (before it the compiler takes only an index it knows: a constant or the counter of a loop), and the shaders are built for HLSL 3.0");
        AssertReports("Diagnostics/Writes50", "hlsl-5.0", "CS2X1054", "Writing an element of an array that is part of a struct at an index that is computed when the shader runs needs HLSL 6.0 (before it the compiler takes that only for an array that is itself a local: copy the array to one, or use an index the compiler knows), and the shaders are built for HLSL 5.0");
        AssertReports("Diagnostics/Writes50", "hlsl-5.0", "CS2X1054", "Writing a component of a vector or a row of a matrix at an index that is computed when the shader runs needs HLSL 6.0");
        HlslCompileResult written = HlslTestEnvironment.Transpile("Diagnostics/Writes30", "hlsl-4.0");
        Assert.Equal(2, written.Diagnostics.Count(diagnostic => diagnostic.IsError));
        Assert.All(written.Diagnostics.Where(diagnostic => diagnostic.IsError), diagnostic => Assert.Contains("needs HLSL 6.0", diagnostic.Message));

        // The pixel shaders of 1.4 have what those of 1.1 lack.
        AssertReports("Diagnostics/Version11", "hlsl-1.1", "CS2X1054", "An array element at an index that is computed when the shader runs needs HLSL 1.4 in a pixel function, and the shaders are built for HLSL 1.1");
        AssertReports("Diagnostics/Version11", "hlsl-1.1", "CS2X1054", "'Shader.Max(Float4, Float4)' needs HLSL 1.4 in a pixel function, and the shaders are built for HLSL 1.1");
        HlslCompileResult oneFour = HlslTestEnvironment.Transpile("Diagnostics/Version11", "hlsl-1.4");
        Assert.True(oneFour.Success, string.Join("\n", oneFour.Diagnostics));
    }

    [Fact]
    public void A_project_without_a_marked_shader_has_nothing_to_write()
    {
        // The project has a shader with a pixel function, and does not mark it.
        HlslCompileResult result = HlslTestEnvironment.Transpile("Unmarked");
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(HlslCompiler.EmitErrorId, error.Id);
        Assert.Contains("has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit]", error.Message);
        Assert.Null(result.Emit);
        Assert.False(Directory.Exists(Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Unmarked-" + HlslTestEnvironment.PlatformName)));
    }

    // ---- The command line ----------------------------------------------------------------------

    [Fact]
    public void The_command_line_writes_and_compiles_the_shaders()
    {
        HlslTestEnvironment.SkipWithoutCompiler(HlslTestEnvironment.PlatformName);
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-Simple");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);

        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "--target", "hlsl", "-o", output);
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        foreach (string file in new[] { "Simple.hlsl", "Simple.shadermeta", "Simple.vs.cso", "Simple.ps.cso" })
        {
            Assert.True(File.Exists(Path.Combine(output, file)), file);
            Assert.Contains(file, result.Output);
        }

        // Without --platform the version is HLSL 5.0.
        Assert.Contains("// Simple: HLSL 5.0,", File.ReadAllText(Path.Combine(output, "Simple.hlsl")));
        ShaderMetadata metadata = ShaderMetadataReader.Read(Path.Combine(output, "Simple.shadermeta"));
        Assert.Equal("5.0", metadata.LanguageVersion);
        Assert.True(metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixel));
        Assert.Equal("ps_5_0", pixel.Profile);
        Assert.Equal("Simple.ps.cso", pixel.CompiledFile);
    }

    [Fact]
    public void A_stage_the_compiler_refuses_is_a_failed_build_with_the_files_written()
    {
        // The pixel function of this shader is longer than a pixel shader of HLSL 2.0 can be.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-2.0");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-Features-2.0");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);

        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Features"), "--target", "hlsl", "--platform", "hlsl-2.0", "-o", output);
        Assert.Equal(3, result.ExitCode);
        Assert.Contains("CS2X8003", result.Error);
        Assert.Contains("ps_2_0", result.Error);
        Assert.True(File.Exists(Path.Combine(output, "Features.hlsl")));
        Assert.True(File.Exists(Path.Combine(output, "Features.shadermeta")));
        Assert.False(File.Exists(Path.Combine(output, "Features.ps.cso")));

        // The metadata does not name a stage that was not compiled.
        ShaderMetadata metadata = ShaderMetadataReader.Read(Path.Combine(output, "Features.shadermeta"));
        Assert.All(metadata.Stages, stage => Assert.Equal("", stage.CompiledFile));
    }

    [Theory]
    [InlineData("--run", "a shader is not a program that runs by itself")]
    [InlineData("--gc", "a shader allocates nothing, so it has no garbage collector")]
    [InlineData("--multi-file", "a shader is always one file of HLSL, with both of its stages")]
    [InlineData("--collections", "a shader has no collections")]
    [InlineData("--null-checks", "a shader has no exceptions and no references")]
    [InlineData("--no-try-catch", "a shader has no exceptions")]
    [InlineData("--checks", "a shader has no exceptions and no references")]
    [InlineData("--bounds-checks", "a shader has no exceptions and no references")]
    [InlineData("--stack-nulling", "a shader has no exceptions and no references")]
    [InlineData("--thread-emulation", "a shader has no threads")]
    public void An_option_that_means_nothing_for_a_shader_is_refused(string option, string reason)
    {
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("Simple"), "--target", "hlsl", option };
        if (option == "--gc") arguments.Add("portable");
        if (option == "--collections") arguments.Add("speed");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-refused" + option);
        arguments.Add("-o");
        arguments.Add(output);

        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, result.ExitCode);
        Assert.Contains($"cs2x: option '{option}' is not for target 'hlsl': {reason}", result.Error);
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void A_version_of_HLSL_is_a_platform_of_the_target_hlsl()
    {
        string project = HlslTestEnvironment.ProjectDirectory("Simple");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-platforms");

        // An HLSL platform without --target hlsl, and another platform with it, are errors.
        TestEnvironment.CommandLineResult withoutTarget = TestEnvironment.CommandLine(project, "--platform", "hlsl-5.0", "-o", output);
        Assert.Equal(2, withoutTarget.ExitCode);
        Assert.Contains("hlsl-5.0", withoutTarget.Error);
        TestEnvironment.CommandLineResult otherPlatform = TestEnvironment.CommandLine(project, "--target", "hlsl", "--platform", "win-11", "-o", output);
        Assert.Equal(2, otherPlatform.ExitCode);
        Assert.Contains("win-11", otherPlatform.Error);
        Assert.Contains("HLSL platforms", otherPlatform.Error);

        // A version is not a target.
        TestEnvironment.CommandLineResult asTarget = TestEnvironment.CommandLine(project, "--target", "hlsl-5.0", "-o", output);
        Assert.Equal(2, asTarget.ExitCode);
        Assert.Contains("--platform", asTarget.Error);
        Assert.False(Directory.Exists(output));

        Assert.Same(HlslCompiler.DefaultPlatform, HlslCompiler.Target.DefaultPlatform);
        Assert.Equal("hlsl-5.0", HlslCompiler.DefaultPlatform.Name);
        Assert.Equal(11, PlatformCatalog.All.OfType<HlslPlatform>().Count());
        Assert.All(PlatformCatalog.All.OfType<HlslPlatform>(), platform => Assert.Null(HlslCompiler.Target.CannotBuildFor(platform)));
        Assert.NotNull(HlslCompiler.Target.CannotBuildFor(PlatformCatalog.Find("win-11")!));
    }

    // ---- The core library on the CPU -------------------------------------------------------------

    /// <summary>
    /// CS2X.CoreLib.HLSL is extern declarations in a CS2X build (the symbol CS2X_HLSL). Without
    /// the symbol the same files are plain C# with bodies, so that .NET can run a shader on the
    /// CPU and a debugger can step through it. Here the library and the vertex function of a
    /// test shader are compiled that way and run.
    /// </summary>
    [Fact]
    public void Without_the_symbol_the_core_library_runs_on_the_CPU()
    {
        var sources = new List<string>();
        sources.AddRange(Directory.GetFiles(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.HLSL", "CS2X"), "*.cs"));
        sources.Add(Path.Combine(HlslTestEnvironment.ProjectDirectory("Simple"), "Shaders.cs"));
        sources.Add(Path.Combine(HlslTestEnvironment.ProjectDirectory("Features"), "Shaders.cs"));
        sources.Add(Path.Combine(HlslTestEnvironment.ProjectDirectory("Long"), "Shaders.cs"));
        sources.Add(Path.Combine(HlslTestEnvironment.ProjectDirectory("Locals"), "Shaders.cs"));
        sources.Add(Path.Combine(HlslTestEnvironment.ProjectDirectory("Layers"), "Shaders.cs"));

        var options = new CSharpParseOptions(LanguageVersion.Latest);
        CancellationToken cancellation = TestContext.Current.CancellationToken;
        var trees = sources.Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), options, path, cancellationToken: cancellation)).ToList();
        trees.Add(CSharpSyntaxTree.ParseText("""
            using CS2X;

            public static class Driver
            {
                private static string Text(float value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

                public static string Run()
                {
                    var shader = new Demo.Simple();
                    shader.WorldViewProjection = new Float4x4(new Float4(2f, 0f, 0f, 0f), new Float4(0f, 2f, 0f, 0f), new Float4(0f, 0f, 2f, 0f), new Float4(5f, 6f, 7f, 1f));
                    Demo.SimpleVertex vertex;
                    vertex.Position = new Float3(1f, 2f, 3f);
                    vertex.UV = new Float2(0.25f, 0.75f);
                    vertex.Color = new Float4(1f, 0.5f, 0f, 1f);
                    Demo.SimplePixel pixel = shader.Vertex(vertex);

                    Float4 swizzled = pixel.Color;
                    swizzled.XY = swizzled.ZW;
                    var total = new Features.Accumulator(new Float3(1f, 2f, 3f));
                    total.Add(new Float3(3f, 2f, 1f), 3f);
                    Float3 average = total.Average();
                    float mixed = Shader.Lerp(2f, 4f, shader.Fade) + Shader.Saturate(Shader.Dot(new Float3(0f, 1f, 0f), Shader.Normalize(new Float3(0f, 5f, 0f))));

                    return Text(pixel.Position.X) + " " + Text(pixel.Position.Y) + " " + Text(pixel.Position.Z) + " " + Text(pixel.Position.W)
                        + " | " + Text(pixel.UV.X) + " " + Text(pixel.UV.Y)
                        + " | " + Text(swizzled.X) + " " + Text(swizzled.Y) + " " + Text(swizzled.Z) + " " + Text(swizzled.W)
                        + " | " + Text(average.X) + " " + Text(average.Y) + " " + Text(average.Z)
                        + " | " + Text(mixed) + " " + Text(Features.Maths.Square(3f)) + " " + Text(shader.Tint.Y);
                }

                public static string Texture()
                {
                    var shader = new Demo.Simple();
                    return Text(shader.Pixel(default).X);
                }

                public static string Sheets()
                {
                    var shader = new global::Stack.Layers();
                    return Text(shader.Pixel(default).X);
                }

                public static string Arrays()
                {
                    var shader = new Demo.Locals();
                    shader.ViewProjection = new Float4x4(new Float4(1f, 0f, 0f, 0f), new Float4(0f, 1f, 0f, 0f), new Float4(0f, 0f, 1f, 0f), new Float4(0f, 0f, 0f, 1f));
                    shader.Table = new float[] { 1f, 2f, 3f, 4f };
                    shader.Gain = 0.5f;
                    shader.Pick = 1;
                    Demo.Vertex vertex;
                    vertex.Position = new Float3(1f, 2f, 3f);
                    vertex.UV = new Float2(0.25f, 0.75f);
                    Demo.Mid mid = shader.Vertex(vertex);
                    return Text(mid.UV.X) + " " + Text(mid.UV.Y);
                }

                public static string Wide()
                {
                    long big = Shader.Clamp(Shader.Max(Shader.Abs(-7000000000L), 7L), 1L, 6000000000L);
                    ulong bits = Shader.Min(Shader.Max(18446744073709551615UL, 2UL), Shader.Clamp(5UL, 9000000000UL, 9000000001UL));
                    return big + " " + bits + " " + Shader.Sign(-7000000000L) + " " + global::Wide.Clock.Twice(5000000000L) + " " + new global::Wide.Long().Ticks;
                }
            }
            """, options, "Driver.cs", cancellationToken: cancellation));

        string trusted = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
        IEnumerable<MetadataReference> references = trusted.Split(Path.PathSeparator)
            .Where(path => Path.GetFileName(path).StartsWith("System.", StringComparison.Ordinal) || Path.GetFileName(path) is "netstandard.dll" or "mscorlib.dll")
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path));
        CSharpCompilation compilation = CSharpCompilation.Create("ShadersOnTheCpu", trees, references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, specificDiagnosticOptions: new Dictionary<string, ReportDiagnostic> { ["CS0649"] = ReportDiagnostic.Suppress }));

        using var image = new MemoryStream();
        Microsoft.CodeAnalysis.Emit.EmitResult emitted = compilation.Emit(image, cancellationToken: cancellation);
        Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).Take(20)));

        var context = new AssemblyLoadContext("ShadersOnTheCpu", isCollectible: true);
        try
        {
            image.Position = 0;
            Type driver = context.LoadFromStream(image).GetType("Driver")!;
            object? result = driver.GetMethod("Run")!.Invoke(null, null);

            // (1, 2, 3, 1) times the matrix: rows scaled by 2, moved by (5, 6, 7).
            Assert.Equal("7 10 13 1 | 0.25 0.75 | 0 1 0 1 | 2.5 2 1.5 | 3.5 9 0.5", result);

            // An array that is a local is an array of .NET: (0.25, 0.75) + (1, 1) * 1.5 + (1, 0) * 1.
            Assert.Equal("2.75 2.25", driver.GetMethod("Arrays")!.Invoke(null, null));

            // The functions of the 64-bit integers have bodies too.
            Assert.Equal("6000000000 9000000000 -1 10000000000 -5000000000", driver.GetMethod("Wide")!.Invoke(null, null));

            // A texture has no pixels on the CPU: reading it says so.
            var failure = Assert.Throws<TargetInvocationException>(() => driver.GetMethod("Texture")!.Invoke(null, null));
            Assert.IsType<NotSupportedException>(failure.InnerException);
            failure = Assert.Throws<TargetInvocationException>(() => driver.GetMethod("Sheets")!.Invoke(null, null));
            Assert.IsType<NotSupportedException>(failure.InnerException);
        }
        finally
        {
            context.Unload();
        }
    }
}
