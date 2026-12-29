using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

internal sealed partial class GlslShaderWriter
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
            throw Error($"'{method.DeclaringType.Name}.{method.Name}' calls itself, directly or through what it calls. GLSL has no recursion.");
        }
        var body = new Body(this, function, method);
        string text = body.WriteFunction();
        _stage.Written.Add(function);
        _stage.Items.Add(text);
        return function;
    }

    /// <summary>
    /// A function the emitter writes of its own, for what GLSL has no operator or function
    /// for: written the first time a stage needs it, before the function that calls it.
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
    /// The rest of a division as C# computes it: with the sign of what is divided. GLSL has no
    /// operator for it. Its "%" is for integers only, says nothing of a negative one, and has
    /// the sign of the divisor where it is compiled for Vulkan; "mod" of floats rounds down
    /// where C# cuts off. Only the "%" of two unsigned integers is the one of C#.
    /// </summary>
    private string RemainderHelper(IRType type)
    {
        string name = TypeName(type);
        if (name != "int" && !_version.HasIntegersWithBits)
        {
            // Before GLSL 1.30 and GLSL ES 3.00 there is no trunc: what is cut off is what is rounded down of the size, with the sign.
            return Helper("remainder " + name, "remainder", function => $"{name} {function}({name} x, {name} y)\n{{\n    {name} q = x / y;\n    return x - y * (sign(q) * floor(abs(q)));\n}}\n");
        }
        string quotient = name == "int" ? "(x / y)" : "trunc(x / y)";
        return Helper("remainder " + name, "remainder", function => $"{name} {function}({name} x, {name} y)\n{{\n    return x - y * {quotient};\n}}\n");
    }

    /// <summary>The method a call on the shader runs: for a virtual call the override the shader class has.</summary>
    private IRMethod Resolve(IRMethod method, bool isVirtual)
    {
        if (!isVirtual || method.VirtualSlot < 0 || method.VirtualSlot >= _root.Type.VirtualTable.Count) return method;
        return _root.Type.VirtualTable[method.VirtualSlot];
    }

    /// <summary>The name of a static field, which is written the first time a stage names it, after what its value names.</summary>
    private string StaticName(IRField field)
    {
        if (!_staticNames.TryGetValue(field, out string? name)) throw Error($"the static field '{field.DeclaringType.FullName}.{field.Name}' is not part of the program.");
        if (!_stage.WrittenStatics.Add(field)) return name;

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

        // A global variable of GLSL. Its value is a constant expression, which is what the analyzer lets a static field start with.
        var text = new StringBuilder();
        if (field.IsReadOnly) text.Append("const ");
        text.Append(TypeName(field.Type)).Append(' ').Append(name);
        // A static field of C# starts as zero. GLSL promises that of no variable, so it is written.
        text.Append(" = ").Append(Bare(value != null ? new Body(this, null, null).Expression(value) : Zero(field.Type)));
        text.Append(";\n");
        _stage.Items.Add(text.ToString());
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

    // ---------------------------------------------------------------------------------------------
    // The body of one function
    // ---------------------------------------------------------------------------------------------

    private sealed class Body
    {
        private readonly GlslShaderWriter _w;
        private readonly Function? _function;
        private readonly IRMethod? _method;
        private readonly StringBuilder _text = new();
        private readonly Dictionary<IRLocal, string> _locals = new();
        private readonly Dictionary<IRParameter, string> _parameters = new();
        private readonly HashSet<string> _used = new(StringComparer.Ordinal);
        private Dictionary<IRLocal, IRLocalScope> _scopes = new();

        /// <summary>
        /// The length of each local that is an array. An array of GLSL is a value with its length
        /// in its type ("float weights[3]"), so the local is declared with the length it is made with.
        /// </summary>
        private readonly Dictionary<IRLocal, int> _arrayLengths = new();

        /// <summary>The blocks a "break" names, and whether the block is written as a loop that runs once.</summary>
        private readonly Dictionary<IRJumpBlock, bool> _blocks = new();

        private int _indent;

        /// <summary>
        /// The counters of the "for" loops the statement that is written stands in, of GLSL ES
        /// 1.00 alone and only of a loop every OpenGL ES 2.0 runs (<see cref="NotCounted"/>):
        /// what an index may be made of there besides constants.
        /// </summary>
        private readonly List<IRLocal> _counters = new();

        /// <summary>Where the source has the statement that is written, for what is refused without ending the shader.</summary>
        private IRSourceLocation? _location;

        /// <summary>True in a method or a constructor of a struct: "this" is the variable "self".</summary>
        private readonly bool _hasSelf;

        private readonly bool _isConstructor;

        public Body(GlslShaderWriter writer, Function? function, IRMethod? method)
        {
            _w = writer;
            _function = function;
            _method = method;
            _hasSelf = method != null && !method.IsStatic && method.DeclaringType.Kind == IRTypeKind.Struct;
            _isConstructor = _hasSelf && method!.Kind == IRMethodKind.Constructor;
        }

        private GlslEmitException Error(string message)
        {
            return _method != null ? _w.Error($"in '{_method.DeclaringType.Name}.{_method.Name}': {message}") : _w.Error(message);
        }

        private string Local(string wanted)
        {
            string name = GlslNames.Unreserved(wanted);
            string stem = name;
            for (int i = 2; _used.Contains(name) || _w._names.IsTaken(name); i++) name = GlslNames.Join(stem, i.ToString(CultureInfo.InvariantCulture));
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
            var signature = new StringBuilder();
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
                if ((ReferenceEquals(method, _w._meshMethod) || ReferenceEquals(method, _w._amplificationMethod)) && _w.IsOfMeshStage(parameter))
                {
                    // What a mesh function writes and what an amplification function hands on are variables of the stage, and no parameters.
                    _parameters.Add(parameter, _w.MeshStageName(parameter));
                    continue;
                }
                string name = Local(parameter.Name);
                _parameters.Add(parameter, name);
                if (ReferenceEquals(method, _w._geometryMethod))
                {
                    // GLSL has no value for the stream of a geometry function: a geometry shader has one, which EmitVertex() writes to.
                    if (_w.IsGeometryStream(parameter)) continue;
                    if (!first) signature.Append(", ");
                    first = false;

                    // The vertices of the primitive: "Moved input_[3]".
                    if (parameter.Type.Kind == IRTypeKind.Array) signature.Append(_w.TypeName(parameter.Type.ElementType!)).Append(' ').Append(name).Append('[').Append(_w._geometryVertexCount.ToString(CultureInfo.InvariantCulture)).Append(']');
                    else signature.Append(_w.TypeName(parameter.Type)).Append(' ').Append(name);
                    continue;
                }
                if (!first) signature.Append(", ");
                first = false;
                if (_w.ControlPointsOf(parameter) is > 0 and var points)
                {
                    // The control points of a patch: "Control patch_[3]".
                    signature.Append(_w.TypeName(parameter.Type.ElementType!)).Append(' ').Append(name).Append('[').Append(points.ToString(CultureInfo.InvariantCulture)).Append(']');
                    continue;
                }
                if (parameter.RefKind == IRRefKind.Ref) signature.Append("inout ");
                else if (parameter.RefKind == IRRefKind.Out) signature.Append("out ");
                signature.Append(_w.TypeName(parameter.Type)).Append(' ').Append(name);
            }
            signature.Append(')');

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
                if (local.Type.Kind == IRTypeKind.Array)
                {
                    ZeroArrayLocal(local, true);
                }
                else if (IsRayQuery(local.Type))
                {
                    _function!.TracesRays = true;
                    Line($"{_w.TypeName(local.Type)} {_locals[local]};");
                }
                else if (InPlace(local.Type))
                {
                    Line($"{_w.TypeName(local.Type)} {_locals[local]};");
                    ZeroInPlace(_locals[local], local.Type);
                }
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
            IRSourceLocation? outer = _location;
            _location = statement.Location ?? outer;
            try
            {
                Write(statement);
            }
            finally
            {
                _location = outer;
            }
        }

        private void Write(IRStatement statement)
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
                    if (_w.LeavesOut(GlslExtensions.WhileLoop)) _w.Refuse(Error(NoWhile("while")), loop.Location ?? _location);
                    Line($"while ({Bare(Expression(loop.Condition))})");
                    Block(loop.Body);
                    break;
                case IRDoWhile loop:
                    if (_w.LeavesOut(GlslExtensions.WhileLoop)) _w.Refuse(Error(NoWhile("do")), loop.Location ?? _location);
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
                    throw Error("'goto' is used. GLSL has no jump.");
                default:
                    throw Error($"a statement of the kind {statement.GetType().Name} cannot be written as GLSL.");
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
                _function!.TracesRays = true;
                if (_scopes.ContainsKey(declaration.Local)) Line($"{_w.TypeName(declaration.Local.Type)} {name};");
            }
            else if (InPlace(declaration.Local.Type))
            {
                // A struct with an array in it, where an array is no value: it is declared, and set to zero field by field.
                if (_scopes.ContainsKey(declaration.Local)) Line($"{_w.TypeName(declaration.Local.Type)} {name};");
                if (initializer is IRDefault or IRNewObject { Constructor: null }) ZeroInPlace(name, declaration.Local.Type);
                else if (initializer != null) throw CopiesArray(declaration.Local.Type);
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
        // "float[] w = new float[3];" is "float w[3] = float[3](0.0, 0.0, 0.0);", and
        // "float[] w = { a, b, c };" is "float w[3] = float[3](a, b, c);": an array of GLSL is
        // made by a constructor that has its length. The analyzer lets an array be made only
        // where a local is declared, with a length that is a constant, and lets nothing copy,
        // pass or return it: an array of C# is a reference and one of GLSL a value, and that is
        // the one place where the two are the same.
        // -----------------------------------------------------------------------------------------

        /// <summary>The length the array of a declaration is made with.</summary>
        private int MadeLength(IRLocalDeclaration declaration)
        {
            IRExpression? value = declaration.Initializer;
            while (value is IRSequence sequence) value = sequence.Value;
            if (value is IRNewArray creation && ConstantLength(creation) is int length) return length;
            throw Error($"the array '{declaration.Local.Name}' is not made where it is declared, with a length that is a constant. GLSL has the length of an array in its type: write 'float[] {declaration.Local.Name} = new float[3];'.");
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

        /// <summary>"float[3](a, b, c)": an array made of its elements.</summary>
        private string ArrayOf(IRLocal local, IReadOnlyList<IRExpression> elements)
        {
            return $"{_w.TypeName(local.Type.ElementType!)}[{elements.Count.ToString(CultureInfo.InvariantCulture)}]({Arguments(elements)})";
        }

        private void DeclareArray(IRLocal local, IRExpression? initializer)
        {
            if (initializer is not IRNewArray creation) throw Error($"the array '{local.Name}' is not made where it is declared. Write 'new float[3]' there.");
            string name = _locals[local];
            bool declares = _scopes.ContainsKey(local);
            if (creation.Elements == null)
            {
                ZeroArrayLocal(local, declares);
            }
            else if (declares && _w._version.HasArrayValues)
            {
                Line($"{ArrayDeclarator(local)} = {ArrayOf(local, creation.Elements)};");
            }
            else
            {
                // Without arrays as values the local is declared and then filled.
                if (declares) Line($"{ArrayDeclarator(local)};");

                // The local was declared at the start of the function: the list of values is a list of stores.
                for (int i = 0; i < creation.Elements.Count; i++) Line($"{name}[{i.ToString(CultureInfo.InvariantCulture)}] = {Bare(Expression(creation.Elements[i]))};");
            }
        }

        /// <summary>True for a struct with an array in it in a version that has no array as a value: it is never written as a value, only field by field.</summary>
        private bool InPlace(IRType type) => !_w._version.HasArrayValues && HoldsArray(type);

        private GlslEmitException CopiesArray(IRType type)
        {
            return Error($"a value of the struct '{type.Name}', which has an array in it, is copied. {_w._version.DisplayName} has an array only as its elements: set the fields one by one. GLSL has arrays as values from 1.20 on and GLSL ES from 3.00 on.");
        }

        /// <summary>Sets a variable that is a struct with an array in it to zero: field by field, and an array element by element.</summary>
        private void ZeroInPlace(string target, IRType type)
        {
            foreach (IRField field in type.Fields)
            {
                string member = target + "." + FieldName(field);
                if (field.Type.Kind == IRTypeKind.Array) ZeroElements(member, field.Type.ElementType!, _w.FieldLength(type, field));
                else if (HoldsArray(field.Type)) ZeroInPlace(member, field.Type);
                else Line($"{member} = {Bare(_w.Zero(field.Type))};");
            }
        }

        private void ZeroElements(string array, IRType elementType, int length)
        {
            string? zero = HoldsArray(elementType) ? null : Bare(_w.Zero(elementType));
            for (int i = 0; i < length; i++)
            {
                string element = $"{array}[{i.ToString(CultureInfo.InvariantCulture)}]";
                if (zero == null) ZeroInPlace(element, elementType);
                else Line($"{element} = {zero};");
            }
        }

        /// <summary>
        /// A local that is an array of zeros. Where GLSL has no array as a value (before 1.20,
        /// and GLSL ES before 3.00) there is no constructor for one: the local is declared and
        /// its elements are set one by one.
        /// </summary>
        private void ZeroArrayLocal(IRLocal local, bool declares)
        {
            string name = _locals[local];
            int length = ArrayLength(local);
            if (_w._version.HasArrayValues)
            {
                string zeros = _w.ZeroArray(local.Type.ElementType!, length);
                Line(declares ? $"{ArrayDeclarator(local)} = {zeros};" : $"{name} = {zeros};");
                return;
            }
            if (declares) Line($"{ArrayDeclarator(local)};");
            ZeroElements(name, local.Type.ElementType!, length);
        }

        /// <summary>The length of an array, which is a constant in GLSL: of a local the length it is made with, of a field its [ArrayLength].</summary>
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

        private static string NoWhile(string word)
        {
            return $"a '{word}' loop is used. GLSL ES 1.00 lets graphics hardware refuse 'while' and 'do' (appendix A of its specification): the one loop every OpenGL ES 2.0 runs is a 'for' that counts to a constant. " +
                $"Write the loop as such a 'for' with a 'break' in it, or {GlslExtensions.Hint(GlslExtensions.WhileLoop)}";
        }

        /// <summary>
        /// Why a "for" is not the loop every OpenGL ES 2.0 has to run, or null with its counter
        /// where it is. Appendix A of the GLSL ES 1.00 specification (section 4) has the form:
        /// one counter of the type int or float, declared in the header with a constant
        /// ("int i = 0"); a condition that is the counter, one of &lt; &lt;= &gt; &gt;= == != and a
        /// constant; a step that is ++, --, += constant or -= constant; and a body that does not
        /// assign the counter or pass it as out or inout.
        /// </summary>
        private string? NotCounted(IRFor loop, out IRLocal? counter)
        {
            counter = null;
            if (loop.Initializers.Count != 1
                || loop.Initializers[0] is not IRLocalDeclaration { Initializer: not null } declaration
                || !_scopes.TryGetValue(declaration.Local, out IRLocalScope? scope) || !ReferenceEquals(scope.For, loop))
            {
                return "does not declare one counter in its header ('for (int i = 0; ...')";
            }
            IRLocal local = declaration.Local;
            string type = local.Type.Kind == IRTypeKind.Array ? "" : _w.TypeName(local.Type);
            if (type != "int" && type != "float") return $"has the counter '{local.Name}' of the type '{local.Type.Name}', and a counter is an int or a float";
            if (!IsConstant(declaration.Initializer!)) return $"starts its counter '{local.Name}' with a value that is no constant";
            if (loop.Condition is not IRBinary { Operator: IRBinaryOperator.LessThan or IRBinaryOperator.LessThanOrEqual or IRBinaryOperator.GreaterThan or IRBinaryOperator.GreaterThanOrEqual or IRBinaryOperator.Equal or IRBinaryOperator.NotEqual } condition
                || condition.Left is not IRLocalReference left || !ReferenceEquals(left.Local, local) || !IsConstant(condition.Right))
            {
                return $"has a condition that is not its counter compared with a constant ('{local.Name} < 4')";
            }
            bool stepped = loop.Increments.Count == 1 && loop.Increments[0] switch
            {
                IRIncrement increment => increment.Target is IRLocalReference target && ReferenceEquals(target.Local, local),
                IRCompoundAssignment { Operator: IRBinaryOperator.Add or IRBinaryOperator.Subtract } compound => compound.Target is IRLocalReference target && ReferenceEquals(target.Local, local) && IsConstant(compound.Value),
                _ => false
            };
            if (!stepped) return $"does not step its counter with '{local.Name}++', '{local.Name}--', '{local.Name} += constant' or '{local.Name} -= constant' alone";
            if (IRWalk.AllExpressions(loop.Body).Any(each => IRWalk.Writes(each, local))) return $"changes its counter '{local.Name}' in its body";
            counter = local;
            return null;
        }

        /// <summary>
        /// True for an expression GLSL ES 1.00 takes as a constant: a literal, a field the
        /// source has as "const" (a static readonly field of numbers), the length of an array,
        /// which is written as its number, and operators and conversions of those.
        /// </summary>
        private bool IsConstant(IRExpression expression) => IsMadeOf(expression, counters: false);

        /// <summary>
        /// True for what appendix A of the GLSL ES 1.00 specification (section 5) calls a
        /// constant-index-expression: constants, counters of the loops around it, and
        /// expressions made of both.
        /// </summary>
        private bool IsMadeOf(IRExpression expression, bool counters)
        {
            switch (expression)
            {
                case IRLiteral:
                    return true;
                case IRLocalReference local:
                    return counters && _counters.Contains(local.Local);
                case IRFieldAccess { Field: { IsStatic: true, IsReadOnly: true } } field:
                    return field.Type.Kind is IRTypeKind.Primitive or IRTypeKind.Enum;
                case IRCall { Method: { IsExtern: true, Name: "get_Length", DeclaringType.FullName: "System.Array" } }:
                    // The length of an array is written as the number it is.
                    return true;
                case IRCast { Kind: IRCastKind.Numeric } cast:
                    return IsMadeOf(cast.Operand, counters);
                case IRUnary unary:
                    return IsMadeOf(unary.Operand, counters);
                case IRBinary binary:
                    return IsMadeOf(binary.Left, counters) && IsMadeOf(binary.Right, counters);
                case IRConditional conditional:
                    return IsMadeOf(conditional.Condition, counters) && IsMadeOf(conditional.WhenTrue, counters) && IsMadeOf(conditional.WhenFalse, counters);
                default:
                    return false;
            }
        }

        /// <summary>
        /// GLSL ES 1.00 without the extension gles-dynamic-index: an index is made of constants
        /// and counters of loops (appendix A, section 5), whatever is indexed, an array, a vector
        /// or a matrix. The one exception is a constant of the shader (a uniform) in what the
        /// vertex function runs, which is decided when the stage of the function is known.
        /// <paramref name="written"/> is the index as the GLSL has it, for the message.
        /// </summary>
        private void CheckIndex(IRExpression indexed, IRExpression index, string written)
        {
            if (!_w.LeavesOut(GlslExtensions.DynamicIndex) || IsMadeOf(index, counters: true)) return;
            string start = $"the index '{written}' is used, which is made of more than constants and counters of 'for' loops";
            string end = $"Use such an index, or {GlslExtensions.Hint(GlslExtensions.DynamicIndex)}";
            if (_function != null && IsOfConstant(indexed))
            {
                var refusal = new GlslRefusal(Error($"{start}, on a constant of the shader, in what the pixel function runs. GLSL ES 1.00 makes graphics hardware take such an index of a uniform in a vertex function alone (appendix A of its specification). {end}").Message, _location);
                if (!_function.IndexesOfConstants.Contains(refusal)) _function.IndexesOfConstants.Add(refusal);
                return;
            }
            _w.Refuse(Error($"{start}. GLSL ES 1.00 lets graphics hardware refuse any other index of an array, a vector or a matrix, apart from one of a constant of the shader in a vertex function (appendix A of its specification). {end}"), _location);
        }

        /// <summary>True for a constant of the shader or a part of one: what GLSL has as a uniform.</summary>
        private bool IsOfConstant(IRExpression expression)
        {
            while (true)
            {
                switch (expression)
                {
                    case IRArrayElement element:
                        expression = element.Array;
                        continue;
                    case IRCast { Kind: IRCastKind.Upcast } cast:
                        expression = cast.Operand;
                        continue;
                    case IRCall { Instance: { } instance, Method.IsAccessor: true }:
                        expression = instance;
                        continue;
                    case IRFieldAccess { Instance: { } instance } access when !access.Field.IsStatic && access.Field.DeclaringType.Kind != IRTypeKind.Class:
                        expression = instance;
                        continue;
                    case IRFieldAccess { Instance: { } instance } access when !access.Field.IsStatic:
                        return IsThis(instance) && _w._fields.TryGetValue(access.Field, out ShaderField? field) && field.Kind is FieldKind.Constant or FieldKind.Buffer;
                    default:
                        return false;
                }
            }
        }

        private void For(IRFor loop)
        {
            // GLSL ES 1.00: the loop every OpenGL ES 2.0 runs, or any loop with the extension that allows it.
            IRLocal? counter = null;
            if (_w._version.IsEs100 && NotCounted(loop, out counter) is string why && _w.LeavesOut(GlslExtensions.DynamicLoop))
            {
                _w.Refuse(Error($"a 'for' loop {why}. GLSL ES 1.00 makes graphics hardware run only a 'for' that counts to a constant (appendix A of its specification): one counter that is an int or a float, " +
                    "declared in the header with a constant, compared there with a constant, stepped there by ++, --, += or -= a constant, and not changed in the body. " +
                    $"Write the loop that way with a 'break' in it, or {GlslExtensions.Hint(GlslExtensions.DynamicLoop)}"), loop.Location ?? _location);
            }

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
            // The step of a counted loop of GLSL ES 1.00 is written as its specification has it: "i++", also for "++i", whose value nothing reads.
            if (counter != null && loop.Increments[0] is IRIncrement step) increments = $" {_locals[counter]}{(step.IsDecrement ? "--" : "++")}";
            Line($"for ({header};{condition};{increments})");
            if (counter != null) _counters.Add(counter);
            Block(loop.Body);
            if (counter != null) _counters.Remove(counter);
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
            if (block.IsLoop) throw Error("'goto case' and 'goto default' are used. GLSL has no jump.");
            if (EndsEveryBranch(block.Statements, block))
            {
                _blocks[block] = false;
                foreach (IRStatement each in block.Statements) Statement(each);
                return;
            }

            if (ContinuesOutside(block.Statements))
            {
                throw Error("a 'continue' stands in a switch over something that is no integer, which leaves a section before its end. GLSL has a switch over integers only, and the loop that stands for this one would take the 'continue'. Write the switch as if and else, or end each section with its break only.");
            }
            _blocks[block] = true;
            if (_w._version.IsEs100)
            {
                // Of the loops of GLSL ES 1.00 every OpenGL ES 2.0 has to run only a "for" that counts to a constant.
                string once = Local("once");
                Line($"for (int {once} = 0; {once} < 1; {once}++)");
                Line("{");
                _indent++;
                foreach (IRStatement each in block.Statements) Statement(each);
                _indent--;
                Line("}");
                return;
            }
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
                case IRCall { Method: { IsExtern: true, NativeName: "discard" } }:
                    Discards();
                    Line("discard;");
                    break;
                case IRCall { Method: { IsExtern: true, IsStatic: true, Name: "IgnoreHit" or "AcceptHitAndEndSearch" } } ends when IsRayCall(ends.Method):
                    // What ends an any hit function is a statement of GLSL. What the ray carries is a copy while the function runs, so it is handed back first.
                    _w.TakeRayCall(_function, _method, ends.Method, ends.Arguments, Error);
                    Line($"{_w.PayloadName} = {_parameters[_method!.Parameters[0]]};");
                    Line(ends.Method.Name == "IgnoreHit" ? "ignoreIntersectionEXT;" : "terminateRayEXT;");
                    break;
                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) ExpressionStatement(effect);
                    if (sequence.Value is not (IRLocalReference or IRParameterReference or IRLiteral or IRDefault)) ExpressionStatement(sequence.Value);
                    break;
                case IRAssignment { Value: IRNewArray { Elements: null } made } assignment when !_w._version.HasArrayValues && ConstantLength(made) is int count:
                    // "kernel.Weights = new float[3];" where an array is no value: the elements are set to zero one by one.
                    ZeroElements(Expression(assignment.Target), made.Type.ElementType!, count);
                    break;
                case IRAssignment assignment when InPlace(assignment.Target.Type):
                    if (assignment.Value is not (IRDefault or IRNewObject { Constructor: null })) throw CopiesArray(assignment.Target.Type);
                    ZeroInPlace(Expression(assignment.Target), assignment.Target.Type);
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

        /// <summary>"discard" ends a pixel function: GLSL has it in no other stage.</summary>
        private void Discards()
        {
            if (_w._stage.Stage != ShaderStage.Pixel)
            {
                throw Error($"a pixel is discarded (Discard, Clip) in what the {StageWords(_w._stage.Stage)} function calls. Only a pixel function can discard.");
            }
        }

        /// <summary>An expression as GLSL. Everything that is an operation is in parentheses.</summary>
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
                case IRParameterReference parameter when _w.MeshSetter(parameter.Parameter) != null:
                    throw Error($"'{parameter.Parameter.Name}' is used as a value. What a mesh function writes is only written, one whole element at a time ('{parameter.Parameter.Name}[i] = value;').");
                case IRParameterReference parameter:
                    return _parameters.TryGetValue(parameter.Parameter, out string? parameterName) ? parameterName : throw Error($"the parameter '{parameter.Parameter.Name}' is not one of the function.");
                case IRThis:
                    if (_hasSelf) return "self";
                    throw Error("'this' is used as a value. A shader is not an object in GLSL: its fields and methods can be named, the shader itself cannot be passed or stored.");
                case IRFieldAccess field:
                    return Field(field);
                case IRArrayElement element:
                    {
                        string array = Expression(element.Array);
                        string index = Bare(Expression(element.Index));
                        CheckIndex(element.Array, element.Index, index);
                        return $"{array}[{index}]";
                    }
                case IRCall call:
                    return Call(call);
                case IRNewObject creation:
                    return New(creation);
                case IRUnary unary:
                    if (unary.Operator == IRUnaryOperator.BitwiseNot) RequireBits();
                    return $"({UnarySymbol(unary.Operator)}{Expression(unary.Operand)})";
                case IRBinary binary:
                    return Binary(binary.Operator, binary.Left.Type, Expression(binary.Left), Expression(binary.Right));
                case IRAssignment { Target: IRArrayElement { Array: IRParameterReference { Parameter: var written } } element } assignment when _w.MeshSetter(written) is string setter:
                    {
                        // A vertex of a mesh function, or what is one for a primitive: the function of the stage that sets the variables of GLSL.
                        string index = Bare(Expression(element.Index));
                        if (element.Index.Type.Primitive != IRPrimitive.Int32) index = $"int({index})";
                        return $"{setter}({index}, {Bare(Expression(assignment.Value))})";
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
                        if (IsOfBits(compound.Operator)) RequireBits();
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
                    // "kernel.Weights = new float[3];": the array of a struct is there already, and this sets it to zeros.
                    if (creation.Elements == null && ConstantLength(creation) is int made) return _w.ZeroArray(creation.Type.ElementType!, made);
                    throw Error("an array is made where no local is declared. GLSL has no array that is made when the shader runs: an array is a local made where it is declared ('float[] w = new float[3];'), or a field with [ArrayLength(n)].");
                case IRIsInstance:
                case IRAsInstance:
                    throw Error("'is' or 'as' is used. A shader has no objects whose type could be asked.");
                case IRDelegateCreation:
                    throw Error("a delegate is made. GLSL has no value that is a function.");
                default:
                    throw Error($"an expression of the kind {expression.GetType().Name} cannot be written as GLSL.");
            }
        }

        /// <summary>
        /// A number in the type the program has it in. GLSL ES converts no number by itself, so
        /// the type shows: "1.0" is a float, "1" an int, "1u" a uint and "1.0lf" a double.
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
                    throw Error("a string is used. GLSL has no strings.");
                case char:
                    throw Error("a char is used. GLSL has no characters.");
                default:
                    break;
            }

            switch (literal.Type.Primitive)
            {
                case IRPrimitive.Single:
                    {
                        float value = Convert.ToSingle(literal.Value, CultureInfo.InvariantCulture);
                        return Real(value, value.ToString("R", CultureInfo.InvariantCulture), false);
                    }
                case IRPrimitive.Double:
                    {
                        _w.TypeName(literal.Type);
                        double value = Convert.ToDouble(literal.Value, CultureInfo.InvariantCulture);
                        return Real(value, value.ToString("R", CultureInfo.InvariantCulture), true);
                    }
                case IRPrimitive.UInt32:
                    return Convert.ToUInt32(literal.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "u";
                case IRPrimitive.Int64:
                case IRPrimitive.UInt64:
                    _w.TypeName(literal.Type);
                    break;
            }
            return Integer(Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture), false);
        }

        /// <summary>
        /// A real number. One that is no number, or has no end, is made of its bits: GLSL has
        /// no word for it, and a division by zero is not everywhere what it is in C#.
        /// </summary>
        private string Real(double value, string text, bool isDouble)
        {
            string? bits = double.IsNaN(value) ? "2143289344u" : double.IsPositiveInfinity(value) ? "2139095040u" : double.IsNegativeInfinity(value) ? "4286578688u" : null;
            if (bits != null && !_w._version.HasBitsOfFloats)
            {
                throw Error($"a number that is none, or one without an end, is written (NaN, infinity). {_w._version.DisplayName} has no way to write one: a number is made of its bits from GLSL 3.30 and GLSL ES 3.00 on.");
            }
            if (bits != null) return isDouble ? $"double(uintBitsToFloat({bits}))" : $"uintBitsToFloat({bits})";
            if (text.IndexOf('.') < 0 && text.IndexOf('E') < 0 && text.IndexOf('e') < 0) text += ".0";
            if (isDouble) text += "lf";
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

        /// <summary>True for an operation GLSL has no operator for: the rest of a division of floats and of signed integers, and "&amp;", "|" and "^" of two bools.</summary>
        private static bool IsWrittenOut(IRBinaryOperator op, IRType type)
        {
            if (op == IRBinaryOperator.Remainder) return IsReal(type) || (type.Kind == IRTypeKind.Primitive && type.Primitive == IRPrimitive.Int32);
            return op is IRBinaryOperator.BitwiseAnd or IRBinaryOperator.BitwiseOr or IRBinaryOperator.ExclusiveOr && IsBool(type);
        }

        /// <summary>An operation of two values of the type <paramref name="type"/>, which are written already.</summary>
        private string Binary(IRBinaryOperator op, IRType type, string left, string right)
        {
            if (!IsWrittenOut(op, type))
            {
                if (IsOfBits(op)) RequireBits();
                return $"({left} {BinarySymbol(op)} {right})";
            }
            if (op == IRBinaryOperator.Remainder) return $"{_w.RemainderHelper(type)}({Bare(left)}, {Bare(right)})";

            // "a & b" of two bools computes both, where "a && b" may leave b out: the bits of GLSL are those of integers.
            if (op == IRBinaryOperator.ExclusiveOr) return $"({left} ^^ {right})";

            // Where the integers have no bits, 0 and 1 are multiplied for "and" and added for "or".
            if (!_w._version.HasIntegersWithBits) return $"((int({Bare(left)}) {(op == IRBinaryOperator.BitwiseAnd ? "*" : "+")} int({Bare(right)})) != 0)";
            return $"((int({Bare(left)}) {BinarySymbol(op)} int({Bare(right)})) != 0)";
        }

        private static bool IsOfBits(IRBinaryOperator op)
        {
            return op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight or IRBinaryOperator.BitwiseAnd or IRBinaryOperator.BitwiseOr or IRBinaryOperator.ExclusiveOr;
        }

        /// <summary>The operators on the bits of an integer, which GLSL has from 1.30 on and GLSL ES from 3.00 on.</summary>
        private void RequireBits()
        {
            if (_w._version.HasIntegersWithBits) return;
            if (_w.IsFor(GlslExtensions.OpenGLGpuShader4))
            {
                // GLSL 1.10 and 1.20: by GL_EXT_gpu_shader4.
                _w.With(GlslExtensions.OpenGLGpuShader4, "GL_EXT_gpu_shader4", _w._stage.Stage, "an operator on the bits of an integer is used (&, |, ^, ~, <<, >>)", _location, Error);
                return;
            }
            throw Error($"an operator on the bits of an integer is used (&, |, ^, ~, <<, >>). {_w._version.DisplayName} has none: an integer is a number without bits before GLSL 1.30 and GLSL ES 3.00.");
        }

        /// <summary>
        /// A conversion between numbers. GLSL ES converts no number by itself and GLSL only
        /// some, so every conversion is written, also where C# converts without a cast: as the
        /// constructor of the type, which is what a conversion is in GLSL.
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
            if (field.IsStatic || access.Instance == null) return _w.StaticName(field);

            if (field.DeclaringType.Kind == IRTypeKind.Class)
            {
                if (!IsThis(access.Instance) || !_w._fields.TryGetValue(field, out ShaderField? shaderField))
                {
                    throw Error($"the field '{field.Name}' of an object is read. A shader has no objects: only the fields of the shader itself are there.");
                }
                if (shaderField.Kind == FieldKind.Sampler && !_w.IsVulkan)
                {
                    throw Error($"the sampler '{field.Name}' is used as a value. GLSL for OpenGL has no sampler apart from its texture: a sampler can only be named where a texture is read.");
                }
                _function?.Fields.Add(shaderField);
                return shaderField.Kind is FieldKind.Buffer or FieldKind.Elements ? shaderField.Member : shaderField.Name;
            }

            // A cell of a matrix is found by its row and its column ("[0][1]"), every other field by its name.
            string name = FieldName(field);
            return name.StartsWith('[') ? Expression(access.Instance) + name : $"{Expression(access.Instance)}.{name}";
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

        /// <summary>A constructor of the core library: the constructor of GLSL ("vec4(a, b)"), or what its [Glsl] or [Native] attribute writes.</summary>
        private string Construct(IRMethod constructor, IReadOnlyList<IRExpression> arguments)
        {
            string native = _w.NativeOf(constructor) ?? throw Error($"the constructor of '{constructor.DeclaringType.Name}' has no GLSL name.");
            return IsTemplate(native) ? Template(constructor, native, arguments, null) : $"{native}({Arguments(arguments)})";
        }

        private string Call(IRCall call)
        {
            IRMethod method = call.Method;
            if (method.Kind == IRMethodKind.DelegateInvoke) throw Error("a delegate is called. GLSL has no value that is a function.");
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
        /// A call of something the core library declares extern: what GLSL has for it, as its
        /// [Glsl] or [Native] attribute says (CS2X.GlslAttribute lists the forms).
        /// </summary>
        private string Native(IRCall call)
        {
            IRMethod method = call.Method;
            if (IsStream(method.DeclaringType))
            {
                // The stream of a geometry function: a vertex is appended by the function of the stage that sets its
                // variables and calls EmitVertex(), and a strip ends with EndPrimitive().
                return method.Name == "Append" ? $"{_w._appendName}({Bare(Expression(call.Arguments[0]))})" : "EndPrimitive()";
            }
            string native = _w.NativeOf(method) ?? throw Error($"'{method.DeclaringType.Name}.{method.Name}' is extern and has no GLSL name.");
            native = _w.NativeInOldVersion(method, native, _location, Error);
            IReadOnlyList<IRExpression> arguments = call.Arguments;

            if (method.Kind == IRMethodKind.Constructor) return Construct(method, arguments);

            if (method.IsStatic)
            {
                if (native == "discard") throw Error("Discard() is used as a value. It is a statement.");
                if (IsRayCall(method))
                {
                    if (method.Name is "IgnoreHit" or "AcceptHitAndEndSearch") throw Error($"{method.Name}() is used as a value. It is a statement.");
                    _w.TakeRayCall(_function, _method, method, arguments, Error);
                    if (method.Name == "TraceRay") return $"{_w.TraceRayHelper(arguments[7].Type, method)}({Arguments(arguments)})";
                    if (method.Name == "CallShader") return $"{_w.CallShaderHelper(arguments[1].Type)}({Arguments(arguments)})";
                    if (method.Name == "ReportHit") return $"{_w.ReportHitHelper(arguments[2].Type)}({Arguments(arguments)})";

                    // A value GLSL keeps for the ray: the text is the value, and no function is called.
                    return native;
                }
                if (native == "EmitMeshTasksEXT" && !ReferenceEquals(_method, _w._amplificationMethod))
                {
                    throw Error("DispatchMesh is called. It is called in the amplification function of a shader itself (a method marked [Amplification]), which it ends, and in no function that one calls.");
                }
                if (native == "SetMeshOutputsEXT" && !ReferenceEquals(_method, _w._meshMethod))
                {
                    throw Error("SetMeshOutputCounts is called. It is called in the mesh function of a shader itself (a method marked [Mesh]), and in no function that one calls.");
                }
                if (IsTemplate(native)) return Template(method, native, arguments, null);
                if (method.Name.StartsWith("op_", StringComparison.Ordinal) && !IsName(native))
                {
                    if (arguments.Count == 1) return $"({native}{Expression(arguments[0])})";
                    if (arguments.Count == 2) return $"({Expression(arguments[0])} {native} {Expression(arguments[1])})";
                }

                // A function, and a conversion, which is the constructor of its type: "ivec3(v)".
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
                    if (resource.Kind == FieldKind.Image) return Texel(resource, receiver, arguments, writes);

                    // An element of a buffer of elements: the element of the array that is the one member of its block.
                    string element = $"{receiver}[{Bare(Expression(arguments[0]))}]";
                    return writes ? $"({element} = {Bare(Expression(arguments[1]))})" : element;
                }
                if (native == "[]")
                {
                    string index = Bare(Expression(arguments[0]));
                    CheckIndex(call.Instance, arguments[0], index);
                    string element = $"{receiver}[{index}]";
                    return writes ? $"({element} = {Bare(Expression(arguments[1]))})" : element;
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
                return Template(method, native, arguments, null, call.Instance);
            }
            throw Error($"'{method.DeclaringType.Name}.{method.Name}' is called, a method of a type of GLSL. GLSL has functions and no methods.");
        }

        /// <summary>
        /// A texel of a texture that is written, which is an image in GLSL: read with
        /// imageLoad and written with imageStore, both at a place of signed integers and both
        /// with four numbers. A texture of one number is the first of the four.
        /// </summary>
        private string Texel(ShaderField image, string receiver, IReadOnlyList<IRExpression> arguments, bool writes)
        {
            GlslLayout.TryValueType(image.ElementType!, out ShaderValueType texel);
            GlslLayout.TryValueType(arguments[0].Type, out ShaderValueType place);
            string location = Bare(Expression(arguments[0]));
            if (place.Scalar != ShaderScalarType.Int) location = $"ivec{place.Columns}({location})";
            if (!writes)
            {
                // GLSL ES reads an image only where a texel is one number of 32 bits; every other format is written alone there.
                if (_w._version.Es && !texel.IsScalar)
                {
                    throw Error($"a texel of the texture '{image.Name}' is read, and the shader writes that texture. GLSL ES reads a texture that is written only where a texel is one number of 32 bits (RWTexture2D<float>, <int>, <uint>). Read the texels from a Texture2D of the same texture, or write to another one.");
                }
                string read = $"imageLoad({receiver}, {location})";
                return texel.IsScalar ? read + ".x" : read;
            }

            string value = Bare(Expression(arguments[1]));
            if (texel.IsScalar)
            {
                value = texel.Scalar switch
                {
                    ShaderScalarType.Int => $"ivec4({value}, 0, 0, 1)",
                    ShaderScalarType.UInt => $"uvec4({value}, 0u, 0u, 1u)",
                    _ => $"vec4({value}, 0.0, 0.0, 1.0)"
                };
            }
            return $"imageStore({receiver}, {location}, {value})";
        }

        /// <summary>True for a function of the core library that is for the stages of ray tracing (TraceRay, WorldRayOrigin).</summary>
        private static bool IsRayCall(IRMethod method) => method.DeclaringType.FullName == "CS2X.Shader" && RayCalls.ContainsKey(method.Name);

        /// <summary>True for a [Native] text that is an expression of the arguments ("clamp($1, 0.0, 1.0)") or statements of them ("$2 = sin($1); $3 = cos($1);").</summary>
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
        /// are what they are in C#.
        /// </summary>
        /// <param name="query">The ray query a method of RayQuery is called on, which "$t" is then.</param>
        private string Template(IRMethod method, string native, IReadOnlyList<IRExpression> arguments, IRCall? textureRead, IRExpression? query = null)
        {
            bool statements = native.EndsWith(';');
            if (native.Contains("discard", StringComparison.Ordinal)) Discards();

            var uses = new int[arguments.Count + 1];
            bool repeats = false;
            Substitute(native, (index, bare) =>
            {
                if (index < 1 || index > arguments.Count) throw Error($"the [Glsl] or [Native] text of '{method.DeclaringType.Name}.{method.Name}' names the argument ${index}, and the method has {arguments.Count}.");
                if (++uses[index] > 1) repeats = true;
                return "";
            }, _ => "");

            if (!statements && !repeats)
            {
                return Substitute(native,
                    (index, bare) => bare ? Bare(Expression(arguments[index - 1])) : Expression(arguments[index - 1]),
                    form => query != null ? Expression(query) : TextureOperand(method, textureRead, arguments, form));
            }
            // A read of a texture: the function takes the texture, and for Vulkan its sampler, which GLSL lets a function have as a parameter.
            ShaderField? texture = null;
            ShaderField? sampler = null;
            if (textureRead != null)
            {
                bool withSampler = native.Contains("$s", StringComparison.Ordinal);
                TextureOf(method, textureRead, arguments, withSampler ? 's' : 't', out texture, out sampler);
                if (!withSampler) _w._stage.ReadsWithoutSampler = true;
            }

            string function = _w.Helper(method, method.Kind == IRMethodKind.Constructor ? "new_" + method.DeclaringType.Name : method.Name, name =>
            {
                var names = new List<string>();
                var parameters = new List<string>();
                string textureName = "";
                if (texture != null)
                {
                    textureName = "t";
                    while (_w._names.IsTaken(textureName)) textureName += "x";
                    parameters.Add(_w.TypeName(texture.ValueType) + " " + textureName);
                }
                else if (query != null)
                {
                    // The function takes the query, which GLSL lets a function have as a parameter.
                    textureName = "t";
                    while (_w._names.IsTaken(textureName)) textureName += "x";
                    parameters.Add(_w.TypeName(query.Type) + " " + textureName);
                }
                for (int i = 0; i < method.Parameters.Count; i++)
                {
                    IRParameter parameter = method.Parameters[i];
                    string parameterName = "x" + (i + 1).ToString(CultureInfo.InvariantCulture);
                    while (_w._names.IsTaken(parameterName)) parameterName += "x";
                    names.Add(parameterName);
                    if (IsSampler(parameter.Type))
                    {
                        // GLSL for OpenGL has no sampler apart from its texture: the texture is all the function takes.
                        if (_w.IsVulkan) parameters.Add("sampler " + parameterName);
                        continue;
                    }
                    string direction = parameter.RefKind == IRRefKind.Ref ? "inout " : parameter.RefKind == IRRefKind.Out ? "out " : "";
                    parameters.Add(direction + _w.TypeName(parameter.Type) + " " + parameterName);
                }
                var signature = new StringBuilder();
                signature.Append(_w.TypeName(method.Kind == IRMethodKind.Constructor ? method.DeclaringType : method.ReturnType)).Append(' ').Append(name).Append('(');
                signature.Append(string.Join(", ", parameters)).Append(")\n{\n    ");
                string text = Substitute(native, (index, bare) => names[index - 1],
                    form => form == 's' && _w.IsVulkan ? $"{texture!.ValueType.NativeName}({textureName}, {names[0]})" : textureName);
                // One statement on a line, as everywhere in what is written.
                if (statements) signature.Append(text.Replace("; ", ";\n    ", StringComparison.Ordinal));
                else signature.Append("return ").Append(Bare(text)).Append(';');
                return signature.Append("\n}\n").ToString();
            });

            var passed = new List<string>();
            if (texture != null) passed.Add(texture.Name);
            else if (query != null) passed.Add(Expression(query));
            for (int i = 0; i < arguments.Count; i++)
            {
                if (IsSampler(method.Parameters[i].Type))
                {
                    if (_w.IsVulkan) passed.Add(sampler!.Name);
                    continue;
                }
                passed.Add(Bare(Expression(arguments[i])));
            }
            return $"{function}({string.Join(", ", passed)})";
        }

        /// <summary>
        /// A [Native] text with its places filled in: "$1", "$2" and so on are the arguments,
        /// "$s" and "$t" the texture of a read with and without its sampler. An argument that is
        /// all there is between two commas or parentheses is given without parentheses of its own.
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
                if (next is 's' or 't')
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

        /// <summary>
        /// The texture of a read. GLSL for OpenGL has one thing for a texture and its sampler,
        /// which is the texture here: the sampler of the program is not written, and the
        /// metadata says which sampler belongs to which texture. So a texture is read through
        /// one sampler there. GLSL for Vulkan has both and joins them where the texture is read
        /// ("sampler2D(Texture, Sampler)").
        /// </summary>
        private string TextureOperand(IRMethod method, IRCall? read, IReadOnlyList<IRExpression> arguments, char form)
        {
            TextureOf(method, read, arguments, form, out ShaderField texture, out ShaderField? sampler);
            if (form == 't')
            {
                // Without a sampler: "Load".
                _w._stage.ReadsWithoutSampler = true;
                return texture.Name;
            }
            return _w.IsVulkan ? $"{texture.ValueType.NativeName}({texture.Name}, {sampler!.Name})" : texture.Name;
        }

        /// <summary>The texture a read is of, and with the form 's' the sampler it is read with: both are fields of the shader.</summary>
        private void TextureOf(IRMethod method, IRCall? read, IReadOnlyList<IRExpression> arguments, char form, out ShaderField texture, out ShaderField? sampler)
        {
            sampler = null;
            if (read == null) throw Error($"the [Glsl] or [Native] text of '{method.DeclaringType.Name}.{method.Name}' names a texture, and the method is none of a texture.");
            if (read.Instance is not IRFieldAccess { Instance: { } owner, Field: var textureField } || !IsThis(owner) || !_w._fields.TryGetValue(textureField, out ShaderField? found))
            {
                throw Error("a texture is read that is no field of the shader.");
            }
            texture = found;
            _function?.Fields.Add(texture);
            _w.TypeName(texture.ValueType);
            if (form == 't') return;

            if (arguments.Count == 0 || arguments[0] is not IRFieldAccess { Instance: { } samplerOwner, Field: var samplerField } || !IsThis(samplerOwner)
                || !_w._fields.TryGetValue(samplerField, out sampler) || sampler.Kind != FieldKind.Sampler)
            {
                throw Error($"the texture '{texture.Name}' is read with something that is no sampler of the shader. A texture is read with a sampler that is a field of the shader.");
            }
            _function?.Fields.Add(sampler);
            if (_w.IsVulkan) return;

            if (_w._samplerOf.TryGetValue(texture, out ShaderField? known) && !ReferenceEquals(known, sampler))
            {
                throw Error($"the texture '{texture.Name}' is read with the sampler '{sampler.Name}' and with '{known.Name}'. GLSL for OpenGL has one sampler for each texture.");
            }
            _w._samplerOf[texture] = sampler;
        }
    }
}
