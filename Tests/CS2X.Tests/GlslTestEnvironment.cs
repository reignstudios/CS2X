using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.GLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the GLSL target share: writing a test shader project (Tests/Shaders, the
/// projects the HLSL tests have: the two core libraries have the same types) as GLSL once for
/// each version and graphics API, and building its shaders.
///
/// Three compilers read what is written. glslang, the reference compiler of GLSL, and glslc,
/// which compiles for Vulkan, are those of the Vulkan SDK, found the way a build finds them
/// (GlslToolchain). The third is the OpenGL driver of this machine (<see cref="GlDriver"/>),
/// which is what compiles a shader for OpenGL when a program runs. A test that needs one this
/// machine does not have reports as skipped, with what is missing, never as passed. The tests
/// that only look at the GLSL and the metadata need nothing.
/// </summary>
internal static class GlslTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<GlslCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, Lazy<GlslBuildResult>> Built = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The version a build for OpenGL has that names none.</summary>
    public const string VersionName = "glsl-3.30";

    /// <summary>The version a build for Vulkan has that names none.</summary>
    public const string VulkanVersionName = "glsl-4.50";

    /// <summary>Where the GLSL of the test shaders is written: artifacts/tests/glsl.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "glsl");

    /// <summary>Every version of GLSL and of GLSL ES the target has.</summary>
    public static IEnumerable<string> Versions() => GlslVersion.All.Select(version => version.Name);

    /// <summary>The versions that are compiled for Vulkan.</summary>
    public static IEnumerable<string> VulkanVersions() => GlslVersion.All.Where(version => version.IsForVulkan).Select(version => version.Name);

    public static GlslVersion Find(string version) => GlslVersion.Find(version) ?? throw new ArgumentException(GlslVersion.Unknown(version));

    /// <summary>
    /// The shader projects of the tests that are shaders of GLSL, in every version: where one
    /// uses what a version does not have (a double, which GLSL has from 4.00 on and GLSL ES
    /// never; an unsigned integer, which the versions before GLSL 1.30 and GLSL ES 3.00 lack),
    /// its source asks for the version. Long is none of them: GLSL has no integer of 64 bits.
    /// Layers is all about a texture of layers, which GLSL has from 1.30 on and GLSL ES from
    /// 3.00 on, so it is a project of those versions.
    ///
    /// Buffers is all about buffers of elements, which GLSL has from 4.30 on and GLSL ES from
    /// 3.10 on, and BuffersWritten about what a pixel function writes. OpenGL promises both to
    /// a pixel function, OpenGL ES to no function of these two stages, and Vulkan lets every
    /// function read a buffer and promises no writing to these two.
    ///
    /// Compute has compute functions, which GLSL has from 4.30 on and GLSL ES from 3.10 on, for
    /// every graphics API: its shaders keep to what each promises a compute function.
    ///
    /// Geometry has geometry functions, which GLSL has from 1.50 on and GLSL ES from 3.20 on,
    /// and GLSL ES 3.10 by an extension the build names (<see cref="Extensions"/>). Every
    /// version for Vulkan has them, on a device with the feature, which is an extension of the
    /// target too.
    ///
    /// Tessellation has hull and domain functions, which GLSL has from 4.00 on and GLSL ES
    /// from 3.20 on, and GLSL ES 3.10 by an extension the build names; for Vulkan, again, on a
    /// device with the feature. One of its shaders has a geometry function behind them.
    /// </summary>
    public static IEnumerable<string> Projects(GlslVersion version, ShaderApi api = ShaderApi.OpenGL)
    {
        var projects = new List<string> { "Arrays", "Features", "GlesLimits/Counted", "GlesLimits/Refused", "Interstage", "Language", "Locals", "NativeCode", "NativeMembers", "NativeNames", "Simple", "Textured" };
        if (version.IsAtLeast(130, 300)) projects.Insert(6, "Layers");
        // What an old version has by an extension of GLSL: the project of GLSL ES 1.00, and the one of GLSL 1.10 and 1.20. Each
        // is also a project of the versions that have all of it without an extension (the number of the instance from GLSL 1.40 on).
        if (version.IsEs100 || version.IsAtLeast(130, 300)) projects.Insert(2, "Extensions/Gles");
        if (version.IsAtLeast(140, 300) || (!version.Es && version.Number < 130)) projects.Insert(version.IsEs100 ? 2 : 3, "Extensions/Old");
        if (version.HasStorageBlocks && (api == ShaderApi.Vulkan || !version.Es)) projects.Insert(1, "Buffers");
        if (version.HasStorageBlocks && api != ShaderApi.Vulkan && !version.Es) projects.Insert(2, "BuffersWritten");
        if (version.HasCompute) projects.InsertRange(projects.IndexOf("Features"), new[] { "Compute", "ComputeRun" });
        if (version.HasGeometry || api == ShaderApi.Vulkan || version is { Es: true, Number: 310 }) projects.Insert(projects.IndexOf("GlesLimits/Counted"), "Geometry");
        if (version.HasTessellation || api == ShaderApi.Vulkan || version is { Es: true, Number: 310 }) projects.Insert(projects.IndexOf("Textured"), "Tessellation");
        return projects;
    }

    private static string Folder(string project, string version, ShaderApi api)
    {
        return project.Replace('/', '-') + "-" + version + (api == ShaderApi.OpenGL ? "" : "-" + api.ToString().ToLowerInvariant());
    }

    /// <summary>The version that leaves loops and indexes to the graphics hardware (appendix A of its specification).</summary>
    public const string Es100 = "glsl-es-1.00";

    /// <summary>
    /// The extensions a test project is built with for GLSL ES 1.00, where it uses what that
    /// version leaves to the graphics hardware: a build without them refuses the project, and
    /// every other version has no such extension. GlesLimits/Refused is all about them.
    /// </summary>
    public static IReadOnlyList<string> Extensions(string project, string version, ShaderApi api = ShaderApi.OpenGL)
    {
        // A double, which Arrays and Language have from GLSL 4.00 on: Vulkan computes with it only on a device that has the feature.
        // A geometry function: Vulkan runs one only on a device that has the feature, and GLSL ES 3.10 has one by an extension of GLSL.
        // (A changed copy of the project, "Geometry-...", and the project the devices draw with are built as the project is.)
        // A mesh and an amplification function, which Vulkan runs only on a device that has the feature.
        // (The name is for Vulkan and the versions with mesh functions alone, and so is not given to another build, which is refused for the shader it has.)
        // A vertex and a pixel function that use what a shader writes: Vulkan has a feature of a device for each, and OpenGL
        // promises a vertex function none. A project a test writes says by its name that it is built with the names ("...-stores").
        if (project.EndsWith("-stores", StringComparison.Ordinal))
        {
            if (api == ShaderApi.Vulkan) return project.EndsWith("-vertex-stores", StringComparison.Ordinal) ? new[] { GlslExtensions.VulkanVertexStores } : new[] { GlslExtensions.VulkanVertexStores, GlslExtensions.VulkanFragmentStores };
            return Find(version).Es ? Array.Empty<string>() : new[] { GlslExtensions.OpenGLVertexStorage };
        }
        if (HlslTestEnvironment.IsOfMeshFunctions(project)) return api == ShaderApi.Vulkan && Find(version).HasMesh ? new[] { GlslExtensions.VulkanMeshShader } : Array.Empty<string>();
        // A function that traces rays itself, which Vulkan lets one do only on a device that has the feature: as for a mesh function.
        if (HlslTestEnvironment.IsOfRayQueries(project)) return api == ShaderApi.Vulkan && Find(version).HasRayQuery ? new[] { GlslExtensions.VulkanRayQuery } : Array.Empty<string>();
        // The stages of ray tracing, which Vulkan runs only on a device that has the feature.
        if (HlslTestEnvironment.IsOfRayTracing(project)) return api == ShaderApi.Vulkan && Find(version).HasRayTracing ? new[] { GlslExtensions.VulkanRayTracing } : Array.Empty<string>();
        if (project.StartsWith("Tessellation", StringComparison.Ordinal))
        {
            // Hull and domain functions, and a geometry function behind them in one shader: as for a geometry function.
            if (api == ShaderApi.Vulkan) return new[] { GlslExtensions.VulkanGeometry, GlslExtensions.VulkanTessellation };
            return Find(version) is { Es: true, Number: 310 } ? new[] { GlslExtensions.GlesGeometry, GlslExtensions.GlesTessellation } : Array.Empty<string>();
        }
        if (project.StartsWith("Geometry", StringComparison.Ordinal))
        {
            if (api == ShaderApi.Vulkan) return new[] { GlslExtensions.VulkanGeometry };
            return Find(version) is { Es: true, Number: 310 } ? new[] { GlslExtensions.GlesGeometry } : Array.Empty<string>();
        }
        if (api == ShaderApi.Vulkan) return project is "Arrays" or "Language" && Find(version).HasDouble ? new[] { GlslExtensions.VulkanDouble } : Array.Empty<string>();
        if (project == "Extensions/Old") return Find(version) is { Es: false, Number: < 130 } ? OldExtensions : Array.Empty<string>();
        if (version != Es100) return Array.Empty<string>();
        return project switch
        {
            "Features" or "Language" => new[] { GlslExtensions.WhileLoop },
            "Locals" => new[] { GlslExtensions.DynamicIndex },
            "GlesLimits/Refused" => new[] { GlslExtensions.DynamicLoop, GlslExtensions.WhileLoop, GlslExtensions.DynamicIndex },
            "Extensions/Gles" => GlesExtensions,
            _ => Array.Empty<string>()
        };
    }

    private static readonly Regex Asked = new(@"^#extension (?<name>\S+) : require$", RegexOptions.Compiled | RegexOptions.Multiline);

    /// <summary>The extensions of GLSL a source asks for ("#extension GL_EXT_frag_depth : require"), in the order of its lines.</summary>
    public static string[] Asks(string source) => Asked.Matches(source).Select(match => match.Groups["name"].Value).ToArray();

    /// <summary>
    /// The extensions a shader asks for that glslang does not know, in the one of the Vulkan SDK
    /// 1.4: GL_EXT_gpu_shader4, and GL_EXT_draw_buffers in GLSL ES 1.00. glslang cannot read such
    /// a shader; a build writes it unchecked and says so, and the driver is what compiles it.
    /// </summary>
    public static string[] UnknownToGlslang(GlslShaderOutput shader)
    {
        return shader.Sources.SelectMany(source => Asks(source.Text)).Where(name => name is "GL_EXT_gpu_shader4" or "GL_EXT_draw_buffers").Distinct().ToArray();
    }

    /// <summary>The first Vulkan with mesh functions, as the GLSL target has it.</summary>
    public static GraphicsApi MeshVulkan => GlslCompiler.GraphicsApis.Single(each => each.Name == "vulkan-1.2");

    /// <summary>The extensions of GLSL that GLSL ES 1.00 has, all of which Extensions/Gles uses.</summary>
    public static readonly string[] GlesExtensions = { GlslExtensions.GlesDerivatives, GlslExtensions.GlesTextureLod, GlslExtensions.GlesFragDepth, GlslExtensions.GlesDrawBuffers, GlslExtensions.GlesTexture3D };

    /// <summary>The extensions of GLSL that GLSL 1.10 and 1.20 have, both of which Extensions/Old uses.</summary>
    public static readonly string[] OldExtensions = { GlslExtensions.OpenGLTextureLod, GlslExtensions.OpenGLGpuShader4 };

    private static GlslEmitterOptions Options(string project, string version, ShaderApi api, IReadOnlyList<string>? extensions = null)
    {
        var options = new GlslEmitterOptions { Version = Find(version), Api = api };
        // The projects with mesh functions are built for Vulkan 1.2, the first with mesh functions, and so are those with functions that trace rays.
        if ((HlslTestEnvironment.IsOfMeshFunctions(project) || HlslTestEnvironment.IsOfRayQueries(project) || HlslTestEnvironment.IsOfRayTracing(project)) && api == ShaderApi.Vulkan) options.ApiVersion = MeshVulkan;
        foreach (string extension in extensions ?? Extensions(project, version, api)) options.Extensions.Add(extension);
        return options;
    }

    /// <summary>
    /// Writes the shaders of a project for a version with the extensions that are named and no
    /// other, once: artifacts/tests/glsl/GlesLimits-Refused-glsl-es-1.00-with-gles-while-loop.
    /// </summary>
    public static GlslCompileResult TranspileWith(string project, string version, params string[] extensions)
    {
        string folder = Folder(project, version, ShaderApi.OpenGL) + "-with-" + (extensions.Length == 0 ? "nothing" : string.Join("-", extensions));
        return Transpiled.GetOrAdd(folder, _ => new Lazy<GlslCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(project), output, Options(project, version, ShaderApi.OpenGL, extensions));
        })).Value;
    }

    /// <summary>Writes the shaders of a project for a version and a graphics API, once: artifacts/tests/glsl/Simple-glsl-3.30.</summary>
    public static GlslCompileResult Transpile(string project, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        string folder = Folder(project, version, api);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<GlslCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return GlslCompiler.Compile(HlslTestEnvironment.ProjectDirectory(project), output, Options(project, version, api));
        })).Value;
    }

    /// <summary>The same, for a project that must be written without an error.</summary>
    public static GlslEmitResult Emit(string project, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        GlslCompileResult compiled = Transpile(project, version, api);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        return compiled.Emit!;
    }

    public static GlslShaderOutput Shader(string project, string shader, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        return Assert.Single(Emit(project, version, api).Shaders, each => each.Name == shader);
    }

    /// <summary>The GLSL of one stage of a shader of a project.</summary>
    public static string Source(string project, string shader, ShaderStage stage, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        return Assert.Single(Shader(project, shader, version, api).Sources, each => each.Stage == stage).Text;
    }

    /// <summary>
    /// The GLSL of one function of a stage of ray tracing of a shader of a project: a shader has
    /// a source for each such function, and its file says the function ("&lt;Class&gt;.&lt;Method&gt;.rchit").
    /// </summary>
    public static string Source(string project, string shader, string function, string version, ShaderApi api)
    {
        return Assert.Single(Shader(project, shader, version, api).Sources, each => Path.GetFileName(each.File).StartsWith(shader + "." + function + ".", StringComparison.Ordinal)).Text;
    }

    /// <summary>The metadata of one shader of a project, as a program reads it. It needs no compiler.</summary>
    public static ShaderMetadata Metadata(string project, string shader, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        return ShaderBinaryReader.ReadMetadata(ShaderText.MetadataAlone(Shader(project, shader, version, api).Metadata));
    }

    /// <summary>Builds the shaders of a project, once, as a build of CS2X does: the file of each shader, checked by glslang for OpenGL and compiled by glslc for Vulkan.</summary>
    public static GlslBuildResult Build(string project, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        GlslEmitResult emit = Emit(project, version, api);
        return Built.GetOrAdd(Folder(project, version, api), _ => new Lazy<GlslBuildResult>(() => GlslBuilder.Build(emit, Options(project, version, api)))).Value;
    }

    /// <summary>The file of one shader of a project, built and read back. For Vulkan the test is skipped without glslc.</summary>
    public static ShaderBinary Binary(string project, string shader, string version = VersionName, ShaderApi api = ShaderApi.OpenGL)
    {
        if (api == ShaderApi.Vulkan) SkipWithoutGlslc();
        GlslBuildResult built = Build(project, version, api);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        return ShaderBinaryReader.Read(Shader(project, shader, version, api).BinaryFile);
    }

    public static void SkipWithoutGlslc() => Assert.SkipWhen(GlslToolchain.FindGlslc() == null, GlslToolchain.MissingGlslc);

    /// <summary>The reference compiler of GLSL; the test is skipped on a machine without it.</summary>
    public static string Glslang()
    {
        string? glslang = GlslToolchain.FindGlslang();
        Assert.SkipWhen(glslang == null,
            $"glslang, the reference compiler of GLSL, was not found: it is part of the Vulkan SDK. Install the Vulkan SDK (its installer sets {GlslToolchain.VulkanSdkVariable}), put glslang on PATH, or set {GlslToolchain.GlslangVariable} to it or its folder.");
        return glslang!;
    }

    /// <summary>A program of the Vulkan SDK that lies next to glslc ("spirv-val"), or null.</summary>
    public static string? SdkTool(string name)
    {
        string? glslc = GlslToolchain.FindGlslc();
        if (glslc == null) return null;
        string file = Path.Combine(Path.GetDirectoryName(glslc)!, OperatingSystem.IsWindows() ? name + ".exe" : name);
        return File.Exists(file) ? file : null;
    }

    /// <summary>Runs glslang on files, with options, in the folder of the first file.</summary>
    public static ProcessResult RunGlslang(IEnumerable<string> options, params string[] files)
    {
        return ProcessRunner.Run(Glslang(), options.Concat(files).ToList(), Path.GetDirectoryName(files[0]), null, TimeSpan.FromMinutes(2));
    }

    /// <summary>The version of OpenGL or of OpenGL ES a version of the language is the one of: GLSL 3.30 is OpenGL 3.3, GLSL 1.10 is OpenGL 2.0, GLSL ES 1.00 is OpenGL ES 2.0.</summary>
    public static (int Major, int Minor) ApiVersion(GlslVersion version) => (version.ApiMajor, version.ApiMinor);

    /// <summary>
    /// Runs <paramref name="work"/> with the OpenGL driver of this machine, in a context of the
    /// API the version is the language of. The test is skipped, with the reason, on a machine
    /// that has no such context: a system that is not Windows (the context is made through
    /// WGL), a session without a desktop or without graphics hardware, or a driver without
    /// that version.
    /// </summary>
    public static T WithDriver<T>(GlslVersion version, Func<GlDriver, T> work) where T : class
    {
        (int major, int minor) = ApiVersion(version);
        T? result = GlDriver.Run(version.Es, major, minor, work, out string? unavailable);
        Assert.SkipWhen(result == null, "The OpenGL driver of this machine compiles no " + version.DisplayName + ": " + unavailable);
        return result!;
    }
}
