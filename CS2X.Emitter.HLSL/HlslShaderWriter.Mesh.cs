using System.Globalization;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// The mesh function and the amplification function of a shader.
///
/// A mesh function is run in groups of threads, and one group writes the vertices and the
/// primitives of one small mesh, which go to the pixel function: it stands in place of every
/// function in front of the pixel function. In HLSL its parameters say what each is ("out
/// vertices", "out indices", "out primitives", "in payload"), and the C# says the same by the
/// types: an array of a struct marked [VertexOutPixelIn], an array of UInt3 or UInt2, an array
/// of a struct marked [PerPrimitive], and a struct.
///
/// An amplification function runs in front of it and says how many groups of the mesh
/// function run. What it hands the mesh function is a variable the threads of its group share
/// ("groupshared"), which the C# has as a parameter that is passed with "ref": dxc compiles
/// DispatchMesh for Vulkan only with such a variable.
/// </summary>
internal sealed partial class HlslShaderWriter
{
    private Function? _mesh;
    private Function? _amplification;
    private IRMethod? _meshMethod;

    /// <summary>The method that is marked [Mesh], which an override need not repeat the attributes of.</summary>
    private IRMethod? _meshMarked;

    private IRMethod? _amplificationMethod;

    /// <summary>The method that is marked [Amplification], which an override need not repeat the attributes of.</summary>
    private IRMethod? _amplificationMarked;

    /// <summary>The threads of one group of the mesh function and of the amplification function, in each of three directions.</summary>
    private readonly int[] _meshGroupSize = new int[3];

    private readonly int[] _amplificationGroupSize = new int[3];

    /// <summary>The parameters of the mesh function that are what it writes, and how many elements each has.</summary>
    private IRParameter? _meshVertices;

    private IRParameter? _meshIndices;
    private IRParameter? _meshPrimitives;
    private int _meshVertexCount;
    private int _meshPrimitiveCount;

    /// <summary>True for a mesh function that writes lines (an array of UInt2), false for triangles (UInt3).</summary>
    private bool _meshLines;

    /// <summary>What the amplification function hands the mesh function: the parameter of each, the struct, and its bytes.</summary>
    private IRParameter? _meshPayload;

    private IRParameter? _amplificationPayload;
    private IRType? _payloadType;
    private int _payloadSize;

    /// <summary>The variable the threads of a group of the amplification function share, which DispatchMesh hands on.</summary>
    private string? _payloadName;

    /// <summary>The semantics of what the mesh function writes for a whole primitive.</summary>
    private readonly HashSet<string> _perPrimitive = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The most threads a group of a mesh or an amplification function has, the most vertices and primitives a group of a mesh function writes, and the most bytes an amplification function hands on: what Direct3D takes, and what Vulkan promises every device with mesh shaders.</summary>
    private const int MeshThreads = 128;

    private const int MeshElements = 256;
    private const int PayloadBytes = 16384;

    private static string SemanticKey(Semantic semantic) => semantic.Name + "#" + semantic.Index.ToString(CultureInfo.InvariantCulture);

    /// <summary>The semantic of a parameter that is a number a thread is told, or null for a parameter that is none.</summary>
    private string? ThreadSemanticOf(IRParameter parameter, IRMethod method, IRMethod? marked, string words)
    {
        IReadOnlyList<IRAttribute> attributes = AttributesOf(parameter, marked);
        foreach ((string attribute, string semantic, bool isNumber) in ThreadValues)
        {
            if (!Has(attributes, attribute)) continue;
            bool right = parameter.RefKind == IRRefKind.None && HlslLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix
                && (isNumber ? type.IsScalar : type.Columns == 3);
            if (!right) throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is [{attribute}], which is a {(isNumber ? "uint" : "UInt3")} that is passed by value.");
            return semantic;
        }
        return null;
    }

    private void ReadGroup(IRMethod method, IRMethod marked, string attributeName, string words, int[] size)
    {
        IRAttribute attribute = Attribute(marked.Attributes, attributeName)!;
        for (int i = 0; i < 3; i++) size[i] = attribute.Int32(i);
        string written = $"[{attributeName}({size[0]}, {size[1]}, {size[2]})]";
        long threads = (long)size[0] * size[1] * size[2];
        if (size.Any(each => each < 1))
        {
            throw Error($"the {words} '{method.Name}' has {written}, a group without threads: the three numbers are the threads of a group in each direction, 1 at least.");
        }
        if (threads > MeshThreads)
        {
            throw Error($"the {words} '{method.Name}' has {written}, a group of {threads} threads. A group of {A(words)} has {MeshThreads} threads at most.");
        }
    }

    /// <summary>The bytes of a value an amplification function hands on, as Direct3D counts them: its numbers one after the other.</summary>
    private int PayloadSizeOf(IRType type, int arrayLength, string name)
    {
        int count = Math.Max(1, arrayLength);
        if (HlslLayout.TryValueType(type, out ShaderValueType value)) return value.ComponentCount * value.ScalarSize * count;
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"'{name}' has the type '{type.FullName}', which what an amplification function hands the mesh function cannot be made of: it is a struct of numbers, vectors, matrices, and arrays and structs of those.");
        }
        int size = 0;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            size += PayloadSizeOf(memberType, length, name + "." + member.Name);
        }
        return size * count;
    }

    /// <summary>
    /// The mesh function and the amplification function: the version has them (HLSL 6.5 is the
    /// first), the graphics API has them (Direct3D 12, and Vulkan from 1.2 on, for which dxc
    /// writes them) and the build names the extension of the API, since a device runs them
    /// only where it has mesh shaders; and the two functions say what each of their parameters is.
    /// </summary>
    private void ReadMesh()
    {
        IRMethod mesh = _meshMethod!;
        if (!_version.IsAtLeast(6, 5))
        {
            throw Error($"it has a mesh function ('{mesh.Name}'). HLSL {_version.Name} has none: HLSL 6.5 is the first that has.");
        }
        if (_api == ShaderApi.Vulkan)
        {
            if (_apiVersion.Major == 1 && _apiVersion.Minor < 2)
            {
                throw Error($"it has a mesh function ('{mesh.Name}'), and the build is for Vulkan {_apiVersion.Major}.{_apiVersion.Minor}. dxc writes a mesh function for Vulkan 1.2 and later (--target vulkan-1.2).");
            }
            if (!_extensions.Contains(HlslExtensions.VulkanMeshShader))
            {
                throw Error($"it has a mesh function ('{mesh.Name}'). Vulkan runs one only on a device that has the extension VK_EXT_mesh_shader, which not all graphics hardware has. Draw with a vertex function, or {HlslExtensions.Hint(HlslExtensions.VulkanMeshShader)}");
            }
        }
        else
        {
            if (_apiVersion.Major != 12)
            {
                throw Error($"it has a mesh function ('{mesh.Name}'), and the build is for Direct3D {_apiVersion.Major}. Direct3D 12 is the first that has mesh functions (--target d3d-12).");
            }
            if (!_extensions.Contains(HlslExtensions.Direct3DMeshShader))
            {
                throw Error($"it has a mesh function ('{mesh.Name}'). Direct3D 12 runs one only on a device that has mesh shaders (MeshShaderTier of D3D12_FEATURE_D3D12_OPTIONS7), which not all graphics hardware has. Draw with a vertex function, or {HlslExtensions.Hint(HlslExtensions.Direct3DMeshShader)}");
            }
        }
        if (mesh.ReturnType.Kind != IRTypeKind.Void)
        {
            throw Error($"the mesh function '{mesh.Name}' returns a value. A mesh function returns nothing: it writes its vertices and primitives to the arrays it is given.");
        }
        ReadGroup(mesh, _meshMarked!, "Mesh", "mesh function", _meshGroupSize);

        foreach (IRParameter parameter in mesh.Parameters)
        {
            IReadOnlyList<IRAttribute> attributes = AttributesOf(parameter, _meshMarked);
            if (parameter.Type.Kind == IRTypeKind.Array)
            {
                int length = Attribute(attributes, "ArrayLength")?.Int32(0) ?? 0;
                IRType element = parameter.Type.ElementType!;
                if (parameter.RefKind != IRRefKind.None || length < 1 || length > MeshElements)
                {
                    throw Error($"parameter '{parameter.Name}' of the mesh function '{mesh.Name}' is an array, which is something the function writes: it is passed by value and says the most elements a group writes, [ArrayLength(n)] with n from 1 to {MeshElements}.");
                }
                if (element.Kind == IRTypeKind.Struct && element.NativeName == null && Has(element.Attributes, "VertexOutPixelIn"))
                {
                    if (_meshVertices != null) throw Error($"the mesh function '{mesh.Name}' has more than one array of vertices ('{_meshVertices.Name}' and '{parameter.Name}'). It writes the vertices of one mesh.");
                    _meshVertices = parameter;
                    _meshVertexCount = length;
                }
                else if (element.Kind == IRTypeKind.Struct && element.NativeName == null && Has(element.Attributes, "PerPrimitive"))
                {
                    if (_meshPrimitives != null) throw Error($"the mesh function '{mesh.Name}' has more than one array of what is one for a primitive ('{_meshPrimitives.Name}' and '{parameter.Name}').");
                    _meshPrimitives = parameter;
                }
                else if (element.Kind != IRTypeKind.Enum && HlslLayout.TryValueType(element, out ShaderValueType index) && index.Scalar == ShaderScalarType.UInt && index.IsVector && index.Columns is 2 or 3)
                {
                    if (_meshIndices != null) throw Error($"the mesh function '{mesh.Name}' has more than one array of primitives ('{_meshIndices.Name}' and '{parameter.Name}'). It writes the primitives of one mesh.");
                    _meshIndices = parameter;
                    _meshPrimitiveCount = length;
                    _meshLines = index.Columns == 2;
                }
                else
                {
                    throw Error($"parameter '{parameter.Name}' of the mesh function '{mesh.Name}' is an array of '{element.Name}', which is nothing a mesh function writes: the vertices are an array of a struct marked [VertexOutPixelIn], the primitives an array of UInt3 (triangles) or UInt2 (lines), and what is one for a primitive an array of a struct marked [PerPrimitive].");
                }
            }
            else if (ThreadSemanticOf(parameter, mesh, _meshMarked, "mesh function") != null)
            {
            }
            else if (parameter.Type.Kind == IRTypeKind.Struct && parameter.Type.NativeName == null && parameter.RefKind == IRRefKind.In)
            {
                if (_meshPayload != null) throw Error($"the mesh function '{mesh.Name}' has more than one struct ('{_meshPayload.Name}' and '{parameter.Name}'). It is given one thing by the amplification function.");
                _meshPayload = parameter;
            }
            else
            {
                throw Error($"parameter '{parameter.Name}' of the mesh function '{mesh.Name}' is nothing a mesh function is given: the arrays it writes (with [ArrayLength]), what the amplification function hands it (a struct that is passed with 'in'), or a number a thread is told ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex]).");
            }
        }
        if (_meshVertices == null) throw Error($"the mesh function '{mesh.Name}' writes no vertices: one of its parameters is an array of what the pixel function reads, a struct marked [VertexOutPixelIn], with [ArrayLength].");
        if (_meshIndices == null) throw Error($"the mesh function '{mesh.Name}' writes no primitives: one of its parameters is an array of UInt3 (triangles) or of UInt2 (lines), with [ArrayLength].");
        if (_meshPrimitives != null)
        {
            int length = Attribute(AttributesOf(_meshPrimitives, _meshMarked), "ArrayLength")!.Int32(0);
            if (length != _meshPrimitiveCount)
            {
                throw Error($"the mesh function '{mesh.Name}' has {_meshPrimitiveCount} primitives ('{_meshIndices.Name}') and {length} of what is one for a primitive ('{_meshPrimitives.Name}'). The two arrays are as long as each other: there is one of each for a primitive.");
            }
        }

        // What is written for a vertex and what for a primitive: each value once.
        var seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        bool hasPosition = false;
        foreach (IRField field in _meshVertices.Type.ElementType!.Fields)
        {
            if (SemanticOf(field, false) is not { } semantic) continue;
            hasPosition |= semantic.Name.Equals("SV_Position", StringComparison.OrdinalIgnoreCase);
            seen[SemanticKey(semantic)] = field.Name;
        }
        if (!hasPosition)
        {
            throw Error($"a vertex of the mesh function '{mesh.Name}' ('{_meshVertices.Type.ElementType!.Name}') has no position. A vertex that is drawn has one: a field marked [Position].");
        }
        if (_meshPrimitives != null)
        {
            foreach (IRField field in _meshPrimitives.Type.ElementType!.Fields)
            {
                if (SemanticOf(field, false) is not { } semantic) continue;
                if (semantic.Name.Equals("SV_Position", StringComparison.OrdinalIgnoreCase))
                {
                    throw Error($"field '{field.Name}' of '{_meshPrimitives.Type.ElementType!.Name}' is [Position]. A position is of a vertex, and the struct is what a mesh function writes for a whole primitive.");
                }
                if (seen.TryGetValue(SemanticKey(semantic), out string? other))
                {
                    throw Error($"the mesh function '{mesh.Name}' writes {semantic} for a vertex (field '{other}' of '{_meshVertices.Type.ElementType!.Name}') and for a primitive (field '{field.Name}' of '{_meshPrimitives.Type.ElementType!.Name}'). A value the pixel function reads is written once.");
                }
                _perPrimitive.Add(SemanticKey(semantic));
            }
        }

        if (_amplificationMethod != null) ReadAmplification();
        if (_meshPayload != null)
        {
            if (_amplificationMethod == null)
            {
                throw Error($"parameter '{_meshPayload.Name}' of the mesh function '{mesh.Name}' is what an amplification function hands it, and the shader has no amplification function ([Amplification]).");
            }
            if (_amplificationPayload == null)
            {
                throw Error($"parameter '{_meshPayload.Name}' of the mesh function '{mesh.Name}' is what the amplification function hands it, and the amplification function '{_amplificationMethod.Name}' hands on nothing: it has no struct that is passed with 'ref'.");
            }
            if (!ReferenceEquals(_meshPayload.Type, _amplificationPayload.Type))
            {
                throw Error($"the mesh function '{mesh.Name}' is given a '{_meshPayload.Type.Name}' and the amplification function '{_amplificationMethod.Name}' hands on a '{_amplificationPayload.Type.Name}'. The two are one struct.");
            }
        }
    }

    private void ReadAmplification()
    {
        IRMethod method = _amplificationMethod!;
        if (method.ReturnType.Kind != IRTypeKind.Void)
        {
            throw Error($"the amplification function '{method.Name}' returns a value. An amplification function returns nothing: it says how many groups of the mesh function run (DispatchMesh).");
        }
        ReadGroup(method, _amplificationMarked!, "Amplification", "amplification function", _amplificationGroupSize);
        foreach (IRParameter parameter in method.Parameters)
        {
            if (ThreadSemanticOf(parameter, method, _amplificationMarked, "amplification function") != null) continue;
            if (parameter.Type.Kind == IRTypeKind.Struct && parameter.Type.NativeName == null && parameter.RefKind == IRRefKind.Ref)
            {
                if (_amplificationPayload != null) throw Error($"the amplification function '{method.Name}' has more than one struct that is passed with 'ref' ('{_amplificationPayload.Name}' and '{parameter.Name}'). It hands the mesh function one thing.");
                _amplificationPayload = parameter;
                continue;
            }
            throw Error($"parameter '{parameter.Name}' of the amplification function '{method.Name}' is nothing an amplification function is given: what it hands the mesh function (a struct that is passed with 'ref'), or a number a thread is told ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex]).");
        }

        if (_amplificationPayload != null)
        {
            _payloadType = _amplificationPayload.Type;
            _payloadSize = PayloadSizeOf(_payloadType, 0, _amplificationPayload.Name);
            if (_payloadSize > PayloadBytes)
            {
                throw Error($"what the amplification function '{method.Name}' hands the mesh function ('{_payloadType.Name}') is {_payloadSize} bytes. It is {PayloadBytes} bytes at most.");
            }
            _payloadName = _names.Take(_amplificationPayload.Name, "Shared_" + _amplificationPayload.Name);
        }
    }

    /// <summary>How many elements an array has that the mesh function writes, or 0 for any other parameter.</summary>
    private int MeshLength(IRParameter parameter)
    {
        if (ReferenceEquals(parameter, _meshVertices)) return _meshVertexCount;
        if (ReferenceEquals(parameter, _meshIndices) || ReferenceEquals(parameter, _meshPrimitives)) return _meshPrimitiveCount;
        return 0;
    }

    /// <summary>A parameter of the mesh function as HLSL has it: "out vertices Vertex vertices[64]", "in payload Meshlets meshlets", "uint index : SV_GroupIndex".</summary>
    private string MeshParameter(IRParameter parameter, string name)
    {
        if (ReferenceEquals(parameter, _meshVertices)) return $"out vertices {TypeName(parameter.Type.ElementType!)} {name}[{_meshVertexCount.ToString(CultureInfo.InvariantCulture)}]";
        if (ReferenceEquals(parameter, _meshIndices)) return $"out indices {TypeName(parameter.Type.ElementType!)} {name}[{_meshPrimitiveCount.ToString(CultureInfo.InvariantCulture)}]";
        if (ReferenceEquals(parameter, _meshPrimitives)) return $"out primitives {TypeName(parameter.Type.ElementType!)} {name}[{_meshPrimitiveCount.ToString(CultureInfo.InvariantCulture)}]";
        if (ReferenceEquals(parameter, _meshPayload)) return $"in payload {TypeName(parameter.Type)} {name}";
        return $"{TypeName(parameter.Type)} {name} : {ThreadSemanticOf(parameter, _meshMethod!, _meshMarked, "mesh function")}";
    }

    /// <summary>A parameter of the amplification function that is a number a thread is told.</summary>
    private string AmplificationParameter(IRParameter parameter, string name)
    {
        return $"{TypeName(parameter.Type)} {name} : {ThreadSemanticOf(parameter, _amplificationMethod!, _amplificationMarked, "amplification function")}";
    }

    /// <summary>
    /// The variable DispatchMesh hands on. An amplification function that hands the mesh
    /// function nothing has one all the same: HLSL has no DispatchMesh without it.
    /// </summary>
    private string PayloadVariable()
    {
        if (_payloadName != null) return _payloadName;
        _emptyPayloadType = _names.Take("NoPayload");
        _payloadName = _names.Take("noPayload", "Shared_noPayload");
        return _payloadName;
    }

    private string? _emptyPayloadType;

    /// <summary>The declaration of the variable the threads of a group of the amplification function share, or nothing.</summary>
    private string PayloadDeclaration()
    {
        if (_payloadName == null) return "";
        if (_emptyPayloadType != null) return $"struct {_emptyPayloadType}\n{{\n    uint none;\n}};\n\ngroupshared {_emptyPayloadType} {_payloadName};\n";
        return $"groupshared {TypeName(_payloadType!)} {_payloadName};\n";
    }

    /// <summary>What the mesh function writes for the pixel function: the values of a vertex and those of a primitive, in the order of its parameters, which is the order dxc numbers them in for Vulkan.</summary>
    private ShaderElement[] MeshOutputs()
    {
        var elements = new List<ShaderElement>();
        int location = 0;
        foreach (IRParameter parameter in _meshMethod!.Parameters)
        {
            if (ReferenceEquals(parameter, _meshVertices) || ReferenceEquals(parameter, _meshPrimitives)) AddElements(parameter.Type.ElementType!, StageStruct.Interstage, elements, ref location);
        }
        return elements.ToArray();
    }

    /// <summary>True for a field of the struct the pixel function reads that the mesh function writes for a whole primitive.</summary>
    private bool IsPerPrimitive(IRType type, IRField field)
    {
        if (_perPrimitive.Count == 0 || _pixelMethod == null || !_pixelMethod.Parameters.Any(parameter => ReferenceEquals(parameter.Type, type))) return false;
        return SemanticOf(field, false) is { } semantic && _perPrimitive.Contains(SemanticKey(semantic));
    }

    /// <summary>True for a pixel function that reads a value the mesh function writes for a whole primitive.</summary>
    private bool ReadsPerPrimitive(IRMethod pixel)
    {
        return _perPrimitive.Count > 0 && pixel.Parameters.Any(parameter => parameter.Type.Kind == IRTypeKind.Struct && parameter.Type.Fields.Any(field => IsPerPrimitive(parameter.Type, field)));
    }
}
