using System.Globalization;
using System.Text;
using CS2X.Core.Tools;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Draws with a built shader on a real Direct3D 8 or Direct3D 9 device of this machine, the way a
/// program that loads the file does: the vertex declaration, the registers and the numbers all
/// come from the metadata of the file, and the programs are handed to CreateVertexShader and
/// CreatePixelShader as the file has them.
/// </summary>
/// <remarks>
/// Direct3D 8 exists for 32-bit programs alone, so the calls are made by a program of their own,
/// Tests/Tools/Direct3DLoader/Loader.cs, which the 32-bit Windows PowerShell of the system
/// compiles and runs. Direct3D 9 goes the same way, so that one program is checked for both.
/// </remarks>
internal static class Direct3DDevice
{
    /// <summary>What the device said to each call, and the pixel in the middle of what was drawn.</summary>
    public sealed record Drawn(IReadOnlyDictionary<string, uint> Results, uint? Pixel, string Log)
    {
        /// <summary>The result of a call (an HRESULT), or null where the call was not made.</summary>
        public uint? this[string call] => Results.TryGetValue(call, out uint result) ? result : null;
    }

    private const int Size = 64;

    private static string PowerShell => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SysWOW64", "WindowsPowerShell", "v1.0", "powershell.exe");

    public static string LoaderSource => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Tools", "Direct3DLoader", "Loader.cs");

    /// <summary>
    /// Draws one triangle that covers the whole target once <paramref name="positionOffset"/> is taken
    /// from the x of its positions (the shader has to add it again). Every vertex has <paramref name="vertexColor"/>
    /// in its COLOR element and the middle of the texture in its texture coordinates, every texture
    /// of the shader is of the one color <paramref name="texel"/> (A8R8G8B8), and a constant is what
    /// <paramref name="constants"/> names for it, else its default value, else zero.
    /// The test is skipped, with the reason, on a machine that gives no such device.
    /// <paramref name="api"/> is 8 or 9 for a device of another Direct3D than the shader was built for.
    /// </summary>
    /// <summary>The words every test that could not draw is skipped with, so that a run in which nothing was drawn is found by them.</summary>
    public const string NotDrawnMark = "NOT DRAWN";

    /// <summary>
    /// Why there was no device, from what the program printed of the session. Windows gives no
    /// Direct3D 8 or 9 device to a program whose desktop is not the one on the screen
    /// (D3DERR_NOTAVAILABLE): the screen saver runs, the session is locked, or a prompt of Windows is up.
    /// </summary>
    private static string NotDrawn(int api, string none, string[] lines)
    {
        string answer = none.Substring("device none: ".Length);
        string again = " Run the test again with the desktop on the screen.";
        if (lines.Contains("state saver 1"))
        {
            return NotDrawnMark + ": Windows gives no Direct3D " + api + " device while the screen saver runs (" + answer + ")." + again;
        }
        string[] desktop = (lines.FirstOrDefault(line => line.StartsWith("state desktop ", StringComparison.Ordinal)) ?? "").Split(' ');
        if (desktop.Length == 5 && desktop[2] != desktop[4])
        {
            return NotDrawnMark + ": Windows gives no Direct3D " + api + " device while the desktop on the screen (" + desktop[4] + ") is not the one of the tests (" + desktop[2] +
                "): the session is locked, or a prompt of Windows is up (" + answer + ")." + again;
        }
        return NotDrawnMark + ": this machine gives no Direct3D " + api + " device now (" + answer + "). The screen saver does not run, and the desktop of the tests is the one on the screen.";
    }

    /// <summary>
    /// Skips the test on a machine that cannot have a Direct3D 8 or 9 device. A test asks before
    /// it builds its shader: a machine that is no Windows has no fxc either, and the build would
    /// fail there for that.
    /// </summary>
    public static void SkipWithoutDirect3D()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Direct3D is of Windows.");
        Assert.SkipUnless(File.Exists(PowerShell), "This Windows has no 32-bit Windows PowerShell, which runs the program that calls Direct3D 8: " + PowerShell);
    }

    public static Drawn Draw(ShaderBinary shader, string directory, IReadOnlyDictionary<string, float[]> constants, float positionOffset, float[] vertexColor, uint texel, int? api = null)
    {
        SkipWithoutDirect3D();
        ShaderMetadata metadata = shader.Metadata;
        Assert.True(metadata.Api == ShaderApi.Direct3D && (metadata.ApiMajor == 8 || metadata.ApiMajor == 9), "The shader is for " + metadata.Api + " " + metadata.ApiMajor + ".");
        api ??= metadata.ApiMajor;
        Directory.CreateDirectory(directory);
        var job = new StringBuilder();
        job.Append("api ").Append(api).Append('\n');

        // The vertex declaration comes first: Direct3D 8 takes it with the vertex program.
        ShaderElement[] inputs = metadata.VertexInputs.OrderBy(input => input.Offset).ToArray();
        Assert.True(metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo vertexStage));
        File.WriteAllBytes(Path.Combine(directory, "declaration.bin"), api == 8 ? DeclarationOf8(inputs, vertexStage.Literals) : DeclarationOf9(inputs));
        job.Append("declaration ").Append(Path.Combine(directory, "declaration.bin")).Append('\n');

        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertex));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixel));
        File.WriteAllBytes(Path.Combine(directory, "vertex.bin"), vertex);
        File.WriteAllBytes(Path.Combine(directory, "pixel.bin"), pixel);
        job.Append("vs ").Append(Path.Combine(directory, "vertex.bin")).Append('\n');
        job.Append("ps ").Append(Path.Combine(directory, "pixel.bin")).Append('\n');

        int stride = inputs.Max(input => input.Offset + (input.Type.ComponentCount * 4));
        var vertices = new byte[stride * 3];
        float[][] corners = { new[] { -1f, -1f }, new[] { -1f, 3f }, new[] { 3f, -1f } };
        for (int corner = 0; corner < 3; corner++)
        {
            foreach (ShaderElement input in inputs)
            {
                float[] value = input.Semantic.ToUpperInvariant() switch
                {
                    "POSITION" => new[] { corners[corner][0] + positionOffset, corners[corner][1], 0.5f, 1f },
                    "COLOR" => vertexColor,
                    _ => new[] { 0.5f, 0.5f, 0f, 1f }
                };
                for (int component = 0; component < input.Type.ComponentCount; component++)
                {
                    BitConverter.GetBytes(value[component]).CopyTo(vertices, (corner * stride) + input.Offset + (component * 4));
                }
            }
        }
        File.WriteAllBytes(Path.Combine(directory, "vertices.bin"), vertices);
        job.Append("vertices ").Append(stride).Append(" 3 ").Append(Path.Combine(directory, "vertices.bin")).Append('\n');

        foreach (ShaderConstant constant in metadata.Constants)
        {
            var bytes = new byte[constant.RegisterCount * 16];
            if (constants.TryGetValue(constant.Name, out float[]? given)) Buffer.BlockCopy(given, 0, bytes, 0, Math.Min(bytes.Length, given.Length * 4));
            else if (constant.DefaultValue != null) Array.Copy(constant.DefaultValue, bytes, Math.Min(bytes.Length, constant.DefaultValue.Length));
            string file = Path.Combine(directory, "constant-" + constant.Name + ".bin");
            File.WriteAllBytes(file, bytes);
            if ((constant.Stages & ShaderStages.Vertex) != 0) job.Append("vsconst ").Append(constant.Register).Append(' ').Append(file).Append('\n');
            if ((constant.Stages & ShaderStages.Pixel) != 0) job.Append("psconst ").Append(constant.Register).Append(' ').Append(file).Append('\n');
        }

        var texels = new byte[2 * 2 * 4];
        for (int index = 0; index < 4; index++) BitConverter.GetBytes(texel).CopyTo(texels, index * 4);
        File.WriteAllBytes(Path.Combine(directory, "texture.bin"), texels);
        foreach (ShaderTextureInfo texture in metadata.Textures)
        {
            job.Append("texture ").Append(texture.Slot).Append(" 2 2 ").Append(Path.Combine(directory, "texture.bin")).Append('\n');
        }

        job.Append("pixel ").Append(Size / 2).Append(' ').Append(Size / 2).Append('\n');
        string jobFile = Path.Combine(directory, "job.txt");
        File.WriteAllText(jobFile, job.ToString());

        string command = "Add-Type -Path '" + LoaderSource + "'; [Loader]::Run('" + jobFile + "')";
        ProcessResult run = ProcessRunner.Run(PowerShell, new[] { "-NoProfile", "-NonInteractive", "-Command", command }, directory, null, TimeSpan.FromMinutes(2));
        string log = run.Output.Replace("\r\n", "\n");
        string[] lines = log.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        string? none = lines.FirstOrDefault(line => line.StartsWith("device none", StringComparison.Ordinal));
        if (none != null) Assert.Skip(NotDrawn(api.Value, none, lines));
        Assert.True(run.Success && lines.Contains("done"), "The program that calls Direct3D " + api + " did not finish:\n" + log);

        var results = new Dictionary<string, uint>();
        uint? middle = null;
        foreach (string line in lines)
        {
            string[] words = line.Split(' ');
            if (words[0] == "pixel") middle = uint.Parse(words[3], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            else if (words.Length == 2 && words[0] != "device" && uint.TryParse(words[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint result)) results[words[0]] = result;
        }
        return new Drawn(results, middle, log);
    }

    /// <summary>
    /// The vertex declaration of Direct3D 8 (the D3DVSD macros of d3d8types.h): the stream, then for
    /// each element in the order of the stream either its input register with its type, or, for one
    /// the vertex program does not read, a skip of its DWORDs; then the numbers of the vertex program.
    /// </summary>
    private static byte[] DeclarationOf8(ShaderElement[] inputs, ShaderLiteral[] literals)
    {
        var tokens = new List<uint> { 0x20000000 };
        foreach (ShaderElement input in inputs)
        {
            if (input.Location < 0) tokens.Add(0x50000000u | ((uint)input.Type.ComponentCount << 16));
            else tokens.Add(0x40000000u | ((uint)(input.Type.ComponentCount - 1) << 16) | (uint)input.Location);
        }
        foreach (ShaderLiteral literal in literals)
        {
            tokens.Add(0x80000000u | (1u << 25) | (uint)literal.Register);
            foreach (float number in new[] { literal.X, literal.Y, literal.Z, literal.W }) tokens.Add(BitConverter.SingleToUInt32Bits(number));
        }
        tokens.Add(0xFFFFFFFF);
        return tokens.SelectMany(BitConverter.GetBytes).ToArray();
    }

    /// <summary>The vertex declaration of Direct3D 9: a D3DVERTEXELEMENT9 for each element, by its semantic.</summary>
    private static byte[] DeclarationOf9(ShaderElement[] inputs)
    {
        var bytes = new List<byte>();
        foreach (ShaderElement input in inputs)
        {
            byte usage = input.Semantic.ToUpperInvariant() switch { "POSITION" => 0, "BLENDWEIGHT" => 1, "BLENDINDICES" => 2, "NORMAL" => 3, "PSIZE" => 4, "TEXCOORD" => 5, "TANGENT" => 6, "BINORMAL" => 7, "COLOR" => 10, _ => throw new InvalidOperationException(input.Semantic) };
            bytes.AddRange(BitConverter.GetBytes((ushort)input.Stream));
            bytes.AddRange(BitConverter.GetBytes((ushort)input.Offset));
            bytes.AddRange(new byte[] { (byte)(input.Type.ComponentCount - 1), 0, usage, (byte)input.SemanticIndex });
        }
        bytes.AddRange(new byte[] { 0xFF, 0, 0, 0, 17, 0, 0, 0 });
        return bytes.ToArray();
    }
}
