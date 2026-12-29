using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The source the core libraries of the shader targets share (AGENTS.md, "Code shared between
/// targets"): CS2X.CoreLib.HLSL, CS2X.CoreLib.GLSL and CS2X.CoreLib.Metal compile the folder
/// CS2X.CoreLib.Shaders, in which a declaration says what it is in each language side by side,
/// [Hlsl("lerp"), Glsl("mix"), Msl("mix")], or [Native("abs")] where every language has one
/// text for it. A build reads the attribute of its own language and [Native] where there is
/// none, in the core library and in a shader project alike.
///
/// That the three libraries are what they were before they shared their source is not tested
/// here: every test of the three targets that reads a shader they wrote does that.
/// </summary>
public sealed class ShaderCoreLibraryTests
{
    private static readonly string SharedDirectory = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.Shaders");

    /// <summary>A shader core library: its folder, the symbol of its language and the attribute a build for it reads.</summary>
    public static IEnumerable<TheoryDataRow<string, string, string>> Libraries()
    {
        yield return new TheoryDataRow<string, string, string>("CS2X.CoreLib.HLSL", "CS2X_HLSL", "Hlsl");
        yield return new TheoryDataRow<string, string, string>("CS2X.CoreLib.GLSL", "CS2X_GLSL", "Glsl");
        yield return new TheoryDataRow<string, string, string>("CS2X.CoreLib.Metal", "CS2X_METAL", "Msl");
    }

    [Theory]
    [MemberData(nameof(Libraries))]
    public void A_shader_core_library_compiles_the_shared_folder(string library, string symbol, string attribute)
    {
        Assert.NotEmpty(attribute);
        string project = File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, library, library + ".csproj"));
        Assert.Contains(@"<Compile Include=""..\CS2X.CoreLib.Shaders\**\*.cs""", project);
        // The symbol of the language, and the one that says the members are extern declarations.
        Assert.Contains($"<DefineConstants>$(DefineConstants);{symbol};CS2X_SHADER</DefineConstants>", project);

        // The folder is source and no project, and it has the files every shader needs.
        Assert.Empty(Directory.GetFiles(SharedDirectory, "*.csproj", SearchOption.AllDirectories));
        foreach (string file in new[] { "CS2X/Attributes.cs", "CS2X/Shader.cs", "CS2X/Vectors.cs", "CS2X/Matrices.cs", "CS2X/Intrinsics.cs", "CS2X/Textures.cs", "System/System.cs" })
        {
            Assert.True(File.Exists(Path.Combine(SharedDirectory, file)), $"CS2X.CoreLib.Shaders has no {file}.");
        }
    }

    private static bool Names(SyntaxList<AttributeListSyntax> lists, string attribute)
    {
        return lists.SelectMany(list => list.Attributes).Any(each => each.Name.ToString() is var name && (name == attribute || name == "Native"));
    }

    private static bool NamesAny(SyntaxList<AttributeListSyntax> lists)
    {
        return lists.SelectMany(list => list.Attributes).Any(each => each.Name.ToString() is "Native" or "Hlsl" or "Glsl" or "Msl");
    }

    /// <summary>
    /// The analyzers do not check a core library, so this does: in the shared source read as one
    /// language (its symbol and CS2X_SHADER), every extern member has a name for that language,
    /// its own attribute or [Native], and so has every type and field that is named for any
    /// language. A member a language does not have at all is inside "#if" of its symbol and is
    /// not there to be read. The one type that needs no name is a struct with fields that one
    /// language has itself (RayDesc of HLSL): a language without a name for it declares the
    /// struct, as it declares a struct of a program.
    /// </summary>
    [Theory]
    [MemberData(nameof(Libraries))]
    public void Every_extern_declaration_of_the_shared_source_has_a_name_in_each_language(string library, string symbol, string attribute)
    {
        Assert.NotEmpty(library);
        var options = new CSharpParseOptions(LanguageVersion.Latest, preprocessorSymbols: new[] { symbol, "CS2X_SHADER" });
        var missing = new List<string>();
        int externs = 0;
        foreach (string file in Directory.GetFiles(Path.Combine(SharedDirectory, "CS2X"), "*.cs"))
        {
            SyntaxNode root = CSharpSyntaxTree.ParseText(File.ReadAllText(file), options, file, cancellationToken: TestContext.Current.CancellationToken).GetRoot(TestContext.Current.CancellationToken);
            foreach (MemberDeclarationSyntax member in root.DescendantNodes().OfType<MemberDeclarationSyntax>())
            {
                string place = $"{Path.GetFileName(file)}({member.GetLocation().GetLineSpan().StartLinePosition.Line + 1})";
                bool isExtern = member.Modifiers.Any(SyntaxKind.ExternKeyword);
                if (isExtern)
                {
                    externs++;
                    if (!Names(member.AttributeLists, attribute)) missing.Add(place + ": extern member");
                }
                else if (member is TypeDeclarationSyntax or FieldDeclarationSyntax && NamesAny(member.AttributeLists) && !Names(member.AttributeLists, attribute))
                {
                    bool declared = member is StructDeclarationSyntax type && type.Members.OfType<FieldDeclarationSyntax>().Any(field => !field.Modifiers.Any(SyntaxKind.StaticKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword));
                    if (!declared) missing.Add(place + ": type or field");
                }
            }
        }
        Assert.True(externs > 3000, $"Only {externs} extern members were read: the symbol CS2X_SHADER no longer selects the extern declarations.");
        Assert.True(missing.Count == 0, $"Without [{attribute}] and without [Native]:\n" + string.Join("\n", missing.Take(40)));
    }

    // ---- A shader project that names its own members for each language ----------------------------

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void HLSL_reads_the_name_for_HLSL_and_the_name_for_every_language(string standard)
    {
        // Names.Fraction is [Hlsl("frac"), Glsl("fract"), Msl("fract")], Names.Smooth [Native("smoothstep")], and
        // Names.Whole [Native("floor"), Glsl("ceil")]: floor in every language but GLSL.
        string source = HlslTestEnvironment.Source("NativeNames", "Named", standard);
        Assert.Contains("float4 shade = float4(1.0, 0.5, 0.25, 1.0);", source);
        Assert.Contains("shade.a = frac(input.UV.x) + floor(input.UV.y);", source);
        Assert.Contains("float edge = smoothstep(0.25, 0.75, input.UV.x);", source);
        Assert.Contains("shade.rgb = shade.rgb * edge;", source);
        Assert.DoesNotContain("fract", source);
        Assert.DoesNotContain("ceil", source);
        Assert.DoesNotContain("vec4", source);
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void HLSL_compiles_what_a_project_names_for_HLSL(string standard)
    {
        HlslTestEnvironment.SkipWithoutCompiler(standard);
        HlslBuildResult built = HlslTestEnvironment.Build("NativeNames", standard);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Empty(built.Diagnostics);
    }

    [Theory]
    [InlineData("glsl-1.10")]
    [InlineData("glsl-3.30")]
    [InlineData("glsl-es-1.00")]
    [InlineData("glsl-es-3.00")]
    public void GLSL_reads_the_name_for_GLSL_before_the_name_for_every_language(string version)
    {
        string source = GlslTestEnvironment.Source("NativeNames", "Named", ShaderStage.Pixel, version);
        Assert.Contains("vec4 shade = vec4(1.0, 0.5, 0.25, 1.0);", source);
        Assert.Contains("shade.w = fract(input_.UV.x) + ceil(input_.UV.y);", source);
        Assert.Contains("float edge = smoothstep(0.25, 0.75, input_.UV.x);", source);
        Assert.Contains("shade.rgb = shade.rgb * edge;", source);
        Assert.DoesNotContain("frac(", source);
        Assert.DoesNotContain("floor", source);
        Assert.DoesNotContain("float4", source);
    }

    [Theory]
    [InlineData("msl-1.1")]
    [InlineData("msl-2.3")]
    [InlineData("msl-4.1")]
    public void Metal_reads_the_name_for_MSL_and_the_name_for_every_language(string version)
    {
        string source = MetalTestEnvironment.Source("NativeNames", "Named", ShaderStage.Pixel, version);
        Assert.Contains("float4 shade = float4(1.0f, 0.5f, 0.25f, 1.0f);", source);
        Assert.Contains("shade.a = fract(input.UV.x) + floor(input.UV.y);", source);
        Assert.Contains("float edge = smoothstep(0.25f, 0.75f, input.UV.x);", source);
        Assert.Contains("shade.rgb = shade.rgb * edge;", source);
        Assert.DoesNotContain("frac(", source);
        Assert.DoesNotContain("ceil", source);
        Assert.DoesNotContain("vec4", source);
    }

    /// <summary>
    /// A member that says what it is in GLSL and in the Metal Shading Language alone has no name
    /// in HLSL. (The project is one of Tests/Shaders/Diagnostics, so HlslTargetTests also holds
    /// it to its marked lines; the tests of GLSL and of Metal have their own project.)
    /// </summary>
    [Fact]
    public void HLSL_says_which_attributes_would_name_a_member()
    {
        HlslCompileResult result = HlslTestEnvironment.Transpile("Diagnostics/NativeNames", HlslTestEnvironment.StandardName);
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1040" && diagnostic.Message.Contains(
            "'Names.Other(float)' is extern and has neither a [CS2X.Hlsl(\"...\")] nor a [CS2X.Native(\"...\")] attribute, so the CS2X HLSL target has nothing to write for it: name what it is in HLSL with [CS2X.Hlsl], or in every shader language with [CS2X.Native], or give it a body", StringComparison.Ordinal));
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.IsError && diagnostic.Id == "CS2X1041" && diagnostic.Message.Contains(
            "give the type a [CS2X.Hlsl(\"...\")] or a [CS2X.Native(\"...\")] attribute that names what it is in HLSL", StringComparison.Ordinal));
    }
}
