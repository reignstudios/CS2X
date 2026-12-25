// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;

// Every method of the ARM64 intrinsics classes (System.Runtime.Intrinsics.Arm): each is called twice, and the
// number made of its results is held to the one .NET computed for the same calls (Expected.cs). The program
// is a plain .NET program too: built with RECORD defined, on a processor that has the sets, it prints the
// numbers Expected.cs is made of. A class the build does not have is not called.

public static class Program
{
    public static int Main()
    {
        if (System.Runtime.Intrinsics.Arm.AdvSimd.Arm64.IsSupported) Data.Init();
        ArmBaseTests.Run();
        AdvSimdTests.Run();
        AesTests.Run();
        Crc32Tests.Run();
        DpTests.Run();
        RdmTests.Run();
        Sha1Tests.Run();
        Sha256Tests.Run();
        Sha3Tests.Run();
        Sm4Tests.Run();
#if !RECORD
        Console.WriteLine(Check.Failed == 0 ? "done" : "FAILED");
#endif
        return Check.Failed == 0 ? 0 : 1;
    }
}
