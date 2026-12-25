namespace System.Runtime.Intrinsics.X86
{
    /// <summary>How the result of one instruction is rounded, whatever the rounding mode of the thread is (Avx512F.Add with a mode and its relatives).</summary>
    public enum FloatRoundingMode : byte
    {
        ToEven = 0x08,
        ToNegativeInfinity = 0x09,
        ToPositiveInfinity = 0x0A,
        ToZero = 0x0B
    }
}
