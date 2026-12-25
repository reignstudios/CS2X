// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;

// Every method of the x64 intrinsics classes (System.Runtime.Intrinsics.X86): each is called twice, and the
// number made of its results is held to the one .NET computed for the same calls (Expected.cs). The program
// is a plain .NET program too: built with RECORD defined, on a processor that has the sets, it prints the
// numbers Expected.cs is made of. A class the build does not have is not called.

public static class Program
{
    public static int Main()
    {
        if (System.Runtime.Intrinsics.X86.Sse2.IsSupported) Data.Init();
        AesTests.Run();
        AvxTests.Run();
        Avx2Tests.Run();
        Avx512BWTests.Run();
        Avx512CDTests.Run();
        Avx512DQTests.Run();
        Avx512FTests.Run();
        Avx512VbmiTests.Run();
        Avx512Vbmi2Tests.Run();
        AvxVnniTests.Run();
        AvxVnniInt16Tests.Run();
        AvxVnniInt8Tests.Run();
        Bmi1Tests.Run();
        Bmi2Tests.Run();
        FmaTests.Run();
        GfniTests.Run();
        LzcntTests.Run();
        PclmulqdqTests.Run();
        PopcntTests.Run();
        SseTests.Run();
        Sse2Tests.Run();
        Sse3Tests.Run();
        Sse41Tests.Run();
        Sse42Tests.Run();
        Ssse3Tests.Run();
        X86BaseTests.Run();
        X86SerializeTests.Run();
#if !RECORD
        Console.WriteLine(Check.Failed == 0 ? "done" : "FAILED");
#endif
        return Check.Failed == 0 ? 0 : 1;
    }
}
