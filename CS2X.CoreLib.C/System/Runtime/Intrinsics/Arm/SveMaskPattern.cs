namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>
    /// Which of the first elements of a register a mask or a count names (the methods CreateTrueMask* and
    /// Count*BitElements of <see cref="Sve"/>). The values are those of the instructions.
    /// </summary>
    public enum SveMaskPattern : byte
    {
        /// <summary>The largest power of two that is not more than the number of elements.</summary>
        LargestPowerOf2 = 0,
        /// <summary>The first element.</summary>
        VectorCount1 = 1,
        /// <summary>The first two elements, when there are that many; else none. The same for the counts below.</summary>
        VectorCount2 = 2,
        VectorCount3 = 3,
        VectorCount4 = 4,
        VectorCount5 = 5,
        VectorCount6 = 6,
        VectorCount7 = 7,
        VectorCount8 = 8,
        VectorCount16 = 9,
        VectorCount32 = 10,
        VectorCount64 = 11,
        VectorCount128 = 12,
        VectorCount256 = 13,
        /// <summary>The largest multiple of four that is not more than the number of elements.</summary>
        LargestMultipleOf4 = 29,
        /// <summary>The largest multiple of three that is not more than the number of elements.</summary>
        LargestMultipleOf3 = 30,
        /// <summary>All elements.</summary>
        All = 31
    }
}
