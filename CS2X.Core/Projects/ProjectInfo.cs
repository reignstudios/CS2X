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
    public bool NullableEnabled { get; set; }
    public string? LanguageVersion { get; set; }

    public List<string> SourceFiles { get; } = new();
    public List<string> DefineConstants { get; } = new();
    public List<ProjectInfo> References { get; } = new();

    /// <summary>Native runtime headers this project contributes to the generated program (CS2XNativeHeader items).</summary>
    public List<string> NativeHeaders { get; } = new();

    /// <summary>Native runtime sources this project contributes to the generated program (CS2XNativeSource items).</summary>
    public List<string> NativeSources { get; } = new();

    /// <summary>Native garbage collector adapters by GC name (CS2XNativeGC items), for example "boehm".</summary>
    public Dictionary<string, string> NativeGCSources { get; } = new(StringComparer.OrdinalIgnoreCase);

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
