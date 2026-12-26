// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class AvxNeConvertTests
{
    public static void Run()
    {
        Check.Begin("AvxNeConvert", AvxNeConvert.IsSupported);
        if (AvxNeConvert.IsSupported)
        {
            M58();
            M59();
            M60();
            M61();
            M62();
            M63();
            M64();
            M65();
            M66();
            M67();
            M68();
            M69();
            M70();
            M71();
        }
        Check.End(14);
    }

    private static void M58()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[3]) hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector128Single(Data.U16[3]));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[14]) hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector128Single(Data.U16[14]));
#endif
        Check.Result(58, "AvxNeConvert.BroadcastBFloat16ToVector128Single(ushort)", hash);
    }

    private static void M59()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[3]) hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector128Single(Data.U16[3]));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[14]) hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector128Single(Data.U16[14]));
#endif
        Check.Result(59, "AvxNeConvert.BroadcastHalfToVector128Single(ushort)", hash);
    }

    private static void M60()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector128Single(In.V128u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector128Single(In.V128u16(11)));
#endif
        Check.Result(60, "AvxNeConvert.ConvertEvenBFloat16ToVector128Single(Vector128<ushort>)", hash);
    }

    private static void M61()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector128Single(In.V128u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector128Single(In.V128u16(11)));
#endif
        Check.Result(61, "AvxNeConvert.ConvertOddBFloat16ToVector128Single(Vector128<ushort>)", hash);
    }

    private static void M62()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector128Single(In.V128u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector128Single(In.V128u16(11)));
#endif
        Check.Result(62, "AvxNeConvert.ConvertEvenHalfToVector128Single(Vector128<ushort>)", hash);
    }

    private static void M63()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector128Single(In.V128u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector128Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector128Single(In.V128u16(11)));
#endif
        Check.Result(63, "AvxNeConvert.ConvertOddHalfToVector128Single(Vector128<ushort>)", hash);
    }

    private static void M64()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxNeConvert.ConvertToBFloat16(In.V128f32(0)));
        hash = Hash.Add(hash, AvxNeConvert.ConvertToBFloat16(In.V128f32(11)));
        Check.Result(64, "AvxNeConvert.ConvertToBFloat16(Vector128<float>)", hash);
    }

    private static void M65()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[3]) hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector256Single(Data.U16[3]));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[14]) hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastBFloat16ToVector256Single(Data.U16[14]));
#endif
        Check.Result(65, "AvxNeConvert.BroadcastBFloat16ToVector256Single(ushort)", hash);
    }

    private static void M66()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[3]) hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector256Single(Data.U16[3]));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[14]) hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.BroadcastHalfToVector256Single(Data.U16[14]));
#endif
        Check.Result(66, "AvxNeConvert.BroadcastHalfToVector256Single(ushort)", hash);
    }

    private static void M67()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector256Single(In.V256u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenBFloat16ToVector256Single(In.V256u16(11)));
#endif
        Check.Result(67, "AvxNeConvert.ConvertEvenBFloat16ToVector256Single(Vector256<ushort>)", hash);
    }

    private static void M68()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector256Single(In.V256u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddBFloat16ToVector256Single(In.V256u16(11)));
#endif
        Check.Result(68, "AvxNeConvert.ConvertOddBFloat16ToVector256Single(Vector256<ushort>)", hash);
    }

    private static void M69()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector256Single(In.V256u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertEvenHalfToVector256Single(In.V256u16(11)));
#endif
        Check.Result(69, "AvxNeConvert.ConvertEvenHalfToVector256Single(Vector256<ushort>)", hash);
    }

    private static void M70()
    {
        ulong hash = Hash.Start;
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[0]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector256Single(In.V256u16(0)));
#endif
#if RECORD
        unsafe { fixed (ushort* address = &Data.U16[11]) hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector256Single(address)); }
#else
        hash = Hash.Add(hash, AvxNeConvert.ConvertOddHalfToVector256Single(In.V256u16(11)));
#endif
        Check.Result(70, "AvxNeConvert.ConvertOddHalfToVector256Single(Vector256<ushort>)", hash);
    }

    private static void M71()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxNeConvert.ConvertToBFloat16(In.V256f32(0)));
        hash = Hash.Add(hash, AvxNeConvert.ConvertToBFloat16(In.V256f32(11)));
        Check.Result(71, "AvxNeConvert.ConvertToBFloat16(Vector256<float>)", hash);
    }
}
