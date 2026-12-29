using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

internal sealed partial class MetalShaderWriter
{
    // ---------------------------------------------------------------------------------------------
    // Functions
    // ---------------------------------------------------------------------------------------------

    /// <summary>The function of a method, which is written the first time a stage asks for it, after the functions it calls.</summary>
    private Function Require(IRMethod method)
    {
        if (!_functions.TryGetValue(method, out Function? function))
        {
            throw Error($"'{method.DeclaringType.FullName}.{method.Name}' is called, which is nothing a shader can call: a shader calls its own methods, those of the classes it derives from, static methods, and the methods of structs.");
        }
        if (_stage.Written.Contains(function)) return function;
        if (!_stage.Started.Add(function))
        {
            throw Error($"'{method.DeclaringType.Name}.{method.Name}' calls itself, directly or through what it calls. The Metal Shading Language has no recursion.");
        }
        var body = new Body(this, function, method);
        string text = body.WriteFunction();
        _stage.Written.Add(function);
        _stage.Items.Add(text);
        return function;
    }

    /// <summary>
    /// A function the emitter writes of its own, for what the Metal Shading Language has no
    /// operator or function for: written the first time a stage needs it, before the function
    /// that calls it.
    /// </summary>
    private string Helper(object key, string wanted, Func<string, string> write)
    {
        if (!_helperNames.TryGetValue(key, out string? name))
        {
            name = _names.TakeHelper(wanted);
            _helperNames.Add(key, name);
        }
        if (_stage.WrittenHelpers.Add(name)) _stage.Items.Add(write(name));
        return name;
    }

    /// <summary>
    /// The rest of a division of two signed integers as C# computes it: with the sign of what
    /// is divided. MSL has "%" for integers, and says of a negative one that the result is
    /// undefined, so it is written with the division, which cuts off as the one of C# does.
    /// The "%" of two unsigned integers is the one of C#, and the rest of a division of floats
    /// is "fmod".
    /// </summary>
    private string RemainderHelper(IRType type)
    {
        string name = TypeName(type);
        return Helper("remainder " + name, "remainder", function => $"static {name} {function}({name} x, {name} y)\n{{\n    return x - y * (x / y);\n}}\n");
    }

    /// <summary>
    /// A row of a matrix. A matrix of MSL is its columns ("m[1]" is the second column), so a
    /// row is put together of one number of each column, and written number by number.
    /// </summary>
    private string RowHelper(IRType matrix, bool writes)
    {
        if (!MetalLayout.TryValueType(matrix, out ShaderValueType value) || !value.IsMatrix) throw Error($"a row of '{matrix.Name}' is used, which is no matrix.");
        string type = TypeName(matrix);
        string row = "float" + value.Columns.ToString(CultureInfo.InvariantCulture);
        if (!writes)
        {
            return Helper("row " + type, "row", function =>
                $"static {row} {function}({type} m, int row)\n{{\n    return {row}({string.Join(", ", Enumerable.Range(0, value.Columns).Select(column => $"m[{column.ToString(CultureInfo.InvariantCulture)}][row]"))});\n}}\n");
        }
        return Helper("set row " + type, "set_row", function =>
        {
            var text = new StringBuilder();
            text.Append($"static {row} {function}(thread {type}& m, int row, {row} value)\n{{\n");
            for (int column = 0; column < value.Columns; column++)
            {
                string at = column.ToString(CultureInfo.InvariantCulture);
                text.Append($"    m[{at}][row] = value[{at}];\n");
            }
            return text.Append("    return value;\n}\n").ToString();
        });
    }

    /// <summary>
    /// A texel of textures that are one texture (texture2d_array), which MSL reads and writes
    /// at x and y and, apart from them, the number of the texture: a function takes the three
    /// as one place, so that the place is computed once.
    /// </summary>
    private string LayerHelper(ShaderField image, bool writes)
    {
        string type = ImageType(image);
        ShaderValueType texel = TexelOf(image);
        string four = (texel.Scalar switch { ShaderScalarType.Int => "int", ShaderScalarType.UInt => "uint", _ => "float" }) + "4";
        if (!writes)
        {
            return Helper("read layer " + type, "read_layer", function => $"static {four} {function}({type} image, uint3 place)\n{{\n    return image.read(place.xy, place.z);\n}}\n");
        }
        return Helper("write layer " + type, "write_layer", function => $"static void {function}({type} image, {four} value, uint3 place)\n{{\n    image.write(value, place.xy, place.z);\n}}\n");
    }

    /// <summary>The method a call on the shader runs: for a virtual call the override the shader class has.</summary>
    private IRMethod Resolve(IRMethod method, bool isVirtual)
    {
        if (!isVirtual || method.VirtualSlot < 0 || method.VirtualSlot >= _root.Type.VirtualTable.Count) return method;
        return _root.Type.VirtualTable[method.VirtualSlot];
    }

    /// <summary>The value the program gives a static field, or null.</summary>
    private static IRExpression? InitializerOf(IRField field)
    {
        if (field.ConstantInitializer != null) return field.ConstantInitializer;
        if (field.DeclaringType.StaticConstructor?.Body is not { } constructor) return null;
        foreach (IRStatement statement in constructor.Statements)
        {
            if (statement is IRExpressionStatement { Expression: IRAssignment { Target: IRFieldAccess { Field: var assigned }, Value: var value } } && ReferenceEquals(assigned, field)) return value;
        }
        return null;
    }

    /// <summary>
    /// The name of a static field. MSL has no variable outside a function, only constants
    /// whose value the compiler knows. So a static field that is never written and starts as
    /// numbers, or as vectors and matrices of numbers, is such a constant, written the first
    /// time a stage names it. Every other static field is a variable of the function of the
    /// stage, declared there with its value, and <paramref name="user"/>, the function that
    /// names it, takes it by reference.
    /// </summary>
    private string StaticName(IRField field, Function? user)
    {
        if (!_staticNames.TryGetValue(field, out string? name)) throw Error($"the static field '{field.DeclaringType.FullName}.{field.Name}' is not part of the program.");
        IRExpression? value = InitializerOf(field);
        if (field.IsReadOnly && (value == null || TryConstant(value, new List<MetalNumber>())))
        {
            if (_stage.WrittenStatics.Add(field))
            {
                // A static field of C# starts as zero.
                string text = Bare(value != null ? new Body(this, null, null).Expression(value) : Zero(field.Type));
                _stage.Items.Add($"constant {TypeName(field.Type)} {name} = {text};\n");
            }
            return name;
        }

        if (user == null)
        {
            throw Error($"the static field '{field.DeclaringType.Name}.{field.Name}' is read where the value another static field starts with is computed. Such a value is made of numbers and of static fields that are constants.");
        }
        user.Statics.Add(field);
        if (_stage.VariableStatics.Add(field))
        {
            string text = Bare(value != null ? new Body(this, null, null).Expression(value) : Zero(field.Type));
            _stage.StaticDeclarations.Add($"{TypeName(field.Type)} {name} = {text};");
        }
        return name;
    }

    /// <summary>True when a method of a struct changes the struct it is called on: the struct is then passed by reference.</summary>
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

    // ---------------------------------------------------------------------------------------------
    // The body of one function
    // ---------------------------------------------------------------------------------------------

    private sealed class Body
    {
        private readonly MetalShaderWriter _w;
        private readonly Function? _function;
        private readonly IRMethod? _method;
        private readonly StringBuilder _text = new();
        private readonly Dictionary<IRLocal, string> _locals = new();
        private readonly Dictionary<IRParameter, string> _parameters = new();
        private readonly HashSet<string> _used = new(StringComparer.Ordinal);
        private Dictionary<IRLocal, IRLocalScope> _scopes = new();

        /// <summary>
        /// The length of each local that is an array. An array of MSL has its length in its
        /// type ("float weights[3]"), so the local is declared with the length it is made with.
        /// </summary>
        private readonly Dictionary<IRLocal, int> _arrayLengths = new();

        /// <summary>The blocks a "break" names, and whether the block is written as a loop that runs once.</summary>
        private readonly Dictionary<IRJumpBlock, bool> _blocks = new();

        private int _indent;

        /// <summary>True in a method or a constructor of a struct: "this" is the variable "self".</summary>
        private readonly bool _hasSelf;

        private readonly bool _isConstructor;

        public Body(MetalShaderWriter writer, Function? function, IRMethod? method)
        {
            _w = writer;
            _function = function;
            _method = method;
            _hasSelf = method != null && !method.IsStatic && method.DeclaringType.Kind == IRTypeKind.Struct;
            _isConstructor = _hasSelf && method!.Kind == IRMethodKind.Constructor;
        }

        private MetalEmitException Error(string message)
        {
            return _method != null ? _w.Error($"in '{_method.DeclaringType.Name}.{_method.Name}': {message}") : _w.Error(message);
        }

        private string Local(string wanted)
        {
            string name = MetalNames.Unreserved(wanted);
            string stem = name;
            for (int i = 2; _used.Contains(name) || _w._names.IsTaken(name); i++) name = MetalNames.Join(stem, i.ToString(CultureInfo.InvariantCulture));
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
            var parameters = new List<string>();
            if (_hasSelf && !_isConstructor)
            {
                _used.Add("self");
                parameters.Add((_w.ChangesSelf(method) ? "thread " + _w.TypeName(method.DeclaringType) + "&" : _w.TypeName(method.DeclaringType)) + " self");
            }
            bool isMesh = ReferenceEquals(method, _w._meshMethod);
            bool isAmplification = ReferenceEquals(method, _w._amplificationMethod);
            bool hasMesh = false;
            foreach (IRParameter parameter in method.Parameters)
            {
                if (isMesh && _w.IsMeshArray(parameter))
                {
                    // The arrays a mesh function writes are the one object of the mesh, which a function takes by value.
                    _parameters.Add(parameter, MetalNames.MeshObject);
                    if (!hasMesh) parameters.Add($"{MetalNames.MeshType} {MetalNames.MeshObject}");
                    hasMesh = true;
                    continue;
                }
                string name = Local(parameter.Name);
                _parameters.Add(parameter, name);
                if ((isMesh || isAmplification) && _w.IsPayload(parameter))
                {
                    // What the amplification function hands the mesh function: a reference in the address space of it, which the mesh function only reads.
                    parameters.Add($"{(isMesh ? "const object_data" : "object_data")} {_w.TypeName(parameter.Type)}& {name}");
                    continue;
                }

                if (_w.ControlPointsOf(parameter) is > 0 and var points)
                {
                    // The control points of a patch: a reference to the array of them the function of the stage made.
                    parameters.Add($"thread {_w.TypeName(parameter.Type.ElementType!)} (&{name})[{points.ToString(CultureInfo.InvariantCulture)}]");
                    continue;
                }

                // "ref" and "out" are a reference to a variable of the function that calls.
                string type = _w.TypeName(parameter.Type);
                parameters.Add(parameter.RefKind is IRRefKind.Ref or IRRefKind.Out ? $"thread {type}& {name}" : $"{type} {name}");
            }

            // The object an amplification function says the number of groups of the mesh function to.
            if (isAmplification) parameters.Add($"mesh_grid_properties {MetalNames.GridObject}");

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
                if (local.Type.Kind == IRTypeKind.Array) Line($"{ArrayDeclarator(local)} = {{}};");
                else if (IsRayQuery(local.Type)) Line($"{_w.TypeName(local.Type)} {_locals[local]};");
                else Line($"{_w.TypeName(local.Type)} {_locals[local]} = {Bare(_w.Zero(local.Type))};");
            }

            IRBlock body = method.Body!;
            foreach (IRStatement statement in body.Statements) Statement(statement);
            if (_isConstructor && (body.Statements.Count == 0 || body.Statements[body.Statements.Count - 1] is not IRReturn)) Line("return self;");

            // What the function takes of the shader is known once its body is written: what it names, and what the functions it calls take.
            var signature = new StringBuilder();
            signature.Append("static ").Append(_isConstructor ? _w.TypeName(method.DeclaringType) : _w.TypeName(method.ReturnType));
            signature.Append(' ').Append(_function!.Name).Append('(');
            signature.Append(string.Join(", ", _w.Needs(_function, true).Select(need => need.Declaration).Concat(parameters)));
            signature.Append(')');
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
                    throw Error("'goto' is used. The Metal Shading Language has no jump.");
                default:
                    throw Error($"a statement of the kind {statement.GetType().Name} cannot be written in the Metal Shading Language.");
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
        // "float[] w = new float[3];" is "float w[3] = {};", and "float[] w = { a, b, c };" is
        // "float w[3] = {a, b, c};": an array of MSL is the array of C++, which is made where it
        // is declared and is no value that could be stored in another one. The analyzer lets an
        // array be made only where a local is declared, with a length that is a constant, and
        // lets nothing copy, pass or return it: an array of C# is a reference, and that is the
        // one place where the two are the same.
        // -----------------------------------------------------------------------------------------

        /// <summary>The length the array of a declaration is made with.</summary>
        private int MadeLength(IRLocalDeclaration declaration)
        {
            IRExpression? value = declaration.Initializer;
            while (value is IRSequence sequence) value = sequence.Value;
            if (value is IRNewArray creation && ConstantLength(creation) is int length) return length;
            throw Error($"the array '{declaration.Local.Name}' is not made where it is declared, with a length that is a constant. The Metal Shading Language has the length of an array in its type: write 'float[] {declaration.Local.Name} = new float[3];'.");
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

        private void DeclareArray(IRLocal local, IRExpression? initializer)
        {
            if (initializer is not IRNewArray creation) throw Error($"the array '{local.Name}' is not made where it is declared. Write 'new float[3]' there.");
            string name = _locals[local];
            bool declares = _scopes.ContainsKey(local);
            if (creation.Elements == null)
            {
                // The local was declared at the start of the function otherwise, and an array is not stored whole: its elements are set to zero.
                if (declares) Line($"{ArrayDeclarator(local)} = {{}};");
                else ZeroElements(name, local.Type.ElementType!, ArrayLength(local));
            }
            else if (declares)
            {
                Line($"{ArrayDeclarator(local)} = {{{Arguments(creation.Elements)}}};");
            }
            else
            {
                for (int i = 0; i < creation.Elements.Count; i++) Line($"{name}[{i.ToString(CultureInfo.InvariantCulture)}] = {Bare(Expression(creation.Elements[i]))};");
            }
        }

        /// <summary>Sets the elements of an array to zero, one by one: an array is not stored whole.</summary>
        private void ZeroElements(string array, IRType elementType, int length)
        {
            string zero = Bare(_w.Zero(elementType));
            for (int i = 0; i < length; i++) Line($"{array}[{i.ToString(CultureInfo.InvariantCulture)}] = {zero};");
        }

        /// <summary>The length of an array, which is a constant in MSL: of a local the length it is made with, of a field its [ArrayLength].</summary>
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
                IRParameterReference parameter when _w.MeshLength(parameter.Parameter) > 0 => _w.MeshLength(parameter.Parameter),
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

                // A section is a block of its own, so that no label of the switch stands behind a local of another section.
                Line("{");
                _indent++;
                foreach (IRStatement each in section.Body) Statement(each);
                _indent--;
                Line("}");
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
            if (block.IsLoop) throw Error("'goto case' and 'goto default' are used. The Metal Shading Language has no jump.");
            if (EndsEveryBranch(block.Statements, block))
            {
                _blocks[block] = false;
                foreach (IRStatement each in block.Statements) Statement(each);
                return;
            }

            if (ContinuesOutside(block.Statements))
            {
                throw Error("a 'continue' stands in a switch over something that is no integer, which leaves a section before its end. The Metal Shading Language has a switch over integers only, and the loop that stands for this one would take the 'continue'. Write the switch as if and else, or end each section with its break only.");
            }
            _blocks[block] = true;
            Line("do");
            Line("{");
            _indent++;
            foreach (IRStatement each in block.Statements) Statement(each);
            _indent--;
            Line("}");
            Line("while (false);");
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
                case IRCall { Method: { IsExtern: true, NativeName: DiscardFunction } }:
                    Discards();
                    Line(DiscardFunction + "();");
                    break;
                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) ExpressionStatement(effect);
                    if (sequence.Value is not (IRLocalReference or IRParameterReference or IRLiteral or IRDefault)) ExpressionStatement(sequence.Value);
                    break;
                case IRAssignment { Value: IRNewArray { Elements: null } made } assignment when ConstantLength(made) is int count:
                    // "kernel.Weights = new float[3];": the array of a struct is there already, and an array is not stored whole, so its elements are set to zero.
                    ZeroElements(Expression(assignment.Target), made.Type.ElementType!, count);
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

        /// <summary>The function of MSL that discards a pixel: a statement of a pixel function, and of what one calls.</summary>
        private const string DiscardFunction = "discard_fragment";

        /// <summary>Only a pixel function discards: MSL has "discard_fragment" in no other stage.</summary>
        private void Discards()
        {
            if (_w._stage.Stage != ShaderStage.Pixel)
            {
                throw Error($"a pixel is discarded (Discard, Clip) in what the {StageWords(_w._stage.Stage)} function calls. Only a pixel function can discard.");
            }
        }

        /// <summary>An expression as MSL. Everything that is an operation is in parentheses.</summary>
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
                case IRParameterReference parameter when ReferenceEquals(_method, _w._meshMethod) && _w.IsMeshArray(parameter.Parameter):
                    throw Error($"'{parameter.Parameter.Name}' is used as a value. What a mesh function writes is only written, one whole element at a time ('{parameter.Parameter.Name}[i] = value;').");
                case IRParameterReference parameter:
                    return _parameters.TryGetValue(parameter.Parameter, out string? parameterName) ? parameterName : throw Error($"the parameter '{parameter.Parameter.Name}' is not one of the function.");
                case IRThis:
                    if (_hasSelf) return "self";
                    throw Error("'this' is used as a value. A shader is not an object in the Metal Shading Language: its fields and methods can be named, the shader itself cannot be passed or stored.");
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
                    return Binary(binary.Operator, binary.Left.Type, Expression(binary.Left), Expression(binary.Right));
                case IRAssignment { Target: IRArrayElement { Array: IRParameterReference { Parameter: var written } } element } assignment when ReferenceEquals(_method, _w._meshMethod) && _w.IsMeshArray(written):
                    {
                        // A vertex or a primitive of a mesh function: the function of the stage that hands it to the object of the mesh.
                        string index = Bare(Expression(element.Index));
                        if (element.Index.Type.Primitive != IRPrimitive.Int32) index = $"int({index})";
                        return $"{_w.MeshSetter(written)}({MetalNames.MeshObject}, {index}, {Bare(Expression(assignment.Value))})";
                    }
                case IRAssignment assignment:
                    return $"({Expression(assignment.Target)} = {Bare(Expression(assignment.Value))})";
                case IRCompoundAssignment compound:
                    {
                        string target = Expression(compound.Target);
                        if (IsWrittenOut(compound.Operator, compound.Target.Type))
                        {
                            return $"({target} = {Bare(Binary(compound.Operator, compound.Target.Type, target, Expression(compound.Value)))})";
                        }
                        return $"({target} {BinarySymbol(compound.Operator)}= {Bare(Expression(compound.Value))})";
                    }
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
                    throw Error("an array is made where no local is declared. The Metal Shading Language has no array that is made when the shader runs: an array is a local made where it is declared ('float[] w = new float[3];'), or a field with [ArrayLength(n)].");
                case IRIsInstance:
                case IRAsInstance:
                    throw Error("'is' or 'as' is used. A shader has no objects whose type could be asked.");
                case IRDelegateCreation:
                    throw Error("a delegate is made. A shader has no value that is a function.");
                default:
                    throw Error($"an expression of the kind {expression.GetType().Name} cannot be written in the Metal Shading Language.");
            }
        }

        /// <summary>
        /// A number in the type the program has it in, which its text shows: "1.0f" is a
        /// float, "1" an int, "1u" a uint, "1L" a long and "1UL" a ulong. So no function of MSL
        /// is chosen by another type than the one C# computes with.
        /// </summary>
        private string Literal(IRLiteral literal)
        {
            if (literal.Type.Kind == IRTypeKind.Enum && literal.Value != null && literal.Value is not bool) return _w.EnumMember(literal.Type, literal.Value);
            switch (literal.Value)
            {
                case null:
                    throw Error("'null' is used. A shader has no references.");
                case bool flag:
                    return flag ? "true" : "false";
                case string:
                    throw Error("a string is used. A shader has no strings.");
                case char:
                    throw Error("a char is used. A shader has no characters.");
                default:
                    break;
            }

            switch (literal.Type.Primitive)
            {
                case IRPrimitive.Single:
                    {
                        float value = Convert.ToSingle(literal.Value, CultureInfo.InvariantCulture);
                        return Real(value, value.ToString("R", CultureInfo.InvariantCulture));
                    }
                case IRPrimitive.Double:
                    _w.TypeName(literal.Type);
                    break;
                case IRPrimitive.UInt32:
                    return Convert.ToUInt32(literal.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "u";
                case IRPrimitive.Int64:
                    _w.TypeName(literal.Type);
                    return LongInteger(Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture), false);
                case IRPrimitive.UInt64:
                    _w.TypeName(literal.Type);
                    return LongInteger(unchecked((long)Convert.ToUInt64(literal.Value, CultureInfo.InvariantCulture)), true);
            }
            return Integer(Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture), false);
        }

        /// <summary>
        /// A real number. One that is no number, or has no end, is made of its bits: the words
        /// MSL has for them (NAN, INFINITY) are not in its first version on a Mac.
        /// </summary>
        private static string Real(double value, string text)
        {
            string? bits = double.IsNaN(value) ? "2143289344u" : double.IsPositiveInfinity(value) ? "2139095040u" : double.IsNegativeInfinity(value) ? "4286578688u" : null;
            if (bits != null) return $"as_type<float>({bits})";
            if (text.IndexOf('.') < 0 && text.IndexOf('E') < 0 && text.IndexOf('e') < 0) text += ".0";
            text += "f";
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

        private static bool IsReal(IRType type) => type.Kind == IRTypeKind.Primitive && type.Primitive is IRPrimitive.Single or IRPrimitive.Double;

        private static bool IsBool(IRType type) => type.Kind == IRTypeKind.Primitive && type.Primitive == IRPrimitive.Boolean;

        private static bool IsSignedInteger(IRType type) => type.Kind == IRTypeKind.Primitive && type.Primitive is IRPrimitive.Int32 or IRPrimitive.Int64;

        /// <summary>
        /// True for an operation MSL has no operator for, or one that computes something else:
        /// the rest of a division of floats and of signed integers, and "&amp;", "|" and "^" of
        /// two bools, which are an integer in MSL.
        /// </summary>
        private static bool IsWrittenOut(IRBinaryOperator op, IRType type)
        {
            if (op == IRBinaryOperator.Remainder) return IsReal(type) || IsSignedInteger(type);
            return op is IRBinaryOperator.BitwiseAnd or IRBinaryOperator.BitwiseOr or IRBinaryOperator.ExclusiveOr && IsBool(type);
        }

        /// <summary>An operation of two values of the type <paramref name="type"/>, which are written already.</summary>
        private string Binary(IRBinaryOperator op, IRType type, string left, string right)
        {
            if (!IsWrittenOut(op, type)) return $"({left} {BinarySymbol(op)} {right})";
            if (op == IRBinaryOperator.Remainder)
            {
                // "fmod" is the rest of a division that is cut off, which is the "%" of C#.
                return IsReal(type) ? $"fmod({Bare(left)}, {Bare(right)})" : $"{_w.RemainderHelper(type)}({Bare(left)}, {Bare(right)})";
            }

            // "a & b" of two bools computes both, where "a && b" may leave b out. In MSL it is an integer, which is made a bool again.
            return $"bool({left} {BinarySymbol(op)} {right})";
        }

        /// <summary>
        /// A conversion between numbers. Every conversion is written, also where C# converts
        /// without a cast and MSL would too: "float(i)". A function of MSL that is there for
        /// several types ("max") is chosen by the types of its arguments, and with a number left
        /// as it was the call would be another one than C# made, or none MSL can choose.
        /// </summary>
        private string Cast(IRCast cast)
        {
            if (cast.Kind != IRCastKind.Numeric)
            {
                if (cast.Kind == IRCastKind.Upcast) return Expression(cast.Operand);
                throw Error("a cast to a class is used. A shader has no objects.");
            }
            string operand = Expression(cast.Operand);
            string type = _w.TypeName(cast.Type);
            if (cast.Operand.Type.Kind is IRTypeKind.Primitive or IRTypeKind.Enum && _w.TypeName(cast.Operand.Type) == type) return operand;
            return $"{type}({Bare(operand)})";
        }

        private string Field(IRFieldAccess access)
        {
            IRField field = access.Field;
            if (field.IsStatic || access.Instance == null) return _w.StaticName(field, _function);

            if (field.DeclaringType.Kind == IRTypeKind.Class)
            {
                if (!IsThis(access.Instance) || !_w._fields.TryGetValue(field, out ShaderField? shaderField))
                {
                    throw Error($"the field '{field.Name}' of an object is read. A shader has no objects: only the fields of the shader itself are there.");
                }
                if (_function == null)
                {
                    throw Error($"the field '{field.Name}' of the shader is read where the value a static field starts with is computed. A program gives the shader its fields when it draws; such a value is made of numbers.");
                }

                // What the function names of the shader it takes as an argument: a constant is in the struct of the loose constants.
                _function.Fields.Add(shaderField);
                return shaderField.Kind == FieldKind.Constant ? MetalNames.GlobalsParameter + "." + shaderField.Name : shaderField.Name;
            }

            // A cell of a matrix is found by its column and its row ("[1][0]"), every other field by its name.
            string name = FieldName(field);
            return name.StartsWith('[') ? Expression(access.Instance) + name : $"{Expression(access.Instance)}.{name}";
        }

        /// <summary>
        /// The arguments of a call of a function of the program: what the function takes of
        /// the shader, which the function that calls then takes too, the struct a method is
        /// called on, and the arguments of the program.
        /// </summary>
        private string CallOf(Function function, string receiver, IReadOnlyList<IRExpression> arguments)
        {
            if (_function != null)
            {
                _function.Fields.UnionWith(function.Fields);
                _function.Statics.UnionWith(function.Statics);
            }
            else if (function.Fields.Count > 0 || function.Statics.Count > 0)
            {
                throw Error($"'{function.Method.Name}' is called where the value a static field starts with is computed, and it reads fields of the shader or static fields that are variables. Such a value is made of numbers.");
            }
            var passed = _w.Needs(function, true).Select(need => need.Name).ToList();
            if (receiver.Length > 0) passed.Add(receiver);
            passed.AddRange(arguments.Select(each => Bare(Expression(each))));
            return $"{function.Name}({string.Join(", ", passed)})";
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
            return CallOf(_w.Require(creation.Constructor), "", creation.Arguments);
        }

        /// <summary>A constructor of the core library: the constructor of MSL ("float4(a, b)"), or what its [Msl] or [Native] attribute writes.</summary>
        private string Construct(IRMethod constructor, IReadOnlyList<IRExpression> arguments)
        {
            string native = NativeOf(constructor) ?? throw Error($"the constructor of '{constructor.DeclaringType.Name}' has no name in the Metal Shading Language.");
            return IsTemplate(native) ? Template(constructor, native, arguments, null) : $"{native}({Arguments(arguments)})";
        }

        private string Call(IRCall call)
        {
            IRMethod method = call.Method;
            if (method.Kind == IRMethodKind.DelegateInvoke) throw Error("a delegate is called. A shader has no value that is a function.");
            if (method.IsExtern && method.Name == "get_Length" && method.DeclaringType.FullName == "System.Array") return LengthOfArray(call.Instance);
            if (method.IsExtern) return Native(call);

            if (method.Kind == IRMethodKind.Constructor)
            {
                // "this(...)" of a constructor of a struct.
                if (_isConstructor && call.Instance is IRThis && ReferenceEquals(method.DeclaringType, _method!.DeclaringType))
                {
                    return $"(self = {CallOf(_w.Require(method), "", call.Arguments)})";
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

            return CallOf(_w.Require(target), receiver, call.Arguments);
        }

        /// <summary>
        /// A call of something the core library declares extern: what MSL has for it, as its
        /// [Msl] or [Native] attribute says (CS2X.MslAttribute lists the forms).
        /// </summary>
        private string Native(IRCall call)
        {
            IRMethod method = call.Method;
            string native = NativeOf(method) ?? throw Error($"'{method.DeclaringType.Name}.{method.Name}' is extern and has no name in the Metal Shading Language.");
            IReadOnlyList<IRExpression> arguments = call.Arguments;

            if (method.Kind == IRMethodKind.Constructor) return Construct(method, arguments);

            if (method.IsStatic)
            {
                if (native == DiscardFunction) throw Error("Discard() is used as a value. It is a statement.");
                if (native.StartsWith(MetalNames.GridObject + ".", StringComparison.Ordinal) && !ReferenceEquals(_method, _w._amplificationMethod))
                {
                    throw Error("DispatchMesh is called. It is called in the amplification function of a shader itself (a method marked [Amplification]), which it ends, and in no function that one calls.");
                }
                if (native.StartsWith(MetalNames.MeshObject + ".", StringComparison.Ordinal) && !ReferenceEquals(_method, _w._meshMethod))
                {
                    throw Error("SetMeshOutputCounts is called. It is called in the mesh function of a shader itself (a method marked [Mesh]), and in no function that one calls.");
                }
                if (IsTemplate(native)) return Template(method, native, arguments, null);
                if (method.Name.StartsWith("op_", StringComparison.Ordinal) && !IsName(native))
                {
                    if (arguments.Count == 1) return $"({native}{Expression(arguments[0])})";
                    if (arguments.Count == 2) return $"({Expression(arguments[0])} {native} {Expression(arguments[1])})";
                }

                // A function, and a conversion, which is the constructor of its type: "int3(v)".
                return $"{native}({Arguments(arguments)})";
            }

            if (call.Instance == null) throw Error($"'{method.Name}' is called on nothing.");
            if (method.IsAccessor)
            {
                string receiver = Expression(call.Instance);
                bool writes = method.Name.StartsWith("set_", StringComparison.Ordinal);
                if (native == "[]" && call.Instance is IRFieldAccess { Field: var imageField } && _w._fields.TryGetValue(imageField, out ShaderField? image) && image.Kind == FieldKind.Image)
                {
                    return Texel(image, receiver, arguments, writes);
                }
                if (native == "[]")
                {
                    string element = $"{receiver}[{Bare(Expression(arguments[0]))}]";
                    return writes ? $"({element} = {Bare(Expression(arguments[1]))})" : element;
                }
                if (native == RowAccessor)
                {
                    // A row of a matrix, which MSL has no operator for.
                    string row = _w.RowHelper(method.DeclaringType, writes);
                    return writes ? $"{row}({receiver}, {Bare(Expression(arguments[0]))}, {Bare(Expression(arguments[1]))})" : $"{row}({Bare(receiver)}, {Bare(Expression(arguments[0]))})";
                }
                string member = native.StartsWith('[') ? receiver + native : $"{receiver}.{native}";
                return writes ? $"({member} = {Bare(Expression(arguments[0]))})" : member;
            }

            if (IsTexture(method.DeclaringType)) return Template(method, native, arguments, call);
            if (IsRayQuery(method.DeclaringType))
            {
                if (call.Instance is not IRLocalReference) throw Error($"'{method.Name}' is called on something that is no local. A ray query (RayQuery) is a local of the function that traces the ray.");
                if (method.Name == "TraceRayInline" && (arguments[0] is not IRFieldAccess { Field: var sceneField } || !_w._fields.TryGetValue(sceneField, out ShaderField? scene) || scene.Kind != FieldKind.Scene))
                {
                    throw Error("a ray is traced in something that is no field of the shader. The scene of TraceRayInline is a field of the shader with the type RaytracingAccelerationStructure.");
                }

                // "$t" is the query, which a function of the shader takes by reference.
                return Template(method, native, arguments, call);
            }
            throw Error($"'{method.DeclaringType.Name}.{method.Name}' is called, a method of a type of the core library that has no [Msl] or [Native] text for the Metal Shading Language.");
        }

        /// <summary>
        /// A texel of a texture that is written: read with "read" and written with "write", both
        /// at a place of unsigned integers and both with four numbers. A texture of one number
        /// is the first of the four.
        /// </summary>
        private string Texel(ShaderField image, string receiver, IReadOnlyList<IRExpression> arguments, bool writes)
        {
            ShaderValueType texel = TexelOf(image);
            MetalLayout.TryValueType(arguments[0].Type, out ShaderValueType place);
            string location = Bare(Expression(arguments[0]));
            if (place.Scalar != ShaderScalarType.UInt) location = $"uint{place.Columns.ToString(CultureInfo.InvariantCulture)}({location})";
            bool layers = image.ValueType.NativeName == "texture2d_array";
            if (!writes)
            {
                if (!_w.IsReadBack(image))
                {
                    throw Error(texel.IsScalar
                        ? $"a texel of the texture '{image.Name}' is read, and the shader writes that texture. {_w._version.DisplayName} has no texture that is read and written: MSL 1.2 is the first that has."
                        : $"a texel of the texture '{image.Name}' is read, and the shader writes that texture. Metal reads a texture that is written on every device only where a texel is one number of 32 bits (RWTexture2D<float>, <int>, <uint>). Read the texels from a Texture2D of the same texture, or write to another one.");
                }
                string read = layers ? $"{_w.LayerHelper(image, writes: false)}({receiver}, {location})" : $"{receiver}.read({location})";
                return texel.IsScalar ? read + ".x" : read;
            }

            string value = Bare(Expression(arguments[1]));
            if (texel.IsScalar)
            {
                value = texel.Scalar switch
                {
                    ShaderScalarType.Int => $"int4({value}, 0, 0, 1)",
                    ShaderScalarType.UInt => $"uint4({value}, 0u, 0u, 1u)",
                    _ => $"float4({value}, 0.0f, 0.0f, 1.0f)"
                };
            }
            return layers ? $"{_w.LayerHelper(image, writes: true)}({receiver}, {value}, {location})" : $"{receiver}.write({value}, {location})";
        }

        /// <summary>The [Native] text of the indexer of a matrix, which is a row of it.</summary>
        private const string RowAccessor = "row";

        /// <summary>True for a [Native] text that is an expression of the arguments ("clamp($1, 0.0f, 1.0f)") or statements of them ("$2 = sin($1); $3 = cos($1);").</summary>
        private static bool IsTemplate(string native) => native.IndexOf('$') >= 0;

        /// <summary>True for a [Native] text that is a name: of a function or of a type.</summary>
        private static bool IsName(string native)
        {
            foreach (char c in native)
            {
                if (!(char.IsLetterOrDigit(c) || c == '_')) return false;
            }
            return native.Length > 0;
        }

        /// <summary>
        /// What a [Native] text with places for the arguments is at a call. A text that names
        /// each argument once is written where the call stands, with the arguments in its
        /// places. One that names an argument more than once, and one that is statements (it
        /// ends with ";"), is a function the emitter writes for the shader
        /// (<see cref="Helper"/>), so that an argument is computed once, and "out" arguments
        /// are what they are in C#. A texture and a sampler are values in MSL, so such a
        /// function takes them like every other argument.
        /// </summary>
        private string Template(IRMethod method, string native, IReadOnlyList<IRExpression> arguments, IRCall? textureRead)
        {
            bool statements = native.EndsWith(';');
            if (native.Contains(DiscardFunction, StringComparison.Ordinal)) Discards();

            var uses = new int[arguments.Count + 1];
            bool repeats = false;
            Substitute(native, (index, bare) =>
            {
                if (index < 1 || index > arguments.Count) throw Error($"the [Msl] or [Native] text of '{method.DeclaringType.Name}.{method.Name}' names the argument ${index}, and the method has {arguments.Count}.");
                if (++uses[index] > 1) repeats = true;
                return "";
            }, _ => "");
            if (textureRead == null && native.Contains("$t", StringComparison.Ordinal))
            {
                throw Error($"the [Msl] or [Native] text of '{method.DeclaringType.Name}.{method.Name}' names a texture, and the method is none of a texture.");
            }

            if (!statements && !repeats)
            {
                return Substitute(native,
                    (index, bare) => bare ? Bare(Expression(arguments[index - 1])) : Expression(arguments[index - 1]),
                    _ => Expression(textureRead!.Instance!));
            }

            string function = _w.Helper(method, method.Kind == IRMethodKind.Constructor ? "new_" + method.DeclaringType.Name : method.Name, name =>
            {
                var names = new List<string>();
                var parameters = new List<string>();
                string textureName = "";
                if (textureRead != null)
                {
                    textureName = "t";
                    while (_w._names.IsTaken(textureName)) textureName += "x";
                    parameters.Add((IsRayQuery(method.DeclaringType) ? "thread " + _w.TypeName(method.DeclaringType) + "&" : _w.TypeName(method.DeclaringType)) + " " + textureName);
                }
                for (int i = 0; i < method.Parameters.Count; i++)
                {
                    IRParameter parameter = method.Parameters[i];
                    string parameterName = "x" + (i + 1).ToString(CultureInfo.InvariantCulture);
                    while (_w._names.IsTaken(parameterName)) parameterName += "x";
                    names.Add(parameterName);
                    string type = _w.TypeName(parameter.Type);
                    parameters.Add(parameter.RefKind is IRRefKind.Ref or IRRefKind.Out ? $"thread {type}& {parameterName}" : $"{type} {parameterName}");
                }
                var signature = new StringBuilder();
                signature.Append("static ").Append(_w.TypeName(method.Kind == IRMethodKind.Constructor ? method.DeclaringType : method.ReturnType)).Append(' ').Append(name).Append('(');
                signature.Append(string.Join(", ", parameters)).Append(")\n{\n    ");
                string text = Substitute(native, (index, bare) => names[index - 1], _ => textureName);
                // One statement on a line, as everywhere in what is written.
                if (statements) signature.Append(text.Replace("; ", ";\n    ", StringComparison.Ordinal));
                else signature.Append("return ").Append(Bare(text)).Append(';');
                return signature.Append("\n}\n").ToString();
            });

            var passed = new List<string>();
            if (textureRead != null) passed.Add(Bare(Expression(textureRead.Instance!)));
            for (int i = 0; i < arguments.Count; i++) passed.Add(Bare(Expression(arguments[i])));
            return $"{function}({string.Join(", ", passed)})";
        }

        /// <summary>
        /// A [Native] text with its places filled in: "$1", "$2" and so on are the arguments,
        /// and "$t" is the texture a method of a texture is called on. An argument that is all
        /// there is between two commas or parentheses is given without parentheses of its own.
        /// </summary>
        private static string Substitute(string native, Func<int, bool, string> argument, Func<char, string> texture)
        {
            var text = new StringBuilder(native.Length + 32);
            for (int i = 0; i < native.Length; i++)
            {
                char c = native[i];
                if (c != '$' || i + 1 >= native.Length)
                {
                    text.Append(c);
                    continue;
                }
                char next = native[i + 1];
                if (next == 't')
                {
                    text.Append(texture(next));
                    i++;
                    continue;
                }
                int end = i + 1;
                while (end < native.Length && char.IsDigit(native[end])) end++;
                if (end == i + 1)
                {
                    text.Append(c);
                    continue;
                }
                int before = i - 1;
                while (before >= 0 && native[before] == ' ') before--;
                int after = end;
                while (after < native.Length && native[after] == ' ') after++;
                bool bare = before >= 0 && native[before] is '(' or ',' && after < native.Length && native[after] is ')' or ',';
                text.Append(argument(int.Parse(native.AsSpan(i + 1, end - i - 1), NumberStyles.None, CultureInfo.InvariantCulture), bare));
                i = end - 1;
            }
            return text.ToString();
        }

    }
}
