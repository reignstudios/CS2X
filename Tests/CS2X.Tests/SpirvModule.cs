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
    public const int ExecutionModelFragment = 4;

    public const int CapabilityFloat64 = 10;
    public const int CapabilityInt64 = 11;

    private const int StorageInput = 1;
    private const int StorageOutput = 3;

    private const int DecorationBuiltIn = 11;
    private const int DecorationArrayStride = 6;
    private const int DecorationLocation = 30;
    private const int DecorationBinding = 33;
    private const int DecorationDescriptorSet = 34;
    private const int DecorationOffset = 35;

    private readonly Dictionary<uint, string> _names = new();
    private readonly Dictionary<(uint Type, int Member), string> _memberNames = new();
    private readonly Dictionary<(uint Target, int Decoration), int> _decorations = new();
    private readonly Dictionary<(uint Type, int Member), int> _memberOffsets = new();
    private readonly Dictionary<uint, uint[]> _structs = new();
    private readonly Dictionary<uint, (uint Element, uint Length)> _arrays = new();
    private readonly Dictionary<uint, uint> _pointers = new();
    private readonly Dictionary<uint, uint> _constants = new();
    private readonly HashSet<uint> _builtInBlocks = new();
    private readonly List<(uint Id, uint Type, int Storage)> _variables = new();

    /// <summary>The entry points: what kind of stage each is (<see cref="ExecutionModelVertex"/>) and its name.</summary>
    public List<(int Model, string Name)> EntryPoints { get; } = new();

    public HashSet<int> Capabilities { get; } = new();

    public SpirvModule(byte[] code)
    {
        Assert.True(code.Length >= 20 && code.Length % 4 == 0, $"a SPIR-V module is words of 4 bytes, and this one has {code.Length} bytes");
        var words = new uint[code.Length / 4];
        Buffer.BlockCopy(code, 0, words, 0, code.Length);
        Assert.Equal(Magic, words[0]);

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
                case 17: // OpCapability
                    Capabilities.Add((int)operands[0]);
                    break;
                case 28: // OpTypeArray
                    _arrays[operands[0]] = (operands[1], operands[2]);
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
                bool builtIn = Decoration(id, DecorationBuiltIn) is int || (_pointers.TryGetValue(pointer, out uint block) && _builtInBlocks.Contains(block));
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
