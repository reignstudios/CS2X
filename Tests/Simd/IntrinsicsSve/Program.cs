// Written by the generator of the intrinsics classes (see Arm/Sve*.cs of the core library).
using System;

// Every method of the SVE intrinsics classes (Sve, Sve2, SveSha3 and SveSm4 of System.Runtime.Intrinsics.Arm):
// each is called twice, and the number made of its results is held to the one .NET computed for the same calls
// (Expected.cs). The program is a plain .NET program too: built with RECORD defined, on a processor that has
// the sets, it prints the numbers Expected.cs is made of. A class the build does not have is not called.

public static class Program
{
    public static int Main()
    {
        if (System.Runtime.Intrinsics.Arm.AdvSimd.Arm64.IsSupported) Data.Init();
        SveTests.Run();
        Sve2Tests.Run();
        SveSha3Tests.Run();
        SveSm4Tests.Run();
#if !RECORD
        Console.WriteLine(Check.Failed == 0 ? "done" : "FAILED");
#endif
        return Check.Failed == 0 ? 0 : 1;
    }
}
