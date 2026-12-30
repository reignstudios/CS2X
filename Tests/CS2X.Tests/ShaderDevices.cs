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
    public sealed record Drawn(IReadOnlyList<string> Calls, byte[]? Pixel, string Device, string Log)
    {
        /// <summary>What a compute function wrote, by the number the job gave each buffer and texture.</summary>
        public Dictionary<int, byte[]> Bytes { get; } = new();
    }

    /// <summary>What a test gives a compute function to run with. A test fills the buffers by the metadata of the shader, as a program does.</summary>
    public sealed class ComputeScene
    {
        /// <summary>The bytes of a constant by its name. A constant that is not named has its default value, else zero.</summary>
        public Dictionary<string, byte[]> Constants { get; } = new(StringComparer.Ordinal);

        /// <summary>The bytes a buffer of elements starts with, by its name: its elements one after the other, each as long as the stride of the metadata.</summary>
        public Dictionary<string, byte[]> Buffers { get; } = new(StringComparer.Ordinal);

        /// <summary>The texels a texture starts with, by its name, row by row: R8G8B8A8 for one the function reads, the format of the metadata for one it writes.</summary>
        public Dictionary<string, byte[]> Textures { get; } = new(StringComparer.Ordinal);

        /// <summary>The width and the height of every texture.</summary>
        public int Width { get; init; }
        public int Height { get; init; }

        /// <summary>The groups that run, in each direction.</summary>
        public int GroupsX { get; init; } = 1;
        public int GroupsY { get; init; } = 1;
        public int GroupsZ { get; init; } = 1;

        /// <summary>The scene rays are traced in, for a shader that has one: the program that calls the device builds it.</summary>
        public RayScene? Rays { get; init; }

        /// <summary>For a shader of the stages of ray tracing: which of its functions run, in place of the groups of a compute function.</summary>
        public RayTables? Tables { get; init; }

        /// <summary>For a shader of the nodes of a work graph: the records a program sends, in place of the groups of a compute function.</summary>
        public GraphRecords? Graph { get; init; }
    }

    /// <summary>
    /// What a program sends a work graph to run it: records for the nodes the graph starts at,
    /// each node by its name in the C# of the shader. The records of a node lie one after the
    /// other, each as long as the stride, and are sent in the order of the list.
    /// </summary>
    public sealed class GraphRecords
    {
        public List<(string Node, int Stride, byte[] Bytes)> Sent { get; } = new();
    }

    /// <summary>
    /// What a program says when it runs the stages of ray tracing of a shader, each function
    /// and hit group by its name in the C# of the shader: the ray generation function that
    /// runs, the miss functions and the callable functions in the order of their indexes, the
    /// hit groups of the records of the hit table, and the grid of the runs.
    /// </summary>
    public sealed class RayTables
    {
        public string RayGeneration { get; init; } = "";
        public List<string> Misses { get; } = new();
        public List<string> Hits { get; } = new();
        public List<string> Callables { get; } = new();

        /// <summary>How deep rays are traced from the functions of rays: 1 where the ray generation function alone traces.</summary>
        public int Recursion { get; init; } = 1;

        public int Width { get; init; } = 1;
        public int Height { get; init; } = 1;
        public int Depth { get; init; } = 1;
    }

    /// <summary>
    /// A scene rays are traced in, as a test describes it: bottom-level structures, counted from 0,
    /// each of one or more geometries, and the instances of them in the order of the list.
    /// </summary>
    public sealed class RayScene
    {
        /// <summary>One geometry of a structure: triangles (nine numbers each, three corners) or boxes (six numbers each: the least corner, the greatest).</summary>
        public sealed record Geometry(int Structure, bool Boxes, bool Opaque, float[] Numbers);

        /// <summary>
        /// An instance of a structure: the number the program gives it, its mask, and its matrix, three rows of four.
        /// For the stages of ray tracing it also says where its hit groups begin in the hit table.
        /// </summary>
        public sealed record Instance(int Structure, int Id, int Mask, float[] Matrix, int HitOffset = 0);

        public List<Geometry> Geometries { get; } = new();
        public List<Instance> Instances { get; } = new();
    }

    /// <summary>The lines of a job that describe a scene: "geometry" and "instance", which every program that builds one reads the same.</summary>
    public static void AppendScene(StringBuilder job, string directory, RayScene scene)
    {
        for (int index = 0; index < scene.Geometries.Count; index++)
        {
            RayScene.Geometry geometry = scene.Geometries[index];
            var bytes = new byte[geometry.Numbers.Length * 4];
            System.Buffer.BlockCopy(geometry.Numbers, 0, bytes, 0, bytes.Length);
            job.Append("geometry ").Append(Number(geometry.Structure)).Append(geometry.Boxes ? " boxes " : " triangles ").Append(geometry.Opaque ? "1 " : "0 ")
                .Append(Save(directory, "geometry-" + Number(index) + ".bin", bytes)).Append('\n');
        }
        foreach (RayScene.Instance instance in scene.Instances)
        {
            Assert.Equal(12, instance.Matrix.Length);
            job.Append("instance ").Append(Number(instance.Structure)).Append(' ').Append(Number(instance.Id)).Append(' ').Append(Number(instance.Mask));
            foreach (float cell in instance.Matrix) job.Append(' ').Append(cell.ToString("R", CultureInfo.InvariantCulture));
            if (instance.HitOffset != 0) job.Append(' ').Append(Number(instance.HitOffset));
            job.Append('\n');
        }
    }

    /// <summary>What a compute function did on a device: the calls the device answered, and what the function wrote into each buffer and texture, by its name.</summary>
    public sealed record Computed(IReadOnlyList<string> Calls, IReadOnlyDictionary<string, byte[]> Written, string Device, string Log);

    // ---------------------------------------------------------------------------------------------
    // What every API is given
    // ---------------------------------------------------------------------------------------------

    /// <summary>The corners of the one triangle that is drawn, which covers the whole target: lower left, upper left, lower right, as Direct3D and OpenGL see the target.</summary>
    public static readonly float[][] Triangle = { new[] { -1f, -1f }, new[] { -1f, 3f }, new[] { 3f, -1f } };

    /// <summary>The corners of a patch of four control points, which is the target: lower left, upper left, upper right, lower right. Its first three turn the way the triangle does.</summary>
    public static readonly float[][] Quad = { new[] { -1f, -1f }, new[] { -1f, 1f }, new[] { 1f, 1f }, new[] { 1f, -1f } };

    /// <summary>The control points of the one patch a shader that tessellates is drawn with, as its metadata says; 0 for a shader that draws triangles.</summary>
    public static int PatchControlPoints(ShaderMetadata metadata)
    {
        if (metadata.TryGetStage(ShaderStage.Hull, out ShaderStageInfo hull)) return hull.InputControlPoints;
        return metadata.TryGetStage(ShaderStage.Domain, out ShaderStageInfo domain) ? domain.InputControlPoints : 0;
    }

    /// <summary>
    /// One triangle that covers the whole target once <see cref="Scene.PositionOffset"/> is added
    /// to the x of its positions again, or, for a shader that tessellates, one patch: that
    /// triangle for three control points, and the target itself for four. Every vertex has the
    /// color of the scene and the middle of the texture in its texture coordinates.
    /// </summary>
    public static byte[] Vertices(ShaderMetadata metadata, Scene scene, out int stride, out int count)
    {
        ShaderElement[] inputs = metadata.VertexInputs;
        Assert.All(inputs, input => Assert.True(input.Type.Scalar == ShaderScalarType.Float && !input.Type.IsMatrix, "The test draws with vertex elements of floats: " + input.Name));
        stride = inputs.Max(input => input.Offset + (input.Type.ComponentCount * 4));
        int patch = PatchControlPoints(metadata);
        Assert.True(patch == 0 || patch == 3 || patch == 4, "The test draws a patch of three or of four control points, and the shader reads one of " + patch + ".");
        float[][] corners = patch == 4 ? Quad : Triangle;
        count = corners.Length;
        var vertices = new byte[stride * count];
        for (int corner = 0; corner < count; corner++)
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

    /// <summary>The bytes of a buffer of constants for a compute function, by the offsets of the metadata.</summary>
    public static byte[] Buffer(ShaderConstant[] constants, int size, ComputeScene scene)
    {
        var bytes = new byte[size];
        foreach (ShaderConstant constant in constants)
        {
            byte[]? given = scene.Constants.TryGetValue(constant.Name, out byte[]? named) ? named : constant.DefaultValue;
            if (given is { Length: > 0 }) Array.Copy(given, 0, bytes, constant.Offset, Math.Min(constant.Size, given.Length));
        }
        return bytes;
    }

    /// <summary>The format of a texture that is written, as a job names it.</summary>
    private static string FormatWord(ShaderTextureFormat format) => format switch
    {
        ShaderTextureFormat.R32Float => "r32f",
        ShaderTextureFormat.R32Int => "r32i",
        ShaderTextureFormat.R32UInt => "r32ui",
        ShaderTextureFormat.Rgba32Float => "rgba32f",
        ShaderTextureFormat.Rgba8Unorm => "rgba8",
        _ => throw new NotSupportedException("The programs that run a compute function have no texture of the format " + format + ".")
    };

    private static byte[] Given(Dictionary<string, byte[]> bytes, string name)
    {
        Assert.True(bytes.TryGetValue(name, out byte[]? given), "The test gives '" + name + "' nothing to start with.");
        return given!;
    }

    private static string StageWord(ShaderStage stage) => stage switch
    {
        ShaderStage.RayGeneration => "raygen",
        ShaderStage.Miss => "miss",
        ShaderStage.ClosestHit => "closest",
        ShaderStage.AnyHit => "any",
        ShaderStage.Intersection => "intersection",
        _ => "callable"
    };

    /// <summary>
    /// The lines of a job that say which functions of the stages of ray tracing run, as a
    /// program makes them of the metadata: the hit groups with their functions, and the tables
    /// of the test. A function is named as the API names it: by what <paramref name="called"/>
    /// makes of its stage.
    /// </summary>
    private static void AppendTables(StringBuilder job, ShaderMetadata metadata, RayTables tables, Func<ShaderStageInfo, string> called)
    {
        string Function(string name, ShaderStage stage)
        {
            ShaderStageInfo[] found = metadata.Stages.Where(each => each.Stage == stage && each.Name == name).ToArray();
            Assert.True(found.Length == 1, "The shader has " + found.Length + " functions '" + name + "' of the stage " + stage + ".");
            return called(found[0]);
        }
        string OfGroup(int stage) => stage < 0 ? "-" : called(metadata.Stages[stage]);
        foreach (ShaderHitGroup group in metadata.HitGroups)
        {
            job.Append("hitgroup ").Append(group.Name).Append(' ').Append(OfGroup(group.ClosestHit)).Append(' ').Append(OfGroup(group.AnyHit)).Append(' ').Append(OfGroup(group.Intersection)).Append('\n');
        }
        job.Append("raygen ").Append(Function(tables.RayGeneration, ShaderStage.RayGeneration)).Append('\n');
        foreach (string name in tables.Misses) job.Append("miss ").Append(Function(name, ShaderStage.Miss)).Append('\n');
        foreach (string name in tables.Hits)
        {
            Assert.Contains(metadata.HitGroups, group => group.Name == name);
            job.Append("hit ").Append(name).Append('\n');
        }
        foreach (string name in tables.Callables) job.Append("callable ").Append(Function(name, ShaderStage.Callable)).Append('\n');
        job.Append("recursion ").Append(Number(tables.Recursion)).Append('\n');
        job.Append("rays ").Append(Number(tables.Width)).Append(' ').Append(Number(tables.Height)).Append(' ').Append(Number(tables.Depth)).Append('\n');
    }

    private static Computed Named(Drawn run, List<string> names)
    {
        var written = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        for (int id = 0; id < names.Count; id++)
        {
            Assert.True(run.Bytes.TryGetValue(id, out byte[]? bytes), "The device did not say what the function wrote into '" + names[id] + "'.\n" + run.Log);
            written.Add(names[id], bytes!);
        }
        return new Computed(run.Calls, written, run.Device, run.Log);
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
        var bytes = new Dictionary<int, byte[]>();
        string device = "";
        foreach (string line in lines)
        {
            string[] words = line.Split(' ');
            if (words[0] == "pixel") pixel = words.Skip(3).Select(word => byte.Parse(word, CultureInfo.InvariantCulture)).ToArray();
            else if (words[0] == "device") device = line.Substring("device ".Length);
            else if (words[0] == "bytes" && words.Length == 3) bytes[int.Parse(words[1], CultureInfo.InvariantCulture)] = Convert.FromHexString(words[2]);
            else if (words.Length == 2 && words[0] != "layer") calls.Add(words[0]);
        }
        // The lines the device does not have to answer are not what a compute function wrote.
        log = string.Join("\n", lines.Where(line => !line.StartsWith("bytes ", StringComparison.Ordinal)));
        var drawn = new Drawn(calls, pixel, device, log);
        foreach ((int id, byte[] written) in bytes) drawn.Bytes.Add(id, written);
        return drawn;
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
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        job.Append("ps ").Append(Save(directory, "pixel.bin", pixel)).Append('\n');
        bool mesh = shader.TryGetProgram(ShaderStage.Mesh, out byte[] meshProgram);
        if (mesh)
        {
            // A shader with a mesh function is given no vertices: one group of its amplification function runs, or one of the mesh function where it has no other.
            job.Append("ms ").Append(Save(directory, "mesh.bin", meshProgram)).Append('\n');
            if (shader.TryGetProgram(ShaderStage.Amplification, out byte[] amplification)) job.Append("as ").Append(Save(directory, "amplification.bin", amplification)).Append('\n');
            job.Append("tasks 1 1 1\n");
        }
        else
        {
            Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
            job.Append("vs ").Append(Save(directory, "vertex.bin", vertex)).Append('\n');
        }
        if (shader.TryGetProgram(ShaderStage.Geometry, out byte[] geometry)) job.Append("gs ").Append(Save(directory, "geometry.bin", geometry)).Append('\n');
        if (metadata.TryGetStage(ShaderStage.Hull, out ShaderStageInfo hullStage))
        {
            // A shader that tessellates: the two programs, and the vertices are a patch of as many control points as the hull stage says.
            Assert.True(shader.TryGetProgram(ShaderStage.Hull, out byte[] hull));
            Assert.True(shader.TryGetProgram(ShaderStage.Domain, out byte[] domain));
            job.Append("hs ").Append(Save(directory, "hull.bin", hull)).Append('\n');
            job.Append("ds ").Append(Save(directory, "domain.bin", domain)).Append('\n');
            job.Append("patch ").Append(Number(hullStage.InputControlPoints)).Append('\n');
        }
        foreach (ShaderElement input in metadata.VertexInputs)
        {
            job.Append("input ").Append(input.Semantic).Append(' ').Append(Number(input.SemanticIndex)).Append(' ').Append(Number(input.Type.ComponentCount)).Append(' ').Append(Number(input.Offset)).Append('\n');
        }
        if (!mesh)
        {
            byte[] vertices = Vertices(metadata, scene, out int stride, out int count);
            job.Append("vertices ").Append(Number(stride)).Append(' ').Append(Number(count)).Append(' ').Append(Save(directory, "vertices.bin", vertices)).Append('\n');
        }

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

    /// <summary>Runs the compute function of a shader for Direct3D 11 or 12 on a device of the Direct3D it was built for.</summary>
    public static Computed Direct3DCompute(ShaderBinary shader, string directory, ComputeScene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        Assert.True(metadata.Api == ShaderApi.Direct3D && metadata.ApiMajor >= 11, "The shader is for " + metadata.Api + " " + metadata.ApiMajor + ".");
        string program = ProgramOf(Direct3DChecker, "direct3d.cpp");
        Directory.CreateDirectory(directory);
        string api = Number(metadata.ApiMajor);

        var job = new StringBuilder();
        job.Append("api ").Append(api).Append('\n');
        bool tracing = metadata.TryGetStage(ShaderStage.RayGeneration, out ShaderStageInfo rayGeneration);
        bool graph = metadata.TryGetStage(ShaderStage.Node, out ShaderStageInfo firstNode);
        if (graph)
        {
            // The nodes of a work graph are one library, which every stage names. The name of the graph is the program's own.
            Assert.All(metadata.Stages, each => Assert.Equal(firstNode.Program, each.Program));
            job.Append("library ").Append(Save(directory, "library.bin", shader.Programs[firstNode.Program].Code)).Append('\n');
            job.Append("graph ").Append(metadata.Name).Append('\n');
        }
        else if (tracing)
        {
            // The stages of ray tracing are one library, which every stage names.
            Assert.All(metadata.Stages, each => Assert.Equal(rayGeneration.Program, each.Program));
            job.Append("library ").Append(Save(directory, "library.bin", shader.Programs[rayGeneration.Program].Code)).Append('\n');
            job.Append("payload ").Append(Number(metadata.MaxPayloadSize)).Append('\n');
            job.Append("attributes ").Append(Number(metadata.MaxAttributeSize)).Append('\n');
        }
        else
        {
            Assert.True(shader.TryGetProgram(ShaderStage.Compute, out byte[] compute));
            job.Append("cs ").Append(Save(directory, "compute.bin", compute)).Append('\n');
        }
        if (metadata.ConstantsSize > 0)
        {
            Assert.True(metadata.ConstantsSlot >= 0, "The loose constants have no slot.");
            job.Append("buffer ").Append(Number(metadata.ConstantsSlot)).Append(' ').Append(Save(directory, "globals.bin", Buffer(metadata.Constants, metadata.ConstantsSize, scene))).Append('\n');
        }
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
        {
            job.Append("buffer ").Append(Number(buffer.Slot)).Append(' ').Append(Save(directory, "buffer-" + buffer.Name + ".bin", Buffer(buffer.Constants, buffer.Size, scene))).Append('\n');
        }
        foreach (ShaderSamplerInfo sampler in metadata.Samplers) job.Append("sampler ").Append(Number(sampler.Slot)).Append('\n');

        // What is read has a register of the textures, and what is written one of its own kind: the slot of the metadata is that number.
        var names = new List<string>();
        foreach (ShaderBufferInfo buffer in metadata.Buffers)
        {
            string file = Save(directory, "elements-" + buffer.Name + ".bin", Given(scene.Buffers, buffer.Name));
            if (buffer.Access == ShaderAccess.Read) job.Append("elements ").Append(Number(buffer.Slot)).Append(' ').Append(Number(buffer.Stride)).Append(' ').Append(file).Append('\n');
            else job.Append("written ").Append(Number(names.Count)).Append(' ').Append(Number(buffer.Slot)).Append(' ').Append(Number(buffer.Stride)).Append(' ').Append(file).Append('\n');
            if (buffer.Access != ShaderAccess.Read) names.Add(buffer.Name);
        }
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            string file = Save(directory, "texture-" + texture.Name + ".bin", Given(scene.Textures, texture.Name));
            string size = Number(scene.Width) + " " + Number(scene.Height);
            if (texture.Access == ShaderAccess.Read) job.Append("texture ").Append(Number(texture.Slot)).Append(' ').Append(size).Append(' ').Append(file).Append('\n');
            else job.Append("image ").Append(Number(names.Count)).Append(' ').Append(Number(texture.Slot)).Append(' ').Append(size).Append(' ').Append(FormatWord(texture.Format)).Append(' ').Append(file).Append('\n');
            if (texture.Access != ShaderAccess.Read) names.Add(texture.Name);
        }
        if (metadata.AccelerationStructures.Length > 0)
        {
            // The scene has a register of the textures too.
            Assert.True(scene.Rays != null, "The test gives the shader no scene to trace rays in.");
            AppendScene(job, directory, scene.Rays!);
            foreach (ShaderAccelerationStructureInfo traced in metadata.AccelerationStructures) job.Append("scene ").Append(Number(traced.Slot)).Append('\n');
        }
        if (graph)
        {
            // Direct3D names a node by the name its function has in the library.
            Assert.True(scene.Graph != null, "The test does not say which records the work graph is sent.");
            foreach ((string node, int stride, byte[] bytes) in scene.Graph!.Sent)
            {
                ShaderStageInfo[] found = metadata.Stages.Where(each => each.Stage == ShaderStage.Node && each.Name == node).ToArray();
                Assert.True(found.Length == 1, "The shader has " + found.Length + " nodes '" + node + "'.");
                job.Append("records ").Append(found[0].EntryPoint).Append(' ').Append(Number(stride)).Append(' ').Append(Save(directory, "records-" + node + "-" + Number(job.Length) + ".bin", bytes)).Append('\n');
            }
        }
        else if (tracing)
        {
            // Direct3D names a function of a library by the name it has there.
            Assert.True(scene.Tables != null, "The test does not say which functions of the stages of ray tracing run.");
            AppendTables(job, metadata, scene.Tables!, stage => stage.EntryPoint);
        }
        else job.Append("dispatch ").Append(Number(scene.GroupsX)).Append(' ').Append(Number(scene.GroupsY)).Append(' ').Append(Number(scene.GroupsZ)).Append('\n');
        return Named(Run(program, directory, job, "Direct3D " + api), names);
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
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        Assert.True(metadata.TryGetStage(ShaderStage.Pixel, out ShaderStageInfo pixelStage));
        job.Append("ps ").Append(pixelStage.EntryPoint).Append(' ').Append(Save(directory, "pixel.spv", pixel)).Append('\n');
        bool mesh = metadata.TryGetStage(ShaderStage.Mesh, out ShaderStageInfo meshStage);
        if (mesh)
        {
            // A shader with a mesh function is given no vertices: one group of its amplification function runs, or one of the mesh function where it has no other.
            Assert.True(shader.TryGetProgram(ShaderStage.Mesh, out byte[] meshProgram));
            job.Append("ms ").Append(meshStage.EntryPoint).Append(' ').Append(Save(directory, "mesh.spv", meshProgram)).Append('\n');
            if (metadata.TryGetStage(ShaderStage.Amplification, out ShaderStageInfo amplificationStage))
            {
                Assert.True(shader.TryGetProgram(ShaderStage.Amplification, out byte[] amplification));
                job.Append("as ").Append(amplificationStage.EntryPoint).Append(' ').Append(Save(directory, "amplification.spv", amplification)).Append('\n');
            }
            job.Append("tasks 1 1 1\n");
        }
        else
        {
            Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
            Assert.True(metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo vertexStage));
            job.Append("vs ").Append(vertexStage.EntryPoint).Append(' ').Append(Save(directory, "vertex.spv", vertex)).Append('\n');
        }
        if (metadata.TryGetStage(ShaderStage.Geometry, out ShaderStageInfo geometryStage))
        {
            Assert.True(shader.TryGetProgram(ShaderStage.Geometry, out byte[] geometry));
            job.Append("gs ").Append(geometryStage.EntryPoint).Append(' ').Append(Save(directory, "geometry.spv", geometry)).Append('\n');
        }
        if (metadata.TryGetStage(ShaderStage.Hull, out ShaderStageInfo hullStage))
        {
            Assert.True(metadata.TryGetStage(ShaderStage.Domain, out ShaderStageInfo domainStage));
            Assert.True(shader.TryGetProgram(ShaderStage.Hull, out byte[] hull));
            Assert.True(shader.TryGetProgram(ShaderStage.Domain, out byte[] domain));
            job.Append("hs ").Append(hullStage.EntryPoint).Append(' ').Append(Save(directory, "hull.spv", hull)).Append('\n');
            job.Append("ds ").Append(domainStage.EntryPoint).Append(' ').Append(Save(directory, "domain.spv", domain)).Append('\n');
            job.Append("patch ").Append(Number(hullStage.InputControlPoints)).Append('\n');
        }
        foreach (ShaderElement input in metadata.VertexInputs)
        {
            Assert.True(input.Location >= 0, "The vertex input " + input.Name + " has no location.");
            job.Append("input ").Append(Number(input.Location)).Append(' ').Append(Number(input.Type.ComponentCount)).Append(' ').Append(Number(input.Offset)).Append('\n');
        }
        if (!mesh)
        {
            byte[] vertices = Vertices(metadata, scene, out int stride, out int count);
            job.Append("vertices ").Append(Number(stride)).Append(' ').Append(Number(count)).Append(' ').Append(Save(directory, "vertices.bin", vertices)).Append('\n');
        }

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

    /// <summary>Runs the compute function of a shader for Vulkan on a device of the Vulkan it was built for, or a later one.</summary>
    public static Computed VulkanCompute(ShaderBinary shader, string directory, ComputeScene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        Assert.True(metadata.Api == ShaderApi.Vulkan, "The shader is for " + metadata.Api + ".");
        string program = ProgramOf(VulkanChecker, "vulkan.cpp");
        Directory.CreateDirectory(directory);

        var job = new StringBuilder();
        job.Append("api ").Append(Number(metadata.ApiMajor)).Append(' ').Append(Number(metadata.ApiMinor)).Append('\n');
        bool tracing = metadata.TryGetStage(ShaderStage.RayGeneration, out _);
        if (tracing)
        {
            // Each function of a stage with its program and entry point: the programs of GLSL are one for each, and dxc writes one for all.
            var files = new Dictionary<int, string>();
            foreach (ShaderStageInfo each in metadata.Stages)
            {
                if (!files.TryGetValue(each.Program, out string? file)) files.Add(each.Program, file = Save(directory, "program-" + Number(each.Program) + ".spv", shader.Programs[each.Program].Code));
                job.Append("stage ").Append(StageWord(each.Stage)).Append(' ').Append(each.Name).Append(' ').Append(each.EntryPoint).Append(' ').Append(file).Append('\n');
            }
            // dxc names ray queries in every program of ray tracing that names a scene, so the device has to have them.
            if (metadata.Language == "hlsl") job.Append("queries\n");
        }
        else
        {
            Assert.True(shader.TryGetProgram(ShaderStage.Compute, out byte[] compute));
            Assert.True(metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo stage));
            job.Append("cs ").Append(stage.EntryPoint).Append(' ').Append(Save(directory, "compute.spv", compute)).Append('\n');
        }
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
        foreach (ShaderSamplerInfo sampler in metadata.Samplers) job.Append("sampler ").Append(Number(sampler.Set)).Append(' ').Append(Number(sampler.Binding)).Append('\n');

        var names = new List<string>();
        foreach (ShaderBufferInfo buffer in metadata.Buffers)
        {
            string file = Save(directory, "elements-" + buffer.Name + ".bin", Given(scene.Buffers, buffer.Name));
            string place = Number(buffer.Set) + " " + Number(buffer.Binding);
            if (buffer.Access == ShaderAccess.Read) job.Append("elements ").Append(place).Append(' ').Append(file).Append('\n');
            else job.Append("written ").Append(Number(names.Count)).Append(' ').Append(place).Append(' ').Append(file).Append('\n');
            if (buffer.Access != ShaderAccess.Read) names.Add(buffer.Name);
        }
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            string file = Save(directory, "texture-" + texture.Name + ".bin", Given(scene.Textures, texture.Name));
            string place = Number(texture.Set) + " " + Number(texture.Binding) + " " + Number(scene.Width) + " " + Number(scene.Height);
            if (texture.Access == ShaderAccess.Read) job.Append("texture ").Append(place).Append(' ').Append(file).Append('\n');
            else job.Append("image ").Append(Number(names.Count)).Append(' ').Append(place).Append(' ').Append(FormatWord(texture.Format)).Append(' ').Append(file).Append('\n');
            if (texture.Access != ShaderAccess.Read) names.Add(texture.Name);
        }
        if (metadata.AccelerationStructures.Length > 0)
        {
            Assert.True(scene.Rays != null, "The test gives the shader no scene to trace rays in.");
            AppendScene(job, directory, scene.Rays!);
            foreach (ShaderAccelerationStructureInfo traced in metadata.AccelerationStructures) job.Append("scene ").Append(Number(traced.Set)).Append(' ').Append(Number(traced.Binding)).Append('\n');
        }
        if (tracing)
        {
            // The program names a function by the name the "stage" line gave it, which is its name in the C# of the shader.
            Assert.True(scene.Tables != null, "The test does not say which functions of the stages of ray tracing run.");
            AppendTables(job, metadata, scene.Tables!, stage => stage.Name);
        }
        else job.Append("dispatch ").Append(Number(scene.GroupsX)).Append(' ').Append(Number(scene.GroupsY)).Append(' ').Append(Number(scene.GroupsZ)).Append('\n');

        Drawn run = Run(program, directory, job, "Vulkan " + Number(metadata.ApiMajor) + "." + Number(metadata.ApiMinor));
        // The validation layer of the SDK, where the machine has it, has nothing to say about a shader whose interface is what the metadata says.
        Assert.True(!("\n" + run.Log).Contains("\nvalidation ", StringComparison.Ordinal), "The validation layer of Vulkan remarks on the run:\n" + run.Log);
        return Named(run, names);
    }

    // ---------------------------------------------------------------------------------------------
    // OpenGL and OpenGL ES
    // ---------------------------------------------------------------------------------------------

    /// <summary>Runs the compute function of a shader for OpenGL or OpenGL ES in a context of the version it was built for.</summary>
    public static Computed OpenGLCompute(ShaderBinary shader, ComputeScene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        bool es = metadata.Api == ShaderApi.OpenGLES;
        Assert.True(es || metadata.Api == ShaderApi.OpenGL, "The shader is for " + metadata.Api + ".");
        Assert.True(shader.TryGetProgram(ShaderStage.Compute, out byte[] compute));

        // For OpenGL the program of a stage is its source, which the driver compiles.
        var request = new GlComputeRequest { Source = Encoding.UTF8.GetString(compute), GroupsX = scene.GroupsX, GroupsY = scene.GroupsY, GroupsZ = scene.GroupsZ };
        if (metadata.ConstantsSize > 0)
        {
            Assert.True(metadata.ConstantsSlot >= 0, "The loose constants have no slot.");
            request.Blocks.Add((metadata.ConstantsSlot, Buffer(metadata.Constants, metadata.ConstantsSize, scene)));
        }
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers) request.Blocks.Add((buffer.Slot, Buffer(buffer.Constants, buffer.Size, scene)));
        foreach (ShaderBufferInfo buffer in metadata.Buffers) request.Buffers.Add((buffer.Name, buffer.Slot, Given(scene.Buffers, buffer.Name), buffer.Access != ShaderAccess.Read));
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            byte[] texels = Given(scene.Textures, texture.Name);
            if (texture.Access == ShaderAccess.Read) request.Textures.Add((texture.Slot, scene.Width, scene.Height, texels));
            else request.Images.Add((texture.Name, texture.Slot, scene.Width, scene.Height, texture.Format, texture.Access == ShaderAccess.ReadWrite, texels));
        }

        string api = (es ? "OpenGL ES " : "OpenGL ") + Number(metadata.ApiMajor) + "." + Number(metadata.ApiMinor);
        string device = "";
        GlComputeResult? result = GlDriver.Run(es, metadata.ApiMajor, metadata.ApiMinor, driver =>
        {
            device = driver.Renderer + ", " + driver.Version;
            return driver.Compute(request);
        }, out string? unavailable);
        if (result == null) Assert.Skip(Direct3DDevice.NotDrawnMark + ": this machine gives no context of " + api + " (" + unavailable + ").");
        if (result!.Unavailable != null) Assert.Skip(Direct3DDevice.NotDrawnMark + ": " + result.Unavailable + ".");
        Assert.True(result.Error == null, "Running a compute function with " + api + " (" + device + ") failed: " + result.Error);
        return new Computed(new[] { "dispatch" }, result.Written, device, "");
    }

    /// <summary>Draws with a shader for OpenGL or OpenGL ES in a context of the version it was built for.</summary>
    public static Drawn OpenGL(ShaderBinary shader, Scene scene)
    {
        ShaderMetadata metadata = shader.Metadata;
        bool es = metadata.Api == ShaderApi.OpenGLES;
        Assert.True(es || metadata.Api == ShaderApi.OpenGL, "The shader is for " + metadata.Api + ".");
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));

        byte[] vertices = Vertices(metadata, scene, out int stride, out int count);
        var request = new GlDrawRequest
        {
            // For OpenGL the program of a stage is its source, which the driver compiles.
            Vertex = Encoding.UTF8.GetString(vertex),
            Fragment = Encoding.UTF8.GetString(pixel),
            Geometry = shader.TryGetProgram(ShaderStage.Geometry, out byte[] geometry) ? Encoding.UTF8.GetString(geometry) : null,
            Hull = shader.TryGetProgram(ShaderStage.Hull, out byte[] hull) ? Encoding.UTF8.GetString(hull) : null,
            Domain = shader.TryGetProgram(ShaderStage.Domain, out byte[] domain) ? Encoding.UTF8.GetString(domain) : null,
            PatchControlPoints = PatchControlPoints(metadata),
            Stride = stride,
            Vertices = vertices,
            Count = count,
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
