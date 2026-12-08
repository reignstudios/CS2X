using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Verifies that no test program gets through a default build by way of undefined behaviour.
///
/// CS2X builds without run-time checks by default, so a program that uses a null reference, an
/// index out of range, a wrong cast, a division by zero or a bad library argument is undefined
/// there, and could still happen to print the expected text. A program that does such a thing on
/// purpose must say so in required-options.txt, and the tests then never build it without those
/// options.
///
/// This test makes the list trustworthy. It builds every program with all checks on and with
/// CS2X_AUDIT_CHECKS defined, which makes the runtime name the option of every check that fails
/// (cs2x_runtime.h), runs it, and compares:
///
///   - every option whose check failed must be listed in required-options.txt, or change the
///     program's output in a declared way (an expected.&lt;option&gt;.txt file);
///   - every listed option must have had a failing check, so the lists stay minimal;
///   - stack nulling is never required: no check depends on it.
///
/// Which checks fail is a property of the program, not of the C compiler, so one compiler is enough.
/// </summary>
public sealed class CheckAuditTests
{
    public const string AuditDefine = "CS2X_AUDIT_CHECKS";
    private const string Marker = "CS2X check failed: ";

    public static IEnumerable<TheoryDataRow<string>> Programs()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>("Apps/" + app);
        foreach (string program in OptionAppTests.OptionPrograms()) yield return new TheoryDataRow<string>(program);
    }

    [Theory]
    [MemberData(nameof(Programs))]
    public void A_program_requires_exactly_the_checks_that_fail_when_it_runs(string program)
    {
        CToolchain? toolchain = CToolchainLocator.FindAll().FirstOrDefault();
        Assert.SkipWhen(toolchain == null, "No C compiler was found on this machine.");

        // Its own output folder, because the C is compiled with one more macro than the emitter asked for.
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Checks, variant: "audit");
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        lock (compiled.Emit!.Defines)
        {
            if (!compiled.Emit.Defines.Contains(AuditDefine)) compiled.Emit.Defines.Add(AuditDefine);
        }

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain!);
        Assert.True(built.Success, $"Building with {toolchain!.Name} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, BuildOptions.Checks), TestEnvironment.NormalizeNewlines(run.StandardOutput));

        BuildOptions failed = BuildOptions.FromArguments(TestEnvironment.NormalizeNewlines(run.StandardError)
            .Split('\n')
            .Where(line => line.StartsWith(Marker, StringComparison.Ordinal))
            .Select(line => line.Substring(Marker.Length).Trim())
            .Distinct());
        BuildOptions required = TestEnvironment.RequiredOptions(program);
        BuildOptions declared = required.With(TestEnvironment.OutputChangingOptions(program));

        Assert.True(failed.IsSubsetOf(declared),
            $"{program} fails checks of [{failed}] when it runs but only declares [{declared}]. "
            + $"Add the missing options to {TestEnvironment.RequiredOptionsFile}: without them the program is undefined behaviour in a default build.");
        Assert.True(required.IsSubsetOf(failed),
            $"{program} requires [{required}] in {TestEnvironment.RequiredOptionsFile}, but only checks of [{failed}] fail when it runs. Remove what is not needed.");
        Assert.False(required.StackNulling, $"{program} requires --stack-nulling, which no program can depend on.");
    }
}
