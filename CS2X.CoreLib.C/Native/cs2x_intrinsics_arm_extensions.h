/*
 * The intrinsics classes of System.Runtime.Intrinsics.Extensions.Arm: the instruction sets of ARM64 that
 * .NET has no class for (AGENTS.md, "Vectors and SIMD"; DOCS.md, "The intrinsics classes"). It follows
 * cs2x_intrinsics_arm.h, which has the level, the conversions of the vector types and what a method of a
 * class that is not supported is, and it is written the same way: a method is a macro,
 * cs2x_arm_<class>_<method>_<the types of its parameters>, around the function of the C compiler that is
 * the instruction, and a class is supported by the level and the extensions of the build
 * ("cs2x --simd-level", "--simd-extension"), never by what the C compiler has switched on.
 *
 * The classes on registers of SVE are in cs2x_intrinsics_arm_sve_extensions.h.
 *
 * This file is written by a generator, as the classes are; see the note at the head of each.
 */
#ifndef CS2X_INTRINSICS_ARM_EXTENSIONS_H
#define CS2X_INTRINSICS_ARM_EXTENSIONS_H


/* The extensions of the build ("cs2x --simd-extension"), as numbers for the conditions below. */
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_FP16)
#define CS2X_ARM_EXTENSION_FP16 1
#else
#define CS2X_ARM_EXTENSION_FP16 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_FP16FML)
#define CS2X_ARM_EXTENSION_FP16FML 1
#else
#define CS2X_ARM_EXTENSION_FP16FML 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_BF16)
#define CS2X_ARM_EXTENSION_BF16 1
#else
#define CS2X_ARM_EXTENSION_BF16 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_I8MM)
#define CS2X_ARM_EXTENSION_I8MM 1
#else
#define CS2X_ARM_EXTENSION_I8MM 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_FCMA)
#define CS2X_ARM_EXTENSION_FCMA 1
#else
#define CS2X_ARM_EXTENSION_FCMA 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_JSCVT)
#define CS2X_ARM_EXTENSION_JSCVT 1
#else
#define CS2X_ARM_EXTENSION_JSCVT 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_FRINTTS)
#define CS2X_ARM_EXTENSION_FRINTTS 1
#else
#define CS2X_ARM_EXTENSION_FRINTTS 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_LUT)
#define CS2X_ARM_EXTENSION_LUT 1
#else
#define CS2X_ARM_EXTENSION_LUT 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_FAMINMAX)
#define CS2X_ARM_EXTENSION_FAMINMAX 1
#else
#define CS2X_ARM_EXTENSION_FAMINMAX 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_SME2)
#define CS2X_ARM_EXTENSION_SME2 1
#else
#define CS2X_ARM_EXTENSION_SME2 0
#endif
#if CS2X_ARM_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_SMEF64F64)
#define CS2X_ARM_EXTENSION_SMEF64F64 1
#else
#define CS2X_ARM_EXTENSION_SMEF64F64 0
#endif

#if CS2X_ARM_LEVEL >= 1

/*
 * The instructions .NET has no class for (System.Runtime.Intrinsics.Extensions.Arm; each is an extension of "cs2x --simd-extension", and a
 * macro here is only used in a build that has it). Most methods there name their function of arm_neon.h or
 * arm_acle.h directly. What is here is what has other types in a method:
 *
 *  - A BFloat16 number is 16 bits in a vector of ushort to a method and a type of its own to the compiler.
 *  - The rounding to a whole number of 32 or 64 bits has no form on vectors of double in Clang before
 *    version 18 or so (Clang 15 has none, Clang 22 has it; asked through the name of its builtin function),
 *    where each element is rounded by the form on one number. And that form is __frint32x in the arm_acle.h
 *    of such a Clang (Clang 15) where the documents of ARM, GCC and a later Clang say __rint32x.
 *  - LUTI4 on numbers of 16 bits takes its table of two vectors as one struct, and a method has each as a
 *    parameter of its own.
 */
/*
 * Half precision numbers (the classes HalfConvert, Fp16 and Fp16Fml of System.Runtime.Intrinsics.Extensions.Arm).
 * Such a number is its 16 bits in a vector of ushort to a method and float16_t to the compiler. The
 * conversions to and from float are instructions of every ARM64 CPU (HalfConvert); the arithmetic is the
 * extension "fp16" and the widening products are "fp16fml", and a macro of those is only used in a build
 * that has its extension. (Written by a generator.)
 */
#define CS2X_ARM_HD(value) vreinterpret_f16_u16(value)
#define CS2X_ARM_HQ(value) vreinterpretq_f16_u16(value)
#define cs2x_arm_vcvt_f32_f16(value) vcvt_f32_f16(CS2X_ARM_HD(value))
#define cs2x_arm_vcvt_high_f32_f16(value) vcvt_high_f32_f16(CS2X_ARM_HQ(value))
#define cs2x_arm_vcvt_f16_f32(value) vreinterpret_u16_f16(vcvt_f16_f32(value))
#define cs2x_arm_vcvt_high_f16_f32(lower, value) vreinterpretq_u16_f16(vcvt_high_f16_f32(CS2X_ARM_HD(lower), value))
#define cs2x_arm_vaddq_f16(a, b) vreinterpretq_u16_f16(vaddq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vsubq_f16(a, b) vreinterpretq_u16_f16(vsubq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vmulq_f16(a, b) vreinterpretq_u16_f16(vmulq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vdivq_f16(a, b) vreinterpretq_u16_f16(vdivq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vmaxq_f16(a, b) vreinterpretq_u16_f16(vmaxq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vminq_f16(a, b) vreinterpretq_u16_f16(vminq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vmaxnmq_f16(a, b) vreinterpretq_u16_f16(vmaxnmq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vminnmq_f16(a, b) vreinterpretq_u16_f16(vminnmq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vabdq_f16(a, b) vreinterpretq_u16_f16(vabdq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vmulxq_f16(a, b) vreinterpretq_u16_f16(vmulxq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vpaddq_f16(a, b) vreinterpretq_u16_f16(vpaddq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vpmaxq_f16(a, b) vreinterpretq_u16_f16(vpmaxq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vpminq_f16(a, b) vreinterpretq_u16_f16(vpminq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vpmaxnmq_f16(a, b) vreinterpretq_u16_f16(vpmaxnmq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vpminnmq_f16(a, b) vreinterpretq_u16_f16(vpminnmq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b)))
#define cs2x_arm_vabsq_f16(a) vreinterpretq_u16_f16(vabsq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vnegq_f16(a) vreinterpretq_u16_f16(vnegq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vsqrtq_f16(a) vreinterpretq_u16_f16(vsqrtq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vrndnq_f16(a) vreinterpretq_u16_f16(vrndnq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vrndaq_f16(a) vreinterpretq_u16_f16(vrndaq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vrndmq_f16(a) vreinterpretq_u16_f16(vrndmq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vrndpq_f16(a) vreinterpretq_u16_f16(vrndpq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vrndq_f16(a) vreinterpretq_u16_f16(vrndq_f16(CS2X_ARM_HQ(a)))
#define cs2x_arm_vfmaq_f16(a, b, c) vreinterpretq_u16_f16(vfmaq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b), CS2X_ARM_HQ(c)))
#define cs2x_arm_vfmsq_f16(a, b, c) vreinterpretq_u16_f16(vfmsq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b), CS2X_ARM_HQ(c)))
#define cs2x_arm_vceqq_f16(a, b) vceqq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcgtq_f16(a, b) vcgtq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcgeq_f16(a, b) vcgeq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcltq_f16(a, b) vcltq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcleq_f16(a, b) vcleq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcagtq_f16(a, b) vcagtq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcageq_f16(a, b) vcageq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcaltq_f16(a, b) vcaltq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcaleq_f16(a, b) vcaleq_f16(CS2X_ARM_HQ(a), CS2X_ARM_HQ(b))
#define cs2x_arm_vcvtq_s16_f16(a) vcvtq_s16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtq_u16_f16(a) vcvtq_u16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtnq_s16_f16(a) vcvtnq_s16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtnq_u16_f16(a) vcvtnq_u16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtaq_s16_f16(a) vcvtaq_s16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtaq_u16_f16(a) vcvtaq_u16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtmq_s16_f16(a) vcvtmq_s16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtmq_u16_f16(a) vcvtmq_u16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtpq_s16_f16(a) vcvtpq_s16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtpq_u16_f16(a) vcvtpq_u16_f16(CS2X_ARM_HQ(a))
#define cs2x_arm_vcvtq_f16_s16(a) vreinterpretq_u16_f16(vcvtq_f16_s16(a))
#define cs2x_arm_vcvtq_f16_u16(a) vreinterpretq_u16_f16(vcvtq_f16_u16(a))
#define cs2x_arm_vadd_f16(a, b) vreinterpret_u16_f16(vadd_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vsub_f16(a, b) vreinterpret_u16_f16(vsub_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vmul_f16(a, b) vreinterpret_u16_f16(vmul_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vdiv_f16(a, b) vreinterpret_u16_f16(vdiv_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vmax_f16(a, b) vreinterpret_u16_f16(vmax_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vmin_f16(a, b) vreinterpret_u16_f16(vmin_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vmaxnm_f16(a, b) vreinterpret_u16_f16(vmaxnm_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vminnm_f16(a, b) vreinterpret_u16_f16(vminnm_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vabd_f16(a, b) vreinterpret_u16_f16(vabd_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vmulx_f16(a, b) vreinterpret_u16_f16(vmulx_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vpadd_f16(a, b) vreinterpret_u16_f16(vpadd_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vpmax_f16(a, b) vreinterpret_u16_f16(vpmax_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vpmin_f16(a, b) vreinterpret_u16_f16(vpmin_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vpmaxnm_f16(a, b) vreinterpret_u16_f16(vpmaxnm_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vpminnm_f16(a, b) vreinterpret_u16_f16(vpminnm_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b)))
#define cs2x_arm_vabs_f16(a) vreinterpret_u16_f16(vabs_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vneg_f16(a) vreinterpret_u16_f16(vneg_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vsqrt_f16(a) vreinterpret_u16_f16(vsqrt_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vrndn_f16(a) vreinterpret_u16_f16(vrndn_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vrnda_f16(a) vreinterpret_u16_f16(vrnda_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vrndm_f16(a) vreinterpret_u16_f16(vrndm_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vrndp_f16(a) vreinterpret_u16_f16(vrndp_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vrnd_f16(a) vreinterpret_u16_f16(vrnd_f16(CS2X_ARM_HD(a)))
#define cs2x_arm_vfma_f16(a, b, c) vreinterpret_u16_f16(vfma_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b), CS2X_ARM_HD(c)))
#define cs2x_arm_vfms_f16(a, b, c) vreinterpret_u16_f16(vfms_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b), CS2X_ARM_HD(c)))
#define cs2x_arm_vceq_f16(a, b) vceq_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcgt_f16(a, b) vcgt_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcge_f16(a, b) vcge_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vclt_f16(a, b) vclt_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcle_f16(a, b) vcle_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcagt_f16(a, b) vcagt_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcage_f16(a, b) vcage_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcalt_f16(a, b) vcalt_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcale_f16(a, b) vcale_f16(CS2X_ARM_HD(a), CS2X_ARM_HD(b))
#define cs2x_arm_vcvt_s16_f16(a) vcvt_s16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvt_u16_f16(a) vcvt_u16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvtn_s16_f16(a) vcvtn_s16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvtn_u16_f16(a) vcvtn_u16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvta_s16_f16(a) vcvta_s16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvta_u16_f16(a) vcvta_u16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvtm_s16_f16(a) vcvtm_s16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvtm_u16_f16(a) vcvtm_u16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvtp_s16_f16(a) vcvtp_s16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvtp_u16_f16(a) vcvtp_u16_f16(CS2X_ARM_HD(a))
#define cs2x_arm_vcvt_f16_s16(a) vreinterpret_u16_f16(vcvt_f16_s16(a))
#define cs2x_arm_vcvt_f16_u16(a) vreinterpret_u16_f16(vcvt_f16_u16(a))
#define cs2x_arm_vfmlalq_low_f16(a, b, c) vfmlalq_low_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c))
#define cs2x_arm_vfmlslq_low_f16(a, b, c) vfmlslq_low_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c))
#define cs2x_arm_vfmlalq_high_f16(a, b, c) vfmlalq_high_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c))
#define cs2x_arm_vfmlslq_high_f16(a, b, c) vfmlslq_high_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c))
#define cs2x_arm_vfmlal_low_f16(a, b, c) vfmlal_low_f16(a, CS2X_ARM_HD(b), CS2X_ARM_HD(c))
#define cs2x_arm_vfmlsl_low_f16(a, b, c) vfmlsl_low_f16(a, CS2X_ARM_HD(b), CS2X_ARM_HD(c))
#define cs2x_arm_vfmlal_high_f16(a, b, c) vfmlal_high_f16(a, CS2X_ARM_HD(b), CS2X_ARM_HD(c))
#define cs2x_arm_vfmlsl_high_f16(a, b, c) vfmlsl_high_f16(a, CS2X_ARM_HD(b), CS2X_ARM_HD(c))
#define cs2x_arm_vfmlalq_laneq_low_f16(a, b, c, index) vfmlalq_laneq_low_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c), index)
#define cs2x_arm_vfmlslq_laneq_low_f16(a, b, c, index) vfmlslq_laneq_low_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c), index)
#define cs2x_arm_vfmlalq_laneq_high_f16(a, b, c, index) vfmlalq_laneq_high_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c), index)
#define cs2x_arm_vfmlslq_laneq_high_f16(a, b, c, index) vfmlslq_laneq_high_f16(a, CS2X_ARM_HQ(b), CS2X_ARM_HQ(c), index)

#define cs2x_arm_vbfdotq_f32(addend, left, right) vbfdotq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right))
#define cs2x_arm_vbfdotq_laneq_f32(addend, left, right, index) vbfdotq_laneq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right), index)
#define cs2x_arm_vbfmmlaq_f32(addend, left, right) vbfmmlaq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right))
#define cs2x_arm_vbfmlalbq_f32(addend, left, right) vbfmlalbq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right))
#define cs2x_arm_vbfmlaltq_f32(addend, left, right) vbfmlaltq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right))
#define cs2x_arm_vbfmlalbq_laneq_f32(addend, left, right, index) vbfmlalbq_laneq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right), index)
#define cs2x_arm_vbfmlaltq_laneq_f32(addend, left, right, index) vbfmlaltq_laneq_f32(addend, vreinterpretq_bf16_u16(left), vreinterpretq_bf16_u16(right), index)
#define cs2x_arm_vcvt_bf16_f32(value) vreinterpret_u16_bf16(vcvt_bf16_f32(value))
#define cs2x_arm_vcvtq_low_bf16_f32(value) vreinterpretq_u16_bf16(vcvtq_low_bf16_f32(value))
#define cs2x_arm_vcvtq_high_bf16_f32(lower, value) vreinterpretq_u16_bf16(vcvtq_high_bf16_f32(vreinterpretq_bf16_u16(lower), value))
#define cs2x_arm_vcvt_f32_bf16(value) vcvt_f32_bf16(vreinterpret_bf16_u16(value))
#define cs2x_arm_vcvtq_low_f32_bf16(value) vcvtq_low_f32_bf16(vreinterpretq_bf16_u16(value))
#define cs2x_arm_vcvtq_high_f32_bf16(value) vcvtq_high_f32_bf16(vreinterpretq_bf16_u16(value))

#if defined(CS2X_ARM_MSVC)
/*
 * Visual C++ has no function for the rounding to a whole number of 32 or 64 bits (FRINT32X,
 * FRINT32Z, FRINT64X, FRINT64Z) and none for the conversion of JavaScript (FJCVTZS; arm64_neon.h of 14.52),
 * and no way to write an instruction by its number. Both are in the level armv9-a, which every compiler has
 * to build, so with this compiler they are C code that computes what the instructions compute:
 *  - the rounding is the rounding of ARMv8.0 (FRINTX in the mode of the thread, FRINTZ toward zero), and a
 *    result that is no number of the integer type (too large, an infinity, a NaN) is the lowest number of
 *    that type, which is what the instruction returns;
 *  - the conversion cuts the fraction off and takes the result modulo 2^32, 0 for an infinity and a NaN.
 * The test Tests/Simd/IntrinsicsExtensionsArm holds them to the numbers the instructions give.
 */
#define CS2X_ARM_MSVC_ROUNDS(NAME, ROUNDQ, ROUND, LIMIT_F32, LIMIT_F64) \
CS2X_ARM_MSVC_ROUND_OF(NAME##q, float32x4_t, uint32x4_t, q, f32, 32, ROUNDQ, LIMIT_F32) \
CS2X_ARM_MSVC_ROUND_OF(NAME##q, float64x2_t, uint64x2_t, q, f64, 64, ROUNDQ, LIMIT_F64) \
CS2X_ARM_MSVC_ROUND_OF(NAME, float32x2_t, uint32x2_t, , f32, 32, ROUND, LIMIT_F32)
#define CS2X_ARM_MSVC_ROUND_OF(NAME, TYPE, MASK, Q, S, BITS, ROUND, LIMIT) \
CS2X_ARM_INLINE TYPE cs2x_arm_msvc_##NAME##_##S(TYPE value) \
{ \
	TYPE rounded = ROUND##_##S(value); \
	MASK fits = vand##Q##_u##BITS(vcge##Q##_##S(rounded, vdup##Q##_n_##S(-LIMIT)), vclt##Q##_##S(rounded, vdup##Q##_n_##S(LIMIT))); \
	return vbsl##Q##_##S(fits, rounded, vdup##Q##_n_##S(-LIMIT)); \
}
CS2X_ARM_MSVC_ROUNDS(vrnd32x, vrndxq, vrndx, 2147483648.0f, 2147483648.0)
CS2X_ARM_MSVC_ROUNDS(vrnd32z, vrndq, vrnd, 2147483648.0f, 2147483648.0)
CS2X_ARM_MSVC_ROUNDS(vrnd64x, vrndxq, vrndx, 9223372036854775808.0f, 9223372036854775808.0)
CS2X_ARM_MSVC_ROUNDS(vrnd64z, vrndq, vrnd, 9223372036854775808.0f, 9223372036854775808.0)
#define vrnd32xq_f32(value) cs2x_arm_msvc_vrnd32xq_f32(value)
#define vrnd32zq_f32(value) cs2x_arm_msvc_vrnd32zq_f32(value)
#define vrnd64xq_f32(value) cs2x_arm_msvc_vrnd64xq_f32(value)
#define vrnd64zq_f32(value) cs2x_arm_msvc_vrnd64zq_f32(value)
#define vrnd32x_f32(value) cs2x_arm_msvc_vrnd32x_f32(value)
#define vrnd32z_f32(value) cs2x_arm_msvc_vrnd32z_f32(value)
#define vrnd64x_f32(value) cs2x_arm_msvc_vrnd64x_f32(value)
#define vrnd64z_f32(value) cs2x_arm_msvc_vrnd64z_f32(value)
#define cs2x_arm_vrnd32xq_f64(value) cs2x_arm_msvc_vrnd32xq_f64(value)
#define cs2x_arm_vrnd32zq_f64(value) cs2x_arm_msvc_vrnd32zq_f64(value)
#define cs2x_arm_vrnd64xq_f64(value) cs2x_arm_msvc_vrnd64xq_f64(value)
#define cs2x_arm_vrnd64zq_f64(value) cs2x_arm_msvc_vrnd64zq_f64(value)
#define cs2x_arm_rint32xf(value) vgetq_lane_f32(cs2x_arm_msvc_vrnd32xq_f32(vdupq_n_f32(value)), 0)
#define cs2x_arm_rint32zf(value) vgetq_lane_f32(cs2x_arm_msvc_vrnd32zq_f32(vdupq_n_f32(value)), 0)
#define cs2x_arm_rint64xf(value) vgetq_lane_f32(cs2x_arm_msvc_vrnd64xq_f32(vdupq_n_f32(value)), 0)
#define cs2x_arm_rint64zf(value) vgetq_lane_f32(cs2x_arm_msvc_vrnd64zq_f32(vdupq_n_f32(value)), 0)
#define cs2x_arm_rint32x(value) vgetq_lane_f64(cs2x_arm_msvc_vrnd32xq_f64(vdupq_n_f64(value)), 0)
#define cs2x_arm_rint32z(value) vgetq_lane_f64(cs2x_arm_msvc_vrnd32zq_f64(vdupq_n_f64(value)), 0)
#define cs2x_arm_rint64x(value) vgetq_lane_f64(cs2x_arm_msvc_vrnd64xq_f64(vdupq_n_f64(value)), 0)
#define cs2x_arm_rint64z(value) vgetq_lane_f64(cs2x_arm_msvc_vrnd64zq_f64(vdupq_n_f64(value)), 0)

CS2X_ARM_INLINE int cs2x_arm_msvc_jcvt(double value)
{
	union { double number; unsigned __int64 bits; } parts;
	unsigned __int64 mantissa;
	unsigned int result;
	int exponent;
	parts.number = value;
	exponent = (int)((parts.bits >> 52) & 0x7FF) - 1023;
	/* below 1, an infinity or a NaN, or a multiple of 2^32 */
	if (exponent < 0 || exponent > 83) return 0;
	mantissa = (parts.bits & 0xFFFFFFFFFFFFFui64) | 0x10000000000000ui64;
	result = exponent >= 52 ? (unsigned int)(mantissa << (exponent - 52)) : (unsigned int)(mantissa >> (52 - exponent));
	return (int)((parts.bits >> 63) != 0 ? 0u - result : result);
}
#define __jcvt(value) cs2x_arm_msvc_jcvt(value)
#else
#if defined(__clang__) && !__has_builtin(__builtin_arm_rint32x)
#define cs2x_arm_rint32x(value) __frint32x(value)
#define cs2x_arm_rint32z(value) __frint32z(value)
#define cs2x_arm_rint64x(value) __frint64x(value)
#define cs2x_arm_rint64z(value) __frint64z(value)
#define cs2x_arm_rint32xf(value) __frint32xf(value)
#define cs2x_arm_rint32zf(value) __frint32zf(value)
#define cs2x_arm_rint64xf(value) __frint64xf(value)
#define cs2x_arm_rint64zf(value) __frint64zf(value)
#else
#define cs2x_arm_rint32x(value) __rint32x(value)
#define cs2x_arm_rint32z(value) __rint32z(value)
#define cs2x_arm_rint64x(value) __rint64x(value)
#define cs2x_arm_rint64z(value) __rint64z(value)
#define cs2x_arm_rint32xf(value) __rint32xf(value)
#define cs2x_arm_rint32zf(value) __rint32zf(value)
#define cs2x_arm_rint64xf(value) __rint64xf(value)
#define cs2x_arm_rint64zf(value) __rint64zf(value)
#endif

#if defined(__clang__) && defined(__ARM_FEATURE_FRINT) && !__has_builtin(__builtin_neon_vrnd32xq_f64)
#define CS2X_ARM_NEON_ROUND_F64(NAME, ONE) \
CS2X_ARM_INLINE float64x2_t cs2x_arm_##NAME##_f64(float64x2_t value) { return vsetq_lane_f64(ONE(vgetq_lane_f64(value, 1)), vdupq_n_f64(ONE(vgetq_lane_f64(value, 0))), 1); }
CS2X_ARM_NEON_ROUND_F64(vrnd32xq, cs2x_arm_rint32x)
CS2X_ARM_NEON_ROUND_F64(vrnd32zq, cs2x_arm_rint32z)
CS2X_ARM_NEON_ROUND_F64(vrnd64xq, cs2x_arm_rint64x)
CS2X_ARM_NEON_ROUND_F64(vrnd64zq, cs2x_arm_rint64z)
#else
#define cs2x_arm_vrnd32xq_f64(value) vrnd32xq_f64(value)
#define cs2x_arm_vrnd32zq_f64(value) vrnd32zq_f64(value)
#define cs2x_arm_vrnd64xq_f64(value) vrnd64xq_f64(value)
#define cs2x_arm_vrnd64zq_f64(value) vrnd64zq_f64(value)
#endif
#endif

CS2X_ARM_INLINE uint16x8x2_t cs2x_arm_neon_pair_u16(uint16x8_t first, uint16x8_t second) { uint16x8x2_t pair; pair.val[0] = first; pair.val[1] = second; return pair; }
CS2X_ARM_INLINE int16x8x2_t cs2x_arm_neon_pair_s16(int16x8_t first, int16x8_t second) { int16x8x2_t pair; pair.val[0] = first; pair.val[1] = second; return pair; }
#define cs2x_arm_vluti4q_laneq_u16_x2(table0, table1, indices, index) vluti4q_laneq_u16_x2(cs2x_arm_neon_pair_u16(table0, table1), indices, index)
#define cs2x_arm_vluti4q_laneq_s16_x2(table0, table1, indices, index) vluti4q_laneq_s16_x2(cs2x_arm_neon_pair_s16(table0, table1), indices, index)

#endif /* CS2X_ARM_LEVEL >= 1 */

/*
 * SME2 ("cs2x --simd-extension sme2"; the class System.Runtime.Intrinsics.Extensions.Arm.Sme). The instructions run in
 * the streaming mode of the CPU, which has registers of its own width (512 bits on the CPUs of Apple) and, on
 * those CPUs, none of the NEON instructions the rest of a program is made of. So no method of the class is an
 * instruction: each function here is a whole operation over memory, which enters the mode, works and leaves
 * it (__arm_locally_streaming), with the ZA array as its own (__arm_new("za")) where it uses it. A function
 * calls nothing, so nothing of the program runs in the mode.
 *
 * The results do not depend on the width of the registers: a sum of products is added up in the order of
 * its terms, each term with one rounding (FMOPA and FMLA are fused), and the dot product of floating point
 * numbers keeps a fixed number of running sums (16 of float, 8 of double), which it adds in pairs at the
 * end. With registers below 512 bits those sums go through memory; that path was not run (no test machine).
 */
#if CS2X_ARM_EXTENSION_SME2
#include <arm_sme.h>

/*
 * Never part of its caller: what the compiler keeps in a vector register across the end of the mode it
 * reads back with an instruction of the mode (see the dot product below), and code of a caller that was
 * mixed into such a function could be kept that way too.
 */
#define CS2X_ARM_SME_OPERATION __arm_locally_streaming __arm_new("za") static __attribute__((__noinline__, __unused__))
#define CS2X_ARM_SME_STREAMING __arm_locally_streaming static __attribute__((__noinline__, __unused__))
/*
 * The outer products of double precision numbers are an option of SME (FEAT_SME_F64F64, the extension
 * "smef64f64"), and neither compiler defines a macro for it: the functions with them say so themselves, and
 * are only called in a build that has the option.
 */
#define CS2X_ARM_SME_SINGLE
#define CS2X_ARM_SME_DOUBLE __attribute__((target("+sme-f64f64")))

/* the width of the registers in streaming mode, in bits; RDSVL needs no mode */
CS2X_ARM_INLINE int32_t cs2x_arm_sme_vector_bits(void) { return (int32_t)(svcntsb() * 8); }

/*
 * destination[row, column] = left[row] * right[column] + destination[row, column], or the same with the
 * product negated: one FMOPA or FMOPS for each block of the ZA tile 0, whose lines are read from the
 * destination and written back.
 */
#define CS2X_ARM_SME_OUTER(option_, name_, type_, vector_, bits_, suffix_, count_, tileMask_) \
	option_ CS2X_ARM_SME_OPERATION void name_(const type_* left, int32_t rowCount, const type_* right, int32_t columnCount, type_* destination, int32_t subtract) \
	{ \
		uint64_t width = count_(), rows = (uint64_t)rowCount, columns = (uint64_t)columnCount, row, column, line; \
		for (row = 0; row < rows; row += width) \
		{ \
			svbool_t rowMask = svwhilelt_b##bits_##_u64(row, rows); \
			uint64_t lines = rows - row < width ? rows - row : width; \
			vector_ leftPart = svld1_##suffix_(rowMask, left + row); \
			for (column = 0; column < columns; column += width) \
			{ \
				svbool_t columnMask = svwhilelt_b##bits_##_u64(column, columns); \
				type_* block = destination + row * columns + column; \
				for (line = 0; line < lines; line++) svld1_hor_za##bits_(0, (uint32_t)line, columnMask, block + line * columns); \
				if (subtract) svmops_za##bits_##_##suffix_##_m(0, rowMask, columnMask, leftPart, svld1_##suffix_(columnMask, right + column)); \
				else svmopa_za##bits_##_##suffix_##_m(0, rowMask, columnMask, leftPart, svld1_##suffix_(columnMask, right + column)); \
				for (line = 0; line < lines; line++) svst1_hor_za##bits_(0, (uint32_t)line, columnMask, block + line * columns); \
			} \
		} \
	}
CS2X_ARM_SME_OUTER(CS2X_ARM_SME_SINGLE, cs2x_arm_sme_outer_f32, float, svfloat32_t, 32, f32, svcntw, 0x11)
CS2X_ARM_SME_OUTER(CS2X_ARM_SME_DOUBLE, cs2x_arm_sme_outer_f64, double, svfloat64_t, 64, f64, svcntd, 0x01)

/*
 * destination (rows x columns) = left (rows x inner) * right (inner x columns), or that added to the
 * destination, all three row by row in memory. A block of the destination is tile 0. The rows of left that
 * belong to it are read into the lines of tile 1, so that a column of tile 1 is a column of left (streaming
 * mode has no instruction that gathers), and one FMOPA adds the products of such a column and a row of right.
 */
#define CS2X_ARM_SME_MULTIPLY(option_, name_, type_, vector_, bits_, suffix_, count_, accumulator_) \
	option_ CS2X_ARM_SME_OPERATION void name_(const type_* left, const type_* right, type_* destination, int32_t rowCount, int32_t innerCount, int32_t columnCount, int32_t add) \
	{ \
		uint64_t width = count_(), rows = (uint64_t)rowCount, inner = (uint64_t)innerCount, columns = (uint64_t)columnCount, row, column, at, line, k; \
		for (row = 0; row < rows; row += width) \
		{ \
			svbool_t rowMask = svwhilelt_b##bits_##_u64(row, rows); \
			uint64_t lines = rows - row < width ? rows - row : width; \
			for (column = 0; column < columns; column += width) \
			{ \
				svbool_t columnMask = svwhilelt_b##bits_##_u64(column, columns); \
				type_* block = destination + row * columns + column; \
				if (add) { for (line = 0; line < lines; line++) svld1_hor_za##bits_(0, (uint32_t)line, columnMask, block + line * columns); } \
				else svzero_mask_za(accumulator_); \
				for (at = 0; at < inner; at += width) \
				{ \
					svbool_t innerMask = svwhilelt_b##bits_##_u64(at, inner); \
					uint64_t count = inner - at < width ? inner - at : width; \
					for (line = 0; line < lines; line++) svld1_hor_za##bits_(1, (uint32_t)line, innerMask, left + (row + line) * inner + at); \
					for (k = 0; k < count; k++) \
					{ \
						svmopa_za##bits_##_##suffix_##_m(0, rowMask, columnMask, \
							svread_ver_za##bits_##_##suffix_##_m(svdup_##suffix_(0), rowMask, 1, (uint32_t)k), \
							svld1_##suffix_(columnMask, right + (at + k) * columns + column)); \
					} \
				} \
				for (line = 0; line < lines; line++) svst1_hor_za##bits_(0, (uint32_t)line, columnMask, block + line * columns); \
			} \
		} \
	}
CS2X_ARM_SME_MULTIPLY(CS2X_ARM_SME_SINGLE, cs2x_arm_sme_multiply_f32, float, svfloat32_t, 32, f32, svcntw, 0x11)
CS2X_ARM_SME_MULTIPLY(CS2X_ARM_SME_DOUBLE, cs2x_arm_sme_multiply_f64, double, svfloat64_t, 64, f64, svcntd, 0x01)

/*
 * The dot product of floating point numbers: element i is added to running sum i modulo 16 (8 for double)
 * as left[i] * right[i] with one rounding, and the sums are then added in pairs (0+1, 2+3, ..., then those
 * in pairs, and so on). The result is written to memory and not returned: Apple Clang 21 computes a
 * floating point number such a function returns after it has left streaming mode, with instructions that
 * exist only in that mode on a CPU of Apple (the program ends with an illegal instruction at -O2).
 */
#define CS2X_ARM_SME_DOT_FLOAT(name_, type_, vector_, bits_, suffix_, count_, sums_) \
	CS2X_ARM_SME_STREAMING void name_(const type_* left, const type_* right, int64_t length, type_* result) \
	{ \
		type_ sums[sums_]; \
		uint64_t lanes = count_(), total = (uint64_t)length, at; \
		int i, step; \
		for (i = 0; i < sums_; i++) sums[i] = 0; \
		if (lanes >= sums_) \
		{ \
			svbool_t all = svwhilelt_b##bits_##_u64(0, sums_); \
			vector_ running = svdup_##suffix_(0); \
			for (at = 0; at < total; at += sums_) \
			{ \
				svbool_t mask = svand_b_z(all, all, svwhilelt_b##bits_##_u64(at, total)); \
				running = svmla_##suffix_##_m(mask, running, svld1_##suffix_(mask, left + at), svld1_##suffix_(mask, right + at)); \
			} \
			svst1_##suffix_(all, sums, running); \
		} \
		else \
		{ \
			svbool_t all = svptrue_b##bits_(); \
			for (at = 0; at < total; at += lanes) \
			{ \
				svbool_t mask = svwhilelt_b##bits_##_u64(at, total); \
				type_* part = sums + (at & (sums_ - 1)); \
				svst1_##suffix_(all, part, svmla_##suffix_##_m(mask, svld1_##suffix_(all, part), svld1_##suffix_(mask, left + at), svld1_##suffix_(mask, right + at))); \
			} \
		} \
		for (step = 1; step < sums_; step *= 2) \
		{ \
			for (i = 0; i < sums_; i += 2 * step) sums[i] += sums[i + step]; \
		} \
		*result = sums[0]; \
	}
CS2X_ARM_SME_DOT_FLOAT(cs2x_arm_sme_dot_f32, float, svfloat32_t, 32, f32, svcntw, 16)
CS2X_ARM_SME_DOT_FLOAT(cs2x_arm_sme_dot_f64, double, svfloat64_t, 64, f64, svcntd, 8)

/*
 * The dot product of bytes, as a 64 bit number: SME2 adds the products of four vectors at once to four
 * lines of the ZA array, four products for each element of 32 bits. Such an element holds 8192 rounds of
 * them, so the lines are added up and cleared in time.
 */
#define CS2X_ARM_SME_DOT_BYTES(name_, type_, result_, vector_, suffix_, sum_) \
	CS2X_ARM_SME_OPERATION result_ name_(const type_* left, const type_* right, int64_t length) \
	{ \
		uint64_t total = (uint64_t)length, at = 0, step = svcntb() * 4; \
		uint32_t rounds = 0; \
		result_ result = 0; \
		svzero_za(); \
		while (at < total) \
		{ \
			svcount_t mask = svwhilelt_c8_u64(at, total, 4); \
			svdot_za32_##suffix_##_vg1x4(0, svld1_##suffix_##_x4(mask, left + at), svld1_##suffix_##_x4(mask, right + at)); \
			at += step; \
			if (++rounds == 8192 || at >= total) \
			{ \
				vector_ lines = svread_za32_##sum_##_vg1x4(0); \
				svbool_t all = svptrue_b32(); \
				result += (result_)svaddv_##sum_(all, svget4_##sum_(lines, 0)) + (result_)svaddv_##sum_(all, svget4_##sum_(lines, 1)) \
					+ (result_)svaddv_##sum_(all, svget4_##sum_(lines, 2)) + (result_)svaddv_##sum_(all, svget4_##sum_(lines, 3)); \
				svzero_za(); \
				rounds = 0; \
			} \
		} \
		return result; \
	}
CS2X_ARM_SME_DOT_BYTES(cs2x_arm_sme_dot_s8, int8_t, int64_t, svint32x4_t, s8, s32)
CS2X_ARM_SME_DOT_BYTES(cs2x_arm_sme_dot_u8, uint8_t, uint64_t, svuint32x4_t, u8, u32)

/* The dot product of 16 bit numbers, as a 64 bit number: four products for each element of 64 bits (SDOT, UDOT). */
#define CS2X_ARM_SME_DOT_WORDS(name_, type_, result_, vector_, suffix_, sum_) \
	CS2X_ARM_SME_STREAMING result_ name_(const type_* left, const type_* right, int64_t length) \
	{ \
		uint64_t total = (uint64_t)length, at, step = svcnth(); \
		vector_ running = svdup_##sum_(0); \
		for (at = 0; at < total; at += step) \
		{ \
			svbool_t mask = svwhilelt_b16_u64(at, total); \
			running = svdot_##sum_(running, svld1_##suffix_(mask, left + at), svld1_##suffix_(mask, right + at)); \
		} \
		return (result_)svaddv_##sum_(svptrue_b64(), running); \
	}
CS2X_ARM_SME_DOT_WORDS(cs2x_arm_sme_dot_s16, int16_t, int64_t, svint64_t, s16, s64)
CS2X_ARM_SME_DOT_WORDS(cs2x_arm_sme_dot_u16, uint16_t, uint64_t, svuint64_t, u16, u64)
/*
 * The dot product of floating point numbers as a function that returns it. The operation itself writes its
 * result to an address: what a function returns from the streaming mode in a vector register, a compiler has
 * computed after the end of the mode with an instruction of the mode (seen with Apple Clang 21).
 */
static __attribute__((__noinline__, __unused__)) cs2x_single cs2x_arm_sme_dot_f32_value(const cs2x_single* left, const cs2x_single* right, cs2x_int64 length) { cs2x_single result; cs2x_arm_sme_dot_f32(left, right, length, &result); return result; }
static __attribute__((__noinline__, __unused__)) cs2x_double cs2x_arm_sme_dot_f64_value(const cs2x_double* left, const cs2x_double* right, cs2x_int64 length) { cs2x_double result; cs2x_arm_sme_dot_f64(left, right, length, &result); return result; }
#endif

/* ---- System.Runtime.Intrinsics.Extensions.Arm.HalfConvert ---- */
#if 1 /* cs2x-feature: intrinsics-arm-halfconvert */
#define CS2X_ARM_HAS_HALFCONVERT (CS2X_ARM_LEVEL >= 1)
#define cs2x_arm_HalfConvert_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_HALFCONVERT)
#if CS2X_ARM_HAS_HALFCONVERT
#define cs2x_arm_HalfConvert_ConvertToSingle_v64u16(a) cs2x_arm_v128_single(cs2x_arm_vcvt_f32_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_HalfConvert_ConvertToSingleUpper_v128u16(a) cs2x_arm_v128_single(cs2x_arm_vcvt_high_f32_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_HalfConvert_ConvertToHalf_v128f32(a) cs2x_arm_v64_uint16(cs2x_arm_vcvt_f16_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_HalfConvert_ConvertToHalfUpper_v64u16_v128f32(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcvt_high_f16_f32(cs2x_arm_r64_uint16(a), cs2x_arm_r128_single(b)))
#define cs2x_arm_HalfConvert_ConvertToSingle_u16(a) ((cs2x_single)vgetq_lane_f32(cs2x_arm_vcvt_f32_f16(vset_lane_u16(a, vdup_n_u16(0), 0)), 0))
#define cs2x_arm_HalfConvert_ConvertToHalf_f32(a) ((cs2x_uint16)vget_lane_u16(cs2x_arm_vcvt_f16_f32(vsetq_lane_f32(a, vdupq_n_f32(0), 0)), 0))
#else
#define cs2x_arm_HalfConvert_ConvertToSingle_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_HalfConvert_ConvertToSingleUpper_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_HalfConvert_ConvertToHalf_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_HalfConvert_ConvertToHalfUpper_v64u16_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_HalfConvert_ConvertToSingle_u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#define cs2x_arm_HalfConvert_ConvertToHalf_f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint16)
#endif
#define CS2X_ARM_HAS_HALFCONVERT_ARM64 (CS2X_ARM_LEVEL >= 1)
#define cs2x_arm_HalfConvert_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_HALFCONVERT_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Fp16 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-fp16 */
#define CS2X_ARM_HAS_FP16 CS2X_ARM_EXTENSION_FP16
#define cs2x_arm_Fp16_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FP16)
#if CS2X_ARM_HAS_FP16
#define cs2x_arm_Fp16_Add_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vaddq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_Subtract_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vsubq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_Multiply_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vmulq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_Divide_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vdivq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_Max_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vmaxq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_Min_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vminq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MaxNumber_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vmaxnmq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MinNumber_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vminnmq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteDifference_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vabdq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MultiplyExtended_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vmulxq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_AddPairwise_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vpaddq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MaxPairwise_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vpmaxq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MinPairwise_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vpminq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MaxNumberPairwise_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vpmaxnmq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_MinNumberPairwise_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vpminnmq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_Abs_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vabsq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_Negate_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vnegq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_Sqrt_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vsqrtq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_RoundToNearest_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vrndnq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_RoundAwayFromZero_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vrndaq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_RoundToNegativeInfinity_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vrndmq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_RoundToPositiveInfinity_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vrndpq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_RoundToZero_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vrndq_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_FusedMultiplyAdd_v128u16_v128u16_v128u16(a, b, c) cs2x_arm_v128_uint16(cs2x_arm_vfmaq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Fp16_FusedMultiplySubtract_v128u16_v128u16_v128u16(a, b, c) cs2x_arm_v128_uint16(cs2x_arm_vfmsq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Fp16_CompareEqual_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vceqq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_CompareGreaterThan_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcgtq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_CompareGreaterThanOrEqual_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcgeq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_CompareLessThan_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcltq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_CompareLessThanOrEqual_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcleq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThan_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcagtq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThanOrEqual_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcageq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareLessThan_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcaltq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareLessThanOrEqual_v128u16_v128u16(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcaleq_f16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToZero_v128u16(a) cs2x_arm_v128_int16(cs2x_arm_vcvtq_s16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToZero_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtq_u16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToEven_v128u16(a) cs2x_arm_v128_int16(cs2x_arm_vcvtnq_s16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToEven_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtnq_u16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundAwayFromZero_v128u16(a) cs2x_arm_v128_int16(cs2x_arm_vcvtaq_s16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundAwayFromZero_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtaq_u16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToNegativeInfinity_v128u16(a) cs2x_arm_v128_int16(cs2x_arm_vcvtmq_s16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToNegativeInfinity_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtmq_u16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToPositiveInfinity_v128u16(a) cs2x_arm_v128_int16(cs2x_arm_vcvtpq_s16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToPositiveInfinity_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtpq_u16_f16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_ConvertToHalf_v128i16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtq_f16_s16(cs2x_arm_r128_int16(a)))
#define cs2x_arm_Fp16_ConvertToHalfUnsigned_v128u16(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtq_f16_u16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Fp16_Add_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vadd_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_Subtract_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vsub_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_Multiply_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vmul_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_Divide_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vdiv_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_Max_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vmax_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_Min_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vmin_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MaxNumber_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vmaxnm_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MinNumber_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vminnm_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteDifference_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vabd_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MultiplyExtended_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vmulx_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_AddPairwise_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vpadd_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MaxPairwise_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vpmax_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MinPairwise_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vpmin_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MaxNumberPairwise_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vpmaxnm_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_MinNumberPairwise_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vpminnm_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_Abs_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vabs_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_Negate_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vneg_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_Sqrt_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vsqrt_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_RoundToNearest_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vrndn_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_RoundAwayFromZero_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vrnda_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_RoundToNegativeInfinity_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vrndm_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_RoundToPositiveInfinity_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vrndp_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_RoundToZero_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vrnd_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_FusedMultiplyAdd_v64u16_v64u16_v64u16(a, b, c) cs2x_arm_v64_uint16(cs2x_arm_vfma_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b), cs2x_arm_r64_uint16(c)))
#define cs2x_arm_Fp16_FusedMultiplySubtract_v64u16_v64u16_v64u16(a, b, c) cs2x_arm_v64_uint16(cs2x_arm_vfms_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b), cs2x_arm_r64_uint16(c)))
#define cs2x_arm_Fp16_CompareEqual_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vceq_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_CompareGreaterThan_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcgt_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_CompareGreaterThanOrEqual_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcge_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_CompareLessThan_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vclt_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_CompareLessThanOrEqual_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcle_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThan_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcagt_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThanOrEqual_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcage_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareLessThan_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcalt_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_AbsoluteCompareLessThanOrEqual_v64u16_v64u16(a, b) cs2x_arm_v64_uint16(cs2x_arm_vcale_f16(cs2x_arm_r64_uint16(a), cs2x_arm_r64_uint16(b)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToZero_v64u16(a) cs2x_arm_v64_int16(cs2x_arm_vcvt_s16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToZero_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvt_u16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToEven_v64u16(a) cs2x_arm_v64_int16(cs2x_arm_vcvtn_s16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToEven_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvtn_u16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundAwayFromZero_v64u16(a) cs2x_arm_v64_int16(cs2x_arm_vcvta_s16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundAwayFromZero_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvta_u16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToNegativeInfinity_v64u16(a) cs2x_arm_v64_int16(cs2x_arm_vcvtm_s16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToNegativeInfinity_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvtm_u16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToInt16RoundToPositiveInfinity_v64u16(a) cs2x_arm_v64_int16(cs2x_arm_vcvtp_s16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToUInt16RoundToPositiveInfinity_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvtp_u16_f16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Fp16_ConvertToHalf_v64i16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvt_f16_s16(cs2x_arm_r64_int16(a)))
#define cs2x_arm_Fp16_ConvertToHalfUnsigned_v64u16(a) cs2x_arm_v64_uint16(cs2x_arm_vcvt_f16_u16(cs2x_arm_r64_uint16(a)))
#else
#define cs2x_arm_Fp16_Add_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Subtract_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Multiply_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Divide_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Max_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Min_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MaxNumber_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MinNumber_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_AbsoluteDifference_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MultiplyExtended_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_AddPairwise_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MaxPairwise_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MinPairwise_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MaxNumberPairwise_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_MinNumberPairwise_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Abs_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Negate_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Sqrt_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_RoundToNearest_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_RoundAwayFromZero_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_RoundToNegativeInfinity_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_RoundToPositiveInfinity_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_RoundToZero_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_FusedMultiplyAdd_v128u16_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_FusedMultiplySubtract_v128u16_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_CompareEqual_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_CompareGreaterThan_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_CompareGreaterThanOrEqual_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_CompareLessThan_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_CompareLessThanOrEqual_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThan_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThanOrEqual_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareLessThan_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareLessThanOrEqual_v128u16_v128u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToZero_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToZero_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToEven_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToEven_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundAwayFromZero_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundAwayFromZero_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToNegativeInfinity_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToNegativeInfinity_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToPositiveInfinity_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToPositiveInfinity_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToHalf_v128i16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_ConvertToHalfUnsigned_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Fp16_Add_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Subtract_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Multiply_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Divide_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Max_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Min_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MaxNumber_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MinNumber_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_AbsoluteDifference_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MultiplyExtended_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_AddPairwise_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MaxPairwise_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MinPairwise_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MaxNumberPairwise_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_MinNumberPairwise_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Abs_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Negate_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_Sqrt_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_RoundToNearest_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_RoundAwayFromZero_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_RoundToNegativeInfinity_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_RoundToPositiveInfinity_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_RoundToZero_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_FusedMultiplyAdd_v64u16_v64u16_v64u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_FusedMultiplySubtract_v64u16_v64u16_v64u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_CompareEqual_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_CompareGreaterThan_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_CompareGreaterThanOrEqual_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_CompareLessThan_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_CompareLessThanOrEqual_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThan_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareGreaterThanOrEqual_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareLessThan_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_AbsoluteCompareLessThanOrEqual_v64u16_v64u16(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToZero_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToZero_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToEven_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToEven_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundAwayFromZero_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundAwayFromZero_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToNegativeInfinity_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToNegativeInfinity_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToInt16RoundToPositiveInfinity_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int16)
#define cs2x_arm_Fp16_ConvertToUInt16RoundToPositiveInfinity_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToHalf_v64i16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Fp16_ConvertToHalfUnsigned_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#endif
#define CS2X_ARM_HAS_FP16_ARM64 CS2X_ARM_EXTENSION_FP16
#define cs2x_arm_Fp16_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FP16_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Fp16Fml ---- */
#if 1 /* cs2x-feature: intrinsics-arm-fp16fml */
#define CS2X_ARM_HAS_FP16FML CS2X_ARM_EXTENSION_FP16FML
#define cs2x_arm_Fp16Fml_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FP16FML)
#if CS2X_ARM_HAS_FP16FML
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndAdd_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vfmlalq_low_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndSubtract_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vfmlslq_low_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndAdd_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vfmlalq_high_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndSubtract_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vfmlslq_high_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndAdd_v64f32_v64u16_v64u16(a, b, c) cs2x_arm_v64_single(cs2x_arm_vfmlal_low_f16(cs2x_arm_r64_single(a), cs2x_arm_r64_uint16(b), cs2x_arm_r64_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndSubtract_v64f32_v64u16_v64u16(a, b, c) cs2x_arm_v64_single(cs2x_arm_vfmlsl_low_f16(cs2x_arm_r64_single(a), cs2x_arm_r64_uint16(b), cs2x_arm_r64_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndAdd_v64f32_v64u16_v64u16(a, b, c) cs2x_arm_v64_single(cs2x_arm_vfmlal_high_f16(cs2x_arm_r64_single(a), cs2x_arm_r64_uint16(b), cs2x_arm_r64_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndSubtract_v64f32_v64u16_v64u16(a, b, c) cs2x_arm_v64_single(cs2x_arm_vfmlsl_high_f16(cs2x_arm_r64_single(a), cs2x_arm_r64_uint16(b), cs2x_arm_r64_uint16(c)))
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vfmlalq_laneq_low_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerBySelectedScalarAndSubtract_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vfmlslq_laneq_low_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vfmlalq_laneq_high_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperBySelectedScalarAndSubtract_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vfmlslq_laneq_high_f16(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#else
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndAdd_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndSubtract_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndAdd_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndSubtract_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndAdd_v64f32_v64u16_v64u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerAndSubtract_v64f32_v64u16_v64u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndAdd_v64f32_v64u16_v64u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperAndSubtract_v64f32_v64u16_v64u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningLowerBySelectedScalarAndSubtract_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fp16Fml_MultiplyWideningUpperBySelectedScalarAndSubtract_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#endif
#define CS2X_ARM_HAS_FP16FML_ARM64 CS2X_ARM_EXTENSION_FP16FML
#define cs2x_arm_Fp16Fml_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FP16FML_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Bf16 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-bf16 */
#define CS2X_ARM_HAS_BF16 CS2X_ARM_EXTENSION_BF16
#define cs2x_arm_Bf16_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_BF16)
#if CS2X_ARM_HAS_BF16
#define cs2x_arm_Bf16_DotProduct_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vbfdotq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Bf16_DotProductBySelectedPair_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vbfdotq_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#define cs2x_arm_Bf16_MatrixMultiplyAdd_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vbfmmlaq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Bf16_MultiplyWideningEvenAndAdd_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vbfmlalbq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Bf16_MultiplyWideningOddAndAdd_v128f32_v128u16_v128u16(a, b, c) cs2x_arm_v128_single(cs2x_arm_vbfmlaltq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c)))
#define cs2x_arm_Bf16_MultiplyWideningEvenBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vbfmlalbq_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#define cs2x_arm_Bf16_MultiplyWideningOddBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) cs2x_arm_v128_single(cs2x_arm_vbfmlaltq_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_uint16(c), (d)))
#define cs2x_arm_Bf16_ConvertToBFloat16_v128f32(a) cs2x_arm_v64_uint16(cs2x_arm_vcvt_bf16_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_Bf16_ConvertToBFloat16Lower_v128f32(a) cs2x_arm_v128_uint16(cs2x_arm_vcvtq_low_bf16_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_Bf16_ConvertToBFloat16Upper_v128u16_v128f32(a, b) cs2x_arm_v128_uint16(cs2x_arm_vcvtq_high_bf16_f32(cs2x_arm_r128_uint16(a), cs2x_arm_r128_single(b)))
#define cs2x_arm_Bf16_ConvertToSingle_v64u16(a) cs2x_arm_v128_single(cs2x_arm_vcvt_f32_bf16(cs2x_arm_r64_uint16(a)))
#define cs2x_arm_Bf16_ConvertToSingleLower_v128u16(a) cs2x_arm_v128_single(cs2x_arm_vcvtq_low_f32_bf16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Bf16_ConvertToSingleUpper_v128u16(a) cs2x_arm_v128_single(cs2x_arm_vcvtq_high_f32_bf16(cs2x_arm_r128_uint16(a)))
#define cs2x_arm_Bf16_ConvertToBFloat16_f32(a) ((cs2x_uint16)vgetq_lane_u16(cs2x_arm_vcvtq_low_bf16_f32(vsetq_lane_f32(a, vdupq_n_f32(0), 0)), 0))
#define cs2x_arm_Bf16_ConvertToSingle_u16(a) ((cs2x_single)vgetq_lane_f32(cs2x_arm_vcvtq_low_f32_bf16(vsetq_lane_u16(a, vdupq_n_u16(0), 0)), 0))
#else
#define cs2x_arm_Bf16_DotProduct_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_DotProductBySelectedPair_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_MatrixMultiplyAdd_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_MultiplyWideningEvenAndAdd_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_MultiplyWideningOddAndAdd_v128f32_v128u16_v128u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_MultiplyWideningEvenBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_MultiplyWideningOddBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_ConvertToBFloat16_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_uint16)
#define cs2x_arm_Bf16_ConvertToBFloat16Lower_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Bf16_ConvertToBFloat16Upper_v128u16_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Bf16_ConvertToSingle_v64u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_ConvertToSingleLower_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_ConvertToSingleUpper_v128u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Bf16_ConvertToBFloat16_f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint16)
#define cs2x_arm_Bf16_ConvertToSingle_u16(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#endif
#define CS2X_ARM_HAS_BF16_ARM64 CS2X_ARM_EXTENSION_BF16
#define cs2x_arm_Bf16_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_BF16_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.I8mm ---- */
#if 1 /* cs2x-feature: intrinsics-arm-i8mm */
#define CS2X_ARM_HAS_I8MM CS2X_ARM_EXTENSION_I8MM
#define cs2x_arm_I8mm_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_I8MM)
#if CS2X_ARM_HAS_I8MM
#define cs2x_arm_I8mm_DotProduct_v128i32_v128u8_v128i8(a, b, c) cs2x_arm_v128_int32(vusdotq_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_byte(b), cs2x_arm_r128_sbyte(c)))
#define cs2x_arm_I8mm_DotProduct_v64i32_v64u8_v64i8(a, b, c) cs2x_arm_v64_int32(vusdot_s32(cs2x_arm_r64_int32(a), cs2x_arm_r64_byte(b), cs2x_arm_r64_sbyte(c)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128u8_v128i8_u8(a, b, c, d) cs2x_arm_v128_int32(vusdotq_laneq_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_byte(b), cs2x_arm_r128_sbyte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128u8_v64i8_u8(a, b, c, d) cs2x_arm_v128_int32(vusdotq_lane_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_byte(b), cs2x_arm_r64_sbyte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64u8_v128i8_u8(a, b, c, d) cs2x_arm_v64_int32(vusdot_laneq_s32(cs2x_arm_r64_int32(a), cs2x_arm_r64_byte(b), cs2x_arm_r128_sbyte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64u8_v64i8_u8(a, b, c, d) cs2x_arm_v64_int32(vusdot_lane_s32(cs2x_arm_r64_int32(a), cs2x_arm_r64_byte(b), cs2x_arm_r64_sbyte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128i8_v128u8_u8(a, b, c, d) cs2x_arm_v128_int32(vsudotq_laneq_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_sbyte(b), cs2x_arm_r128_byte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128i8_v64u8_u8(a, b, c, d) cs2x_arm_v128_int32(vsudotq_lane_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_sbyte(b), cs2x_arm_r64_byte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64i8_v128u8_u8(a, b, c, d) cs2x_arm_v64_int32(vsudot_laneq_s32(cs2x_arm_r64_int32(a), cs2x_arm_r64_sbyte(b), cs2x_arm_r128_byte(c), (d)))
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64i8_v64u8_u8(a, b, c, d) cs2x_arm_v64_int32(vsudot_lane_s32(cs2x_arm_r64_int32(a), cs2x_arm_r64_sbyte(b), cs2x_arm_r64_byte(c), (d)))
#define cs2x_arm_I8mm_MatrixMultiplyAdd_v128i32_v128i8_v128i8(a, b, c) cs2x_arm_v128_int32(vmmlaq_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_sbyte(b), cs2x_arm_r128_sbyte(c)))
#define cs2x_arm_I8mm_MatrixMultiplyAdd_v128u32_v128u8_v128u8(a, b, c) cs2x_arm_v128_uint32(vmmlaq_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_byte(b), cs2x_arm_r128_byte(c)))
#define cs2x_arm_I8mm_MatrixMultiplyAdd_v128i32_v128u8_v128i8(a, b, c) cs2x_arm_v128_int32(vusmmlaq_s32(cs2x_arm_r128_int32(a), cs2x_arm_r128_byte(b), cs2x_arm_r128_sbyte(c)))
#else
#define cs2x_arm_I8mm_DotProduct_v128i32_v128u8_v128i8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_arm_I8mm_DotProduct_v64i32_v64u8_v64i8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128u8_v128i8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128u8_v64i8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64u8_v128i8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64u8_v64i8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128i8_v128u8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128i8_v64u8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64i8_v128u8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int32)
#define cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64i8_v64u8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_int32)
#define cs2x_arm_I8mm_MatrixMultiplyAdd_v128i32_v128i8_v128i8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#define cs2x_arm_I8mm_MatrixMultiplyAdd_v128u32_v128u8_v128u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_I8mm_MatrixMultiplyAdd_v128i32_v128u8_v128i8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int32)
#endif
#define CS2X_ARM_HAS_I8MM_ARM64 CS2X_ARM_EXTENSION_I8MM
#define cs2x_arm_I8mm_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_I8MM_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Fcma ---- */
#if 1 /* cs2x-feature: intrinsics-arm-fcma */
#define CS2X_ARM_HAS_FCMA (CS2X_ARM_EXTENSION_FCMA || CS2X_ARM_LEVEL >= 2)
#define cs2x_arm_Fcma_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FCMA)
#if CS2X_ARM_HAS_FCMA
#define cs2x_arm_Fcma_AddRotate90_v128f32_v128f32(a, b) cs2x_arm_v128_single(vcaddq_rot90_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b)))
#define cs2x_arm_Fcma_AddRotate270_v128f32_v128f32(a, b) cs2x_arm_v128_single(vcaddq_rot270_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b)))
#define cs2x_arm_Fcma_MultiplyAdd_v128f32_v128f32_v128f32(a, b, c) cs2x_arm_v128_single(vcmlaq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate90_v128f32_v128f32_v128f32(a, b, c) cs2x_arm_v128_single(vcmlaq_rot90_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate180_v128f32_v128f32_v128f32(a, b, c) cs2x_arm_v128_single(vcmlaq_rot180_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate270_v128f32_v128f32_v128f32(a, b, c) cs2x_arm_v128_single(vcmlaq_rot270_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c)))
#define cs2x_arm_Fcma_AddRotate90_v128f64_v128f64(a, b) cs2x_arm_v128_double(vcaddq_rot90_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b)))
#define cs2x_arm_Fcma_AddRotate270_v128f64_v128f64(a, b) cs2x_arm_v128_double(vcaddq_rot270_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b)))
#define cs2x_arm_Fcma_MultiplyAdd_v128f64_v128f64_v128f64(a, b, c) cs2x_arm_v128_double(vcmlaq_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b), cs2x_arm_r128_double(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate90_v128f64_v128f64_v128f64(a, b, c) cs2x_arm_v128_double(vcmlaq_rot90_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b), cs2x_arm_r128_double(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate180_v128f64_v128f64_v128f64(a, b, c) cs2x_arm_v128_double(vcmlaq_rot180_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b), cs2x_arm_r128_double(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate270_v128f64_v128f64_v128f64(a, b, c) cs2x_arm_v128_double(vcmlaq_rot270_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b), cs2x_arm_r128_double(c)))
#define cs2x_arm_Fcma_AddRotate90_v64f32_v64f32(a, b) cs2x_arm_v64_single(vcadd_rot90_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b)))
#define cs2x_arm_Fcma_AddRotate270_v64f32_v64f32(a, b) cs2x_arm_v64_single(vcadd_rot270_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b)))
#define cs2x_arm_Fcma_MultiplyAdd_v64f32_v64f32_v64f32(a, b, c) cs2x_arm_v64_single(vcmla_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b), cs2x_arm_r64_single(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate90_v64f32_v64f32_v64f32(a, b, c) cs2x_arm_v64_single(vcmla_rot90_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b), cs2x_arm_r64_single(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate180_v64f32_v64f32_v64f32(a, b, c) cs2x_arm_v64_single(vcmla_rot180_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b), cs2x_arm_r64_single(c)))
#define cs2x_arm_Fcma_MultiplyAddRotate270_v64f32_v64f32_v64f32(a, b, c) cs2x_arm_v64_single(vcmla_rot270_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b), cs2x_arm_r64_single(c)))
#define cs2x_arm_Fcma_MultiplyAddBySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) cs2x_arm_v128_single(vcmlaq_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c), (d)))
#define cs2x_arm_Fcma_MultiplyAddRotate90BySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) cs2x_arm_v128_single(vcmlaq_rot90_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c), (d)))
#define cs2x_arm_Fcma_MultiplyAddRotate180BySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) cs2x_arm_v128_single(vcmlaq_rot180_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c), (d)))
#define cs2x_arm_Fcma_MultiplyAddRotate270BySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) cs2x_arm_v128_single(vcmlaq_rot270_laneq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b), cs2x_arm_r128_single(c), (d)))
#else
#define cs2x_arm_Fcma_AddRotate90_v128f32_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_AddRotate270_v128f32_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAdd_v128f32_v128f32_v128f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAddRotate90_v128f32_v128f32_v128f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAddRotate180_v128f32_v128f32_v128f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAddRotate270_v128f32_v128f32_v128f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_AddRotate90_v128f64_v128f64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Fcma_AddRotate270_v128f64_v128f64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Fcma_MultiplyAdd_v128f64_v128f64_v128f64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Fcma_MultiplyAddRotate90_v128f64_v128f64_v128f64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Fcma_MultiplyAddRotate180_v128f64_v128f64_v128f64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Fcma_MultiplyAddRotate270_v128f64_v128f64_v128f64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Fcma_AddRotate90_v64f32_v64f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fcma_AddRotate270_v64f32_v64f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fcma_MultiplyAdd_v64f32_v64f32_v64f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fcma_MultiplyAddRotate90_v64f32_v64f32_v64f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fcma_MultiplyAddRotate180_v64f32_v64f32_v64f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fcma_MultiplyAddRotate270_v64f32_v64f32_v64f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Fcma_MultiplyAddBySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAddRotate90BySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAddRotate180BySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Fcma_MultiplyAddRotate270BySelectedComplex_v128f32_v128f32_v128f32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#endif
#define CS2X_ARM_HAS_FCMA_ARM64 (CS2X_ARM_EXTENSION_FCMA || CS2X_ARM_LEVEL >= 2)
#define cs2x_arm_Fcma_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FCMA_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Jscvt ---- */
#if 1 /* cs2x-feature: intrinsics-arm-jscvt */
#define CS2X_ARM_HAS_JSCVT (CS2X_ARM_EXTENSION_JSCVT || CS2X_ARM_LEVEL >= 2)
#define cs2x_arm_Jscvt_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_JSCVT)
#if CS2X_ARM_HAS_JSCVT
#define cs2x_arm_Jscvt_ConvertToInt32JavaScript_f64(a) ((cs2x_int32)(__jcvt((a))))
#else
#define cs2x_arm_Jscvt_ConvertToInt32JavaScript_f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#endif
#define CS2X_ARM_HAS_JSCVT_ARM64 (CS2X_ARM_EXTENSION_JSCVT || CS2X_ARM_LEVEL >= 2)
#define cs2x_arm_Jscvt_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_JSCVT_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Frintts ---- */
#if 1 /* cs2x-feature: intrinsics-arm-frintts */
#define CS2X_ARM_HAS_FRINTTS (CS2X_ARM_EXTENSION_FRINTTS || CS2X_ARM_LEVEL >= 2)
#define cs2x_arm_Frintts_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FRINTTS)
#if CS2X_ARM_HAS_FRINTTS
#define cs2x_arm_Frintts_RoundToInt32_v128f32(a) cs2x_arm_v128_single(vrnd32xq_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_Frintts_RoundToInt32_v128f64(a) cs2x_arm_v128_double(cs2x_arm_vrnd32xq_f64(cs2x_arm_r128_double(a)))
#define cs2x_arm_Frintts_RoundToInt32_v64f32(a) cs2x_arm_v64_single(vrnd32x_f32(cs2x_arm_r64_single(a)))
#define cs2x_arm_Frintts_RoundToInt32_f32(a) ((cs2x_single)(cs2x_arm_rint32xf((a))))
#define cs2x_arm_Frintts_RoundToInt32_f64(a) ((cs2x_double)(cs2x_arm_rint32x((a))))
#define cs2x_arm_Frintts_RoundToInt32TowardZero_v128f32(a) cs2x_arm_v128_single(vrnd32zq_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_Frintts_RoundToInt32TowardZero_v128f64(a) cs2x_arm_v128_double(cs2x_arm_vrnd32zq_f64(cs2x_arm_r128_double(a)))
#define cs2x_arm_Frintts_RoundToInt32TowardZero_v64f32(a) cs2x_arm_v64_single(vrnd32z_f32(cs2x_arm_r64_single(a)))
#define cs2x_arm_Frintts_RoundToInt32TowardZero_f32(a) ((cs2x_single)(cs2x_arm_rint32zf((a))))
#define cs2x_arm_Frintts_RoundToInt32TowardZero_f64(a) ((cs2x_double)(cs2x_arm_rint32z((a))))
#define cs2x_arm_Frintts_RoundToInt64_v128f32(a) cs2x_arm_v128_single(vrnd64xq_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_Frintts_RoundToInt64_v128f64(a) cs2x_arm_v128_double(cs2x_arm_vrnd64xq_f64(cs2x_arm_r128_double(a)))
#define cs2x_arm_Frintts_RoundToInt64_v64f32(a) cs2x_arm_v64_single(vrnd64x_f32(cs2x_arm_r64_single(a)))
#define cs2x_arm_Frintts_RoundToInt64_f32(a) ((cs2x_single)(cs2x_arm_rint64xf((a))))
#define cs2x_arm_Frintts_RoundToInt64_f64(a) ((cs2x_double)(cs2x_arm_rint64x((a))))
#define cs2x_arm_Frintts_RoundToInt64TowardZero_v128f32(a) cs2x_arm_v128_single(vrnd64zq_f32(cs2x_arm_r128_single(a)))
#define cs2x_arm_Frintts_RoundToInt64TowardZero_v128f64(a) cs2x_arm_v128_double(cs2x_arm_vrnd64zq_f64(cs2x_arm_r128_double(a)))
#define cs2x_arm_Frintts_RoundToInt64TowardZero_v64f32(a) cs2x_arm_v64_single(vrnd64z_f32(cs2x_arm_r64_single(a)))
#define cs2x_arm_Frintts_RoundToInt64TowardZero_f32(a) ((cs2x_single)(cs2x_arm_rint64zf((a))))
#define cs2x_arm_Frintts_RoundToInt64TowardZero_f64(a) ((cs2x_double)(cs2x_arm_rint64z((a))))
#else
#define cs2x_arm_Frintts_RoundToInt32_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Frintts_RoundToInt32_v128f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Frintts_RoundToInt32_v64f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Frintts_RoundToInt32_f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#define cs2x_arm_Frintts_RoundToInt32_f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_double)
#define cs2x_arm_Frintts_RoundToInt32TowardZero_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Frintts_RoundToInt32TowardZero_v128f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Frintts_RoundToInt32TowardZero_v64f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Frintts_RoundToInt32TowardZero_f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#define cs2x_arm_Frintts_RoundToInt32TowardZero_f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_double)
#define cs2x_arm_Frintts_RoundToInt64_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Frintts_RoundToInt64_v128f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Frintts_RoundToInt64_v64f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Frintts_RoundToInt64_f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#define cs2x_arm_Frintts_RoundToInt64_f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_double)
#define cs2x_arm_Frintts_RoundToInt64TowardZero_v128f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Frintts_RoundToInt64TowardZero_v128f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Frintts_RoundToInt64TowardZero_v64f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Frintts_RoundToInt64TowardZero_f32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#define cs2x_arm_Frintts_RoundToInt64TowardZero_f64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_double)
#endif
#define CS2X_ARM_HAS_FRINTTS_ARM64 (CS2X_ARM_EXTENSION_FRINTTS || CS2X_ARM_LEVEL >= 2)
#define cs2x_arm_Frintts_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FRINTTS_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Lut ---- */
#if 1 /* cs2x-feature: intrinsics-arm-lut */
#define CS2X_ARM_HAS_LUT CS2X_ARM_EXTENSION_LUT
#define cs2x_arm_Lut_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_LUT)
#if CS2X_ARM_HAS_LUT
#define cs2x_arm_Lut_Lookup2Bit_v128u8_v128u8_u8(a, b, c) cs2x_arm_v128_byte(vluti2q_laneq_u8(cs2x_arm_r128_byte(a), cs2x_arm_r128_byte(b), (c)))
#define cs2x_arm_Lut_Lookup2Bit_v128i8_v128u8_u8(a, b, c) cs2x_arm_v128_sbyte(vluti2q_laneq_s8(cs2x_arm_r128_sbyte(a), cs2x_arm_r128_byte(b), (c)))
#define cs2x_arm_Lut_Lookup2Bit_v128u16_v128u8_u8(a, b, c) cs2x_arm_v128_uint16(vluti2q_laneq_u16(cs2x_arm_r128_uint16(a), cs2x_arm_r128_byte(b), (c)))
#define cs2x_arm_Lut_Lookup2Bit_v128i16_v128u8_u8(a, b, c) cs2x_arm_v128_int16(vluti2q_laneq_s16(cs2x_arm_r128_int16(a), cs2x_arm_r128_byte(b), (c)))
#define cs2x_arm_Lut_Lookup4Bit_v128u8_v128u8_u8(a, b, c) cs2x_arm_v128_byte(vluti4q_laneq_u8(cs2x_arm_r128_byte(a), cs2x_arm_r128_byte(b), (c)))
#define cs2x_arm_Lut_Lookup4Bit_v128i8_v128u8_u8(a, b, c) cs2x_arm_v128_sbyte(vluti4q_laneq_s8(cs2x_arm_r128_sbyte(a), cs2x_arm_r128_byte(b), (c)))
#define cs2x_arm_Lut_Lookup4Bit_v128u16_v128u16_v128u8_u8(a, b, c, d) cs2x_arm_v128_uint16(cs2x_arm_vluti4q_laneq_u16_x2(cs2x_arm_r128_uint16(a), cs2x_arm_r128_uint16(b), cs2x_arm_r128_byte(c), (d)))
#define cs2x_arm_Lut_Lookup4Bit_v128i16_v128i16_v128u8_u8(a, b, c, d) cs2x_arm_v128_int16(cs2x_arm_vluti4q_laneq_s16_x2(cs2x_arm_r128_int16(a), cs2x_arm_r128_int16(b), cs2x_arm_r128_byte(c), (d)))
#else
#define cs2x_arm_Lut_Lookup2Bit_v128u8_v128u8_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_byte)
#define cs2x_arm_Lut_Lookup2Bit_v128i8_v128u8_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_sbyte)
#define cs2x_arm_Lut_Lookup2Bit_v128u16_v128u8_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Lut_Lookup2Bit_v128i16_v128u8_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#define cs2x_arm_Lut_Lookup4Bit_v128u8_v128u8_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_byte)
#define cs2x_arm_Lut_Lookup4Bit_v128i8_v128u8_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_sbyte)
#define cs2x_arm_Lut_Lookup4Bit_v128u16_v128u16_v128u8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint16)
#define cs2x_arm_Lut_Lookup4Bit_v128i16_v128i16_v128u8_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_int16)
#endif
#define CS2X_ARM_HAS_LUT_ARM64 CS2X_ARM_EXTENSION_LUT
#define cs2x_arm_Lut_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_LUT_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Faminmax ---- */
#if 1 /* cs2x-feature: intrinsics-arm-faminmax */
#define CS2X_ARM_HAS_FAMINMAX CS2X_ARM_EXTENSION_FAMINMAX
#define cs2x_arm_Faminmax_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FAMINMAX)
#if CS2X_ARM_HAS_FAMINMAX
#define cs2x_arm_Faminmax_AbsoluteMax_v128f32_v128f32(a, b) cs2x_arm_v128_single(vamaxq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b)))
#define cs2x_arm_Faminmax_AbsoluteMin_v128f32_v128f32(a, b) cs2x_arm_v128_single(vaminq_f32(cs2x_arm_r128_single(a), cs2x_arm_r128_single(b)))
#define cs2x_arm_Faminmax_AbsoluteMax_v128f64_v128f64(a, b) cs2x_arm_v128_double(vamaxq_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b)))
#define cs2x_arm_Faminmax_AbsoluteMin_v128f64_v128f64(a, b) cs2x_arm_v128_double(vaminq_f64(cs2x_arm_r128_double(a), cs2x_arm_r128_double(b)))
#define cs2x_arm_Faminmax_AbsoluteMax_v64f32_v64f32(a, b) cs2x_arm_v64_single(vamax_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b)))
#define cs2x_arm_Faminmax_AbsoluteMin_v64f32_v64f32(a, b) cs2x_arm_v64_single(vamin_f32(cs2x_arm_r64_single(a), cs2x_arm_r64_single(b)))
#else
#define cs2x_arm_Faminmax_AbsoluteMax_v128f32_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Faminmax_AbsoluteMin_v128f32_v128f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_single)
#define cs2x_arm_Faminmax_AbsoluteMax_v128f64_v128f64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Faminmax_AbsoluteMin_v128f64_v128f64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_double)
#define cs2x_arm_Faminmax_AbsoluteMax_v64f32_v64f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#define cs2x_arm_Faminmax_AbsoluteMin_v64f32_v64f32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector64_single)
#endif
#define CS2X_ARM_HAS_FAMINMAX_ARM64 CS2X_ARM_EXTENSION_FAMINMAX
#define cs2x_arm_Faminmax_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_FAMINMAX_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Sha512 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-sha512 */
#define CS2X_ARM_HAS_SHA512 CS2X_ARM_EXTENSION_SHA3
#define cs2x_arm_Sha512_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SHA512)
#if CS2X_ARM_HAS_SHA512
#define cs2x_arm_Sha512_HashUpdate1_v128u64_v128u64_v128u64(a, b, c) cs2x_arm_v128_uint64(vsha512hq_u64(cs2x_arm_r128_uint64(a), cs2x_arm_r128_uint64(b), cs2x_arm_r128_uint64(c)))
#define cs2x_arm_Sha512_HashUpdate2_v128u64_v128u64_v128u64(a, b, c) cs2x_arm_v128_uint64(vsha512h2q_u64(cs2x_arm_r128_uint64(a), cs2x_arm_r128_uint64(b), cs2x_arm_r128_uint64(c)))
#define cs2x_arm_Sha512_ScheduleUpdate0_v128u64_v128u64(a, b) cs2x_arm_v128_uint64(vsha512su0q_u64(cs2x_arm_r128_uint64(a), cs2x_arm_r128_uint64(b)))
#define cs2x_arm_Sha512_ScheduleUpdate1_v128u64_v128u64_v128u64(a, b, c) cs2x_arm_v128_uint64(vsha512su1q_u64(cs2x_arm_r128_uint64(a), cs2x_arm_r128_uint64(b), cs2x_arm_r128_uint64(c)))
#else
#define cs2x_arm_Sha512_HashUpdate1_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_arm_Sha512_HashUpdate2_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_arm_Sha512_ScheduleUpdate0_v128u64_v128u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#define cs2x_arm_Sha512_ScheduleUpdate1_v128u64_v128u64_v128u64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint64)
#endif
#define CS2X_ARM_HAS_SHA512_ARM64 CS2X_ARM_EXTENSION_SHA3
#define cs2x_arm_Sha512_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SHA512_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Sm3 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-sm3 */
#define CS2X_ARM_HAS_SM3 CS2X_ARM_EXTENSION_SM4
#define cs2x_arm_Sm3_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SM3)
#if CS2X_ARM_HAS_SM3
#define cs2x_arm_Sm3_Ss1_v128u32_v128u32_v128u32(a, b, c) cs2x_arm_v128_uint32(vsm3ss1q_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c)))
#define cs2x_arm_Sm3_Tt1A_v128u32_v128u32_v128u32_u8(a, b, c, d) cs2x_arm_v128_uint32(vsm3tt1aq_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c), (d)))
#define cs2x_arm_Sm3_Tt1B_v128u32_v128u32_v128u32_u8(a, b, c, d) cs2x_arm_v128_uint32(vsm3tt1bq_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c), (d)))
#define cs2x_arm_Sm3_Tt2A_v128u32_v128u32_v128u32_u8(a, b, c, d) cs2x_arm_v128_uint32(vsm3tt2aq_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c), (d)))
#define cs2x_arm_Sm3_Tt2B_v128u32_v128u32_v128u32_u8(a, b, c, d) cs2x_arm_v128_uint32(vsm3tt2bq_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c), (d)))
#define cs2x_arm_Sm3_ScheduleUpdate0_v128u32_v128u32_v128u32(a, b, c) cs2x_arm_v128_uint32(vsm3partw1q_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c)))
#define cs2x_arm_Sm3_ScheduleUpdate1_v128u32_v128u32_v128u32(a, b, c) cs2x_arm_v128_uint32(vsm3partw2q_u32(cs2x_arm_r128_uint32(a), cs2x_arm_r128_uint32(b), cs2x_arm_r128_uint32(c)))
#else
#define cs2x_arm_Sm3_Ss1_v128u32_v128u32_v128u32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_Sm3_Tt1A_v128u32_v128u32_v128u32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_Sm3_Tt1B_v128u32_v128u32_v128u32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_Sm3_Tt2A_v128u32_v128u32_v128u32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_Sm3_Tt2B_v128u32_v128u32_v128u32_u8(a, b, c, d) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_Sm3_ScheduleUpdate0_v128u32_v128u32_v128u32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#define cs2x_arm_Sm3_ScheduleUpdate1_v128u32_v128u32_v128u32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_vector128_uint32)
#endif
#define CS2X_ARM_HAS_SM3_ARM64 CS2X_ARM_EXTENSION_SM4
#define cs2x_arm_Sm3_Arm64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SM3_ARM64)
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.Sme ---- */
#if 1 /* cs2x-feature: intrinsics-arm-sme */
#define CS2X_ARM_HAS_SME CS2X_ARM_EXTENSION_SME2
#define cs2x_arm_Sme_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SME)
#if CS2X_ARM_HAS_SME
#define cs2x_arm_Sme_VectorBits() ((cs2x_int32)cs2x_arm_sme_vector_bits())
#define cs2x_arm_Sme_Multiply_f32(a, b, c, d, e, f, g) cs2x_arm_sme_multiply_f32(((cs2x_single_vector_array*)(a))->items, ((cs2x_single_vector_array*)(b))->items, ((cs2x_single_vector_array*)(c))->items, d, e, f, g)
#define cs2x_arm_Sme_Outer_f32(a, b, c, d, e, f) cs2x_arm_sme_outer_f32(((cs2x_single_vector_array*)(a))->items, b, ((cs2x_single_vector_array*)(c))->items, d, ((cs2x_single_vector_array*)(e))->items, f)
#define cs2x_arm_Sme_Dot_f32(a, b, c) ((cs2x_single)cs2x_arm_sme_dot_f32_value(((cs2x_single_vector_array*)(a))->items, ((cs2x_single_vector_array*)(b))->items, c))
#define cs2x_arm_Sme_Dot_f64(a, b, c) ((cs2x_double)cs2x_arm_sme_dot_f64_value(((cs2x_double_vector_array*)(a))->items, ((cs2x_double_vector_array*)(b))->items, c))
#define cs2x_arm_Sme_Dot_s8(a, b, c) ((cs2x_int64)cs2x_arm_sme_dot_s8(((cs2x_int8_vector_array*)(a))->items, ((cs2x_int8_vector_array*)(b))->items, c))
#define cs2x_arm_Sme_Dot_u8(a, b, c) ((cs2x_uint64)cs2x_arm_sme_dot_u8(((cs2x_uint8_vector_array*)(a))->items, ((cs2x_uint8_vector_array*)(b))->items, c))
#define cs2x_arm_Sme_Dot_s16(a, b, c) ((cs2x_int64)cs2x_arm_sme_dot_s16(((cs2x_int16_vector_array*)(a))->items, ((cs2x_int16_vector_array*)(b))->items, c))
#define cs2x_arm_Sme_Dot_u16(a, b, c) ((cs2x_uint64)cs2x_arm_sme_dot_u16(((cs2x_uint16_vector_array*)(a))->items, ((cs2x_uint16_vector_array*)(b))->items, c))
#else
#define cs2x_arm_Sme_VectorBits() CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_arm_Sme_Multiply_f32(a, b, c, d, e, f, g) cs2x_intrinsics_unsupported_void()
#define cs2x_arm_Sme_Outer_f32(a, b, c, d, e, f) cs2x_intrinsics_unsupported_void()
#define cs2x_arm_Sme_Dot_f32(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_single)
#define cs2x_arm_Sme_Dot_f64(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_double)
#define cs2x_arm_Sme_Dot_s8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int64)
#define cs2x_arm_Sme_Dot_u8(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_arm_Sme_Dot_s16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int64)
#define cs2x_arm_Sme_Dot_u16(a, b, c) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.Arm.SmeF64f64 ---- */
#if 1 /* cs2x-feature: intrinsics-arm-smef64f64 */
#define CS2X_ARM_HAS_SMEF64F64 CS2X_ARM_EXTENSION_SMEF64F64
#define cs2x_arm_SmeF64f64_IsSupported() ((cs2x_bool)CS2X_ARM_HAS_SMEF64F64)
#if CS2X_ARM_HAS_SMEF64F64
#define cs2x_arm_SmeF64f64_Multiply_f64(a, b, c, d, e, f, g) cs2x_arm_sme_multiply_f64(((cs2x_double_vector_array*)(a))->items, ((cs2x_double_vector_array*)(b))->items, ((cs2x_double_vector_array*)(c))->items, d, e, f, g)
#define cs2x_arm_SmeF64f64_Outer_f64(a, b, c, d, e, f) cs2x_arm_sme_outer_f64(((cs2x_double_vector_array*)(a))->items, b, ((cs2x_double_vector_array*)(c))->items, d, ((cs2x_double_vector_array*)(e))->items, f)
#else
#define cs2x_arm_SmeF64f64_Multiply_f64(a, b, c, d, e, f, g) cs2x_intrinsics_unsupported_void()
#define cs2x_arm_SmeF64f64_Outer_f64(a, b, c, d, e, f) cs2x_intrinsics_unsupported_void()
#endif
#endif /* cs2x-feature */

#endif /* CS2X_INTRINSICS_ARM_EXTENSIONS_H */
