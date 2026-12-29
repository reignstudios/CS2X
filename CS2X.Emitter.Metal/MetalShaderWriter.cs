using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Core.Targets;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

/// <summary>
/// Writes one shader: a class marked [ShaderEmit], as one source of the Metal Shading Language
/// (MSL) for each of its stages, and its metadata.
///
/// The class and the classes it derives from are one program. MSL is C++ without classes that
/// could be a shader, and without variables outside a function that are not constants, so:
///
///   Fields of the classes are what a program that draws with the shader gives it, and in MSL
///   that is an argument of the function of a stage. A field whose type is a struct marked
///   [ConstantBuffer] is a buffer of its own; a texture and a sampler are what they are; every
///   other field is a constant that stands for itself, and all of those together are one more
///   buffer, the struct "Globals".
///
///   Methods are functions. "this" is not passed, but what a function reads of the shader is:
///   a function that reads a constant takes "constant Globals&amp; globals", one that reads a
///   texture takes the texture, and one that calls such a function takes what that one takes,
///   in front of its own parameters. A call of a virtual method is a call of the override the
///   class has, which is known here; "base.Method()" is a call of the method of the base
///   class, which is written as a function of its own.
///
///   A struct of the program is a struct. Its methods are functions that take the struct as
///   "self" (by reference where the method changes it), its constructors functions that return it.
///   Static classes are functions and constants named "Class_Member". A static field that the
///   program changes is a variable of the function of the stage, which every function that
///   names it takes by reference: MSL has no variable outside a function, and a shader of the
///   other shader languages has such a variable anew for every vertex and pixel as well.
///
///   An enum is its integer: each member is a constant "Enum_Member".
///
/// A stage is a source of its own, with only what its function reaches, each function after
/// what it calls (MSL has no recursion), and the function of the stage as Metal finds it
/// ("vertex_main", "fragment_main"), which the emitter writes: it takes the vertex, or what the
/// vertex function returned, as a struct with the attributes of MSL, and what the shader reads
/// with the index Metal binds it by, makes the struct the stage function of the program reads,
/// calls that function, and hands on what it returns.
///
/// The source follows the program: the statements as they are written, every operation in
/// parentheses. Every conversion of C# is written out, as the conversion it is in MSL
/// ("float(i)"), so that no function of MSL is chosen by a type C# did not mean.
///
/// A matrix of C# is the matrix of MSL with the same rows and columns, which MSL names the
/// other way round (Float3x4, three rows of four, is "float4x3", four columns of three), so a
/// product is the product, and the numbers of a matrix lie in a buffer by its columns, where
/// the shaders of the other shader targets have them.
/// </summary>
internal sealed partial class MetalShaderWriter
{
    private enum FieldKind
    {
        Constant,
        Buffer,
        Texture,
        Sampler,

        /// <summary>A buffer of elements (StructuredBuffer, RWStructuredBuffer): a pointer to the elements in the device address space.</summary>
        Elements,

        /// <summary>A texture the shader writes (RWTexture2D and the like): a texture with an access of its own.</summary>
        Image,

        /// <summary>The scene a shader traces rays in (RaytracingAccelerationStructure): an acceleration structure of instances.</summary>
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

        /// <summary>The name of the constant, the constant buffer, the texture or the sampler.</summary>
        public string Name { get; }

        public FieldKind Kind { get; }

        /// <summary>The type of the value, or of one element when the field is an array.</summary>
        public IRType ValueType { get; set; } = null!;

        public int ArrayLength { get; set; }

        /// <summary>The slot the program asked for ([Slot], [ConstantBuffer(n)]), or -1.</summary>
        public int WantedSlot { get; set; } = -1;

        /// <summary>
        /// The index Metal binds a buffer, a texture or a sampler by, each kind counted for
        /// itself. A buffer of elements is counted with the constant buffers, and a texture
        /// that is written with the textures: Metal has one kind of buffer and one of texture.
        /// </summary>
        public int Slot { get; set; } = -1;

        /// <summary>The type of an element of a buffer of elements, and of a texel of a texture that is written.</summary>
        public IRType? ElementType { get; set; }

        /// <summary>True for what the shader writes: RWStructuredBuffer, and every texture that is written.</summary>
        public bool Writes { get; set; }

        /// <summary>What a texel of a texture that is written is.</summary>
        public ShaderTextureFormat Format { get; set; }

        public ShaderStages Stages { get; set; }

        /// <summary>The components of the value the class gives the field, in the order they are written, or null.</summary>
        public List<MetalNumber>? InitialValue { get; set; }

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

        /// <summary>The fields of the shader this function names, and those the functions it calls name: what it takes in front of its parameters.</summary>
        public HashSet<ShaderField> Fields { get; } = new();

        /// <summary>The static fields that are variables which this function names, and those the functions it calls name: it takes each by reference.</summary>
        public HashSet<IRField> Statics { get; } = new();
    }

    /// <summary>What the source of one stage is made of, in the order it is written.</summary>
    private sealed class StageText
    {
        public StageText(ShaderStage stage)
        {
            Stage = stage;
        }

        public ShaderStage Stage { get; }
        public Function? Entry { get; set; }

        /// <summary>The members of enums the stage names: only those are written, so that no constant stands in the source unused.</summary>
        public HashSet<(IRType Type, string Member)> UsedEnumMembers { get; } = new();

        public List<string> Structs { get; } = new();
        public HashSet<IRType> WrittenStructs { get; } = new();

        /// <summary>The constants and the functions, each after what it names.</summary>
        public List<string> Items { get; } = new();

        /// <summary>The static fields that are written as constants of the source.</summary>
        public HashSet<IRField> WrittenStatics { get; } = new();

        /// <summary>The static fields that are variables of the function of the stage, each with its declaration, in the order they are declared.</summary>
        public HashSet<IRField> VariableStatics { get; } = new();

        public List<string> StaticDeclarations { get; } = new();

        public HashSet<Function> Started { get; } = new();
        public HashSet<Function> Written { get; } = new();
        public HashSet<string> WrittenHelpers { get; } = new(StringComparer.Ordinal);

        public string Source { get; set; } = "";
    }

    private readonly IRProgram _program;
    private readonly IRRoot _root;
    private readonly MetalVersion _version;
    private readonly GraphicsApi _apiVersion;
    private readonly MetalNames _names = new();

    /// <summary>The class of the shader and the classes it derives from, the first base first.</summary>
    private readonly List<IRType> _chain = new();

    private readonly Dictionary<IRField, ShaderField> _fields = new();
    private readonly List<ShaderField> _fieldOrder = new();
    private readonly Dictionary<IRMethod, Function> _functions = new();
    private readonly Dictionary<IRType, string> _structNames = new();
    private readonly Dictionary<IRField, string> _staticNames = new();
    private readonly List<IRField> _staticOrder = new();
    private readonly Dictionary<IRType, Dictionary<string, string>> _enumNames = new();
    private readonly List<IRType> _enumOrder = new();
    private readonly Dictionary<IRMethod, bool> _changesSelf = new();

    /// <summary>The names of the functions the emitter writes of its own, by what each is for.</summary>
    private readonly Dictionary<object, string> _helperNames = new();

    private readonly List<StageText> _stages = new();

    /// <summary>The stage that is being written.</summary>
    private StageText _stage = null!;

    private Function? _vertex;
    private Function? _pixel;
    private Function? _compute;
    private Function? _domain;
    private IRMethod? _vertexMethod;
    private IRMethod? _pixelMethod;
    private IRMethod? _computeMethod;

    /// <summary>The method that is marked [Compute], which is the compute function or what it overrides: its attribute has the threads of a group.</summary>
    private IRMethod? _computeMarked;

    // ---- The domain function: to Metal a vertex function that runs after the tessellator ----

    private IRMethod? _domainMethod;

    /// <summary>The method that is marked [Domain], which an override need not repeat the attributes of.</summary>
    private IRMethod? _domainMarked;

    /// <summary>The shape of the patch: 1 a triangle, 2 a quad (CS2X.PatchDomain, ShaderPatchDomain).</summary>
    private int _patchDomain;

    /// <summary>The control points of a patch.</summary>
    private int _controlPoints;

    /// <summary>What a parameter of the domain function is.</summary>
    private enum PatchValue
    {
        ControlPoints,
        DomainLocation,
        PrimitiveId
    }

    private readonly Dictionary<IRParameter, PatchValue> _patchValues = new();

    /// <summary>The parameters that are the control points of a patch, and how many they are.</summary>
    private readonly Dictionary<IRParameter, int> _patches = new();

    /// <summary>The struct of one control point, of the control points and the array the domain function is given, as the function of the stage names them.</summary>
    private string _domainPointStruct = "";
    private string _domainInStruct = "";
    private string _patchName = "";

    /// <summary>The most control points a patch of Metal has.</summary>
    private const int MostControlPoints = 32;

    /// <summary>How many control points an array of them has that is a parameter of a domain function, or 0.</summary>
    private int ControlPointsOf(IRParameter parameter) => _patches.TryGetValue(parameter, out int points) ? points : 0;

    /// <summary>The function that returns the vertices of what is drawn: the vertex function, or the domain function of a shader that tessellates.</summary>
    private IRMethod? VertexStageMethod => _vertexMethod ?? _domainMethod;

    private string VertexStageWords => _domainMethod != null ? "domain function" : "vertex function";

    /// <summary>
    /// The domain function. Metal has no hull stage: a program gives the tessellation factors
    /// of each patch in a buffer (which a compute function may fill), the tessellator divides
    /// the patch, and a vertex function that is marked with the shape of the patch and the
    /// number of its control points makes each vertex. That function is the domain function:
    /// it reads the control points as the program gave them, where in the patch the vertex is,
    /// and the number of the patch, and returns the vertex as a vertex function does.
    /// </summary>
    private void ReadDomain(IRMethod method)
    {
        if (!_version.IsAtLeast(1, 2))
        {
            throw Error($"it has a domain function ('{method.Name}'). {_version.DisplayName} has no tessellation: MSL 1.2 is the first that does.");
        }
        _patchDomain = Attribute(_domainMarked!.Attributes, "Domain")!.Int32(0);
        if (_patchDomain < 1 || _patchDomain > 2)
        {
            throw Error($"the domain function '{method.Name}' does not say the shape of its patch: [Domain(PatchDomain.Triangle)] or [Domain(PatchDomain.Quad)], which are the patches Metal has.");
        }
        if (method.ReturnType.Kind != IRTypeKind.Struct || method.ReturnType.NativeName != null || !Has(method.ReturnType.Attributes, "VertexOutPixelIn"))
        {
            throw Error($"the domain function '{method.Name}' returns no vertex: a domain function returns the vertex, as a vertex function does, a struct marked [VertexOutPixelIn].");
        }
        var seen = new HashSet<PatchValue>();
        foreach (IRParameter parameter in method.Parameters)
        {
            IReadOnlyList<IRAttribute> attributes = parameter.Attributes.Count == 0 && parameter.Index < _domainMarked.Parameters.Count ? _domainMarked.Parameters[parameter.Index].Attributes : parameter.Attributes;
            PatchValue value;
            if (parameter.Type.Kind == IRTypeKind.Array)
            {
                value = PatchValue.ControlPoints;
                int count = Attribute(attributes, "ArrayLength")?.Int32(0) ?? 0;
                IRType? point = parameter.Type.ElementType;
                if (parameter.RefKind != IRRefKind.None || count < 1 || count > MostControlPoints || point is not { Kind: IRTypeKind.Struct, NativeName: null } || !Has(point.Attributes, "VertexIn"))
                {
                    throw Error($"parameter '{parameter.Name}' of the domain function '{method.Name}' is the control points of the patch: an array of a struct marked [VertexIn], which Metal reads from the vertex buffers of the program, passed by value, with [ArrayLength(n)] and n from 1 to {MostControlPoints}.");
                }
                _controlPoints = count;
                _patches[parameter] = count;
            }
            else if (Has(attributes, "DomainLocation"))
            {
                value = PatchValue.DomainLocation;
                bool right = parameter.RefKind == IRRefKind.None && MetalLayout.TryValueType(parameter.Type, out ShaderValueType place) && place.Scalar == ShaderScalarType.Float && !place.IsMatrix && place.Columns == (_patchDomain == 1 ? 3 : 2);
                if (!right) throw Error($"parameter '{parameter.Name}' of the domain function '{method.Name}' is [DomainLocation], where in the patch the vertex is: in {(_patchDomain == 1 ? "a triangle a Float3" : "a quad a Float2")} that is passed by value.");
            }
            else if (Has(attributes, "PrimitiveId"))
            {
                value = PatchValue.PrimitiveId;
                bool right = parameter.RefKind == IRRefKind.None && parameter.Type.Kind == IRTypeKind.Primitive && parameter.Type.Primitive == IRPrimitive.UInt32;
                if (!right) throw Error($"parameter '{parameter.Name}' of the domain function '{method.Name}' is [PrimitiveId], which is one uint that is passed by value.");
            }
            else
            {
                throw Error($"parameter '{parameter.Name}' of the domain function '{method.Name}' is nothing a domain function of Metal is given: the control points (an array with [ArrayLength]), where in the patch the vertex is ([DomainLocation]) or a uint marked [PrimitiveId].");
            }
            if (!seen.Add(value)) throw Error($"more than one parameter of the domain function '{method.Name}' is {(value == PatchValue.ControlPoints ? "an array of control points" : "[" + value + "]")}.");
            _patchValues[parameter] = value;
        }
        if (_controlPoints == 0)
        {
            throw Error($"the domain function '{method.Name}' reads no control points: one of its parameters is an array of a struct marked [VertexIn], with [ArrayLength]. Metal is told how many control points a patch has where the function is written.");
        }

        // What the function overrides takes the same: "base.Domain(location, patch)" is a function of its own.
        if (method.VirtualSlot >= 0)
        {
            foreach (IRType type in _chain)
            {
                foreach (IRMethod overridden in type.Methods)
                {
                    if (ReferenceEquals(overridden, method) || overridden.VirtualSlot != method.VirtualSlot || overridden.IsStatic || overridden.Parameters.Count != method.Parameters.Count) continue;
                    for (int i = 0; i < method.Parameters.Count; i++)
                    {
                        if (_patches.TryGetValue(method.Parameters[i], out int points)) _patches[overridden.Parameters[i]] = points;
                    }
                }
            }
        }
        _domainPointStruct = _names.Take("domain_point");
        _domainInStruct = _names.Take("domain_in");
        _patchName = _names.Local("stage_patch");
    }

    /// <summary>The threads of one group of the compute function, in each of three directions.</summary>
    private readonly int[] _groupSize = new int[3];
    private int _constantsSize;
    private bool _hasLooseConstants;

    /// <summary>The index of the buffer of the constants that are in no constant buffer, or -1.</summary>
    private int _constantsSlot = -1;

    // The names the function of a stage is written with.
    private string _inputName = "";
    private string _outputName = "";
    private string _interfaceInput = "";
    private string _interfaceOutput = "";
    private string _vertexInStruct = "";
    private string _vertexOutStruct = "";
    private string _fragmentInStruct = "";
    private string _fragmentOutStruct = "";
    private string _vertexIdName = "";
    private string _instanceIdName = "";
    private string _frontFacingName = "";

    /// <summary>What a function of Metal can be given, on every Mac: 31 buffers, 128 textures and 16 samplers, 31 values of a vertex, and 8 colors.</summary>
    public const int MaximumBuffers = 31;

    public const int MaximumTextures = 128;
    public const int MaximumSamplers = 16;
    public const int MaximumVertexAttributes = 31;
    public const int MaximumColors = 8;

    /// <param name="apiVersion">The version of Metal the shader is for, which its metadata says. Null is the oldest that takes the version of the language.</param>
    public MetalShaderWriter(IRProgram program, IRRoot root, MetalVersion version, GraphicsApi? apiVersion = null)
    {
        _program = program;
        _root = root;
        _version = version;
        _apiVersion = apiVersion ?? MetalCompiler.GraphicsApiOf(new MetalEmitterOptions { Version = version });
    }

    private string ShaderName => _root.Type.Name;

    private MetalEmitException Error(string message) => new($"Shader '{_root.Type.FullName}': {message}");

    /// <summary>True for a value the Metal Shading Language can switch over: an integer.</summary>
    public static bool IsSwitchValue(IRType type)
    {
        return type.Kind == IRTypeKind.Enum || (type.Kind == IRTypeKind.Primitive && type.Primitive is IRPrimitive.Int32 or IRPrimitive.UInt32 or IRPrimitive.Int64 or IRPrimitive.UInt64);
    }

    /// <summary>The source of each stage the shader has, the vertex function first.</summary>
    public IReadOnlyList<(ShaderStage Stage, string Source)> Write()
    {
        for (IRType? type = _root.Type; type != null && type.FullName != "CS2X.Shader" && type.BaseType != null; type = type.BaseType) _chain.Insert(0, type);

        ClassifyFields();
        TakeNames();
        FindStages();
        ReadInitializers();

        if (_vertexMethod != null)
        {
            _stage = new StageText(ShaderStage.Vertex);
            _stages.Add(_stage);
            _stage.Entry = _vertex = Require(_vertexMethod);
        }
        if (_domainMethod != null)
        {
            _stage = new StageText(ShaderStage.Domain);
            _stages.Add(_stage);
            _stage.Entry = _domain = Require(_domainMethod);
        }
        if (_amplificationMethod != null)
        {
            _stage = new StageText(ShaderStage.Amplification);
            _stages.Add(_stage);
            _stage.Entry = _amplification = Require(_amplificationMethod);
        }
        if (_meshMethod != null)
        {
            // The types of what the stage writes stand in front of its functions, which name them.
            _stage = new StageText(ShaderStage.Mesh);
            _stages.Add(_stage);
            _stage.Structs.Add(MeshTypes());
            _stage.Entry = _mesh = Require(_meshMethod);
        }
        if (_pixelMethod != null)
        {
            _stage = new StageText(ShaderStage.Pixel);
            _stages.Add(_stage);
            _stage.Entry = _pixel = Require(_pixelMethod);
        }
        if (_computeMethod != null)
        {
            _stage = new StageText(ShaderStage.Compute);
            _stages.Add(_stage);
            _stage.Entry = _compute = Require(_computeMethod);
        }

        MarkStages();
        Place();
        CheckInterstage();
        foreach (StageText stage in _stages)
        {
            _stage = stage;
            stage.Source = Assemble(stage);
        }
        return _stages.Select(stage => (stage.Stage, stage.Source)).ToList();
    }

    // ---------------------------------------------------------------------------------------------
    // The fields of the shader
    // ---------------------------------------------------------------------------------------------

    private static bool Has(IReadOnlyList<IRAttribute> attributes, string name) => IRAttribute.Find(attributes, "CS2X." + name) != null;

    private static IRAttribute? Attribute(IReadOnlyList<IRAttribute> attributes, string name) => IRAttribute.Find(attributes, "CS2X." + name);

    /// <summary>True for a texture of the core library: its name in MSL is "texture2d&lt;float&gt;" and the like.</summary>
    private static bool IsTexture(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName != null && type.NativeName.StartsWith("texture", StringComparison.Ordinal);

    private static bool IsSampler(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "sampler";

    /// <summary>The scene a shader traces rays in: RaytracingAccelerationStructure.</summary>
    private static bool IsScene(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "raytracing::instance_acceleration_structure";

    /// <summary>A ray a function traces itself: RayQuery.</summary>
    private static bool IsRayQuery(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName != null && type.NativeName.StartsWith("raytracing::intersection_query<", StringComparison.Ordinal);

    /// <summary>A shader traces a ray itself (a field that is a scene, a local that is a ray query): MSL 2.4 is the first with intersection queries.</summary>
    private void RequireRayQuery(string what)
    {
        if (!_version.IsAtLeast(2, 4))
        {
            throw Error($"{what}. {_version.DisplayName} traces no rays in a function: MSL 2.4 is the first with intersection queries (--arch msl-2.4).");
        }
    }

    /// <summary>A buffer of elements of the core library: StructuredBuffer&lt;T&gt; ("const device"), RWStructuredBuffer&lt;T&gt; ("device").</summary>
    private static bool IsElements(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "const device" or "device";

    /// <summary>A texture of the core library that is written: RWTexture2D&lt;T&gt; and the like, whose name in MSL is the texture without what is in it ("texture2d").</summary>
    private static bool IsImage(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "texture2d" or "texture3d" or "texture2d_array";

    /// <summary>The format a texture that is written has by the type of its texels: four numbers of 32 bits for a vector of four, one for a number.</summary>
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

    /// <summary>The texel of a texture that is written, as the shader computes with it.</summary>
    private static ShaderValueType TexelOf(ShaderField image)
    {
        MetalLayout.TryValueType(image.ElementType!, out ShaderValueType texel);
        return texel;
    }

    /// <summary>
    /// Whether a texture that is written is also read. A function takes a texture with its
    /// access as part of its type, so the access goes by the type of the texels and never by
    /// what one function does with it: a texture of one number is read and written
    /// (access::read_write, which every device has for one number of 32 bits and which MSL has
    /// from 1.2 on), and one of four numbers is written alone (access::write).
    /// </summary>
    private bool IsReadBack(ShaderField image) => TexelOf(image).IsScalar && _version.IsAtLeast(1, 2);

    /// <summary>"texture2d&lt;float, access::write&gt;": a texture that is written, as a function takes it.</summary>
    private string ImageType(ShaderField image)
    {
        string scalar = TexelOf(image).Scalar switch { ShaderScalarType.Int => "int", ShaderScalarType.UInt => "uint", _ => "float" };
        return $"{image.ValueType.NativeName}<{scalar}, access::{(IsReadBack(image) ? "read_write" : "write")}>";
    }

    /// <summary>
    /// A buffer of elements or a texture that is written: the type of its elements, which the
    /// type of the field names, and for a texture the format of a texel.
    /// </summary>
    private void ClassifyResource(ShaderField shaderField, IRField field, IRType type)
    {
        IRType element = type.TypeArguments[0];
        shaderField.ElementType = element;
        shaderField.Writes = type.NativeName != "const device";
        if (shaderField.Kind == FieldKind.Elements)
        {
            if (!MetalLayout.TryValueType(element, out _) && !(element.Kind == IRTypeKind.Struct && element.NativeName == null))
            {
                throw Error($"field '{field.Name}' is a buffer of '{element.FullName}', which an element cannot be: an element is a number, a vector, a matrix, or a struct of those.");
            }
            if (Attribute(field.Attributes, "Format") != null) throw Error($"field '{field.Name}' is a buffer of elements and has [Format], which is for a texture that is written.");
            return;
        }

        if (!MetalLayout.TryValueType(element, out ShaderValueType texel) || texel.IsMatrix || !(texel.IsScalar || texel.Columns == 4)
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

    private static ShaderTextureKind TextureKind(IRType type)
    {
        string name = type.NativeName ?? "";
        if (name.StartsWith("texture3d", StringComparison.Ordinal)) return ShaderTextureKind.Texture3D;
        if (name.StartsWith("texturecube", StringComparison.Ordinal)) return ShaderTextureKind.TextureCube;
        if (name.StartsWith("texture2d_array", StringComparison.Ordinal)) return ShaderTextureKind.Texture2DArray;
        return ShaderTextureKind.Texture2D;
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
                        throw Error($"field '{field.Name}' is an array without a length. An array of a shader has one: write [ArrayLength(n)] on the field.");
                    }
                    valueType = valueType.ElementType!;
                }

                // A texture that is written is asked for first: its name in MSL begins as the name of every texture does.
                FieldKind kind;
                if (IsImage(valueType)) kind = FieldKind.Image;
                else if (IsElements(valueType)) kind = FieldKind.Elements;
                else if (IsScene(valueType)) kind = FieldKind.Scene;
                else if (IsTexture(valueType)) kind = FieldKind.Texture;
                else if (IsSampler(valueType)) kind = FieldKind.Sampler;
                else if (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null && Has(valueType.Attributes, "ConstantBuffer")) kind = FieldKind.Buffer;
                else if (MetalLayout.TryValueType(valueType, out _) || (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null)) kind = FieldKind.Constant;
                else throw Error($"field '{field.Name}' has the type '{field.Type.FullName}', which nothing of a shader can be: a field of a shader is a constant (a number, a vector, a matrix, a struct of those), a constant buffer, a texture, a sampler, a buffer of elements or a texture that is written.");

                if (arrayLength > 0 && kind != FieldKind.Constant)
                {
                    throw Error($"field '{field.Name}' is an array of '{valueType.FullName}'. An array of a shader is an array of numbers, vectors, matrices or structs of those.");
                }

                var shaderField = new ShaderField(field, _names.Take(field.Name, MetalNames.Join(type.Name, field.Name)), kind) { ValueType = valueType, ArrayLength = arrayLength };
                if (kind is FieldKind.Elements or FieldKind.Image) ClassifyResource(shaderField, field, valueType);
                if (kind == FieldKind.Scene) RequireRayQuery($"field '{field.Name}' is a scene that rays are traced in (RaytracingAccelerationStructure)");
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
    /// first (ClassifyFields); then the structs the function of a stage is written with; then the
    /// methods, those of the class itself before those of the classes it derives from, so that
    /// an override has the name and the method it overrides is "Base_Method"; then everything
    /// else of the program under "Type_Member". The functions the emitter writes of its own are
    /// named later: their names begin with what no name of a program begins with
    /// (<see cref="MetalNames.HelperPrefix"/>).
    /// </summary>
    private void TakeNames()
    {
        _vertexInStruct = _names.Take("vertex_in");
        _vertexOutStruct = _names.Take("vertex_out");
        _fragmentInStruct = _names.Take("fragment_in");
        _fragmentOutStruct = _names.Take("fragment_out");

        for (int i = _chain.Count - 1; i >= 0; i--)
        {
            IRType type = _chain[i];
            var own = new HashSet<string>(StringComparer.Ordinal);
            foreach (IRMethod method in type.Methods)
            {
                if (!IsFunction(method) || method.Kind != IRMethodKind.Ordinary) continue;
                string name = MetalNames.Identifier(method.Name);

                // A second method of the same class with the name is an overload: "Name_2". One of a base class is "Base_Name".
                string otherwise = own.Contains(name) ? name : MetalNames.Join(type.Name, name);
                own.Add(name);
                _functions.Add(method, new Function(method, _names.Take(name, otherwise)));
            }
        }

        foreach (IRType type in _program.Types)
        {
            if (type.Kind == IRTypeKind.Enum)
            {
                var members = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (IREnumMember member in type.EnumMembers) members[member.Name] = _names.Take(MetalNames.Join(type.Name, member.Name));
                _enumNames.Add(type, members);
                _enumOrder.Add(type);
            }
            else if (type.Kind == IRTypeKind.Struct && type.NativeName == null)
            {
                _structNames.Add(type, _names.Take(type.Name));
            }
        }

        foreach (IRType type in _program.Types)
        {
            if (type.Kind is not (IRTypeKind.Struct or IRTypeKind.Class) || type.NativeName != null) continue;
            string prefix = type.Kind == IRTypeKind.Struct ? _structNames[type] : MetalNames.Identifier(type.Name);
            bool inChain = _chain.Contains(type);
            foreach (IRField field in type.StaticFields)
            {
                _staticNames.Add(field, inChain ? _names.Take(field.Name, MetalNames.Join(prefix, field.Name)) : _names.Take(MetalNames.Join(prefix, field.Name)));
                _staticOrder.Add(field);
            }
            if (inChain) continue;
            if (type.Kind == IRTypeKind.Class && !type.IsStatic) continue;
            foreach (IRMethod method in type.Methods)
            {
                if (!IsFunction(method)) continue;
                string name = method.Kind == IRMethodKind.Constructor ? "new" : MetalNames.Identifier(method.Name);
                _functions.Add(method, new Function(method, _names.Take(MetalNames.Join(prefix, name))));
            }
        }

        // The variables of the function of a stage are its own: they keep clear of every name outside the functions
        // and take none from the functions of the program, whose locals may have the same names.
        _inputName = _names.Local("stage_input");
        _outputName = _names.Local("stage_output");
        _interfaceInput = _names.Local("input");
        _interfaceOutput = _names.Local("output");
        _vertexIdName = _names.Local("vertex_id");
        _instanceIdName = _names.Local("instance_id");
        _frontFacingName = _names.Local("front_facing");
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
        }
        if (_vertexMethod == null && _pixelMethod == null && _computeMethod == null && _domainMethod == null && _meshMethod == null)
        {
            throw Error("it has no method marked [Vertex], [Pixel], [Compute], [Domain] or [Mesh], so there is nothing to write.");
        }
        if (_amplificationMethod != null && _meshMethod == null)
        {
            throw Error($"it has an amplification function ('{_amplificationMethod.Name}') and no mesh function. An amplification function says how many groups of the mesh function of its shader run: write that function in the shader too ([Mesh]).");
        }
        if (_meshMethod != null && (_vertexMethod != null || _computeMethod != null || _domainMethod != null))
        {
            IRMethod other = (_vertexMethod ?? _computeMethod ?? _domainMethod)!;
            throw Error($"it has a mesh function ('{_meshMethod.Name}') and '{other.Name}', the function of another stage. A mesh function stands in place of everything in front of the pixel function: a shader with one has an amplification function and a pixel function beside it, and nothing else.");
        }
        if (_domainMethod != null && _vertexMethod != null)
        {
            throw Error($"it has a domain function ('{_domainMethod.Name}') and a vertex function ('{_vertexMethod.Name}'). Metal runs the domain function in place of a vertex function: it reads the control points of a patch as the program gave them. Write the two in shaders of their own.");
        }
        if (_domainMethod != null && _computeMethod != null)
        {
            throw Error($"it has a compute function ('{_computeMethod.Name}') and a domain function. A compute function draws nothing and is a pipeline by itself: write it in a shader of its own.");
        }
        if (_computeMethod != null && (_vertexMethod != null || _pixelMethod != null))
        {
            throw Error($"it has a compute function ('{_computeMethod.Name}') and a vertex or a pixel function. A compute function draws nothing and is a pipeline by itself: write it in a shader of its own.");
        }
        foreach (IRMethod? method in new[] { _vertexMethod, _pixelMethod, _computeMethod, _domainMethod, _meshMethod, _amplificationMethod })
        {
            if (method == null) continue;
            if (method.IsAbstract || method.Body == null) throw Error($"the stage function '{method.Name}' has no body in this class.");
            if (method.IsStatic || method.DeclaringType.Kind != IRTypeKind.Class) throw Error($"the stage function '{method.Name}' must be a method of the shader, not a static one.");
            if (ReferenceEquals(method, _meshMethod) || ReferenceEquals(method, _amplificationMethod)) continue;
            if (ReferenceEquals(method, _computeMethod) || ReferenceEquals(method, _domainMethod)) continue;
            if (method.Parameters.Count > 1 || method.Parameters.Any(parameter => parameter.RefKind != IRRefKind.None))
            {
                throw Error($"the stage function '{method.Name}' takes more than the one struct its stage reads.");
            }
        }
        if (_computeMethod != null) ReadCompute(_computeMethod);
        if (_domainMethod != null) ReadDomain(_domainMethod);
        if (_meshMethod != null) ReadMesh();
    }

    /// <summary>The most threads a group has: in all and in each of the first two directions, and in the third. Metal is told the threads of a group where a program dispatches, and these are what every Mac takes.</summary>
    private const int GroupThreads = 1024;

    private const int GroupDepth = 64;

    /// <summary>
    /// The compute function: it returns nothing, and its group has threads a Mac has. The
    /// language has no place for the threads of a group, so they are in the metadata alone:
    /// a program names them where it dispatches.
    /// </summary>
    private void ReadCompute(IRMethod method)
    {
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
        if (_groupSize[0] > GroupThreads || _groupSize[1] > GroupThreads || _groupSize[2] > GroupDepth || threads > GroupThreads)
        {
            throw Error($"the compute function '{method.Name}' has {written}, a group of {threads} threads. A group has {GroupThreads} threads at most, {GroupThreads} in each of the first two directions and {GroupDepth} in the third.");
        }
        foreach (IRParameter parameter in method.Parameters) ThreadValue(parameter);
    }

    /// <summary>The numbers a thread of a compute function is told, by the attribute of the parameter that is one: the attribute of MSL that has it.</summary>
    private static readonly (string Attribute, string Msl, bool IsNumber)[] ThreadValues =
    {
        ("DispatchThreadId", "thread_position_in_grid", false),
        ("GroupThreadId", "thread_position_in_threadgroup", false),
        ("GroupId", "threadgroup_position_in_grid", false),
        ("GroupIndex", "thread_index_in_threadgroup", true)
    };

    /// <summary>The attribute of MSL a parameter of the compute function has: which number of the thread it is.</summary>
    private string ThreadValue(IRParameter parameter)
    {
        // An override need not repeat the attributes of what it overrides.
        IReadOnlyList<IRAttribute> attributes = parameter.Attributes;
        if (attributes.Count == 0 && _computeMarked != null && parameter.Index < _computeMarked.Parameters.Count) attributes = _computeMarked.Parameters[parameter.Index].Attributes;
        foreach ((string attribute, string msl, bool isNumber) in ThreadValues)
        {
            if (!Has(attributes, attribute)) continue;
            bool right = parameter.RefKind == IRRefKind.None && MetalLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix
                && (isNumber ? type.IsScalar : type.Columns == 3);
            if (!right) throw Error($"parameter '{parameter.Name}' of the compute function '{_computeMethod!.Name}' is [{attribute}], which is a {(isNumber ? "uint" : "UInt3")} that is passed by value.");
            return msl;
        }
        throw Error($"parameter '{parameter.Name}' of the compute function '{_computeMethod!.Name}' is none of the numbers a thread is told: mark it [DispatchThreadId], [GroupThreadId], [GroupId] or [GroupIndex].");
    }

    /// <summary>"vertex", "pixel", "compute": the stage in the words of a message.</summary>
    private static string StageWords(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => "vertex",
        ShaderStage.Pixel => "pixel",
        ShaderStage.Domain => "domain",
        ShaderStage.Mesh => "mesh",
        ShaderStage.Amplification => "amplification",
        _ => "compute"
    };

    /// <summary>The function of a stage as Metal finds it in the library of the stage.</summary>
    private static string EntryName(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => MetalNames.VertexEntry,
        ShaderStage.Pixel => MetalNames.PixelEntry,
        ShaderStage.Domain => MetalNames.DomainEntry,
        ShaderStage.Mesh => MetalNames.MeshEntry,
        ShaderStage.Amplification => MetalNames.ObjectEntry,
        _ => MetalNames.ComputeEntry
    };

    /// <summary>Which stages read each field of the shader: what the function of the stage takes, which is what it and everything it reaches names.</summary>
    private void MarkStages()
    {
        if (_vertex != null)
        {
            foreach (ShaderField field in _vertex.Fields) field.Stages |= ShaderStages.Vertex;
        }
        if (_pixel != null)
        {
            foreach (ShaderField field in _pixel.Fields) field.Stages |= ShaderStages.Pixel;
        }
        if (_compute != null)
        {
            foreach (ShaderField field in _compute.Fields) field.Stages |= ShaderStages.Compute;
        }
        if (_domain != null)
        {
            foreach (ShaderField field in _domain.Fields) field.Stages |= ShaderStages.Domain;
        }
        if (_amplification != null)
        {
            foreach (ShaderField field in _amplification.Fields) field.Stages |= ShaderStages.Amplification;
        }
        if (_mesh != null)
        {
            foreach (ShaderField field in _mesh.Fields) field.Stages |= ShaderStages.Mesh;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // What a function takes of the shader
    // ---------------------------------------------------------------------------------------------

    /// <summary>One thing a function takes in front of its own parameters: how it is declared, its name, and for the function of a stage the attribute Metal binds it by.</summary>
    private readonly record struct Need(string Declaration, string Name, string Attribute);

    /// <summary>
    /// What a function takes of the shader, in one order for every function: the buffer of the
    /// loose constants, then the constant buffers, textures and samplers it reads in the order
    /// the shader declares them, then the static fields that are variables.
    /// </summary>
    private List<Need> Needs(Function function, bool withStatics)
    {
        var needs = new List<Need>();
        if (function.Fields.Any(field => field.Kind == FieldKind.Constant))
        {
            needs.Add(new Need($"constant {MetalNames.GlobalsStruct}& {MetalNames.GlobalsParameter}", MetalNames.GlobalsParameter, $"buffer({_constantsSlot.ToString(CultureInfo.InvariantCulture)})"));
        }
        foreach (ShaderField field in _fieldOrder)
        {
            if (!function.Fields.Contains(field)) continue;
            string slot = field.Slot.ToString(CultureInfo.InvariantCulture);
            switch (field.Kind)
            {
                case FieldKind.Buffer:
                    needs.Add(new Need($"constant {TypeName(field.ValueType)}& {field.Name}", field.Name, $"buffer({slot})"));
                    break;
                case FieldKind.Texture:
                    needs.Add(new Need($"{TypeName(field.ValueType)} {field.Name}", field.Name, $"texture({slot})"));
                    break;
                case FieldKind.Sampler:
                    needs.Add(new Need($"sampler {field.Name}", field.Name, $"sampler({slot})"));
                    break;
                case FieldKind.Elements:
                    // The elements one after the other, in the address space of what a program gives a shader: read ("const device") or read and written ("device").
                    needs.Add(new Need($"{(field.Writes ? "device" : "const device")} {TypeName(field.ElementType!)}* {field.Name}", field.Name, $"buffer({slot})"));
                    break;
                case FieldKind.Image:
                    needs.Add(new Need($"{ImageType(field)} {field.Name}", field.Name, $"texture({slot})"));
                    break;
                case FieldKind.Scene:
                    // Metal binds an acceleration structure as it binds a buffer, at an index of the buffers.
                    needs.Add(new Need($"{TypeName(field.ValueType)} {field.Name}", field.Name, $"buffer({slot})"));
                    break;
            }
        }
        if (!withStatics) return needs;
        foreach (IRField field in _staticOrder)
        {
            if (function.Statics.Contains(field)) needs.Add(new Need($"thread {TypeName(field.Type)}& {_staticNames[field]}", _staticNames[field], ""));
        }
        return needs;
    }

    // ---------------------------------------------------------------------------------------------
    // The values the class gives its fields
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A buffer has no value a constant starts with, so none is written. The value is in the
    /// metadata, and a program sets the constant from there.
    /// </summary>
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
            if (field.Kind != FieldKind.Constant || field.ArrayLength > 0 || !MetalLayout.TryValueType(field.ValueType, out ShaderValueType type))
            {
                throw Error($"field '{field.Field.Name}' is given a value in the class. Only a constant that is a number, a vector or a matrix can have one; a program that draws with the shader sets everything else.");
            }
            var components = new List<MetalNumber>();
            if (!TryConstant(value, components) || components.Count != type.ComponentCount)
            {
                throw Error($"the value of the constant '{field.Field.Name}' is not constant. It can be made of numbers, of vectors and matrices of numbers, and of nothing that is computed when the shader runs.");
            }
            field.InitialValue = components;
        }
    }

    /// <summary>The numbers a constant expression is made of, in the order they are written.</summary>
    private static bool TryConstant(IRExpression expression, List<MetalNumber> components)
    {
        switch (expression)
        {
            case IRLiteral literal:
                switch (literal.Value)
                {
                    case bool flag: components.Add(MetalNumber.Integer(flag ? 1 : 0)); return true;
                    case null: return false;
                    case string: return false;
                    case char: return false;
                    case float or double or decimal:
                        components.Add(MetalNumber.Real(Convert.ToDouble(literal.Value, CultureInfo.InvariantCulture)));
                        return true;
                    case ulong unsigned:
                        components.Add(MetalNumber.Integer(unchecked((long)unsigned)));
                        return true;
                    default:
                        components.Add(MetalNumber.Integer(Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture)));
                        return true;
                }
            case IRDefault zero:
                if (!MetalLayout.TryValueType(zero.Type, out ShaderValueType zeroType)) return false;
                for (int i = 0; i < zeroType.ComponentCount; i++) components.Add(MetalNumber.Integer(0));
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
                    if (!MetalLayout.TryValueType(cast.Type, out ShaderValueType to)) return true;
                    for (int i = from; i < components.Count; i++)
                    {
                        MetalNumber number = components[i];
                        switch (to.Scalar)
                        {
                            case ShaderScalarType.Int or ShaderScalarType.UInt or ShaderScalarType.Int64 or ShaderScalarType.UInt64:
                                if (!number.IsInteger) components[i] = MetalNumber.Real(Math.Truncate(number.Value));
                                break;
                            case ShaderScalarType.Float or ShaderScalarType.Double:
                                components[i] = MetalNumber.Real(number.Value);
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

    private static bool TryConstruct(IRMethod constructor, IReadOnlyList<IRExpression> arguments, List<MetalNumber> components)
    {
        if (!MetalLayout.TryValueType(constructor.DeclaringType, out ShaderValueType type)) return false;
        int from = components.Count;
        foreach (IRExpression argument in arguments)
        {
            if (!TryConstant(argument, components)) return false;
        }
        int count = components.Count - from;
        if (count == type.ComponentCount) return true;

        // "new Float3(x)": one number for every component.
        if (count != 1 || arguments.Count != 1) return false;
        for (int i = 1; i < type.ComponentCount; i++) components.Add(components[from]);
        return true;
    }

    // ---------------------------------------------------------------------------------------------
    // Where everything lies
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Gives every field its place: the index Metal binds a buffer, a texture and a sampler by,
    /// and for a constant where it lies in its buffer (<see cref="MetalLayout"/>).
    ///
    /// Metal counts the buffers, the textures and the samplers of a function each for itself,
    /// from 0. A field has the index the program gave it ([Slot(n)], [ConstantBuffer(n)]),
    /// and one without takes the next free one in the order of declaration. The buffer of the
    /// constants that are in no constant buffer has the lowest index no constant buffer asked
    /// for: 0 in a shader that names no slots, where the constant buffers then count from 1,
    /// which are the numbers a shader of HLSL has.
    ///
    /// In the vertex function Metal counts the buffers of the vertices with the same numbers,
    /// so a program binds its vertices at indexes the shader does not have.
    /// </summary>
    private void Place()
    {
        CheckWritten();

        // Metal has one kind of texture and one kind of buffer: a texture that is written is counted
        // with those that are read, and a buffer of elements with the constant buffers.
        Number(field => field.Kind is FieldKind.Texture or FieldKind.Image, null, "texture", MaximumTextures);
        Number(field => field.Kind == FieldKind.Sampler, null, "sampler", MaximumSamplers);
        // The scene rays are traced in is bound as a buffer is, so it is counted with them.
        Number(field => field.Kind is FieldKind.Buffer or FieldKind.Elements or FieldKind.Scene, _hasLooseConstants, _fieldOrder.Any(field => field.Kind is FieldKind.Elements or FieldKind.Scene) ? "buffer" : "constant buffer", MaximumBuffers);

        int offset = 0;
        int alignment = 1;
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind == FieldKind.Constant)
            {
                alignment = Math.Max(alignment, Flatten(field, field.Name, field.ValueType, field.ArrayLength, ref offset, field.Constants, 0));
            }
            else if (field.Kind == FieldKind.Buffer)
            {
                int inside = 0;
                FlattenMembers(field, "", field.ValueType, ref inside, field.Constants, 0);
                field.Size = inside;
            }
            else if (field.Kind == FieldKind.Elements)
            {
                // An element lies as the language lays out its type, and the next one starts where an array of them has it: at a multiple of what the element is aligned to.
                int inside = 0;
                IRType element = field.ElementType!;
                int elementAlignment = MetalLayout.TryValueType(element, out _) ? Flatten(field, "", element, 0, ref inside, field.Constants, 0) : FlattenMembers(field, "", element, ref inside, field.Constants, 0);
                field.Size = MetalLayout.RoundUp(inside, elementAlignment);
            }
        }

        // A struct is as large as a multiple of what its members start at.
        _constantsSize = MetalLayout.RoundUp(offset, alignment);

        foreach (ShaderField field in _fieldOrder)
        {
            if (field.InitialValue == null || field.Constants.Count != 1) continue;
            ShaderConstant constant = field.Constants[0];
            constant.DefaultValue = MetalLayout.Bytes(constant.Type, field.InitialValue, constant.Size);
            field.Constants[0] = constant;
        }
    }

    /// <summary>
    /// Numbers the fields of one kind: the indexes the program asked for stay, the others take
    /// the free ones in the order of declaration. For the buffers, <paramref name="withConstants"/>
    /// says whether the buffer of the loose constants takes the first free one before them.
    /// </summary>
    private void Number(Func<ShaderField, bool> shares, bool? withConstants, string what, int maximum)
    {
        var taken = new Dictionary<int, ShaderField?>();
        foreach (ShaderField field in _fieldOrder)
        {
            if (!shares(field) || field.WantedSlot < 0) continue;
            if (taken.TryGetValue(field.WantedSlot, out ShaderField? other))
            {
                throw Error($"'{other!.Name}' and '{field.Name}' both ask for {what} slot {field.WantedSlot}.");
            }
            taken.Add(field.WantedSlot, field);
            field.Slot = field.WantedSlot;
        }
        int next = 0;
        if (withConstants == true)
        {
            while (taken.ContainsKey(next)) next++;
            _constantsSlot = next;
            taken.Add(next, null);
        }
        foreach (ShaderField field in _fieldOrder)
        {
            if (!shares(field) || field.WantedSlot >= 0) continue;
            while (taken.ContainsKey(next)) next++;
            field.Slot = next;
            taken.Add(next, field);
        }
        foreach (KeyValuePair<int, ShaderField?> each in taken)
        {
            if (each.Key < maximum) continue;
            string name = each.Value != null ? $"'{each.Value.Name}'" : "the constants that are in no constant buffer";
            throw Error($"{name} would have {what} index {each.Key.ToString(CultureInfo.InvariantCulture)}. A function of Metal takes {maximum.ToString(CultureInfo.InvariantCulture)} of them, with the indexes 0 to {(maximum - 1).ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>
    /// Which function may write is the language's. A vertex function that returns something
    /// writes neither a buffer nor a texture (Apple's compiler says so of every version, and
    /// a vertex function of a shader always returns its position). A pixel function writes
    /// from MSL 1.2 on, and a compute function in every version.
    /// </summary>
    private void CheckWritten()
    {
        foreach (ShaderField field in _fieldOrder)
        {
            if (!field.Writes || field.Kind is not (FieldKind.Elements or FieldKind.Image)) continue;
            string what = field.Kind == FieldKind.Image ? "the texture" : "the buffer";
            if ((field.Stages & (ShaderStages.Vertex | ShaderStages.Domain)) != 0)
            {
                string function = (field.Stages & ShaderStages.Vertex) != 0 ? "vertex" : "domain";
                throw Error($"the {function} function uses {what} '{field.Name}', which a shader writes. A {function} function of Metal that returns a position writes nothing: only a pixel function does.{(field.Kind == FieldKind.Elements ? " A buffer the function only reads is a StructuredBuffer." : "")}");
            }
            if ((field.Stages & ShaderStages.Pixel) != 0 && !_version.IsAtLeast(1, 2))
            {
                throw Error($"the pixel function uses {what} '{field.Name}', which a shader writes. {_version.DisplayName} lets no pixel function write: MSL 1.2 is the first that does.");
            }
        }
    }

    /// <summary>
    /// Adds the constants a field is made of, and returns what the start of the field is a
    /// multiple of. <paramref name="offset"/> is in bytes.
    /// </summary>
    private int Flatten(ShaderField field, string name, IRType type, int arrayLength, ref int offset, List<ShaderConstant> constants, int origin)
    {
        if (MetalLayout.TryValueType(type, out ShaderValueType value))
        {
            int start = MetalLayout.Place(value, arrayLength, ref offset, out int size);
            constants.Add(new ShaderConstant
            {
                Name = name,
                Type = value,
                ArrayLength = arrayLength,
                Register = -1,
                Offset = start - origin,
                Size = size,
                Stages = field.Stages,
                DefaultValue = Array.Empty<byte>()
            });
            return MetalLayout.Alignment(value);
        }

        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"'{name}' has the type '{type.FullName}', which a constant cannot be made of: a constant is a number, a vector, a matrix, or a struct of those.");
        }
        if (arrayLength == 0)
        {
            return FlattenMembers(field, name + ".", type, ref offset, constants, origin);
        }

        // An array of structs is its elements one after the other, each named with its index ("Lights[1].Color").
        int alignment = 1;
        for (int i = 0; i < arrayLength; i++)
        {
            alignment = FlattenMembers(field, name + "[" + i.ToString(CultureInfo.InvariantCulture) + "].", type, ref offset, constants, origin);
        }
        return alignment;
    }

    private int FlattenMembers(ShaderField field, string prefix, IRType type, ref int offset, List<ShaderConstant> constants, int origin)
    {
        int alignment = StructAlignment(type);
        offset = MetalLayout.RoundUp(offset, alignment);
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            Flatten(field, prefix + FieldName(member), memberType, length, ref offset, constants, origin);
        }

        // A struct is filled up to where the next one could start: nothing is packed into what is left of it.
        offset = MetalLayout.RoundUp(offset, alignment);
        return alignment;
    }

    /// <summary>The type of a member of a struct, and for an array the type of its elements and how many it has.</summary>
    private IRType MemberType(IRType type, IRField member, out int length)
    {
        length = 0;
        if (member.Type.Kind != IRTypeKind.Array) return member.Type;
        length = Attribute(member.Attributes, "ArrayLength")?.Int32(0) ?? 0;
        if (length <= 0) throw Error($"field '{member.Name}' of struct '{type.Name}' is an array without a length. An array of a shader has one: write [ArrayLength(n)] on the field.");
        return member.Type.ElementType!;
    }

    /// <summary>What the start of a struct is a multiple of: of what its members need, the most of them.</summary>
    private int StructAlignment(IRType type)
    {
        int alignment = 1;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out _);
            if (MetalLayout.TryValueType(memberType, out ShaderValueType value)) alignment = Math.Max(alignment, MetalLayout.Alignment(value));
            else if (memberType.Kind == IRTypeKind.Struct && memberType.NativeName == null) alignment = Math.Max(alignment, StructAlignment(memberType));
        }
        return alignment;
    }

    // ---------------------------------------------------------------------------------------------
    // Metadata
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// What is saved about the shader (CS2X.Shaders). A slot is the index Metal binds by: of a
    /// buffer, a texture or a sampler, each kind counted for itself; Metal has no sets and
    /// bindings. The location of a value of a vertex is the number of its attribute, the one
    /// of a color the number of its target, and what goes from the vertex function to the
    /// pixel function has none: Metal links the two by the names the emitter writes.
    /// </summary>
    public ShaderMetadataDesc Metadata()
    {
        var stages = new List<ShaderStageInfo>();
        foreach (StageText stage in _stages)
        {
            bool mesh = stage.Stage == ShaderStage.Mesh;
            int[] group = mesh ? _meshGroupSize : stage.Stage == ShaderStage.Amplification ? _amplificationGroupSize : _groupSize;
            bool grouped = stage.Stage is ShaderStage.Compute or ShaderStage.Mesh or ShaderStage.Amplification;
            stages.Add(new ShaderStageInfo
            {
                Stage = stage.Stage,
                Program = stages.Count,
                EntryPoint = EntryName(stage.Stage),
                Name = stage.Entry!.Method.Name,
                Profile = _version.CompilerStandard,
                LanguageVersion = _version.Text,
                Literals = Array.Empty<ShaderLiteral>(),
                GroupSizeX = grouped ? group[0] : 0,
                GroupSizeY = grouped ? group[1] : 0,
                GroupSizeZ = grouped ? group[2] : 0,
                MaxVertices = mesh ? _meshVertexCount : 0,
                MaxPrimitives = mesh ? _meshPrimitiveCount : 0,
                InputControlPoints = stage.Stage == ShaderStage.Domain ? _controlPoints : 0,
                PatchDomain = stage.Stage == ShaderStage.Domain ? (ShaderPatchDomain)_patchDomain : ShaderPatchDomain.None,
                InputPrimitive = stage.Stage == ShaderStage.Domain ? ShaderPrimitive.Patches : ShaderPrimitive.None,
                OutputPrimitive = stage.Stage == ShaderStage.Domain ? ShaderPrimitive.Triangles : mesh ? (_meshLines ? ShaderPrimitive.Lines : ShaderPrimitive.Triangles) : ShaderPrimitive.None
            });
        }

        var desc = new ShaderMetadataDesc
        {
            Name = ShaderName,
            Language = _version.Language,
            LanguageVersion = _version.Text,
            Api = ShaderApi.Metal,
            ApiMajor = _apiVersion.Major,
            ApiMinor = _apiVersion.Minor,
            Stages = stages.ToArray(),
            VertexInputs = _vertexMethod != null ? Inputs(_vertexMethod, StageStruct.VertexInput) : _domainMethod != null ? ControlPointInputs() : Array.Empty<ShaderElement>(),
            VertexOutputs = VertexStageMethod != null ? Outputs(VertexStageMethod, StageStruct.Interstage) : _meshMethod != null ? MeshOutputs() : _pixelMethod != null ? Inputs(_pixelMethod, StageStruct.Interstage) : Array.Empty<ShaderElement>(),
            MaxPayloadSize = _payloadSize,
            PixelOutputs = _pixelMethod != null ? Outputs(_pixelMethod, StageStruct.PixelOutput) : Array.Empty<ShaderElement>(),
            ConstantsSlot = _constantsSlot,
            ConstantsSize = _constantsSize,
            ConstantsSet = -1,
            ConstantsBinding = -1
        };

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
                case FieldKind.Scene:
                    scenes.Add(new ShaderAccelerationStructureInfo { Name = field.Name, Slot = field.Slot, Stages = field.Stages, Set = -1, Binding = -1 });
                    break;
                case FieldKind.Elements:
                    elements.Add(new ShaderBufferInfo
                    {
                        Name = field.Name,
                        Access = field.Writes ? ShaderAccess.ReadWrite : ShaderAccess.Read,
                        Stride = field.Size,
                        Slot = field.Slot,
                        Stages = field.Stages,
                        Set = -1,
                        Binding = -1,
                        Fields = field.Constants.Select(constant => WithStages(constant, field.Stages)).ToArray()
                    });
                    break;
                case FieldKind.Image:
                    // The access is the one the function of Metal takes the texture with, which a program makes the texture for.
                    textures.Add(new ShaderTextureInfo
                    {
                        Name = field.Name,
                        Kind = TextureKind(field.ValueType),
                        Slot = field.Slot,
                        Stages = field.Stages,
                        Set = -1,
                        Binding = -1,
                        Access = IsReadBack(field) ? ShaderAccess.ReadWrite : ShaderAccess.Write,
                        Format = field.Format
                    });
                    break;
                case FieldKind.Constant:
                    foreach (ShaderConstant constant in field.Constants) loose.Add(WithStages(constant, field.Stages));
                    break;
                case FieldKind.Buffer:
                    buffers.Add(new ShaderConstantBuffer
                    {
                        Name = field.Name,
                        Slot = field.Slot,
                        Register = -1,
                        Size = field.Size,
                        Stages = field.Stages,
                        Set = -1,
                        Binding = -1,
                        Constants = field.Constants.Select(constant => WithStages(constant, field.Stages)).ToArray()
                    });
                    break;
                case FieldKind.Texture:
                    textures.Add(new ShaderTextureInfo { Name = field.Name, Kind = TextureKind(field.ValueType), Slot = field.Slot, Stages = field.Stages, Set = -1, Binding = -1 });
                    break;
                case FieldKind.Sampler:
                    samplers.Add(new ShaderSamplerInfo { Name = field.Name, Slot = field.Slot, Stages = field.Stages, Texture = "", Set = -1, Binding = -1 });
                    break;
            }
        }

        desc.Constants = loose.ToArray();
        desc.ConstantBuffers = buffers.ToArray();
        desc.Textures = textures.ToArray();
        desc.Samplers = samplers.ToArray();
        desc.Buffers = elements.ToArray();
        desc.AccelerationStructures = scenes.ToArray();
        return desc;
    }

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
        foreach (IRParameter parameter in method.Parameters) AddElements(parameter.Type, role, false, elements, ref location);
        return elements.ToArray();
    }

    /// <summary>What a control point of a domain function is made of: to Metal the values of a vertex, which it reads once for each control point of a patch.</summary>
    private ShaderElement[] ControlPointInputs()
    {
        var elements = new List<ShaderElement>();
        int location = 0;
        foreach (IRParameter parameter in _domainMethod!.Parameters)
        {
            if (parameter.Type.Kind == IRTypeKind.Array) AddElements(parameter.Type.ElementType!, StageStruct.VertexInput, false, elements, ref location);
        }
        return elements.ToArray();
    }

    private ShaderElement[] Outputs(IRMethod method, StageStruct role)
    {
        var elements = new List<ShaderElement>();
        if (role == StageStruct.PixelOutput && MetalLayout.TryValueType(method.ReturnType, out ShaderValueType color))
        {
            // A pixel function that returns the color itself.
            elements.Add(new ShaderElement { Name = "Target", Semantic = "SV_Target", SemanticIndex = 0, Type = color, Location = 0 });
        }
        else
        {
            int location = 0;
            AddElements(method.ReturnType, role, true, elements, ref location);
        }
        return elements.ToArray();
    }

    private void AddElements(IRType type, StageStruct role, bool written, List<ShaderElement> elements, ref int location)
    {
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null) return;
        var offsets = new Dictionary<int, int>();
        foreach (IRField field in type.Fields)
        {
            if (!MetalLayout.TryValueType(field.Type, out ShaderValueType value)) continue;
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
                Location = LocationOf(semantic, role, written, ref location)
            });
            offsets[stream] = offset + (value.ComponentCount * 4);
        }
    }

    /// <summary>
    /// The location of a value of a struct a stage reads or writes, and -1 for one that has
    /// none. What a vertex is made of takes the next free numbers in the order of the struct:
    /// the number of its attribute. A color the pixel function writes is at the number of its
    /// target ([Target(1)]: 1). What goes from the vertex function to the pixel function has
    /// none, and neither has a value Metal keeps itself (the position, the depth).
    /// </summary>
    private int LocationOf(Semantic? semantic, StageStruct role, bool written, ref int next)
    {
        if (Builtin(semantic, role, written) != null) return -1;
        if (role == StageStruct.PixelOutput) return semantic?.Index ?? 0;
        if (role == StageStruct.Interstage) return -1;
        return next++;
    }

    private readonly record struct Semantic(string Name, int Index, bool WritesIndex)
    {
        /// <summary>"TEXCOORD1": what tells one value of a stage from another.</summary>
        public string Key => Name.ToUpperInvariant() + (WritesIndex ? Index.ToString(CultureInfo.InvariantCulture) : "");
    }

    /// <summary>
    /// The semantic of a field of a struct a stage reads or writes. The Metal Shading Language
    /// has no semantics; they are the names Direct3D 10 and later has, so that the metadata of
    /// a shader reads the same whatever it was written as.
    /// </summary>
    private static Semantic? SemanticOf(IRField field, bool isVertexInput)
    {
        foreach (IRAttribute attribute in field.Attributes)
        {
            if (!attribute.Name.StartsWith("CS2X.", StringComparison.Ordinal)) continue;
            string name = attribute.Name.Substring(5);
            if (name.EndsWith("Attribute", StringComparison.Ordinal)) name = name.Substring(0, name.Length - 9);
            int index = attribute.Int32(0);
            switch (name)
            {
                case "Position":
                    return !isVertexInput ? new Semantic("SV_Position", 0, false) : new Semantic("POSITION", index, true);
                case "Target":
                    return new Semantic("SV_Target", index, true);
                case "Depth":
                    return new Semantic("SV_Depth", 0, false);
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

    /// <summary>
    /// A value Metal keeps itself: the attribute of MSL that names it, the type it has there,
    /// and whether it is an argument of the function of the stage of its own (true) or a member
    /// of the struct the function takes or returns (false).
    /// </summary>
    private readonly record struct BuiltinValue(string Attribute, string Type, bool IsArgument, string ArgumentName);

    /// <summary>
    /// What MSL has for a semantic that names a value Metal keeps itself, or null for a value
    /// that is the program's own. <paramref name="written"/> is true for what a stage returns.
    /// </summary>
    private BuiltinValue? Builtin(Semantic? semantic, StageStruct role, bool written)
    {
        if (semantic is not { } known) return null;
        string name = known.Name.ToUpperInvariant();
        switch (role)
        {
            case StageStruct.VertexInput:
                if (name == "SV_VERTEXID") return new BuiltinValue("vertex_id", "uint", true, _vertexIdName);
                if (name == "SV_INSTANCEID") return new BuiltinValue("instance_id", "uint", true, _instanceIdName);
                break;
            case StageStruct.Interstage when written:
                if (name == "SV_POSITION") return new BuiltinValue("position", "float4", false, "");
                if (name == "PSIZE") return new BuiltinValue("point_size", "float", false, "");
                break;
            case StageStruct.Interstage:
                if (name == "SV_POSITION") return new BuiltinValue("position", "float4", false, "");
                if (name == "SV_ISFRONTFACE") return new BuiltinValue("front_facing", "bool", true, _frontFacingName);
                break;
            case StageStruct.PixelOutput:
                if (name == "SV_DEPTH") return new BuiltinValue("depth(any)", "float", false, "");
                if (name == "SV_TARGET") return null;
                break;
        }
        if (name.StartsWith("SV_", StringComparison.Ordinal) || (name == "PSIZE" && role == StageStruct.Interstage))
        {
            string where = role switch
            {
                StageStruct.VertexInput => "what the vertex function reads",
                StageStruct.PixelOutput => "what the pixel function returns",
                _ => written ? "what the vertex function returns" : "what the pixel function reads"
            };
            throw Error($"the semantic '{known.Name}' is used in {where}. It names a value the graphics API keeps itself, and the Metal target has nothing of the Metal Shading Language for it there.");
        }
        return null;
    }

    // ---------------------------------------------------------------------------------------------
    // Types
    // ---------------------------------------------------------------------------------------------

    private static string FieldName(IRField field)
    {
        return field.NativeName ?? MetalNames.Unreserved(field.Name);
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
                    case IRPrimitive.Double:
                        throw Error("a double is used. The Metal Shading Language has none: its real numbers are float, of 32 bits.");
                    case IRPrimitive.Int64:
                    case IRPrimitive.UInt64:
                        if (!_version.HasLong)
                        {
                            throw Error($"an integer of 64 bits is used. {_version.DisplayName} has none a shader can compute with: long and ulong are there from MSL {MetalVersion.LongMajor}.{MetalVersion.LongMinor} on.");
                        }
                        return type.Primitive == IRPrimitive.Int64 ? "long" : "ulong";
                }
                break;
            case IRTypeKind.Struct:
                if (IsElements(type) || IsImage(type)) throw Error($"a {(IsImage(type) ? "texture that is written" : "buffer of elements")} is used as a value ({type.Name}). It is a field of the shader and nothing else.");
                if (IsScene(type)) RequireRayQuery("a scene that rays are traced in is used (RaytracingAccelerationStructure)");
                if (IsRayQuery(type)) RequireRayQuery("a ray is traced (RayQuery)");
                return type.NativeName ?? StructName(type);
        }
        throw Error($"the type '{type.FullName}' is used, which the Metal Shading Language has nothing for. A shader has bool, int, uint, long, ulong, float, the vectors and matrices of CS2X, enums and structs of those.");
    }

    /// <summary>What an extern declaration of the core library is in MSL: the text of its [Msl] or [Native] attribute.</summary>
    private static string? NativeOf(IRMethod method) => method.NativeName;

    /// <summary>The length of an array that is a field of a struct.</summary>
    private int FieldLength(IRType type, IRField field)
    {
        int count = Attribute(field.Attributes, "ArrayLength")?.Int32(0) ?? 0;
        if (count <= 0) throw Error($"field '{field.Name}' of struct '{type.Name}' is an array without a length. An array of a shader has one: write [ArrayLength(n)] on the field.");
        return count;
    }

    /// <summary>The name of a struct of the program, which is written the first time a stage names it, after the structs its fields are.</summary>
    private string StructName(IRType type)
    {
        if (!_structNames.TryGetValue(type, out string? name)) throw Error($"the struct '{type.FullName}' is not part of the program.");
        if (!_stage.WrittenStructs.Add(type)) return name;

        var text = new StringBuilder();
        text.Append("struct ").Append(name).Append("\n{\n");
        foreach (IRField field in type.Fields)
        {
            IRType fieldType = field.Type;
            string length = "";
            if (fieldType.Kind == IRTypeKind.Array)
            {
                length = "[" + FieldLength(type, field).ToString(CultureInfo.InvariantCulture) + "]";
                fieldType = fieldType.ElementType!;
            }
            text.Append("    ").Append(TypeName(fieldType)).Append(' ').Append(FieldName(field)).Append(length).Append(";\n");
        }
        if (type.Fields.Count == 0) throw Error($"struct '{type.Name}' has no fields. A struct of a shader has one at least.");
        text.Append("};\n");
        _stage.Structs.Add(text.ToString());
        return name;
    }

    private string EnumMember(IRType type, object value)
    {
        long number = Convert.ToInt64(value, CultureInfo.InvariantCulture);
        bool unsigned = type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32;
        foreach (IREnumMember member in type.EnumMembers)
        {
            if (Convert.ToInt64(member.Value, CultureInfo.InvariantCulture) != number) continue;
            _stage.UsedEnumMembers.Add((type, member.Name));
            return _enumNames[type][member.Name];
        }

        // A value no member has (flags that are combined): the number.
        return Integer(number, unsigned);
    }

    private static string Integer(long number, bool unsigned)
    {
        if (unsigned) return unchecked((uint)number).ToString(CultureInfo.InvariantCulture) + "u";
        if (number == int.MinValue) return "(-2147483647 - 1)";
        return number < 0 ? "(" + number.ToString(CultureInfo.InvariantCulture) + ")" : number.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>An integer of 64 bits: "5L", "5UL".</summary>
    private static string LongInteger(long number, bool unsigned)
    {
        if (unsigned) return unchecked((ulong)number).ToString(CultureInfo.InvariantCulture) + "UL";
        if (number == long.MinValue) return "(-9223372036854775807L - 1L)";
        return number < 0 ? "(" + number.ToString(CultureInfo.InvariantCulture) + "L)" : number.ToString(CultureInfo.InvariantCulture) + "L";
    }

    /// <summary>
    /// The value a variable of C# has before anything is stored in it: zero. Of a vector and a
    /// matrix it is the constructor that takes one number, and of a struct "Name{}", which is
    /// every field as zero, an array in it included.
    /// </summary>
    private string Zero(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Enum:
                return type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32 ? "0u" : "0";
            case IRTypeKind.Primitive:
                TypeName(type);
                return type.Primitive switch
                {
                    IRPrimitive.Boolean => "false",
                    IRPrimitive.Single => "0.0f",
                    IRPrimitive.UInt32 => "0u",
                    IRPrimitive.Int64 => "0L",
                    IRPrimitive.UInt64 => "0UL",
                    _ => "0"
                };
            case IRTypeKind.Struct when type.NativeName != null:
                {
                    if (!MetalLayout.TryValueType(type, out ShaderValueType value)) throw Error($"a value of the type '{type.Name}' is made, which is no value: it is what a program gives the shader.");
                    string scalar = value.Scalar switch
                    {
                        ShaderScalarType.Bool => "false",
                        ShaderScalarType.Int => "0",
                        ShaderScalarType.UInt => "0u",
                        _ => "0.0f"
                    };
                    return $"{type.NativeName}({scalar})";
                }
            case IRTypeKind.Struct:
                return StructName(type) + "{}";
            default:
                throw Error($"a value of the type '{type.FullName}' is made, which the Metal Shading Language has nothing for.");
        }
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
