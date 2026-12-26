// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;

// Every method of the classes of System.Runtime.Intrinsics.Extensions.Arm (the instruction sets of ARM64 .NET has
// no class for): each is called twice, and the number made of its results is held to the one recorded for the
// same calls on a processor that has the instructions (Expected.cs). .NET cannot record them, so the numbers
// come from these files built by IL2X with RECORD defined, which has the same classes. A class the build does
// not have is not called.

public static class Program
{
    public static int Main()
    {
        if (System.Runtime.Intrinsics.Arm.AdvSimd.Arm64.IsSupported) Data.Init();
        HalfConvertTests.Run();
        Fp16Tests.Run();
        Fp16FmlTests.Run();
        Bf16Tests.Run();
        I8mmTests.Run();
        FcmaTests.Run();
        JscvtTests.Run();
        FrinttsTests.Run();
        LutTests.Run();
        FaminmaxTests.Run();
        Sha512Tests.Run();
        Sm3Tests.Run();
        SveAesTests.Run();
        SvePmull128Tests.Run();
        SveBitpermTests.Run();
        SveI8mmTests.Run();
        SveBf16Tests.Run();
        SmeTests.Run();
        SmeF64f64Tests.Run();
#if !RECORD
        Console.WriteLine(Check.Failed == 0 ? "done" : "FAILED");
#endif
        return Check.Failed == 0 ? 0 : 1;
    }
}
