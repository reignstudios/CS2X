/*
 * The intrinsics classes of System.Runtime.Intrinsics.Extensions.Arm on registers of SVE: SveAes,
 * SvePmull128, SveBitperm, SveI8mm and SveBf16, which .NET has no class for (AGENTS.md, "Vectors and
 * SIMD"; DOCS.md, "The intrinsics classes"). It follows cs2x_intrinsics_arm_sve.h and is written the
 * same way: a vector is a Vector<T> of 128 bits, a method is a macro around a function that takes and
 * returns registers of NEON and casts them to registers of SVE of the fixed width, and an index is a
 * number like any other, with one case for each value the instruction takes.
 *
 * SveAes, SvePmull128 and SveBitperm are supported in a build with their extension ("cs2x
 * --simd-extension sveaes", "svepmull128", "svebitperm"). SveI8mm and SveBf16 have no extension of
 * their own: a build has them when it has "sve" and "i8mm" or "bf16".
 *
 * This file is written by a generator, as the classes are; see the note at the head of each.
 */
#ifndef CS2X_INTRINSICS_ARM_SVE_EXTENSIONS_H
#define CS2X_INTRINSICS_ARM_SVE_EXTENSIONS_H


#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_SVEAES)
#define CS2X_ARM_EXTENSION_SVEAES 1
#else
#define CS2X_ARM_EXTENSION_SVEAES 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_SVEPMULL128)
#define CS2X_ARM_EXTENSION_SVEPMULL128 1
#else
#define CS2X_ARM_EXTENSION_SVEPMULL128 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_SVEBITPERM)
#define CS2X_ARM_EXTENSION_SVEBITPERM 1
#else
#define CS2X_ARM_EXTENSION_SVEBITPERM 0
#endif
#if CS2X_ARM_EXTENSION_SVE && defined(CS2X_SIMD_EXTENSION_I8MM)
#define CS2X_ARM_EXTENSION_SVEI8MM 1
#else
#define CS2X_ARM_EXTENSION_SVEI8MM 0
#endif
#if CS2X_ARM_EXTENSION_SVE && defined(CS2X_SIMD_EXTENSION_BF16)
#define CS2X_ARM_EXTENSION_SVEBF16 1
#else
#define CS2X_ARM_EXTENSION_SVEBF16 0
#endif

#if CS2X_ARM_EXTENSION_SVE
/*
 * The options of SVE2 that .NET has no class for (System.Runtime.Intrinsics.Extensions.Arm): the AES instructions with the
 * product of polynomials of 64 bits (SveAes, SvePmull128: one option of the compilers) and the bit
 * permutations (SveBitperm).
 */
#if CS2X_ARM_EXTENSION_SVEAES
CS2X_ARM_INLINE cs2x_arm_sve_neon_u8 cs2x_arm_svo_aesd_u8(cs2x_arm_sve_neon_u8 a0, cs2x_arm_sve_neon_u8 a1) { return cs2x_arm_sve_out_u8(svaesd_u8(cs2x_arm_sve_in_u8(a0), cs2x_arm_sve_in_u8(a1))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u8 cs2x_arm_svo_aese_u8(cs2x_arm_sve_neon_u8 a0, cs2x_arm_sve_neon_u8 a1) { return cs2x_arm_sve_out_u8(svaese_u8(cs2x_arm_sve_in_u8(a0), cs2x_arm_sve_in_u8(a1))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u8 cs2x_arm_svo_aesimc_u8(cs2x_arm_sve_neon_u8 a0) { return cs2x_arm_sve_out_u8(svaesimc_u8(cs2x_arm_sve_in_u8(a0))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u8 cs2x_arm_svo_aesmc_u8(cs2x_arm_sve_neon_u8 a0) { return cs2x_arm_sve_out_u8(svaesmc_u8(cs2x_arm_sve_in_u8(a0))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u64 cs2x_arm_svo_pmullb_pair_u64(cs2x_arm_sve_neon_u64 a0, cs2x_arm_sve_neon_u64 a1) { return cs2x_arm_sve_out_u64(svpmullb_pair_u64(cs2x_arm_sve_in_u64(a0), cs2x_arm_sve_in_u64(a1))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u64 cs2x_arm_svo_pmullt_pair_u64(cs2x_arm_sve_neon_u64 a0, cs2x_arm_sve_neon_u64 a1) { return cs2x_arm_sve_out_u64(svpmullt_pair_u64(cs2x_arm_sve_in_u64(a0), cs2x_arm_sve_in_u64(a1))); }
#endif
#if CS2X_ARM_EXTENSION_SVEBITPERM
#define CS2X_ARM_SVO_BITS(s) \
CS2X_ARM_INLINE cs2x_arm_sve_neon_##s cs2x_arm_svo_bdep_##s(cs2x_arm_sve_neon_##s a0, cs2x_arm_sve_neon_##s a1) { return cs2x_arm_sve_out_##s(svbdep_##s(cs2x_arm_sve_in_##s(a0), cs2x_arm_sve_in_##s(a1))); } \
CS2X_ARM_INLINE cs2x_arm_sve_neon_##s cs2x_arm_svo_bext_##s(cs2x_arm_sve_neon_##s a0, cs2x_arm_sve_neon_##s a1) { return cs2x_arm_sve_out_##s(svbext_##s(cs2x_arm_sve_in_##s(a0), cs2x_arm_sve_in_##s(a1))); } \
CS2X_ARM_INLINE cs2x_arm_sve_neon_##s cs2x_arm_svo_bgrp_##s(cs2x_arm_sve_neon_##s a0, cs2x_arm_sve_neon_##s a1) { return cs2x_arm_sve_out_##s(svbgrp_##s(cs2x_arm_sve_in_##s(a0), cs2x_arm_sve_in_##s(a1))); }
CS2X_ARM_SVO_BITS(u8)
CS2X_ARM_SVO_BITS(u16)
CS2X_ARM_SVO_BITS(u32)
CS2X_ARM_SVO_BITS(u64)
#endif

/*
 * The options of SVE that .NET has no class for (System.Runtime.Intrinsics.Extensions.Arm): the products of bytes of mixed signs
 * (SveI8mm) and BFloat16 (SveBf16), which need SVE and not SVE2. A BFloat16 number is 16 bits in a vector of
 * ushort to a method. An index is one case for each value, as in the generated
 * blocks. The sum with the signed bytes on the left is written as the instruction it is, USDOT with its
 * operands exchanged: GCC 12.2 exchanges nothing for svsudot_s32 and so multiplies the wrong way round.
 */
#define CS2X_ARM_SVO_CASES_0_3(F) case 0: return F(0); case 1: return F(1); case 2: return F(2); default: return F(3);
#define CS2X_ARM_SVO_CASES_0_7(F) case 0: return F(0); case 1: return F(1); case 2: return F(2); case 3: return F(3); case 4: return F(4); case 5: return F(5); case 6: return F(6); default: return F(7);
#if CS2X_ARM_EXTENSION_SVEI8MM
CS2X_ARM_INLINE cs2x_arm_sve_neon_s32 cs2x_arm_svo_usdot_s32(cs2x_arm_sve_neon_s32 a0, cs2x_arm_sve_neon_u8 a1, cs2x_arm_sve_neon_s8 a2) { return cs2x_arm_sve_out_s32(svusdot_s32(cs2x_arm_sve_in_s32(a0), cs2x_arm_sve_in_u8(a1), cs2x_arm_sve_in_s8(a2))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_s32 cs2x_arm_svo_sudot_s32(cs2x_arm_sve_neon_s32 a0, cs2x_arm_sve_neon_s8 a1, cs2x_arm_sve_neon_u8 a2) { return cs2x_arm_sve_out_s32(svusdot_s32(cs2x_arm_sve_in_s32(a0), cs2x_arm_sve_in_u8(a2), cs2x_arm_sve_in_s8(a1))); }
#define CS2X_ARM_SVO_OF(n_) cs2x_arm_sve_out_s32(svusdot_lane_s32(cs2x_arm_sve_in_s32(a0), cs2x_arm_sve_in_u8(a1), cs2x_arm_sve_in_s8(a2), n_))
CS2X_ARM_INLINE cs2x_arm_sve_neon_s32 cs2x_arm_svo_usdot_lane_s32(cs2x_arm_sve_neon_s32 a0, cs2x_arm_sve_neon_u8 a1, cs2x_arm_sve_neon_s8 a2, int a3) { switch (a3) { CS2X_ARM_SVO_CASES_0_3(CS2X_ARM_SVO_OF) } }
#undef CS2X_ARM_SVO_OF
#define CS2X_ARM_SVO_OF(n_) cs2x_arm_sve_out_s32(svsudot_lane_s32(cs2x_arm_sve_in_s32(a0), cs2x_arm_sve_in_s8(a1), cs2x_arm_sve_in_u8(a2), n_))
CS2X_ARM_INLINE cs2x_arm_sve_neon_s32 cs2x_arm_svo_sudot_lane_s32(cs2x_arm_sve_neon_s32 a0, cs2x_arm_sve_neon_s8 a1, cs2x_arm_sve_neon_u8 a2, int a3) { switch (a3) { CS2X_ARM_SVO_CASES_0_3(CS2X_ARM_SVO_OF) } }
#undef CS2X_ARM_SVO_OF
CS2X_ARM_INLINE cs2x_arm_sve_neon_s32 cs2x_arm_svo_mmla_s32(cs2x_arm_sve_neon_s32 a0, cs2x_arm_sve_neon_s8 a1, cs2x_arm_sve_neon_s8 a2) { return cs2x_arm_sve_out_s32(svmmla_s32(cs2x_arm_sve_in_s32(a0), cs2x_arm_sve_in_s8(a1), cs2x_arm_sve_in_s8(a2))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u32 cs2x_arm_svo_mmla_u32(cs2x_arm_sve_neon_u32 a0, cs2x_arm_sve_neon_u8 a1, cs2x_arm_sve_neon_u8 a2) { return cs2x_arm_sve_out_u32(svmmla_u32(cs2x_arm_sve_in_u32(a0), cs2x_arm_sve_in_u8(a1), cs2x_arm_sve_in_u8(a2))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_s32 cs2x_arm_svo_usmmla_s32(cs2x_arm_sve_neon_s32 a0, cs2x_arm_sve_neon_u8 a1, cs2x_arm_sve_neon_s8 a2) { return cs2x_arm_sve_out_s32(svusmmla_s32(cs2x_arm_sve_in_s32(a0), cs2x_arm_sve_in_u8(a1), cs2x_arm_sve_in_s8(a2))); }
#endif
#if CS2X_ARM_EXTENSION_SVEBF16
#define CS2X_ARM_SVO_BF(value) svreinterpret_bf16_u16(cs2x_arm_sve_in_u16(value))
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfdot_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2) { return cs2x_arm_sve_out_f32(svbfdot_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfmmla_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2) { return cs2x_arm_sve_out_f32(svbfmmla_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfmlalb_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2) { return cs2x_arm_sve_out_f32(svbfmlalb_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfmlalt_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2) { return cs2x_arm_sve_out_f32(svbfmlalt_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2))); }
#define CS2X_ARM_SVO_OF(n_) cs2x_arm_sve_out_f32(svbfdot_lane_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2), n_))
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfdot_lane_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2, int a3) { switch (a3) { CS2X_ARM_SVO_CASES_0_3(CS2X_ARM_SVO_OF) } }
#undef CS2X_ARM_SVO_OF
#define CS2X_ARM_SVO_OF(n_) cs2x_arm_sve_out_f32(svbfmlalb_lane_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2), n_))
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfmlalb_lane_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2, int a3) { switch (a3) { CS2X_ARM_SVO_CASES_0_7(CS2X_ARM_SVO_OF) } }
#undef CS2X_ARM_SVO_OF
#define CS2X_ARM_SVO_OF(n_) cs2x_arm_sve_out_f32(svbfmlalt_lane_f32(cs2x_arm_sve_in_f32(a0), CS2X_ARM_SVO_BF(a1), CS2X_ARM_SVO_BF(a2), n_))
CS2X_ARM_INLINE cs2x_arm_sve_neon_f32 cs2x_arm_svo_bfmlalt_lane_f32(cs2x_arm_sve_neon_f32 a0, cs2x_arm_sve_neon_u16 a1, cs2x_arm_sve_neon_u16 a2, int a3) { switch (a3) { CS2X_ARM_SVO_CASES_0_7(CS2X_ARM_SVO_OF) } }
#undef CS2X_ARM_SVO_OF
CS2X_ARM_INLINE cs2x_arm_sve_neon_u16 cs2x_arm_svo_cvt_bf16_f32(cs2x_arm_sve_neon_f32 a0) { return cs2x_arm_sve_out_u16(svreinterpret_u16_bf16(svcvt_bf16_f32_z(svptrue_b32(), cs2x_arm_sve_in_f32(a0)))); }
CS2X_ARM_INLINE cs2x_arm_sve_neon_u16 cs2x_arm_svo_cvtnt_bf16_f32(cs2x_arm_sve_neon_u16 a0, cs2x_arm_sve_neon_f32 a1) { return cs2x_arm_sve_out_u16(svreinterpret_u16_bf16(svcvtnt_bf16_f32_m(CS2X_ARM_SVO_BF(a0), svptrue_b32(), cs2x_arm_sve_in_f32(a1)))); }
#endif
#endif /* CS2X_ARM_EXTENSION_SVE */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.SveAes ---- */
#if 1 /* cs2x-feature: intrinsics-arm-sveaes */
#define CS2X_ARM_HAS_SVEAES CS2X_ARM_EXTENSION_SVEAES
#define cs2x_arm_SveAes_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SVEAES)
#if CS2X_ARM_HAS_SVEAES
#define cs2x_arm_SveAes_Decrypt_vtu8_vtu8(a, b) cs2x_arm_vt_byte(cs2x_arm_svo_aesd_u8(cs2x_arm_rt_byte(a), cs2x_arm_rt_byte(b)))
#define cs2x_arm_SveAes_Encrypt_vtu8_vtu8(a, b) cs2x_arm_vt_byte(cs2x_arm_svo_aese_u8(cs2x_arm_rt_byte(a), cs2x_arm_rt_byte(b)))
#define cs2x_arm_SveAes_InverseMixColumns_vtu8(a) cs2x_arm_vt_byte(cs2x_arm_svo_aesimc_u8(cs2x_arm_rt_byte(a)))
#define cs2x_arm_SveAes_MixColumns_vtu8(a) cs2x_arm_vt_byte(cs2x_arm_svo_aesmc_u8(cs2x_arm_rt_byte(a)))
#else
#define cs2x_arm_SveAes_Decrypt_vtu8_vtu8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#define cs2x_arm_SveAes_Encrypt_vtu8_vtu8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#define cs2x_arm_SveAes_InverseMixColumns_vtu8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#define cs2x_arm_SveAes_MixColumns_vtu8(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.SvePmull128 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-svepmull128 */
#define CS2X_ARM_HAS_SVEPMULL128 CS2X_ARM_EXTENSION_SVEPMULL128
#define cs2x_arm_SvePmull128_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SVEPMULL128)
#if CS2X_ARM_HAS_SVEPMULL128
#define cs2x_arm_SvePmull128_PolynomialMultiplyWideningEven_vtu64_vtu64(a, b) cs2x_arm_vt_uint64(cs2x_arm_svo_pmullb_pair_u64(cs2x_arm_rt_uint64(a), cs2x_arm_rt_uint64(b)))
#define cs2x_arm_SvePmull128_PolynomialMultiplyWideningOdd_vtu64_vtu64(a, b) cs2x_arm_vt_uint64(cs2x_arm_svo_pmullt_pair_u64(cs2x_arm_rt_uint64(a), cs2x_arm_rt_uint64(b)))
#else
#define cs2x_arm_SvePmull128_PolynomialMultiplyWideningEven_vtu64_vtu64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint64)
#define cs2x_arm_SvePmull128_PolynomialMultiplyWideningOdd_vtu64_vtu64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint64)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.SveBitperm ---- */
#if 1 /* cs2x-feature: intrinsics-arm-svebitperm */
#define CS2X_ARM_HAS_SVEBITPERM CS2X_ARM_EXTENSION_SVEBITPERM
#define cs2x_arm_SveBitperm_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SVEBITPERM)
#if CS2X_ARM_HAS_SVEBITPERM
#define cs2x_arm_SveBitperm_BitDeposit_vtu8_vtu8(a, b) cs2x_arm_vt_byte(cs2x_arm_svo_bdep_u8(cs2x_arm_rt_byte(a), cs2x_arm_rt_byte(b)))
#define cs2x_arm_SveBitperm_BitDeposit_vtu16_vtu16(a, b) cs2x_arm_vt_uint16(cs2x_arm_svo_bdep_u16(cs2x_arm_rt_uint16(a), cs2x_arm_rt_uint16(b)))
#define cs2x_arm_SveBitperm_BitDeposit_vtu32_vtu32(a, b) cs2x_arm_vt_uint32(cs2x_arm_svo_bdep_u32(cs2x_arm_rt_uint32(a), cs2x_arm_rt_uint32(b)))
#define cs2x_arm_SveBitperm_BitDeposit_vtu64_vtu64(a, b) cs2x_arm_vt_uint64(cs2x_arm_svo_bdep_u64(cs2x_arm_rt_uint64(a), cs2x_arm_rt_uint64(b)))
#define cs2x_arm_SveBitperm_BitExtract_vtu8_vtu8(a, b) cs2x_arm_vt_byte(cs2x_arm_svo_bext_u8(cs2x_arm_rt_byte(a), cs2x_arm_rt_byte(b)))
#define cs2x_arm_SveBitperm_BitExtract_vtu16_vtu16(a, b) cs2x_arm_vt_uint16(cs2x_arm_svo_bext_u16(cs2x_arm_rt_uint16(a), cs2x_arm_rt_uint16(b)))
#define cs2x_arm_SveBitperm_BitExtract_vtu32_vtu32(a, b) cs2x_arm_vt_uint32(cs2x_arm_svo_bext_u32(cs2x_arm_rt_uint32(a), cs2x_arm_rt_uint32(b)))
#define cs2x_arm_SveBitperm_BitExtract_vtu64_vtu64(a, b) cs2x_arm_vt_uint64(cs2x_arm_svo_bext_u64(cs2x_arm_rt_uint64(a), cs2x_arm_rt_uint64(b)))
#define cs2x_arm_SveBitperm_BitGroup_vtu8_vtu8(a, b) cs2x_arm_vt_byte(cs2x_arm_svo_bgrp_u8(cs2x_arm_rt_byte(a), cs2x_arm_rt_byte(b)))
#define cs2x_arm_SveBitperm_BitGroup_vtu16_vtu16(a, b) cs2x_arm_vt_uint16(cs2x_arm_svo_bgrp_u16(cs2x_arm_rt_uint16(a), cs2x_arm_rt_uint16(b)))
#define cs2x_arm_SveBitperm_BitGroup_vtu32_vtu32(a, b) cs2x_arm_vt_uint32(cs2x_arm_svo_bgrp_u32(cs2x_arm_rt_uint32(a), cs2x_arm_rt_uint32(b)))
#define cs2x_arm_SveBitperm_BitGroup_vtu64_vtu64(a, b) cs2x_arm_vt_uint64(cs2x_arm_svo_bgrp_u64(cs2x_arm_rt_uint64(a), cs2x_arm_rt_uint64(b)))
#else
#define cs2x_arm_SveBitperm_BitDeposit_vtu8_vtu8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#define cs2x_arm_SveBitperm_BitDeposit_vtu16_vtu16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint16)
#define cs2x_arm_SveBitperm_BitDeposit_vtu32_vtu32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint32)
#define cs2x_arm_SveBitperm_BitDeposit_vtu64_vtu64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint64)
#define cs2x_arm_SveBitperm_BitExtract_vtu8_vtu8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#define cs2x_arm_SveBitperm_BitExtract_vtu16_vtu16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint16)
#define cs2x_arm_SveBitperm_BitExtract_vtu32_vtu32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint32)
#define cs2x_arm_SveBitperm_BitExtract_vtu64_vtu64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint64)
#define cs2x_arm_SveBitperm_BitGroup_vtu8_vtu8(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_byte)
#define cs2x_arm_SveBitperm_BitGroup_vtu16_vtu16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint16)
#define cs2x_arm_SveBitperm_BitGroup_vtu32_vtu32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint32)
#define cs2x_arm_SveBitperm_BitGroup_vtu64_vtu64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint64)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.SveI8mm ---- */
#if 1 /* cs2x-feature: intrinsics-arm-svei8mm */
#define CS2X_ARM_HAS_SVEI8MM CS2X_ARM_EXTENSION_SVEI8MM
#define cs2x_arm_SveI8mm_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SVEI8MM)
#if CS2X_ARM_HAS_SVEI8MM
#define cs2x_arm_SveI8mm_DotProduct_vti32_vtu8_vti8(a, b, c) cs2x_arm_vt_int32(cs2x_arm_svo_usdot_s32(cs2x_arm_rt_int32(a), cs2x_arm_rt_byte(b), cs2x_arm_rt_sbyte(c)))
#define cs2x_arm_SveI8mm_DotProduct_vti32_vti8_vtu8(a, b, c) cs2x_arm_vt_int32(cs2x_arm_svo_sudot_s32(cs2x_arm_rt_int32(a), cs2x_arm_rt_sbyte(b), cs2x_arm_rt_byte(c)))
#define cs2x_arm_SveI8mm_MatrixMultiplyAdd_vti32_vti8_vti8(a, b, c) cs2x_arm_vt_int32(cs2x_arm_svo_mmla_s32(cs2x_arm_rt_int32(a), cs2x_arm_rt_sbyte(b), cs2x_arm_rt_sbyte(c)))
#define cs2x_arm_SveI8mm_MatrixMultiplyAdd_vtu32_vtu8_vtu8(a, b, c) cs2x_arm_vt_uint32(cs2x_arm_svo_mmla_u32(cs2x_arm_rt_uint32(a), cs2x_arm_rt_byte(b), cs2x_arm_rt_byte(c)))
#define cs2x_arm_SveI8mm_MatrixMultiplyAdd_vti32_vtu8_vti8(a, b, c) cs2x_arm_vt_int32(cs2x_arm_svo_usmmla_s32(cs2x_arm_rt_int32(a), cs2x_arm_rt_byte(b), cs2x_arm_rt_sbyte(c)))
#define cs2x_arm_SveI8mm_DotProductBySelectedQuadruplet128_vti32_vtu8_vti8_i32(a, b, c, d) cs2x_arm_vt_int32(cs2x_arm_svo_usdot_lane_s32(cs2x_arm_rt_int32(a), cs2x_arm_rt_byte(b), cs2x_arm_rt_sbyte(c), (d)))
#define cs2x_arm_SveI8mm_DotProductBySelectedQuadruplet128_vti32_vti8_vtu8_i32(a, b, c, d) cs2x_arm_vt_int32(cs2x_arm_svo_sudot_lane_s32(cs2x_arm_rt_int32(a), cs2x_arm_rt_sbyte(b), cs2x_arm_rt_byte(c), (d)))
#else
#define cs2x_arm_SveI8mm_DotProduct_vti32_vtu8_vti8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_int32)
#define cs2x_arm_SveI8mm_DotProduct_vti32_vti8_vtu8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_int32)
#define cs2x_arm_SveI8mm_MatrixMultiplyAdd_vti32_vti8_vti8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_int32)
#define cs2x_arm_SveI8mm_MatrixMultiplyAdd_vtu32_vtu8_vtu8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint32)
#define cs2x_arm_SveI8mm_MatrixMultiplyAdd_vti32_vtu8_vti8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_int32)
#define cs2x_arm_SveI8mm_DotProductBySelectedQuadruplet128_vti32_vtu8_vti8_i32(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_int32)
#define cs2x_arm_SveI8mm_DotProductBySelectedQuadruplet128_vti32_vti8_vtu8_i32(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_int32)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.SveBf16 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-svebf16 */
#define CS2X_ARM_HAS_SVEBF16 CS2X_ARM_EXTENSION_SVEBF16
#define cs2x_arm_SveBf16_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SVEBF16)
#if CS2X_ARM_HAS_SVEBF16
#define cs2x_arm_SveBf16_DotProduct_vtf32_vtu16_vtu16(a, b, c) cs2x_arm_vt_single(cs2x_arm_svo_bfdot_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c)))
#define cs2x_arm_SveBf16_MatrixMultiplyAdd_vtf32_vtu16_vtu16(a, b, c) cs2x_arm_vt_single(cs2x_arm_svo_bfmmla_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c)))
#define cs2x_arm_SveBf16_MultiplyWideningEvenAndAdd_vtf32_vtu16_vtu16(a, b, c) cs2x_arm_vt_single(cs2x_arm_svo_bfmlalb_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c)))
#define cs2x_arm_SveBf16_MultiplyWideningOddAndAdd_vtf32_vtu16_vtu16(a, b, c) cs2x_arm_vt_single(cs2x_arm_svo_bfmlalt_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c)))
#define cs2x_arm_SveBf16_ConvertToBFloat16Even_vtf32(a) cs2x_arm_vt_uint16(cs2x_arm_svo_cvt_bf16_f32(cs2x_arm_rt_single(a)))
#define cs2x_arm_SveBf16_ConvertToBFloat16Odd_vtu16_vtf32(a, b) cs2x_arm_vt_uint16(cs2x_arm_svo_cvtnt_bf16_f32(cs2x_arm_rt_uint16(a), cs2x_arm_rt_single(b)))
#define cs2x_arm_SveBf16_DotProductBySelectedPair128_vtf32_vtu16_vtu16_i32(a, b, c, d) cs2x_arm_vt_single(cs2x_arm_svo_bfdot_lane_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c), (d)))
#define cs2x_arm_SveBf16_MultiplyWideningEvenBySelectedScalarAndAdd128_vtf32_vtu16_vtu16_i32(a, b, c, d) cs2x_arm_vt_single(cs2x_arm_svo_bfmlalb_lane_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c), (d)))
#define cs2x_arm_SveBf16_MultiplyWideningOddBySelectedScalarAndAdd128_vtf32_vtu16_vtu16_i32(a, b, c, d) cs2x_arm_vt_single(cs2x_arm_svo_bfmlalt_lane_f32(cs2x_arm_rt_single(a), cs2x_arm_rt_uint16(b), cs2x_arm_rt_uint16(c), (d)))
#else
#define cs2x_arm_SveBf16_DotProduct_vtf32_vtu16_vtu16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#define cs2x_arm_SveBf16_MatrixMultiplyAdd_vtf32_vtu16_vtu16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#define cs2x_arm_SveBf16_MultiplyWideningEvenAndAdd_vtf32_vtu16_vtu16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#define cs2x_arm_SveBf16_MultiplyWideningOddAndAdd_vtf32_vtu16_vtu16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#define cs2x_arm_SveBf16_ConvertToBFloat16Even_vtf32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint16)
#define cs2x_arm_SveBf16_ConvertToBFloat16Odd_vtu16_vtf32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_uint16)
#define cs2x_arm_SveBf16_DotProductBySelectedPair128_vtf32_vtu16_vtu16_i32(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#define cs2x_arm_SveBf16_MultiplyWideningEvenBySelectedScalarAndAdd128_vtf32_vtu16_vtu16_i32(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#define cs2x_arm_SveBf16_MultiplyWideningOddBySelectedScalarAndAdd128_vtf32_vtu16_vtu16_i32(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector_single)
#endif
#endif /* cs2x-feature */

#endif /* CS2X_INTRINSICS_ARM_SVE_EXTENSIONS_H */
