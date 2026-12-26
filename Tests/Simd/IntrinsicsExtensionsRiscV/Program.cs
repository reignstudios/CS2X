// Written by the generator of the intrinsics classes (see Extensions/RiscV/*.cs of the core library).
using System;

// Every method of the classes of System.Runtime.Intrinsics.Extensions.RiscV (the bit manipulation extensions of
// RISC-V, which .NET has no class for): each is called four times, and the number made of its results is held to
// the one recorded for the same calls on a processor that has the instructions (Expected.cs). .NET cannot record
// them, so the numbers come from these files built by IL2X with RECORD defined, which has the same classes. A
// class the build does not have is not called.

public static class Program
{
    public static int Main()
    {
        ZbaTests.Run();
        ZbbTests.Run();
        ZbcTests.Run();
        ZbsTests.Run();
#if !RECORD
        Console.WriteLine(Check.Failed == 0 ? "done" : "FAILED");
#endif
        return Check.Failed == 0 ? 0 : 1;
    }
}
