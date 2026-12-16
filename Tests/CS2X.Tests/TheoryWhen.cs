using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace CS2X.Tests;

/// <summary>
/// A theory that is part of a test run only when a static property of its class says so. When
/// the property is false the theory has no tests in that run at all: nothing is listed, run
/// or skipped. It is for the tests of the hosted platforms, which a run with BoehmGC has
/// nothing of (TestEnvironment.HostedInThisRun), and for the tests of GCC, which is a compiler
/// for Linux and not for Windows or macOS (TestEnvironment.GccInThisRun). A row for every build, each
/// of them skipped in such a run, is what this replaces.
/// </summary>
[XunitTestCaseDiscoverer(typeof(TheoryWhenDiscoverer))]
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class TheoryWhenAttribute : TheoryAttribute
{
    public TheoryWhenAttribute(string property, [CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
        : base(sourceFilePath, sourceLineNumber)
    {
        Property = property;
    }

    /// <summary>The name of a public static bool property of the test class, its own or inherited.</summary>
    public string Property { get; }
}

public sealed class TheoryWhenDiscoverer : TheoryDiscoverer
{
    public override ValueTask<IReadOnlyCollection<IXunitTestCase>> Discover(ITestFrameworkDiscoveryOptions discoveryOptions, IXunitTestMethod testMethod, IFactAttribute factAttribute)
    {
        var when = (TheoryWhenAttribute)factAttribute;
        Type type = testMethod.TestClass.Class;
        // The class itself first, then the classes it derives from: a class may give its own answer
        // under the name its base class uses (the tests of GCC, which are for Linux only).
        PropertyInfo? property = null;
        for (Type? declaring = type; declaring != null && property == null; declaring = declaring.BaseType)
        {
            property = declaring.GetProperty(when.Property, BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        }
        if (property == null) throw new InvalidOperationException($"{type.Name} has no public static property '{when.Property}'.");
        if (!(bool)property.GetValue(null)!) return new ValueTask<IReadOnlyCollection<IXunitTestCase>>(Array.Empty<IXunitTestCase>());
        return base.Discover(discoveryOptions, testMethod, factAttribute);
    }
}

/// <summary>
/// A row of a theory for GCC: "gcc" and the values that follow it. The row is run only where
/// GCC is a compiler CS2X builds with (TestEnvironment.GccInThisRun); on Windows and on macOS
/// it is skipped with that reason. It cannot be left out there: xUnit fails a whole theory, with the rows of
/// its other attributes, when the first data attribute it reads has no row.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class GccDataAttribute : DataAttribute
{
    public const string OnlyOnLinux = "GCC is a compiler for Linux and not for Windows or macOS.";

    private readonly object?[] _row;

    public GccDataAttribute(params object?[] values)
    {
        _row = new object?[] { "gcc" }.Concat(values ?? new object?[] { null }).ToArray();
    }

    public override ValueTask<IReadOnlyCollection<ITheoryDataRow>> GetData(MethodInfo testMethod, DisposalTracker disposalTracker)
    {
        var row = new TheoryDataRow(_row);
        if (!TestEnvironment.GccInThisRun) row.Skip = OnlyOnLinux;
        return new ValueTask<IReadOnlyCollection<ITheoryDataRow>>(new ITheoryDataRow[] { row });
    }

    public override bool SupportsDiscoveryEnumeration() => true;
}
