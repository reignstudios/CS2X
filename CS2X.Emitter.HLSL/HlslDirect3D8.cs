using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// What a shader for Direct3D 8 ("--target d3d-8", "d3d-8.1") needs changed in what fxc
/// compiled. fxc writes the code of Direct3D 9, also for the shader models of Direct3D 8
/// (vs_1_1, ps_1_1 to ps_1_4), and the two differ in a vertex shader alone:
///
///   dcl   Direct3D 9 names each input register with what it holds ("dcl_position v0") in
///         the code. Direct3D 8 has no such instruction: the vertex declaration the program
///         creates the shader with says which element of the vertex stream goes to which
///         register (D3DVSD_REG).
///   def   Direct3D 9 sets a constant register to a number of the source ("def c0, 1, 0, 0, 0")
///         in the code. In a vertex shader Direct3D 8 has no such instruction either: the
///         numbers are part of the vertex declaration (D3DVSD_CONST), or the program sets
///         the register.
///
/// So both are taken out of the vertex program, and what they said goes into the metadata of
/// the shader: the register of each vertex input (<see cref="ShaderElement.Location"/>) and
/// the numbers (<see cref="ShaderStageInfo.Literals"/>). Everything else of the two programs
/// is the same in both APIs and stays as fxc wrote it, the comments with the table of
/// constants included. A pixel program is not changed at all: Direct3D 8 has def there.
///
/// No machine the tests run on has a Direct3D 8 device, so what this writes was compared with
/// the documentation of Direct3D 8 and 9 and not created on one (DOCS.md, "Graphics APIs").
/// </summary>
public static class HlslDirect3D8
{
    private const uint Comment = 0xFFFE;
    private const uint End = 0xFFFF;
    private const uint Declare = 31;
    private const uint Define = 81;

    /// <summary>The vertex shader version 1.1, which is the only one Direct3D 8 has that fxc writes.</summary>
    private const uint VertexShader11 = 0xFFFE0101;

    /// <summary>
    /// The instructions a vertex shader of Direct3D 8 has, by their numbers, which are those
    /// of Direct3D 9: nop, mov, add, sub, mad, mul, rcp, rsq, dp3, dp4, min, max, slt, sge,
    /// exp, log, lit, dst, frc, m4x4, m4x3, m3x4, m3x3, m3x2, expp and logp.
    /// </summary>
    private static readonly HashSet<uint> known = new() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 19, 20, 21, 22, 23, 24, 78, 79 };

    /// <summary>The usages of a dcl instruction in the order of their numbers, as a semantic names them.</summary>
    private static readonly string[] usages = { "POSITION", "BLENDWEIGHT", "BLENDINDICES", "NORMAL", "PSIZE", "TEXCOORD", "TANGENT", "BINORMAL", "TESSFACTOR", "POSITIONT", "COLOR", "FOG", "DEPTH", "SAMPLE" };

    /// <summary>Whether a shader with this metadata is one for Direct3D 8.</summary>
    public static bool IsFor(ShaderMetadataDesc metadata) => metadata.Api == ShaderApi.Direct3D && metadata.ApiMajor == 8;

    /// <summary>
    /// The vertex program of Direct3D 8 for the one fxc wrote: the same without its dcl and
    /// def instructions. <paramref name="inputs"/> get the register of each element the code
    /// reads, and -1 for the others; <paramref name="literals"/> are the numbers the def
    /// instructions gave. Null, with <paramref name="problem"/>, for code this does not know.
    /// </summary>
    public static byte[]? VertexProgram(byte[] code, ShaderElement[] inputs, out ShaderLiteral[] literals, out string? problem)
    {
        literals = Array.Empty<ShaderLiteral>();
        problem = null;
        if (code.Length < 8 || code.Length % 4 != 0)
        {
            problem = $"the vertex program has {code.Length} bytes, which is no list of tokens";
            return null;
        }
        uint[] tokens = new uint[code.Length / 4];
        Buffer.BlockCopy(code, 0, tokens, 0, code.Length);
        if (!BitConverter.IsLittleEndian) for (int i = 0; i < tokens.Length; i++) tokens[i] = System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(tokens[i]);
        if (tokens[0] != VertexShader11)
        {
            problem = $"the vertex program begins with the version {tokens[0]:X8}, and Direct3D 8 takes a vertex shader of version 1.1 ({VertexShader11:X8})";
            return null;
        }

        for (int i = 0; i < inputs.Length; i++) inputs[i].Location = -1;
        var kept = new List<uint> { tokens[0] };
        var found = new List<ShaderLiteral>();
        int at = 1;
        bool ended = false;
        while (at < tokens.Length && !ended)
        {
            uint token = tokens[at];
            uint operation = token & 0xFFFF;
            int length;
            if (operation == Comment)
            {
                length = 1 + (int)((token >> 16) & 0x7FFF);
            }
            else if (operation == End)
            {
                length = 1;
                ended = true;
            }
            else if (operation == Define)
            {
                // The register, then four numbers, which can have any bits.
                length = 6;
            }
            else
            {
                // Before version 2.0 an instruction does not say how long it is: its operands are the tokens with the top bit set.
                length = 1;
                while (at + length < tokens.Length && (tokens[at + length] & 0x80000000) != 0) length++;
            }
            if (at + length > tokens.Length)
            {
                problem = $"the vertex program ends inside the instruction at token {at}";
                return null;
            }

            if (operation == Declare)
            {
                if (length != 3)
                {
                    problem = $"the dcl instruction at token {at} has {length - 1} operands";
                    return null;
                }
                uint usage = tokens[at + 1] & 0x1F;
                int index = (int)((tokens[at + 1] >> 16) & 0xF);
                int register = (int)(tokens[at + 2] & 0x7FF);
                string name = usage < usages.Length ? usages[usage] : "usage " + usage;
                if (!Place(inputs, name, index, register))
                {
                    problem = $"the vertex program reads {name}{index} from the register v{register}, and the vertex input of the shader has no such element";
                    return null;
                }
            }
            else if (operation == Define)
            {
                found.Add(new ShaderLiteral
                {
                    Register = (int)(tokens[at + 1] & 0x7FF),
                    X = BitConverter.UInt32BitsToSingle(tokens[at + 2]),
                    Y = BitConverter.UInt32BitsToSingle(tokens[at + 3]),
                    Z = BitConverter.UInt32BitsToSingle(tokens[at + 4]),
                    W = BitConverter.UInt32BitsToSingle(tokens[at + 5])
                });
            }
            else
            {
                if (operation != Comment && operation != End && !known.Contains(operation))
                {
                    problem = $"the vertex program has the instruction {operation} at token {at}, which a vertex shader of Direct3D 8 does not have";
                    return null;
                }
                for (int i = 0; i < length; i++) kept.Add(tokens[at + i]);
            }
            at += length;
        }
        if (!ended)
        {
            problem = "the vertex program has no end";
            return null;
        }

        literals = found.OrderBy(literal => literal.Register).ToArray();
        byte[] result = new byte[kept.Count * 4];
        for (int i = 0; i < kept.Count; i++) System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(i * 4), kept[i]);
        return result;
    }

    /// <summary>
    /// Gives the element of the vertex input with this semantic its register. A matrix has one
    /// semantic index and one register for each of its rows, and is placed by its first row.
    /// </summary>
    private static bool Place(ShaderElement[] inputs, string semantic, int index, int register)
    {
        for (int i = 0; i < inputs.Length; i++)
        {
            if (!string.Equals(inputs[i].Semantic, semantic, StringComparison.OrdinalIgnoreCase)) continue;
            int row = index - inputs[i].SemanticIndex;
            if (row < 0 || row >= Math.Max(1, (int)inputs[i].Type.Rows)) continue;
            if (row == 0) inputs[i].Location = register;
            return true;
        }
        return false;
    }
}
