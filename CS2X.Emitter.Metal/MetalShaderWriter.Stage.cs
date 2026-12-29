using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

internal sealed partial class MetalShaderWriter
{
    // ---------------------------------------------------------------------------------------------
    // The values of a stage
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// One value of a struct a stage reads or writes: its field, what Metal has for it where
    /// Metal keeps it itself, the name the two stages find it by, and its number where it has one.
    /// </summary>
    private sealed record StageValue(IRField Field, ShaderValueType Type, Semantic? Semantic, BuiltinValue? Builtin, string Key, int Location);

    private List<StageValue> StageValues(IRType type, StageStruct role, bool written, string? does = null)
    {
        string where = does ?? role switch
        {
            StageStruct.VertexInput => "the vertex function reads",
            StageStruct.PixelOutput => "the pixel function returns",
            _ => written ? "the vertex function returns" : "the pixel function reads"
        };
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"what {where} is '{type.FullName}'. A stage reads and returns a struct of the program, each of whose fields is a number or a vector.");
        }
        var values = new List<StageValue>();
        int location = 0;
        foreach (IRField field in type.Fields)
        {
            if (!MetalLayout.TryValueType(field.Type, out ShaderValueType value) || value.IsMatrix)
            {
                throw Error($"field '{field.Name}' of the struct '{type.Name}', which {where}, has the type '{field.Type.FullName}'. A value a stage reads or returns is a number or a vector.");
            }
            Semantic? semantic = SemanticOf(field, role == StageStruct.VertexInput);
            BuiltinValue? builtin = Builtin(semantic, role, written);
            int at = LocationOf(semantic, role, written, ref location);
            values.Add(new StageValue(field, value, semantic, builtin, MetalNames.Identifier(semantic?.Key ?? FieldName(field)), at));
        }
        return values;
    }

    /// <summary>
    /// Metal hands a value from the vertex function to the pixel function by the name the two
    /// give it ("user(TEXCOORD0)"), which the emitter makes of the semantic, as Direct3D links
    /// by the semantic. So the two functions may have different structs, and the pixel
    /// function may leave out what it does not read; but what it reads has to be returned by
    /// the vertex function, as the same type. Metal finds a pair that does not agree only when
    /// a program makes a pipeline of the two, so it is found here.
    /// </summary>
    private void CheckInterstage()
    {
        if (_meshMethod != null)
        {
            CheckMeshInterstage();
            return;
        }
        IRMethod? vertex = VertexStageMethod;
        string words = VertexStageWords;
        if (vertex == null) return;
        List<StageValue> written = StageValues(vertex.ReturnType, StageStruct.Interstage, true);
        if (!written.Any(value => value.Builtin is { Attribute: "position" }))
        {
            throw Error($"the {words} '{vertex.Name}' returns no position: no field of '{vertex.ReturnType.Name}' is marked [Position]. Metal has no {words} without one.");
        }
        CheckRead(written, words, "returns", $"'{vertex.ReturnType.Name}'");
    }

    /// <summary>What the pixel function reads against what the function before it hands on: <paramref name="source"/> is the struct, or the structs, that one hands on.</summary>
    private void CheckRead(List<StageValue> written, string words, string does, string source)
    {
        string doing = does == "returns" ? "return" : "write";
        var byKey = new Dictionary<string, StageValue>(StringComparer.Ordinal);
        foreach (StageValue value in written)
        {
            if (value.Builtin != null) continue;
            if (!byKey.TryAdd(value.Key, value))
            {
                throw Error($"the fields '{byKey[value.Key].Field.Name}' and '{value.Field.Name}' of {source}, which the {words} {does}, are both '{value.Key}'. The pixel function finds a value by that name, so each has its own.");
            }
        }
        if (_pixelMethod == null || _pixelMethod.Parameters.Count == 0) return;

        IRType read = _pixelMethod.Parameters[0].Type;
        var seen = new Dictionary<string, StageValue>(StringComparer.Ordinal);
        foreach (StageValue value in StageValues(read, StageStruct.Interstage, false))
        {
            if (value.Builtin != null) continue;
            if (!seen.TryAdd(value.Key, value))
            {
                throw Error($"the fields '{seen[value.Key].Field.Name}' and '{value.Field.Name}' of '{read.Name}', which the pixel function reads, are both '{value.Key}'. A value is found by that name, so each has its own.");
            }
            if (!byKey.TryGetValue(value.Key, out StageValue? from))
            {
                throw Error($"the pixel function reads '{value.Field.Name}' of '{read.Name}' ({value.Key}), which the {words} does not {doing}: {source} {(source.Contains(" and ", StringComparison.Ordinal) ? "have" : "has")} no field with that semantic.");
            }
            if (!from.Type.Equals(value.Type))
            {
                throw Error($"the pixel function reads '{value.Field.Name}' of '{read.Name}' ({value.Key}) as {TypeName(value.Field.Type)}, and the {words} {does} it as {TypeName(from.Field.Type)} ('{from.Field.Name}' of {source}). Metal hands a value on only as the type it was written as.");
            }
        }
    }

    // ---------------------------------------------------------------------------------------------
    // The function of a stage
    // ---------------------------------------------------------------------------------------------

    /// <summary>A value of one type of MSL as another: itself, or the conversion.</summary>
    private static string Converted(string value, string from, string to) => from == to ? value : $"{to}({value})";

    /// <summary>
    /// The function Metal runs for a stage, and the structs it takes and returns.
    ///
    /// What the stage function of the program reads is one struct. MSL has it in parts: the
    /// values of a vertex, or what the vertex function returned, are the members of a struct
    /// with an attribute each ("[[attribute(0)]]", "[[user(TEXCOORD0)]]", "[[position]]"),
    /// which the function takes as "[[stage_in]]"; a value Metal counts or knows itself (the
    /// number of the vertex, which side of a triangle is seen) is an argument of its own; and
    /// what the shader reads of the program (buffers, textures, samplers) are arguments with
    /// the index Metal binds them by. So the function puts the struct of the program together,
    /// calls the stage function with it and with what that one takes of the shader, and hands
    /// what it returns out as the struct with the attributes of what a stage returns.
    ///
    /// A static field that is a variable is declared here, with the value it starts with.
    /// </summary>
    private string WriteEntry(StageText stage, out string structs)
    {
        Function entry = stage.Entry!;
        IRMethod method = entry.Method;
        if (stage.Stage == ShaderStage.Compute) return WriteKernel(stage, out structs);
        if (stage.Stage is ShaderStage.Mesh or ShaderStage.Amplification)
        {
            structs = "";
            return stage.Stage == ShaderStage.Mesh ? WriteMeshEntry(stage) : WriteObjectEntry(stage);
        }
        bool domain = stage.Stage == ShaderStage.Domain;
        bool vertex = stage.Stage == ShaderStage.Vertex || domain;
        var declared = new StringBuilder();
        var parameters = new List<string>();
        var lines = new List<string>();

        string argument = "";
        var patchArguments = new List<string>();
        if (domain)
        {
            // The control points are the values of a vertex, which Metal reads once for each control point of the patch;
            // where in the patch the vertex is and the number of the patch are arguments of their own.
            foreach (IRParameter parameter in method.Parameters)
            {
                switch (_patchValues[parameter])
                {
                    case PatchValue.ControlPoints:
                    {
                        IRType type = parameter.Type.ElementType!;
                        var members = new StringBuilder();
                        string count = _controlPoints.ToString(CultureInfo.InvariantCulture);
                        lines.Add($"{TypeName(type)} {_patchName}[{count}];");
                        List<StageValue> values = StageValues(type, StageStruct.VertexInput, false);
                        foreach (StageValue value in values)
                        {
                            if (value.Builtin != null)
                            {
                                throw Error($"field '{value.Field.Name}' of '{type.Name}', a control point of the domain function, is a value Metal keeps itself ({value.Semantic?.Name}). A control point has none: it is made of what the program gave for it.");
                            }
                            if (value.Location >= MaximumVertexAttributes)
                            {
                                throw Error($"'{type.Name}', a control point of the domain function, has more than {MaximumVertexAttributes.ToString(CultureInfo.InvariantCulture)} values. A control point of Metal has that many at most.");
                            }
                            members.Append($"    {TypeName(value.Field.Type)} {FieldName(value.Field)} [[attribute({value.Location.ToString(CultureInfo.InvariantCulture)})]];\n");
                        }
                        for (int i = 0; i < _controlPoints; i++)
                        {
                            string index = i.ToString(CultureInfo.InvariantCulture);
                            foreach (StageValue value in values) lines.Add($"{_patchName}[{index}].{FieldName(value.Field)} = {_interfaceInput}.points[{index}].{FieldName(value.Field)};");
                        }
                        declared.Append("struct ").Append(_domainPointStruct).Append("\n{\n").Append(members).Append("};\n\n");
                        declared.Append("struct ").Append(_domainInStruct).Append("\n{\n    patch_control_point<").Append(_domainPointStruct).Append("> points;\n};\n\n");
                        parameters.Insert(0, $"{_domainInStruct} {_interfaceInput} [[stage_in]]");
                        patchArguments.Add(_patchName);
                        break;
                    }
                    case PatchValue.DomainLocation:
                    {
                        string name = _names.Take(MetalNames.Identifier(parameter.Name));
                        parameters.Add($"{TypeName(parameter.Type)} {name} [[position_in_patch]]");
                        patchArguments.Add(name);
                        break;
                    }
                    default:
                    {
                        string name = _names.Take(MetalNames.Identifier(parameter.Name));
                        parameters.Add($"uint {name} [[patch_id]]");
                        patchArguments.Add(name);
                        break;
                    }
                }
            }
        }
        else if (method.Parameters.Count == 1)
        {
            IRType type = method.Parameters[0].Type;
            List<StageValue> values = StageValues(type, vertex ? StageStruct.VertexInput : StageStruct.Interstage, false);
            var members = new List<string>();
            var own = new List<string>();
            lines.Add($"{TypeName(type)} {_inputName};");
            foreach (StageValue value in values)
            {
                string typeName = TypeName(value.Field.Type);
                string fieldName = FieldName(value.Field);
                string source;
                if (value.Builtin is { IsArgument: true } known)
                {
                    own.Add($"{known.Type} {known.ArgumentName} [[{known.Attribute}]]");
                    source = Converted(known.ArgumentName, known.Type, typeName);
                }
                else
                {
                    if (vertex && value.Location >= MaximumVertexAttributes)
                    {
                        throw Error($"'{type.Name}', which the vertex function reads, has more than {MaximumVertexAttributes.ToString(CultureInfo.InvariantCulture)} values. A vertex of Metal has that many at most.");
                    }
                    string memberType = value.Builtin?.Type ?? typeName;
                    string attribute = value.Builtin?.Attribute ?? (vertex ? $"attribute({value.Location.ToString(CultureInfo.InvariantCulture)})" : $"user({value.Key})");
                    members.Add($"    {memberType} {fieldName} [[{attribute}]];\n");
                    source = Converted($"{_interfaceInput}.{fieldName}", memberType, typeName);
                }
                lines.Add($"{_inputName}.{fieldName} = {source};");
            }
            if (members.Count > 0)
            {
                string structName = vertex ? _vertexInStruct : _fragmentInStruct;
                declared.Append("struct ").Append(structName).Append("\n{\n").Append(string.Concat(members)).Append("};\n\n");
                parameters.Add($"{structName} {_interfaceInput} [[stage_in]]");
            }
            parameters.AddRange(own);
            argument = _inputName;
        }

        foreach (Need need in Needs(entry, false)) parameters.Add($"{need.Declaration} [[{need.Attribute}]]");

        // The static fields that are variables: each starts with its value where the stage starts.
        var before = new List<string>(stage.StaticDeclarations);
        before.AddRange(lines);
        lines = before;

        List<string> arguments = Needs(entry, true).Select(need => need.Name).ToList();
        if (argument.Length > 0) arguments.Add(argument);
        arguments.AddRange(patchArguments);
        string call = $"{entry.Name}({string.Join(", ", arguments)})";

        IRType returned = method.ReturnType;
        string returnType;
        if (vertex)
        {
            List<StageValue> values = StageValues(returned, StageStruct.Interstage, true);
            returnType = _vertexOutStruct;
            declared.Append("struct ").Append(returnType).Append("\n{\n");
            lines.Add($"{TypeName(returned)} {_outputName} = {call};");
            lines.Add($"{returnType} {_interfaceOutput};");
            foreach (StageValue value in values)
            {
                string typeName = TypeName(value.Field.Type);
                string fieldName = FieldName(value.Field);
                string memberType = value.Builtin?.Type ?? typeName;
                declared.Append($"    {memberType} {fieldName} [[{value.Builtin?.Attribute ?? $"user({value.Key})"}]];\n");
                lines.Add($"{_interfaceOutput}.{fieldName} = {Converted($"{_outputName}.{fieldName}", typeName, memberType)};");
            }
            declared.Append("};\n\n");
            lines.Add($"return {_interfaceOutput};");
        }
        else if (returned.Kind == IRTypeKind.Void)
        {
            returnType = "void";
            lines.Add(call + ";");
        }
        else if (MetalLayout.TryValueType(returned, out _))
        {
            // A pixel function that returns the color itself.
            returnType = _fragmentOutStruct;
            declared.Append("struct ").Append(returnType).Append("\n{\n    ").Append(TypeName(returned)).Append(" Target [[color(0)]];\n};\n\n");
            lines.Add($"{returnType} {_interfaceOutput};");
            lines.Add($"{_interfaceOutput}.Target = {call};");
            lines.Add($"return {_interfaceOutput};");
        }
        else
        {
            List<StageValue> values = StageValues(returned, StageStruct.PixelOutput, true);
            returnType = _fragmentOutStruct;
            declared.Append("struct ").Append(returnType).Append("\n{\n");
            lines.Add($"{TypeName(returned)} {_outputName} = {call};");
            lines.Add($"{returnType} {_interfaceOutput};");
            var colors = new Dictionary<int, StageValue>();
            foreach (StageValue value in values)
            {
                string typeName = TypeName(value.Field.Type);
                string fieldName = FieldName(value.Field);
                string memberType = value.Builtin?.Type ?? typeName;
                string attribute;
                if (value.Builtin is { } known)
                {
                    attribute = known.Attribute;
                }
                else
                {
                    if (value.Location < 0 || value.Location >= MaximumColors)
                    {
                        throw Error($"field '{value.Field.Name}' of '{returned.Name}', which the pixel function returns, is the color {value.Location.ToString(CultureInfo.InvariantCulture)}. Metal has the colors 0 to {(MaximumColors - 1).ToString(CultureInfo.InvariantCulture)}.");
                    }
                    if (!colors.TryAdd(value.Location, value))
                    {
                        throw Error($"the fields '{colors[value.Location].Field.Name}' and '{value.Field.Name}' of '{returned.Name}', which the pixel function returns, are both the color {value.Location.ToString(CultureInfo.InvariantCulture)}.");
                    }
                    attribute = $"color({value.Location.ToString(CultureInfo.InvariantCulture)})";
                }
                declared.Append($"    {memberType} {fieldName} [[{attribute}]];\n");
                lines.Add($"{_interfaceOutput}.{fieldName} = {Converted($"{_outputName}.{fieldName}", typeName, memberType)};");
            }
            declared.Append("};\n\n");
            lines.Add($"return {_interfaceOutput};");
        }

        var text = new StringBuilder();

        // The shape of the patch and the number of its control points: what makes a vertex function one that runs after the tessellator.
        if (domain) text.Append("[[patch(").Append(_patchDomain == 1 ? "triangle" : "quad").Append(", ").Append(_controlPoints.ToString(CultureInfo.InvariantCulture)).Append(")]]\n");
        text.Append(vertex ? "vertex " : "fragment ").Append(returnType).Append(' ').Append(domain ? MetalNames.DomainEntry : vertex ? MetalNames.VertexEntry : MetalNames.PixelEntry);
        text.Append('(').Append(string.Join(", ", parameters)).Append(")\n{\n");
        foreach (string line in lines) text.Append("    ").Append(line).Append('\n');
        text.Append("}\n");
        structs = declared.ToString();
        return text.ToString();
    }

    /// <summary>
    /// The function Metal calls for each thread of a compute function: a kernel. It reads no
    /// struct and returns nothing. Each parameter of the compute function is an argument with
    /// the attribute of the number of the thread it is, and what the shader reads and writes
    /// of the program are arguments with the index Metal binds them by, as for every stage.
    /// The language has no place for the threads of a group: a program names them where it
    /// dispatches, and the metadata of the shader has them.
    /// </summary>
    private string WriteKernel(StageText stage, out string structs)
    {
        Function entry = stage.Entry!;
        var parameters = new List<string>();
        var values = new List<string>();
        foreach (IRParameter parameter in entry.Method.Parameters)
        {
            string name = _names.Take(MetalNames.Identifier(parameter.Name));
            parameters.Add($"{TypeName(parameter.Type)} {name} [[{ThreadValue(parameter)}]]");
            values.Add(name);
        }
        foreach (Need need in Needs(entry, false)) parameters.Add($"{need.Declaration} [[{need.Attribute}]]");

        List<string> arguments = Needs(entry, true).Select(need => need.Name).ToList();
        arguments.AddRange(values);

        var text = new StringBuilder();
        text.Append("kernel void ").Append(MetalNames.ComputeEntry).Append('(').Append(string.Join(", ", parameters)).Append(")\n{\n");

        // The static fields that are variables: each starts with its value where the stage starts.
        foreach (string line in stage.StaticDeclarations) text.Append("    ").Append(line).Append('\n');
        text.Append("    ").Append(entry.Name).Append('(').Append(string.Join(", ", arguments)).Append(");\n}\n");
        structs = "";
        return text.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // The source of a stage
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The source of one stage, in the order MSL needs: what it includes, the members of enums
    /// the stage names, the structs of the program, the struct of the loose constants where
    /// the stage reads one, the constants and functions, each after what it names, and last
    /// the function of the stage with its structs.
    /// </summary>
    private string Assemble(StageText stage)
    {
        string entry = WriteEntry(stage, out string entryStructs);

        // The struct of the loose constants has all of them in both stages, so that it is one buffer whichever stage reads it.
        string globals = "";
        if (stage.Entry!.Fields.Any(field => field.Kind == FieldKind.Constant))
        {
            var members = new StringBuilder();
            foreach (ShaderField field in _fieldOrder)
            {
                if (field.Kind != FieldKind.Constant) continue;
                string length = field.ArrayLength > 0 ? "[" + field.ArrayLength.ToString(CultureInfo.InvariantCulture) + "]" : "";
                members.Append("    ").Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(length).Append(";\n");
            }
            globals = "struct " + MetalNames.GlobalsStruct + "\n{\n" + members + "};\n";
        }

        var text = new StringBuilder();
        text.Append("#include <metal_stdlib>\n\nusing namespace metal;\n");

        bool first = true;
        foreach (IRType type in _enumOrder)
        {
            bool unsigned = type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32;
            foreach (IREnumMember member in type.EnumMembers)
            {
                if (!stage.UsedEnumMembers.Contains((type, member.Name))) continue;
                if (first) text.Append('\n');
                first = false;
                text.Append("constant ").Append(unsigned ? "uint " : "int ").Append(_enumNames[type][member.Name]).Append(" = ");
                text.Append(Integer(Convert.ToInt64(member.Value, CultureInfo.InvariantCulture), unsigned)).Append(";\n");
            }
        }

        foreach (string each in stage.Structs) text.Append('\n').Append(each);
        if (globals.Length > 0) text.Append('\n').Append(globals);
        foreach (string each in stage.Items) text.Append('\n').Append(each);
        text.Append('\n').Append(entryStructs).Append(entry);
        return text.ToString();
    }
}
