using System.Globalization;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// The six stages of ray tracing: ray generation, intersection, any hit, closest hit, miss and
/// callable functions.
///
/// A shader that has them has no function of another stage. It is written as one library
/// (the profile "lib_6_3"): every function of a stage is marked [shader("...")] and every
/// other function is static, so the library exports the functions of the stages alone. dxc
/// compiles the whole file once, for Direct3D 12 as one DXIL library and for Vulkan as one
/// SPIR-V module with an entry point for each function, so every stage of the metadata names
/// the same program of the file.
///
/// A hit group is a name: the closest hit, the any hit and the intersection function that
/// carry it are the functions of the group, which a program gives a geometry of its scene.
/// </summary>
internal sealed partial class HlslShaderWriter
{
    /// <summary>One function of a stage of ray tracing.</summary>
    private sealed class RayFunction
    {
        public RayFunction(IRMethod method, IRMethod marked, ShaderStage stage, string words)
        {
            Method = method;
            Marked = marked;
            Stage = stage;
            Words = words;
        }

        public IRMethod Method { get; }

        /// <summary>The method that carries the attribute, which is the function or what it overrides.</summary>
        public IRMethod Marked { get; }

        public ShaderStage Stage { get; }

        /// <summary>"closest hit function".</summary>
        public string Words { get; }

        public string? HitGroup { get; set; }
        public Function? Function { get; set; }

        /// <summary>What the ray carries, for a miss, a closest hit and an any hit function; what a callable function is given.</summary>
        public IRType? Payload { get; set; }

        /// <summary>What is known of the hit, for a closest hit and an any hit function.</summary>
        public IRType? Attributes { get; set; }
    }

    /// <summary>The stages of ray tracing: the attribute of C#, the stage, the word of HLSL ([shader("...")]) and the stage in words.</summary>
    private static readonly (string Attribute, ShaderStage Stage, string Word, string Words)[] RayStages =
    {
        ("RayGeneration", ShaderStage.RayGeneration, "raygeneration", "ray generation function"),
        ("Intersection", ShaderStage.Intersection, "intersection", "intersection function"),
        ("AnyHit", ShaderStage.AnyHit, "anyhit", "any hit function"),
        ("ClosestHit", ShaderStage.ClosestHit, "closesthit", "closest hit function"),
        ("Miss", ShaderStage.Miss, "miss", "miss function"),
        ("Callable", ShaderStage.Callable, "callable", "callable function")
    };

    /// <summary>
    /// The functions of the core library that are for the stages of ray tracing, by their
    /// names in C#, and the stages whose functions may call each: what HLSL says.
    /// </summary>
    private static readonly Dictionary<string, ShaderStage[]> RayCalls = new(StringComparer.Ordinal)
    {
        ["TraceRay"] = new[] { ShaderStage.RayGeneration, ShaderStage.ClosestHit, ShaderStage.Miss },
        ["CallShader"] = new[] { ShaderStage.RayGeneration, ShaderStage.ClosestHit, ShaderStage.Miss, ShaderStage.Callable },
        ["ReportHit"] = new[] { ShaderStage.Intersection },
        ["IgnoreHit"] = new[] { ShaderStage.AnyHit },
        ["AcceptHitAndEndSearch"] = new[] { ShaderStage.AnyHit },
        ["DispatchRaysIndex"] = AllRayStages,
        ["DispatchRaysDimensions"] = AllRayStages,
        ["WorldRayOrigin"] = OfARay,
        ["WorldRayDirection"] = OfARay,
        ["RayTMin"] = OfARay,
        ["RayTCurrent"] = OfARay,
        ["IncomingRayFlags"] = OfARay,
        ["InstanceIndex"] = OfAHit,
        ["InstanceID"] = OfAHit,
        ["GeometryIndex"] = OfAHit,
        ["PrimitiveIndex"] = OfAHit,
        ["ObjectRayOrigin"] = OfAHit,
        ["ObjectRayDirection"] = OfAHit,
        ["ObjectToWorld3x4"] = OfAHit,
        ["WorldToObject3x4"] = OfAHit,
        ["HitKind"] = new[] { ShaderStage.AnyHit, ShaderStage.ClosestHit }
    };

    private static ShaderStage[] AllRayStages => new[] { ShaderStage.RayGeneration, ShaderStage.Intersection, ShaderStage.AnyHit, ShaderStage.ClosestHit, ShaderStage.Miss, ShaderStage.Callable };

    private static ShaderStage[] OfARay => new[] { ShaderStage.Intersection, ShaderStage.AnyHit, ShaderStage.ClosestHit, ShaderStage.Miss };

    private static ShaderStage[] OfAHit => new[] { ShaderStage.Intersection, ShaderStage.AnyHit, ShaderStage.ClosestHit };

    private readonly List<RayFunction> _rayFunctions = new();

    /// <summary>The hit groups, in the order their names first stand in the class.</summary>
    private readonly List<string> _hitGroups = new();

    /// <summary>The most bytes of what a ray carries, and of what is known of a hit.</summary>
    private int _rayPayloadSize;

    private int _rayAttributeSize;

    /// <summary>The fields of the shader that are scenes, with the words RequireRayQuery is given for each.</summary>
    private readonly List<string> _sceneFields = new();

    /// <summary>The most bytes of what is known of a hit in Direct3D 12 (D3D12_RAYTRACING_MAX_ATTRIBUTE_SIZE_IN_BYTES) and what Vulkan promises (maxRayHitAttributeSize).</summary>
    private const int MostAttributeBytes = 32;

    /// <summary>True for a shader with the stages of ray tracing, which is a library.</summary>
    private bool IsRayTracing => _rayFunctions.Count > 0;

    private static ShaderStages FlagOf(ShaderStage stage) => (ShaderStages)(1u << (int)stage);

    private static string StageNames(IEnumerable<ShaderStage> stages)
    {
        string[] words = stages.Select(stage => A(RayStages.First(each => each.Stage == stage).Words)).ToArray();
        return words.Length == 1 ? words[0] : string.Join(", ", words.Take(words.Length - 1)) + " and " + words[^1];
    }

    /// <summary>The function of a stage of ray tracing a method is, or null.</summary>
    private RayFunction? RayFunctionOf(IRMethod? method) => method == null ? null : _rayFunctions.FirstOrDefault(each => ReferenceEquals(each.Method, method));

    /// <summary>The word of HLSL for the stage of a method that is a function of a stage of ray tracing ("closesthit"), or null.</summary>
    private string? RayStageWord(IRMethod method)
    {
        RayFunction? function = RayFunctionOf(method);
        return function == null ? null : RayStages.First(each => each.Stage == function.Stage).Word;
    }

    /// <summary>A method that is marked as a function of a stage of ray tracing: found while the stages are.</summary>
    private void FindRayFunction(IRMethod marked, IRMethod method)
    {
        foreach ((string attribute, ShaderStage stage, _, string words) in RayStages)
        {
            if (!Has(marked.Attributes, attribute)) continue;
            if (RayFunctionOf(method) is { } other)
            {
                if (other.Stage == stage) continue;
                throw Error($"'{method.Name}' is marked as {A(other.Words)} and as {A(words)}. A method is the function of one stage.");
            }
            var function = new RayFunction(method, marked, stage, words);
            if (stage is ShaderStage.Intersection or ShaderStage.AnyHit or ShaderStage.ClosestHit)
            {
                function.HitGroup = Attribute(marked.Attributes, attribute)!.Text(0);
                if (string.IsNullOrWhiteSpace(function.HitGroup))
                {
                    throw Error($"the {words} '{method.Name}' names no hit group. The text of [{attribute}(\"...\")] is the name of the hit group the function belongs to.");
                }
            }
            _rayFunctions.Add(function);
        }
    }

    /// <summary>
    /// The stages of ray tracing: the version has them (HLSL 6.3 is the first with libraries of
    /// them), the graphics API has them (Direct3D 12, and Vulkan from 1.2 on, for which dxc
    /// writes them) and the build names the extension of the API, since a device traces rays
    /// only where it has the feature; and each function has the parameters of its stage.
    /// </summary>
    private void ReadRayTracing()
    {
        RayFunction first = _rayFunctions[0];
        string has = $"it has {A(first.Words)} ('{first.Method.Name}')";
        if (!_version.IsAtLeast(6, 3))
        {
            throw Error($"{has}. HLSL {_version.Name} has no stages of ray tracing: HLSL 6.3 is the first that has.");
        }
        if (_api == ShaderApi.Vulkan)
        {
            if (_apiVersion.Major == 1 && _apiVersion.Minor < 2)
            {
                throw Error($"{has}, and the build is for Vulkan {_apiVersion.Major}.{_apiVersion.Minor}. dxc writes the stages of ray tracing for Vulkan 1.2 and later (--target vulkan-1.2).");
            }
            if (!_extensions.Contains(HlslExtensions.VulkanRayTracing))
            {
                throw Error($"{has}. Vulkan runs the stages of ray tracing only on a device that has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure, which not all graphics hardware has. To build it, {HlslExtensions.Hint(HlslExtensions.VulkanRayTracing)}");
            }
        }
        else
        {
            if (_apiVersion.Major != 12)
            {
                throw Error($"{has}, and the build is for Direct3D {_apiVersion.Major}. Direct3D 12 is the first that traces rays (--target d3d-12).");
            }
            if (!_extensions.Contains(HlslExtensions.Direct3DRayTracing))
            {
                throw Error($"{has}. Direct3D 12 runs the stages of ray tracing only on a device with DirectX Raytracing (RaytracingTier of D3D12_FEATURE_D3D12_OPTIONS5 is D3D12_RAYTRACING_TIER_1_0 or more), which not all graphics hardware has. To build it, {HlslExtensions.Hint(HlslExtensions.Direct3DRayTracing)}");
            }
        }
        if (!_rayFunctions.Any(each => each.Stage == ShaderStage.RayGeneration))
        {
            throw Error($"{has} and no ray generation function. Rays start in a ray generation function: write one in the shader too ([RayGeneration]).");
        }

        foreach (RayFunction function in _rayFunctions)
        {
            IRMethod method = function.Method;
            if (method.ReturnType.Kind != IRTypeKind.Void)
            {
                throw Error($"the {function.Words} '{method.Name}' returns a value. A function of a stage of ray tracing returns nothing.");
            }
            switch (function.Stage)
            {
                case ShaderStage.RayGeneration:
                case ShaderStage.Intersection:
                    if (method.Parameters.Count > 0)
                    {
                        string instead = function.Stage == ShaderStage.RayGeneration ? "DispatchRaysIndex() says which run of the grid it is" : "the functions of a ray say what it is asked about (ObjectRayOrigin(), ObjectRayDirection(), PrimitiveIndex())";
                        throw Error($"the {function.Words} '{method.Name}' has parameters. It takes nothing: {instead}.");
                    }
                    break;
                case ShaderStage.Miss:
                    if (method.Parameters.Count != 1 || !IsPayload(method.Parameters[0]))
                    {
                        throw Error($"the miss function '{method.Name}' takes what the ray carries and nothing else: one struct marked [RayPayload] that is passed with 'ref'.");
                    }
                    function.Payload = method.Parameters[0].Type;
                    break;
                case ShaderStage.Callable:
                    if (method.Parameters.Count != 1 || method.Parameters[0].RefKind != IRRefKind.Ref || !IsPlainStruct(method.Parameters[0].Type))
                    {
                        throw Error($"the callable function '{method.Name}' takes one struct that is passed with 'ref', which the function that calls it gives it (CallShader), and nothing else.");
                    }
                    function.Payload = method.Parameters[0].Type;
                    RaySizeOf(function.Payload, 0, method.Parameters[0].Name, "a callable function is given");
                    break;
                default:
                    if (method.Parameters.Count != 2 || !IsPayload(method.Parameters[0]) || method.Parameters[1].RefKind != IRRefKind.In || !IsAttributes(method.Parameters[1].Type))
                    {
                        throw Error($"the {function.Words} '{method.Name}' takes what the ray carries (a struct marked [RayPayload] that is passed with 'ref') and then what is known of the hit (a struct that is passed with 'in': BuiltInTriangleIntersectionAttributes for triangles, or what the intersection function of the hit group reports), and nothing else.");
                    }
                    function.Payload = method.Parameters[0].Type;
                    function.Attributes = method.Parameters[1].Type;
                    break;
            }
            if (function.Stage is ShaderStage.Miss or ShaderStage.AnyHit or ShaderStage.ClosestHit)
            {
                _rayPayloadSize = Math.Max(_rayPayloadSize, RaySizeOf(function.Payload!, 0, method.Parameters[0].Name, "a ray carries"));
            }
            if (function.Attributes != null) TakeAttributes(function.Attributes, method.Parameters[1].Name);
        }

        foreach (RayFunction function in _rayFunctions.Where(each => each.HitGroup != null))
        {
            if (!_hitGroups.Contains(function.HitGroup!)) _hitGroups.Add(function.HitGroup!);
            RayFunction? same = _rayFunctions.FirstOrDefault(each => !ReferenceEquals(each, function) && each.Stage == function.Stage && each.HitGroup == function.HitGroup);
            if (same != null)
            {
                throw Error($"'{same.Method.Name}' and '{function.Method.Name}' are both the {function.Words} of the hit group '{function.HitGroup}'. A hit group has one function of a kind.");
            }
        }
    }

    private static bool IsPlainStruct(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == null;

    /// <summary>A stage in words with its article: "an any hit function".</summary>
    private static string A(string words) => ("aeiou".IndexOf(words[0]) >= 0 ? "an " : "a ") + words;

    private static bool IsPayloadType(IRType type) => IsPlainStruct(type) && Has(type.Attributes, "RayPayload");

    private static bool IsPayload(IRParameter parameter) => parameter.RefKind == IRRefKind.Ref && IsPayloadType(parameter.Type);

    private static bool IsTriangleAttributes(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName == "BuiltInTriangleIntersectionAttributes";

    private static bool IsAttributes(IRType type) => IsPlainStruct(type) || IsTriangleAttributes(type);

    /// <summary>What is known of a hit: its bytes count, and Direct3D 12 and Vulkan take 32 at most.</summary>
    private void TakeAttributes(IRType type, string name)
    {
        int size = IsTriangleAttributes(type) ? 8 : RaySizeOf(type, 0, name, "is known of a hit");
        if (size > MostAttributeBytes)
        {
            throw Error($"what is known of a hit ('{type.Name}') is {size} bytes. It is {MostAttributeBytes} bytes at most (D3D12_RAYTRACING_MAX_ATTRIBUTE_SIZE_IN_BYTES of Direct3D 12, and what Vulkan promises as maxRayHitAttributeSize).");
        }
        _rayAttributeSize = Math.Max(_rayAttributeSize, size);
    }

    /// <summary>The bytes of a value the stages of ray tracing hand each other, as Direct3D counts them: its numbers one after the other.</summary>
    private int RaySizeOf(IRType type, int arrayLength, string name, string what)
    {
        int count = Math.Max(1, arrayLength);
        if (HlslLayout.TryValueType(type, out ShaderValueType value)) return value.ComponentCount * value.ScalarSize * count;
        if (!IsPlainStruct(type))
        {
            throw Error($"'{name}' has the type '{type.FullName}', which what {what} cannot be made of: it is a struct of numbers, vectors, matrices, and arrays and structs of those.");
        }
        int size = 0;
        foreach (IRField member in type.Fields)
        {
            IRType memberType = MemberType(type, member, out int length);
            size += RaySizeOf(memberType, length, name + "." + member.Name, what);
        }
        return size * count;
    }

    /// <summary>
    /// A call of a function of the core library that is for the stages of ray tracing: noted
    /// with the function that calls it, so that the stages can be held to it once every
    /// function is written, and checked for what the call itself has to be.
    /// </summary>
    private void TakeRayCall(Function? caller, IRMethod? callerMethod, IRMethod method, IReadOnlyList<IRExpression> arguments, Func<string, HlslEmitException> error)
    {
        string name = method.Name;
        if (!IsRayTracing)
        {
            throw error($"{name} is called, a function of the stages of ray tracing, and the shader has no such stage. It is called in a shader with a ray generation function ([RayGeneration]); a function of another stage traces a ray with a ray query (RayQuery).");
        }
        caller?.RayCalls.Add(name);
        switch (name)
        {
            case "TraceRay":
                if (arguments[0] is not IRFieldAccess { Field: var sceneField } || !_fields.TryGetValue(sceneField, out ShaderField? scene) || scene.Kind != FieldKind.Scene)
                {
                    throw error("a ray is traced in something that is no field of the shader. The scene of TraceRay is a field of the shader with the type RaytracingAccelerationStructure.");
                }
                if (!IsPayloadType(arguments[7].Type))
                {
                    throw error($"a ray is traced that carries a '{arguments[7].Type.Name}'. What a ray carries is a struct marked [RayPayload].");
                }
                _rayPayloadSize = Math.Max(_rayPayloadSize, RaySizeOf(arguments[7].Type, 0, arguments[7].Type.Name, "a ray carries"));
                break;
            case "CallShader":
                if (!IsPlainStruct(arguments[1].Type))
                {
                    throw error($"a callable function is given a '{arguments[1].Type.Name}'. What it is given is a struct of the shader.");
                }
                RaySizeOf(arguments[1].Type, 0, arguments[1].Type.Name, "a callable function is given");
                break;
            case "ReportHit":
                if (!IsPlainStruct(arguments[2].Type))
                {
                    throw error($"a hit is reported with a '{arguments[2].Type.Name}'. What is known of a hit is a struct of the shader.");
                }
                TakeAttributes(arguments[2].Type, arguments[2].Type.Name);
                caller?.Reports.Add(arguments[2].Type);
                break;
            case "IgnoreHit":
            case "AcceptHitAndEndSearch":
                if (RayFunctionOf(callerMethod)?.Stage != ShaderStage.AnyHit)
                {
                    throw error($"{name} is called. It is called in an any hit function itself (a method marked [AnyHit]), which it ends, and in no function that one calls.");
                }
                break;
        }
    }

    /// <summary>The functions a function of a stage runs: itself and what it calls, directly or through others.</summary>
    private static List<Function> Reach(Function entry)
    {
        var seen = new HashSet<Function> { entry };
        var order = new List<Function> { entry };
        for (int i = 0; i < order.Count; i++)
        {
            foreach (Function called in order[i].Calls)
            {
                if (seen.Add(called)) order.Add(called);
            }
        }
        return order;
    }

    /// <summary>
    /// Once every function is written: each function of a stage calls only what its stage may
    /// call, the functions of a hit group are given what its intersection function reports,
    /// and a build for Vulkan that names a scene names the extension of ray queries too.
    /// </summary>
    private void CheckRayTracing()
    {
        var reported = new Dictionary<RayFunction, List<IRType>>();
        foreach (RayFunction function in _rayFunctions)
        {
            List<Function> reach = Reach(function.Function!);
            foreach (Function each in reach)
            {
                foreach (string name in each.RayCalls)
                {
                    if (RayCalls[name].Contains(function.Stage)) continue;
                    string through = ReferenceEquals(each, function.Function) ? "" : $" (in '{each.Method.Name}', which it runs)";
                    throw Error($"the {function.Words} '{function.Method.Name}' calls {name}{through}. {name} is for {StageNames(RayCalls[name])}.");
                }
            }
            reported[function] = reach.SelectMany(each => each.Reports).Distinct().ToList();
        }

        foreach (string group in _hitGroups)
        {
            RayFunction? intersection = _rayFunctions.FirstOrDefault(each => each.HitGroup == group && each.Stage == ShaderStage.Intersection);
            if (intersection != null && reported[intersection].Count != 1)
            {
                throw Error(reported[intersection].Count == 0
                    ? $"the intersection function '{intersection.Method.Name}' of the hit group '{group}' reports no hit. An intersection function says where a ray meets its geometry: ReportHit."
                    : $"the intersection function '{intersection.Method.Name}' of the hit group '{group}' reports hits with '{reported[intersection][0].Name}' and with '{reported[intersection][1].Name}'. The hits of one hit group are known by one struct.");
            }
            foreach (RayFunction function in _rayFunctions.Where(each => each.HitGroup == group && each.Attributes != null))
            {
                if (intersection == null)
                {
                    if (IsTriangleAttributes(function.Attributes!)) continue;
                    throw Error($"the {function.Words} '{function.Method.Name}' of the hit group '{group}' is given a '{function.Attributes!.Name}', and the hit group has no intersection function. Such a hit group is for triangles, and what is known of a hit there is BuiltInTriangleIntersectionAttributes.");
                }
                if (!ReferenceEquals(function.Attributes, reported[intersection][0]))
                {
                    throw Error($"the {function.Words} '{function.Method.Name}' of the hit group '{group}' is given a '{function.Attributes!.Name}', and the intersection function of the group ('{intersection.Method.Name}') reports hits with a '{reported[intersection][0].Name}'. The two are one struct.");
                }
            }
        }

        // dxc names the capability of ray queries in every module of ray tracing that names a scene, so a device needs that feature too.
        ShaderField? named = _fieldOrder.FirstOrDefault(field => field.Kind == FieldKind.Scene && field.Stages != 0);
        if (_api == ShaderApi.Vulkan && named != null && !_extensions.Contains(HlslExtensions.VulkanRayQuery))
        {
            throw Error($"it traces rays in the scene '{named.Name}'. dxc names the capability of ray queries (RayQueryKHR) in every SPIR-V module of ray tracing that names a scene, so Vulkan takes the module only on a device that also has the extension VK_KHR_ray_query. To build it, {HlslExtensions.Hint(HlslExtensions.VulkanRayQuery)}");
        }
    }

    /// <summary>Vulkan promises a function of each stage of ray tracing the buffers of elements and written textures it promises every function.</summary>
    private void CheckRayStorage()
    {
        if (_api != ShaderApi.Vulkan) return;
        foreach ((_, ShaderStage stage, _, string words) in RayStages)
        {
            foreach (bool image in new[] { false, true })
            {
                List<ShaderField> used = _fieldOrder.Where(field => field.Kind == (image ? FieldKind.Image : FieldKind.Elements) && (field.Stages & FlagOf(stage)) != 0).ToList();
                if (used.Count <= VulkanStorageLimit) continue;
                throw Error($"the {words}s use {used.Count} {(image ? "textures that a shader writes" : "buffers of elements")} ('{used[VulkanStorageLimit].Name}' is one too many). Vulkan promises the functions of a stage {VulkanStorageLimit} " +
                    $"({(image ? "maxPerStageDescriptorStorageImages" : "maxPerStageDescriptorStorageBuffers")}); more work only on a device with a higher limit, and CS2X has no extension for it yet.");
            }
        }
    }

    /// <summary>The stages of ray tracing as the file of the shader lists them: every one names the one program of the file, the library.</summary>
    private void AddRayStages(List<ShaderStageInfo> stages)
    {
        foreach (RayFunction function in _rayFunctions)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = function.Stage,
                Program = 0,
                EntryPoint = function.Function!.Name,
                Name = function.Method.Name,
                Profile = _version.LibraryProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>()
            });
        }
    }

    /// <summary>The hit groups as the file of the shader lists them: each names its functions by their places among the stages.</summary>
    private ShaderHitGroup[] HitGroups()
    {
        var groups = new List<ShaderHitGroup>();
        foreach (string name in _hitGroups)
        {
            int IndexOf(ShaderStage stage) => _rayFunctions.FindIndex(each => each.HitGroup == name && each.Stage == stage);
            groups.Add(new ShaderHitGroup { Name = name, ClosestHit = IndexOf(ShaderStage.ClosestHit), AnyHit = IndexOf(ShaderStage.AnyHit), Intersection = IndexOf(ShaderStage.Intersection) });
        }
        return groups.ToArray();
    }

    /// <summary>The lines at the head of the file that name the functions of the stages.</summary>
    private void DescribeRayStages(System.Text.StringBuilder text)
    {
        foreach (RayFunction function in _rayFunctions)
        {
            text.Append("// ").Append(char.ToUpperInvariant(function.Words[0])).Append(function.Words, 1, function.Words.Length - 1).Append(": ").Append(function.Function!.Name);
            if (function.HitGroup != null) text.Append(" of the hit group ").Append(function.HitGroup);
            text.Append(" (").Append(_version.LibraryProfile).Append(").\n");
        }
    }
}
