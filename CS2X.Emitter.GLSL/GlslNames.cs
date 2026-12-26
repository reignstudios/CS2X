using System.Globalization;
using System.Text;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// The names of one shader. GLSL has one space of names for its structs, functions, global
/// variables and uniform blocks, so every name that is written outside a function is given out
/// here, and the names inside a function keep clear of all of them.
///
/// The words that are refused are those of every version of GLSL and of GLSL ES together, so
/// that a shader has the same names whatever version it is written for: the keywords, the words
/// the languages keep for later, the functions and the types they have, every name that begins
/// with "gl_", and every name with two underscores in a row, which GLSL keeps for itself.
/// </summary>
internal sealed class GlslNames
{
    /// <summary>The prefix of the functions the emitter writes of its own (GlslShaderWriter.Helper): no name of a program begins with it.</summary>
    public const string HelperPrefix = "cs2x_";

    private static readonly HashSet<string> Keywords = Build();

    private static HashSet<string> Build()
    {
        var words = new HashSet<string>(StringComparer.Ordinal)
        {
            // Keywords.
            "const", "uniform", "buffer", "shared", "attribute", "varying", "coherent", "volatile", "restrict", "readonly", "writeonly", "atomic_uint",
            "layout", "centroid", "flat", "smooth", "noperspective", "patch", "sample", "invariant", "precise", "break", "continue", "do", "for", "while",
            "switch", "case", "default", "if", "else", "subroutine", "in", "out", "inout", "int", "void", "bool", "true", "false", "float", "double",
            "discard", "return", "uint", "lowp", "mediump", "highp", "precision", "struct", "sampler", "samplerShadow",

            // Kept for later by one version or another.
            "common", "partition", "active", "asm", "class", "union", "enum", "typedef", "template", "this", "resource", "goto", "inline", "noinline",
            "public", "static", "extern", "external", "interface", "long", "short", "half", "fixed", "unsigned", "superp", "input", "output", "filter",
            "sizeof", "cast", "namespace", "using", "packed", "sampler3DRect", "hvec2", "hvec3", "hvec4", "fvec2", "fvec3", "fvec4",
            "subpassInput", "isubpassInput", "usubpassInput", "subpassInputMS", "isubpassInputMS", "usubpassInputMS",
            "accelerationStructureEXT", "rayQueryEXT", "int8_t", "int16_t", "int32_t", "int64_t", "uint8_t", "uint16_t", "uint32_t", "uint64_t",
            "float16_t", "float32_t", "float64_t",

            // Functions: a function of the program with such a name would take its place, which GLSL ES refuses.
            "radians", "degrees", "sin", "cos", "tan", "asin", "acos", "atan", "sinh", "cosh", "tanh", "asinh", "acosh", "atanh", "pow", "exp", "log",
            "exp2", "log2", "sqrt", "inversesqrt", "abs", "sign", "floor", "trunc", "round", "roundEven", "ceil", "fract", "mod", "modf", "min", "max",
            "clamp", "mix", "step", "smoothstep", "isnan", "isinf", "floatBitsToInt", "floatBitsToUint", "intBitsToFloat", "uintBitsToFloat", "fma",
            "frexp", "ldexp", "packUnorm2x16", "packSnorm2x16", "packUnorm4x8", "packSnorm4x8", "unpackUnorm2x16", "unpackSnorm2x16", "unpackUnorm4x8",
            "unpackSnorm4x8", "packDouble2x32", "unpackDouble2x32", "packHalf2x16", "unpackHalf2x16", "length", "distance", "dot", "cross", "normalize",
            "ftransform", "faceforward", "reflect", "refract", "matrixCompMult", "outerProduct", "transpose", "determinant", "inverse", "lessThan",
            "lessThanEqual", "greaterThan", "greaterThanEqual", "equal", "notEqual", "any", "all", "not", "uaddCarry", "usubBorrow", "umulExtended",
            "imulExtended", "bitfieldExtract", "bitfieldInsert", "bitfieldReverse", "bitCount", "findLSB", "findMSB", "textureSize", "textureQueryLod",
            "textureQueryLevels", "textureSamples", "texture", "textureProj", "textureLod", "textureOffset", "texelFetch", "texelFetchOffset",
            "textureProjOffset", "textureLodOffset", "textureProjLod", "textureProjLodOffset", "textureGrad", "textureGradOffset", "textureProjGrad",
            "textureProjGradOffset", "textureGather", "textureGatherOffset", "textureGatherOffsets", "texture1DProj", "texture1DLod", "texture1DProjLod",
            "texture2DProj", "texture2DLod", "texture2DProjLod", "texture3DProj", "texture3DLod", "texture3DProjLod", "textureCubeLod", "shadow1D",
            "shadow2D", "shadow1DProj", "shadow2DProj", "shadow1DLod", "shadow2DLod", "shadow1DProjLod", "shadow2DProjLod", "atomicCounterIncrement",
            "atomicCounterDecrement", "atomicCounter", "atomicCounterAdd", "atomicCounterSubtract", "atomicCounterMin", "atomicCounterMax",
            "atomicCounterAnd", "atomicCounterOr", "atomicCounterXor", "atomicCounterExchange", "atomicCounterCompSwap", "imageSize", "imageSamples",
            "imageLoad", "imageStore", "imageAtomicAdd", "imageAtomicMin", "imageAtomicMax", "imageAtomicAnd", "imageAtomicOr", "imageAtomicXor",
            "imageAtomicExchange", "imageAtomicCompSwap", "dFdx", "dFdy", "dFdxFine", "dFdyFine", "dFdxCoarse", "dFdyCoarse", "fwidth", "fwidthFine",
            "fwidthCoarse", "interpolateAtCentroid", "interpolateAtSample", "interpolateAtOffset", "noise1", "noise2", "noise3", "noise4",
            "EmitStreamVertex", "EndStreamPrimitive", "EmitVertex", "EndPrimitive", "barrier", "memoryBarrier", "memoryBarrierAtomicCounter",
            "memoryBarrierBuffer", "memoryBarrierShared", "memoryBarrierImage", "groupMemoryBarrier", "anyInvocation", "allInvocations",
            "allInvocationsEqual", "subpassLoad",

            // What the emitter writes of its own.
            "self", "main", "Globals"
        };

        // The vectors and matrices.
        foreach (string prefix in new[] { "", "i", "u", "b", "d" })
        {
            for (int size = 2; size <= 4; size++) words.Add(prefix + "vec" + size.ToString(CultureInfo.InvariantCulture));
        }
        foreach (string prefix in new[] { "", "d" })
        {
            for (int columns = 2; columns <= 4; columns++)
            {
                words.Add(prefix + "mat" + columns.ToString(CultureInfo.InvariantCulture));
                for (int rows = 2; rows <= 4; rows++) words.Add(prefix + "mat" + columns.ToString(CultureInfo.InvariantCulture) + "x" + rows.ToString(CultureInfo.InvariantCulture));
            }
        }

        // The samplers, the images, and the textures of GLSL for Vulkan.
        string[] shapes = { "1D", "2D", "3D", "Cube", "2DRect", "1DArray", "2DArray", "CubeArray", "Buffer", "2DMS", "2DMSArray" };
        foreach (string prefix in new[] { "", "i", "u" })
        {
            foreach (string shape in shapes)
            {
                words.Add(prefix + "sampler" + shape);
                words.Add(prefix + "image" + shape);
                words.Add(prefix + "texture" + shape);
            }
        }
        foreach (string shape in new[] { "1D", "2D", "Cube", "2DRect", "1DArray", "2DArray", "CubeArray" }) words.Add("sampler" + shape + "Shadow");
        return words;
    }

    private readonly HashSet<string> _taken = new(StringComparer.Ordinal);

    /// <summary>True for a name GLSL has a meaning for or keeps for itself, which nothing of a program can be called.</summary>
    public static bool IsReserved(string name)
    {
        return Keywords.Contains(name)
            || name.StartsWith("gl_", StringComparison.Ordinal)
            || name.StartsWith("GL_", StringComparison.Ordinal)
            || name.StartsWith(HelperPrefix, StringComparison.Ordinal);
    }

    /// <summary>
    /// A name of C# as an identifier of GLSL: what is no letter, digit or underscore becomes an
    /// underscore, and no two underscores follow each other.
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

    /// <summary>A name that is no word of GLSL: the name, or the name with an underscore behind it.</summary>
    public static string Unreserved(string name)
    {
        name = Identifier(name);
        if (!IsReserved(name)) return name;
        return name.EndsWith('_') ? name + "x" : name + "_";
    }

    /// <summary>True when nothing has the name yet and GLSL has no meaning for it.</summary>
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
