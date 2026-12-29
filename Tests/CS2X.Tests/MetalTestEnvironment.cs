using System.Collections.Concurrent;
using CS2X.Core.Tools;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the Metal target share: writing a test shader project (Tests/Shaders, the
/// projects the HLSL and the GLSL tests have: the three core libraries have the same types) in
/// the Metal Shading Language once for each version, and building its shaders.
///
/// One compiler reads what is written: Apple's, "metal" with "metallib", found the way a build
/// finds it (MetalToolchain). A Mac with Xcode has it; a test that needs it reports as skipped
/// on a machine without it, with what is missing, never as passed. A version the compiler of
/// the machine does not take (MSL 4.1 with an Xcode before 27) is skipped the same way. The
/// tests that only look at the source and the metadata need nothing.
/// </summary>
internal static class MetalTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<MetalCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, Lazy<MetalBuildResult>> Built = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, Lazy<string?>> NotTaken = new(StringComparer.Ordinal);
    private static readonly Lazy<MetalToolchain?> Found = new(MetalToolchain.Find);

    /// <summary>The version a build has that names none.</summary>
    public const string VersionName = "msl-2.3";

    /// <summary>Where the sources of the test shaders are written: artifacts/tests/metal.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "metal");

    /// <summary>Every version of the Metal Shading Language the target has.</summary>
    public static IEnumerable<string> Versions() => MetalVersion.All.Select(version => version.Name);

    public static MetalVersion Find(string version) => MetalVersion.Find(version) ?? throw new ArgumentException("no version of the Metal Shading Language: " + version);

    /// <summary>
    /// The shader projects of the tests that are shaders of the Metal Shading Language, in
    /// every version: where one uses what the language does not have (a double), its source
    /// asks for the language. Long is a project of the versions with integers of 64 bits, MSL
    /// 2.3 and later. Buffers reads buffers of elements, which every version has, and
    /// BuffersWritten has a pixel function that writes, which MSL 1.2 is the first to let one do.
    /// </summary>
    public static IEnumerable<string> Projects(MetalVersion version)
    {
        var projects = new List<string> { "Arrays", "Buffers", "Draw", "Features", "Interstage", "Language", "Layers", "Locals", "NativeCode", "NativeMembers", "NativeNames", "Simple", "Textured" };
        if (version.HasLong) projects.Insert(8, "Long");
        if (version.IsAtLeast(1, 2)) projects.Insert(2, "BuffersWritten");

        // Compute has compute functions, which every version has, and one of them reads a texture it writes, which MSL 1.2 is the first to have.
        // ComputeRun is the compute function the tests run on a device: it reads and writes textures of one number too.
        if (version.IsAtLeast(1, 2)) projects.InsertRange(3, new[] { "Compute", "ComputeRun" });

        // Tessellation has domain functions, which MSL 1.2 is the first to have.
        // TessellationDraw is the domain functions the tests draw a patch with on a device.
        if (version.IsAtLeast(1, 2)) projects.InsertRange(projects.IndexOf("Textured"), new[] { "Tessellation", "TessellationDraw" });

        // Mesh has mesh and amplification functions, which MSL 3.0 is the first to have, as mesh and object functions.
        // MeshDraw is the mesh functions the tests draw with on a device.
        if (version.IsAtLeast(3, 0)) projects.InsertRange(projects.IndexOf("NativeCode"), new[] { "Mesh", "MeshDraw" });

        // RayQuery has functions that trace rays themselves, which MSL 2.4 is the first to have.
        // RayQueryRun is the compute function the tests trace rays with on a device.
        if (version.IsAtLeast(2, 4)) projects.InsertRange(projects.IndexOf("Simple"), new[] { "RayQuery", "RayQueryRun" });
        return projects;
    }

    private static string Folder(string project, string version) => project.Replace('/', '-') + "-" + version;

    private static MetalEmitterOptions Options(string version) => new() { Version = Find(version) };

    /// <summary>Writes the shaders of a project for a version, once: artifacts/tests/metal/Simple-msl-2.3.</summary>
    public static MetalCompileResult Transpile(string project, string version = VersionName)
    {
        string folder = Folder(project, version);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<MetalCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return MetalCompiler.Compile(HlslTestEnvironment.ProjectDirectory(project), output, Options(version));
        })).Value;
    }

    /// <summary>The same, for a project that must be written without an error.</summary>
    public static MetalEmitResult Emit(string project, string version = VersionName)
    {
        MetalCompileResult compiled = Transpile(project, version);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        return compiled.Emit!;
    }

    public static MetalShaderOutput Shader(string project, string shader, string version = VersionName)
    {
        return Assert.Single(Emit(project, version).Shaders, each => each.Name == shader);
    }

    /// <summary>The source of one stage of a shader of a project.</summary>
    public static string Source(string project, string shader, ShaderStage stage, string version = VersionName)
    {
        return Assert.Single(Shader(project, shader, version).Sources, each => each.Stage == stage).Text;
    }

    /// <summary>The metadata of one shader of a project, as a program reads it. It needs no compiler.</summary>
    public static ShaderMetadata Metadata(string project, string shader, string version = VersionName)
    {
        return ShaderBinaryReader.ReadMetadata(ShaderText.MetadataAlone(Shader(project, shader, version).Metadata));
    }

    /// <summary>
    /// Apple's compiler of the Metal Shading Language on this machine; the test is skipped on a
    /// machine without it.
    /// </summary>
    public static MetalToolchain Toolchain()
    {
        Assert.SkipWhen(Found.Value == null, MetalToolchain.Missing);
        return Found.Value!;
    }

    /// <summary>
    /// The same, for one version: the test is also skipped where the compiler of this machine
    /// does not take the version, which it says of an empty source.
    /// </summary>
    public static MetalToolchain Toolchain(MetalVersion version)
    {
        MetalToolchain toolchain = Toolchain();
        string? refusal = NotTaken.GetOrAdd(version.Name, _ => new Lazy<string?>(() =>
        {
            string folder = Path.Combine(ArtifactsDirectory, "versions");
            Directory.CreateDirectory(folder);
            string source = Path.Combine(folder, version.Name + ".metal");
            File.WriteAllText(source, "#include <metal_stdlib>\n");
            ProcessResult compiled = toolchain.Compile(version, version.FirstMacOS.ToString(), source, Path.ChangeExtension(source, ".air"), debug: false);
            return compiled.Success ? null : compiled.Output.Trim();
        })).Value;
        Assert.SkipWhen(refusal != null, $"The compiler of the Metal Shading Language on this machine ({toolchain.Description}) does not take {version.DisplayName} (-std={version.CompilerStandard}): {refusal}");
        return toolchain;
    }

    /// <summary>Builds the shaders of a project, once, as a build of CS2X does: the file of each shader, with the library of Metal of each stage.</summary>
    public static MetalBuildResult Build(string project, string version = VersionName)
    {
        MetalEmitResult emit = Emit(project, version);
        return Built.GetOrAdd(Folder(project, version), _ => new Lazy<MetalBuildResult>(() => MetalBuilder.Build(emit, Options(version)))).Value;
    }

    /// <summary>The file of one shader of a project, built and read back. The test is skipped without the compiler, and where it does not take the version.</summary>
    public static ShaderBinary Binary(string project, string shader, string version = VersionName)
    {
        Toolchain(Find(version));
        MetalBuildResult built = Build(project, version);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        return ShaderBinaryReader.Read(Shader(project, shader, version).BinaryFile);
    }
}
