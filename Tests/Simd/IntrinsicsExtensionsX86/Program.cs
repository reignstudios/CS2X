// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;

// Every method of the classes of System.Runtime.Intrinsics.Extensions.X86 (the instruction sets of x64 .NET has
// no class for): each is called twice, and the number made of its results is held to the one recorded for the
// same calls on a processor that has the instructions (Expected.cs). .NET cannot record them, so the numbers
// come from these files built by IL2X with RECORD defined, which has the same classes. A class the build does
// not have is not called.

public static class Program
{
    public static int Main()
    {
        if (System.Runtime.Intrinsics.X86.Sse2.IsSupported) Data.Init();
        Avx512Bf16Tests.Run();
        Avx512BitalgTests.Run();
        Avx512IfmaTests.Run();
        Avx512Vp2intersectTests.Run();
        Avx512VpopcntdqTests.Run();
        AvxIfmaTests.Run();
        AvxNeConvertTests.Run();
        F16cTests.Run();
        ShaTests.Run();
        Sha512Tests.Run();
        Sm3Tests.Run();
        Sm4Tests.Run();
        VaesTests.Run();
#if !RECORD
        Console.WriteLine(Check.Failed == 0 ? "done" : "FAILED");
#endif
        return Check.Failed == 0 ? 0 : 1;
    }
}
