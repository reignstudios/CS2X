using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.Metal;

public sealed class MetalEmitterOptions
{
    /// <summary>
    /// The platform the shaders are built for ("cs2x --platform"): a system. Null means
    /// the machine that builds. Nothing of a shader depends on it so far.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// The version of the Metal Shading Language the shaders are written for ("cs2x --arch
    /// msl-2.3"; <see cref="MetalCompiler.VersionOf"/>). Null means the one of the graphics API
    /// where its version is named, and MSL 2.3 (<see cref="MetalVersion.Default"/>) otherwise.
    /// </summary>
    public MetalVersion? Version { get; set; }

    /// <summary>
    /// Metal in the version the shaders are built for ("cs2x --target metal-2.4"), one of
    /// <see cref="MetalCompiler.GraphicsApis"/>. Null means the oldest Metal that takes the
    /// version of the language (<see cref="MetalCompiler.GraphicsApiOf"/>). The version is in
    /// the file of each shader, and it is the oldest macOS Apple's compiler builds a stage for.
    /// </summary>
    public GraphicsApi? ApiVersion { get; set; }

    /// <summary>
    /// A debug build ("cs2x --debug"). Apple's compiler then compiles the stages with debug
    /// information and keeps their source in the library; the source that is written is the same.
    /// </summary>
    public bool Debug { get; set; }

    /// <summary>
    /// The version of these options: the one named, or the one of the graphics API where its
    /// version is named ("--target metal-3.0": MSL 3.0), or the default.
    /// </summary>
    public MetalVersion VersionOrDefault
    {
        get
        {
            if (Version != null) return Version;
            if (ApiVersion != null && MetalCompiler.Target.StandardOf(ApiVersion, null) is LanguageStandard ofApi && MetalVersion.Find(ofApi.Name) is MetalVersion found) return found;
            return MetalVersion.Default;
        }
    }
}
