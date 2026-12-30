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
        Sampler,

        /// <summary>A buffer of elements: StructuredBuffer, and RWStructuredBuffer (<see cref="ShaderField.Writes"/>).</summary>
        Elements,

        /// <summary>A texture the shader writes: RWTexture2D, RWTexture3D, RWTexture2DArray.</summary>
        Image,

        /// <summary>The scene a shader traces rays in: RaytracingAccelerationStructure.</summary>
        Scene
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

        /// <summary>
        /// The register of a buffer (b), a texture (t; s before HLSL 4.0) or a sampler (s). A
        /// buffer of elements that is read has a t register as a texture has, and what a shader
        /// writes (a buffer of elements, a texture) a u register.
        /// </summary>
        public int Slot { get; set; } = -1;

        /// <summary>The type of an element of a buffer of elements, and of a texel of a texture that is written.</summary>
        public IRType? ElementType { get; set; }

        /// <summary>True for what the shader writes: RWStructuredBuffer, and every texture that is written.</summary>
        public bool Writes { get; set; }

        /// <summary>What a texel of a texture that is written is.</summary>
        public ShaderTextureFormat Format { get; set; }

        /// <summary>Whether a function of the shader reads an element or a texel of it.</summary>
        public bool IsRead { get; set; }

        /// <summary>Whether a function of the shader writes an element or a texel of it.</summary>
        public bool IsStored { get; set; }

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

        /// <summary>The functions of the stages of ray tracing this one calls, by their names in C# (TraceRay, HitKind).</summary>
        public HashSet<string> RayCalls { get; } = new(StringComparer.Ordinal);

        /// <summary>The structs this one reports hits with (ReportHit).</summary>
        public HashSet<IRType> Reports { get; } = new();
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
    private Function? _compute;
    private Function? _geometry;
    private Function? _hull;
    private Function? _patchConstant;
    private Function? _domain;
    private IRMethod? _vertexMethod;
    private IRMethod? _pixelMethod;
    private IRMethod? _computeMethod;

    /// <summary>The method that is marked [Compute], which is the compute function or what it overrides: its attribute has the threads of a group.</summary>
    private IRMethod? _computeMarked;

    /// <summary>The threads of one group of the compute function, in each of three directions.</summary>
    private readonly int[] _groupSize = new int[3];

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
        if (_patchConstantMethod != null) _patchConstant = Require(_patchConstantMethod);
        if (_hullMethod != null) _hull = Require(_hullMethod);
        if (_domainMethod != null) _domain = Require(_domainMethod);
        if (_geometryMethod != null) _geometry = Require(_geometryMethod);
        if (_amplificationMethod != null) _amplification = Require(_amplificationMethod);
        if (_meshMethod != null) _mesh = Require(_meshMethod);
        if (_pixelMethod != null) _pixel = Require(_pixelMethod);
        if (_computeMethod != null) _compute = Require(_computeMethod);
        foreach (RayFunction function in _rayFunctions) function.Function = Require(function.Method);
        foreach (NodeFunction node in _nodes) node.Function = Require(node.Method);

        MarkStages();
        if (IsRayTracing) CheckRayTracing();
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

    /// <summary>A buffer of elements of the core library: StructuredBuffer&lt;T&gt;, RWStructuredBuffer&lt;T&gt;.</summary>
    private static bool IsElements(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "StructuredBuffer" or "RWStructuredBuffer";

    /// <summary>What a geometry function writes its vertices to: PointStream&lt;T&gt;, LineStream&lt;T&gt;, TriangleStream&lt;T&gt;.</summary>
    private static bool IsStream(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "PointStream" or "LineStream" or "TriangleStream";

    /// <summary>The scene a shader traces rays in: RaytracingAccelerationStructure.</summary>
    private static bool IsScene(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "RaytracingAccelerationStructure";

    /// <summary>A ray a function traces itself: RayQuery.</summary>
    private static bool IsRayQuery(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName != null && type.NativeName.StartsWith("RayQuery<", StringComparison.Ordinal);

    /// <summary>
    /// A shader traces a ray itself (a field that is a scene, a local that is a ray query):
    /// HLSL 6.5 is the first with RayQuery, and a device traces rays only where it has the
    /// feature, so the build names the extension of its graphics API. dxc writes a ray query
    /// for every Vulkan without a word; the extension of Vulkan asks for the SPIR-V of
    /// Vulkan 1.2, so an older one is refused here.
    /// </summary>
    private void RequireRayQuery(string what)
    {
        if (!_version.IsAtLeast(6, 5))
        {
            throw Error($"{what}. HLSL {_version.Name} traces no rays: HLSL 6.5 is the first with ray queries.");
        }
        if (_api == ShaderApi.Vulkan)
        {
            if (_apiVersion.Major == 1 && _apiVersion.Minor < 2)
            {
                throw Error($"{what}, and the build is for Vulkan {_apiVersion.Major}.{_apiVersion.Minor}. A ray query is built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_query asks for (--target vulkan-1.2).");
            }
            if (!_extensions.Contains(HlslExtensions.VulkanRayQuery))
            {
                throw Error($"{what}. Vulkan traces a ray in a function only on a device that has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure, which not all graphics hardware has. To build it, {HlslExtensions.Hint(HlslExtensions.VulkanRayQuery)}");
            }
        }
        else
        {
            if (_apiVersion.Major != 12)
            {
                throw Error($"{what}, and the build is for Direct3D {_apiVersion.Major}. Direct3D 12 is the first that traces rays (--target d3d-12).");
            }
            if (!_extensions.Contains(HlslExtensions.Direct3DRayTracing))
            {
                throw Error($"{what}. Direct3D 12 traces a ray in a function only on a device with DirectX Raytracing 1.1 (RaytracingTier of D3D12_FEATURE_D3D12_OPTIONS5 is D3D12_RAYTRACING_TIER_1_1 or more), which not all graphics hardware has. To build it, {HlslExtensions.Hint(HlslExtensions.Direct3DRayTracing)}");
            }
        }
    }

    /// <summary>A texture of the core library that is written: RWTexture2D&lt;T&gt; and the like.</summary>
    private static bool IsImage(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "RWTexture2D" or "RWTexture3D" or "RWTexture2DArray";

    /// <summary>
    /// The format a texture that is written has by the type of its texels, which is the one
    /// dxc gives it for Vulkan: four numbers of 32 bits for a vector of four, one for a number.
    /// </summary>
    private static ShaderTextureFormat DefaultFormat(ShaderValueType texel) => texel.Scalar switch
    {
        ShaderScalarType.Int => texel.IsScalar ? ShaderTextureFormat.R32Int : ShaderTextureFormat.Rgba32Int,
        ShaderScalarType.UInt => texel.IsScalar ? ShaderTextureFormat.R32UInt : ShaderTextureFormat.Rgba32UInt,
        _ => texel.IsScalar ? ShaderTextureFormat.R32Float : ShaderTextureFormat.Rgba32Float
    };

    /// <summary>The kind of number a texel of a format is to a shader, and whether it is one number.</summary>
    private static (ShaderScalarType Scalar, bool IsOne) FormatClass(ShaderTextureFormat format) => format switch
    {
        ShaderTextureFormat.R32Float => (ShaderScalarType.Float, true),
        ShaderTextureFormat.R32Int => (ShaderScalarType.Int, true),
        ShaderTextureFormat.R32UInt => (ShaderScalarType.UInt, true),
        ShaderTextureFormat.Rgba32Int or ShaderTextureFormat.Rgba16Int or ShaderTextureFormat.Rgba8Int => (ShaderScalarType.Int, false),
        ShaderTextureFormat.Rgba32UInt or ShaderTextureFormat.Rgba16UInt or ShaderTextureFormat.Rgba8UInt => (ShaderScalarType.UInt, false),
        _ => (ShaderScalarType.Float, false)
    };

    /// <summary>The name of a format in "[[vk::image_format]]", which is its name in GLSL.</summary>
    private static string VulkanFormatName(ShaderTextureFormat format) => format switch
    {
        ShaderTextureFormat.Rgba32Float => "rgba32f",
        ShaderTextureFormat.Rgba16Float => "rgba16f",
        ShaderTextureFormat.R32Float => "r32f",
        ShaderTextureFormat.Rgba8Unorm => "rgba8",
        ShaderTextureFormat.Rgba8Snorm => "rgba8snorm",
        ShaderTextureFormat.Rgba32Int => "rgba32i",
        ShaderTextureFormat.Rgba16Int => "rgba16i",
        ShaderTextureFormat.Rgba8Int => "rgba8i",
        ShaderTextureFormat.R32Int => "r32i",
        ShaderTextureFormat.Rgba32UInt => "rgba32ui",
        ShaderTextureFormat.Rgba16UInt => "rgba16ui",
        ShaderTextureFormat.Rgba8UInt => "rgba8ui",
        _ => "r32ui"
    };

    /// <summary>
    /// A buffer of elements or a texture that is written: the type of its elements, which the
    /// type of the field names, and for a texture the format of a texel.
    /// </summary>
    private void ClassifyResource(ShaderField shaderField, IRField field, IRType type)
    {
        if (!_version.IsAtLeast(5, 0))
        {
            throw Error($"field '{field.Name}' is a {(shaderField.Kind == FieldKind.Image ? "texture that is written" : "buffer of elements")} ({type.NativeName}). HLSL {_version.Name} has none: HLSL 5.0 is the first that has.");
        }
        IRType element = type.TypeArguments[0];
        shaderField.ElementType = element;
        shaderField.Writes = type.NativeName != "StructuredBuffer";
        if (shaderField.Kind == FieldKind.Elements)
        {
            if (!HlslLayout.TryValueType(element, out _) && !(element.Kind == IRTypeKind.Struct && element.NativeName == null))
            {
                throw Error($"field '{field.Name}' is a buffer of '{element.FullName}', which an element cannot be: an element is a number, a vector, a matrix, or a struct of those.");
            }
            if (Attribute(field.Attributes, "Format") != null) throw Error($"field '{field.Name}' is a buffer of elements and has [Format], which is for a texture that is written.");
            return;
        }

        if (!HlslLayout.TryValueType(element, out ShaderValueType texel) || texel.IsMatrix || !(texel.IsScalar || texel.Columns == 4)
            || texel.Scalar is not (ShaderScalarType.Float or ShaderScalarType.Int or ShaderScalarType.UInt) || element.Kind == IRTypeKind.Enum)
        {
            throw Error($"field '{field.Name}' is a texture of '{element.FullName}', which a texel cannot be: a texel of a texture that is written is Float4, Int4 or UInt4, or float, int or uint for a texture of one number.");
        }
        shaderField.Format = DefaultFormat(texel);
        if (Attribute(field.Attributes, "Format") is { } format)
        {
            var wanted = (ShaderTextureFormat)format.Int32(0);
            (ShaderScalarType scalar, bool isOne) = FormatClass(wanted);
            if (wanted < ShaderTextureFormat.Rgba32Float || wanted > ShaderTextureFormat.R32UInt || scalar != texel.Scalar || isOne != texel.IsScalar)
            {
                throw Error($"field '{field.Name}' is a texture of '{element.Name}' and has the format {wanted}, which is not a format of that type: the format has to hold what a texel is to the shader, floats for Float4 and float, signed integers for Int4 and int, unsigned ones for UInt4 and uint, four numbers for a vector and one for a number.");
            }
            shaderField.Format = wanted;
        }
    }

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
                else if (IsElements(valueType)) kind = FieldKind.Elements;
                else if (IsImage(valueType)) kind = FieldKind.Image;
                else if (IsScene(valueType)) kind = FieldKind.Scene;
                else if (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null && Has(valueType.Attributes, "ConstantBuffer")) kind = FieldKind.Buffer;
                else if (HlslLayout.TryValueType(valueType, out _) || (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null)) kind = FieldKind.Constant;
                else throw Error($"field '{field.Name}' has the type '{field.Type.FullName}', which nothing of a shader can be: a field of a shader is a constant (a number, a vector, a matrix, a struct of those), a constant buffer, a texture, a sampler, a buffer of elements, a texture that is written or the scene rays are traced in.");

                if (arrayLength > 0 && kind != FieldKind.Constant)
                {
                    throw Error($"field '{field.Name}' is an array of '{valueType.FullName}'. An array of a shader is an array of numbers, vectors, matrices or structs of those.");
                }

                var shaderField = new ShaderField(field, _names.Take(field.Name, type.Name + "_" + field.Name), kind) { ValueType = valueType, ArrayLength = arrayLength };
                if (kind is FieldKind.Elements or FieldKind.Image) ClassifyResource(shaderField, field, valueType);
                // A scene is for a ray a function traces itself, or for the stages of ray tracing: which is known once the stages are.
                if (kind == FieldKind.Scene) _sceneFields.Add($"field '{field.Name}' is a scene that rays are traced in (RaytracingAccelerationStructure)");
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
            if (Has(marked.Attributes, "Compute"))
            {
                if (_computeMethod != null && !ReferenceEquals(_computeMethod, method))
                {
                    throw Error($"'{_computeMethod.Name}' and '{method.Name}' are both marked [Compute]. A shader has one compute function.");
                }
                _computeMethod = method;
                _computeMarked = marked;
            }
            if (Has(marked.Attributes, "Geometry"))
            {
                if (_geometryMethod != null && !ReferenceEquals(_geometryMethod, method))
                {
                    throw Error($"'{_geometryMethod.Name}' and '{method.Name}' are both marked [Geometry]. A shader has one geometry function.");
                }
                _geometryMethod = method;
                _geometryMarked = marked;
            }
            if (Has(marked.Attributes, "Hull"))
            {
                if (_hullMethod != null && !ReferenceEquals(_hullMethod, method))
                {
                    throw Error($"'{_hullMethod.Name}' and '{method.Name}' are both marked [Hull]. A shader has one hull function.");
                }
                _hullMethod = method;
                _hullMarked = marked;
            }
            if (Has(marked.Attributes, "PatchConstant"))
            {
                if (_patchConstantMethod != null && !ReferenceEquals(_patchConstantMethod, method))
                {
                    throw Error($"'{_patchConstantMethod.Name}' and '{method.Name}' are both marked [PatchConstant]. A shader has one patch constant function.");
                }
                _patchConstantMethod = method;
                _patchConstantMarked = marked;
            }
            if (Has(marked.Attributes, "Domain"))
            {
                if (_domainMethod != null && !ReferenceEquals(_domainMethod, method))
                {
                    throw Error($"'{_domainMethod.Name}' and '{method.Name}' are both marked [Domain]. A shader has one domain function.");
                }
                _domainMethod = method;
                _domainMarked = marked;
            }
            if (Has(marked.Attributes, "Mesh"))
            {
                if (_meshMethod != null && !ReferenceEquals(_meshMethod, method))
                {
                    throw Error($"'{_meshMethod.Name}' and '{method.Name}' are both marked [Mesh]. A shader has one mesh function.");
                }
                _meshMethod = method;
                _meshMarked = marked;
            }
            if (Has(marked.Attributes, "Amplification"))
            {
                if (_amplificationMethod != null && !ReferenceEquals(_amplificationMethod, method))
                {
                    throw Error($"'{_amplificationMethod.Name}' and '{method.Name}' are both marked [Amplification]. A shader has one amplification function.");
                }
                _amplificationMethod = method;
                _amplificationMarked = marked;
            }
            FindRayFunction(marked, method);
            FindNode(marked, method);
        }
        if (IsWorkGraph)
        {
            IRMethod? other = _vertexMethod ?? _pixelMethod ?? _computeMethod ?? _geometryMethod ?? _hullMethod ?? _patchConstantMethod ?? _domainMethod ?? _meshMethod ?? _amplificationMethod ?? _rayFunctions.FirstOrDefault()?.Method;
            if (other != null)
            {
                throw Error($"it has a node of a work graph ('{_nodes[0].Method.Name}') and '{other.Name}', the function of another stage. A work graph is a pipeline by itself: write its nodes in a shader of their own.");
            }
            foreach (NodeFunction node in _nodes)
            {
                if (node.Method.IsAbstract || node.Method.Body == null) throw Error($"the node '{node.Method.Name}' has no body in this class.");
                if (node.Method.IsStatic || node.Method.DeclaringType.Kind != IRTypeKind.Class) throw Error($"the node '{node.Method.Name}' must be a method of the shader, not a static one.");
            }
            ReadWorkGraph();
            return;
        }
        if (IsRayTracing)
        {
            IRMethod? other = _vertexMethod ?? _pixelMethod ?? _computeMethod ?? _geometryMethod ?? _hullMethod ?? _patchConstantMethod ?? _domainMethod ?? _meshMethod ?? _amplificationMethod;
            if (other != null)
            {
                RayFunction first = _rayFunctions[0];
                throw Error($"it has {A(first.Words)} ('{first.Method.Name}') and '{other.Name}', the function of another stage. The stages of ray tracing are a pipeline by themselves: write them in a shader of their own.");
            }
            foreach (RayFunction function in _rayFunctions)
            {
                if (function.Method.IsAbstract || function.Method.Body == null) throw Error($"the stage function '{function.Method.Name}' has no body in this class.");
                if (function.Method.IsStatic || function.Method.DeclaringType.Kind != IRTypeKind.Class) throw Error($"the stage function '{function.Method.Name}' must be a method of the shader, not a static one.");
            }
            ReadRayTracing();
            return;
        }
        foreach (string scene in _sceneFields) RequireRayQuery(scene);
        if (_vertexMethod == null && _pixelMethod == null && _computeMethod == null && _meshMethod == null)
        {
            throw Error("it has no method marked [Vertex], [Pixel], [Compute] or [Mesh] and no function of a stage of ray tracing, so there is nothing to write.");
        }
        if (_amplificationMethod != null && _meshMethod == null)
        {
            throw Error($"it has an amplification function ('{_amplificationMethod.Name}') and no mesh function. An amplification function says how many groups of the mesh function of its shader run: write that function in the shader too ([Mesh]).");
        }
        if (_meshMethod != null && (_vertexMethod != null || _computeMethod != null || _geometryMethod != null || _hullMethod != null || _patchConstantMethod != null || _domainMethod != null))
        {
            IRMethod other = (_vertexMethod ?? _computeMethod ?? _geometryMethod ?? _hullMethod ?? _patchConstantMethod ?? _domainMethod)!;
            throw Error($"it has a mesh function ('{_meshMethod.Name}') and '{other.Name}', the function of another stage. A mesh function stands in place of everything in front of the pixel function: a shader with one has an amplification function and a pixel function beside it, and nothing else.");
        }
        if (_computeMethod != null && (_vertexMethod != null || _pixelMethod != null))
        {
            throw Error($"it has a compute function ('{_computeMethod.Name}') and a vertex or a pixel function. A compute function draws nothing and is a pipeline by itself: write it in a shader of its own.");
        }
        if (_geometryMethod != null && _vertexMethod == null)
        {
            throw Error($"it has a geometry function ('{_geometryMethod.Name}') and no vertex function. A geometry function reads the vertices the vertex function of its shader returns: write that function in the shader too.");
        }
        if (_hullMethod != null || _patchConstantMethod != null || _domainMethod != null)
        {
            if (_computeMethod != null)
            {
                throw Error($"it has a compute function ('{_computeMethod.Name}') and functions of the tessellation stages. A compute function draws nothing and is a pipeline by itself: write it in a shader of its own.");
            }
            if (_hullMethod == null || _patchConstantMethod == null || _domainMethod == null)
            {
                string missing = _hullMethod == null ? "no hull function ([Hull])" : _patchConstantMethod == null ? "no patch constant function ([PatchConstant])" : "no domain function ([Domain])";
                throw Error($"it has {missing}. A shader that tessellates has the three together: the hull function returns the control points of a patch, the patch constant function its tessellation factors, and the domain function the vertices.");
            }
            if (_vertexMethod == null)
            {
                throw Error($"it has a hull function ('{_hullMethod.Name}') and no vertex function. A hull function reads the control points the vertex function of its shader returns: write that function in the shader too.");
            }
        }
        foreach (IRMethod? method in new[] { _vertexMethod, _pixelMethod, _computeMethod, _geometryMethod, _hullMethod, _patchConstantMethod, _domainMethod, _meshMethod, _amplificationMethod })
        {
            if (method == null) continue;
            if (method.IsAbstract || method.Body == null) throw Error($"the stage function '{method.Name}' has no body in this class.");
            if (method.IsStatic || method.DeclaringType.Kind != IRTypeKind.Class) throw Error($"the stage function '{method.Name}' must be a method of the shader, not a static one.");
        }
        if (_computeMethod != null) ReadCompute(_computeMethod);
        if (_hullMethod != null) ReadTessellation();
        if (_geometryMethod != null) ReadGeometry(_geometryMethod);
        if (_meshMethod != null) ReadMesh();
    }

    // ---- Tessellation: the hull function, the patch constant function and the domain function ----

    private IRMethod? _hullMethod;

    /// <summary>The method that is marked [Hull], which an override need not repeat the attributes of.</summary>
    private IRMethod? _hullMarked;

    private IRMethod? _patchConstantMethod;

    private IRMethod? _patchConstantMarked;

    private IRMethod? _domainMethod;

    private IRMethod? _domainMarked;

    /// <summary>The shape of the patch, which the domain function says: 1 a triangle, 2 a quad, 3 an isoline (CS2X.PatchDomain, ShaderPatchDomain).</summary>
    private int _patchDomain;

    /// <summary>How the edges of the patch are divided, which the hull function says (CS2X.Partitioning, ShaderPartitioning).</summary>
    private int _partitioning;

    /// <summary>What the patch is tessellated into, which the hull function says: 1 points, 2 lines, 3 triangles that go clockwise, 4 triangles that go the other way (CS2X.OutputTopology).</summary>
    private int _outputTopology;

    /// <summary>The control points the patch has when the hull function is given it, and when it leaves it.</summary>
    private int _inputControlPoints;

    private int _outputControlPoints;

    /// <summary>The most control points a patch has in Direct3D and in Vulkan (maxTessellationPatchSize).</summary>
    private const int MostControlPoints = 32;

    /// <summary>What a parameter of a function of the tessellation stages is.</summary>
    private enum PatchValue
    {
        /// <summary>The control points of the patch: an array.</summary>
        ControlPoints,

        /// <summary>The number of the control point a hull function returns.</summary>
        OutputControlPointId,

        /// <summary>The number of the patch.</summary>
        PrimitiveId,

        /// <summary>Where in the patch a domain function makes its vertex.</summary>
        DomainLocation,

        /// <summary>What the patch constant function returned.</summary>
        Constants
    }

    private readonly Dictionary<IRParameter, PatchValue> _patchValues = new();

    /// <summary>The parameters that are the control points of a patch: how many they are, and whether they are what the hull function returned.</summary>
    private readonly Dictionary<IRParameter, (int Count, bool Returned)> _patches = new();

    /// <summary>The attributes of a parameter of a stage function: an override need not repeat those of what it overrides.</summary>
    private static IReadOnlyList<IRAttribute> AttributesOf(IRParameter parameter, IRMethod? marked)
    {
        if (parameter.Attributes.Count == 0 && marked != null && parameter.Index < marked.Parameters.Count) return marked.Parameters[parameter.Index].Attributes;
        return parameter.Attributes;
    }

    private static string DomainWord(int domain) => domain switch { 1 => "tri", 2 => "quad", _ => "isoline" };

    private static string DomainName(int domain) => domain switch { 1 => "a triangle", 2 => "a quad", _ => "an isoline" };

    private static string PartitioningWord(int partitioning) => partitioning switch { 1 => "integer", 2 => "fractional_even", 3 => "fractional_odd", _ => "pow2" };

    private static string TopologyWord(int topology) => topology switch { 1 => "point", 2 => "line", 3 => "triangle_cw", _ => "triangle_ccw" };

    /// <summary>The parameters of a function of the tessellation stages, each with what it is, and the control points among them (or null).</summary>
    private IRParameter? ReadPatchParameters(IRMethod method, IRMethod? marked, string words, IRType controlPoint, string source, bool isHull, bool isDomain, out int controlPoints)
    {
        IRParameter? patch = null;
        controlPoints = 0;
        var seen = new HashSet<PatchValue>();
        foreach (IRParameter parameter in method.Parameters)
        {
            IReadOnlyList<IRAttribute> attributes = AttributesOf(parameter, marked);
            PatchValue value;
            if (parameter.Type.Kind == IRTypeKind.Array)
            {
                value = PatchValue.ControlPoints;
                int count = Attribute(attributes, "ArrayLength")?.Int32(0) ?? 0;
                if (parameter.RefKind != IRRefKind.None || count < 1 || count > MostControlPoints)
                {
                    throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is the control points it reads: an array that is passed by value and says how many a patch has by its length, [ArrayLength(n)] with n from 1 to {MostControlPoints}.");
                }
                if (!ReferenceEquals(parameter.Type.ElementType, controlPoint))
                {
                    throw Error($"the {words} '{method.Name}' reads control points of '{parameter.Type.ElementType?.Name}', and the {source} returns '{controlPoint.Name}'. The {words} reads the control points as the {source} returns them: the array is one of that struct.");
                }
                patch = parameter;
                controlPoints = count;
            }
            else if (isHull && Has(attributes, "OutputControlPointId"))
            {
                value = PatchValue.OutputControlPointId;
                if (!IsUInt(parameter)) throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is [OutputControlPointId], which is one uint that is passed by value.");
            }
            else if (Has(attributes, "PrimitiveId"))
            {
                value = PatchValue.PrimitiveId;
                if (!IsUInt(parameter)) throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is [PrimitiveId], which is one uint that is passed by value.");
            }
            else if (isDomain && Has(attributes, "DomainLocation"))
            {
                value = PatchValue.DomainLocation;
                bool right = parameter.RefKind == IRRefKind.None && HlslLayout.TryValueType(parameter.Type, out ShaderValueType place) && place.Scalar == ShaderScalarType.Float && !place.IsMatrix && place.Columns == (_patchDomain == 1 ? 3 : 2);
                if (!right) throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is [DomainLocation], where in the patch the vertex is: in {DomainName(_patchDomain)} a {(_patchDomain == 1 ? "Float3" : "Float2")} that is passed by value.");
            }
            else if (isDomain && parameter.Type.Kind == IRTypeKind.Struct && Has(parameter.Type.Attributes, "PatchConstant"))
            {
                value = PatchValue.Constants;
                if (parameter.RefKind != IRRefKind.None || !ReferenceEquals(parameter.Type, _patchConstantMethod!.ReturnType))
                {
                    throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is what the patch constant function returned: the struct '{_patchConstantMethod!.ReturnType.Name}' that '{_patchConstantMethod.Name}' returns, passed by value.");
                }
            }
            else
            {
                throw Error($"parameter '{parameter.Name}' of the {words} '{method.Name}' is nothing a {words} is given: {(isHull ? "the control points it reads (an array with [ArrayLength]), a uint marked [OutputControlPointId] or a uint marked [PrimitiveId]" : isDomain ? "where in the patch the vertex is ([DomainLocation]), the control points (an array with [ArrayLength]), what the patch constant function returned or a uint marked [PrimitiveId]" : "the control points it reads (an array with [ArrayLength]) or a uint marked [PrimitiveId]")}.");
            }
            if (!seen.Add(value)) throw Error($"more than one parameter of the {words} '{method.Name}' is {(value == PatchValue.ControlPoints ? "an array of control points" : value == PatchValue.Constants ? "what the patch constant function returned" : "[" + value + "]")}.");
            _patchValues[parameter] = value;
            if (value == PatchValue.ControlPoints) _patches[parameter] = (controlPoints, isDomain);
        }

        // What the function overrides takes the same: "base.Hull(patch, index)" is a function of its own.
        if (method.VirtualSlot >= 0)
        {
            foreach (IRType type in _chain)
            {
                foreach (IRMethod overridden in type.Methods)
                {
                    if (ReferenceEquals(overridden, method) || overridden.VirtualSlot != method.VirtualSlot || overridden.IsStatic || overridden.Parameters.Count != method.Parameters.Count) continue;
                    for (int i = 0; i < method.Parameters.Count; i++)
                    {
                        _patchValues[overridden.Parameters[i]] = _patchValues[method.Parameters[i]];
                        if (_patches.TryGetValue(method.Parameters[i], out (int Count, bool Returned) points)) _patches[overridden.Parameters[i]] = points;
                    }
                }
            }
        }
        return patch;
    }

    private static bool IsUInt(IRParameter parameter) => parameter.RefKind == IRRefKind.None && parameter.Type.Kind == IRTypeKind.Primitive && parameter.Type.Primitive == IRPrimitive.UInt32;

    /// <summary>
    /// The three functions of a shader that tessellates: the version has them (HLSL 5.0 is
    /// the language of Direct3D 11, the first that tessellates), each has the form of its
    /// kind, and they fit each other: the hull function and the patch constant function read
    /// what the vertex function returns, the domain function reads what the two return, and
    /// the factors are those of the shape the domain function names. Vulkan tessellates only
    /// on a device with the feature for it, so there the build has to name the extension.
    /// </summary>
    private void ReadTessellation()
    {
        IRMethod hull = _hullMethod!;
        IRMethod constant = _patchConstantMethod!;
        IRMethod domain = _domainMethod!;
        if (!_version.IsAtLeast(5, 0))
        {
            throw Error($"it has a hull function ('{hull.Name}'). HLSL {_version.Name} has none: HLSL 5.0 is the first that tessellates.");
        }
        if (_api == ShaderApi.Vulkan && !_extensions.Contains(HlslExtensions.VulkanTessellation))
        {
            throw Error($"it has a hull function ('{hull.Name}') and a domain function ('{domain.Name}'). Vulkan runs them only on a device that has the feature tessellationShader, which not all graphics hardware has. Draw without them, or {HlslExtensions.Hint(HlslExtensions.VulkanTessellation)}");
        }

        // The shape, and how it is tessellated.
        _patchDomain = Attribute(_domainMarked!.Attributes, "Domain")!.Int32(0);
        if (_patchDomain < 1 || _patchDomain > 3) throw Error($"the domain function '{domain.Name}' does not say the shape of its patch: [Domain(PatchDomain.Triangle)], or Quad or Isoline.");
        IRAttribute attribute = Attribute(_hullMarked!.Attributes, "Hull")!;
        _partitioning = attribute.NamedArguments.TryGetValue("Partitioning", out object? divided) ? Convert.ToInt32(divided, CultureInfo.InvariantCulture) : 0;
        _outputTopology = attribute.NamedArguments.TryGetValue("OutputTopology", out object? made) ? Convert.ToInt32(made, CultureInfo.InvariantCulture) : 0;
        _outputControlPoints = attribute.NamedArguments.TryGetValue("OutputControlPoints", out object? points) ? Convert.ToInt32(points, CultureInfo.InvariantCulture) : 0;
        if (_partitioning < 1 || _partitioning > 4) throw Error($"the hull function '{hull.Name}' does not say how the edges of its patch are divided: [Hull(Partitioning = Partitioning.Integer, ...)], or FractionalEven, FractionalOdd or Pow2.");
        if (_outputTopology < 1 || _outputTopology > 4) throw Error($"the hull function '{hull.Name}' does not say what its patch is tessellated into: [Hull(OutputTopology = OutputTopology.TriangleCW, ...)], or TriangleCCW, Line or Point.");
        if (_outputControlPoints < 1 || _outputControlPoints > MostControlPoints)
        {
            throw Error($"the hull function '{hull.Name}' does not say the control points its patch has when it leaves the function: [Hull(OutputControlPoints = n, ...)], with n from 1 to {MostControlPoints}.");
        }
        bool lines = _patchDomain == 3;
        if (lines ? _outputTopology is 3 or 4 : _outputTopology == 2)
        {
            throw Error(lines
                ? $"the hull function '{hull.Name}' tessellates into triangles (OutputTopology.{(_outputTopology == 3 ? "TriangleCW" : "TriangleCCW")}), and the domain function '{domain.Name}' says the patch is an isoline, which is tessellated into lines: OutputTopology.Line, or Point."
                : $"the hull function '{hull.Name}' tessellates into lines (OutputTopology.Line), and the domain function '{domain.Name}' says the patch is {DomainName(_patchDomain)}, which is tessellated into triangles: OutputTopology.TriangleCW or TriangleCCW, or Point.");
        }
        if (_api == ShaderApi.Vulkan && _partitioning == 4)
        {
            throw Error($"the hull function '{hull.Name}' has Partitioning.Pow2, which Direct3D alone has: Vulkan divides an edge into a whole number of parts (Integer) or with two parts that grow (FractionalEven, FractionalOdd).");
        }

        // The hull function: one control point from the control points the vertex function returned.
        IRType vertex = _vertexMethod!.ReturnType;
        if (hull.ReturnType.Kind != IRTypeKind.Struct || hull.ReturnType.NativeName != null || !Has(hull.ReturnType.Attributes, "VertexOutPixelIn"))
        {
            throw Error($"the hull function '{hull.Name}' returns no control point: a hull function returns one control point of its patch, a struct marked [VertexOutPixelIn], which the domain function reads.");
        }
        if (ReadPatchParameters(hull, _hullMarked, "hull function", vertex, "vertex function", isHull: true, isDomain: false, out _inputControlPoints) == null)
        {
            throw Error($"the hull function '{hull.Name}' reads no control points: one of its parameters is an array of what the vertex function returns, with [ArrayLength].");
        }

        // The patch constant function: what is one for the patch.
        IRType constants = constant.ReturnType;
        if (constants.Kind != IRTypeKind.Struct || constants.NativeName != null || !Has(constants.Attributes, "PatchConstant"))
        {
            throw Error($"the patch constant function '{constant.Name}' returns no factors: it returns what is one for the whole patch, a struct marked [PatchConstant].");
        }
        if (ReadPatchParameters(constant, _patchConstantMarked, "patch constant function", vertex, "vertex function", isHull: false, isDomain: false, out int read) != null && read != _inputControlPoints)
        {
            throw Error($"the patch constant function '{constant.Name}' reads a patch of {read} control points, and the hull function '{hull.Name}' one of {_inputControlPoints}. They read the same patch.");
        }
        ReadFactors(constants, domain);

        // The domain function: a vertex from the control points the hull function returned.
        if (domain.ReturnType.Kind != IRTypeKind.Struct || domain.ReturnType.NativeName != null || !Has(domain.ReturnType.Attributes, "VertexOutPixelIn"))
        {
            throw Error($"the domain function '{domain.Name}' returns no vertex: a domain function returns the vertex, as a vertex function does, a struct marked [VertexOutPixelIn].");
        }
        if (ReadPatchParameters(domain, _domainMarked, "domain function", hull.ReturnType, "hull function", isHull: false, isDomain: true, out int given) != null && given != _outputControlPoints)
        {
            throw Error($"the domain function '{domain.Name}' reads a patch of {given} control points, and the hull function '{hull.Name}' returns {_outputControlPoints} ([Hull(OutputControlPoints = {_outputControlPoints})]).");
        }
    }

    /// <summary>
    /// The factors a patch constant function returns are those of the shape of the patch: a
    /// triangle has three edges and one inside, a quad four edges and two insides, and an
    /// isoline two numbers (how many lines, and the parts of each) and no inside.
    /// </summary>
    private void ReadFactors(IRType constants, IRMethod domain)
    {
        int edges = -1;
        int insides = -1;
        foreach (IRField field in constants.Fields)
        {
            bool ofEdges = Has(field.Attributes, "TessFactor");
            bool ofInside = Has(field.Attributes, "InsideTessFactor");
            if (!ofEdges && !ofInside) continue;
            bool floats = field.Type.Kind == IRTypeKind.Array ? field.Type.ElementType is { Kind: IRTypeKind.Primitive, Primitive: IRPrimitive.Single } : field.Type is { Kind: IRTypeKind.Primitive, Primitive: IRPrimitive.Single };
            int length = field.Type.Kind == IRTypeKind.Array ? Attribute(field.Attributes, "ArrayLength")?.Int32(0) ?? 0 : 0;
            if (!floats || (ofEdges && ofInside) || (ofEdges ? edges : insides) >= 0)
            {
                throw Error($"field '{field.Name}' of '{constants.Name}', which the patch constant function returns, is no tessellation factors: one field is marked [TessFactor] and one at most [InsideTessFactor], and each is a float or an array of float.");
            }
            if (ofEdges) edges = length;
            else insides = length;
        }
        int wantedEdges = _patchDomain == 1 ? 3 : _patchDomain == 2 ? 4 : 2;
        int wantedInsides = _patchDomain == 1 ? 0 : _patchDomain == 2 ? 2 : -1;
        if (edges != wantedEdges || insides != wantedInsides)
        {
            string wanted = _patchDomain switch
            {
                1 => "the factors of its three edges ([TessFactor, ArrayLength(3)] on an array of float) and the factor of its inside ([InsideTessFactor] on a float)",
                2 => "the factors of its four edges ([TessFactor, ArrayLength(4)] on an array of float) and the two factors of its inside ([InsideTessFactor, ArrayLength(2)] on an array of float)",
                _ => "two factors, how many lines and the parts of each ([TessFactor, ArrayLength(2)] on an array of float), and none of an inside"
            };
            throw Error($"'{constants.Name}', which the patch constant function returns, has not the tessellation factors of {DomainName(_patchDomain)}, which is what the domain function '{domain.Name}' says the patch is: {DomainName(_patchDomain)} has {wanted}.");
        }
    }

    /// <summary>How a parameter of a function of the tessellation stages is written: "InputPatch&lt;Control, 3&gt; patch", "uint index : SV_OutputControlPointID".</summary>
    private string PatchParameter(IRParameter parameter, string name)
    {
        switch (_patchValues[parameter])
        {
            case PatchValue.ControlPoints:
                (int count, bool returned) = _patches[parameter];
                return $"{(returned ? "const OutputPatch" : "InputPatch")}<{TypeName(parameter.Type.ElementType!)}, {count.ToString(CultureInfo.InvariantCulture)}> {name}";
            case PatchValue.OutputControlPointId:
                return $"uint {name} : SV_OutputControlPointID";
            case PatchValue.PrimitiveId:
                return $"uint {name} : SV_PrimitiveID";
            case PatchValue.DomainLocation:
                return $"{TypeName(parameter.Type)} {name} : SV_DomainLocation";
            default:
                return $"{TypeName(parameter.Type)} {name}";
        }
    }

    /// <summary>How many control points an array of them has that is a parameter of a function of the tessellation stages, or 0.</summary>
    private int ControlPointsOf(IRParameter parameter) => _patches.TryGetValue(parameter, out (int Count, bool Returned) points) ? points.Count : 0;

    /// <summary>True for the parameter of a domain function that is what the patch constant function returned.</summary>
    private bool IsConstants(IRParameter parameter) => _patchValues.TryGetValue(parameter, out PatchValue value) && value == PatchValue.Constants;

    /// <summary>True for a parameter of a function of the tessellation stages, or of what such a function overrides.</summary>
    private bool IsOfPatch(IRParameter parameter) => _patchValues.ContainsKey(parameter);

    /// <summary>What a patch is tessellated into, as the file of a shader says it.</summary>
    private ShaderPrimitive TessellatedPrimitive => _outputTopology switch { 1 => ShaderPrimitive.Points, 2 => ShaderPrimitive.Lines, _ => ShaderPrimitive.Triangles };

    // ---- The geometry function -------------------------------------------------------------------

    private IRMethod? _geometryMethod;

    /// <summary>The method that is marked [Geometry], which an override need not repeat the attributes of.</summary>
    private IRMethod? _geometryMarked;

    /// <summary>The most vertices one run of the geometry function appends.</summary>
    private int _maxVertexCount;

    /// <summary>The parameter the geometry function reads the vertices of its primitive from, and how many those are.</summary>
    private IRParameter? _geometryVertices;

    private int _geometryVertexCount;

    /// <summary>The parameter the geometry function writes its vertices to.</summary>
    private IRParameter? _geometryStream;

    /// <summary>The numbers one run of a geometry function writes at most, vertices times the numbers of one: what Direct3D takes, and what Vulkan promises every device (maxGeometryTotalOutputComponents).</summary>
    private const int GeometryNumbers = 1024;

    /// <summary>The vertices one run of a geometry function writes that Vulkan promises every device (maxGeometryOutputVertices).</summary>
    private const int VulkanGeometryVertices = 256;

    /// <summary>The attributes of a parameter of the geometry function: an override need not repeat those of what it overrides.</summary>
    private IReadOnlyList<IRAttribute> GeometryAttributes(IRParameter parameter)
    {
        if (parameter.Attributes.Count == 0 && _geometryMarked != null && parameter.Index < _geometryMarked.Parameters.Count) return _geometryMarked.Parameters[parameter.Index].Attributes;
        return parameter.Attributes;
    }

    /// <summary>The primitive a geometry function reads, by the number of its vertices, and what HLSL calls it.</summary>
    private static (ShaderPrimitive Primitive, string Word) PrimitiveOf(int vertices) => vertices switch
    {
        1 => (ShaderPrimitive.Points, "point"),
        2 => (ShaderPrimitive.Lines, "line"),
        3 => (ShaderPrimitive.Triangles, "triangle"),
        4 => (ShaderPrimitive.LinesAdjacency, "lineadj"),
        6 => (ShaderPrimitive.TrianglesAdjacency, "triangleadj"),
        _ => (ShaderPrimitive.None, "")
    };

    /// <summary>What a geometry function writes, by the type of its stream.</summary>
    private static ShaderPrimitive PrimitiveOf(IRType stream) => stream.NativeName switch
    {
        "PointStream" => ShaderPrimitive.Points,
        "LineStream" => ShaderPrimitive.LineStrip,
        _ => ShaderPrimitive.TriangleStrip
    };

    /// <summary>
    /// The geometry function: the version has one (HLSL 4.0 is the language of Direct3D 10,
    /// the first with geometry functions), it returns nothing, it says the most vertices of a
    /// run, and it takes the vertices of one primitive, as the vertex function returns them,
    /// and the stream it writes to. Vulkan runs a geometry function only on a device with the
    /// feature for it, so there the build has to name the extension.
    /// </summary>
    private void ReadGeometry(IRMethod method)
    {
        if (!_version.IsAtLeast(4, 0))
        {
            throw Error($"it has a geometry function ('{method.Name}'). HLSL {_version.Name} has none: HLSL 4.0 is the first that has.");
        }
        if (_api == ShaderApi.Vulkan && !_extensions.Contains(HlslExtensions.VulkanGeometry))
        {
            throw Error($"it has a geometry function ('{method.Name}'). Vulkan runs one only on a device that has the feature geometryShader, which not all graphics hardware has. Draw without one, or {HlslExtensions.Hint(HlslExtensions.VulkanGeometry)}");
        }
        if (method.ReturnType.Kind != IRTypeKind.Void)
        {
            throw Error($"the geometry function '{method.Name}' returns a value. A geometry function returns nothing: the vertices it makes it appends to its stream.");
        }

        IRAttribute attribute = Attribute(_geometryMarked!.Attributes, "Geometry")!;
        _maxVertexCount = attribute.NamedArguments.TryGetValue("MaxVertexCount", out object? most) && most is int count ? count : 0;
        if (_maxVertexCount < 1)
        {
            throw Error($"the geometry function '{method.Name}' does not say the most vertices one run of it appends: [Geometry(MaxVertexCount = n)], with n 1 at least.");
        }

        IRParameter? number = null;
        foreach (IRParameter parameter in method.Parameters)
        {
            IReadOnlyList<IRAttribute> attributes = GeometryAttributes(parameter);
            if (parameter.Type.Kind == IRTypeKind.Array)
            {
                int vertices = Attribute(attributes, "ArrayLength")?.Int32(0) ?? 0;
                if (_geometryVertices != null) throw Error($"the geometry function '{method.Name}' has more than one array. It reads the vertices of one primitive.");
                if (parameter.RefKind != IRRefKind.None || PrimitiveOf(vertices).Primitive == ShaderPrimitive.None)
                {
                    throw Error($"parameter '{parameter.Name}' of the geometry function '{method.Name}' is the vertices it reads: an array that is passed by value and says its primitive by its length, [ArrayLength(1)] for a point, 2 for a line, 3 for a triangle, 4 for a line with the two points beside it and 6 for a triangle with the three points beside it.");
                }
                IRMethod before = _domainMethod ?? _vertexMethod!;
                string beforeWords = _domainMethod != null ? "domain function" : "vertex function";
                if (!ReferenceEquals(parameter.Type.ElementType, before.ReturnType))
                {
                    throw Error($"the geometry function '{method.Name}' reads vertices of '{parameter.Type.ElementType?.Name}', and the {beforeWords} '{before.Name}' returns '{before.ReturnType.Name}'. A geometry function reads the vertices as the {beforeWords} returns them: the array is one of that struct.");
                }
                if (_domainMethod != null && PrimitiveOf(vertices).Primitive != TessellatedPrimitive)
                {
                    throw Error($"the geometry function '{method.Name}' reads {(vertices == 1 ? "points" : vertices == 2 ? "lines" : vertices == 3 ? "triangles" : "primitives of " + vertices + " vertices")} ([ArrayLength({vertices})]), and the hull function '{_hullMethod!.Name}' tessellates its patch into {(_outputTopology == 1 ? "points: [ArrayLength(1)]" : _outputTopology == 2 ? "lines: [ArrayLength(2)]" : "triangles: [ArrayLength(3)]")}.");
                }
                _geometryVertices = parameter;
                _geometryVertexCount = vertices;
            }
            else if (IsStream(parameter.Type))
            {
                if (_geometryStream != null) throw Error($"the geometry function '{method.Name}' has more than one stream. It writes to one.");
                IRType vertex = parameter.Type.TypeArguments[0];
                if (parameter.RefKind != IRRefKind.None || vertex.Kind != IRTypeKind.Struct || vertex.NativeName != null || !Has(vertex.Attributes, "VertexOutPixelIn"))
                {
                    throw Error($"parameter '{parameter.Name}' of the geometry function '{method.Name}' is what it writes its vertices to: a stream, passed by value, of what the pixel function reads, a struct marked [VertexOutPixelIn].");
                }
                _geometryStream = parameter;
            }
            else if (Has(attributes, "PrimitiveId"))
            {
                bool right = parameter.RefKind == IRRefKind.None && parameter.Type.Kind == IRTypeKind.Primitive && parameter.Type.Primitive == IRPrimitive.UInt32;
                if (!right || number != null) throw Error($"parameter '{parameter.Name}' of the geometry function '{method.Name}' is [PrimitiveId], which is one uint that is passed by value.");
                number = parameter;
            }
            else
            {
                throw Error($"parameter '{parameter.Name}' of the geometry function '{method.Name}' is neither the vertices it reads (an array with [ArrayLength]), nor what it writes to (a PointStream, a LineStream or a TriangleStream), nor a uint marked [PrimitiveId].");
            }
        }
        if (_geometryVertices == null) throw Error($"the geometry function '{method.Name}' reads no vertices: one of its parameters is an array of what the vertex function returns, with [ArrayLength].");
        if (_geometryStream == null) throw Error($"the geometry function '{method.Name}' writes to nothing: one of its parameters is a PointStream, a LineStream or a TriangleStream.");

        // What one run writes at most: every vertex is the numbers of its struct.
        int numbers = 0;
        int location = 0;
        var elements = new List<ShaderElement>();
        AddElements(_geometryStream.Type.TypeArguments[0], StageStruct.Interstage, elements, ref location);
        foreach (ShaderElement element in elements) numbers += element.Type.ComponentCount;
        string written = $"[Geometry(MaxVertexCount = {_maxVertexCount})]";
        if (_api == ShaderApi.Vulkan && _maxVertexCount > VulkanGeometryVertices)
        {
            throw Error($"the geometry function '{method.Name}' has {written}. Vulkan promises every device {VulkanGeometryVertices} vertices from one run of a geometry function (maxGeometryOutputVertices); more work only on a device with a higher limit, and CS2X has no extension for it yet. Append fewer vertices.");
        }
        if ((long)_maxVertexCount * numbers > GeometryNumbers)
        {
            string limit = _api == ShaderApi.Vulkan
                ? $"Vulkan promises every device {GeometryNumbers} numbers from one run of a geometry function (maxGeometryTotalOutputComponents); more work only on a device with a higher limit, and CS2X has no extension for it yet"
                : $"Direct3D takes {GeometryNumbers} numbers at most from one run of a geometry function";
            throw Error($"the geometry function '{method.Name}' has {written}, and a vertex it writes ('{_geometryStream.Type.TypeArguments[0].Name}') is {numbers} numbers: {(long)_maxVertexCount * numbers} numbers a run. {limit}. Append fewer vertices, or write less for each.");
        }
    }

    /// <summary>What stands in front of a parameter of the geometry function, and what behind it: the primitive and the length of the vertices, "inout" for the stream, the semantic of the number of the primitive.</summary>
    private (string Before, string After) GeometryParameter(IRParameter parameter)
    {
        if (ReferenceEquals(parameter, _geometryVertices)) return (PrimitiveOf(_geometryVertexCount).Word + " ", "[" + _geometryVertexCount.ToString(CultureInfo.InvariantCulture) + "]");
        if (ReferenceEquals(parameter, _geometryStream)) return ("inout ", "");
        return ("", " : SV_PrimitiveID");
    }

    /// <summary>The most threads a group has in Direct3D: in all and in each of the first two directions, and in the third (D3D11_CS_THREAD_GROUP_MAX_...).</summary>
    private const int Direct3DGroupThreads = 1024;

    private const int Direct3DGroupDepth = 64;

    /// <summary>The threads of a group Vulkan promises every device: in all and in each of the first two directions (maxComputeWorkGroupInvocations, maxComputeWorkGroupSize). The third direction has 64.</summary>
    private const int VulkanGroupThreads = 128;

    /// <summary>
    /// The compute function: the version has one (and with it the graphics API: HLSL 5.0 is
    /// the language of Direct3D 11, the first with compute functions), it returns nothing,
    /// and its group has the threads the API has. Direct3D has groups of 1024 threads. Vulkan
    /// promises every device 128, and more is a limit of the device a program has to ask for,
    /// so more is refused: no extension of the target says that a build wants it.
    /// </summary>
    private void ReadCompute(IRMethod method)
    {
        if (!_version.IsAtLeast(5, 0))
        {
            throw Error($"it has a compute function ('{method.Name}'). HLSL {_version.Name} has none: HLSL 5.0 is the first that has.");
        }
        if (method.ReturnType.Kind != IRTypeKind.Void)
        {
            throw Error($"the compute function '{method.Name}' returns a value. A compute function returns nothing: what it computes it writes to a buffer or a texture of the shader.");
        }

        IRAttribute attribute = Attribute(_computeMarked!.Attributes, "Compute")!;
        for (int i = 0; i < 3; i++) _groupSize[i] = attribute.Int32(i);
        string written = $"[Compute({_groupSize[0]}, {_groupSize[1]}, {_groupSize[2]})]";
        long threads = (long)_groupSize[0] * _groupSize[1] * _groupSize[2];
        if (_groupSize.Any(size => size < 1))
        {
            throw Error($"the compute function '{method.Name}' has {written}, a group without threads: the three numbers are the threads of a group in each direction, 1 at least.");
        }
        if (_groupSize[0] > Direct3DGroupThreads || _groupSize[1] > Direct3DGroupThreads || _groupSize[2] > Direct3DGroupDepth || threads > Direct3DGroupThreads)
        {
            throw Error($"the compute function '{method.Name}' has {written}, a group of {threads} threads. A group has {Direct3DGroupThreads} threads at most, {Direct3DGroupThreads} in each of the first two directions and {Direct3DGroupDepth} in the third.");
        }
        if (_api == ShaderApi.Vulkan && (_groupSize[0] > VulkanGroupThreads || _groupSize[1] > VulkanGroupThreads || threads > VulkanGroupThreads))
        {
            throw Error($"the compute function '{method.Name}' has {written}, a group of {threads} threads. Vulkan promises every device a group of {VulkanGroupThreads} threads, {VulkanGroupThreads} in each of the first two directions and {Direct3DGroupDepth} in the third " +
                "(maxComputeWorkGroupInvocations, maxComputeWorkGroupSize); a larger group runs only on a device with higher limits, and CS2X has no extension for it yet. Use a smaller group.");
        }
        foreach (IRParameter parameter in method.Parameters) ThreadSemantic(parameter);
    }

    /// <summary>The numbers a thread of a compute function is told, by the attribute of the parameter that is one: the semantic of HLSL and the type it has.</summary>
    private static readonly (string Attribute, string Semantic, bool IsNumber)[] ThreadValues =
    {
        ("DispatchThreadId", "SV_DispatchThreadID", false),
        ("GroupThreadId", "SV_GroupThreadID", false),
        ("GroupId", "SV_GroupID", false),
        ("GroupIndex", "SV_GroupIndex", true)
    };

    /// <summary>The semantic of a parameter of the compute function: which number of the thread it is.</summary>
    private string ThreadSemantic(IRParameter parameter)
    {
        // An override need not repeat the attributes of what it overrides.
        IReadOnlyList<IRAttribute> attributes = parameter.Attributes;
        if (attributes.Count == 0 && _computeMarked != null && parameter.Index < _computeMarked.Parameters.Count) attributes = _computeMarked.Parameters[parameter.Index].Attributes;
        foreach ((string attribute, string semantic, bool isNumber) in ThreadValues)
        {
            if (!Has(attributes, attribute)) continue;
            bool right = parameter.RefKind == IRRefKind.None && HlslLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix
                && (isNumber ? type.IsScalar : type.Columns == 3);
            if (!right) throw Error($"parameter '{parameter.Name}' of the compute function '{_computeMethod!.Name}' is [{attribute}], which is a {(isNumber ? "uint" : "UInt3")} that is passed by value.");
            return semantic;
        }
        throw Error($"parameter '{parameter.Name}' of the compute function '{_computeMethod!.Name}' is none of the numbers a thread is told: mark it [DispatchThreadId], [GroupThreadId], [GroupId] or [GroupIndex].");
    }

    /// <summary>Which stages read each field of the shader: what the function of the stage reaches names it.</summary>
    private void MarkStages()
    {
        Mark(_vertex, ShaderStages.Vertex);
        Mark(_pixel, ShaderStages.Pixel);
        Mark(_compute, ShaderStages.Compute);
        Mark(_geometry, ShaderStages.Geometry);

        // The patch constant function is part of the hull stage.
        Mark(_hull, ShaderStages.Hull);
        Mark(_patchConstant, ShaderStages.Hull);
        Mark(_domain, ShaderStages.Domain);
        Mark(_amplification, ShaderStages.Amplification);
        Mark(_mesh, ShaderStages.Mesh);
        foreach (RayFunction function in _rayFunctions) Mark(function.Function, FlagOf(function.Stage));
        foreach (NodeFunction node in _nodes) Mark(node.Function, FlagOf(ShaderStage.Node));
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
        // A buffer of elements that is read has a t register, as a texture has, and so has the scene rays are traced in.
        bool readsElements = _fieldOrder.Any(field => (field.Kind == FieldKind.Elements && !field.Writes) || field.Kind == FieldKind.Scene);
        Number(field => field.Kind is FieldKind.Texture or FieldKind.Scene || (field.Kind == FieldKind.Elements && !field.Writes), 0, readsElements ? "texture and buffer (register t)" : "texture");
        if (_version.HasConstantBuffers)
        {
            PlaceWritten();
            CheckStorage();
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
                else if (field.Kind == FieldKind.Elements)
                {
                    int inside = 0;
                    FlattenElement(field, "", field.ElementType!, 0, ref inside, out int alignment);
                    field.Size = HlslLayout.RoundUp(inside, alignment);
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

        // What came later follows, so that a shader without it keeps its bindings: the buffers of
        // elements, those that are read first, then the textures that are written.
        foreach (ShaderField field in _fieldOrder.Where(field => field.Kind == FieldKind.Elements).OrderBy(field => field.Writes).ThenBy(field => field.Slot)) field.Binding = next++;
        foreach (ShaderField field in _fieldOrder.Where(field => field.Kind == FieldKind.Image).OrderBy(field => field.Slot)) field.Binding = next++;
        foreach (ShaderField field in _fieldOrder.Where(field => field.Kind == FieldKind.Scene).OrderBy(field => field.Slot)) field.Binding = next++;
    }

    /// <summary>The buffers of elements and the textures that are written which Vulkan promises each function of a pipeline (maxPerStageDescriptorStorageBuffers, maxPerStageDescriptorStorageImages).</summary>
    private const int VulkanStorageLimit = 4;

    /// <summary>
    /// Vulkan. A buffer of elements is a storage buffer whether the shader writes it or not, and
    /// a texture that is written a storage image, and every device has 4 of each for a function
    /// of a pipeline. More work only on a device with a higher limit, and no extension of the
    /// target says that a build wants it, so more is refused.
    /// </summary>
    private void CheckStorage()
    {
        if (_api != ShaderApi.Vulkan) return;
        CheckRayStorage();
        foreach ((Function? entry, ShaderStages flag, string words) in new[] { (_vertex, ShaderStages.Vertex, "vertex"), (_hull, ShaderStages.Hull, "hull"), (_domain, ShaderStages.Domain, "domain"), (_geometry, ShaderStages.Geometry, "geometry"), (_amplification, ShaderStages.Amplification, "amplification"), (_mesh, ShaderStages.Mesh, "mesh"), (_pixel, ShaderStages.Pixel, "pixel"), (_compute, ShaderStages.Compute, "compute") })
        {
            if (entry == null) continue;
            foreach (bool image in new[] { false, true })
            {
                List<ShaderField> used = _fieldOrder.Where(field => field.Kind == (image ? FieldKind.Image : FieldKind.Elements) && (field.Stages & flag) != 0).ToList();
                if (used.Count <= VulkanStorageLimit) continue;
                throw Error($"the {words} function uses {used.Count} {(image ? "textures that a shader writes" : "buffers of elements")} ('{used[VulkanStorageLimit].Name}' is one too many). Vulkan promises a function {VulkanStorageLimit} " +
                    $"({(image ? "maxPerStageDescriptorStorageImages" : "maxPerStageDescriptorStorageBuffers")}); more work only on a device with a higher limit, and CS2X has no extension for it yet.");
            }
        }
    }

    /// <summary>
    /// What a shader writes: a buffer of elements and a texture have the u registers, counted
    /// together. Which function may write is the graphics API's:
    ///
    /// Direct3D 11 lets a pixel function write (and a compute function); every other function
    /// writes from Direct3D 11.1 on, which "cs2x --target" has no version for, so a vertex
    /// function that writes is for Direct3D 12. What a pixel function of Direct3D 11 writes
    /// shares its slots with the colors it returns (OMSetRenderTargetsAndUnorderedAccessViews:
    /// the first slot of what is written is the number of render targets), so there the slots
    /// are counted from the number of its colors, and a lower one that is asked for is refused.
    ///
    /// Vulkan lets a vertex function and a pixel function write only on a device with a feature
    /// for it (vertexPipelineStoresAndAtomics, fragmentStoresAndAtomics), and with what a
    /// function could write it may not even read there. Each feature is an extension of the
    /// target (vulkan-vertex-stores, vulkan-fragment-stores), and without its name the use is
    /// refused.
    /// </summary>
    /// <summary>The first of the stages before the pixel stage that is among these, in words.</summary>
    private static string StageWord(ShaderStages stages)
    {
        if ((stages & ShaderStages.Vertex) != 0) return "vertex";
        if ((stages & ShaderStages.Hull) != 0) return "hull";
        if ((stages & ShaderStages.Domain) != 0) return "domain";
        return "geometry";
    }

    private void PlaceWritten()
    {
        var written = _fieldOrder.Where(field => field.Kind == FieldKind.Image || (field.Kind == FieldKind.Elements && field.Writes)).ToList();
        if (written.Count == 0) return;

        foreach (ShaderField field in written)
        {
            string what = field.Kind == FieldKind.Image ? "the texture" : "the buffer";
            const ShaderStages BeforePixel = ShaderStages.Vertex | ShaderStages.Hull | ShaderStages.Domain | ShaderStages.Geometry;
            // Each of the two features is an extension of the target: a function of its stages uses what is written only in a build that names it.
            bool before = _api == ShaderApi.Vulkan && (field.Stages & BeforePixel) != 0 && !_extensions.Contains(HlslExtensions.VulkanVertexStores);
            bool pixel = _api == ShaderApi.Vulkan && (field.Stages & ShaderStages.Pixel) != 0 && !_extensions.Contains(HlslExtensions.VulkanFragmentStores);
            if (before || pixel)
            {
                string function = before ? StageWord(field.Stages & BeforePixel) : "pixel";
                string feature = before ? "vertexPipelineStoresAndAtomics" : "fragmentStoresAndAtomics";
                string extension = before ? HlslExtensions.VulkanVertexStores : HlslExtensions.VulkanFragmentStores;
                throw Error($"the {function} function uses {what} '{field.Name}', which a shader writes. Vulkan lets a {function} function use one only on a device with the feature {feature}, which not all graphics hardware has.{(field.Kind == FieldKind.Elements ? " A buffer the function only reads is a StructuredBuffer, which every device takes." : "")} To build it as it is, {HlslExtensions.Hint(extension)}");
            }
            if (_api != ShaderApi.Vulkan && _apiVersion.Major == 11 && (field.Stages & BeforePixel) != 0)
            {
                string function = StageWord(field.Stages & BeforePixel);
                throw Error($"the {function} function uses {what} '{field.Name}', which a shader writes. Direct3D 11 lets a pixel function write and no {function} function (that came with Direct3D 11.1); a {function} function writes in a build for Direct3D 12 (--target d3d-12).");
            }
        }

        int first = 0;
        if (_api != ShaderApi.Vulkan && _apiVersion.Major == 11 && _pixelMethod != null)
        {
            foreach (ShaderElement color in Outputs(_pixelMethod, StageStruct.PixelOutput))
            {
                if (color.Semantic.Equals("SV_Target", StringComparison.OrdinalIgnoreCase)) first = Math.Max(first, color.SemanticIndex + 1);
            }
            foreach (ShaderField field in written)
            {
                if (field.WantedSlot >= 0 && field.WantedSlot < first && (field.Stages & ShaderStages.Pixel) != 0)
                {
                    throw Error($"'{field.Name}' asks for slot {field.WantedSlot}, and the pixel function writes it and returns {first} color{(first == 1 ? "" : "s")}. In Direct3D 11 what a pixel function writes shares its slots with its colors, which have the first ones: give '{field.Name}' slot {first} or a later one, or none.");
                }
            }
        }
        Number(field => field.Kind == FieldKind.Image || (field.Kind == FieldKind.Elements && field.Writes), first, "written texture and buffer (register u)");

        // Direct3D 11 has 8 slots for what is written, and those of a pixel function are the colors too (D3D11_PS_CS_UAV_REGISTER_COUNT); Direct3D 11.1 and 12 have 64.
        if (_api != ShaderApi.Vulkan && _apiVersion.Major == 11)
        {
            foreach (ShaderField field in written)
            {
                if (field.Slot < Direct3D11WriteSlots) continue;
                throw Error($"'{field.Name}' has slot {field.Slot} of what the shader writes. Direct3D 11 has {Direct3D11WriteSlots} of them (0 to {Direct3D11WriteSlots - 1}){(first > 0 ? $", and the pixel function has the first {(first == 1 ? "one" : first.ToString(CultureInfo.InvariantCulture))} for its color{(first == 1 ? "" : "s")}" : "")}: write to fewer buffers and textures, or build for Direct3D 12 (--target d3d-12), which has 64.");
            }
        }
    }

    /// <summary>The slots Direct3D 11 has for what a shader writes (D3D11_PS_CS_UAV_REGISTER_COUNT).</summary>
    private const int Direct3D11WriteSlots = 8;

    /// <summary>Numbers the fields of one kind: the slots the program asked for stay, the others take the free ones in the order of declaration.</summary>
    private void Number(FieldKind kind, int first, string what) => Number(field => field.Kind == kind, first, what);

    /// <summary>Numbers the fields that share one kind of slot: the slots the program asked for stay, the others take the free ones in the order of declaration.</summary>
    private void Number(Func<ShaderField, bool> shares, int first, string what)
    {
        var taken = new Dictionary<int, ShaderField>();
        foreach (ShaderField field in _fieldOrder)
        {
            if (!shares(field) || field.WantedSlot < 0) continue;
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
            if (!shares(field) || field.WantedSlot >= 0) continue;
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

    /// <summary>
    /// Adds the values an element of a buffer of elements is made of, each where it lies in the
    /// element (<see cref="HlslLayout"/>): packed as a struct of C for Direct3D, std430 for
    /// Vulkan. <paramref name="alignment"/> is what the start of the value is a multiple of.
    /// </summary>
    private void FlattenElement(ShaderField field, string name, IRType type, int arrayLength, ref int offset, out int alignment)
    {
        if (HlslLayout.TryValueType(type, out ShaderValueType value))
        {
            int size;
            int start = HasBlockLayout ? HlslLayout.PlaceInBlock(value, arrayLength, ref offset, out size, std430: true) : HlslLayout.PlaceInElement(value, arrayLength, ref offset, out size);
            alignment = HasBlockLayout ? HlslLayout.BlockAlignment(value, arrayLength > 0, std430: true) : value.ScalarSize;
            field.Constants.Add(new ShaderConstant { Name = name, Type = value, ArrayLength = arrayLength, Register = -1, Offset = start, Size = size, Stages = field.Stages, DefaultValue = Array.Empty<byte>() });
            return;
        }
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"'{(name.Length > 0 ? name : field.Name)}' has the type '{type.FullName}', which an element of a buffer cannot be made of: an element is a number, a vector, a matrix, or a struct of those.");
        }
        if (type.Fields.Count == 0) throw Error($"struct '{type.Name}' has no fields. HLSL has no struct without one.");

        alignment = ElementAlignment(type);
        for (int i = 0; i < Math.Max(1, arrayLength); i++)
        {
            string prefix = arrayLength > 0 ? name + "[" + i.ToString(CultureInfo.InvariantCulture) + "]." : name.Length > 0 ? name + "." : "";
            offset = HlslLayout.RoundUp(offset, alignment);
            foreach (IRField member in type.Fields)
            {
                IRType memberType = MemberType(type, member, out int length);
                FlattenElement(field, prefix + FieldName(member), memberType, length, ref offset, out _);
            }

            // A struct is filled up to where the next one could start.
            offset = HlslLayout.RoundUp(offset, alignment);
        }
    }

    /// <summary>What the start of a struct is a multiple of in an element of a buffer of elements: what its members need.</summary>
    private int ElementAlignment(IRType type)
    {
        int alignment = 1;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            if (HlslLayout.TryValueType(memberType, out ShaderValueType value)) alignment = Math.Max(alignment, HasBlockLayout ? HlslLayout.BlockAlignment(value, length > 0, std430: true) : value.ScalarSize);
            else if (memberType.Kind == IRTypeKind.Struct && memberType.NativeName == null) alignment = Math.Max(alignment, ElementAlignment(memberType));
        }
        return alignment;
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
            stages.Add(new ShaderStageInfo { Stage = ShaderStage.Vertex, Program = stages.Count, EntryPoint = _vertex.Name, Profile = _version.VertexProfile, LanguageVersion = _version.VertexStandard.Version, Literals = Array.Empty<ShaderLiteral>() });
        }
        if (_hull != null)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Hull,
                Program = stages.Count,
                EntryPoint = _hull.Name,
                Profile = _version.HullProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                InputControlPoints = _inputControlPoints,
                OutputControlPoints = _outputControlPoints,
                InputPrimitive = ShaderPrimitive.Patches,
                OutputPrimitive = TessellatedPrimitive,
                PatchDomain = (ShaderPatchDomain)_patchDomain,
                Partitioning = (ShaderPartitioning)_partitioning,
                Clockwise = _outputTopology == 3
            });
        }
        if (_domain != null)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Domain,
                Program = stages.Count,
                EntryPoint = _domain.Name,
                Profile = _version.DomainProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                InputControlPoints = _outputControlPoints,
                InputPrimitive = ShaderPrimitive.Patches,
                OutputPrimitive = TessellatedPrimitive,
                PatchDomain = (ShaderPatchDomain)_patchDomain
            });
        }
        if (_geometry != null)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Geometry,
                Program = stages.Count,
                EntryPoint = _geometry.Name,
                Profile = _version.GeometryProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                MaxVertices = _maxVertexCount,
                InputPrimitive = PrimitiveOf(_geometryVertexCount).Primitive,
                OutputPrimitive = PrimitiveOf(_geometryStream!.Type)
            });
        }
        if (_amplification != null)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Amplification,
                Program = stages.Count,
                EntryPoint = _amplification.Name,
                Profile = _version.AmplificationProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                GroupSizeX = _amplificationGroupSize[0],
                GroupSizeY = _amplificationGroupSize[1],
                GroupSizeZ = _amplificationGroupSize[2]
            });
        }
        if (_mesh != null)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Mesh,
                Program = stages.Count,
                EntryPoint = _mesh.Name,
                Profile = _version.MeshProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                GroupSizeX = _meshGroupSize[0],
                GroupSizeY = _meshGroupSize[1],
                GroupSizeZ = _meshGroupSize[2],
                MaxVertices = _meshVertexCount,
                MaxPrimitives = _meshPrimitiveCount,
                OutputPrimitive = _meshLines ? ShaderPrimitive.Lines : ShaderPrimitive.Triangles
            });
        }
        if (_pixel != null)
        {
            stages.Add(new ShaderStageInfo { Stage = ShaderStage.Pixel, Program = stages.Count, EntryPoint = _pixel.Name, Profile = _version.PixelProfile, LanguageVersion = _version.PixelStandard.Version, Literals = Array.Empty<ShaderLiteral>() });
        }
        if (_compute != null)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Compute,
                Program = stages.Count,
                EntryPoint = _compute.Name,
                Profile = _version.ComputeProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                GroupSizeX = _groupSize[0],
                GroupSizeY = _groupSize[1],
                GroupSizeZ = _groupSize[2]
            });
        }

        // The method of each stage in the C#.
        for (int i = 0; i < stages.Count; i++)
        {
            ShaderStageInfo stage = stages[i];
            stage.Name = (stage.Stage switch
            {
                ShaderStage.Vertex => _vertexMethod,
                ShaderStage.Hull => _hullMethod,
                ShaderStage.Domain => _domainMethod,
                ShaderStage.Geometry => _geometryMethod,
                ShaderStage.Amplification => _amplificationMethod,
                ShaderStage.Mesh => _meshMethod,
                ShaderStage.Pixel => _pixelMethod,
                _ => _computeMethod
            })!.Name;
            stages[i] = stage;
        }
        if (IsRayTracing) AddRayStages(stages);
        if (IsWorkGraph) AddNodes(stages);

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
            VertexOutputs = _vertexMethod != null ? Outputs(_vertexMethod, StageStruct.Interstage) : _meshMethod != null ? MeshOutputs() : _pixelMethod != null ? Inputs(_pixelMethod, StageStruct.Interstage) : Array.Empty<ShaderElement>(),
            MaxPayloadSize = IsRayTracing ? _rayPayloadSize : _payloadSize,
            MaxAttributeSize = _rayAttributeSize,
            HitGroups = HitGroups(),
            PixelOutputs = _pixelMethod != null ? Outputs(_pixelMethod, StageStruct.PixelOutput) : Array.Empty<ShaderElement>(),
            ConstantsSlot = _version.HasConstantBuffers && _hasLooseConstants ? 0 : -1,
            ConstantsSize = _version.HasConstantBuffers ? _constantsSize : 0,
            ConstantsSet = SetOf(_constantsBinding),
            ConstantsBinding = _constantsBinding
        };

        if (_geometryMethod != null && _pixelMethod != null)
        {
            // The pixel function reads what the geometry function appends.
            var appended = new List<ShaderElement>();
            int location = 0;
            AddElements(_geometryStream!.Type.TypeArguments[0], StageStruct.Interstage, appended, ref location);
            CheckInterstage(appended.ToArray(), Inputs(_pixelMethod, StageStruct.Interstage), "geometry function", "appends", always: true);
        }
        else if (_domainMethod != null && _pixelMethod != null)
        {
            // The pixel function reads what the domain function returns.
            CheckInterstage(Outputs(_domainMethod, StageStruct.Interstage), Inputs(_pixelMethod, StageStruct.Interstage), "domain function", "returns", always: true);
        }
        else if (_meshMethod != null && _pixelMethod != null)
        {
            // The pixel function reads what the mesh function writes, for a vertex or for a primitive.
            CheckInterstage(desc.VertexOutputs, Inputs(_pixelMethod, StageStruct.Interstage), "mesh function", "writes", always: true);
        }
        else if (HasLocations && _vertexMethod != null && _pixelMethod != null)
        {
            CheckInterstage(desc.VertexOutputs, Inputs(_pixelMethod, StageStruct.Interstage));
        }

        var loose = new List<ShaderConstant>();
        var buffers = new List<ShaderConstantBuffer>();
        var textures = new List<ShaderTextureInfo>();
        var samplers = new List<ShaderSamplerInfo>();
        var elements = new List<ShaderBufferInfo>();
        var scenes = new List<ShaderAccelerationStructureInfo>();
        foreach (ShaderField field in _fieldOrder)
        {
            switch (field.Kind)
            {
                case FieldKind.Constant:
                    foreach (ShaderConstant constant in field.Constants) loose.Add(WithStages(constant, field.Stages));
                    break;
                case FieldKind.Scene:
                    scenes.Add(new ShaderAccelerationStructureInfo { Name = field.Name, Slot = field.Slot, Stages = field.Stages, Set = SetOf(field.Binding), Binding = field.Binding });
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
                case FieldKind.Elements:
                    elements.Add(new ShaderBufferInfo
                    {
                        Name = field.Name,
                        Access = field.Writes ? ShaderAccess.ReadWrite : ShaderAccess.Read,
                        Stride = field.Size,
                        Slot = field.Slot,
                        Stages = field.Stages,
                        Set = SetOf(field.Binding),
                        Binding = field.Binding,
                        Fields = field.Constants.Select(constant => WithStages(constant, field.Stages)).ToArray()
                    });
                    break;
                case FieldKind.Image:
                    textures.Add(new ShaderTextureInfo
                    {
                        Name = field.Name,
                        Kind = field.ValueType.NativeName switch
                        {
                            "RWTexture3D" => ShaderTextureKind.Texture3D,
                            "RWTexture2DArray" => ShaderTextureKind.Texture2DArray,
                            _ => ShaderTextureKind.Texture2D
                        },
                        Slot = field.Slot,
                        Stages = field.Stages,
                        Set = SetOf(field.Binding),
                        Binding = field.Binding,

                        // A texture no function reads is written alone, which lets a program bind it so.
                        Access = field.IsRead || !field.IsStored ? ShaderAccess.ReadWrite : ShaderAccess.Write,
                        Format = field.Format
                    });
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
        desc.Buffers = elements.ToArray();
        desc.AccelerationStructures = scenes.ToArray();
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
    private void CheckInterstage(ShaderElement[] written, ShaderElement[] read, string writer = "vertex function", string writes = "returns", bool always = false)
    {
        foreach (ShaderElement element in read)
        {
            // A value the API keeps itself (SV_Position) is at no place of the program's.
            if (element.Semantic.StartsWith("SV_", StringComparison.OrdinalIgnoreCase)) continue;
            if (element.Location < 0 && !always) continue;
            string semantic = element.Semantic + element.SemanticIndex.ToString(CultureInfo.InvariantCulture);
            int at = Array.FindIndex(written, each => each.SemanticIndex == element.SemanticIndex && each.Semantic.Equals(element.Semantic, StringComparison.OrdinalIgnoreCase));
            if (at < 0)
            {
                throw Error($"the pixel function reads '{element.Name}' ({semantic}), which the {writer} does not {writes.TrimEnd('s')}.");
            }
            ShaderElement source = written[at];
            if (HasLocations && (source.Location != element.Location || source.Type != element.Type))
            {
                throw Error($"for Vulkan the pixel function reads '{element.Name}' ({semantic}) as {element.Type} at location {element.Location}, and the {writer} {writes} it as {source.Type} at location {source.Location}: " +
                    "Vulkan hands a value over by its location, which is its place in the struct. Use one struct for both functions, or two with the same fields in the same order.");
            }
            if (source.Type != element.Type)
            {
                throw Error($"the pixel function reads '{element.Name}' ({semantic}) as {element.Type}, and the {writer} {writes} it as {source.Type}.");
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
                case "TessFactor": return new Semantic("SV_TessFactor", 0, false);
                case "InsideTessFactor": return new Semantic("SV_InsideTessFactor", 0, false);
                case "DispatchGrid": return new Semantic("SV_DispatchGrid", 0, false);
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

                // A buffer of elements and a texture that is written name the type of their elements: "StructuredBuffer<Particle>".
                if (IsElements(type) || IsImage(type) || IsStream(type) || IsNodeGeneric(type)) return type.NativeName + "<" + TypeName(type.TypeArguments[0]) + ">";
                if (IsRayQuery(type)) RequireRayQuery("a ray is traced (RayQuery)");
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
            text.Append("    ");

            // For Vulkan a value the pixel function reads that is one for a whole primitive says so (the decoration PerPrimitiveEXT of
            // SPIR-V, which is 5271): nothing else tells dxc. Direct3D goes by the semantic, and dxc warns of the attribute there.
            if (_api == ShaderApi.Vulkan && IsPerPrimitive(type, field)) text.Append("[[vk::ext_decorate(5271)]] ");
            text.Append(TypeName(fieldType)).Append(' ').Append(FieldName(field)).Append(length);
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
        string payload = PayloadDeclaration();

        var text = new StringBuilder();
        text.Append("// ").Append(ShaderName).Append(": HLSL ").Append(_version.Words).Append(", written by CS2X from the class ").Append(_root.Type.FullName).Append(".\n");
        if (_vertex != null) text.Append("// Vertex function: ").Append(_vertex.Name).Append(" (").Append(_version.VertexProfile).Append(").\n");
        if (_hull != null) text.Append("// Hull function: ").Append(_hull.Name).Append(" (").Append(_version.HullProfile).Append("), with the patch constant function ").Append(_patchConstant!.Name).Append(".\n");
        if (_domain != null) text.Append("// Domain function: ").Append(_domain.Name).Append(" (").Append(_version.DomainProfile).Append(").\n");
        if (_geometry != null) text.Append("// Geometry function: ").Append(_geometry.Name).Append(" (").Append(_version.GeometryProfile).Append(").\n");
        if (_amplification != null) text.Append("// Amplification function: ").Append(_amplification.Name).Append(" (").Append(_version.AmplificationProfile).Append(").\n");
        if (_mesh != null) text.Append("// Mesh function: ").Append(_mesh.Name).Append(" (").Append(_version.MeshProfile).Append(").\n");
        if (_pixel != null) text.Append("// Pixel function: ").Append(_pixel.Name).Append(" (").Append(_version.PixelProfile).Append(").\n");
        if (_compute != null) text.Append("// Compute function: ").Append(_compute.Name).Append(" (").Append(_version.ComputeProfile).Append(").\n");
        DescribeRayStages(text);
        DescribeNodes(text);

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
        if (payload.Length > 0) text.Append('\n').Append(payload);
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
            // 0: a constant, one line. 1: a constant buffer, a block of its own. 2: a texture or a sampler, one line. 3: a buffer of elements, a texture that is written or a scene, one line.
            int group = field.Kind switch
            {
                FieldKind.Buffer => modern ? 1 : 0,
                FieldKind.Texture => 2,
                FieldKind.Sampler => 2,
                FieldKind.Elements => 3,
                FieldKind.Image => 3,
                FieldKind.Scene => 3,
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
                case FieldKind.Elements:
                    text.Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(" : register(").Append(field.Writes ? 'u' : 't').Append(field.Slot).Append(");\n");
                    break;
                case FieldKind.Scene:
                    text.Append("RaytracingAccelerationStructure ").Append(field.Name).Append(" : register(t").Append(field.Slot).Append(");\n");
                    break;
                case FieldKind.Image:
                    // For Vulkan a texture that is written says its format where the type of its texels does not: nothing
                    // else tells dxc. Direct3D has the format in the view a program makes, and dxc warns of the attribute there.
                    if (_api == ShaderApi.Vulkan && HlslLayout.TryValueType(field.ElementType!, out ShaderValueType texel) && field.Format != DefaultFormat(texel))
                    {
                        text.Append("[[vk::image_format(\"").Append(VulkanFormatName(field.Format)).Append("\")]] ");
                    }
                    // Bytes that are numbers from 0 to 1 or from -1 to 1 are a kind of float the type names ("unorm float4"):
                    // Direct3D compares it with the format of the view a program binds.
                    string type = TypeName(field.ValueType);
                    string norm = field.Format switch { ShaderTextureFormat.Rgba8Unorm => "unorm ", ShaderTextureFormat.Rgba8Snorm => "snorm ", _ => "" };
                    if (norm.Length > 0) type = type.Insert(type.IndexOf('<') + 1, norm);
                    text.Append(type).Append(' ').Append(field.Name).Append(" : register(u").Append(field.Slot).Append(");\n");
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
