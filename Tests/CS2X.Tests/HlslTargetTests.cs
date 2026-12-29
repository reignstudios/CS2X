using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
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
    public static IEnumerable<TheoryDataRow<string>> EveryPlatform() => HlslTestEnvironment.Standards().Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From20() => HlslTestEnvironment.StandardsFrom(2, 0).Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From30() => HlslTestEnvironment.StandardsFrom(3, 0).Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From40() => HlslTestEnvironment.StandardsFrom(4, 0).Select(name => new TheoryDataRow<string>(name));

    public static IEnumerable<TheoryDataRow<string>> From50() => HlslTestEnvironment.StandardsFrom(5, 0).Select(name => new TheoryDataRow<string>(name));

    private static string Expected(string project, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)));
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

        Assert.Equal(emit.Shaders.Select(shader => shader.BinaryFile), built.Files);
        var version = new HlslVersion(HlslTestEnvironment.Find(platform));
        foreach (HlslShaderOutput shader in emit.Shaders)
        {
            // A shader is one file: its metadata, and for each stage the program the compiler wrote.
            ShaderBinary binary = ShaderBinaryReader.Read(shader.BinaryFile);
            Assert.Equal(shader.Name, binary.Metadata.Name);
            Assert.NotEmpty(binary.Metadata.Stages);
            Assert.Equal(binary.Metadata.Stages.Length, binary.Programs.Length);
            foreach (ShaderStageInfo stage in binary.Metadata.Stages)
            {
                Assert.True(binary.TryGetProgram(stage.Stage, out byte[]? code), stage.Profile);
                AssertCompiled(version, stage, code!);
            }
        }

        // Nothing else is left of the build: the source of each shader and its file.
        string[] expected = shaders.SelectMany(shader => new[] { shader + ".hlsl", shader + ".shader" }).Order(StringComparer.Ordinal).ToArray();
        string[] files = Directory.GetFiles(emit.OutputDirectory).Select(Path.GetFileName).Where(name => !name!.Contains(".listing.", StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToArray()!;
        Assert.Equal(expected, files);
    }

    /// <summary>
    /// The bytes are a compiled program of the stage: they start as the container of the
    /// version starts. From HLSL 4.0 on that is "DXBC", for fxc and for dxc. Before it a program
    /// is the tokens of Direct3D 9, and the first is the version: 0xFFFE0300 for vs_3_0, 0xFFFF0201 for ps_2_a and ps_2_b ("2.x"),
    /// 0xFFFF0300 for ps_3_0.
    /// </summary>
    private static void AssertCompiled(HlslVersion version, ShaderStageInfo stage, byte[] code)
    {
        Assert.True(code.Length > 16, $"{stage.Profile}: {code.Length} bytes");
        if (version.HasConstantBuffers)
        {
            Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(code, 0, 4));
            Assert.Equal(code.Length, BitConverter.ToInt32(code, 24));
            return;
        }
        string[] parts = stage.Profile.Split('_');
        uint token = (stage.Stage == ShaderStage.Vertex ? 0xFFFE0000u : 0xFFFF0000u) | (uint.Parse(parts[1]) << 8) | (parts[2] is "a" or "b" ? 1u : uint.Parse(parts[2]));
        Assert.Equal(token, BitConverter.ToUInt32(code, 0));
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
        Assert.Equal(Expected("Simple", $"Simple.{platform}.hlsl"), HlslTestEnvironment.Source("Simple", "Simple", platform));
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    public void The_inherited_shader_is_written_as_expected(string platform)
    {
        Assert.Equal(Expected("Textured", $"Textured.{platform}.hlsl"), HlslTestEnvironment.Source("Textured", "Textured", platform));
    }

    [Fact]
    public void Only_a_class_marked_ShaderEmit_is_written()
    {
        // Unlit is a shader, and the class Textured derives from. It is not marked, so nothing is written for it.
        HlslEmitResult emit = HlslTestEnvironment.Emit("Textured");
        HlslShaderOutput shader = Assert.Single(emit.Shaders);
        Assert.Equal("Textured", shader.Name);
        Assert.Equal("Textured.hlsl", Path.GetFileName(shader.SourceFile));
        Assert.Equal("Textured.shader", Path.GetFileName(shader.BinaryFile));
        string[] files = Directory.GetFiles(emit.OutputDirectory).Select(Path.GetFileName).Where(name => name!.EndsWith(".hlsl", StringComparison.Ordinal)).ToArray()!;
        Assert.Equal(new[] { "Textured.hlsl" }, files);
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
        Assert.Contains("\nfloat4 Unlit_Shade(PixelInput input)\n{\n    return input.Color;\n}\n", source);
        Assert.Contains("\nfloat4 Shade(PixelInput input)\n{\n    float4 color = Unlit_Shade(input) * Diffuse.Sample(Linear, input.UV);\n", source);

        // The pixel function of the base class calls the virtual method: that is the override. There is no table.
        Assert.Contains("\nPixelOutput Pixel(PixelInput input)\n{\n    PixelOutput output;\n    output.Color = Shade(input);\n    return output;\n}\n", source);

        // A function is written before the functions that call it.
        Assert.True(source.IndexOf("float4 Unlit_Shade(", StringComparison.Ordinal) < source.IndexOf("float4 Shade(", StringComparison.Ordinal));
        Assert.True(source.IndexOf("float4 Shade(", StringComparison.Ordinal) < source.IndexOf("PixelOutput Pixel(", StringComparison.Ordinal));
    }

    [Fact]
    public void Structs_of_a_stage_are_HLSL_structs_with_semantics()
    {
        string source = HlslTestEnvironment.Source("Textured", "Textured");
        Assert.Contains("struct VertexInput\n{\n    float3 Position : POSITION0;\n    float3 Normal : NORMAL0;\n    float2 UV : TEXCOORD0;\n    float4 Color : COLOR0;\n};\n", source);
        Assert.Contains("struct PixelInput\n{\n    float4 Position : SV_Position;\n    float2 UV : TEXCOORD0;\n    float3 Normal : TEXCOORD1;\n    float4 Color : COLOR0;\n};\n", source);
        Assert.Contains("struct PixelOutput\n{\n    float4 Color : SV_Target0;\n};\n", source);

        // A struct that is no part of a stage has no semantics.
        Assert.Contains("struct PerFrame\n{\n    float4x4 ViewProjection;\n    float3 LightDirection;\n    float Ambient;\n};\n", source);

        // Before 4.0 the semantics are those of Direct3D 9.
        string old = HlslTestEnvironment.Source("Textured", "Textured", "hlsl-3.0");
        Assert.Contains("    float4 Position : POSITION0;\n    float2 UV : TEXCOORD0;", old);
        Assert.Contains("struct PixelOutput\n{\n    float4 Color : COLOR0;\n};\n", old);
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
        Assert.Contains("#define Fog_None 0\n#define Fog_Linear 1\n#define Fog_Squared 2\n", source);
        Assert.Contains("\nint FogMode;\n", source);
        Assert.Contains("switch (FogMode)\n    {\n        case Fog_Linear:\n", source);

        string features = HlslTestEnvironment.Source("Features", "Features");
        Assert.Contains("#define Quality_Low 1\n#define Quality_Medium 2\n#define Quality_High 4\n", features);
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
        Assert.Contains("struct Accumulator\n{\n    float3 Sum;\n    float Weight;\n};\n", source);
        Assert.Contains("\nAccumulator Accumulator_new(float3 start)\n{\n    Accumulator self = (Accumulator)0;\n    self.Sum = start;\n    self.Weight = 1.0;\n    return self;\n}\n", source);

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
        Assert.Contains("\nfloat Tools_Measure(Circle shape)\n{\n    return Circle_Area(shape) * 2.0;\n}\n", source);
        Assert.Contains("\nfloat Tools_Measure_2(Box shape)\n{\n    return Box_Area(shape) * 2.0;\n}\n", source);
        Assert.Contains("float area = Tools_Measure(circle) + Tools_Measure_2(both);", source);

        // A generic method is written once for each type it is called with. HLSL has no generics.
        Assert.Contains("\nfloat Tools_Pick(bool first, float a, float b)\n", source);
        Assert.Contains("\nfloat3 Tools_Pick_2(bool first, float3 a, float3 b)\n", source);

        // An operator of a struct is a function.
        Assert.Contains("\nBox Box_op_Addition(Box left, Box right)\n", source);
        Assert.Contains("Box both = Box_op_Addition(box, unit);", source);

        // An object initializer is statements before the declaration it stands in.
        Assert.Contains("    temp0 = (Box)0;\n    temp0.Size = Tools_Unit;\n    temp0.Count = 1;\n    temp0.Solid = true;\n    Box unit = temp0;\n", source);

        // A name HLSL keeps for itself is changed, and an out variable is a local of the function.
        Assert.Contains("bool Tools_Try(float value, out float half_)", source);
        Assert.Contains("if (Tools_Try(area, half_))", source);

        // double is written as double, and an array of a struct is an HLSL array.
        Assert.Contains("double wide = (Precise * 6.283185307179586L) + 0.25L;", source);
        Assert.Contains("struct Kernel\n{\n    float Weights[3];\n    float Scale;\n};\n", source);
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
        Assert.Contains("struct Rig\n{\n    Light Lights[2];\n    float Gain;\n};\n", source);
        Assert.Contains("    float Lead;\n    Light Lamps[2];\n    float After;\n    Rig Rigs[2];\n    float End;\n};\n", source);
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
        HlslStandard version = HlslTestEnvironment.Find(platform);

        // "new T[n]" is an array of zeros, and a list of values is the list of HLSL. The length is in the type.
        Assert.Contains("    float weights[3] = { 0.25, 0.5, 0.25 };\n    float2 offsets[3] = (float2[3])0;\n    Tap taps[3] = (Tap[3])0;\n", source);
        Assert.Contains("    float2 corners[4] = { float2(0.0, 0.0), float2(1.0, 0.0), float2(0.0, 1.0), float2(1.0, 1.0) };\n", source);
        Assert.Contains("    int steps[3] = { 2, 1, 0 };\n", source);

        // The length of an array is a number: of a local, of a field of the shader, of a field of a struct.
        Assert.Contains("    float scales[4] = (float[4])0;\n    for (int i = 0; i < 4; i++)\n", source);
        Assert.Contains("    for (int i = 0; i < 3; i++)\n    {\n        sum += kernel.Weights[i];\n", source);

        // Elements are read and written, and an element that is a struct is one like any other.
        Assert.Contains("        offsets[i] = float2(i - 1, 0.0) * Gain;\n        taps[i].Offset = offsets[i];\n        taps[i].Weight = weights[i];\n", source);
        Assert.Contains("    weights[last] *= steps[0];\n", source);
        Assert.Contains("corners[Pick] * scales[Pick]", source);

        // The array of a struct is part of it: "new" sets it to zeros.
        Assert.Contains("    Kernel kernel;\n    kernel.Weights = (float[3])0;\n    kernel.Scale = Gain;\n    kernel.Weights[1] = weights[1];\n    kernel.Weights[2] += taps[2].Weight;\n", source);

        // An element is written at an index of the run from 4.0 on, and in a struct or a vector from 6.0 on.
        Assert.Equal(version.IsAtLeast(4, 0), source.Contains("    weights[Pick] = Table[Pick];\n    taps[Pick].Weight += 1.0;\n", StringComparison.Ordinal));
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
        Assert.Contains("\nTexture2D Base : register(t0);\nTexture2DArray Sheets : register(t1);\nTexture2DArray Masks : register(t4);\nTextureCube Sky : register(t2);\n", source);

        // It is read at x, y and the number of the texture, with the functions HLSL has for it.
        Assert.Contains("    float3 place = float3(input.UV, Layer);\n    float4 color = Sheets.Sample(Linear, place);\n", source);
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

        var options = new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(platform) };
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
        Assert.Contains("struct Counters\n{\n    float First;\n    int64_t Big;\n    uint64_t Bits;\n    float After;\n};\n", source);
        Assert.Contains("    uint64_t Masks[2];\n", source);

        // A number of 64 bits has the suffix of one, so the compiler does not read it as an int.
        Assert.Contains("int64_t a = (Ticks + 10000000LL) + 5000000000LL;", source);
        Assert.Contains("\nstatic const uint64_t Clock_All = 18446744073709551615ULL;\n", source);
        Assert.Contains("uint64_t d = max(b, 2ULL) % 7ULL;", source);

        // The operators and the functions are those of HLSL, and a switch over a long is a switch.
        Assert.Contains("uint64_t b = (Mask >> 3) ^ Clock_All;", source);
        Assert.Contains("int64_t c = clamp(max(abs(a), 7LL), 1LL, min(a, 9LL));", source);
        Assert.Contains("int e = ((int)(c % 10LL)) + sign(a);", source);
        Assert.Contains("    switch (value)\n    {\n        case 1LL:\n            return 1.0;\n        case 5000000000LL:\n", source);
        Assert.Contains("\nint64_t Clock_Twice(int64_t value)\n{\n    return value * 2LL;\n}\n", source);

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
        Assert.Contains("switch (mode)\n    {\n        case 0:\n", modern);
        Assert.Contains("        case 1:\n        case 2:\n", modern);
        Assert.DoesNotContain("#pragma", modern);

        // A section that is left before its end needs something "break" can leave: a loop that runs once.
        string old = HlslTestEnvironment.Source("Features", "Features", "hlsl-3.0");
        Assert.DoesNotContain("switch", old);
        Assert.Contains("    do\n    {\n        if (mode == 0)\n        {\n            result = value;\n            break;\n        }\n        else if ((mode == 1) || (mode == 2))\n", old);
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
    public void The_versions_with_a_letter_have_the_profiles_of_their_name()
    {
        // HLSL 2.a is vs_2_a and ps_2_a. HLSL 2.b is ps_2_b with vs_2_0: no compiler has a vs_2_b.
        ShaderMetadata a = HlslTestEnvironment.Metadata("Simple", "Simple", "hlsl-2.a");
        Assert.Equal(new[] { "vs_2_a", "ps_2_a" }, a.Stages.Select(stage => stage.Profile));
        Assert.Equal("2.a", a.LanguageVersion);
        ShaderMetadata b = HlslTestEnvironment.Metadata("Simple", "Simple", "hlsl-2.b");
        Assert.Equal(new[] { "vs_2_0", "ps_2_b" }, b.Stages.Select(stage => stage.Profile));
        Assert.Equal("2.b", b.LanguageVersion);
        Assert.Equal(new[] { "vs_6_5", "ps_6_5" }, HlslTestEnvironment.Metadata("Simple", "Simple", "hlsl-6.5").Stages.Select(stage => stage.Profile));
        Assert.StartsWith("// Simple: HLSL 2.a, written by CS2X", HlslTestEnvironment.Source("Simple", "Simple", "hlsl-2.a"));

        // To a shader they count in the order 2.0, 2.b, 2.a, 3.0.
        IReadOnlyDictionary<string, bool> Symbols(string standard) => HlslEmitter.BuildSymbols(new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(standard) });
        string[] Defined(string standard) => Symbols(standard).Where(symbol => symbol.Value && symbol.Key.StartsWith("CS2X_HLSL_2", StringComparison.Ordinal)).Select(symbol => symbol.Key).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(new[] { "CS2X_HLSL_2_0", "CS2X_HLSL_2_0_OR_GREATER" }, Defined("hlsl-2.0"));
        Assert.Equal(new[] { "CS2X_HLSL_2_0_OR_GREATER", "CS2X_HLSL_2_B", "CS2X_HLSL_2_B_OR_GREATER" }, Defined("hlsl-2.b"));
        Assert.Equal(new[] { "CS2X_HLSL_2_0_OR_GREATER", "CS2X_HLSL_2_A", "CS2X_HLSL_2_A_OR_GREATER", "CS2X_HLSL_2_B_OR_GREATER" }, Defined("hlsl-2.a"));
        Assert.Equal(new[] { "CS2X_HLSL_2_0_OR_GREATER", "CS2X_HLSL_2_A_OR_GREATER", "CS2X_HLSL_2_B_OR_GREATER" }, Defined("hlsl-3.0"));
        Assert.Empty(Defined("hlsl-1.4"));
        Assert.True(Symbols("hlsl-6.9")["CS2X_HLSL_6_1_OR_GREATER"]);
        Assert.False(Symbols("hlsl-6.0")["CS2X_HLSL_6_1_OR_GREATER"]);

        // The pixel shaders of 2.a have the derivatives, and fxc compiles them for it.
        string slopes = HlslTestEnvironment.ChangedProject("Diagnostics/Version2b", "Slopes2a", line => line.Replace(" + Read(input.Uv).XY", "").Replace("// expect: CS2X1054 CS2X1054", "").Replace("// expect: CS2X1054", ""));
        Assert.True(Directory.Exists(slopes));
        HlslCompileResult written = HlslTestEnvironment.Transpile("Slopes2a", "hlsl-2.a");
        Assert.True(written.Success, string.Join("\n", written.Diagnostics));
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-2.a");
        HlslBuildResult built = HlslTestEnvironment.Build("Slopes2a", "hlsl-2.a");
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
    }

    [Fact]
    public void A_version_symbol_chooses_what_is_compiled()
    {
        // The shader has bitwise operators under #if CS2X_HLSL_4_0_OR_GREATER.
        Assert.Contains("int bits = (Mode & 6) | ((Mode << 2) ^ (~Mode));", HlslTestEnvironment.Source("Features", "Features", "hlsl-4.0"));
        Assert.Contains("uint mask = ((uint)(bits)) >> 1;", HlslTestEnvironment.Source("Features", "Features", "hlsl-6.0"));
        Assert.DoesNotContain("bits", HlslTestEnvironment.Source("Features", "Features", "hlsl-3.0"));

        IReadOnlyDictionary<string, bool> symbols = HlslEmitter.BuildSymbols(new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-4.1") });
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
        var described = new List<byte[][]>();
        foreach (string name in new[] { "Features-first", "Features-again" })
        {
            string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, name);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            HlslCompileResult compiled = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Features"), output, new HlslEmitterOptions { Standard = HlslTestEnvironment.Find(HlslTestEnvironment.StandardName) });
            Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
            written.Add(output);

            // What is saved about each shader, as the bytes of its file before any stage is compiled.
            described.Add(compiled.Emit!.Shaders.Select(shader => ShaderText.MetadataAlone(shader.Metadata)).ToArray());
        }
        foreach (string file in new[] { "Features.hlsl", "Flat.hlsl" })
        {
            Assert.Equal(File.ReadAllBytes(Path.Combine(written[0], file)), File.ReadAllBytes(Path.Combine(written[1], file)));
        }
        Assert.Equal(2, described[0].Length);
        Assert.Equal(described[0], described[1]);
        Assert.Equal(HlslTestEnvironment.Source("Features", "Features"), File.ReadAllText(Path.Combine(written[1], "Features.hlsl")));
    }

    // ---- What the analyzer refuses ---------------------------------------------------------------

    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);
    private static readonly Regex PlatformLine = new(@"^//\s*arch:\s*(?<name>\S+)\s*$", RegexOptions.Compiled);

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
    /// version it is built for ("// arch: hlsl-3.0", as "--arch hlsl-3.0" names it) where that is not the default.
    /// </summary>
    [Theory]
    [MemberData(nameof(Refused))]
    public void Reports_exactly_the_expected_errors(string name)
    {
        AssertReportsExactly(name, null);
    }

    /// <summary>
    /// An array is not a parameter and not a return value of any method on any version of HLSL:
    /// a method of a shader, of a shader others derive from, of a struct and of a static class,
    /// with <c>ref</c>, <c>out</c>, <c>in</c> and <c>params</c>, whether anything calls it or
    /// not. Nothing in the project calls one of them, and the errors are the same on every version.
    /// </summary>
    [Theory]
    [MemberData(nameof(EveryPlatform))]
    public void An_array_is_no_parameter_and_no_return_value_on_any_version(string platform)
    {
        AssertReportsExactly("Signatures", platform);
        AssertReports("Diagnostics/Signatures", platform, "CS2X1055", "Type 'float[]' is not supported by the CS2X HLSL target: an array cannot be the type of a parameter: HLSL has no array without a length");
        AssertReports("Diagnostics/Signatures", platform, "CS2X1055", "Type 'Light[]' is not supported by the CS2X HLSL target: an array cannot be the type of a return value: HLSL has no array without a length");
    }

    private static void AssertReportsExactly(string name, string? onPlatform)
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

        HlslCompileResult result = HlslTestEnvironment.Transpile(project, onPlatform ?? (platform.Success ? platform.Groups["name"].Value : HlslTestEnvironment.StandardName));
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

        // The derivatives of a pixel function are those of 2.a, and of 3.0 and later: 2.0 and 2.b have none. A vertex
        // function reads a texture with slopes from 4.0 on, so one error is left in every version before that.
        foreach (string without in new[] { "hlsl-2.0", "hlsl-2.b" })
        {
            string built = without.Substring("hlsl-".Length);
            AssertReports("Diagnostics/Version2b", without, "CS2X1054", $"'Shader.Fwidth(Float2)' needs HLSL 2.a in a pixel function, and the shaders are built for HLSL {built}");
            AssertReports("Diagnostics/Version2b", without, "CS2X1054", $"'Shader.Ddx(Float2)' needs HLSL 2.a in a pixel function, and the shaders are built for HLSL {built}");
            AssertReports("Diagnostics/Version2b", without, "CS2X1054", $"'Texture2D.SampleGrad(SamplerState, Float2, Float2, Float2)' needs HLSL 2.a in a pixel function, and the shaders are built for HLSL {built}");
            AssertReports("Diagnostics/Version2b", without, "CS2X1054", $"'Texture2D.SampleGrad(SamplerState, Float2, Float2, Float2)' needs HLSL 4.0 in a vertex function, and the shaders are built for HLSL {built}");
            Assert.Equal(5, HlslTestEnvironment.Transpile("Diagnostics/Version2b", without).Diagnostics.Count(diagnostic => diagnostic.IsError));
        }
        foreach (string with in new[] { "hlsl-2.a", "hlsl-3.0" })
        {
            Assert.Equal(new[] { $"'Texture2D.SampleGrad(SamplerState, Float2, Float2, Float2)' needs HLSL 4.0 in a vertex function, and the shaders are built for HLSL {with.Substring("hlsl-".Length)}" },
                HlslTestEnvironment.Transpile("Diagnostics/Version2b", with).Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message).ToArray());
        }
        Assert.True(HlslTestEnvironment.Transpile("Diagnostics/Version2b", "hlsl-4.0").Success);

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
        Assert.False(Directory.Exists(Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "Unmarked-" + HlslTestEnvironment.StandardName)));
    }

    // ---- The command line ----------------------------------------------------------------------

    [Fact]
    public void The_command_line_writes_and_compiles_the_shaders()
    {
        HlslTestEnvironment.SkipWithoutCompiler(HlslTestEnvironment.StandardName);
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-Simple");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);

        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "--compiler", "fxc", "-o", output);
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        foreach (string file in new[] { "Simple.hlsl", "Simple.shader" })
        {
            Assert.True(File.Exists(Path.Combine(output, file)), file);
            Assert.Contains(file, result.Output);
        }

        // The source of the shader and its one file, and nothing else.
        Assert.Equal(new[] { "Simple.hlsl", "Simple.shader" }, Directory.GetFiles(output).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray());

        // Without --arch, and with --arch hlsl, the version is HLSL 5.0.
        Assert.Contains("// Simple: HLSL 5.0,", File.ReadAllText(Path.Combine(output, "Simple.hlsl")));
        ShaderBinary binary = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));
        ShaderMetadata metadata = binary.Metadata;
        Assert.Equal("5.0", metadata.LanguageVersion);
        Assert.True(metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixel));
        Assert.Equal("ps_5_0", pixel.Profile);
        Assert.True(binary.TryGetProgram(ShaderStage.Vertex, out byte[]? vertexCode));
        Assert.True(binary.TryGetProgram(ShaderStage.Pixel, out byte[]? pixelCode));
        Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(vertexCode!, 0, 4));
        Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(pixelCode!, 0, 4));
    }

    [Fact]
    public void A_stage_the_compiler_refuses_is_a_failed_build_with_the_HLSL_written_and_no_file_of_the_shader()
    {
        // The pixel function of this shader is longer than a pixel shader of HLSL 2.0 can be.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-2.0");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-Features-2.0");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);

        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Features"), "--compiler", "fxc", "--arch", "hlsl-2.0", "-o", output);
        Assert.Equal(3, result.ExitCode);
        Assert.Contains("CS2X8003", result.Error);
        Assert.Contains("ps_2_0", result.Error);
        Assert.True(File.Exists(Path.Combine(output, "Features.hlsl")));

        // A shader with a stage that was not compiled has no file, and nothing of the stage that was compiled is left.
        Assert.False(File.Exists(Path.Combine(output, "Features.shader")));
        Assert.DoesNotContain(Directory.GetFiles(output), file => file.EndsWith(".compiled", StringComparison.Ordinal));

        // The other shader of the project is short enough: it is built all the same.
        Assert.Equal(new[] { "Features.hlsl", "Flat.hlsl", "Flat.shader" }, Directory.GetFiles(output).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray());
    }

    [Theory]
    [InlineData("--run", "a shader is not a program that runs by itself")]
    [InlineData("--gc", "a shader allocates nothing, so it has no garbage collector")]
    [InlineData("--gc-min-allocation", "a shader allocates nothing, so it has no garbage collector")]
    [InlineData("--multi-file", "a shader is always one file of HLSL, with both of its stages")]
    [InlineData("--collections", "a shader has no collections")]
    [InlineData("--optimization-level", "the compiler of HLSL optimizes a shader as it always does")]
    [InlineData("--no-simd", "the vectors of a shader are the ones of HLSL, which the graphics hardware computes")]
    [InlineData("--simd-level", "a shader is not built for a processor: the graphics hardware computes it, and its vectors are the ones of HLSL")]
    [InlineData("--simd-vector", "a shader is not built for a processor: the graphics hardware computes it, and its vectors are the ones of HLSL")]
    [InlineData("--simd-extension", "a shader is not built for a processor: the graphics hardware computes it, and its vectors are the ones of HLSL")]
    [InlineData("--null-checks", "a shader has no exceptions and no references")]
    [InlineData("--no-try-catch", "a shader has no exceptions")]
    [InlineData("--checks", "a shader has no exceptions and no references")]
    [InlineData("--bounds-checks", "a shader has no exceptions and no references")]
    [InlineData("--stack-nulling", "a shader has no exceptions and no references")]
    [InlineData("--thread-emulation", "a shader has no threads")]
    public void An_option_that_means_nothing_for_a_shader_is_refused(string option, string reason)
    {
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("Simple"), "--compiler", "fxc", option };
        if (option == "--gc") arguments.Add("portable");
        if (option == "--gc-min-allocation") arguments.Add("4096");
        if (option == "--collections") arguments.Add("speed");
        if (option == "--optimization-level") arguments.Add("3");
        if (option == "--simd-level") arguments.Add("x86-64-v2");
        if (option == "--simd-vector") arguments.Add("vector256=avx2");
        if (option == "--simd-extension") arguments.Add("aes");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-refused" + option);
        arguments.Add("-o");
        arguments.Add(output);

        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, result.ExitCode);
        Assert.Contains($"cs2x: option '{option}' is not for target 'hlsl': {reason}", result.Error);
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void A_version_of_HLSL_is_part_of_the_architecture_of_the_target_hlsl_and_no_platform()
    {
        string project = HlslTestEnvironment.ProjectDirectory("Simple");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-platforms");

        // A version given as the platform is an error that names --arch, with any compiler and with none.
        foreach (string[] compiler in new[] { new[] { "--compiler", "fxc" }, new[] { "--compiler", "dxc" }, new string[0] })
        {
            TestEnvironment.CommandLineResult asPlatform = TestEnvironment.CommandLine(new[] { project, "--platform", "hlsl-5.0", "-o", output }.Concat(compiler).ToArray());
            Assert.Equal(2, asPlatform.ExitCode);
            Assert.StartsWith("cs2x: 'hlsl-5.0' is not a platform: for the target hlsl it is given as --arch hlsl-5.0. --platform names what the program runs on, a system or a host; the platforms are: ", asPlatform.Error);
        }

        // A version of HLSL without a compiler of HLSL is an architecture of another target: without --compiler the output is C.
        TestEnvironment.CommandLineResult withoutCompiler = TestEnvironment.CommandLine(project, "--arch", "hlsl-5.0", "-o", output);
        Assert.Equal(2, withoutCompiler.ExitCode);
        Assert.Equal("cs2x: option '--arch hlsl-5.0' is for the target hlsl (--compiler fxc or dxc), not for the target 'c'. The processors are: x64, x86, arm64, riscv64. A platform without a processor has none, and so has every platform of the target python. The target hlsl has hlsl, or one version of it (hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1). The target glsl has glsl, or one version of it (glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00). The target metal has msl, or one version of it (msl-4.1, msl-4.0, msl-3.2, msl-3.1, msl-3.0, msl-2.4, msl-2.3, msl-2.2, msl-2.1, msl-2.0, msl-1.2, msl-1.1).\n", withoutCompiler.Error);

        // A platform no shader is for.
        TestEnvironment.CommandLineResult otherPlatform = TestEnvironment.CommandLine(project, "--compiler", "fxc", "--platform", "roku-9.4", "-o", output);
        Assert.Equal(2, otherPlatform.ExitCode);
        Assert.Equal("cs2x: Target 'hlsl' does not support platform 'roku-9.4', which is a Roku platform. It supports native platforms (an operating system on a CPU) only.\n", otherPlatform.Error);
        Assert.False(Directory.Exists(output));

        Assert.Null(HlslCompiler.Target.DefaultPlatform);
        Assert.Same(HlslCompiler.DefaultStandard, HlslCompiler.Target.DefaultStandard);
        Assert.Equal("hlsl-5.0", HlslCompiler.DefaultStandard.Name);
        Assert.Equal(22, HlslCompiler.Target.Standards.Count);
        Assert.Equal(HlslCompiler.Target.Standards, LanguageStandards.All.OfType<HlslStandard>());

        // One compiler builds several versions, so the version is behind the architecture and not behind the compiler.
        Target hlsl = HlslCompiler.Target;
        Assert.Equal(StandardPlace.Architecture, hlsl.StandardIn);
        Assert.Equal("--arch hlsl-5.0", hlsl.OptionOf(HlslCompiler.DefaultStandard));
        Assert.Equal("--arch hlsl-5.0", hlsl.FormerPlatform("HLSL-5.0"));
        Assert.Null(hlsl.FormerPlatform("hlsl-7.0"));
        foreach (LanguageStandard standard in hlsl.Standards)
        {
            Assert.Equal(standard.Name, hlsl.WordOf(standard));
            Assert.True(hlsl.TakesArchitecture(standard.Name.ToUpperInvariant(), out LanguageStandard? named));
            Assert.Same(standard, named);
            // A number behind fxc is the version of the compiler (fxc-10.0.22621: HlslCompilerVersionTests), never the one of the language: no standard comes with it.
            Assert.Equal(CompilerVersion.Parse(standard.Version) != null, hlsl.TakesCompiler("fxc-" + standard.Version, out _, out LanguageStandard? withCompiler));
            Assert.Null(withCompiler);
        }
        Assert.True(hlsl.TakesArchitecture("hlsl", out LanguageStandard? plain));
        Assert.Null(plain);
        Assert.False(hlsl.TakesArchitecture("hlsl-7.0", out _));
        Assert.False(hlsl.TakesArchitecture("x64", out _));
        Assert.False(hlsl.TakesArchitecture("none", out _));
        Assert.DoesNotContain(PlatformCatalog.All, platform => platform.Family == "hlsl");
        Assert.All(PlatformCatalog.All, platform => Assert.Equal(platform is NativePlatform, HlslCompiler.Target.CannotBuildFor(platform) == null));
    }

    [Theory]
    [InlineData("win-11", "hlsl")]
    [InlineData("win-11", "hlsl-5.0")]
    [InlineData(null, "HLSL-5.0")]
    [InlineData("win-11", null)]
    [InlineData("WIN-7", "HLSL")]
    [InlineData("win-vista", "hlsl")]
    [InlineData("win-10", null)]
    [InlineData("auto", "hlsl")]
    [InlineData(null, "hlsl")]
    [InlineData(null, null)]
    public void A_shader_is_for_a_system_and_its_architecture_is_hlsl(string? platform, string? architecture)
    {
        // --platform is the system, --compiler the shader compiler and --arch hlsl, which is also what a shader has
        // without the option. The source is the same for each system that has the graphics API of the build, which is
        // Direct3D 11 here (Windows Vista and later); a system without it is refused (the next test).
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-for-" + (platform ?? "none") + "-" + (architecture ?? "none"));
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("Simple"), "--compiler", "fxc", "--output-type", "source", "-o", output, "-q" };
        if (platform != null) arguments.AddRange(new[] { "--platform", platform });
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Error);
        Assert.Equal(HlslTestEnvironment.Source("Simple", "Simple"), TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(output, "Simple.hlsl"))));
    }

    [Theory]
    [MemberData(nameof(EveryPlatform))]
    public void The_architecture_names_the_version_of_HLSL_the_shaders_are_written_in(string standard)
    {
        // "--arch hlsl-3.0": the version is behind the architecture, since one compiler builds several versions.
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-version-" + standard);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        string compiler = HlslTestEnvironment.Find(standard).IsAtLeast(6, 0) ? "dxc" : "fxc";
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "--compiler", compiler, "--arch", standard, "--output-type", "source", "-o", output, "-q");
        Assert.True(written.ExitCode == 0, written.Error);
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(output, "Simple.hlsl")));
        Assert.Equal(HlslTestEnvironment.Source("Simple", "Simple", standard), text);
        Assert.Contains("// Simple: HLSL " + HlslTestEnvironment.Find(standard).Version + ",", text);
    }

    private const string Linux6 = "Linux with a standard kernel and C library, as on a PC, kernel 6 and later";
    private const string NoSystem = "Without --platform a shader build is held to no system.\n";
    private const string VulkanOfDxc = "vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3";
    private const string VulkanSystems = "Windows 7 and later, Linux and macOS (with MoltenVK, which a program brings)";

    [Theory]
    // The owner's example: Direct3D is of Windows alone.
    [InlineData(new[] { "--platform", "linux-standard-6", "--compiler", "fxc", "--target", "d3d-11" },
        "cs2x: option '--target d3d-11' is not for the platform 'linux-standard-6' (" + Linux6 + "): Direct3D 11 is for Windows Vista and later. For linux-standard-6, the target hlsl builds: " + VulkanOfDxc + ". " + NoSystem)]
    [InlineData(new[] { "--platform", "macos-26", "--compiler", "dxc", "--target", "D3D-12", "--arch", "hlsl-6.2" },
        "cs2x: option '--target d3d-12' is not for the platform 'macos-26' (macOS 26): Direct3D 12 is for Windows 10 and later. For macos-26, the target hlsl builds: " + VulkanOfDxc + ". " + NoSystem)]
    // The API a build has without "--target" is held to the platform as well.
    [InlineData(new[] { "--platform", "linux-embedded-7", "--compiler", "dxc" },
        "cs2x: the graphics API 'd3d-12', which the build has without --target, is not for the platform 'linux-embedded-7' (Linux on an embedded device, kernel 7 and later): Direct3D 12 is for Windows 10 and later. " +
        "For linux-embedded-7, the target hlsl builds: " + VulkanOfDxc + ". " + NoSystem)]
    // A version of Windows from before the API.
    [InlineData(new[] { "--platform", "win-8", "--compiler", "fxc", "--arch", "hlsl-5.1" },
        "cs2x: the graphics API 'd3d-12', which the build has without --target, is not for the platform 'win-8' (Windows 8): Direct3D 12 is for Windows 10 and later. " +
        "For win-8, the target hlsl builds: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, " + VulkanOfDxc + ". " + NoSystem)]
    [InlineData(new[] { "--platform", "win-xp", "--compiler", "fxc", "--target", "d3d-10" },
        "cs2x: option '--target d3d-10' is not for the platform 'win-xp' (Windows XP): Direct3D 10 is for Windows Vista and later. For win-xp, the target hlsl builds: d3d-8, d3d-8.1, d3d-9. " + NoSystem)]
    [InlineData(new[] { "--platform", "win-xp", "--compiler", "fxc" },
        "cs2x: the graphics API 'd3d-11', which the build has without --target, is not for the platform 'win-xp' (Windows XP): Direct3D 11 is for Windows Vista and later. For win-xp, the target hlsl builds: d3d-8, d3d-8.1, d3d-9. " + NoSystem)]
    [InlineData(new[] { "--platform", "win-vista", "--compiler", "dxc", "--target", "vulkan-1.1" },
        "cs2x: option '--target vulkan-1.1' is not for the platform 'win-vista' (Windows Vista): Vulkan 1.1 is for " + VulkanSystems + ". For win-vista, the target hlsl builds: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11. " + NoSystem)]
    public void A_graphics_API_is_refused_for_a_platform_whose_system_does_not_have_it(string[] options, string message)
    {
        // "--platform linux-standard-6 --target d3d-11": options that do not go together are an error (a decision of the owner).
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-api-not-on-platform");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { HlslTestEnvironment.ProjectDirectory("Simple"), "--output-type", "source", "-o", output }.Concat(options).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        // Windows XP for x64 has a name of its own, which a machine with that processor says.
        Assert.Equal(message, refused.Error.Replace("Windows XP Professional x64 Edition", "Windows XP"));
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    // Each system with the APIs it has: Direct3D 8 and 9 on every Windows, 10 to 11 from Windows Vista on, 12 from Windows 10 on.
    [InlineData("win-xp", "fxc", "d3d-8")]
    [InlineData("win-xp", "fxc", "d3d-9")]
    [InlineData("win-vista", "fxc", "d3d-10")]
    [InlineData("win-vista", "fxc", "d3d-11")]
    [InlineData("win-10", "fxc", "d3d-12")]
    [InlineData("win-11", "dxc", "d3d-12")]
    // Vulkan: Windows from 7 on, Linux, and macOS with MoltenVK.
    [InlineData("win-7", "dxc", "vulkan-1.0")]
    [InlineData("linux-standard-6", "dxc", "vulkan-1.3")]
    [InlineData("linux-embedded-7", "dxc", "vulkan-1.2")]
    [InlineData("macos-26", "dxc", "vulkan-1.2")]
    public void A_shader_is_built_for_a_platform_that_has_its_graphics_API(string platform, string compiler, string api)
    {
        // A platform that is named and has the API changes nothing of the shader: the files are those of a build without "--platform".
        string[] without = TargetOutput("on-" + platform + "-" + api + "-without", "--compiler", compiler, "--target", api, "--output-type", "source");
        Assert.Equal(without, TargetOutput("on-" + platform + "-" + api, "--platform", platform, "--compiler", compiler, "--target", api, "--output-type", "source"));
    }

    [Fact]
    public void Every_graphics_API_says_which_systems_have_it()
    {
        static string[] On(Target target, string api) => PlatformCatalog.All.Where(platform => target.Supports(platform) && target.GraphicsApis.Single(each => each.Name == api).IsOn(platform))
            .Select(platform => platform.Name).Distinct().ToArray();
        string[] windows = { "win-xp", "win-vista", "win-7", "win-8", "win-10", "win-11" };
        string[] linux = { "linux-standard-6", "linux-standard-7", "linux-embedded-6", "linux-embedded-7" };
        string[] mac = PlatformCatalog.Names.Where(name => name.StartsWith("macos-", StringComparison.Ordinal)).ToArray();
        Assert.NotEmpty(mac);

        Target hlsl = HlslCompiler.Target;
        Assert.All(hlsl.GraphicsApis, api => Assert.NotEmpty(api.Systems));
        foreach (string api in new[] { "d3d-8", "d3d-8.1", "d3d-9" }) Assert.Equal(windows, On(hlsl, api));
        foreach (string api in new[] { "d3d-10", "d3d-10.1", "d3d-11" }) Assert.Equal(windows.Skip(1), On(hlsl, api));
        Assert.Equal(new[] { "win-10", "win-11" }, On(hlsl, "d3d-12"));
        string[] vulkan = windows.Skip(2).Concat(linux).Concat(mac).ToArray();
        for (int minor = 0; minor <= 4; minor++) Assert.Equal(vulkan, On(hlsl, "vulkan-1." + minor));

        Target glsl = CS2X.Emitter.GLSL.GlslCompiler.Target;
        Assert.All(glsl.GraphicsApis, api => Assert.NotEmpty(api.Systems));
        for (int minor = 0; minor <= 4; minor++) Assert.Equal(vulkan, On(glsl, "vulkan-1." + minor));
        // macOS has OpenGL 2.1 and, in the core profile, 3.2 to 4.1.
        string[] everywhere = windows.Concat(linux).Concat(mac).ToArray();
        string[] notOnMac = windows.Concat(linux).ToArray();
        foreach (string api in new[] { "opengl-2.0", "opengl-2.1", "opengl-3.2", "opengl-3.3", "opengl-4.0", "opengl-4.1" }) Assert.Equal(everywhere, On(glsl, api));
        foreach (string api in new[] { "opengl-3.0", "opengl-3.1", "opengl-4.2", "opengl-4.3", "opengl-4.4", "opengl-4.5", "opengl-4.6" }) Assert.Equal(notOnMac, On(glsl, api));
        foreach (string api in new[] { "gles-2.0", "gles-3.0", "gles-3.1", "gles-3.2" }) Assert.Equal(everywhere, On(glsl, api));
        Assert.Equal("Windows 7 and later, Linux and macOS (with MoltenVK, which a program brings)", glsl.GraphicsApis.Single(api => api.Name == "vulkan-1.4").SystemsDescription);
        Assert.Equal("Windows, Linux and macOS (with ANGLE, which a program brings)", glsl.GraphicsApis.Single(api => api.Name == "gles-2.0").SystemsDescription);

        // Only a platform that is named is held to it: no option and "auto" are this machine, and a shader is built on any machine.
        Assert.False(BuildSelection.NamesPlatform(null));
        Assert.False(BuildSelection.NamesPlatform("AUTO"));
        Assert.True(BuildSelection.NamesPlatform("win-11"));
    }

    [Theory]
    [InlineData(new[] { "--compiler", "fxc", "--arch", "x64" }, "cs2x: option '--arch x64' is not for the target 'hlsl': a shader is made for graphics hardware that runs HLSL, not for a processor. Its architecture is --arch hlsl, which is also what it has without the option and is hlsl-5.0 (hlsl-6.0 with --compiler dxc), or one version of it: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    [InlineData(new[] { "--compiler", "dxc", "--platform", "win-11", "--arch", "arm64" }, "cs2x: option '--arch arm64' is not for the target 'hlsl': a shader is made for graphics hardware that runs HLSL, not for a processor. Its architecture is --arch hlsl, which is also what it has without the option and is hlsl-5.0 (hlsl-6.0 with --compiler dxc), or one version of it: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    [InlineData(new[] { "--compiler", "fxc", "--platform", "hosted" }, "cs2x: unknown platform 'hosted'. The platforms are: win-xp, win-vista, win-7, win-8, win-10, win-11, linux-standard-6, linux-standard-7, linux-embedded-6, linux-embedded-7, macos-11, macos-12, macos-13, macos-14, macos-15, macos-26, macos-27, wasm-2.0, asmjs, nacl-37, pnacl-37, es6, roku-11.5, roku-9.4, roku-7.1. Run 'cs2x platforms' for what each one is.")]
    [InlineData(new[] { "--compiler", "dxc", "--platform", "HOSTED", "--arch", "hlsl-6.0", "--output-type", "source" }, "cs2x: unknown platform 'HOSTED'. The platforms are: win-xp, win-vista, win-7, win-8, win-10, win-11, linux-standard-6, linux-standard-7, linux-embedded-6, linux-embedded-7, macos-11, macos-12, macos-13, macos-14, macos-15, macos-26, macos-27, wasm-2.0, asmjs, nacl-37, pnacl-37, es6, roku-11.5, roku-9.4, roku-7.1. Run 'cs2x platforms' for what each one is.")]
    [InlineData(new[] { "--compiler", "fxc", "--platform", "macos-26", "--arch", "none" }, "cs2x: option '--arch none' is not for the target 'hlsl': a shader is made for graphics hardware that runs HLSL, not for a processor. Its architecture is --arch hlsl, which is also what it has without the option and is hlsl-5.0 (hlsl-6.0 with --compiler dxc), or one version of it: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    [InlineData(new[] { "--arch", "hlsl" }, "cs2x: option '--arch hlsl' is for the target hlsl (--compiler fxc or dxc), not for the target 'c'. The processors are: x64, x86, arm64, riscv64. A platform without a processor has none, and so has every platform of the target python. The target hlsl has hlsl, or one version of it (hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1). The target glsl has glsl, or one version of it (glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00). The target metal has msl, or one version of it (msl-4.1, msl-4.0, msl-3.2, msl-3.1, msl-3.0, msl-2.4, msl-2.3, msl-2.2, msl-2.1, msl-2.0, msl-1.2, msl-1.1).")]
    [InlineData(new[] { "--compiler", "javac", "--arch", "hlsl-3.0" }, "cs2x: option '--arch hlsl-3.0' is for the target hlsl (--compiler fxc or dxc), not for the target 'java'. The processors are: x64, x86, arm64, riscv64. A platform without a processor has none, and so has every platform of the target python. The target hlsl has hlsl, or one version of it (hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1). The target glsl has glsl, or one version of it (glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00). The target metal has msl, or one version of it (msl-4.1, msl-4.0, msl-3.2, msl-3.1, msl-3.0, msl-2.4, msl-2.3, msl-2.2, msl-2.1, msl-2.0, msl-1.2, msl-1.1).")]
    [InlineData(new[] { "--compiler", "fxc", "--arch", "hlsl-6.0" }, "cs2x: fxc does not compile HLSL 6.0: it compiles HLSL 1.1 to 5.1, and dxc compiles HLSL 6.0 and later. Give --compiler dxc, or a version up to --arch hlsl-5.1.")]
    [InlineData(new[] { "--compiler", "dxc", "--arch", "hlsl-5.0" }, "cs2x: dxc does not compile HLSL 5.0: it compiles HLSL 6.0 and later, and fxc compiles every version before it. Give --compiler fxc, or --arch hlsl-6.0.")]
    [InlineData(new[] { "--compiler", "dxc", "--arch", "hlsl-3.0" }, "cs2x: dxc does not compile HLSL 3.0: it compiles HLSL 6.0 and later, and fxc compiles every version before it. Give --compiler fxc, or --arch hlsl-6.0.")]
    [InlineData(new[] { "--compiler", "dxc", "--arch", "HLSL-5.1", "--output-type", "source" }, "cs2x: dxc does not compile HLSL 5.1: it compiles HLSL 6.0 and later, and fxc compiles every version before it. Give --compiler fxc, or --arch hlsl-6.0.")]
    [InlineData(new[] { "--compiler", "fxc", "--arch", "hlsl-7.0" }, "cs2x: unknown architecture 'hlsl-7.0' (--arch) of the target hlsl. Its architecture is --arch hlsl, which is also what it has without the option and is hlsl-5.0 (hlsl-6.0 with --compiler dxc), or one version of it: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    [InlineData(new[] { "--compiler", "fxc", "--arch", "hlsl-5" }, "cs2x: unknown architecture 'hlsl-5' (--arch) of the target hlsl. Its architecture is --arch hlsl, which is also what it has without the option and is hlsl-5.0 (hlsl-6.0 with --compiler dxc), or one version of it: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    [InlineData(new[] { "--compiler", "fxc-hlsl-5.0" }, "cs2x: compiler 'fxc-hlsl-5.0' is not for target 'hlsl': a shader is compiled by a compiler of HLSL: fxc up to HLSL 5.1, dxc for HLSL 6.0. It is --compiler fxc, dxc.")]
    [InlineData(new[] { "--compiler", "fxc", "--std", "hlsl-5.0" }, "cs2x: unknown option '--std'. Run 'cs2x --help' for the options.")]
    public void An_architecture_a_compiler_or_a_version_that_does_not_fit_a_shader_is_refused(string[] arguments, string message)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-unfit-" + string.Join("-", arguments).Replace("--", ""));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output }.Concat(arguments).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(message + "\n", refused.Error);
        Assert.False(Directory.Exists(output), "A rejected command line must not write anything.");
    }

    [Fact]
    public void Each_compiler_of_HLSL_names_the_target_and_compiles_its_versions()
    {
        // fxc and dxc both name the target hlsl; which one it is says which versions the build may be for.
        Assert.Equal(new[] { "fxc", "dxc" }, HlslCompiler.Target.Compilers);
        Assert.Equal("--compiler fxc or dxc", HlslCompiler.Target.NamedBy);
        Assert.Equal("hlsl", HlslCompiler.Target.Architecture);
        Assert.Equal(HlslCompiler.ArchitectureName, HlslCompiler.Target.Architecture);
        // The other targets have a processor (c, java), none on every platform (python), or what their platforms have (js, brightscript: none).
        Assert.Equal(new string?[] { null, null, null, "none", null, "hlsl", "glsl", "msl" }, CS2X.CLI.Program.Targets.Select(target => target.Architecture));
        foreach (HlslStandard standard in LanguageStandards.All.OfType<HlslStandard>())
        {
            var version = new HlslVersion(standard);
            Assert.Equal(standard.IsAtLeast(6, 0), HlslToolchain.CannotCompile(version, HlslCompilerChoice.Fxc) != null);
            Assert.Equal(!standard.IsAtLeast(6, 0), HlslToolchain.CannotCompile(version, HlslCompilerChoice.Dxc) != null);
            Assert.Null(HlslToolchain.CannotCompile(version, HlslCompilerChoice.Auto));
        }

        HlslTestEnvironment.SkipWithoutCompiler("hlsl-6.0");
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-dxc");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "--compiler", "dxc", "--platform", "win-11", "--arch", "hlsl-6.0", "-o", output, "-q");
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal(new[] { "Simple.hlsl", "Simple.shader" }, Directory.GetFiles(output).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray());
        ShaderBinary binary = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));
        Assert.Equal("6.0", binary.Metadata.LanguageVersion);
    }

    [Fact]
    public void Without_a_version_a_shader_has_the_version_of_its_compiler()
    {
        // dxc compiles one version, so that is what it has without "--arch" and with "--arch hlsl"; fxc and no compiler have HLSL 5.0.
        Target hlsl = HlslCompiler.Target;
        Assert.Equal("hlsl-5.0", hlsl.DefaultStandardOf(null)!.Name);
        Assert.Equal("hlsl-5.0", hlsl.DefaultStandardOf("fxc")!.Name);
        Assert.Equal("hlsl-6.0", hlsl.DefaultStandardOf("dxc")!.Name);
        Assert.Equal("hlsl-6.0", hlsl.DefaultStandardOf("DXC")!.Name);
        Assert.Equal(new[] { "dxc" }, hlsl.CompilerDefaultStandards.Keys);
        Assert.Equal(HlslCompiler.DefaultStandardNameOfDxc, hlsl.CompilerDefaultStandards["dxc"].Name);
        Assert.Same(HlslCompiler.DefaultStandard, HlslCompiler.DefaultStandardOf(HlslCompilerChoice.Auto));
        Assert.Same(HlslCompiler.DefaultStandard, HlslCompiler.DefaultStandardOf(HlslCompilerChoice.Fxc));
        Assert.Equal("hlsl-6.0", HlslCompiler.DefaultStandardOf(HlslCompilerChoice.Dxc).Name);

        // Options without a version, as a library has them: the same rule, and a version that is named stays.
        Assert.Equal("hlsl-5.0", HlslCompiler.StandardOf(null).Name);
        Assert.Equal("hlsl-5.0", HlslCompiler.StandardOf(new HlslEmitterOptions { Compiler = HlslCompilerChoice.Fxc }).Name);
        Assert.Equal("hlsl-6.0", HlslCompiler.StandardOf(new HlslEmitterOptions { Compiler = HlslCompilerChoice.Dxc }).Name);
        Assert.Equal("hlsl-3.0", HlslCompiler.StandardOf(new HlslEmitterOptions { Compiler = HlslCompilerChoice.Dxc, Standard = HlslTestEnvironment.Find("hlsl-3.0") }).Name);
        Assert.True(HlslEmitter.BuildSymbols(new HlslEmitterOptions { Compiler = HlslCompilerChoice.Dxc })["CS2X_HLSL_6_0"]);
        Assert.True(HlslEmitter.BuildSymbols(new HlslEmitterOptions { Compiler = HlslCompilerChoice.Fxc })["CS2X_HLSL_5_0"]);

        // The source alone shows the version on any machine: the profile of each stage is in the HLSL.
        foreach ((string compiler, string[] more, string profile) in new[]
        {
            ("dxc", Array.Empty<string>(), "ps_6_0"),
            ("dxc", new[] { "--arch", "hlsl" }, "ps_6_0"),
            ("DXC", new[] { "--platform", "win-11", "--arch", "HLSL" }, "ps_6_0"),
            ("dxc", new[] { "--target", "vulkan-1.0" }, "ps_6_0"),
            ("dxc", new[] { "--target", "d3d-12" }, "ps_6_0"),
            ("fxc", Array.Empty<string>(), "ps_5_0"),
            ("fxc", new[] { "--arch", "hlsl" }, "ps_5_0"),
            // A graphics API alone: the version of HLSL is the one of the API.
            ("fxc", new[] { "--target", "d3d-11" }, "ps_5_0"),
            // Direct3D 12 takes HLSL 5.0 and later, and without a version it has the one its compiler compiles.
            ("fxc", new[] { "--target", "d3d-12" }, "ps_5_0"),
            ("fxc", new[] { "--target", "d3d-10.1" }, "ps_4_1"),
            ("fxc", new[] { "--target", "d3d-10", "--arch", "hlsl" }, "ps_4_0"),
            ("fxc", new[] { "--target", "D3D-9" }, "ps_3_0")
        })
        {
            string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-default-version");
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(new[] { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output, "--compiler", compiler, "--output-type", "source" }.Concat(more).ToArray());
            Assert.True(written.ExitCode == 0, written.Output + written.Error);
            Assert.Contains($"({profile})", File.ReadAllText(Path.Combine(output, "Simple.hlsl")));
        }

        // And the compiler compiles it: a shader of HLSL 6.0, for Direct3D and for Vulkan.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-6.0");
        string built = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-default-version-dxc");
        if (Directory.Exists(built)) Directory.Delete(built, recursive: true);
        TestEnvironment.CommandLineResult compiled = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "-o", built, "--compiler", "dxc", "-q");
        Assert.True(compiled.ExitCode == 0, compiled.Output + compiled.Error);
        Assert.Equal("6.0", ShaderBinaryReader.Read(Path.Combine(built, "Simple.shader")).Metadata.LanguageVersion);
    }

    [Fact]
    public void Source_only_writes_the_HLSL_and_compiles_nothing()
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-source-only");
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "--compiler", "fxc", "--output-type", "source", "-o", output);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Contains("Simple.hlsl", written.Output);
        Assert.DoesNotContain("Simple.shader", written.Output);
        Assert.Equal(new[] { "Simple.hlsl" }, Directory.GetFiles(output, "*", SearchOption.AllDirectories).Select(Path.GetFileName).ToArray());
    }

    // ---- The graphics API: --target ---------------------------------------------------------------

    private static string[] TargetOutput(string name, params string[] arguments)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-target-" + name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(new[] { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output, "-q" }.Concat(arguments).ToArray());
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        Assert.Equal("", result.Error);
        return Directory.GetFiles(output).OrderBy(file => file, StringComparer.Ordinal).Select(file => Path.GetFileName(file) + " " + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file)))).ToArray();
    }

    [Theory]
    [InlineData("fxc", "hlsl", "d3d-11")]
    [InlineData("fxc", "hlsl-5.0", "d3d-11")]
    [InlineData("fxc", "hlsl-4.1", "d3d-10.1")]
    [InlineData("fxc", "hlsl-4.0", "d3d-10")]
    [InlineData("fxc", "hlsl-3.0", "d3d-9")]
    [InlineData("fxc", "hlsl-2.a", "d3d-9")]
    [InlineData("fxc", "hlsl-1.1", "d3d-9")]
    [InlineData("fxc", "hlsl-5.1", "d3d-12")]
    [InlineData("dxc", "hlsl-6.0", "d3d-12")]
    public void A_shader_is_for_the_oldest_Direct3D_that_takes_its_version_with_the_target_named_and_without_it(string compiler, string architecture, string api)
    {
        // "--target d3d-11" is the graphics API of a shader build in its version, and without the option a shader is for the oldest Direct3D that takes its HLSL: the same files.
        string name = compiler + "-" + architecture;
        string[] without = TargetOutput(name + "-without", "--compiler", compiler, "--arch", architecture, "--output-type", "source");
        Assert.Equal("Simple.hlsl", Assert.Single(without).Split(' ')[0]);
        Assert.Equal(without, TargetOutput(name + "-named", "--compiler", compiler, "--arch", architecture, "--target", api, "--output-type", "source"));
        Assert.Equal(without, TargetOutput(name + "-upper", "--target", api.ToUpperInvariant(), "--compiler", compiler, "--arch", architecture, "--output-type", "source"));
        Assert.Equal(without, TargetOutput(name + "-platform", "--platform", "win-11", "--compiler", compiler, "--arch", architecture, "--target", api, "--output-type", "source"));
        Assert.Equal(without, TargetOutput(name + "-auto", "--platform", "auto", "--target", api, "--compiler", compiler, "--arch", architecture, "--output-type", "source"));

        // And the same compiled shaders, where this machine has the compiler.
        HlslTestEnvironment.SkipWithoutCompiler(architecture == "hlsl" ? HlslCompiler.DefaultStandardName : architecture);
        string[] built = TargetOutput(name + "-built", "--compiler", compiler, "--arch", architecture);
        Assert.Equal(new[] { "Simple.hlsl", "Simple.shader" }, built.Select(file => file.Split(' ')[0]));
        Assert.Equal(built, TargetOutput(name + "-built-named", "--compiler", compiler, "--arch", architecture, "--target", api));
        Assert.Equal(without[0], built[0]);

        // The file of the shader names the API with its version.
        ShaderMetadata metadata = ShaderBinaryReader.ReadMetadata(File.ReadAllBytes(Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-target-" + name + "-built", "Simple.shader")));
        Assert.Equal(api, "d3d-" + metadata.ApiMajor + (metadata.ApiMinor == 0 ? "" : "." + metadata.ApiMinor));
        Assert.Equal(ShaderApi.Direct3D, metadata.Api);
    }

    [Fact]
    public void A_newer_Direct3D_takes_the_same_HLSL_and_its_file_names_it()
    {
        // HLSL 4.0 for Direct3D 10, 10.1 and 11: the HLSL is the same, and the file of each says which Direct3D it was built for.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-4.0");
        string[] ten = TargetOutput("four-10", "--compiler", "fxc", "--arch", "hlsl-4.0", "--target", "d3d-10");
        foreach ((string api, int major, int minor) in new[] { ("d3d-10", 10, 0), ("d3d-10.1", 10, 1), ("d3d-11", 11, 0) })
        {
            string[] files = TargetOutput("four-" + api, "--compiler", "fxc", "--arch", "hlsl-4.0", "--target", api);
            Assert.Equal(ten[0], files[0]);
            ShaderMetadata metadata = ShaderBinaryReader.ReadMetadata(File.ReadAllBytes(Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-target-four-" + api, "Simple.shader")));
            Assert.Equal((ShaderApi.Direct3D, major, minor, "4.0"), (metadata.Api, metadata.ApiMajor, metadata.ApiMinor, metadata.LanguageVersion));
        }
    }

    [Fact]
    public void The_options_of_a_shader_build_carry_its_graphics_API()
    {
        // The emitter and the file of a shader name the API as CS2X.Shaders does; the command line has it as a row of the target, with its version.
        var options = new HlslEmitterOptions();
        Assert.Equal(ShaderApi.Direct3D, options.Api); // the one of the target
        Assert.Null(options.ApiVersion);
        Assert.Equal(ShaderApi.Direct3D, HlslCompiler.ApiOf(null));
        Assert.Equal("d3d-11", HlslCompiler.DefaultGraphicsApi.Name);
        Assert.Equal(ShaderApi.Direct3D, HlslCompiler.ApiOf(HlslCompiler.DefaultGraphicsApi));
        Assert.All(HlslCompiler.GraphicsApis, api => Assert.Equal(api.Family == "vulkan" ? ShaderApi.Vulkan : ShaderApi.Direct3D, HlslCompiler.ApiOf(api)));

        // Without a version of the API: the oldest that takes the HLSL.
        Assert.Equal("d3d-11", HlslCompiler.GraphicsApiOf(options).Name);
        Assert.Equal("d3d-9", HlslCompiler.GraphicsApiOf(new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-2.0") }).Name);
        Assert.Equal("d3d-12", HlslCompiler.GraphicsApiOf(new HlslEmitterOptions { Compiler = HlslCompilerChoice.Dxc }).Name);
        Assert.Equal("vulkan-1.0", HlslCompiler.GraphicsApiOf(new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-6.0"), Api = ShaderApi.Vulkan }).Name);

        // With one: the API follows it, and without a version of HLSL that follows too.
        GraphicsApi vulkan = HlslCompiler.GraphicsApis.Single(api => api.Name == "vulkan-1.2");
        options = new HlslEmitterOptions { ApiVersion = vulkan };
        Assert.Equal(ShaderApi.Vulkan, options.Api);
        Assert.Same(vulkan, HlslCompiler.GraphicsApiOf(options));
        Assert.Equal("hlsl-6.0", HlslCompiler.StandardOf(options).Name);
        Assert.Equal("hlsl-3.0", HlslCompiler.StandardOf(new HlslEmitterOptions { ApiVersion = HlslCompiler.GraphicsApis.Single(api => api.Name == "d3d-9") }).Name);
        Assert.Null(HlslCompiler.CannotBuild(options));

        // A version the API does not take is refused by the emitter as by the command line.
        var wrong = new HlslEmitterOptions { ApiVersion = HlslCompiler.GraphicsApis.Single(api => api.Name == "d3d-9"), Standard = HlslTestEnvironment.Find("hlsl-4.0") };
        Assert.Equal("option '--arch hlsl-4.0' does not go with '--target d3d-9': Direct3D 9 takes hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a and hlsl-3.0. hlsl-4.0 is for d3d-10, d3d-10.1 and d3d-11.", HlslCompiler.CannotBuild(wrong));
        HlslCompileResult refused = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Simple"), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "api-wrong"), wrong);
        Assert.False(refused.Success);
        Assert.Equal(HlslCompiler.PlatformErrorId, Assert.Single(refused.Diagnostics).Id);
    }

    private const string Vulkan14 = "cs2x: graphics API 'vulkan-1.4' (--target), which is Vulkan 1.4, is not one the target hlsl can be built for: dxc, which compiles HLSL for Vulkan, writes SPIR-V for no Vulkan after 1.3 (its option -fspv-target-env has no vulkan1.4). " +
        "The target hlsl is built for vulkan-1.0, vulkan-1.1, vulkan-1.2 and vulkan-1.3. The target glsl is built for vulkan-1.4 (--compiler glslc).";

    private const string ApiList = "The graphics APIs of the target hlsl are: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12 (Direct3D); vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3 (Vulkan); without the option it is the oldest one that takes the version of the language, and never d3d-8 or d3d-8.1.";

    [Theory]
    [InlineData("fxc", "hlsl-6.0", "vulkan-1.0", "cs2x: fxc does not compile for Vulkan: dxc does, which writes a shader of HLSL 6.0 or later as SPIR-V. Give --compiler dxc and --arch hlsl-6.0.")]
    [InlineData("fxc", "hlsl", "Vulkan-1.3", "cs2x: fxc does not compile for Vulkan: dxc does, which writes a shader of HLSL 6.0 or later as SPIR-V. Give --compiler dxc and --arch hlsl-6.0.")]
    // An API is named with its version.
    [InlineData("fxc", "hlsl", "d3d", "cs2x: graphics API 'd3d' (--target) has no version: --target names Direct3D in one of its versions, which says what the shaders may be written in. The versions are: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12.")]
    [InlineData("dxc", "hlsl-6.0", "VULKAN", "cs2x: graphics API 'vulkan' (--target) has no version: --target names Vulkan in one of its versions, which says what the shaders may be written in. The versions are: vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3.")]
    // A version of Vulkan dxc has no setting for is refused, with a version of HLSL and without one: it is not built for the one before it.
    [InlineData("dxc", "hlsl", "vulkan-1.4", Vulkan14)]
    [InlineData("dxc", "hlsl-6.6", "vulkan-1.4", Vulkan14)]
    [InlineData("fxc", "hlsl", "VULKAN-1.4", Vulkan14)]
    // The version of the API says which versions of HLSL it takes.
    [InlineData("fxc", "hlsl-4.0", "d3d-9", "cs2x: option '--arch hlsl-4.0' does not go with '--target d3d-9': Direct3D 9 takes hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a and hlsl-3.0. hlsl-4.0 is for d3d-10, d3d-10.1 and d3d-11.")]
    [InlineData("fxc", "hlsl-3.0", "d3d-11", "cs2x: option '--arch hlsl-3.0' does not go with '--target d3d-11': Direct3D 11 takes hlsl-4.0, hlsl-4.1 and hlsl-5.0. hlsl-3.0 is for d3d-9.")]
    [InlineData("fxc", "hlsl-5.1", "d3d-11", "cs2x: option '--arch hlsl-5.1' does not go with '--target d3d-11': Direct3D 11 takes hlsl-4.0, hlsl-4.1 and hlsl-5.0. hlsl-5.1 is for d3d-12.")]
    [InlineData("fxc", "hlsl-5.0", "d3d-10", "cs2x: option '--arch hlsl-5.0' does not go with '--target d3d-10': Direct3D 10 takes hlsl-4.0. hlsl-5.0 is for d3d-11 and d3d-12.")]
    [InlineData("fxc", "hlsl-4.1", "d3d-12", "cs2x: option '--arch hlsl-4.1' does not go with '--target d3d-12': Direct3D 12 takes hlsl-5.0, hlsl-5.1, hlsl-6.0, hlsl-6.1, hlsl-6.2, hlsl-6.3, hlsl-6.4, hlsl-6.5, hlsl-6.6, hlsl-6.7, hlsl-6.8 and hlsl-6.9. hlsl-4.1 is for d3d-10.1 and d3d-11.")]
    [InlineData("fxc", "hlsl-5.0", "vulkan-1.0", "cs2x: option '--arch hlsl-5.0' does not go with '--target vulkan-1.0': Vulkan 1.0 takes hlsl-6.0, hlsl-6.1, hlsl-6.2, hlsl-6.3, hlsl-6.4, hlsl-6.5, hlsl-6.6, hlsl-6.7, hlsl-6.8 and hlsl-6.9. hlsl-5.0 is for d3d-11 and d3d-12.")]
    // Direct3D 8 takes the first shader model alone, and Direct3D 8.1 the pixel shaders up to 1.4.
    [InlineData("fxc", "hlsl-1.4", "d3d-8", "cs2x: option '--arch hlsl-1.4' does not go with '--target d3d-8': Direct3D 8 takes hlsl-1.1. hlsl-1.4 is for d3d-8.1 and d3d-9.")]
    [InlineData("fxc", "hlsl-2.0", "d3d-8.1", "cs2x: option '--arch hlsl-2.0' does not go with '--target d3d-8.1': Direct3D 8.1 takes hlsl-1.1, hlsl-1.2, hlsl-1.3 and hlsl-1.4. hlsl-2.0 is for d3d-9.")]
    // OpenGL is an API of the other shader target.
    [InlineData("fxc", "hlsl", "opengl-3.3", "cs2x: graphics API 'opengl-3.3' (--target), which is OpenGL 3.3, is not one the target hlsl is compiled for: the target glsl is (--compiler driver or glslc). " + ApiList)]
    [InlineData("dxc", "hlsl-6.0", "OPENGL", "cs2x: graphics API 'opengl' (--target), which is OpenGL, is not one the target hlsl is compiled for: the target glsl is (--compiler driver or glslc). " + ApiList)]
    [InlineData("dxc", "hlsl-6.0", "gles-3.0", "cs2x: graphics API 'gles-3.0' (--target), which is OpenGL ES 3.0, is not one the target hlsl is compiled for: the target glsl is (--compiler driver or glslc). " + ApiList)]
    [InlineData("fxc", "hlsl", "metal", "cs2x: graphics API 'metal' (--target), which is Metal, is not one the target hlsl is compiled for: the target metal is (--compiler metal). " + ApiList)]
    [InlineData("fxc", "hlsl", "webgpu", "cs2x: unknown graphics API 'webgpu' (--target). " + ApiList)]
    [InlineData("fxc", "hlsl", "d3d11", "cs2x: unknown graphics API 'd3d11' (--target). " + ApiList)]
    [InlineData("fxc", "hlsl", "d3d-9.0", "cs2x: unknown graphics API 'd3d-9.0' (--target). " + ApiList)]
    [InlineData("dxc", "hlsl-6.0", "vulkan-1.5", "cs2x: unknown graphics API 'vulkan-1.5' (--target). " + ApiList)]
    [InlineData("dxc", "hlsl-6.0", "spirv", "cs2x: unknown graphics API 'spirv' (--target). " + ApiList)]
    [InlineData("fxc", "hlsl", "win-11", "cs2x: unknown graphics API 'win-11' (--target). " + ApiList)]
    public void A_graphics_API_that_is_not_built_yet_or_not_known_or_does_not_fit_is_refused(string compiler, string architecture, string api, string message)
    {
        foreach (bool sourceOnly in new[] { false, true })
        {
            string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-target-refused-" + compiler + "-" + api + (sourceOnly ? "-source" : ""));
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output, "--compiler", compiler, "--arch", architecture, "--target", api };
            if (sourceOnly) arguments.AddRange(new[] { "--output-type", "source" });
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal("", refused.Output);
            Assert.Equal(message + "\n", refused.Error);
            Assert.False(Directory.Exists(output), "A rejected command line must not write anything.");
        }
    }

    // ---- The version of each stage: --arch-vs and --arch-ps ----------------------------------------

    private static TestEnvironment.CommandLineResult Stages(string name, string project, out string output, params string[] arguments)
    {
        output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-stages-" + name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        return TestEnvironment.CommandLine(new[] { HlslTestEnvironment.ProjectDirectory(project), "-o", output, "--compiler", "fxc" }.Concat(arguments).ToArray());
    }

    [Theory]
    // The pair the owner has hardware for, with Direct3D 9 named and without it, and other pairs Direct3D 9 runs.
    [InlineData("hlsl-3.0", "hlsl-2.0", null, true, "vs_3_0", "ps_2_0", "2.0")]
    [InlineData("hlsl-3.0", "hlsl-2.0", null, false, "vs_3_0", "ps_2_0", "2.0")]
    [InlineData("hlsl-3.0", "hlsl-2.b", null, true, "vs_3_0", "ps_2_b", "2.b")]
    [InlineData("hlsl-3.0", "hlsl-2.a", null, false, "vs_3_0", "ps_2_a", "2.a")]
    [InlineData("hlsl-2.a", "hlsl-2.b", null, true, "vs_2_a", "ps_2_b", "2.b")]
    [InlineData("hlsl-2.0", "hlsl-2.a", null, true, "vs_2_0", "ps_2_a", "2.0")]
    [InlineData("hlsl-1.1", "hlsl-2.0", null, true, "vs_1_1", "ps_2_0", "1.1")]
    // One of the two alone: the other has the version of --arch, and without --arch the same version.
    [InlineData("hlsl-3.0", null, "hlsl-2.0", true, "vs_3_0", "ps_2_0", "2.0")]
    [InlineData(null, "hlsl-2.0", "hlsl-3.0", false, "vs_3_0", "ps_2_0", "2.0")]
    [InlineData("hlsl-3.0", null, null, true, "vs_3_0", "ps_3_0", "3.0")]
    [InlineData(null, "hlsl-2.a", null, false, "vs_2_a", "ps_2_a", "2.a")]
    // The same version for both is no mix, for any graphics API.
    [InlineData("HLSL-3.0", "hlsl-3.0", "hlsl-2.0", true, "vs_3_0", "ps_3_0", "3.0")]
    public void A_vertex_and_a_pixel_shader_of_different_versions_are_built_for_Direct3D_9(string? vertex, string? pixel, string? both, bool named, string vertexProfile, string pixelProfile, string version)
    {
        var arguments = new List<string>();
        if (both != null) arguments.AddRange(new[] { "--arch", both });
        if (vertex != null) arguments.AddRange(new[] { "--arch-vs", vertex });
        if (pixel != null) arguments.AddRange(new[] { "--arch-ps", pixel });
        if (named) arguments.AddRange(new[] { "--target", "d3d-9" });
        string name = $"{vertex}-{pixel}-{both}-{named}";

        // The source alone, on any machine: no warning, and the profile of each stage is in the HLSL.
        TestEnvironment.CommandLineResult written = Stages(name, "Textured", out string output, arguments.Concat(new[] { "--output-type", "source" }).ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Equal("", written.Error);
        string source = File.ReadAllText(Path.Combine(output, "Textured.hlsl")).Replace("\r\n", "\n");
        Assert.Contains($"\n// Vertex function: Vertex ({vertexProfile}).\n// Pixel function: Pixel ({pixelProfile}).\n", source);
        bool mixed = vertexProfile.Substring(3) != pixelProfile.Substring(3);
        if (mixed) Assert.Matches("^// Textured: HLSL [0-9.ab]+ in the vertex function and [0-9.ab]+ in the pixel function, written by CS2X", source);
        else Assert.StartsWith($"// Textured: HLSL {version}, written by CS2X", source);

        // Built: each stage is compiled for its own profile, and the file says the version of each.
        if (HlslToolchain.CompilerFor("ps_2_0") == null) return;
        TestEnvironment.CommandLineResult built = Stages(name + "-built", "Textured", out output, arguments.ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Textured.shader"));
        Assert.Equal((ShaderApi.Direct3D, 9, 0), (shader.Metadata.Api, shader.Metadata.ApiMajor, shader.Metadata.ApiMinor));
        Assert.Equal(version, shader.Metadata.LanguageVersion);
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo vertexStage));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixelStage));
        Assert.Equal((vertexProfile, pixelProfile), (vertexStage.Profile, pixelStage.Profile));
        Assert.Equal(((vertex ?? both ?? pixel)!.Substring(5).ToLowerInvariant(), (pixel ?? both ?? vertex)!.Substring(5)), (vertexStage.LanguageVersion, pixelStage.LanguageVersion));
        // The compiled programs are of those versions: the version token of Direct3D 9 bytecode.
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertexCode));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixelCode));
        Assert.Equal(0xFFFE0000u | (uint)(vertexProfile[3] - '0') << 8 | (char.IsDigit(vertexProfile[5]) ? (uint)(vertexProfile[5] - '0') : 1u), BitConverter.ToUInt32(vertexCode, 0));
        Assert.Equal(0xFFFF0000u | (uint)(pixelProfile[3] - '0') << 8 | (char.IsDigit(pixelProfile[5]) ? (uint)(pixelProfile[5] - '0') : 1u), BitConverter.ToUInt32(pixelCode, 0));
    }

    /// <summary>The instructions of a program of Direct3D 8 or 9 before version 2.0, each with its operands, without the version token.</summary>
    private static List<uint[]> Instructions(byte[] code)
    {
        uint[] tokens = Enumerable.Range(0, code.Length / 4).Select(i => BitConverter.ToUInt32(code, i * 4)).ToArray();
        var instructions = new List<uint[]>();
        for (int at = 1; at < tokens.Length;)
        {
            uint operation = tokens[at] & 0xFFFF;
            int length = 1;
            if (operation == 0xFFFE) length += (int)((tokens[at] >> 16) & 0x7FFF);
            else if (operation == 81) length = 6;
            else if (operation != 0xFFFF) while (at + length < tokens.Length && (tokens[at + length] & 0x80000000) != 0) length++;
            instructions.Add(tokens.Skip(at).Take(length).ToArray());
            at += length;
        }
        return instructions;
    }

    [Theory]
    [InlineData("d3d-8", null, 0, "1.1", "ps_1_1")]
    [InlineData("d3d-8", "hlsl-1.1", 0, "1.1", "ps_1_1")]
    [InlineData("d3d-8.1", null, 1, "1.4", "ps_1_4")]
    [InlineData("D3D-8.1", "hlsl-1.3", 1, "1.3", "ps_1_3")]
    [InlineData("d3d-8.1", "hlsl-1.1", 1, "1.1", "ps_1_1")]
    public void A_shader_for_Direct3D_8_has_its_input_registers_and_numbers_in_the_file_and_not_in_the_vertex_program(string api, string? version, int minor, string language, string pixelProfile)
    {
        var arguments = new List<string> { "--target", api };
        if (version != null) arguments.AddRange(new[] { "--arch", version });
        string name = $"d3d8-{api}-{version}".ToLowerInvariant();

        // The source is the one of the same version for Direct3D 9: the two differ in the compiled vertex program alone.
        TestEnvironment.CommandLineResult written = Stages(name, "Simple", out string output, arguments.Concat(new[] { "--output-type", "source" }).ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Equal("", written.Error);
        string source = File.ReadAllText(Path.Combine(output, "Simple.hlsl")).Replace("\r\n", "\n");
        Assert.StartsWith($"// Simple: HLSL {language}, written by CS2X from the class Demo.Simple.\n// Vertex function: Vertex (vs_1_1).\n// Pixel function: Pixel ({pixelProfile}).\n", source);
        Assert.Equal(HlslTestEnvironment.Source("Simple", "Simple", "hlsl-" + language), source);

        if (HlslToolchain.CompilerFor("vs_1_1") == null || HlslToolchain.CompilerFor(pixelProfile) == null) return;
        TestEnvironment.CommandLineResult built = Stages(name + "-built", "Simple", out output, arguments.ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));
        TestEnvironment.CommandLineResult ofNine = Stages(name + "-d3d9", "Simple", out string outputOfNine, "--target", "d3d-9", "--arch", "hlsl-" + language);
        Assert.True(ofNine.ExitCode == 0, ofNine.Output + ofNine.Error);
        ShaderBinary nine = ShaderBinaryReader.Read(Path.Combine(outputOfNine, "Simple.shader"));

        Assert.Equal((ShaderApi.Direct3D, 8, minor, language), (shader.Metadata.Api, shader.Metadata.ApiMajor, shader.Metadata.ApiMinor, shader.Metadata.LanguageVersion));
        Assert.Equal((ShaderApi.Direct3D, 9, 0), (nine.Metadata.Api, nine.Metadata.ApiMajor, nine.Metadata.ApiMinor));

        // The pixel program is the one of Direct3D 9, byte for byte.
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        Assert.True(nine.TryGetProgram(ShaderStage.Pixel, out byte[] pixelOfNine));
        Assert.Equal(pixelOfNine, pixel);

        // The vertex program is the one of Direct3D 9 without its dcl (31) and def (81) instructions, and nothing else differs.
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(nine.TryGetProgram(ShaderStage.Vertex, out byte[] vertexOfNine));
        Assert.Equal(0xFFFE0101u, BitConverter.ToUInt32(vertex, 0));
        List<uint[]> ofFxc = Instructions(vertexOfNine);
        List<uint[]> declarations = ofFxc.Where(each => (each[0] & 0xFFFF) == 31).ToList();
        List<uint[]> definitions = ofFxc.Where(each => (each[0] & 0xFFFF) == 81).ToList();
        Assert.Equal(3, declarations.Count);
        Assert.NotEmpty(definitions);
        Assert.Equal(ofFxc.Where(each => (each[0] & 0xFFFF) != 31 && (each[0] & 0xFFFF) != 81), Instructions(vertex));
        Assert.Equal(0x0000FFFFu, BitConverter.ToUInt32(vertex, vertex.Length - 4));
        Assert.Equal(vertexOfNine.Length - (declarations.Count * 12) - (definitions.Count * 24), vertex.Length);

        // What they said is in the metadata: the register of each element of the vertex stream (the usages are
        // 0 position, 5 texture coordinate, 10 color), and the numbers of each def.
        string[] usages = { "POSITION", "", "", "", "", "TEXCOORD", "", "", "", "", "COLOR" };
        Assert.Equal(
            declarations.Select(each => (usages[each[1] & 0x1F], (int)((each[1] >> 16) & 0xF), (int)(each[2] & 0x7FF))).OrderBy(each => each.Item3),
            shader.Metadata.VertexInputs.Select(input => (input.Semantic.ToUpperInvariant(), input.SemanticIndex, input.Location)).OrderBy(each => each.Location));
        Assert.Equal(new[] { 0, 1, 2 }, shader.Metadata.VertexInputs.Select(input => input.Location).OrderBy(each => each));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo vertexStage));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixelStage));
        Assert.Equal(("vs_1_1", pixelProfile), (vertexStage.Profile, pixelStage.Profile));
        Assert.Equal(
            definitions.Select(each => ((int)(each[1] & 0x7FF), each[2], each[3], each[4], each[5])).OrderBy(each => each.Item1),
            vertexStage.Literals.Select(literal => (literal.Register, BitConverter.SingleToUInt32Bits(literal.X), BitConverter.SingleToUInt32Bits(literal.Y), BitConverter.SingleToUInt32Bits(literal.Z), BitConverter.SingleToUInt32Bits(literal.W))));
        Assert.Empty(pixelStage.Literals);
        // A number of the vertex program has a register no constant of the shader has in the vertex stage.
        Assert.DoesNotContain(vertexStage.Literals, literal => shader.Metadata.Constants.Any(constant =>
            (constant.Stages & ShaderStages.Vertex) != 0 && literal.Register >= constant.Register && literal.Register < constant.Register + constant.RegisterCount));
        string text = ShaderText.Describe(shader.Metadata);
        Assert.StartsWith($"shader Simple (hlsl {language}, Direct3D {(minor == 0 ? "8" : "8.1")})\nstage vertex: Vertex, vs_1_1\n  literal: register 0 1 0 0 0\nstage pixel: Pixel, {pixelProfile}\n" +
            "vertex input Position: float3 POSITION0, stream 0, offset 0, register 0\nvertex input UV: float2 TEXCOORD0, stream 0, offset 12, register 1\nvertex input Color: float4 COLOR0, stream 0, offset 20, register 2\n", text);

        // The shader of Direct3D 9 has neither: its program says both itself.
        Assert.All(nine.Metadata.VertexInputs, input => Assert.Equal(-1, input.Location));
        Assert.All(nine.Metadata.Stages, stage => Assert.Empty(stage.Literals));
        // Everything else of the metadata is the same for both.
        Assert.Equal(
            ShaderText.Describe(nine.Metadata).Split('\n').Skip(1),
            text.Split('\n').Skip(1).Where(line => !line.StartsWith("  literal: ", StringComparison.Ordinal)).Select(line => System.Text.RegularExpressions.Regex.Replace(line, ", register [0-9]+$", "")));
    }

    [Theory]
    // Direct3D 8: the version the API has when nothing is said, and every version it takes.
    [InlineData("d3d-8", null, null)]
    [InlineData("d3d-8.1", null, null)]
    [InlineData("d3d-8.1", "hlsl-1.1", null)]
    [InlineData("d3d-8.1", "hlsl-1.2", null)]
    [InlineData("d3d-8.1", "hlsl-1.3", null)]
    // Direct3D 9: every version it takes, and a vertex shader of one version with a pixel shader of another.
    [InlineData("d3d-9", "hlsl-1.1", null)]
    [InlineData("d3d-9", "hlsl-1.4", null)]
    [InlineData("d3d-9", "hlsl-2.0", null)]
    [InlineData("d3d-9", "hlsl-2.b", null)]
    [InlineData("d3d-9", "hlsl-2.a", null)]
    [InlineData("d3d-9", "hlsl-3.0", null)]
    [InlineData("d3d-9", "hlsl-3.0", "hlsl-2.0")]
    [InlineData("d3d-9", "hlsl-2.0", "hlsl-1.4")]
    public void A_shader_for_Direct3D_8_or_9_draws_on_a_device_of_this_machine(string api, string? version, string? pixelVersion)
    {
        Direct3DDevice.SkipWithoutDirect3D();
        var arguments = new List<string> { "--target", api };
        if (pixelVersion != null) arguments.AddRange(new[] { "--arch-vs", version!, "--arch-ps", pixelVersion });
        else if (version != null) arguments.AddRange(new[] { "--arch", version });
        string name = $"device-{api}-{version}-{pixelVersion}".ToLowerInvariant();
        TestEnvironment.CommandLineResult built = Stages(name, "Simple", out string output, arguments.ToArray());
        SkipWithoutCompiler(built);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));

        Direct3DDevice.Drawn drawn = DrawSimple(shader, Path.Combine(output, "device"));

        // Every call succeeded: the device took the vertex declaration, both programs, the registers and the texture.
        Assert.True(drawn.Results.All(each => each.Value == 0), drawn.Log);
        foreach (string call in new[] { "vs", "ps", "buffer", "clear", "begin", "stream", "set-vs", "set-ps", "vsconst", "psconst", "texture", "set-texture", "draw", "end", "back-buffer", "lock" })
        {
            Assert.True(drawn[call] == 0, call + "\n" + drawn.Log);
        }
        AssertSimplePixel(drawn);
    }

    /// <summary>
    /// Skips the test where the build failed because the machine has no compiler for a stage: no
    /// fxc at all ("fxc was not found"), or none that compiles a pixel shader of HLSL 1.1 to 1.4
    /// ("No compiler for ps_1_1 was found").
    /// </summary>
    private static void SkipWithoutCompiler(TestEnvironment.CommandLineResult built)
    {
        if (built.ExitCode == 0) return;
        Assert.SkipWhen(built.Error.Contains("fxc was not found", StringComparison.Ordinal) || built.Error.Contains("No compiler for", StringComparison.Ordinal), built.Error);
    }

    /// <summary>
    /// Draws the shader Simple so that every part of it shows in the pixel: the triangle lies five
    /// units to the left of the target and the matrix moves it back (the matrix registers of the
    /// vertex stage, and the 1 of the position, which is a number of the vertex program), the
    /// texture and the color of the vertices are multiplied, and the result is faded to the tint
    /// (the default values of the two constants of the pixel stage).
    /// </summary>
    private static Direct3DDevice.Drawn DrawSimple(ShaderBinary shader, string directory, int? api = null)
    {
        var constants = new Dictionary<string, float[]>
        {
            // In the order of the registers: x is the position times the first register, and so on.
            ["WorldViewProjection"] = new[] { 1f, 0f, 0f, 5f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f }
        };
        return Direct3DDevice.Draw(shader, directory, constants, positionOffset: -5f, vertexColor: new[] { 1f, 0.5f, 1f, 1f }, texel: 0xFF80FF40, api);
    }

    /// <summary>
    /// The texel (128, 255, 64) times the vertex color (1, 0.5, 1) is (128, 128, 64) of 255, and a
    /// quarter of the way to the tint (1, 0.5, 0.25) that is (160, 128, 64). A pixel shader before
    /// 2.0 computes with few bits, so a channel may be off by a little.
    /// </summary>
    private static void AssertSimplePixel(Direct3DDevice.Drawn drawn)
    {
        Assert.True(drawn.Pixel != null, drawn.Log);
        uint pixel = drawn.Pixel!.Value;
        int[] channels = { (int)((pixel >> 16) & 0xFF), (int)((pixel >> 8) & 0xFF), (int)(pixel & 0xFF) };
        int[] expected = { 160, 128, 64 };
        for (int channel = 0; channel < 3; channel++)
        {
            Assert.True(Math.Abs(channels[channel] - expected[channel]) <= 3, $"The pixel is ({channels[0]}, {channels[1]}, {channels[2]}), expected about (160, 128, 64).\n" + drawn.Log);
        }
    }

    [Fact]
    public void Direct3D_8_refuses_the_vertex_program_of_Direct3D_9()
    {
        Direct3DDevice.SkipWithoutDirect3D();
        // The reason the shader of Direct3D 8 has a vertex program of its own: the device of this
        // machine does not create the one fxc writes, which is the one of Direct3D 9.
        TestEnvironment.CommandLineResult built = Stages("device-refused", "Simple", out string output, "--target", "d3d-9", "--arch", "hlsl-1.1");
        SkipWithoutCompiler(built);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));

        Direct3DDevice.Drawn drawn = DrawSimple(shader, Path.Combine(output, "device"), api: 8);

        // D3DERR_INVALIDCALL. The pixel program is taken as it is.
        Assert.True(drawn["vs"] == 0x8876086C, drawn.Log);
        Assert.True(drawn["ps"] == 0, drawn.Log);
        Assert.Null(drawn.Pixel);
    }

    [Fact]
    public void The_program_that_calls_Direct3D_9_has_the_numbers_of_the_header_of_the_DirectX_SDK()
    {
        // The program of the device tests calls Direct3D 9 by the place of each method and writes
        // its structs field by field. d3d9.h of the DirectX SDK of June 2010 is what those numbers are of.
        string? fxc = HlslToolchain.FindLegacyFxc();
        string? header = fxc == null ? null : Path.GetFullPath(Path.Combine(Path.GetDirectoryName(fxc)!, "..", "..", "..", "Include", "d3d9.h"));
        Assert.SkipWhen(header == null || !File.Exists(header), "The DirectX SDK of June 2010 is not installed: the numbers of the program are compared with its d3d9.h.");
        string text = File.ReadAllText(header!);
        string types = File.ReadAllText(Path.Combine(Path.GetDirectoryName(header!)!, "d3d9types.h"));
        string program = File.ReadAllText(Direct3DDevice.LoaderSource);

        // D3D_SDK_VERSION as a release build has it (the other definition has a bracket in front of the number).
        Match version = Regex.Match(text, @"#define D3D_SDK_VERSION\s+(\d+)\s");
        Assert.True(version.Success);
        Assert.Contains("Direct3DCreate9(" + version.Groups[1].Value + ")", program, StringComparison.Ordinal);

        (string Field, string Interface, string Method)[] places =
        {
            ("DisplayMode", "IDirect3D9", "GetAdapterDisplayMode"), ("CreateDevice", "IDirect3D9", "CreateDevice"),
            ("BackBuffer", "IDirect3DDevice9", "GetBackBuffer"), ("CreateTexture", "IDirect3DDevice9", "CreateTexture"),
            ("CreateVertexBuffer", "IDirect3DDevice9", "CreateVertexBuffer"), ("BeginScene", "IDirect3DDevice9", "BeginScene"),
            ("EndScene", "IDirect3DDevice9", "EndScene"), ("Clear", "IDirect3DDevice9", "Clear"),
            ("SetRenderState", "IDirect3DDevice9", "SetRenderState"), ("SetTexture", "IDirect3DDevice9", "SetTexture"),
            ("DrawPrimitive", "IDirect3DDevice9", "DrawPrimitive"), ("CreateVertexShader", "IDirect3DDevice9", "CreateVertexShader"),
            ("SetVertexShader", "IDirect3DDevice9", "SetVertexShader"), ("SetVertexConstant", "IDirect3DDevice9", "SetVertexShaderConstantF"),
            ("SetStreamSource", "IDirect3DDevice9", "SetStreamSource"), ("CreatePixelShader", "IDirect3DDevice9", "CreatePixelShader"),
            ("SetPixelShader", "IDirect3DDevice9", "SetPixelShader"), ("SetPixelConstant", "IDirect3DDevice9", "SetPixelShaderConstantF"),
            ("CreateDeclaration", "IDirect3DDevice9", "CreateVertexDeclaration"), ("SetDeclaration", "IDirect3DDevice9", "SetVertexDeclaration"),
            ("TextureLock", "IDirect3DTexture9", "LockRect"), ("TextureUnlock", "IDirect3DTexture9", "UnlockRect"),
            ("SurfaceLock", "IDirect3DSurface9", "LockRect"), ("SurfaceUnlock", "IDirect3DSurface9", "UnlockRect"),
            ("BufferLock", "IDirect3DVertexBuffer9", "Lock"), ("BufferUnlock", "IDirect3DVertexBuffer9", "Unlock"),
            ("Release", "IDirect3DDevice9", "Release")
        };
        // The numbers of Direct3D 9, and the ones the two APIs share.
        string numbers = Regex.Match(program, @"Of9 = new Methods\s*\{(.*?)\};", RegexOptions.Singleline).Groups[1].Value +
            Regex.Match(program, @"private const int (BufferLock = .*?);").Groups[1].Value;
        foreach ((string field, string name, string method) in places)
        {
            Match number = Regex.Match(numbers, @"\b" + field + @" = (\d+)");
            Assert.True(number.Success, field);
            Assert.True(Array.IndexOf(MethodsOf(text, name), method) == int.Parse(number.Groups[1].Value, CultureInfo.InvariantCulture),
                $"{name}::{method} is method {Array.IndexOf(MethodsOf(text, name), method)} in d3d9.h, and the program calls {number.Groups[1].Value} for {field}.");
        }

        // D3DPRESENT_PARAMETERS, as the program fills it: fourteen fields of four bytes.
        string[] fields = Regex.Matches(Regex.Match(types, @"typedef struct _D3DPRESENT_PARAMETERS_\s*\{(.*?)\}", RegexOptions.Singleline).Groups[1].Value, @"^\s+\w+\s+(\w+);", RegexOptions.Multiline)
            .Select(field => field.Groups[1].Value).ToArray();
        Assert.Equal(
            new[]
            {
                "BackBufferWidth", "BackBufferHeight", "BackBufferFormat", "BackBufferCount", "MultiSampleType", "MultiSampleQuality", "SwapEffect",
                "hDeviceWindow", "Windowed", "EnableAutoDepthStencil", "AutoDepthStencilFormat", "Flags", "FullScreen_RefreshRateInHz", "PresentationInterval"
            },
            fields);
        Assert.Contains(": new[] { Size, Size, format, 1, 0, 0, 1, (int)window, 1, 0, 0, 1, 0, 0 };", program, StringComparison.Ordinal);

        // The values it puts there and gives CreateDevice: discard, a back buffer that can be locked, a HAL device, hardware and software vertex processing.
        foreach ((string name, string value) in new[]
        {
            ("D3DSWAPEFFECT_DISCARD", "1"), ("D3DPRESENTFLAG_LOCKABLE_BACKBUFFER", "0x00000001"), ("D3DDEVTYPE_HAL", "1"),
            ("D3DCREATE_HARDWARE_VERTEXPROCESSING", "0x00000040L"), ("D3DCREATE_SOFTWARE_VERTEXPROCESSING", "0x00000020L")
        })
        {
            Assert.True(Regex.IsMatch(text + types, @"\b" + name + @"\s+(=\s*)?" + Regex.Escape(value) + @"\b"), name);
        }
        Assert.Contains("m.CreateDevice, 0, 1, (int)window, behavior,", program, StringComparison.Ordinal);
        Assert.Contains("foreach (int behavior in new[] { 0x40, 0x20 })", program, StringComparison.Ordinal);
    }

    /// <summary>The methods of an interface in the order d3d9.h declares them, which is their place in the object.</summary>
    private static string[] MethodsOf(string header, string name)
    {
        Match declared = Regex.Match(header, @"DECLARE_INTERFACE_\(" + name + @",.*?\n\{(.*?)\n\};", RegexOptions.Singleline);
        Assert.True(declared.Success, name);
        string body = declared.Groups[1].Value;
        // What a debug build has behind the methods is no method.
        int debug = body.IndexOf("#ifdef D3D_DEBUG_INFO", StringComparison.Ordinal);
        if (debug >= 0) body = body.Substring(0, debug);
        return Regex.Matches(body, @"STDMETHOD_?\((?:[^,()]+,\s*)?(\w+)\)").Select(method => method.Groups[1].Value).ToArray();
    }

    [Fact]
    public void The_vertex_program_of_Direct3D_8_is_made_token_by_token()
    {
        // vs_1_1; a comment of two tokens; def c4 = 1, 0, 0.5, -2 (the last number has its top bit set, like an operand);
        // dcl_position v0; dcl_texcoord1 v3; mov oPos, v0; end.
        uint[] program =
        {
            0xFFFE0101,
            0x0002FFFE, 0x12345678, 0x9ABCDEF0,
            0x00000051, 0xA00F0004, 0x3F800000, 0x00000000, 0x3F000000, 0xC0000000,
            0x0000001F, 0x80000000, 0x900F0000,
            0x0000001F, 0x80010005, 0x900F0003,
            0x00000001, 0xC00F0000, 0x90E40000,
            0x0000FFFF
        };
        ShaderElement[] inputs =
        {
            new ShaderElement { Name = "Position", Semantic = "POSITION", Type = ShaderValueType.Vector(ShaderScalarType.Float, 3), Location = -1 },
            new ShaderElement { Name = "Unused", Semantic = "NORMAL", Type = ShaderValueType.Vector(ShaderScalarType.Float, 3), Location = 7 },
            new ShaderElement { Name = "UV", Semantic = "texcoord", SemanticIndex = 1, Type = ShaderValueType.Vector(ShaderScalarType.Float, 2), Location = -1 }
        };
        byte[] Bytes(uint[] tokens) => tokens.SelectMany(BitConverter.GetBytes).ToArray();

        byte[]? made = HlslDirect3D8.VertexProgram(Bytes(program), inputs, out ShaderLiteral[] literals, out string? problem);
        Assert.Null(problem);
        Assert.Equal(Bytes(new uint[] { 0xFFFE0101, 0x0002FFFE, 0x12345678, 0x9ABCDEF0, 0x00000001, 0xC00F0000, 0x90E40000, 0x0000FFFF }), made);
        // An element the program does not read has no register.
        Assert.Equal(new[] { 0, -1, 3 }, inputs.Select(input => input.Location));
        ShaderLiteral literal = Assert.Single(literals);
        Assert.Equal((4, 1f, 0f, 0.5f, -2f), (literal.Register, literal.X, literal.Y, literal.Z, literal.W));

        // What it does not know is said, and nothing is made of it.
        (uint[] Tokens, string Problem)[] refused =
        {
            (new uint[] { 0xFFFE0200, 0x0000FFFF }, "the vertex program begins with the version FFFE0200, and Direct3D 8 takes a vertex shader of version 1.1 (FFFE0101)"),
            (new uint[] { 0xFFFE0101, 0x00000019, 0xA0E40000, 0x0000FFFF }, "the vertex program has the instruction 25 at token 1, which a vertex shader of Direct3D 8 does not have"),
            (new uint[] { 0xFFFE0101, 0x0000001F, 0x80000003, 0x900F0001, 0x0000FFFF }, "the vertex program reads NORMAL0 from the register v1, and the vertex input of the shader has no such element"),
            (new uint[] { 0xFFFE0101, 0x00000001, 0xC00F0000, 0x90E40000 }, "the vertex program has no end"),
            (new uint[] { 0xFFFE0101, 0x00000051, 0xA00F0004, 0x3F800000 }, "the vertex program ends inside the instruction at token 1")
        };
        ShaderElement[] one = { new ShaderElement { Name = "Position", Semantic = "POSITION", Type = ShaderValueType.Vector(ShaderScalarType.Float, 3) } };
        foreach ((uint[] tokens, string expected) in refused)
        {
            Assert.Null(HlslDirect3D8.VertexProgram(Bytes(tokens), one, out literals, out problem));
            Assert.Equal(expected, problem);
            Assert.Empty(literals);
        }
        Assert.Null(HlslDirect3D8.VertexProgram(new byte[] { 1, 2, 3 }, one, out _, out problem));
        Assert.Equal("the vertex program has 3 bytes, which is no list of tokens", problem);
    }

    [Theory]
    // Any other graphics API takes one version for both stages: an error, never a warning.
    [InlineData("hlsl-1.1", "hlsl-1.4", null, "d3d-8.1", "cs2x: '--arch-vs hlsl-1.1' with '--arch-ps hlsl-1.4' is a vertex shader of one version of HLSL with a pixel shader of another, which Direct3D 9 alone runs (--target d3d-9): Direct3D 8.1 takes one version for both. Give one version with --arch, or --target d3d-9 with versions up to hlsl-3.0.")]
    [InlineData("hlsl-3.0", "hlsl-2.0", null, "d3d-11", "cs2x: '--arch-vs hlsl-3.0' with '--arch-ps hlsl-2.0' is a vertex shader of one version of HLSL with a pixel shader of another, which Direct3D 9 alone runs (--target d3d-9): Direct3D 11 takes one version for both. Give one version with --arch, or --target d3d-9 with versions up to hlsl-3.0.")]
    [InlineData("hlsl-3.0", "hlsl-2.0", null, "d3d-10", "cs2x: '--arch-vs hlsl-3.0' with '--arch-ps hlsl-2.0' is a vertex shader of one version of HLSL with a pixel shader of another, which Direct3D 9 alone runs (--target d3d-9): Direct3D 10 takes one version for both. Give one version with --arch, or --target d3d-9 with versions up to hlsl-3.0.")]
    [InlineData("hlsl-5.0", "hlsl-4.0", null, "d3d-11", "cs2x: '--arch-vs hlsl-5.0' with '--arch-ps hlsl-4.0' is a vertex shader of one version of HLSL with a pixel shader of another, which Direct3D 9 alone runs (--target d3d-9): Direct3D 11 takes one version for both. Give one version with --arch, or --target d3d-9 with versions up to hlsl-3.0.")]
    [InlineData("hlsl-5.0", "hlsl-4.0", null, null, "cs2x: '--arch-vs hlsl-5.0' with '--arch-ps hlsl-4.0' is a vertex shader of one version of HLSL with a pixel shader of another, which Direct3D 9 alone runs (--target d3d-9): Direct3D 10 takes one version for both. Give one version with --arch, or --target d3d-9 with versions up to hlsl-3.0.")]
    [InlineData(null, "hlsl-4.0", "hlsl-5.0", "d3d-11", "cs2x: '--arch-vs hlsl-5.0' with '--arch-ps hlsl-4.0' is a vertex shader of one version of HLSL with a pixel shader of another, which Direct3D 9 alone runs (--target d3d-9): Direct3D 11 takes one version for both. Give one version with --arch, or --target d3d-9 with versions up to hlsl-3.0.")]
    // Direct3D 9 takes its own versions alone, and a pixel shader of 3.0 with a vertex shader of 3.0 alone.
    [InlineData("hlsl-3.0", "hlsl-4.0", null, "d3d-9", "cs2x: option '--arch-ps hlsl-4.0' does not go with '--target d3d-9': Direct3D 9 takes hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a and hlsl-3.0. hlsl-4.0 is for d3d-10, d3d-10.1 and d3d-11.")]
    [InlineData("hlsl-4.0", "hlsl-3.0", null, "d3d-9", "cs2x: option '--arch-vs hlsl-4.0' does not go with '--target d3d-9': Direct3D 9 takes hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a and hlsl-3.0. hlsl-4.0 is for d3d-10, d3d-10.1 and d3d-11.")]
    [InlineData("hlsl-2.0", "hlsl-3.0", null, "d3d-9", "cs2x: '--arch-vs hlsl-2.0' with '--arch-ps hlsl-3.0' is not a pair Direct3D 9 runs: a pixel shader of HLSL 3.0 runs with a vertex shader of HLSL 3.0 alone. The other way round runs: a vertex shader of HLSL 3.0 with a pixel shader of any version before it.")]
    [InlineData("hlsl-2.a", "hlsl-3.0", null, null, "cs2x: '--arch-vs hlsl-2.a' with '--arch-ps hlsl-3.0' is not a pair Direct3D 9 runs: a pixel shader of HLSL 3.0 runs with a vertex shader of HLSL 3.0 alone. The other way round runs: a vertex shader of HLSL 3.0 with a pixel shader of any version before it.")]
    // A version that has no vertex shader of its own is not built as the vertex shader of another version.
    [InlineData("hlsl-2.b", "hlsl-2.0", null, null, "cs2x: '--arch-vs hlsl-2.b' names a version that has no vertex shader of its own: with --arch hlsl-2.b the vertex functions are compiled for vs_2_0, and HLSL 2.b is the version of the pixel functions. Direct3D 9 has vertex shaders of hlsl-1.1, hlsl-2.0, hlsl-2.a, hlsl-3.0.")]
    [InlineData("hlsl-2.b", null, "hlsl-2.a", "d3d-9", "cs2x: '--arch-vs hlsl-2.b' names a version that has no vertex shader of its own: with --arch hlsl-2.b the vertex functions are compiled for vs_2_0, and HLSL 2.b is the version of the pixel functions. Direct3D 9 has vertex shaders of hlsl-1.1, hlsl-2.0, hlsl-2.a, hlsl-3.0.")]
    [InlineData("hlsl-1.4", "hlsl-1.1", null, "d3d-9", "cs2x: '--arch-vs hlsl-1.4' names a version that has no vertex shader of its own: with --arch hlsl-1.4 the vertex functions are compiled for vs_1_1, and HLSL 1.4 is the version of the pixel functions. Direct3D 9 has vertex shaders of hlsl-1.1, hlsl-2.0, hlsl-2.a, hlsl-3.0.")]
    [InlineData("hlsl-1.2", "hlsl-2.0", null, null, "cs2x: '--arch-vs hlsl-1.2' names a version that has no vertex shader of its own: with --arch hlsl-1.2 the vertex functions are compiled for vs_1_1, and HLSL 1.2 is the version of the pixel functions. Direct3D 9 has vertex shaders of hlsl-1.1, hlsl-2.0, hlsl-2.a, hlsl-3.0.")]
    // A word that is no version of HLSL.
    [InlineData("3.0", "hlsl-2.0", null, null, "cs2x: '3.0' (--arch-vs) is no version of HLSL. The versions are: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    [InlineData("hlsl-3.0", "hlsl", null, null, "cs2x: 'hlsl' (--arch-ps) is no version of HLSL. The versions are: hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1.")]
    public void Different_versions_for_the_stages_are_an_error_with_any_other_graphics_API(string? vertex, string? pixel, string? both, string? api, string message)
    {
        var arguments = new List<string>();
        if (both != null) arguments.AddRange(new[] { "--arch", both });
        if (vertex != null) arguments.AddRange(new[] { "--arch-vs", vertex });
        if (pixel != null) arguments.AddRange(new[] { "--arch-ps", pixel });
        if (api != null) arguments.AddRange(new[] { "--target", api });
        foreach (bool sourceOnly in new[] { false, true })
        {
            TestEnvironment.CommandLineResult refused = Stages("refused", "Simple", out string output, (sourceOnly ? arguments.Concat(new[] { "--output-type", "source" }) : arguments).ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal("", refused.Output);
            Assert.Equal(message + "\n", refused.Error);
            Assert.False(Directory.Exists(output), "A rejected command line must not write anything.");
        }
    }

    [Theory]
    [InlineData("driver", "glsl")]
    [InlineData("glslc", "glsl")]
    [InlineData(null, "c")]
    [InlineData("javac", "java")]
    public void The_stage_options_are_for_HLSL_alone(string? compiler, string target)
    {
        foreach (string option in new[] { "--arch-vs", "--arch-ps" })
        {
            string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "cli-stages-not-hlsl");
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory("Simple"), "-o", output, option, "hlsl-3.0" };
            if (compiler != null) arguments.AddRange(new[] { "--compiler", compiler });
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '{option}' is not for the target '{target}': it names the version of HLSL of the vertex functions (--arch-vs) or of the pixel functions (--arch-ps) alone, for a shader of Direct3D 9 whose two stages are built for different versions (--compiler fxc or dxc).\n", refused.Error);
            Assert.False(Directory.Exists(output));
        }
    }

    [Fact]
    public void Each_stage_of_a_mixed_build_has_what_its_own_version_has()
    {
        // The symbols: the version of the build is the lower of the two, and each stage has its own.
        var options = new HlslEmitterOptions { VertexStandard = HlslTestEnvironment.Find("hlsl-3.0"), PixelStandard = HlslTestEnvironment.Find("hlsl-2.0") };
        IReadOnlyDictionary<string, bool> symbols = HlslEmitter.BuildSymbols(options);
        Assert.Equal(new[] { "CS2X_HLSL", "CS2X_HLSL_1_1_OR_GREATER", "CS2X_HLSL_1_2_OR_GREATER", "CS2X_HLSL_1_3_OR_GREATER", "CS2X_HLSL_1_4_OR_GREATER", "CS2X_HLSL_2_0", "CS2X_HLSL_2_0_OR_GREATER", "CS2X_HLSL_PS_2_0", "CS2X_HLSL_VS_3_0" },
            symbols.Where(symbol => symbol.Value).Select(symbol => symbol.Key).OrderBy(symbol => symbol, StringComparer.Ordinal));
        HlslVersion version = HlslCompiler.VersionOf(options);
        Assert.True(version.IsMixed);
        Assert.Equal(("hlsl-2.0", "hlsl-3.0", "hlsl-2.0"), (version.Standard.Name, version.VertexStandard.Name, version.PixelStandard.Name));
        Assert.Equal("d3d-9", HlslCompiler.GraphicsApiOf(options).Name);
        Assert.Null(HlslCompiler.CannotBuild(options));

        // A build with one version has the same symbol for both stages.
        symbols = HlslEmitter.BuildSymbols(new HlslEmitterOptions { Standard = HlslTestEnvironment.Find("hlsl-2.a") });
        Assert.True(symbols["CS2X_HLSL_2_A"] && symbols["CS2X_HLSL_VS_2_A"] && symbols["CS2X_HLSL_PS_2_A"]);
        Assert.False(symbols["CS2X_HLSL_VS_3_0"] || symbols["CS2X_HLSL_PS_2_0"]);

        // The project StageVersions reads a texture at a level in its vertex function, which HLSL 3.0 has, and takes a
        // derivative in its pixel function, which HLSL 2.a has: each is refused where the version of its stage lacks it.
        const string level = "'Texture2D.SampleLevel(SamplerState, Float2, float)' needs HLSL 3.0";
        const string slope = "'Shader.Ddx(Float2)' needs HLSL 2.a in a pixel function";
        (string Vertex, string Pixel, string[] Errors)[] cases =
        {
            ("hlsl-3.0", "hlsl-2.a", Array.Empty<string>()),
            ("hlsl-3.0", "hlsl-3.0", Array.Empty<string>()),
            ("hlsl-3.0", "hlsl-2.0", new[] { slope + ", and the shaders are built for HLSL 2.0 in pixel functions (--arch-ps)" }),
            ("hlsl-3.0", "hlsl-2.b", new[] { slope + ", and the shaders are built for HLSL 2.b in pixel functions (--arch-ps)" }),
            ("hlsl-2.a", "hlsl-2.a", new[] { level + ", and the shaders are built for HLSL 2.a" }),
            ("hlsl-2.0", "hlsl-2.a", new[] { level + ", and the shaders are built for HLSL 2.0 in vertex functions and 2.a in pixel functions" }),
            ("hlsl-1.1", "hlsl-2.0", new[] { level + ", and the shaders are built for HLSL 1.1 in vertex functions and 2.0 in pixel functions", slope + ", and the shaders are built for HLSL 2.0 in pixel functions (--arch-ps)" })
        };
        foreach ((string vertex, string pixel, string[] errors) in cases)
        {
            HlslCompileResult compiled = HlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory("StageVersions"), Path.Combine(HlslTestEnvironment.ArtifactsDirectory, $"stages-{vertex}-{pixel}"),
                new HlslEmitterOptions { VertexStandard = HlslTestEnvironment.Find(vertex), PixelStandard = HlslTestEnvironment.Find(pixel) });
            string[] reported = compiled.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.ToString()).OrderBy(text => text.Contains("Ddx") ? 1 : 0).ToArray();
            Assert.True(errors.Length == reported.Length, $"{vertex} {pixel}:\n" + string.Join("\n", reported));
            for (int i = 0; i < errors.Length; i++) Assert.Contains(errors[i], reported[i]);
            Assert.Equal(errors.Length == 0, compiled.Success);
        }

        // And fxc compiles the pair: the vertex function for vs_3_0, the pixel function for ps_2_a.
        HlslTestEnvironment.SkipWithoutCompiler("hlsl-3.0");
        TestEnvironment.CommandLineResult built = Stages("displaced", "StageVersions", out string output, "--arch-vs", "hlsl-3.0", "--arch-ps", "hlsl-2.a");
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        ShaderMetadata metadata = ShaderBinaryReader.Read(Path.Combine(output, "Displaced.shader")).Metadata;
        Assert.StartsWith("shader Displaced (hlsl 2.a, Direct3D 9)\nstage vertex: Vertex, vs_3_0, hlsl 3.0\nstage pixel: Pixel, ps_2_a\n", ShaderText.Describe(metadata));
    }

    // ---- The core library on the CPU -------------------------------------------------------------

    /// <summary>
    /// The core library of the shader targets (the folder CS2X.CoreLib.Shaders) is extern
    /// declarations in a CS2X build: its projects define the symbol CS2X_SHADER. Without the
    /// symbol the same files are plain C# with bodies, so that .NET can run a shader on the
    /// CPU and a debugger can step through it. Here the library and the vertex function of a
    /// test shader are compiled that way and run.
    /// </summary>
    [Fact]
    public void Without_the_symbol_the_core_library_runs_on_the_CPU()
    {
        var sources = new List<string>();
        sources.AddRange(Directory.GetFiles(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.Shaders", "CS2X"), "*.cs"));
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
