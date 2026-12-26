/*
 * The intrinsics classes of x64 .NET has no class for: System.Runtime.Intrinsics.Extensions.X86
 * (AGENTS.md, "Vectors and SIMD"; DOCS.md, "The intrinsics classes"). It follows
 * cs2x_intrinsics_x86.h, which has the level, the extensions of the build, the conversions of the
 * vector types and what a method of a class that is not supported is; the rules are the ones
 * written there.
 *
 * This file is written by a generator, as the classes are; see the note at the head of each.
 */
#ifndef CS2X_INTRINSICS_X86_EXTENSIONS_H
#define CS2X_INTRINSICS_X86_EXTENSIONS_H

#if CS2X_X86_LEVEL >= 1

/*
 * Visual C++ (seen with 14.52, at /O2) reads the second operand of an instruction of SHA from memory
 * inside the instruction also where the address is no multiple of 16. These instructions have no form that
 * allows it, and the program ends there with an access violation (a vector made of an array at any index). So
 * with that compiler the operand goes through a variable the compiler has to keep in memory, where it is
 * aligned. The other compilers need nothing.
 */
#if defined(CS2X_X86_MSVC)
CS2X_X86_INLINE __m128i cs2x_x86_aligned(__m128i value) { volatile __m128i aligned = value; return aligned; }
#else
#define cs2x_x86_aligned(value) (value)
#endif
#define cs2x_x86_mm_sha1msg1_epu32(a, b) _mm_sha1msg1_epu32(a, cs2x_x86_aligned(b))
#define cs2x_x86_mm_sha1msg2_epu32(a, b) _mm_sha1msg2_epu32(a, cs2x_x86_aligned(b))
#define cs2x_x86_mm_sha1nexte_epu32(a, b) _mm_sha1nexte_epu32(a, cs2x_x86_aligned(b))
#define cs2x_x86_mm_sha1rnds4_epu32(a, b, function) _mm_sha1rnds4_epu32(a, cs2x_x86_aligned(b), function)
#define cs2x_x86_mm_sha256msg1_epu32(a, b) _mm_sha256msg1_epu32(a, cs2x_x86_aligned(b))
#define cs2x_x86_mm_sha256msg2_epu32(a, b) _mm_sha256msg2_epu32(a, cs2x_x86_aligned(b))
#define cs2x_x86_mm_sha256rnds2_epu32(a, b, k) _mm_sha256rnds2_epu32(a, cs2x_x86_aligned(b), k)

/*
 * What CS2X has in place of a method with a pointer. VP2INTERSECT gives two masks, and a method returns
 * both as a tuple of two private methods, one for each mask: the C compiler computes the instruction once.
 * The instructions of AVX-NE-CONVERT read their numbers from memory, and a method takes the numbers.
 */
#if defined(__AVX512VP2INTERSECT__) || defined(CS2X_X86_MSVC)
#define CS2X_X86_INTERSECT_SIDES(PREFIX, VECTOR, BITS) \
CS2X_X86_INLINE VECTOR cs2x_x86##PREFIX##_2intersect_epi##BITS##_left(VECTOR left, VECTOR right) \
{ \
    VECTOR left_found, right_found; \
    cs2x_x86##PREFIX##_2intersect_epi##BITS(left, right, &left_found, &right_found); \
    (void)right_found; \
    return left_found; \
} \
CS2X_X86_INLINE VECTOR cs2x_x86##PREFIX##_2intersect_epi##BITS##_right(VECTOR left, VECTOR right) \
{ \
    VECTOR left_found, right_found; \
    cs2x_x86##PREFIX##_2intersect_epi##BITS(left, right, &left_found, &right_found); \
    (void)left_found; \
    return right_found; \
}
CS2X_X86_INTERSECT_SIDES(_mm512, __m512i, 32)
CS2X_X86_INTERSECT_SIDES(_mm512, __m512i, 64)
CS2X_X86_INTERSECT_SIDES(_mm256, __m256i, 32)
CS2X_X86_INTERSECT_SIDES(_mm256, __m256i, 64)
CS2X_X86_INTERSECT_SIDES(_mm, __m128i, 32)
CS2X_X86_INTERSECT_SIDES(_mm, __m128i, 64)
#endif
#if defined(__AVXNECONVERT__) || defined(CS2X_X86_MSVC)
CS2X_X86_INLINE __m128 cs2x_x86_mm_bcstnebf16_ps_of(cs2x_uint16 value) { return _mm_bcstnebf16_ps((const void*)&value); }
CS2X_X86_INLINE __m256 cs2x_x86_mm256_bcstnebf16_ps_of(cs2x_uint16 value) { return _mm256_bcstnebf16_ps((const void*)&value); }
CS2X_X86_INLINE __m128 cs2x_x86_mm_bcstnesh_ps_of(cs2x_uint16 value) { return _mm_bcstnesh_ps((const void*)&value); }
CS2X_X86_INLINE __m256 cs2x_x86_mm256_bcstnesh_ps_of(cs2x_uint16 value) { return _mm256_bcstnesh_ps((const void*)&value); }
CS2X_X86_INLINE __m128 cs2x_x86_mm_cvtneebf16_ps_of(__m128i value) { return cs2x_x86_mm_cvtneebf16_ps(&value); }
CS2X_X86_INLINE __m128 cs2x_x86_mm_cvtneobf16_ps_of(__m128i value) { return cs2x_x86_mm_cvtneobf16_ps(&value); }
CS2X_X86_INLINE __m128 cs2x_x86_mm_cvtneeph_ps_of(__m128i value) { return cs2x_x86_mm_cvtneeph_ps(&value); }
CS2X_X86_INLINE __m128 cs2x_x86_mm_cvtneoph_ps_of(__m128i value) { return cs2x_x86_mm_cvtneoph_ps(&value); }
CS2X_X86_INLINE __m256 cs2x_x86_mm256_cvtneebf16_ps_of(__m256i value) { return cs2x_x86_mm256_cvtneebf16_ps(&value); }
CS2X_X86_INLINE __m256 cs2x_x86_mm256_cvtneobf16_ps_of(__m256i value) { return cs2x_x86_mm256_cvtneobf16_ps(&value); }
CS2X_X86_INLINE __m256 cs2x_x86_mm256_cvtneeph_ps_of(__m256i value) { return cs2x_x86_mm256_cvtneeph_ps(&value); }
CS2X_X86_INLINE __m256 cs2x_x86_mm256_cvtneoph_ps_of(__m256i value) { return cs2x_x86_mm256_cvtneoph_ps(&value); }
#endif

#endif /* CS2X_X86_LEVEL >= 1 */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Avx512Bf16 ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avx512bf16 */
#define CS2X_X86_HAS_AVX512BF16 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512BF16)
#define cs2x_x86_Avx512Bf16_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512BF16)
#if CS2X_X86_HAS_AVX512BF16
#define cs2x_x86_Avx512Bf16_ConvertToBFloat16_v512f32(a) cs2x_x86_v256_uint16(cs2x_x86_mm512_cvtneps_pbh(cs2x_x86_r512_single(a)))
#define cs2x_x86_Avx512Bf16_ConvertToBFloat16_v512f32_v512f32(a, b) cs2x_x86_v512_uint16(cs2x_x86_mm512_cvtne2ps_pbh(cs2x_x86_r512_single(a), cs2x_x86_r512_single(b)))
#define cs2x_x86_Avx512Bf16_DotProduct_v512f32_v512u16_v512u16(a, b, c) cs2x_x86_v512_single(cs2x_x86_mm512_dpbf16_ps(cs2x_x86_r512_single(a), cs2x_x86_r512_uint16(b), cs2x_x86_r512_uint16(c)))
#else
#define cs2x_x86_Avx512Bf16_ConvertToBFloat16_v512f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint16)
#define cs2x_x86_Avx512Bf16_ConvertToBFloat16_v512f32_v512f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint16)
#define cs2x_x86_Avx512Bf16_DotProduct_v512f32_v512u16_v512u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_single)
#endif
#define CS2X_X86_HAS_AVX512BF16_VL (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512BF16)
#define cs2x_x86_Avx512Bf16_VL_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512BF16_VL)
#if CS2X_X86_HAS_AVX512BF16_VL
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v128f32(a) cs2x_x86_v128_uint16(cs2x_x86_mm_cvtneps_pbh(cs2x_x86_r128_single(a)))
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v128f32_v128f32(a, b) cs2x_x86_v128_uint16(cs2x_x86_mm_cvtne2ps_pbh(cs2x_x86_r128_single(a), cs2x_x86_r128_single(b)))
#define cs2x_x86_Avx512Bf16_VL_DotProduct_v128f32_v128u16_v128u16(a, b, c) cs2x_x86_v128_single(cs2x_x86_mm_dpbf16_ps(cs2x_x86_r128_single(a), cs2x_x86_r128_uint16(b), cs2x_x86_r128_uint16(c)))
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v256f32(a) cs2x_x86_v128_uint16(cs2x_x86_mm256_cvtneps_pbh(cs2x_x86_r256_single(a)))
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v256f32_v256f32(a, b) cs2x_x86_v256_uint16(cs2x_x86_mm256_cvtne2ps_pbh(cs2x_x86_r256_single(a), cs2x_x86_r256_single(b)))
#define cs2x_x86_Avx512Bf16_VL_DotProduct_v256f32_v256u16_v256u16(a, b, c) cs2x_x86_v256_single(cs2x_x86_mm256_dpbf16_ps(cs2x_x86_r256_single(a), cs2x_x86_r256_uint16(b), cs2x_x86_r256_uint16(c)))
#else
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v128f32_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_x86_Avx512Bf16_VL_DotProduct_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v256f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v256f32_v256f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint16)
#define cs2x_x86_Avx512Bf16_VL_DotProduct_v256f32_v256u16_v256u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#endif
#define CS2X_X86_HAS_AVX512BF16_X64 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512BF16)
#define cs2x_x86_Avx512Bf16_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512BF16_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Avx512Bitalg ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avx512bitalg */
#define CS2X_X86_HAS_AVX512BITALG (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512BITALG)
#define cs2x_x86_Avx512Bitalg_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512BITALG)
#if CS2X_X86_HAS_AVX512BITALG
#define cs2x_x86_Avx512Bitalg_PopCount_v512u8(a) cs2x_x86_v512_byte(_mm512_popcnt_epi8(cs2x_x86_r512_byte(a)))
#define cs2x_x86_Avx512Bitalg_PopCount_v512i8(a) cs2x_x86_v512_sbyte(_mm512_popcnt_epi8(cs2x_x86_r512_sbyte(a)))
#define cs2x_x86_Avx512Bitalg_PopCount_v512i16(a) cs2x_x86_v512_int16(_mm512_popcnt_epi16(cs2x_x86_r512_int16(a)))
#define cs2x_x86_Avx512Bitalg_PopCount_v512u16(a) cs2x_x86_v512_uint16(_mm512_popcnt_epi16(cs2x_x86_r512_uint16(a)))
#define cs2x_x86_Avx512Bitalg_ShuffleBits_v512u64_v512u8(a, b) cs2x_x86_v512_byte(cs2x_x86_mm512_bitshuffle_epi64(cs2x_x86_r512_uint64(a), cs2x_x86_r512_byte(b)))
#else
#define cs2x_x86_Avx512Bitalg_PopCount_v512u8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_byte)
#define cs2x_x86_Avx512Bitalg_PopCount_v512i8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_sbyte)
#define cs2x_x86_Avx512Bitalg_PopCount_v512i16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int16)
#define cs2x_x86_Avx512Bitalg_PopCount_v512u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint16)
#define cs2x_x86_Avx512Bitalg_ShuffleBits_v512u64_v512u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_byte)
#endif
#define CS2X_X86_HAS_AVX512BITALG_VL (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512BITALG)
#define cs2x_x86_Avx512Bitalg_VL_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512BITALG_VL)
#if CS2X_X86_HAS_AVX512BITALG_VL
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128u8(a) cs2x_x86_v128_byte(_mm_popcnt_epi8(cs2x_x86_r128_byte(a)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128i8(a) cs2x_x86_v128_sbyte(_mm_popcnt_epi8(cs2x_x86_r128_sbyte(a)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128i16(a) cs2x_x86_v128_int16(_mm_popcnt_epi16(cs2x_x86_r128_int16(a)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128u16(a) cs2x_x86_v128_uint16(_mm_popcnt_epi16(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_Avx512Bitalg_VL_ShuffleBits_v128u64_v128u8(a, b) cs2x_x86_v128_byte(cs2x_x86_mm_bitshuffle_epi64(cs2x_x86_r128_uint64(a), cs2x_x86_r128_byte(b)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256u8(a) cs2x_x86_v256_byte(_mm256_popcnt_epi8(cs2x_x86_r256_byte(a)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256i8(a) cs2x_x86_v256_sbyte(_mm256_popcnt_epi8(cs2x_x86_r256_sbyte(a)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256i16(a) cs2x_x86_v256_int16(_mm256_popcnt_epi16(cs2x_x86_r256_int16(a)))
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256u16(a) cs2x_x86_v256_uint16(_mm256_popcnt_epi16(cs2x_x86_r256_uint16(a)))
#define cs2x_x86_Avx512Bitalg_VL_ShuffleBits_v256u64_v256u8(a, b) cs2x_x86_v256_byte(cs2x_x86_mm256_bitshuffle_epi64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_byte(b)))
#else
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128u8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_byte)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128i8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_sbyte)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128i16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_x86_Avx512Bitalg_VL_ShuffleBits_v128u64_v128u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_byte)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256u8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_byte)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256i8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_sbyte)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256i16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int16)
#define cs2x_x86_Avx512Bitalg_VL_PopCount_v256u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint16)
#define cs2x_x86_Avx512Bitalg_VL_ShuffleBits_v256u64_v256u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_byte)
#endif
#define CS2X_X86_HAS_AVX512BITALG_X64 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512BITALG)
#define cs2x_x86_Avx512Bitalg_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512BITALG_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Avx512Ifma ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avx512ifma */
#define CS2X_X86_HAS_AVX512IFMA (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512IFMA)
#define cs2x_x86_Avx512Ifma_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512IFMA)
#if CS2X_X86_HAS_AVX512IFMA
#define cs2x_x86_Avx512Ifma_MultiplyAdd52Low_v512u64_v512u64_v512u64(a, b, c) cs2x_x86_v512_uint64(_mm512_madd52lo_epu64(cs2x_x86_r512_uint64(a), cs2x_x86_r512_uint64(b), cs2x_x86_r512_uint64(c)))
#define cs2x_x86_Avx512Ifma_MultiplyAdd52High_v512u64_v512u64_v512u64(a, b, c) cs2x_x86_v512_uint64(_mm512_madd52hi_epu64(cs2x_x86_r512_uint64(a), cs2x_x86_r512_uint64(b), cs2x_x86_r512_uint64(c)))
#else
#define cs2x_x86_Avx512Ifma_MultiplyAdd52Low_v512u64_v512u64_v512u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint64)
#define cs2x_x86_Avx512Ifma_MultiplyAdd52High_v512u64_v512u64_v512u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint64)
#endif
#define CS2X_X86_HAS_AVX512IFMA_VL (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512IFMA)
#define cs2x_x86_Avx512Ifma_VL_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512IFMA_VL)
#if CS2X_X86_HAS_AVX512IFMA_VL
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52Low_v128u64_v128u64_v128u64(a, b, c) cs2x_x86_v128_uint64(_mm_madd52lo_epu64(cs2x_x86_r128_uint64(a), cs2x_x86_r128_uint64(b), cs2x_x86_r128_uint64(c)))
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52High_v128u64_v128u64_v128u64(a, b, c) cs2x_x86_v128_uint64(_mm_madd52hi_epu64(cs2x_x86_r128_uint64(a), cs2x_x86_r128_uint64(b), cs2x_x86_r128_uint64(c)))
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52Low_v256u64_v256u64_v256u64(a, b, c) cs2x_x86_v256_uint64(_mm256_madd52lo_epu64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b), cs2x_x86_r256_uint64(c)))
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52High_v256u64_v256u64_v256u64(a, b, c) cs2x_x86_v256_uint64(_mm256_madd52hi_epu64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b), cs2x_x86_r256_uint64(c)))
#else
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52Low_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52High_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52Low_v256u64_v256u64_v256u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#define cs2x_x86_Avx512Ifma_VL_MultiplyAdd52High_v256u64_v256u64_v256u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#endif
#define CS2X_X86_HAS_AVX512IFMA_X64 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512IFMA)
#define cs2x_x86_Avx512Ifma_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512IFMA_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Avx512Vp2intersect ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avx512vp2intersect */
#define CS2X_X86_HAS_AVX512VP2INTERSECT (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512VP2INTERSECT)
#define cs2x_x86_Avx512Vp2intersect_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512VP2INTERSECT)
#if CS2X_X86_HAS_AVX512VP2INTERSECT
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512i32_v512i32(a, b) cs2x_x86_v512_int32(cs2x_x86_mm512_2intersect_epi32_left(cs2x_x86_r512_int32(a), cs2x_x86_r512_int32(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512i32_v512i32(a, b) cs2x_x86_v512_int32(cs2x_x86_mm512_2intersect_epi32_right(cs2x_x86_r512_int32(a), cs2x_x86_r512_int32(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512u32_v512u32(a, b) cs2x_x86_v512_uint32(cs2x_x86_mm512_2intersect_epi32_left(cs2x_x86_r512_uint32(a), cs2x_x86_r512_uint32(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512u32_v512u32(a, b) cs2x_x86_v512_uint32(cs2x_x86_mm512_2intersect_epi32_right(cs2x_x86_r512_uint32(a), cs2x_x86_r512_uint32(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512i64_v512i64(a, b) cs2x_x86_v512_int64(cs2x_x86_mm512_2intersect_epi64_left(cs2x_x86_r512_int64(a), cs2x_x86_r512_int64(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512i64_v512i64(a, b) cs2x_x86_v512_int64(cs2x_x86_mm512_2intersect_epi64_right(cs2x_x86_r512_int64(a), cs2x_x86_r512_int64(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512u64_v512u64(a, b) cs2x_x86_v512_uint64(cs2x_x86_mm512_2intersect_epi64_left(cs2x_x86_r512_uint64(a), cs2x_x86_r512_uint64(b)))
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512u64_v512u64(a, b) cs2x_x86_v512_uint64(cs2x_x86_mm512_2intersect_epi64_right(cs2x_x86_r512_uint64(a), cs2x_x86_r512_uint64(b)))
#else
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512i32_v512i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int32)
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512i32_v512i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int32)
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512u32_v512u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint32)
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512u32_v512u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint32)
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512i64_v512i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int64)
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512i64_v512i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int64)
#define cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512u64_v512u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint64)
#define cs2x_x86_Avx512Vp2intersect_IntersectRight_v512u64_v512u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint64)
#endif
#define CS2X_X86_HAS_AVX512VP2INTERSECT_VL (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512VP2INTERSECT)
#define cs2x_x86_Avx512Vp2intersect_VL_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512VP2INTERSECT_VL)
#if CS2X_X86_HAS_AVX512VP2INTERSECT_VL
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128i32_v128i32(a, b) cs2x_x86_v128_int32(cs2x_x86_mm_2intersect_epi32_left(cs2x_x86_r128_int32(a), cs2x_x86_r128_int32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128i32_v128i32(a, b) cs2x_x86_v128_int32(cs2x_x86_mm_2intersect_epi32_right(cs2x_x86_r128_int32(a), cs2x_x86_r128_int32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_2intersect_epi32_left(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_2intersect_epi32_right(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128i64_v128i64(a, b) cs2x_x86_v128_int64(cs2x_x86_mm_2intersect_epi64_left(cs2x_x86_r128_int64(a), cs2x_x86_r128_int64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128i64_v128i64(a, b) cs2x_x86_v128_int64(cs2x_x86_mm_2intersect_epi64_right(cs2x_x86_r128_int64(a), cs2x_x86_r128_int64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128u64_v128u64(a, b) cs2x_x86_v128_uint64(cs2x_x86_mm_2intersect_epi64_left(cs2x_x86_r128_uint64(a), cs2x_x86_r128_uint64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128u64_v128u64(a, b) cs2x_x86_v128_uint64(cs2x_x86_mm_2intersect_epi64_right(cs2x_x86_r128_uint64(a), cs2x_x86_r128_uint64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256i32_v256i32(a, b) cs2x_x86_v256_int32(cs2x_x86_mm256_2intersect_epi32_left(cs2x_x86_r256_int32(a), cs2x_x86_r256_int32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256i32_v256i32(a, b) cs2x_x86_v256_int32(cs2x_x86_mm256_2intersect_epi32_right(cs2x_x86_r256_int32(a), cs2x_x86_r256_int32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256u32_v256u32(a, b) cs2x_x86_v256_uint32(cs2x_x86_mm256_2intersect_epi32_left(cs2x_x86_r256_uint32(a), cs2x_x86_r256_uint32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256u32_v256u32(a, b) cs2x_x86_v256_uint32(cs2x_x86_mm256_2intersect_epi32_right(cs2x_x86_r256_uint32(a), cs2x_x86_r256_uint32(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256i64_v256i64(a, b) cs2x_x86_v256_int64(cs2x_x86_mm256_2intersect_epi64_left(cs2x_x86_r256_int64(a), cs2x_x86_r256_int64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256i64_v256i64(a, b) cs2x_x86_v256_int64(cs2x_x86_mm256_2intersect_epi64_right(cs2x_x86_r256_int64(a), cs2x_x86_r256_int64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256u64_v256u64(a, b) cs2x_x86_v256_uint64(cs2x_x86_mm256_2intersect_epi64_left(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b)))
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256u64_v256u64(a, b) cs2x_x86_v256_uint64(cs2x_x86_mm256_2intersect_epi64_right(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b)))
#else
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128i32_v128i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128i32_v128i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128i64_v128i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128i64_v128i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128u64_v128u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128u64_v128u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256i32_v256i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256i32_v256i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256u32_v256u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256u32_v256u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint32)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256i64_v256i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256i64_v256i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256u64_v256u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#define cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256u64_v256u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#endif
#define CS2X_X86_HAS_AVX512VP2INTERSECT_X64 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512VP2INTERSECT)
#define cs2x_x86_Avx512Vp2intersect_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512VP2INTERSECT_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Avx512Vpopcntdq ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avx512vpopcntdq */
#define CS2X_X86_HAS_AVX512VPOPCNTDQ (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512VPOPCNTDQ)
#define cs2x_x86_Avx512Vpopcntdq_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512VPOPCNTDQ)
#if CS2X_X86_HAS_AVX512VPOPCNTDQ
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512i32(a) cs2x_x86_v512_int32(_mm512_popcnt_epi32(cs2x_x86_r512_int32(a)))
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512u32(a) cs2x_x86_v512_uint32(_mm512_popcnt_epi32(cs2x_x86_r512_uint32(a)))
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512i64(a) cs2x_x86_v512_int64(_mm512_popcnt_epi64(cs2x_x86_r512_int64(a)))
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512u64(a) cs2x_x86_v512_uint64(_mm512_popcnt_epi64(cs2x_x86_r512_uint64(a)))
#else
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512i32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int32)
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512u32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint32)
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512i64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_int64)
#define cs2x_x86_Avx512Vpopcntdq_PopCount_v512u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_uint64)
#endif
#define CS2X_X86_HAS_AVX512VPOPCNTDQ_VL (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512VPOPCNTDQ)
#define cs2x_x86_Avx512Vpopcntdq_VL_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512VPOPCNTDQ_VL)
#if CS2X_X86_HAS_AVX512VPOPCNTDQ_VL
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128i32(a) cs2x_x86_v128_int32(_mm_popcnt_epi32(cs2x_x86_r128_int32(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128u32(a) cs2x_x86_v128_uint32(_mm_popcnt_epi32(cs2x_x86_r128_uint32(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128i64(a) cs2x_x86_v128_int64(_mm_popcnt_epi64(cs2x_x86_r128_int64(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128u64(a) cs2x_x86_v128_uint64(_mm_popcnt_epi64(cs2x_x86_r128_uint64(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256i32(a) cs2x_x86_v256_int32(_mm256_popcnt_epi32(cs2x_x86_r256_int32(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256u32(a) cs2x_x86_v256_uint32(_mm256_popcnt_epi32(cs2x_x86_r256_uint32(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256i64(a) cs2x_x86_v256_int64(_mm256_popcnt_epi64(cs2x_x86_r256_int64(a)))
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256u64(a) cs2x_x86_v256_uint64(_mm256_popcnt_epi64(cs2x_x86_r256_uint64(a)))
#else
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128i32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128u32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128i64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int64)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256i32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int32)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256u32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint32)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256i64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_int64)
#define cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#endif
#define CS2X_X86_HAS_AVX512VPOPCNTDQ_X64 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_AVX512VPOPCNTDQ)
#define cs2x_x86_Avx512Vpopcntdq_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVX512VPOPCNTDQ_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.AvxIfma ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avxifma */
#define CS2X_X86_HAS_AVXIFMA (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_AVXIFMA)
#define cs2x_x86_AvxIfma_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVXIFMA)
#if CS2X_X86_HAS_AVXIFMA
#define cs2x_x86_AvxIfma_MultiplyAdd52Low_v128u64_v128u64_v128u64(a, b, c) cs2x_x86_v128_uint64(_mm_madd52lo_avx_epu64(cs2x_x86_r128_uint64(a), cs2x_x86_r128_uint64(b), cs2x_x86_r128_uint64(c)))
#define cs2x_x86_AvxIfma_MultiplyAdd52High_v128u64_v128u64_v128u64(a, b, c) cs2x_x86_v128_uint64(_mm_madd52hi_avx_epu64(cs2x_x86_r128_uint64(a), cs2x_x86_r128_uint64(b), cs2x_x86_r128_uint64(c)))
#define cs2x_x86_AvxIfma_MultiplyAdd52Low_v256u64_v256u64_v256u64(a, b, c) cs2x_x86_v256_uint64(_mm256_madd52lo_avx_epu64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b), cs2x_x86_r256_uint64(c)))
#define cs2x_x86_AvxIfma_MultiplyAdd52High_v256u64_v256u64_v256u64(a, b, c) cs2x_x86_v256_uint64(_mm256_madd52hi_avx_epu64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b), cs2x_x86_r256_uint64(c)))
#else
#define cs2x_x86_AvxIfma_MultiplyAdd52Low_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_AvxIfma_MultiplyAdd52High_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_x86_AvxIfma_MultiplyAdd52Low_v256u64_v256u64_v256u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#define cs2x_x86_AvxIfma_MultiplyAdd52High_v256u64_v256u64_v256u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#endif
#define CS2X_X86_HAS_AVXIFMA_X64 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_AVXIFMA)
#define cs2x_x86_AvxIfma_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVXIFMA_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.AvxNeConvert ---- */
#if 1 /* cs2x-feature: intrinsics-x86-avxneconvert */
#define CS2X_X86_HAS_AVXNECONVERT (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_AVXNECONVERT)
#define cs2x_x86_AvxNeConvert_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVXNECONVERT)
#if CS2X_X86_HAS_AVXNECONVERT
#define cs2x_x86_AvxNeConvert_BroadcastBFloat16ToVector128Single_u16(a) cs2x_x86_v128_single(cs2x_x86_mm_bcstnebf16_ps_of((a)))
#define cs2x_x86_AvxNeConvert_BroadcastHalfToVector128Single_u16(a) cs2x_x86_v128_single(cs2x_x86_mm_bcstnesh_ps_of((a)))
#define cs2x_x86_AvxNeConvert_ConvertEvenBFloat16ToVector128Single_v128u16(a) cs2x_x86_v128_single(cs2x_x86_mm_cvtneebf16_ps_of(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertOddBFloat16ToVector128Single_v128u16(a) cs2x_x86_v128_single(cs2x_x86_mm_cvtneobf16_ps_of(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertEvenHalfToVector128Single_v128u16(a) cs2x_x86_v128_single(cs2x_x86_mm_cvtneeph_ps_of(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertOddHalfToVector128Single_v128u16(a) cs2x_x86_v128_single(cs2x_x86_mm_cvtneoph_ps_of(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertToBFloat16_v128f32(a) cs2x_x86_v128_uint16(cs2x_x86_mm_cvtneps_avx_pbh(cs2x_x86_r128_single(a)))
#define cs2x_x86_AvxNeConvert_BroadcastBFloat16ToVector256Single_u16(a) cs2x_x86_v256_single(cs2x_x86_mm256_bcstnebf16_ps_of((a)))
#define cs2x_x86_AvxNeConvert_BroadcastHalfToVector256Single_u16(a) cs2x_x86_v256_single(cs2x_x86_mm256_bcstnesh_ps_of((a)))
#define cs2x_x86_AvxNeConvert_ConvertEvenBFloat16ToVector256Single_v256u16(a) cs2x_x86_v256_single(cs2x_x86_mm256_cvtneebf16_ps_of(cs2x_x86_r256_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertOddBFloat16ToVector256Single_v256u16(a) cs2x_x86_v256_single(cs2x_x86_mm256_cvtneobf16_ps_of(cs2x_x86_r256_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertEvenHalfToVector256Single_v256u16(a) cs2x_x86_v256_single(cs2x_x86_mm256_cvtneeph_ps_of(cs2x_x86_r256_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertOddHalfToVector256Single_v256u16(a) cs2x_x86_v256_single(cs2x_x86_mm256_cvtneoph_ps_of(cs2x_x86_r256_uint16(a)))
#define cs2x_x86_AvxNeConvert_ConvertToBFloat16_v256f32(a) cs2x_x86_v128_uint16(cs2x_x86_mm256_cvtneps_avx_pbh(cs2x_x86_r256_single(a)))
#else
#define cs2x_x86_AvxNeConvert_BroadcastBFloat16ToVector128Single_u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_AvxNeConvert_BroadcastHalfToVector128Single_u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_AvxNeConvert_ConvertEvenBFloat16ToVector128Single_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_AvxNeConvert_ConvertOddBFloat16ToVector128Single_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_AvxNeConvert_ConvertEvenHalfToVector128Single_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_AvxNeConvert_ConvertOddHalfToVector128Single_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_AvxNeConvert_ConvertToBFloat16_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_x86_AvxNeConvert_BroadcastBFloat16ToVector256Single_u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_AvxNeConvert_BroadcastHalfToVector256Single_u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_AvxNeConvert_ConvertEvenBFloat16ToVector256Single_v256u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_AvxNeConvert_ConvertOddBFloat16ToVector256Single_v256u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_AvxNeConvert_ConvertEvenHalfToVector256Single_v256u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_AvxNeConvert_ConvertOddHalfToVector256Single_v256u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_AvxNeConvert_ConvertToBFloat16_v256f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#endif
#define CS2X_X86_HAS_AVXNECONVERT_X64 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_AVXNECONVERT)
#define cs2x_x86_AvxNeConvert_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_AVXNECONVERT_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.F16c ---- */
#if 1 /* cs2x-feature: intrinsics-x86-f16c */
#define CS2X_X86_HAS_F16C (CS2X_X86_LEVEL >= 3)
#define cs2x_x86_F16c_IsSupported() ((cs2x_bool)CS2X_X86_HAS_F16C)
#if CS2X_X86_HAS_F16C
#define cs2x_x86_F16c_ConvertToVector128Single_v128u16(a) cs2x_x86_v128_single(_mm_cvtph_ps(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_F16c_ConvertToVector256Single_v128u16(a) cs2x_x86_v256_single(_mm256_cvtph_ps(cs2x_x86_r128_uint16(a)))
#define cs2x_x86_F16c_ConvertToVector128Half_v128f32_u8(a, b) cs2x_x86_v128_uint16(_mm_cvtps_ph(cs2x_x86_r128_single(a), (b)))
#define cs2x_x86_F16c_ConvertToVector128Half_v256f32_u8(a, b) cs2x_x86_v128_uint16(_mm256_cvtps_ph(cs2x_x86_r256_single(a), (b)))
#else
#define cs2x_x86_F16c_ConvertToVector128Single_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_x86_F16c_ConvertToVector256Single_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_single)
#define cs2x_x86_F16c_ConvertToVector128Half_v128f32_u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_x86_F16c_ConvertToVector128Half_v256f32_u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#endif
#define CS2X_X86_HAS_F16C_X64 (CS2X_X86_LEVEL >= 3)
#define cs2x_x86_F16c_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_F16C_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Sha ---- */
#if 1 /* cs2x-feature: intrinsics-x86-sha */
#define CS2X_X86_HAS_SHA (CS2X_X86_LEVEL >= 1 && CS2X_X86_EXTENSION_SHA)
#define cs2x_x86_Sha_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SHA)
#if CS2X_X86_HAS_SHA
#define cs2x_x86_Sha_Sha1MessageSchedule1_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_sha1msg1_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sha_Sha1MessageSchedule2_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_sha1msg2_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sha_Sha1NextE_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_sha1nexte_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sha_Sha1FourRounds_v128u32_v128u32_u8(a, b, c) cs2x_x86_v128_uint32(cs2x_x86_mm_sha1rnds4_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b), (c)))
#define cs2x_x86_Sha_Sha256MessageSchedule1_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_sha256msg1_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sha_Sha256MessageSchedule2_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(cs2x_x86_mm_sha256msg2_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sha_Sha256TwoRounds_v128u32_v128u32_v128u32(a, b, c) cs2x_x86_v128_uint32(cs2x_x86_mm_sha256rnds2_epu32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b), cs2x_x86_r128_uint32(c)))
#else
#define cs2x_x86_Sha_Sha1MessageSchedule1_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sha_Sha1MessageSchedule2_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sha_Sha1NextE_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sha_Sha1FourRounds_v128u32_v128u32_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sha_Sha256MessageSchedule1_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sha_Sha256MessageSchedule2_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sha_Sha256TwoRounds_v128u32_v128u32_v128u32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#endif
#define CS2X_X86_HAS_SHA_X64 (CS2X_X86_LEVEL >= 1 && CS2X_X86_EXTENSION_SHA)
#define cs2x_x86_Sha_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SHA_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Sha512 ---- */
#if 1 /* cs2x-feature: intrinsics-x86-sha512 */
#define CS2X_X86_HAS_SHA512 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_SHA512)
#define cs2x_x86_Sha512_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SHA512)
#if CS2X_X86_HAS_SHA512
#define cs2x_x86_Sha512_MessageSchedule1_v256u64_v128u64(a, b) cs2x_x86_v256_uint64(_mm256_sha512msg1_epi64(cs2x_x86_r256_uint64(a), cs2x_x86_r128_uint64(b)))
#define cs2x_x86_Sha512_MessageSchedule2_v256u64_v256u64(a, b) cs2x_x86_v256_uint64(_mm256_sha512msg2_epi64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b)))
#define cs2x_x86_Sha512_TwoRounds_v256u64_v256u64_v128u64(a, b, c) cs2x_x86_v256_uint64(_mm256_sha512rnds2_epi64(cs2x_x86_r256_uint64(a), cs2x_x86_r256_uint64(b), cs2x_x86_r128_uint64(c)))
#else
#define cs2x_x86_Sha512_MessageSchedule1_v256u64_v128u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#define cs2x_x86_Sha512_MessageSchedule2_v256u64_v256u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#define cs2x_x86_Sha512_TwoRounds_v256u64_v256u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint64)
#endif
#define CS2X_X86_HAS_SHA512_X64 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_SHA512)
#define cs2x_x86_Sha512_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SHA512_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Sm3 ---- */
#if 1 /* cs2x-feature: intrinsics-x86-sm3 */
#define CS2X_X86_HAS_SM3 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_SM3)
#define cs2x_x86_Sm3_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SM3)
#if CS2X_X86_HAS_SM3
#define cs2x_x86_Sm3_MessageSchedule1_v128u32_v128u32_v128u32(a, b, c) cs2x_x86_v128_uint32(cs2x_x86_mm_sm3msg1_epi32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b), cs2x_x86_r128_uint32(c)))
#define cs2x_x86_Sm3_MessageSchedule2_v128u32_v128u32_v128u32(a, b, c) cs2x_x86_v128_uint32(cs2x_x86_mm_sm3msg2_epi32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b), cs2x_x86_r128_uint32(c)))
#define cs2x_x86_Sm3_TwoRounds_v128u32_v128u32_v128u32_u8(a, b, c, d) cs2x_x86_v128_uint32(_mm_sm3rnds2_epi32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b), cs2x_x86_r128_uint32(c), (d)))
#else
#define cs2x_x86_Sm3_MessageSchedule1_v128u32_v128u32_v128u32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sm3_MessageSchedule2_v128u32_v128u32_v128u32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sm3_TwoRounds_v128u32_v128u32_v128u32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#endif
#define CS2X_X86_HAS_SM3_X64 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_SM3)
#define cs2x_x86_Sm3_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SM3_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Sm4 ---- */
#if 1 /* cs2x-feature: intrinsics-x86-sm4 */
#define CS2X_X86_HAS_SM4 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_SM4)
#define cs2x_x86_Sm4_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SM4)
#if CS2X_X86_HAS_SM4
#define cs2x_x86_Sm4_KeyExpansion_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(_mm_sm4key4_epi32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sm4_KeyExpansion_v256u32_v256u32(a, b) cs2x_x86_v256_uint32(_mm256_sm4key4_epi32(cs2x_x86_r256_uint32(a), cs2x_x86_r256_uint32(b)))
#define cs2x_x86_Sm4_FourRounds_v128u32_v128u32(a, b) cs2x_x86_v128_uint32(_mm_sm4rnds4_epi32(cs2x_x86_r128_uint32(a), cs2x_x86_r128_uint32(b)))
#define cs2x_x86_Sm4_FourRounds_v256u32_v256u32(a, b) cs2x_x86_v256_uint32(_mm256_sm4rnds4_epi32(cs2x_x86_r256_uint32(a), cs2x_x86_r256_uint32(b)))
#else
#define cs2x_x86_Sm4_KeyExpansion_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sm4_KeyExpansion_v256u32_v256u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint32)
#define cs2x_x86_Sm4_FourRounds_v128u32_v128u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_x86_Sm4_FourRounds_v256u32_v256u32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_uint32)
#endif
#define CS2X_X86_HAS_SM4_X64 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_SM4)
#define cs2x_x86_Sm4_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_SM4_X64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.X86.Vaes ---- */
#if 1 /* cs2x-feature: intrinsics-x86-vaes */
#define CS2X_X86_HAS_VAES (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_VAES)
#define cs2x_x86_Vaes_IsSupported() ((cs2x_bool)CS2X_X86_HAS_VAES)
#if CS2X_X86_HAS_VAES
#define cs2x_x86_Vaes_Decrypt_v256u8_v256u8(a, b) cs2x_x86_v256_byte(_mm256_aesdec_epi128(cs2x_x86_r256_byte(a), cs2x_x86_r256_byte(b)))
#define cs2x_x86_Vaes_DecryptLast_v256u8_v256u8(a, b) cs2x_x86_v256_byte(_mm256_aesdeclast_epi128(cs2x_x86_r256_byte(a), cs2x_x86_r256_byte(b)))
#define cs2x_x86_Vaes_Encrypt_v256u8_v256u8(a, b) cs2x_x86_v256_byte(_mm256_aesenc_epi128(cs2x_x86_r256_byte(a), cs2x_x86_r256_byte(b)))
#define cs2x_x86_Vaes_EncryptLast_v256u8_v256u8(a, b) cs2x_x86_v256_byte(_mm256_aesenclast_epi128(cs2x_x86_r256_byte(a), cs2x_x86_r256_byte(b)))
#else
#define cs2x_x86_Vaes_Decrypt_v256u8_v256u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_byte)
#define cs2x_x86_Vaes_DecryptLast_v256u8_v256u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_byte)
#define cs2x_x86_Vaes_Encrypt_v256u8_v256u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_byte)
#define cs2x_x86_Vaes_EncryptLast_v256u8_v256u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector256_byte)
#endif
#define CS2X_X86_HAS_VAES_V512 (CS2X_X86_LEVEL >= 4 && CS2X_X86_EXTENSION_VAES)
#define cs2x_x86_Vaes_V512_IsSupported() ((cs2x_bool)CS2X_X86_HAS_VAES_V512)
#if CS2X_X86_HAS_VAES_V512
#define cs2x_x86_Vaes_V512_Decrypt_v512u8_v512u8(a, b) cs2x_x86_v512_byte(_mm512_aesdec_epi128(cs2x_x86_r512_byte(a), cs2x_x86_r512_byte(b)))
#define cs2x_x86_Vaes_V512_DecryptLast_v512u8_v512u8(a, b) cs2x_x86_v512_byte(_mm512_aesdeclast_epi128(cs2x_x86_r512_byte(a), cs2x_x86_r512_byte(b)))
#define cs2x_x86_Vaes_V512_Encrypt_v512u8_v512u8(a, b) cs2x_x86_v512_byte(_mm512_aesenc_epi128(cs2x_x86_r512_byte(a), cs2x_x86_r512_byte(b)))
#define cs2x_x86_Vaes_V512_EncryptLast_v512u8_v512u8(a, b) cs2x_x86_v512_byte(_mm512_aesenclast_epi128(cs2x_x86_r512_byte(a), cs2x_x86_r512_byte(b)))
#else
#define cs2x_x86_Vaes_V512_Decrypt_v512u8_v512u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_byte)
#define cs2x_x86_Vaes_V512_DecryptLast_v512u8_v512u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_byte)
#define cs2x_x86_Vaes_V512_Encrypt_v512u8_v512u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_byte)
#define cs2x_x86_Vaes_V512_EncryptLast_v512u8_v512u8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector512_byte)
#endif
#define CS2X_X86_HAS_VAES_X64 (CS2X_X86_LEVEL >= 3 && CS2X_X86_EXTENSION_VAES)
#define cs2x_x86_Vaes_X64_IsSupported() ((cs2x_bool)CS2X_X86_HAS_VAES_X64)
#endif /* cs2x-feature */

#endif /* CS2X_INTRINSICS_X86_EXTENSIONS_H */
