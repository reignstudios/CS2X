using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CS2X.Core.Tools;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The shaders of the Metal target on a Metal device: a Mac. Each test builds shaders as a build
/// of CS2X does, reads the file of a shader as a program does (CS2X.Shaders), and hands the
/// library of each stage to a small program (Tests/Metal/DeviceCheck/main.m, compiled here with
/// the Clang of Xcode) that loads it with newLibraryWithData, makes a render pipeline, draws a
/// triangle into a texture and prints the pixel in its middle and what Metal reports about
/// the two functions.
///
///   What Metal reports is compared with the metadata of the shader: the index of every
///   buffer, texture and sampler, the size of every buffer, the place and the type of every
///   constant, and the number and the type of every value of a vertex.
///
///   The shaders of Tests/Shaders/Draw compute a color from what they are given, and so does
///   the test, by itself: the pixel has to be that color. The buffers are filled as a program
///   fills them, by the offsets of the metadata.
///
///   A compute function is made a compute pipeline of and run, and what it wrote into its
///   buffers and textures is read back: for the shader of Tests/Shaders/ComputeRun it has to
///   be what <see cref="ComputeRun"/> computes.
///
/// Every test is skipped, with the reason, on a machine that is no Mac, and on a Mac without
/// Apple's compiler of the Metal Shading Language.
/// </summary>
public sealed class MetalDeviceTests
{
    // ---------------------------------------------------------------------------------------------
    // The program that draws
    // ---------------------------------------------------------------------------------------------

    private static readonly Lazy<(string? Program, string? Problem)> Checker = new(() =>
    {
        string source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Metal", "DeviceCheck", "main.m");
        string folder = Path.Combine(MetalTestEnvironment.ArtifactsDirectory, "devicecheck");
        Directory.CreateDirectory(folder);
        string program = Path.Combine(folder, "devicecheck");
        ProcessResult built = ProcessRunner.Run("/usr/bin/xcrun",
            new[] { "clang", "-fobjc-arc", "-Wall", "-Wextra", "-Werror", "-O1", "-framework", "Metal", "-framework", "Foundation", "-framework", "CoreGraphics", source, "-o", program },
            folder, null, TimeSpan.FromMinutes(5));
        return built.Success ? (program, null) : (null, built.Output);
    });

    /// <summary>The program that draws; the test is skipped where there is no Metal to draw with.</summary>
    private static string Program()
    {
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "A shader of the Metal target is drawn with on a Mac, which has Metal; this machine is none.");
        MetalTestEnvironment.Toolchain();
        (string? program, string? problem) = Checker.Value;
        Assert.True(program != null, "The program the tests draw with (Tests/Metal/DeviceCheck/main.m) was not compiled:\n" + problem);
        return program!;
    }

    /// <summary>What a test gives a shader to draw with. What it does not name is zero, and a texture is white.</summary>
    private sealed class Inputs
    {
        /// <summary>The numbers of a constant by its name ("Scene.Sun.Power", "Weights[1]"): a matrix by its rows.</summary>
        public Dictionary<string, double[]> Constants { get; } = new(StringComparer.Ordinal);

        /// <summary>The numbers of a value of a vertex by its name; three times as many for a value that differs from vertex to vertex.</summary>
        public Dictionary<string, float[]> Vertex { get; } = new(StringComparer.Ordinal);

        /// <summary>The color of a texture by its name, as four bytes.</summary>
        public Dictionary<string, byte[]> Textures { get; } = new(StringComparer.Ordinal);

        /// <summary>
        /// The elements of a buffer of elements by its name: for each element the numbers of its
        /// values by their names ("Inner.Power"; "" for an element that is one value). A buffer
        /// a test does not name has sixteen elements of zeros.
        /// </summary>
        public Dictionary<string, Dictionary<string, double[]>[]> Elements { get; } = new(StringComparer.Ordinal);

        /// <summary>Whether the constants start with the values the class gives them, which the metadata has.</summary>
        public bool Defaults { get; set; }

        /// <summary>
        /// For a shader with a domain function, what a program gives Metal for the one patch that is drawn: the factors
        /// (those of the edges, then those of the inside; all 1 where a test names none), the way its triangles turn
        /// ("cw" or "ccw") and how an edge is divided ("integer", "pow2", "odd" or "even").
        /// </summary>
        public float[]? Factors { get; set; }
        public string? Winding { get; set; }
        public string? Partition { get; set; }
    }

    private sealed record Member(string Path, int Offset, string Type, int ArrayLength, int Stride);

    /// <param name="Kind">"buffer" (a constant buffer or a buffer of elements, which are one thing to Metal), "texture", "sampler", or "payload" (what an object function hands a mesh function).</param>
    /// <param name="Access">What the function does with a buffer or a texture: "read", "write" or "readwrite".</param>
    /// <param name="Numbers">The kind of number a texture gives a function: "float", "int" or "uint".</param>
    private sealed record Binding(string Stage, string Kind, string Name, int Index, bool Used, int Size, string TextureType, string Access = "", string Numbers = "")
    {
        public List<Member> Members { get; } = new();
    }

    private sealed record Attribute(string Name, int Index, string Type);

    private sealed class Drawn
    {
        public string Device = "";
        public List<Attribute> Attributes { get; } = new();
        public List<Binding> Bindings { get; } = new();
        public Dictionary<int, float[]> Pixels { get; } = new();
        public bool Pipeline;

        /// <summary>What Metal says of a domain function: the shape of its patch ("triangle" or "quad") and its control points; "" and 0 for a vertex function.</summary>
        public string PatchShape = "";
        public int PatchControlPoints;

        /// <summary>What a compute function wrote, by the number the list gave each buffer and texture.</summary>
        public Dictionary<int, byte[]> Bytes { get; } = new();

        /// <summary>The most threads Metal runs in one group of the compute function.</summary>
        public int ThreadLimit;

        /// <summary>What a pipeline with a mesh function says of itself: the most threads of a group of the object function and of the mesh function.</summary>
        public int ObjectThreads, MeshThreads;
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>The full triangle: three corners that cover the whole target, in the middle of the depth.</summary>
    private static readonly float[] Corners = { -1f, -1f, 0.5f, 3f, -1f, 0.5f, -1f, 3f, 0.5f };

    /// <summary>Writes the numbers of one constant into the bytes of its buffer, where the metadata says it lies.</summary>
    private static void Store(byte[] buffer, ShaderConstant constant, double[] numbers)
    {
        ShaderValueType type = constant.Type;
        int elements = Math.Max(constant.ArrayLength, 1);
        int stride = constant.Size / elements;
        int scalar = type.Scalar == ShaderScalarType.Bool ? 1 : type.ScalarSize;
        Assert.Equal(elements * type.ComponentCount, numbers.Length);

        // A matrix lies by its columns, each as far from the one before as the matrix is large divided by its columns.
        int column = type.IsMatrix ? stride / type.Columns : 0;
        int at = 0;
        for (int element = 0; element < elements; element++)
        {
            for (int row = 0; row < type.Rows; row++)
            {
                for (int cell = 0; cell < type.Columns; cell++)
                {
                    int offset = constant.Offset + (element * stride) + (type.IsMatrix ? (cell * column) + (row * scalar) : cell * scalar);
                    double number = numbers[at++];
                    byte[] bytes = type.Scalar switch
                    {
                        ShaderScalarType.Bool => new[] { (byte)(number != 0 ? 1 : 0) },
                        ShaderScalarType.Int => BitConverter.GetBytes((int)number),
                        ShaderScalarType.UInt => BitConverter.GetBytes((uint)number),
                        ShaderScalarType.Int64 => BitConverter.GetBytes((long)number),
                        ShaderScalarType.UInt64 => BitConverter.GetBytes((ulong)number),
                        _ => BitConverter.GetBytes((float)number)
                    };
                    Assert.True(offset + bytes.Length <= buffer.Length, $"'{constant.Name}' lies beyond its buffer.");
                    bytes.CopyTo(buffer, offset);
                }
            }
        }
    }

    private static byte[] Fill(ShaderConstant[] constants, int size, Inputs inputs, string prefix, HashSet<string> stored)
    {
        // Metal reads a whole struct, so a buffer has its size at least; a buffer of no bytes cannot be made.
        var buffer = new byte[Math.Max(size, 16)];
        foreach (ShaderConstant constant in constants)
        {
            if (inputs.Defaults && constant.DefaultValue is { Length: > 0 } start) start.CopyTo(buffer, constant.Offset);
            if (inputs.Constants.TryGetValue(prefix + constant.Name, out double[]? numbers))
            {
                Store(buffer, constant, numbers);
                stored.Add(prefix + constant.Name);
            }
        }
        return buffer;
    }

    private static string FormatOf(ShaderValueType type)
    {
        string scalar = type.Scalar switch { ShaderScalarType.Int => "int", ShaderScalarType.UInt => "uint", _ => "float" };
        return type.Columns == 1 ? scalar : scalar + Number(type.Columns);
    }

    /// <summary>
    /// A vertex function for a shader that has none: it returns the corners of the full
    /// triangle and a zero for every value the pixel function reads, which are the members of
    /// the struct "fragment_in" of its source.
    /// </summary>
    private static string StandInVertexFunction(string pixelSource)
    {
        Match found = Regex.Match(pixelSource, @"struct fragment_in\n\{\n((?:    [^\n]+\n)*)\};");
        var members = new StringBuilder();
        string position = "cs2x_position";
        bool hasPosition = false;
        if (found.Success)
        {
            foreach (string line in found.Groups[1].Value.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                members.Append(line).Append('\n');
                Match member = Regex.Match(line, @"^\s+\S+ (\w+) \[\[position\]\];");
                if (member.Success)
                {
                    position = member.Groups[1].Value;
                    hasPosition = true;
                }
            }
        }
        if (!hasPosition) members.Append("    float4 cs2x_position [[position]];\n");
        return "#include <metal_stdlib>\n\nusing namespace metal;\n\nstruct stand_in\n{\n" + members + "};\n\n" +
            "vertex stand_in vertex_main(uint corner [[vertex_id]])\n{\n    stand_in output = {};\n" +
            $"    output.{position} = float4(corner == 1u ? 3.0f : -1.0f, corner == 2u ? 3.0f : -1.0f, 0.5f, 1.0f);\n    return output;\n}}\n";
    }

    /// <summary>Draws with one shader of a project and reads what the program printed.</summary>
    private static Drawn Draw(string project, string shader, string version, Inputs inputs)
    {
        string program = Program();
        ShaderBinary binary = MetalTestEnvironment.Binary(project, shader, version);
        ShaderMetadata metadata = binary.Metadata;
        MetalShaderOutput output = MetalTestEnvironment.Shader(project, shader, version);
        string folder = Path.Combine(Path.GetDirectoryName(output.BinaryFile)!, "draw-" + shader);
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        var list = new List<string>();

        // The library of each stage, from the file of the shader, under the name the metadata gives its function.
        // (The domain function of a patch is the vertex function of a pipeline of Metal.)
        // (A mesh function stands in place of the vertex function, and an amplification function is an object function to Metal.)
        bool tessellates = metadata.TryGetStage(ShaderStage.Domain, out ShaderStageInfo domain);
        bool meshed = metadata.TryGetStage(ShaderStage.Mesh, out ShaderStageInfo meshStage);
        bool amplified = metadata.TryGetStage(ShaderStage.Amplification, out ShaderStageInfo amplificationStage);
        ShaderStage first = tessellates ? ShaderStage.Domain : ShaderStage.Vertex;
        int corners = tessellates ? domain.InputControlPoints : 3;
        ShaderStage[] stages = meshed ? (amplified ? new[] { ShaderStage.Amplification, ShaderStage.Mesh, ShaderStage.Pixel } : new[] { ShaderStage.Mesh, ShaderStage.Pixel }) : new[] { first, ShaderStage.Pixel };
        string[] words = stages.Select(stage => stage switch { ShaderStage.Pixel => "fragment", ShaderStage.Mesh => "mesh", ShaderStage.Amplification => "object", _ => "vertex" }).ToArray();
        foreach (ShaderStage stage in stages)
        {
            string word = words[Array.IndexOf(stages, stage)];
            string file = Path.Combine(folder, word + ".metallib");
            if (binary.TryGetProgram(stage, out byte[] code))
            {
                Assert.True(metadata.TryGetStage(stage, out ShaderStageInfo info));
                File.WriteAllBytes(file, code);
                list.Add($"library\t{word}\t{file}\t{info.EntryPoint}");
            }
            else if (stage == ShaderStage.Vertex)
            {
                // A shader with a pixel function alone is drawn with a vertex function of the test.
                MetalVersion language = MetalTestEnvironment.Find(version);
                MetalToolchain toolchain = MetalTestEnvironment.Toolchain(language);
                string source = Path.Combine(folder, "stand-in.metal");
                File.WriteAllText(source, StandInVertexFunction(MetalTestEnvironment.Source(project, shader, ShaderStage.Pixel, version)));
                ProcessResult compiled = toolchain.Compile(language, language.FirstMacOS.ToString(), source, source + ".air", debug: false);
                Assert.True(compiled.Success, compiled.Output);
                ProcessResult linked = toolchain.Link(source + ".air", file);
                Assert.True(linked.Success, linked.Output);
                list.Add($"library\tvertex\t{file}\tvertex_main");
            }
        }

        // The vertices: one buffer for each stream, at the indexes from 30 down, which no shader of the tests has a buffer at.
        var stored = new HashSet<string>(StringComparer.Ordinal);
        if (meshed)
        {
            // No vertex is given to a mesh function. What a program names when it makes the pipeline and draws is what the file says:
            // the threads of a group of each function, the size of what one hands the other, and the groups that run, of which the test has one.
            list.Add($"meshthreads\t{Number(meshStage.GroupSizeX)}\t{Number(meshStage.GroupSizeY)}\t{Number(meshStage.GroupSizeZ)}");
            if (amplified) list.Add($"objectthreads\t{Number(amplificationStage.GroupSizeX)}\t{Number(amplificationStage.GroupSizeY)}\t{Number(amplificationStage.GroupSizeZ)}");
            if (amplified) list.Add("payload\t" + Number(metadata.MaxPayloadSize));
            list.Add("tasks\t1\t1\t1");
        }
        else if (binary.TryGetProgram(first, out _))
        {
            foreach (IGrouping<int, ShaderElement> stream in metadata.VertexInputs.Where(element => element.Location >= 0).GroupBy(element => element.Stream))
            {
                int index = 30 - stream.Key;
                int stride = stream.Max(element => element.Offset + (element.Type.ComponentCount * 4));
                var bytes = new byte[stride * corners];
                foreach (ShaderElement element in stream)
                {
                    list.Add($"attribute\t{Number(element.Location)}\t{FormatOf(element.Type)}\t{Number(element.Offset)}\t{Number(index)}");
                    if (!inputs.Vertex.TryGetValue(element.Name, out float[]? numbers)) continue;
                    stored.Add("vertex " + element.Name);
                    int count = element.Type.ComponentCount;
                    Assert.True(numbers.Length == count || numbers.Length == count * corners, $"'{element.Name}' has {count} numbers, or as many for each of the {corners} corners.");
                    for (int corner = 0; corner < corners; corner++)
                    {
                        for (int part = 0; part < count; part++)
                        {
                            float number = numbers[numbers.Length == count ? part : (corner * count) + part];
                            byte[] four = element.Type.Scalar switch
                            {
                                ShaderScalarType.Int => BitConverter.GetBytes((int)number),
                                ShaderScalarType.UInt => BitConverter.GetBytes((uint)number),
                                _ => BitConverter.GetBytes(number)
                            };
                            four.CopyTo(bytes, (corner * stride) + element.Offset + (part * 4));
                        }
                    }
                }
                string file = Path.Combine(folder, "vertices-" + Number(stream.Key) + ".bin");
                File.WriteAllBytes(file, bytes);
                list.Add($"vertices\t{Number(index)}\t{Number(stride)}\t{file}");
            }
        }

        // The buffers, the textures and the samplers, for both stages alike, as a program binds them: by the slot of the metadata.
        var buffers = new List<(int Slot, byte[] Bytes)>();
        if (metadata.Constants.Length > 0) buffers.Add((metadata.ConstantsSlot, Fill(metadata.Constants, metadata.ConstantsSize, inputs, "", stored)));
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers) buffers.Add((buffer.Slot, Fill(buffer.Constants, buffer.Size, inputs, buffer.Name + ".", stored)));
        foreach (ShaderBufferInfo buffer in metadata.Buffers)
        {
            // A buffer of elements: the elements one after the other, each value where the metadata says it lies in its element.
            inputs.Elements.TryGetValue(buffer.Name, out Dictionary<string, double[]>[]? elements);
            if (elements != null) stored.Add("elements " + buffer.Name);
            var bytes = new byte[(elements?.Length ?? 16) * buffer.Stride];
            for (int element = 0; element < (elements?.Length ?? 0); element++)
            {
                foreach ((string name, double[] numbers) in elements![element])
                {
                    ShaderConstant field = Assert.Single(buffer.Fields, each => each.Name == name);
                    field.Offset += element * buffer.Stride;
                    Store(bytes, field, numbers);
                }
            }
            buffers.Add((buffer.Slot, bytes));
        }
        foreach ((int slot, byte[] bytes) in buffers)
        {
            string file = Path.Combine(folder, "buffer-" + Number(slot) + ".bin");
            File.WriteAllBytes(file, bytes);
            foreach (string word in words) list.Add($"buffer\t{word}\t{Number(slot)}\t{file}");
        }
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            string kind = texture.Kind switch
            {
                ShaderTextureKind.Texture3D => "3d",
                ShaderTextureKind.TextureCube => "cube",
                ShaderTextureKind.Texture2DArray => "2darray",
                _ => "2d"
            };
            if (texture.Access != ShaderAccess.Read)
            {
                // A texture the shader writes: a program makes it of the format the metadata has.
                foreach (string word in words) list.Add($"written\t{word}\t{Number(texture.Slot)}\t{kind}\t{texture.Format}");
                continue;
            }
            byte[] color = inputs.Textures.TryGetValue(texture.Name, out byte[]? given) ? given : new byte[] { 255, 255, 255, 255 };
            if (given != null) stored.Add("texture " + texture.Name);
            string colors = string.Join("\t", color.Select(part => Number(part)));
            foreach (string word in words) list.Add($"texture\t{word}\t{Number(texture.Slot)}\t{kind}\t{colors}");
        }
        foreach (ShaderSamplerInfo sampler in metadata.Samplers)
        {
            foreach (string word in words) list.Add($"sampler\t{word}\t{Number(sampler.Slot)}");
        }
        if (metadata.AccelerationStructures.Length > 0)
        {
            // The scene rays are traced in: one triangle in front of everything, for a shader that is drawn with to see that Metal takes it.
            SceneLines(list, folder, PlainScene());
            foreach (ShaderAccelerationStructureInfo traced in metadata.AccelerationStructures)
            {
                foreach ((ShaderStage stage, string word) in stages.Zip(words))
                {
                    if ((traced.Stages & FlagOf(stage)) != 0) list.Add($"scene\t{word}\t{Number(traced.Slot)}");
                }
            }
        }
        ShaderElement[] colorsOut = metadata.PixelOutputs.Where(element => element.Location >= 0).ToArray();
        list.Add("colors\t" + Number(colorsOut.Length == 0 ? 1 : colorsOut.Max(element => element.Location) + 1));
        if (metadata.PixelOutputs.Any(element => element.Location < 0)) list.Add("depth");
        if (inputs.Factors != null) list.Add("factors\t" + string.Join("\t", inputs.Factors.Select(factor => factor.ToString("R", CultureInfo.InvariantCulture))));
        if (inputs.Winding != null) list.Add("winding\t" + inputs.Winding);
        if (inputs.Partition != null) list.Add("partition\t" + inputs.Partition);
        Assert.True(tessellates || (inputs.Factors == null && inputs.Winding == null && inputs.Partition == null), $"{shader} has no domain function.");

        // Everything a test names is something the shader has: a name that is not one is a mistake of the test.
        foreach (string name in inputs.Constants.Keys) Assert.True(stored.Contains(name), $"{shader} has no constant '{name}'.");
        foreach (string name in inputs.Vertex.Keys) Assert.True(stored.Contains("vertex " + name), $"{shader} has no value of a vertex '{name}'.");
        foreach (string name in inputs.Textures.Keys) Assert.True(stored.Contains("texture " + name), $"{shader} has no texture '{name}'.");
        foreach (string name in inputs.Elements.Keys) Assert.True(stored.Contains("elements " + name), $"{shader} has no buffer of elements '{name}'.");

        string listFile = Path.Combine(folder, "draw.list");
        File.WriteAllText(listFile, string.Join("\n", list) + "\n");

        // With the checks of Metal on: what a program does wrong with a pipeline ends the program with what was wrong.
        var environment = new Dictionary<string, string> { ["MTL_DEBUG_LAYER"] = "1" };
        ProcessResult result = ProcessRunner.Run(program, new[] { listFile }, folder, environment, TimeSpan.FromMinutes(2));
        Assert.True(result.Success && result.StandardOutput.TrimEnd().EndsWith("\ndone", StringComparison.Ordinal),
            $"{project}, {shader}, {version}: the program that draws says\n{result.StandardOutput}\n{result.StandardError}\nwith the list\n{string.Join("\n", list)}");

        // A Mac whose graphics hardware has no mesh shaders draws nothing with a mesh function.
        string? none = result.StandardOutput.Split('\n').FirstOrDefault(line => line.StartsWith("none\t", StringComparison.Ordinal));
        Assert.SkipWhen(none != null, Direct3DDevice.NotDrawnMark + ": " + none?.Substring(5).TrimEnd() + ".");

        Drawn drawn = Read(result.StandardOutput);
        Assert.True(drawn.Pipeline, "No pipeline was made.");
        return drawn;
    }

    private static ShaderStages FlagOf(ShaderStage stage) => (ShaderStages)(1 << (int)stage);

    /// <summary>A scene of one opaque triangle, for a shader the tests only make a pipeline of and run once.</summary>
    private static ShaderDevices.RayScene PlainScene()
    {
        var scene = new ShaderDevices.RayScene();
        scene.Geometries.Add(new ShaderDevices.RayScene.Geometry(0, false, true, new float[] { 0, 0, 0, 0, 4, 0, 4, 0, 0 }));
        scene.Instances.Add(new ShaderDevices.RayScene.Instance(0, 1, 0xFF, new float[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 8 }));
        return scene;
    }

    /// <summary>The lines of a list that describe a scene, which the program builds acceleration structures of.</summary>
    private static void SceneLines(List<string> list, string folder, ShaderDevices.RayScene scene)
    {
        for (int index = 0; index < scene.Geometries.Count; index++)
        {
            ShaderDevices.RayScene.Geometry geometry = scene.Geometries[index];
            var bytes = new byte[geometry.Numbers.Length * 4];
            Buffer.BlockCopy(geometry.Numbers, 0, bytes, 0, bytes.Length);
            string file = Path.Combine(folder, "geometry-" + Number(index) + ".bin");
            File.WriteAllBytes(file, bytes);
            list.Add($"geometry\t{Number(geometry.Structure)}\t{(geometry.Boxes ? "boxes" : "triangles")}\t{(geometry.Opaque ? "1" : "0")}\t{file}");
        }
        foreach (ShaderDevices.RayScene.Instance instance in scene.Instances)
        {
            list.Add($"instance\t{Number(instance.Structure)}\t{Number(instance.Id)}\t{Number(instance.Mask)}\t{string.Join("\t", instance.Matrix.Select(cell => cell.ToString("R", CultureInfo.InvariantCulture)))}");
        }
    }

    /// <summary>What the program printed.</summary>
    private static Drawn Read(string printed)
    {
        var drawn = new Drawn();
        Binding? last = null;
        foreach (string line in printed.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] fields = line.TrimEnd('\r').Split('\t');
            switch (fields[0])
            {
                case "device":
                    drawn.Device = fields[1];
                    break;
                case "pipeline":
                    drawn.Pipeline = true;
                    break;
                case "patch":
                    drawn.PatchShape = fields[1];
                    drawn.PatchControlPoints = int.Parse(fields[2], CultureInfo.InvariantCulture);
                    break;
                case "attribute":
                    drawn.Attributes.Add(new Attribute(fields[1], int.Parse(fields[2], CultureInfo.InvariantCulture), fields[3]));
                    break;
                case "binding":
                    last = new Binding(fields[1], fields[2], fields[3], int.Parse(fields[4], CultureInfo.InvariantCulture), fields[5] == "1",
                        fields[2] is "buffer" or "payload" ? int.Parse(fields[6], CultureInfo.InvariantCulture) : 0, fields[2] == "texture" ? fields[6] : "",
                        fields[2] is "buffer" or "payload" ? fields[8] : fields[2] == "texture" ? fields[7] : "", fields[2] == "texture" ? fields[8] : "");
                    drawn.Bindings.Add(last);
                    break;
                case "member":
                    Assert.NotNull(last);
                    Assert.Equal((last!.Stage, last.Name), (fields[1], fields[2]));
                    last.Members.Add(new Member(fields[3], int.Parse(fields[4], CultureInfo.InvariantCulture), fields[5], int.Parse(fields[6], CultureInfo.InvariantCulture), int.Parse(fields[7], CultureInfo.InvariantCulture)));
                    break;
                case "pixel":
                    drawn.Pixels[int.Parse(fields[1], CultureInfo.InvariantCulture)] = fields.Skip(2).Select(number => float.Parse(number, CultureInfo.InvariantCulture)).ToArray();
                    break;
                case "bytes":
                    drawn.Bytes[int.Parse(fields[1], CultureInfo.InvariantCulture)] = Convert.FromHexString(fields[2]);
                    break;
                case "limit":
                    drawn.ThreadLimit = int.Parse(fields[1], CultureInfo.InvariantCulture);
                    break;
                case "meshpipeline":
                    drawn.ObjectThreads = int.Parse(fields[1], CultureInfo.InvariantCulture);
                    drawn.MeshThreads = int.Parse(fields[2], CultureInfo.InvariantCulture);
                    break;
            }
        }
        return drawn;
    }

    private static string KindOf(ShaderTextureKind kind) => kind switch
    {
        ShaderTextureKind.Texture3D => "3d",
        ShaderTextureKind.TextureCube => "cube",
        ShaderTextureKind.Texture2DArray => "2darray",
        _ => "2d"
    };

    private static bool HasCompute(string project, string shader, string version)
    {
        return MetalTestEnvironment.Shader(project, shader, version).Sources.Any(source => source.Stage == ShaderStage.Compute);
    }

    /// <summary>
    /// Runs the compute function of one shader of a project and reads what the program printed
    /// and what the function wrote, by the name of each buffer and texture. Without a scene
    /// one group runs: the constants have the values of the class, a buffer has zeros for as
    /// many elements as the group has threads, a texture the function reads is white and one it
    /// writes zeros, and each texture is as large as the group.
    /// </summary>
    private static Drawn Compute(string project, string shader, string version, ShaderDevices.ComputeScene? scene, out Dictionary<string, byte[]> written)
    {
        string program = Program();
        ShaderBinary binary = MetalTestEnvironment.Binary(project, shader, version);
        ShaderMetadata metadata = binary.Metadata;
        MetalShaderOutput output = MetalTestEnvironment.Shader(project, shader, version);
        string folder = Path.Combine(Path.GetDirectoryName(output.BinaryFile)!, "compute-" + shader);
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        string Save(string name, byte[] bytes)
        {
            string file = Path.Combine(folder, name);
            File.WriteAllBytes(file, bytes);
            return file;
        }

        // The library of the function, from the file of the shader, under the name the metadata gives it, and the
        // threads of a group, which Metal is told when the groups are run: the metadata is where a program has them from.
        Assert.True(binary.TryGetProgram(ShaderStage.Compute, out byte[] code));
        Assert.True(metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo stage));
        var list = new List<string>
        {
            $"library\tcompute\t{Save("compute.metallib", code)}\t{stage.EntryPoint}",
            $"threads\t{Number(stage.GroupSizeX)}\t{Number(stage.GroupSizeY)}\t{Number(stage.GroupSizeZ)}"
        };
        int threads = stage.GroupSizeX * stage.GroupSizeY * stage.GroupSizeZ;
        ShaderDevices.ComputeScene given = scene ?? new ShaderDevices.ComputeScene { Width = stage.GroupSizeX, Height = stage.GroupSizeY };
        int layers = scene == null ? stage.GroupSizeZ : 1;

        // Metal reads a whole struct, so a buffer has its size at least; a buffer of no bytes cannot be made.
        byte[] Whole(byte[] bytes) => bytes.Length >= 16 ? bytes : bytes.Concat(new byte[16 - bytes.Length]).ToArray();
        if (metadata.Constants.Length > 0)
        {
            list.Add($"buffer\tcompute\t{Number(metadata.ConstantsSlot)}\t{Save("globals.bin", Whole(ShaderDevices.Buffer(metadata.Constants, metadata.ConstantsSize, given)))}");
        }
        foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers)
        {
            list.Add($"buffer\tcompute\t{Number(buffer.Slot)}\t{Save("buffer-" + buffer.Name + ".bin", Whole(ShaderDevices.Buffer(buffer.Constants, buffer.Size, given)))}");
        }

        var names = new List<string>();
        foreach (ShaderBufferInfo buffer in metadata.Buffers)
        {
            byte[] bytes = scene != null ? scene.Buffers[buffer.Name] : new byte[Math.Max(16, threads) * buffer.Stride];
            string file = Save("elements-" + buffer.Name + ".bin", bytes);
            if (buffer.Access == ShaderAccess.Read) list.Add($"buffer\tcompute\t{Number(buffer.Slot)}\t{file}");
            else
            {
                list.Add($"elements\tcompute\t{Number(buffer.Slot)}\t{Number(names.Count)}\t{file}");
                names.Add(buffer.Name);
            }
        }
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            string size = Number(given.Width) + "\t" + Number(given.Height);
            if (texture.Access == ShaderAccess.Read)
            {
                Assert.Equal(ShaderTextureKind.Texture2D, texture.Kind);
                byte[] texels = scene != null ? scene.Textures[texture.Name] : Enumerable.Repeat((byte)255, given.Width * given.Height * 4).ToArray();
                list.Add($"texels\tcompute\t{Number(texture.Slot)}\t{size}\t{Save("texture-" + texture.Name + ".bin", texels)}");
                continue;
            }
            string start = scene != null ? Save("texture-" + texture.Name + ".bin", scene.Textures[texture.Name]) : "-";
            int depth = texture.Kind is ShaderTextureKind.Texture3D or ShaderTextureKind.Texture2DArray ? layers : 1;
            list.Add($"image\tcompute\t{Number(texture.Slot)}\t{Number(names.Count)}\t{KindOf(texture.Kind)}\t{texture.Format}\t{size}\t{Number(depth)}\t{start}");
            names.Add(texture.Name);
        }
        foreach (ShaderSamplerInfo sampler in metadata.Samplers) list.Add($"sampler\tcompute\t{Number(sampler.Slot)}");
        if (metadata.AccelerationStructures.Length > 0)
        {
            // The scene rays are traced in, which the program builds: the one of the test, or one triangle.
            SceneLines(list, folder, scene?.Rays ?? PlainScene());
            foreach (ShaderAccelerationStructureInfo traced in metadata.AccelerationStructures) list.Add($"scene\tcompute\t{Number(traced.Slot)}");
        }
        list.Add($"dispatch\t{Number(given.GroupsX)}\t{Number(given.GroupsY)}\t{Number(given.GroupsZ)}");

        string listFile = Path.Combine(folder, "compute.list");
        File.WriteAllText(listFile, string.Join("\n", list) + "\n");

        // With the checks of Metal on, as for a shader that draws.
        var environment = new Dictionary<string, string> { ["MTL_DEBUG_LAYER"] = "1" };
        ProcessResult result = ProcessRunner.Run(program, new[] { listFile }, folder, environment, TimeSpan.FromMinutes(2));
        Assert.True(result.Success && result.StandardOutput.TrimEnd().EndsWith("\ndone", StringComparison.Ordinal),
            $"{project}, {shader}, {version}: the program that runs a compute function says\n{result.StandardOutput}\n{result.StandardError}\nwith the list\n{string.Join("\n", list)}");

        // A Mac whose graphics hardware traces no rays runs nothing with a scene.
        string? none = result.StandardOutput.Split('\n').FirstOrDefault(line => line.StartsWith("none\t", StringComparison.Ordinal));
        Assert.SkipWhen(none != null, Direct3DDevice.NotDrawnMark + ": " + none?.Substring(5).TrimEnd() + ".");

        Drawn run = Read(result.StandardOutput);
        Assert.True(run.Pipeline, "No compute pipeline was made.");
        Assert.True(threads <= run.ThreadLimit, $"{shader}: a group has {threads} threads, and Metal runs {run.ThreadLimit} in a group of this function.");
        written = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        for (int id = 0; id < names.Count; id++)
        {
            Assert.True(run.Bytes.TryGetValue(id, out byte[]? bytes), $"{shader}: nothing was read back of '{names[id]}'.\n{result.StandardOutput}");
            written.Add(names[id], bytes!);
        }
        return run;
    }

    // ---------------------------------------------------------------------------------------------
    // What Metal reports, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>The name Metal has for a type of the metadata: a matrix of three rows and four columns is "float4x3" there, the columns first.</summary>
    private static string MetalName(ShaderValueType type)
    {
        string scalar = type.Scalar switch
        {
            ShaderScalarType.Bool => "bool",
            ShaderScalarType.Int => "int",
            ShaderScalarType.UInt => "uint",
            ShaderScalarType.Int64 => "long",
            ShaderScalarType.UInt64 => "ulong",
            ShaderScalarType.Double => "double",
            _ => "float"
        };
        if (type.IsScalar) return scalar;
        if (type.IsVector) return scalar + Number(type.Columns);
        return scalar + Number(type.Columns) + "x" + Number(type.Rows);
    }

    private static void SameMembers(string what, ShaderConstant[] constants, int size, Binding binding)
    {
        Assert.True(size == binding.Size, $"{what}: the metadata says {size} bytes, Metal {binding.Size}.");
        var expected = constants.OrderBy(constant => constant.Offset).Select(constant =>
            new Member(constant.Name, constant.Offset, MetalName(constant.Type), constant.ArrayLength, constant.ArrayLength > 0 ? constant.Size / constant.ArrayLength : 0)).ToArray();
        Member[] reported = binding.Members.OrderBy(member => member.Offset).ToArray();
        Assert.True(expected.SequenceEqual(reported),
            $"{what}: the metadata says\n  {string.Join("\n  ", expected.Select(member => member.ToString()))}\nand Metal reports\n  {string.Join("\n  ", reported.Select(member => member.ToString()))}");
    }

    /// <summary>Everything Metal reports about the two functions is what the metadata says, and the other way round.</summary>
    private static void SameAsMetadata(string project, string shader, string version, Drawn drawn)
    {
        ShaderBinary binary = MetalTestEnvironment.Binary(project, shader, version);
        ShaderMetadata metadata = binary.Metadata;
        string what = $"{project}, {shader}, {version}";

        // The values of a vertex, or of a control point of a patch, by the number each has in a vertex descriptor.
        bool tessellates = metadata.TryGetStage(ShaderStage.Domain, out ShaderStageInfo domain);
        if (binary.TryGetProgram(ShaderStage.Vertex, out _) || tessellates)
        {
            Assert.Equal(
                metadata.VertexInputs.Where(element => element.Location >= 0).Select(element => new Attribute(element.Name, element.Location, MetalName(element.Type))).OrderBy(each => each.Index),
                drawn.Attributes.OrderBy(each => each.Index));
        }

        // The patch of a domain function: its shape and its control points are what Metal reads from the function itself.
        (string, int) patch = !tessellates ? ("", 0) : (domain.PatchDomain == ShaderPatchDomain.Quad ? "quad" : "triangle", domain.InputControlPoints);
        Assert.True(patch == (drawn.PatchShape, drawn.PatchControlPoints), $"{what}: the metadata says the patch {patch}, and Metal ({drawn.PatchShape}, {drawn.PatchControlPoints}).");
        if (tessellates) Assert.Equal((ShaderPrimitive.Patches, false), (domain.InputPrimitive, binary.TryGetProgram(ShaderStage.Vertex, out _)));

        foreach ((ShaderStage stage, string word, ShaderStages flag) in new[] { (ShaderStage.Vertex, "vertex", ShaderStages.Vertex), (ShaderStage.Domain, "vertex", ShaderStages.Domain), (ShaderStage.Pixel, "fragment", ShaderStages.Pixel), (ShaderStage.Compute, "compute", ShaderStages.Compute),
            (ShaderStage.Amplification, "object", ShaderStages.Amplification), (ShaderStage.Mesh, "mesh", ShaderStages.Mesh) })
        {
            if (!binary.TryGetProgram(stage, out _)) continue;

            // (Metal lists the buffers of the vertices among the buffers of the vertex function, as "vertexBuffer.0".)
            Binding[] reported = drawn.Bindings.Where(binding => binding.Stage == word && !binding.Name.StartsWith("vertexBuffer.", StringComparison.Ordinal)).ToArray();
            Assert.DoesNotContain(reported, binding => binding.Kind == "other");

            // What an object function hands the mesh function is something both are bound to, of the size the metadata says:
            // the object function writes it and the mesh function reads it.
            bool hands = stage is ShaderStage.Mesh or ShaderStage.Amplification && metadata.MaxPayloadSize > 0;
            Assert.Equal(hands ? new[] { (metadata.MaxPayloadSize, stage == ShaderStage.Mesh ? "read" : "readwrite") } : Array.Empty<(int, string)>(), reported.Where(binding => binding.Kind == "payload").Select(binding => (binding.Size, binding.Access)));

            // The buffers: the one of the loose constants, which the source calls "globals", and the constant buffers by their names.
            var buffers = new List<(string Name, int Slot, int Size, ShaderConstant[] Constants)>();
            if (metadata.Constants.Any(constant => (constant.Stages & flag) != 0)) buffers.Add(("globals", metadata.ConstantsSlot, metadata.ConstantsSize, metadata.Constants));
            foreach (ShaderConstantBuffer buffer in metadata.ConstantBuffers.Where(buffer => (buffer.Stages & flag) != 0)) buffers.Add((buffer.Name, buffer.Slot, buffer.Size, buffer.Constants));
            // (A buffer of elements is a buffer to Metal like any other: which of the two one is, is what the metadata says.)
            // The scenes rays are traced in: each at the index of a buffer, which is its slot.
            Assert.Equal(
                metadata.AccelerationStructures.Where(traced => (traced.Stages & flag) != 0).Select(traced => (traced.Name, traced.Slot)).OrderBy(each => each.Slot),
                reported.Where(binding => binding.Kind == "scene").Select(binding => (binding.Name, binding.Index)).OrderBy(each => each.Index));

            ShaderBufferInfo[] elements = metadata.Buffers.Where(buffer => (buffer.Stages & flag) != 0).ToArray();
            bool OfElements(Binding binding) => binding.Kind == "buffer" && elements.Any(buffer => buffer.Name == binding.Name);
            Assert.Equal(
                buffers.Select(buffer => (buffer.Name, buffer.Slot)).OrderBy(each => each.Slot),
                reported.Where(binding => binding.Kind == "buffer" && !OfElements(binding)).Select(binding => (binding.Name, binding.Index)).OrderBy(each => each.Index));
            foreach ((string name, int slot, int size, ShaderConstant[] constants) in buffers)
            {
                SameMembers($"{what}, {word}, buffer {name}", constants, size, reported.Single(binding => binding.Kind == "buffer" && binding.Index == slot));
            }

            // The buffers of elements: each at its index, read or read and written as the metadata says, with one element as
            // large as the elements are apart and every value of an element where the metadata has it.
            Assert.Equal(
                elements.Select(buffer => (buffer.Name, buffer.Slot, buffer.Access == ShaderAccess.Read ? "read" : "readwrite")).OrderBy(each => each.Slot),
                reported.Where(OfElements).Select(binding => (binding.Name, binding.Index, binding.Access)).OrderBy(each => each.Index));
            foreach (ShaderBufferInfo buffer in elements)
            {
                SameMembers($"{what}, {word}, buffer of elements {buffer.Name}", buffer.Fields, buffer.Stride, reported.Single(binding => binding.Kind == "buffer" && binding.Index == buffer.Slot));
            }

            // The textures, those a function writes among them: each with what the function does with it and the kind of its numbers.
            Assert.Equal(
                metadata.Textures.Where(texture => (texture.Stages & flag) != 0).Select(texture => (texture.Name, texture.Slot, texture.Kind switch
                {
                    ShaderTextureKind.Texture3D => "3d",
                    ShaderTextureKind.TextureCube => "cube",
                    ShaderTextureKind.Texture2DArray => "2darray",
                    _ => "2d"
                }, texture.Access switch { ShaderAccess.Write => "write", ShaderAccess.ReadWrite => "readwrite", _ => "read" })).OrderBy(each => each.Slot),
                reported.Where(binding => binding.Kind == "texture").Select(binding => (binding.Name, binding.Index, binding.TextureType, binding.Access)).OrderBy(each => each.Index));
            foreach (ShaderTextureInfo texture in metadata.Textures.Where(texture => (texture.Stages & flag) != 0 && texture.Access != ShaderAccess.Read))
            {
                string numbers = texture.Format.ToString() is var format && format.EndsWith("UInt", StringComparison.Ordinal) ? "uint" : format.EndsWith("Int", StringComparison.Ordinal) ? "int" : "float";
                Assert.Equal((texture.Name, numbers), (texture.Name, reported.Single(binding => binding.Kind == "texture" && binding.Index == texture.Slot).Numbers));
            }
            Assert.Equal(
                metadata.Samplers.Where(sampler => (sampler.Stages & flag) != 0).Select(sampler => (sampler.Name, sampler.Slot)).OrderBy(each => each.Slot),
                reported.Where(binding => binding.Kind == "sampler").Select(binding => (binding.Name, binding.Index)).OrderBy(each => each.Index));
        }
    }

    /// <summary>Every shader of the test projects, in the version a build has that names none.</summary>
    public static IEnumerable<TheoryDataRow<string, string>> EveryShader()
    {
        // (Read from the sources, which need no compiler: on a machine that is no Mac the rows are there and each is skipped.)
        foreach (string project in MetalTestEnvironment.Projects(MetalVersion.Default))
        {
            foreach (MetalShaderOutput shader in MetalTestEnvironment.Emit(project).Shaders) yield return new TheoryDataRow<string, string>(project, shader.Name);
        }
    }

    [Theory]
    [MemberData(nameof(EveryShader))]
    public void Metal_loads_every_shader_makes_a_pipeline_of_it_and_reports_what_the_metadata_says(string project, string shader)
    {
        if (HasCompute(project, shader, MetalTestEnvironment.VersionName))
        {
            // A compute function is a compute pipeline, and one group of it runs under the checks of Metal.
            Drawn run = Compute(project, shader, MetalTestEnvironment.VersionName, null, out _);
            Assert.NotEqual("", run.Device);
            Assert.Contains(run.Bindings, binding => binding.Stage == "compute");
            SameAsMetadata(project, shader, MetalTestEnvironment.VersionName, run);
            return;
        }
        Drawn drawn = Draw(project, shader, MetalTestEnvironment.VersionName, new Inputs { Defaults = true });
        Assert.NotEqual("", drawn.Device);
        Assert.NotEmpty(drawn.Pixels);
        SameAsMetadata(project, shader, MetalTestEnvironment.VersionName, drawn);
    }

    // ---------------------------------------------------------------------------------------------
    // What a compute function writes
    // ---------------------------------------------------------------------------------------------

    /// <summary>The versions with everything the compute function of the tests uses: a texture that is read and written is of MSL 1.2 and later.</summary>
    public static IEnumerable<TheoryDataRow<string>> ComputeVersions()
    {
        return MetalVersion.All.Where(version => version.IsAtLeast(1, 2)).Select(version => new TheoryDataRow<string>(version.Name));
    }

    [Theory]
    [MemberData(nameof(ComputeVersions))]
    public void A_compute_function_writes_what_the_shader_computes(string version)
    {
        Program();
        ShaderMetadata metadata = MetalTestEnvironment.Binary(ComputeRun.Project, ComputeRun.Shader, version).Metadata;
        Assert.True(metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo stage));
        Assert.Equal((4, 2, 1), (stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ));

        // The buffers are filled by the stride and the offsets of the metadata, and read back by them.
        Drawn run = Compute(ComputeRun.Project, ComputeRun.Shader, version, ComputeRun.Scene(metadata), out Dictionary<string, byte[]> written);
        ComputeRun.Check(metadata, written, $"{version} on {run.Device}");
        SameAsMetadata(ComputeRun.Project, ComputeRun.Shader, version, run);
    }

    // ---------------------------------------------------------------------------------------------
    // Rays a function traces
    // ---------------------------------------------------------------------------------------------

    /// <summary>The first version with ray queries.</summary>
    private const string RayVersion = "msl-2.4";

    /// <summary>The versions with ray queries.</summary>
    public static IEnumerable<TheoryDataRow<string>> RayVersions()
    {
        return MetalVersion.All.Where(version => version.IsAtLeast(2, 4)).Select(version => new TheoryDataRow<string>(version.Name));
    }

    /// <summary>Every shader of the test projects that traces rays, in the first version with ray queries.</summary>
    public static IEnumerable<TheoryDataRow<string, string>> RayShaders()
    {
        foreach (string project in new[] { "RayQuery", RayQueryRun.Project })
        {
            foreach (MetalShaderOutput shader in MetalTestEnvironment.Emit(project, RayVersion).Shaders) yield return new TheoryDataRow<string, string>(project, shader.Name);
        }
    }

    /// <summary>
    /// Metal makes a pipeline of every shader that traces rays, runs it once with a scene the
    /// program builds, under the checks of Metal, and reports the scene at the index of a
    /// buffer the metadata says, beside everything else of the function.
    /// </summary>
    [Theory]
    [MemberData(nameof(RayShaders))]
    public void Metal_makes_a_pipeline_of_every_shader_that_traces_rays_and_reports_what_the_metadata_says(string project, string shader)
    {
        ShaderMetadata metadata = MetalTestEnvironment.Binary(project, shader, RayVersion).Metadata;
        Assert.NotEmpty(metadata.AccelerationStructures);
        Drawn drawn = HasCompute(project, shader, RayVersion)
            ? Compute(project, shader, RayVersion, null, out _)
            : Draw(project, shader, RayVersion, new Inputs { Defaults = true });
        Assert.NotEqual("", drawn.Device);
        Assert.Contains(drawn.Bindings, binding => binding.Kind == "scene");
        SameAsMetadata(project, shader, RayVersion, drawn);
    }

    /// <summary>
    /// A ray a function traces itself finds what the test computes: the compute function of
    /// Tests/Shaders/RayQueryRun traces the 32 rays of <see cref="RayQueryRun"/> through the
    /// scene the program builds of its triangles, boxes and instances, and writes everything
    /// the query says of each. The same scene, moved by a unit, has to be reported as wrong.
    /// </summary>
    [Theory]
    [MemberData(nameof(RayVersions))]
    public void A_ray_a_function_traces_finds_what_the_test_computes(string version)
    {
        Program();
        ShaderMetadata metadata = MetalTestEnvironment.Binary(RayQueryRun.Project, RayQueryRun.Shader, version).Metadata;
        Assert.True(metadata.TryGetStage(ShaderStage.Compute, out ShaderStageInfo stage));
        Assert.Equal((RayQueryRun.GroupSize, 1, 1), (stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ));

        Drawn run = Compute(RayQueryRun.Project, RayQueryRun.Shader, version, RayQueryRun.Given(metadata), out Dictionary<string, byte[]> written);
        RayQueryRun.Check(metadata, written, $"{version} on {run.Device}");
        SameAsMetadata(RayQueryRun.Project, RayQueryRun.Shader, version, run);

        // The scene somewhere else: the rays hit other things, and the check has to say so.
        Compute(RayQueryRun.Project, RayQueryRun.Shader, version, RayQueryRun.Given(metadata, moved: 1f), out Dictionary<string, byte[]> elsewhere);
        Assert.True(RayQueryRun.Wrong(metadata, elsewhere, version) != null, "The rays found the same in a scene that was moved: nothing shows that the scene of the list is what they are traced in.");
    }

    [Fact]
    public void A_compute_function_writes_a_texture_of_three_dimensions_and_an_array_of_textures()
    {
        // Grow of Tests/Shaders/Compute, one group of 4 by 4 by 4 threads over textures of zeros: three times a cell times
        // the scale is zero, so a cell is the number of its thread in the group, and a texel of the layer z has z added.
        Compute("Compute", "Grow", MetalTestEnvironment.VersionName, null, out Dictionary<string, byte[]> written);
        Assert.Equal(64 * 4, written["Cells"].Length);
        Assert.Equal(64 * 4, written["Slices"].Length);
        for (int index = 0; index < 64; index++)
        {
            Assert.Equal((float)index, BitConverter.ToSingle(written["Cells"], index * 4));
            Assert.Equal(index / 16, BitConverter.ToInt32(written["Slices"], index * 4));
        }
    }

    [Fact]
    public void A_compute_function_counts_in_a_texture_it_reads_and_writes()
    {
        // Filter of Tests/Shaders/Compute, one group of 8 by 8 threads: every thread adds one to its texel of a texture of zeros.
        Compute("Compute", "Filter", MetalTestEnvironment.VersionName, null, out Dictionary<string, byte[]> written);
        Assert.Equal(64 * 4, written["Hits"].Length);
        for (int index = 0; index < 64; index++) Assert.Equal(1u, BitConverter.ToUInt32(written["Hits"], index * 4));
    }

    // ---------------------------------------------------------------------------------------------
    // The pixel
    // ---------------------------------------------------------------------------------------------

    private const string DrawProject = "Draw";

    public static IEnumerable<TheoryDataRow<string>> EveryVersion() => MetalTestEnvironment.Versions().Select(version => new TheoryDataRow<string>(version));

    private static Inputs FullTriangle()
    {
        var inputs = new Inputs { Defaults = true };
        inputs.Vertex["Position"] = Corners;
        inputs.Vertex["UV"] = new[] { 0.25f, 0.75f };
        inputs.Vertex["Color"] = new[] { 0.5f, 1f, 0.25f, 1f };
        return inputs;
    }

    private static void SamePixel(string what, float[] expected, float[] drawn)
    {
        // (A value that went from one stage to the other, or came from a texture of bytes, is exact to a few last bits.)
        bool same = expected.Length == drawn.Length && expected.Zip(drawn, (left, right) => Math.Abs(left - right) <= 1e-5f * Math.Max(1f, Math.Abs(left))).All(each => each);
        Assert.True(same, $"{what}: the color is ({string.Join(", ", drawn.Select(number => number.ToString("R", CultureInfo.InvariantCulture)))}), and the shader computes ({string.Join(", ", expected.Select(number => number.ToString("R", CultureInfo.InvariantCulture)))}).");
    }

    [Theory]
    [MemberData(nameof(EveryVersion))]
    public void A_constant_is_read_from_where_the_metadata_says_it_lies(string version)
    {
        Inputs inputs = FullTriangle();
        Dictionary<string, double[]> c = inputs.Constants;
        c["Scene.First"] = new[] { 0.5 };
        c["Scene.Three"] = new[] { 0.25, 0.75, 1.25 };
        c["Scene.AfterThree"] = new[] { 1.5 };
        c["Scene.Flag"] = new[] { 1.0 };
        c["Scene.Count"] = new[] { 3.0 };
        c["Scene.Pair"] = new[] { 0.125, 0.375 };
        c["Scene.Sun.Direction"] = new[] { 2, 2.25, 2.5 };
        c["Scene.Sun.Power"] = new[] { 0.625 };
        c["Scene.Sun.Color"] = new[] { 0.875, 3, 3.25 };
        c["Scene.Weights"] = new[] { 1.125, 1.375, 1.625 };
        c["Scene.Offsets"] = new[] { 1.75, 4, 4.25, 4.5, 4.75, 1.875 };
        c["Scene.Last"] = new[] { 2.125 };
        c["Loose"] = new[] { 0.25 };
        c["LooseThree"] = new[] { 5, 0.75, 6 };
        c["LooseFlag"] = new[] { 1.0 };
        c["LooseAfter"] = new[] { 1.25 };
        c["Cell"] = new[] { 2.0, -1.0 };
        c["Bits"] = new[] { 3.0 };

        // What the pixel function of DrawLayout computes (Tests/Shaders/Draw/Shaders.cs).
        float r = 0.5f + (0.25f * 2f) + (0.75f * 4f) + (1.25f * 8f) + (1.5f * 16f);
        float g = 1f + (3f * 2f) + (0.125f * 4f) + (0.375f * 8f) + (2.5f * 16f) + (0.625f * 32f) + (0.875f * 64f);
        float b = 1.125f + (1.375f * 2f) + (1.625f * 4f) + (1.75f * 8f) + (1.875f * 16f) + (2.125f * 32f);
        float a = 0.25f + (0.75f * 2f) + 4f + (1.25f * 8f) + (2f * 16f) + (-1f * 32f) + (3f * 64f);

        Drawn drawn = Draw(DrawProject, "DrawLayout", version, inputs);
        SamePixel("DrawLayout, " + version, new[] { r, g, b, a }, drawn.Pixels[0]);
    }

    /// <summary>The product of two matrices, each given by its rows.</summary>
    private static float[,] Product(float[,] left, float[,] right)
    {
        var product = new float[left.GetLength(0), right.GetLength(1)];
        for (int row = 0; row < left.GetLength(0); row++)
        {
            for (int column = 0; column < right.GetLength(1); column++)
            {
                for (int each = 0; each < right.GetLength(0); each++) product[row, column] += left[row, each] * right[each, column];
            }
        }
        return product;
    }

    private static float[,] Row(params float[] vector)
    {
        var matrix = new float[1, vector.Length];
        for (int column = 0; column < vector.Length; column++) matrix[0, column] = vector[column];
        return matrix;
    }

    private static float[,] Column(params float[] vector)
    {
        var matrix = new float[vector.Length, 1];
        for (int row = 0; row < vector.Length; row++) matrix[row, 0] = vector[row];
        return matrix;
    }

    private static double[] ByRows(float[,] matrix)
    {
        var numbers = new List<double>();
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < matrix.GetLength(1); column++) numbers.Add(matrix[row, column]);
        }
        return numbers.ToArray();
    }

    [Theory]
    [MemberData(nameof(EveryVersion))]
    public void An_element_of_a_buffer_is_read_from_where_the_metadata_says_it_lies(string version)
    {
        Inputs inputs = FullTriangle();
        inputs.Constants["Pick"] = new[] { 1.0 };

        // Three spots; the shader reads the second and the third (Pick and Pick + 1), so the first is numbers no color has.
        Dictionary<string, double[]> Spot(double from) => new()
        {
            ["Color"] = new[] { from, from + 0.125, from + 0.25 },
            ["Power"] = new[] { from + 0.375 },
            ["Pair"] = new[] { from + 0.5, from + 0.625 },
            ["Turn"] = new[] { from + 0.75, from + 0.875, from + 1, from + 1.125 },
            ["Weights"] = new[] { from + 1.25, from + 1.375 },
            ["Inner.Direction"] = new[] { from + 1.5, from + 1.625, from + 1.75 },
            ["Inner.Power"] = new[] { from + 1.875 },
            ["Inner.Color"] = new[] { from + 2, from + 2.125, from + 2.25 },
            ["Count"] = new[] { from }
        };
        inputs.Elements["Spots"] = new[] { Spot(64), Spot(2), Spot(5) };
        inputs.Elements["Points"] = new[] { 0.5, 1.5, 2.5 }.Select(from => new Dictionary<string, double[]> { [""] = new[] { from, from + 0.125, from + 0.25 } }).ToArray();
        inputs.Elements["Numbers"] = new[] { 0.75, 9, 9, 1.25 }.Select(number => new Dictionary<string, double[]> { [""] = new[] { number } }).ToArray();
        inputs.Elements["Bones"] = new[] { 0.0, 16.0 }.Select(from => new Dictionary<string, double[]> { [""] = Enumerable.Range(0, 16).Select(cell => from + (cell * 0.125)).ToArray() }).ToArray();

        // What the pixel function of DrawBuffers computes (Tests/Shaders/Draw/Shaders.cs): "spot" is the second spot, "next" the third.
        float r = 2f + (2.25f * 2f) + (2.375f * 4f) + (2.625f * 8f) + (5.125f * 16f) + (5.375f * 32f);
        float g = 2.875f + (3f * 2f) + (3.375f * 4f) + (3.875f * 8f) + (2f * 16f) + (7f * 32f) + (5f * 64f);
        float b = 1.75f + (2.5f * 2f) + (1.25f * 4f) + (0.75f * 8f);

        // A matrix by its rows: M14 is the fourth number, M41 the thirteenth, M23 the seventh.
        float a = (16f + (3 * 0.125f)) + ((16f + (12 * 0.125f)) * 2f) + ((6 * 0.125f) * 4f);

        Drawn drawn = Draw(DrawProject, "DrawBuffers", version, inputs);
        SamePixel("DrawBuffers, " + version, new[] { r, g, b, a }, drawn.Pixels[0]);
    }

    [Theory]
    [MemberData(nameof(EveryVersion))]
    public void A_matrix_has_its_rows_its_cells_and_its_products(string version)
    {
        // Numbers that are all different, so that a matrix read by its columns, or a product the wrong way round, is another color.
        var world = new float[4, 4];
        var wide = new float[3, 4];
        var tall = new float[4, 3];
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                world[row, column] = ((row * 4) + column + 1) / 4f;
                if (row < 3) wide[row, column] = ((row * 5) + (column * 3) + 2) / 8f;
                if (column < 3) tall[row, column] = ((row * 2) + (column * 7) + 1) / 8f;
            }
        }
        float[,] small = { { 0.5f, 1.5f }, { 2.5f, 3.5f } };
        float[] point = { 1f, 0.5f, 0.25f, 2f };
        float[] axis = { 0.5f, 2f, 1.5f };

        Inputs inputs = FullTriangle();
        inputs.Constants["World"] = ByRows(world);
        inputs.Constants["Wide"] = ByRows(wide);
        inputs.Constants["Tall"] = ByRows(tall);
        inputs.Constants["Small"] = ByRows(small);
        inputs.Constants["Point"] = point.Select(number => (double)number).ToArray();
        inputs.Constants["Axis"] = axis.Select(number => (double)number).ToArray();

        // What the pixel function of DrawMatrix computes (Tests/Shaders/Draw/Shaders.cs).
        float[,] rowTimes = Product(Row(point), world);
        float[,] timesColumn = Product(world, Column(point));
        float r = rowTimes[0, 0] + (rowTimes[0, 1] * 2f) + (rowTimes[0, 2] * 4f) + (rowTimes[0, 3] * 8f)
            + (timesColumn[0, 0] * 16f) + (timesColumn[1, 0] * 32f) + (timesColumn[2, 0] * 64f) + (timesColumn[3, 0] * 128f);

        float[,] widePoint = Product(wide, Column(point));
        float[,] axisWide = Product(Row(axis), wide);
        float[,] tallAxis = Product(tall, Column(axis));
        float g = widePoint[0, 0] + (widePoint[1, 0] * 2f) + (widePoint[2, 0] * 4f) + (axisWide[0, 0] * 8f) + (axisWide[0, 3] * 16f) + (tallAxis[0, 0] * 32f) + (tallAxis[3, 0] * 64f);

        float b = world[1, 2] + (wide[2, 3] * 2f) + (tall[3, 0] * 4f) + (small[1, 0] * 8f) + (small[0, 1] * 16f) + (world[1, 0] * 32f) + (world[1, 3] * 64f) + (tall[3, 1] * 128f);

        float[,] twice = Product(world, world);
        float[,] square = Product(wide, tall);
        float[,] made = { { point[0], point[1] }, { point[2], point[3] } };
        float[,] turned = Product(made, Column(1f, 2f));
        float a = twice[0, 1] + (twice[2, 0] * 2f) + (twice[3, 3] * 4f) + (square[0, 2] * 8f) + (square[2, 1] * 16f) + (turned[0, 0] * 32f) + (turned[1, 0] * 64f);

        Drawn drawn = Draw(DrawProject, "DrawMatrix", version, inputs);
        SamePixel("DrawMatrix, " + version, new[] { r, g, b, a }, drawn.Pixels[0]);
    }

    [Theory]
    [MemberData(nameof(EveryVersion))]
    public void The_rest_of_a_division_bools_a_switch_and_a_static_field_compute_what_CSharp_computes(string version)
    {
        // The constants have the values the class gives them, which the test takes from the metadata as a program does.
        Drawn drawn = Draw(DrawProject, "DrawMath", version, FullTriangle());

        // -7 % 3 is -1 and -7 / 3 is -2; -7.5 % 2 is -1.5.
        float r = -1f + (-2f * 4f) + (-1.5f * 16f);

        // true & false, true | false, true ^ false; 0xF0 >> 4 is 15, and 0xF0 & 0x30 is 48.
        float g = 0f + 2f + 4f + (15f * 8f) + 48f;

        // DrawMode.Full is the third section; then twice 0, 1 and 2.
        float b = 3f + 0f + 2f + 4f;

        // Three calls were counted, and the constant of the static class is (0.25, 0.5, 0.125).
        float a = 3f + (0.25f * 8f) + (0.5f * 4f) + (0.125f * 16f);
        SamePixel("DrawMath, " + version, new[] { r, g, b, a }, drawn.Pixels[0]);
    }

    [Theory]
    [MemberData(nameof(EveryVersion))]
    public void Values_go_from_one_stage_to_the_other_and_two_textures_give_two_colors(string version)
    {
        Inputs inputs = FullTriangle();
        inputs.Constants["Shift"] = new[] { 1.0, 2.0, 3.0 };
        inputs.Constants["Tint"] = new[] { 2.0, 0.5, 4.0, 1.0 };
        inputs.Constants["Gain"] = new[] { 0.5 };
        inputs.Textures["Diffuse"] = new byte[] { 51, 102, 204, 255 };
        inputs.Textures["Detail"] = new byte[] { 255, 0, 153, 255 };

        Drawn drawn = Draw(DrawProject, "DrawStages", version, inputs);

        // The color of the vertex times the tint, times the first texture.
        float[] color = { 0.5f * 2f, 1f * 0.5f, 0.25f * 4f, 1f * 1f };
        float[] diffuse = { 51 / 255f, 102 / 255f, 204 / 255f, 1f };
        SamePixel("DrawStages, the first color, " + version, color.Zip(diffuse, (left, right) => left * right).ToArray(), drawn.Pixels[0]);

        // The second texture times the gain, and the texture coordinates moved by the shift.
        float[] detail = { 1f, 0f, 153 / 255f, 1f };
        float[] moved = { 0.25f + 1f, 0.75f + 2f, 1f + 3f, 1f };
        SamePixel("DrawStages, the second color, " + version, detail.Zip(moved, (left, right) => (left * 0.5f) + right).ToArray(), drawn.Pixels[1]);
    }

    // ---------------------------------------------------------------------------------------------
    // A patch
    // ---------------------------------------------------------------------------------------------

    /// <summary>The versions with a domain function, which MSL 1.2 is the first to have.</summary>
    // ---------------------------------------------------------------------------------------------
    // Mesh and object functions
    // ---------------------------------------------------------------------------------------------

    /// <summary>The versions with mesh functions.</summary>
    public static IEnumerable<TheoryDataRow<string>> MeshVersions()
    {
        return MetalVersion.All.Where(version => version.IsAtLeast(3, 0)).Select(version => new TheoryDataRow<string>(version.Name));
    }

    /// <summary>Every shader with a mesh function of the test projects, in the first version with mesh functions.</summary>
    public static IEnumerable<TheoryDataRow<string, string>> MeshShaders()
    {
        foreach (string project in new[] { "Mesh", "MeshDraw" })
        {
            foreach (MetalShaderOutput shader in MetalTestEnvironment.Emit(project, "msl-3.0").Shaders) yield return new TheoryDataRow<string, string>(project, shader.Name);
        }
    }

    /// <summary>
    /// Metal makes a mesh render pipeline of every shader with a mesh function, with the
    /// threads of a group and the size of what the object function hands on that the file of
    /// the shader says, one group of it runs under the checks of Metal, and what Metal reports
    /// about the object, the mesh and the fragment function is what the metadata says.
    /// </summary>
    [Theory]
    [MemberData(nameof(MeshShaders))]
    public void Metal_makes_a_mesh_pipeline_of_every_shader_with_a_mesh_function_and_reports_what_the_metadata_says(string project, string shader)
    {
        const string version = "msl-3.0";
        Drawn drawn = Draw(project, shader, version, new Inputs { Defaults = true });
        Assert.NotEqual("", drawn.Device);
        Assert.NotEmpty(drawn.Pixels);
        SameAsMetadata(project, shader, version, drawn);

        // The pipeline runs groups of as many threads as the functions say.
        ShaderMetadata metadata = MetalTestEnvironment.Binary(project, shader, version).Metadata;
        Assert.True(metadata.TryGetStage(ShaderStage.Mesh, out ShaderStageInfo mesh));
        Assert.Equal(mesh.GroupSizeX * mesh.GroupSizeY * mesh.GroupSizeZ, drawn.MeshThreads);
        if (metadata.TryGetStage(ShaderStage.Amplification, out ShaderStageInfo amplification)) Assert.Equal(amplification.GroupSizeX * amplification.GroupSizeY * amplification.GroupSizeZ, drawn.ObjectThreads);
    }

    /// <summary>
    /// The shaders of Tests/Shaders/MeshDraw. No vertex is given to them: the three threads of
    /// one group of the mesh function each write a corner of a triangle that lies five units
    /// to the left of the target and move it back by a constant of a constant buffer. In Draw
    /// an object function runs first (the amplification function of the C#): it reads the tint
    /// of the buffer and a loose constant and hands both to the mesh function with a number,
    /// and the mesh function writes two values for the primitive, which the pixel function
    /// reads beside the color of a vertex. Alone is the mesh function without one. Without the
    /// shift the triangle lies beside the target, and nothing is drawn.
    /// </summary>
    [Theory]
    [MemberData(nameof(MeshVersions))]
    public void A_mesh_function_draws_what_the_shader_computes(string version)
    {
        // Every number is a small multiple of 1/8, so a product is exact.
        float[] tint = { 0.5f, 2f, 1f, 1f };
        Inputs Scene(float moved)
        {
            var inputs = new Inputs { Defaults = true };
            inputs.Constants["Frame.Shift"] = new double[] { moved, 0, 0, 0 };
            inputs.Constants["Frame.Tint"] = tint.Select(number => (double)number).ToArray();
            return inputs;
        }

        // What the shaders compute, from their C# alone. The two loose constants keep the values the class gives them. One group runs,
        // the group 0, and the thread 1 of it writes the primitive: its number is what the object function handed on (the group and 5),
        // the thread and the group in Draw, and 3 in Alone.
        float[] vertexColor = { 1f, 0.5f, 1f, 1f };
        const float scale = 0.5f, fade = 0.5f;
        float red = vertexColor[0] * tint[0];
        float green = vertexColor[1] * tint[1] * scale * fade;
        float[] draw = { red, green, (0f + 5f + 1f + 0f) / 8f, 1f };
        float[] alone = { red, green, 3f / 8f, 1f };
        Assert.Equal(new[] { 0.5f, 0.25f, 0.75f, 1f }, draw);
        Assert.Equal(new[] { 0.5f, 0.25f, 0.375f, 1f }, alone);

        SamePixel($"Draw, {version}", draw, Draw("MeshDraw", "Draw", version, Scene(5f)).Pixels[0]);
        SamePixel($"Alone, {version}", alone, Draw("MeshDraw", "Alone", version, Scene(5f)).Pixels[0]);

        // The color of a target nothing was drawn into, which the program that draws clears it with.
        float[] nothing = { -1f, -2f, -3f, -4f };
        SamePixel($"Draw without the shift, {version}", nothing, Draw("MeshDraw", "Draw", version, Scene(0f)).Pixels[0]);
        SamePixel($"Alone without the shift, {version}", nothing, Draw("MeshDraw", "Alone", version, Scene(0f)).Pixels[0]);
    }

    public static IEnumerable<TheoryDataRow<string>> PatchVersions()
    {
        return MetalVersion.All.Where(version => version.IsAtLeast(1, 2)).Select(version => new TheoryDataRow<string>(version.Name));
    }

    /// <summary>
    /// The shaders of Tests/Shaders/TessellationDraw. The patch lies five units to the left of
    /// the target, and only the domain function moves its vertices there, by a constant of a
    /// constant buffer. The pixel function makes a color of what the domain function returned
    /// and halves the blue number on the back of a triangle.
    ///
    /// The corners turn clockwise as Metal sees the target, which is the front of a triangle
    /// unless a program says otherwise: Plain, which does not tessellate, shows that. The
    /// triangles of a patch turn the way a program tells the pipeline
    /// (tessellationOutputWindingOrder), and the word of Metal means what the word of OpenGL
    /// means, which is the opposite of the one of Direct3D and Vulkan: with
    /// MTLWindingCounterClockwise the triangles turn as the control points of the patch do
    /// where the domain function places a vertex by its weights, which is what
    /// OutputTopology.TriangleCW is on the other targets, and with MTLWindingClockwise, which a
    /// pipeline has when a program says nothing, they turn the other way.
    /// </summary>
    [Theory]
    [MemberData(nameof(PatchVersions))]
    public void A_domain_function_draws_the_triangles_of_a_patch(string version)
    {
        // Every number is a small multiple of 1/16, so a product is exact.
        float[] vertexColor = { 1f, 0.5f, 1f, 1f };
        float[] tint = { 0.25f, 2f, 1f, 1f };
        const float shift = 5f, level = 2f, lift = 0.375f;
        // Lower left, upper left, lower right; and the corners of the target for a patch of four: lower left, upper left, upper right, lower right.
        float[] triangle = { -1f - shift, -1f, 0.5f, -1f - shift, 3f, 0.5f, 3f - shift, -1f, 0.5f };
        float[] square = { -1f - shift, -1f, 0.5f, -1f - shift, 1f, 0.5f, 1f - shift, 1f, 0.5f, 1f - shift, -1f, 0.5f };

        Inputs Scene(float[] corners, float moved)
        {
            var inputs = new Inputs { Defaults = true };
            inputs.Vertex["Position"] = corners;
            inputs.Vertex["Color"] = vertexColor;
            inputs.Constants["Frame.Shift"] = new double[] { moved, 0, 0, 0 };
            inputs.Constants["Frame.Tint"] = tint.Select(number => (double)number).ToArray();
            inputs.Constants["Frame.Level"] = new double[] { level };
            inputs.Constants["Frame.Lift"] = new double[] { lift };
            return inputs;
        }

        // What the shaders compute, from their C# alone. The two loose constants keep the values of the class, and the one patch is the patch 0.
        const float scale = 0.5f, fade = 2f, patch = 0f;
        float red = vertexColor[0] * tint[0];
        float green = vertexColor[1] * tint[1];
        float[] Color(float weight, float blue, bool front) => new[] { red, green * weight * fade, blue * (front ? 1f : 0.5f), 1f };
        float[] plain = Color(scale * 0.75f, lift + 0.25f, front: true);
        const string project = "TessellationDraw";

        // A triangle that turns clockwise shows its front.
        SamePixel("Plain, " + version, plain, Draw(project, "Plain", version, Scene(triangle, shift)).Pixels[0]);

        // The same triangle as a patch: with every division, and whatever the factors are, the pixel in the middle is of a
        // triangle that turns as the patch does, or the other way where the program says so.
        foreach ((float[]? factors, string? partition) in new[] { (null, null), (new[] { 3f, 4f, 5f, 2f }, "integer"), (new[] { 2.5f, 3.5f, 1.5f, 4.5f }, "odd"), (new[] { 2.5f, 3.5f, 1.5f, 4.5f }, "even"), (new[] { 2f, 4f, 8f, 4f }, "pow2") })
        {
            foreach ((string? winding, bool front) in new[] { ((string?)null, false), ("cw", false), ("ccw", true) })
            {
                Inputs inputs = Scene(triangle, shift);
                inputs.Factors = factors;
                inputs.Partition = partition;
                inputs.Winding = winding;
                Drawn drawn = Draw(project, "Draw", version, inputs);
                Assert.Equal(("triangle", 3), (drawn.PatchShape, drawn.PatchControlPoints));
                SamePixel($"Draw, {version}, {partition ?? "no"} partition, {winding ?? "no"} winding", Color(scale * level * 0.25f, lift + patch + 0.25f, front), drawn.Pixels[0]);
            }
        }

        // A patch of four control points, which is the target.
        foreach ((string winding, bool front) in new[] { ("cw", false), ("ccw", true) })
        {
            Inputs inputs = Scene(square, shift);
            inputs.Factors = new[] { 2f, 3f, 4f, 5f, 3f, 2f };
            inputs.Winding = winding;
            Drawn drawn = Draw(project, "Squares", version, inputs);
            Assert.Equal(("quad", 4), (drawn.PatchShape, drawn.PatchControlPoints));
            SamePixel($"Squares, {version}, {winding}", Color(scale * level * 0.125f, lift + 0.5f, front), drawn.Pixels[0]);
        }

        // Without the shift the patch stays beside the target, and the pixel keeps the color the target was cleared with.
        Assert.Equal(new[] { -1f, -2f, -3f, -4f }, Draw(project, "Draw", version, Scene(triangle, 0f)).Pixels[0]);
        Assert.Equal(new[] { -1f, -2f, -3f, -4f }, Draw(project, "Squares", version, Scene(square, 0f)).Pixels[0]);

        // The colors are (0.25, 0.75, 0.625) for Plain, (0.25, 0.5, 0.625) for Draw and (0.25, 0.25, 0.875) for Squares on the front.
        Assert.Equal(new[] { 0.25f, 0.75f, 0.625f, 1f }, plain);
        Assert.Equal(new[] { 0.25f, 0.5f, 0.625f, 1f }, Color(scale * level * 0.25f, lift + patch + 0.25f, front: true));
        Assert.Equal(new[] { 0.25f, 0.25f, 0.875f, 1f }, Color(scale * level * 0.125f, lift + 0.5f, front: true));
    }

    [Fact]
    public void The_Simple_shader_draws_the_texture_times_the_color_faded_to_its_tint()
    {
        Inputs inputs = FullTriangle();
        inputs.Constants["WorldViewProjection"] = new double[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 };
        inputs.Textures["Diffuse"] = new byte[] { 51, 102, 204, 255 };

        // Tint and Fade have the values of the class: (1, 0.5, 0.25, 1) and 0.25.
        Drawn drawn = Draw("Simple", "Simple", MetalTestEnvironment.VersionName, inputs);
        float[] color = { (51 / 255f) * 0.5f, (102 / 255f) * 1f, (204 / 255f) * 0.25f, 1f };
        float[] tint = { 1f, 0.5f, 0.25f, 1f };
        SamePixel("Simple", color.Zip(tint, (from, to) => from + ((to - from) * 0.25f)).ToArray(), drawn.Pixels[0]);
    }

    [Fact]
    public void A_position_moved_off_the_target_draws_nothing()
    {
        // The matrix is a program's own: one that moves every corner to the right of the target leaves the color the target was cleared with.
        Inputs inputs = FullTriangle();
        inputs.Constants["WorldViewProjection"] = new double[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 10, 0, 0, 1 };
        Drawn drawn = Draw("Simple", "Simple", MetalTestEnvironment.VersionName, inputs);
        Assert.Equal(new[] { -1f, -2f, -3f, -4f }, drawn.Pixels[0]);
    }
}
