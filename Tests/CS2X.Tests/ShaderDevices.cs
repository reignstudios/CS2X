using System.Globalization;
using System.Text;
using CS2X.Core.Tools;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.GLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Draws with a built shader on a real device of this machine, the way a program that loads the
/// file does: the vertex stream, the buffers, the slots, sets and bindings and the names all come
/// from the metadata of the file, and the programs are handed to the graphics API as the file has
/// them.
///
///   Direct3D 10, 10.1, 11 and 12 and Vulkan are called by programs of their own in C++
///   (Tests/Tools/DeviceCheck), which are compiled here with the Visual C++ of the machine: with
///   the headers of the Windows SDK and of the Vulkan SDK every struct is the one of the API.
///   OpenGL and OpenGL ES are called from here, in a context of the version the shader was built
///   for (<see cref="GlDriver"/>).
///   Direct3D 8 and 9 have <see cref="Direct3DDevice"/>, and Metal the tests of its own target.
///
/// A test is skipped, with the reason, on a machine that cannot draw: one that is no Windows (the
/// programs and the context are made for Windows so far), one without Visual C++ or without the
/// Vulkan SDK, and one whose graphics hardware has no device of the API. The reason of a skip
/// begins with <see cref="Direct3DDevice.NotDrawnMark"/>.
/// </summary>
internal static class ShaderDevices
{
    /// <summary>The width and the height of the target, in pixels.</summary>
    public const int Size = 64;

    /// <summary>What a test gives a shader to draw with.</summary>
    public sealed class Scene
    {
        /// <summary>The numbers of a constant by its name; a matrix by its rows. A constant that is not named has its default value, else zero.</summary>
        public Dictionary<string, float[]> Constants { get; } = new(StringComparer.Ordinal);

        /// <summary>What is taken from the x of every position: the shader has to add it again for the triangle to cover the target.</summary>
        public float PositionOffset { get; init; }

        /// <summary>The COLOR element of every vertex.</summary>
        public float[] VertexColor { get; init; } = { 1f, 1f, 1f, 1f };

        /// <summary>The one color of every texture: red, green, blue, alpha.</summary>
        public byte[] Texel { get; init; } = { 255, 255, 255, 255 };
    }

    /// <summary>What the device did: the calls it answered, in order, and the pixel in the middle of what was drawn (red, green, blue, alpha).</summary>
    public sealed record Drawn(IReadOnlyList<string> Calls, byte[]? Pixel, string Device, string Log);

    // ---------------------------------------------------------------------------------------------
    // What every API is given
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// One triangle that covers the whole target once <see cref="Scene.PositionOffset"/> is added
    /// to the x of its positions again. Every vertex has the color of the scene and the middle of
    /// the texture in its texture coordinates.
    /// </summary>
    public static byte[] Vertices(ShaderMetadata metadata, Scene scene, out int stride)
    {
        ShaderElement[] inputs = metadata.VertexInputs;
        Assert.All(inputs, input => Assert.True(input.Type.Scalar == ShaderScalarType.Float && !input.Type.IsMatrix, "The test draws with vertex elements of floats: " + input.Name));
        stride = inputs.Max(input => input.Offset + (input.Type.ComponentCount * 4));
        var vertices = new byte[stride * 3];
        float[][] corners = { new[] { -1f, -1f }, new[] { -1f, 3f }, new[] { 3f, -1f } };
        for (int corner = 0; corner < 3; corner++)
        {
            foreach (ShaderElement input in inputs)
            {
                float[] value = input.Semantic.ToUpperInvariant() switch
                {
                    "POSITION" => new[] { corners[corner][0] - scene.PositionOffset, corners[corner][1], 0.5f, 1f },
                    "COLOR" => scene.VertexColor,
                    _ => new[] { 0.5f, 0.5f, 0f, 1f }
                };
                for (int component = 0; component < input.Type.ComponentCount; component++)
                {
                    BitConverter.GetBytes(value[component]).CopyTo(vertices, (corner * stride) + input.Offset + (component * 4));
                }
            }
        }
        return vertices;
    }

    /// <summary>The bytes of a buffer of constants, by the offsets of the metadata.</summary>
    public static byte[] Buffer(ShaderConstant[] constants, int size, Scene scene)
    {
        var bytes = new byte[size];
        foreach (ShaderConstant constant in constants)
        {
            if (scene.Constants.TryGetValue(constant.Name, out float[]? given)) System.Buffer.BlockCopy(given, 0, bytes, constant.Offset, Math.Min(constant.Size, given.Length * 4));
            else if (constant.DefaultValue is { Length: > 0 }) Array.Copy(constant.DefaultValue, 0, bytes, constant.Offset, Math.Min(constant.Size, constant.DefaultValue.Length));
        }
        return bytes;
    }

    private static byte[] Texels(Scene scene)
    {
        var texels = new byte[2 * 2 * 4];
        for (int index = 0; index < 4; index++) scene.Texel.CopyTo(texels, index * 4);
        return texels;
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    // ---------------------------------------------------------------------------------------------
    // The programs that call Direct3D and Vulkan
    // ---------------------------------------------------------------------------------------------

    private sealed record Checker(string? Program, string? Missing, string? Problem);

    private static readonly Lazy<Checker> Direct3DChecker = new(() => Compile("direct3d", null));

    private static readonly Lazy<Checker> VulkanChecker = new(() =>
    {
        if (!OperatingSystem.IsWindows()) return Compile("vulkan", null);

        // The SDK is the folder above the one glslc is in.
        string? glslc = GlslToolchain.FindGlslc();
        string? sdk = glslc == null ? null : Path.GetDirectoryName(Path.GetDirectoryName(glslc));
        if (sdk == null || !File.Exists(Path.Combine(sdk, "Include", "vulkan", "vulkan.h")) || !File.Exists(Path.Combine(sdk, "Lib", "vulkan-1.lib")))
        {
            return new Checker(null, "the program that calls Vulkan is compiled with the headers and the library of the Vulkan SDK, which this machine does not have", null);
        }
        return Compile("vulkan", sdk);
    });

    /// <summary>Compiles a program of Tests/Tools/DeviceCheck with the Visual C++ of this machine, once in a test run.</summary>
    private static Checker Compile(string name, string? vulkanSdk)
    {
        if (!OperatingSystem.IsWindows()) return new Checker(null, "the program that draws is made for Windows so far, and this machine is none", null);
        CToolchain? msvc = CToolchainLocator.Find("msvc");
        if (msvc == null) return new Checker(null, "the program that draws is compiled with Visual C++, which this machine does not have", null);

        string source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Tools", "DeviceCheck", name + ".cpp");
        string folder = Path.Combine(TestEnvironment.ArtifactsDirectory, "devicecheck", name);
        Directory.CreateDirectory(folder);
        string program = Path.Combine(folder, name + ".exe");
        var arguments = new List<string> { "/nologo", "/EHsc", "/W4", "/WX", "/O1", "/std:c++17", source, "/Fo" + Path.Combine(folder, name + ".obj"), "/Fe" + program };
        if (vulkanSdk != null) arguments.Add("/I" + Path.Combine(vulkanSdk, "Include"));
        if (vulkanSdk != null) arguments.AddRange(new[] { "/link", Path.Combine(vulkanSdk, "Lib", "vulkan-1.lib") });
        ProcessResult built = ProcessRunner.Run(msvc.CompilerPath, arguments, folder, msvc.Environment, TimeSpan.FromMinutes(5));
        return built.Success && File.Exists(program) ? new Checker(program, null, null) : new Checker(null, null, built.Output);
    }

    private static string ProgramOf(Lazy<Checker> checker, string source)
    {
        Checker compiled = checker.Value;
        Assert.SkipWhen(compiled.Missing != null, Direct3DDevice.NotDrawnMark + ": " + compiled.Missing + ".");
        Assert.True(compiled.Program != null, "The program the tests draw with (Tests/Tools/DeviceCheck/" + source + ") was not compiled:\n" + compiled.Problem);
        return compiled.Program!;
    }

    /// <summary>Runs a program with a job and reads what it printed. The test is skipped where the machine gave no device.</summary>
    private static Drawn Run(string program, string directory, StringBuilder job, string api)
    {
        string jobFile = Path.Combine(directory, "job.txt");
        File.WriteAllText(jobFile, job.ToString());
        ProcessResult run = ProcessRunner.Run(program, new[] { jobFile }, directory, null, TimeSpan.FromMinutes(2));
        string log = run.Output.Replace("\r\n", "\n");
        string[] lines = log.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        string? none = lines.FirstOrDefault(line => line.StartsWith("device none: ", StringComparison.Ordinal));
        if (none != null) Assert.Skip(Direct3DDevice.NotDrawnMark + ": this machine gives no device of " + api + " (" + none.Substring("device none: ".Length) + ").");
        Assert.True(run.Success && lines.Contains("done"), "The program that calls " + api + " did not finish:\n" + log);

        byte[]? pixel = null;
        var calls = new List<string>();
        string device = "";
        foreach (string line in lines)
        {
            string[] words = line.Split(' ');
            if (words[0] == "pixel") pixel = words.Skip(3).Select(word => byte.Parse(word, CultureInfo.InvariantCulture)).ToArray();
            else if (words[0] == "device") device = line.Substring("device ".Length);
            else if (words.Length == 2 && words[0] != "layer") calls.Add(words[0]);
        }
        return new Drawn(calls, pixel, device, log);
    }

    private static string Save(string directory, string name, byte[] bytes)
    {
        string file = Path.Combine(directory, name);
        File.WriteAllBytes(file, bytes);
        return file;
    }

    // ---------------------------------------------------------------------------------------------
    // Direct3D 10, 10.1, 11 and 12
    // ---------------------------------------------------------------------------------------------

    /// <summary>Draws with a shader for Direct3D 10 or later on a device of the Direct3D it was built for.</summary>
    public static Drawn Direct3D(ShaderBinary shader, string directory, Scene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        Assert.True(metadata.Api == ShaderApi.Direct3D && metadata.ApiMajor >= 10, "The shader is for " + metadata.Api + " " + metadata.ApiMajor + ".");
        string program = ProgramOf(Direct3DChecker, "direct3d.cpp");
        Directory.CreateDirectory(directory);
        string api = Number(metadata.ApiMajor) + (metadata.ApiMinor > 0 ? "." + Number(metadata.ApiMinor) : "");

        var job = new StringBuilder();
        job.Append("api ").Append(api).Append('\n');
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        job.Append("vs ").Append(Save(directory, "vertex.bin", vertex)).Append('\n');
        job.Append("ps ").Append(Save(directory, "pixel.bin", pixel)).Append('\n');
        foreach (ShaderElement input in metadata.VertexInputs)
        {
            job.Append("input ").Append(input.Semantic).Append(' ').Append(Number(input.SemanticIndex)).Append(' ').Append(Number(input.Type.ComponentCount)).Append(' ').Append(Number(input.Offset)).Append('\n');
        }
        byte[] vertices = Vertices(metadata, scene, out int stride);
        job.Append("vertices ").Append(Number(stride)).Append(" 3 ").Append(Save(directory, "vertices.bin", vertices)).Append('\n');

        // The loose constants are a buffer of their own ("$Globals"), and every constant buffer is one at its slot.
        if (metadata.ConstantsSize > 0)
        {
            Assert.True(metadata.ConstantsSlot >= 0, "The loose constants have no slot.");
            job.Append("buffer ").Append(Number(metadata.ConstantsSlot)).Append(' ').Append(Save(directory, "globals.bin", Buffer(metadata.Constants, metadata.ConstantsSize, scene))).Append('\n');
        }
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
        {
            job.Append("buffer ").Append(Number(buffer.Slot)).Append(' ').Append(Save(directory, "buffer-" + buffer.Name + ".bin", Buffer(buffer.Constants, buffer.Size, scene))).Append('\n');
        }
        string texels = Save(directory, "texture.bin", Texels(scene));
        foreach (ShaderTextureInfo texture in metadata.Textures) job.Append("texture ").Append(Number(texture.Slot)).Append(" 2 2 ").Append(texels).Append('\n');
        foreach (ShaderSamplerInfo sampler in metadata.Samplers) job.Append("sampler ").Append(Number(sampler.Slot)).Append('\n');
        job.Append("pixel ").Append(Number(Size / 2)).Append(' ').Append(Number(Size / 2)).Append('\n');
        return Run(program, directory, job, "Direct3D " + api);
    }

    // ---------------------------------------------------------------------------------------------
    // Vulkan
    // ---------------------------------------------------------------------------------------------

    /// <summary>Draws with a shader for Vulkan on a device of the Vulkan it was built for, or a later one.</summary>
    public static Drawn Vulkan(ShaderBinary shader, string directory, Scene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        Assert.True(metadata.Api == ShaderApi.Vulkan, "The shader is for " + metadata.Api + ".");
        string program = ProgramOf(VulkanChecker, "vulkan.cpp");
        Directory.CreateDirectory(directory);

        var job = new StringBuilder();
        job.Append("api ").Append(Number(metadata.ApiMajor)).Append(' ').Append(Number(metadata.ApiMinor)).Append('\n');
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        Assert.True(metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo vertexStage));
        Assert.True(metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixelStage));
        job.Append("vs ").Append(vertexStage.EntryPoint).Append(' ').Append(Save(directory, "vertex.spv", vertex)).Append('\n');
        job.Append("ps ").Append(pixelStage.EntryPoint).Append(' ').Append(Save(directory, "pixel.spv", pixel)).Append('\n');
        foreach (ShaderElement input in metadata.VertexInputs)
        {
            Assert.True(input.Location >= 0, "The vertex input " + input.Name + " has no location.");
            job.Append("input ").Append(Number(input.Location)).Append(' ').Append(Number(input.Type.ComponentCount)).Append(' ').Append(Number(input.Offset)).Append('\n');
        }
        byte[] vertices = Vertices(metadata, scene, out int stride);
        job.Append("vertices ").Append(Number(stride)).Append(" 3 ").Append(Save(directory, "vertices.bin", vertices)).Append('\n');

        if (metadata.ConstantsSize > 0)
        {
            Assert.True(metadata.ConstantsSet >= 0 && metadata.ConstantsBinding >= 0, "The loose constants have no set and binding.");
            job.Append("buffer ").Append(Number(metadata.ConstantsSet)).Append(' ').Append(Number(metadata.ConstantsBinding)).Append(' ')
                .Append(Save(directory, "globals.bin", Buffer(metadata.Constants, metadata.ConstantsSize, scene))).Append('\n');
        }
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
        {
            job.Append("buffer ").Append(Number(buffer.Set)).Append(' ').Append(Number(buffer.Binding)).Append(' ')
                .Append(Save(directory, "buffer-" + buffer.Name + ".bin", Buffer(buffer.Constants, buffer.Size, scene))).Append('\n');
        }
        string texels = Save(directory, "texture.bin", Texels(scene));
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            job.Append("texture ").Append(Number(texture.Set)).Append(' ').Append(Number(texture.Binding)).Append(" 2 2 ").Append(texels).Append('\n');
        }
        foreach (ShaderSamplerInfo sampler in metadata.Samplers) job.Append("sampler ").Append(Number(sampler.Set)).Append(' ').Append(Number(sampler.Binding)).Append('\n');
        job.Append("pixel ").Append(Number(Size / 2)).Append(' ').Append(Number(Size / 2)).Append('\n');

        Drawn drawn = Run(program, directory, job, "Vulkan " + Number(metadata.ApiMajor) + "." + Number(metadata.ApiMinor));
        // The validation layer of the SDK, where the machine has it, has nothing to say about a shader whose interface is what the metadata says.
        Assert.True(!drawn.Log.Contains("\nvalidation ", StringComparison.Ordinal), "The validation layer of Vulkan remarks on the draw:\n" + drawn.Log);
        return drawn;
    }

    // ---------------------------------------------------------------------------------------------
    // OpenGL and OpenGL ES
    // ---------------------------------------------------------------------------------------------

    /// <summary>Draws with a shader for OpenGL or OpenGL ES in a context of the version it was built for.</summary>
    public static Drawn OpenGL(ShaderBinary shader, Scene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        bool es = metadata.Api == ShaderApi.OpenGLES;
        Assert.True(es || metadata.Api == ShaderApi.OpenGL, "The shader is for " + metadata.Api + ".");
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));

        byte[] vertices = Vertices(metadata, scene, out int stride);
        var request = new GlDrawRequest
        {
            // For OpenGL the program of a stage is its source, which the driver compiles.
            Vertex = Encoding.UTF8.GetString(vertex),
            Fragment = Encoding.UTF8.GetString(pixel),
            Stride = stride,
            Vertices = vertices,
            Count = 3,
            Size = Size,
            PixelX = Size / 2,
            PixelY = Size / 2
        };
        foreach (ShaderElement input in metadata.VertexInputs)
        {
            Assert.True(input.Location >= 0, "The vertex input " + input.Name + " has no location.");
            request.Inputs.Add(("in_" + input.Name, input.Location, input.Type.ComponentCount, input.Offset));
        }
        foreach (ShaderElement output in metadata.PixelOutputs.Where(output => output.Location >= 0)) request.Outputs.Add(("out_" + output.Name, output.Location));

        // With a slot the loose constants are the uniform block "Globals"; without one each is a uniform of its own name.
        if (metadata.ConstantsSize > 0 && metadata.ConstantsSlot >= 0)
        {
            request.Blocks.Add(("Globals", metadata.ConstantsSlot, Buffer(metadata.Constants, metadata.ConstantsSize, scene)));
        }
        else
        {
            AddUniforms(request, "", metadata.Constants, scene);
        }
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
        {
            if (buffer.Slot >= 0) request.Blocks.Add((buffer.Name, buffer.Slot, Buffer(buffer.Constants, buffer.Size, scene)));
            else AddUniforms(request, buffer.Name + ".", buffer.Constants, scene);
        }
        foreach (ShaderTextureInfo texture in metadata.Textures) request.Textures.Add((texture.Name, texture.Slot, 2, 2, Texels(scene)));

        string api = (es ? "OpenGL ES " : "OpenGL ") + Number(metadata.ApiMajor) + "." + Number(metadata.ApiMinor);
        string device = "";
        GlDrawResult? result = GlDriver.Run(es, metadata.ApiMajor, metadata.ApiMinor, driver =>
        {
            device = driver.Renderer + ", " + driver.Version;
            return driver.Draw(request);
        }, out string? unavailable);
        if (result == null) Assert.Skip(Direct3DDevice.NotDrawnMark + ": this machine gives no context of " + api + " (" + unavailable + ").");
        if (result!.Unavailable != null) Assert.Skip(Direct3DDevice.NotDrawnMark + ": " + result.Unavailable + ".");
        Assert.True(result.Error == null, "Drawing with " + api + " (" + device + ") failed: " + result.Error);
        return new Drawn(new[] { "draw" }, result.Pixel, device, "");
    }

    /// <summary>The constants a program sets one by one, each with the bytes a buffer would hold for it.</summary>
    private static void AddUniforms(GlDrawRequest request, string prefix, ShaderConstant[] constants, Scene scene)
    {
        foreach (ShaderConstant constant in constants)
        {
            Assert.True(constant.Type.Scalar == ShaderScalarType.Float && constant.ArrayLength <= 1, "The test sets uniforms of floats that are no arrays: " + constant.Name);
            byte[] bytes = Buffer(new[] { constant with { Offset = 0 } }, constant.Size, scene);
            var values = new float[constant.Type.ComponentCount];
            System.Buffer.BlockCopy(bytes, 0, values, 0, Math.Min(bytes.Length, values.Length * 4));
            request.Uniforms.Add((prefix + constant.Name, constant.Type.Rows, constant.Type.Columns, values));
        }
    }
}
