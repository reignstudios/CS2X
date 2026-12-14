using System.Text;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// The names of one shader. HLSL has one space of names for its structs, functions and global
/// variables, and "#define" takes a name out of every place it could stand in, so every name
/// that is written outside a function is given out here, and the names inside a function keep
/// clear of all of them.
/// </summary>
internal sealed class HlslNames
{
    /// <summary>The words of HLSL, which mean what they are however they are used.</summary>
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "asm", "asm_fragment", "auto", "bool", "break", "case", "catch", "cbuffer", "centroid", "char", "class", "column_major", "compile",
        "compile_fragment", "const", "const_cast", "continue", "default", "delete", "discard", "do", "double", "dword", "dynamic_cast", "else",
        "enum", "explicit", "export", "extern", "false", "float", "for", "friend", "fxgroup", "goto", "groupshared", "half", "if", "in", "inline",
        "inout", "int", "interface", "line", "lineadj", "linear", "long", "matrix", "min10float", "min12int", "min16float", "min16int", "min16uint",
        "mutable", "namespace", "new", "nointerpolation", "noperspective", "null", "operator", "out", "packoffset", "pass", "pixelfragment",
        "pixelshader", "point", "precise", "private", "protected", "public", "register", "reinterpret_cast", "return", "row_major", "sample",
        "sampler", "sampler1D", "sampler2D", "sampler3D", "samplerCUBE", "sampler_state", "shared", "short", "signed", "sizeof", "snorm",
        "stateblock", "stateblock_state", "static", "static_cast", "string", "struct", "switch", "tbuffer", "technique", "technique10",
        "technique11", "template", "texture", "texture1D", "texture2D", "texture3D", "textureCUBE", "this", "throw", "triangle", "triangleadj",
        "true", "try", "typedef", "typename", "uint", "uniform", "union", "unorm", "unsigned", "using", "vector", "vertexfragment", "vertexshader",
        "virtual", "void", "volatile", "while", "int64_t", "uint64_t", "int16_t", "uint16_t", "int32_t", "uint32_t", "float16_t", "float32_t", "float64_t",

        // Names of types and objects, as they are written.
        "Buffer", "ByteAddressBuffer", "ConsumeStructuredBuffer", "AppendStructuredBuffer", "StructuredBuffer", "RWBuffer", "RWByteAddressBuffer",
        "RWStructuredBuffer", "RWTexture1D", "RWTexture1DArray", "RWTexture2D", "RWTexture2DArray", "RWTexture3D", "Texture1D", "Texture1DArray",
        "Texture2D", "Texture2DArray", "Texture2DMS", "Texture2DMSArray", "Texture3D", "TextureCube", "TextureCubeArray", "SamplerState",
        "SamplerComparisonState", "BlendState", "DepthStencilState", "RasterizerState", "DepthStencilView", "RenderTargetView", "GeometryShader",
        "HullShader", "DomainShader", "ComputeShader", "PixelShader", "VertexShader", "LineStream", "PointStream", "TriangleStream", "InputPatch",
        "OutputPatch", "ConstantBuffer", "TextureBuffer", "RaytracingAccelerationStructure",

        // What the emitter writes of its own.
        "self", "main"
    };

    /// <summary>The words fxc takes in every spelling: "Pass" is "pass".</summary>
    private static readonly HashSet<string> AnyCase = new(StringComparer.OrdinalIgnoreCase)
    {
        "asm", "asm_fragment", "compile_fragment", "decl", "pass", "pixelfragment", "pixelshader", "string", "technique", "vertexfragment", "vertexshader"
    };

    /// <summary>The functions of HLSL: a function of the program with such a name would take its place.</summary>
    private static readonly HashSet<string> Intrinsics = new(StringComparer.Ordinal)
    {
        "abort", "abs", "acos", "all", "any", "asdouble", "asfloat", "asin", "asint", "asuint", "atan", "atan2", "ceil", "clamp", "clip", "cos", "cosh",
        "countbits", "cross", "ddx", "ddx_coarse", "ddx_fine", "ddy", "ddy_coarse", "ddy_fine", "degrees", "determinant", "distance", "dot", "dst",
        "exp", "exp2", "f16tof32", "f32tof16", "faceforward", "firstbithigh", "firstbitlow", "floor", "fma", "fmod", "frac", "frexp", "fwidth",
        "isfinite", "isinf", "isnan", "ldexp", "length", "lerp", "lit", "log", "log10", "log2", "mad", "max", "min", "modf", "msad4", "mul", "noise",
        "normalize", "pow", "radians", "rcp", "reflect", "refract", "reversebits", "round", "rsqrt", "saturate", "sign", "sin", "sincos", "sinh",
        "smoothstep", "sqrt", "step", "tan", "tanh", "tex1D", "tex1Dbias", "tex1Dgrad", "tex1Dlod", "tex1Dproj", "tex2D", "tex2Dbias", "tex2Dgrad",
        "tex2Dlod", "tex2Dproj", "tex3D", "tex3Dbias", "tex3Dgrad", "tex3Dlod", "tex3Dproj", "texCUBE", "texCUBEbias", "texCUBEgrad", "texCUBElod",
        "texCUBEproj", "transpose", "trunc"
    };

    private readonly HashSet<string> _taken = new(StringComparer.Ordinal);

    /// <summary>True for a name HLSL has a meaning for, which nothing of a program can be called.</summary>
    public static bool IsReserved(string name)
    {
        if (Keywords.Contains(name) || AnyCase.Contains(name) || Intrinsics.Contains(name)) return true;

        // float4, int2, bool3x3, and the vectors of the other number types.
        int end = name.Length;
        while (end > 0 && (char.IsDigit(name[end - 1]) || name[end - 1] == 'x')) end--;
        if (end == name.Length || end == 0) return false;
        string scalar = name.Substring(0, end);
        return scalar is "float" or "int" or "uint" or "bool" or "double" or "half" or "dword" or "min16float" or "min10float" or "min16int" or "min12int" or "min16uint";
    }

    /// <summary>A name of C# as an identifier of HLSL: what is no letter, digit or underscore becomes an underscore.</summary>
    public static string Identifier(string name)
    {
        var text = new StringBuilder(name.Length);
        foreach (char c in name)
        {
            bool plain = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_';
            if (plain) text.Append(c);
            else if (text.Length > 0 && text[text.Length - 1] != '_') text.Append('_');
        }
        while (text.Length > 0 && text[text.Length - 1] == '_') text.Length--;
        if (text.Length == 0 || char.IsDigit(text[0])) text.Insert(0, '_');
        return text.ToString();
    }

    /// <summary>True when nothing has the name yet and HLSL has no meaning for it.</summary>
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
            string stem = name;
            if (IsReserved(stem))
            {
                stem += "_";
                name = stem;
            }
            for (int i = 2; !IsFree(name); i++) name = stem + "_" + i.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        _taken.Add(name);
        return name;
    }
}
