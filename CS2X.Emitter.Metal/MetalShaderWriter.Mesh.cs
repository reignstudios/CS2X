using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

/// <summary>
/// The mesh function and the amplification function of a shader: a mesh function and an
/// object function of Metal 3.
///
/// The language has what a mesh function writes as one object, "metal::mesh&lt;V, P, vertices,
/// primitives, topology&gt;", whose V and P are structs with an attribute on each member, as
/// what a vertex function returns. The function of the program writes arrays, so writing an
/// element is a call of a function of the stage: it makes the struct with the attributes
/// and hands it to the object (set_vertex, set_primitive), and an element of the primitives
/// is its numbers handed over one by one (set_index). The three arrays of the function are
/// the one object, which a function takes by value.
///
/// What an object function hands the mesh function is a struct in the address space
/// "object_data" that both take by reference, marked [[payload]] where Metal calls them.
/// How many groups of the mesh function run is said to an object of its own
/// ("mesh_grid_properties"). The language has no place for the shape of a group of threads:
/// it takes the number of threads of a group, and a program names the shape where it draws.
/// </summary>
internal sealed partial class MetalShaderWriter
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

    /// <summary>What the amplification function hands the mesh function: the parameter of each, and the bytes of the struct as the language lays it out.</summary>
    private IRParameter? _meshPayload;

    private IRParameter? _amplificationPayload;
    private int _payloadSize;

    /// <summary>The most threads a group of a mesh or an amplification function has, the most vertices and primitives a group of a mesh function writes, and the most bytes an amplification function hands on.</summary>
    private const int MeshThreads = 128;

    private const int MeshElements = 256;
    private const int PayloadBytes = 16384;

    /// <summary>The first version of the language with mesh and object functions.</summary>
    private const int MeshMajor = 3;

    private IReadOnlyList<IRAttribute> MeshAttributes(IRParameter parameter, IRMethod? marked)
    {
        if (parameter.Attributes.Count == 0 && marked != null && parameter.Index < marked.Parameters.Count) return marked.Parameters[parameter.Index].Attributes;
        return parameter.Attributes;
    }

    /// <summary>The attribute of MSL a parameter has that is a number a thread is told, or null for a parameter that is none.</summary>
    private string? ThreadValueOf(IRParameter parameter, IRMethod method, IRMethod? marked, string words)
    {
        IReadOnlyList<IRAttribute> attributes = MeshAttributes(parameter, marked);
        foreach ((string attribute, string msl, bool isNumber) in ThreadValues)
        {
            if (!Has(attributes, attribute)) continue;
            bool right = parameter.RefKind == IRRefKind.None && MetalLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix
                && (isNumber ? type.IsScalar : type.Columns == 3);
            if (!right) throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is [{attribute}], which is a {(isNumber ? "uint" : "UInt3")} that is passed by value.");
            return msl;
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
            throw Error($"the {words} '{method.Name}' has {written}, a group of {threads} threads. A group of {("aeiou".IndexOf(words[0]) >= 0 ? "an " : "a ") + words} has {MeshThreads} threads at most.");
        }
    }

    /// <summary>The bytes of what an amplification function hands on, as the language lays the struct out: what a program tells Metal the length of.</summary>
    private int PayloadSizeOf(IRType type, string name)
    {
        int offset = 0;
        PlacePayload(type, 0, name, ref offset);
        return offset;
    }

    private int PlacePayload(IRType type, int arrayLength, string name, ref int offset)
    {
        if (MetalLayout.TryValueType(type, out ShaderValueType value))
        {
            MetalLayout.Place(value, arrayLength, ref offset, out _);
            return MetalLayout.Alignment(value);
        }
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"'{name}' has the type '{type.FullName}', which what an amplification function hands the mesh function cannot be made of: it is a struct of numbers, vectors, matrices, and arrays and structs of those.");
        }
        int alignment = StructAlignment(type);
        for (int i = 0; i < Math.Max(1, arrayLength); i++)
        {
            offset = MetalLayout.RoundUp(offset, alignment);
            foreach (IRField member in type.Fields)
            {
                IRType memberType = MemberType(type, member, out int length);
                PlacePayload(memberType, length, name + "." + member.Name, ref offset);
            }
            offset = MetalLayout.RoundUp(offset, alignment);
        }
        return alignment;
    }

    /// <summary>
    /// The mesh function and the amplification function: the version has them (MSL 3.0 is the
    /// first), and the two functions say what each of their parameters is.
    /// </summary>
    private void ReadMesh()
    {
        IRMethod mesh = _meshMethod!;
        if (!_version.IsAtLeast(MeshMajor, 0))
        {
            throw Error($"it has a mesh function ('{mesh.Name}'). {_version.DisplayName} has none: MSL 3.0 is the first that has (--arch msl-3.0).");
        }
        if (mesh.ReturnType.Kind != IRTypeKind.Void)
        {
            throw Error($"the mesh function '{mesh.Name}' returns a value. A mesh function returns nothing: it writes its vertices and primitives to the arrays it is given.");
        }
        ReadGroup(mesh, _meshMarked!, "Mesh", "mesh function", _meshGroupSize);

        foreach (IRParameter parameter in mesh.Parameters)
        {
            IReadOnlyList<IRAttribute> attributes = MeshAttributes(parameter, _meshMarked);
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
                else if (element.Kind != IRTypeKind.Enum && MetalLayout.TryValueType(element, out ShaderValueType index) && index.Scalar == ShaderScalarType.UInt && index.IsVector && index.Columns is 2 or 3)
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
            int length = Attribute(MeshAttributes(_meshPrimitives, _meshMarked), "ArrayLength")!.Int32(0);
            if (length != _meshPrimitiveCount)
            {
                throw Error($"the mesh function '{mesh.Name}' has {_meshPrimitiveCount} primitives ('{_meshIndices.Name}') and {length} of what is one for a primitive ('{_meshPrimitives.Name}'). The two arrays are as long as each other: there is one of each for a primitive.");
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
            _payloadSize = PayloadSizeOf(_amplificationPayload.Type, _amplificationPayload.Name);
            if (_payloadSize > PayloadBytes)
            {
                throw Error($"what the amplification function '{method.Name}' hands the mesh function ('{_amplificationPayload.Type.Name}') is {_payloadSize} bytes. It is {PayloadBytes} bytes at most.");
            }
        }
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

    /// <summary>True for an array the mesh function writes: in MSL the three are the one object of the mesh.</summary>
    private bool IsMeshArray(IRParameter parameter) => ReferenceEquals(parameter, _meshVertices) || ReferenceEquals(parameter, _meshIndices) || ReferenceEquals(parameter, _meshPrimitives);

    /// <summary>True for the parameter that is what the amplification function hands the mesh function, in either function.</summary>
    private bool IsPayload(IRParameter parameter) => ReferenceEquals(parameter, _meshPayload) || ReferenceEquals(parameter, _amplificationPayload);

    /// <summary>How many elements an array has that the mesh function writes, or 0 for any other parameter.</summary>
    private int MeshLength(IRParameter parameter)
    {
        if (ReferenceEquals(parameter, _meshVertices)) return _meshVertexCount;
        if (ReferenceEquals(parameter, _meshIndices) || ReferenceEquals(parameter, _meshPrimitives)) return _meshPrimitiveCount;
        return 0;
    }

    /// <summary>The values of a vertex or of a primitive of the mesh function.</summary>
    private List<StageValue> MeshValues(IRType type, bool ofVertex)
    {
        return StageValues(type, StageStruct.Interstage, true, ofVertex ? "the mesh function writes for a vertex" : "the mesh function writes for a primitive");
    }

    /// <summary>
    /// The types of the mesh stage: the struct of a vertex and the one of a primitive, each
    /// member with its attribute, and the type of the object the function writes them to.
    /// </summary>
    private string MeshTypes()
    {
        var text = new StringBuilder();
        text.Append("struct ").Append(MetalNames.MeshVertexStruct).Append("\n{\n");
        foreach (StageValue value in MeshValues(_meshVertices!.Type.ElementType!, true))
        {
            text.Append($"    {value.Builtin?.Type ?? TypeName(value.Field.Type)} {FieldName(value.Field)} [[{value.Builtin?.Attribute ?? $"user({value.Key})"}]];\n");
        }
        text.Append("};\n");
        if (_meshPrimitives != null)
        {
            text.Append("\nstruct ").Append(MetalNames.MeshPrimitiveStruct).Append("\n{\n");
            foreach (StageValue value in MeshValues(_meshPrimitives.Type.ElementType!, false))
            {
                text.Append($"    {TypeName(value.Field.Type)} {FieldName(value.Field)} [[user({value.Key})]];\n");
            }
            text.Append("};\n");
        }
        text.Append("\nusing ").Append(MetalNames.MeshType).Append(" = metal::mesh<").Append(MetalNames.MeshVertexStruct).Append(", ").Append(_meshPrimitives != null ? MetalNames.MeshPrimitiveStruct : "void");
        text.Append(", ").Append(_meshVertexCount.ToString(CultureInfo.InvariantCulture)).Append(", ").Append(_meshPrimitiveCount.ToString(CultureInfo.InvariantCulture));
        text.Append(", metal::topology::").Append(_meshLines ? "line" : "triangle").Append(">;\n");
        return text.ToString();
    }

    /// <summary>The function of the mesh stage that writes an element of an array of the mesh function: it is written the first time the stage needs it.</summary>
    private string MeshSetter(IRParameter parameter)
    {
        string mesh = $"{MetalNames.MeshType} {MetalNames.MeshObject}";
        if (ReferenceEquals(parameter, _meshIndices))
        {
            int count = _meshLines ? 2 : 3;
            return Helper("mesh index", _meshLines ? "set_line" : "set_triangle", function =>
            {
                var text = new StringBuilder();
                text.Append("static void ").Append(function).Append('(').Append(mesh).Append(", int index, ").Append(TypeName(parameter.Type.ElementType!)).Append(" value)\n{\n");
                for (int i = 0; i < count; i++)
                {
                    text.Append("    ").Append(MetalNames.MeshObject).Append(".set_index((uint(index) * ").Append(count).Append("u) + ").Append(i).Append("u, value.").Append("xyz"[i]).Append(");\n");
                }
                return text.Append("}\n").ToString();
            });
        }

        bool ofVertex = ReferenceEquals(parameter, _meshVertices);
        IRType element = parameter.Type.ElementType!;
        return Helper(ofVertex ? "mesh vertex" : "mesh primitive", ofVertex ? "set_vertex" : "set_primitive", function =>
        {
            string type = ofVertex ? MetalNames.MeshVertexStruct : MetalNames.MeshPrimitiveStruct;
            var text = new StringBuilder();
            text.Append("static void ").Append(function).Append('(').Append(mesh).Append(", int index, ").Append(TypeName(element)).Append(" value)\n{\n");
            text.Append("    ").Append(type).Append(" written;\n");
            foreach (StageValue value in MeshValues(element, ofVertex))
            {
                string typeName = TypeName(value.Field.Type);
                string fieldName = FieldName(value.Field);
                text.Append("    written.").Append(fieldName).Append(" = ").Append(Converted("value." + fieldName, typeName, value.Builtin?.Type ?? typeName)).Append(";\n");
            }
            text.Append("    ").Append(MetalNames.MeshObject).Append(ofVertex ? ".set_vertex" : ".set_primitive").Append("(uint(index), written);\n");
            return text.Append("}\n").ToString();
        });
    }

    /// <summary>
    /// The pixel function of a shader with a mesh function reads what that one writes, for a
    /// vertex or for a primitive: Metal finds each value by the name both give it.
    /// </summary>
    private void CheckMeshInterstage()
    {
        IRType vertex = _meshVertices!.Type.ElementType!;
        List<StageValue> written = MeshValues(vertex, true);
        if (!written.Any(value => value.Builtin is { Attribute: "position" }))
        {
            throw Error($"a vertex of the mesh function '{_meshMethod!.Name}' ('{vertex.Name}') has no position. A vertex that is drawn has one: a field marked [Position].");
        }
        string source = $"'{vertex.Name}'";
        if (_meshPrimitives != null)
        {
            IRType primitive = _meshPrimitives.Type.ElementType!;
            foreach (StageValue value in MeshValues(primitive, false))
            {
                if (value.Builtin != null)
                {
                    throw Error($"field '{value.Field.Name}' of '{primitive.Name}' is a value Metal keeps itself ({value.Semantic?.Name}), which is of a vertex. The struct is what a mesh function writes for a whole primitive: values of the program, such as [TexCoord(0)].");
                }
                written.Add(value);
            }
            source += $" and '{primitive.Name}'";
        }
        CheckRead(written, "mesh function", "writes", source);
    }

    /// <summary>
    /// The function Metal calls for each thread of a mesh function: it takes the object the
    /// mesh is written to, what the object function handed over, the numbers of the thread,
    /// and what the shader reads of the program, and calls the mesh function with them.
    /// </summary>
    private string WriteMeshEntry(StageText stage)
    {
        Function entry = stage.Entry!;
        var parameters = new List<string> { $"{MetalNames.MeshType} {MetalNames.MeshObject}" };
        var arguments = new List<string>();
        bool handed = false;
        foreach (IRParameter parameter in entry.Method.Parameters)
        {
            if (IsMeshArray(parameter))
            {
                if (!handed) arguments.Add(MetalNames.MeshObject);
                handed = true;
            }
            else if (IsPayload(parameter))
            {
                string name = _names.Take(MetalNames.Identifier(parameter.Name));
                parameters.Add($"const object_data {TypeName(parameter.Type)}& {name} [[payload]]");
                arguments.Add(name);
            }
            else
            {
                string name = _names.Take(MetalNames.Identifier(parameter.Name));
                parameters.Add($"{TypeName(parameter.Type)} {name} [[{ThreadValueOf(parameter, entry.Method, _meshMarked, "mesh function")}]]");
                arguments.Add(name);
            }
        }
        return WriteGroupEntry(stage, "mesh", MetalNames.MeshEntry, _meshGroupSize, parameters, arguments);
    }

    /// <summary>
    /// The function Metal calls for each thread of an amplification function, an object
    /// function: it takes what it hands the mesh function, the object it says the number of
    /// groups to, the numbers of the thread, and what the shader reads of the program.
    /// </summary>
    private string WriteObjectEntry(StageText stage)
    {
        Function entry = stage.Entry!;
        var parameters = new List<string>();
        var arguments = new List<string>();
        foreach (IRParameter parameter in entry.Method.Parameters)
        {
            string name = _names.Take(MetalNames.Identifier(parameter.Name));
            if (IsPayload(parameter)) parameters.Add($"object_data {TypeName(parameter.Type)}& {name} [[payload]]");
            else parameters.Add($"{TypeName(parameter.Type)} {name} [[{ThreadValueOf(parameter, entry.Method, _amplificationMarked, "amplification function")}]]");
            arguments.Add(name);
        }
        parameters.Add($"mesh_grid_properties {MetalNames.GridObject}");
        arguments.Add(MetalNames.GridObject);
        return WriteGroupEntry(stage, "object", MetalNames.ObjectEntry, _amplificationGroupSize, parameters, arguments);
    }

    private string WriteGroupEntry(StageText stage, string kind, string name, int[] group, List<string> parameters, List<string> own)
    {
        Function entry = stage.Entry!;
        foreach (Need need in Needs(entry, false)) parameters.Add($"{need.Declaration} [[{need.Attribute}]]");
        List<string> arguments = Needs(entry, true).Select(need => need.Name).ToList();
        arguments.AddRange(own);

        var text = new StringBuilder();
        int threads = group[0] * group[1] * group[2];
        text.Append("[[").Append(kind).Append(", max_total_threads_per_threadgroup(").Append(threads.ToString(CultureInfo.InvariantCulture)).Append(")]]\n");
        text.Append("void ").Append(name).Append('(').Append(string.Join(", ", parameters)).Append(")\n{\n");

        // The static fields that are variables: each starts with its value where the stage starts.
        foreach (string line in stage.StaticDeclarations) text.Append("    ").Append(line).Append('\n');
        text.Append("    ").Append(entry.Name).Append('(').Append(string.Join(", ", arguments)).Append(");\n}\n");
        return text.ToString();
    }
}
