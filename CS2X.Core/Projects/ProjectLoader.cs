using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace CS2X.Core.Projects;

public sealed class ProjectLoadException : Exception
{
    public ProjectLoadException(string message) : base(message)
    {
    }
}

/// <summary>
/// Where the program of a run comes from (<see cref="ProjectLoader.ResolveProgram"/>): its project
/// file, and the solution it was found in, if it was.
/// </summary>
public sealed record ProgramSource(string ProjectFile, SolutionFile? Solution, string Configuration = ProjectLoader.ReleaseConfiguration)
{
    /// <summary>
    /// The properties every project of the program is loaded with: the configuration of C# it
    /// is read in (<see cref="ProjectLoader.ConfigurationProperty"/>), and those of the solution, if there is one.
    /// </summary>
    public IReadOnlyDictionary<string, string> Properties => ProjectLoader.WithProperties(
        new Dictionary<string, string> { [ProjectLoader.ConfigurationProperty] = Configuration }, Solution?.Properties);
}

/// <summary>
/// Loads SDK-style .csproj files without MSBuild.
///
/// CS2X needs only a small part of a project: its source files, project references, a few compiler
/// properties and the CS2X native items. This loader evaluates exactly that subset: PropertyGroup,
/// ItemGroup, Import of plain .props/.targets files, Directory.Build.props, default **/*.cs globbing,
/// $(Property) expansion and simple == / != / Exists conditions. Anything else is ignored.
/// Loading through MSBuild (MSBuildWorkspace) is deferred until a project needs more than this.
///
/// The caller can give properties of the build ("global properties" in MSBuild): each is set in
/// every project that is loaded, the referenced ones included, and no project file changes it.
/// CS2X sets one, <see cref="TargetProperty"/>, and those of the solution a program was found in (<see cref="SolutionFile.Properties"/>).
/// </summary>
public sealed class ProjectLoader
{
    /// <summary>
    /// The property that names the target a program is built for: "CS2XTarget", with the name
    /// of the target ("c", "js": Target.Name). A project file tests it in a condition to reference
    /// the core library of that target. In the IDE and in "dotnet build" it is empty.
    /// </summary>
    public const string TargetProperty = "CS2XTarget";

    /// <summary>
    /// The property that names the configuration of C# a project is read in: "Configuration",
    /// as in MSBuild ("cs2x --configuration"). A project file tests it in its conditions, which
    /// is all a configuration is to CS2X: what the project includes and defines. It says
    /// nothing about how the output is built, which is always the optimized build.
    /// </summary>
    public const string ConfigurationProperty = "Configuration";

    /// <summary>The configuration a project is read in without "--configuration", and one every project has.</summary>
    public const string ReleaseConfiguration = "Release";

    /// <summary>The other configuration every project has. A project that is read in it defines DEBUG, as the .NET SDK does.</summary>
    public const string DebugConfiguration = "Debug";

    private readonly Dictionary<string, ProjectInfo> _loaded = new(StringComparer.OrdinalIgnoreCase);
    private readonly IReadOnlyDictionary<string, string>? _properties;

    private ProjectLoader(IReadOnlyDictionary<string, string>? properties) => _properties = properties;

    /// <summary>Loads a project from a .csproj file, or from a directory that contains exactly one.</summary>
    public static ProjectInfo Load(string path, IReadOnlyDictionary<string, string>? properties = null)
    {
        return new ProjectLoader(properties).LoadProject(ResolveProjectFile(path));
    }

    /// <summary>Creates a project from loose source files and already loaded references.</summary>
    public static ProjectInfo FromSources(string name, string directory, IEnumerable<string> sourceFiles, IEnumerable<ProjectInfo> references, bool isExecutable = true)
    {
        var project = new ProjectInfo(name, directory, null) { IsExecutable = isExecutable };
        project.SourceFiles.AddRange(sourceFiles.Select(Path.GetFullPath));
        project.References.AddRange(references);
        return project;
    }

    public static string ResolveProjectFile(string path)
    {
        string fullPath = Path.GetFullPath(path);
        if (File.Exists(fullPath)) return fullPath;
        if (Directory.Exists(fullPath))
        {
            string[] candidates = Directory.GetFiles(fullPath, "*.csproj");
            if (candidates.Length == 1) return candidates[0];
            throw new ProjectLoadException(candidates.Length == 0
                ? $"No .csproj file was found in '{fullPath}'."
                : $"More than one .csproj file was found in '{fullPath}'. Pass the project file explicitly.");
        }
        throw new ProjectLoadException($"Project '{fullPath}' does not exist.");
    }

    /// <summary>
    /// The project of the program a command line names: a project file, a solution file (.sln or
    /// .slnx), or a directory with one project file or, when it has none, one solution file.
    ///
    /// A run builds one program, so a solution has to lead to one project. Its programs are the
    /// projects that reference the core library of the target (<paramref name="coreLibrary"/>:
    /// the name of its project, or a name that goes on with "." after it, as CS2X.CoreLib.C.Micro
    /// does after CS2X.CoreLib.C) and, for a target whose programs start at Main, are executables.
    /// Tools, tests and programs of other targets in the same solution are none of them. One such
    /// project is the program; with several, <paramref name="projectName"/> ("--project") says
    /// which, and it can name any C# project of the solution, so that one that is no program gets
    /// the error of the compiler that says why.
    /// </summary>
    /// <param name="properties">The properties of the build the target loads its projects with.</param>
    /// <param name="targetName">The name of the target, for the messages.</param>
    /// <param name="configuration">
    /// The configuration of C# the program is read in, as the command line names it
    /// ("--configuration"), or null for Release. It has to be one the program has
    /// (<see cref="ResolveConfiguration"/>).
    /// </param>
    public static ProgramSource ResolveProgram(
        string path, string? projectName, IReadOnlyDictionary<string, string>? properties, string coreLibrary, bool startsAtMain, string targetName, string? configuration = null)
    {
        ProgramSource source = FindProgram(path, projectName, WithConfiguration(properties, configuration), coreLibrary, startsAtMain, targetName);
        return source with { Configuration = ResolveConfiguration(configuration, source, properties) };
    }

    /// <summary>The properties of a build with the configuration a command line names, as it names it, where it names one.</summary>
    private static IReadOnlyDictionary<string, string>? WithConfiguration(IReadOnlyDictionary<string, string>? properties, string? configuration)
    {
        return configuration == null ? properties : WithProperties(properties, new Dictionary<string, string> { [ConfigurationProperty] = configuration });
    }

    /// <summary>
    /// The configuration of C# a program is read in, in the spelling that defines it:
    /// <paramref name="word"/> is what the command line names, or null for Release.
    ///
    /// Debug and Release are configurations of every project, as in the .NET SDK. Any other
    /// name has to be one the program defines: in the "Configurations" property of its project,
    /// in a condition of its project file (or of a file that one imports, Directory.Build.props
    /// included) that compares "$(Configuration)" with it, or as a configuration of the solution
    /// the program was found in. A name that is none of them is an error and not a build in
    /// which no condition holds: a command line is built as it is written or not at all.
    /// </summary>
    public static string ResolveConfiguration(string? word, ProgramSource source, IReadOnlyDictionary<string, string>? properties)
    {
        if (word == null) return ReleaseConfiguration;
        string name = word.Trim();
        if (string.Equals(name, ReleaseConfiguration, StringComparison.OrdinalIgnoreCase)) return ReleaseConfiguration;
        if (string.Equals(name, DebugConfiguration, StringComparison.OrdinalIgnoreCase)) return DebugConfiguration;

        var defined = new List<string> { DebugConfiguration, ReleaseConfiguration };
        void Add(IEnumerable<string> names)
        {
            foreach (string each in names)
            {
                if (!defined.Contains(each, StringComparer.OrdinalIgnoreCase)) defined.Add(each);
            }
        }
        Add(ConfigurationsOf(source.ProjectFile, WithProperties(WithConfiguration(properties, name), source.Solution?.Properties)));
        if (source.Solution != null) Add(source.Solution.Configurations);

        if (defined.FirstOrDefault(each => string.Equals(each, name, StringComparison.OrdinalIgnoreCase)) is string found) return found;
        throw new ProjectLoadException(
            $"Project '{source.ProjectFile}' has no configuration '{name}' (--configuration)" + (source.Solution != null ? $", and neither has solution '{source.Solution.File}'" : "") + ". " +
            $"The configurations are: {string.Join(", ", defined)}. A configuration is one of the property Configurations of the project, or one a condition of the project file compares $(Configuration) with.");
    }

    /// <summary>
    /// The names of the configurations a project file defines beyond Debug and Release: those
    /// of its "Configurations" property, and those its conditions compare "$(Configuration)" with.
    /// </summary>
    public static IReadOnlyList<string> ConfigurationsOf(string projectFile, IReadOnlyDictionary<string, string>? properties)
    {
        projectFile = Path.GetFullPath(projectFile);
        if (!File.Exists(projectFile)) throw new ProjectLoadException($"Project '{projectFile}' does not exist.");
        Evaluation evaluation = Evaluate(projectFile, properties);
        var names = new List<string>();
        foreach (string name in (evaluation.Get("Configurations") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Concat(evaluation.ComparedConfigurations))
        {
            if (!names.Contains(name, StringComparer.OrdinalIgnoreCase)) names.Add(name);
        }
        return names;
    }

    /// <summary>A project file evaluated as a build reads it: Directory.Build.props, the file, Directory.Build.targets.</summary>
    private static Evaluation Evaluate(string projectFile, IReadOnlyDictionary<string, string>? properties)
    {
        string directory = Path.GetDirectoryName(projectFile)!;
        var evaluation = new Evaluation(projectFile, properties);
        string? directoryBuildProps = FindUpwards(directory, "Directory.Build.props");
        if (directoryBuildProps != null) evaluation.Evaluate(directoryBuildProps);
        evaluation.Evaluate(projectFile);
        string? directoryBuildTargets = FindUpwards(directory, "Directory.Build.targets");
        if (directoryBuildTargets != null) evaluation.Evaluate(directoryBuildTargets);
        return evaluation;
    }

    private static ProgramSource FindProgram(
        string path, string? projectName, IReadOnlyDictionary<string, string>? properties, string coreLibrary, bool startsAtMain, string targetName)
    {
        string fullPath = Path.GetFullPath(path);
        string? solutionFile = null;
        if (File.Exists(fullPath))
        {
            if (SolutionFile.IsSolution(fullPath)) solutionFile = fullPath;
        }
        else if (Directory.Exists(fullPath) && Directory.GetFiles(fullPath, "*.csproj").Length == 0)
        {
            // "*.sln" would also find the .slnx files on Windows, so the extension is compared here.
            string[] solutions = Directory.GetFiles(fullPath).Where(SolutionFile.IsSolution).ToArray();
            if (solutions.Length > 1) throw new ProjectLoadException($"More than one solution file was found in '{fullPath}'. Pass the solution file explicitly.");
            if (solutions.Length == 0) throw new ProjectLoadException($"No .csproj file and no solution file (.sln, .slnx) was found in '{fullPath}'.");
            solutionFile = solutions[0];
        }

        if (solutionFile == null)
        {
            string projectFile = ResolveProjectFile(path);
            if (projectName != null) throw new ProjectLoadException($"'--project {projectName}' chooses a project of a solution, and '{projectFile}' is a project. Leave the option out.");
            return new ProgramSource(projectFile, null);
        }

        SolutionFile solution = SolutionFile.Read(solutionFile);
        if (projectName != null) return new ProgramSource(NamedProject(solution, projectName), solution);

        Dictionary<string, string> all = WithProperties(properties, solution.Properties);
        var programs = new List<string>();
        var loader = new ProjectLoader(all);
        foreach (string projectFile in solution.Projects)
        {
            ProjectInfo project;
            try
            {
                project = loader.LoadProject(projectFile);
            }
            catch (ProjectLoadException)
            {
                // A project that cannot be read is no program of this run. The loader may hold half of it, so the next project gets a new one.
                loader = new ProjectLoader(all);
                continue;
            }
            if (startsAtMain && !project.IsExecutable) continue;
            if (project.GetBuildOrder().Any(part => !ReferenceEquals(part, project) && IsCoreLibrary(part, coreLibrary))) programs.Add(projectFile);
        }

        if (programs.Count == 1) return new ProgramSource(programs[0], solution);

        string what = startsAtMain ? "an executable (OutputType Exe) that references" : "a project that references";
        if (programs.Count == 0)
        {
            throw new ProjectLoadException(
                $"Solution '{solution.File}' has no program for the target '{targetName}': such a program is {what} the core library {coreLibrary}. " +
                "Name the project with --project <name>, or pass the project file.");
        }
        throw new ProjectLoadException(
            $"Solution '{solution.File}' has {programs.Count} programs for the target '{targetName}', and a run builds one: " +
            string.Join(", ", programs.Select(Path.GetFileNameWithoutExtension)) + ". Name one with --project <name>.");
    }

    /// <summary>The properties of a build with those of the solution a project was found in.</summary>
    public static Dictionary<string, string> WithProperties(IReadOnlyDictionary<string, string>? properties, IReadOnlyDictionary<string, string>? more)
    {
        var all = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (properties != null) foreach (KeyValuePair<string, string> property in properties) all[property.Key] = property.Value;
        if (more != null) foreach (KeyValuePair<string, string> property in more) all[property.Key] = property.Value;
        return all;
    }

    private static bool IsCoreLibrary(ProjectInfo project, string coreLibrary)
    {
        string name = Path.GetFileNameWithoutExtension(project.ProjectFile) ?? project.Name;
        return string.Equals(name, coreLibrary, StringComparison.OrdinalIgnoreCase) || name.StartsWith(coreLibrary + ".", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The project of a solution that "--project" names: by the name of its file, with or without ".csproj", or by its path.</summary>
    private static string NamedProject(SolutionFile solution, string projectName)
    {
        string name = projectName.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) ? projectName.Substring(0, projectName.Length - ".csproj".Length) : projectName;
        List<string> found;
        if (name.IndexOfAny(new[] { '/', '\\' }) >= 0)
        {
            string file = ItemPath(name) + ".csproj";
            string here = Path.GetFullPath(file);
            string inSolution = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(solution.File)!, file));
            found = solution.Projects.Where(project => string.Equals(project, here, StringComparison.OrdinalIgnoreCase) || string.Equals(project, inSolution, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        else
        {
            found = solution.Projects.Where(project => string.Equals(Path.GetFileNameWithoutExtension(project), name, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (found.Count == 1) return found[0];
        if (found.Count == 0)
        {
            throw new ProjectLoadException(
                $"Solution '{solution.File}' has no C# project '{projectName}'. Its projects are: {string.Join(", ", solution.Projects.Select(Path.GetFileNameWithoutExtension))}.");
        }
        throw new ProjectLoadException(
            $"Solution '{solution.File}' has {found.Count} projects named '{projectName}'. Name one by its path: {string.Join(", ", found.Select(project => Path.GetRelativePath(Path.GetDirectoryName(solution.File)!, project)))}.");
    }

    /// <summary>
    /// The name of the library that has the intrinsics classes of CS2X for a program on .NET
    /// (CS2X.Libraries/System.Runtime.Intrinsics.Extensions: the classes of the core library's
    /// namespaces of that name, where IsSupported is false and every method throws). A program
    /// that also runs on .NET references it. CS2X does not load a referenced project of that
    /// name: the program gets the classes of its core library, where the instructions are, and
    /// the library's would be the same classes a second time.
    /// </summary>
    public const string ExtensionsLibrary = "System.Runtime.Intrinsics.Extensions";

    private ProjectInfo LoadProject(string projectFile)
    {
        projectFile = Path.GetFullPath(projectFile);
        if (_loaded.TryGetValue(projectFile, out ProjectInfo? existing)) return existing;
        if (!File.Exists(projectFile)) throw new ProjectLoadException($"Project '{projectFile}' does not exist.");

        string directory = Path.GetDirectoryName(projectFile)!;
        var project = new ProjectInfo(Path.GetFileNameWithoutExtension(projectFile), directory, projectFile);
        _loaded.Add(projectFile, project);

        Evaluation evaluation = Evaluate(projectFile, _properties);
        project.Configuration = evaluation.Get(ConfigurationProperty) ?? ReleaseConfiguration;

        project.Name = evaluation.Get("AssemblyName") is { Length: > 0 } assemblyName ? assemblyName : project.Name;
        project.IsExecutable = string.Equals(evaluation.Get("OutputType"), "Exe", StringComparison.OrdinalIgnoreCase)
            || string.Equals(evaluation.Get("OutputType"), "WinExe", StringComparison.OrdinalIgnoreCase);
        project.AllowUnsafe = IsTrue(evaluation.Get("AllowUnsafeBlocks"));
        string nullable = (evaluation.Get("Nullable") ?? "").Trim();
        if (nullable.Length > 0 && !string.Equals(nullable, "disable", StringComparison.OrdinalIgnoreCase)) project.NullableSetting = nullable;
        project.LanguageVersion = evaluation.Get("LangVersion") is { Length: > 0 } langVersion ? langVersion : null;
        project.Runtime = evaluation.Get("CS2XRuntime") is { Length: > 0 } runtime ? runtime.Trim() : null;

        foreach (string define in (evaluation.Get("DefineConstants") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!project.DefineConstants.Contains(define)) project.DefineConstants.Add(define);
        }

        // The .NET SDK defines DEBUG in every project that is built in the configuration Debug, unless the project says
        // not to. CS2X does not read the files of the SDK, so it does that here: "#if DEBUG" is what a configuration is for.
        if (string.Equals(project.Configuration, DebugConfiguration, StringComparison.OrdinalIgnoreCase)
            && !IsTrue(evaluation.Get("DisableImplicitConfigurationDefines"))
            && !project.DefineConstants.Contains("DEBUG"))
        {
            project.DefineConstants.Add("DEBUG");
        }

        var sources = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.Equals(evaluation.Get("EnableDefaultCompileItems"), "false", StringComparison.OrdinalIgnoreCase))
        {
            foreach (string file in ExpandGlob(directory, "**/*.cs")) sources.Add(file);
        }

        foreach (Item item in evaluation.Items)
        {
            switch (item.Type)
            {
                case "Compile":
                    if (item.Include != null)
                    {
                        foreach (string file in ExpandGlob(item.BaseDirectory, item.Include)) sources.Add(file);
                    }
                    if (item.Remove != null)
                    {
                        foreach (string file in ExpandGlob(item.BaseDirectory, item.Remove)) sources.Remove(file);
                    }
                    break;

                case "ProjectReference":
                    if (item.Include == null) break;
                    if (string.Equals(item.Metadata("ReferenceOutputAssembly"), "false", StringComparison.OrdinalIgnoreCase)) break;
                    foreach (string include in item.Include.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        // The classes of this library are the core library's for a program CS2X compiles (ExtensionsLibrary).
                        if (string.Equals(Path.GetFileNameWithoutExtension(ItemPath(include)), ExtensionsLibrary, StringComparison.OrdinalIgnoreCase)) continue;
                        ProjectInfo reference = LoadProject(Path.GetFullPath(Path.Combine(item.BaseDirectory, ItemPath(include))));
                        if (!project.References.Contains(reference)) project.References.Add(reference);
                    }
                    break;

                // A native item with Feature metadata belongs to that feature and is not part of every program.
                case "CS2XNativeHeader":
                    if (item.Include != null)
                    {
                        List<string> headers = item.Metadata("Feature") is { Length: > 0 } feature ? project.GetNativeFeature(feature).Headers : project.NativeHeaders;
                        headers.AddRange(ExpandGlob(item.BaseDirectory, item.Include));
                    }
                    break;

                case "CS2XNativeSource":
                    if (item.Include != null)
                    {
                        List<string> nativeSources = item.Metadata("Feature") is { Length: > 0 } feature ? project.GetNativeFeature(feature).Sources : project.NativeSources;
                        nativeSources.AddRange(ExpandGlob(item.BaseDirectory, item.Include));
                    }
                    break;

                case "CS2XNativeGC":
                    if (item.Include != null)
                    {
                        string gc = item.Metadata("GC") ?? Path.GetFileNameWithoutExtension(ItemPath(item.Include));
                        string path = Path.GetFullPath(Path.Combine(item.BaseDirectory, ItemPath(item.Include)));
                        if (item.Metadata("Feature") is { Length: > 0 } feature)
                        {
                            Dictionary<string, List<string>> byCollector = project.GetNativeFeature(feature).GCSources;
                            if (!byCollector.TryGetValue(gc, out List<string>? files)) byCollector[gc] = files = new List<string>();
                            files.Add(path);
                        }
                        else
                        {
                            project.NativeGCSources[gc] = path;
                        }
                    }
                    break;
            }
        }

        string objDirectory = Path.Combine(directory, "obj") + Path.DirectorySeparatorChar;
        string binDirectory = Path.Combine(directory, "bin") + Path.DirectorySeparatorChar;
        foreach (string file in sources)
        {
            if (file.StartsWith(objDirectory, StringComparison.OrdinalIgnoreCase)) continue;
            if (file.StartsWith(binDirectory, StringComparison.OrdinalIgnoreCase)) continue;
            project.SourceFiles.Add(file);
        }
        return project;
    }

    private static bool IsTrue(string? value) => string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// A path as a project file writes it, for the system this runs on. Project files are written
    /// with "\" between folders, which MSBuild reads as "/" on a system whose paths have "/"
    /// (Linux, macOS). On Windows the path is returned as it is.
    /// </summary>
    internal static string ItemPath(string path) => Path.DirectorySeparatorChar == '\\' ? path : path.Replace('\\', '/');

    private static string? FindUpwards(string directory, string fileName)
    {
        for (DirectoryInfo? current = new DirectoryInfo(directory); current != null; current = current.Parent)
        {
            string candidate = Path.Combine(current.FullName, fileName);
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }

    /// <summary>Expands a semicolon separated list of paths that may contain *, ** and ? wildcards.</summary>
    internal static List<string> ExpandGlob(string baseDirectory, string patterns)
    {
        var result = new List<string>();
        foreach (string raw in patterns.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string pattern = raw.Replace('\\', '/');
            int wildcard = pattern.IndexOfAny(new[] { '*', '?' });
            if (wildcard < 0)
            {
                string file = Path.GetFullPath(Path.Combine(baseDirectory, pattern));
                if (File.Exists(file)) result.Add(file);
                continue;
            }

            int split = pattern.LastIndexOf('/', wildcard);
            string fixedPart = split >= 0 ? pattern.Substring(0, split) : "";
            string wildPart = split >= 0 ? pattern.Substring(split + 1) : pattern;
            string root = Path.GetFullPath(Path.Combine(baseDirectory, fixedPart));
            if (!Directory.Exists(root)) continue;

            var regex = new Regex("^" + GlobToRegex(wildPart) + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            bool recursive = wildPart.Contains("**") || wildPart.Contains('/');
            foreach (string file in Directory.EnumerateFiles(root, "*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
            {
                string relative = Path.GetRelativePath(root, file).Replace('\\', '/');
                if (regex.IsMatch(relative)) result.Add(Path.GetFullPath(file));
            }
        }
        result.Sort(StringComparer.OrdinalIgnoreCase);
        return result;
    }

    private static string GlobToRegex(string glob)
    {
        var builder = new StringBuilder();
        for (int i = 0; i < glob.Length; i++)
        {
            char c = glob[i];
            if (c == '*')
            {
                if (i + 1 < glob.Length && glob[i + 1] == '*')
                {
                    i++;
                    if (i + 1 < glob.Length && glob[i + 1] == '/')
                    {
                        i++;
                        builder.Append("(?:.*/)?");
                    }
                    else
                    {
                        builder.Append(".*");
                    }
                }
                else
                {
                    builder.Append("[^/]*");
                }
            }
            else if (c == '?')
            {
                builder.Append("[^/]");
            }
            else
            {
                builder.Append(Regex.Escape(c.ToString()));
            }
        }
        return builder.ToString();
    }

    private sealed class Item
    {
        public string Type = "";
        public string? Include;
        public string? Remove;
        public string BaseDirectory = "";
        public Dictionary<string, string> Values = new(StringComparer.OrdinalIgnoreCase);
        public string? Metadata(string name) => Values.TryGetValue(name, out string? value) ? value : null;
    }

    /// <summary>A tiny evaluator for the MSBuild constructs listed on <see cref="ProjectLoader"/>.</summary>
    private sealed class Evaluation
    {
        private readonly Dictionary<string, string> _properties = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _evaluated = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _fixed = new(StringComparer.OrdinalIgnoreCase);
        private string _currentFile;

        public List<Item> Items { get; } = new();

        /// <summary>What the conditions that were read compare "$(Configuration)" with: the configurations the files name.</summary>
        public List<string> ComparedConfigurations { get; } = new();

        public Evaluation(string projectFile, IReadOnlyDictionary<string, string>? properties)
        {
            if (properties != null)
            {
                // Properties of the build: a project file cannot set them, as with MSBuild's global properties.
                foreach (KeyValuePair<string, string> property in properties)
                {
                    _properties[property.Key] = property.Value;
                    _fixed.Add(property.Key);
                }
            }
            _currentFile = projectFile;
            _properties["MSBuildProjectFile"] = Path.GetFileName(projectFile);
            _properties["MSBuildProjectName"] = Path.GetFileNameWithoutExtension(projectFile);
            _properties["MSBuildProjectDirectory"] = Path.GetDirectoryName(projectFile)!;
            _properties["MSBuildProjectFullPath"] = projectFile;
            // A build names its configuration as a property of the build; without one a project is read in Release.
            if (!_properties.ContainsKey(ConfigurationProperty)) _properties[ConfigurationProperty] = ReleaseConfiguration;
        }

        public string? Get(string name) => _properties.TryGetValue(name, out string? value) ? value : null;

        public void Evaluate(string file)
        {
            file = Path.GetFullPath(file);
            if (!_evaluated.Add(file)) return;

            XDocument document;
            try
            {
                document = XDocument.Load(file);
            }
            catch (Exception exception)
            {
                throw new ProjectLoadException($"Could not read '{file}': {exception.Message}");
            }

            string savedFile = _currentFile;
            _currentFile = file;
            try
            {
                if (document.Root == null) return;
                foreach (XElement element in document.Root.Elements())
                {
                    if (!Condition(element)) continue;
                    switch (element.Name.LocalName)
                    {
                        case "PropertyGroup":
                            foreach (XElement property in element.Elements())
                            {
                                if (Condition(property) && !_fixed.Contains(property.Name.LocalName)) _properties[property.Name.LocalName] = Expand(property.Value.Trim());
                            }
                            break;

                        case "ItemGroup":
                            foreach (XElement itemElement in element.Elements())
                            {
                                if (!Condition(itemElement)) continue;
                                var item = new Item
                                {
                                    Type = itemElement.Name.LocalName,
                                    Include = ExpandAttribute(itemElement, "Include"),
                                    Remove = ExpandAttribute(itemElement, "Remove"),
                                    BaseDirectory = Path.GetDirectoryName(_properties["MSBuildProjectFullPath"])!
                                };
                                foreach (XAttribute attribute in itemElement.Attributes())
                                {
                                    item.Values[attribute.Name.LocalName] = Expand(attribute.Value);
                                }
                                foreach (XElement metadata in itemElement.Elements())
                                {
                                    item.Values[metadata.Name.LocalName] = Expand(metadata.Value.Trim());
                                }
                                Items.Add(item);
                            }
                            break;

                        case "Import":
                            string? importPath = ExpandAttribute(element, "Project");
                            if (string.IsNullOrEmpty(importPath) || element.Attribute("Sdk") != null) break;
                            string resolved = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, ItemPath(importPath)));
                            if (File.Exists(resolved)) Evaluate(resolved);
                            break;
                    }
                }
            }
            finally
            {
                _currentFile = savedFile;
            }
        }

        private string? ExpandAttribute(XElement element, string name)
        {
            string? value = element.Attribute(name)?.Value;
            return value == null ? null : Expand(value);
        }

        private string Expand(string value)
        {
            if (!value.Contains("$(")) return value;
            return Regex.Replace(value, @"\$\(([A-Za-z_][A-Za-z0-9_]*)\)", match =>
            {
                string name = match.Groups[1].Value;
                if (string.Equals(name, "MSBuildThisFileDirectory", StringComparison.OrdinalIgnoreCase))
                {
                    return Path.GetDirectoryName(_currentFile)! + Path.DirectorySeparatorChar;
                }
                if (string.Equals(name, "MSBuildThisFileFullPath", StringComparison.OrdinalIgnoreCase)) return _currentFile;
                return _properties.TryGetValue(name, out string? property) ? property : "";
            });
        }

        private bool Condition(XElement element)
        {
            string? condition = element.Attribute("Condition")?.Value;
            if (string.IsNullOrWhiteSpace(condition)) return true;
            NoteConfigurations(condition);
            string expanded = Expand(condition).Trim();

            // "a Or b And c": true when one of the parts between "Or" is, and such a part when all of its parts between "And" are.
            return SplitCondition(expanded, "Or").Any(alternative => SplitCondition(alternative, "And").All(ConditionPart));
        }

        /// <summary>
        /// Keeps the configurations a condition names, whether it holds or not: what stands
        /// where "$(Configuration)" stands on the other side of a comparison, also as one part
        /// of several ('$(Configuration)|$(Platform)' == 'Profile|AnyCPU').
        /// </summary>
        private void NoteConfigurations(string condition)
        {
            const string reference = "$(" + ConfigurationProperty + ")";
            if (condition.IndexOf(reference, StringComparison.OrdinalIgnoreCase) < 0) return;
            foreach (Match comparison in Regex.Matches(condition, @"'([^']*)'\s*(?:==|!=)\s*'([^']*)'"))
            {
                foreach ((string side, string other) in new[] { (comparison.Groups[1].Value, comparison.Groups[2].Value), (comparison.Groups[2].Value, comparison.Groups[1].Value) })
                {
                    string[] parts = side.Split('|');
                    string[] values = other.Split('|');
                    if (parts.Length != values.Length) continue;
                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (!string.Equals(parts[i].Trim(), reference, StringComparison.OrdinalIgnoreCase)) continue;
                        string name = Expand(values[i]).Trim();
                        if (name.Length > 0 && !ComparedConfigurations.Contains(name, StringComparer.OrdinalIgnoreCase)) ComparedConfigurations.Add(name);
                    }
                }
            }
        }

        /// <summary>The parts of a condition between a word ("And", "Or") that stands outside the quoted texts.</summary>
        private static List<string> SplitCondition(string condition, string word)
        {
            var parts = new List<string>();
            bool quoted = false;
            int start = 0;
            for (int i = 0; i < condition.Length; i++)
            {
                if (condition[i] == '\'') quoted = !quoted;
                if (quoted || i == 0 || !char.IsWhiteSpace(condition[i - 1])) continue;
                int end = i + word.Length;
                if (end >= condition.Length || !char.IsWhiteSpace(condition[end])) continue;
                if (string.Compare(condition, i, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) != 0) continue;
                parts.Add(condition.Substring(start, i - start).Trim());
                start = end;
                i = end;
            }
            parts.Add(condition.Substring(start).Trim());
            return parts;
        }

        private bool ConditionPart(string expanded)
        {
            Match exists = Regex.Match(expanded, @"^(!)?\s*Exists\(\s*'([^']*)'\s*\)$", RegexOptions.IgnoreCase);
            if (exists.Success)
            {
                string path = Path.Combine(Path.GetDirectoryName(_currentFile)!, ItemPath(exists.Groups[2].Value));
                bool found = File.Exists(path) || Directory.Exists(path);
                return exists.Groups[1].Success ? !found : found;
            }

            Match comparison = Regex.Match(expanded, @"^'([^']*)'\s*(==|!=)\s*'([^']*)'$");
            if (comparison.Success)
            {
                bool equal = string.Equals(comparison.Groups[1].Value, comparison.Groups[3].Value, StringComparison.OrdinalIgnoreCase);
                return comparison.Groups[2].Value == "==" ? equal : !equal;
            }

            // Conditions outside the supported subset are treated as false, so nothing is included by accident.
            return false;
        }
    }
}
