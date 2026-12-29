using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// The mesh function and the amplification function of a shader, which GLSL has by the
/// extension GL_EXT_mesh_shader, for Vulkan alone (a decision of the owner: no mesh functions
/// for OpenGL and OpenGL ES).
///
/// GLSL has nothing of what the function is given as a value. What a mesh shader writes are
/// variables of the stage: gl_MeshVerticesEXT[i].gl_Position and an "out" array for each
/// other value of a vertex, gl_PrimitiveTriangleIndicesEXT[i] (or the one of lines) for a
/// primitive, and a "perprimitiveEXT out" array for each value that is one for a primitive.
/// So the function has none of its arrays as parameters: writing an element of the vertices
/// or of what is one for a primitive is a call of a function of the stage that sets the
/// variables, and an element of the primitives is the variable of GLSL itself.
///
/// What the amplification function hands the mesh function is one variable of both stages
/// ("taskPayloadSharedEXT"), which the function names where the C# names its parameter. The
/// amplification function of HLSL is the task shader of GLSL (".task").
/// </summary>
internal sealed partial class GlslShaderWriter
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

    /// <summary>What the amplification function hands the mesh function: the parameter of each, and its bytes.</summary>
    private IRParameter? _meshPayload;

    private IRParameter? _amplificationPayload;
    private int _payloadSize;

    /// <summary>The variable of both stages that is what the amplification function hands the mesh function.</summary>
    private string _payloadName = "";

    /// <summary>The functions of the mesh stage that write one vertex, and what is one for a primitive.</summary>
    private string _setVertexName = "";

    private string _setPrimitiveName = "";

    /// <summary>The semantics of what the mesh function writes for a whole primitive.</summary>
    private readonly HashSet<string> _perPrimitive = new(StringComparer.Ordinal);

    /// <summary>The most threads a group of a mesh or an amplification function has, the most vertices and primitives a group of a mesh function writes, and the most bytes an amplification function hands on: what Vulkan promises every device with mesh shaders, and what Direct3D takes.</summary>
    private const int MeshThreads = 128;

    private const int MeshElements = 256;
    private const int PayloadBytes = 16384;

    /// <summary>The extension of GLSL the two stages are written with, and a pixel function that reads what is one for a primitive.</summary>
    private const string MeshExtension = "GL_EXT_mesh_shader";

    private static string SemanticKey(Semantic? semantic, IRField field) => semantic?.Key ?? "FIELD " + field.Name;

    private void RequireMeshExtension(ShaderStage stage)
    {
        if (!_extensionLines.TryGetValue(stage, out SortedSet<string>? lines)) _extensionLines.Add(stage, lines = new SortedSet<string>(StringComparer.Ordinal));
        lines.Add(MeshExtension);
    }

    /// <summary>The variable of GLSL a parameter is that is a number a thread is told, or null for a parameter that is none.</summary>
    private string? ThreadValueOf(IRParameter parameter, IRMethod method, IRMethod? marked, string words)
    {
        IReadOnlyList<IRAttribute> attributes = AttributesOf(parameter, marked);
        foreach ((string attribute, string variable, bool isNumber) in ThreadValues)
        {
            if (!Has(attributes, attribute)) continue;
            bool right = parameter.RefKind == IRRefKind.None && GlslLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix
                && (isNumber ? type.IsScalar : type.Columns == 3);
            if (!right) throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is [{attribute}], which is a {(isNumber ? "uint" : "UInt3")} that is passed by value.");
            return variable;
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

    /// <summary>The bytes of a value an amplification function hands on, counted as the HLSL target counts them: its numbers one after the other.</summary>
    private int PayloadSizeOf(IRType type, int arrayLength, string name)
    {
        int count = Math.Max(1, arrayLength);
        if (GlslLayout.TryValueType(type, out ShaderValueType value)) return value.ComponentCount * value.ScalarSize * count;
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
    /// The mesh function and the amplification function: the version has the extension (GLSL
    /// from 4.50 on; glslang has none of it for GLSL ES), the build is for Vulkan 1.2 or later
    /// and names the extension of the target, since a device runs them only where it has
    /// VK_EXT_mesh_shader; and the two functions say what each of their parameters is.
    /// </summary>
    private void ReadMesh()
    {
        IRMethod mesh = _meshMethod!;
        if (!IsVulkan)
        {
            throw Error($"it has a mesh function ('{mesh.Name}'), and the build is for {(_version.Es ? "OpenGL ES" : "OpenGL")}, which has none in any version. CS2X writes the mesh functions of GLSL for Vulkan (--compiler glslc --target vulkan-1.2).");
        }
        if (!_version.HasMesh)
        {
            throw Error($"it has a mesh function ('{mesh.Name}'). {_version.DisplayName} has none: GLSL has them from 4.50 on, by the extension {MeshExtension}, and GLSL ES has none.");
        }
        if (_apiVersion.Major == 1 && _apiVersion.Minor < 2)
        {
            throw Error($"it has a mesh function ('{mesh.Name}'), and the build is for Vulkan {_apiVersion.Major}.{_apiVersion.Minor}. A mesh function is written for Vulkan 1.2 and later (--target vulkan-1.2).");
        }
        if (!_extensions.Contains(GlslExtensions.VulkanMeshShader))
        {
            throw Error($"it has a mesh function ('{mesh.Name}'). Vulkan runs one only on a device that has the extension VK_EXT_mesh_shader, which not all graphics hardware has. Draw with a vertex function, or {GlslExtensions.HintFeature(GlslExtensions.VulkanMeshShader)}");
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
                else if (element.Kind != IRTypeKind.Enum && GlslLayout.TryValueType(element, out ShaderValueType index) && index.Scalar == ShaderScalarType.UInt && index.IsVector && index.Columns is 2 or 3)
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
            else if (ThreadValueOf(parameter, mesh, _meshMarked, "mesh function") != null)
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
        var seen = new Dictionary<string, string>(StringComparer.Ordinal);
        bool hasPosition = false;
        IRType vertex = _meshVertices.Type.ElementType!;
        foreach (IRField field in StageFields(vertex, "A vertex of the mesh function"))
        {
            Semantic? semantic = SemanticOf(field, false);
            hasPosition |= Builtin(semantic, StageStruct.Interstage, true) is { Name: "gl_Position" };
            seen[SemanticKey(semantic, field)] = field.Name;
        }
        if (!hasPosition)
        {
            throw Error($"a vertex of the mesh function '{mesh.Name}' ('{vertex.Name}') has no position. A vertex that is drawn has one: a field marked [Position].");
        }
        if (_meshPrimitives != null)
        {
            IRType primitive = _meshPrimitives.Type.ElementType!;
            foreach (IRField field in StageFields(primitive, "What the mesh function writes for a primitive"))
            {
                Semantic? semantic = SemanticOf(field, false);
                if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
                {
                    throw Error($"field '{field.Name}' of '{primitive.Name}' is a value of the graphics API ({builtin.Name}), which is of a vertex. The struct is what a mesh function writes for a whole primitive: values of the program, such as [TexCoord(0)].");
                }
                if (seen.TryGetValue(SemanticKey(semantic, field), out string? other))
                {
                    throw Error($"the mesh function '{mesh.Name}' writes {semantic?.Key ?? field.Name} for a vertex (field '{other}' of '{vertex.Name}') and for a primitive (field '{field.Name}' of '{primitive.Name}'). A value the pixel function reads is written once.");
                }
                _perPrimitive.Add(SemanticKey(semantic, field));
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
        _setVertexName = _names.TakeHelper("set_vertex");
        _setPrimitiveName = _names.TakeHelper("set_primitive");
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
            if (ThreadValueOf(parameter, method, _amplificationMarked, "amplification function") != null) continue;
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
            _payloadSize = PayloadSizeOf(_amplificationPayload.Type, 0, _amplificationPayload.Name);
            if (_payloadSize > PayloadBytes)
            {
                throw Error($"what the amplification function '{method.Name}' hands the mesh function ('{_amplificationPayload.Type.Name}') is {_payloadSize} bytes. It is {PayloadBytes} bytes at most.");
            }
            _payloadName = _names.Take(_amplificationPayload.Name, "Shared_" + _amplificationPayload.Name);
        }
    }

    /// <summary>True for a parameter of the mesh or the amplification function that the function of GLSL does not have: it is a variable of the stage.</summary>
    private bool IsOfMeshStage(IRParameter parameter)
    {
        return ReferenceEquals(parameter, _meshVertices) || ReferenceEquals(parameter, _meshIndices) || ReferenceEquals(parameter, _meshPrimitives)
            || ReferenceEquals(parameter, _meshPayload) || ReferenceEquals(parameter, _amplificationPayload);
    }

    /// <summary>What a parameter that is a variable of the stage is named by in the function: the variable of GLSL for the primitives and for what is handed over, and nothing that is written for the two arrays a function of the stage writes.</summary>
    private string MeshStageName(IRParameter parameter)
    {
        if (ReferenceEquals(parameter, _meshIndices)) return _meshLines ? "gl_PrimitiveLineIndicesEXT" : "gl_PrimitiveTriangleIndicesEXT";
        if (ReferenceEquals(parameter, _meshPayload) || ReferenceEquals(parameter, _amplificationPayload)) return _payloadName;
        return parameter.Name;
    }

    /// <summary>The function of the stage that writes an element of an array of the mesh function, or null for an array that has none.</summary>
    private string? MeshSetter(IRParameter parameter)
    {
        if (ReferenceEquals(parameter, _meshVertices)) return _setVertexName;
        if (ReferenceEquals(parameter, _meshPrimitives)) return _setPrimitiveName;
        return null;
    }

    /// <summary>How many elements an array has that the mesh function writes, or 0 for any other parameter.</summary>
    private int MeshLength(IRParameter parameter)
    {
        if (ReferenceEquals(parameter, _meshVertices)) return _meshVertexCount;
        if (ReferenceEquals(parameter, _meshIndices) || ReferenceEquals(parameter, _meshPrimitives)) return _meshPrimitiveCount;
        return 0;
    }

    /// <summary>The names the pixel stage reads a value of a mesh function by: "mp_" for one of a primitive, "mo_" for one of a vertex.</summary>
    private string MeshLink(Semantic? semantic, IRField field) => _perPrimitive.Contains(SemanticKey(semantic, field)) ? "mp_" : "mo_";

    /// <summary>True for a value the pixel function reads that the mesh function writes for a whole primitive.</summary>
    private bool IsPerPrimitive(Semantic? semantic, IRField field) => _meshMethod != null && _perPrimitive.Contains(SemanticKey(semantic, field));

    /// <summary>What the mesh function writes for the pixel function, by the semantic of each value: the values of a vertex and those of a primitive, with locations in the order of the parameters, which is the order dxc numbers them in.</summary>
    private Dictionary<string, (IRField Field, ShaderValueType Type, int Location)> MeshWritten()
    {
        var sources = new Dictionary<string, (IRField Field, ShaderValueType Type, int Location)>(StringComparer.Ordinal);
        int next = 0;
        foreach (IRParameter parameter in _meshMethod!.Parameters)
        {
            if (!ReferenceEquals(parameter, _meshVertices) && !ReferenceEquals(parameter, _meshPrimitives)) continue;
            foreach (IRField field in parameter.Type.ElementType!.Fields)
            {
                Semantic? semantic = SemanticOf(field, false);
                GlslLayout.TryValueType(field.Type, out ShaderValueType type);
                if (Builtin(semantic, StageStruct.Interstage, true) != null) continue;
                int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref next);
                sources[SemanticKey(semantic, field)] = (field, type, location);
            }
        }
        return sources;
    }

    /// <summary>The elements of the metadata for what the mesh function writes: the values of a vertex and those of a primitive, in the order of the parameters.</summary>
    private ShaderElement[] MeshOutputs()
    {
        var elements = new List<ShaderElement>();
        int location = 0;
        foreach (IRParameter parameter in _meshMethod!.Parameters)
        {
            if (ReferenceEquals(parameter, _meshVertices) || ReferenceEquals(parameter, _meshPrimitives)) AddElements(parameter.Type.ElementType!, StageStruct.Interstage, true, elements, ref location);
        }
        return elements.ToArray();
    }

    /// <summary>
    /// The mesh stage: the threads of a group, what the stage writes, the variable the
    /// amplification function hands over, the two functions that write a vertex and what is
    /// one for a primitive, and "main", which calls the mesh function with the numbers of its thread.
    /// </summary>
    private void WriteMeshMain(StageText stage, StringBuilder declarations, StringBuilder main)
    {
        IRMethod method = _meshMethod!;
        RequireMeshExtension(ShaderStage.Mesh);
        declarations.Append("layout(local_size_x = ").Append(_meshGroupSize[0]).Append(", local_size_y = ").Append(_meshGroupSize[1]).Append(", local_size_z = ").Append(_meshGroupSize[2]).Append(") in;\n");
        declarations.Append("layout(").Append(_meshLines ? "lines" : "triangles").Append(", max_vertices = ").Append(_meshVertexCount.ToString(CultureInfo.InvariantCulture));
        declarations.Append(", max_primitives = ").Append(_meshPrimitiveCount.ToString(CultureInfo.InvariantCulture)).Append(") out;\n");
        if (_meshPayload != null) declarations.Append("taskPayloadSharedEXT ").Append(TypeName(_meshPayload.Type)).Append(' ').Append(_payloadName).Append(";\n");

        var setters = new StringBuilder();
        int next = 0;
        foreach (IRParameter parameter in method.Parameters)
        {
            bool ofVertex = ReferenceEquals(parameter, _meshVertices);
            if (!ofVertex && !ReferenceEquals(parameter, _meshPrimitives)) continue;
            IRType element = parameter.Type.ElementType!;
            setters.Append("\nvoid ").Append(ofVertex ? _setVertexName : _setPrimitiveName).Append("(int index, ").Append(TypeName(element)).Append(" value)\n{\n");
            foreach (IRField field in StageFields(element, ofVertex ? "A vertex of the mesh function" : "What the mesh function writes for a primitive"))
            {
                GlslLayout.TryValueType(field.Type, out ShaderValueType type);
                Semantic? semantic = SemanticOf(field, false);
                string value = "value." + FieldName(field);
                if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
                {
                    if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                    setters.Append("    gl_MeshVerticesEXT[index].").Append(builtin.Name).Append(" = ").Append(value).Append(";\n");
                    continue;
                }
                int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref next);
                string name = InterstageName(field, semantic, ofVertex ? "mo_" : "mp_");
                declarations.Append("layout(location = ").Append(location).Append(") ");
                if (!ofVertex) declarations.Append("perprimitiveEXT ");
                declarations.Append(Interpolation(field, type)).Append("out ").Append(TypeName(field.Type)).Append(' ').Append(name).Append("[];\n");
                setters.Append("    ").Append(name).Append("[index] = ").Append(value).Append(";\n");
            }
            setters.Append("}\n");
        }
        declarations.Append(setters);

        var arguments = new List<string>();
        foreach (IRParameter parameter in method.Parameters)
        {
            if (!IsOfMeshStage(parameter)) arguments.Add(ThreadValueOf(parameter, method, _meshMarked, "mesh function")!);
        }
        main.Append("void main()\n{\n    ").Append(stage.Entry!.Name).Append('(').Append(string.Join(", ", arguments)).Append(");\n}\n");
    }

    /// <summary>The amplification stage, a task shader of GLSL: the threads of a group, the variable it hands the mesh function, and "main".</summary>
    private void WriteAmplificationMain(StageText stage, StringBuilder declarations, StringBuilder main)
    {
        IRMethod method = _amplificationMethod!;
        RequireMeshExtension(ShaderStage.Amplification);
        declarations.Append("layout(local_size_x = ").Append(_amplificationGroupSize[0]).Append(", local_size_y = ").Append(_amplificationGroupSize[1]).Append(", local_size_z = ").Append(_amplificationGroupSize[2]).Append(") in;\n");
        if (_amplificationPayload != null) declarations.Append("taskPayloadSharedEXT ").Append(TypeName(_amplificationPayload.Type)).Append(' ').Append(_payloadName).Append(";\n");

        var arguments = new List<string>();
        foreach (IRParameter parameter in method.Parameters)
        {
            if (!IsOfMeshStage(parameter)) arguments.Add(ThreadValueOf(parameter, method, _amplificationMarked, "amplification function")!);
        }
        main.Append("void main()\n{\n    ").Append(stage.Entry!.Name).Append('(').Append(string.Join(", ", arguments)).Append(");\n}\n");
    }
}
