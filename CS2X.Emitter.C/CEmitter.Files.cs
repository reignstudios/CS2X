using System.Text;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

// Multi-file output and the bookkeeping of what an emit wrote.
public sealed partial class CEmitter
{
    /// <summary>
    /// Name of the list of files the last emit wrote into an output directory, one file name per
    /// line. The next emit removes the files of that list it no longer produces, so the directory
    /// never holds stale translation units (for example after switching between single-file and
    /// multi-file output, or after a type was removed). Files CS2X did not write are never touched.
    /// </summary>
    public const string ManifestFileName = "cs2x-output.txt";

    private static readonly HashSet<string> DeviceNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    /// <summary>
    /// Multi-file layout, all in one directory:
    ///   Program.h          every type, function and data declaration of the generated program
    ///   Namespace_Type.c   one per top-level C# type: virtual tables, static fields and functions
    ///   Program_main.c     string literals, the Dispose functions of using statements for the
    ///                      native runtime, the hooks it calls, and main
    ///   cs2x_*.h, cs2x_*.c the native runtime of the core library, copied unchanged
    /// One shared header keeps the output simple: C needs complete struct types for by-value fields
    /// and virtual tables, so per-type headers would have to include each other in layout order.
    /// </summary>
    private void WriteMultipleFiles(ProjectInfo project, CEmitResult result, List<string> headers, List<string> sources)
    {
        var encoding = new UTF8Encoding(false);
        var nativeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var baseNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string file in headers.Concat(sources))
        {
            if (!nativeNames.Add(Path.GetFileName(file)))
            {
                throw new CEmitException($"Two native runtime files are named '{Path.GetFileName(file)}'. Multi-file output copies them into one directory, so their names must differ.");
            }
            baseNames.Add(Path.GetFileNameWithoutExtension(file));
        }

        // Base names are unique without their extension: a compiler names the object file after it.
        string UniqueFile(string baseName, string extension)
        {
            if (DeviceNames.Contains(baseName)) baseName += "_";
            string candidate = baseName;
            int counter = 2;
            while (!baseNames.Add(candidate)) candidate = baseName + "_" + counter++;
            return candidate + extension;
        }

        string headerName = UniqueFile(result.ProgramName, ".h");
        string mainName = UniqueFile(result.ProgramName + "_main", ".c");

        var groups = new List<(string Key, List<IRType> Types)>();
        var byKey = new Dictionary<string, List<IRType>>(StringComparer.OrdinalIgnoreCase);
        foreach (IRType type in _types)
        {
            string key = FileKey(type);
            if (!byKey.TryGetValue(key, out List<IRType>? members))
            {
                members = new List<IRType>();
                byKey.Add(key, members);
                groups.Add((key, members));
            }
            members.Add(type);
        }

        // Bodies first, as in single-file output: they discover the string literals.
        var typeFiles = new List<(string Name, string Text)>();
        foreach ((string key, List<IRType> members) in groups)
        {
            var w = new CWriter();
            foreach (IRType type in members) WriteTypeInfo(w, type);

            int mark = w.Length;
            foreach (IRType type in members) WriteDefaultValue(w, type);
            foreach (IRType type in members) WriteStaticFields(w, type);
            if (w.Length > mark) w.Line();

            foreach (IRType type in members) WriteTypeCode(w, type);

            if (w.Length == 0) continue;

            var comment = new List<string> { "Do not edit; change the C# source instead. This file holds the code and data of:" };
            foreach (IRType type in members) comment.Add("  " + type.FullName);

            var text = new StringBuilder();
            text.Append(FileComment(project, comment.ToArray()));
            text.Append("#include \"").Append(headerName).Append("\"\n\n");
            text.Append(w.ToString());
            typeFiles.Add((UniqueFile(key, ".c"), text.ToString()));
        }

        // Emitting the bodies discovered these, like the string literals, so they go to the same file.
        var startup = new CWriter();
        WriteDisposers(startup);
        WriteStaticRoots(startup);
        WriteHooksAndMain(startup);

        var main = new StringBuilder();
        main.Append(FileComment(project,
            "String literals, the functions that dispose the resources of using statements for the",
            "native runtime, the hooks it calls, and main.",
            "Do not edit; change the C# source instead."));
        main.Append("#include \"").Append(headerName).Append("\"\n\n");
        if (_literals.Length > 0)
        {
            main.Append(Banner("String literals"));
            main.Append(_literals.ToString());
            main.Append('\n');
        }
        main.Append(Banner("Startup"));
        main.Append(startup.ToString());

        string guard = "CS2X_PROGRAM_" + result.ProgramName.ToUpperInvariant() + "_H";
        var header = new StringBuilder();
        header.Append(FileComment(project,
            "Declarations shared by all generated .c files. Do not edit; change the C# source instead.",
            "",
            $"To build the program, compile every .c file of this directory with {string.Join(" and ", result.Defines.Concat(result.PlatformSettings.Defines))} defined",
            _options.Library != null ? "and link the objects with the garbage collector into one library." : "and link the objects with the garbage collector into one executable."));
        header.Append("#ifndef ").Append(guard).Append('\n');
        header.Append("#define ").Append(guard).Append("\n\n");
        header.Append(DefineBlock(result));
        foreach (string file in headers) header.Append("#include \"").Append(Path.GetFileName(file)).Append("\"\n");
        header.Append('\n');
        header.Append(Banner("Types"));
        header.Append(GenerateDeclarations());
        header.Append(Banner("Data"));
        header.Append(GenerateExternalData());
        header.Append("#endif /* ").Append(guard).Append(" */\n");

        foreach (string file in headers)
        {
            string destination = Path.Combine(result.OutputDirectory, Path.GetFileName(file));
            CopyNative(file, destination);
            result.HeaderFiles.Add(destination);
        }

        string headerPath = Path.Combine(result.OutputDirectory, headerName);
        File.WriteAllText(headerPath, header.ToString(), encoding);
        result.HeaderFiles.Add(headerPath);

        foreach ((string name, string text) in typeFiles)
        {
            string path = Path.Combine(result.OutputDirectory, name);
            File.WriteAllText(path, text, encoding);
            result.SourceFiles.Add(path);
        }

        string mainPath = Path.Combine(result.OutputDirectory, mainName);
        File.WriteAllText(mainPath, main.ToString(), encoding);
        result.SourceFiles.Add(mainPath);

        foreach (string file in sources)
        {
            string destination = Path.Combine(result.OutputDirectory, Path.GetFileName(file));
            CopyNative(file, destination);
            result.SourceFiles.Add(destination);
        }
    }

    /// <summary>
    /// The file a type's code goes to: the outermost C# type it belongs to, without type arguments.
    /// List&lt;int&gt;, List&lt;string&gt; and List&lt;int&gt;[] share a file, and so do a type and its
    /// nested types and the closure environments of its methods.
    /// </summary>
    private static string FileKey(IRType type)
    {
        while (type.Kind == IRTypeKind.Array && type.ElementType != null) type = type.ElementType;

        string name = type.Name;
        int cut = name.IndexOfAny(new[] { '<', '.', '+', '$', '[' });
        if (cut > 0) name = name.Substring(0, cut);
        return CNames.Sanitize(type.Namespace.Length > 0 ? type.Namespace + "." + name : name);
    }

    private static void UpdateManifest(CEmitResult result)
    {
        string manifest = Path.Combine(result.OutputDirectory, ManifestFileName);
        var written = new List<string>();
        foreach (string file in result.HeaderFiles.Concat(result.SourceFiles)) written.Add(Path.GetFileName(file));

        if (File.Exists(manifest))
        {
            var current = new HashSet<string>(written, StringComparer.OrdinalIgnoreCase);
            foreach (string line in File.ReadAllLines(manifest))
            {
                string name = line.Trim();

                // Only plain file names inside the output directory are honoured.
                if (name.Length == 0 || name != Path.GetFileName(name) || current.Contains(name)) continue;
                string extension = Path.GetExtension(name);
                if (!extension.Equals(".c", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".h", StringComparison.OrdinalIgnoreCase)) continue;

                string stale = Path.Combine(result.OutputDirectory, name);
                if (File.Exists(stale)) File.Delete(stale);
            }
        }

        File.WriteAllLines(manifest, written, new UTF8Encoding(false));
    }
}
