using System.Globalization;
using System.Linq;
using System.Text;

namespace CS2X.Emitter.Metal;

/// <summary>
/// The names of one shader. Everything a source of the Metal Shading Language declares outside
/// a function (its structs, functions and constants) is in one space of names, together with
/// what the library of the language declares, since the source is written "using namespace
/// metal". So every name that is written outside a function is given out here, and the names
/// inside a function keep clear of all of them.
///
/// The words that are refused are the same for every version of the language, so that a
/// shader has the same names whatever version it is written for: the keywords of C++, which
/// the language is made of, the words Metal adds to them, the types and the functions of its
/// library, and every name with two underscores in a row, which C++ keeps for itself.
/// </summary>
internal sealed class MetalNames
{
    /// <summary>The prefix of the functions the emitter writes of its own (MetalShaderWriter.Helper): no name of a program begins with it.</summary>
    public const string HelperPrefix = "cs2x_";

    /// <summary>The struct of the constants that are in no constant buffer.</summary>
    public const string GlobalsStruct = "Globals";

    /// <summary>The parameter a function reads those constants through.</summary>
    public const string GlobalsParameter = "globals";

    /// <summary>The function of a stage as Metal finds it in the library of the stage: its entry point.</summary>
    public const string VertexEntry = "vertex_main";

    public const string PixelEntry = "fragment_main";

    public const string ComputeEntry = "compute_main";

    /// <summary>The function of a domain stage: to Metal a vertex function that runs after the tessellator.</summary>
    public const string DomainEntry = "domain_main";

    /// <summary>The function of a mesh stage, and the one of an amplification stage, which is an object function to Metal.</summary>
    public const string MeshEntry = "mesh_main";

    public const string ObjectEntry = "object_main";

    /// <summary>What a mesh function writes: the struct of a vertex and the one of a primitive, the type of the object they are written to, that object, and the object an object function says the number of groups to.</summary>
    public const string MeshVertexStruct = "mesh_vertex";

    public const string MeshPrimitiveStruct = "mesh_primitive";
    public const string MeshType = HelperPrefix + "mesh_type";
    public const string MeshObject = HelperPrefix + "mesh";
    public const string GridObject = HelperPrefix + "grid";

    private static readonly HashSet<string> Keywords = Build();

    private static HashSet<string> Build()
    {
        var words = new HashSet<string>(StringComparer.Ordinal)
        {
            // The keywords of C++, up to C++20, and its other words for operators.
            "alignas", "alignof", "and", "and_eq", "asm", "auto", "bitand", "bitor", "bool", "break", "case", "catch", "char", "char8_t", "char16_t",
            "char32_t", "class", "compl", "concept", "const", "consteval", "constexpr", "constinit", "const_cast", "continue", "co_await", "co_return",
            "co_yield", "decltype", "default", "delete", "do", "double", "dynamic_cast", "else", "enum", "explicit", "export", "extern", "false", "float",
            "for", "friend", "goto", "if", "inline", "int", "long", "mutable", "namespace", "new", "noexcept", "not", "not_eq", "nullptr", "operator",
            "or", "or_eq", "private", "protected", "public", "register", "reinterpret_cast", "requires", "return", "short", "signed", "sizeof", "static",
            "static_assert", "static_cast", "struct", "switch", "template", "this", "thread_local", "throw", "true", "try", "typedef", "typeid",
            "typename", "union", "unsigned", "using", "virtual", "void", "volatile", "wchar_t", "while", "xor", "xor_eq", "final", "override", "restrict",
            "NULL", "main",

            // What Metal adds: the kinds of functions, the address spaces and the words of its declarations.
            "vertex", "fragment", "kernel", "constant", "device", "thread", "threadgroup", "threadgroup_imageblock", "ray_data", "object_data",
            "visible", "stitchable", "intersection", "mesh", "object", "metal", "access", "coord", "filter", "address", "mip_filter", "s_address",
            "t_address", "r_address", "compare_func", "border_color", "max_anisotropy", "lod_clamp", "level", "bias", "gradient2d", "gradient3d",
            "gradientcube", "min_lod_clamp", "array", "array_ref", "vec", "matrix", "packed_vec", "as_type", "function_constant", "patch_control_point",
            "imageblock", "imageblock_data", "primitive_acceleration_structure", "instance_acceleration_structure", "intersector", "ray",
            "intersection_result", "intersection_query", "visible_function_table", "intersection_function_table", "interpolant", "atomic",
            "atomic_int", "atomic_uint", "atomic_bool", "atomic_flag", "command_buffer", "render_command", "compute_command",
            "render_pipeline_state", "compute_pipeline_state", "depth_stencil_state", "tensor", "cooperative_tensor",

            // The scalar types.
            "uchar", "ushort", "uint", "ulong", "half", "bfloat", "size_t", "ptrdiff_t", "int8_t", "uint8_t", "int16_t", "uint16_t", "int32_t",
            "uint32_t", "int64_t", "uint64_t", "intptr_t", "uintptr_t", "llong", "ullong",

            // Textures and samplers.
            "sampler", "texture1d", "texture1d_array", "texture2d", "texture2d_array", "texture3d", "texturecube", "texturecube_array", "texture2d_ms",
            "texture2d_ms_array", "texture_buffer", "depth2d", "depth2d_array", "depthcube", "depthcube_array", "depth2d_ms", "depth2d_ms_array",

            // The functions of the library: a function of the program with such a name would stand beside it, and a call could mean either.
            "clamp", "mix", "saturate", "sign", "smoothstep", "step", "abs", "absdiff", "addsat", "clz", "ctz", "extract_bits", "hadd", "insert_bits",
            "interleave", "deinterleave", "mad24", "madhi", "madsat", "max", "max3", "median3", "min", "min3", "mul24", "mulhi", "popcount",
            "reverse_bits", "rhadd", "rotate", "subsat", "all", "any", "isfinite", "isinf", "isnan", "isnormal", "isordered", "isunordered", "select",
            "signbit", "acos", "acosh", "acospi", "asin", "asinh", "asinpi", "atan", "atan2", "atanh", "atanpi", "atan2pi", "ceil", "copysign", "cos",
            "cosh", "cospi", "divide", "exp", "exp2", "exp10", "fabs", "fdim", "floor", "fma", "fmax", "fmax3", "fmedian3", "fmin", "fmin3", "fmod",
            "fract", "frexp", "ilogb", "ldexp", "log", "log2", "log10", "modf", "nextafter", "pow", "powr", "rint", "round", "rsqrt", "sin", "sincos",
            "sinh", "sinpi", "sqrt", "tan", "tanh", "tanpi", "trunc", "determinant", "transpose", "cross", "distance", "distance_squared", "dot",
            "faceforward", "length", "length_squared", "normalize", "reflect", "refract", "dfdx", "dfdy", "fwidth", "discard_fragment",
            "get_num_samples", "get_sample_position", "pack_float_to_snorm4x8", "pack_float_to_unorm4x8", "pack_float_to_snorm2x16",
            "pack_float_to_unorm2x16", "pack_float_to_snorm10a2", "pack_float_to_unorm10a2", "pack_float_to_unorm565", "unpack_snorm4x8_to_float",
            "unpack_unorm4x8_to_float", "unpack_snorm2x16_to_float", "unpack_unorm2x16_to_float", "unpack_snorm10a2_to_float",
            "unpack_unorm10a2_to_float", "unpack_unorm565_to_float", "atomic_load_explicit", "atomic_store_explicit", "atomic_exchange_explicit",
            "atomic_compare_exchange_weak_explicit", "atomic_fetch_add_explicit", "atomic_fetch_and_explicit", "atomic_fetch_max_explicit",
            "atomic_fetch_min_explicit", "atomic_fetch_or_explicit", "atomic_fetch_sub_explicit", "atomic_fetch_xor_explicit", "simd_sum",
            "simd_product", "simd_min", "simd_max", "simd_and", "simd_or", "simd_xor", "simd_broadcast", "simd_shuffle", "quad_broadcast",
            "numeric_limits", "make_unsigned", "make_signed", "is_same", "enable_if", "swap",

            // What the emitter writes of its own.
            "self", GlobalsStruct, GlobalsParameter, VertexEntry, PixelEntry, ComputeEntry, DomainEntry, MeshEntry, ObjectEntry, MeshVertexStruct, MeshPrimitiveStruct,
            "mesh_grid_properties", "topology"
        };

        // The vectors and matrices, and the vectors a buffer packs.
        foreach (string scalar in new[] { "bool", "char", "uchar", "short", "ushort", "int", "uint", "long", "ulong", "half", "float", "bfloat" })
        {
            for (int size = 2; size <= 4; size++)
            {
                words.Add(scalar + size.ToString(CultureInfo.InvariantCulture));
                words.Add("packed_" + scalar + size.ToString(CultureInfo.InvariantCulture));
            }
        }
        foreach (string scalar in new[] { "half", "float" })
        {
            for (int columns = 2; columns <= 4; columns++)
            {
                for (int rows = 2; rows <= 4; rows++) words.Add(scalar + columns.ToString(CultureInfo.InvariantCulture) + "x" + rows.ToString(CultureInfo.InvariantCulture));
            }
        }
        return words;
    }

    /// <summary>The numbers the library names with a macro, which the compiler would put in place of a name of a program.</summary>
    private static readonly HashSet<string> Macros = new(StringComparer.Ordinal) { "NAN", "INFINITY", "MAXFLOAT", "MAXHALF", "HUGE_VALF", "HUGE_VALH", "CHAR_BIT" };

    /// <summary>What the names of the other macros of the library begin with (M_PI_F, FLT_MAX, INT_MIN).</summary>
    private static readonly string[] MacroPrefixes = { "M_", "FLT_", "HALF_", "CHAR_", "SCHAR_", "UCHAR_", "SHRT_", "USHRT_", "INT_", "UINT_", "LONG_", "ULONG_", "LLONG_", "ULLONG_", "__" };

    private readonly HashSet<string> _taken = new(StringComparer.Ordinal);

    /// <summary>True for a name the Metal Shading Language has a meaning for or keeps for itself, which nothing of a program can be called.</summary>
    public static bool IsReserved(string name)
    {
        return Keywords.Contains(name)
            || Macros.Contains(name)
            || MacroPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal))
            || name.StartsWith("MTL", StringComparison.Ordinal)
            || name.StartsWith("spv", StringComparison.Ordinal)
            || name.StartsWith(HelperPrefix, StringComparison.Ordinal);
    }

    /// <summary>
    /// A name of C# as an identifier of the Metal Shading Language: what is no letter, digit
    /// or underscore becomes an underscore, and no two underscores follow each other.
    /// </summary>
    public static string Identifier(string name)
    {
        var text = new StringBuilder(name.Length);
        foreach (char c in name)
        {
            bool plain = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
            if (plain) text.Append(c);
            else if (text.Length == 0 || text[text.Length - 1] != '_') text.Append('_');
        }
        if (text.Length == 0 || char.IsDigit(text[0])) text.Insert(0, text.Length > 0 && text[0] == '_' ? "n" : "_");
        return text.ToString();
    }

    /// <summary>Two parts of a name with one underscore between them.</summary>
    public static string Join(string first, string second)
    {
        return first.EndsWith('_') || second.StartsWith('_') ? first + second : first + "_" + second;
    }

    /// <summary>A name that is no word of the language: the name, or the name with an underscore behind it.</summary>
    public static string Unreserved(string name)
    {
        name = Identifier(name);
        if (!IsReserved(name)) return name;
        return name.EndsWith('_') ? name + "x" : name + "_";
    }

    /// <summary>True when nothing has the name yet and the language has no meaning for it.</summary>
    public bool IsFree(string name) => !_taken.Contains(name) && !IsReserved(name);

    /// <summary>True when something outside the functions has the name.</summary>
    public bool IsTaken(string name) => _taken.Contains(name);

    /// <summary>
    /// Gives out a name for something outside the functions: <paramref name="wanted"/> where it
    /// is free, else <paramref name="otherwise"/> where that is free, else one of the two with
    /// a number at its end.
    /// </summary>
    public string Take(string wanted, string? otherwise = null)
    {
        wanted = Identifier(wanted);
        string name = wanted;
        if (!IsFree(name))
        {
            if (otherwise != null) name = Identifier(otherwise);
            string stem = Unreserved(name);
            name = stem;
            for (int i = 2; !IsFree(name); i++) name = Join(stem, i.ToString(CultureInfo.InvariantCulture));
        }
        _taken.Add(name);
        return name;
    }

    /// <summary>
    /// A name for a variable of a function the emitter writes: <paramref name="wanted"/> where
    /// nothing outside the functions has it, else that with a number at its end. It is not
    /// taken: a variable of another function may have the same name.
    /// </summary>
    public string Local(string wanted)
    {
        string name = wanted;
        for (int i = 2; !IsFree(name); i++) name = Join(wanted, i.ToString(CultureInfo.InvariantCulture));
        return name;
    }

    /// <summary>Gives out a name that begins with the prefix of the emitter's own functions.</summary>
    public string TakeHelper(string wanted)
    {
        string stem = HelperPrefix + Identifier(wanted).TrimStart('_');
        string name = stem;
        for (int i = 2; _taken.Contains(name) || Keywords.Contains(name); i++) name = Join(stem, i.ToString(CultureInfo.InvariantCulture));
        _taken.Add(name);
        return name;
    }
}
