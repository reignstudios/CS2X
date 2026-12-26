using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CS2X.Core.Projects;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The library System.Runtime.Intrinsics.Extensions (CS2X.Libraries): the classes of the core
/// library's System.Runtime.Intrinsics.Extensions namespaces for a program on .NET, where
/// IsSupported is false and every method throws. Its files are written from the classes of the
/// core library, so a class or a method that is added there and not here is a program that
/// builds with CS2X and not for .NET: these tests hold the two to each other. That the library
/// itself builds for .NET is part of building the solution.
/// </summary>
public sealed class ExtensionsLibraryTests
{
    private static string CoreLibrary => Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C", "System", "Runtime", "Intrinsics", "Extensions");

    private static string Library => Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.Libraries", ProjectLoader.ExtensionsLibrary);

    public static IEnumerable<TheoryDataRow<string>> Classes()
    {
        foreach (string file in Directory.GetFiles(CoreLibrary, "*.cs", SearchOption.AllDirectories).OrderBy(file => file, StringComparer.Ordinal))
        {
            yield return new TheoryDataRow<string>(Path.GetRelativePath(CoreLibrary, file).Replace('\\', '/'));
        }
    }

    /// <summary>
    /// The public members of the classes of a file, one line each: the class with the classes it
    /// is inside, and for a method what it returns, its name and its parameters as they are
    /// written, attributes included. Base classes and "new" are left out: the classes of the
    /// library have no base, since the constructors of the classes of .NET are internal.
    /// </summary>
    private static List<string> Members(string file)
    {
        var lines = new List<string>();
        CompilationUnitSyntax root = (CompilationUnitSyntax)CSharpSyntaxTree.ParseText(File.ReadAllText(file)).GetRoot();
        foreach (ClassDeclarationSyntax type in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            if (!type.Modifiers.Any(SyntaxKind.PublicKeyword)) continue;
            string name = string.Join(".", type.AncestorsAndSelf().OfType<ClassDeclarationSyntax>().Reverse().Select(part => part.Identifier.Text));
            string space = string.Join(".", type.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(part => part.Name.ToString()));
            Assert.True(type.Modifiers.Any(SyntaxKind.AbstractKeyword), $"{name} is not abstract.");
            lines.Add($"class {space}.{name}");
            foreach (MemberDeclarationSyntax member in type.Members)
            {
                if (!member.Modifiers.Any(SyntaxKind.PublicKeyword)) continue;
                switch (member)
                {
                    case MethodDeclarationSyntax method:
                        Assert.True(method.Modifiers.Any(SyntaxKind.StaticKeyword), $"{name}.{method.Identifier.Text} is not static.");
                        lines.Add($"{name}: {method.ReturnType.NormalizeWhitespace()} {method.Identifier.Text}{method.TypeParameterList}{method.ParameterList.NormalizeWhitespace()}");
                        break;
                    case PropertyDeclarationSyntax property:
                        Assert.True(property.Modifiers.Any(SyntaxKind.StaticKeyword), $"{name}.{property.Identifier.Text} is not static.");
                        lines.Add($"{name}: {property.Type.NormalizeWhitespace()} {property.Identifier.Text}");
                        break;
                    case ClassDeclarationSyntax:
                        break;
                    default:
                        Assert.Fail($"{name} has a public member that is neither a method, a property nor a class: {member.Kind()}.");
                        break;
                }
            }
        }
        lines.Sort(StringComparer.Ordinal);
        return lines;
    }

    [Theory]
    [MemberData(nameof(Classes))]
    public void The_library_has_the_class_with_every_public_member_of_the_core_library(string file)
    {
        string library = Path.Combine(Library, file.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(library), $"The library has no file '{file}': the class is in the core library only.");
        List<string> expected = Members(Path.Combine(CoreLibrary, file.Replace('/', Path.DirectorySeparatorChar)));
        Assert.NotEmpty(expected);
        Assert.Equal(expected, Members(library));

        // Nothing of the library is supported, and nothing of it computes.
        string text = File.ReadAllText(library);
        Assert.DoesNotContain("extern", text);
        Assert.DoesNotContain("IsSupported => true", text);
        Assert.Contains("public static bool IsSupported => false;", text);
    }

    [Fact]
    public void The_library_has_no_class_the_core_library_does_not_have()
    {
        string[] Files(string directory) => Directory.GetFiles(directory, "*.cs", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(directory, file).Replace('\\', '/'))
            .Where(file => !file.StartsWith("obj/", StringComparison.Ordinal) && !file.StartsWith("bin/", StringComparison.Ordinal))
            .OrderBy(file => file, StringComparer.Ordinal).ToArray();
        Assert.Equal(Files(CoreLibrary), Files(Library));
    }

    /// <summary>
    /// A program that references the library is compiled with the classes of the core library:
    /// CS2X does not load a referenced project of that name, whose classes would be there twice.
    /// </summary>
    [Fact]
    public void A_project_that_references_the_library_gets_the_classes_of_the_core_library()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "extensions-library-reference");
        Directory.CreateDirectory(directory);
        string project = Path.Combine(directory, "Uses.csproj");
        string library = Path.Combine(Library, ProjectLoader.ExtensionsLibrary + ".csproj");
        Assert.True(File.Exists(library));
        File.WriteAllText(project,
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n" +
            "  <PropertyGroup><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup>\n" +
            "  <ItemGroup>\n" +
            $"    <ProjectReference Include=\"{library}\" />\n" +
            $"    <ProjectReference Include=\"{TestEnvironment.CoreLibProject}\" />\n" +
            "  </ItemGroup>\n" +
            "</Project>\n");

        ProjectInfo loaded = ProjectLoader.Load(project);
        Assert.Equal(new[] { "CS2X.CoreLib.C" }, loaded.References.Select(reference => reference.Name));
    }
}
