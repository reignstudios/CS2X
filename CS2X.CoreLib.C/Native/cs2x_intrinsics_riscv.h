/*
 * The intrinsics classes of System.Runtime.Intrinsics.Extensions.RiscV: the bit manipulation extensions of
 * RISC-V, Zba, Zbb, Zbc and Zbs, which .NET has no class for (AGENTS.md, "Vectors and SIMD"; DOCS.md, "The
 * intrinsics classes"). They work on the integer registers, and a method is one instruction: a macro,
 * cs2x_riscv_<class>_<method>_<the types of its parameters>, around a function that is the expression of
 * C that Clang and GCC make the instruction of in a build that has the extension, or the function of
 * <riscv_bitmanip.h> where there is one (the three products of Zbc and "orc.b"; a compiler without the
 * header, GCC 13, gets the instruction itself). A count is taken modulo the width of the register, as the
 * instructions take it.
 *
 * Whether a class is supported is a constant of the build: the level rv64gcv (CS2X_SIMD_LEVEL 7) and the
 * extension of the class ("cs2x --simd-extension zba"), which is for GCC and Clang. A method of a class
 * that is not supported ends the program (cs2x_intrinsics_unsupported), where .NET throws
 * PlatformNotSupportedException: code asks IsSupported first.
 *
 * This file is written by a generator, as the classes are; see the note at the head of each.
 */
#ifndef CS2X_INTRINSICS_RISCV_H
#define CS2X_INTRINSICS_RISCV_H

#include "cs2x_runtime.h"

#if defined(CS2X_INLINE) && defined(CS2X_SIMD_LEVEL) && defined(__riscv) && defined(__riscv_xlen) && (defined(__GNUC__) || defined(__clang__))
#if __riscv_xlen == 64 && CS2X_SIMD_LEVEL == 7
#define CS2X_RISCV_LEVEL 1
#endif
#endif
#if !defined(CS2X_RISCV_LEVEL)
#define CS2X_RISCV_LEVEL 0
#endif

#if !defined(CS2X_INTRINSICS_UNSUPPORTED)
/* What a method of a class that is not supported is: it ends the program. "type" is what the method returns. */
#define CS2X_INTRINSICS_UNSUPPORTED(type) (*(type*)cs2x_intrinsics_unsupported())
#define cs2x_intrinsics_unsupported_void() ((void)cs2x_intrinsics_unsupported())
static void* cs2x_intrinsics_unsupported(void)
{
    cs2x_fatal("a method of an intrinsics class this program was not built for was called (System.PlatformNotSupportedException in .NET): ask IsSupported of the class first, or build with the SIMD level or extension of the class");
    return NULL;
}
#endif


/* The extensions of the build ("cs2x --simd-extension"), as numbers for the conditions below. */
#if CS2X_RISCV_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_ZBA)
#define CS2X_RISCV_EXTENSION_ZBA 1
#else
#define CS2X_RISCV_EXTENSION_ZBA 0
#endif
#if CS2X_RISCV_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_ZBB)
#define CS2X_RISCV_EXTENSION_ZBB 1
#else
#define CS2X_RISCV_EXTENSION_ZBB 0
#endif
#if CS2X_RISCV_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_ZBC)
#define CS2X_RISCV_EXTENSION_ZBC 1
#else
#define CS2X_RISCV_EXTENSION_ZBC 0
#endif
#if CS2X_RISCV_LEVEL >= 1 && defined(CS2X_SIMD_EXTENSION_ZBS)
#define CS2X_RISCV_EXTENSION_ZBS 1
#else
#define CS2X_RISCV_EXTENSION_ZBS 0
#endif

#if CS2X_RISCV_LEVEL >= 1
#define CS2X_RISCV_INLINE static __inline__ __attribute__((__always_inline__, __unused__))
/* The functions of the instructions that are no expression of C (orc.b and the products of Zbc): GCC from 14 and Clang
   from 18 on have them in a header. An older compiler has none, and there each is written as the instruction itself. */
#if (CS2X_RISCV_EXTENSION_ZBB || CS2X_RISCV_EXTENSION_ZBC) && defined(__has_include)
#if __has_include(<riscv_bitmanip.h>)
#include <riscv_bitmanip.h>
#define CS2X_RISCV_BITMANIP_H 1
#endif
#endif

#include <riscv_bitmanip.h>

/* Zba */
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_sh1add(cs2x_uint64 value, cs2x_uint64 addend) { return addend + (value << 1); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_sh2add(cs2x_uint64 value, cs2x_uint64 addend) { return addend + (value << 2); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_sh3add(cs2x_uint64 value, cs2x_uint64 addend) { return addend + (value << 3); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_add_uw(cs2x_uint32 value, cs2x_uint64 addend) { return addend + (cs2x_uint64)value; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_sh1add_uw(cs2x_uint32 value, cs2x_uint64 addend) { return addend + ((cs2x_uint64)value << 1); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_sh2add_uw(cs2x_uint32 value, cs2x_uint64 addend) { return addend + ((cs2x_uint64)value << 2); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_sh3add_uw(cs2x_uint32 value, cs2x_uint64 addend) { return addend + ((cs2x_uint64)value << 3); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_slli_uw(cs2x_uint32 value, cs2x_int32 count) { return (cs2x_uint64)value << (count & 63); }

/* Zbb */
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_andn(cs2x_uint64 value, cs2x_uint64 mask) { return value & ~mask; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_orn(cs2x_uint64 value, cs2x_uint64 mask) { return value | ~mask; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_xnor(cs2x_uint64 left, cs2x_uint64 right) { return ~(left ^ right); }
CS2X_RISCV_INLINE cs2x_int32 cs2x_riscv_clz(cs2x_uint64 value) { return value ? __builtin_clzll(value) : 64; }
CS2X_RISCV_INLINE cs2x_int32 cs2x_riscv_clzw(cs2x_uint32 value) { return value ? __builtin_clz(value) : 32; }
CS2X_RISCV_INLINE cs2x_int32 cs2x_riscv_ctz(cs2x_uint64 value) { return value ? __builtin_ctzll(value) : 64; }
CS2X_RISCV_INLINE cs2x_int32 cs2x_riscv_ctzw(cs2x_uint32 value) { return value ? __builtin_ctz(value) : 32; }
CS2X_RISCV_INLINE cs2x_int32 cs2x_riscv_cpop(cs2x_uint64 value) { return __builtin_popcountll(value); }
CS2X_RISCV_INLINE cs2x_int32 cs2x_riscv_cpopw(cs2x_uint32 value) { return __builtin_popcount(value); }
CS2X_RISCV_INLINE cs2x_int64 cs2x_riscv_max(cs2x_int64 left, cs2x_int64 right) { return left > right ? left : right; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_maxu(cs2x_uint64 left, cs2x_uint64 right) { return left > right ? left : right; }
CS2X_RISCV_INLINE cs2x_int64 cs2x_riscv_min(cs2x_int64 left, cs2x_int64 right) { return left < right ? left : right; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_minu(cs2x_uint64 left, cs2x_uint64 right) { return left < right ? left : right; }
CS2X_RISCV_INLINE cs2x_int64 cs2x_riscv_sext_b(cs2x_uint64 value) { return (signed char)value; }
CS2X_RISCV_INLINE cs2x_int64 cs2x_riscv_sext_h(cs2x_uint64 value) { return (short)value; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_zext_h(cs2x_uint64 value) { return (unsigned short)value; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_rol(cs2x_uint64 value, cs2x_int32 count) { return (value << (count & 63)) | (value >> (-count & 63)); }
CS2X_RISCV_INLINE cs2x_uint32 cs2x_riscv_rolw(cs2x_uint32 value, cs2x_int32 count) { return (value << (count & 31)) | (value >> (-count & 31)); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_ror(cs2x_uint64 value, cs2x_int32 count) { return (value >> (count & 63)) | (value << (-count & 63)); }
CS2X_RISCV_INLINE cs2x_uint32 cs2x_riscv_rorw(cs2x_uint32 value, cs2x_int32 count) { return (value >> (count & 31)) | (value << (-count & 31)); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_rev8(cs2x_uint64 value) { return __builtin_bswap64(value); }
#if CS2X_RISCV_EXTENSION_ZBB
#if defined(CS2X_RISCV_BITMANIP_H)
#define cs2x_riscv_orc_b(value) ((cs2x_uint64)__riscv_orc_b_64(value))
#else
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_orc_b(cs2x_uint64 value) { cs2x_uint64 result; __asm__("orc.b %0, %1" : "=r"(result) : "r"(value)); return result; }
#endif
#endif

/* Zbc */
#if CS2X_RISCV_EXTENSION_ZBC
#if defined(CS2X_RISCV_BITMANIP_H)
#define cs2x_riscv_clmul(left, right) ((cs2x_uint64)__riscv_clmul_64(left, right))
#define cs2x_riscv_clmulh(left, right) ((cs2x_uint64)__riscv_clmulh_64(left, right))
#define cs2x_riscv_clmulr(left, right) ((cs2x_uint64)__riscv_clmulr_64(left, right))
#else
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_clmul(cs2x_uint64 left, cs2x_uint64 right) { cs2x_uint64 result; __asm__("clmul %0, %1, %2" : "=r"(result) : "r"(left), "r"(right)); return result; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_clmulh(cs2x_uint64 left, cs2x_uint64 right) { cs2x_uint64 result; __asm__("clmulh %0, %1, %2" : "=r"(result) : "r"(left), "r"(right)); return result; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_clmulr(cs2x_uint64 left, cs2x_uint64 right) { cs2x_uint64 result; __asm__("clmulr %0, %1, %2" : "=r"(result) : "r"(left), "r"(right)); return result; }
#endif
#endif

/* Zbs */
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_bclr(cs2x_uint64 value, cs2x_int32 index) { return value & ~((cs2x_uint64)1 << (index & 63)); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_bext(cs2x_uint64 value, cs2x_int32 index) { return (value >> (index & 63)) & 1; }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_binv(cs2x_uint64 value, cs2x_int32 index) { return value ^ ((cs2x_uint64)1 << (index & 63)); }
CS2X_RISCV_INLINE cs2x_uint64 cs2x_riscv_bset(cs2x_uint64 value, cs2x_int32 index) { return value | ((cs2x_uint64)1 << (index & 63)); }
#endif /* CS2X_RISCV_LEVEL >= 1 */

/* ---- System.Runtime.Intrinsics.Extensions.RiscV.Zba ---- */
#if 1 /* cs2x-feature: intrinsics-riscv-zba */
#define CS2X_RISCV_HAS_ZBA CS2X_RISCV_EXTENSION_ZBA
#define cs2x_riscv_Zba_IsSupported() ((cs2x_bool)CS2X_RISCV_HAS_ZBA)
#if CS2X_RISCV_HAS_ZBA
#define cs2x_riscv_Zba_ShiftLeft1Add_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_sh1add((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_ShiftLeft2Add_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_sh2add((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_ShiftLeft3Add_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_sh3add((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_AddUnsignedWord_u32_u64(a, b) ((cs2x_uint64)cs2x_riscv_add_uw((cs2x_uint32)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_ShiftLeft1AddUnsignedWord_u32_u64(a, b) ((cs2x_uint64)cs2x_riscv_sh1add_uw((cs2x_uint32)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_ShiftLeft2AddUnsignedWord_u32_u64(a, b) ((cs2x_uint64)cs2x_riscv_sh2add_uw((cs2x_uint32)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_ShiftLeft3AddUnsignedWord_u32_u64(a, b) ((cs2x_uint64)cs2x_riscv_sh3add_uw((cs2x_uint32)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zba_ShiftLeftUnsignedWord_u32_i32(a, b) ((cs2x_uint64)cs2x_riscv_slli_uw((cs2x_uint32)(a), (cs2x_int32)(b)))
#else
#define cs2x_riscv_Zba_ShiftLeft1Add_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_ShiftLeft2Add_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_ShiftLeft3Add_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_AddUnsignedWord_u32_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_ShiftLeft1AddUnsignedWord_u32_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_ShiftLeft2AddUnsignedWord_u32_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_ShiftLeft3AddUnsignedWord_u32_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zba_ShiftLeftUnsignedWord_u32_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.RiscV.Zbb ---- */
#if 1 /* cs2x-feature: intrinsics-riscv-zbb */
#define CS2X_RISCV_HAS_ZBB CS2X_RISCV_EXTENSION_ZBB
#define cs2x_riscv_Zbb_IsSupported() ((cs2x_bool)CS2X_RISCV_HAS_ZBB)
#if CS2X_RISCV_HAS_ZBB
#define cs2x_riscv_Zbb_AndNot_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_andn((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbb_OrNot_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_orn((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbb_XorNot_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_xnor((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbb_LeadingZeroCount_u64(a) ((cs2x_int32)cs2x_riscv_clz((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_LeadingZeroCount_u32(a) ((cs2x_int32)cs2x_riscv_clzw((cs2x_uint32)(a)))
#define cs2x_riscv_Zbb_TrailingZeroCount_u64(a) ((cs2x_int32)cs2x_riscv_ctz((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_TrailingZeroCount_u32(a) ((cs2x_int32)cs2x_riscv_ctzw((cs2x_uint32)(a)))
#define cs2x_riscv_Zbb_PopCount_u64(a) ((cs2x_int32)cs2x_riscv_cpop((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_PopCount_u32(a) ((cs2x_int32)cs2x_riscv_cpopw((cs2x_uint32)(a)))
#define cs2x_riscv_Zbb_Max_i64_i64(a, b) ((cs2x_int64)cs2x_riscv_max((cs2x_int64)(a), (cs2x_int64)(b)))
#define cs2x_riscv_Zbb_Max_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_maxu((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbb_Min_i64_i64(a, b) ((cs2x_int64)cs2x_riscv_min((cs2x_int64)(a), (cs2x_int64)(b)))
#define cs2x_riscv_Zbb_Min_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_minu((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbb_SignExtendByte_u64(a) ((cs2x_int64)cs2x_riscv_sext_b((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_SignExtendHalfword_u64(a) ((cs2x_int64)cs2x_riscv_sext_h((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_ZeroExtendHalfword_u64(a) ((cs2x_uint64)cs2x_riscv_zext_h((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_RotateLeft_u64_i32(a, b) ((cs2x_uint64)cs2x_riscv_rol((cs2x_uint64)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbb_RotateLeft_u32_i32(a, b) ((cs2x_uint32)cs2x_riscv_rolw((cs2x_uint32)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbb_RotateRight_u64_i32(a, b) ((cs2x_uint64)cs2x_riscv_ror((cs2x_uint64)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbb_RotateRight_u32_i32(a, b) ((cs2x_uint32)cs2x_riscv_rorw((cs2x_uint32)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbb_OrCombineBytes_u64(a) ((cs2x_uint64)cs2x_riscv_orc_b((cs2x_uint64)(a)))
#define cs2x_riscv_Zbb_ReverseBytes_u64(a) ((cs2x_uint64)cs2x_riscv_rev8((cs2x_uint64)(a)))
#else
#define cs2x_riscv_Zbb_AndNot_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_OrNot_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_XorNot_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_LeadingZeroCount_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_riscv_Zbb_LeadingZeroCount_u32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_riscv_Zbb_TrailingZeroCount_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_riscv_Zbb_TrailingZeroCount_u32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_riscv_Zbb_PopCount_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_riscv_Zbb_PopCount_u32(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int32)
#define cs2x_riscv_Zbb_Max_i64_i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int64)
#define cs2x_riscv_Zbb_Max_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_Min_i64_i64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int64)
#define cs2x_riscv_Zbb_Min_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_SignExtendByte_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int64)
#define cs2x_riscv_Zbb_SignExtendHalfword_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_int64)
#define cs2x_riscv_Zbb_ZeroExtendHalfword_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_RotateLeft_u64_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_RotateLeft_u32_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint32)
#define cs2x_riscv_Zbb_RotateRight_u64_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_RotateRight_u32_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint32)
#define cs2x_riscv_Zbb_OrCombineBytes_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbb_ReverseBytes_u64(a) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.RiscV.Zbc ---- */
#if 1 /* cs2x-feature: intrinsics-riscv-zbc */
#define CS2X_RISCV_HAS_ZBC CS2X_RISCV_EXTENSION_ZBC
#define cs2x_riscv_Zbc_IsSupported() ((cs2x_bool)CS2X_RISCV_HAS_ZBC)
#if CS2X_RISCV_HAS_ZBC
#define cs2x_riscv_Zbc_CarrylessMultiplyLow_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_clmul((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbc_CarrylessMultiplyHigh_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_clmulh((cs2x_uint64)(a), (cs2x_uint64)(b)))
#define cs2x_riscv_Zbc_CarrylessMultiplyReversed_u64_u64(a, b) ((cs2x_uint64)cs2x_riscv_clmulr((cs2x_uint64)(a), (cs2x_uint64)(b)))
#else
#define cs2x_riscv_Zbc_CarrylessMultiplyLow_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbc_CarrylessMultiplyHigh_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbc_CarrylessMultiplyReversed_u64_u64(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#endif
#endif /* cs2x-feature */

/* ---- System.Runtime.Intrinsics.Extensions.RiscV.Zbs ---- */
#if 1 /* cs2x-feature: intrinsics-riscv-zbs */
#define CS2X_RISCV_HAS_ZBS CS2X_RISCV_EXTENSION_ZBS
#define cs2x_riscv_Zbs_IsSupported() ((cs2x_bool)CS2X_RISCV_HAS_ZBS)
#if CS2X_RISCV_HAS_ZBS
#define cs2x_riscv_Zbs_BitClear_u64_i32(a, b) ((cs2x_uint64)cs2x_riscv_bclr((cs2x_uint64)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbs_BitExtract_u64_i32(a, b) ((cs2x_uint64)cs2x_riscv_bext((cs2x_uint64)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbs_BitInvert_u64_i32(a, b) ((cs2x_uint64)cs2x_riscv_binv((cs2x_uint64)(a), (cs2x_int32)(b)))
#define cs2x_riscv_Zbs_BitSet_u64_i32(a, b) ((cs2x_uint64)cs2x_riscv_bset((cs2x_uint64)(a), (cs2x_int32)(b)))
#else
#define cs2x_riscv_Zbs_BitClear_u64_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbs_BitExtract_u64_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbs_BitInvert_u64_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#define cs2x_riscv_Zbs_BitSet_u64_i32(a, b) CS2X_INTRINSICS_UNSUPPORTED(cs2x_uint64)
#endif
#endif /* cs2x-feature */

#endif /* CS2X_INTRINSICS_RISCV_H */
