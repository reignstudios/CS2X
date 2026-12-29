using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Tools;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The Metal target (AGENTS.md, "Metal target"): the shaders of a project written in the Metal
/// Shading Language, one source for each stage, and built into one file with the library of
/// Metal of each stage.
///
/// What is written is read by Apple's compiler, for every version of the language the target
/// has, with its warnings as errors; those tests run on a machine that has the compiler (a Mac
/// with Xcode) and report as skipped elsewhere. The tests of the source and of the metadata
/// need nothing. <see cref="MetalDeviceTests"/> loads the built shaders with Metal itself.
/// </summary>
public sealed class MetalTargetTests
{
    private static string Expected(string project, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), name)));
    }

    /// <summary>Every shader project of the tests with every version it is a shader of.</summary>
    public static IEnumerable<TheoryDataRow<string, string>> EveryProjectAndVersion()
    {
        foreach (MetalVersion version in MetalVersion.All)
        {
            foreach (string project in MetalTestEnvironment.Projects(version)) yield return new TheoryDataRow<string, string>(project, version.Name);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // The compiler
    // ---------------------------------------------------------------------------------------------

    /// <summary>What the tests ask of the compiler beyond a build: every warning, each an error. A parameter a method of C# does not use is no fault of the source.</summary>
    private static readonly string[] Strict = { "-Wall", "-Wextra", "-Wno-unused-parameter", "-Werror" };

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void Apples_compiler_takes_every_shader_without_a_warning(string project, string name)
    {
        MetalVersion version = MetalTestEnvironment.Find(name);
        MetalToolchain toolchain = MetalTestEnvironment.Toolchain(version);
        MetalEmitResult emit = MetalTestEnvironment.Emit(project, name);
        Assert.NotEmpty(emit.Shaders);
        foreach (MetalShaderOutput shader in emit.Shaders)
        {
            foreach (MetalStageSource source in shader.Sources)
            {
                string compiled = source.File + ".strict.air";
                var arguments = new List<string>(toolchain.MetalPrefix) { "-std=" + version.CompilerStandard, "-mmacosx-version-min=" + version.FirstMacOS };
                arguments.AddRange(Strict);
                arguments.AddRange(new[] { "-c", source.File, "-o", compiled });
                ProcessResult result = ProcessRunner.Run(toolchain.Program, arguments, Path.GetDirectoryName(source.File), null, TimeSpan.FromMinutes(5));
                Assert.True(result.Success, $"{shader.Name}, {source.Stage}, {name}: metal says\n{result.Output}");
                Assert.Equal("", result.Output.Trim());
                Assert.True(File.Exists(compiled));

                // And the library of the stage, which is what a program loads.
                string library = source.File + ".strict.metallib";
                ProcessResult linked = toolchain.Link(compiled, library);
                Assert.True(linked.Success, $"{shader.Name}, {source.Stage}, {name}: metallib says\n{linked.Output}");
                Assert.Equal("", linked.Output.Trim());
                Assert.True(new FileInfo(library).Length > 0);
            }
        }
    }

    [Theory]
    [MemberData(nameof(EveryProjectAndVersion))]
    public void The_file_of_a_shader_holds_the_library_of_each_stage(string project, string name)
    {
        MetalVersion version = MetalTestEnvironment.Find(name);
        MetalTestEnvironment.Toolchain(version);
        MetalBuildResult built = MetalTestEnvironment.Build(project, name);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Empty(built.Diagnostics);
        MetalEmitResult emit = MetalTestEnvironment.Emit(project, name);
        Assert.Equal(emit.Shaders.Select(shader => shader.BinaryFile), built.Files);
        foreach (MetalShaderOutput output in emit.Shaders)
        {
            ShaderBinary shader = ShaderBinaryReader.Read(output.BinaryFile);
            Assert.Equal(ShaderApi.Metal, shader.Metadata.Api);
            Assert.Equal((version.Major, version.Minor), (shader.Metadata.ApiMajor, shader.Metadata.ApiMinor));
            Assert.Equal("msl", shader.Metadata.Language);
            Assert.Equal(version.Text, shader.Metadata.LanguageVersion);
            Assert.Equal(output.Sources.Count, shader.Metadata.Stages.Length);
            foreach (MetalStageSource source in output.Sources)
            {
                // A library of Metal begins with the four letters "MTLB". It is the compiled stage and not its source.
                Assert.True(shader.TryGetProgram(source.Stage, out byte[] code));
                Assert.True(code.Length > 4);
                Assert.Equal("MTLB", System.Text.Encoding.ASCII.GetString(code, 0, 4));
                Assert.True(shader.Metadata.TryGetStage(source.Stage, out ShaderStageInfo stage));
                Assert.Equal(source.Stage switch { ShaderStage.Vertex => "vertex_main", ShaderStage.Pixel => "fragment_main", ShaderStage.Domain => "domain_main", ShaderStage.Mesh => "mesh_main", ShaderStage.Amplification => "object_main", _ => "compute_main" }, stage.EntryPoint);
                Assert.Equal(version.CompilerStandard, stage.Profile);
                Assert.Equal(version.Text, stage.LanguageVersion);

                // What the build made for the stage on its way is not kept.
                Assert.False(File.Exists(source.File + ".air"));
                Assert.False(File.Exists(source.File + ".metallib"));
            }
        }
    }

    [Fact]
    public void Without_the_compiler_a_build_is_an_error_and_no_shader_has_a_file()
    {
        Assert.SkipWhen(MetalToolchain.Find() != null, "This machine has the compiler of the Metal Shading Language, so a build finds it.");
        MetalBuildResult built = MetalTestEnvironment.Build("Simple");
        Assert.False(built.Success);
        Assert.True(built.CompilerMissing);
        CompilerDiagnostic error = Assert.Single(built.Diagnostics);
        Assert.Equal(MetalCompiler.BuildErrorId, error.Id);
        Assert.Equal(MetalToolchain.Missing, error.Message);
        Assert.Contains("With --output-type source the sources are written and no compiler is run.", error.Message);
        Assert.Empty(built.Files);
        Assert.False(File.Exists(MetalTestEnvironment.Shader("Simple", "Simple").BinaryFile));
    }

    // ---------------------------------------------------------------------------------------------
    // What is written
    // ---------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("Simple", "Simple")]
    [InlineData("Textured", "Textured")]
    public void A_shader_is_written_as_expected(string project, string shader)
    {
        Assert.Equal(Expected(project, $"{shader}.msl-2.3.vert.metal"), MetalTestEnvironment.Source(project, shader, ShaderStage.Vertex));
        Assert.Equal(Expected(project, $"{shader}.msl-2.3.frag.metal"), MetalTestEnvironment.Source(project, shader, ShaderStage.Pixel));
    }

    [Theory]
    [InlineData("Simple")]
    [InlineData("Textured")]
    [InlineData("Features")]
    [InlineData("Language")]
    public void The_source_of_a_shader_is_the_same_in_every_version(string project)
    {
        // The language grew by what a shader of CS2X does not need to be written: only what a version lacks is refused.
        MetalEmitResult first = MetalTestEnvironment.Emit(project, MetalVersion.All[0].Name);
        foreach (MetalVersion version in MetalVersion.All.Skip(1))
        {
            MetalEmitResult emit = MetalTestEnvironment.Emit(project, version.Name);
            Assert.Equal(first.Shaders.Select(shader => shader.Name), emit.Shaders.Select(shader => shader.Name));
            for (int i = 0; i < emit.Shaders.Count; i++)
            {
                Assert.Equal(first.Shaders[i].Sources.Select(source => source.Text), emit.Shaders[i].Sources.Select(source => source.Text));
            }
        }
    }

    [Theory]
    [InlineData("Simple", "Simple")]
    [InlineData("Textured", "Textured")]
    [InlineData("Features", "Features")]
    public void The_metadata_says_what_the_shader_exposes(string project, string shader)
    {
        Assert.Equal(Expected(project, $"{shader}.msl-2.3.metadata.txt"), ShaderText.Describe(MetalTestEnvironment.Metadata(project, shader)));
    }

    [Fact]
    public void A_stage_is_a_file_of_its_own_with_the_function_Metal_calls()
    {
        MetalShaderOutput shader = MetalTestEnvironment.Shader("Simple", "Simple");
        Assert.Equal(new[] { "Simple.vert.metal", "Simple.frag.metal" }, shader.Sources.Select(source => Path.GetFileName(source.File)));
        Assert.Equal(new[] { ShaderStage.Vertex, ShaderStage.Pixel }, shader.Sources.Select(source => source.Stage));
        Assert.Equal("Simple.shader", Path.GetFileName(shader.BinaryFile));
        foreach (MetalStageSource source in shader.Sources)
        {
            Assert.StartsWith("#include <metal_stdlib>\n\nusing namespace metal;\n\n", source.Text);
            Assert.Equal(source.Text, TestEnvironment.NormalizeNewlines(File.ReadAllText(source.File)));
            // No version in the source: the compiler is told it.
            Assert.DoesNotContain("#version", source.Text);
            Assert.DoesNotContain("__METAL_VERSION__", source.Text);
        }
        Assert.Contains("\nvertex vertex_out vertex_main(vertex_in input [[stage_in]], constant Globals& globals [[buffer(0)]])\n", shader.Sources[0].Text);
        Assert.Contains("\nfragment fragment_out fragment_main(fragment_in input [[stage_in]], constant Globals& globals [[buffer(0)]], texture2d<float> Diffuse [[texture(0)]], sampler Linear [[sampler(0)]])\n", shader.Sources[1].Text);

        // A shader with a pixel function alone is one file.
        MetalShaderOutput flat = MetalTestEnvironment.Shader("Features", "Flat");
        Assert.Equal(new[] { "Flat.frag.metal" }, flat.Sources.Select(source => Path.GetFileName(source.File)));
    }

    [Fact]
    public void What_a_shader_reads_is_handed_to_each_function_that_reads_it()
    {
        // The Metal Shading Language has no variable outside a function that a program sets: the function of a stage
        // takes the buffers, textures and samplers, and hands each on to the functions of the shader that read it.
        string pixel = MetalTestEnvironment.Source("Textured", "Textured", ShaderStage.Pixel);
        Assert.Contains("\nstatic float4 Shade(constant Globals& globals, constant PerFrame& Frame, texture2d<float> Diffuse, sampler Linear, PixelInput input)\n", pixel);
        Assert.Contains("    output.Color = Shade(globals, Frame, Diffuse, Linear, input);\n", pixel);
        Assert.Contains("Diffuse.sample(Linear, input.UV)", pixel);
        Assert.Contains("-Frame.LightDirection", pixel);
        Assert.Contains("switch (globals.FogMode)", pixel);

        // A function that reads nothing takes nothing, and a constant that never changes is one of the source.
        Assert.Contains("\nstatic float4 Unlit_Shade(PixelInput input)\n", pixel);
        Assert.Contains("\nconstant float3 Colors_Luma = float3(0.299f, 0.587f, 0.114f);\n", pixel);
        Assert.Contains("\nstatic float Colors_Brightness(float3 color)\n", pixel);

        // A static field that is written is a variable of the function of the stage, which each function that uses it takes by reference.
        string features = MetalTestEnvironment.Source("Features", "Features", ShaderStage.Pixel);
        Assert.Contains("thread int& Maths_Calls", features);
        Assert.Matches(new Regex(@"\n    int Maths_Calls = 0;\n"), features);
    }

    [Fact]
    public void The_values_of_a_stage_are_a_struct_with_the_attributes_of_Metal()
    {
        string vertex = MetalTestEnvironment.Source("Simple", "Simple", ShaderStage.Vertex);
        Assert.Contains("struct vertex_in\n{\n    float3 Position [[attribute(0)]];\n    float2 UV [[attribute(1)]];\n    float4 Color [[attribute(2)]];\n};\n", vertex);
        Assert.Contains("struct vertex_out\n{\n    float4 Position [[position]];\n    float2 UV [[user(TEXCOORD0)]];\n    float4 Color [[user(COLOR0)]];\n};\n", vertex);

        // The struct of the program is filled from it, the function of the program is called, and what it returns is handed on.
        Assert.Contains("    SimpleVertex stage_input;\n    stage_input.Position = input.Position;\n", vertex);
        Assert.Contains("    SimplePixel stage_output = Vertex(globals, stage_input);\n    vertex_out output;\n    output.Position = stage_output.Position;\n", vertex);

        string pixel = MetalTestEnvironment.Source("Simple", "Simple", ShaderStage.Pixel);
        Assert.Contains("struct fragment_in\n{\n    float4 Position [[position]];\n    float2 UV [[user(TEXCOORD0)]];\n    float4 Color [[user(COLOR0)]];\n};\n", pixel);
        Assert.Contains("struct fragment_out\n{\n    float4 Target [[color(0)]];\n};\n", pixel);

        // The metadata has the number of each attribute and of each color.
        ShaderMetadata metadata = MetalTestEnvironment.Metadata("Simple", "Simple");
        Assert.Equal(new[] { 0, 1, 2 }, metadata.VertexInputs.Select(element => element.Location));
        Assert.All(metadata.VertexOutputs, element => Assert.Equal(-1, element.Location));
        Assert.Equal(new[] { 0 }, metadata.PixelOutputs.Select(element => element.Location));
    }

    [Fact]
    public void A_buffer_a_texture_and_a_sampler_have_an_index_and_nothing_of_Vulkan()
    {
        ShaderMetadata metadata = MetalTestEnvironment.Metadata("Features", "Features");
        Assert.Equal(ShaderApi.Metal, metadata.Api);
        Assert.Equal((2, 3), (metadata.ApiMajor, metadata.ApiMinor));
        Assert.Equal("msl", metadata.Language);
        Assert.Equal("2.3", metadata.LanguageVersion);

        // The buffer of the loose constants has the lowest index no constant buffer asked for.
        string vertex = MetalTestEnvironment.Source("Features", "Features", ShaderStage.Vertex);
        Assert.Contains("constant Globals& globals [[buffer(" + metadata.ConstantsSlot + ")]]", vertex);
        Assert.Equal(-1, metadata.ConstantsSet);
        Assert.Equal(-1, metadata.ConstantsBinding);
        Assert.NotEmpty(metadata.ConstantBuffers);
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
        {
            Assert.NotEqual(metadata.ConstantsSlot, buffer.Slot);
            Assert.Equal(-1, buffer.Set);
            Assert.Equal(-1, buffer.Binding);
        }
        ShaderConstantBuffer scene = Assert.Single(metadata.ConstantBuffers, buffer => buffer.Name == "Scene");
        Assert.Contains("& Scene [[buffer(" + scene.Slot + ")]]", vertex);

        string pixel = MetalTestEnvironment.Source("Features", "Features", ShaderStage.Pixel);
        Assert.NotEmpty(metadata.Textures);
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            Assert.Contains($" {texture.Name} [[texture({texture.Slot})]]", pixel);
            Assert.Equal(-1, texture.Set);
            Assert.Equal(-1, texture.Binding);
        }
        Assert.NotEmpty(metadata.Samplers);
        foreach (ShaderSamplerInfo sampler in metadata.Samplers)
        {
            Assert.Contains($"sampler {sampler.Name} [[sampler({sampler.Slot})]]", pixel);
            Assert.Equal(-1, sampler.Set);
            Assert.Equal(-1, sampler.Binding);
            // A sampler is apart from the textures, as in HLSL: it is one of no texture.
            Assert.Equal("", sampler.Texture);
        }
    }

    [Fact]
    public void A_matrix_is_the_matrix_of_Metal_with_the_same_rows_and_columns()
    {
        // Float3x4 is three rows of four; the Metal Shading Language names the columns first: float4x3, four columns of three.
        string vertex = MetalTestEnvironment.Source("Features", "Features", ShaderStage.Vertex);
        Assert.Contains("    float4x4 World;\n", vertex);
        Assert.Contains("    float4x3 Wide;\n", vertex);
        Assert.Contains("    float3x4 Tall;\n", vertex);
        Assert.Contains("    float2x2 Small;\n", vertex);

        // Mul is the product, with its operands in the order of the program.
        Assert.Contains("float4 world = float4(input.Position, 1.0f) * globals.World;", vertex);
        Assert.Contains("output.Position = world * Scene.ViewProjection;", vertex);

        // A cell is named by its column first, and a row is read through a function, since a matrix of the language is its columns.
        string probe = MetalTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel);
        Assert.Contains("globals.Matrix[1][0] + cs2x_row(globals.Matrix, 1).z", probe);
        Assert.Contains("static float4 cs2x_row(float4x4 m, int row)\n{\n    return float4(m[0][row], m[1][row], m[2][row], m[3][row]);\n}\n", probe);

        // In a buffer a matrix lies by its columns, each a vector of as many numbers as it has rows: a Float3x4 is four
        // columns of three numbers, which take 16 bytes each, and a Float4x3 three columns of four.
        ShaderMetadata metadata = MetalTestEnvironment.Metadata("Features", "Features");
        ShaderConstant wide = Assert.Single(metadata.Constants, constant => constant.Name == "Wide");
        Assert.Equal(64, wide.Size);
        ShaderConstant tall = Assert.Single(metadata.Constants, constant => constant.Name == "Tall");
        Assert.Equal(48, tall.Size);
    }

    [Fact]
    public void What_the_language_has_no_operator_for_is_written_out()
    {
        string probe = MetalTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel);

        // Every conversion of C# is one of the source, and every number has its type.
        Assert.Contains("float(x * y) > limit", probe);
        Assert.Contains("float found = -1.0f;", probe);
        Assert.Contains("(globals.Flags > 3u) ? 5 : 0", probe);

        // The remainder of floats is a function, the one of integers is written out with the division, and "&" and "|" of bools are bools again.
        Assert.Contains("fmod(limit, 3.0f) + fmod(limit, 2.0f)", probe);
        Assert.Contains("static int cs2x_remainder(int x, int y)\n{\n    return x - y * (x / y);\n}\n", probe);
        Assert.Contains("bool both = bool(bool((found > 0.0f) & (limit > 0.0f)) | (n > 2));", probe);

        // An "out" or "ref" parameter is a reference, and "this" of a struct method is one.
        Assert.Contains("static bool Tools_Try(float value, thread float& half_)\n", probe);
        Assert.Contains("static void Box_Grow(thread Box& self)\n", probe);

        // A name the language keeps is not one of the program: "half" is a type.
        Assert.DoesNotContain(" half;", probe);
    }

    [Fact]
    public void An_integer_of_64_bits_is_one_from_MSL_2_3_on()
    {
        string pixel = MetalTestEnvironment.Source("Long", "Long", ShaderStage.Pixel);
        Assert.Contains("constant ulong Clock_All = 18446744073709551615UL;", pixel);
        Assert.Contains("    long Ticks;\n", pixel);
        Assert.Contains("    ulong Mask;\n", pixel);
        Assert.Contains("    long Many[3];\n", pixel);
        Assert.Contains("switch (value)", pixel);
        Assert.Contains("case 5000000000L:", pixel);

        // A long starts at a multiple of 8 in a buffer.
        ShaderMetadata metadata = MetalTestEnvironment.Metadata("Long", "Long");
        foreach (ShaderConstant constant in metadata.Constants.Where(constant => constant.Type.Scalar is ShaderScalarType.Int64 or ShaderScalarType.UInt64))
        {
            Assert.Equal(0, constant.Offset % 8);
        }

        MetalCompileResult older = MetalTestEnvironment.Transpile("Long", "msl-2.2");
        Assert.False(older.Success);
        Assert.Contains(older.Diagnostics, diagnostic => diagnostic.Id == "CS2X1054" && diagnostic.Message.Contains("'long' needs MSL 2.3 (before it the integers of a shader are int and uint, of 32 bits), and the shaders are built for MSL 2.2", StringComparison.Ordinal));
    }

    [Fact]
    public void The_same_project_is_written_the_same_way_twice()
    {
        var written = new List<string>();
        foreach (string name in new[] { "Features-first", "Features-again" })
        {
            string output = Path.Combine(MetalTestEnvironment.ArtifactsDirectory, name);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            MetalCompileResult compiled = MetalCompiler.Compile(HlslTestEnvironment.ProjectDirectory("Features"), output, new MetalEmitterOptions { Version = MetalTestEnvironment.Find(MetalTestEnvironment.VersionName) });
            Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
            written.Add(output);
        }
        foreach (string file in new[] { "Features.vert.metal", "Features.frag.metal", "Flat.frag.metal" })
        {
            Assert.Equal(File.ReadAllBytes(Path.Combine(written[0], file)), File.ReadAllBytes(Path.Combine(written[1], file)));
        }
        Assert.Equal(MetalTestEnvironment.Source("Features", "Features", ShaderStage.Pixel), TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(written[1], "Features.frag.metal"))));
    }

    // ---------------------------------------------------------------------------------------------
    // The versions
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void The_versions_are_those_of_the_Metal_of_a_Mac()
    {
        Assert.Equal("msl-1.1, msl-1.2, msl-2.0, msl-2.1, msl-2.2, msl-2.3, msl-2.4, msl-3.0, msl-3.1, msl-3.2, msl-4.0, msl-4.1", MetalVersion.Names);
        Assert.Equal("msl-2.3", MetalVersion.Default.Name);
        Assert.Equal(MetalTestEnvironment.VersionName, MetalVersion.Default.Name);

        // What the compiler is told, and the first macOS with the Metal of the version.
        (string Name, string Standard, string System)[] expected =
        {
            ("msl-1.1", "macos-metal1.1", "OS X 10.11"), ("msl-1.2", "macos-metal1.2", "macOS 10.12"), ("msl-2.0", "macos-metal2.0", "macOS 10.13"),
            ("msl-2.1", "macos-metal2.1", "macOS 10.14"), ("msl-2.2", "macos-metal2.2", "macOS 10.15"), ("msl-2.3", "macos-metal2.3", "macOS 11"),
            ("msl-2.4", "macos-metal2.4", "macOS 12"), ("msl-3.0", "metal3.0", "macOS 13"), ("msl-3.1", "metal3.1", "macOS 14"),
            ("msl-3.2", "metal3.2", "macOS 15"), ("msl-4.0", "metal4.0", "macOS 26"), ("msl-4.1", "metal4.1", "macOS 27")
        };
        Assert.Equal(expected, MetalVersion.All.Select(version => (version.Name, version.CompilerStandard, version.FirstSystem)));

        // MSL 1.0 is the language of the first Metal of iOS, and no version here.
        Assert.Null(MetalVersion.Find("msl-1.0"));
        Assert.Same(MetalVersion.All[0], MetalVersion.Find("MSL-1.1"));
        Assert.Equal("MSL 2.3", MetalVersion.Default.DisplayName);
        Assert.True(MetalVersion.Default.HasLong);
        Assert.False(MetalTestEnvironment.Find("msl-2.2").HasLong);
    }

    [Fact]
    public void The_symbols_of_a_build_name_the_language_and_the_version()
    {
        IReadOnlyDictionary<string, bool> symbols = MetalEmitter.BuildSymbols(new MetalEmitterOptions { Version = MetalTestEnvironment.Find("msl-2.4") });
        Assert.True(symbols["CS2X_METAL"]);
        Assert.True(symbols["CS2X_METAL_2_4"]);
        Assert.False(symbols["CS2X_METAL_2_3"]);
        Assert.True(symbols["CS2X_METAL_1_1_OR_GREATER"]);
        Assert.True(symbols["CS2X_METAL_2_4_OR_GREATER"]);
        Assert.False(symbols["CS2X_METAL_3_0_OR_GREATER"]);
        Assert.False(symbols.ContainsKey("CS2X_GLSL"));
        Assert.False(symbols.ContainsKey("CS2X_HLSL"));

        // Without a version it is the default.
        IReadOnlyDictionary<string, bool> plain = MetalEmitter.BuildSymbols(null);
        Assert.True(plain["CS2X_METAL_2_3"]);
        Assert.False(plain["CS2X_METAL_2_4_OR_GREATER"]);
    }

    [Fact]
    public void A_symbol_chooses_what_is_compiled()
    {
        // The test shader Language has a double where the language has one, and a float in the Metal Shading Language, which has none.
        string pixel = MetalTestEnvironment.Source("Language", "Probe", ShaderStage.Pixel);
        Assert.DoesNotContain("double", pixel);
        Assert.Contains("float wide = (globals.Precise * 6.2831855f) + 0.25f;", pixel);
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

        MetalCompileResult result = MetalTestEnvironment.Transpile(project, version);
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
        MetalCompileResult result = MetalTestEnvironment.Transpile(project, version);
        Assert.True(result.Diagnostics.Any(diagnostic => diagnostic.IsError && diagnostic.Id == id && diagnostic.Message.Contains(message, StringComparison.Ordinal)),
            $"No error {id} with '{message}' among:\n{string.Join("\n", result.Diagnostics)}");
    }

    [Fact]
    public void The_version_decides_what_is_refused()
    {
        const string project = "MetalDiagnostics/Versions";
        Match version = VersionLine.Match(File.ReadLines(Path.Combine(HlslTestEnvironment.ProjectDirectory(project), "Shaders.cs")).First());
        Assert.True(version.Success);
        Assert.Equal("msl-2.0", version.Groups["name"].Value);
        AssertReportsExactly(project, version.Groups["name"].Value);

        AssertReports(project, "msl-2.0", "CS2X1054", "'long' needs MSL 2.3 (before it the integers of a shader are int and uint, of 32 bits), and the shaders are built for MSL 2.0");
        AssertReports(project, "msl-2.0", "CS2X1054", "'ulong' needs MSL 2.3 (before it the integers of a shader are int and uint, of 32 bits), and the shaders are built for MSL 2.0");
        AssertReports(project, "msl-2.0", "CS2X1054", "'Shader.ReverseBits(uint)' needs MSL 2.1, and the shaders are built for MSL 2.0");
        AssertReports(project, "msl-2.0", "CS2X1055", "Type 'double' is not supported by the CS2X Metal target: the Metal Shading Language has no double; its real numbers are float, of 32 bits");

        // MSL 2.1 has the function that reverses bits, MSL 2.3 the integers of 64 bits; no version has a double.
        MetalCompileResult middle = MetalTestEnvironment.Transpile(project, "msl-2.1");
        Assert.DoesNotContain(middle.Diagnostics, diagnostic => diagnostic.Message.Contains("ReverseBits", StringComparison.Ordinal));
        AssertReports(project, "msl-2.1", "CS2X1054", "'long' needs MSL 2.3");
        foreach (string newer in new[] { "msl-2.3", "msl-4.1" })
        {
            MetalCompileResult result = MetalTestEnvironment.Transpile(project, newer);
            Assert.Equal(new[] { "CS2X1055" }, result.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Id).Distinct());
            Assert.All(result.Diagnostics.Where(diagnostic => diagnostic.IsError), diagnostic => Assert.Contains("'double'", diagnostic.Message));
        }
    }

    /// <summary>The projects the HLSL target refuses for what a shader is, which is the same for Metal: the same lines, with the same errors.</summary>
    [Theory]
    [InlineData("Arrays")]
    [InlineData("Signatures")]
    [InlineData("Stages")]
    [InlineData("Statements")]
    public void What_no_shader_can_be_is_refused_as_the_HLSL_target_refuses_it(string name)
    {
        foreach (string version in new[] { "msl-1.1", "msl-2.3", "msl-4.1" }) AssertReportsExactly("Diagnostics/" + name, version);
    }

    /// <summary>What a compute function cannot be: the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_compute_function_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "msl-1.1", "msl-2.3", "msl-4.1" }) AssertReportsExactly("Diagnostics/Compute", version);
    }

    /// <summary>What a mesh function and an amplification function cannot be, in the versions that have them (MSL 3.0 and later): the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_mesh_and_no_amplification_function_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "msl-3.0", "msl-3.2", "msl-4.1" }) AssertReportsExactly("Diagnostics/Mesh", version);
    }

    /// <summary>What a ray query and the scene rays are traced in cannot be, in the versions that have them (MSL 2.4 and later): the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_ray_query_and_no_scene_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "msl-2.4", "msl-3.2", "msl-4.1" }) AssertReportsExactly("Diagnostics/RayQuery", version);
    }

    /// <summary>What a buffer of elements and a texture that is written cannot be: the lines the HLSL target reports, with the same errors.</summary>
    [Fact]
    public void What_no_buffer_and_no_written_texture_can_be_is_refused_as_the_HLSL_target_refuses_it()
    {
        foreach (string version in new[] { "msl-1.1", "msl-2.3", "msl-4.1" }) AssertReportsExactly("Diagnostics/Buffers", version);
    }

    /// <summary>
    /// A member that says what it is in HLSL and in GLSL alone has no name in the Metal Shading
    /// Language: a build for Metal reads [Msl], and [Native] where a member has none.
    /// </summary>
    [Fact]
    public void A_name_for_the_other_languages_alone_is_no_name()
    {
        foreach (string version in new[] { "msl-1.1", "msl-2.3", "msl-4.1" }) AssertReportsExactly("MetalDiagnostics/NativeNames", version);
        AssertReports("MetalDiagnostics/NativeNames", "msl-2.3", "CS2X1040",
            "'Names.Other(float)' is extern and has neither a [CS2X.Msl(\"...\")] nor a [CS2X.Native(\"...\")] attribute, so the CS2X Metal target has nothing to write for it: name what it is in the Metal Shading Language with [CS2X.Msl], or in every shader language with [CS2X.Native], or give it a body");
        AssertReports("MetalDiagnostics/NativeNames", "msl-2.3", "CS2X1041", "give the type a [CS2X.Msl(\"...\")] or a [CS2X.Native(\"...\")] attribute that names what it is there");
    }

    /// <summary>
    /// What a domain function of the Metal Shading Language cannot be. Metal runs it in place of a vertex function, and it reads the control points
    /// of its patch from the vertex buffers, so its rules are its own: the project is for this target alone.
    /// </summary>
    [Fact]
    public void What_no_domain_function_can_be_is_refused()
    {
        foreach (string version in new[] { "msl-1.2", "msl-2.3", "msl-4.1" }) AssertReportsExactly("MetalDiagnostics/Tessellation", version);
        AssertReports("MetalDiagnostics/Tessellation", "msl-2.3", "CS2X1056",
            "the shader has a domain function and a vertex function. Metal runs the domain function in place of a vertex function: it reads the control points of a patch from the vertex buffers itself, and a program gives it the tessellation factors");
        AssertReports("MetalDiagnostics/Tessellation", "msl-2.3", "CS2X1056",
            "the control points a domain function reads are an array, passed by value, of what Metal reads from the vertex buffers for each control point: a struct marked [VertexIn]. Metal has no hull function that would return them");
        AssertReports("MetalDiagnostics/Tessellation", "msl-2.3", "CS2X1056", "a domain function says the shape of its patch: [Domain(PatchDomain.Triangle)] or [Domain(PatchDomain.Quad)]");
    }

    [Fact]
    public void The_errors_name_Metal()
    {
        AssertReports("Diagnostics/Classes", "msl-2.3", "CS2X1050", "the CS2X Metal target has a class only as a shader");
        AssertReports("Diagnostics/Statements", "msl-2.3", "CS2X1052", "'try' is not supported by the CS2X Metal target: a shader has no exceptions");
        AssertReports("Diagnostics/Statements", "msl-2.3", "CS2X1053", "'Ping' calls itself (through Pong): the Metal Shading Language has no recursion");
        AssertReports("Diagnostics/Signatures", "msl-2.3", "CS2X1055", "Type 'float[]' is not supported by the CS2X Metal target: an array cannot be the type of a parameter");
    }

    [Fact]
    public void A_project_without_a_marked_shader_has_nothing_to_write()
    {
        MetalCompileResult result = MetalTestEnvironment.Transpile("Unmarked");
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(MetalCompiler.EmitErrorId, error.Id);
        Assert.Contains("has no shader to write: no class that derives from CS2X.Shader is marked [ShaderEmit]", error.Message);
        Assert.Null(result.Emit);
    }

    [Fact]
    public void A_texture_is_read_with_any_sampler_of_the_shader()
    {
        // A texture and a sampler are apart in the Metal Shading Language, as in HLSL.
        const string project = "Simple-two-samplers-metal";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line
            .Replace("public SamplerState Linear;", "public SamplerState Linear; public SamplerState Point;")
            .Replace("return Lerp(color, Tint, Fade);", "return Lerp(color, Diffuse.Sample(Point, input.UV), Fade);"));
        string pixel = MetalTestEnvironment.Source(project, "Simple", ShaderStage.Pixel);
        Assert.Contains("Diffuse.sample(Linear, input.UV)", pixel);
        Assert.Contains("Diffuse.sample(Point, input.UV)", pixel);
        Assert.Contains("sampler Linear [[sampler(0)]], sampler Point [[sampler(1)]]", pixel);
        Assert.Equal(new[] { 0, 1 }, MetalTestEnvironment.Metadata(project, "Simple").Samplers.Select(sampler => sampler.Slot));
    }

    [Fact]
    public void Only_a_pixel_function_discards()
    {
        // Clip and Discard are the function "discard_fragment" of the language, which is one of a pixel function.
        const string discards = "Simple-discards-metal";
        HlslTestEnvironment.ChangedProject("Simple", discards, line => line.Replace("return Lerp(color, Tint, Fade);",
            "Clip(color.W - 0.5f); Clip(color.XY); if (Fade > 2f) Discard(); float s; float c; SinCos(color.X + Fade, out s, out c); return Lerp(color, Tint, Fade * s * c);"));
        string pixel = MetalTestEnvironment.Source(discards, "Simple", ShaderStage.Pixel);
        Assert.Contains("discard_fragment();", pixel);
        Assert.Equal(3, Regex.Matches(pixel, @"discard_fragment\(\)").Count);

        // What the language has no function for is a function of the shader: an argument is computed once, and "out" is a reference.
        Assert.Contains("thread float& x2, thread float& x3)\n{\n    x2 = sin(x1);\n    x3 = cos(x1);\n}\n", pixel);
        Assert.Contains("(color.x + globals.Fade, s, c);\n", pixel);

        const string project = "Simple-clip-in-vertex-metal";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line.Replace("output.UV = input.UV;", "output.UV = input.UV; Clip(input.UV.X);"));
        MetalCompileResult result = MetalTestEnvironment.Transpile(project);
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(MetalCompiler.EmitErrorId, error.Id);
        Assert.Contains("a pixel is discarded (Discard, Clip) in what the vertex function calls. Only a pixel function can discard.", error.Message);
    }

    [Fact]
    public void A_pixel_function_reads_what_the_vertex_function_returns()
    {
        // The two structs of InterstageMixed have the same values in another order: Metal hands each over by the name the two give it.
        string vertex = MetalTestEnvironment.Source("InterstageMixed", "Mixed", ShaderStage.Vertex);
        string pixel = MetalTestEnvironment.Source("InterstageMixed", "Mixed", ShaderStage.Pixel);
        MatchCollection read = Regex.Matches(pixel, @"^    (?<type>\w+) \w+ \[\[user\((?<key>\w+)\)\]\];$", RegexOptions.Multiline);
        Assert.NotEmpty(read);
        foreach (Match value in read)
        {
            Assert.Matches(new Regex(@"\n    " + value.Groups["type"].Value + @" \w+ \[\[user\(" + value.Groups["key"].Value + @"\)\]\];\n"), vertex);
        }

        const string project = "Interstage-missing-metal";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line.Replace("public SimplePixel Vertex(SimpleVertex input)", "public SimpleOther Vertex(SimpleVertex input)").Replace("SimplePixel output;", "SimpleOther output;")
            .Replace("namespace Demo", "namespace Demo { [CS2X.VertexOutPixelIn] public struct SimpleOther { [CS2X.Position] public CS2X.Float4 Position; [CS2X.TexCoord(3)] public CS2X.Float2 UV; [CS2X.Color] public CS2X.Float4 Color; } } namespace Demo"));
        MetalCompileResult result = MetalTestEnvironment.Transpile(project);
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(MetalCompiler.EmitErrorId, error.Id);
        Assert.Contains("the pixel function reads 'UV' of 'SimplePixel' (TEXCOORD0), which the vertex function does not return: 'SimpleOther' has no field with that semantic.", error.Message);
    }

    [Fact]
    public void A_vertex_function_returns_a_position()
    {
        // Metal has no vertex function without one, and its compiler would say so of the source; CS2X says it of the program.
        const string project = "Simple-no-position-metal";
        HlslTestEnvironment.ChangedProject("Simple", project, line => line.Replace("[Position] public Float4 Position;", "[TexCoord(5)] public Float4 Position;"));
        MetalCompileResult result = MetalTestEnvironment.Transpile(project);
        Assert.False(result.Success);
        CompilerDiagnostic error = Assert.Single(result.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal(MetalCompiler.EmitErrorId, error.Id);
        Assert.Contains("the vertex function 'Vertex' returns no position: no field of 'SimplePixel' is marked [Position]. Metal has no vertex function without one.", error.Message);
    }
}
