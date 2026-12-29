namespace CS2X.Core.Projects;

/// <summary>A C# project as CS2X sees it: its sources, the projects it references and its native files.</summary>
public sealed class ProjectInfo
{
    public ProjectInfo(string name, string directory, string? projectFile)
    {
        Name = name;
        Directory = directory;
        ProjectFile = projectFile;
    }

    public string Name { get; set; }
    public string Directory { get; }

    /// <summary>Full path of the .csproj, or null for a project made from loose source files.</summary>
    public string? ProjectFile { get; }

    public bool IsExecutable { get; set; }
    public bool AllowUnsafe { get; set; }
    /// <summary>
    /// What the project file sets "Nullable" to when that is anything but "disable" ("enable",
    /// "annotations", "warnings"); null otherwise. CS2X has no nullable reference types, so a
    /// project that turns them on is refused (FrontEnd).
    /// </summary>
    public string? NullableSetting { get; set; }
    public string? LanguageVersion { get; set; }

    /// <summary>
    /// The runtime a core library is, when it is another one than the usual runtime of its
    /// target: what its project file sets "CS2XRuntime" to ("micro" in CS2X.CoreLib.C.Micro),
    /// null otherwise. A program has the runtime of the core library it references
    /// (<see cref="RuntimeOfProgram"/>), and the target decides what that changes.
    /// </summary>
    public string? Runtime { get; set; }

    /// <summary>
    /// The configuration of C# the project was read with ("cs2x --configuration"): the value
    /// of "$(Configuration)" in its project file, which decides what its conditions include and
    /// what it defines. "Release" without the option, and for a project made from loose files.
    /// </summary>
    public string Configuration { get; set; } = ProjectLoader.ReleaseConfiguration;

    public List<string> SourceFiles { get; } = new();
    public List<string> DefineConstants { get; } = new();
    public List<ProjectInfo> References { get; } = new();

    /// <summary>Native runtime headers this project contributes to the generated program (CS2XNativeHeader items).</summary>
    public List<string> NativeHeaders { get; } = new();

    /// <summary>Native runtime sources this project contributes to the generated program (CS2XNativeSource items).</summary>
    public List<string> NativeSources { get; } = new();

    /// <summary>Native garbage collector adapters by GC name (CS2XNativeGC items), for example "boehm".</summary>
    public Dictionary<string, string> NativeGCSources { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Native runtime files that belong to a feature (the Feature metadata of the CS2XNative items),
    /// by feature name. An emitter adds them only to a program that needs the feature, so the
    /// lists above hold what every program gets and nothing else.
    /// </summary>
    public Dictionary<string, NativeFeature> NativeFeatures { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The files of a feature, creating its entry when it has none yet.</summary>
    public NativeFeature GetNativeFeature(string name)
    {
        if (!NativeFeatures.TryGetValue(name, out NativeFeature? feature))
        {
            feature = new NativeFeature(name);
            NativeFeatures.Add(name, feature);
        }
        return feature;
    }

    /// <summary>The runtime a project of this program names (<see cref="Runtime"/>), or null when none does.</summary>
    public string? RuntimeOfProgram()
    {
        foreach (ProjectInfo part in GetBuildOrder())
        {
            if (part.Runtime != null) return part.Runtime;
        }
        return null;
    }

    /// <summary>This project and everything it references, dependencies first, each project once.</summary>
    public IReadOnlyList<ProjectInfo> GetBuildOrder()
    {
        var order = new List<ProjectInfo>();
        var visited = new HashSet<ProjectInfo>();
        Visit(this, visited, order);
        return order;
    }

    private static void Visit(ProjectInfo project, HashSet<ProjectInfo> visited, List<ProjectInfo> order)
    {
        if (!visited.Add(project)) return;
        foreach (ProjectInfo reference in project.References) Visit(reference, visited, order);
        order.Add(project);
    }

    public override string ToString() => Name;
}

/// <summary>The native runtime files of one optional feature of a core library, such as "threads".</summary>
public sealed class NativeFeature
{
    public NativeFeature(string name) => Name = name;

    public string Name { get; }
    public List<string> Headers { get; } = new();
    public List<string> Sources { get; } = new();

    /// <summary>Sources that go with one garbage collector, by GC name.</summary>
    public Dictionary<string, List<string>> GCSources { get; } = new(StringComparer.OrdinalIgnoreCase);
}
