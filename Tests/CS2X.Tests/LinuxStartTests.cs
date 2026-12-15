using CS2X.Core.Platforms;
using CS2X.Core.Tools;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A program for Linux asks the system what it runs on before it does anything else, and ends
/// where that is not what it was built for (cs2x_require_own_processor in cs2x_runtime.c): on
/// another kind of processor, and on a system that says it is not Linux. The test runs on x64,
/// on ARM64 and on 64-bit RISC-V, each with the names its own kernel gives.
///
/// This machine has one system and one processor, and nothing here runs a program under the
/// emulation of another (AGENTS.md, "Targets and Platforms"). So the program is told the
/// answer: a library that is loaded before the C library (LD_PRELOAD, for the started program
/// only) has a uname of its own, which says what two environment variables of the test name.
/// The program, its check and its exit are the real ones.
/// </summary>
public sealed class LinuxStartTests
{
    private const string Told =
        "#include <stdlib.h>\n" +
        "#include <string.h>\n" +
        "#include <sys/utsname.h>\n" +
        "\n" +
        "int uname(struct utsname* said)\n" +
        "{\n" +
        "    const char* system = getenv(\"CS2X_TEST_UNAME_SYSTEM\");\n" +
        "    const char* machine = getenv(\"CS2X_TEST_UNAME_MACHINE\");\n" +
        "    memset(said, 0, sizeof(*said));\n" +
        "    strcpy(said->sysname, system != NULL ? system : \"\");\n" +
        "    strcpy(said->machine, machine != NULL ? machine : \"\");\n" +
        "    return 0;\n" +
        "}\n";

    [Theory]
    [InlineData("clang")]
    [GccData]
    public void A_program_for_Linux_ends_at_once_where_it_was_not_built_for(string compiler)
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "Needs Linux to run a program built for it.");
        CpuArchitecture? processor = TestEnvironment.MachineProcessor;
        Assert.SkipUnless(processor is CpuArchitecture.X64 or CpuArchitecture.Arm64 or CpuArchitecture.RiscV64, "The names a 64-bit Linux gives its processor are what this test tells the program.");
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, "start-" + compiler);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.True(compiled.Emit!.PlatformSettings.ChecksProcessorAtStart);
        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        string folder = Path.GetDirectoryName(built.ExecutablePath!)!;
        string source = Path.Combine(folder, "told.c");
        string library = Path.Combine(folder, "told.so");
        File.WriteAllText(source, Told);
        ProcessResult made = ProcessRunner.Run(toolchain!.CompilerPath, new[] { "-shared", "-fPIC", source, "-o", library }, environment: toolchain.Environment, timeout: TimeSpan.FromMinutes(2));
        Assert.True(made.ExitCode == 0, "Building the library failed:\n" + made.Output);

        // What "uname -m" says on each, and what it says to a program that asked for the 32-bit name ("setarch linux32").
        bool x64 = processor == CpuArchitecture.X64;
        string own = x64 ? "x86_64" : processor == CpuArchitecture.Arm64 ? "aarch64" : "riscv64";
        string ownIn32Bits = x64 ? "i686" : processor == CpuArchitecture.Arm64 ? "armv8l" : "riscv";
        string other = x64 ? "aarch64" : "x86_64";
        CpuArchitecture otherProcessor = x64 ? CpuArchitecture.Arm64 : CpuArchitecture.X64;
        string expected = TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default);

        ProcessResult Start(string system, string machine)
        {
            var environment = new Dictionary<string, string> { ["LD_PRELOAD"] = library, ["CS2X_TEST_UNAME_SYSTEM"] = system, ["CS2X_TEST_UNAME_MACHINE"] = machine };
            ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), environment: environment, timeout: TimeSpan.FromMinutes(2));
            Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
            return run;
        }

        void Runs(string system, string machine)
        {
            ProcessResult run = Start(system, machine);
            Assert.Equal("", run.StandardError);
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal(0, run.ExitCode);
        }

        void Ends(string system, string machine, string said)
        {
            ProcessResult run = Start(system, machine);
            Assert.Equal("", run.StandardOutput);
            Assert.Equal(said, TestEnvironment.NormalizeNewlines(run.StandardError));
            Assert.Equal(CPlatformSettings.WrongSystemExitCode, run.ExitCode);
        }

        // Its own system and processor. A kernel that was told to name the 32-bit form of its processor ("setarch") still has that processor.
        Runs("Linux", own);
        Runs("Linux", ownIn32Bits);

        // Another kind of processor, with a name and without one. The 32-bit name of another processor is not this one's.
        string built64 = x64 ? "x64" : processor == CpuArchitecture.Arm64 ? "ARM64" : "64-bit RISC-V";
        Ends("Linux", other, TestEnvironment.WrongProcessorMessage(processor!.Value, otherProcessor));
        if (processor != CpuArchitecture.RiscV64) Ends("Linux", "riscv64", TestEnvironment.WrongProcessorMessage(processor.Value, CpuArchitecture.RiscV64));
        foreach (string unnamed in new[] { "ppc64le", processor == CpuArchitecture.RiscV64 ? "armv8l" : "riscv" })
        {
            Ends("Linux", unnamed,
                $"CS2X: this program was built for {built64} processors and this machine has another kind of processor. " +
                "A CS2X program runs only on the kind of processor it was built for. " +
                $"Build it for this machine (cs2x --platform), or run it on a machine with {built64} processors.\n");
        }

        // Another system, whatever its processor.
        Ends("FreeBSD", own,
            "CS2X: this program was built for Linux and this system is FreeBSD. A CS2X program runs only on the system it was built for. " +
            "Build it for this system (cs2x --platform), or run it on Linux.\n");

        // And without the library, on the machine as it is.
        ProcessResult plain = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(plain.StandardOutput));
        Assert.Equal(0, plain.ExitCode);
    }
}
