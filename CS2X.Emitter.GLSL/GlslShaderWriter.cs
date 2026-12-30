using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Core.Targets;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// Writes one shader: a class marked [ShaderEmit], as one source of GLSL for each of its stages,
/// and its metadata.
///
/// The class and the classes it derives from are one program. GLSL has no classes, so:
///
///   Fields of the classes are what a program that draws with the shader gives it. A field
///   whose type is a struct marked [ConstantBuffer] is a uniform block of its own; a texture
///   and a sampler are what they are; every other field is a constant that stands for itself,
///   and all of those together are one more uniform block, "Globals". GLSL for Vulkan has no
///   constant outside a block, and inside one a constant has a place that no driver decides,
///   so the same holds for OpenGL.
///
///   Methods are functions. "this" is not passed: the fields are global. A call of a virtual
///   method is a call of the override the class has, which is known here; "base.Method()" is a
///   call of the method of the base class, which is written as a function of its own, under
///   the name "Base_Method" where the override took the name.
///
///   A struct of the program is a struct. Its methods are functions that take the struct as
///   "self" ("inout" where the method changes it), its constructors functions that return it.
///   Static classes are functions and global variables named "Class_Member".
///
///   An enum is its integer: each member is a constant "Enum_Member".
///
/// A stage is a program of its own in GLSL, with "main" as its function. So each stage has a
/// source of its own, with only what its function reaches, each function after what it calls
/// (GLSL has no recursion), and a "main" the emitter writes: it makes the struct the stage
/// function reads out of the inputs of the stage, calls the function, and hands on what it returns.
///
/// The source follows the program: the statements as they are written, every operation in
/// parentheses. GLSL converts no number by itself in every version (GLSL ES converts none), so
/// every conversion of C# is written out, as the constructor it is in GLSL.
/// </summary>
internal sealed partial class GlslShaderWriter
{
    private enum FieldKind
    {
        Constant,
        Buffer,
        Texture,
        Sampler,

        /// <summary>A buffer of elements (StructuredBuffer, RWStructuredBuffer): a shader storage block.</summary>
        Elements,

        /// <summary>A texture the shader writes (RWTexture2D and the like): an image.</summary>
        Image,

        /// <summary>The scene a shader traces rays in (RaytracingAccelerationStructure): an accelerationStructureEXT.</summary>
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

        /// <summary>The name of the constant, the texture or the sampler; of a constant buffer the name of its uniform block.</summary>
        public string Name { get; }

        public FieldKind Kind { get; }

        /// <summary>
        /// Of a constant buffer: the name of the one member of its block, which is the struct. A
        /// block and a variable cannot share a name. Of a buffer of elements: the name of the
        /// array of its elements, which is the one member of its block.
        /// </summary>
        public string Member { get; set; } = "";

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

        /// <summary>The type of the value, or of one element when the field is an array.</summary>
        public IRType ValueType { get; set; } = null!;

        public int ArrayLength { get; set; }

        /// <summary>The slot the program asked for ([Slot], [ConstantBuffer(n)]), or -1.</summary>
        public int WantedSlot { get; set; } = -1;

        /// <summary>For OpenGL the binding point of a uniform block and the unit of a texture; for Vulkan what orders the bindings.</summary>
        public int Slot { get; set; } = -1;

        /// <summary>The binding of a buffer, a texture or a sampler where the graphics API binds by one (Vulkan), or -1.</summary>
        public int Binding { get; set; } = -1;

        public ShaderStages Stages { get; set; }

        /// <summary>The components of the value the class gives the field, in the order they are written, or null.</summary>
        public List<GlslNumber>? InitialValue { get; set; }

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

        /// <summary>The functions this one calls.</summary>
        public HashSet<Function> Calls { get; } = new();

        /// <summary>The fields of the shader this one names.</summary>
        public HashSet<ShaderField> Fields { get; } = new();

        /// <summary>
        /// Each index of a constant of the shader that is more than constants and counters of
        /// loops, as what is said of it where it is refused. GLSL ES 1.00 makes hardware take such an
        /// index in a vertex function alone, and which stage a function runs in is known when
        /// every function is written (<see cref="CheckIndexes"/>).
        /// </summary>
        public List<GlslRefusal> IndexesOfConstants { get; } = new();

        /// <summary>True for a function that has a ray query: the stage that runs it names the extension of GLSL.</summary>
        public bool TracesRays { get; set; }

        /// <summary>The functions of the stages of ray tracing this one calls (TraceRay, WorldRayOrigin), by their names in C#.</summary>
        public HashSet<string> RayCalls { get; } = new(StringComparer.Ordinal);

        /// <summary>The structs this one reports a hit with (ReportHit).</summary>
        public HashSet<IRType> Reports { get; } = new();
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

        /// <summary>The function of a stage of ray tracing the source is of: a shader has a source for each, and several of a kind.</summary>
        public RayFunction? Ray { get; set; }

        /// <summary>The fields of the shader a source of ray tracing reads: what its function reaches.</summary>
        public HashSet<ShaderField> RayFields { get; } = new();

        /// <summary>The numbers of the variables a source hands a ray what it carries in, and a callable function what it is given, by the type of each.</summary>
        public Dictionary<IRType, int> PayloadLocations { get; } = new();

        public Dictionary<IRType, int> CallableLocations { get; } = new();
        public List<IRType> UsedEnums { get; } = new();
        public List<string> Structs { get; } = new();
        public HashSet<IRType> WrittenStructs { get; } = new();

        /// <summary>The global variables and the functions, each after what it names.</summary>
        public List<string> Items { get; } = new();

        public HashSet<IRField> WrittenStatics { get; } = new();
        public HashSet<Function> Started { get; } = new();
        public HashSet<Function> Written { get; } = new();
        public HashSet<string> WrittenHelpers { get; } = new(StringComparer.Ordinal);

        /// <summary>The types of textures and samplers the stage names: GLSL ES has no precision for most of them unless the source says one.</summary>
        public SortedSet<string> TextureTypes { get; } = new(StringComparer.Ordinal);

        /// <summary>True when a texture is read without a sampler (Load), which GLSL for Vulkan has as an extension.</summary>
        public bool ReadsWithoutSampler { get; set; }

        public string Source { get; set; } = "";
    }

    private readonly IRProgram _program;
    private readonly IRRoot _root;
    private readonly GlslVersion _version;
    private readonly ShaderApi _api;
    private readonly GlslNames _names = new();

    /// <summary>The class of the shader and the classes it derives from, the first base first.</summary>
    private readonly List<IRType> _chain = new();

    private readonly Dictionary<IRField, ShaderField> _fields = new();
    private readonly List<ShaderField> _fieldOrder = new();
    private readonly Dictionary<IRMethod, Function> _functions = new();
    private readonly Dictionary<IRType, string> _structNames = new();
    private readonly Dictionary<IRField, string> _staticNames = new();
    private readonly Dictionary<IRType, Dictionary<string, string>> _enumNames = new();
    private readonly Dictionary<IRMethod, bool> _changesSelf = new();

    /// <summary>The names of the functions the emitter writes of its own, by what each is for.</summary>
    private readonly Dictionary<object, string> _helperNames = new();

    /// <summary>The names of the variables a value goes from the vertex function to the pixel function in, by its semantic.</summary>
    private readonly Dictionary<string, string> _interstageNames = new(StringComparer.Ordinal);

    /// <summary>OpenGL: the sampler each texture is read with.</summary>
    private readonly Dictionary<ShaderField, ShaderField> _samplerOf = new();

    private readonly List<StageText> _stages = new();

    /// <summary>The extensions that are on (<see cref="GlslExtensions"/>).</summary>
    private readonly HashSet<string> _extensions = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// True where the version leaves something to the graphics hardware and the build has not
    /// asked for it: GLSL ES 1.00 without the extension. Such a thing is refused where it would be written.
    /// </summary>
    private bool LeavesOut(string extension) => _version.IsEs100 && !_extensions.Contains(extension);

    /// <summary>The "#extension" lines of each stage: the extensions of GLSL that what the stage uses is written with.</summary>
    private readonly Dictionary<ShaderStage, SortedSet<string>> _extensionLines = new();

    /// <summary>
    /// Something the version of the build has by an extension of GLSL only, which not all
    /// graphics hardware has, so that a build has it only when the command line names it
    /// ("--target-extension gles-derivatives"). With the name the stage gets the "#extension"
    /// line, and true is returned. Without it the use is refused, with the name.
    /// </summary>
    /// <param name="extension">The name of the command line.</param>
    /// <param name="glName">The extension as GLSL names it: "GL_OES_standard_derivatives".</param>
    /// <param name="what">What is used, as a sentence without its full stop.</param>
    private bool With(string extension, string glName, ShaderStage stage, string what, IRSourceLocation? location, Func<string, GlslEmitException>? error = null)
    {
        if (_extensions.Contains(extension))
        {
            if (!_extensionLines.TryGetValue(stage, out SortedSet<string>? lines)) _extensionLines.Add(stage, lines = new SortedSet<string>(StringComparer.Ordinal));
            lines.Add(glName);
            return true;
        }
        string message = $"{what}. {_version.DisplayName} has that by the extension {glName} only, which not all graphics hardware has. Do without it, or {GlslExtensions.HintWith(extension, glName)}";
        Refuse(error != null ? error(message) : Error(message), location);
        return false;
    }

    private bool IsFor(string extension) => Analyzer.GLSL.ShaderExtensions.IsFor(extension, _version.Es, _version.Number);

    private readonly List<GlslRefusal> _refused = new();

    /// <summary>
    /// What the shader uses that its version leaves to the graphics hardware and no extension
    /// asked for, each use once. The shader is written to its end all the same, so that a build
    /// says all of it; nothing of a build with one of these is kept.
    /// </summary>
    public IReadOnlyList<GlslRefusal> Refused => _refused;

    private void Refuse(GlslEmitException error, IRSourceLocation? location)
    {
        var refusal = new GlslRefusal(error.Message, location);
        if (!_refused.Contains(refusal)) _refused.Add(refusal);
    }

    /// <summary>The stage that is being written.</summary>
    private StageText _stage = null!;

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
    private string _inputName = "";
    private string _outputName = "";

    /// <summary>The binding of the block of the loose constants where the graphics API binds by one (Vulkan), or -1.</summary>
    private int _constantsBinding = -1;

    /// <summary>The descriptor set of everything a shader for Vulkan binds: there is one.</summary>
    private const int DescriptorSet = 0;

    /// <summary>The name of the uniform block of the constants that are in no constant buffer.</summary>
    public const string GlobalsBlock = "Globals";

    /// <param name="apiVersion">The version of <paramref name="api"/> the shader is for, which its metadata says. Null is the oldest that takes the version of GLSL.</param>
    public GlslShaderWriter(IRProgram program, IRRoot root, GlslVersion version, ShaderApi api, GraphicsApi? apiVersion = null, IEnumerable<string>? extensions = null)
    {
        if (extensions != null) _extensions.UnionWith(extensions);
        _program = program;
        _root = root;
        _version = version;
        _api = api;
        _apiVersion = apiVersion ?? GlslCompiler.GraphicsApiOf(new GlslEmitterOptions { Version = version, Api = api });
    }

    private readonly GraphicsApi _apiVersion;

    private string ShaderName => _root.Type.Name;

    private bool IsVulkan => _api == ShaderApi.Vulkan;

    private GlslEmitException Error(string message) => new($"Shader '{_root.Type.FullName}': {message}");

    /// <summary>True for a value GLSL can switch over: an integer.</summary>
    public static bool IsSwitchValue(IRType type)
    {
        return type.Kind == IRTypeKind.Enum || (type.Kind == IRTypeKind.Primitive && type.Primitive is IRPrimitive.Int32 or IRPrimitive.UInt32);
    }

    /// <summary>The source of each stage the shader has, the vertex function first.</summary>
    public IReadOnlyList<(ShaderStage Stage, string? Function, string Source)> Write()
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
        if (_hullMethod != null)
        {
            // The patch constant function is part of the hull stage.
            _stage = new StageText(ShaderStage.Hull);
            _stages.Add(_stage);
            _patchConstant = Require(_patchConstantMethod!);
            _stage.Entry = _hull = Require(_hullMethod);
        }
        if (_domainMethod != null)
        {
            _stage = new StageText(ShaderStage.Domain);
            _stages.Add(_stage);
            _stage.Entry = _domain = Require(_domainMethod);
        }
        if (_geometryMethod != null)
        {
            _stage = new StageText(ShaderStage.Geometry);
            _stages.Add(_stage);
            _stage.Entry = _geometry = Require(_geometryMethod);
        }
        if (_amplificationMethod != null)
        {
            _stage = new StageText(ShaderStage.Amplification);
            _stages.Add(_stage);
            _stage.Entry = _amplification = Require(_amplificationMethod);
        }
        if (_meshMethod != null)
        {
            _stage = new StageText(ShaderStage.Mesh);
            _stages.Add(_stage);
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
        foreach (RayFunction ray in _rayFunctions)
        {
            // Each function of a stage of ray tracing is a source of its own.
            _stage = new StageText(ray.Stage) { Ray = ray };
            _stages.Add(_stage);
            _stage.Entry = ray.Function = Require(ray.Method);
        }

        MarkStages();
        if (IsRayTracing) CheckRayTracing();
        CheckIndexes();
        Place();
        CheckInterstage();
        foreach (StageText stage in _stages)
        {
            _stage = stage;
            stage.Source = Assemble(stage);
        }
        return _stages.Select(stage => (stage.Stage, stage.Ray?.Method.Name, stage.Source)).ToList();
    }

    // ---------------------------------------------------------------------------------------------
    // The fields of the shader
    // ---------------------------------------------------------------------------------------------

    private static bool Has(IReadOnlyList<IRAttribute> attributes, string name) => IRAttribute.Find(attributes, "CS2X." + name) != null;

    private static IRAttribute? Attribute(IReadOnlyList<IRAttribute> attributes, string name) => IRAttribute.Find(attributes, "CS2X." + name);

    private static bool IsTexture(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName is "sampler2D" or "sampler3D" or "samplerCube" or "sampler2DArray";

    private static bool IsSampler(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "sampler";

    /// <summary>A buffer of elements of the core library: StructuredBuffer&lt;T&gt; ("readonly buffer"), RWStructuredBuffer&lt;T&gt; ("buffer").</summary>
    private static bool IsElements(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "readonly buffer" or "buffer";

    /// <summary>What a geometry function writes its vertices to: PointStream&lt;T&gt;, LineStream&lt;T&gt;, TriangleStream&lt;T&gt;, whose name for GLSL is what a geometry shader says it writes.</summary>
    private static bool IsStream(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "points" or "line_strip" or "triangle_strip";

    /// <summary>The scene a shader traces rays in: RaytracingAccelerationStructure.</summary>
    private static bool IsScene(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "accelerationStructureEXT";

    /// <summary>A ray a function traces itself: RayQuery.</summary>
    private static bool IsRayQuery(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "rayQueryEXT";

    /// <summary>The extension of GLSL a ray query is written with.</summary>
    private const string RayQueryExtension = "GL_EXT_ray_query";

    /// <summary>The stages that run a function with a ray query.</summary>
    private ShaderStages _tracing;

    /// <summary>
    /// A shader traces a ray itself (a field that is a scene, a local that is a ray query).
    /// GLSL has that for Vulkan alone, in 4.60, by the extension GL_EXT_ray_query; the build is
    /// for Vulkan 1.2 or later and names the extension of the target, since a device traces
    /// rays only where it has VK_KHR_ray_query.
    /// </summary>
    private void RequireRayQuery(string what)
    {
        if (!IsVulkan)
        {
            throw Error($"{what}, and the build is for {(_version.Es ? "OpenGL ES" : "OpenGL")}, which traces no rays in any version. CS2X writes the ray queries of GLSL for Vulkan (--compiler glslc --arch glsl-4.60 --target vulkan-1.2).");
        }
        if (!_version.HasRayQuery)
        {
            throw Error($"{what}. {_version.DisplayName} traces no rays: GLSL has ray queries in 4.60, by the extension {RayQueryExtension}, and GLSL ES has none.");
        }
        if (_apiVersion.Major == 1 && _apiVersion.Minor < 2)
        {
            throw Error($"{what}, and the build is for Vulkan {_apiVersion.Major}.{_apiVersion.Minor}. A ray query is built for Vulkan 1.2 and later, which has the SPIR-V the extension VK_KHR_ray_query asks for (--target vulkan-1.2).");
        }
        if (!_extensions.Contains(GlslExtensions.VulkanRayQuery))
        {
            throw Error($"{what}. Vulkan traces a ray in a function only on a device that has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure, which not all graphics hardware has. To build it, {GlslExtensions.HintFeature(GlslExtensions.VulkanRayQuery)}");
        }
    }

    /// <summary>A texture of the core library that is written: RWTexture2D&lt;T&gt; and the like, which are images.</summary>
    private static bool IsImage(IRType type) => type.Kind == IRTypeKind.Struct && type.TypeArguments.Count == 1 && type.NativeName is "image2D" or "image3D" or "image2DArray";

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

    /// <summary>The name of a format in the layout of an image.</summary>
    private static string FormatName(ShaderTextureFormat format) => format switch
    {
        ShaderTextureFormat.Rgba32Float => "rgba32f",
        ShaderTextureFormat.Rgba16Float => "rgba16f",
        ShaderTextureFormat.R32Float => "r32f",
        ShaderTextureFormat.Rgba8Unorm => "rgba8",
        ShaderTextureFormat.Rgba8Snorm => "rgba8_snorm",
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
        IRType element = type.TypeArguments[0];
        shaderField.ElementType = element;
        shaderField.Writes = type.NativeName != "readonly buffer";
        if (shaderField.Kind == FieldKind.Elements)
        {
            if (!_version.HasStorageBlocks)
            {
                throw Error($"field '{field.Name}' is a buffer of elements ({type.Name}). {_version.DisplayName} has none: GLSL has shader storage blocks from 4.30 on and GLSL ES from 3.10 on.");
            }
            if (!GlslLayout.TryValueType(element, out _) && !(element.Kind == IRTypeKind.Struct && element.NativeName == null))
            {
                throw Error($"field '{field.Name}' is a buffer of '{element.FullName}', which an element cannot be: an element is a number, a vector, a matrix, or a struct of those.");
            }
            if (Attribute(field.Attributes, "Format") != null) throw Error($"field '{field.Name}' is a buffer of elements and has [Format], which is for a texture that is written.");
            return;
        }

        if (!_version.HasImages)
        {
            throw Error($"field '{field.Name}' is a texture that is written ({type.Name}). {_version.DisplayName} has none: GLSL has images from 4.20 on and GLSL ES from 3.10 on.");
        }
        if (!GlslLayout.TryValueType(element, out ShaderValueType texel) || texel.IsMatrix || !(texel.IsScalar || texel.Columns == 4)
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
                        throw Error($"field '{field.Name}' is an array without a length. An array of a shader has one: write [ArrayLength(n)] on the field.");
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
                else if (GlslLayout.TryValueType(valueType, out _) || (valueType.Kind == IRTypeKind.Struct && valueType.NativeName == null)) kind = FieldKind.Constant;
                else throw Error($"field '{field.Name}' has the type '{field.Type.FullName}', which nothing of a shader can be: a field of a shader is a constant (a number, a vector, a matrix, a struct of those), a constant buffer, a texture, a sampler, a buffer of elements, a texture that is written or the scene rays are traced in.");

                if (arrayLength > 0 && kind != FieldKind.Constant)
                {
                    throw Error($"field '{field.Name}' is an array of '{valueType.FullName}'. An array of a shader is an array of numbers, vectors, matrices or structs of those.");
                }

                var shaderField = new ShaderField(field, _names.Take(field.Name, GlslNames.Join(type.Name, field.Name)), kind) { ValueType = valueType, ArrayLength = arrayLength };
                if (kind is FieldKind.Elements or FieldKind.Image) ClassifyResource(shaderField, field, valueType);
                // What a scene asks of the build is known when the stages are: a shader of the stages of ray tracing asks for those.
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
    /// is "Base_Method"; then everything else of the program under "Type_Member". The functions
    /// the emitter writes of its own are named later: their names begin with what no name of a
    /// program begins with (<see cref="GlslNames.HelperPrefix"/>).
    /// </summary>
    private void TakeNames()
    {
        foreach (ShaderField field in _fieldOrder)
        {
            // Without uniform blocks a constant buffer is a uniform that is a struct, and its own name is the name of that uniform.
            if (field.Kind == FieldKind.Buffer) field.Member = _version.HasUniformBlocks ? _names.Take(field.Name + "_") : field.Name;

            // A buffer of elements is a block with one member, the array of its elements.
            if (field.Kind == FieldKind.Elements) field.Member = _names.Take(field.Name + "_");
        }
        _inputName = _names.Take("stage_input");
        _outputName = _names.Take("stage_output");

        for (int i = _chain.Count - 1; i >= 0; i--)
        {
            IRType type = _chain[i];
            var own = new HashSet<string>(StringComparer.Ordinal);
            foreach (IRMethod method in type.Methods)
            {
                if (!IsFunction(method) || method.Kind != IRMethodKind.Ordinary) continue;
                string name = GlslNames.Identifier(method.Name);

                // A second method of the same class with the name is an overload: "Name_2". One of a base class is "Base_Name".
                string otherwise = own.Contains(name) ? name : GlslNames.Join(type.Name, name);
                own.Add(name);
                _functions.Add(method, new Function(method, _names.Take(name, otherwise)));
            }
        }

        foreach (IRType type in _program.Types)
        {
            if (type.Kind == IRTypeKind.Enum)
            {
                var members = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (IREnumMember member in type.EnumMembers) members[member.Name] = _names.Take(GlslNames.Join(type.Name, member.Name));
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
            string prefix = type.Kind == IRTypeKind.Struct ? _structNames[type] : GlslNames.Identifier(type.Name);
            bool inChain = _chain.Contains(type);
            foreach (IRField field in type.StaticFields)
            {
                _staticNames.Add(field, inChain ? _names.Take(field.Name, GlslNames.Join(prefix, field.Name)) : _names.Take(GlslNames.Join(prefix, field.Name)));
            }
            if (inChain) continue;
            if (type.Kind == IRTypeKind.Class && !type.IsStatic) continue;
            foreach (IRMethod method in type.Methods)
            {
                if (!IsFunction(method)) continue;
                string name = method.Kind == IRMethodKind.Constructor ? "new" : GlslNames.Identifier(method.Name);
                _functions.Add(method, new Function(method, _names.Take(GlslNames.Join(prefix, name))));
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
        }
        if (IsRayTracing)
        {
            IRMethod? other = _vertexMethod ?? _pixelMethod ?? _computeMethod ?? _geometryMethod ?? _hullMethod ?? _patchConstantMethod ?? _domainMethod ?? _meshMethod ?? _amplificationMethod;
            if (other != null)
            {
                throw Error($"it has a {_rayFunctions[0].Words} ('{_rayFunctions[0].Method.Name}') and '{other.Name}', the function of another stage. The stages of ray tracing are a pipeline by themselves: write them in a shader of their own.");
            }
            foreach (RayFunction function in _rayFunctions)
            {
                if (function.Method.IsAbstract || function.Method.Body == null) throw Error($"the stage function '{function.Method.Name}' has no body in this class.");
                if (function.Method.IsStatic) throw Error($"the stage function '{function.Method.Name}' is static. A stage function is a method of the shader.");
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
        bool tessellates = _hullMethod != null || _patchConstantMethod != null || _domainMethod != null;
        if (tessellates)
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
            if (ReferenceEquals(method, _meshMethod) || ReferenceEquals(method, _amplificationMethod)) continue;
            if (ReferenceEquals(method, _computeMethod) || ReferenceEquals(method, _geometryMethod)) continue;
            if (ReferenceEquals(method, _hullMethod) || ReferenceEquals(method, _patchConstantMethod) || ReferenceEquals(method, _domainMethod)) continue;
            if (method.Parameters.Count > 1 || method.Parameters.Any(parameter => parameter.RefKind != IRRefKind.None))
            {
                throw Error($"the stage function '{method.Name}' takes more than the one struct its stage reads.");
            }
        }
        if (_computeMethod != null) ReadCompute(_computeMethod);
        if (tessellates) ReadTessellation();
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

    /// <summary>The most control points a patch has in every graphics API of GLSL (GL_MAX_PATCH_VERTICES, maxTessellationPatchSize).</summary>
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

    /// <summary>The parameters that are the control points of a patch, and how many they are.</summary>
    private readonly Dictionary<IRParameter, int> _patches = new();

    /// <summary>The attributes of a parameter of a stage function: an override need not repeat those of what it overrides.</summary>
    private static IReadOnlyList<IRAttribute> AttributesOf(IRParameter parameter, IRMethod? marked)
    {
        if (parameter.Attributes.Count == 0 && marked != null && parameter.Index < marked.Parameters.Count) return marked.Parameters[parameter.Index].Attributes;
        return parameter.Attributes;
    }

    private static string DomainName(int domain) => domain switch { 1 => "a triangle", 2 => "a quad", _ => "an isoline" };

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
                bool right = parameter.RefKind == IRRefKind.None && GlslLayout.TryValueType(parameter.Type, out ShaderValueType place) && place.Scalar == ShaderScalarType.Float && !place.IsMatrix && place.Columns == (_patchDomain == 1 ? 3 : 2);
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
            if (value == PatchValue.ControlPoints) _patches[parameter] = controlPoints;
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
                        if (_patches.TryGetValue(method.Parameters[i], out int points)) _patches[overridden.Parameters[i]] = points;
                    }
                }
            }
        }
        return patch;
    }

    private static bool IsUInt(IRParameter parameter) => parameter.RefKind == IRRefKind.None && parameter.Type.Kind == IRTypeKind.Primitive && parameter.Type.Primitive == IRPrimitive.UInt32;

    /// <summary>How many control points an array of them has that is a parameter of a function of the tessellation stages, or 0.</summary>
    private int ControlPointsOf(IRParameter parameter) => _patches.TryGetValue(parameter, out int points) ? points : 0;

    /// <summary>
    /// The three functions of a shader that tessellates: the version has tessellation shaders
    /// (GLSL from 4.00 on, GLSL ES from 3.20 on, and GLSL ES 3.10 by an extension), each has
    /// the form of its kind, and they fit each other: the hull function and the patch constant
    /// function read what the vertex function returns, the domain function reads what the two
    /// return, and the factors are those of the shape the domain function names. Vulkan
    /// tessellates only on a device with the feature for it, so there the build has to name
    /// the extension of the target.
    /// </summary>
    private void ReadTessellation()
    {
        IRMethod hull = _hullMethod!;
        IRMethod constant = _patchConstantMethod!;
        IRMethod domain = _domainMethod!;
        string has = $"it has a hull function ('{hull.Name}') and a domain function ('{domain.Name}')";
        if (IsVulkan)
        {
            if (!_extensions.Contains(GlslExtensions.VulkanTessellation))
            {
                throw Error($"{has}. Vulkan runs them only on a device that has the feature tessellationShader, which not all graphics hardware has. Draw without them, or {GlslExtensions.HintFeature(GlslExtensions.VulkanTessellation)}");
            }
            if (!_version.HasTessellation)
            {
                // GLSL ES 3.10 has the words of the tessellation shaders by this extension, whatever the graphics API is.
                foreach (ShaderStage stage in new[] { ShaderStage.Hull, ShaderStage.Domain })
                {
                    if (!_extensionLines.TryGetValue(stage, out SortedSet<string>? lines)) _extensionLines.Add(stage, lines = new SortedSet<string>(StringComparer.Ordinal));
                    lines.Add("GL_EXT_tessellation_shader");
                }
            }
        }
        else if (!_version.HasTessellation)
        {
            if (!IsFor(GlslExtensions.GlesTessellation))
            {
                throw Error($"{has}. {_version.DisplayName} has none: GLSL 4.00 and GLSL ES 3.20 are the first that tessellate, and GLSL ES 3.10 does by an extension.");
            }
            With(GlslExtensions.GlesTessellation, "GL_EXT_tessellation_shader", ShaderStage.Hull, has, null);
            With(GlslExtensions.GlesTessellation, "GL_EXT_tessellation_shader", ShaderStage.Domain, has, null);
        }

        // The shape, and how it is tessellated.
        _patchDomain = Attribute(_domainMarked!.Attributes, "Domain")!.Int32(0);
        if (_patchDomain < 1 || _patchDomain > 3) throw Error($"the domain function '{domain.Name}' does not say the shape of its patch: [Domain(PatchDomain.Triangle)], or Quad or Isoline.");
        IRAttribute attribute = Attribute(_hullMarked!.Attributes, "Hull")!;
        _partitioning = attribute.NamedArguments.TryGetValue("Partitioning", out object? divided) ? Convert.ToInt32(divided, CultureInfo.InvariantCulture) : 0;
        _outputTopology = attribute.NamedArguments.TryGetValue("OutputTopology", out object? made) ? Convert.ToInt32(made, CultureInfo.InvariantCulture) : 0;
        _outputControlPoints = attribute.NamedArguments.TryGetValue("OutputControlPoints", out object? points) ? Convert.ToInt32(points, CultureInfo.InvariantCulture) : 0;
        if (_partitioning < 1 || _partitioning > 4) throw Error($"the hull function '{hull.Name}' does not say how the edges of its patch are divided: [Hull(Partitioning = Partitioning.Integer, ...)], or FractionalEven or FractionalOdd.");
        if (_outputTopology < 1 || _outputTopology > 4) throw Error($"the hull function '{hull.Name}' does not say what its patch is tessellated into: [Hull(OutputTopology = OutputTopology.TriangleCW, ...)], or TriangleCCW, Line or Point.");
        if (_outputControlPoints < 1 || _outputControlPoints > MostControlPoints)
        {
            throw Error($"the hull function '{hull.Name}' does not say the control points its patch has when it leaves the function: [Hull(OutputControlPoints = n, ...)], with n from 1 to {MostControlPoints}.");
        }
        bool lines_ = _patchDomain == 3;
        if (lines_ ? _outputTopology is 3 or 4 : _outputTopology == 2)
        {
            throw Error(lines_
                ? $"the hull function '{hull.Name}' tessellates into triangles (OutputTopology.{(_outputTopology == 3 ? "TriangleCW" : "TriangleCCW")}), and the domain function '{domain.Name}' says the patch is an isoline, which is tessellated into lines: OutputTopology.Line, or Point."
                : $"the hull function '{hull.Name}' tessellates into lines (OutputTopology.Line), and the domain function '{domain.Name}' says the patch is {DomainName(_patchDomain)}, which is tessellated into triangles: OutputTopology.TriangleCW or TriangleCCW, or Point.");
        }
        if (_partitioning == 4)
        {
            throw Error($"the hull function '{hull.Name}' has Partitioning.Pow2, which Direct3D alone has: GLSL divides an edge into a whole number of parts (Integer, equal_spacing) or with two parts that grow (FractionalEven, FractionalOdd).");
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
        _constantsName = _names.Take("stage_constants");
    }

    /// <summary>The variable of "main" that holds what the patch constant function returned.</summary>
    private string _constantsName = "";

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

    /// <summary>What a patch is tessellated into, as the file of a shader says it.</summary>
    private ShaderPrimitive TessellatedPrimitive => _outputTopology switch { 1 => ShaderPrimitive.Points, 2 => ShaderPrimitive.Lines, _ => ShaderPrimitive.Triangles };

    /// <summary>What a function of the tessellation stages is given for a parameter: a variable of "main", or a value GLSL keeps.</summary>
    private string PatchArgument(IRParameter parameter) => _patchValues[parameter] switch
    {
        PatchValue.ControlPoints => _inputName,
        PatchValue.OutputControlPointId => "uint(gl_InvocationID)",
        PatchValue.PrimitiveId => "uint(gl_PrimitiveID)",
        PatchValue.DomainLocation => _patchDomain == 1 ? "gl_TessCoord" : "gl_TessCoord.xy",
        _ => _constantsName
    };

    /// <summary>
    /// The control points a stage reads: the variables the stage before it wrote, each with an
    /// element for every control point (the position as gl_in[i].gl_Position), put together
    /// as the array of structs the function of the stage takes.
    /// </summary>
    private void ReadControlPoints(IRType input, int count, string link, string reader, StringBuilder declarations, StringBuilder main)
    {
        var values = new List<string>();
        int next = 0;
        foreach (IRField field in StageFields(input, $"What the {reader} reads"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            Semantic? semantic = SemanticOf(field, false);
            if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
            {
                if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                CheckPointSize(builtin, field, "reads", reader);
                values.Add("gl_in[{0}]." + builtin.Name);
                continue;
            }
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref next);
            string name = InterstageName(field, semantic, link);
            if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
            declarations.Append(Interpolation(field, type)).Append("in ").Append(TypeName(field.Type)).Append(' ').Append(name).Append("[];\n");
            values.Add(name + "[{0}]");
        }
        main.Append("    ").Append(TypeName(input)).Append(' ').Append(_inputName).Append('[').Append(count.ToString(CultureInfo.InvariantCulture)).Append("];\n");
        for (int i = 0; i < count; i++)
        {
            string index = i.ToString(CultureInfo.InvariantCulture);
            main.Append("    ").Append(_inputName).Append('[').Append(index).Append("] = ").Append(TypeName(input)).Append('(');
            main.Append(string.Join(", ", values.Select(value => string.Format(CultureInfo.InvariantCulture, value, index)))).Append(");\n");
        }
    }

    /// <summary>The fields of what a patch constant function returns that are values of the program's own: neither the factors of the edges nor those of the inside.</summary>
    private IEnumerable<(IRField Field, ShaderValueType Type, Semantic? Semantic)> PatchValues(IRType constants)
    {
        foreach (IRField field in constants.Fields)
        {
            if (Has(field.Attributes, "TessFactor") || Has(field.Attributes, "InsideTessFactor")) continue;
            if (!GlslLayout.TryValueType(field.Type, out ShaderValueType type))
            {
                throw Error($"field '{field.Name}' of struct '{constants.Name}' has the type '{field.Type.FullName}'. What a patch constant function returns beside the tessellation factors is made of numbers, vectors and matrices.");
            }
            Semantic? semantic = SemanticOf(field, false);
            if (semantic is { } known && (known.Name.StartsWith("SV_", StringComparison.OrdinalIgnoreCase) || known.Name.Equals("PSIZE", StringComparison.OrdinalIgnoreCase)))
            {
                throw Error($"field '{field.Name}' of struct '{constants.Name}' has the semantic '{known.Name}', which names a value of a vertex that the graphics API keeps itself. What a patch constant function returns is one value for a whole patch: give the field another semantic, such as [TexCoord(0)].");
            }
            yield return (field, type, semantic);
        }
    }

    /// <summary>The locations of what goes from the hull stage to the domain stage for Vulkan: those of a control point, and behind them those of what is one for the patch.</summary>
    private int ControlPointLocations(IRType controlPoint)
    {
        int next = 0;
        foreach (IRField field in StageFields(controlPoint, "What the hull function returns"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            LocationOf(SemanticOf(field, false), type, StageStruct.Interstage, true, ref next);
        }
        return next;
    }

    /// <summary>
    /// The hull stage, a tessellation control shader. GLSL has neither a function that
    /// returns a control point nor one for what is one for the patch: the shader runs once for
    /// each control point the patch leaves it with and writes that one to an element of its
    /// "out" variables (the position to gl_out[gl_InvocationID].gl_Position), and any of the
    /// runs may write the factors (gl_TessLevelOuter, gl_TessLevelInner) and the "patch out"
    /// variables. So "main" makes the array of structs the functions read, calls the hull
    /// function and writes what it returns, and in the first run calls the patch constant
    /// function and writes what that one returns.
    /// </summary>
    private void WriteHullMain(StageText stage, StringBuilder declarations, StringBuilder main)
    {
        IRMethod hull = _hullMethod!;
        IRMethod constant = _patchConstantMethod!;
        declarations.Append("layout(vertices = ").Append(_outputControlPoints.ToString(CultureInfo.InvariantCulture)).Append(") out;\n");

        main.Append("void main()\n{\n");
        ReadControlPoints(_vertexMethod!.ReturnType, _inputControlPoints, "io_", "hull function", declarations, main);

        // What it returns: one control point.
        IRType output = hull.ReturnType;
        main.Append("    ").Append(TypeName(output)).Append(' ').Append(_outputName).Append(" = ").Append(stage.Entry!.Name).Append('(').Append(string.Join(", ", hull.Parameters.Select(PatchArgument))).Append(");\n");
        int place = 0;
        foreach (IRField field in StageFields(output, "What the hull function returns"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            Semantic? semantic = SemanticOf(field, false);
            string value = _outputName + "." + FieldName(field);
            if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
            {
                if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                CheckPointSize(builtin, field, "returns", "hull function");
                main.Append("    gl_out[gl_InvocationID].").Append(builtin.Name).Append(" = ").Append(value).Append(";\n");
                continue;
            }
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref place);
            string name = InterstageName(field, semantic, "ho_");
            if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
            declarations.Append(Interpolation(field, type)).Append("out ").Append(TypeName(field.Type)).Append(' ').Append(name).Append("[];\n");
            main.Append("    ").Append(name).Append("[gl_InvocationID] = ").Append(value).Append(";\n");
        }

        // What is one for the patch: the first run writes it.
        IRType constants = constant.ReturnType;
        main.Append("    if (gl_InvocationID == 0)\n    {\n");
        main.Append("        ").Append(TypeName(constants)).Append(' ').Append(_constantsName).Append(" = ").Append(Require(constant).Name).Append('(').Append(string.Join(", ", constant.Parameters.Select(PatchArgument))).Append(");\n");
        foreach (IRField field in constants.Fields)
        {
            bool ofEdges = Has(field.Attributes, "TessFactor");
            if (!ofEdges && !Has(field.Attributes, "InsideTessFactor")) continue;
            string level = ofEdges ? "gl_TessLevelOuter" : "gl_TessLevelInner";
            string value = _constantsName + "." + FieldName(field);
            if (field.Type.Kind != IRTypeKind.Array)
            {
                main.Append("        ").Append(level).Append("[0] = ").Append(value).Append(";\n");
                continue;
            }
            int length = Attribute(field.Attributes, "ArrayLength")?.Int32(0) ?? 0;
            for (int i = 0; i < length; i++)
            {
                string index = i.ToString(CultureInfo.InvariantCulture);
                main.Append("        ").Append(level).Append('[').Append(index).Append("] = ").Append(value).Append('[').Append(index).Append("];\n");
            }
        }
        foreach ((IRField field, ShaderValueType type, Semantic? semantic) in PatchValues(constants))
        {
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref place);
            string name = InterstageName(field, semantic, "po_");
            Interpolation(field, type);
            if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
            declarations.Append("patch out ").Append(TypeName(field.Type)).Append(' ').Append(name).Append(";\n");
            main.Append("        ").Append(name).Append(" = ").Append(_constantsName).Append('.').Append(FieldName(field)).Append(";\n");
        }
        main.Append("    }\n}\n");
    }

    /// <summary>
    /// The domain stage, a tessellation evaluation shader. It says the shape of the patch and
    /// how it is tessellated, which HLSL says at the hull function. "main" makes the array of
    /// the control points and the struct of what is one for the patch where the domain function
    /// takes them, calls the function, and hands on what it returns as a vertex function does.
    ///
    /// OpenGL draws the shape of a patch with its second direction upwards, and Direct3D and
    /// Vulkan with it downwards, so the same triangles go the other way round there: for
    /// OpenGL and OpenGL ES OutputTopology.TriangleCW is "ccw" and TriangleCCW is "cw", so
    /// that a shader is the same triangles for every graphics API.
    /// </summary>
    private void WriteDomainMain(StageText stage, StringBuilder declarations, StringBuilder main)
    {
        IRMethod domain = _domainMethod!;
        declarations.Append("layout(").Append(_patchDomain switch { 1 => "triangles", 2 => "quads", _ => "isolines" });
        declarations.Append(", ").Append(_partitioning switch { 1 => "equal_spacing", 2 => "fractional_even_spacing", _ => "fractional_odd_spacing" });
        if (_outputTopology is 3 or 4) declarations.Append(", ").Append((_outputTopology == 3) == IsVulkan ? "cw" : "ccw");
        if (_outputTopology == 1) declarations.Append(", point_mode");
        declarations.Append(") in;\n");

        main.Append("void main()\n{\n");
        IRType controlPoint = _hullMethod!.ReturnType;
        if (domain.Parameters.Any(parameter => _patchValues[parameter] == PatchValue.ControlPoints))
        {
            ReadControlPoints(controlPoint, _outputControlPoints, "ho_", "domain function", declarations, main);
        }
        if (domain.Parameters.Any(parameter => _patchValues[parameter] == PatchValue.Constants))
        {
            IRType constants = _patchConstantMethod!.ReturnType;
            main.Append("    ").Append(TypeName(constants)).Append(' ').Append(_constantsName).Append(";\n");
            foreach (IRField field in constants.Fields)
            {
                bool ofEdges = Has(field.Attributes, "TessFactor");
                if (!ofEdges && !Has(field.Attributes, "InsideTessFactor")) continue;
                string level = ofEdges ? "gl_TessLevelOuter" : "gl_TessLevelInner";
                string value = _constantsName + "." + FieldName(field);
                if (field.Type.Kind != IRTypeKind.Array)
                {
                    main.Append("    ").Append(value).Append(" = ").Append(level).Append("[0];\n");
                    continue;
                }
                int length = Attribute(field.Attributes, "ArrayLength")?.Int32(0) ?? 0;
                for (int i = 0; i < length; i++)
                {
                    string index = i.ToString(CultureInfo.InvariantCulture);
                    main.Append("    ").Append(value).Append('[').Append(index).Append("] = ").Append(level).Append('[').Append(index).Append("];\n");
                }
            }
            int place = ControlPointLocations(controlPoint);
            foreach ((IRField field, ShaderValueType type, Semantic? semantic) in PatchValues(constants))
            {
                int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref place);
                string name = InterstageName(field, semantic, "po_");
                if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
                declarations.Append("patch in ").Append(TypeName(field.Type)).Append(' ').Append(name).Append(";\n");
                main.Append("    ").Append(_constantsName).Append('.').Append(FieldName(field)).Append(" = ").Append(name).Append(";\n");
            }
        }

        // What it returns: a vertex, as a vertex function returns one.
        IRType output = domain.ReturnType;
        main.Append("    ").Append(TypeName(output)).Append(' ').Append(_outputName).Append(" = ").Append(stage.Entry!.Name).Append('(').Append(string.Join(", ", domain.Parameters.Select(PatchArgument))).Append(");\n");
        int next = 0;
        foreach (IRField field in StageFields(output, "What the domain function returns"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            Semantic? semantic = SemanticOf(field, false);
            string value = _outputName + "." + FieldName(field);
            if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
            {
                if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                CheckPointSize(builtin, field, "returns", "domain function");
                main.Append("    ").Append(builtin.Name).Append(" = ").Append(value).Append(";\n");
                continue;
            }
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref next);
            string name = InterstageName(field, semantic, "do_");
            if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
            declarations.Append(Interpolation(field, type)).Append("out ").Append(TypeName(field.Type)).Append(' ').Append(name).Append(";\n");
            main.Append("    ").Append(name).Append(" = ").Append(value).Append(";\n");
        }
        main.Append("}\n");
    }

    // ---- The geometry function -------------------------------------------------------------------

    private IRMethod? _geometryMethod;

    /// <summary>The method that is marked [Geometry], which an override need not repeat the attributes of.</summary>
    private IRMethod? _geometryMarked;

    /// <summary>The most vertices one run of the geometry function appends.</summary>
    private int _maxVertexCount;

    /// <summary>The parameter the geometry function reads the vertices of its primitive from, and how many those are.</summary>
    private IRParameter? _geometryVertices;

    private int _geometryVertexCount;

    /// <summary>The parameter the geometry function writes its vertices to. GLSL has no such value: a geometry shader has one stream, which EmitVertex() writes to.</summary>
    private IRParameter? _geometryStream;

    /// <summary>The function of the geometry stage that appends one vertex: it sets the variables the stage writes and calls EmitVertex().</summary>
    private string _appendName = "";

    /// <summary>The numbers one run of a geometry function writes at most, vertices times the numbers of one, that every graphics API of GLSL promises (GL_MAX_GEOMETRY_TOTAL_OUTPUT_COMPONENTS, maxGeometryTotalOutputComponents).</summary>
    private const int GeometryNumbers = 1024;

    /// <summary>The vertices one run of a geometry function writes that they promise (GL_MAX_GEOMETRY_OUTPUT_VERTICES, maxGeometryOutputVertices).</summary>
    private const int GeometryVertices = 256;

    /// <summary>The attributes of a parameter of the geometry function: an override need not repeat those of what it overrides.</summary>
    private IReadOnlyList<IRAttribute> GeometryAttributes(IRParameter parameter)
    {
        if (parameter.Attributes.Count == 0 && _geometryMarked != null && parameter.Index < _geometryMarked.Parameters.Count) return _geometryMarked.Parameters[parameter.Index].Attributes;
        return parameter.Attributes;
    }

    /// <summary>The primitive a geometry function reads, by the number of its vertices, and what a geometry shader of GLSL says it reads.</summary>
    private static (ShaderPrimitive Primitive, string Word) PrimitiveOf(int vertices) => vertices switch
    {
        1 => (ShaderPrimitive.Points, "points"),
        2 => (ShaderPrimitive.Lines, "lines"),
        3 => (ShaderPrimitive.Triangles, "triangles"),
        4 => (ShaderPrimitive.LinesAdjacency, "lines_adjacency"),
        6 => (ShaderPrimitive.TrianglesAdjacency, "triangles_adjacency"),
        _ => (ShaderPrimitive.None, "")
    };

    /// <summary>What a geometry function writes, by the type of its stream.</summary>
    private static ShaderPrimitive PrimitiveOf(IRType stream) => stream.NativeName switch
    {
        "points" => ShaderPrimitive.Points,
        "line_strip" => ShaderPrimitive.LineStrip,
        _ => ShaderPrimitive.TriangleStrip
    };

    /// <summary>True for a parameter of the geometry function that GLSL has no value for: the stream.</summary>
    private bool IsGeometryStream(IRParameter parameter) => ReferenceEquals(parameter, _geometryStream);

    /// <summary>
    /// The geometry function: the version has geometry shaders (GLSL from 1.50 on, GLSL ES from
    /// 3.20 on, and GLSL ES 3.10 by an extension the build has to name), it returns nothing,
    /// it says the most vertices of a run, and it takes the vertices of one primitive, as the
    /// vertex function returns them, and the stream it writes to. Vulkan runs a geometry
    /// function only on a device with the feature for it, so there the build has to name the
    /// extension of the target.
    /// </summary>
    private void ReadGeometry(IRMethod method)
    {
        string has = $"it has a geometry function ('{method.Name}')";
        if (IsVulkan)
        {
            if (!_extensions.Contains(GlslExtensions.VulkanGeometry))
            {
                throw Error($"{has}. Vulkan runs one only on a device that has the feature geometryShader, which not all graphics hardware has. Draw without one, or {GlslExtensions.HintFeature(GlslExtensions.VulkanGeometry)}");
            }
            if (!_version.HasGeometry)
            {
                // GLSL ES 3.10 has the words of a geometry shader by this extension, whatever the graphics API is.
                if (!_extensionLines.TryGetValue(ShaderStage.Geometry, out SortedSet<string>? lines)) _extensionLines.Add(ShaderStage.Geometry, lines = new SortedSet<string>(StringComparer.Ordinal));
                lines.Add("GL_EXT_geometry_shader");
            }
        }
        else if (!_version.HasGeometry)
        {
            if (!IsFor(GlslExtensions.GlesGeometry))
            {
                throw Error($"{has}. {_version.DisplayName} has none: GLSL 1.50 and GLSL ES 3.20 are the first that have, and GLSL ES 3.10 has them by an extension.");
            }
            With(GlslExtensions.GlesGeometry, "GL_EXT_geometry_shader", ShaderStage.Geometry, has, null);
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
        IRType appended = _geometryStream.Type.TypeArguments[0];
        int numbers = 0;
        foreach (IRField field in StageFields(appended, "What the geometry function appends"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            numbers += type.ComponentCount;
        }
        string api = IsVulkan ? "Vulkan" : _version.Es ? "OpenGL ES" : "OpenGL";
        string written = $"[Geometry(MaxVertexCount = {_maxVertexCount})]";
        if (_maxVertexCount > GeometryVertices)
        {
            throw Error($"the geometry function '{method.Name}' has {written}. {api} promises every device {GeometryVertices} vertices from one run of a geometry function ({(IsVulkan ? "maxGeometryOutputVertices" : "GL_MAX_GEOMETRY_OUTPUT_VERTICES")}); more work only on a device with a higher limit, and CS2X has no extension for it yet. Append fewer vertices.");
        }
        if ((long)_maxVertexCount * numbers > GeometryNumbers)
        {
            throw Error($"the geometry function '{method.Name}' has {written}, and a vertex it writes ('{appended.Name}') is {numbers} numbers: {(long)_maxVertexCount * numbers} numbers a run. {api} promises every device {GeometryNumbers} numbers from one run of a geometry function " +
                $"({(IsVulkan ? "maxGeometryTotalOutputComponents" : "GL_MAX_GEOMETRY_TOTAL_OUTPUT_COMPONENTS")}); more work only on a device with a higher limit, and CS2X has no extension for it yet. Append fewer vertices, or write less for each.");
        }
        _appendName = _names.TakeHelper("append");
    }

    /// <summary>The most threads a group has in OpenGL: in all and in each of the first two directions (the least GL_MAX_COMPUTE_WORK_GROUP_INVOCATIONS and GL_MAX_COMPUTE_WORK_GROUP_SIZE can be in OpenGL 4.3).</summary>
    private const int GroupThreads = 1024;

    /// <summary>The same in OpenGL ES 3.1 and in Vulkan (maxComputeWorkGroupInvocations, maxComputeWorkGroupSize).</summary>
    private const int SmallGroupThreads = 128;

    /// <summary>The most threads of a group in the third direction, in every graphics API.</summary>
    private const int GroupDepth = 64;

    /// <summary>
    /// The compute function: the version has one, it returns nothing, and its group has the
    /// threads every implementation of the graphics API has. OpenGL promises groups of 1024
    /// threads, OpenGL ES and Vulkan of 128: more is a limit of the device a program has to ask
    /// for, so more is refused. No extension of the target says that a build wants it.
    /// </summary>
    private void ReadCompute(IRMethod method)
    {
        if (!_version.HasCompute)
        {
            throw Error($"it has a compute function ('{method.Name}'). {_version.DisplayName} has none: GLSL 4.30 and GLSL ES 3.10 are the first that have.");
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
        if (_groupSize[0] > GroupThreads || _groupSize[1] > GroupThreads || _groupSize[2] > GroupDepth || threads > GroupThreads)
        {
            throw Error($"the compute function '{method.Name}' has {written}, a group of {threads} threads. A group has {GroupThreads} threads at most, {GroupThreads} in each of the first two directions and {GroupDepth} in the third.");
        }
        if ((IsVulkan || _version.Es) && (_groupSize[0] > SmallGroupThreads || _groupSize[1] > SmallGroupThreads || threads > SmallGroupThreads))
        {
            string api = IsVulkan ? "Vulkan" : "OpenGL ES";
            string limits = IsVulkan ? "maxComputeWorkGroupInvocations, maxComputeWorkGroupSize" : "GL_MAX_COMPUTE_WORK_GROUP_INVOCATIONS, GL_MAX_COMPUTE_WORK_GROUP_SIZE";
            throw Error($"the compute function '{method.Name}' has {written}, a group of {threads} threads. {api} promises every device a group of {SmallGroupThreads} threads, {SmallGroupThreads} in each of the first two directions and {GroupDepth} in the third " +
                $"({limits}); a larger group runs only on a device with higher limits, and CS2X has no extension for it yet. Use a smaller group.");
        }
        foreach (IRParameter parameter in method.Parameters) ThreadValue(parameter);
    }

    /// <summary>The numbers a thread of a compute function is told, by the attribute of the parameter that is one: the variable of GLSL that has it.</summary>
    private static readonly (string Attribute, string Variable, bool IsNumber)[] ThreadValues =
    {
        ("DispatchThreadId", "gl_GlobalInvocationID", false),
        ("GroupThreadId", "gl_LocalInvocationID", false),
        ("GroupId", "gl_WorkGroupID", false),
        ("GroupIndex", "gl_LocalInvocationIndex", true)
    };

    /// <summary>The variable of GLSL a parameter of the compute function is: which number of the thread.</summary>
    private string ThreadValue(IRParameter parameter)
    {
        // An override need not repeat the attributes of what it overrides.
        IReadOnlyList<IRAttribute> attributes = parameter.Attributes;
        if (attributes.Count == 0 && _computeMarked != null && parameter.Index < _computeMarked.Parameters.Count) attributes = _computeMarked.Parameters[parameter.Index].Attributes;
        foreach ((string attribute, string variable, bool isNumber) in ThreadValues)
        {
            if (!Has(attributes, attribute)) continue;
            bool right = parameter.RefKind == IRRefKind.None && GlslLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix
                && (isNumber ? type.IsScalar : type.Columns == 3);
            if (!right) throw Error($"parameter '{parameter.Name}' of the compute function '{_computeMethod!.Name}' is [{attribute}], which is a {(isNumber ? "uint" : "UInt3")} that is passed by value.");
            return variable;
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
        MarkRayStages();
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
            if (function.TracesRays) _tracing |= stage;
            foreach (ShaderField field in function.Fields) field.Stages |= stage;
            foreach (Function called in function.Calls)
            {
                if (seen.Add(called)) pending.Push(called);
            }
        }
    }

    /// <summary>
    /// GLSL ES 1.00 without the extension gles-dynamic-index: an index of a constant of the
    /// shader that is more than constants and counters of loops is one every hardware takes in
    /// a vertex function, and not in a pixel function (appendix A, section 5). What the pixel
    /// function runs is refused here.
    /// </summary>
    private void CheckIndexes()
    {
        if (_pixel == null || !LeavesOut(GlslExtensions.DynamicIndex)) return;
        var seen = new HashSet<Function> { _pixel };
        var pending = new Stack<Function>();
        pending.Push(_pixel);
        while (pending.Count > 0)
        {
            Function function = pending.Pop();
            foreach (GlslRefusal refusal in function.IndexesOfConstants)
            {
                if (!_refused.Contains(refusal)) _refused.Add(refusal);
            }
            foreach (Function called in function.Calls)
            {
                if (seen.Add(called)) pending.Push(called);
            }
        }
    }

    private static ShaderStages FlagOf(ShaderStage stage) => (ShaderStages)(1u << (int)stage);

    /// <summary>"vertex", "pixel", "compute": the stage in the words of a message and of the comment at the head of a source.</summary>
    private static string StageWords(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => "vertex",
        ShaderStage.Pixel => "pixel",
        ShaderStage.Geometry => "geometry",
        ShaderStage.Hull => "hull",
        ShaderStage.Domain => "domain",
        ShaderStage.Mesh => "mesh",
        ShaderStage.Amplification => "amplification",
        ShaderStage.RayGeneration => "ray generation",
        ShaderStage.Intersection => "intersection",
        ShaderStage.AnyHit => "any hit",
        ShaderStage.ClosestHit => "closest hit",
        ShaderStage.Miss => "miss",
        ShaderStage.Callable => "callable",
        _ => "compute"
    };

    // ---------------------------------------------------------------------------------------------
    // The values the class gives its fields
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A uniform block has no value a constant starts with, so none is written. The value is
    /// in the metadata, and a program sets the constant from there.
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
            if (field.Kind != FieldKind.Constant || field.ArrayLength > 0 || !GlslLayout.TryValueType(field.ValueType, out ShaderValueType type))
            {
                throw Error($"field '{field.Field.Name}' is given a value in the class. Only a constant that is a number, a vector or a matrix can have one; a program that draws with the shader sets everything else.");
            }
            var components = new List<GlslNumber>();
            if (!TryConstant(value, components) || components.Count != type.ComponentCount)
            {
                throw Error($"the value of the constant '{field.Field.Name}' is not constant. It can be made of numbers, of vectors and matrices of numbers, and of nothing that is computed when the shader runs.");
            }
            field.InitialValue = components;
        }
    }

    /// <summary>The numbers a constant expression is made of, in the order they are written.</summary>
    private static bool TryConstant(IRExpression expression, List<GlslNumber> components)
    {
        switch (expression)
        {
            case IRLiteral literal:
                switch (literal.Value)
                {
                    case bool flag: components.Add(GlslNumber.Integer(flag ? 1 : 0)); return true;
                    case null: return false;
                    case string: return false;
                    case char: return false;
                    case float or double or decimal:
                        components.Add(GlslNumber.Real(Convert.ToDouble(literal.Value, CultureInfo.InvariantCulture)));
                        return true;
                    case ulong unsigned:
                        components.Add(GlslNumber.Real(unsigned));
                        return true;
                    default:
                        components.Add(GlslNumber.Integer(Convert.ToInt64(literal.Value, CultureInfo.InvariantCulture)));
                        return true;
                }
            case IRDefault zero:
                if (!GlslLayout.TryValueType(zero.Type, out ShaderValueType zeroType)) return false;
                for (int i = 0; i < zeroType.ComponentCount; i++) components.Add(GlslNumber.Integer(0));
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
                    if (!GlslLayout.TryValueType(cast.Type, out ShaderValueType to)) return true;
                    for (int i = from; i < components.Count; i++)
                    {
                        GlslNumber number = components[i];
                        switch (to.Scalar)
                        {
                            case ShaderScalarType.Int or ShaderScalarType.UInt:
                                if (!number.IsInteger) components[i] = GlslNumber.Real(Math.Truncate(number.Value));
                                break;
                            case ShaderScalarType.Float or ShaderScalarType.Double:
                                components[i] = GlslNumber.Real(number.Value);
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

    private static bool TryConstruct(IRMethod constructor, IReadOnlyList<IRExpression> arguments, List<GlslNumber> components)
    {
        if (!GlslLayout.TryValueType(constructor.DeclaringType, out ShaderValueType type)) return false;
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
    /// Gives every field its place: the slot of a buffer and of a texture, and for a constant
    /// where it lies in its block (<see cref="GlslLayout"/>).
    ///
    /// The block of the constants that are in no buffer has slot 0 in a shader that has such
    /// constants, and the constant buffers are numbered from 1; a shader without them numbers
    /// from 0. These are the numbers a shader of HLSL has.
    ///
    /// For OpenGL the slot of a block is its binding point and the slot of a texture its
    /// unit. A sampler has no slot there: a texture of GLSL is read through one sampler, and the
    /// metadata lists the sampler at the unit of each texture it reads.
    /// </summary>
    private void Place()
    {
        CheckWritten();
        if (IsVulkan)
        {
            // What orders the bindings is what a shader of HLSL has for its registers: a buffer of elements that is
            // read is counted with the textures, and what is written (a buffer, a texture) by itself.
            // The scene rays are traced in is counted with them too.
            bool readsElements = _fieldOrder.Any(field => (field.Kind == FieldKind.Elements && !field.Writes) || field.Kind == FieldKind.Scene);
            Number(field => field.Kind is FieldKind.Texture or FieldKind.Scene || (field.Kind == FieldKind.Elements && !field.Writes), 0, readsElements ? "texture and buffer" : "texture");
            Number(field => field.Kind == FieldKind.Image || (field.Kind == FieldKind.Elements && field.Writes), 0, "written texture and buffer");
        }
        else
        {
            // OpenGL counts each kind by itself: the units of the textures, the binding points of the
            // shader storage blocks, and the image units of the textures that are written.
            Number(FieldKind.Texture, 0, "texture");
            Number(FieldKind.Elements, 0, "buffer");
            Number(FieldKind.Image, 0, "written texture");
        }
        if (IsVulkan) Number(FieldKind.Sampler, 0, "sampler");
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
                field.Size = GlslLayout.RoundUp(inside, GlslLayout.VectorSize);
            }
            else if (field.Kind == FieldKind.Elements)
            {
                int inside = 0;
                FlattenElement(field, "", field.ElementType!, 0, ref inside, out int alignment);
                field.Size = GlslLayout.RoundUp(inside, alignment);
            }
        }
        _constantsSize = GlslLayout.RoundUp(offset, GlslLayout.VectorSize);
        if (IsVulkan) Bind();

        foreach (ShaderField field in _fieldOrder)
        {
            if (field.InitialValue == null || field.Constants.Count != 1) continue;
            ShaderConstant constant = field.Constants[0];
            constant.DefaultValue = GlslLayout.Bytes(constant.Type, field.InitialValue, constant.Size);
            field.Constants[0] = constant;
        }
    }

    /// <summary>
    /// Vulkan. A buffer, a texture and a sampler are bound by a descriptor set and a binding in
    /// it. Each gets a binding of its own, all in one set (<see cref="DescriptorSet"/>),
    /// counted from 0 without a gap: the buffers in the order of their slots, the one of the
    /// loose constants first, which is slot 0; then the textures in the order of theirs, then
    /// the samplers. These are the bindings a shader of HLSL has that is built for Vulkan.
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

    /// <summary>What OpenGL promises of shader storage blocks and of image units in a pixel function: 8 of each (the least GL_MAX_FRAGMENT_SHADER_STORAGE_BLOCKS and GL_MAX_FRAGMENT_IMAGE_UNIFORMS can be).</summary>
    private const int PixelStorageLimit = 8;

    /// <summary>The shader storage blocks and the image units OpenGL ES 3.1 promises a compute function (the least GL_MAX_COMPUTE_SHADER_STORAGE_BLOCKS and GL_MAX_COMPUTE_IMAGE_UNIFORMS can be).</summary>
    private const int EsStorageLimit = 4;

    /// <summary>The buffers of elements and the textures that are written which Vulkan promises each function of a pipeline.</summary>
    private const int VulkanStorageLimit = 4;

    /// <summary>
    /// Which function may use a buffer of elements and a texture that is written is the
    /// graphics API's, and only what every implementation of the API has is written:
    ///
    /// OpenGL promises 8 shader storage blocks and 8 image units to a pixel function and none
    /// to a vertex function (the least GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS and
    /// GL_MAX_VERTEX_IMAGE_UNIFORMS can be is 0). OpenGL ES promises none to either: only a
    /// compute function has them there.
    ///
    /// Vulkan lets every function read a buffer of elements. With what it could write, a vertex
    /// function and a pixel function work only on a device with a feature for it
    /// (vertexPipelineStoresAndAtomics, fragmentStoresAndAtomics).
    ///
    /// A compute function has them in every API: 8 shader storage blocks and 8 image units in
    /// OpenGL, 4 and 4 in OpenGL ES, and in Vulkan 4 buffers of elements and 4 textures that
    /// are written for each function (maxPerStageDescriptorStorageBuffers,
    /// maxPerStageDescriptorStorageImages), which holds for a vertex and a pixel function that
    /// read buffers too.
    ///
    /// Three of these are extensions of the target, and without its name the use is refused:
    /// the two features of Vulkan (vulkan-vertex-stores, vulkan-fragment-stores) and a vertex,
    /// a hull, a domain or a geometry function of OpenGL that uses either (opengl-vertex-storage,
    /// which is no extension of OpenGL but a limit a device says). The rest is refused always.
    /// </summary>
    private void CheckWritten()
    {
        int blocks = 0;
        int images = 0;
        int limit = _version.Es ? EsStorageLimit : PixelStorageLimit;
        string api = _version.Es ? "OpenGL ES" : "OpenGL";
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind is not (FieldKind.Elements or FieldKind.Image)) continue;
            bool image = field.Kind == FieldKind.Image;
            string what = image ? "the texture" : "the buffer";
            // A geometry function and the functions of the tessellation stages are held to what a vertex function is: the graphics APIs promise them the same.
            bool inHull = (field.Stages & ShaderStages.Hull) != 0;
            bool inDomain = (field.Stages & ShaderStages.Domain) != 0;
            bool inGeometry = (field.Stages & ShaderStages.Geometry) != 0;
            bool inVertex = (field.Stages & ShaderStages.Vertex) != 0 || inGeometry || inHull || inDomain;
            bool inPixel = (field.Stages & ShaderStages.Pixel) != 0;
            bool inCompute = (field.Stages & ShaderStages.Compute) != 0;
            string function = (field.Stages & ShaderStages.Vertex) != 0 ? "vertex" : inHull ? "hull" : inDomain ? "domain" : inGeometry ? "geometry" : "pixel";
            if (IsVulkan)
            {
                // Each of the two features is an extension of the target: a function of its stages uses what is written only in a build that names it.
                bool before = field.Writes && inVertex && !_extensions.Contains(GlslExtensions.VulkanVertexStores);
                bool pixel = field.Writes && inPixel && !_extensions.Contains(GlslExtensions.VulkanFragmentStores);
                if (!before && !pixel) continue;
                if (!before) function = "pixel";
                string feature = before ? "vertexPipelineStoresAndAtomics" : "fragmentStoresAndAtomics";
                string extension = before ? GlslExtensions.VulkanVertexStores : GlslExtensions.VulkanFragmentStores;
                throw Error($"the {function} function uses {what} '{field.Name}', which a shader writes. Vulkan lets a {function} function use one only on a device with the feature {feature}, which not all graphics hardware has.{(image ? "" : " A buffer the function only reads is a StructuredBuffer, which every device takes.")} To build it as it is, {GlslExtensions.HintFeature(extension)}");
            }
            string kind = image ? "a texture that a shader writes (an image)" : "a buffer of elements (a shader storage block)";
            if (_version.Es && (inVertex || inPixel))
            {
                throw Error($"the {function} function uses {what} '{field.Name}'. OpenGL ES promises {kind} to a compute function alone: a device may have none for a vertex and a pixel function, and CS2X has no extension for it yet.");
            }
            if (inVertex && !_extensions.Contains(GlslExtensions.OpenGLVertexStorage))
            {
                string stage = function == "vertex" ? "VERTEX" : function == "hull" ? "TESS_CONTROL" : function == "domain" ? "TESS_EVALUATION" : "GEOMETRY";
                string least = image ? $"GL_MAX_{stage}_IMAGE_UNIFORMS" : $"GL_MAX_{stage}_SHADER_STORAGE_BLOCKS";
                throw Error($"the {function} function uses {what} '{field.Name}'. OpenGL promises {kind} to a pixel function and not to a {function} function, where a device may have none ({least} may be 0). To build it as it is, add '{BuildSelection.ExtensionOption} {GlslExtensions.OpenGLVertexStorage}', which builds it for the devices that have some: the program has to ask the device.");
            }
            if ((inPixel || inCompute || inVertex) && (image ? ++images : ++blocks) > limit)
            {
                string user = inCompute ? "compute" : inPixel ? "pixel" : function;
                throw Error($"the {user} function uses more than {limit} {(image ? "textures that a shader writes" : "buffers of elements")} ('{field.Name}' is one too many). {api} promises a {(inVertex && !inPixel ? "shader" : user + " function")} {limit}.");
            }
            if (field.WantedSlot >= limit)
            {
                throw Error($"'{field.Name}' asks for slot {field.WantedSlot}. {api} promises {limit} {(image ? "image units" : "binding points of shader storage blocks")}, so the slots are 0 to {limit - 1}.");
            }
        }

        // What a function may use at all comes first, and then how much of it: Vulkan counts for each function.
        if (IsVulkan)
        {
            foreach (StageText stage in _stages)
            {
                ShaderStages flag = FlagOf(stage.Stage);
                foreach (bool image in new[] { false, true })
                {
                    List<ShaderField> used = _fieldOrder.Where(field => field.Kind == (image ? FieldKind.Image : FieldKind.Elements) && (field.Stages & flag) != 0).ToList();
                    if (used.Count <= VulkanStorageLimit) continue;
                    throw Error($"the {StageWords(stage.Stage)} function uses {used.Count} {(image ? "textures that a shader writes" : "buffers of elements")} ('{used[VulkanStorageLimit].Name}' is one too many). Vulkan promises a function {VulkanStorageLimit} " +
                        $"({(image ? "maxPerStageDescriptorStorageImages" : "maxPerStageDescriptorStorageBuffers")}); more work only on a device with a higher limit, and CS2X has no extension for it yet.");
                }
            }
        }
    }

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

    /// <summary>Adds the constants a field is made of. <paramref name="offset"/> is in bytes.</summary>
    private void Flatten(ShaderField field, string name, IRType type, int arrayLength, ref int offset, List<ShaderConstant> constants, int origin)
    {
        if (GlslLayout.TryValueType(type, out ShaderValueType value))
        {
            int start = GlslLayout.Place(value, arrayLength, ref offset, out int size);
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

        // An array of structs is its elements one after the other, each named with its index ("Lights[1].Color").
        for (int i = 0; i < arrayLength; i++)
        {
            FlattenMembers(field, name + "[" + i.ToString(CultureInfo.InvariantCulture) + "].", type, ref offset, constants, origin);
        }
    }

    private void FlattenMembers(ShaderField field, string prefix, IRType type, ref int offset, List<ShaderConstant> constants, int origin)
    {
        int alignment = StructAlignment(type);
        offset = GlslLayout.RoundUp(offset, alignment);
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            Flatten(field, prefix + FieldName(member), memberType, length, ref offset, constants, origin);
        }

        // A struct is filled up to where the next one could start: nothing is packed into what is left of it.
        offset = GlslLayout.RoundUp(offset, alignment);
    }

    /// <summary>
    /// Adds the values an element of a buffer of elements is made of, each where it lies in the
    /// element. A shader storage block has the layout std430 (<see cref="GlslLayout"/>).
    /// <paramref name="alignment"/> is what the start of the value is a multiple of.
    /// </summary>
    private void FlattenElement(ShaderField field, string name, IRType type, int arrayLength, ref int offset, out int alignment)
    {
        if (GlslLayout.TryValueType(type, out ShaderValueType value))
        {
            int start = GlslLayout.Place(value, arrayLength, ref offset, out int size, std430: true);
            alignment = GlslLayout.Alignment(value, arrayLength > 0, std430: true);
            field.Constants.Add(new ShaderConstant { Name = name, Type = value, ArrayLength = arrayLength, Register = -1, Offset = start, Size = size, Stages = field.Stages, DefaultValue = Array.Empty<byte>() });
            return;
        }
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null)
        {
            throw Error($"'{(name.Length > 0 ? name : field.Name)}' has the type '{type.FullName}', which an element of a buffer cannot be made of: an element is a number, a vector, a matrix, or a struct of those.");
        }

        alignment = ElementAlignment(type);
        for (int i = 0; i < Math.Max(1, arrayLength); i++)
        {
            string prefix = arrayLength > 0 ? name + "[" + i.ToString(CultureInfo.InvariantCulture) + "]." : name.Length > 0 ? name + "." : "";
            offset = GlslLayout.RoundUp(offset, alignment);
            foreach (IRField member in type.Fields)
            {
                IRType memberType = MemberType(type, member, out int length);
                FlattenElement(field, prefix + FieldName(member), memberType, length, ref offset, out _);
            }

            // A struct is filled up to where the next one could start.
            offset = GlslLayout.RoundUp(offset, alignment);
        }
    }

    /// <summary>What the start of a struct is a multiple of in a shader storage block: what its members need.</summary>
    private int ElementAlignment(IRType type)
    {
        int alignment = 1;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            if (GlslLayout.TryValueType(memberType, out ShaderValueType value)) alignment = Math.Max(alignment, GlslLayout.Alignment(value, length > 0, std430: true));
            else if (memberType.Kind == IRTypeKind.Struct && memberType.NativeName == null) alignment = Math.Max(alignment, ElementAlignment(memberType));
        }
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

    /// <summary>What the start of a struct is a multiple of in a block: of what its members need, and of 16 bytes at least.</summary>
    private int StructAlignment(IRType type)
    {
        int alignment = GlslLayout.VectorSize;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            if (GlslLayout.TryValueType(memberType, out ShaderValueType value)) alignment = Math.Max(alignment, GlslLayout.Alignment(value, length > 0));
            else if (memberType.Kind == IRTypeKind.Struct && memberType.NativeName == null) alignment = Math.Max(alignment, StructAlignment(memberType));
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
        foreach (StageText stage in _stages)
        {
            bool compute = stage.Stage == ShaderStage.Compute;
            bool geometry = stage.Stage == ShaderStage.Geometry;
            bool hull = stage.Stage == ShaderStage.Hull;
            bool domain = stage.Stage == ShaderStage.Domain;
            bool mesh = stage.Stage == ShaderStage.Mesh;
            bool amplification = stage.Stage == ShaderStage.Amplification;
            int[] group = mesh ? _meshGroupSize : amplification ? _amplificationGroupSize : _groupSize;
            bool grouped = compute || mesh || amplification;
            stages.Add(new ShaderStageInfo
            {
                Stage = stage.Stage,
                Program = stages.Count,
                EntryPoint = "main",
                Name = stage.Entry!.Method.Name,
                Profile = _version.Directive,
                Literals = Array.Empty<ShaderLiteral>(),
                GroupSizeX = grouped ? group[0] : 0,
                GroupSizeY = grouped ? group[1] : 0,
                GroupSizeZ = grouped ? group[2] : 0,
                MaxVertices = geometry ? _maxVertexCount : mesh ? _meshVertexCount : 0,
                MaxPrimitives = mesh ? _meshPrimitiveCount : 0,
                InputPrimitive = geometry ? PrimitiveOf(_geometryVertexCount).Primitive : hull || domain ? ShaderPrimitive.Patches : ShaderPrimitive.None,
                OutputPrimitive = geometry ? PrimitiveOf(_geometryStream!.Type) : hull || domain ? TessellatedPrimitive : mesh ? (_meshLines ? ShaderPrimitive.Lines : ShaderPrimitive.Triangles) : ShaderPrimitive.None,
                InputControlPoints = hull ? _inputControlPoints : domain ? _outputControlPoints : 0,
                OutputControlPoints = hull ? _outputControlPoints : 0,
                PatchDomain = hull || domain ? (ShaderPatchDomain)_patchDomain : ShaderPatchDomain.None,
                Partitioning = hull ? (ShaderPartitioning)_partitioning : ShaderPartitioning.None,
                Clockwise = hull && _outputTopology == 3
            });
        }

        var desc = new ShaderMetadataDesc
        {
            Name = ShaderName,
            Language = _version.Language,
            LanguageVersion = _version.Text,
            Api = GlslCompiler.FileApiOf(_apiVersion),
            ApiMajor = _apiVersion.Major,
            ApiMinor = _apiVersion.Minor,
            Stages = stages.ToArray(),
            VertexInputs = _vertexMethod != null ? Inputs(_vertexMethod, StageStruct.VertexInput) : Array.Empty<ShaderElement>(),
            VertexOutputs = _vertexMethod != null ? Outputs(_vertexMethod, StageStruct.Interstage) : _meshMethod != null ? MeshOutputs() : _pixelMethod != null ? Inputs(_pixelMethod, StageStruct.Interstage) : Array.Empty<ShaderElement>(),
            MaxPayloadSize = IsRayTracing ? _rayPayloadSize : _payloadSize,
            MaxAttributeSize = _rayAttributeSize,
            HitGroups = HitGroups(),
            PixelOutputs = _pixelMethod != null ? Outputs(_pixelMethod, StageStruct.PixelOutput) : Array.Empty<ShaderElement>(),
            ConstantsSlot = _hasLooseConstants && _version.HasUniformBlocks ? 0 : -1,
            ConstantsSize = _constantsSize,
            ConstantsSet = SetOf(_constantsBinding),
            ConstantsBinding = _constantsBinding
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
                    scenes.Add(new ShaderAccelerationStructureInfo { Name = field.Name, Slot = field.Slot, Stages = field.Stages, Set = SetOf(field.Binding), Binding = field.Binding });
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
                            "image3D" => ShaderTextureKind.Texture3D,
                            "image2DArray" => ShaderTextureKind.Texture2DArray,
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
                            "sampler3D" => ShaderTextureKind.Texture3D,
                            "samplerCube" => ShaderTextureKind.TextureCube,
                            "sampler2DArray" => ShaderTextureKind.Texture2DArray,
                            _ => ShaderTextureKind.Texture2D
                        },
                        Slot = field.Slot,
                        Stages = field.Stages,
                        Set = SetOf(field.Binding),
                        Binding = field.Binding
                    });
                    break;
                case FieldKind.Sampler:
                    if (IsVulkan)
                    {
                        samplers.Add(new ShaderSamplerInfo { Name = field.Name, Slot = field.Slot, Stages = field.Stages, Texture = "", Set = SetOf(field.Binding), Binding = field.Binding });
                    }
                    break;
            }
        }

        // OpenGL: a sampler is the sampler of a texture: one entry for each texture it reads, at the unit of that texture.
        foreach (ShaderField texture in _fieldOrder)
        {
            if (IsVulkan || texture.Kind != FieldKind.Texture || !_samplerOf.TryGetValue(texture, out ShaderField? sampler)) continue;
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
        foreach (IRParameter parameter in method.Parameters) AddElements(parameter.Type, role, false, elements, ref location);
        return elements.ToArray();
    }

    private ShaderElement[] Outputs(IRMethod method, StageStruct role)
    {
        var elements = new List<ShaderElement>();
        if (role == StageStruct.PixelOutput && GlslLayout.TryValueType(method.ReturnType, out ShaderValueType color))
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
            if (!GlslLayout.TryValueType(field.Type, out ShaderValueType value)) continue;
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
                Location = LocationOf(semantic, value, role, written, ref location)
            });
            offsets[stream] = offset + (value.ComponentCount * 4);
        }
    }

    /// <summary>
    /// The location of a value of a struct a stage reads or writes, and -1 for one that has
    /// none. What a vertex is made of takes the next free ones in the order of the struct, one
    /// for each row of a matrix. A color the pixel function writes is at the location of its
    /// number ([Target(1)]: 1). What goes from the vertex function to the pixel function has a
    /// location for Vulkan, counted like those of a vertex; for OpenGL the two stages are
    /// linked by the names of the variables, which the emitter makes of the semantic, as
    /// Direct3D links by the semantic. A value the graphics API keeps itself (the position, the
    /// depth) has no location.
    /// </summary>
    private int LocationOf(Semantic? semantic, ShaderValueType value, StageStruct role, bool written, ref int next)
    {
        if (Builtin(semantic, role, written) != null) return -1;
        if (role == StageStruct.PixelOutput) return semantic?.Index ?? 0;
        if (role == StageStruct.Interstage && !IsVulkan) return -1;
        int location = next;
        next += value.Rows;
        return location;
    }

    private readonly record struct Semantic(string Name, int Index, bool WritesIndex)
    {
        /// <summary>"TEXCOORD1": what tells one value of a stage from another.</summary>
        public string Key => Name.ToUpperInvariant() + (WritesIndex ? Index.ToString(CultureInfo.InvariantCulture) : "");
    }

    /// <summary>
    /// The semantic of a field of a struct a stage reads or writes. GLSL has no semantics; they
    /// are the names Direct3D 10 and later has, so that the metadata of a shader reads the
    /// same whatever it was written as.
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

    /// <summary>A variable of GLSL that is a value the graphics API keeps itself, and the type it has.</summary>
    private readonly record struct BuiltinVariable(string Name, ShaderValueType Type);

    /// <summary>
    /// The variable of GLSL for a semantic the graphics API keeps itself, or null for a value
    /// that is the program's own. <paramref name="written"/> is true for what a stage returns.
    /// </summary>
    private BuiltinVariable? Builtin(Semantic? semantic, StageStruct role, bool written)
    {
        if (semantic is not { } known) return null;
        string name = known.Name.ToUpperInvariant();
        ShaderValueType float4 = ShaderValueType.Vector(ShaderScalarType.Float, 4);
        ShaderValueType integer = ShaderValueType.ScalarOf(ShaderScalarType.Int);
        ShaderValueType real = ShaderValueType.ScalarOf(ShaderScalarType.Float);
        switch (role)
        {
            case StageStruct.VertexInput:
                if (name == "SV_VERTEXID")
                {
                    if (!_version.HasVertexId)
                    {
                        // GLSL 1.10 and 1.20: by GL_EXT_gpu_shader4.
                        if (!IsFor(GlslExtensions.OpenGLGpuShader4)) throw Error($"the semantic '{known.Name}' is used. {_version.DisplayName} has no number of the vertex: GLSL has gl_VertexID from 1.30 on and GLSL ES from 3.00 on.");
                        With(GlslExtensions.OpenGLGpuShader4, "GL_EXT_gpu_shader4", ShaderStage.Vertex, $"the semantic '{known.Name}' is used, the number of the vertex (gl_VertexID)", null);
                    }
                    return new BuiltinVariable(IsVulkan ? "gl_VertexIndex" : "gl_VertexID", integer);
                }
                if (name == "SV_INSTANCEID")
                {
                    if (!_version.HasInstanceId)
                    {
                        // GLSL 1.10 and 1.20: by GL_EXT_gpu_shader4, which has the variable (it counts where the hardware draws instances).
                        if (!IsFor(GlslExtensions.OpenGLGpuShader4)) throw Error($"the semantic '{known.Name}' is used. {_version.DisplayName} has no number of the instance: GLSL has gl_InstanceID from 1.40 on and GLSL ES from 3.00 on.");
                        With(GlslExtensions.OpenGLGpuShader4, "GL_EXT_gpu_shader4", ShaderStage.Vertex, $"the semantic '{known.Name}' is used, the number of the instance (gl_InstanceID)", null);
                    }
                    return new BuiltinVariable(IsVulkan ? "gl_InstanceIndex" : "gl_InstanceID", integer);
                }
                break;
            case StageStruct.Interstage when written:
                if (name == "SV_POSITION") return new BuiltinVariable("gl_Position", float4);
                if (name == "PSIZE") return new BuiltinVariable("gl_PointSize", real);
                break;
            case StageStruct.Interstage:
                if (name == "SV_POSITION") return new BuiltinVariable("gl_FragCoord", float4);
                if (name == "SV_ISFRONTFACE") return new BuiltinVariable("gl_FrontFacing", ShaderValueType.ScalarOf(ShaderScalarType.Bool));
                break;
            case StageStruct.PixelOutput:
                if (name == "SV_DEPTH")
                {
                    if (!_version.HasDepthAndSeveralTargets)
                    {
                        // GLSL ES 1.00: by GL_EXT_frag_depth, under the name of the extension.
                        With(GlslExtensions.GlesFragDepth, "GL_EXT_frag_depth", ShaderStage.Pixel, $"the pixel function writes the depth ('{known.Name}')", null);
                        return new BuiltinVariable("gl_FragDepthEXT", real);
                    }
                    return new BuiltinVariable("gl_FragDepth", real);
                }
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
            throw Error($"the semantic '{known.Name}' is used in {where}. It names a value the graphics API keeps itself, and the GLSL target has no variable of GLSL for it there.");
        }
        return null;
    }

    // ---------------------------------------------------------------------------------------------
    // Types
    // ---------------------------------------------------------------------------------------------

    private static string FieldName(IRField field)
    {
        return field.NativeName ?? GlslNames.Unreserved(field.Name);
    }

    private string TypeName(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Void:
                return "void";
            case IRTypeKind.Enum:
                return type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32 ? Unsigned("uint") : "int";
            case IRTypeKind.Primitive:
                switch (type.Primitive)
                {
                    case IRPrimitive.Boolean: return "bool";
                    case IRPrimitive.Int32: return "int";
                    case IRPrimitive.UInt32: return Unsigned("uint");
                    case IRPrimitive.Single: return "float";
                    case IRPrimitive.Double:
                        if (!_version.HasDouble) throw Error($"a double is used. {_version.DisplayName} has none: GLSL 4.00 is the first version that has, and no version of GLSL ES does.");
                        if (IsVulkan && !_extensions.Contains(GlslExtensions.VulkanDouble))
                        {
                            // OpenGL 4.0 and later compute with doubles always. Vulkan has them as a feature a device may lack (shaderFloat64).
                            Refuse(Error($"a double is used. Vulkan computes with it only on a device that has the feature shaderFloat64, which not all graphics hardware has. Use float, or {GlslExtensions.HintFeature(GlslExtensions.VulkanDouble)}"), null);
                        }
                        return "double";
                    case IRPrimitive.Int64:
                    case IRPrimitive.UInt64:
                        throw Error("an integer of 64 bits is used. GLSL has none: its integers are int and uint, of 32 bits.");
                }
                break;
            case IRTypeKind.Struct:
                if (type.NativeName == null) return StructName(type);
                if (IsImage(type))
                {
                    // An image says the kind of its numbers in its name: image2D, iimage2D, uimage2D.
                    GlslLayout.TryValueType(type.TypeArguments[0], out ShaderValueType texel);
                    string image = (texel.Scalar == ShaderScalarType.Int ? "i" : texel.Scalar == ShaderScalarType.UInt ? "u" : "") + type.NativeName;
                    _stage.TextureTypes.Add(image);
                    return image;
                }
                if (IsElements(type)) throw Error($"a buffer of elements is used as a value ({type.Name}). It is a field of the shader and nothing else.");
                if (IsScene(type) && IsRayTracing) return type.NativeName;
                if (IsScene(type) || IsRayQuery(type))
                {
                    RequireRayQuery(IsScene(type) ? "a scene that rays are traced in is used (RaytracingAccelerationStructure)" : "a ray is traced (RayQuery)");
                    return type.NativeName;
                }
                if (IsTexture(type))
                {
                    if (type.NativeName == "sampler2DArray" && !_version.IsAtLeast(130, 300))
                    {
                        throw Error($"a texture that is an array of layers is used. {_version.DisplayName} has none: GLSL has sampler2DArray from 1.30 on and GLSL ES from 3.00 on.");
                    }
                    if (type.NativeName == "sampler3D" && !_version.IsAtLeast(110, 300))
                    {
                        // GLSL ES 1.00: by GL_OES_texture_3D.
                        With(GlslExtensions.GlesTexture3D, "GL_OES_texture_3D", _stage.Stage, "a texture of three dimensions is used (Texture3D)", null);
                    }
                    // GLSL for Vulkan has the texture apart from its sampler: "texture2D" where OpenGL has "sampler2D".
                    string texture = IsVulkan ? "texture" + type.NativeName.Substring("sampler".Length) : type.NativeName;
                    _stage.TextureTypes.Add(texture);
                    return texture;
                }
                if (IsSampler(type))
                {
                    if (IsVulkan)
                    {
                        _stage.TextureTypes.Add("sampler");
                        return "sampler";
                    }
                    throw Error("a sampler is used as a value. GLSL for OpenGL has no sampler apart from its texture: a sampler can only be named where a texture is read.");
                }
                if (type.NativeName.StartsWith("uvec", StringComparison.Ordinal)) return Unsigned(type.NativeName);
                if (type.NativeName.StartsWith("mat", StringComparison.Ordinal) && type.NativeName.Contains('x') && !_version.IsAtLeast(120, 300))
                {
                    throw Error($"a matrix that is not square is used ({type.Name}). {_version.DisplayName} has the square ones only: GLSL has {type.NativeName} from 1.20 on and GLSL ES from 3.00 on.");
                }
                return type.NativeName;
        }
        throw Error($"the type '{type.FullName}' is used, which GLSL has nothing for. A shader has bool, int, uint, float, the vectors and matrices of CS2X, enums and structs of those.");
    }

    /// <summary>A type of unsigned integers, which GLSL has from 1.30 on and GLSL ES from 3.00 on.</summary>
    private string Unsigned(string name)
    {
        if (_version.HasIntegersWithBits) return name;
        throw Error($"an unsigned integer is used. {_version.DisplayName} has none: GLSL has uint from 1.30 on and GLSL ES from 3.00 on.");
    }

    /// <summary>
    /// What an extern declaration of the core library is in the version that is written: the
    /// text of its [Glsl] or [Native] attribute, or the one of a [GlslBefore] attribute that names a
    /// version the shader is older than ("texture2D($s, $2)" where "texture" does not exist yet).
    /// </summary>
    private string? NativeOf(IRMethod method)
    {
        foreach (IRAttribute attribute in method.Attributes)
        {
            if (!attribute.Is("CS2X.GlslBefore")) continue;
            if (!_version.IsAtLeast(attribute.Int32(0), attribute.Int32(1)) && attribute.Text(2) is { Length: > 0 } text) return text;
        }
        return method.NativeName;
    }

    /// <summary>
    /// What an extern member of the core library is in a version that does not have it
    /// ([GlslVersion]) and has something for it all the same. The versions before GLSL 1.30
    /// and GLSL ES 3.00 read a level of a texture in a vertex function ("texture2DLod"), and
    /// an extension of GLSL gives a pixel function the same, the read with slopes, the read
    /// of one texel, and GLSL ES 1.00 the slopes themselves. Each of those is written only
    /// when the build names the extension (<see cref="With"/>), and refused with its name
    /// otherwise. Anything else the version does not have is refused as that.
    /// </summary>
    private string NativeInOldVersion(IRMethod method, string native, IRSourceLocation? location, Func<string, GlslEmitException> error)
    {
        IRAttribute? since = IRAttribute.Find(method.Attributes, "CS2X.GlslVersion");
        if (since == null || _version.IsAtLeast(since.Int32(0), since.Int32(1))) return native;

        string member = $"'{method.DeclaringType.Name}.{method.Name}'";
        ShaderStage stage = _stage.Stage;
        bool es = _version.IsEs100;
        // The functions of the old versions say the kind of the texture in their name.
        string kind = method.DeclaringType.NativeName switch { "sampler2D" => "2D", "samplerCube" => "Cube", "sampler3D" => "3D", _ => "" };
        string lod = es ? GlslExtensions.GlesTextureLod : GlslExtensions.OpenGLTextureLod;
        string lodName = es ? "GL_EXT_shader_texture_lod" : "GL_ARB_shader_texture_lod";
        switch (native)
        {
            case "dFdx" or "dFdy" or "fwidth" when es:
                With(GlslExtensions.GlesDerivatives, "GL_OES_standard_derivatives", stage, $"{member} is used, a slope", location, error);
                return native;

            case "textureLod($s, $2, $3)" when kind.Length > 0 && (es || !_version.Es):
                // A vertex function reads a level in every version. GLSL ES 1.00 has a texture of three dimensions by an extension that has this function too.
                if (stage == ShaderStage.Vertex) return $"texture{kind}Lod($s, $2, $3)";
                if (es && kind == "3D") break;
                With(lod, lodName, stage, $"{member} is used in what the pixel function runs, a read of a level the shader names", location, error);
                return es ? $"texture{kind}LodEXT($s, $2, $3)" : $"texture{kind}Lod($s, $2, $3)";

            case "textureGrad($s, $2, $3, $4)" when kind.Length > 0 && (es || !_version.Es):
                if (es && kind == "3D") break;
                With(lod, lodName, stage, $"{member} is used, a read with slopes the shader gives", location, error);
                return $"texture{kind}Grad{(es ? "EXT" : "ARB")}($s, $2, $3, $4)";

            case "texelFetch($t, $1.xy, $1.z)" when kind == "2D" && IsFor(GlslExtensions.OpenGLGpuShader4):
                With(GlslExtensions.OpenGLGpuShader4, "GL_EXT_gpu_shader4", stage, $"{member} is used, a read of one texel by its number", location, error);
                return "texelFetch2D($t, $1.xy, $1.z)";

            case "texelFetch($t, $1.xyz, $1.w)" when kind == "3D" && IsFor(GlslExtensions.OpenGLGpuShader4):
                With(GlslExtensions.OpenGLGpuShader4, "GL_EXT_gpu_shader4", stage, $"{member} is used, a read of one texel by its number", location, error);
                return "texelFetch3D($t, $1.xyz, $1.w)";
        }
        string where = es && kind == "3D" && stage == ShaderStage.Pixel && native.StartsWith("textureLod", StringComparison.Ordinal) ? " in a pixel function" : "";
        Refuse(error($"{member} is used{where}. {_version.DisplayName} does not have it{where}, and no extension CS2X writes gives it: {Since(since.Int32(0), since.Int32(1))}."), location);
        return native;
    }

    private static string Since(int desktop, int es)
    {
        static string Text(int number) => (number / 100).ToString(CultureInfo.InvariantCulture) + "." + (number % 100).ToString("00", CultureInfo.InvariantCulture);
        if (desktop == 0) return $"GLSL ES has it from {Text(es)} on, and no version of GLSL";
        if (es == 0) return $"GLSL has it from {Text(desktop)} on, and no version of GLSL ES";
        return $"GLSL has it from {Text(desktop)} on and GLSL ES from {Text(es)} on";
    }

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
        if (type.Fields.Count == 0) throw Error($"struct '{type.Name}' has no fields. GLSL has no struct without one.");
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
            if (!_stage.UsedEnums.Contains(type)) _stage.UsedEnums.Add(type);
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

    /// <summary>
    /// The value a variable of C# has before anything is stored in it: zero. GLSL has no cast
    /// that makes one of any type, so it is written out: of a vector and a matrix with the
    /// constructor that takes one number, of a struct member by member.
    /// </summary>
    private string Zero(IRType type)
    {
        switch (type.Kind)
        {
            case IRTypeKind.Enum:
                return type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32 ? "0u" : "0";
            case IRTypeKind.Primitive:
                return type.Primitive switch
                {
                    IRPrimitive.Boolean => "false",
                    IRPrimitive.Single => "0.0",
                    IRPrimitive.Double => "0.0lf",
                    IRPrimitive.UInt32 => "0u",
                    _ => "0"
                };
            case IRTypeKind.Struct when type.NativeName != null:
                {
                    if (!GlslLayout.TryValueType(type, out ShaderValueType value)) throw Error($"a value of the type '{type.Name}' is made, which is no value: it is what a program gives the shader.");
                    string scalar = value.Scalar switch
                    {
                        ShaderScalarType.Bool => "false",
                        ShaderScalarType.Int => "0",
                        ShaderScalarType.UInt => "0u",
                        ShaderScalarType.Double => "0.0lf",
                        _ => "0.0"
                    };
                    return $"{type.NativeName}({scalar})";
                }
            case IRTypeKind.Struct:
                {
                    string name = StructName(type);
                    var members = new List<string>();
                    foreach (IRField field in type.Fields)
                    {
                        members.Add(field.Type.Kind == IRTypeKind.Array ? ZeroArray(field.Type.ElementType!, FieldLength(type, field)) : Zero(field.Type));
                    }
                    return $"{name}({string.Join(", ", members)})";
                }
            default:
                throw Error($"a value of the type '{type.FullName}' is made, which GLSL has nothing for.");
        }
    }

    /// <summary>True for a struct of the program that has an array among its fields, or in a struct that is one of them.</summary>
    private static bool HoldsArray(IRType type)
    {
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null) return false;
        foreach (IRField field in type.Fields)
        {
            if (field.Type.Kind == IRTypeKind.Array || HoldsArray(field.Type)) return true;
        }
        return false;
    }

    /// <summary>An array of zeros: "float[3](0.0, 0.0, 0.0)".</summary>
    private string ZeroArray(IRType elementType, int length)
    {
        if (!_version.HasArrayValues)
        {
            throw Error($"an array is made as a value, by itself or in a struct that is made whole. {_version.DisplayName} has an array only as its elements: GLSL has arrays as values from 1.20 on and GLSL ES from 3.00 on. " +
                "A local that is an array ('float[] w = new float[3];') and a local that is such a struct and is set to zero are written for every version.");
        }
        string zero = Zero(elementType);
        return $"{TypeName(elementType)}[{length.ToString(CultureInfo.InvariantCulture)}]({string.Join(", ", Enumerable.Repeat(zero, length))})";
    }

    // ---------------------------------------------------------------------------------------------
    // The source of a stage
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The name of the variable a value goes from the vertex function to the pixel function in.
    /// It is made of the semantic ("io_TEXCOORD0"), so that the two stages agree on it whatever
    /// the field is called in the struct of each: OpenGL links the stages by these names.
    /// </summary>
    private string InterstageName(IRField field, Semantic? semantic, string link = "io_")
    {
        // What each stage behind the vertex stage writes has names of its own: a stage reads what the stage before
        // it wrote and writes what the next one reads, and the two are apart. "ho_" is what a hull function returns
        // and "po_" what is one for its patch, "do_" what a domain function returns, and "go_" what a geometry function appends.
        string key = link + " " + (semantic?.Key ?? "FIELD " + field.Name);
        if (!_interstageNames.TryGetValue(key, out string? name))
        {
            name = _names.Take(link + (semantic?.Key ?? field.Name));
            _interstageNames.Add(key, name);
        }
        return name;
    }

    /// <summary>The names the pixel stage reads: those of the last stage before it.</summary>
    private string PixelLink => _geometryMethod != null ? "go_" : _domainMethod != null ? "do_" : "io_";

    private IRField[] StageFields(IRType type, string what)
    {
        if (type.Kind != IRTypeKind.Struct || type.NativeName != null) throw Error($"{what} is '{type.FullName}', which is no struct of the program.");
        foreach (IRField field in type.Fields)
        {
            if (!GlslLayout.TryValueType(field.Type, out _))
            {
                throw Error($"field '{field.Name}' of struct '{type.Name}' has the type '{field.Type.FullName}'. {what} is made of numbers, vectors and matrices.");
            }
        }
        return type.Fields.ToArray();
    }

    /// <summary>
    /// OpenGL hands a value from the vertex function to the pixel function by the name of its
    /// variable, which is made of its semantic, and Vulkan by its location, which is its place
    /// in the struct. Either way every value the pixel function reads has to be one the vertex
    /// function writes, of the same type: a driver says so only when the program runs, and
    /// for Vulkan nothing says so at all.
    /// </summary>
    private void CheckInterstage()
    {
        if (_meshMethod != null)
        {
            // The pixel function reads what the mesh function writes, for a vertex or for a primitive.
            if (_pixelMethod != null && _pixelMethod.Parameters.Count > 0) CheckRead(MeshWritten(), _pixelMethod.Parameters[0].Type, "mesh function", "writes", "write");
            return;
        }
        if (_hullMethod != null)
        {
            // The hull function reads the struct the vertex function returns, and the domain function the one the hull function returns.
            Written(_vertexMethod!.ReturnType, "vertex function", "returns", "return");
            Written(_hullMethod.ReturnType, "hull function", "returns", "return");
        }
        IRMethod? before = _domainMethod ?? _vertexMethod;
        string beforeWords = _domainMethod != null ? "domain function" : "vertex function";
        if (_geometryMethod != null)
        {
            // The geometry function reads the struct the function before it returns, and the pixel function what the geometry function appends.
            Written(before!.ReturnType, beforeWords, "returns", "return");
            if (_pixelMethod != null && _pixelMethod.Parameters.Count > 0)
            {
                CheckInterstage(_geometryStream!.Type.TypeArguments[0], _pixelMethod.Parameters[0].Type, "geometry function", "appends", "append");
            }
            return;
        }
        if (before == null || _pixelMethod == null || _pixelMethod.Parameters.Count == 0) return;
        if (before.ReturnType.Kind != IRTypeKind.Struct || before.ReturnType.NativeName != null) throw Error($"the {beforeWords} '{before.Name}' does not return a struct of the program.");
        CheckInterstage(before.ReturnType, _pixelMethod.Parameters[0].Type, beforeWords, "returns", "return");
    }

    /// <summary>What a function hands to the next one, by the semantic of each value, with its type and its location.</summary>
    private Dictionary<string, (IRField Field, ShaderValueType Type, int Location)> Written(IRType written, string writer, string writes, string write)
    {
        var sources = new Dictionary<string, (IRField Field, ShaderValueType Type, int Location)>(StringComparer.Ordinal);
        int next = 0;
        foreach (IRField field in StageFields(written, $"What the {writer} {writes}"))
        {
            Semantic? semantic = SemanticOf(field, false);
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            if (Builtin(semantic, StageStruct.Interstage, true) != null) continue;
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref next);
            string key = semantic?.Key ?? "FIELD " + field.Name;
            if (!sources.TryAdd(key, (field, type, location)))
            {
                throw Error($"the {writer} {writes} '{sources[key].Field.Name}' and '{field.Name}' under one semantic ({semantic?.Key ?? field.Name}).");
            }
        }
        return sources;
    }

    private void CheckInterstage(IRType written, IRType read, string writer, string writes, string write)
    {
        CheckRead(Written(written, writer, writes, write), read, writer, writes, write);
    }

    private void CheckRead(Dictionary<string, (IRField Field, ShaderValueType Type, int Location)> sources, IRType read, string writer, string writes, string write)
    {
        int next = 0;
        foreach (IRField field in StageFields(read, "What the pixel function reads"))
        {
            Semantic? semantic = SemanticOf(field, false);
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            if (Builtin(semantic, StageStruct.Interstage, false) != null) continue;
            int location = LocationOf(semantic, type, StageStruct.Interstage, false, ref next);
            string key = semantic?.Key ?? "FIELD " + field.Name;
            string shown = semantic?.Key ?? "no semantic";
            if (!sources.TryGetValue(key, out (IRField Field, ShaderValueType Type, int Location) source))
            {
                throw Error($"the pixel function reads '{field.Name}' ({shown}), which the {writer} does not {write}.");
            }
            if (source.Type != type)
            {
                throw Error($"the pixel function reads '{field.Name}' ({shown}) as {type}, and the {writer} {writes} it as {source.Type}.");
            }
            if (source.Location != location)
            {
                throw Error($"for Vulkan the pixel function reads '{field.Name}' ({shown}) at location {location}, and the {writer} {writes} it at location {source.Location}: " +
                    "Vulkan hands a value over by its location, which is its place in the struct. Use one struct for both functions, or two with the same fields in the same order.");
            }
        }
    }

    /// <summary>"flat" for a value that is not interpolated: GLSL interpolates floats only.</summary>
    private string Interpolation(IRField field, ShaderValueType type)
    {
        switch (type.Scalar)
        {
            case ShaderScalarType.Float:
                return "";
            case ShaderScalarType.Int:
            case ShaderScalarType.UInt:
                if (!_version.HasIntegersWithBits)
                {
                    throw Error($"'{field.Name}' goes from the vertex function to the pixel function as {type}. {_version.DisplayName} hands over floats only: GLSL hands over integers from 1.30 on and GLSL ES from 3.00 on.");
                }
                return "flat ";
            default:
                throw Error($"'{field.Name}' goes from the vertex function to the pixel function as {type}. GLSL hands over floats and integers, and vectors and matrices of floats.");
        }
    }

    /// <summary>A value of the graphics API as the type a field has: itself, or a number converted.</summary>
    private string ReadBuiltin(BuiltinVariable builtin, IRField field, ShaderValueType type)
    {
        if (builtin.Type == type) return builtin.Name;
        if (builtin.Type.ComponentCount == 1 && type.ComponentCount == 1) return $"{TypeName(field.Type)}({builtin.Name})";
        throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
    }

    /// <summary>
    /// What a stage reads and writes, and its "main": it makes the struct the stage function
    /// reads, calls the function, and hands on what it returns.
    /// </summary>
    private void WriteMain(StageText stage, StringBuilder declarations, StringBuilder main)
    {
        if (stage.Ray != null)
        {
            WriteRayMain(stage, declarations, main);
            return;
        }
        if (stage.Stage == ShaderStage.Compute)
        {
            // A compute function reads no struct and returns nothing: the source says the threads of a group,
            // and each parameter is a variable GLSL keeps for the thread.
            declarations.Append("layout(local_size_x = ").Append(_groupSize[0]).Append(", local_size_y = ").Append(_groupSize[1]).Append(", local_size_z = ").Append(_groupSize[2]).Append(") in;\n");
            main.Append("void main()\n{\n    ").Append(stage.Entry!.Name).Append('(').Append(string.Join(", ", _computeMethod!.Parameters.Select(ThreadValue))).Append(");\n}\n");
            return;
        }

        if (stage.Stage == ShaderStage.Geometry)
        {
            WriteGeometryMain(stage, declarations, main);
            return;
        }
        if (stage.Stage == ShaderStage.Mesh)
        {
            WriteMeshMain(stage, declarations, main);
            return;
        }
        if (stage.Stage == ShaderStage.Amplification)
        {
            WriteAmplificationMain(stage, declarations, main);
            return;
        }
        if (stage.Stage == ShaderStage.Hull)
        {
            WriteHullMain(stage, declarations, main);
            return;
        }
        if (stage.Stage == ShaderStage.Domain)
        {
            WriteDomainMain(stage, declarations, main);
            return;
        }

        bool vertex = stage.Stage == ShaderStage.Vertex;
        IRMethod method = vertex ? _vertexMethod! : _pixelMethod!;
        main.Append("void main()\n{\n");

        string arguments = "";
        if (method.Parameters.Count == 1)
        {
            StageStruct role = vertex ? StageStruct.VertexInput : StageStruct.Interstage;
            IRType input = method.Parameters[0].Type;
            var values = new List<string>();
            int next = 0;
            foreach (IRField field in StageFields(input, vertex ? "What the vertex function reads" : "What the pixel function reads"))
            {
                GlslLayout.TryValueType(field.Type, out ShaderValueType type);
                Semantic? semantic = SemanticOf(field, vertex);
                if (Builtin(semantic, role, false) is { } builtin)
                {
                    values.Add(ReadBuiltin(builtin, field, type));
                    continue;
                }
                int location = LocationOf(semantic, type, role, false, ref next);
                string name;
                if (vertex)
                {
                    if (type.Scalar is ShaderScalarType.Bool or ShaderScalarType.Double)
                    {
                        throw Error($"field '{field.Name}' of what the vertex function reads is {type}. A vertex is made of floats and integers.");
                    }
                    name = _names.Take("in_" + field.Name);
                    if (_version.HasLocations)
                    {
                        declarations.Append("layout(location = ").Append(location).Append(") in ");
                    }
                    else
                    {
                        // The source cannot say the number of what a vertex is made of: a program does, by this name.
                        NamedByProgram(name, "in_" + field.Name, "glBindAttribLocation");
                        if (!_version.HasInAndOut && type.Scalar != ShaderScalarType.Float)
                        {
                            throw Error($"field '{field.Name}' of what the vertex function reads is {type}. A vertex of {_version.DisplayName} is made of floats: GLSL has integers in a vertex from 1.30 on and GLSL ES from 3.00 on.");
                        }
                        declarations.Append(_version.HasInAndOut ? "in " : "attribute ");
                    }
                }
                else
                {
                    // With a geometry function the pixel function reads what that one appends, and with a domain function and none what that one returns.
                    name = InterstageName(field, semantic, _meshMethod != null ? MeshLink(semantic, field) : PixelLink);
                    if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
                    if (IsPerPrimitive(semantic, field))
                    {
                        // One value for a whole primitive, which the mesh function wrote: the word is of the extension the mesh stage is written with.
                        declarations.Append("perprimitiveEXT ");
                        RequireMeshExtension(ShaderStage.Pixel);
                    }
                    declarations.Append(Interpolation(field, type)).Append(_version.HasInAndOut ? "in " : "varying ");
                }
                declarations.Append(TypeName(field.Type)).Append(' ').Append(name).Append(";\n");
                values.Add(name);
            }
            main.Append("    ").Append(TypeName(input)).Append(' ').Append(_inputName).Append(" = ").Append(TypeName(input)).Append('(').Append(string.Join(", ", values)).Append(");\n");
            arguments = _inputName;
        }

        string call = $"{stage.Entry!.Name}({arguments})";
        if (!vertex && GlslLayout.TryValueType(method.ReturnType, out _))
        {
            // A pixel function that returns the color itself and not a struct of what it writes.
            GlslLayout.TryValueType(method.ReturnType, out ShaderValueType color);
            string name = PixelTarget("Target", method.ReturnType, color, 0, true, declarations);
            main.Append("    ").Append(name).Append(" = ").Append(call).Append(";\n}\n");
            return;
        }
        if (method.ReturnType.Kind == IRTypeKind.Void)
        {
            main.Append("    ").Append(call).Append(";\n}\n");
            return;
        }

        StageStruct returns = vertex ? StageStruct.Interstage : StageStruct.PixelOutput;
        IRType output = method.ReturnType;
        main.Append("    ").Append(TypeName(output)).Append(' ').Append(_outputName).Append(" = ").Append(call).Append(";\n");
        int place = 0;
        IRField[] outputs = StageFields(output, vertex ? "What the vertex function returns" : "What the pixel function returns");

        // Before GLSL 1.30 one color is gl_FragColor, and more than one are gl_FragData[n], all of them.
        bool oneColor = !vertex && outputs.Count(field => Builtin(SemanticOf(field, false), returns, true) == null) == 1;
        foreach (IRField field in outputs)
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            Semantic? semantic = SemanticOf(field, false);
            string value = _outputName + "." + FieldName(field);
            if (Builtin(semantic, returns, true) is { } builtin)
            {
                if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                main.Append("    ").Append(builtin.Name).Append(" = ").Append(value).Append(";\n");
                continue;
            }
            int location = LocationOf(semantic, type, returns, true, ref place);
            string name;
            if (vertex)
            {
                name = InterstageName(field, semantic);
                if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
                declarations.Append(Interpolation(field, type)).Append(_version.HasInAndOut ? "out " : "varying ");
                declarations.Append(TypeName(field.Type)).Append(' ').Append(name).Append(";\n");
            }
            else
            {
                if (type.Scalar is ShaderScalarType.Bool or ShaderScalarType.Double || type.IsMatrix)
                {
                    throw Error($"field '{field.Name}' of what the pixel function returns is {type}. A pixel function writes floats and integers, and vectors of those.");
                }
                name = PixelTarget(field.Name, field.Type, type, location, oneColor && location == 0, declarations);
            }
            main.Append("    ").Append(name).Append(" = ").Append(value).Append(";\n");
        }
        main.Append("}\n");
    }

    /// <summary>
    /// The geometry stage. GLSL has neither the array of the vertices nor the stream: a
    /// geometry shader says once what it reads and what it writes, reads each value the vertex
    /// function wrote as an array with an element for each vertex of the primitive (the
    /// position as gl_in[i].gl_Position), and writes a vertex by setting its "out" variables
    /// and calling EmitVertex(). So "main" makes the array of structs the function reads, and
    /// a function of the stage appends a vertex: Append(v) of the stream is a call of it, and
    /// RestartStrip() is EndPrimitive().
    /// </summary>
    private void WriteGeometryMain(StageText stage, StringBuilder declarations, StringBuilder main)
    {
        IRMethod method = _geometryMethod!;
        string count = _geometryVertexCount.ToString(CultureInfo.InvariantCulture);
        declarations.Append("layout(").Append(PrimitiveOf(_geometryVertexCount).Word).Append(") in;\n");
        declarations.Append("layout(").Append(_geometryStream!.Type.NativeName).Append(", max_vertices = ").Append(_maxVertexCount.ToString(CultureInfo.InvariantCulture)).Append(") out;\n");

        // What it reads: the variables the vertex function writes, each with an element for every vertex of the primitive.
        IRType input = _geometryVertices!.Type.ElementType!;
        var values = new List<string>();
        int next = 0;
        foreach (IRField field in StageFields(input, "What the geometry function reads"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            Semantic? semantic = SemanticOf(field, false);
            if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
            {
                if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                CheckPointSize(builtin, field, "reads");
                values.Add("gl_in[{0}]." + builtin.Name);
                continue;
            }
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref next);
            string name = InterstageName(field, semantic, _domainMethod != null ? "do_" : "io_");
            if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
            declarations.Append(Interpolation(field, type)).Append("in ").Append(TypeName(field.Type)).Append(' ').Append(name).Append("[];\n");
            values.Add(name + "[{0}]");
        }

        // What it appends: the variables the pixel function reads, and the function that writes one vertex to them.
        IRType output = _geometryStream.Type.TypeArguments[0];
        var append = new StringBuilder();
        append.Append("void ").Append(_appendName).Append('(').Append(TypeName(output)).Append(" vertex)\n{\n");
        int place = 0;
        foreach (IRField field in StageFields(output, "What the geometry function appends"))
        {
            GlslLayout.TryValueType(field.Type, out ShaderValueType type);
            Semantic? semantic = SemanticOf(field, false);
            string value = "vertex." + FieldName(field);
            if (Builtin(semantic, StageStruct.Interstage, true) is { } builtin)
            {
                if (builtin.Type != type) throw Error($"field '{field.Name}' is {type}, and the value it names ({builtin.Name}) is {builtin.Type}.");
                CheckPointSize(builtin, field, "appends");
                append.Append("    ").Append(builtin.Name).Append(" = ").Append(value).Append(";\n");
                continue;
            }
            int location = LocationOf(semantic, type, StageStruct.Interstage, true, ref place);
            string name = InterstageName(field, semantic, "go_");
            if (location >= 0) declarations.Append("layout(location = ").Append(location).Append(") ");
            declarations.Append(Interpolation(field, type)).Append("out ").Append(TypeName(field.Type)).Append(' ').Append(name).Append(";\n");
            append.Append("    ").Append(name).Append(" = ").Append(value).Append(";\n");
        }
        append.Append("    EmitVertex();\n}\n");
        declarations.Append('\n').Append(append);

        main.Append("void main()\n{\n");
        main.Append("    ").Append(TypeName(input)).Append(' ').Append(_inputName).Append('[').Append(count).Append("];\n");
        for (int i = 0; i < _geometryVertexCount; i++)
        {
            string index = i.ToString(CultureInfo.InvariantCulture);
            main.Append("    ").Append(_inputName).Append('[').Append(index).Append("] = ").Append(TypeName(input)).Append('(');
            main.Append(string.Join(", ", values.Select(value => string.Format(CultureInfo.InvariantCulture, value, index)))).Append(");\n");
        }
        var arguments = new List<string>();
        foreach (IRParameter parameter in method.Parameters)
        {
            if (ReferenceEquals(parameter, _geometryVertices)) arguments.Add(_inputName);
            else if (!ReferenceEquals(parameter, _geometryStream)) arguments.Add("uint(gl_PrimitiveIDIn)");
        }
        main.Append("    ").Append(stage.Entry!.Name).Append('(').Append(string.Join(", ", arguments)).Append(");\n}\n");
    }

    /// <summary>
    /// The size of a point in a geometry function. OpenGL has it there. OpenGL ES has it by an
    /// extension of its own (GL_EXT_geometry_point_size) and Vulkan on a device with a feature
    /// for it (shaderTessellationAndGeometryPointSize); no extension of the target names
    /// either yet, so both are refused.
    /// </summary>
    private void CheckPointSize(BuiltinVariable builtin, IRField field, string does, string function = "geometry function")
    {
        if (builtin.Name != "gl_PointSize" || !(IsVulkan || _version.Es)) return;
        string why = IsVulkan
            ? "Vulkan has it there only on a device with the feature shaderTessellationAndGeometryPointSize"
            : $"OpenGL ES has it there by the extension {(function == "geometry function" ? "GL_EXT_geometry_point_size" : "GL_EXT_tessellation_point_size")} only";
        throw Error($"the {function} {does} the size of a point ('{field.Name}', PSIZE). {why}, which not all graphics hardware has, and CS2X has no extension for it yet.");
    }

    /// <summary>
    /// The variable a pixel function writes a color to, declared where the version has one to
    /// declare. From GLSL 3.30 and GLSL ES 3.00 on it is "out_Name" with its number in the
    /// source. GLSL 1.30 to 1.50 have the variable and no number for it: a program says the
    /// number by the name, as it does for what a vertex is made of. Before that a color is
    /// gl_FragColor, or gl_FragData[n] where the function writes more than one.
    /// </summary>
    private string PixelTarget(string fieldName, IRType fieldType, ShaderValueType type, int location, bool only, StringBuilder declarations)
    {
        if (_version.HasInAndOut)
        {
            string name = _names.Take("out_" + fieldName);
            if (_version.HasLocations) declarations.Append("layout(location = ").Append(location).Append(") ");
            else NamedByProgram(name, "out_" + fieldName, "glBindFragDataLocation");
            declarations.Append("out ").Append(TypeName(fieldType)).Append(' ').Append(name).Append(";\n");
            return name;
        }

        if (type != ShaderValueType.Vector(ShaderScalarType.Float, 4))
        {
            throw Error($"the pixel function writes '{fieldName}' as {type}. In {_version.DisplayName} a color is four floats (gl_FragColor): write a Float4. A color of another type is of GLSL 1.30 and GLSL ES 3.00.");
        }
        if (location > 0 && !_version.HasDepthAndSeveralTargets)
        {
            // GLSL ES 1.00 has one color a pixel function writes, and more by GL_EXT_draw_buffers.
            With(GlslExtensions.GlesDrawBuffers, "GL_EXT_draw_buffers", ShaderStage.Pixel, $"the pixel function writes the color '{fieldName}' to target {location}, and so more than one color", null);
        }
        return only ? "gl_FragColor" : "gl_FragData[" + location.ToString(CultureInfo.InvariantCulture) + "]";
    }

    /// <summary>
    /// A variable whose number the source cannot say, so a program says it by the name of the
    /// variable before it links the shader. The name is the one the metadata lets a program
    /// work out ("in_" and the name of the field), so no other name will do.
    /// </summary>
    private void NamedByProgram(string name, string wanted, string function)
    {
        if (name == wanted) return;
        throw Error($"the shader has something named '{wanted}'. In {_version.DisplayName} that is the name of a variable whose number a program says by this name ({function}): the source can say the number from GLSL 3.30 and GLSL ES 3.00 on. Give the other one another name.");
    }

    private string Assemble(StageText stage)
    {
        // These name the structs of the constants and of the stage, so they are made before the structs are written out.
        string uniforms = Uniforms(stage);
        var declarations = new StringBuilder();
        var main = new StringBuilder();
        WriteMain(stage, declarations, main);

        string what = StageWords(stage.Stage);
        var text = new StringBuilder();
        text.Append("#version ").Append(_version.Directive).Append('\n');
        text.Append("// ").Append(ShaderName).Append(": the ").Append(what).Append(" function '").Append(stage.Entry!.Name).Append("' as ").Append(_version.DisplayName);
        text.Append(" for ").Append(IsVulkan ? "Vulkan" : "OpenGL").Append(", written by CS2X from the class ").Append(_root.Type.FullName).Append(".\n");

        if (stage.ReadsWithoutSampler && IsVulkan)
        {
            // A texture read without a sampler ("Load"), which SPIR-V has and GLSL for Vulkan has by this extension only.
            text.Append("#extension GL_EXT_samplerless_texture_functions : require\n");
        }
        if (stage.Ray != null)
        {
            // The stages of ray tracing, which GLSL has by this extension only.
            text.Append("#extension ").Append(RayTracingExtension).Append(" : require\n");
        }
        if ((_tracing & FlagOf(stage.Stage)) != 0)
        {
            // A ray query, which GLSL has by this extension only.
            text.Append("#extension ").Append(RayQueryExtension).Append(" : require\n");
        }
        if (_extensionLines.TryGetValue(stage.Stage, out SortedSet<string>? extensionLines))
        {
            // What the stage uses that its version has by an extension ("--target-extension"): a driver without one refuses the shader here.
            foreach (string name in extensionLines) text.Append("#extension ").Append(name).Append(" : require\n");
        }
        if (_version.IsEs100)
        {
            // GLSL ES 1.00 has the highest precision in a pixel function only where the graphics hardware has it. Both
            // stages say the same: a constant that both read has to have one precision, or the two do not link.
            text.Append("\n#ifdef GL_FRAGMENT_PRECISION_HIGH\n");
            foreach (string precision in new[] { "highp", "mediump" })
            {
                text.Append("precision ").Append(precision).Append(" float;\nprecision ").Append(precision).Append(" int;\n");
                foreach (string type in stage.TextureTypes) text.Append("precision ").Append(precision).Append(' ').Append(type).Append(";\n");
                if (precision == "highp") text.Append("#else\n");
            }
            text.Append("#endif\n");
        }
        else if (_version.Es)
        {
            // GLSL ES has no precision of its own for a float in a pixel function, nor for some textures. A shader of C# computes with 32 bits.
            text.Append("\nprecision highp float;\nprecision highp int;\n");
            foreach (string type in stage.TextureTypes) text.Append("precision highp ").Append(type).Append(";\n");
        }

        foreach (IRType type in stage.UsedEnums)
        {
            text.Append('\n');
            bool unsigned = type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32;
            foreach (IREnumMember member in type.EnumMembers)
            {
                long value = Convert.ToInt64(member.Value, CultureInfo.InvariantCulture);
                text.Append("const ").Append(unsigned ? "uint " : "int ").Append(_enumNames[type][member.Name]).Append(" = ").Append(Bare(Integer(value, unsigned))).Append(";\n");
            }
        }
        foreach (string each in stage.Structs) text.Append('\n').Append(each);
        if (uniforms.Length > 0) text.Append('\n').Append(uniforms);
        if (declarations.Length > 0) text.Append('\n').Append(declarations);
        foreach (string item in stage.Items) text.Append('\n').Append(item);
        text.Append('\n').Append(main);
        return text.ToString();
    }

    /// <summary>"layout(std140, row_major, binding = 1) ": how a block lies, and where it is bound where the source can say so.</summary>
    private string BlockLayout(int slot, int binding)
    {
        var text = new StringBuilder("layout(std140, row_major");
        if (IsVulkan) text.Append(", set = ").Append(DescriptorSet).Append(", binding = ").Append(binding);
        else if (_version.HasBindingQualifiers) text.Append(", binding = ").Append(slot);
        return text.Append(") ").ToString();
    }

    private string TextureLayout(ShaderField field)
    {
        if (IsVulkan) return $"layout(set = {DescriptorSet}, binding = {field.Binding}) ";
        return _version.HasBindingQualifiers ? $"layout(binding = {field.Slot}) " : "";
    }

    /// <summary>"layout(std430, row_major, binding = 1) ": how a shader storage block lies, and where it is bound. Every version that has such a block says the binding in the source.</summary>
    private string ElementsLayout(ShaderField field)
    {
        return IsVulkan ? $"layout(std430, row_major, set = {DescriptorSet}, binding = {field.Binding}) " : $"layout(std430, row_major, binding = {field.Slot}) ";
    }

    /// <summary>"layout(rgba16f, binding = 1) ": what a texel of an image is, and its image unit.</summary>
    private string ImageLayout(ShaderField field)
    {
        string format = FormatName(field.Format);
        return IsVulkan ? $"layout(set = {DescriptorSet}, binding = {field.Binding}, {format}) " : $"layout({format}, binding = {field.Slot}) ";
    }

    /// <summary>
    /// What a program gives the shader, of that what the stage reads, in the order of the
    /// fields. The block of the loose constants is written whole in every stage that reads one
    /// of them: the stages of a program have to agree on a block.
    /// </summary>
    private string Uniforms(StageText stage)
    {
        ShaderStages flag = FlagOf(stage.Stage);

        // A shader of ray tracing has several sources of a stage, and each declares what its own function reads.
        bool Reads(ShaderField field) => stage.Ray != null ? stage.RayFields.Contains(field) : (field.Stages & flag) != 0;
        var text = new StringBuilder();
        if (!_version.HasUniformBlocks)
        {
            // No uniform blocks: every constant is a uniform by itself, and a constant buffer is one that is a struct.
            // A stage declares those it reads; a program sets each by its name.
            foreach (ShaderField field in _fieldOrder)
            {
                if (!Reads(field) || field.Kind is not (FieldKind.Constant or FieldKind.Buffer)) continue;
                string length = field.ArrayLength > 0 ? "[" + field.ArrayLength.ToString(CultureInfo.InvariantCulture) + "]" : "";
                text.Append("uniform ").Append(TypeName(field.ValueType)).Append(' ').Append(field.Kind == FieldKind.Buffer ? field.Member : field.Name).Append(length).Append(";\n");
            }
        }
        else if (_fieldOrder.Any(field => field.Kind == FieldKind.Constant && Reads(field)))
        {
            text.Append(BlockLayout(0, _constantsBinding)).Append("uniform ").Append(GlobalsBlock).Append("\n{\n");
            foreach (ShaderField field in _fieldOrder)
            {
                if (field.Kind != FieldKind.Constant) continue;
                string length = field.ArrayLength > 0 ? "[" + field.ArrayLength.ToString(CultureInfo.InvariantCulture) + "]" : "";
                text.Append("    ").Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(length).Append(";\n");
            }
            text.Append("};\n");
        }

        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind != FieldKind.Buffer || !Reads(field) || !_version.HasUniformBlocks) continue;
            if (text.Length > 0) text.Append('\n');
            text.Append(BlockLayout(field.Slot, field.Binding)).Append("uniform ").Append(field.Name).Append("\n{\n    ");
            text.Append(TypeName(field.ValueType)).Append(' ').Append(field.Member).Append(";\n};\n");
        }

        bool first = true;
        foreach (ShaderField field in _fieldOrder)
        {
            if (!Reads(field)) continue;
            if (field.Kind != FieldKind.Texture && !(field.Kind == FieldKind.Sampler && IsVulkan)) continue;
            if (first && text.Length > 0) text.Append('\n');
            first = false;
            text.Append(TextureLayout(field)).Append("uniform ").Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(";\n");
        }

        // A buffer of elements: a shader storage block whose one member is the array of the elements, which has no length.
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind != FieldKind.Elements || !Reads(field)) continue;
            if (text.Length > 0) text.Append('\n');
            text.Append(ElementsLayout(field)).Append(field.Writes ? "buffer " : "readonly buffer ").Append(field.Name).Append("\n{\n    ");
            text.Append(TypeName(field.ElementType!)).Append(' ').Append(field.Member).Append("[];\n};\n");
        }

        // A texture that is written: an image, which says its format and whether it is read, written or both.
        first = true;
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind != FieldKind.Image || !Reads(field)) continue;
            if (first && text.Length > 0) text.Append('\n');
            first = false;
            string access = field.IsRead && field.IsStored ? "" : field.IsStored ? "writeonly " : "readonly ";
            text.Append(ImageLayout(field)).Append("uniform ").Append(access).Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(";\n");
        }

        // The scene rays are traced in.
        first = true;
        foreach (ShaderField field in _fieldOrder)
        {
            if (field.Kind != FieldKind.Scene || !Reads(field)) continue;
            if (first && text.Length > 0) text.Append('\n');
            first = false;
            text.Append($"layout(set = {DescriptorSet}, binding = {field.Binding}) ").Append("uniform ").Append(TypeName(field.ValueType)).Append(' ').Append(field.Name).Append(";\n");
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
