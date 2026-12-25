using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>Tests of what the C emitter writes to disk, without running a C compiler.</summary>
public sealed class OutputTests
{
    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "output", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static CEmitResult Emit(string app, string directory, COutputMode mode)
    {
        CCompileResult compiled = CCompiler.Compile(TestEnvironment.AppDirectory(app), directory, TestEnvironment.WithCollector(new CEmitterOptions { OutputMode = mode }));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled.Emit!;
    }

    private static string[] FileNames(string directory, string pattern)
    {
        return Directory.GetFiles(directory, pattern).Select(path => Path.GetFileName(path)!).OrderBy(name => name, StringComparer.Ordinal).ToArray();
    }

    [Fact]
    public void Multi_file_output_has_one_header_one_file_per_type_and_the_runtime()
    {
        string directory = FreshDirectory("layout");
        CEmitResult emit = Emit("Classes", directory, COutputMode.MultipleFiles);

        string[] headers = FileNames(directory, "*.h");
        string[] sources = FileNames(directory, "*.c");
        // PortableGC is part of the program and has a header of its own; BoehmGC is a library.
        Assert.Equal(
            TestEnvironment.Portable ? new[] { "Classes.h", "cs2x_gc_portable.h", "cs2x_runtime.h" } : new[] { "Classes.h", "cs2x_runtime.h" },
            headers);
        Assert.Contains("Classes_main.c", sources);
        Assert.Contains("Program.c", sources);
        Assert.Contains("System_String.c", sources);
        Assert.Contains("cs2x_runtime.c", sources);
        Assert.Contains(TestEnvironment.CollectorFile(), sources);

        // The result and the manifest name exactly the files that were written.
        Assert.Equal(headers, emit.HeaderFiles.Select(path => Path.GetFileName(path)!).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Equal(sources, emit.SourceFiles.Select(path => Path.GetFileName(path)!).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Equal(
            headers.Concat(sources).OrderBy(name => name, StringComparer.Ordinal),
            File.ReadAllLines(Path.Combine(directory, CEmitter.ManifestFileName)).OrderBy(name => name, StringComparer.Ordinal));

        // Generated functions and data are shared between files, so nothing generated is static,
        // and every generated file gets its declarations from the program header.
        foreach (string source in sources.Where(name => !name.StartsWith("cs2x_", StringComparison.Ordinal)))
        {
            string text = File.ReadAllText(Path.Combine(directory, source));
            Assert.Contains("#include \"Classes.h\"", text);

            // The one exception is in the file of main, on a platform whose main tells PortableGC
            // where the stack begins: what main calls is of that file alone (CEmitter, WriteHooksAndMain).
            if (TestEnvironment.Portable && emit.PlatformSettings.MarksStackInMain && source == "Classes_main.c")
            {
                foreach (string own in new[] { "\nstatic int cs2x_program(int argc, char** argv)\n", "\nstatic int (* volatile cs2x_program_call)(int, char**) = cs2x_program;\n" })
                {
                    Assert.Contains(own, text);
                    text = text.Replace(own, "\n");
                }
            }
            Assert.DoesNotContain("\nstatic ", text);
        }

        // The runtime is copied line for line. Only the parts that are for a feature this program
        // does not use (real threads here) are left out, with the lines that mark them. The part
        // for a feature it does use stays as it is, marked lines and all: PortableGC is one.
        string runtime = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C", "Native", "cs2x_runtime.c");
        string[] original = File.ReadAllText(runtime).Split('\n');
        string[] copied = File.ReadAllText(Path.Combine(directory, "cs2x_runtime.c")).Split('\n');
        string[] marked = copied.Where(line => line.Contains("cs2x-feature", StringComparison.Ordinal)).Select(line => line.Trim()).ToArray();
        Assert.Equal(
            TestEnvironment.Portable
                ? new[] { "#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */", "#else /* cs2x-feature */", "#endif /* cs2x-feature */" }
                : Array.Empty<string>(),
            marked);
        Assert.DoesNotContain(copied, line => line.Contains("cs2x_console_enter", StringComparison.Ordinal));
        Assert.Contains(original, line => line.Contains("cs2x-feature", StringComparison.Ordinal));

        int next = 0;
        foreach (string line in copied)
        {
            while (next < original.Length && original[next] != line) next++;
            Assert.True(next < original.Length, "cs2x_runtime.c has a line the runtime does not have: " + line);
            next++;
        }
    }

    [Fact]
    public void Single_file_output_is_one_translation_unit_with_internal_linkage()
    {
        string directory = FreshDirectory("single");
        CEmitResult emit = Emit("Classes", directory, COutputMode.SingleFile);

        Assert.Equal(new[] { "Classes.c" }, FileNames(directory, "*.c"));
        Assert.Empty(FileNames(directory, "*.h"));
        Assert.Empty(emit.HeaderFiles);

        string text = File.ReadAllText(Path.Combine(directory, "Classes.c"));
        Assert.DoesNotContain("#include \"", text);
        Assert.Contains("\nstatic void Program_Main(void)", text);
    }

    [Fact]
    public void A_later_emit_removes_the_files_it_no_longer_produces_and_nothing_else()
    {
        string directory = FreshDirectory("stale");
        string own = Path.Combine(directory, "handwritten.c");
        string ownHeader = Path.Combine(directory, "handwritten.h");
        File.WriteAllText(own, "/* not generated */\n");
        File.WriteAllText(ownHeader, "/* not generated */\n");

        Emit("Classes", directory, COutputMode.MultipleFiles);
        Assert.True(File.Exists(Path.Combine(directory, "Program.c")));

        // Switching to single-file output must not leave the multi-file translation units behind:
        // compiling "*.c" would define everything twice.
        Emit("Classes", directory, COutputMode.SingleFile);
        Assert.Equal(new[] { "Classes.c", "handwritten.c" }, FileNames(directory, "*.c"));
        Assert.Equal(new[] { "handwritten.h" }, FileNames(directory, "*.h"));

        // And back: the single file goes away.
        Emit("Classes", directory, COutputMode.MultipleFiles);
        Assert.False(File.Exists(Path.Combine(directory, "Classes.c")));
        Assert.True(File.Exists(Path.Combine(directory, "Program.c")));
        Assert.True(File.Exists(own));
        Assert.True(File.Exists(ownHeader));
    }

    [Fact]
    public void A_manifest_cannot_make_the_emitter_delete_files_outside_the_output_directory()
    {
        string directory = FreshDirectory("manifest");
        string outside = Path.Combine(TestEnvironment.ArtifactsDirectory, "output", "outside.c");
        File.WriteAllText(outside, "/* must survive */\n");
        string text = Path.Combine(directory, "notes.txt");
        File.WriteAllText(text, "must survive\n");

        File.WriteAllLines(Path.Combine(directory, CEmitter.ManifestFileName), new[] { "..\\outside.c", "../outside.c", outside, "notes.txt" });
        Emit("HelloWorld", directory, COutputMode.SingleFile);

        Assert.True(File.Exists(outside));
        Assert.True(File.Exists(text));
    }
}
