using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace CS2X.Tests;

/// <summary>
/// A theory that is part of a test run only when a static property of its class says so. When
/// the property is false the theory has no tests in that run at all: nothing is listed, run
/// or skipped. It is for the tests of a platform a run with BoehmGC has nothing of
/// (TestEnvironment.TestedInThisRun); a theory whose data is empty is otherwise a failure, and
/// a row for every build that is then skipped is what this replaces.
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
        PropertyInfo property = type.GetProperty(when.Property, BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            ?? throw new InvalidOperationException($"{type.Name} has no public static property '{when.Property}'.");
        if (!(bool)property.GetValue(null)!) return new ValueTask<IReadOnlyCollection<IXunitTestCase>>(Array.Empty<IXunitTestCase>());
        return base.Discover(discoveryOptions, testMethod, factAttribute);
    }
}
