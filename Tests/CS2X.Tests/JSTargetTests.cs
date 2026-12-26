using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the JavaScript target (AGENTS.md, "JavaScript target") other than running the test
/// applications, which JSAppTests does: the target and its platforms, the command line
/// ("cs2x --compiler js"), what the target refuses, the check a program makes of the engine it
/// is started in, the methods of GC, and the shape of the generated JavaScript.
/// </summary>
public sealed class JSTargetTests
{
    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(JSTestEnvironment.ArtifactsDirectory, "cli", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    // ---- The target and its platforms ---------------------------------------------------------------

    [Fact]
    public void The_JavaScript_target_is_for_JavaScript_platforms_and_the_C_target_for_the_others()
    {
        Assert.Equal("js", CS2X.CLI.Program.Targets[1].Name);
        Assert.Same(JSCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "js"));
        Assert.Same(JSCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "JS"));
        Assert.Equal("JavaScript platforms (a level of the language: es6)", JSCompiler.Target.SupportedPlatforms);

        foreach (Platform platform in PlatformCatalog.All)
        {
            Assert.Equal(platform is JavaScriptPlatform, JSCompiler.Target.Supports(platform));
            Assert.Equal(platform is not (JavaScriptPlatform or RokuPlatform or AnySystemPlatform), CCompiler.Target.Supports(platform));
        }

        // JavaScript does not run on a machine, so a program that names no platform is not for this machine.
        Assert.Same(TestEnvironment.FindPlatform("es6"), JSCompiler.Target.DefaultPlatform);
        Assert.Null(JSCompiler.Target.Architecture);
        Assert.Null(CCompiler.Target.DefaultPlatform);
    }

    [Fact]
    public void The_JavaScript_platform_is_the_level_of_the_language_and_an_engine_is_a_compiler()
    {
        Assert.Equal(new[] { "es6" }, PlatformCatalog.All.OfType<JavaScriptPlatform>().Select(platform => platform.FullName));

        JavaScriptLanguagePlatform general = Assert.IsType<JavaScriptLanguagePlatform>(TestEnvironment.FindPlatform("es6"));
        Assert.Equal("JavaScript platform", general.KindName);
        Assert.Equal(6, general.EditionNumber);
        Assert.Equal(2015, general.Year);
        Assert.Equal("ES2015", general.LevelName);
        Assert.Same(general, TestEnvironment.FindPlatform("ES6"));
        Assert.Empty(PlatformCatalog.ArchitecturesOf("es6"));

        // One engine from a version on is a compiler beside "js", never a platform.
        Assert.Equal("js", JSCompiler.CompilerName);
        Assert.Equal(new[] { "js", "js-chrome-41", "js-firefox-40", "js-safari-9", "js-node-4" }, JSCompiler.Target.Compilers);
        Assert.Equal("--compiler js, or the compiler of one engine: js-chrome-41, js-firefox-40, js-safari-9, js-node-4", JSCompiler.Target.NamedBy);
        Assert.Null(JSEngine.Find("js"));
        Assert.Null(JSEngine.Find(null));
        Assert.Null(JSEngine.Find("js-ie-6"));

        (string Name, JavaScriptEngine Engine, int Version, string Family)[] engines =
        {
            ("chrome-41", JavaScriptEngine.Chrome, 41, "chrome"),
            ("firefox-40", JavaScriptEngine.Firefox, 40, "firefox"),
            ("safari-9", JavaScriptEngine.Safari, 9, "safari"),
            ("node-4", JavaScriptEngine.Node, 4, "node")
        };
        Assert.Equal(engines.Select(each => "js-" + each.Name), JSEngine.All.Select(each => each.CompilerName));
        foreach ((string name, JavaScriptEngine engine, int version, string family) in engines)
        {
            JSEngine found = Assert.IsType<JSEngine>(JSEngine.Find("js-" + name));
            Assert.Equal(engine, found.Engine);
            Assert.Equal(version, found.MinimumVersion);
            Assert.Equal(name, found.Name);
            Assert.Equal(family, found.Family);
            Assert.Equal(engine != JavaScriptEngine.Node, found.IsBrowser);
            Assert.Same(found, JSEngine.Find(("js-" + name).ToUpperInvariant()));
            Assert.Same(JSCompiler.Target, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, "js-" + name));

            // What was a platform, by its name and by the engine alone, is said to be a compiler now.
            Assert.Null(TestEnvironment.FindPlatform(name));
            Assert.Null(TestEnvironment.FindPlatform(family));
            Assert.Equal("--compiler js-" + name, JSCompiler.Target.FormerPlatform(name));
            Assert.Equal("--compiler js-" + name, JSCompiler.Target.FormerPlatform(family));
        }
        Assert.Equal("--platform es6", JSCompiler.Target.FormerPlatform("es-2015"));
        Assert.Null(JSCompiler.Target.FormerPlatform("es6"));
    }

    // ---- The command line -----------------------------------------------------------------------------

    [Fact]
    public void The_command_line_writes_one_JavaScript_file_and_its_page_and_runs_the_file_with_node()
    {
        string directory = FreshDirectory("hello");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project, "--compiler", "js", "-o", directory);
        Assert.Equal(0, written.ExitCode);
        string script = Path.Combine(directory, "HelloWorld.js");
        string page = Path.Combine(directory, "HelloWorld.html");
        Assert.Equal("cs2x: wrote " + script + "\ncs2x: " + page + " loads the program in a browser\n", written.Output);
        Assert.Equal(new[] { page, script }, Directory.GetFiles(directory, "*", SearchOption.AllDirectories).OrderBy(name => name, StringComparer.Ordinal));

        // A program for node.js alone has no page.
        string forNode = FreshDirectory("hello-node");
        TestEnvironment.CommandLineResult node = TestEnvironment.CommandLine(Project, "--compiler", "js-node-4", "-o", forNode);
        Assert.Equal(0, node.ExitCode);
        Assert.Equal("cs2x: wrote " + Path.Combine(forNode, "HelloWorld.js") + "\n", node.Output);
        Assert.Equal(new[] { Path.Combine(forNode, "HelloWorld.js") }, Directory.GetFiles(forNode, "*", SearchOption.AllDirectories));

        // Without --platform the program is for any engine with ES2015, not for this machine.
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(script));
        Assert.Contains("\n * Platform: es6 (JavaScript ES6 (ECMAScript 2015), in any browser or node.js that has it).\n", text);
        Assert.DoesNotContain("\n * Compiler: ", text);
        string named = FreshDirectory("hello-es6");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "--compiler", "JS", "--platform", "ES6", "--arch", "none", "-o", named, "--quiet", "--single-file").ExitCode);
        Assert.Equal(text, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(named, "HelloWorld.js"))));

        JSTestEnvironment.SkipWithoutNode();
        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(Project, "--compiler", "js", "-o", directory, "--run", "--quiet");
        Assert.Equal(0, run.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void The_command_line_passes_on_the_exit_code_of_the_program()
    {
        JSTestEnvironment.SkipWithoutNode();

        // Apps/Using ends with an exception nothing catches: exit code 1, and the message on standard error.
        TestEnvironment.CommandLineResult failed = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/Using"), "--compiler", "js", "-o", FreshDirectory("using"), "--run", "--quiet");
        Assert.Equal(1, failed.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Using", BuildOptions.Default), failed.Output);
        Assert.Contains("Unhandled exception. System.InvalidOperationException: unhandled", failed.Error);
    }

    [Theory]
    [InlineData("js", null)]
    [InlineData("JS", null)]
    [InlineData("js-chrome-41", "js-chrome-41 (JavaScript for Chrome 41 and later only)")]
    [InlineData("JS-Chrome-41", "js-chrome-41 (JavaScript for Chrome 41 and later only)")]
    [InlineData("js-firefox-40", "js-firefox-40 (JavaScript for Firefox 40 and later only)")]
    [InlineData("js-safari-9", "js-safari-9 (JavaScript for Safari 9 and later only)")]
    [InlineData("js-node-4", "js-node-4 (JavaScript for node.js 4 and later only)")]
    public void The_command_line_generates_JavaScript_for_the_engines_its_compiler_names(string compiler, string? engine)
    {
        // The platform is the level of the language whatever the compiler: named, or the one of the target.
        foreach (string[] platform in new[] { Array.Empty<string>(), new[] { "--platform", "es6" }, new[] { "--platform", "es6", "--arch", "none" }, new[] { "--arch", "none" }, new[] { "--platform", "auto" } })
        {
            string directory = FreshDirectory("compiler-" + compiler.ToLowerInvariant() + "-" + platform.Length + (platform.Length > 0 ? platform[0].TrimStart('-') + platform[1] : ""));
            Assert.Equal(0, TestEnvironment.CommandLine(new[] { Project, "-o", directory }.Concat(platform).Concat(new[] { "--compiler", compiler, "--quiet" }).ToArray()).ExitCode);
            string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.js")));
            Assert.Contains("\n * Platform: es6 (JavaScript ES6 (ECMAScript 2015), in any browser or node.js that has it).\n", text);
            if (engine == null) Assert.DoesNotContain("\n * Compiler: ", text);
            else Assert.Contains($"\n * Platform: es6 (JavaScript ES6 (ECMAScript 2015), in any browser or node.js that has it).\n * Compiler: {engine}.\n", text);
        }
    }

    [Theory]
    [InlineData("es-2015", "--platform es6")]
    [InlineData("ES-2015", "--platform es6")]
    [InlineData("chrome-41", "--compiler js-chrome-41")]
    [InlineData("chrome", "--compiler js-chrome-41")]
    [InlineData("firefox-40", "--compiler js-firefox-40")]
    [InlineData("firefox", "--compiler js-firefox-40")]
    [InlineData("safari-9", "--compiler js-safari-9")]
    [InlineData("Safari", "--compiler js-safari-9")]
    [InlineData("node-4", "--compiler js-node-4")]
    [InlineData("node", "--compiler js-node-4")]
    public void What_was_a_platform_of_JavaScript_is_refused_with_what_it_is_given_as_now(string word, string now)
    {
        foreach (string? compiler in new[] { null, "js" })
        {
            string directory = FreshDirectory("former-" + word.ToLowerInvariant() + "-" + (compiler ?? "none"));
            var arguments = new List<string> { Project, "-o", directory, "--platform", word };
            if (compiler != null) arguments.AddRange(new[] { "--compiler", compiler });

            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal(
                $"cs2x: '{word}' is not a platform: for the target js it is given as {now}. --platform names what the program runs on, a system or a host; the platforms are: {string.Join(", ", PlatformCatalog.Names)}.\n",
                refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Theory]
    [InlineData("cs2x: compiler 'js-ie-6' is not for target 'js': a JavaScript program is not compiled: a JavaScript engine runs the source, and the compiler names the engines it is for. It is --compiler js, js-chrome-41, js-firefox-40, js-safari-9, js-node-4.\n", "--compiler", "js-ie-6")]
    [InlineData("cs2x: compiler 'js-chrome-40' is not for target 'js': a JavaScript program is not compiled: a JavaScript engine runs the source, and the compiler names the engines it is for. It is --compiler js, js-chrome-41, js-firefox-40, js-safari-9, js-node-4.\n", "--compiler", "js-chrome-40")]
    [InlineData("cs2x: option '--arch x64' is not for platform 'es6', which a program of the target js is for without --platform: its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.\n", "--compiler", "js", "--arch", "x64")]
    [InlineData("cs2x: option '--arch arm64' is not for platform 'es6': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.\n", "--compiler", "js-node-4", "--platform", "es6", "--arch", "arm64")]
    [InlineData("cs2x: option '--compiler' is given twice. A run builds with one compiler; another compiler is another run of cs2x.\n", "--compiler", "js", "--compiler", "js-node-4")]
    public void A_compiler_or_an_architecture_that_does_not_fit_JavaScript_is_refused(string message, params string[] options)
    {
        string directory = FreshDirectory("misfit-" + string.Join("-", options.Select(option => option.TrimStart('-'))));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project, "-o", directory }.Concat(options).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("js", "win-11 x64", "cs2x: Target 'js' does not support platform 'win-11 x64', which is a native platform. It supports JavaScript platforms (a level of the language: es6) only.")]
    [InlineData("js", "asmjs", "cs2x: Target 'js' does not support platform 'asmjs', which is a hosted platform. It supports JavaScript platforms (a level of the language: es6) only.")]
    [InlineData("js", "wasm-2.0", "cs2x: Target 'js' does not support platform 'wasm-2.0', which is a hosted platform.")]
    [InlineData("js", "hosted", "cs2x: Target 'js' does not support platform 'hosted', which is a platform for any system.")]
    [InlineData("js-node-4", "roku-9.4", "cs2x: Target 'js' does not support platform 'roku-9.4', which is a Roku platform.")]
    [InlineData("gcc", "es6", "cs2x: Target 'c' does not support platform 'es6', which is a JavaScript platform. It supports native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client) only.")]
    [InlineData(null, "es6", "cs2x: Target 'c' does not support platform 'es6', which is a JavaScript platform.")]
    [InlineData("javac", "es6", "cs2x: Target 'java' does not support platform 'es6', which is a JavaScript platform.")]
    public void A_platform_of_the_other_target_is_refused(string? target, string platform, string message)
    {
        // The platform does not choose the target: the compiler does, and the two must fit.
        string directory = FreshDirectory("pair-" + (target ?? "none") + "-" + platform);
        var arguments = new List<string> { Project, "-o", directory, "--platform", platform };
        if (target != null) arguments.AddRange(new[] { "--compiler", target });

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("--multi-file", null, "a JavaScript program is always one file")]
    [InlineData("--gc", "portable", "the garbage collector of a JavaScript program is the one of the JavaScript engine that runs it")]
    [InlineData("--gc", "boehm", "the garbage collector of a JavaScript program is the one of the JavaScript engine that runs it")]
    [InlineData("--bdwgc", "somewhere", "the garbage collector of a JavaScript program is the one of the JavaScript engine that runs it")]
    [InlineData("--gc-min-allocation", "4096", "the garbage collector of a JavaScript program is the one of the JavaScript engine that runs it")]
    [InlineData("--collections", "memory", "the collections of a JavaScript program have one layout, the one of the target")]
    [InlineData("--collections", "speed", "the collections of a JavaScript program have one layout, the one of the target")]
    [InlineData("--optimization-level", "3", "JavaScript is not compiled: the JavaScript engine that runs the program optimizes it")]
    [InlineData("--optimization-level", "2", "JavaScript is not compiled: the JavaScript engine that runs the program optimizes it")]
    [InlineData("--no-simd", null, "a JavaScript program computes the vector types in JavaScript: it has no SIMD to turn off")]
    [InlineData("--simd-level", "x86-64-v3", "a JavaScript program is not built for a processor: the JavaScript engine that runs it decides which instructions compute it")]
    [InlineData("--simd-level", "none", "a JavaScript program is not built for a processor: the JavaScript engine that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector=avx2", "a JavaScript program is not built for a processor: the JavaScript engine that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector256=software", "a JavaScript program is not built for a processor: the JavaScript engine that runs it decides which instructions compute it")]
    [InlineData("--simd-extension", "aes", "a JavaScript program is not built for a processor: the JavaScript engine that runs it decides which instructions compute it")]

    [InlineData("--thread-emulation", null, "a JavaScript program has one thread")]
    [InlineData("--thread-emulation=stackful", null, "a JavaScript program has one thread")]
    [InlineData("--thread-emulation=nested", null, "a JavaScript program has one thread")]
    public void An_option_of_the_C_target_is_refused_for_JavaScript(string option, string? value, string reason)
    {
        foreach (bool targetFirst in new[] { true, false })
        {
            string directory = FreshDirectory("option-" + option.TrimStart('-').Replace('=', '-') + (value == null ? "" : "-" + value) + (targetFirst ? "" : "-after"));
            var arguments = new List<string> { Project, "-o", directory };
            if (targetFirst) arguments.AddRange(new[] { "--compiler", "js" });
            arguments.Add(option);
            if (value != null) arguments.Add(value);
            if (!targetFirst) arguments.AddRange(new[] { "--compiler", "js" });

            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '{option}' is not for target 'js': {reason}.\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Fact]
    public void The_options_both_targets_have_are_taken_for_JavaScript()
    {
        string directory = FreshDirectory("common-options");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/Arrays"), "--compiler", "js", "--output", directory, "--checks", "--stack-nulling", "--debug", "-q", "--single-file");
        Assert.Equal(0, written.ExitCode);
        Assert.Equal("", written.Output);

        string script = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Arrays.js")));
        Assert.Contains("\nvar cs2x_debug = true;\n", script);
        Assert.Contains("\nfunction cs2x_throw_null_reference() {\n", script);
        Assert.Contains("\nfunction cs2x_throw_index_out_of_range() {\n", script);
        Assert.Contains("\nfunction cs2x_throw_invalid_cast() {\n", script);
        Assert.Contains("\nfunction cs2x_throw_divide_by_zero() {\n", script);
    }

    [Fact]
    public void The_command_line_lists_the_JavaScript_target_and_its_platforms()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.Contains("\njs            JavaScript source: one file that a browser or node.js runs; for JavaScript platforms (a level of the language: es6); named by: --compiler js, or the compiler of one engine: js-chrome-41, js-firefox-40, js-safari-9, js-node-4\n", targets.Output);
        Assert.Contains("\nThe compiler names the target. Without --compiler: c.\n", targets.Output);

        TestEnvironment.CommandLineResult platforms = TestEnvironment.CommandLine("platforms");
        Assert.Equal(0, platforms.ExitCode);
        Assert.Contains("\n" + TestEnvironment.PlatformLine("es6", "JavaScript ES6 (ECMAScript 2015), in any browser or node.js that has it; for the target js") + "\n", platforms.Output);
        foreach (string engine in new[] { "chrome", "firefox", "safari", "node-4" }) Assert.DoesNotContain(engine, platforms.Output);
        Assert.Contains("\nWithout --platform, for the target js: es6.\n", platforms.Output);

        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Contains(" js: JavaScript source, one file that a browser or", help.Output);
        Assert.Contains("(--platform es6)", help.Output);
        Assert.Contains(" js-chrome-41, js-firefox-40, js-safari-9 or js-node-4:\n", help.Output);
        Assert.DoesNotContain("es-2015", help.Output);
    }

    // ---- What the target refuses ----------------------------------------------------------------------

    private static void AssertRefused(string program, string id, string message)
    {
        JSCompileResult compiled = JSTestEnvironment.Transpile(program, BuildOptions.Default);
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
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(program), "--compiler", "js", "-o", directory);
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("error " + id + ": ", refused.Error);
        Assert.EndsWith(" error(s). No JavaScript was generated.\n", refused.Error);
        Assert.False(Directory.Exists(directory) && Directory.EnumerateFiles(directory, "*.js", SearchOption.AllDirectories).Any(), "A refused program must not be written.");
    }

    [Fact]
    public void Unsafe_code_is_refused_for_good()
    {
        // The C target says "not supported ... yet"; a JavaScript program has no memory to point into.
        AssertRefused("JS/Unsafe", "CS2X1011", "Unsafe code (pointers, stackalloc, fixed, sizeof of a type that is not a primitive) is not supported by the CS2X JS target");
        JSCompileResult compiled = JSTestEnvironment.Transpile("JS/Unsafe", BuildOptions.Default);
        Assert.DoesNotContain(compiled.Diagnostics, diagnostic => diagnostic.ToString().Contains(" yet", StringComparison.Ordinal));
    }

    [Fact]
    public void An_extern_member_of_a_project_is_what_its_attribute_names()
    {
        // JavaScript text is written as it is, with the arguments in it, and so is a function the runtime file of the
        // core library does not have: nothing checks that JavaScript has what is named.
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("JS/NativeCode", BuildOptions.Default));
        Assert.Contains("Date.now() > 0", script);
        Assert.Contains("Math.max(2.5, 7.5)", script);
        Assert.Contains("\"abc\".toUpperCase()", script);
        Assert.Contains("parseInt(\"42\")", script);

        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns("JS/NativeCode", BuildOptions.Default);
    }

    [Fact]
    public void An_extern_member_without_the_attribute_is_refused()
    {
        AssertRefused("JS/NativeCodeUnnamed", "CS2X1040",
            "'Program.Now()' is extern and has no [CS2X.Native(\"...\")] attribute, so the CS2X JS target has nothing to write for it: name what it is in JavaScript with the attribute, or give it a body");
    }

    [Fact]
    public void An_extern_property_and_constructor_of_a_project_are_what_their_attributes_name()
    {
        // A property that is read is its text, one that is written the text of its set accessor with the value in
        // it, and "new" of a type that is one of JavaScript is the text of its extern constructor.
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("JS/NativeMembers", BuildOptions.Default));
        Assert.Contains("Math.PI > 3.14", script);
        Assert.Contains("globalThis.cs2xCounter = 5;", script);
        Assert.Contains("var table = new Map();", script);
        Assert.Contains("table.size", script);

        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns("JS/NativeMembers", BuildOptions.Default);
    }

    [Fact]
    public void An_extern_constructor_of_a_type_CS2X_writes_is_refused()
    {
        // What an extern constructor makes is a value of JavaScript, and only [CS2X.Native] on the type says what that is.
        AssertRefused("JS/NativeConstructor", "CS2X1041",
            "'Table.Table()' is an extern constructor of 'Table', a type that CS2X writes itself, so there is nothing of JavaScript it can make: give the type a [CS2X.Native(\"...\")] attribute that names what it is in JavaScript, or give the constructor a body");
    }

    [Fact]
    public void JavaScript_text_that_takes_a_long_is_refused()
    {
        // A long is two numbers in JavaScript, and text has one operand for each operand of C#.
        AssertRefused("JS/NativeCodeLong", JSCompiler.EmitErrorId,
            "'Program.Abs(System.Int64)' is JavaScript text ('Math.abs($0)') and takes or returns a long or ulong, which is two numbers in JavaScript. Text has one operand for each operand of C#: name a function instead.");
    }

    [Fact]
    public void A_program_that_can_start_a_thread_is_refused()
    {
        AssertRefused("Threads/ThreadBasics", JSCompiler.EmitErrorId, "The program starts a thread (System.Threading.Thread.Start). The JS target has no threads yet: a JavaScript program runs on one thread.");
    }

    [Fact]
    public void A_loop_of_Parallel_starts_no_thread_and_runs_in_order()
    {
        // Parallel is in the core library of JavaScript without a thread (DOCS.md, "Parallel"),
        // so a program that uses it is not refused, and it prints what it prints with threads.
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns("Threads/ThreadParallel", BuildOptions.Default);
    }

    // ---- The check of the engine ------------------------------------------------------------------------

    [Fact]
    public void A_program_for_a_language_level_tests_for_what_it_needs_and_not_for_an_engine()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default));
        Assert.Contains("return missing === null ? null : \"CS2X: this program needs JavaScript ES2015 and cannot run here: \" + missing + \" is missing.\";", script);
        Assert.Contains("(typeof Math.imul !== \"function\") missing = \"Math.imul\";", script);
        Assert.Contains("(typeof Math.trunc !== \"function\") missing = \"Math.trunc\";", script);
        Assert.Contains("(typeof String.prototype.includes !== \"function\") missing = \"String.prototype.includes\";", script);
        Assert.Contains("(typeof ArrayBuffer.isView !== \"function\") missing = \"ArrayBuffer.isView\";", script);

        // A long is two numbers, so nothing newer than ES2015 is looked for or used.
        Assert.DoesNotContain("BigInt", script);
        Assert.DoesNotContain("navigator", script.Substring(0, script.IndexOf("/* ==== Build options", StringComparison.Ordinal)));

        // The check comes first and is ES5, so an engine that is too old can read it and say so.
        int check = script.IndexOf("var cs2x_refusal = ", StringComparison.Ordinal);
        Assert.True(check > 0 && check < script.IndexOf("Math.imul(", StringComparison.Ordinal));
        Assert.True(check < script.IndexOf("/* ==== Build options", StringComparison.Ordinal));
        Assert.Contains($"process.exit({JSEmitter.WrongEngineExitCode});", script);
        Assert.Contains("throw new Error(cs2x_refusal);", script);
        Assert.Equal(70, JSEmitter.WrongEngineExitCode);
    }

    [Theory]
    [InlineData("chrome-41", "Chrome", 41)]
    [InlineData("firefox-40", "Firefox", 40)]
    [InlineData("safari-9", "Safari", 9)]
    [InlineData("node-4", "node.js", 4)]
    public void A_program_for_an_engine_tests_for_that_engine_and_takes_newer_versions(string platform, string engine, int version)
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default, platform));
        Assert.Contains($"if (engine === \"{engine}\" && version >= {version}) return null;", script);
        Assert.Contains($"\"CS2X: this program was built for {engine} {version} or later and cannot run in \" + engine + \" \" + version + \". Build it for this \"", script);
        Assert.Contains("\" (cs2x --compiler \" + compilers[engine] + \") or for any browser (cs2x --compiler js).\"", script);
        Assert.Contains("var compilers = { \"Chrome\": \"js-chrome-41\", \"Firefox\": \"js-firefox-40\", \"Safari\": \"js-safari-9\", \"node.js\": \"js-node-4\" };", script);
    }

    [Fact]
    public void A_program_refuses_to_run_in_an_engine_that_lacks_what_it_needs()
    {
        // Every engine on this machine has all of ES2015, so one feature is taken away before the program loads.
        JSTestEnvironment.SkipWithoutNode();
        JSCompileResult compiled = JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        foreach ((string feature, string removal) in new[]
        {
            ("Math.imul", "delete Math.imul;"),
            ("Math.trunc", "delete Math.trunc;"),
            ("String.prototype.repeat", "delete String.prototype.repeat;"),
            ("String.prototype.includes", "delete String.prototype.includes;"),
            ("ArrayBuffer.isView", "delete ArrayBuffer.isView;")
        })
        {
            // The program is read before the feature goes: the module loader of an older node.js
            // (12) needs String.prototype.includes itself, and would fail before the program starts.
            string loader = Path.Combine(compiled.Emit!.OutputDirectory, "..", "without-" + feature.Replace('.', '-') + ".js");
            File.WriteAllText(loader,
                "var program = new Function(\"require\", require(\"fs\").readFileSync(" + System.Text.Json.JsonSerializer.Serialize(compiled.Emit.ScriptFile) + ", \"utf8\"));\n"
                + removal + "\nprogram(require);\n");
            ProcessResult run = ProcessRunner.Run(JSRunner.FindNode()!, new[] { loader }, compiled.Emit.OutputDirectory, null, TimeSpan.FromMinutes(1));
            Assert.Equal(JSEmitter.WrongEngineExitCode, run.ExitCode);
            Assert.Equal("", run.StandardOutput);
            Assert.Equal($"CS2X: this program needs JavaScript ES2015 and cannot run here: {feature} is missing.\n", TestEnvironment.NormalizeNewlines(run.StandardError));
        }
    }

    // ---- The page -----------------------------------------------------------------------------------------

    [Fact]
    public void The_page_loads_the_program_shows_what_it_prints_and_ends_its_title_with_the_exit_code()
    {
        JSCompileResult compiled = JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        JSTestEnvironment.AssertFiles(compiled.Emit!);
        string page = TestEnvironment.NormalizeNewlines(File.ReadAllText(compiled.Emit!.PageFile!));

        Assert.StartsWith("<!doctype html>\n<html>\n<head><meta charset=\"utf-8\"><title>HelloWorld</title></head>\n<body>\n<pre id=\"output\"></pre>\n", page);
        Assert.EndsWith("<script src=\"HelloWorld.js\" onerror=\"cs2x_host.failed()\"></script>\n</body>\n</html>\n", page);

        // The host object the runtime of the program looks for, defined before the program loads.
        Assert.Contains("var cs2x_host = (function () {", page);
        Assert.True(page.IndexOf("var cs2x_host = ", StringComparison.Ordinal) < page.IndexOf("<script src=", StringComparison.Ordinal));
        Assert.Contains("document.title = \"HelloWorld (exit code \" + code + \")\";", page);
        Assert.Contains("\"The program did not load: HelloWorld.js\\n\"", page);
        Assert.Contains("\"The program crashed: \"", page);

        // The same for every browser platform, and none for node.js.
        foreach (string platform in new[] { "chrome-41", "firefox-40", "safari-9" })
        {
            JSCompileResult other = JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default, platform);
            JSTestEnvironment.AssertFiles(other.Emit!);
            Assert.Equal(page, TestEnvironment.NormalizeNewlines(File.ReadAllText(other.Emit!.PageFile!)));
        }
        JSCompileResult node = JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default, "node-4");
        JSTestEnvironment.AssertFiles(node.Emit!);
        Assert.Null(node.Emit!.PageFile);
    }

    [Theory]
    [InlineData("firefox-40", "Firefox 40")]
    [InlineData("chrome-41", "Chrome 41")]
    [InlineData("safari-9", "Safari 9")]
    public void A_program_for_a_browser_refuses_to_run_in_node(string platform, string built)
    {
        JSTestEnvironment.SkipWithoutNode();
        ProcessResult run = JSTestEnvironment.Run(JSTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default, platform));
        Assert.Equal(JSEmitter.WrongEngineExitCode, run.ExitCode);
        Assert.Equal("", run.StandardOutput);
        Assert.Matches(
            "^" + Regex.Escape($"CS2X: this program was built for {built} or later and cannot run in node.js ") + "\\d+"
            + Regex.Escape(". Build it for this engine (cs2x --compiler js-node-4) or for any browser (cs2x --compiler js).") + "\n$",
            TestEnvironment.NormalizeNewlines(run.StandardError));

        // The command line passes the exit code on.
        TestEnvironment.CommandLineResult cli = TestEnvironment.CommandLine(Project, "--compiler", "js-" + platform, "-o", FreshDirectory("refuses-" + platform), "--run", "--quiet");
        Assert.Equal(JSEmitter.WrongEngineExitCode, cli.ExitCode);
        Assert.Equal("", cli.Output);
        Assert.StartsWith($"CS2X: this program was built for {built} or later and cannot run in node.js ", cli.Error);
    }

    // ---- The methods of GC ------------------------------------------------------------------------------

    private const string CollectWarning = "CS2X: warning: GC.Collect() does nothing on the JavaScript target: the collector of the JavaScript engine cannot be told to run.\n";
    private const string TotalMemoryWarning = "CS2X: warning: GC.GetTotalMemory() returns 0 on the JavaScript target: a JavaScript engine does not say how much memory is in use.\n";
    private const string CollectionCountWarning = "CS2X: warning: GC.CollectionCount() returns 0 on the JavaScript target: a JavaScript engine does not say when it collects.\n";

    [Fact]
    public void No_method_of_GC_throws_and_none_says_anything()
    {
        // GC.Collect does nothing; GC.GetTotalMemory and GC.CollectionCount return 0 (expected.txt).
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns("JS/GarbageCollector", BuildOptions.Default);
        ProcessResult run = JSTestEnvironment.Run(JSTestEnvironment.Transpile("JS/GarbageCollector", BuildOptions.Default));
        Assert.Equal("", run.StandardError);
    }

    [Fact]
    public void A_debug_build_warns_once_for_each_method_of_GC()
    {
        JSTestEnvironment.SkipWithoutNode();
        JSCompileResult compiled = JSTestEnvironment.Transpile("JS/GarbageCollector", BuildOptions.Default, debug: true);
        ProcessResult run = JSTestEnvironment.Run(compiled);
        Assert.Equal(0, run.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("JS/GarbageCollector", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));

        // The program calls every method more than once; each warns the first time only.
        Assert.Equal(CollectWarning + TotalMemoryWarning + CollectionCountWarning, TestEnvironment.NormalizeNewlines(run.StandardError));
    }

    [Fact]
    public void The_core_library_has_no_GC_method_that_throws()
    {
        string source = File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.JS", "System", "Console.cs"));
        int start = source.IndexOf("public static class GC", StringComparison.Ordinal);
        int end = source.IndexOf("public static class Math", StringComparison.Ordinal);
        Assert.True(start > 0 && end > start);
        string collector = source.Substring(start, end - start);
        Assert.DoesNotContain("throw", collector);
        Assert.Equal(3, Regex.Matches(collector, @"public static extern \w+ \w+\(").Count);
    }

    // ---- What threads leave behind in a program with one thread --------------------------------------------

    [Fact]
    public void Lock_Interlocked_volatile_and_ThreadStatic_work_and_a_lock_costs_nothing()
    {
        // The same program prints the same on the C target (expected.txt is its output there).
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns("JS/Locks", BuildOptions.Default);

        // One thread, no emulation: "lock" is its body, with no call into the runtime.
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("JS/Locks", BuildOptions.Default));
        Assert.DoesNotContain("cs2x_monitor", script);
        Assert.DoesNotContain("cs2x_lock", script);
    }

    // ---- The generated JavaScript -------------------------------------------------------------------------

    [Theory]
    [InlineData("Apps/HelloWorld")]
    [InlineData("Apps/Arithmetic")]
    [InlineData("Apps/Goto")]
    [InlineData("Apps/Generics")]
    [InlineData("Apps/Long")]
    [InlineData("Apps/IntSums")]
    public void The_program_is_one_function_in_strict_mode_and_its_syntax_is_ES5(string program)
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(program, TestEnvironment.RequiredOptions(program)));
        int comment = script.IndexOf(" */\n", StringComparison.Ordinal);
        Assert.StartsWith("(function () {\n\"use strict\";\n", script.Substring(comment + 4));
        Assert.EndsWith("\n})();\n", script);

        // No syntax newer than ES5: an engine that is too old must be able to read the file and refuse it.
        string code = JSTestEnvironment.Code(script);
        Assert.DoesNotContain("=>", code);
        Assert.DoesNotContain("`", code);
        Assert.DoesNotMatch(@"\b(let|const|class|async|await|yield|import|export)\b", code);
        Assert.DoesNotMatch(@"\b\d+n\b", code);
        Assert.DoesNotMatch(@"\?\.|\?\?|\*\*", code);
    }

    [Fact]
    public void A_default_build_has_no_check_and_a_checked_build_has_the_ones_asked_for()
    {
        string plain = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Arrays", BuildOptions.Default));
        foreach (string helper in new[] { "$nn", "$nc", "$ix", "$len", "$ub", "$div_i32", "cs2x_throw_null_reference", "cs2x_throw_index_out_of_range", "cs2x_throw_invalid_cast", "cs2x_throw_divide_by_zero", "cs2x_throw_overflow" })
        {
            Assert.DoesNotContain($"function {helper}(", plain);
        }
        Assert.DoesNotContain("$ix(", JSTestEnvironment.Code(plain));
        Assert.DoesNotContain("$nn(", JSTestEnvironment.Code(plain));

        string bounds = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Arrays", BuildOptions.BoundsChecksOnly));
        Assert.Contains("function $ix(a, i) {\n    if (i < 0 || i >= a.length) cs2x_throw_index_out_of_range();\n    return i;\n}\n", bounds);
        Assert.Contains("function cs2x_throw_index_out_of_range() {\n", bounds);
        Assert.DoesNotContain("function $nn(", bounds);
        Assert.DoesNotContain("function cs2x_throw_invalid_cast(", bounds);

        string nulls = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Arrays", BuildOptions.NullChecksOnly));
        Assert.Contains("function $nn(o) {\n    if (o === null) cs2x_throw_null_reference();\n    return o;\n}\n", nulls);
        Assert.Contains("function $ix(a, i) {\n    if (a === null) cs2x_throw_null_reference();\n    return i;\n}\n", nulls);
        Assert.DoesNotContain("cs2x_throw_index_out_of_range();\n    return i;", nulls);

        string all = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Arrays", BuildOptions.Checks));
        Assert.Contains("function $ix(a, i) {\n    if (a === null) cs2x_throw_null_reference();\n    if (i < 0 || i >= a.length) cs2x_throw_index_out_of_range();\n    return i;\n}\n", all);
    }

    [Fact]
    public void Jumps_that_nest_are_labeled_blocks_and_loops_and_only_crossing_jumps_are_a_loop_over_a_state()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Goto", BuildOptions.Default));

        // Forward jumps: blocks that are left with "break".
        string forward = JSTestEnvironment.Function(script, "Program_Forward");
        Assert.Contains("    $j2: {\n        $j1: {\n", forward);
        Assert.Contains("break $j2;", forward);
        Assert.Contains("break $j1;", forward);
        Assert.DoesNotContain("for (;;)", forward);

        // A backward jump: a loop that is continued.
        string backward = JSTestEnvironment.Function(script, "Program_Backward");
        Assert.Contains("    $j1: for (;;) {\n", backward);
        Assert.Contains("continue $j1;", backward);
        Assert.DoesNotContain("switch", backward);

        // Out of two loops, and on with the outer one.
        string nested = JSTestEnvironment.Function(script, "Program_Nested");
        Assert.Contains("break $j1;", nested);
        Assert.Contains("break $j2;", nested);
        Assert.DoesNotContain("for (;;)", nested);

        // Out of try and using: the labeled jump, and JavaScript runs the finally blocks.
        string leaving = JSTestEnvironment.Function(script, "Program_Leaving");
        Assert.Contains("continue $j1;", leaving);
        Assert.Contains("break $j2;", leaving);
        Assert.Equal(2, Regex.Matches(leaving, @"\} finally \{").Count);

        // None of these has a state.
        foreach (string name in new[] { "Forward", "Backward", "Nested", "Machine", "Retry", "Leaving", "InLoop", "Loops", "Cases", "CasesInLoop" })
        {
            string function = JSTestEnvironment.Function(script, "Program_" + name);
            Assert.DoesNotMatch(@"\$g\d", function);
        }

        // "goto case" and "goto default": the switch runs again with the value of that case.
        string cases = JSTestEnvironment.Function(script, "Program_Cases");
        Assert.Contains("    $s1 = value;\n    $j1: for (;;) {\n        switch ($s1) {\n", cases);
        Assert.Contains("$s1 = 2; continue $j1;", cases);
        Assert.Contains("$s1 = void 0; continue $j1;", cases);

        // Jumps that cross: the one place with a loop over a state.
        string crossing = JSTestEnvironment.Function(script, "Program_Crossing");
        Assert.Contains("    $g1 = 0;\n    $j1: for (;;) {\n        switch ($g1) {\n            case 0:\n", crossing);
        Assert.Contains("$g1 = 2; continue $j1;", crossing);
        Assert.Single(Regex.Matches(script, @"\$g\d+ = 0;"));
    }

    [Fact]
    public void A_function_that_only_reads_a_struct_parameter_is_given_the_callers_object()
    {
        // What the program prints is the test that nobody can tell (JSAppTests, Apps/StructArguments); this is that the copies are gone.
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/StructArguments", BuildOptions.Default));
        string main = JSTestEnvironment.Function(script, "Program_Main");

        // The callee only reads, and stores nothing but its own variables: no copy.
        Assert.Contains("Program_Sum__Pair(Program_Main$$value)", main);
        Assert.Contains("Program_Sum__Pair_Pair(Program_Main$$value, Program_Main$$value)", main);
        Assert.Contains("Program_Weigh(Program_Main$$value, 10)", main);
        Assert.Contains("Program_Depth(Program_Main$$value, 3)", main);
        Assert.Contains("Holder__ctor(new Holder(), holder.Value)", main);
        Assert.Contains("Program_Sum__Pair_Pair(Program_Main$$first, Pair_op_Addition(Program_Main$$1, Program_Same(Program_Main$$3, Program_Main$$first), Program_Main$$first))", main);

        // The callee changes its parameter: a copy, in an object that is made once.
        Assert.Contains("Program_Grow(Pair$copy(Program_Main$$1, Program_Main$$value))", main);
        Assert.Contains("Program_Replace(Pair$copy(Program_Main$$1, Program_Main$$value))", main);
        Assert.Contains("Program_DoubleIt(Pair$copy(Program_Main$$1, Program_Main$$value))", main);
        Assert.Contains("Program_GrowInside(Wide$copy(Program_Main$$2, Program_Main$$wide))", main);
        Assert.Contains("\nvar Program_Main$$1 = new Pair();\n", script);
        Assert.Contains("\nvar Program_Main$$2 = new Wide();\n", script);

        // The callee stores into something the argument can be part of: a copy.
        Assert.Contains("Program_SetShared(Pair$copy(Program_Main$$1, Program_shared))", main);
        Assert.Contains("Program_SetElement(pairs, Pair$copy(Program_Main$$1, pairs[0]))", main);
        Assert.Contains("Program_SetThrough(Program_Main$$target, Pair$copy(Program_Main$$1, Program_Main$$target))", main);
        Assert.Contains("Holder_Move(holder, Pair$copy(Program_Main$$1, holder.Value))", main);

        // A later argument changes what the argument came from: a copy.
        Assert.Contains("Program_Take(Pair$copy(Program_Main$$1, Program_Main$$first), Program_Change(Program_Main$$first))", main);
        Assert.Contains("Program_Take(Pair$copy(Program_Main$$1, pairs[index]), ", main);
        Assert.Contains("Program_Take(Pair$copy(Program_Main$$1, Program_Main$$first), Program_Main$$first.B = 45)", main);

        // The callee hands its parameter on: the copy is made there, into the object the value is kept in.
        Assert.Contains("return Pair$copy($r, pair);", JSTestEnvironment.Function(script, "Program_Same"));
        Assert.Contains("return first ? Pair$copy($r, left) : Pair$copy($r, right);", JSTestEnvironment.Function(script, "Program_Pick"));
        Assert.Contains("return [Pair$clone(pair), Pair$clone(pair)];", JSTestEnvironment.Function(script, "Program_Keep"));

        // Inside a function that is not given the caller's object, the parameter is the function's own.
        Assert.Contains("Pair_op_Addition($this.Value, $this.Value, by)", JSTestEnvironment.Function(script, "Holder_Move"));
    }

    [Fact]
    public void A_struct_result_is_written_into_the_object_it_is_assigned_to()
    {
        // What the program prints is the test that nobody can tell (JSAppTests, Apps/StructResults); this is that no object is made.
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/StructResults", BuildOptions.Default));
        string main = JSTestEnvironment.Function(script, "Program_Main");

        // The function is given the object of the local, the static field, the field or the element, also when it reads that object.
        Assert.Contains("\n    Pair_Swapped(Program_Main$$p, Program_Main$$p);\n", main);
        Assert.Contains("\n    Program_Identity(Program_Main$$p, Program_Main$$p);\n", main);
        Assert.Contains("\n    Pair_op_Addition(Program_Main$$p, Program_Main$$p, Program_Main$$p);\n", main);
        Assert.Contains("\n    Program_FromShared(Program_Shared);\n", main);
        Assert.Contains("\n    Holder_get_Twice(holder, holder.Value);\n", main);
        Assert.Contains("\n    Pair_op_Addition(Program_array[1], Program_array[0], Program_array[1]);\n", main);
        Assert.Contains("\n    bound(Program_array[0], 10);\n", main);
        Assert.Contains("\n    Pair__ctor__Int32_Int32(Program_Main$$p, Program_Main$$p.B, Program_Main$$p.A);\n", main);

        // A local of a struct type and a value that is needed for a moment are objects that are made once.
        Assert.Contains("\nvar Program_Main$$p = new Pair();\n", script);
        Assert.Contains("\nvar Program_Main$$1 = new Pair();\n", script);
        Assert.Contains("Program_Grow(Program_Main$$q, Pair$copy(Program_Main$$1, Program_Main$$p), 1);", main);
        Assert.DoesNotMatch(@"var [^;]*\b(p|q|sum|kept|wide|filled)\b", main.Substring(0, main.IndexOf('\n', main.IndexOf('\n') + 1)));

        // Only a value that is kept is a new object: the two new elements of the array.
        Assert.Equal(2, Regex.Matches(main, @"new Pair\(\)").Count);
        Assert.Contains("made = [Pair_op_Addition(new Pair(), Program_Main$$p, Program_Main$$p), Program_Made(new Pair(), \"element\", 8), Pair$clone(Program_Main$$p)];", main);

        // A function writes its result as the last thing it does, in one step.
        Assert.Equal("function Program_Identity($r, value) {\n    return Pair$copy($r, value);\n}\n", JSTestEnvironment.Function(script, "Program_Identity"));
        Assert.Equal("function Program_Chain($r) {\n    return Program_FromShared($r);\n}\n", JSTestEnvironment.Function(script, "Program_Chain"));
        Assert.Equal("function Program_Nothing($r) {\n    return Pair$zero($r);\n}\n", JSTestEnvironment.Function(script, "Program_Nothing"));
        Assert.Contains("return Pair__ctor__Int32_Int32($r, Program_Shared.B, Program_Shared.A);", JSTestEnvironment.Function(script, "Program_FromShared"));
        Assert.Contains("return Pair$copy($r, Program_Rotate$$result);", JSTestEnvironment.Function(script, "Program_Rotate"));
        Assert.Contains("return first ? Pair$copy($r, Program_Shared) : Pair$copy($r, Program_Other);", JSTestEnvironment.Function(script, "Program_Choose"));
        Assert.Equal(
            "function Holder_Make($this, $r, n) {\n" +
            "    return Pair__ctor__Int32_Int32($r, ((n | 0) + ($this.Value.A | 0)) | 0, ((n | 0) + ($this.Value.B | 0)) | 0);\n" +
            "}\n", JSTestEnvironment.Function(script, "Holder_Make"));

        // A tuple literal is evaluated, and then stored in the object it goes into; the local it is made in is gone.
        Assert.Contains("return ($t1 = values[from], $t2 = values[from], $r.Item1 = $t1, $r.Item2 = $t2, $r);", JSTestEnvironment.Function(script, "Program_Range"));
        Assert.DoesNotContain("Program_Range$$temp0", script);
        Assert.DoesNotContain("$copy", JSTestEnvironment.Function(script, "Program_Range"));

        // A constructor that stores only what it was given runs on the object. One that can fail, or reads
        // anything else, runs on another object where the target can be seen, and on a local where it cannot.
        Assert.Contains("return Lazy__ctor__Int32($r, v);", JSTestEnvironment.Function(script, "Lazy_Make"));
        Assert.Matches(@"\n    Risky\$copy\(Program_Observed, Risky__ctor__Int32_Int32\(Program_Main\$\$\d+, 1, 2\)\);\n", main);
        Assert.Contains("Risky$copy(Program_LocalInTry$$local, Risky__ctor__Int32_Int32(Program_LocalInTry$$1, 9, -1));", JSTestEnvironment.Function(script, "Program_LocalInTry"));
        Assert.Contains("\n    Risky__ctor__Int32_Int32(Program_Exclusive$$local, n, ((n | 0) - 5) | 0);\n", JSTestEnvironment.Function(script, "Program_Exclusive"));

        // A constructor that leaves a field out sets the object to zero first: it held another value.
        Assert.Contains("\n    Partial$zero($this);\n", JSTestEnvironment.Function(script, "Partial__ctor__Pair"));
        Assert.DoesNotContain("Partial$zero", JSTestEnvironment.Function(script, "Partial__ctor__Int32"));
        Assert.DoesNotContain("Partial$zero", JSTestEnvironment.Function(script, "Partial__ctor__Int32_Int32"));
        Assert.DoesNotContain("Risky$zero", JSTestEnvironment.Function(script, "Risky__ctor__Int32_Int32"));

        // A finally block runs after the result is taken, so the body is a function of its own and the result is written after it.
        Assert.Equal("function Program_Finally($r, value) {\n    return Pair$copy($r, Program_Finally$t(value));\n}\n", JSTestEnvironment.Function(script, "Program_Finally"));
        Assert.Contains("return Pair$copy(Program_Finally$$0, Program_Finally$$result);", JSTestEnvironment.Function(script, "Program_Finally$t"));
        Assert.Contains("return Pair$copy(Program_InUsing$$0, Program_Shared);", JSTestEnvironment.Function(script, "Program_InUsing$t"));

        // A function that can run again before it has returned: a value that is alive across that call is a
        // new object, one that the call itself writes is not.
        Assert.Contains("return Pair_op_Addition($r, Program_Fib(new Pair(), ((n | 0) - 1) | 0), Program_Fib(Program_Fib$$1, ((n | 0) - 2) | 0));", JSTestEnvironment.Function(script, "Program_Fib"));
        Assert.Contains("\n    Program_Below(Program_Below$$below, ((n | 0) - 1) | 0);\n", JSTestEnvironment.Function(script, "Program_Below"));
        Assert.DoesNotContain("new ", JSTestEnvironment.Function(script, "Program_Below"));
        Assert.Contains("\n        Program_Rounds(Program_Rounds$$round, i);\n", JSTestEnvironment.Function(script, "Program_Rounds"));
        Assert.Contains("mine = Pair__ctor__Int32_Int32(new Pair(), n, Math.imul(n, 2));", JSTestEnvironment.Function(script, "Program_Kept"));
        Assert.Contains("Program_Down(Program_Down$$below, Pair$clone(value), ((n | 0) - 1) | 0);", JSTestEnvironment.Function(script, "Program_Down"));
        Assert.Contains("return Pair_op_Addition($r, Pair$clone(here), Program_maker(Program_ViaDelegate$$1, ((n | 0) - 1) | 0));", JSTestEnvironment.Function(script, "Program_ViaDelegate"));
        Assert.Contains("$this.Inner.Size$v", JSTestEnvironment.Function(script, "Box_Size"));
        Assert.Contains("own = Pair__ctor__Int32_Int32(new Pair(), depth, 1);", JSTestEnvironment.Function(script, "Box_Size"));
        Assert.Contains("value = Program_Caught(new Pair(), ((n | 0) - 1) | 0);", JSTestEnvironment.Function(script, "Program_Caught$t"));
        Assert.Contains("return Pair__ctor__Int32_Int32(new Pair(), 1, 1);", JSTestEnvironment.Function(script, "Program_Guarded$t"));

        // The target is evaluated before what C# evaluates after it.
        Assert.Contains("\n    Program_Made(Program_Elements(\"array\")[Program_Note(\"index\", 3)], \"value\", 30);\n", main);
        Assert.Matches(@"\n    (\$t\d+) = Holder_Named\(holder, ""target""\)\.Value, Holder_Make\(Holder_Named\(holder, ""receiver""\), \1, Program_Note\(""argument"", 1\)\);\n", main);
        Assert.Matches(@"\n    (\$t\d+) = Program_Elements\(""array""\)\[Program_Note\(""index"", 3\)\], Program_Delegate\(""delegate""\)\(\1, Program_Note\(""argument"", 2\)\);\n", main);
        Assert.Contains("\n    Lazy_Make(Program_Slots(\"slots\", slots)[Program_Note(\"index\", 1)], 2);\n", main);
    }

    [Fact]
    public void Static_constructors_are_called_before_Main_and_nothing_asks_whether_one_has_run()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Classes", BuildOptions.Default));
        Assert.Matches(@"\n +Registry__cctor\(\);\n +Lazy__cctor\(\);\n( +\w+__cctor\(\);\n)* +(\w+ = )?Program_Main\(", script);
        foreach (string sign in new[] { "$cctor", "cctor_run" })
        {
            Assert.False(script.Contains(sign, StringComparison.Ordinal), $"The program contains '{sign}'.");
        }
    }

    [Theory]
    [InlineData("Apps/Arithmetic")]
    [InlineData("Apps/Classes")]
    [InlineData("Apps/Structs")]
    public void A_program_without_goto_has_no_label_and_no_state(string program)
    {
        string code = JSTestEnvironment.Code(JSTestEnvironment.Script(JSTestEnvironment.Transpile(program, BuildOptions.Default)));
        Assert.DoesNotMatch(@"\$[jgs]\d+", code);
    }

    [Fact]
    public void What_a_sum_of_int_reads_is_written_as_a_32_bit_integer_and_a_sum_of_uint_is_the_sum()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/IntSums", BuildOptions.Default));

        // An argument, on both sides. A sum of uint is the sum of two numbers: nothing brings it back into the range of
        // uint but a cast of the program (SPEC.md, "Numbers on each target"; WrittenCastTests).
        Assert.Contains("\n    return ((a | 0) + (b | 0)) | 0;\n", JSTestEnvironment.Function(script, "Program_Add"));
        Assert.Contains("\n    return ((a | 0) - (b | 0)) | 0;\n", JSTestEnvironment.Function(script, "Program_Subtract"));
        Assert.Contains("\n    return a + b;\n", JSTestEnvironment.Function(script, "Program_AddUnsigned"));
        Assert.Contains("\n    return a - b;\n", JSTestEnvironment.Function(script, "Program_SubtractUnsigned"));

        // A number and the result of an operation are left as they are; an element and the result of a call are not.
        Assert.Contains("\n    return (((Math.imul(a, 31) + (b | 0)) | 0) - (a >> 3)) | 0;\n", JSTestEnvironment.Function(script, "Program_Mixed"));
        Assert.Contains("\n    return ((values[at] | 0) + (values[((at | 0) + 1) | 0] | 0)) | 0;\n", JSTestEnvironment.Function(script, "Program_Elements"));
        Assert.Contains("\n    return ((Program_Add(a, a) | 0) + (Program_Subtract(a, 1) | 0)) | 0;\n", JSTestEnvironment.Function(script, "Program_Calls"));

        // A field, with += and -=, ++ and --.
        string step = JSTestEnvironment.Function(script, "Program_Step");
        Assert.Contains("\n    counter.Value = ((counter.Value | 0) + (by | 0)) | 0;\n", step);
        Assert.Contains("\n    counter.Value = ((counter.Value | 0) + 1) | 0;\n", step);
        Assert.Contains("\n    counter.Bits -= 5;\n", step);
        Assert.Contains("\n    counter.Bits--;\n", step);

        // n++ whose value is used: the value before it is kept, and is what the sum reads.
        string count = JSTestEnvironment.Function(script, "Program_Count");
        Assert.Contains("var before = ($t1 = n, n = (($t1 | 0) + 1) | 0, $t1);", count);
        Assert.Contains("var after = n = ((n | 0) - 1) | 0;", count);

        // A comparison and a shift read their operands as they are.
        string main = JSTestEnvironment.Function(script, "Program_Main");
        Assert.Contains("for (var k = 0; k < 20000; k = ((k | 0) + 1) | 0) {", main);
        Assert.Contains("ua = raw >>> shift;", main);

        // A total the program casts by hand: the cast to int is "| 0", also around an int, and the one to uint is ">>> 0".
        Assert.Contains("sum = ((Math.imul(sum, 31) + (Program_Add(a, b) | 0)) | 0) | 0;", main);
        Assert.Contains("unsignedSum = ((Math.imul(unsignedSum, 31) >>> 0) + Program_AddUnsigned(ua, ub)) >>> 0;", main);
    }

    [Fact]
    public void A_long_is_two_numbers_and_no_object()
    {
        string arithmetic = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Arithmetic", BuildOptions.Default));
        Assert.DoesNotContain("BigInt", arithmetic);
        Assert.Contains("Math.imul(", arithmetic);
        Assert.Contains("Math.fround(", arithmetic);

        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile("Apps/Long", BuildOptions.Default));
        Assert.DoesNotContain("BigInt", script);

        // An argument is two arguments, and a result is its low half, with the high half in a variable of the runtime.
        Assert.Equal("function Program_Pass(value, value$hi) {\n    return (cs2x_hi = value$hi, value);\n}\n", JSTestEnvironment.Function(script, "Program_Pass"));

        // Locals are two variables each, and a sum carries from the low halves into the high ones.
        string fibonacci = JSTestEnvironment.Function(script, "Program_Fibonacci");
        Assert.Contains("\n    var $t1, $t2;\n", fibonacci);
        Assert.Contains("\n        $t1 = ((a | 0) + (b | 0)) | 0;\n", fibonacci);
        Assert.Contains("\n        $t2 = (((a$hi | 0) + (b$hi | 0)) + (((a & b) | ((a | b) & (~$t1))) >>> 31)) | 0;\n", fibonacci);
        Assert.Contains("\n    return (cs2x_hi = a$hi, a);\n", fibonacci);
        Assert.DoesNotContain("new ", fibonacci);
        Assert.DoesNotContain("{ v:", fibonacci);

        // A shift by a constant and a bit operation are written out; a static field is two variables.
        string next = JSTestEnvironment.Function(script, "Program_Next");
        Assert.Contains("\n    $t1 = Program_state << 13;\n    $t2 = (Program_state$hi << 13) | (Program_state >>> 19);\n", next);
        Assert.Contains("\n    Program_state = Program_state ^ $t1;\n    Program_state$hi = Program_state$hi ^ $t2;\n", next);
        Assert.DoesNotContain("cs2x_", next.Replace("cs2x_hi", ""));

        // A comparison is one expression, and a mask that keeps one half computes nothing.
        string collatz = JSTestEnvironment.Function(script, "Program_Collatz");
        Assert.Contains("while ((n !== 1) || (n$hi !== 0)) {", collatz);
        Assert.Contains("\n        ((n & 1) === 0) ? (", collatz);

        // Multiplication and division are functions of the runtime.
        Assert.Contains("cs2x_mul64(n, n$hi, 3, 0)", collatz);
        Assert.Contains("cs2x_div64(a, a$hi, b, b$hi)", JSTestEnvironment.Function(script, "Program_Signed"));
        Assert.Contains("cs2x_urem64(a, a$hi, b, b$hi)", JSTestEnvironment.Function(script, "Program_Unsigned"));

        // A field is two fields, and an array is an Int32Array with two elements for each value.
        string deposit = JSTestEnvironment.Function(script, "Account_Deposit");
        Assert.Contains("\n    $t1 = $this.Balance;\n    $t2 = $this.Balance$hi;\n", deposit);
        Assert.Contains(
            "\n" +
            "    $this.Visits = (($this.Visits | 0) + 1) | 0;\n" +
            "    $this.Visits$hi = (($this.Visits$hi | 0) + (($this.Visits === 0) ? 1 : 0)) | 0;\n", deposit);
        string total = JSTestEnvironment.Function(script, "Program_Total");
        Assert.Contains("temp1 < (temp0.length >> 1);", total);
        Assert.Contains(
            "\n" +
            "        var value = temp0[temp1 << 1];\n" +
            "        var value$hi = temp0[(temp1 << 1) | 1];\n", total);
        Assert.Contains("cs2x_array_new_wide(5, 1)", JSTestEnvironment.Function(script, "Program_Arrays"));

        // By reference it is what holds the two halves and their two names.
        Assert.StartsWith("function Program_Exchange(a$o, a$k, a$j, b$o, b$k, b$j) {\n", JSTestEnvironment.Function(script, "Program_Exchange"));
        Assert.Contains("Program_Exchange(masks, 0, 1, masks, 8, 9);", JSTestEnvironment.Function(script, "Program_Arrays"));
        Assert.Contains("Program_Change(account, \"Balance\", \"Balance$hi\", 0, 1);", JSTestEnvironment.Function(script, "Program_Places"));

        // A result that is taken inside a try block with a finally block is written after it has run.
        string guarded = JSTestEnvironment.Function(script, "Program_Finally");
        Assert.Contains("\n    $ret: {\n        try {\n", guarded);
        Assert.Contains("\n            break $ret;\n        } finally {\n", guarded);
        Assert.EndsWith("\n    cs2x_hi = $rh;\n    return $rl;\n}\n", guarded);

        // A switch whose labels all fit in 32 bits looks at the low half.
        Assert.Contains("switch ((value$hi === (value >> 31)) ? value : NaN) {", JSTestEnvironment.Function(script, "Program_Narrow"));
    }

    [Fact]
    public void A_program_with_64_bit_integers_runs_in_an_engine_without_BigInt()
    {
        JSTestEnvironment.SkipWithoutNode();
        JSCompileResult compiled = JSTestEnvironment.Transpile("Apps/Long", BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        string loader = Path.Combine(compiled.Emit!.OutputDirectory, "..", "without-BigInt.js");
        File.WriteAllText(loader,
            "delete globalThis.BigInt;\ndelete globalThis.BigInt64Array;\ndelete globalThis.BigUint64Array;\n"
            + "require(" + System.Text.Json.JsonSerializer.Serialize(compiled.Emit.ScriptFile) + ");\n");
        ProcessResult run = ProcessRunner.Run(JSRunner.FindNode()!, new[] { loader }, compiled.Emit.OutputDirectory, null, TimeSpan.FromMinutes(1));
        Assert.Equal("", run.StandardError);
        Assert.Equal(0, run.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Long", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData("default", null)]
    [InlineData("checks", null)]
    [InlineData("default", "node-4")]
    public void A_64_bit_integer_becomes_a_double_or_a_float_and_comes_back_rounded_as_in_NET(string optionsName, string? platform)
    {
        // expected.txt is what .NET 10 prints. The program is here and not under Tests/Apps because
        // two older Visual C++ compilers give other results for it on the C target (Program.cs).
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns("JS/LongRounding", BuildOptions.Parse(optionsName), platform);
    }
}
