using System.Collections.Immutable;
using CS2X.Analyzer.C;
using CS2X.Emitter.C;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The using statement and the using declaration. That Tests/Apps/Using prints what .NET prints is
/// shown by the application tests, with every compiler, output mode and option combination. These
/// tests look at how: the generated C enters no try statement for a using statement, calls Dispose
/// directly where the implementation is known, and boxes nothing; and the forms that are not
/// supported are rejected with a diagnostic.
/// </summary>
public sealed class UsingTests
{
    private static string Generated(COutputMode mode = COutputMode.SingleFile)
    {
        CCompileResult compiled = TestEnvironment.Transpile("Using", mode);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return string.Join("\n", compiled.Emit!.SourceFiles
            .Where(file => !Path.GetFileName(file).StartsWith("cs2x_", StringComparison.Ordinal))
            .Select(file => TestEnvironment.NormalizeNewlines(File.ReadAllText(file))));
    }

    /// <summary>The definition of a generated function, from its signature to its closing brace.</summary>
    private static string Function(string text, string signature)
    {
        int start = text.IndexOf("\n" + signature + "\n{\n", StringComparison.Ordinal);
        Assert.True(start >= 0, $"The generated C has no function '{signature}'.");
        int end = text.IndexOf("\n}\n", start, StringComparison.Ordinal);
        return text.Substring(start + 1, end + 2 - start);
    }

    private static int Count(string text, string part)
    {
        int count = 0;
        for (int at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal)) count++;
        return count;
    }

    [Fact]
    public void A_using_statement_enters_no_try_statement()
    {
        string text = Generated();

        // A function with using statements and no try statement: a frame without a jmp_buf, no
        // setjmp, and locals that are not volatile.
        string deep = Function(text, "static void Program_Deep(cs2x_int32 levels)");
        Assert.Contains("    Handle* handle;\n", deep);
        Assert.Contains("        cs2x_using_frame frame;\n", deep);
        Assert.Contains("        frame.link.previous = cs2x_try_top;\n", deep);
        Assert.Contains("        frame.link.cleanup = Handle_Dispose_using;\n", deep);
        Assert.Contains("        frame.resource = (void*)handle;\n", deep);
        Assert.Contains("        cs2x_try_top = &frame.link;\n", deep);
        Assert.Contains("        cs2x_try_top = frame.link.previous;\n        Handle_Dispose(handle);\n", deep);
        Assert.DoesNotContain("setjmp", deep);
        Assert.DoesNotContain("volatile", deep);
        Assert.DoesNotContain("cs2x_try_frame", deep);

        // The whole function that tests the order of disposal, with thirteen using statements and declarations.
        string order = Function(text, "static void Program_Order(void)");
        Assert.Equal(13, Count(order, "cs2x_using_frame "));
        Assert.DoesNotContain("setjmp", order);
        Assert.DoesNotContain("volatile", order);

        // A try statement still has its frame, now marked as one.
        string exceptions = Function(text, "static void Program_Exceptions(void)");
        Assert.Contains("cs2x_try_frame frame;\n", exceptions);
        Assert.Contains(".link.cleanup = NULL;\n", exceptions);
        Assert.Contains("setjmp(frame.buffer)", exceptions);
        Assert.Contains("cs2x_using_frame ", exceptions);
    }

    [Fact]
    public void Dispose_is_called_directly_on_a_struct_and_on_a_sealed_class_and_nothing_is_boxed()
    {
        string text = Generated();

        // A struct: Dispose runs on the variable itself, through its address.
        string sum = Function(text, "static void Program_Sum(cs2x_int32 levels)");
        Assert.Contains("        frame.link.cleanup = Counter_Dispose_using;\n", sum);
        Assert.Contains("        frame.resource = (void*)&temp0;\n", sum);
        Assert.Contains("        Counter_Dispose(&temp0);\n", sum);
        Assert.DoesNotContain("__box", sum);
        Assert.DoesNotContain("cs2x_box", sum);
        Assert.DoesNotContain("->type", sum);

        // A sealed class and a new object: a direct call without a null test.
        string order = Function(text, "static void Program_Order(void)");
        Assert.Contains("        Handle_Dispose(a);\n", order);
        Assert.DoesNotContain("->type", order);
        Assert.DoesNotContain("!= NULL", order);
        Assert.DoesNotContain("__box", order);

        // A resource that may be null is tested first.
        string nulls = Function(text, "static void Program_Nulls(void)");
        Assert.Contains("if (none != NULL)\n", nulls);

        // A class that is not sealed: direct when its Dispose is not virtual, through the virtual
        // table when it is; an explicit interface implementation is called by its own name.
        string kinds = Function(text, "static void Program_Kinds(void)");
        Assert.Contains("Connection_Dispose(temp0);\n", kinds);
        Assert.Contains("((const struct Stream__vtable*)((const cs2x_object*)stream)->type)->Dispose(stream);\n", kinds);
        Assert.Contains("Hidden_System_IDisposable_Dispose(hidden);\n", kinds);
        Assert.Contains("Scope_Dispose(&scope);\n", kinds);
        Assert.DoesNotContain("__box", kinds);

        // A generic method and a method with an interface parameter are compiled once per type,
        // so they call the Dispose of that type.
        Assert.Contains("        Scope_Dispose(&temp0);\n", Function(text, "static void Program_Use_Scope(Scope resource)"));
        Assert.Contains("            Handle_Dispose(temp0);\n", Function(text, "static void Program_Close_Handle(Handle* resource)"));
        Assert.Contains("        Scope_Dispose(&temp0);\n", Function(text, "static void Program_Close_Scope(Scope resource)"));

        // No interface exists at run time: the program has no type or table for IDisposable.
        Assert.DoesNotContain("IDisposable__vt", text);
    }

    [Theory]
    [InlineData(COutputMode.SingleFile, "static ")]
    [InlineData(COutputMode.MultipleFiles, "")]
    public void The_function_the_runtime_calls_to_dispose_takes_the_resource_as_a_plain_pointer(COutputMode mode, string linkage)
    {
        string text = Generated(mode);

        // One per Dispose implementation, however many using statements use it.
        Assert.Equal(1, Count(text, $"\n{linkage}void Handle_Dispose_using(void* resource)\n{{\n    Handle_Dispose((Handle*)resource);\n}}\n"));
        Assert.Equal(1, Count(text, $"\n{linkage}void Scope_Dispose_using(void* resource)\n{{\n    Scope_Dispose((Scope*)resource);\n}}\n"));
        Assert.Equal(1, Count(text, $"\n{linkage}void Hidden_System_IDisposable_Dispose_using(void* resource)\n{{\n    Hidden_System_IDisposable_Dispose((Hidden*)resource);\n}}\n"));

        // A virtual Dispose is looked up in the object's table there as well.
        Assert.Equal(1, Count(text,
            $"\n{linkage}void Stream_Dispose_using_virtual(void* resource)\n{{\n    ((const struct Stream__vtable*)((const cs2x_object*)resource)->type)->Dispose((Stream*)resource);\n}}\n"));

        if (mode == COutputMode.MultipleFiles)
        {
            // They are in the file with main, and declared in the program's header.
            CCompileResult compiled = TestEnvironment.Transpile("Using", mode);
            string header = File.ReadAllText(Assert.Single(compiled.Emit!.HeaderFiles, path => !Path.GetFileName(path).StartsWith("cs2x_", StringComparison.Ordinal)));
            Assert.Contains("void Handle_Dispose_using(void* resource);", header);
            string main = File.ReadAllText(Assert.Single(compiled.Emit.SourceFiles, path => Path.GetFileName(path) == "Using_main.c"));
            Assert.Contains("void Handle_Dispose_using(void* resource)", main);
        }
    }

    [Fact]
    public void A_program_without_using_statements_has_none_of_it()
    {
        CCompileResult compiled = TestEnvironment.Transpile("Exceptions", COutputMode.SingleFile);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles)));

        // Only the runtime names the frame of a using statement: no function declares one, and
        // there is no function for cs2x_throw to call.
        Assert.DoesNotMatch(@"\n +cs2x_using_frame \w+;\n", text);
        Assert.DoesNotContain("_using(void* resource)", text);
        Assert.DoesNotContain(".link.cleanup = &", text);
        Assert.Contains("frame.link.cleanup = NULL;\n", text);
    }

    // ---- What is not supported --------------------------------------------------------------------

    private static ImmutableArray<Diagnostic> Analyze(string source)
    {
        // "await using" only compiles where the asynchronous types exist, which the CS2X core library
        // does not have; so the analyzer is shown the code against the .NET libraries instead.
        string[] platform = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        CSharpCompilation compilation = CSharpCompilation.Create(
            "Analyzed",
            new[] { CSharpSyntaxTree.ParseText(source) },
            platform.Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        Assert.Empty(compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        return compilation.WithAnalyzers(CAnalyzers.Create().ToImmutableArray()).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public void Await_using_is_rejected_and_using_is_not()
    {
        const string source = """
            using System;
            using System.Threading.Tasks;

            public sealed class Resource : IDisposable, IAsyncDisposable
            {
                public void Dispose() { }
                public ValueTask DisposeAsync() { return default; }
            }

            public static class Program
            {
                public static async Task Run()
                {
                    await using (Resource first = new Resource())
                    {
                    }
                    await using Resource second = new Resource();
                }

                public static void Plain()
                {
                    using (Resource first = new Resource())
                    {
                    }
                    using Resource second = new Resource();
                    using (first2())
                    {
                    }
                }

                private static Resource first2() { return new Resource(); }
            }
            """;

        ImmutableArray<Diagnostic> diagnostics = Analyze(source);

        // Each "await using" is reported at its "await", as async code (CS2X1001).
        int statement = source.IndexOf("await using (", StringComparison.Ordinal);
        int declaration = source.IndexOf("await using Resource", StringComparison.Ordinal);
        foreach (int position in new[] { statement, declaration })
        {
            Diagnostic diagnostic = Assert.Single(diagnostics, candidate => candidate.Location.SourceSpan.Start == position);
            Assert.Equal("CS2X1001", diagnostic.Id);
            Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
            Assert.Equal(5, diagnostic.Location.SourceSpan.Length);
            Assert.Equal("async and await are not supported by the CS2X C target", diagnostic.GetMessage());
        }

        // Nothing is reported inside the method that only has using statements and declarations.
        int plain = source.IndexOf("public static void Plain()", StringComparison.Ordinal);
        Assert.DoesNotContain(diagnostics, candidate => candidate.Location.SourceSpan.Start >= plain);

        // CS2X1013 no longer has anything to do with using.
        Assert.DoesNotContain(diagnostics, candidate => candidate.Id == "CS2X1013");
        Assert.Equal("'lock' statements are not supported", Rules.Lock.Title.ToString());
    }

    [Fact]
    public void Lock_is_still_rejected()
    {
        const string source = """
            public static class Program
            {
                public static void Run(object gate)
                {
                    lock (gate)
                    {
                    }
                }
            }
            """;

        Diagnostic diagnostic = Assert.Single(Analyze(source));
        Assert.Equal("CS2X1013", diagnostic.Id);
        Assert.Equal(source.IndexOf("lock (", StringComparison.Ordinal), diagnostic.Location.SourceSpan.Start);
        Assert.Equal("'lock' statements are not supported by the CS2X C target: there are no threads yet", diagnostic.GetMessage());
    }
}
