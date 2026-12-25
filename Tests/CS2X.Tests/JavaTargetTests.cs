using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the Java target (AGENTS.md, "Java target") other than running the test
/// applications, which JavaAppTests does: the target and its platform, the command line
/// ("cs2x --target java"), what the target refuses, the files of a program, the methods of GC,
/// and the shape of the generated Java (no generics of Java, one file for each type, and what
/// a program with and without threads has).
/// </summary>
public sealed class JavaTargetTests
{
    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(JavaTestEnvironment.ArtifactsDirectory, "cli", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    /// <summary>The generated files of a program, without the hand-written runtime (cs2x/runtime other than Hooks.java): path from "src" and text.</summary>
    private static IEnumerable<(string Name, string Text)> Generated(JavaCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        foreach (string file in compiled.Emit!.SourceFiles)
        {
            string name = Path.GetRelativePath(compiled.Emit.SourceDirectory, file).Replace('\\', '/');
            if (name.StartsWith("cs2x/runtime/", StringComparison.Ordinal) && name != "cs2x/runtime/Hooks.java") continue;
            yield return (name, TestEnvironment.NormalizeNewlines(File.ReadAllText(file)));
        }
    }

    private static string AllGenerated(string program, BuildOptions options)
    {
        return string.Join("\n", Generated(JavaTestEnvironment.Transpile(program, options)).Select(file => file.Text));
    }

    // ---- The target and its platform ----------------------------------------------------------------

    [Fact]
    public void The_Java_target_is_for_the_Java_platform_and_no_other_target_is()
    {
        Assert.Equal(new[] { "c", "js", "java", "python", "brightscript", "hlsl" }, CS2X.CLI.Program.Targets.Select(target => target.Name));
        Assert.Same(JavaCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "java"));
        Assert.Same(JavaCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "JAVA"));
        Assert.Equal("Java platforms (a Java SE release such as java-25)", JavaCompiler.Target.SupportedPlatforms);

        JavaPlatform platform = Assert.IsType<JavaPlatform>(TestEnvironment.FindPlatform("java-25"));
        Assert.Equal(new[] { platform }, PlatformCatalog.All.OfType<JavaPlatform>());
        Assert.Equal("Java platform", platform.KindName);
        Assert.Same(platform, TestEnvironment.FindPlatform("JAVA-25"));

        foreach (Platform each in PlatformCatalog.All)
        {
            Assert.Equal(each is JavaPlatform, JavaCompiler.Target.Supports(each));
            Assert.Equal(each is JavaScriptPlatform, JSCompiler.Target.Supports(each));
            Assert.Equal(each is not (JavaPlatform or JavaScriptPlatform or PythonPlatform or RokuPlatform or HlslPlatform), CCompiler.Target.Supports(each));
        }

        // A Java program runs in a Java virtual machine, so a program that names no platform is not for this machine.
        Assert.Same(platform, JavaCompiler.Target.DefaultPlatform);

        // BoehmGC is for C programs on a PC: the Java platform is not on its list.
        Assert.False(PlatformCatalog.AllowsBoehm(platform));
    }

    [Fact]
    public void A_project_gets_the_core_library_of_its_target()
    {
        // The test applications pick it by the property CS2XTarget, with conditions that use "And" (Tests/Apps/Directory.Build.props).
        (string? Target, string CoreLib)[] expected = { (null, "CS2X.CoreLib.C"), ("c", "CS2X.CoreLib.C"), ("js", "CS2X.CoreLib.JS"), ("java", "CS2X.CoreLib.Java"), ("python", "CS2X.CoreLib.Python"), ("brightscript", "CS2X.CoreLib.BrightScript") };
        foreach ((string? target, string coreLib) in expected)
        {
            var properties = new Dictionary<string, string>();
            if (target != null) properties[ProjectLoader.TargetProperty] = target;
            ProjectInfo project = ProjectLoader.Load(ProjectLoader.ResolveProjectFile(Project), properties);
            Assert.Equal(new[] { coreLib }, project.References.Select(reference => reference.Name));
        }
    }

    [Theory]
    [InlineData("'a' == 'a' And 'b' == 'b'", true)]
    [InlineData("'a' == 'a' And 'b' == 'c'", false)]
    [InlineData("'a' != 'a' Or 'b' == 'b'", true)]
    [InlineData("'a' != 'a' or 'b' != 'b'", false)]
    [InlineData("'a' != 'a' And 'b' == 'b' Or 'c' == 'c'", true)]
    [InlineData("'a' == 'a' Or 'b' == 'b' And 'c' != 'c'", true)]
    [InlineData("'x And y' == 'x And y'", true)]
    [InlineData("'x Or y' == 'z'", false)]
    [InlineData("'$(CS2XTarget)' != 'js' AND '$(CS2XTarget)' != 'java'", false)]
    [InlineData("'$(CS2XTarget)' == 'js' Or '$(CS2XTarget)' == 'java'", true)]
    [InlineData("'a' == 'a' And something else", false)]
    public void A_condition_of_a_project_file_may_join_comparisons_with_And_and_Or(string condition, bool holds)
    {
        string directory = FreshDirectory("condition-" + Math.Abs(StringComparer.Ordinal.GetHashCode(condition)).ToString("x"));
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "Conditions.csproj");
        File.WriteAllText(file,
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n" +
            "  <PropertyGroup Condition=\"" + condition + "\">\n" +
            "    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>\n" +
            "  </PropertyGroup>\n" +
            "</Project>\n");
        ProjectInfo project = ProjectLoader.Load(file, new Dictionary<string, string> { [ProjectLoader.TargetProperty] = "java" });
        Assert.Equal(holds, project.AllowUnsafe);
    }

    // ---- The command line -----------------------------------------------------------------------------

    [Fact]
    public void The_command_line_writes_one_Java_file_for_each_type_builds_one_jar_and_runs_it()
    {
        string directory = FreshDirectory("hello");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project, "--target", "java", "-o", directory);
        Assert.Equal(0, written.ExitCode);
        string source = Path.Combine(directory, "src");
        string list = Path.Combine(directory, "HelloWorld.sources.txt");
        string[] files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
        Assert.Equal($"cs2x: wrote {files.Length - 1} Java files to {source}\ncs2x: they are listed in {list}\n", written.Output);

        // Without a compiler only source is written: the list, and .java files below "src" in the folders of their packages.
        Assert.Contains(list, files);
        Assert.All(files.Where(file => file != list), file => Assert.True(file.StartsWith(source + Path.DirectorySeparatorChar, StringComparison.Ordinal) && file.EndsWith(".java", StringComparison.Ordinal), file));
        Assert.Contains(Path.Combine(source, "program", "Program.java"), files);
        Assert.Contains(Path.Combine(source, "system", "Object.java"), files);
        Assert.Contains(Path.Combine(source, "cs2x", "Start.java"), files);
        Assert.Contains(Path.Combine(source, "cs2x", "runtime", "Console.java"), files);

        // Without --platform the program is for Java SE 25, not for this machine; the name of the platform gives the same files.
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(source, "cs2x", "Start.java")));
        Assert.Contains("\n * Platform: java-25 (Java SE 25 and later, on a PC (Windows, Linux, macOS)).\n", text);
        string named = FreshDirectory("hello-java-25");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "--target", "JAVA", "--platform", "java-25", "-o", named, "--quiet", "--multi-file").ExitCode);
        Assert.Equal(text, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(named, "src", "cs2x", "Start.java"))));

        JavaTestEnvironment.SkipWithoutJdk();
        string jar = Path.Combine(directory, "HelloWorld.jar");
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project, "--target", "java", "-o", directory, "--compiler", "javac");
        Assert.Equal(0, built.ExitCode);
        Assert.EndsWith($"cs2x: built {jar} with javac\n", built.Output);
        Assert.True(File.Exists(jar), "The .jar was not built.");
        Assert.Single(Directory.GetFiles(directory, "*.jar", SearchOption.AllDirectories));

        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(Project, "--target", "java", "-o", directory, "--run", "--quiet");
        Assert.Equal(0, run.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void The_command_line_passes_on_the_exit_code_of_the_program()
    {
        JavaTestEnvironment.SkipWithoutJdk();

        // Apps/Using ends with an exception nothing catches: exit code 1, and the message on standard error.
        TestEnvironment.CommandLineResult failed = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/Using"), "--target", "java", "-o", FreshDirectory("using"), "--run", "--quiet");
        Assert.Equal(1, failed.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Using", BuildOptions.Default), failed.Output);
        Assert.Contains("Unhandled exception. System.InvalidOperationException: unhandled", failed.Error);
    }

    [Theory]
    [InlineData("java", "win-11 x64", "cs2x: Target 'java' does not support platform 'win-11 x64', which is a native platform. It supports Java platforms (a Java SE release such as java-25) only.")]
    [InlineData("java", "wasm-2.0", "cs2x: Target 'java' does not support platform 'wasm-2.0', which is a hosted platform.")]
    [InlineData("java", "es-2015", "cs2x: Target 'java' does not support platform 'es-2015', which is a general JavaScript platform.")]
    [InlineData("js", "java-25", "cs2x: Target 'js' does not support platform 'java-25', which is a Java platform.")]
    [InlineData("c", "java-25", "cs2x: Target 'c' does not support platform 'java-25', which is a Java platform. It supports native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client) only.")]
    [InlineData(null, "java-25", "cs2x: Target 'c' does not support platform 'java-25', which is a Java platform.")]
    public void A_platform_of_another_target_is_refused(string? target, string platform, string message)
    {
        // The platform does not choose the target: each is given on its own, and the two must fit.
        string directory = FreshDirectory("pair-" + (target ?? "none") + "-" + platform);
        var arguments = new List<string> { Project, "-o", directory, "--platform", platform };
        if (target != null) arguments.AddRange(new[] { "--target", target });

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("--single-file", null, "a Java program is one .java file for each type, which is what --multi-file means")]
    [InlineData("--gc", "portable", "the garbage collector of a Java program is the one of the Java virtual machine that runs it")]
    [InlineData("--gc", "boehm", "the garbage collector of a Java program is the one of the Java virtual machine that runs it")]
    [InlineData("--bdwgc", "somewhere", "the garbage collector of a Java program is the one of the Java virtual machine that runs it")]
    [InlineData("--gc-min-allocation", "4096", "the garbage collector of a Java program is the one of the Java virtual machine that runs it")]
    [InlineData("--collections", "memory", "the collections of a Java program have one layout, the one of the target")]
    [InlineData("--collections", "speed", "the collections of a Java program have one layout, the one of the target")]
    [InlineData("--optimization-level", "3", "the Java virtual machine that runs a Java program optimizes it")]
    [InlineData("--optimization-level", "2", "the Java virtual machine that runs a Java program optimizes it")]
    [InlineData("--no-simd", null, "a Java program computes the vector types in Java: it has no SIMD to turn off")]
    [InlineData("--simd-level", "x86-64-v3", "a Java program is not built for a processor: the Java virtual machine that runs it decides which instructions compute it")]
    [InlineData("--simd-level", "none", "a Java program is not built for a processor: the Java virtual machine that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector=avx2", "a Java program is not built for a processor: the Java virtual machine that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector256=software", "a Java program is not built for a processor: the Java virtual machine that runs it decides which instructions compute it")]
    [InlineData("--simd-extension", "aes", "a Java program is not built for a processor: the Java virtual machine that runs it decides which instructions compute it")]

    [InlineData("--thread-emulation", null, "a Java program does not emulate threads")]
    [InlineData("--thread-emulation=stackful", null, "a Java program does not emulate threads")]
    [InlineData("--thread-emulation=nested", null, "a Java program does not emulate threads")]
    public void An_option_of_the_C_target_is_refused_for_Java(string option, string? value, string reason)
    {
        foreach (bool targetFirst in new[] { true, false })
        {
            string directory = FreshDirectory("option-" + option.TrimStart('-').Replace('=', '-') + (value == null ? "" : "-" + value) + (targetFirst ? "" : "-after"));
            var arguments = new List<string> { Project, "-o", directory };
            if (targetFirst) arguments.AddRange(new[] { "--target", "java" });
            arguments.Add(option);
            if (value != null) arguments.Add(value);
            if (!targetFirst) arguments.AddRange(new[] { "--target", "java" });

            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '{option}' is not for target 'java': {reason}.\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    [InlineData("all")]
    public void A_compiler_of_C_is_refused_for_Java(string name)
    {
        string directory = FreshDirectory("compiler-" + name);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--target", "java", "--compiler", name);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: compiler '{name}' is not for target 'java': a Java program is compiled by the Java compiler of a JDK. It is --compiler javac, or auto.\n", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void The_options_every_target_has_are_taken_for_Java()
    {
        string directory = FreshDirectory("common-options");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/Arrays"), "--target", "java", "--output", directory, "--checks", "--stack-nulling", "--debug", "-q", "--multi-file");
        Assert.Equal(0, written.ExitCode);
        Assert.Equal("", written.Output);

        string hooks = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "src", "cs2x", "runtime", "Hooks.java")));
        Assert.Contains("public static final boolean DEBUG = true;", hooks);
        foreach (string error in new[] { "NullPointerException", "IndexOutOfBoundsException", "NegativeArraySizeException", "ClassCastException", "ArithmeticException" })
        {
            Assert.Contains("if (error instanceof java.lang." + error + ") ", hooks);
        }

        // A default build translates nothing.
        string plain = FreshDirectory("no-options");
        Assert.Equal(0, TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Apps/Arrays"), "--target", "java", "-o", plain, "-q").ExitCode);
        hooks = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "src", "cs2x", "runtime", "Hooks.java")));
        Assert.Contains("public static final boolean DEBUG = false;", hooks);
        Assert.DoesNotContain("instanceof java.lang.", hooks);
    }

    [Fact]
    public void The_command_line_lists_the_Java_target_its_platform_and_the_JDK()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.Contains("\njava          Java source: one .java file for each type, built into one .jar that a Java virtual machine runs; for Java platforms (a Java SE release such as java-25)\n", targets.Output);
        Assert.Contains("\nWithout --target: c.\n", targets.Output);

        TestEnvironment.CommandLineResult platforms = TestEnvironment.CommandLine("platforms");
        Assert.Equal(0, platforms.ExitCode);
        Assert.Contains("\n" + TestEnvironment.PlatformLine("java-25", "Java SE 25 and later, on a PC (Windows, Linux, macOS); for the target java") + "\n", platforms.Output);
        Assert.Contains("\nWithout --platform, for the target java: java-25.\n", platforms.Output);

        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Contains("java (Java source: one .java file for each C# type", help.Output);
        Assert.Contains("java-25", help.Output);
        Assert.Contains("javac", help.Output);
        Assert.Contains(JavaToolchain.JdkVariable, help.Output);

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        Assert.Contains("\njavac: ", toolchains.Output);
        JavaToolchain? jdk = JavaToolchain.Find();
        if (jdk != null) Assert.Contains($"\njavac: {jdk.Compiler} (Java ", toolchains.Output);
        else Assert.Contains("\njavac: not found. ", toolchains.Output);
    }

    // ---- What the target refuses ----------------------------------------------------------------------

    private static void AssertRefused(string program, string id, string message)
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(program, BuildOptions.Default);
        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);
        Assert.Contains(compiled.Diagnostics, diagnostic => diagnostic.IsError);
        foreach (CS2X.Core.CompilerDiagnostic diagnostic in compiled.Diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            Assert.Equal(id, diagnostic.Id);
            Assert.Contains(message, diagnostic.ToString());
        }

        // Through the command line: errors in the program, and nothing is written.
        string directory = FreshDirectory("refused-" + Path.GetFileName(program));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(program), "--target", "java", "-o", directory);
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("error " + id + ": ", refused.Error);
        Assert.EndsWith(" error(s). No Java code was generated.\n", refused.Error);
        Assert.False(Directory.Exists(directory) && Directory.EnumerateFiles(directory, "*.java", SearchOption.AllDirectories).Any(), "A refused program must not be written.");
    }

    [Fact]
    public void Unsafe_code_is_refused_for_good()
    {
        // The C target says "not supported ... yet"; a Java program has no memory to point into.
        AssertRefused("Java/Unsafe", "CS2X1011", "Unsafe code (pointers, stackalloc, fixed, sizeof of a type that is not a primitive) is not supported by the CS2X Java target");
        JavaCompileResult compiled = JavaTestEnvironment.Transpile("Java/Unsafe", BuildOptions.Default);
        Assert.DoesNotContain(compiled.Diagnostics, diagnostic => diagnostic.ToString().Contains(" yet", StringComparison.Ordinal));
    }

    [Fact]
    public void An_extern_member_of_a_project_is_what_its_attribute_names()
    {
        // The qualified name of a static method is called with the arguments, and Java text is written as it is, with
        // the arguments in it: nothing checks that Java has what is named. javac does.
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile("Java/NativeCode", BuildOptions.Default), "program/Program.java");
        Assert.Contains("java.lang.System.nanoTime() > 0", source);
        Assert.Contains("java.lang.Math.max(2.5d, 7.5d)", source);
        Assert.Contains("\"abc\".toUpperCase()", source);
        Assert.Contains("java.lang.Integer.parseInt(\"42\")", source);

        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns("Java/NativeCode", BuildOptions.Default);
    }

    [Fact]
    public void An_extern_member_without_the_attribute_is_refused()
    {
        AssertRefused("Java/NativeCodeUnnamed", "CS2X1040",
            "'Program.Now()' is extern and has no [CS2X.Native(\"...\")] attribute, so the CS2X Java target has nothing to write for it: name what it is in Java with the attribute, or give it a body");
    }

    [Fact]
    public void An_extern_property_and_constructor_of_a_project_are_what_their_attributes_name()
    {
        // A property that is read is its text, one that is written the text of its set accessor with the value in
        // it, and a type with [CS2X.Native] is that type of Java: "new" of it is the text of its extern constructor.
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile("Java/NativeMembers", BuildOptions.Default), "program/Program.java");
        Assert.Contains("WriteLine__Int32(java.lang.Integer.MAX_VALUE);", source);
        Assert.Contains("java.lang.System.setProperty(\"cs2x.test.name\", \"abc\");", source);
        Assert.Contains("java.lang.StringBuilder builder = new java.lang.StringBuilder();", source);
        Assert.Contains("builder.length()", source);

        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns("Java/NativeMembers", BuildOptions.Default);
    }

    [Fact]
    public void An_extern_constructor_of_a_type_CS2X_writes_is_refused()
    {
        // What an extern constructor makes is a value of Java, and only [CS2X.Native] on the type says what that is.
        AssertRefused("Java/NativeConstructor", "CS2X1041",
            "'Table.Table()' is an extern constructor of 'Table', a type that CS2X writes itself, so there is nothing of Java it can make: give the type a [CS2X.Native(\"...\")] attribute that names what it is in Java, or give the constructor a body");
    }

    // ---- The files of a program ---------------------------------------------------------------------------

    [Theory]
    [InlineData("Apps/HelloWorld")]
    [InlineData("Apps/Generics")]
    [InlineData("Apps/Structs")]
    [InlineData("Apps/Delegates")]
    [InlineData("Apps/Tuples")]
    [InlineData("Threads/ThreadLocks")]
    public void Every_type_is_a_class_in_a_file_of_its_own_and_nothing_uses_the_generics_of_Java(string program)
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(program, BuildOptions.Default);
        JavaTestEnvironment.AssertFiles(compiled.Emit!);

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach ((string name, string text) in Generated(compiled))
        {
            // No two files differ by case alone: a program must unpack on every file system.
            Assert.True(names.Add(name), "Two files named " + name);

            // The file is the class: package from the folders, class from the name, and one top-level type.
            string package = Path.GetDirectoryName(name)!.Replace('\\', '.').Replace('/', '.');
            string type = Path.GetFileNameWithoutExtension(name);
            Assert.Contains("\npackage " + package + ";\n", text);
            Assert.Equal(package, package.ToLowerInvariant());
            MatchCollection declared = Regex.Matches(text, "^public (?:final |abstract )*(?:class|interface) ([A-Za-z0-9_$]+)", RegexOptions.Multiline);
            Assert.True(declared.Count == 1 && declared[0].Groups[1].Value == type, name + " declares: " + string.Join(", ", declared.Select(match => match.Groups[1].Value)));

            // A type argument of Java is written right after a name ("List<String>"); the operators "<" and "<<" have a space before them.
            string code = Regex.Replace(Regex.Replace(text, "\"(?:[^\"\\\\\\n]|\\\\.)*\"", "\"\""), "/\\*.*?\\*/|//[^\\n]*", "", RegexOptions.Singleline);
            Match generic = Regex.Match(code, "[A-Za-z0-9_$\\]]<[A-Za-z?]");
            Assert.False(generic.Success, name + " uses a generic type of Java: " + (generic.Success ? code.Substring(Math.Max(0, generic.Index - 40), Math.Min(80, code.Length - Math.Max(0, generic.Index - 40))) : ""));
        }

        // Each combination of type arguments of C# is a class of its own.
        if (program == "Apps/Generics")
        {
            Assert.True(names.Count(name => Regex.IsMatch(name, "^program/Box_")) >= 2 || names.Count(name => name.StartsWith("program/", StringComparison.Ordinal)) > 6,
                "Generic types of the program:\n" + string.Join("\n", names.Where(name => name.StartsWith("program/", StringComparison.Ordinal))));
        }
    }

    [Fact]
    public void A_namespace_is_a_package_in_lower_case()
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default);
        string[] names = Generated(compiled).Select(file => file.Name).ToArray();

        // System.Object and System.String; a type without a namespace is in the package "program".
        Assert.Contains("system/Object.java", names);
        Assert.Contains("system/String.java", names);
        Assert.Contains("program/Program.java", names);

        // "cs2x" is the package of what CS2X adds, so the namespace CS2X of the core library has another name.
        Assert.Contains("cs2x/Start.java", names);
        Assert.Contains("cs2x/runtime/Hooks.java", names);
        Assert.Contains("cs2x_/RuntimeHooks.java", names);
    }

    [Fact]
    public void An_emit_into_a_folder_removes_the_files_the_one_before_wrote_and_this_one_does_not()
    {
        string directory = FreshDirectory("stale");
        JavaCompileResult first = JavaCompiler.Compile(Project, directory, JavaTestEnvironment.Options(BuildOptions.Default));
        Assert.True(first.Success);

        // A class the program had before, and something that is not CS2X's.
        string stale = Path.Combine(first.Emit!.SourceDirectory, "old", "inner", "Gone.java");
        Directory.CreateDirectory(Path.GetDirectoryName(stale)!);
        File.WriteAllText(stale, "package old.inner;\npublic final class Gone { }\n");
        File.AppendAllText(first.Emit.SourceList, "\"src/old/inner/Gone.java\"\n");
        string own = Path.Combine(first.Emit.SourceDirectory, "notes.txt");
        File.WriteAllText(own, "kept");
        string unlisted = Path.Combine(first.Emit.SourceDirectory, "program", "Mine.java");
        File.WriteAllText(unlisted, "package program;\nfinal class Mine { }\n");

        JavaCompileResult second = JavaCompiler.Compile(Project, directory, JavaTestEnvironment.Options(BuildOptions.Default));
        Assert.True(second.Success);
        Assert.False(File.Exists(stale), "The file of a class that no longer exists was left.");
        Assert.False(Directory.Exists(Path.Combine(first.Emit.SourceDirectory, "old")), "The folder of a package that has no class was left.");
        Assert.True(File.Exists(own) && File.Exists(unlisted), "A file CS2X did not write was removed.");
        Assert.Equal(first.Emit.SourceFiles, second.Emit!.SourceFiles);
        Assert.DoesNotContain("Gone.java", File.ReadAllText(second.Emit.SourceList));
    }

    [Fact]
    public void A_tuple_literal_makes_its_object_where_it_is_written()
    {
        // Not at the start of the method, where every literal of the method would make one whether it is reached or not.
        // (A tuple that is read more than once, as in a deconstruction, still has one object for the whole method.)
        string all = AllGenerated("Apps/Tuples", BuildOptions.Default);
        Assert.Matches("\\(temp[0-9]+ = new system\\.ValueTuple_[A-Za-z0-9_]+\\(\\)\\)\\.Item1 = ", all);
    }

    // ---- The collector --------------------------------------------------------------------------------------
    [Fact]
    public void The_methods_of_GC_ask_the_Java_virtual_machine()
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns("Java/GarbageCollector", BuildOptions.Default);
        ProcessResult run = JavaTestEnvironment.Run(JavaTestEnvironment.Build(JavaTestEnvironment.Transpile("Java/GarbageCollector", BuildOptions.Default)));
        Assert.Equal("", run.StandardError);
    }

    // ---- Checks ---------------------------------------------------------------------------------------------

    [Fact]
    public void A_default_build_has_no_check_and_a_checked_build_turns_the_errors_of_Java_into_exceptions()
    {
        string plain = AllGenerated("Apps/Exceptions", BuildOptions.Default);
        Assert.DoesNotContain("Hooks.translate(", plain);
        Assert.DoesNotContain("Hooks.nullReference()", plain);
        Assert.DoesNotContain("Checks.divide(", plain);
        Assert.DoesNotContain("$store(", plain);

        // What Java checks by itself is not checked twice: its error becomes the exception of C# where a try statement could catch it, and in "main".
        string all = AllGenerated("Apps/Exceptions", BuildOptions.Checks);
        Assert.Contains("catch (java.lang.RuntimeException $e", all);
        Assert.Contains("throw cs2x.runtime.Hooks.translate($e", all);
        Assert.Contains("throw cs2x.runtime.Hooks.translate(error);", all);

        // Only what an option asks for is translated.
        string hooks = Generated(JavaTestEnvironment.Transpile("Apps/Exceptions", BuildOptions.BoundsChecksOnly)).Single(file => file.Name == "cs2x/runtime/Hooks.java").Text;
        Assert.Contains("instanceof java.lang.IndexOutOfBoundsException", hooks);
        Assert.DoesNotContain("instanceof java.lang.NullPointerException", hooks);
        Assert.DoesNotContain("instanceof java.lang.ClassCastException", hooks);
        Assert.DoesNotContain("instanceof java.lang.ArithmeticException", hooks);

        // The one thing Java does not check in a division: the smallest integer divided by -1.
        Assert.Contains("cs2x.runtime.Checks.divide(", AllGenerated("Apps/Arithmetic", BuildOptions.ArithmeticChecksOnly));
        Assert.DoesNotContain("cs2x.runtime.Checks.divide(", AllGenerated("Apps/Arithmetic", BuildOptions.NullChecksOnly));
    }

    [Fact]
    public void Without_the_checks_an_error_of_Java_is_not_an_exception_of_the_program()
    {
        JavaTestEnvironment.SkipWithoutJdk();

        // No catch of the program sees it, the finally blocks run, and the Java virtual machine ends the program.
        ProcessResult plain = JavaTestEnvironment.Run(JavaTestEnvironment.Build(JavaTestEnvironment.Transpile("Java/JavaErrors", BuildOptions.Default)));
        Assert.Equal("0\nfinally\n", TestEnvironment.NormalizeNewlines(plain.StandardOutput));
        Assert.Contains("java.lang.NullPointerException", plain.StandardError);
        Assert.Equal(1, plain.ExitCode);

        // With the check it is the exception of C#, at the same point.
        ProcessResult check = JavaTestEnvironment.Run(JavaTestEnvironment.Build(JavaTestEnvironment.Transpile("Java/JavaErrors", BuildOptions.NullChecksOnly)));
        Assert.Equal("0\nfinally\ncaught a NullReferenceException\n", TestEnvironment.NormalizeNewlines(check.StandardOutput));
        Assert.Equal("", check.StandardError);
        Assert.Equal(4, check.ExitCode);
    }

    [Fact]
    public void A_debug_build_prints_the_same_and_is_compiled_with_debug_information()
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile("Apps/Exceptions", BuildOptions.Checks, debug: true);
        Assert.True(compiled.Emit!.Debug);
        Assert.Contains("public static final boolean DEBUG = true;", Generated(compiled).Single(file => file.Name == "cs2x/runtime/Hooks.java").Text);

        JavaTestEnvironment.SkipWithoutJdk();
        JavaBuildResult built = JavaTestEnvironment.Build(compiled);
        Assert.Contains(" -g ", built.CommandLine);
        ProcessResult run = JavaTestEnvironment.Run(built);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Exceptions", BuildOptions.Checks), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(TestEnvironment.ExpectedExitCode("Apps/Exceptions"), run.ExitCode);

        // An optimized build is compiled without it.
        Assert.DoesNotContain(" -g ", JavaTestEnvironment.Build(JavaTestEnvironment.Transpile("Apps/Exceptions", BuildOptions.Checks)).CommandLine);
    }

    // ---- Threads --------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("Apps/HelloWorld", false)]
    [InlineData("Apps/Classes", false)]
    [InlineData("Java/Locks", false)]
    [InlineData("Threads/ThreadNone", true)]
    public void A_program_that_cannot_start_a_thread_pays_nothing_for_threads(string program, bool usesTheRuntime)
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(program, BuildOptions.Default);
        string all = string.Join("\n", Generated(compiled).Select(file => file.Text));

        // "lock" is its body, a [ThreadStatic] field is a static field, and Interlocked and Volatile are their C# code.
        Assert.DoesNotContain("synchronized", all);
        Assert.DoesNotContain("VarHandle", all);
        Assert.DoesNotContain("ThreadLocal", all);
        Assert.DoesNotContain("$PerThread", all);

        Assert.DoesNotContain("cs2x.runtime.Threads.begin", all);
        Assert.DoesNotContain("cs2x.runtime.Threads.exit", all);
        Assert.DoesNotContain(Generated(compiled), file => file.Name == "cs2x/Handles.java");

        // The classes of the runtime that System.Threading is made of are only in a program that uses something native of it.
        string[] runtime = compiled.Emit!.SourceFiles.Select(Path.GetFileName).ToArray()!;
        foreach (string file in new[] { "Threads.java", "Monitors.java", "Locks.java", "Atomic.java" })
        {
            Assert.Equal(usesTheRuntime, runtime.Contains(file));
        }
    }

    [Fact]
    public void A_program_with_threads_has_the_locks_the_thread_statics_and_the_atomic_operations_of_Java()
    {
        // "lock (x)" is the monitor of Java in a program that leaves entering and leaving to "lock".
        string signals = AllGenerated("Threads/ThreadSwitching", BuildOptions.Default);
        Assert.Contains("synchronized (", signals);
        Assert.Contains("public static final boolean MONITOR_TABLE = false;", signals);
        Assert.DoesNotContain("cs2x.runtime.Monitors.enter(", signals);
        Assert.Contains("cs2x.runtime.Threads.begin();", signals);
        Assert.Contains("cs2x.runtime.Threads.exit(code);", signals);

        // A program that calls Monitor.Enter and Exit itself has the locks of the runtime, for "lock (x)" as well.
        JavaCompileResult places = JavaTestEnvironment.Transpile("Java/ThreadPlaces", BuildOptions.Default);
        string all = string.Join("\n", Generated(places).Select(file => file.Text));
        Assert.Contains("public static final boolean MONITOR_TABLE = true;", all);
        Assert.Contains("cs2x.runtime.Monitors.enter(", all);
        Assert.Contains("cs2x.runtime.Monitors.exit(", all);
        Assert.DoesNotMatch("synchronized \\((?!\\$lock\\))", all);

        // A [ThreadStatic] field is a field of an object each thread has its own of; its initial value is that of the main thread.
        string program = Generated(places).Single(file => file.Name == "program/Program.java").Text;
        Assert.Contains("public static final class $PerThread", program);
        Assert.Contains("public int t_count;", program);
        Assert.Contains("if (cs2x.runtime.Threads.isMain())", program);
        Assert.Contains("this.t_initial = 7;", program);
        Assert.Contains(".$thread().t_count", program);
        Assert.DoesNotContain("public static int t_count", program);

        // Interlocked and Volatile work on the variable itself, through a VarHandle: a static field, a field, an element, a local in its holder.
        string handles = Generated(places).Single(file => file.Name == "cs2x/Handles.java").Text;
        Assert.Matches("VarHandle h\\d+_s_count = cs2x\\.runtime\\.Atomic\\.staticField\\(program\\.Program\\.class, \"s_count\", int\\.class\\);", handles);
        Assert.Matches("VarHandle h\\d+_Count = cs2x\\.runtime\\.Atomic\\.field\\(program\\.Box\\.class, \"Count\", int\\.class\\);", handles);
        Assert.Matches("VarHandle h\\d+_Wide = cs2x\\.runtime\\.Atomic\\.field\\(program\\.Pair\\.class, \"Wide\", long\\.class\\);", handles);
        Assert.Matches("cs2x\\.Handles\\.h\\d+_s_count\\.getAndAdd\\(1\\)", program);
        Assert.Contains("cs2x.runtime.Atomic.INTS.getAndAdd(", program);
        Assert.Contains("cs2x.runtime.Atomic.OBJECTS.compareAndExchange(", program);
        Assert.Contains("cs2x.runtime.Atomic.REF_INT.getAndSet(", program);
        Assert.Contains("java.lang.invoke.VarHandle.fullFence()", program);
        Assert.DoesNotContain("system.threading.Interlocked.", program);
        Assert.DoesNotContain("system.threading.Volatile.", program);

    }

    [Theory]
    [InlineData("Apps/Classes", @"            program\.Registry\.\$cctor\(\);\n            program\.Lazy\.\$cctor\(\);\n")]
    [InlineData("Threads/ThreadStaticConstructor", @"            program\.Busy\.\$cctor\(\);\n            program\.Second\.\$cctor\(\);\n            program\.First\.\$cctor\(\);\n            program\.Shared\.\$cctor\(\);\n            program\.Program\.\$cctor\(\);\n")]
    public void Static_constructors_are_called_by_main_before_Main_and_nothing_asks_whether_one_has_run(string program, string calls)
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(program, BuildOptions.Default);
        string start = Generated(compiled).Single(file => file.Name == "cs2x/Start.java").Text;
        Assert.Matches(calls + @"            (code = )?program\.Program\.Main\(", start);

        string all = string.Join("\n", Generated(compiled).Select(file => file.Text));
        foreach (string sign in new[] { "$init", "$ready", "$done", "$lock" })
        {
            Assert.False(all.Contains(sign, StringComparison.Ordinal), $"The program contains '{sign}'.");
        }
    }

    [Fact]
    public void A_64_bit_integer_becomes_a_double_or_a_float_and_comes_back_rounded_as_in_NET()
    {
        // expected.txt is what .NET 10 prints (the same program as Tests/JS/LongRounding).
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns("Java/LongRounding", BuildOptions.Default);
        JavaTestEnvironment.AssertRuns("Java/LongRounding", BuildOptions.Checks);
    }

    [Fact]
    public void Static_constructors_run_before_Main_in_the_order_every_target_has()
    {
        // The one order every target has (SPEC.md, "When a static constructor runs").
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns("Runtime/StaticConstructorOrder", BuildOptions.Default);
    }
}
