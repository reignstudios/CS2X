using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

internal sealed partial class HlslShaderWriter
{
    // ---------------------------------------------------------------------------------------------
    // Functions
    // ---------------------------------------------------------------------------------------------

    /// <summary>The function of a method, which is written the first time it is asked for, after the functions it calls.</summary>
    private Function Require(IRMethod method)
    {
        if (!_functions.TryGetValue(method, out Function? function))
        {
            throw Error($"'{method.DeclaringType.FullName}.{method.Name}' is called, which is nothing a shader can call: a shader calls its own methods, those of the classes it derives from, static methods, and the methods of structs.");
        }
        if (function.IsWritten) return function;
        if (function.IsStarted)
        {
            throw Error($"'{method.DeclaringType.Name}.{method.Name}' calls itself, directly or through what it calls. HLSL has no recursion.");
        }
        function.IsStarted = true;
        var body = new Body(this, function, method);
        string text = body.WriteFunction();
        function.IsWritten = true;
        _items.Add(text);
        return function;
    }

    /// <summary>The method a call on the shader runs: for a virtual call the override the shader class has.</summary>
    private IRMethod Resolve(IRMethod method, bool isVirtual)
    {
        if (!isVirtual || method.VirtualSlot < 0 || method.VirtualSlot >= _root.Type.VirtualTable.Count) return method;
        return _root.Type.VirtualTable[method.VirtualSlot];
    }

    /// <summary>The name of a static field, which is written the first time it is named, after what its value names.</summary>
    /// <summary>True once a block was written as a loop that runs once (Body.JumpBlock): the file then turns off the warning fxc has for such a loop.</summary>
    private bool _hasLoopThatRunsOnce;

    private string StaticName(IRField field)
    {
        if (!_staticNames.TryGetValue(field, out string? name)) throw Error($"the static field '{field.DeclaringType.FullName}.{field.Name}' is not part of the program.");
        if (!_writtenStatics.Add(field)) return name;

        IRExpression? value = field.ConstantInitializer;
        if (value == null && field.DeclaringType.StaticConstructor?.Body is { } constructor)
        {
            foreach (IRStatement statement in constructor.Statements)
            {
                if (statement is IRExpressionStatement { Expression: IRAssignment { Target: IRFieldAccess { Field: var assigned }, Value: var assignedValue } } && ReferenceEquals(assigned, field))
                {
                    value = assignedValue;
                    break;
                }
            }
        }

        var text = new StringBuilder();
        text.Append("static ");
        if (field.IsReadOnly) text.Append("const ");
        text.Append(TypeName(field.Type)).Append(' ').Append(name);
        // A static field of C# starts as zero. HLSL promises that of no variable, so it is written.
        text.Append(" = ").Append(Bare(value != null ? new Body(this, null, null).Expression(value) : Zero(field.Type)));
        text.Append(";\n");
        _items.Add(text.ToString());
        return name;
    }

    /// <summary>True when a method of a struct changes the struct it is called on: the struct is then passed as "inout".</summary>
    private bool ChangesSelf(IRMethod method)
    {
        if (_changesSelf.TryGetValue(method, out bool known)) return known;
        _changesSelf[method] = false;
        bool changes = false;
        foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
        {
            switch (expression)
            {
                case IRAssignment assignment:
                    changes |= IsOfSelf(assignment.Target);
                    break;
                case IRCompoundAssignment compound:
                    changes |= IsOfSelf(compound.Target);
                    break;
                case IRIncrement increment:
                    changes |= IsOfSelf(increment.Target);
                    break;
                case IRCall call:
                    if (call.Instance != null && IsOfSelf(call.Instance))
                    {
                        if (call.Method.IsExtern) changes |= call.Method.IsAccessor && call.Method.Name.StartsWith("set_", StringComparison.Ordinal);
                        else if (call.Method.DeclaringType.Kind == IRTypeKind.Struct && call.Method.Body != null) changes |= ChangesSelf(call.Method);
                    }
                    for (int i = 0; i < call.Arguments.Count && i < call.Method.Parameters.Count; i++)
                    {
                        if (call.Method.Parameters[i].RefKind is IRRefKind.Ref or IRRefKind.Out) changes |= IsOfSelf(call.Arguments[i]);
                    }
                    break;
            }
            if (changes) break;
        }
        _changesSelf[method] = changes;
        return changes;
    }

    /// <summary>True for "this" of a struct and for a part of it.</summary>
    private static bool IsOfSelf(IRExpression expression)
    {
        while (true)
        {
            switch (expression)
            {
                case IRThis:
                    return true;
                case IRFieldAccess { Instance: { } instance }:
                    expression = instance;
                    break;
                case IRArrayElement element:
                    expression = element.Array;
                    break;
                case IRCall { Method: { IsExtern: true, IsAccessor: true }, Instance: { } receiver }:
                    expression = receiver;
                    break;
                default:
                    return false;
            }
        }
    }

    private string Zero(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Enum:
                return "0";
            case IRTypeKind.Primitive:
                return type.Primitive switch
                {
                    IRPrimitive.Boolean => "false",
                    IRPrimitive.Single or IRPrimitive.Double => "0.0",
                    IRPrimitive.UInt32 => "0u",
                    _ => "0"
                };
            default:
                return "((" + TypeName(type) + ")0)";
        }
    }

    // ---------------------------------------------------------------------------------------------
    // The body of one function
    // ---------------------------------------------------------------------------------------------

    private sealed class Body
    {
        private readonly HlslShaderWriter _w;
        private readonly Function? _function;
        private readonly IRMethod? _method;
        private readonly StringBuilder _text = new();
        private readonly Dictionary<IRLocal, string> _locals = new();
        private readonly Dictionary<IRParameter, string> _parameters = new();
        private readonly HashSet<string> _used = new(StringComparer.Ordinal);
        private Dictionary<IRLocal, IRLocalScope> _scopes = new();

        /// <summary>
        /// The length of each local that is an array. An array of HLSL is a value with its length
        /// in its type ("float weights[3]"), so the local is declared with the length it is made with.
        /// </summary>
        private readonly Dictionary<IRLocal, int> _arrayLengths = new();

        /// <summary>The blocks a "break" names, and whether the block is written as a loop that runs once.</summary>
        private readonly Dictionary<IRJumpBlock, bool> _blocks = new();

        private int _indent;

        /// <summary>True in a method or a constructor of a struct: "this" is the variable "self".</summary>
        private readonly bool _hasSelf;

        private readonly bool _isConstructor;

        public Body(HlslShaderWriter writer, Function? function, IRMethod? method)
        {
            _w = writer;
            _function = function;
            _method = method;
            _hasSelf = method != null && !method.IsStatic && method.DeclaringType.Kind == IRTypeKind.Struct;
            _isConstructor = _hasSelf && method!.Kind == IRMethodKind.Constructor;
        }

        private HlslEmitException Error(string message)
        {
            return _method != null ? _w.Error($"in '{_method.DeclaringType.Name}.{_method.Name}': {message}") : _w.Error(message);
        }

        private string Local(string wanted)
        {
            string name = HlslNames.Identifier(wanted);
            if (HlslNames.IsReserved(name)) name += "_";
            string stem = name;
            for (int i = 2; _used.Contains(name) || _w._names.IsTaken(name); i++) name = stem + "_" + i.ToString(CultureInfo.InvariantCulture);
            _used.Add(name);
            return name;
        }

        private void Line(string text)
        {
            _text.Append(' ', _indent * 4).Append(text).Append('\n');
        }

        public string WriteFunction()
        {
            IRMethod method = _method!;
            bool isCompute = ReferenceEquals(method, _w._computeMethod);
            bool isGeometry = ReferenceEquals(method, _w._geometryMethod);
            bool isHull = ReferenceEquals(method, _w._hullMethod);
            bool isDomain = ReferenceEquals(method, _w._domainMethod);
            bool isMesh = ReferenceEquals(method, _w._meshMethod);
            bool isAmplification = ReferenceEquals(method, _w._amplificationMethod);
            var signature = new StringBuilder();

            // A mesh function and an amplification function say the threads of one group, and a mesh function what its primitives are.
            if (isMesh)
            {
                signature.Append("[numthreads(").Append(string.Join(", ", _w._meshGroupSize.Select(size => size.ToString(CultureInfo.InvariantCulture)))).Append(")]\n");
                signature.Append("[outputtopology(\"").Append(_w._meshLines ? "line" : "triangle").Append("\")]\n");
            }
            if (isAmplification) signature.Append("[numthreads(").Append(string.Join(", ", _w._amplificationGroupSize.Select(size => size.ToString(CultureInfo.InvariantCulture)))).Append(")]\n");

            // For Vulkan a pixel function that reads what is one for a whole primitive names the extension of SPIR-V the decoration is of (the capability MeshShadingEXT is 5283).
            if (ReferenceEquals(method, _w._pixelMethod) && _w._api == ShaderApi.Vulkan && _w.ReadsPerPrimitive(method))
            {
                signature.Append("[[vk::ext_extension(\"SPV_EXT_mesh_shader\")]]\n[[vk::ext_capability(5283)]]\n");
            }

            // The hull function says the shape of the patch, how it is tessellated, and the function of what is one for the patch.
            if (isHull)
            {
                signature.Append("[domain(\"").Append(DomainWord(_w._patchDomain)).Append("\")]\n");
                signature.Append("[partitioning(\"").Append(PartitioningWord(_w._partitioning)).Append("\")]\n");
                signature.Append("[outputtopology(\"").Append(TopologyWord(_w._outputTopology)).Append("\")]\n");
                signature.Append("[outputcontrolpoints(").Append(_w._outputControlPoints.ToString(CultureInfo.InvariantCulture)).Append(")]\n");
                signature.Append("[patchconstantfunc(\"").Append(_w.Require(_w._patchConstantMethod!).Name).Append("\")]\n");
            }

            // The domain function says the shape of the patch.
            if (isDomain) signature.Append("[domain(\"").Append(DomainWord(_w._patchDomain)).Append("\")]\n");

            // The geometry function says the most vertices one run appends.
            if (isGeometry) signature.Append("[maxvertexcount(").Append(_w._maxVertexCount.ToString(CultureInfo.InvariantCulture)).Append(")]\n");

            // The compute function says the threads of one group.
            if (isCompute) signature.Append("[numthreads(").Append(string.Join(", ", _w._groupSize.Select(size => size.ToString(CultureInfo.InvariantCulture)))).Append(")]\n");

            // A library exports the functions of its stages, each of which says its stage, and no other function.
            NodeFunction? node = _w.NodeOf(method);
            if (_w.RayStageWord(method) is string stageWord) signature.Append("[shader(\"").Append(stageWord).Append("\")]\n");
            else if (node != null) _w.WriteNodeAttributes(node, signature);
            else if (_w.IsLibrary) signature.Append("static ");
            signature.Append(_isConstructor ? _w.TypeName(method.DeclaringType) : _w.TypeName(method.ReturnType));
            signature.Append(' ').Append(_function!.Name).Append('(');

            bool first = true;
            if (_hasSelf && !_isConstructor)
            {
                _used.Add("self");
                if (_w.ChangesSelf(method)) signature.Append("inout ");
                signature.Append(_w.TypeName(method.DeclaringType)).Append(" self");
                first = false;
            }
            foreach (IRParameter parameter in method.Parameters)
            {
                if (isAmplification && ReferenceEquals(parameter, _w._amplificationPayload))
                {
                    // What the amplification function hands the mesh function is a variable its threads share, and no parameter.
                    _parameters.Add(parameter, _w._payloadName!);
                    continue;
                }
                string name = Local(parameter.Name);
                _parameters.Add(parameter, name);
                if (!first) signature.Append(", ");
                first = false;
                if (node != null)
                {
                    // What the node is sent, a node it sends to ("[MaxRecords(2)] [NodeID("Leaf")] NodeOutput<Item> leaf"), or a number of its thread.
                    signature.Append(_w.NodeParameter(node, parameter, name));
                    continue;
                }
                if (isMesh || isAmplification)
                {
                    // "out vertices Vertex vertices[64]", "in payload Meshlets meshlets", or a number a thread is told with its semantic.
                    signature.Append(isMesh ? _w.MeshParameter(parameter, name) : _w.AmplificationParameter(parameter, name));
                    continue;
                }
                if (isGeometry)
                {
                    // The vertices of the primitive ("triangle Varyings input[3]"), the stream ("inout TriangleStream<Varyings> output") or the number of the primitive.
                    (string before, string after) = _w.GeometryParameter(parameter);
                    IRType type = parameter.Type.Kind == IRTypeKind.Array ? parameter.Type.ElementType! : parameter.Type;
                    signature.Append(before).Append(_w.TypeName(type)).Append(' ').Append(name).Append(after);
                    continue;
                }
                if (_w.IsOfPatch(parameter))
                {
                    // The control points of the patch ("InputPatch<Control, 3> patch") or a value with its semantic.
                    signature.Append(_w.PatchParameter(parameter, name));
                    continue;
                }
                if (parameter.RefKind == IRRefKind.Ref) signature.Append("inout ");
                else if (parameter.RefKind == IRRefKind.Out) signature.Append("out ");
                signature.Append(_w.TypeName(parameter.Type)).Append(' ').Append(name);

                // A parameter of the compute function is a number the thread is told, which its semantic names.
                if (isCompute) signature.Append(" : ").Append(_w.ThreadSemantic(parameter));
            }
            if (isDomain && !method.Parameters.Any(parameter => _w.ControlPointsOf(parameter) > 0))
            {
                // dxc numbers what a hull function writes and a domain function reads for Vulkan by all of it, in the order of
                // the semantics, so a domain function that reads no control point takes them all the same: the numbers are then those of the hull function.
                if (!first) signature.Append(", ");
                first = false;
                signature.Append("const OutputPatch<").Append(_w.TypeName(_w._hullMethod!.ReturnType)).Append(", ").Append(_w._outputControlPoints.ToString(CultureInfo.InvariantCulture)).Append("> ").Append(Local("patch"));
            }
            if (isDomain && !method.Parameters.Any(parameter => _w.IsConstants(parameter)))
            {
                // fxc compiles a domain function only when it is given the tessellation factors (X3502), so one that reads nothing of the patch constant function takes them all the same.
                if (!first) signature.Append(", ");
                signature.Append(_w.TypeName(_w._patchConstantMethod!.ReturnType)).Append(' ').Append(Local("factors"));
            }
            signature.Append(')');

            // A pixel function that returns the color itself and not a struct of what it writes.
            if (ReferenceEquals(method, _w._pixelMethod) && HlslLayout.TryValueType(method.ReturnType, out _))
            {
                signature.Append(" : ").Append(_w._version.HasConstantBuffers ? "SV_Target0" : "COLOR0");
            }

            _scopes = IRLocalScope.Of(method);
            foreach (IRLocal local in method.Locals) _locals[local] = Local(local.Name);
            foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
            {
                if (statement is IRLocalDeclaration { Local.Type.Kind: IRTypeKind.Array } declaration) _arrayLengths[declaration.Local] = MadeLength(declaration);
            }

            _indent = 1;
            if (_isConstructor)
            {
                _used.Add("self");
                Line($"{_w.TypeName(method.DeclaringType)} self = {Bare(_w.Zero(method.DeclaringType))};");
            }

            // A local that is not named only from its declaration on (a temporary, an "out var") belongs to the whole function.
            foreach (IRLocal local in method.Locals)
            {
                if (_scopes.ContainsKey(local)) continue;
                if (local.Type.Kind == IRTypeKind.Array) Line($"{ArrayDeclarator(local)} = {Bare(ZeroArray(local.Type, ArrayLength(local)))};");
                else if (IsRayQuery(local.Type)) Line($"{_w.TypeName(local.Type)} {_locals[local]};");
                else Line($"{_w.TypeName(local.Type)} {_locals[local]} = {Bare(_w.Zero(local.Type))};");
            }

            IRBlock body = method.Body!;
            foreach (IRStatement statement in body.Statements) Statement(statement);
            if (_isConstructor && (body.Statements.Count == 0 || body.Statements[body.Statements.Count - 1] is not IRReturn)) Line("return self;");

            return signature + "\n{\n" + _text + "}\n";
        }

        // -----------------------------------------------------------------------------------------
        // Statements
        // -----------------------------------------------------------------------------------------

        private void Block(IRStatement? statement)
        {
            Line("{");
            _indent++;
            if (statement is IRBlock block)
            {
                foreach (IRStatement each in block.Statements) Statement(each);
            }
            else if (statement != null)
            {
                Statement(statement);
            }
            _indent--;
            Line("}");
        }

        private void Statement(IRStatement statement)
        {
            switch (statement)
            {
                case IRBlock block:
                    // A block that only groups what a lowering made (a store and what uses it) needs no braces: every local has a name of its own.
                    foreach (IRStatement each in block.Statements) Statement(each);
                    break;
                case IREmptyStatement:
                    break;
                case IRExpressionStatement expressionStatement:
                    ExpressionStatement(expressionStatement.Expression);
                    break;
                case IRLocalDeclaration declaration:
                    Declare(declaration);
                    break;
                case IRIf conditional:
                    If(conditional, "if");
                    break;
                case IRWhile loop:
                    Line($"while ({Bare(Expression(loop.Condition))})");
                    Block(loop.Body);
                    break;
                case IRDoWhile loop:
                    Line("do");
                    Block(loop.Body);
                    Line($"while ({Bare(Expression(loop.Condition))});");
                    break;
                case IRFor loop:
                    For(loop);
                    break;
                case IRSwitch switchStatement:
                    Switch(switchStatement);
                    break;
                case IRBreak leave:
                    if (leave.Target == null)
                    {
                        Line("break;");
                    }
                    else if (!_blocks.TryGetValue(leave.Target, out bool isLoop))
                    {
                        throw Error("a 'break' leaves a block that is not around it.");
                    }
                    else if (isLoop)
                    {
                        Line("break;");
                    }
                    break;
                case IRContinue:
                    Line("continue;");
                    break;
                case IRReturn returned:
                    if (_isConstructor) Line("return self;");
                    else Line(returned.Value != null ? $"return {Bare(Expression(AfterEffects(returned.Value)))};" : "return;");
                    break;
                case IRJumpBlock block:
                    JumpBlock(block);
                    break;
                case IRThrow:
                    throw Error("'throw' is used. A shader has no exceptions.");
                case IRTry:
                case IRUsing:
                case IRLock:
                    throw Error("try, using and lock are used. A shader has no exceptions, nothing to dispose and no threads.");
                case IRGoto:
                case IRLabel:
                case IRJumpStates:
                    throw Error("'goto' is used. HLSL has no jump.");
                default:
                    throw Error($"a statement of the kind {statement.GetType().Name} cannot be written as HLSL.");
            }
        }

        private void Declare(IRLocalDeclaration declaration)
        {
            string name = _locals[declaration.Local];
            IRExpression? initializer = declaration.Initializer != null ? AfterEffects(declaration.Initializer) : null;
            if (declaration.Local.Type.Kind == IRTypeKind.Array)
            {
                DeclareArray(declaration.Local, initializer);
            }
            else if (IsRayQuery(declaration.Local.Type))
            {
                // A ray query is no value: it is declared, and TraceRayInline starts it.
                if (initializer is not (null or IRDefault or IRNewObject { Constructor: null })) throw Error(QueryIsNoValue);
                if (_scopes.ContainsKey(declaration.Local)) Line($"{_w.TypeName(declaration.Local.Type)} {name};");
            }
            else if (_scopes.ContainsKey(declaration.Local))
            {
                Line(initializer != null
                    ? $"{_w.TypeName(declaration.Local.Type)} {name} = {Bare(Expression(initializer))};"
                    : $"{_w.TypeName(declaration.Local.Type)} {name};");
            }
            else if (initializer != null)
            {
                Line($"{name} = {Bare(Expression(initializer))};");
            }
        }

        // -----------------------------------------------------------------------------------------
        // Arrays that are locals
        //
        // "float[] w = new float[3];" is "float w[3] = (float[3])0;", and
        // "float[] w = { a, b, c };" is "float w[3] = { a, b, c };": every version of HLSL has
        // both. The analyzer lets an array be made only where a local is declared, with a length
        // that is a constant, and lets nothing copy, pass or return it: an array of C# is a
        // reference and one of HLSL a value, and that is the one place where the two are the same.
        // -----------------------------------------------------------------------------------------

        /// <summary>The length the array of a declaration is made with.</summary>
        private int MadeLength(IRLocalDeclaration declaration)
        {
            IRExpression? value = declaration.Initializer;
            while (value is IRSequence sequence) value = sequence.Value;
            if (value is IRNewArray creation && ConstantLength(creation) is int length) return length;
            throw Error($"the array '{declaration.Local.Name}' is not made where it is declared, with a length that is a constant. HLSL has the length of an array in its type: write 'float[] {declaration.Local.Name} = new float[3];'.");
        }

        /// <summary>
        /// The length of a new array where it is a constant greater than 0 that the elements, if
        /// any, agree with. The length of another array is one: "new float[Table.Length]".
        /// </summary>
        private int? ConstantLength(IRNewArray creation)
        {
            IRExpression length = creation.Length;
            while (length is IRCast { Kind: IRCastKind.Numeric } cast) length = cast.Operand;
            long count;
            if (length is IRCall { Method: { IsExtern: true, Name: "get_Length", DeclaringType.FullName: "System.Array" } } call)
            {
                count = KnownLength(call.Instance);
            }
            else if (length is IRLiteral { Value: not null and not bool and not string and not char } literal)
            {
                try
                {
                    count = Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture);
                }
                catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            if (count <= 0 || count > int.MaxValue) return null;
            if (creation.Elements != null && creation.Elements.Count != count) return null;
            return (int)count;
        }

        private int ArrayLength(IRLocal local)
        {
            return _arrayLengths.TryGetValue(local, out int length) ? length : throw Error($"the array '{local.Name}' is never made. Write 'new float[3]' where it is declared.");
        }

        /// <summary>"float weights[3]": the type of the elements, the name, the length.</summary>
        private string ArrayDeclarator(IRLocal local)
        {
            return $"{_w.TypeName(local.Type.ElementType!)} {_locals[local]}[{ArrayLength(local).ToString(CultureInfo.InvariantCulture)}]";
        }

        /// <summary>An array of zeros: "((float[3])0)".</summary>
        private string ZeroArray(IRType arrayType, int length)
        {
            return $"(({_w.TypeName(arrayType.ElementType!)}[{length.ToString(CultureInfo.InvariantCulture)}])0)";
        }

        private void DeclareArray(IRLocal local, IRExpression? initializer)
        {
            if (initializer is not IRNewArray creation) throw Error($"the array '{local.Name}' is not made where it is declared. Write 'new float[3]' there.");
            string name = _locals[local];
            bool declares = _scopes.ContainsKey(local);
            if (creation.Elements == null)
            {
                string zero = Bare(ZeroArray(local.Type, ArrayLength(local)));
                Line(declares ? $"{ArrayDeclarator(local)} = {zero};" : $"{name} = {zero};");
            }
            else if (declares)
            {
                Line($"{ArrayDeclarator(local)} = {{ {Arguments(creation.Elements)} }};");
            }
            else
            {
                // The local was declared at the start of the function: the list of values is a list of stores.
                for (int i = 0; i < creation.Elements.Count; i++) Line($"{name}[{i.ToString(CultureInfo.InvariantCulture)}] = {Bare(Expression(creation.Elements[i]))};");
            }
        }

        /// <summary>The length of an array, which is a constant in HLSL: of a local the length it is made with, of a field its [ArrayLength].</summary>
        private string LengthOfArray(IRExpression? array)
        {
            int length = KnownLength(array);
            if (length <= 0) throw Error("the length of an array is asked that is neither a local nor a field with [ArrayLength(n)].");
            return length.ToString(CultureInfo.InvariantCulture);
        }

        private int KnownLength(IRExpression? array)
        {
            while (array is IRCast { Kind: IRCastKind.Upcast } cast) array = cast.Operand;
            return array switch
            {
                IRLocalReference local => _arrayLengths.TryGetValue(local.Local, out int length) ? length : 0,
                IRFieldAccess access => Attribute(access.Field.Attributes, "ArrayLength")?.Int32(0) ?? 0,

                // The vertices a geometry function reads.
                IRParameterReference parameter when ReferenceEquals(parameter.Parameter, _w._geometryVertices) => _w._geometryVertexCount,

                // The arrays a mesh function writes.
                IRParameterReference parameter when _w.MeshLength(parameter.Parameter) > 0 => _w.MeshLength(parameter.Parameter),

                // The control points of a patch.
                IRParameterReference parameter => _w.ControlPointsOf(parameter.Parameter),
                _ => 0,
            };
        }

        private void If(IRIf conditional, string keyword)
        {
            Line($"{keyword} ({Bare(Expression(conditional.Condition))})");
            Block(conditional.WhenTrue);
            IRStatement? otherwise = conditional.WhenFalse;
            while (otherwise is IRBlock { Statements.Count: 1 } block && block.Statements[0] is IRIf) otherwise = block.Statements[0];
            if (otherwise is IRIf chained)
            {
                If(chained, "else if");
            }
            else if (otherwise != null && otherwise is not IREmptyStatement && otherwise is not IRBlock { Statements.Count: 0 })
            {
                Line("else");
                Block(otherwise);
            }
        }

        private void For(IRFor loop)
        {
            // The header declares its locals when it declares nothing else and all are of one type; anything else stands before the loop.
            var parts = new List<string>();
            string? type = null;
            bool inHeader = true;
            foreach (IRStatement initializer in loop.Initializers)
            {
                if (initializer is IRLocalDeclaration { Initializer: not null, Local.Type.Kind: not IRTypeKind.Array } declaration && _scopes.TryGetValue(declaration.Local, out IRLocalScope? scope) && ReferenceEquals(scope.For, loop))
                {
                    string typeName = _w.TypeName(declaration.Local.Type);
                    if (type != null && type != typeName) inHeader = false;
                    if (parts.Count > 0 && type == null) inHeader = false;
                    type = typeName;
                    parts.Add($"{_locals[declaration.Local]} = {Bare(Expression(declaration.Initializer!))}");
                }
                else if (initializer is IRExpressionStatement expressionStatement && type == null)
                {
                    parts.Add(Bare(Expression(expressionStatement.Expression)));
                }
                else
                {
                    inHeader = false;
                }
            }

            string header = "";
            if (inHeader)
            {
                header = (type != null ? type + " " : "") + string.Join(", ", parts);
            }
            else
            {
                foreach (IRStatement initializer in loop.Initializers) Statement(initializer);
            }

            string condition = loop.Condition != null ? " " + Bare(Expression(loop.Condition)) : "";
            string increments = loop.Increments.Count > 0 ? " " + string.Join(", ", loop.Increments.Select(each => Bare(Expression(each)))) : "";
            Line($"for ({header};{condition};{increments})");
            Block(loop.Body);
        }

        private void Switch(IRSwitch switchStatement)
        {
            Line($"switch ({Bare(Expression(switchStatement.Value))})");
            Line("{");
            _indent++;
            foreach (IRSwitchSection section in switchStatement.Sections)
            {
                foreach (IRLiteral label in section.Labels) Line($"case {Bare(Expression(label))}:");
                if (section.IsDefault) Line("default:");
                _indent++;
                foreach (IRStatement each in section.Body) Statement(each);
                _indent--;
            }
            _indent--;
            Line("}");
        }

        /// <summary>
        /// A switch as a chain of tests (<see cref="IRSwitchChain"/>): the chain stands in a
        /// block that a "break" of the switch leaves. Where every such break is the last
        /// thing its branch does, the chain is written as it is and the breaks are not: the
        /// branch ends there anyway. Otherwise the block is a loop that runs once, which
        /// "break" leaves.
        /// </summary>
        private void JumpBlock(IRJumpBlock block)
        {
            if (block.IsLoop) throw Error("'goto case' and 'goto default' are used. HLSL has no jump.");
            if (EndsEveryBranch(block.Statements, block))
            {
                _blocks[block] = false;
                foreach (IRStatement each in block.Statements) Statement(each);
                return;
            }

            if (ContinuesOutside(block.Statements))
            {
                throw Error($"a 'continue' stands in a switch that leaves a section before its end. HLSL {_w._version.Name} has no switch, and the loop that stands for it would take the 'continue'. Write the switch as if and else, or end each section with its break only.");
            }
            _blocks[block] = true;
            Line("do");
            Line("{");
            _indent++;
            foreach (IRStatement each in block.Statements) Statement(each);
            _indent--;
            Line("}");
            Line("while (false);");
            _w._hasLoopThatRunsOnce = true;
        }

        /// <summary>True when every break of the block is the last statement of a branch that ends the block.</summary>
        private static bool EndsEveryBranch(IReadOnlyList<IRStatement> statements, IRJumpBlock block)
        {
            for (int i = 0; i < statements.Count; i++)
            {
                IRStatement statement = statements[i];
                bool last = i == statements.Count - 1;
                switch (statement)
                {
                    case IRBreak leave when ReferenceEquals(leave.Target, block):
                        if (!last) return false;
                        break;
                    case IRIf conditional when last:
                        if (!EndsEveryBranch(Statements(conditional.WhenTrue), block) || !EndsEveryBranch(Statements(conditional.WhenFalse), block)) return false;
                        break;
                    case IRBlock nested when last:
                        if (!EndsEveryBranch(nested.Statements, block)) return false;
                        break;
                    default:
                        foreach (IRStatement nested in IRWalk.StatementsAndSelf(statement))
                        {
                            if (nested is IRBreak inner && ReferenceEquals(inner.Target, block)) return false;
                        }
                        break;
                }
            }
            return true;
        }

        private static IReadOnlyList<IRStatement> Statements(IRStatement? statement)
        {
            return statement switch
            {
                null => Array.Empty<IRStatement>(),
                IRBlock block => block.Statements,
                _ => new[] { statement }
            };
        }

        /// <summary>True when a "continue" in the statements means a loop outside them.</summary>
        private static bool ContinuesOutside(IReadOnlyList<IRStatement> statements)
        {
            foreach (IRStatement statement in statements)
            {
                switch (statement)
                {
                    case IRContinue:
                        return true;
                    case IRWhile or IRDoWhile or IRFor:
                        break;
                    case IRBlock block:
                        if (ContinuesOutside(block.Statements)) return true;
                        break;
                    case IRJumpBlock block:
                        if (ContinuesOutside(block.Statements)) return true;
                        break;
                    case IRIf conditional:
                        if (ContinuesOutside(Statements(conditional.WhenTrue)) || ContinuesOutside(Statements(conditional.WhenFalse))) return true;
                        break;
                    case IRSwitch switchStatement:
                        foreach (IRSwitchSection section in switchStatement.Sections)
                        {
                            if (ContinuesOutside(section.Body)) return true;
                        }
                        break;
                }
            }
            return false;
        }

        /// <summary>
        /// The value of a declaration or of a return that is a sequence ("a = 1, b = 2, a + b", which
        /// an object initializer is lowered to): what comes before the value is written as
        /// statements, and the value is returned. Nothing else of the statement runs before them.
        /// </summary>
        private IRExpression AfterEffects(IRExpression value)
        {
            while (value is IRSequence sequence)
            {
                foreach (IRExpression effect in sequence.Effects) ExpressionStatement(effect);
                value = sequence.Value;
            }
            return value;
        }

        private void ExpressionStatement(IRExpression expression)
        {
            switch (expression)
            {
                case IRCall { Method: { IsExtern: true, NativeName: "discard" } }:
                    Line("discard;");
                    break;
                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) ExpressionStatement(effect);
                    if (sequence.Value is not (IRLocalReference or IRParameterReference or IRLiteral or IRDefault)) ExpressionStatement(sequence.Value);
                    break;
                case IRConditional { Type.Kind: IRTypeKind.Void } conditional:
                    Line($"if ({Bare(Expression(conditional.Condition))})");
                    Line("{");
                    _indent++;
                    if (conditional.WhenTrue is not (IRLiteral or IRDefault)) ExpressionStatement(conditional.WhenTrue);
                    _indent--;
                    Line("}");
                    if (conditional.WhenFalse is not (IRLiteral or IRDefault))
                    {
                        Line("else");
                        Line("{");
                        _indent++;
                        ExpressionStatement(conditional.WhenFalse);
                        _indent--;
                        Line("}");
                    }
                    break;
                default:
                    Line(Bare(Expression(expression)) + ";");
                    break;
            }
        }

        // -----------------------------------------------------------------------------------------
        // Expressions
        // -----------------------------------------------------------------------------------------

        /// <summary>An expression as HLSL. Everything that is an operation is in parentheses.</summary>
        public string Expression(IRExpression expression)
        {
            switch (expression)
            {
                case IRLiteral literal:
                    return Literal(literal);
                case IRDefault zero:
                    return _w.Zero(zero.Type);
                case IRLocalReference local:
                    return _locals.TryGetValue(local.Local, out string? localName) ? localName : throw Error($"the local '{local.Local.Name}' is not one of the function.");
                case IRParameterReference parameter:
                    return _parameters.TryGetValue(parameter.Parameter, out string? parameterName) ? parameterName : throw Error($"the parameter '{parameter.Parameter.Name}' is not one of the function.");
                case IRThis:
                    if (_hasSelf) return "self";
                    throw Error("'this' is used as a value. A shader is not an object in HLSL: its fields and methods can be named, the shader itself cannot be passed or stored.");
                case IRFieldAccess field:
                    return Field(field);
                case IRArrayElement element:
                    return $"{Expression(element.Array)}[{Bare(Expression(element.Index))}]";
                case IRCall call:
                    return Call(call);
                case IRNewObject creation:
                    return New(creation);
                case IRUnary unary:
                    return $"({UnarySymbol(unary.Operator)}{Expression(unary.Operand)})";
                case IRBinary binary:
                    return $"({Expression(binary.Left)} {BinarySymbol(binary.Operator)} {Expression(binary.Right)})";
                case IRAssignment assignment:
                    return $"({Expression(assignment.Target)} = {Bare(Expression(assignment.Value))})";
                case IRCompoundAssignment compound:
                    return $"({Expression(compound.Target)} {BinarySymbol(compound.Operator)}= {Bare(Expression(compound.Value))})";
                case IRIncrement increment:
                    {
                        string symbol = increment.IsDecrement ? "--" : "++";
                        string target = Expression(increment.Target);
                        return increment.IsPostfix || increment.IsWrittenPostfix ? $"({target}{symbol})" : $"({symbol}{target})";
                    }
                case IRConditional conditional:
                    return $"({Expression(conditional.Condition)} ? {Expression(conditional.WhenTrue)} : {Expression(conditional.WhenFalse)})";
                case IRCast cast:
                    return Cast(cast);
                case IRSequence sequence:
                    // Two pairs of parentheses: the outer one may be taken off where the expression stands alone
                    // (Bare), and a comma without parentheses would end an argument or a declaration.
                    return "((" + string.Join(", ", sequence.Effects.Select(each => Bare(Expression(each))).Append(Bare(Expression(sequence.Value)))) + "))";
                case IRNewArray creation:
                    // "kernel.Weights = new float[3];": the array of a struct is there already, and this sets it to zeros.
                    if (creation.Elements == null && ConstantLength(creation) is int made) return ZeroArray(creation.Type, made);
                    throw Error("an array is made where no local is declared. HLSL has no array that is made when the shader runs: an array is a local made where it is declared ('float[] w = new float[3];'), or a field with [ArrayLength(n)].");
                case IRIsInstance:
                case IRAsInstance:
                    throw Error("'is' or 'as' is used. A shader has no objects whose type could be asked.");
                case IRDelegateCreation:
                    throw Error("a delegate is made. HLSL has no value that is a function.");
                default:
                    throw Error($"an expression of the kind {expression.GetType().Name} cannot be written as HLSL.");
            }
        }

        private string Literal(IRLiteral literal)
        {
            if (literal.Type.Kind == IRTypeKind.Enum && literal.Value != null && literal.Value is not bool) return _w.EnumMember(literal.Type, literal.Value);
            switch (literal.Value)
            {
                case null:
                    throw Error("'null' is used. A shader has no references.");
                case bool flag:
                    return flag ? "true" : "false";
                case float single:
                    return Real(single, single.ToString("R", CultureInfo.InvariantCulture), "");
                case double real:
                    return Real(real, real.ToString("R", CultureInfo.InvariantCulture), literal.Type.Primitive == IRPrimitive.Double ? "L" : "");
                case string:
                    throw Error("a string is used. HLSL has no strings.");
                case char:
                    throw Error("a char is used. HLSL has no characters.");
                default:
                    break;
            }

            // An integer, in the type the program has it in: a float where C# made it one ("x * 2" of a float).
            if (literal.Type.Primitive is IRPrimitive.Single or IRPrimitive.Double)
            {
                double value = Convert.ToDouble(literal.Value, CultureInfo.InvariantCulture);
                return Real(value, value.ToString("R", CultureInfo.InvariantCulture), literal.Type.Primitive == IRPrimitive.Double ? "L" : "");
            }
            if (literal.Type.Primitive is IRPrimitive.UInt32)
            {
                return Convert.ToUInt64(literal.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "u";
            }
            // A 64-bit integer (HLSL 6.0) has the suffix of one: 5LL is an int64_t and 5ULL a uint64_t.
            if (literal.Type.Primitive is IRPrimitive.UInt64)
            {
                return Convert.ToUInt64(literal.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "ULL";
            }
            long integer = Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture);
            if (literal.Type.Primitive is IRPrimitive.Int64)
            {
                if (integer == long.MinValue) return "(-9223372036854775807LL - 1LL)";
                return integer < 0 ? "(" + integer.ToString(CultureInfo.InvariantCulture) + "LL)" : integer.ToString(CultureInfo.InvariantCulture) + "LL";
            }
            if (integer == int.MinValue) return "(-2147483647 - 1)";
            return integer < 0 ? "(" + integer.ToString(CultureInfo.InvariantCulture) + ")" : integer.ToString(CultureInfo.InvariantCulture);
        }

        private static string Real(double value, string text, string suffix)
        {
            if (double.IsNaN(value)) return "(0.0 / 0.0)";
            if (double.IsPositiveInfinity(value)) return "(1.0 / 0.0)";
            if (double.IsNegativeInfinity(value)) return "(-1.0 / 0.0)";
            if (text.IndexOf('.') < 0 && text.IndexOf('E') < 0 && text.IndexOf('e') < 0) text += ".0";
            text += suffix;
            return value < 0 || (value == 0 && text[0] == '-') ? "(" + text + ")" : text;
        }

        private static string UnarySymbol(IRUnaryOperator op)
        {
            return op switch
            {
                IRUnaryOperator.Plus => "+",
                IRUnaryOperator.Negate => "-",
                IRUnaryOperator.LogicalNot => "!",
                _ => "~"
            };
        }

        private static string BinarySymbol(IRBinaryOperator op)
        {
            return op switch
            {
                IRBinaryOperator.Add => "+",
                IRBinaryOperator.Subtract => "-",
                IRBinaryOperator.Multiply => "*",
                IRBinaryOperator.Divide => "/",
                IRBinaryOperator.Remainder => "%",
                IRBinaryOperator.ShiftLeft => "<<",
                IRBinaryOperator.ShiftRight => ">>",
                IRBinaryOperator.BitwiseAnd => "&",
                IRBinaryOperator.BitwiseOr => "|",
                IRBinaryOperator.ExclusiveOr => "^",
                IRBinaryOperator.LogicalAnd => "&&",
                IRBinaryOperator.LogicalOr => "||",
                IRBinaryOperator.Equal => "==",
                IRBinaryOperator.NotEqual => "!=",
                IRBinaryOperator.LessThan => "<",
                IRBinaryOperator.LessThanOrEqual => "<=",
                IRBinaryOperator.GreaterThan => ">",
                _ => ">="
            };
        }

        /// <summary>A conversion: written where the program wrote a cast, and nowhere else. HLSL converts by itself where C# does.</summary>
        private string Cast(IRCast cast)
        {
            if (cast.Kind != IRCastKind.Numeric)
            {
                if (cast.Kind == IRCastKind.Upcast) return Expression(cast.Operand);
                throw Error("a cast to a class is used. A shader has no objects.");
            }
            string operand = Expression(cast.Operand);
            return cast.IsWritten ? $"(({_w.TypeName(cast.Type)})({Bare(operand)}))" : operand;
        }

        private string Field(IRFieldAccess access)
        {
            IRField field = access.Field;
            if (field.IsStatic || access.Instance == null) return _w.StaticName(field);

            if (field.DeclaringType.Kind == IRTypeKind.Class)
            {
                if (!IsThis(access.Instance) || !_w._fields.TryGetValue(field, out ShaderField? shaderField))
                {
                    throw Error($"the field '{field.Name}' of an object is read. A shader has no objects: only the fields of the shader itself are there.");
                }
                if (shaderField.Kind == FieldKind.Sampler && !_w._version.HasConstantBuffers)
                {
                    throw Error($"the sampler '{field.Name}' is used as a value. HLSL {_w._version.Name} has no sampler apart from its texture: a sampler can only be named where a texture is read.");
                }
                _function?.Fields.Add(shaderField);
                return shaderField.Name;
            }
            return $"{Expression(access.Instance)}.{_w.FieldName(field)}";
        }

        /// <summary>What is said where a ray query is used as a value.</summary>
        private const string QueryIsNoValue = "a ray query is given a value. A ray query (RayQuery) is a local of a function that TraceRayInline starts: it is no value that is copied, stored or handed to another function.";

        private string Arguments(IReadOnlyList<IRExpression> arguments)
        {
            return string.Join(", ", arguments.Select(each => Bare(Expression(each))));
        }

        private string New(IRNewObject creation)
        {
            if (creation.Type.Kind != IRTypeKind.Struct)
            {
                throw Error($"an object of the class '{creation.Type.Name}' is made. A shader has no objects: a class is a shader or a static class, and values are structs.");
            }
            if (creation.Constructor == null) return _w.Zero(creation.Type);
            if (creation.Constructor.IsExtern) return Construct(creation.Constructor, creation.Arguments);
            Function constructor = _w.Require(creation.Constructor);
            _function?.Calls.Add(constructor);
            return $"{constructor.Name}({Arguments(creation.Arguments)})";
        }

        /// <summary>A constructor of the core library: the HLSL constructor ("float4(a, b)"), or a cast where its name is in parentheses.</summary>
        private string Construct(IRMethod constructor, IReadOnlyList<IRExpression> arguments)
        {
            string native = constructor.NativeName ?? throw Error($"the constructor of '{constructor.DeclaringType.Name}' has no HLSL name.");
            return native.StartsWith('(') ? $"({native}({Arguments(arguments)}))" : $"{native}({Arguments(arguments)})";
        }

        private string Call(IRCall call)
        {
            IRMethod method = call.Method;
            if (method.Kind == IRMethodKind.DelegateInvoke) throw Error("a delegate is called. HLSL has no value that is a function.");
            if (method.IsExtern && method.Name == "get_Length" && method.DeclaringType.FullName == "System.Array") return LengthOfArray(call.Instance);
            if (method.IsExtern) return Native(call);

            if (method.Kind == IRMethodKind.Constructor)
            {
                // "this(...)" of a constructor of a struct.
                if (_isConstructor && call.Instance is IRThis && ReferenceEquals(method.DeclaringType, _method!.DeclaringType))
                {
                    Function chained = _w.Require(method);
                    _function?.Calls.Add(chained);
                    return $"(self = {chained.Name}({Arguments(call.Arguments)}))";
                }
                throw Error($"the constructor of the class '{method.DeclaringType.Name}' is called. A shader has no objects.");
            }

            string receiver = "";
            IRMethod target = method;
            if (!method.IsStatic)
            {
                if (call.Instance == null) throw Error($"'{method.Name}' is called on nothing.");
                if (method.DeclaringType.Kind == IRTypeKind.Class)
                {
                    if (!IsThis(call.Instance))
                    {
                        throw Error($"'{method.Name}' is called on an object. A shader has no objects: only the methods of the shader itself, static methods and the methods of structs can be called.");
                    }
                    target = _w.Resolve(method, call.IsVirtual);
                    if (target.IsAbstract || target.Body == null) throw Error($"'{method.Name}' is called, which has no body in this shader.");
                }
                else
                {
                    receiver = _w.ChangesSelf(method) ? Expression(call.Instance) : Bare(Expression(call.Instance));
                }
            }

            Function function = _w.Require(target);
            _function?.Calls.Add(function);
            string arguments = Arguments(call.Arguments);
            if (receiver.Length > 0) arguments = arguments.Length > 0 ? receiver + ", " + arguments : receiver;
            return $"{function.Name}({arguments})";
        }

        /// <summary>
        /// A call of something the core library declares extern: what HLSL has under the name
        /// its [Hlsl] or [Native] attribute gives (CS2X.HlslAttribute lists the forms).
        /// </summary>
        private string Native(IRCall call)
        {
            IRMethod method = call.Method;
            string native = method.NativeName ?? throw Error($"'{method.DeclaringType.Name}.{method.Name}' is extern and has no HLSL name.");
            IReadOnlyList<IRExpression> arguments = call.Arguments;

            if (method.Kind == IRMethodKind.Constructor) return Construct(method, arguments);

            if (method.IsStatic)
            {
                if (native == "discard") throw Error("Discard() is used as a value. It is a statement.");
                if (native == "DispatchMesh")
                {
                    if (!ReferenceEquals(_method, _w._amplificationMethod))
                    {
                        throw Error("DispatchMesh is called. It is called in the amplification function of a shader itself (a method marked [Amplification]), which it ends, and in no function that one calls.");
                    }
                    // HLSL names what the mesh function is given where the groups are asked for.
                    return $"DispatchMesh({Arguments(arguments)}, {_w.PayloadVariable()})";
                }
                if (native == "SetMeshOutputCounts" && !ReferenceEquals(_method, _w._meshMethod))
                {
                    throw Error("SetMeshOutputCounts is called. It is called in the mesh function of a shader itself (a method marked [Mesh]), and in no function that one calls.");
                }
                if (method.DeclaringType.FullName == "CS2X.Shader" && RayCalls.ContainsKey(method.Name)) _w.TakeRayCall(_function, _method, method, arguments, Error);
                if (native == "GetRemainingRecursionLevels" && !_w.IsWorkGraph)
                {
                    throw Error("GetRemainingRecursionLevels is called, and the shader has no node of a work graph. It says how many more times a node may send records to itself.");
                }
                if (method.Name.StartsWith("op_", StringComparison.Ordinal))
                {
                    // A conversion: "(int3)".
                    if (native.StartsWith('(')) return $"({native}({Arguments(arguments)}))";
                    if (arguments.Count == 1) return $"({native}{Expression(arguments[0])})";
                    if (arguments.Count == 2) return $"({Expression(arguments[0])} {native} {Expression(arguments[1])})";
                }
                return $"{native}({Arguments(arguments)})";
            }

            if (call.Instance == null) throw Error($"'{method.Name}' is called on nothing.");
            if (method.IsAccessor)
            {
                string receiver = Expression(call.Instance);
                bool writes = method.Name.StartsWith("set_", StringComparison.Ordinal);
                if (native == "[]" && call.Instance is IRFieldAccess { Field: var resourceField } && _w._fields.TryGetValue(resourceField, out ShaderField? resource) && resource.Kind is FieldKind.Elements or FieldKind.Image)
                {
                    if (writes) resource.IsStored = true;
                    else resource.IsRead = true;

                    // Direct3D reads a texel of a texture that is written only where it is one number of 32 bits
                    // (a typed UAV load); every other format needs a device that says it has it.
                    if (!writes && resource.Kind == FieldKind.Image && _w._api != ShaderApi.Vulkan && !(HlslLayout.TryValueType(resource.ElementType!, out ShaderValueType texel) && texel.IsScalar))
                    {
                        throw Error($"a texel of the texture '{resource.Name}' is read, and the shader writes that texture. Direct3D reads a texture that is written only where a texel is one number of 32 bits (RWTexture2D<float>, <int>, <uint>): every other format is read on a device with a feature for it alone, and CS2X has no extension for it yet. Read the texels from a Texture2D of the same texture, or write to another one.");
                    }
                }
                if (native == "[]")
                {
                    string element = $"{receiver}[{Bare(Expression(arguments[0]))}]";
                    return writes ? $"({element} = {Bare(Expression(arguments[1]))})" : element;
                }
                string member = $"{receiver}.{native}";
                return writes ? $"({member} = {Bare(Expression(arguments[0]))})" : member;
            }

            if (IsTexture(method.DeclaringType)) return TextureRead(call, native);
            if (IsRayQuery(method.DeclaringType))
            {
                if (call.Instance is not IRLocalReference) throw Error($"'{method.Name}' is called on something that is no local. A ray query (RayQuery) is a local of the function that traces the ray.");
                if (native == "TraceRayInline" && (arguments[0] is not IRFieldAccess { Field: var sceneField } || !_w._fields.TryGetValue(sceneField, out ShaderField? scene) || scene.Kind != FieldKind.Scene))
                {
                    throw Error("a ray is traced in something that is no field of the shader. The scene of TraceRayInline is a field of the shader with the type RaytracingAccelerationStructure.");
                }
            }
            return $"{Expression(call.Instance)}.{native}({Arguments(arguments)})";
        }

        /// <summary>
        /// A read of a texture. HLSL 4.0 and later has it as the program writes it:
        /// "Texture.Sample(Sampler, uv)". Before 4.0 a texture is its own sampler and is read
        /// by a function: "tex2D(Texture, uv)". The sampler of the program is then not
        /// written; the metadata says which sampler belongs to which texture.
        /// </summary>
        private string TextureRead(IRCall call, string native)
        {
            IReadOnlyList<IRExpression> arguments = call.Arguments;
            string texture = Expression(call.Instance!);
            if (_w._version.HasConstantBuffers) return $"{texture}.{native}({Arguments(arguments)})";

            if (native == "Load") throw Error($"a texture is read with Load. HLSL {_w._version.Name} reads a texture only through its sampler.");
            if (call.Instance is not IRFieldAccess { Field: var textureField } || !_w._fields.TryGetValue(textureField, out ShaderField? textureInfo)
                || arguments.Count == 0 || arguments[0] is not IRFieldAccess { Field: var samplerField } || !_w._fields.TryGetValue(samplerField, out ShaderField? samplerInfo))
            {
                throw Error($"a texture is read with something that is not a texture and a sampler of the shader. HLSL {_w._version.Name} has one sampler for each texture, so both must be fields of the shader.");
            }
            if (_w._samplerOf.TryGetValue(textureInfo, out ShaderField? known) && !ReferenceEquals(known, samplerInfo))
            {
                throw Error($"the texture '{textureInfo.Name}' is read with the sampler '{samplerInfo.Name}' and with '{known.Name}'. HLSL {_w._version.Name} has one sampler for each texture.");
            }
            _w._samplerOf[textureInfo] = samplerInfo;
            _function?.Fields.Add(samplerInfo);

            string kind = textureInfo.ValueType.NativeName switch { "Texture3D" => "tex3D", "TextureCube" => "texCUBE", _ => "tex2D" };
            bool flat = kind == "tex2D";
            string location = Bare(Expression(arguments[1]));
            switch (native)
            {
                case "Sample":
                    return $"{kind}({texture}, {location})";
                case "SampleLevel":
                case "SampleBias":
                    {
                        // The level, or the bias, is the fourth component of the place that is read.
                        string last = Bare(Expression(arguments[2]));
                        string place = flat ? $"float4({location}, 0.0, {last})" : $"float4({location}, {last})";
                        return $"{kind}{(native == "SampleLevel" ? "lod" : "bias")}({texture}, {place})";
                    }
                case "SampleGrad":
                    return $"{kind}grad({texture}, {location}, {Bare(Expression(arguments[2]))}, {Bare(Expression(arguments[3]))})";
                default:
                    throw Error($"a texture is read with {native}, which HLSL {_w._version.Name} has nothing for.");
            }
        }
    }
}
