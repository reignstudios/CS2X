using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace CS2X.Core.Projects;

/// <summary>
/// A solution file as CS2X sees it: the C# projects it names. Both forms are read, the text form
/// (.sln) and the XML form (.slnx), without MSBuild, as <see cref="ProjectLoader"/> reads a project.
///
/// A solution adds no source to a program: a program is its project and the projects that one
/// references. The solution is a way to find the project of the program
/// (<see cref="ProjectLoader.ResolveProgram"/>). Its folders and its projects of other languages
/// are not read. Of its configurations the names are read (<see cref="Configurations"/>), so
/// that a build can be for one of them ("--configuration"); which configuration of a project a
/// solution builds for one of its own is not: every project of a program is read with the one name.
/// </summary>
public sealed class SolutionFile
{
    // Project("{type}") = "Name", "folder\Name.csproj", "{id}"
    private static readonly Regex ProjectLine = new(@"^\s*Project\(""[^""]*""\)\s*=\s*""[^""]*""\s*,\s*""([^""]*)""", RegexOptions.CultureInvariant);

    // Debug|Any CPU = Debug|Any CPU, inside GlobalSection(SolutionConfigurationPlatforms)
    private static readonly Regex ConfigurationLine = new(@"^\s*([^|=]+?)\s*\|[^=]*=", RegexOptions.CultureInvariant);

    private SolutionFile(string file, IReadOnlyList<string> projects, IReadOnlyList<string> configurations)
    {
        File = file;
        Projects = projects;
        Configurations = configurations;
    }

    /// <summary>
    /// The names of the configurations the solution defines, each once, as the file writes
    /// them: the first parts of "Debug|Any CPU" of a .sln file, the build types of a .slnx
    /// file. Empty for a solution that names none, which then has the two every project has
    /// (<see cref="ProjectLoader.DebugConfiguration"/>, <see cref="ProjectLoader.ReleaseConfiguration"/>).
    /// </summary>
    public IReadOnlyList<string> Configurations { get; }

    /// <summary>Full path of the solution file.</summary>
    public string File { get; }

    /// <summary>Full paths of the C# projects (.csproj) of the solution, in the order the file names them, each once.</summary>
    public IReadOnlyList<string> Projects { get; }

    /// <summary>True for a path that names a solution file by its extension (.sln or .slnx).</summary>
    public static bool IsSolution(string path)
    {
        string extension = Path.GetExtension(path);
        return string.Equals(extension, ".sln", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".slnx", StringComparison.OrdinalIgnoreCase);
    }

    public static SolutionFile Read(string path)
    {
        string file = Path.GetFullPath(path);
        if (!System.IO.File.Exists(file)) throw new ProjectLoadException($"Solution '{file}' does not exist.");

        var named = new List<string>();
        var configurations = new List<string>();
        void Configuration(string name)
        {
            name = name.Trim();
            if (name.Length > 0 && !configurations.Contains(name, StringComparer.OrdinalIgnoreCase)) configurations.Add(name);
        }
        try
        {
            if (string.Equals(Path.GetExtension(file), ".slnx", StringComparison.OrdinalIgnoreCase))
            {
                XDocument document = XDocument.Load(file);
                if (document.Root == null || document.Root.Name.LocalName != "Solution") throw new ProjectLoadException($"'{file}' is not a solution file: its root element is not <Solution>.");
                foreach (XElement element in document.Root.Descendants())
                {
                    if (element.Name.LocalName == "Project" && element.Attribute("Path")?.Value is { Length: > 0 } projectPath) named.Add(projectPath);

                    // <Configurations><BuildType Name="Profile" /></Configurations>: the configurations of the solution.
                    if (element.Name.LocalName == "BuildType" && element.Parent?.Name.LocalName == "Configurations" && element.Attribute("Name")?.Value is { } buildType) Configuration(buildType);
                }
            }
            else
            {
                bool inConfigurations = false;
                foreach (string line in System.IO.File.ReadLines(file))
                {
                    Match match = ProjectLine.Match(line);
                    if (match.Success) named.Add(match.Groups[1].Value);

                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("GlobalSection(SolutionConfigurationPlatforms)", StringComparison.OrdinalIgnoreCase)) inConfigurations = true;
                    else if (trimmed.StartsWith("EndGlobalSection", StringComparison.OrdinalIgnoreCase)) inConfigurations = false;
                    else if (inConfigurations && ConfigurationLine.Match(line) is { Success: true } configuration) Configuration(configuration.Groups[1].Value);
                }
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Xml.XmlException)
        {
            throw new ProjectLoadException($"Could not read '{file}': {exception.Message}");
        }

        string directory = Path.GetDirectoryName(file)!;
        var projects = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in named)
        {
            // A solution folder of a .sln file is written as a project too, and a solution can hold projects of other languages.
            if (!name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)) continue;
            string project = Path.GetFullPath(Path.Combine(directory, ProjectLoader.ItemPath(name)));
            if (seen.Add(project)) projects.Add(project);
        }
        return new SolutionFile(file, projects, configurations);
    }

    /// <summary>
    /// The properties MSBuild gives every project that is built as part of a solution, so that a
    /// project file can name a path from the folder of its solution ("$(SolutionDir)").
    /// </summary>
    public IReadOnlyDictionary<string, string> Properties => new Dictionary<string, string>
    {
        ["SolutionDir"] = Path.GetDirectoryName(File)! + Path.DirectorySeparatorChar,
        ["SolutionPath"] = File,
        ["SolutionFileName"] = Path.GetFileName(File),
        ["SolutionName"] = Path.GetFileNameWithoutExtension(File),
        ["SolutionExt"] = Path.GetExtension(File)
    };
}
