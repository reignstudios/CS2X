using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Core.Targets;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// Writes one shader: a class marked [ShaderEmit], as one file of HLSL and its metadata.
///
/// The class and the classes it derives from are one program. HLSL has no classes, so:
///
///   Fields of the classes are the global variables of the program, the ones a program that
///   draws with the shader sets. A field whose type is a struct marked [ConstantBuffer] is a
///   constant buffer; a texture and a sampler are what they are; every other field is a
///   constant that stands for itself, in no buffer.
///
///   Methods are functions. "this" is not passed: the fields are global. A call of a virtual
///   method is a call of the override the class has, which is known here; "base.Method()" is a
///   call of the method of the base class, which is written as a function of its own, under
///   the name "Base_Method" where the override took the name. Only what the [Vertex] and the
///   [Pixel] method reach is written, each function after what it calls (HLSL has no call
///   before the declaration, and no recursion).
///
///   A struct of the program is a struct. Its methods are functions that take the struct as
///   "self" ("inout" where the method changes it), its constructors functions that return it.
///   Static classes are functions and "static" global variables named "Class_Member".
///
///   An enum is its integer: each member is a "#define Enum_Member value".
///
/// The source follows the program: the statements as they are written, every operation in
/// parentheses, a cast where the program wrote one and nowhere else. Nothing is added to make
/// HLSL compute what C# computes: "&amp;&amp;" and "||" evaluate both sides in HLSL, integers
/// and floats are those of the hardware.
/// </summary>
internal sealed partial class HlslShaderWriter
{
    private enum FieldKind
    {
        Constant,
        Buffer,
        Texture,
        Sampler
    }

    /// <summary>A field of the shader class or of a class it derives from.</summary>
    private sealed class ShaderField
    {
        public ShaderField(IRField field, string name, FieldKind kind)
        {
            Field = field;
            Name = name;
            Kind = kind;
        }

        public IRField Field { get; }
        public string Name { get; }
        public FieldKind Kind { get; }

        /// <summary>The type of the value, or of one element when the field is an array.</summary>
        public IRType ValueType { get; set; } = null!;

        public int ArrayLength { get; set; }

        /// <summary>The slot the program asked for ([Slot], [ConstantBuffer(n)]), or -1.</summary>
        public int WantedSlot { get; set; } = -1;

        /// <summary>The register of a buffer (b), a texture (t; s before HLSL 4.0) or a sampler (s).</summary>
        public int Slot { get; set; } = -1;

        /// <summary>The first constant register (c) before HLSL 4.0.</summary>
        public int Register { get; set; } = -1;

        /// <summary>The binding of a buffer, a texture or a sampler where the graphics API binds by one (Vulkan), or -1.</summary>
        public int Binding { get; set; } = -1;

        public ShaderStages Stages { get; set; }

        /// <summary>The value the class gives the field, as HLSL, or null.</summary>
        public string? Initializer { get; set; }

        /// <summary>The components of that value in the order they are written, or null.</summary>
        public List<HlslNumber>? InitialValue { get; set; }

        /// <summary>The constants of the field as the metadata lists them.</summary>
        public List<ShaderConstant> Constants { get; } = new();

        public int Size { get; set; }
    }

    private sealed class Function
    {
        public Function(IRMethod method, string name)
        {
            Method = method;
            Name = name;
        }

        public IRMethod Method { get; }
        public string Name { get; }
        public bool IsStarted { get; set; }
        public bool IsWritten { get; set; }

        /// <summary>The functions this one calls.</summary>
        public HashSet<Function> Calls { get; } = new();

        /// <summary>The fields of the shader this one names.</summary>
        public HashSet<ShaderField> Fields { get; } = new();
    }

    private readonly IRProgram _program;
    private readonly IRRoot _root;
    private readonly HlslVersion _version;
    private readonly ShaderApi _api;
    private readonly HlslNames _names = new();

    /// <summary>The class of the shader and the classes it derives from, the first base first.</summary>
    private readonly List<IRType> _chain = new();

    private readonly Dictionary<IRField, ShaderField> _fields = new();
    private readonly List<ShaderField> _fieldOrder = new();
    private readonly Dictionary<IRMethod, Function> _functions = new();
    private readonly Dictionary<IRType, string> _structNames = new();
    private readonly Dictionary<IRField, string> _staticNames = new();
    private readonly Dictionary<IRType, Dictionary<string, string>> _enumNames = new();

    // What is written, in the order it is written.
    private readonly List<IRType> _usedEnums = new();
    private readonly List<string> _structs = new();
    private readonly HashSet<IRType> _writtenStructs = new();
    private readonly List<string> _items = new();
    private readonly HashSet<IRField> _writtenStatics = new();
    private readonly Dictionary<IRMethod, bool> _changesSelf = new();

    /// <summary>Before HLSL 4.0: the sampler each texture is read with.</summary>
    private readonly Dictionary<ShaderField, ShaderField> _samplerOf = new();

    private Function? _vertex;
    private Function? _pixel;
    private IRMethod? _vertexMethod;
    private IRMethod? _pixelMethod;
    private int _constantsSize;
    private bool _hasLooseConstants;

    /// <summary>The binding of the buffer of the loose constants where the graphics API binds by one (Vulkan), or -1.</summary>
    private int _constantsBinding = -1;

    /// <summary>The descriptor set of everything a shader for Vulkan binds: there is one.</summary>
    private const int DescriptorSet = 0;

    /// <param name="apiVersion">The version of <paramref name="api"/> the shader is for, which its metadata says. Null is the oldest that takes the version of HLSL.</param>
    public HlslShaderWriter(IRProgram program, IRRoot root, HlslVersion version, ShaderApi api = ShaderApi.Direct3D, GraphicsApi? apiVersion = null, IEnumerable<string>? extensions = null)
    {
        if (extensions != null) _extensions.UnionWith(extensions);
        _program = program;
        _root = root;
        _version = version;
        _api = api;
        _apiVersion = apiVersion ?? HlslCompiler.GraphicsApiOf(new HlslEmitterOptions { Standard = version.Standard, Api = api });
        // The API as the file of the shader names it follows its version.

    }

    private readonly GraphicsApi _apiVersion;

    /// <summary>The extensions of the target that are on ("--target-extension").</summary>
    private readonly HashSet<string> _extensions = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// A type a graphics API computes with only on a device that has a feature for it: written
    /// when the build names the extension of the API, and refused with its name otherwise.
    /// </summary>
    private string Optional(string name, bool wide)
    {
        bool vulkan = _api == ShaderApi.Vulkan;
        string extension = wide ? (vulkan ? HlslExtensions.VulkanInt64 : HlslExtensions.Direct3DInt64) : (vulkan ? HlslExtensions.VulkanDouble : HlslExtensions.Direct3DDouble);
        if (_extensions.Contains(extension)) return name;
        string what = wide ? "an integer of 64 bits is used (long, ulong)" : "a double is used";
        string feature = wide ? (vulkan ? "shaderInt64" : "Int64ShaderOps") : (vulkan ? "shaderFloat64" : "for doubles (D3D11_FEATURE_DOUBLES of Direct3D 11, DoublePrecisionFloatShaderOps of Direct3D 12)");
        string instead = wide ? "int or uint" : "float";
        throw Error($"{what}. {(vulkan ? "Vulkan" : "Direct3D")} computes with it only on a device that has the feature {feature}, which not all graphics hardware has. Use {instead}, or {HlslExtensions.Hint(extension)}");
    }

    private string ShaderName => _root.Type.Name;

    private HlslEmitException Error(string message) => new($"Shader '{_root.Type.FullName}': {message}");

    /// <summary>True for a value HLSL 4.0 and later can switch over: an integer. One of 64 bits exists from HLSL 6.0 on only.</summary>
    public static bool IsSwitchValue(IRType type)
    {
        return type.Kind == IRTypeKind.Enum
            || (type.Kind == IRTypeKind.Primitive && type.Primitive is IRPrimitive.Int32 or IRPrimitive.UInt32 or IRPrimitive.Int64 or IRPrimitive.UInt64);
    }

    /// <summary>The HLSL of the shader.</summary>
    public string Write()
    {
        for (IRType? type = _root.Type; type != null && type.FullName != "CS2X.Shader" && type.BaseType != null; type = type.BaseType) _chain.Insert(0, type);

        ClassifyFields();
        TakeNames();
        FindStages();
        ReadInitializers();

        if (_vertexMethod != null) _vertex = Require(_vertexMethod);
        if (_pixelMethod != null) _pixel = Require(_pixelMethod);

        MarkStages();
        Place();
        return Assemble();
    }

    // ---------------------------------------------------------------------------------------------
    // The fields of the shader
    // ---------------------------------------------------------------------------------------------

    private static bool Has(IReadOnlyList<IRAttribute> attributes, string name) => IRAttribute.Find(attributes, "CS2X." + name) != null;

    private static IRAttribute? Attribute(IReadOnlyList<IRAttribute> attributes, string name) => IRAttribute.Find(attributes, "CS2X." + name);

    private static bool IsTexture(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName is "Texture2D" or "Texture3D" or "TextureCube" or "Texture2DArray";

    private static bool IsSampler(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "SamplerState";

    private void ClassifyFields()
    {
        foreach (IRType type in _chain)
        {
            foreach (IRField field in type.Fields)
            {
                IRType valueType = field.Type;
                int arrayLength = 0;
                if (valueType.Kind == IRTypeKind.Array)
                {
                    arrayLength = Attribute(field.Attributes, "ArrayLength")?.Int32(0) ?? 0;
                    if (arrayLength <= 0)
                    {
                        throw Error($"field '{field.Name}' is an array without a length. HLSL has no array without one: write [ArrayLength(n)] on the field.");
                    }
                    valueType = valueType.ElementType!;
                }

                FieldKind kind;
                if (IsTexture(valueType)) kind = FieldKind.Texture;
                else if (IsSampler(valueType)) kind = FieldKind.Sampler;
                else if (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null && Has(valueType.Attributes, "ConstantBuffer")) kind = FieldKind.Buffer;
                else if (HlslLayout.TryValueType(valueType, out _) || (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null)) kind = FieldKind.Constant;
                else throw Error($"field '{field.Name}' has the type '{field.Type.FullName}', which nothing of a shader can be: a field of a shader is a constant (a number, a vector, a matrix, a struct of those), a constant buffer, a texture or a sampler.");

                if (arrayLength > 0 && kind != FieldKind.Constant)
                {
                    throw Error($"field '{field.Name}' is an array of '{valueType.FullName}'. An array of a shader is an array of numbers, vectors, matrices or structs of those.");
                }

                var shaderField = new ShaderField(field, _names.Take(field.Name, type.Name + "_" + field.Name), kind) { ValueType = valueType, ArrayLength = arrayLength };
                if (kind == FieldKind.Buffer)
                {
                    IRAttribute buffer = Attribute(valueType.Attributes, "ConstantBuffer")!;
                    if (buffer.Arguments.Count > 0) shaderField.WantedSlot = buffer.Int32(0);
                }
                else if (Attribute(field.Attributes, "Slot") is { } slot)
                {
                    shaderField.WantedSlot = slot.Int32(0);
                }
                _fields.Add(field, shaderField);
                _fieldOrder.Add(shaderField);
            }
        }
        _hasLooseConstants = _fieldOrder.Any(field => field.Kind == FieldKind.Constant);
    }

    // ---------------------------------------------------------------------------------------------
    // Names
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Every name outside the functions is given out before anything is written, so that the
    /// names inside a function can keep clear of all of them. The fields of the shader came
    /// first (ClassifyFields); then its methods, those of the class itself before those of the
    /// classes it derives from, so that an override has the name and the method it overrides
    /// is "Base_Method"; then everything else of the program under "Type_Member".
    /// </summary>
    private void TakeNames()
    {
        for (int i = _chain.Count - 1; i >= 0; i--)
        {
            IRType type = _chain[i];
            var own = new HashSet<string>(StringComparer.Ordinal);
            foreach (IRMethod method in type.Methods)
            {
                if (!IsFunction(method) || method.Kind != IRMethodKind.Ordinary) continue;
                string name = HlslNames.Identifier(method.Name);

                // A second method of the same class with the name is an overload: "Name_2". One of a base class is "Base_Name".
                string otherwise = own.Contains(name) ? name : type.Name + "_" + name;
                own.Add(name);
                _functions.Add(method, new Function(method, _names.Take(name, otherwise)));
            }
        }

        foreach (IRType type in _program.Types)
        {
            if (type.Kind == IRTypeKind.Enum)
            {
                var members = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (IREnumMember member in type.EnumMembers) members[member.Name] = _names.Take(type.Name + "_" + member.Name);
                _enumNames.Add(type, members);
            }
            else if (type.Kind == IRTypeKind.Struct && type.NativeName == null)
            {
                _structNames.Add(type, _names.Take(type.Name));
            }
        }

        foreach (IRType type in _program.Types)
        {
            if (type.Kind is not (IRTypeKind.Struct or IRTypeKind.Class) || type.NativeName != null) continue;
            string prefix = type.Kind == IRTypeKind.Struct ? _structNames[type] : HlslNames.Identifier(type.Name);
            bool inChain = _chain.Contains(type);
            foreach (IRField field in type.StaticFields)
            {
                _staticNames.Add(field, inChain ? _names.Take(field.Name, prefix + "_" + field.Name) : _names.Take(prefix + "_" + field.Name));
            }
            if (inChain) continue;
            if (type.Kind == IRTypeKind.Class && !type.IsStatic) continue;
            foreach (IRMethod method in type.Methods)
            {
                if (!IsFunction(method)) continue;
                string name = method.Kind == IRMethodKind.Constructor ? "new" : HlslNames.Identifier(method.Name);
                _functions.Add(method, new Function(method, _names.Take(prefix + "_" + name)));
            }
        }
    }

    /// <summary>True for a method that is written as a function: it has a body of its own.</summary>
    private static bool IsFunction(IRMethod method)
    {
        return !method.IsExtern && !method.IsAbstract && method.Body != null && method.Kind is IRMethodKind.Ordinary or IRMethodKind.Constructor;
    }

    // ---------------------------------------------------------------------------------------------
    // Stages
    // ---------------------------------------------------------------------------------------------

    private void FindStages()
    {
        foreach (IRMethod marked in _root.Methods)
        {
            IRMethod method = _root.Implementation(marked);
            if (Has(marked.Attributes, "Vertex"))
            {
                if (_vertexMethod != null && !ReferenceEquals(_vertexMethod, method))
                {
                    throw Error($"'{_vertexMethod.Name}' and '{method.Name}' are both marked [Vertex]. A shader has one vertex function.");
                }
                _vertexMethod = method;
            }
            if (Has(marked.Attributes, "Pixel"))
            {
                if (_pixelMethod != null && !ReferenceEquals(_pixelMethod, method))
                {
                    throw Error($"'{_pixelMethod.Name}' and '{method.Name}' are both marked [Pixel]. A shader has one pixel function.");
                }
                _pixelMethod = method;
            }
        }
        if (_vertexMethod == null && _pixelMethod == null)
        {
            throw Error("it has no method marked [Vertex] and none marked [Pixel], so there is nothing to write.");
        }
        foreach (IRMethod? method in new[] { _vertexMethod, _pixelMethod })
        {
            if (method == null) continue;
            if (method.IsAbstract || method.Body == null) throw Error($"the stage function '{method.Name}' has no body in this class.");
            if (method.IsStatic || method.DeclaringType.Kind != IRTypeKind.Class) throw Error($"the stage function '{method.Name}' must be a method of the shader, not a static one.");
        }
    }

    /// <summary>Which stages read each field of the shader: what the function of the stage reaches names it.</summary>
    private void MarkStages()
    {
        Mark(_vertex, ShaderStages.Vertex);
        Mark(_pixel, ShaderStages.Pixel);
    }

    private void Mark(Function? entry, ShaderStages stage)
    {
        if (entry == null) return;
        var seen = new HashSet<Function> { entry };
        var pending = new Stack<Function>();
        pending.Push(entry);
        while (pending.Count > 0)
        {
            Function function = pending.Pop();
            foreach (ShaderField field in function.Fields)
            {
                field.Stages |= stage;

                // Before HLSL 4.0 a sampler is read where its texture is.
                if (_samplerOf.TryGetValue(field, out ShaderField? sampler)) sampler.Stages |= stage;
            }
            foreach (Function called in function.Calls)
            {
                if (seen.Add(called)) pending.Push(called);
            }
        }
    }

    // ---------------------------------------------------------------------------------------------
    // The values the class gives its fields
    // ---------------------------------------------------------------------------------------------

    private void ReadInitializers()
    {
        var values = new Dictionary<IRField, IRExpression>();
        var seen = new HashSet<IRMethod>();
        for (IRMethod? constructor = _root.Constructor; constructor?.Body != null && seen.Add(constructor);)
        {
            IRMethod? next = null;
            foreach (IRStatement statement in constructor.Body.Statements)
            {
                if (statement is not IRExpressionStatement { Expression: var expression }) continue;
                if (expression is IRAssignment { Target: IRFieldAccess { Instance: { } instance, Field: var field }, Value: var value } && IsThis(instance))
                {
                    values.TryAdd(field, value);
                }
                else if (expression is IRCall { Method: { Kind: IRMethodKind.Constructor } called, Instance: { } receiver } && IsThis(receiver))
                {
                    next = called;
                }
            }
            constructor = next;
        }

        foreach (ShaderField field in _fieldOrder)
        {
            if (!values.TryGetValue(field.Field, out IRExpression? value)) continue;
            if (value is IRDefault || value is IRLiteral { Value: null }) continue;
            if (field.Kind != FieldKind.Constant || field.ArrayLength > 0 || !HlslLayout.TryValueType(field.ValueType, out ShaderValueType type))
            {
                throw Error($"field '{field.Field.Name}' is given a value in the class. Only a constant that is a number, a vector or a matrix can have one; a program that draws with the shader sets everything else.");
            }
            var components = new List<HlslNumber>();
            if (!TryConstant(value, components) || components.Count != type.ComponentCount)
            {
                throw Error($"the value of the constant '{field.Field.Name}' is not constant. It can be made of numbers, of vectors and matrices of numbers, and of nothing that is computed when the shader runs.");
            }
            field.InitialValue = components;
            field.Initializer = Bare(new Body(this, null, null).Expression(value));
        }
    }

    /// <summary>The numbers a constant expression is made of, in the order they are written.</summary>
    private static bool TryConstant(IRExpression expression, List<HlslNumber> components)
    {
        switch (expression)
        {
            case IRLiteral literal:
                switch (literal.Value)
                {
                    case bool flag: components.Add(HlslNumber.Integer(flag ? 1 : 0)); return true;
                    case null: return false;
                    case string: return false;
                    case char: return false;
                    case float or double or decimal:
                        components.Add(HlslNumber.Real(Convert.ToDouble(literal.Value, CultureInfo.InvariantCulture)));
                        return true;
                    case ulong unsigned:
                        components.Add(HlslNumber.Unsigned(unsigned));
                        return true;
                    default:
                        components.Add(HlslNumber.Integer(Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture)));
                        return true;
                }
            case IRDefault zero:
                if (!HlslLayout.TryValueType(zero.Type, out ShaderValueType zeroType)) return false;
                for (int i = 0; i < zeroType.ComponentCount; i++) components.Add(HlslNumber.Integer(0));
                return true;
            case IRUnary { Operator: IRUnaryOperator.Negate or IRUnaryOperator.Plus } unary:
                {
                    int from = components.Count;
                    if (!TryConstant(unary.Operand, components)) return false;
                    if (unary.Operator == IRUnaryOperator.Negate)
                    {
                        for (int i = from; i < components.Count; i++) components[i] = components[i].Negated();
                    }
                    return true;
                }
            case IRCast { Kind: IRCastKind.Numeric } cast:
                {
                    int from = components.Count;
                    if (!TryConstant(cast.Operand, components)) return false;
                    if (!HlslLayout.TryValueType(cast.Type, out ShaderValueType to)) return true;
                    for (int i = from; i < components.Count; i++)
                    {
                        HlslNumber number = components[i];
                        switch (to.Scalar)
                        {
                            case ShaderScalarType.Int or ShaderScalarType.UInt:
                                if (!number.IsInteger) components[i] = HlslNumber.Real(Math.Truncate(number.Value));
                                break;
                            case ShaderScalarType.Int64 or ShaderScalarType.UInt64:
                                if (!number.IsInteger) components[i] = HlslNumber.Integer((long)Math.Truncate(number.Value));
                                break;
                            case ShaderScalarType.Float or ShaderScalarType.Double:
                                components[i] = HlslNumber.Real(number.Value);
                                break;
                        }
                    }
                    return true;
                }
            case IRCall { Method: { IsExtern: true, Kind: IRMethodKind.Constructor } constructor } call:
                return TryConstruct(constructor, call.Arguments, components);
            case IRNewObject { Constructor: { IsExtern: true } constructor } creation:
                return TryConstruct(constructor, creation.Arguments, components);
            default:
                return false;
        }
    }

    private static bool TryConstruct(IRMethod constructor, IReadOnlyList<IRExpression> arguments, List<HlslNumber> components)
    {
        if (!HlslLayout.TryValueType(constructor.DeclaringType, out ShaderValueType type)) return false;
        int from = components.Count;
        foreach (IRExpression argument in arguments)
        {
            if (!TryConstant(argument, components)) return false;
        }
        int count = components.Count - from;
        if (count == type.ComponentCount) return true;

        // "(float3)x": one number for every component.
        if (count != 1 || constructor.NativeName == null || !constructor.NativeName.StartsWith('(')) return false;
        for (int i = 1; i < type.ComponentCount; i++) components.Add(components[from]);
        return true;
    }

    // ---------------------------------------------------------------------------------------------
    // Where everything lies
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Gives every field its place: the slot of a buffer, a texture and a sampler, and for a
    /// constant where it lies (<see cref="HlslLayout"/>).
    ///
    /// HLSL 4.0 and later. The constants that are in no buffer are the buffer "$Globals" of
    /// the compiler, which takes the first slot no buffer of the program names. So that this
    /// slot is always the same, a shader that has such constants keeps slot 0 for them and
    /// numbers its constant buffers from 1; a shader without them numbers from 0.
    ///
    /// Before HLSL 4.0. There are no buffers: every constant is set by register, and the
    /// members of a constant buffer are constants in registers that follow each other. The
    /// constants the pixel function reads get the first registers, in the order they are
    /// declared, and the others follow: a pixel shader has few registers (8 in HLSL 1.x, 32
    /// in HLSL 2.0), a vertex shader many.
    /// </summary>
    private void Place()
    {
        Number(FieldKind.Texture, 0, "texture");
        if (_version.HasConstantBuffers)
        {
            Number(FieldKind.Sampler, 0, "sampler");
            foreach (ShaderField buffer in _fieldOrder.Where(field => field.Kind == FieldKind.Buffer && field.WantedSlot == 0))
            {
                if (_hasLooseConstants)
                {
                    throw Error($"constant buffer '{buffer.Name}' asks for slot 0, which the constants that are in no constant buffer have in this shader. Give the buffer another slot, or none.");
                }
            }
            Number(FieldKind.Buffer, _hasLooseConstants ? 1 : 0, "constant buffer");

            int offset = 0;
            foreach (ShaderField field in _fieldOrder)
            {
                if (field.Kind == FieldKind.Constant)
                {
                    Flatten(field, field.Name, field.ValueType, field.ArrayLength, ref offset, field.Constants, 0);
                }
                else if (field.Kind == FieldKind.Buffer)
                {
                    int inside = 0;
                    FlattenMembers(field, "", field.ValueType, ref inside, field.Constants, 0);
                    field.Size = HlslLayout.Align(inside);
                }
            }
            _constantsSize = HlslLayout.Align(offset);
            if (_api == ShaderApi.Vulkan) Bind();
        }
        else
        {
            int register = 0;
            IEnumerable<ShaderField> constants = _fieldOrder.Where(field => field.Kind is FieldKind.Constant or FieldKind.Buffer);
            foreach (ShaderField field in constants.Where(field => (field.Stages & ShaderStages.Pixel) != 0).Concat(constants.Where(field => (field.Stages & ShaderStages.Pixel) == 0)))
            {
                field.Register = register;
                int offset = register * HlslLayout.RegisterSize;
                if (field.Kind == FieldKind.Constant) Flatten(field, field.Name, field.ValueType, field.ArrayLength, ref offset, field.Constants, 0);
                else FlattenMembers(field, "", field.ValueType, ref offset, field.Constants, offset);
                field.Size = offset - (register * HlslLayout.RegisterSize);
                register = offset / HlslLayout.RegisterSize;
            }
        }

        foreach (ShaderField field in _fieldOrder)
        {
            if (field.InitialValue == null || field.Constants.Count != 1) continue;
            ShaderConstant constant = field.Constants[0];
            constant.DefaultValue = HlslLayout.Bytes(constant.Type, field.InitialValue, !_version.HasConstantBuffers);

            // For Vulkan the last column of a matrix is filled up as the others are.
            if (constant.DefaultValue.Length < constant.Size) Array.Resize(ref constant.DefaultValue, constant.Size);
            field.Constants[0] = constant;
        }
    }

    /// <summary>
    /// Vulkan. A buffer, a texture and a sampler are bound by a descriptor set and a binding in
    /// it, and a binding is one thing whatever its kind, where Direct3D counts each kind by
    /// itself (b2, t2 and s2 are three things). So each gets a binding of its own, all in one
    /// set (<see cref="DescriptorSet"/>), counted from 0 without a gap: the buffers in the
    /// order of their slots, the one of the loose constants first, which is slot 0; then the
    /// textures in the order of theirs, then the samplers. The HLSL is the same as for
    /// Direct3D, registers included: dxc is told the binding of each register when it compiles
    /// a stage (<see cref="HlslVulkanBindings"/>).
    /// </summary>
    private void Bind()
    {
        int next = 0;
        if (_hasLooseConstants) _constantsBinding = next++;
        foreach (FieldKind kind in new[] { FieldKind.Buffer, FieldKind.Texture, FieldKind.Sampler })
        {
            foreach (ShaderField field in _fieldOrder.Where(field => field.Kind == kind).OrderBy(field => field.Slot)) field.Binding = next++;
        }
    }

    /// <summary>Numbers the fields of one kind: the slots the program asked for stay, the others take the free ones in the order of declaration.</summary>
    private void Number(FieldKind kind, int first, string what)
    {
        var taken = new Dictionary<int, ShaderField>();
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind != kind || field.WantedSlot < 0) continue;
            if (taken.TryGetValue(field.WantedSlot, out ShaderField? other))
            {
                throw Error($"'{other.Name}' and '{field.Name}' both ask for {what} slot {field.WantedSlot}.");
            }
            taken.Add(field.WantedSlot, field);
            field.Slot = field.WantedSlot;
        }
        int next = first;
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind != kind || field.WantedSlot >= 0) continue;
            while (taken.ContainsKey(next)) next++;
            field.Slot = next;
            taken.Add(next, field);
        }
    }

    /// <summary>Adds the constants a field is made of. <paramref name="offset"/> is in bytes; before HLSL 4.0 it is a register times 16.</summary>
    private void Flatten(ShaderField field, string name, IRType type, int arrayLength, ref int offset, List<ShaderConstant> constants, int origin)
    {
        if (HlslLayout.TryValueType(type, out ShaderValueType value))
        {
            var constant = new ShaderConstant
            {
                Name = name,
                Type = value,
                ArrayLength = arrayLength,
                Register = -1,
                Stages = field.Stages,
                DefaultValue = Array.Empty<byte>()
            };
            if (_version.HasConstantBuffers)
            {
                int start = HasBlockLayout ? HlslLayout.PlaceInBlock(value, arrayLength, ref offset, out int size) : HlslLayout.PlaceInBuffer(value, arrayLength, ref offset, out size);
                constant.Offset = start - origin;
                constant.Size = size;
            }
            else
            {
                int registers = HlslLayout.Registers(value) * Math.Max(1, arrayLength);
                constant.Register = offset / HlslLayout.RegisterSize;
                constant.RegisterCount = registers;
                constant.Offset = offset - origin;
                constant.Size = registers * HlslLayout.RegisterSize;
                offset += constant.Size;
            }
            constants.Add(constant);
            return;
        }

        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"'{name}' has the type '{type.FullName}', which a constant cannot be made of: a constant is a number, a vector, a matrix, or a struct of those.");
        }
        if (arrayLength == 0)
        {
            FlattenMembers(field, name + ".", type, ref offset, constants, origin);
            return;
        }

        // An array of structs is its elements one after the other, each named with its index
        // ("Lights[1].Color"). From HLSL 4.0 on every element starts a register of 16 bytes, as
        // every struct does, and the last one is not filled up: what follows the array packs
        // straight after it (fxc and dxc agree). Before 4.0 the elements are registers that follow each other.
        for (int i = 0; i < arrayLength; i++)
        {
            FlattenMembers(field, name + "[" + i.ToString(CultureInfo.InvariantCulture) + "].", type, ref offset, constants, origin);
        }
    }

    private void FlattenMembers(ShaderField field, string prefix, IRType type, ref int offset, List<ShaderConstant> constants, int origin)
    {
        int alignment = HasBlockLayout ? BlockAlignment(type) : HlslLayout.RegisterSize;
        if (_version.HasConstantBuffers) offset = HlslLayout.RoundUp(offset, alignment);
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            Flatten(field, prefix + FieldName(member), memberType, length, ref offset, constants, origin);
        }

        // For Vulkan a struct is filled up to where the next one could start: nothing is packed into what is left of it.
        if (HasBlockLayout) offset = HlslLayout.RoundUp(offset, alignment);
    }

    /// <summary>The type of a member of a struct of constants, and for an array the type of its elements and how many it has.</summary>
    private IRType MemberType(IRType type, IRField member, out int length)
    {
        length = 0;
        if (member.Type.Kind != IRTypeKind.Array) return member.Type;
        length = Attribute(member.Attributes, "ArrayLength")?.Int32(0) ?? 0;
        if (length <= 0) throw Error($"field '{member.Name}' of struct '{type.Name}' is an array without a length. HLSL has no array without one: write [ArrayLength(n)] on the field.");
        return member.Type.ElementType!;
    }

    /// <summary>
    /// The buffers of a shader for Vulkan have the layout every device of Vulkan takes
    /// (std140, <see cref="HlslLayout"/>); those of Direct3D have the packing of HLSL.
    /// </summary>
    private bool HasBlockLayout => _api == ShaderApi.Vulkan;

    /// <summary>What the start of a struct is a multiple of in a buffer for Vulkan: of what its members need, and of 16 bytes at least.</summary>
    private int BlockAlignment(IRType type)
    {
        int alignment = HlslLayout.RegisterSize;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            if (HlslLayout.TryValueType(memberType, out ShaderValueType value)) alignment = Math.Max(alignment, HlslLayout.BlockAlignment(value, length > 0));
            else if (memberType.Kind == IRTypeKind.Struct && memberType.NativeName == null) alignment = Math.Max(alignment, BlockAlignment(memberType));
        }
        return alignment;
    }

    // ---------------------------------------------------------------------------------------------
    // Metadata
    // ---------------------------------------------------------------------------------------------

    /// <summary>What is saved about the shader (CS2X.Shaders).</summary>
    public ShaderMetadataDesc Metadata()
    {
        var stages = new List<ShaderStageInfo>();
        if (_vertex != null)
        {
            stages.Add(new ShaderStageInfo { Stage = ShaderStage.Vertex, EntryPoint = _vertex.Name, Profile = _version.VertexProfile, LanguageVersion = _version.VertexStandard.Version, Literals = Array.Empty<ShaderLiteral>() });
        }
        if (_pixel != null)
        {
            stages.Add(new ShaderStageInfo { Stage = ShaderStage.Pixel, EntryPoint = _pixel.Name, Profile = _version.PixelProfile, LanguageVersion = _version.PixelStandard.Version, Literals = Array.Empty<ShaderLiteral>() });
        }

        var desc = new ShaderMetadataDesc
        {
            Name = ShaderName,
            Language = "hlsl",
            LanguageVersion = _version.Name,
            Api = _api,
            ApiMajor = _apiVersion.Major,
            ApiMinor = _apiVersion.Minor,
            Stages = stages.ToArray(),
            VertexInputs = _vertexMethod != null ? Inputs(_vertexMethod, StageStruct.VertexInput) : Array.Empty<ShaderElement>(),
            VertexOutputs = _vertexMethod != null ? Outputs(_vertexMethod, StageStruct.Interstage) : _pixelMethod != null ? Inputs(_pixelMethod, StageStruct.Interstage) : Array.Empty<ShaderElement>(),
            PixelOutputs = _pixelMethod != null ? Outputs(_pixelMethod, StageStruct.PixelOutput) : Array.Empty<ShaderElement>(),
            ConstantsSlot = _version.HasConstantBuffers && _hasLooseConstants ? 0 : -1,
            ConstantsSize = _version.HasConstantBuffers ? _constantsSize : 0,
            ConstantsSet = SetOf(_constantsBinding),
            ConstantsBinding = _constantsBinding
        };

        if (HasLocations && _vertexMethod != null && _pixelMethod != null) CheckInterstage(desc.VertexOutputs, Inputs(_pixelMethod, StageStruct.Interstage));

        var loose = new List<ShaderConstant>();
        var buffers = new List<ShaderConstantBuffer>();
        var textures = new List<ShaderTextureInfo>();
        var samplers = new List<ShaderSamplerInfo>();
        foreach (ShaderField field in _fieldOrder)
        {
            switch (field.Kind)
            {
                case FieldKind.Constant:
                    foreach (ShaderConstant constant in field.Constants) loose.Add(WithStages(constant, field.Stages));
                    break;
                case FieldKind.Buffer:
                    buffers.Add(new ShaderConstantBuffer
                    {
                        Name = field.Name,
                        Slot = _version.HasConstantBuffers ? field.Slot : -1,
                        Register = _version.HasConstantBuffers ? -1 : field.Register,
                        Size = field.Size,
                        Stages = field.Stages,
                        Set = SetOf(field.Binding),
                        Binding = field.Binding,
                        Constants = field.Constants.Select(constant => WithStages(constant, field.Stages)).ToArray()
                    });
                    break;
                case FieldKind.Texture:
                    textures.Add(new ShaderTextureInfo
                    {
                        Name = field.Name,
                        Kind = field.ValueType.NativeName switch
                        {
                            "Texture3D" => ShaderTextureKind.Texture3D,
                            "TextureCube" => ShaderTextureKind.TextureCube,
                            "Texture2DArray" => ShaderTextureKind.Texture2DArray,
                            _ => ShaderTextureKind.Texture2D
                        },
                        Slot = field.Slot,
                        Stages = field.Stages,
                        Set = SetOf(field.Binding),
                        Binding = field.Binding
                    });
                    break;
                case FieldKind.Sampler:
                    if (_version.HasConstantBuffers)
                    {
                        samplers.Add(new ShaderSamplerInfo { Name = field.Name, Slot = field.Slot, Stages = field.Stages, Texture = "", Set = SetOf(field.Binding), Binding = field.Binding });
                    }
                    break;
            }
        }

        // Before HLSL 4.0 a sampler is the sampler of a texture: one entry for each texture it reads, at the slot of that texture.
        foreach (ShaderField texture in _fieldOrder)
        {
            if (texture.Kind != FieldKind.Texture || !_samplerOf.TryGetValue(texture, out ShaderField? sampler)) continue;
            samplers.Add(new ShaderSamplerInfo { Name = sampler.Name, Slot = texture.Slot, Stages = texture.Stages, Texture = texture.Name, Set = -1, Binding = -1 });
        }

        desc.Constants = loose.ToArray();
        desc.ConstantBuffers = buffers.ToArray();
        desc.Textures = textures.ToArray();
        desc.Samplers = samplers.ToArray();
        return desc;
    }

    /// <summary>The descriptor set of what has a binding, and -1 for what has none.</summary>
    private static int SetOf(int binding) => binding >= 0 ? DescriptorSet : -1;

    private static ShaderConstant WithStages(ShaderConstant constant, ShaderStages stages)
    {
        constant.Stages = stages;
        return constant;
    }

    private enum StageStruct
    {
        /// <summary>What the vertex function reads: one vertex.</summary>
        VertexInput,

        /// <summary>What the vertex function returns and the pixel function reads.</summary>
        Interstage,

        /// <summary>What the pixel function returns.</summary>
        PixelOutput
    }

    private ShaderElement[] Inputs(IRMethod method, StageStruct role)
    {
        var elements = new List<ShaderElement>();
        int location = 0;
        foreach (IRParameter parameter in method.Parameters) AddElements(parameter.Type, role, elements, ref location);
        return elements.ToArray();
    }

    private ShaderElement[] Outputs(IRMethod method, StageStruct role)
    {
        var elements = new List<ShaderElement>();
        if (role == StageStruct.PixelOutput && HlslLayout.TryValueType(method.ReturnType, out ShaderValueType color))
        {
            // A pixel function that returns the color itself.
            elements.Add(new ShaderElement { Name = "Target", Semantic = _version.HasConstantBuffers ? "SV_Target" : "COLOR", SemanticIndex = 0, Type = color, Location = HasLocations ? 0 : -1 });
        }
        else
        {
            int location = 0;
            AddElements(method.ReturnType, role, elements, ref location);
        }
        return elements.ToArray();
    }

    /// <summary>Vulkan numbers what a stage reads and writes; Direct3D goes by the semantic.</summary>
    private bool HasLocations => _api == ShaderApi.Vulkan;

    /// <summary>
    /// The location dxc gives a value of a struct a stage reads or writes, and -1 for one that
    /// has none. A color the pixel function writes is at the location of its number
    /// (SV_Target1: 1). Every other value takes the next free ones in the order of the struct:
    /// one for each row of a matrix, and two for each row of 64-bit numbers with more than two
    /// of them. A value the API keeps itself (SV_Position, SV_Depth, every other SV_ semantic)
    /// has no location.
    /// </summary>
    private int LocationOf(Semantic? semantic, ShaderValueType value, StageStruct role, ref int next)
    {
        if (!HasLocations) return -1;
        string name = semantic?.Name ?? "";
        if (role == StageStruct.PixelOutput && name.Equals("SV_Target", StringComparison.OrdinalIgnoreCase)) return semantic!.Value.Index;
        if (name.StartsWith("SV_", StringComparison.OrdinalIgnoreCase)) return -1;
        int location = next;
        next += value.Rows * (value.ScalarSize == 8 && value.Columns > 2 ? 2 : 1);
        return location;
    }

    /// <summary>
    /// Vulkan hands a value from the vertex function to the pixel function by its location,
    /// where Direct3D goes by the semantic. With one struct for both, the locations are the same.
    /// With two structs they are those of each struct, so every value the pixel function reads
    /// has to be where the vertex function writes it: anything else would be drawn with the
    /// values mixed up, and no compiler says so.
    /// </summary>
    private void CheckInterstage(ShaderElement[] written, ShaderElement[] read)
    {
        foreach (ShaderElement element in read)
        {
            if (element.Location < 0) continue;
            string semantic = element.Semantic + element.SemanticIndex.ToString(CultureInfo.InvariantCulture);
            int at = Array.FindIndex(written, each => each.Location >= 0 && each.SemanticIndex == element.SemanticIndex && each.Semantic.Equals(element.Semantic, StringComparison.OrdinalIgnoreCase));
            if (at < 0)
            {
                throw Error($"the pixel function reads '{element.Name}' ({semantic}), which the vertex function does not return.");
            }
            ShaderElement source = written[at];
            if (source.Location != element.Location || source.Type != element.Type)
            {
                throw Error($"for Vulkan the pixel function reads '{element.Name}' ({semantic}) as {element.Type} at location {element.Location}, and the vertex function returns it as {source.Type} at location {source.Location}: " +
                    "Vulkan hands a value over by its location, which is its place in the struct. Use one struct for both functions, or two with the same fields in the same order.");
            }
        }
    }

    private void AddElements(IRType type, StageStruct role, List<ShaderElement> elements, ref int location)
    {
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null) return;
        var offsets = new Dictionary<int, int>();
        foreach (IRField field in type.Fields)
        {
            if (!HlslLayout.TryValueType(field.Type, out ShaderValueType value)) continue;
            Semantic? semantic = SemanticOf(field, role == StageStruct.VertexInput);
            int stream = role == StageStruct.VertexInput ? Attribute(field.Attributes, "Stream")?.Int32(0) ?? 0 : 0;
            int offset = offsets.GetValueOrDefault(stream);
            elements.Add(new ShaderElement
            {
                Name = FieldName(field),
                Semantic = semantic?.Name ?? "",
                SemanticIndex = semantic?.Index ?? 0,
                Type = value,
                Stream = stream,
                Offset = offset,
                Location = LocationOf(semantic, value, role, ref location)
            });
            offsets[stream] = offset + (value.ComponentCount * 4);
        }
    }

    private readonly record struct Semantic(string Name, int Index, bool WritesIndex)
    {
        public override string ToString() => WritesIndex ? Name + Index.ToString(CultureInfo.InvariantCulture) : Name;
    }

    /// <summary>
    /// The semantic of a field of a struct a stage reads or writes, in the words of the version:
    /// the position the vertex function returns is SV_Position from HLSL 4.0 on and POSITION
    /// before, the color the pixel function returns SV_Target and COLOR, its depth SV_Depth and DEPTH.
    /// </summary>
    private Semantic? SemanticOf(IRField field, bool isVertexInput)
    {
        bool modern = _version.HasConstantBuffers;
        foreach (IRAttribute attribute in field.Attributes)
        {
            if (!attribute.Name.StartsWith("CS2X.", StringComparison.Ordinal)) continue;
            string name = attribute.Name.Substring(5);
            if (name.EndsWith("Attribute", StringComparison.Ordinal)) name = name.Substring(0, name.Length - 9);
            int index = attribute.Int32(0);
            switch (name)
            {
                case "Position":
                    return modern && !isVertexInput ? new Semantic("SV_Position", 0, false) : new Semantic("POSITION", index, true);
                case "Target":
                    return new Semantic(modern ? "SV_Target" : "COLOR", index, true);
                case "Depth":
                    return new Semantic(modern ? "SV_Depth" : "DEPTH", 0, false);
                case "Normal": return new Semantic("NORMAL", index, true);
                case "Tangent": return new Semantic("TANGENT", index, true);
                case "Binormal": return new Semantic("BINORMAL", index, true);
                case "TexCoord": return new Semantic("TEXCOORD", index, true);
                case "Color": return new Semantic("COLOR", index, true);
                case "BlendWeight": return new Semantic("BLENDWEIGHT", index, true);
                case "BlendIndices": return new Semantic("BLENDINDICES", index, true);
                case "Semantic":
                    if (attribute.Text(0) is not { Length: > 0 } text) return null;
                    return new Semantic(text, attribute.Int32(1), attribute.Arguments.Count > 1);
            }
        }
        return null;
    }

    // ---------------------------------------------------------------------------------------------
    // Types
    // ---------------------------------------------------------------------------------------------

    private string FieldName(IRField field)
    {
        if (field.NativeName != null) return field.NativeName;
        string name = HlslNames.Identifier(field.Name);
        return HlslNames.IsReserved(name) ? name + "_" : name;
    }

    private string TypeName(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Void:
                return "void";
            case IRTypeKind.Enum:
                return type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32 ? "uint" : "int";
            case IRTypeKind.Primitive:
                switch (type.Primitive)
                {
                    case IRPrimitive.Boolean: return "bool";
                    case IRPrimitive.Int32: return "int";
                    case IRPrimitive.UInt32: return "uint";
                    case IRPrimitive.Single: return "float";
                    case IRPrimitive.Double: return Optional("double", wide: false);
                    case IRPrimitive.Int64: return Optional("int64_t", wide: true);
                    case IRPrimitive.UInt64: return Optional("uint64_t", wide: true);
                }
                break;
            case IRTypeKind.Struct:
                if (type.NativeName == null) return StructName(type);
                if (_version.HasConstantBuffers) return type.NativeName;
                return type.NativeName switch
                {
                    "Texture2D" => "sampler2D",
                    "Texture3D" => "sampler3D",
                    "TextureCube" => "samplerCUBE",
                    "Texture2DArray" => throw Error($"a Texture2DArray is used. HLSL {_version.Name} has no texture that is an array of textures; HLSL 4.0 is the first that has."),
                    "SamplerState" => throw Error($"a sampler is used as a value. HLSL {_version.Name} has no sampler apart from its texture: a sampler can only be named where a texture is read."),
                    _ => type.NativeName
                };
        }
        throw Error($"the type '{type.FullName}' is used, which HLSL has nothing for. A shader has bool, int, uint, float, the vectors and matrices of CS2X, enums and structs of those.");
    }

    /// <summary>The name of a struct of the program, which is written the first time it is named, after the structs its fields are.</summary>
    private string StructName(IRType type)
    {
        if (!_structNames.TryGetValue(type, out string? name)) throw Error($"the struct '{type.FullName}' is not part of the program.");
        if (!_writtenStructs.Add(type)) return name;

        bool isVertexInput = Has(type.Attributes, "VertexIn") && !Has(type.Attributes, "VertexOutPixelIn");
        var text = new StringBuilder();
        text.Append("struct ").Append(name).Append("\n{\n");
        foreach (IRField field in type.Fields)
        {
            IRType fieldType = field.Type;
            string length = "";
            if (fieldType.Kind == IRTypeKind.Array)
            {
                int count = Attribute(field.Attributes, "ArrayLength")?.Int32(0) ?? 0;
                if (count <= 0) throw Error($"field '{field.Name}' of struct '{type.Name}' is an array without a length. HLSL has no array without one: write [ArrayLength(n)] on the field.");
                length = "[" + count.ToString(CultureInfo.InvariantCulture) + "]";
                fieldType = fieldType.ElementType!;
            }
            text.Append("    ").Append(TypeName(fieldType)).Append(' ').Append(FieldName(field)).Append(length);
            if (SemanticOf(field, isVertexInput) is { } semantic) text.Append(" : ").Append(semantic.ToString());
            text.Append(";\n");
        }
        if (type.Fields.Count == 0) throw Error($"struct '{type.Name}' has no fields. HLSL has no struct without one.");
        text.Append("};\n");
        _structs.Add(text.ToString());
        return name;
    }

    private string EnumMember(IRType type, object value)
    {
        long number = Convert.ToInt64(value, CultureInfo.InvariantCulture);
        foreach (IREnumMember member in type.EnumMembers)
        {
            if (Convert.ToInt64(member.Value, CultureInfo.InvariantCulture) != number) continue;
            if (!_usedEnums.Contains(type)) _usedEnums.Add(type);
            return _enumNames[type][member.Name];
        }

        // A value no member has (flags that are combined): the number.
        return number < 0 ? "(" + number.ToString(CultureInfo.InvariantCulture) + ")" : number.ToString(CultureInfo.InvariantCulture);
    }

    // ---------------------------------------------------------------------------------------------
    // The file
    // ---------------------------------------------------------------------------------------------

    private string Assemble()
    {
        // The declarations name the structs of the constant buffers, so they are made before the structs are written out.
        string declarations = Declarations();

        var text = new StringBuilder();
        text.Append("// ").Append(ShaderName).Append(": HLSL ").Append(_version.Words).Append(", written by CS2X from the class ").Append(_root.Type.FullName).Append(".\n");
        if (_vertex != null) text.Append("// Vertex function: ").Append(_vertex.Name).Append(" (").Append(_version.VertexProfile).Append(").\n");
        if (_pixel != null) text.Append("// Pixel function: ").Append(_pixel.Name).Append(" (").Append(_version.PixelProfile).Append(").\n");

        if (_hasLoopThatRunsOnce && !_version.UsesDxc)
        {
            // A switch that leaves a section before its end is written as "do { } while (false)", which
            // "break" leaves. fxc says of every such loop that it runs once (X3557), which is what it is for.
            text.Append("\n#pragma warning(disable : 3557)\n");
        }

        foreach (IRType type in _usedEnums)
        {
            text.Append('\n');
            foreach (IREnumMember member in type.EnumMembers)
            {
                long value = Convert.ToInt64(member.Value, CultureInfo.InvariantCulture);
                text.Append("#define ").Append(_enumNames[type][member.Name]).Append(' ');
                text.Append(value < 0 ? "(" + value.ToString(CultureInfo.InvariantCulture) + ")" : value.ToString(CultureInfo.InvariantCulture)).Append('\n');
            }
        }
        foreach (string each in _structs) text.Append('\n').Append(each);
        if (declarations.Length > 0) text.Append('\n').Append(declarations);
        foreach (string item in _items) text.Append('\n').Append(item);
        return text.ToString();
    }

    /// <summary>
    /// What a program gives the shader, in the order of the fields. The file is written to be
    /// read: a blank line stands between the constants, a constant buffer, and the textures with
    /// their samplers, as it stands between structs and between functions.
    /// </summary>
    private string Declarations()
    {
        var text = new StringBuilder();
        bool modern = _version.HasConstantBuffers;
        int previous = -1;
        foreach (ShaderField field in _fieldOrder)
        {
            // 0: a constant, one line. 1: a constant buffer, a block of its own. 2: a texture or a sampler, one line.
            int group = field.Kind switch
            {
                FieldKind.Buffer => modern ? 1 : 0,
                FieldKind.Texture => 2,
                FieldKind.Sampler => 2,
                _ => 0
            };
            if (field.Kind == FieldKind.Sampler && !modern) continue;
            if (previous >= 0 && (group != previous || group == 1)) text.Append('\n');
            previous = group;

            string length = field.ArrayLength > 0 ? "[" + field.ArrayLength.ToString(CultureInfo.InvariantCulture) + "]" : "";
            string initializer = field.Initializer != null && _version.HasConstantInitializers ? " = " + field.Initializer : "";
            switch (field.Kind)
            {
                case FieldKind.Constant:
                    text.Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(length);
                    if (!modern) text.Append(" : register(c").Append(field.Register).Append(')');
                    text.Append(initializer).Append(";\n");
                    break;
                case FieldKind.Buffer:
                    if (modern)
                    {
                        text.Append("cbuffer ").Append(field.Name).Append(" : register(b").Append(field.Slot).Append(")\n{\n    ");
                        text.Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(";\n};\n");
                    }
                    else
                    {
                        text.Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(" : register(c").Append(field.Register).Append(");\n");
                    }
                    break;
                case FieldKind.Texture:
                    text.Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(" : register(").Append(modern ? 't' : 's').Append(field.Slot).Append(");\n");
                    break;
                case FieldKind.Sampler:
                    // Before HLSL 4.0 the texture is its own sampler; the sampler of the program is only a name in the metadata.
                    if (modern) text.Append("SamplerState ").Append(field.Name).Append(" : register(s").Append(field.Slot).Append(");\n");
                    break;
            }
        }
        return text.ToString();
    }

    /// <summary>Takes the parentheses off an expression that stands by itself: "(a + b)" as a statement, an argument or a condition is "a + b".</summary>
    private static string Bare(string text)
    {
        if (text.Length < 2 || text[0] != '(' || text[text.Length - 1] != ')') return text;
        int depth = 0;
        for (int i = 0; i < text.Length - 1; i++)
        {
            if (text[i] == '(') depth++;
            else if (text[i] == ')') depth--;
            if (depth == 0) return text;
        }
        return text.Substring(1, text.Length - 2);
    }

    private static bool IsThis(IRExpression expression)
    {
        while (expression is IRCast { Kind: IRCastKind.Upcast } cast) expression = cast.Operand;
        return expression is IRThis;
    }
}
