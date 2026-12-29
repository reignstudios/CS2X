using System.Text;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What a SPIR-V module says of itself, read from its words: its entry points, its
/// capabilities, the set, the binding and the location of each variable, and where the members
/// of its structs lie. It is the compiled stage of a shader for Vulkan, so the tests compare
/// the metadata of a shader with it, and not with the rules the metadata was computed with.
///
/// It reads the instructions the tests need and passes over every other. The numbers are
/// those of the SPIR-V specification (section 3, "Binary Form").
/// </summary>
internal sealed class SpirvModule
{
    public const uint Magic = 0x07230203;

    public const int ExecutionModelVertex = 0;
    public const int ExecutionModelTessellationControl = 1;
    public const int ExecutionModelTessellationEvaluation = 2;
    public const int ExecutionModelGeometry = 3;
    public const int ExecutionModelFragment = 4;
    public const int ExecutionModelCompute = 5;

    // The stages of SPV_EXT_mesh_shader: an amplification function is a task stage.
    public const int ExecutionModelTask = 5364;
    public const int ExecutionModelMesh = 5365;

    /// <summary>What kind of stage the module of a stage of a shader is.</summary>
    public static int ExecutionModelOf(CS2X.Shaders.ShaderStage stage) => stage switch
    {
        CS2X.Shaders.ShaderStage.Vertex => ExecutionModelVertex,
        CS2X.Shaders.ShaderStage.Pixel => ExecutionModelFragment,
        CS2X.Shaders.ShaderStage.Compute => ExecutionModelCompute,
        CS2X.Shaders.ShaderStage.Geometry => ExecutionModelGeometry,
        CS2X.Shaders.ShaderStage.Mesh => ExecutionModelMesh,
        CS2X.Shaders.ShaderStage.Amplification => ExecutionModelTask,
        CS2X.Shaders.ShaderStage.Hull => ExecutionModelTessellationControl,
        CS2X.Shaders.ShaderStage.Domain => ExecutionModelTessellationEvaluation,
        // The stages of ray tracing (SPV_KHR_ray_tracing).
        CS2X.Shaders.ShaderStage.RayGeneration => 5313,
        CS2X.Shaders.ShaderStage.Intersection => 5314,
        CS2X.Shaders.ShaderStage.AnyHit => 5315,
        CS2X.Shaders.ShaderStage.ClosestHit => 5316,
        CS2X.Shaders.ShaderStage.Miss => 5317,
        CS2X.Shaders.ShaderStage.Callable => 5318,
        _ => throw new ArgumentOutOfRangeException(nameof(stage))
    };

    // The formats of an image the tests know (section 3.11 of the specification, "Image Format").
    public const int FormatUnknown = 0;
    public const int FormatRgba32f = 1;
    public const int FormatRgba16f = 2;
    public const int FormatR32f = 3;
    public const int FormatRgba8 = 4;
    public const int FormatRgba8Snorm = 5;
    public const int FormatRgba32i = 21;
    public const int FormatRgba16i = 22;
    public const int FormatRgba8i = 23;
    public const int FormatR32i = 24;
    public const int FormatRgba32ui = 30;
    public const int FormatRgba16ui = 31;
    public const int FormatRgba8ui = 32;
    public const int FormatR32ui = 33;

    public const int CapabilityFloat64 = 10;
    public const int CapabilityInt64 = 11;
    public const int CapabilityMeshShading = 5283;

    private const int StorageInput = 1;
    private const int StorageOutput = 3;

    private const int DecorationBuiltIn = 11;
    private const int DecorationArrayStride = 6;
    private const int DecorationLocation = 30;
    private const int DecorationBinding = 33;
    private const int DecorationPerPrimitive = 5271;
    private const int DecorationDescriptorSet = 34;
    private const int DecorationOffset = 35;

    private readonly Dictionary<uint, string> _names = new();
    private readonly Dictionary<(uint Type, int Member), string> _memberNames = new();
    private readonly Dictionary<(uint Target, int Decoration), int> _decorations = new();
    private readonly Dictionary<(uint Type, int Member), int> _memberOffsets = new();
    private readonly Dictionary<uint, uint[]> _structs = new();
    private readonly Dictionary<uint, (uint Element, uint Length)> _arrays = new();
    private readonly Dictionary<uint, uint> _runtimeArrays = new();
    private readonly Dictionary<uint, uint> _pointers = new();
    private readonly Dictionary<uint, uint> _constants = new();
    private readonly HashSet<uint> _builtInBlocks = new();
    private readonly Dictionary<uint, (int Sampled, int Format)> _images = new();
    private readonly List<(uint Id, uint Type, int Storage)> _variables = new();

    /// <summary>The entry points: what kind of stage each is (<see cref="ExecutionModelVertex"/>) and its name.</summary>
    public List<(int Model, string Name)> EntryPoints { get; } = new();

    public HashSet<int> Capabilities { get; } = new();

    /// <summary>The threads of one group of a compute stage in each of three directions (the execution mode LocalSize), or null.</summary>
    public (int X, int Y, int Z)? LocalSize { get; private set; }

    // The execution modes of the tessellation stages (section 3.6 of the specification, "Execution Mode"): how the
    // edges of a patch are divided, which way round its triangles go, points in place of them, and the shape of the patch
    // (a triangle is ModeTriangles, as for a geometry stage).
    public const int ModeSpacingEqual = 1;
    public const int ModeSpacingFractionalEven = 2;
    public const int ModeSpacingFractionalOdd = 3;
    public const int ModeVertexOrderCw = 4;
    public const int ModeVertexOrderCcw = 5;
    public const int ModePointMode = 10;
    public const int ModeQuads = 24;
    public const int ModeIsolines = 25;

    // The execution modes of a geometry stage.
    public const int ModeInputPoints = 19;
    public const int ModeInputLines = 20;
    public const int ModeInputLinesAdjacency = 21;
    public const int ModeTriangles = 22;
    public const int ModeInputTrianglesAdjacency = 23;
    public const int ModeOutputPoints = 27;
    public const int ModeOutputLineStrip = 28;
    public const int ModeOutputTriangleStrip = 29;

    /// <summary>The execution modes of the stage that are a word alone: what a geometry stage reads (<see cref="ModeTriangles"/>) and what it writes (<see cref="ModeOutputTriangleStrip"/>).</summary>
    public HashSet<int> Modes { get; } = new();

    /// <summary>The most vertices one run of a geometry stage or one group of a mesh stage writes, or the control points a hull stage leaves a patch with (the execution mode OutputVertices), or null.</summary>
    public int? OutputVertices { get; private set; }

    // The execution modes of a mesh stage (SPV_EXT_mesh_shader): what it writes, and the most primitives one group writes.
    public const int ModeOutputLinesOfMesh = 5269;
    public const int ModeOutputTrianglesOfMesh = 5298;

    /// <summary>The most primitives one group of a mesh stage writes (the execution mode OutputPrimitivesEXT), or null.</summary>
    public int? OutputPrimitives { get; private set; }

    /// <summary>The version of SPIR-V the module is written in, as its second word has it: 0x00010500 is SPIR-V 1.5.</summary>
    public uint Version { get; }

    public SpirvModule(byte[] code)
    {
        Assert.True(code.Length >= 20 && code.Length % 4 == 0, $"a SPIR-V module is words of 4 bytes, and this one has {code.Length} bytes");
        var words = new uint[code.Length / 4];
        Buffer.BlockCopy(code, 0, words, 0, code.Length);
        Assert.Equal(Magic, words[0]);
        Version = words[1];

        for (int at = 5; at < words.Length;)
        {
            int count = (int)(words[at] >> 16);
            int opcode = (int)(words[at] & 0xFFFF);
            Assert.True(count > 0 && at + count <= words.Length, $"the instruction at word {at} has {count} words");
            ReadOnlySpan<uint> operands = words.AsSpan(at + 1, count - 1);
            switch (opcode)
            {
                case 5: // OpName
                    _names[operands[0]] = Text(operands.Slice(1), out _);
                    break;
                case 6: // OpMemberName
                    _memberNames[(operands[0], (int)operands[1])] = Text(operands.Slice(2), out _);
                    break;
                case 15: // OpEntryPoint
                    EntryPoints.Add(((int)operands[0], Text(operands.Slice(2), out _)));
                    break;
                case 16: // OpExecutionMode
                    if (operands[1] == 17) LocalSize = ((int)operands[2], (int)operands[3], (int)operands[4]); // LocalSize
                    else if (operands[1] == 26) OutputVertices = (int)operands[2]; // OutputVertices
                    else if (operands[1] == 5270) OutputPrimitives = (int)operands[2]; // OutputPrimitivesEXT
                    else Modes.Add((int)operands[1]);
                    break;
                case 17: // OpCapability
                    Capabilities.Add((int)operands[0]);
                    break;
                case 25: // OpTypeImage: the type of what is read, the dimension, depth, arrayed, multisampled, sampled, the format
                    _images[operands[0]] = ((int)operands[6], (int)operands[7]);
                    break;
                case 28: // OpTypeArray
                    _arrays[operands[0]] = (operands[1], operands[2]);
                    break;
                case 29: // OpTypeRuntimeArray
                    _runtimeArrays[operands[0]] = operands[1];
                    break;
                case 30: // OpTypeStruct
                    _structs[operands[0]] = operands.Slice(1).ToArray();
                    break;
                case 32: // OpTypePointer
                    _pointers[operands[0]] = operands[2];
                    break;
                case 43: // OpConstant
                    _constants[operands[1]] = operands[2];
                    break;
                case 59: // OpVariable
                    _variables.Add((operands[1], operands[0], (int)operands[2]));
                    break;
                case 71: // OpDecorate
                    _decorations[(operands[0], (int)operands[1])] = operands.Length > 2 ? (int)operands[2] : 0;
                    break;
                case 72: // OpMemberDecorate
                    if ((int)operands[2] == DecorationOffset) _memberOffsets[(operands[0], (int)operands[1])] = (int)operands[3];
                    if ((int)operands[2] == DecorationBuiltIn) _builtInBlocks.Add(operands[0]);
                    break;
            }
            at += count;
        }
    }

    private static string Text(ReadOnlySpan<uint> words, out int length)
    {
        var bytes = new List<byte>();
        length = 0;
        foreach (uint word in words)
        {
            length++;
            for (int shift = 0; shift < 32; shift += 8)
            {
                byte each = (byte)(word >> shift);
                if (each == 0) return Encoding.UTF8.GetString(bytes.ToArray());
                bytes.Add(each);
            }
        }
        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    private int? Decoration(uint id, int decoration) => _decorations.TryGetValue((id, decoration), out int value) ? value : null;

    /// <summary>
    /// The name of a variable. A uniform block of GLSL that has no instance name is a variable
    /// without a name in the module of glslang, so it goes by the name of its block, which is
    /// the name of the struct it points to.
    /// </summary>
    private string NameOf(uint id, uint pointer)
    {
        if (_names.TryGetValue(id, out string? name) && name.Length > 0) return name;
        return _pointers.TryGetValue(pointer, out uint type) && _names.TryGetValue(type, out string? block) ? block : "";
    }

    /// <summary>Everything the module binds: the name of each variable with a binding, its descriptor set and its binding.</summary>
    public Dictionary<string, (int Set, int Binding)> Bindings()
    {
        var bindings = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
        foreach ((uint id, uint pointer, int _) in _variables)
        {
            if (Decoration(id, DecorationBinding) is not int binding) continue;
            Assert.True(Decoration(id, DecorationDescriptorSet) is int, $"'{NameOf(id, pointer)}' has a binding and no descriptor set");
            bindings.Add(NameOf(id, pointer), (Decoration(id, DecorationDescriptorSet)!.Value, binding));
        }
        return bindings;
    }

    /// <summary>
    /// The textures a stage writes (storage images: an image that is used without a sampler),
    /// each by its binding with the format of its texels (<see cref="FormatRgba32f"/>). By the
    /// binding and not by a name: a module that was compiled with optimization has no names.
    /// </summary>
    public Dictionary<int, int> StorageImages()
    {
        var images = new Dictionary<int, int>();
        foreach ((uint id, uint pointer, int _) in _variables)
        {
            if (!_pointers.TryGetValue(pointer, out uint type) || !_images.TryGetValue(type, out (int Sampled, int Format) image) || image.Sampled != 2) continue;
            images.Add(Decoration(id, DecorationBinding) ?? throw new InvalidOperationException("an image that is written has no binding"), image.Format);
        }
        return images;
    }

    /// <summary>The variables with a location that are one for a whole primitive (the decoration PerPrimitiveEXT): what a mesh stage writes for a primitive, and what a pixel stage reads of it.</summary>
    public HashSet<string> PerPrimitive()
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach ((uint id, uint _, int _) in _variables)
        {
            if (Decoration(id, DecorationPerPrimitive) != null && Decoration(id, DecorationLocation) != null) names.Add(_names[id]);
        }
        return names;
    }

    /// <summary>What the stage reads: the name of each variable with a location ("in.var.TEXCOORD0"), and the location.</summary>
    public Dictionary<string, int> Inputs() => Located(StorageInput);

    /// <summary>What the stage writes: the name of each variable with a location ("out.var.SV_Target0"), and the location.</summary>
    public Dictionary<string, int> Outputs() => Located(StorageOutput);

    private Dictionary<string, int> Located(int storage)
    {
        var located = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach ((uint id, uint pointer, int variableStorage) in _variables)
        {
            if (variableStorage != storage) continue;
            if (Decoration(id, DecorationLocation) is int location)
            {
                located.Add(_names[id], location);
            }
            else
            {
                // A variable a stage reads or writes has a location, or it is a value of the API itself:
                // by itself, or as a member of the block GLSL has for them ("gl_PerVertex" with "gl_Position").
                // A geometry stage reads that block once for each vertex of its primitive: "gl_in" is an array of it.
                bool builtIn = Decoration(id, DecorationBuiltIn) is int
                    || (_pointers.TryGetValue(pointer, out uint block) && (_builtInBlocks.Contains(block) || (_arrays.TryGetValue(block, out (uint Element, uint Length) each) && _builtInBlocks.Contains(each.Element))));
                Assert.True(builtIn, $"'{_names.GetValueOrDefault(id)}' has neither a location nor is it a value of Vulkan");
            }
        }
        return located;
    }

    /// <summary>
    /// The members of the buffer a variable is, each named by the path to it and with where it
    /// starts in the buffer: "World" 0, "Lamp.Color" 80, "Lights[2].Power" 108. A member that
    /// is a struct is its members; an array of structs is every element; any other array is
    /// one member, with the offset of its first element.
    /// </summary>
    public Dictionary<string, int> Members(string variable)
    {
        (uint id, uint pointer, int _) = Assert.Single(_variables, each => NameOf(each.Id, each.Type) == variable);
        var members = new Dictionary<string, int>(StringComparer.Ordinal);
        AddMembers(_pointers[pointer], "", 0, members);
        return members;
    }

    /// <summary>
    /// The elements of a buffer of elements, which is a block whose one member is an array
    /// without a length: how far one element is from the next, and where each value of an
    /// element lies in it, by the path to it ("Inside.Color"; "" for an element that is one
    /// value). Null for a variable that is no such buffer.
    /// </summary>
    public Dictionary<string, int>? Elements(string variable, out int stride)
    {
        stride = 0;
        (uint id, uint pointer, int _) = Assert.Single(_variables, each => NameOf(each.Id, each.Type) == variable);
        if (!_structs.TryGetValue(_pointers[pointer], out uint[]? fields) || fields.Length != 1 || !_runtimeArrays.TryGetValue(fields[0], out uint element)) return null;
        stride = Decoration(fields[0], DecorationArrayStride) ?? throw new InvalidOperationException($"the elements of '{variable}' have no stride");
        var members = new Dictionary<string, int>(StringComparer.Ordinal);
        if (_structs.ContainsKey(element)) AddMembers(element, "", 0, members);
        else members.Add("", 0);
        return members;
    }

    private void AddMembers(uint type, string path, int start, Dictionary<string, int> members)
    {
        uint[] fields = _structs[type];
        for (int i = 0; i < fields.Length; i++)
        {
            string name = path + _memberNames[(type, i)];
            int offset = start + _memberOffsets[(type, i)];
            uint field = fields[i];
            if (_structs.ContainsKey(field))
            {
                AddMembers(field, name + ".", offset, members);
            }
            else if (_arrays.TryGetValue(field, out (uint Element, uint Length) array) && _structs.ContainsKey(array.Element))
            {
                int stride = Decoration(field, DecorationArrayStride) ?? throw new InvalidOperationException($"the array '{name}' has no stride");
                for (int element = 0; element < (int)_constants[array.Length]; element++) AddMembers(array.Element, $"{name}[{element}].", offset + element * stride, members);
            }
            else
            {
                members.Add(name, offset);
            }
        }
    }
}
