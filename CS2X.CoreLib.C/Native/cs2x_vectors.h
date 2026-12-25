/*
 * cs2x_vectors.h - the vector types of System.Numerics and System.Runtime.Intrinsics for the
 * CS2X C emitter.
 *
 * Only a program that uses one of those types gets this file, and of this file only the parts
 * of the types it uses: each of the five generic types is a native feature of
 * CS2X.CoreLib.C.csproj ("vectors-64", "vectors-128", "vectors-256", "vectors-512" and
 * "vectors-t" for Vector<T>), which the C# type names with [CS2X.NativeFeature], and its part
 * of this file is marked with that name. Vector4, Quaternion and Matrix4x4 are in the part of
 * "vectors-128". A program without these types is the C it was before they existed.
 *
 * What is here
 *
 *   cs2x_vector64_<element>    System.Runtime.Intrinsics.Vector64<T>, Vector128<T>, Vector256<T>
 *   cs2x_vector128_<element>   and Vector512<T>: that many bits of one of the ten element types
 *   cs2x_vector256_<element>   (sbyte, byte, int16, uint16, int32, uint32, int64, uint64,
 *   cs2x_vector512_<element>   single, double).
 *   cs2x_vector_<element>      System.Numerics.Vector<T>: 128, 256 or 512 bits, as the build
 *                              says (CS2X_SIMD_VECTOR below).
 *   cs2x_vector4               System.Numerics.Vector4, and cs2x_quaternion for Quaternion: both
 *                              are cs2x_vector128_single, so they share its functions.
 *   cs2x_matrix4x4             System.Numerics.Matrix4x4: sixteen floats in every build. Only
 *                              the functions that multiply with it are here.
 *
 * Generated code is the same for every platform, compiler and SIMD level: it declares, copies
 * and passes values of these types and calls the functions below by name. This file decides
 * what a vector is.
 *
 * Sides. Which means of the C compiler the SIMD code is written with:
 *
 *   CS2X_SIMD_GNU          GCC and Clang (Microsoft's Clang included) for x64, ARM64 and
 *                          64-bit RISC-V: the vector types of the compiler
 *                          (__attribute__((vector_size(n)))) and the C operators on them, which
 *                          the compiler turns into the instructions of the sets it was given.
 *                          The few operations C has no operator for are written for each
 *                          processor. GCC computes such types with the instructions of RISC-V
 *                          from version 14 on; an older one gets plain C there.
 *   CS2X_SIMD_INTRINSICS   Visual C++ for x64: __m128 and __m256 with the intrinsics of
 *                          <immintrin.h>. Where a set has no instruction for an operation it
 *                          is done element by element.
 *   neither                Plain C89: a vector is a struct of an array of its elements and
 *                          every operation is a statement for each of them, written out: no
 *                          loop that a compiler would have to unroll. This is what a compiler
 *                          in C89 mode gets, Visual C++ for ARM64, every other processor, every
 *                          hosted platform, and every build in which no vector type has a set
 *                          (below): one without options, and one with "cs2x --no-simd", which
 *                          is the same.
 *
 * Sets. Each of the five vector types has an instruction set, a number the build gives
 * (CS2X_SIMD_VECTOR, CS2X_SIMD_VECTOR64, CS2X_SIMD_VECTOR128, CS2X_SIMD_VECTOR256,
 * CS2X_SIMD_VECTOR512): the one the type was put on ("cs2x --simd-vector vector256=avx2"), or
 * the one a level of processors gives a type that was put on none ("cs2x --simd-level").
 * A type without a number is on the set 0, which is what a build has without options: SIMD
 * is something a build asks for. A set is one of a kind of processor, and a type on a set of
 * another processor than the one the C is compiled for is plain C.
 *
 *   0   software  the type is plain C, as without SIMD; the default
 *   1   SSE2      x64: registers of 128 bits; the set of x86-64-v1
 *   2   SSE4.2    x64: registers of 128 bits with SSE3, SSSE3, SSE4.1 and SSE4.2; of x86-64-v2
 *   3   AVX2      x64: registers of 256 bits; of x86-64-v3
 *   4   AVX-512   x64: registers of 512 bits (F, BW, CD, DQ, VL); of x86-64-v4
 *   5   NEON      ARM64: registers of 128 bits, and of 64 bits for a Vector64<T>; of armv8-a
 *                 and armv9-a. In a program built with an extension that has SVE
 *                 ("cs2x --simd-extension sve") the C compiler divides integers with SVE,
 *                 which NEON cannot.
 *   6   RVV       64-bit RISC-V: the vector extension (V), whose registers are 128 bits or
 *                 more; of rv64gcv
 *   7   RVV 256   64-bit RISC-V: the vector extension with registers of 256 bits or more, in
 *                 a program built with the extension Zvl256b ("cs2x --simd-extension zvl256b")
 *
 * A type that is no wider than the registers of its set is one register. A type that is
 * wider is two halves, each a vector of half the width on the same set, so a Vector512<T> on
 * SSE2 or NEON is four registers of 128 bits. The vector extension of RISC-V computes a
 * wider type in a group of two, four or eight registers that an instruction takes as one,
 * so there every type is one vector of the compiler, whatever its width. Vector<T> is as
 * wide as the registers of its set: 128 bits, 256 with AVX2 and RVV 256, 512 with AVX-512.
 *
 * The C compiler is given the options of the level the program is built for and of its
 * extensions by cs2x. Nothing asks the processor whether it has their instructions, here or
 * anywhere else: a program runs on the processors it was built for, and on another one it
 * ends at the first instruction that processor does not have. What the program does ask when
 * it starts is how wide the registers are, where a build is for one width (SVE, and the 256
 * bits of RISC-V: cs2x_runtime.c).
 *
 * Every way computes the same values: an element is computed with the same C arithmetic or
 * with the instruction a C compiler uses for it, and a sum adds the elements in order. A
 * program prints the same with and without SIMD and on every set, as long as Vector<T> is
 * as wide.
 *
 * In memory a SIMD vector is aligned to 16 bytes at most. Both garbage collectors align every
 * object to 16 bytes on a 64-bit platform, and the C compiler aligns locals, fields and array
 * elements, so nothing else has to know. A register of 256 or 512 bits is therefore loaded and
 * stored with the instructions that do not need its own alignment.
 */
#ifndef CS2X_VECTORS_H
#define CS2X_VECTORS_H

#include "cs2x_runtime.h"
#include <string.h>

/* ---- Which side, and which registers ------------------------------------------------------- */

#ifndef CS2X_SIMD_VECTOR
#define CS2X_SIMD_VECTOR 0
#endif
#ifndef CS2X_SIMD_VECTOR64
#define CS2X_SIMD_VECTOR64 0
#endif
#ifndef CS2X_SIMD_VECTOR128
#define CS2X_SIMD_VECTOR128 0
#endif
#ifndef CS2X_SIMD_VECTOR256
#define CS2X_SIMD_VECTOR256 0
#endif
#ifndef CS2X_SIMD_VECTOR512
#define CS2X_SIMD_VECTOR512 0
#endif

/*
 * SIMD needs a compiler that is not in C89 mode (CS2X_INLINE of cs2x_runtime.h is defined
 * exactly then; the C89 mode stands for the legacy compilers, which get plain C), a processor
 * that has sets (x64, ARM64, 64-bit RISC-V) and one of its sets for one of the vector types
 * (above). A build in which no type has a set therefore has no side and includes nothing of
 * the processor. "cs2x --no-simd" is that build: it takes the sets away before anything is
 * generated. Native Client compiles x64 code with a GCC from 2009 and is a hosted platform:
 * plain C.
 *
 *   CS2X_SIMD_X64, CS2X_SIMD_ARM64, CS2X_SIMD_RISCV
 *                               The processor the C is compiled for, where a vector type has
 *                               a set of it.
 *   CS2X_SIMD_TEST_INTRINSICS   Not an option of cs2x; the tests of CS2X define it. GCC and
 *                               Clang then take the side of Visual C++, which is how that
 *                               side is compiled and run on a machine without Visual C++.
 *   CS2X_SIMD_TEST_GNU          Not an option of cs2x either. A GCC older than 14 then takes
 *                               the side of the vector types for RISC-V, which it compiles
 *                               without one instruction of the vector extension: that the
 *                               side is right for GCC can be tested with such a compiler.
 *
 * CS2X_SIMD_WIDEST is the widest register the side has code for. The intrinsics side has none
 * for 512 bits yet: there a type on AVX-512 is two registers of 256 bits.
 */
#define CS2X_SIMD_SET_IN(set, first, last) ((set) >= (first) && (set) <= (last))
#define CS2X_SIMD_ANY_SET_IN(first, last) \
    (CS2X_SIMD_SET_IN(CS2X_SIMD_VECTOR, first, last) || CS2X_SIMD_SET_IN(CS2X_SIMD_VECTOR64, first, last) \
    || CS2X_SIMD_SET_IN(CS2X_SIMD_VECTOR128, first, last) || CS2X_SIMD_SET_IN(CS2X_SIMD_VECTOR256, first, last) \
    || CS2X_SIMD_SET_IN(CS2X_SIMD_VECTOR512, first, last))

#if defined(CS2X_INLINE) && !defined(__native_client__)
#if defined(__x86_64__) || (defined(_M_X64) && !defined(_M_ARM64EC))
#if CS2X_SIMD_ANY_SET_IN(1, 4)
#define CS2X_SIMD_X64 1
#endif
#elif defined(__aarch64__)
#if CS2X_SIMD_ANY_SET_IN(5, 5)
#define CS2X_SIMD_ARM64 1
#endif
#elif defined(__riscv) && defined(__riscv_xlen)
#if __riscv_xlen == 64 && CS2X_SIMD_ANY_SET_IN(6, 7)
#define CS2X_SIMD_RISCV 1
#endif
#endif
#endif

#if defined(CS2X_SIMD_X64)
#if defined(CS2X_SIMD_TEST_INTRINSICS)
#define CS2X_SIMD_INTRINSICS 1
#elif defined(__GNUC__) || defined(__clang__)
#define CS2X_SIMD_GNU 1
#elif defined(_MSC_VER)
#define CS2X_SIMD_INTRINSICS 1
#endif
#elif defined(CS2X_SIMD_ARM64)
/* Visual C++ for ARM64 does not define __aarch64__: it has no side yet and gets plain C. */
#if defined(__GNUC__) || defined(__clang__)
#define CS2X_SIMD_GNU 1
#endif
#elif defined(CS2X_SIMD_RISCV)
#if defined(__clang__) || defined(CS2X_SIMD_TEST_GNU)
#define CS2X_SIMD_GNU 1
#elif defined(__GNUC__)
#if __GNUC__ >= 14
#define CS2X_SIMD_GNU 1
#endif
#endif
#endif

#if defined(CS2X_SIMD_GNU)
#define CS2X_SIMD 1
#define CS2X_SIMD_WIDEST 512
#elif defined(CS2X_SIMD_INTRINSICS)
#define CS2X_SIMD 1
#define CS2X_SIMD_WIDEST 256
#else
#define CS2X_SIMD_WIDEST 0
#endif

/* The intrinsics of the processor, for the few operations the side of GCC and Clang has no C operator for, and for the side of Visual C++. */
#if defined(CS2X_SIMD) && defined(CS2X_SIMD_X64)
#if CS2X_SIMD_ANY_SET_IN(2, 4)
#include <immintrin.h>
#else
#include <emmintrin.h>
#endif
#elif defined(CS2X_SIMD) && defined(CS2X_SIMD_ARM64)
#include <arm_neon.h>
#endif

/*
 * The bits of the registers a type of "bits" bits on the set "set" is computed in: 0 for plain
 * C, and for a set of another processor. The vector extension of RISC-V has no such limit:
 * the compiler computes a type of any width as one vector (see the top of this file), which
 * the 512 stands for.
 * These are read by #if, where Visual C++ takes "a ? b : c ? d : e" only with the second
 * choice in parentheses of its own (error C1017 without them).
 */
#define CS2X_SIMD_LESSER(a, b) ((a) < (b) ? (a) : (b))
#if defined(CS2X_SIMD_X64)
#define CS2X_SIMD_REGISTER(set) ((set) > 4 ? 0 : ((set) == 4 ? 512 : ((set) == 3 ? 256 : ((set) >= 1 ? 128 : 0))))
#elif defined(CS2X_SIMD_ARM64)
#define CS2X_SIMD_REGISTER(set) ((set) == 5 ? 128 : 0)
#elif defined(CS2X_SIMD_RISCV)
#define CS2X_SIMD_REGISTER(set) (CS2X_SIMD_SET_IN(set, 6, 7) ? 512 : 0)
#else
#define CS2X_SIMD_REGISTER(set) 0
#endif
#define CS2X_VECTOR_REGISTER(bits, set) CS2X_SIMD_LESSER(bits, CS2X_SIMD_LESSER(CS2X_SIMD_WIDEST, CS2X_SIMD_REGISTER(set)))

/*
 * A vector of 64 bits. ARM64 has registers of 64 bits and RISC-V takes a part of a register;
 * x64 has neither, so GCC and Clang compute it in half a register of 128 there and Visual
 * C++ gets plain C.
 */
#if defined(CS2X_SIMD_GNU)
#if CS2X_SIMD_REGISTER(CS2X_SIMD_VECTOR64) != 0
#define CS2X_VECTOR64_REGISTER 64
#endif
#endif
#if !defined(CS2X_VECTOR64_REGISTER)
#define CS2X_VECTOR64_REGISTER 0
#endif
#define CS2X_VECTOR128_REGISTER CS2X_VECTOR_REGISTER(128, CS2X_SIMD_VECTOR128)
#define CS2X_VECTOR256_REGISTER CS2X_VECTOR_REGISTER(256, CS2X_SIMD_VECTOR256)
#define CS2X_VECTOR512_REGISTER CS2X_VECTOR_REGISTER(512, CS2X_SIMD_VECTOR512)

/*
 * System.Numerics.Vector<T> is as wide as the registers of its set, with and without SIMD and
 * on every processor: the number of the set alone decides it. (AVX-512: 512 bits. AVX2 and
 * RVV 256: 256 bits.)
 */
#if CS2X_SIMD_VECTOR == 4
#define CS2X_VECTOR_BITS 512
#elif CS2X_SIMD_VECTOR == 3 || CS2X_SIMD_VECTOR == 7
#define CS2X_VECTOR_BITS 256
#else
#define CS2X_VECTOR_BITS 128
#endif
#define CS2X_VECTOR_T_REGISTER CS2X_VECTOR_REGISTER(CS2X_VECTOR_BITS, CS2X_SIMD_VECTOR)

/* IsHardwareAccelerated of each type: whether it is one register as wide as itself. */
#define cs2x_vector_is_hardware_accelerated() ((cs2x_bool)(CS2X_VECTOR_T_REGISTER == CS2X_VECTOR_BITS))
#define cs2x_vector64_is_hardware_accelerated() ((cs2x_bool)(CS2X_VECTOR64_REGISTER == 64))
#define cs2x_vector128_is_hardware_accelerated() ((cs2x_bool)(CS2X_VECTOR128_REGISTER == 128))
#define cs2x_vector256_is_hardware_accelerated() ((cs2x_bool)(CS2X_VECTOR256_REGISTER == 256))
#define cs2x_vector512_is_hardware_accelerated() ((cs2x_bool)(CS2X_VECTOR512_REGISTER == 512))

/* Count of each type: a constant of the build. */
#define cs2x_vector64_sbyte_count() 8
#define cs2x_vector64_byte_count() 8
#define cs2x_vector64_int16_count() 4
#define cs2x_vector64_uint16_count() 4
#define cs2x_vector64_int32_count() 2
#define cs2x_vector64_uint32_count() 2
#define cs2x_vector64_int64_count() 1
#define cs2x_vector64_uint64_count() 1
#define cs2x_vector64_single_count() 2
#define cs2x_vector64_double_count() 1

#define cs2x_vector128_sbyte_count() 16
#define cs2x_vector128_byte_count() 16
#define cs2x_vector128_int16_count() 8
#define cs2x_vector128_uint16_count() 8
#define cs2x_vector128_int32_count() 4
#define cs2x_vector128_uint32_count() 4
#define cs2x_vector128_int64_count() 2
#define cs2x_vector128_uint64_count() 2
#define cs2x_vector128_single_count() 4
#define cs2x_vector128_double_count() 2

#define cs2x_vector256_sbyte_count() 32
#define cs2x_vector256_byte_count() 32
#define cs2x_vector256_int16_count() 16
#define cs2x_vector256_uint16_count() 16
#define cs2x_vector256_int32_count() 8
#define cs2x_vector256_uint32_count() 8
#define cs2x_vector256_int64_count() 4
#define cs2x_vector256_uint64_count() 4
#define cs2x_vector256_single_count() 8
#define cs2x_vector256_double_count() 4

#define cs2x_vector512_sbyte_count() 64
#define cs2x_vector512_byte_count() 64
#define cs2x_vector512_int16_count() 32
#define cs2x_vector512_uint16_count() 32
#define cs2x_vector512_int32_count() 16
#define cs2x_vector512_uint32_count() 16
#define cs2x_vector512_int64_count() 8
#define cs2x_vector512_uint64_count() 8
#define cs2x_vector512_single_count() 16
#define cs2x_vector512_double_count() 8

#define cs2x_vector_sbyte_count() (CS2X_VECTOR_BITS / 8)
#define cs2x_vector_byte_count() (CS2X_VECTOR_BITS / 8)
#define cs2x_vector_int16_count() (CS2X_VECTOR_BITS / 16)
#define cs2x_vector_uint16_count() (CS2X_VECTOR_BITS / 16)
#define cs2x_vector_int32_count() (CS2X_VECTOR_BITS / 32)
#define cs2x_vector_uint32_count() (CS2X_VECTOR_BITS / 32)
#define cs2x_vector_int64_count() (CS2X_VECTOR_BITS / 64)
#define cs2x_vector_uint64_count() (CS2X_VECTOR_BITS / 64)
#define cs2x_vector_single_count() (CS2X_VECTOR_BITS / 32)
#define cs2x_vector_double_count() (CS2X_VECTOR_BITS / 64)

/*
 * The functions of this file are small. Like the small functions of cs2x_runtime.h they are
 * static inline functions with C99 or later. In C89 they are ordinary functions: static ones
 * in the one file of single-file output, and in multi-file output functions that exist once,
 * in cs2x_vectors.c, which defines CS2X_VECTORS_SOURCE before it includes this file. Every
 * other C89 translation unit only sees their prototypes.
 */
#if defined(CS2X_INLINE)
#define CS2X_VECTOR_FUNCTION CS2X_INLINE
#elif defined(CS2X_SINGLE_FILE)
#define CS2X_VECTOR_FUNCTION static
#elif defined(CS2X_VECTORS_SOURCE)
#define CS2X_VECTOR_FUNCTION
#endif

/* The layout the C emitter gives an array of an element type: where a vector is loaded from and stored to. */
typedef struct cs2x_int8_vector_array { cs2x_array base; cs2x_int8 items[1]; } cs2x_int8_vector_array;
typedef struct cs2x_uint8_vector_array { cs2x_array base; cs2x_uint8 items[1]; } cs2x_uint8_vector_array;
typedef struct cs2x_int16_vector_array { cs2x_array base; cs2x_int16 items[1]; } cs2x_int16_vector_array;
typedef struct cs2x_uint16_vector_array { cs2x_array base; cs2x_uint16 items[1]; } cs2x_uint16_vector_array;
typedef struct cs2x_int32_vector_array { cs2x_array base; cs2x_int32 items[1]; } cs2x_int32_vector_array;
typedef struct cs2x_uint32_vector_array { cs2x_array base; cs2x_uint32 items[1]; } cs2x_uint32_vector_array;
typedef struct cs2x_int64_vector_array { cs2x_array base; cs2x_int64 items[1]; } cs2x_int64_vector_array;
typedef struct cs2x_uint64_vector_array { cs2x_array base; cs2x_uint64 items[1]; } cs2x_uint64_vector_array;
typedef struct cs2x_single_vector_array { cs2x_array base; cs2x_single items[1]; } cs2x_single_vector_array;
typedef struct cs2x_double_vector_array { cs2x_array base; cs2x_double items[1]; } cs2x_double_vector_array;

/*
 * How this file is written. A macro below writes the types or the functions of one vector
 * type for all ten element types. "P" is what the names of that vector type start with
 * (cs2x_vector128_), and c8, c16, c32 and c64 are the numbers of elements of 8, 16, 32 and 64
 * bits it has. The macros for one element type take the C type ("type": cs2x_vector128_int32),
 * the element type and the number of elements ("count").
 */

/*
 * Plain C: a struct of the elements. Also what a register of 256 bits is kept in for Visual
 * C++. The two unions are for the bits of floats in plain C (CS2X_VECTOR_BITS_FLOAT).
 */
#define CS2X_VECTOR_PLAIN_TYPES(P, c8, c16, c32, c64) \
    typedef struct P##sbyte { cs2x_int8 e[c8]; } P##sbyte; \
    typedef struct P##byte { cs2x_uint8 e[c8]; } P##byte; \
    typedef struct P##int16 { cs2x_int16 e[c16]; } P##int16; \
    typedef struct P##uint16 { cs2x_uint16 e[c16]; } P##uint16; \
    typedef struct P##int32 { cs2x_int32 e[c32]; } P##int32; \
    typedef struct P##uint32 { cs2x_uint32 e[c32]; } P##uint32; \
    typedef struct P##int64 { cs2x_int64 e[c64]; } P##int64; \
    typedef struct P##uint64 { cs2x_uint64 e[c64]; } P##uint64; \
    typedef struct P##single { cs2x_single e[c32]; } P##single; \
    typedef struct P##double { cs2x_double e[c64]; } P##double; \
    typedef union P##single_bits { P##single as_vector; cs2x_uint32 as_bits[c32]; } P##single_bits; \
    typedef union P##double_bits { P##double as_vector; cs2x_uint64 as_bits[c64]; } P##double_bits;

/* Two halves: "H" is what the names of the half start with. */
#define CS2X_VECTOR_PAIR_TYPES(P, H) \
    typedef struct P##sbyte { H##sbyte lower; H##sbyte upper; } P##sbyte; \
    typedef struct P##byte { H##byte lower; H##byte upper; } P##byte; \
    typedef struct P##int16 { H##int16 lower; H##int16 upper; } P##int16; \
    typedef struct P##uint16 { H##uint16 lower; H##uint16 upper; } P##uint16; \
    typedef struct P##int32 { H##int32 lower; H##int32 upper; } P##int32; \
    typedef struct P##uint32 { H##uint32 lower; H##uint32 upper; } P##uint32; \
    typedef struct P##int64 { H##int64 lower; H##int64 upper; } P##int64; \
    typedef struct P##uint64 { H##uint64 lower; H##uint64 upper; } P##uint64; \
    typedef struct P##single { H##single lower; H##single upper; } P##single; \
    typedef struct P##double { H##double lower; H##double upper; } P##double;

#if !defined(CS2X_VECTOR_FUNCTION)

/* ---- A C89 translation unit that does not hold the functions: their prototypes ------------- */

#define CS2X_VECTOR_ALL_ANY_PROTOTYPES(type, operation) \
    cs2x_bool type##_##operation##_all(type left, type right); \
    cs2x_bool type##_##operation##_any(type left, type right);

#define CS2X_VECTOR_PROTOTYPES(type, element) \
    type type##_zero(void); \
    type type##_one(void); \
    type type##_all_bits_set(void); \
    type type##_create(element value); \
    type type##_from_array(cs2x_array* values, cs2x_int32 index); \
    void type##_copy_to(const type* self, cs2x_array* destination, cs2x_int32 index); \
    element type##_get_element(const type* self, cs2x_int32 index); \
    type type##_with_element(type vector, cs2x_int32 index, element value); \
    type type##_add(type left, type right); \
    type type##_subtract(type left, type right); \
    type type##_multiply(type left, type right); \
    type type##_divide(type left, type right); \
    type type##_negate(type value); \
    type type##_bitwise_and(type left, type right); \
    type type##_bitwise_or(type left, type right); \
    type type##_xor(type left, type right); \
    type type##_and_not(type left, type right); \
    type type##_ones_complement(type value); \
    type type##_conditional_select(type condition, type left, type right); \
    type type##_equals(type left, type right); \
    type type##_less_than(type left, type right); \
    type type##_less_than_or_equal(type left, type right); \
    type type##_greater_than(type left, type right); \
    type type##_greater_than_or_equal(type left, type right); \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(type, equals) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(type, less_than) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(type, less_than_or_equal) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(type, greater_than) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(type, greater_than_or_equal) \
    type type##_min(type left, type right); \
    type type##_max(type left, type right); \
    type type##_abs(type value); \
    type type##_square_root(type value); \
    element type##_sum(type value); \
    element type##_dot(type left, type right);

#define CS2X_VECTOR_PLAIN(P, c8, c16, c32, c64) \
    CS2X_VECTOR_PLAIN_TYPES(P, c8, c16, c32, c64) \
    CS2X_VECTOR_PROTOTYPES(P##sbyte, cs2x_int8) \
    CS2X_VECTOR_PROTOTYPES(P##byte, cs2x_uint8) \
    CS2X_VECTOR_PROTOTYPES(P##int16, cs2x_int16) \
    CS2X_VECTOR_PROTOTYPES(P##uint16, cs2x_uint16) \
    CS2X_VECTOR_PROTOTYPES(P##int32, cs2x_int32) \
    CS2X_VECTOR_PROTOTYPES(P##uint32, cs2x_uint32) \
    CS2X_VECTOR_PROTOTYPES(P##int64, cs2x_int64) \
    CS2X_VECTOR_PROTOTYPES(P##uint64, cs2x_uint64) \
    CS2X_VECTOR_PROTOTYPES(P##single, cs2x_single) \
    CS2X_VECTOR_PROTOTYPES(P##double, cs2x_double)

#define CS2X_VECTOR_HALVES_OF(type, half, KIND) \
    half type##_get_lower(type value); \
    half type##_get_upper(type value); \
    type type##_from_halves(half lower, half upper);
#define CS2X_VECTOR_HALVES_PLAIN_OF(type, half, count) CS2X_VECTOR_HALVES_OF(type, half, WHOLE)

#else

/* ---- Checks -------------------------------------------------------------------------------- */

/*
 * The checks of the build options, for the functions that take an array or an index. A
 * default build has neither: an index outside the array is undefined behaviour, as for an
 * array element.
 */
#if defined(CS2X_NULL_CHECKS)
#define CS2X_VECTOR_NOT_NULL(array) if ((array) == NULL) { CS2X_AUDIT("--null-checks"); cs2x_throw_null_reference(); }
#else
#define CS2X_VECTOR_NOT_NULL(array)
#endif

#if defined(CS2X_BOUNDS_CHECKS)
#define CS2X_VECTOR_IN_RANGE(condition) if (!(condition)) { CS2X_AUDIT("--bounds-checks"); cs2x_throw_index_out_of_range(); }
#else
#define CS2X_VECTOR_IN_RANGE(condition)
#endif

/*
 * One integer divided by another. With "cs2x --arithmetic-checks" it is the checked division
 * of the runtime, as for an int of generated code: a division by zero raises
 * DivideByZeroException and the smallest integer divided by -1 OverflowException. Without the
 * option both are undefined behaviour. "kind" is the integer type the division is done in
 * (int32, uint32, int64 or uint64). Floats have no such check: a float divided by zero is
 * infinite.
 */
#if defined(CS2X_ARITHMETIC_CHECKS)
#define CS2X_VECTOR_QUOTIENT(kind, left, right) cs2x_##kind##_divide(left, right)
#else
#define CS2X_VECTOR_QUOTIENT(kind, left, right) ((left) / (right))
#endif

/* ---- Operations done element by element ---------------------------------------------------- */

/*
 * An operation that is done element by element is written out: one statement for each
 * element, and no loop over them. A loop of a fixed count is only fast where the C compiler
 * unrolls it, and many do not: GCC at -O2 unrolls one only where it can make SIMD
 * instructions of it, and a legacy compiler never does. Nothing here is left to that.
 *
 * CS2X_VECTOR_STEPS_<count>(STEP, p, q, r) writes the statement STEP(i, p, q, r) for every index
 * i of a vector of that many elements, from 0 up, and CS2X_VECTOR_STEPS_AFTER_FIRST_<count>
 * for every index but 0. STEP is the name of one of the macros below; "p", "q" and "r" are
 * handed on to it, and are what that macro says (it gets all three, and may use none).
 */
#define CS2X_VECTOR_STEPS_AFTER_FIRST_1(STEP, p, q, r)
#define CS2X_VECTOR_STEPS_AFTER_FIRST_2(STEP, p, q, r) \
    STEP(1, p, q, r)
#define CS2X_VECTOR_STEPS_AFTER_FIRST_4(STEP, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_2(STEP, p, q, r) \
    STEP(2, p, q, r) \
    STEP(3, p, q, r)
#define CS2X_VECTOR_STEPS_AFTER_FIRST_8(STEP, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_4(STEP, p, q, r) \
    STEP(4, p, q, r) \
    STEP(5, p, q, r) \
    STEP(6, p, q, r) \
    STEP(7, p, q, r)
#define CS2X_VECTOR_STEPS_AFTER_FIRST_16(STEP, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_8(STEP, p, q, r) \
    STEP(8, p, q, r) \
    STEP(9, p, q, r) \
    STEP(10, p, q, r) \
    STEP(11, p, q, r) \
    STEP(12, p, q, r) \
    STEP(13, p, q, r) \
    STEP(14, p, q, r) \
    STEP(15, p, q, r)
#define CS2X_VECTOR_STEPS_AFTER_FIRST_32(STEP, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_16(STEP, p, q, r) \
    STEP(16, p, q, r) \
    STEP(17, p, q, r) \
    STEP(18, p, q, r) \
    STEP(19, p, q, r) \
    STEP(20, p, q, r) \
    STEP(21, p, q, r) \
    STEP(22, p, q, r) \
    STEP(23, p, q, r) \
    STEP(24, p, q, r) \
    STEP(25, p, q, r) \
    STEP(26, p, q, r) \
    STEP(27, p, q, r) \
    STEP(28, p, q, r) \
    STEP(29, p, q, r) \
    STEP(30, p, q, r) \
    STEP(31, p, q, r)
#define CS2X_VECTOR_STEPS_AFTER_FIRST_64(STEP, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_32(STEP, p, q, r) \
    STEP(32, p, q, r) \
    STEP(33, p, q, r) \
    STEP(34, p, q, r) \
    STEP(35, p, q, r) \
    STEP(36, p, q, r) \
    STEP(37, p, q, r) \
    STEP(38, p, q, r) \
    STEP(39, p, q, r) \
    STEP(40, p, q, r) \
    STEP(41, p, q, r) \
    STEP(42, p, q, r) \
    STEP(43, p, q, r) \
    STEP(44, p, q, r) \
    STEP(45, p, q, r) \
    STEP(46, p, q, r) \
    STEP(47, p, q, r) \
    STEP(48, p, q, r) \
    STEP(49, p, q, r) \
    STEP(50, p, q, r) \
    STEP(51, p, q, r) \
    STEP(52, p, q, r) \
    STEP(53, p, q, r) \
    STEP(54, p, q, r) \
    STEP(55, p, q, r) \
    STEP(56, p, q, r) \
    STEP(57, p, q, r) \
    STEP(58, p, q, r) \
    STEP(59, p, q, r) \
    STEP(60, p, q, r) \
    STEP(61, p, q, r) \
    STEP(62, p, q, r) \
    STEP(63, p, q, r)

#define CS2X_VECTOR_STEPS_1(STEP, p, q, r) \
    STEP(0, p, q, r)
#define CS2X_VECTOR_STEPS_2(STEP, p, q, r) \
    STEP(0, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_2(STEP, p, q, r)
#define CS2X_VECTOR_STEPS_4(STEP, p, q, r) \
    STEP(0, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_4(STEP, p, q, r)
#define CS2X_VECTOR_STEPS_8(STEP, p, q, r) \
    STEP(0, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_8(STEP, p, q, r)
#define CS2X_VECTOR_STEPS_16(STEP, p, q, r) \
    STEP(0, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_16(STEP, p, q, r)
#define CS2X_VECTOR_STEPS_32(STEP, p, q, r) \
    STEP(0, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_32(STEP, p, q, r)
#define CS2X_VECTOR_STEPS_64(STEP, p, q, r) \
    STEP(0, p, q, r) \
    CS2X_VECTOR_STEPS_AFTER_FIRST_64(STEP, p, q, r)

/*
 * The elements of a vector of a function, as an array "name.e" ("left.e", "right.e" or
 * "value.e"). "MODE" says how the function gets them:
 *
 *   IN_PLACE   the vector is a struct of that array (plain C, and a register kept in
 *              memory): the parameter is used as it is.
 *   COPIED     the vector is a register. The elements are copied out of the parameter and
 *              back with memcpy, which a compiler turns into one move of the register; this
 *              is how an operation without an instruction of its own is done.
 *
 * The elements are named through the struct and not through a pointer to them: with a
 * pointer Clang 23 kept a Vector128<int> in two halves of 64 bits and was a half slower.
 */
#define CS2X_VECTOR_PARAMETER_IN_PLACE(name) name
#define CS2X_VECTOR_ELEMENTS_IN_PLACE(element, count, name)
#define CS2X_VECTOR_RETURN_IN_PLACE(name) return name;
#define CS2X_VECTOR_PARAMETER_COPIED(name) name##_register
#define CS2X_VECTOR_ELEMENTS_COPIED(element, count, name) struct { element e[count]; } name; memcpy(name.e, &name##_register, sizeof(name##_register));
#define CS2X_VECTOR_RETURN_COPIED(name) memcpy(&name##_register, name.e, sizeof(name##_register)); return name##_register;

/*
 * The statements of the operations, for the element i: of "left" and "right", with the
 * result left in "left", or of "value".
 *
 * "wide" is the type the integers are computed in: an unsigned type of 32 bits or more, where
 * a result that does not fit wraps around, which is what C# does and what the instructions do.
 * (In C the result of two signed integers that does not fit is undefined, and two ushort are
 * multiplied as int.) For floats it is the element type. "kind" is the integer type a
 * division is done in (CS2X_VECTOR_QUOTIENT), and "IS" the operator of a comparison, whose
 * result is all bits of the element set where it holds and none where it does not. The
 * comparison here is for integers; that of floats in plain C is further down.
 */
#define CS2X_VECTOR_STEP_ADD(i, element, wide, r) left.e[i] = (element)((wide)left.e[i] + (wide)right.e[i]);
#define CS2X_VECTOR_STEP_SUBTRACT(i, element, wide, r) left.e[i] = (element)((wide)left.e[i] - (wide)right.e[i]);
#define CS2X_VECTOR_STEP_MULTIPLY(i, element, wide, r) left.e[i] = (element)((wide)left.e[i] * (wide)right.e[i]);
#define CS2X_VECTOR_STEP_DIVIDE(i, element, kind, r) left.e[i] = (element)(CS2X_VECTOR_QUOTIENT(kind, left.e[i], right.e[i]));
#define CS2X_VECTOR_STEP_FLOAT_DIVIDE(i, element, q, r) left.e[i] = (element)(left.e[i] / right.e[i]);
#define CS2X_VECTOR_STEP_MIN(i, element, q, r) left.e[i] = (element)(left.e[i] < right.e[i] ? left.e[i] : right.e[i]);
#define CS2X_VECTOR_STEP_MAX(i, element, q, r) left.e[i] = (element)(left.e[i] > right.e[i] ? left.e[i] : right.e[i]);
#define CS2X_VECTOR_STEP_COMPARE(i, element, IS, r) left.e[i] = (element)(left.e[i] IS right.e[i] ? ~(element)0 : (element)0);
#define CS2X_VECTOR_STEP_NEGATE(i, element, wide, r) value.e[i] = (element)((wide)0 - (wide)value.e[i]);
#define CS2X_VECTOR_STEP_FLOAT_NEGATE(i, element, q, r) value.e[i] = (element)(-value.e[i]);
#define CS2X_VECTOR_STEP_SIGNED_ABS(i, element, wide, r) value.e[i] = (element)(value.e[i] < 0 ? (wide)0 - (wide)value.e[i] : (wide)value.e[i]);
#define CS2X_VECTOR_STEP_FLOAT_ABS(i, element, q, r) value.e[i] = (element)fabs(value.e[i]);
/* Math.Sqrt of each element, as System.Numerics does for integers too. */
#define CS2X_VECTOR_STEP_SQUARE_ROOT(i, element, q, r) value.e[i] = (element)sqrt((cs2x_double)value.e[i]);
/* The elements are added from the first to the last: "sum" starts as value.e[0]. */
#define CS2X_VECTOR_STEP_SUM(i, element, wide, r) sum = (element)((wide)sum + (wide)value.e[i]);

/* left.e[i] = STEP of left.e[i] and right.e[i], for every element. "q" is what STEP takes after the element type. */
#define CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, operation, STEP, q) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type CS2X_VECTOR_PARAMETER_##MODE(left), type CS2X_VECTOR_PARAMETER_##MODE(right)) \
    { \
        CS2X_VECTOR_ELEMENTS_##MODE(element, count, left) \
        CS2X_VECTOR_ELEMENTS_##MODE(element, count, right) \
        CS2X_VECTOR_STEPS_##count(STEP, element, q, q) \
        CS2X_VECTOR_RETURN_##MODE(left) \
    }

/* value.e[i] = STEP of value.e[i], for every element. */
#define CS2X_VECTOR_EACH_UNARY(MODE, type, element, count, operation, STEP, q) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type CS2X_VECTOR_PARAMETER_##MODE(value)) \
    { \
        CS2X_VECTOR_ELEMENTS_##MODE(element, count, value) \
        CS2X_VECTOR_STEPS_##count(STEP, element, q, q) \
        CS2X_VECTOR_RETURN_##MODE(value) \
    }

/*
 * The operations that have no instruction in a set: element by element. Plain C has all of
 * them this way.
 */
#define CS2X_VECTOR_EACH_DIVIDE(MODE, type, element, count, kind) CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, divide, CS2X_VECTOR_STEP_DIVIDE, kind)
#define CS2X_VECTOR_EACH_MULTIPLY(MODE, type, element, count, wide) CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, multiply, CS2X_VECTOR_STEP_MULTIPLY, wide)
#define CS2X_VECTOR_EACH_MIN_MAX(MODE, type, element, count) \
    CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, min, CS2X_VECTOR_STEP_MIN, element) \
    CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, max, CS2X_VECTOR_STEP_MAX, element)
#define CS2X_VECTOR_EACH_EQUALS(MODE, type, element, count) CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, equals, CS2X_VECTOR_STEP_COMPARE, ==)
#define CS2X_VECTOR_EACH_ORDER(MODE, type, element, count) \
    CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, less_than, CS2X_VECTOR_STEP_COMPARE, <) \
    CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, less_than_or_equal, CS2X_VECTOR_STEP_COMPARE, <=) \
    CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, greater_than, CS2X_VECTOR_STEP_COMPARE, >) \
    CS2X_VECTOR_EACH_BINARY(MODE, type, element, count, greater_than_or_equal, CS2X_VECTOR_STEP_COMPARE, >=)
#define CS2X_VECTOR_EACH_SIGNED_ABS(MODE, type, element, count, wide) CS2X_VECTOR_EACH_UNARY(MODE, type, element, count, abs, CS2X_VECTOR_STEP_SIGNED_ABS, wide)
#define CS2X_VECTOR_EACH_SQUARE_ROOT(MODE, type, element, count) CS2X_VECTOR_EACH_UNARY(MODE, type, element, count, square_root, CS2X_VECTOR_STEP_SQUARE_ROOT, element)

/* ---- Operations that are the same for every kind of vector --------------------------------- */

#if defined(CS2X_SIMD)

/*
 * Whether a comparison holds for every element, and for at least one, of a vector that is a
 * register or a pair of them. A comparison gives a vector with all bits of an element set
 * where it holds and none where it does not, so these look at the bytes of that vector at
 * "comparison": sixteen at a time with the instruction x64 has for it, and eight at a time
 * as an integer on the other processors. There is one for each size of a vector in bytes
 * (8, 16, 32 and 64), written out. Plain C compares the elements themselves (further down).
 */
#if defined(CS2X_SIMD_X64)
#define CS2X_VECTOR_BYTES_SET(comparison, offset) _mm_movemask_epi8(_mm_loadu_si128((const __m128i*)((const unsigned char*)(comparison) + (offset))))
#define CS2X_VECTOR_HOLDS_ALL_8(comparison) ((_mm_movemask_epi8(_mm_loadl_epi64((const __m128i*)(comparison))) & 0xFF) == 0xFF)
#define CS2X_VECTOR_HOLDS_ALL_16(comparison) (CS2X_VECTOR_BYTES_SET(comparison, 0) == 0xFFFF)
#define CS2X_VECTOR_HOLDS_ALL_32(comparison) \
    (CS2X_VECTOR_BYTES_SET(comparison, 0) == 0xFFFF \
    && CS2X_VECTOR_BYTES_SET(comparison, 16) == 0xFFFF)
#define CS2X_VECTOR_HOLDS_ALL_64(comparison) \
    (CS2X_VECTOR_BYTES_SET(comparison, 0) == 0xFFFF \
    && CS2X_VECTOR_BYTES_SET(comparison, 16) == 0xFFFF \
    && CS2X_VECTOR_BYTES_SET(comparison, 32) == 0xFFFF \
    && CS2X_VECTOR_BYTES_SET(comparison, 48) == 0xFFFF)
#define CS2X_VECTOR_HOLDS_ANY_8(comparison) ((_mm_movemask_epi8(_mm_loadl_epi64((const __m128i*)(comparison))) & 0xFF) != 0)
#define CS2X_VECTOR_HOLDS_ANY_16(comparison) (CS2X_VECTOR_BYTES_SET(comparison, 0) != 0)
#define CS2X_VECTOR_HOLDS_ANY_32(comparison) \
    (CS2X_VECTOR_BYTES_SET(comparison, 0) != 0 \
    || CS2X_VECTOR_BYTES_SET(comparison, 16) != 0)
#define CS2X_VECTOR_HOLDS_ANY_64(comparison) \
    (CS2X_VECTOR_BYTES_SET(comparison, 0) != 0 \
    || CS2X_VECTOR_BYTES_SET(comparison, 16) != 0 \
    || CS2X_VECTOR_BYTES_SET(comparison, 32) != 0 \
    || CS2X_VECTOR_BYTES_SET(comparison, 48) != 0)
#else
CS2X_VECTOR_FUNCTION cs2x_uint64 cs2x_vector_word(const void* bytes)
{
    cs2x_uint64 word;
    memcpy(&word, bytes, sizeof(word));
    return word;
}
#define CS2X_VECTOR_WORD(comparison, offset) cs2x_vector_word((const unsigned char*)(comparison) + (offset))
#define CS2X_VECTOR_WORD_SET (~(cs2x_uint64)0)
#define CS2X_VECTOR_HOLDS_ALL_8(comparison) (CS2X_VECTOR_WORD(comparison, 0) == CS2X_VECTOR_WORD_SET)
#define CS2X_VECTOR_HOLDS_ALL_16(comparison) \
    (CS2X_VECTOR_WORD(comparison, 0) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 8) == CS2X_VECTOR_WORD_SET)
#define CS2X_VECTOR_HOLDS_ALL_32(comparison) \
    (CS2X_VECTOR_WORD(comparison, 0) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 8) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 16) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 24) == CS2X_VECTOR_WORD_SET)
#define CS2X_VECTOR_HOLDS_ALL_64(comparison) \
    (CS2X_VECTOR_WORD(comparison, 0) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 8) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 16) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 24) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 32) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 40) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 48) == CS2X_VECTOR_WORD_SET \
    && CS2X_VECTOR_WORD(comparison, 56) == CS2X_VECTOR_WORD_SET)
#define CS2X_VECTOR_HOLDS_ANY_8(comparison) (CS2X_VECTOR_WORD(comparison, 0) != 0)
#define CS2X_VECTOR_HOLDS_ANY_16(comparison) \
    (CS2X_VECTOR_WORD(comparison, 0) != 0 \
    || CS2X_VECTOR_WORD(comparison, 8) != 0)
#define CS2X_VECTOR_HOLDS_ANY_32(comparison) \
    (CS2X_VECTOR_WORD(comparison, 0) != 0 \
    || CS2X_VECTOR_WORD(comparison, 8) != 0 \
    || CS2X_VECTOR_WORD(comparison, 16) != 0 \
    || CS2X_VECTOR_WORD(comparison, 24) != 0)
#define CS2X_VECTOR_HOLDS_ANY_64(comparison) \
    (CS2X_VECTOR_WORD(comparison, 0) != 0 \
    || CS2X_VECTOR_WORD(comparison, 8) != 0 \
    || CS2X_VECTOR_WORD(comparison, 16) != 0 \
    || CS2X_VECTOR_WORD(comparison, 24) != 0 \
    || CS2X_VECTOR_WORD(comparison, 32) != 0 \
    || CS2X_VECTOR_WORD(comparison, 40) != 0 \
    || CS2X_VECTOR_WORD(comparison, 48) != 0 \
    || CS2X_VECTOR_WORD(comparison, 56) != 0)
#endif

/* "bytes" is the size of the vector, as a number. */
#define CS2X_VECTOR_ALL_ANY(type, operation, bytes) \
    CS2X_VECTOR_FUNCTION cs2x_bool type##_##operation##_all(type left, type right) \
    { \
        type comparison = type##_##operation(left, right); \
        return (cs2x_bool)CS2X_VECTOR_HOLDS_ALL_##bytes(&comparison); \
    } \
    CS2X_VECTOR_FUNCTION cs2x_bool type##_##operation##_any(type left, type right) \
    { \
        type comparison = type##_##operation(left, right); \
        return (cs2x_bool)CS2X_VECTOR_HOLDS_ANY_##bytes(&comparison); \
    }

#endif

/*
 * A vector from the bytes at "source", and to the bytes at "target". A vector that is one
 * register is moved as a whole: the C compiler makes one load or store of it. (Plain C has
 * no use for these: it reads and writes the elements, further down.)
 * A pair is moved a half at a time (CS2X_VECTOR_PAIR_MOVE_OF), so that each half is the load
 * or store of its register; moved as a whole it would go through memory, and be read there
 * in other pieces than it was written in, which a processor waits for.
 */
#define CS2X_VECTOR_MOVE_OF(type) \
    CS2X_VECTOR_FUNCTION type type##_load(const void* source) \
    { \
        type result; \
        memcpy(&result, source, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION void type##_store(void* target, const type* self) \
    { \
        memcpy(target, self, sizeof(*self)); \
    }

#define CS2X_VECTOR_MOVE(P) \
    CS2X_VECTOR_MOVE_OF(P##sbyte) \
    CS2X_VECTOR_MOVE_OF(P##byte) \
    CS2X_VECTOR_MOVE_OF(P##int16) \
    CS2X_VECTOR_MOVE_OF(P##uint16) \
    CS2X_VECTOR_MOVE_OF(P##int32) \
    CS2X_VECTOR_MOVE_OF(P##uint32) \
    CS2X_VECTOR_MOVE_OF(P##int64) \
    CS2X_VECTOR_MOVE_OF(P##uint64) \
    CS2X_VECTOR_MOVE_OF(P##single) \
    CS2X_VECTOR_MOVE_OF(P##double)

/*
 * What a vector that is a register, or a pair of them, has beyond its instructions. Such a
 * vector is its elements one after the other in memory, whatever it is made of, so these
 * reach them with memcpy. "bytes" is the size of the vector, as a number.
 */
#define CS2X_VECTOR_COMMON_OF(type, element, count, wide, bytes) \
    CS2X_VECTOR_FUNCTION type type##_zero(void) \
    { \
        type result; \
        memset(&result, 0, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_all_bits_set(void) \
    { \
        type result; \
        memset(&result, 0xFF, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_one(void) \
    { \
        return type##_create((element)1); \
    } \
    /* A vector of the elements values[index] and up. */ \
    CS2X_VECTOR_FUNCTION type type##_from_array(cs2x_array* values, cs2x_int32 index) \
    { \
        CS2X_VECTOR_NOT_NULL(values) \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index <= values->length - count) \
        return type##_load(((element##_vector_array*)values)->items + index); \
    } \
    /* vector.CopyTo(destination, index) */ \
    CS2X_VECTOR_FUNCTION void type##_copy_to(const type* self, cs2x_array* destination, cs2x_int32 index) \
    { \
        CS2X_VECTOR_NOT_NULL(destination) \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index <= destination->length - count) \
        type##_store(((element##_vector_array*)destination)->items + index, self); \
    } \
    /* vector[index] */ \
    CS2X_VECTOR_FUNCTION element type##_get_element(const type* self, cs2x_int32 index) \
    { \
        element elements[count]; \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index < count) \
        memcpy(elements, self, sizeof(*self)); \
        return elements[index]; \
    } \
    CS2X_VECTOR_FUNCTION type type##_with_element(type vector, cs2x_int32 index, element value) \
    { \
        element elements[count]; \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index < count) \
        memcpy(elements, &vector, sizeof(vector)); \
        elements[index] = value; \
        memcpy(&vector, elements, sizeof(vector)); \
        return vector; \
    } \
    /* The elements are added from the first to the last in every build, so that a sum of floats is the same number with and without SIMD. */ \
    /* "wide" is the type they are added in: an unsigned type for integers, where a sum that does not fit wraps around. */ \
    CS2X_VECTOR_FUNCTION element type##_sum(type value_register) \
    { \
        element sum; \
        CS2X_VECTOR_ELEMENTS_COPIED(element, count, value) \
        sum = value.e[0]; \
        CS2X_VECTOR_STEPS_AFTER_FIRST_##count(CS2X_VECTOR_STEP_SUM, element, wide, wide) \
        return sum; \
    } \
    CS2X_VECTOR_FUNCTION element type##_dot(type left, type right) \
    { \
        return type##_sum(type##_multiply(left, right)); \
    } \
    CS2X_VECTOR_ALL_ANY(type, equals, bytes) \
    CS2X_VECTOR_ALL_ANY(type, less_than, bytes) \
    CS2X_VECTOR_ALL_ANY(type, less_than_or_equal, bytes) \
    CS2X_VECTOR_ALL_ANY(type, greater_than, bytes) \
    CS2X_VECTOR_ALL_ANY(type, greater_than_or_equal, bytes)

#define CS2X_VECTOR_COMMON(P, c8, c16, c32, c64) \
    CS2X_VECTOR_COMMON_OF(P##sbyte, cs2x_int8, c8, cs2x_uint32, c8) \
    CS2X_VECTOR_COMMON_OF(P##byte, cs2x_uint8, c8, cs2x_uint32, c8) \
    CS2X_VECTOR_COMMON_OF(P##int16, cs2x_int16, c16, cs2x_uint32, c8) \
    CS2X_VECTOR_COMMON_OF(P##uint16, cs2x_uint16, c16, cs2x_uint32, c8) \
    CS2X_VECTOR_COMMON_OF(P##int32, cs2x_int32, c32, cs2x_uint32, c8) \
    CS2X_VECTOR_COMMON_OF(P##uint32, cs2x_uint32, c32, cs2x_uint32, c8) \
    CS2X_VECTOR_COMMON_OF(P##int64, cs2x_int64, c64, cs2x_uint64, c8) \
    CS2X_VECTOR_COMMON_OF(P##uint64, cs2x_uint64, c64, cs2x_uint64, c8) \
    CS2X_VECTOR_COMMON_OF(P##single, cs2x_single, c32, cs2x_single, c8) \
    CS2X_VECTOR_COMMON_OF(P##double, cs2x_double, c64, cs2x_double, c8)

/*
 * The two halves of a vector as vectors of half the width, and a vector made of two such:
 * GetLower, GetUpper and Create. The type of half the width is a vector type of its own (a
 * Vector128<T> for a Vector256<T>), with its own set, so the bytes go from one to the other.
 * "KIND" is what the wider vector is, and decides how:
 *
 *   WHOLE          plain C, and a vector of half the width that is not: the bytes are copied.
 *                  (Where both are plain C it is CS2X_VECTOR_HALVES_PLAIN_OF, further down.)
 *   PAIR           two halves: each is copied to and from the vector of half the width.
 *   REGISTER_128   one register: its halves are taken out of it and put into it with the
 *   REGISTER_256   instructions for that. Copied as bytes the register would be written to
 *   REGISTER_512   memory in two pieces and read back in one, which a processor waits for.
 */
#define CS2X_VECTOR_HALVES_OF(type, half, KIND) CS2X_VECTOR_HALVES_##KIND(type, half)

#define CS2X_VECTOR_HALVES_WHOLE(type, half) \
    CS2X_VECTOR_FUNCTION half type##_get_lower(type value) \
    { \
        half result; \
        memcpy(&result, &value, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION half type##_get_upper(type value) \
    { \
        half result; \
        memcpy(&result, (const char*)&value + sizeof(result), sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_from_halves(half lower, half upper) \
    { \
        type result; \
        memcpy(&result, &lower, sizeof(lower)); \
        memcpy((char*)&result + sizeof(lower), &upper, sizeof(upper)); \
        return result; \
    }

#define CS2X_VECTOR_HALVES_PAIR(type, half) \
    CS2X_VECTOR_FUNCTION half type##_get_lower(type value) \
    { \
        half result; \
        memcpy(&result, &value.lower, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION half type##_get_upper(type value) \
    { \
        half result; \
        memcpy(&result, &value.upper, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_from_halves(half lower, half upper) \
    { \
        type result; \
        memcpy(&result.lower, &lower, sizeof(lower)); \
        memcpy(&result.upper, &upper, sizeof(upper)); \
        return result; \
    }

#if defined(CS2X_SIMD)

/* "whole" and "part" are the registers as the processor's intrinsics or the compiler name them; LOWER, UPPER and JOIN are expressions of "bits", and of "low" and "high". */
#define CS2X_VECTOR_HALVES_REGISTER(type, half, whole, part, LOWER, UPPER, JOIN) \
    CS2X_VECTOR_FUNCTION half type##_get_lower(type value) \
    { \
        half result; \
        whole bits; \
        part taken; \
        memcpy(&bits, &value, sizeof(bits)); \
        taken = LOWER; \
        memcpy(&result, &taken, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION half type##_get_upper(type value) \
    { \
        half result; \
        whole bits; \
        part taken; \
        memcpy(&bits, &value, sizeof(bits)); \
        taken = UPPER; \
        memcpy(&result, &taken, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_from_halves(half lower, half upper) \
    { \
        type result; \
        whole bits; \
        part low; \
        part high; \
        memset(&low, 0, sizeof(low)); \
        memset(&high, 0, sizeof(high)); \
        memcpy(&low, &lower, sizeof(lower)); \
        memcpy(&high, &upper, sizeof(upper)); \
        bits = JOIN; \
        memcpy(&result, &bits, sizeof(result)); \
        return result; \
    }

#if defined(CS2X_SIMD_X64)

/* A half of 64 bits is the low half of a register of 128. */
#define CS2X_VECTOR_HALVES_REGISTER_128(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, __m128i, __m128i, bits, _mm_unpackhi_epi64(bits, bits), _mm_unpacklo_epi64(low, high))
#define CS2X_VECTOR_HALVES_REGISTER_256(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, __m256i, __m128i, _mm256_castsi256_si128(bits), _mm256_extractf128_si256(bits, 1), \
        _mm256_insertf128_si256(_mm256_castsi128_si256(low), high, 1))
#define CS2X_VECTOR_HALVES_REGISTER_512(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, __m512i, __m256i, _mm512_castsi512_si256(bits), _mm512_extracti64x4_epi64(bits, 1), \
        _mm512_inserti64x4(_mm512_castsi256_si512(low), high, 1))

#elif defined(CS2X_SIMD_ARM64)

/* A register of 128 bits is two of 64. Nothing is wider, so the wider types are pairs. */
#define CS2X_VECTOR_HALVES_REGISTER_128(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, uint64x2_t, uint64x1_t, vget_low_u64(bits), vget_high_u64(bits), vcombine_u64(low, high))

#elif defined(CS2X_SIMD_RISCV)

/* The compiler takes elements out of a vector and puts two vectors together (__builtin_shufflevector). These are vectors of integers of 64 bits. */
typedef cs2x_uint64 cs2x_vector_bits64 __attribute__((vector_size(8)));
typedef cs2x_uint64 cs2x_vector_bits128 __attribute__((vector_size(16)));
typedef cs2x_uint64 cs2x_vector_bits256 __attribute__((vector_size(32), aligned(16)));
typedef cs2x_uint64 cs2x_vector_bits512 __attribute__((vector_size(64), aligned(16)));
#define CS2X_VECTOR_HALVES_REGISTER_128(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, cs2x_vector_bits128, cs2x_vector_bits64, __builtin_shufflevector(bits, bits, 0), __builtin_shufflevector(bits, bits, 1), \
        __builtin_shufflevector(low, high, 0, 1))
#define CS2X_VECTOR_HALVES_REGISTER_256(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, cs2x_vector_bits256, cs2x_vector_bits128, __builtin_shufflevector(bits, bits, 0, 1), __builtin_shufflevector(bits, bits, 2, 3), \
        __builtin_shufflevector(low, high, 0, 1, 2, 3))
#define CS2X_VECTOR_HALVES_REGISTER_512(type, half) \
    CS2X_VECTOR_HALVES_REGISTER(type, half, cs2x_vector_bits512, cs2x_vector_bits256, __builtin_shufflevector(bits, bits, 0, 1, 2, 3), __builtin_shufflevector(bits, bits, 4, 5, 6, 7), \
        __builtin_shufflevector(low, high, 0, 1, 2, 3, 4, 5, 6, 7))

#endif

#endif

/* ---- Plain C: a struct of the elements, and a statement for each of them ------------------- */

/*
 * The bits of the element i of a plain vector "name", as an integer, for the operations on
 * bits and for the result of a comparison (all bits of an element set, or none). "KIND" says
 * what the elements are, and "bits" is the type of that integer:
 *
 *   INTEGERS   the elements themselves, in the vector.
 *   FLOATS     unsigned integers as wide as the floats, in a union with the vector
 *              (CS2X_VECTOR_PLAIN_TYPES): the bits of a float cannot be reached through its
 *              value, and a union needs nothing of the C library and nothing of an optimizer.
 *
 * A function says which vectors it wants the bits of (CS2X_VECTOR_BITS_OF_<KIND>, then
 * CS2X_VECTOR_BITS_TAKE_<KIND>) or makes a new one (CS2X_VECTOR_BITS_NEW_<KIND>), and returns
 * one with CS2X_VECTOR_BITS_RETURN_<KIND>. For integers only the new vector is anything.
 */
#define CS2X_VECTOR_BITS_INTEGERS(name, i) name.e[i]
#define CS2X_VECTOR_BITS_OF_INTEGERS(type, name)
#define CS2X_VECTOR_BITS_TAKE_INTEGERS(name)
#define CS2X_VECTOR_BITS_NEW_INTEGERS(type, name) type name;
#define CS2X_VECTOR_BITS_RETURN_INTEGERS(name) return name;
#define CS2X_VECTOR_BITS_FLOATS(name, i) name##_bits.as_bits[i]
#define CS2X_VECTOR_BITS_OF_FLOATS(type, name) type##_bits name##_bits;
#define CS2X_VECTOR_BITS_TAKE_FLOATS(name) name##_bits.as_vector = name;
#define CS2X_VECTOR_BITS_NEW_FLOATS(type, name) type##_bits name##_bits;
#define CS2X_VECTOR_BITS_RETURN_FLOATS(name) return name##_bits.as_vector;

/* The statements of plain C, for the element i. "IS" is the operator of a comparison. */
#define CS2X_VECTOR_STEP_CREATE(i, p, q, r) result.e[i] = value;
#define CS2X_VECTOR_STEP_ZERO(i, p, q, r) result.e[i] = 0;
#define CS2X_VECTOR_STEP_LOAD(i, p, q, r) result.e[i] = items[i];
#define CS2X_VECTOR_STEP_STORE(i, p, q, r) items[i] = self->e[i];
#define CS2X_VECTOR_STEP_AND(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(left, i) = (bits)(CS2X_VECTOR_BITS_##KIND(left, i) & CS2X_VECTOR_BITS_##KIND(right, i));
#define CS2X_VECTOR_STEP_OR(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(left, i) = (bits)(CS2X_VECTOR_BITS_##KIND(left, i) | CS2X_VECTOR_BITS_##KIND(right, i));
#define CS2X_VECTOR_STEP_XOR(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(left, i) = (bits)(CS2X_VECTOR_BITS_##KIND(left, i) ^ CS2X_VECTOR_BITS_##KIND(right, i));
#define CS2X_VECTOR_STEP_AND_NOT(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(left, i) = (bits)(CS2X_VECTOR_BITS_##KIND(left, i) & ~CS2X_VECTOR_BITS_##KIND(right, i));
#define CS2X_VECTOR_STEP_ONES_COMPLEMENT(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(value, i) = (bits)~CS2X_VECTOR_BITS_##KIND(value, i);
#define CS2X_VECTOR_STEP_SELECT(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(left, i) = (bits)((CS2X_VECTOR_BITS_##KIND(condition, i) & CS2X_VECTOR_BITS_##KIND(left, i)) | (~CS2X_VECTOR_BITS_##KIND(condition, i) & CS2X_VECTOR_BITS_##KIND(right, i)));
#define CS2X_VECTOR_STEP_ALL_BITS(i, KIND, bits, r) CS2X_VECTOR_BITS_##KIND(result, i) = (bits)~(bits)0;
#define CS2X_VECTOR_STEP_HOLDS(i, KIND, bits, IS) CS2X_VECTOR_BITS_##KIND(result, i) = (bits)(left.e[i] IS right.e[i] ? ~(bits)0 : (bits)0);
#define CS2X_VECTOR_STEP_UNLESS(i, IS, q, r) if (!(left.e[i] IS right.e[i])) return 0;
#define CS2X_VECTOR_STEP_WHERE(i, IS, q, r) if (left.e[i] IS right.e[i]) return 1;
#define CS2X_VECTOR_STEP_LOWER(i, p, q, r) result.e[i] = value.e[i];
#define CS2X_VECTOR_STEP_UPPER(i, count, q, r) result.e[i] = value.e[i + count];
#define CS2X_VECTOR_STEP_FROM_LOWER(i, p, q, r) result.e[i] = lower.e[i];
#define CS2X_VECTOR_STEP_FROM_UPPER(i, count, q, r) result.e[i + count] = upper.e[i];

/* The bits of left = STEP of the bits of left and of right, for every element. */
#define CS2X_VECTOR_PLAIN_BITWISE(KIND, type, bits, count, operation, STEP) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type left, type right) \
    { \
        CS2X_VECTOR_BITS_OF_##KIND(type, left) \
        CS2X_VECTOR_BITS_OF_##KIND(type, right) \
        CS2X_VECTOR_BITS_TAKE_##KIND(left) \
        CS2X_VECTOR_BITS_TAKE_##KIND(right) \
        CS2X_VECTOR_STEPS_##count(STEP, KIND, bits, bits) \
        CS2X_VECTOR_BITS_RETURN_##KIND(left) \
    }

/*
 * A comparison: the vector with all bits of an element set where "IS" holds for the two
 * elements and none where it does not, and whether it holds for every element, and for at
 * least one. The last two compare the elements themselves and stop at the first that decides.
 */
#define CS2X_VECTOR_PLAIN_COMPARE(KIND, type, bits, count, operation, IS) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type left, type right) \
    { \
        CS2X_VECTOR_BITS_NEW_##KIND(type, result) \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_HOLDS, KIND, bits, IS) \
        CS2X_VECTOR_BITS_RETURN_##KIND(result) \
    } \
    CS2X_VECTOR_FUNCTION cs2x_bool type##_##operation##_all(type left, type right) \
    { \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_UNLESS, IS, IS, IS) \
        return 1; \
    } \
    CS2X_VECTOR_FUNCTION cs2x_bool type##_##operation##_any(type left, type right) \
    { \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_WHERE, IS, IS, IS) \
        return 0; \
    }

#define CS2X_VECTOR_PLAIN_OF(KIND, type, element, count, wide, bits) \
    CS2X_VECTOR_FUNCTION type type##_create(element value) \
    { \
        type result; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_CREATE, element, element, element) \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_zero(void) \
    { \
        type result; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_ZERO, element, element, element) \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_all_bits_set(void) \
    { \
        CS2X_VECTOR_BITS_NEW_##KIND(type, result) \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_ALL_BITS, KIND, bits, bits) \
        CS2X_VECTOR_BITS_RETURN_##KIND(result) \
    } \
    CS2X_VECTOR_FUNCTION type type##_one(void) \
    { \
        return type##_create((element)1); \
    } \
    /* A vector of the elements values[index] and up. */ \
    CS2X_VECTOR_FUNCTION type type##_from_array(cs2x_array* values, cs2x_int32 index) \
    { \
        type result; \
        const element* items; \
        CS2X_VECTOR_NOT_NULL(values) \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index <= values->length - count) \
        items = ((element##_vector_array*)values)->items + index; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_LOAD, element, element, element) \
        return result; \
    } \
    /* vector.CopyTo(destination, index) */ \
    CS2X_VECTOR_FUNCTION void type##_copy_to(const type* self, cs2x_array* destination, cs2x_int32 index) \
    { \
        element* items; \
        CS2X_VECTOR_NOT_NULL(destination) \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index <= destination->length - count) \
        items = ((element##_vector_array*)destination)->items + index; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_STORE, element, element, element) \
    } \
    /* vector[index] */ \
    CS2X_VECTOR_FUNCTION element type##_get_element(const type* self, cs2x_int32 index) \
    { \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index < count) \
        return self->e[index]; \
    } \
    CS2X_VECTOR_FUNCTION type type##_with_element(type vector, cs2x_int32 index, element value) \
    { \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index < count) \
        vector.e[index] = value; \
        return vector; \
    } \
    CS2X_VECTOR_EACH_BINARY(IN_PLACE, type, element, count, add, CS2X_VECTOR_STEP_ADD, wide) \
    CS2X_VECTOR_EACH_BINARY(IN_PLACE, type, element, count, subtract, CS2X_VECTOR_STEP_SUBTRACT, wide) \
    CS2X_VECTOR_EACH_MULTIPLY(IN_PLACE, type, element, count, wide) \
    CS2X_VECTOR_PLAIN_BITWISE(KIND, type, bits, count, bitwise_and, CS2X_VECTOR_STEP_AND) \
    CS2X_VECTOR_PLAIN_BITWISE(KIND, type, bits, count, bitwise_or, CS2X_VECTOR_STEP_OR) \
    CS2X_VECTOR_PLAIN_BITWISE(KIND, type, bits, count, xor, CS2X_VECTOR_STEP_XOR) \
    CS2X_VECTOR_PLAIN_BITWISE(KIND, type, bits, count, and_not, CS2X_VECTOR_STEP_AND_NOT) \
    CS2X_VECTOR_FUNCTION type type##_ones_complement(type value) \
    { \
        CS2X_VECTOR_BITS_OF_##KIND(type, value) \
        CS2X_VECTOR_BITS_TAKE_##KIND(value) \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_ONES_COMPLEMENT, KIND, bits, bits) \
        CS2X_VECTOR_BITS_RETURN_##KIND(value) \
    } \
    CS2X_VECTOR_FUNCTION type type##_conditional_select(type condition, type left, type right) \
    { \
        CS2X_VECTOR_BITS_OF_##KIND(type, condition) \
        CS2X_VECTOR_BITS_OF_##KIND(type, left) \
        CS2X_VECTOR_BITS_OF_##KIND(type, right) \
        CS2X_VECTOR_BITS_TAKE_##KIND(condition) \
        CS2X_VECTOR_BITS_TAKE_##KIND(left) \
        CS2X_VECTOR_BITS_TAKE_##KIND(right) \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_SELECT, KIND, bits, bits) \
        CS2X_VECTOR_BITS_RETURN_##KIND(left) \
    } \
    CS2X_VECTOR_PLAIN_COMPARE(KIND, type, bits, count, equals, ==) \
    CS2X_VECTOR_PLAIN_COMPARE(KIND, type, bits, count, less_than, <) \
    CS2X_VECTOR_PLAIN_COMPARE(KIND, type, bits, count, less_than_or_equal, <=) \
    CS2X_VECTOR_PLAIN_COMPARE(KIND, type, bits, count, greater_than, >) \
    CS2X_VECTOR_PLAIN_COMPARE(KIND, type, bits, count, greater_than_or_equal, >=) \
    CS2X_VECTOR_EACH_MIN_MAX(IN_PLACE, type, element, count) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(IN_PLACE, type, element, count) \
    /* The elements are added from the first to the last in every build, so that a sum of floats is the same number with and without SIMD. */ \
    /* "wide" is the type they are added in: an unsigned type for integers, where a sum that does not fit wraps around. */ \
    CS2X_VECTOR_FUNCTION element type##_sum(type value) \
    { \
        element sum = value.e[0]; \
        CS2X_VECTOR_STEPS_AFTER_FIRST_##count(CS2X_VECTOR_STEP_SUM, element, wide, wide) \
        return sum; \
    } \
    CS2X_VECTOR_FUNCTION element type##_dot(type left, type right) \
    { \
        return type##_sum(type##_multiply(left, right)); \
    }

#define CS2X_VECTOR_PLAIN_SIGNED(type, element, count, wide, kind) \
    CS2X_VECTOR_EACH_DIVIDE(IN_PLACE, type, element, count, kind) \
    CS2X_VECTOR_EACH_UNARY(IN_PLACE, type, element, count, negate, CS2X_VECTOR_STEP_NEGATE, wide) \
    CS2X_VECTOR_EACH_SIGNED_ABS(IN_PLACE, type, element, count, wide) \
    CS2X_VECTOR_PLAIN_OF(INTEGERS, type, element, count, wide, element)

#define CS2X_VECTOR_PLAIN_UNSIGNED(type, element, count, wide, kind) \
    CS2X_VECTOR_EACH_DIVIDE(IN_PLACE, type, element, count, kind) \
    CS2X_VECTOR_EACH_UNARY(IN_PLACE, type, element, count, negate, CS2X_VECTOR_STEP_NEGATE, wide) \
    CS2X_VECTOR_FUNCTION type type##_abs(type value) { return value; } \
    CS2X_VECTOR_PLAIN_OF(INTEGERS, type, element, count, wide, element)

#define CS2X_VECTOR_PLAIN_FLOAT(type, element, count, bits) \
    CS2X_VECTOR_EACH_BINARY(IN_PLACE, type, element, count, divide, CS2X_VECTOR_STEP_FLOAT_DIVIDE, element) \
    CS2X_VECTOR_EACH_UNARY(IN_PLACE, type, element, count, negate, CS2X_VECTOR_STEP_FLOAT_NEGATE, element) \
    CS2X_VECTOR_EACH_UNARY(IN_PLACE, type, element, count, abs, CS2X_VECTOR_STEP_FLOAT_ABS, element) \
    CS2X_VECTOR_PLAIN_OF(FLOATS, type, element, count, element, bits)

#define CS2X_VECTOR_PLAIN(P, c8, c16, c32, c64) \
    CS2X_VECTOR_PLAIN_TYPES(P, c8, c16, c32, c64) \
    CS2X_VECTOR_PLAIN_SIGNED(P##sbyte, cs2x_int8, c8, cs2x_uint32, int32) \
    CS2X_VECTOR_PLAIN_UNSIGNED(P##byte, cs2x_uint8, c8, cs2x_uint32, uint32) \
    CS2X_VECTOR_PLAIN_SIGNED(P##int16, cs2x_int16, c16, cs2x_uint32, int32) \
    CS2X_VECTOR_PLAIN_UNSIGNED(P##uint16, cs2x_uint16, c16, cs2x_uint32, uint32) \
    CS2X_VECTOR_PLAIN_SIGNED(P##int32, cs2x_int32, c32, cs2x_uint32, int32) \
    CS2X_VECTOR_PLAIN_UNSIGNED(P##uint32, cs2x_uint32, c32, cs2x_uint32, uint32) \
    CS2X_VECTOR_PLAIN_SIGNED(P##int64, cs2x_int64, c64, cs2x_uint64, int64) \
    CS2X_VECTOR_PLAIN_UNSIGNED(P##uint64, cs2x_uint64, c64, cs2x_uint64, uint64) \
    CS2X_VECTOR_PLAIN_FLOAT(P##single, cs2x_single, c32, cs2x_uint32) \
    CS2X_VECTOR_PLAIN_FLOAT(P##double, cs2x_double, c64, cs2x_uint64)

/*
 * GetLower, GetUpper and Create(lower, upper) where the vector and the one of half the width
 * are both plain C: the elements, one by one. "count" is the number of elements of the half.
 */
#define CS2X_VECTOR_HALVES_PLAIN_OF(type, half, count) \
    CS2X_VECTOR_FUNCTION half type##_get_lower(type value) \
    { \
        half result; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_LOWER, count, count, count) \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION half type##_get_upper(type value) \
    { \
        half result; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_UPPER, count, count, count) \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_from_halves(half lower, half upper) \
    { \
        type result; \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_FROM_LOWER, count, count, count) \
        CS2X_VECTOR_STEPS_##count(CS2X_VECTOR_STEP_FROM_UPPER, count, count, count) \
        return result; \
    }

/* ---- Two halves: every operation is the operation of the half, twice ----------------------- */

#define CS2X_VECTOR_PAIR_BINARY(type, half, operation) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type left, type right) \
    { \
        left.lower = half##_##operation(left.lower, right.lower); \
        left.upper = half##_##operation(left.upper, right.upper); \
        return left; \
    }

#define CS2X_VECTOR_PAIR_UNARY(type, half, operation) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type value) \
    { \
        value.lower = half##_##operation(value.lower); \
        value.upper = half##_##operation(value.upper); \
        return value; \
    }

#define CS2X_VECTOR_PAIR_MOVE_OF(type, half) \
    CS2X_VECTOR_FUNCTION type type##_load(const void* source) \
    { \
        type result; \
        result.lower = half##_load(source); \
        result.upper = half##_load((const char*)source + sizeof(result.lower)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION void type##_store(void* target, const type* self) \
    { \
        half##_store(target, &self->lower); \
        half##_store((char*)target + sizeof(self->lower), &self->upper); \
    }

#define CS2X_VECTOR_PAIR_OF(type, half, element) \
    CS2X_VECTOR_PAIR_MOVE_OF(type, half) \
    CS2X_VECTOR_FUNCTION type type##_create(element value) \
    { \
        type result; \
        result.lower = half##_create(value); \
        result.upper = result.lower; \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION type type##_conditional_select(type condition, type left, type right) \
    { \
        left.lower = half##_conditional_select(condition.lower, left.lower, right.lower); \
        left.upper = half##_conditional_select(condition.upper, left.upper, right.upper); \
        return left; \
    } \
    CS2X_VECTOR_PAIR_BINARY(type, half, add) \
    CS2X_VECTOR_PAIR_BINARY(type, half, subtract) \
    CS2X_VECTOR_PAIR_BINARY(type, half, multiply) \
    CS2X_VECTOR_PAIR_BINARY(type, half, divide) \
    CS2X_VECTOR_PAIR_UNARY(type, half, negate) \
    CS2X_VECTOR_PAIR_BINARY(type, half, bitwise_and) \
    CS2X_VECTOR_PAIR_BINARY(type, half, bitwise_or) \
    CS2X_VECTOR_PAIR_BINARY(type, half, xor) \
    CS2X_VECTOR_PAIR_BINARY(type, half, and_not) \
    CS2X_VECTOR_PAIR_UNARY(type, half, ones_complement) \
    CS2X_VECTOR_PAIR_BINARY(type, half, equals) \
    CS2X_VECTOR_PAIR_BINARY(type, half, less_than) \
    CS2X_VECTOR_PAIR_BINARY(type, half, less_than_or_equal) \
    CS2X_VECTOR_PAIR_BINARY(type, half, greater_than) \
    CS2X_VECTOR_PAIR_BINARY(type, half, greater_than_or_equal) \
    CS2X_VECTOR_PAIR_BINARY(type, half, min) \
    CS2X_VECTOR_PAIR_BINARY(type, half, max) \
    CS2X_VECTOR_PAIR_UNARY(type, half, abs) \
    CS2X_VECTOR_PAIR_UNARY(type, half, square_root)

#define CS2X_VECTOR_PAIR(P, H) \
    CS2X_VECTOR_PAIR_TYPES(P, H) \
    CS2X_VECTOR_PAIR_OF(P##sbyte, H##sbyte, cs2x_int8) \
    CS2X_VECTOR_PAIR_OF(P##byte, H##byte, cs2x_uint8) \
    CS2X_VECTOR_PAIR_OF(P##int16, H##int16, cs2x_int16) \
    CS2X_VECTOR_PAIR_OF(P##uint16, H##uint16, cs2x_uint16) \
    CS2X_VECTOR_PAIR_OF(P##int32, H##int32, cs2x_int32) \
    CS2X_VECTOR_PAIR_OF(P##uint32, H##uint32, cs2x_uint32) \
    CS2X_VECTOR_PAIR_OF(P##int64, H##int64, cs2x_int64) \
    CS2X_VECTOR_PAIR_OF(P##uint64, H##uint64, cs2x_uint64) \
    CS2X_VECTOR_PAIR_OF(P##single, H##single, cs2x_single) \
    CS2X_VECTOR_PAIR_OF(P##double, H##double, cs2x_double)

#if defined(CS2X_SIMD_GNU)

/* ---- GCC and Clang: vector types and the C operators --------------------------------------- */

/*
 * "bytes" is the size of the vector. A vector type of the compiler is aligned to its size;
 * "alignment" is the 16 bytes an object has at most (see the top of this file).
 */
#define CS2X_VECTOR_GNU_TYPES(P, bytes, alignment) \
    typedef cs2x_int8 P##sbyte __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_uint8 P##byte __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_int16 P##int16 __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_uint16 P##uint16 __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_int32 P##int32 __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_uint32 P##uint32 __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_int64 P##int64 __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_uint64 P##uint64 __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_single P##single __attribute__((vector_size(bytes), aligned(alignment))); \
    typedef cs2x_double P##double __attribute__((vector_size(bytes), aligned(alignment)));

#define CS2X_VECTOR_SPLAT_1(v) { v }
#define CS2X_VECTOR_SPLAT_2(v) { v, v }
#define CS2X_VECTOR_SPLAT_4(v) { v, v, v, v }
#define CS2X_VECTOR_SPLAT_8(v) { v, v, v, v, v, v, v, v }
#define CS2X_VECTOR_SPLAT_16(v) { v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v }
#define CS2X_VECTOR_SPLAT_32(v) { v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v }
#define CS2X_VECTOR_SPLAT_64(v) \
    { v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, \
      v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v, v }

#define CS2X_VECTOR_GNU_BINARY(type, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type left, type right) { return EXPRESSION; }
#define CS2X_VECTOR_GNU_UNARY(type, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type value) { return EXPRESSION; }

/*
 * "bits" is the vector of unsigned integers as wide as the elements. A cast between two
 * vector types keeps the bits, so a vector is cast to it for the operations on bits, and the
 * result of a comparison (all bits of an element set, or none) is cast to the vector type.
 */
#define CS2X_VECTOR_GNU_OPERATORS(type, element, count, bits) \
    CS2X_VECTOR_FUNCTION type type##_create(element value) \
    { \
        type result = CS2X_VECTOR_SPLAT_##count(value); \
        return result; \
    } \
    CS2X_VECTOR_GNU_BINARY(type, bitwise_and, (type)((bits)left & (bits)right)) \
    CS2X_VECTOR_GNU_BINARY(type, bitwise_or, (type)((bits)left | (bits)right)) \
    CS2X_VECTOR_GNU_BINARY(type, xor, (type)((bits)left ^ (bits)right)) \
    CS2X_VECTOR_GNU_BINARY(type, and_not, (type)((bits)left & ~(bits)right)) \
    CS2X_VECTOR_GNU_UNARY(type, ones_complement, (type)~(bits)value) \
    CS2X_VECTOR_FUNCTION type type##_conditional_select(type condition, type left, type right) \
    { \
        return (type)(((bits)condition & (bits)left) | (~(bits)condition & (bits)right)); \
    } \
    CS2X_VECTOR_GNU_BINARY(type, equals, (type)(left == right)) \
    CS2X_VECTOR_GNU_BINARY(type, less_than, (type)(left < right)) \
    CS2X_VECTOR_GNU_BINARY(type, less_than_or_equal, (type)(left <= right)) \
    CS2X_VECTOR_GNU_BINARY(type, greater_than, (type)(left > right)) \
    CS2X_VECTOR_GNU_BINARY(type, greater_than_or_equal, (type)(left >= right)) \
    /* "left < right ? left : right" for each element, which is also what the instructions for floats do with a NaN. */ \
    CS2X_VECTOR_GNU_BINARY(type, min, (type)(((bits)left & (bits)(left < right)) | ((bits)right & ~(bits)(left < right)))) \
    CS2X_VECTOR_GNU_BINARY(type, max, (type)(((bits)left & (bits)(left > right)) | ((bits)right & ~(bits)(left > right))))

/*
 * Integers are added, subtracted and multiplied as unsigned integers: the bits are the same,
 * and a result that does not fit wraps around. x64 and NEON of ARM64 do not divide integers in
 * a SIMD register, so they are divided element by element. The vector extension of RISC-V
 * divides them, and so does SVE of ARM64, which the C compiler has in a program built with an
 * extension that has it (__ARM_FEATURE_SVE): the C operator is that instruction there (Clang; a GCC that does
 * not use SVE for a vector of NEON divides element by element itself). With
 * "cs2x --arithmetic-checks" the checked division of the runtime divides them element by
 * element there too.
 */
#if (defined(CS2X_SIMD_RISCV) || (defined(CS2X_SIMD_ARM64) && defined(__ARM_FEATURE_SVE))) && !defined(CS2X_ARITHMETIC_CHECKS)
#define CS2X_VECTOR_GNU_DIVIDE(type, element, count, kind) CS2X_VECTOR_GNU_BINARY(type, divide, left / right)
#else
#define CS2X_VECTOR_GNU_DIVIDE(type, element, count, kind) CS2X_VECTOR_EACH_DIVIDE(COPIED, type, element, count, kind)
#endif

#define CS2X_VECTOR_GNU_INTEGER(type, element, count, bits, kind) \
    CS2X_VECTOR_GNU_OPERATORS(type, element, count, bits) \
    CS2X_VECTOR_GNU_DIVIDE(type, element, count, kind) \
    CS2X_VECTOR_GNU_BINARY(type, add, (type)((bits)left + (bits)right)) \
    CS2X_VECTOR_GNU_BINARY(type, subtract, (type)((bits)left - (bits)right)) \
    CS2X_VECTOR_GNU_BINARY(type, multiply, (type)((bits)left * (bits)right)) \
    CS2X_VECTOR_GNU_UNARY(type, negate, (type)(-(bits)value)) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(COPIED, type, element, count)

/* (value ^ sign) - sign, where sign is all bits set for a negative element: the element negated, or itself. */
#define CS2X_VECTOR_GNU_SIGNED(type, element, count, bits, kind) \
    CS2X_VECTOR_GNU_INTEGER(type, element, count, bits, kind) \
    CS2X_VECTOR_GNU_UNARY(type, abs, (type)((((bits)value) ^ (bits)(value < 0)) - (bits)(value < 0)))

#define CS2X_VECTOR_GNU_UNSIGNED(type, element, count, bits, kind) \
    CS2X_VECTOR_GNU_INTEGER(type, element, count, bits, kind) \
    CS2X_VECTOR_GNU_UNARY(type, abs, value)

/* The sign of a float is its highest bit, which is the one bit of -0.0. */
#define CS2X_VECTOR_GNU_FLOAT(type, element, count, bits) \
    CS2X_VECTOR_GNU_OPERATORS(type, element, count, bits) \
    CS2X_VECTOR_GNU_BINARY(type, add, left + right) \
    CS2X_VECTOR_GNU_BINARY(type, subtract, left - right) \
    CS2X_VECTOR_GNU_BINARY(type, multiply, left * right) \
    CS2X_VECTOR_GNU_BINARY(type, divide, left / right) \
    CS2X_VECTOR_GNU_UNARY(type, negate, -value) \
    CS2X_VECTOR_GNU_UNARY(type, abs, (type)((bits)value & ~(bits)type##_create((element)-0.0)))

/*
 * The square root of floats is the one operation without a C operator. "ROOTS" writes it for
 * the two float types of a vector type, with the instruction the processor has for registers
 * of that width:
 *
 *   x64       the intrinsics of each width; a vector of 64 bits has none and is done element
 *             by element.
 *   ARM64     the intrinsics of NEON for 64 and for 128 bits. A cast between two vector types
 *             of one size keeps the bits, and those of NEON are such types.
 *   RISC-V    a built-in function of Clang for vectors of any width, which is the instruction
 *             of the vector extension. Where a compiler does not have it: element by element.
 */
#if defined(CS2X_SIMD_X64)
#define CS2X_VECTOR_GNU_ROOTS_64(P) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(COPIED, P##single, cs2x_single, 2) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(COPIED, P##double, cs2x_double, 1)
#define CS2X_VECTOR_GNU_ROOTS_128(P) \
    CS2X_VECTOR_GNU_UNARY(P##single, square_root, _mm_sqrt_ps(value)) \
    CS2X_VECTOR_GNU_UNARY(P##double, square_root, _mm_sqrt_pd(value))
#define CS2X_VECTOR_GNU_ROOTS_256(P) \
    CS2X_VECTOR_GNU_UNARY(P##single, square_root, _mm256_sqrt_ps(value)) \
    CS2X_VECTOR_GNU_UNARY(P##double, square_root, _mm256_sqrt_pd(value))
#define CS2X_VECTOR_GNU_ROOTS_512(P) \
    CS2X_VECTOR_GNU_UNARY(P##single, square_root, _mm512_sqrt_ps(value)) \
    CS2X_VECTOR_GNU_UNARY(P##double, square_root, _mm512_sqrt_pd(value))
#elif defined(CS2X_SIMD_ARM64)
#define CS2X_VECTOR_GNU_ROOTS_64(P) \
    CS2X_VECTOR_GNU_UNARY(P##single, square_root, (P##single)vsqrt_f32((float32x2_t)value)) \
    CS2X_VECTOR_GNU_UNARY(P##double, square_root, (P##double)vsqrt_f64((float64x1_t)value))
#define CS2X_VECTOR_GNU_ROOTS_128(P) \
    CS2X_VECTOR_GNU_UNARY(P##single, square_root, (P##single)vsqrtq_f32((float32x4_t)value)) \
    CS2X_VECTOR_GNU_UNARY(P##double, square_root, (P##double)vsqrtq_f64((float64x2_t)value))
#else
#if defined(__has_builtin)
#if __has_builtin(__builtin_elementwise_sqrt)
#define CS2X_VECTOR_GNU_ROOT(type, element, count) CS2X_VECTOR_GNU_UNARY(type, square_root, __builtin_elementwise_sqrt(value))
#endif
#endif
#if !defined(CS2X_VECTOR_GNU_ROOT)
#define CS2X_VECTOR_GNU_ROOT(type, element, count) CS2X_VECTOR_EACH_SQUARE_ROOT(COPIED, type, element, count)
#endif
#define CS2X_VECTOR_GNU_ROOTS_64(P) CS2X_VECTOR_GNU_ROOT(P##single, cs2x_single, 2) CS2X_VECTOR_GNU_ROOT(P##double, cs2x_double, 1)
#define CS2X_VECTOR_GNU_ROOTS_128(P) CS2X_VECTOR_GNU_ROOT(P##single, cs2x_single, 4) CS2X_VECTOR_GNU_ROOT(P##double, cs2x_double, 2)
#define CS2X_VECTOR_GNU_ROOTS_256(P) CS2X_VECTOR_GNU_ROOT(P##single, cs2x_single, 8) CS2X_VECTOR_GNU_ROOT(P##double, cs2x_double, 4)
#define CS2X_VECTOR_GNU_ROOTS_512(P) CS2X_VECTOR_GNU_ROOT(P##single, cs2x_single, 16) CS2X_VECTOR_GNU_ROOT(P##double, cs2x_double, 8)
#endif

#define CS2X_VECTOR_GNU(P, bytes, alignment, c8, c16, c32, c64, ROOTS) \
    CS2X_VECTOR_GNU_TYPES(P, bytes, alignment) \
    CS2X_VECTOR_GNU_SIGNED(P##sbyte, cs2x_int8, c8, P##byte, int32) \
    CS2X_VECTOR_GNU_UNSIGNED(P##byte, cs2x_uint8, c8, P##byte, uint32) \
    CS2X_VECTOR_GNU_SIGNED(P##int16, cs2x_int16, c16, P##uint16, int32) \
    CS2X_VECTOR_GNU_UNSIGNED(P##uint16, cs2x_uint16, c16, P##uint16, uint32) \
    CS2X_VECTOR_GNU_SIGNED(P##int32, cs2x_int32, c32, P##uint32, int32) \
    CS2X_VECTOR_GNU_UNSIGNED(P##uint32, cs2x_uint32, c32, P##uint32, uint32) \
    CS2X_VECTOR_GNU_SIGNED(P##int64, cs2x_int64, c64, P##uint64, int64) \
    CS2X_VECTOR_GNU_UNSIGNED(P##uint64, cs2x_uint64, c64, P##uint64, uint64) \
    CS2X_VECTOR_GNU_FLOAT(P##single, cs2x_single, c32, P##uint32) \
    CS2X_VECTOR_GNU_FLOAT(P##double, cs2x_double, c64, P##uint64) \
    ROOTS(P) \
    CS2X_VECTOR_MOVE(P)

/* One register of that many bits (on RISC-V one vector of the compiler, in as many registers as it takes). The set does not matter here: the compiler was given it. */
#define CS2X_VECTOR_REGISTER_64(P) CS2X_VECTOR_GNU(P, 8, 8, 8, 4, 2, 1, CS2X_VECTOR_GNU_ROOTS_64)
#define CS2X_VECTOR_REGISTER_128(P, set) CS2X_VECTOR_GNU(P, 16, 16, 16, 8, 4, 2, CS2X_VECTOR_GNU_ROOTS_128)
#define CS2X_VECTOR_REGISTER_256(P) CS2X_VECTOR_GNU(P, 32, 16, 32, 16, 8, 4, CS2X_VECTOR_GNU_ROOTS_256)
#define CS2X_VECTOR_REGISTER_512(P) CS2X_VECTOR_GNU(P, 64, 16, 64, 32, 16, 8, CS2X_VECTOR_GNU_ROOTS_512)

#elif defined(CS2X_SIMD_INTRINSICS)

/* ---- Visual C++: the intrinsics ------------------------------------------------------------ */

/*
 * The macros here are written once for registers of 128 and of 256 bits. They take
 *
 *   MM      what the names of the intrinsics start with: _mm or _mm256
 *   W       the bits of the register: 128 or 256
 *   K       the kind of register an operation is done in, as the name of its type ends:
 *           128i, 128, 128d, 256i, 256 or 256d (__m128i is a register of integers, __m128 of
 *           floats and __m128d of doubles)
 *   MODE    how an operation without an instruction reaches the elements (see above)
 *
 * A vector of 128 bits is the register type itself. A vector of 256 bits is a struct of its
 * elements that is loaded into a register and stored from it around each operation: __m256
 * is aligned to 32 bytes, which an object of the program is not.
 */
#define CS2X_VECTOR_M128_TYPES(P) \
    typedef __m128i P##sbyte; \
    typedef __m128i P##byte; \
    typedef __m128i P##int16; \
    typedef __m128i P##uint16; \
    typedef __m128i P##int32; \
    typedef __m128i P##uint32; \
    typedef __m128i P##int64; \
    typedef __m128i P##uint64; \
    typedef __m128 P##single; \
    typedef __m128d P##double;

#define CS2X_VECTOR_LOAD_128i(vector) (vector)
#define CS2X_VECTOR_LOAD_128(vector) (vector)
#define CS2X_VECTOR_LOAD_128d(vector) (vector)
#define CS2X_VECTOR_STORE_128i(type, EXPRESSION) return EXPRESSION;
#define CS2X_VECTOR_STORE_128(type, EXPRESSION) return EXPRESSION;
#define CS2X_VECTOR_STORE_128d(type, EXPRESSION) return EXPRESSION;

#define CS2X_VECTOR_LOAD_256i(vector) _mm256_loadu_si256((const __m256i*)(vector).e)
#define CS2X_VECTOR_LOAD_256(vector) _mm256_loadu_ps((vector).e)
#define CS2X_VECTOR_LOAD_256d(vector) _mm256_loadu_pd((vector).e)
#define CS2X_VECTOR_STORE_256i(type, EXPRESSION) type result; _mm256_storeu_si256((__m256i*)result.e, EXPRESSION); return result;
#define CS2X_VECTOR_STORE_256(type, EXPRESSION) type result; _mm256_storeu_ps(result.e, EXPRESSION); return result;
#define CS2X_VECTOR_STORE_256d(type, EXPRESSION) type result; _mm256_storeu_pd(result.e, EXPRESSION); return result;

/* EXPRESSION is written with the registers "left" and "right", or "value", or "condition", "left" and "right". */
#define CS2X_VECTOR_M_CREATE(type, element, K, EXPRESSION) \
    CS2X_VECTOR_FUNCTION type type##_create(element value) \
    { \
        CS2X_VECTOR_STORE_##K(type, EXPRESSION) \
    }
#define CS2X_VECTOR_M_BINARY(type, K, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type left_vector, type right_vector) \
    { \
        __m##K left = CS2X_VECTOR_LOAD_##K(left_vector); \
        __m##K right = CS2X_VECTOR_LOAD_##K(right_vector); \
        CS2X_VECTOR_STORE_##K(type, EXPRESSION) \
    }
#define CS2X_VECTOR_M_UNARY(type, K, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION type type##_##operation(type value_vector) \
    { \
        __m##K value = CS2X_VECTOR_LOAD_##K(value_vector); \
        CS2X_VECTOR_STORE_##K(type, EXPRESSION) \
    }
#define CS2X_VECTOR_M_SELECT(type, K, EXPRESSION) \
    CS2X_VECTOR_FUNCTION type type##_conditional_select(type condition_vector, type left_vector, type right_vector) \
    { \
        __m##K condition = CS2X_VECTOR_LOAD_##K(condition_vector); \
        __m##K left = CS2X_VECTOR_LOAD_##K(left_vector); \
        __m##K right = CS2X_VECTOR_LOAD_##K(right_vector); \
        CS2X_VECTOR_STORE_##K(type, EXPRESSION) \
    }

/* What every integer vector has an instruction for. "width" is the number of bits of an element, as the intrinsics name it. */
#define CS2X_VECTOR_M_INTEGER(type, element, count, width, kind, MM, W, MODE, CREATE) \
    CS2X_VECTOR_M_CREATE(type, element, W##i, CREATE) \
    CS2X_VECTOR_M_BINARY(type, W##i, add, MM##_add_epi##width(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, subtract, MM##_sub_epi##width(left, right)) \
    CS2X_VECTOR_M_UNARY(type, W##i, negate, MM##_sub_epi##width(MM##_setzero_si##W(), value)) \
    CS2X_VECTOR_M_BINARY(type, W##i, bitwise_and, MM##_and_si##W(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, bitwise_or, MM##_or_si##W(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, xor, MM##_xor_si##W(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, and_not, MM##_andnot_si##W(right, left)) \
    CS2X_VECTOR_M_UNARY(type, W##i, ones_complement, MM##_xor_si##W(value, MM##_set1_epi32(-1))) \
    CS2X_VECTOR_M_SELECT(type, W##i, MM##_or_si##W(MM##_and_si##W(condition, left), MM##_andnot_si##W(condition, right))) \
    CS2X_VECTOR_M_BINARY(type, W##i, equals, MM##_cmpeq_epi##width(left, right)) \
    CS2X_VECTOR_EACH_DIVIDE(MODE, type, element, count, kind) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(MODE, type, element, count)

/* The comparisons of signed integers, from the one instruction there is: greater than. */
#define CS2X_VECTOR_M_SIGNED_ORDER(type, width, MM, W) \
    CS2X_VECTOR_M_BINARY(type, W##i, less_than, MM##_cmpgt_epi##width(right, left)) \
    CS2X_VECTOR_M_BINARY(type, W##i, less_than_or_equal, MM##_xor_si##W(MM##_cmpgt_epi##width(left, right), MM##_set1_epi32(-1))) \
    CS2X_VECTOR_M_BINARY(type, W##i, greater_than, MM##_cmpgt_epi##width(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, greater_than_or_equal, MM##_xor_si##W(MM##_cmpgt_epi##width(right, left), MM##_set1_epi32(-1)))

/* The comparisons of unsigned integers, from the smaller and the larger of two: left <= right where the smaller is left. */
#define CS2X_VECTOR_M_UNSIGNED_ORDER(type, width, MM, W) \
    CS2X_VECTOR_M_BINARY(type, W##i, less_than, MM##_xor_si##W(MM##_cmpeq_epi##width(MM##_max_epu##width(left, right), left), MM##_set1_epi32(-1))) \
    CS2X_VECTOR_M_BINARY(type, W##i, less_than_or_equal, MM##_cmpeq_epi##width(MM##_min_epu##width(left, right), left)) \
    CS2X_VECTOR_M_BINARY(type, W##i, greater_than, MM##_xor_si##W(MM##_cmpeq_epi##width(MM##_min_epu##width(left, right), left), MM##_set1_epi32(-1))) \
    CS2X_VECTOR_M_BINARY(type, W##i, greater_than_or_equal, MM##_cmpeq_epi##width(MM##_max_epu##width(left, right), left))

/* The smaller or the larger of two signed elements, chosen by a comparison, where the set has no instruction for it. */
#define CS2X_VECTOR_M_SIGNED_CHOICE(type, width, MM, W) \
    CS2X_VECTOR_M_BINARY(type, W##i, min, MM##_or_si##W(MM##_and_si##W(MM##_cmpgt_epi##width(right, left), left), MM##_andnot_si##W(MM##_cmpgt_epi##width(right, left), right))) \
    CS2X_VECTOR_M_BINARY(type, W##i, max, MM##_or_si##W(MM##_and_si##W(MM##_cmpgt_epi##width(left, right), left), MM##_andnot_si##W(MM##_cmpgt_epi##width(left, right), right)))

/* (value ^ sign) - sign, where sign is all bits set for a negative element: the element negated, or itself. */
#define CS2X_VECTOR_M_SIGNED_ABS(type, width, MM, W) \
    CS2X_VECTOR_M_UNARY(type, W##i, abs, MM##_sub_epi##width(MM##_xor_si##W(value, MM##_cmpgt_epi##width(MM##_setzero_si##W(), value)), MM##_cmpgt_epi##width(MM##_setzero_si##W(), value)))

#define CS2X_VECTOR_M_MIN_MAX(type, W, MM, suffix) \
    CS2X_VECTOR_M_BINARY(type, W##i, min, MM##_min_##suffix(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, max, MM##_max_##suffix(left, right))

/* The comparisons of floats: an instruction each with registers of 128 bits, and one with a number for the kind of comparison with 256. */
#define CS2X_VECTOR_M_COMPARE_128(kind, how, left, right) _mm_cmp##how##_##kind(left, right)
#define CS2X_VECTOR_M_COMPARE_256(kind, how, left, right) _mm256_cmp_##kind(left, right, CS2X_VECTOR_M_COMPARE_##how)
#define CS2X_VECTOR_M_COMPARE_eq _CMP_EQ_OQ
#define CS2X_VECTOR_M_COMPARE_lt _CMP_LT_OQ
#define CS2X_VECTOR_M_COMPARE_le _CMP_LE_OQ
#define CS2X_VECTOR_M_COMPARE_gt _CMP_GT_OQ
#define CS2X_VECTOR_M_COMPARE_ge _CMP_GE_OQ

/*
 * Floats have an instruction for everything. "kind" is ps or pd, as the intrinsics name it.
 * The sign of a float is its highest bit, which is the one bit of -0.0.
 */
#define CS2X_VECTOR_M_FLOAT(type, element, kind, MM, W, K) \
    CS2X_VECTOR_M_CREATE(type, element, K, MM##_set1_##kind(value)) \
    CS2X_VECTOR_M_BINARY(type, K, add, MM##_add_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, subtract, MM##_sub_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, multiply, MM##_mul_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, divide, MM##_div_##kind(left, right)) \
    CS2X_VECTOR_M_UNARY(type, K, negate, MM##_xor_##kind(value, MM##_set1_##kind((element)-0.0))) \
    CS2X_VECTOR_M_BINARY(type, K, bitwise_and, MM##_and_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, bitwise_or, MM##_or_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, xor, MM##_xor_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, and_not, MM##_andnot_##kind(right, left)) \
    CS2X_VECTOR_M_UNARY(type, K, ones_complement, MM##_xor_##kind(value, MM##_castsi##W##_##kind(MM##_set1_epi32(-1)))) \
    CS2X_VECTOR_M_SELECT(type, K, MM##_or_##kind(MM##_and_##kind(condition, left), MM##_andnot_##kind(condition, right))) \
    CS2X_VECTOR_M_BINARY(type, K, equals, CS2X_VECTOR_M_COMPARE_##W(kind, eq, left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, less_than, CS2X_VECTOR_M_COMPARE_##W(kind, lt, left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, less_than_or_equal, CS2X_VECTOR_M_COMPARE_##W(kind, le, left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, greater_than, CS2X_VECTOR_M_COMPARE_##W(kind, gt, left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, greater_than_or_equal, CS2X_VECTOR_M_COMPARE_##W(kind, ge, left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, min, MM##_min_##kind(left, right)) \
    CS2X_VECTOR_M_BINARY(type, K, max, MM##_max_##kind(left, right)) \
    CS2X_VECTOR_M_UNARY(type, K, abs, MM##_andnot_##kind(MM##_set1_##kind((element)-0.0), value)) \
    CS2X_VECTOR_M_UNARY(type, K, square_root, MM##_sqrt_##kind(value))

/*
 * SSE2. It multiplies integers of 16 bits, compares signed integers of 8, 16 and 32 bits, and
 * has the smaller and the larger of two bytes and of two shorts. The rest is done element by
 * element or chosen by a comparison.
 */
#define CS2X_VECTOR_M_SSE2(P, MM, W, MODE, c8, c16, c32, c64) \
    CS2X_VECTOR_M_INTEGER(P##sbyte, cs2x_int8, c8, 8, int32, MM, W, MODE, MM##_set1_epi8((char)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##sbyte, cs2x_int8, c8, cs2x_uint32) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##sbyte, 8, MM, W) \
    CS2X_VECTOR_M_SIGNED_CHOICE(P##sbyte, 8, MM, W) \
    CS2X_VECTOR_M_SIGNED_ABS(P##sbyte, 8, MM, W) \
    \
    CS2X_VECTOR_M_INTEGER(P##byte, cs2x_uint8, c8, 8, uint32, MM, W, MODE, MM##_set1_epi8((char)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##byte, cs2x_uint8, c8, cs2x_uint32) \
    CS2X_VECTOR_M_UNSIGNED_ORDER(P##byte, 8, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##byte, W, MM, epu8) \
    CS2X_VECTOR_M_UNARY(P##byte, W##i, abs, value) \
    \
    CS2X_VECTOR_M_INTEGER(P##int16, cs2x_int16, c16, 16, int32, MM, W, MODE, MM##_set1_epi16((short)value)) \
    CS2X_VECTOR_M_BINARY(P##int16, W##i, multiply, MM##_mullo_epi16(left, right)) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##int16, 16, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##int16, W, MM, epi16) \
    CS2X_VECTOR_M_SIGNED_ABS(P##int16, 16, MM, W) \
    \
    CS2X_VECTOR_M_INTEGER(P##uint16, cs2x_uint16, c16, 16, uint32, MM, W, MODE, MM##_set1_epi16((short)value)) \
    CS2X_VECTOR_M_BINARY(P##uint16, W##i, multiply, MM##_mullo_epi16(left, right)) \
    CS2X_VECTOR_EACH_ORDER(MODE, P##uint16, cs2x_uint16, c16) \
    CS2X_VECTOR_EACH_MIN_MAX(MODE, P##uint16, cs2x_uint16, c16) \
    CS2X_VECTOR_M_UNARY(P##uint16, W##i, abs, value) \
    \
    CS2X_VECTOR_M_INTEGER(P##int32, cs2x_int32, c32, 32, int32, MM, W, MODE, MM##_set1_epi32((int)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##int32, cs2x_int32, c32, cs2x_uint32) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##int32, 32, MM, W) \
    CS2X_VECTOR_M_SIGNED_CHOICE(P##int32, 32, MM, W) \
    CS2X_VECTOR_M_SIGNED_ABS(P##int32, 32, MM, W) \
    \
    CS2X_VECTOR_M_INTEGER(P##uint32, cs2x_uint32, c32, 32, uint32, MM, W, MODE, MM##_set1_epi32((int)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##uint32, cs2x_uint32, c32, cs2x_uint32) \
    CS2X_VECTOR_EACH_ORDER(MODE, P##uint32, cs2x_uint32, c32) \
    CS2X_VECTOR_EACH_MIN_MAX(MODE, P##uint32, cs2x_uint32, c32) \
    CS2X_VECTOR_M_UNARY(P##uint32, W##i, abs, value) \
    \
    CS2X_VECTOR_M_INTEGER_64(P##int64, cs2x_int64, c64, int64, MM, W, MODE) \
    CS2X_VECTOR_EACH_ORDER(MODE, P##int64, cs2x_int64, c64) \
    CS2X_VECTOR_EACH_MIN_MAX(MODE, P##int64, cs2x_int64, c64) \
    CS2X_VECTOR_EACH_SIGNED_ABS(MODE, P##int64, cs2x_int64, c64, cs2x_uint64) \
    \
    CS2X_VECTOR_M_INTEGER_64(P##uint64, cs2x_uint64, c64, uint64, MM, W, MODE) \
    CS2X_VECTOR_EACH_ORDER(MODE, P##uint64, cs2x_uint64, c64) \
    CS2X_VECTOR_EACH_MIN_MAX(MODE, P##uint64, cs2x_uint64, c64) \
    CS2X_VECTOR_M_UNARY(P##uint64, W##i, abs, value) \
    \
    CS2X_VECTOR_M_FLOAT(P##single, cs2x_single, ps, MM, W, W) \
    CS2X_VECTOR_M_FLOAT(P##double, cs2x_double, pd, MM, W, W##d)

/* SSE2 does not compare integers of 64 bits, so "equals" is not the instruction CS2X_VECTOR_M_INTEGER takes. */
#define CS2X_VECTOR_M_INTEGER_64(type, element, count, kind, MM, W, MODE) \
    CS2X_VECTOR_M_CREATE(type, element, W##i, MM##_set1_epi64x((cs2x_int64)value)) \
    CS2X_VECTOR_M_BINARY(type, W##i, add, MM##_add_epi64(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, subtract, MM##_sub_epi64(left, right)) \
    CS2X_VECTOR_M_UNARY(type, W##i, negate, MM##_sub_epi64(MM##_setzero_si##W(), value)) \
    CS2X_VECTOR_M_BINARY(type, W##i, bitwise_and, MM##_and_si##W(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, bitwise_or, MM##_or_si##W(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, xor, MM##_xor_si##W(left, right)) \
    CS2X_VECTOR_M_BINARY(type, W##i, and_not, MM##_andnot_si##W(right, left)) \
    CS2X_VECTOR_M_UNARY(type, W##i, ones_complement, MM##_xor_si##W(value, MM##_set1_epi32(-1))) \
    CS2X_VECTOR_M_SELECT(type, W##i, MM##_or_si##W(MM##_and_si##W(condition, left), MM##_andnot_si##W(condition, right))) \
    CS2X_VECTOR_EACH_EQUALS(MODE, type, element, count) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, type, element, count, cs2x_uint64) \
    CS2X_VECTOR_EACH_DIVIDE(MODE, type, element, count, kind) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(MODE, type, element, count)

/*
 * SSE4.2 with registers of 128 bits, and AVX2 with registers of 256, which has the same
 * instructions for them. Beyond SSE2: integers of 32 bits are multiplied, every integer but
 * those of 64 bits has the smaller and the larger of two and an absolute value, and signed
 * integers of 64 bits are compared.
 */
#define CS2X_VECTOR_M_SSE42(P, MM, W, MODE, c8, c16, c32, c64) \
    CS2X_VECTOR_M_INTEGER(P##sbyte, cs2x_int8, c8, 8, int32, MM, W, MODE, MM##_set1_epi8((char)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##sbyte, cs2x_int8, c8, cs2x_uint32) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##sbyte, 8, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##sbyte, W, MM, epi8) \
    CS2X_VECTOR_M_UNARY(P##sbyte, W##i, abs, MM##_abs_epi8(value)) \
    \
    CS2X_VECTOR_M_INTEGER(P##byte, cs2x_uint8, c8, 8, uint32, MM, W, MODE, MM##_set1_epi8((char)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##byte, cs2x_uint8, c8, cs2x_uint32) \
    CS2X_VECTOR_M_UNSIGNED_ORDER(P##byte, 8, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##byte, W, MM, epu8) \
    CS2X_VECTOR_M_UNARY(P##byte, W##i, abs, value) \
    \
    CS2X_VECTOR_M_INTEGER(P##int16, cs2x_int16, c16, 16, int32, MM, W, MODE, MM##_set1_epi16((short)value)) \
    CS2X_VECTOR_M_BINARY(P##int16, W##i, multiply, MM##_mullo_epi16(left, right)) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##int16, 16, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##int16, W, MM, epi16) \
    CS2X_VECTOR_M_UNARY(P##int16, W##i, abs, MM##_abs_epi16(value)) \
    \
    CS2X_VECTOR_M_INTEGER(P##uint16, cs2x_uint16, c16, 16, uint32, MM, W, MODE, MM##_set1_epi16((short)value)) \
    CS2X_VECTOR_M_BINARY(P##uint16, W##i, multiply, MM##_mullo_epi16(left, right)) \
    CS2X_VECTOR_M_UNSIGNED_ORDER(P##uint16, 16, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##uint16, W, MM, epu16) \
    CS2X_VECTOR_M_UNARY(P##uint16, W##i, abs, value) \
    \
    CS2X_VECTOR_M_INTEGER(P##int32, cs2x_int32, c32, 32, int32, MM, W, MODE, MM##_set1_epi32((int)value)) \
    CS2X_VECTOR_M_BINARY(P##int32, W##i, multiply, MM##_mullo_epi32(left, right)) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##int32, 32, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##int32, W, MM, epi32) \
    CS2X_VECTOR_M_UNARY(P##int32, W##i, abs, MM##_abs_epi32(value)) \
    \
    CS2X_VECTOR_M_INTEGER(P##uint32, cs2x_uint32, c32, 32, uint32, MM, W, MODE, MM##_set1_epi32((int)value)) \
    CS2X_VECTOR_M_BINARY(P##uint32, W##i, multiply, MM##_mullo_epi32(left, right)) \
    CS2X_VECTOR_M_UNSIGNED_ORDER(P##uint32, 32, MM, W) \
    CS2X_VECTOR_M_MIN_MAX(P##uint32, W, MM, epu32) \
    CS2X_VECTOR_M_UNARY(P##uint32, W##i, abs, value) \
    \
    CS2X_VECTOR_M_INTEGER(P##int64, cs2x_int64, c64, 64, int64, MM, W, MODE, MM##_set1_epi64x((cs2x_int64)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##int64, cs2x_int64, c64, cs2x_uint64) \
    CS2X_VECTOR_M_SIGNED_ORDER(P##int64, 64, MM, W) \
    CS2X_VECTOR_M_SIGNED_CHOICE(P##int64, 64, MM, W) \
    CS2X_VECTOR_M_SIGNED_ABS(P##int64, 64, MM, W) \
    \
    CS2X_VECTOR_M_INTEGER(P##uint64, cs2x_uint64, c64, 64, uint64, MM, W, MODE, MM##_set1_epi64x((cs2x_int64)value)) \
    CS2X_VECTOR_EACH_MULTIPLY(MODE, P##uint64, cs2x_uint64, c64, cs2x_uint64) \
    CS2X_VECTOR_EACH_ORDER(MODE, P##uint64, cs2x_uint64, c64) \
    CS2X_VECTOR_EACH_MIN_MAX(MODE, P##uint64, cs2x_uint64, c64) \
    CS2X_VECTOR_M_UNARY(P##uint64, W##i, abs, value) \
    \
    CS2X_VECTOR_M_FLOAT(P##single, cs2x_single, ps, MM, W, W) \
    CS2X_VECTOR_M_FLOAT(P##double, cs2x_double, pd, MM, W, W##d)

/* One register of 128 bits, with the instructions of the set (1 to 4): SSE2 for set 1, and those of SSE4.2 for every set above it. */
#define CS2X_VECTOR_M128_SET_1(P) CS2X_VECTOR_M_SSE2(P, _mm, 128, COPIED, 16, 8, 4, 2)
#define CS2X_VECTOR_M128_SET_2(P) CS2X_VECTOR_M_SSE42(P, _mm, 128, COPIED, 16, 8, 4, 2)
#define CS2X_VECTOR_M128_SET_3(P) CS2X_VECTOR_M_SSE42(P, _mm, 128, COPIED, 16, 8, 4, 2)
#define CS2X_VECTOR_M128_SET_4(P) CS2X_VECTOR_M_SSE42(P, _mm, 128, COPIED, 16, 8, 4, 2)
#define CS2X_VECTOR_M128_SET(P, set) CS2X_VECTOR_M128_SET_##set(P)

#define CS2X_VECTOR_REGISTER_128(P, set) \
    CS2X_VECTOR_M128_TYPES(P) \
    CS2X_VECTOR_M128_SET(P, set) \
    CS2X_VECTOR_MOVE(P)

/* One register of 256 bits, with AVX2. */
#define CS2X_VECTOR_REGISTER_256(P) \
    CS2X_VECTOR_PLAIN_TYPES(P, 32, 16, 8, 4) \
    CS2X_VECTOR_M_SSE42(P, _mm256, 256, IN_PLACE, 32, 16, 8, 4) \
    CS2X_VECTOR_MOVE(P)

#endif

#endif /* CS2X_VECTOR_FUNCTION */

#define CS2X_VECTOR_HALVES(P, H, KIND) \
    CS2X_VECTOR_HALVES_OF(P##sbyte, H##sbyte, KIND) \
    CS2X_VECTOR_HALVES_OF(P##byte, H##byte, KIND) \
    CS2X_VECTOR_HALVES_OF(P##int16, H##int16, KIND) \
    CS2X_VECTOR_HALVES_OF(P##uint16, H##uint16, KIND) \
    CS2X_VECTOR_HALVES_OF(P##int32, H##int32, KIND) \
    CS2X_VECTOR_HALVES_OF(P##uint32, H##uint32, KIND) \
    CS2X_VECTOR_HALVES_OF(P##int64, H##int64, KIND) \
    CS2X_VECTOR_HALVES_OF(P##uint64, H##uint64, KIND) \
    CS2X_VECTOR_HALVES_OF(P##single, H##single, KIND) \
    CS2X_VECTOR_HALVES_OF(P##double, H##double, KIND)

/* The same where both are plain C; c8, c16, c32 and c64 are the numbers of elements of the half. */
#define CS2X_VECTOR_HALVES_PLAIN(P, H, c8, c16, c32, c64) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##sbyte, H##sbyte, c8) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##byte, H##byte, c8) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##int16, H##int16, c16) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##uint16, H##uint16, c16) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##int32, H##int32, c32) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##uint32, H##uint32, c32) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##int64, H##int64, c64) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##uint64, H##uint64, c64) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##single, H##single, c32) \
    CS2X_VECTOR_HALVES_PLAIN_OF(P##double, H##double, c64)

/* ---- The five vector types ----------------------------------------------------------------- */

/*
 * Each type is written here in the way its set and the side decide: one register, two halves
 * (whose names start with the name of the type and "half_", and with "quarter_" for the halves
 * of a half), or plain C.
 *
 * Each is a part of its own for the C emitter (the lines with a "feature" mark at their end,
 * see CEmitter.WithoutFeatureParts): a program gets the parts of the vector types it uses,
 * and nothing of the others. A part with two names is for programs that use both types.
 */

#if 1 /* cs2x-feature: vectors-64 */
/* Vector64<T> */
#if CS2X_VECTOR64_REGISTER == 64
CS2X_VECTOR_REGISTER_64(cs2x_vector64_)
CS2X_VECTOR_COMMON(cs2x_vector64_, 8, 4, 2, 1)
#else
CS2X_VECTOR_PLAIN(cs2x_vector64_, 8, 4, 2, 1)
#endif
#endif /* cs2x-feature */

#if 1 /* cs2x-feature: vectors-128 */
/* Vector128<T> */
#if CS2X_VECTOR128_REGISTER == 128
CS2X_VECTOR_REGISTER_128(cs2x_vector128_, CS2X_SIMD_VECTOR128)
CS2X_VECTOR_COMMON(cs2x_vector128_, 16, 8, 4, 2)
#else
CS2X_VECTOR_PLAIN(cs2x_vector128_, 16, 8, 4, 2)
#endif
#endif /* cs2x-feature */

#if 1 /* cs2x-feature: vectors-256 */
/* Vector256<T> */
#if CS2X_VECTOR256_REGISTER == 256
CS2X_VECTOR_REGISTER_256(cs2x_vector256_)
CS2X_VECTOR_COMMON(cs2x_vector256_, 32, 16, 8, 4)
#elif CS2X_VECTOR256_REGISTER == 128
CS2X_VECTOR_REGISTER_128(cs2x_vector256_half_, CS2X_SIMD_VECTOR256)
CS2X_VECTOR_PAIR(cs2x_vector256_, cs2x_vector256_half_)
CS2X_VECTOR_COMMON(cs2x_vector256_, 32, 16, 8, 4)
#else
CS2X_VECTOR_PLAIN(cs2x_vector256_, 32, 16, 8, 4)
#endif
#endif /* cs2x-feature */

#if 1 /* cs2x-feature: vectors-512 */
/* Vector512<T> */
#if CS2X_VECTOR512_REGISTER == 512
CS2X_VECTOR_REGISTER_512(cs2x_vector512_)
CS2X_VECTOR_COMMON(cs2x_vector512_, 64, 32, 16, 8)
#elif CS2X_VECTOR512_REGISTER == 256
CS2X_VECTOR_REGISTER_256(cs2x_vector512_half_)
CS2X_VECTOR_PAIR(cs2x_vector512_, cs2x_vector512_half_)
CS2X_VECTOR_COMMON(cs2x_vector512_, 64, 32, 16, 8)
#elif CS2X_VECTOR512_REGISTER == 128
CS2X_VECTOR_REGISTER_128(cs2x_vector512_quarter_, CS2X_SIMD_VECTOR512)
CS2X_VECTOR_PAIR(cs2x_vector512_half_, cs2x_vector512_quarter_)
CS2X_VECTOR_PAIR(cs2x_vector512_, cs2x_vector512_half_)
CS2X_VECTOR_COMMON(cs2x_vector512_, 64, 32, 16, 8)
#else
CS2X_VECTOR_PLAIN(cs2x_vector512_, 64, 32, 16, 8)
#endif
#endif /* cs2x-feature */

#if 1 /* cs2x-feature: vectors-t */
/* Vector<T> */
#if CS2X_VECTOR_BITS == 512
#if CS2X_VECTOR_T_REGISTER == 512
CS2X_VECTOR_REGISTER_512(cs2x_vector_)
CS2X_VECTOR_COMMON(cs2x_vector_, 64, 32, 16, 8)
#elif CS2X_VECTOR_T_REGISTER == 256
CS2X_VECTOR_REGISTER_256(cs2x_vector_half_)
CS2X_VECTOR_PAIR(cs2x_vector_, cs2x_vector_half_)
CS2X_VECTOR_COMMON(cs2x_vector_, 64, 32, 16, 8)
#else
CS2X_VECTOR_PLAIN(cs2x_vector_, 64, 32, 16, 8)
#endif
#elif CS2X_VECTOR_BITS == 256
#if CS2X_VECTOR_T_REGISTER == 256
CS2X_VECTOR_REGISTER_256(cs2x_vector_)
CS2X_VECTOR_COMMON(cs2x_vector_, 32, 16, 8, 4)
#else
CS2X_VECTOR_PLAIN(cs2x_vector_, 32, 16, 8, 4)
#endif
#else
#if CS2X_VECTOR_T_REGISTER == 128
CS2X_VECTOR_REGISTER_128(cs2x_vector_, CS2X_SIMD_VECTOR)
CS2X_VECTOR_COMMON(cs2x_vector_, 16, 8, 4, 2)
#else
CS2X_VECTOR_PLAIN(cs2x_vector_, 16, 8, 4, 2)
#endif
#endif
#endif /* cs2x-feature */

/* GetLower, GetUpper and Create(lower, upper) of a type, for a program that also uses the type of half the width. */
#if 1 /* cs2x-feature: vectors-128, vectors-64 */
#if CS2X_VECTOR128_REGISTER == 128
CS2X_VECTOR_HALVES(cs2x_vector128_, cs2x_vector64_, REGISTER_128)
#elif CS2X_VECTOR64_REGISTER == 0
CS2X_VECTOR_HALVES_PLAIN(cs2x_vector128_, cs2x_vector64_, 8, 4, 2, 1)
#else
CS2X_VECTOR_HALVES(cs2x_vector128_, cs2x_vector64_, WHOLE)
#endif
#endif /* cs2x-feature */
#if 1 /* cs2x-feature: vectors-256, vectors-128 */
#if CS2X_VECTOR256_REGISTER == 256
CS2X_VECTOR_HALVES(cs2x_vector256_, cs2x_vector128_, REGISTER_256)
#elif CS2X_VECTOR256_REGISTER == 128
CS2X_VECTOR_HALVES(cs2x_vector256_, cs2x_vector128_, PAIR)
#elif CS2X_VECTOR128_REGISTER == 0
CS2X_VECTOR_HALVES_PLAIN(cs2x_vector256_, cs2x_vector128_, 16, 8, 4, 2)
#else
CS2X_VECTOR_HALVES(cs2x_vector256_, cs2x_vector128_, WHOLE)
#endif
#endif /* cs2x-feature */
#if 1 /* cs2x-feature: vectors-512, vectors-256 */
#if CS2X_VECTOR512_REGISTER == 512
CS2X_VECTOR_HALVES(cs2x_vector512_, cs2x_vector256_, REGISTER_512)
#elif CS2X_VECTOR512_REGISTER != 0
CS2X_VECTOR_HALVES(cs2x_vector512_, cs2x_vector256_, PAIR)
#elif CS2X_VECTOR256_REGISTER == 0
CS2X_VECTOR_HALVES_PLAIN(cs2x_vector512_, cs2x_vector256_, 32, 16, 8, 4)
#else
CS2X_VECTOR_HALVES(cs2x_vector512_, cs2x_vector256_, WHOLE)
#endif
#endif /* cs2x-feature */

/* ---- Vector4, Quaternion and Matrix4x4 ----------------------------------------------------- */

#if 1 /* cs2x-feature: vectors-128 */
/* Vector4 and Quaternion are four floats: the vector of 128 bits of floats under another name. */
typedef cs2x_vector128_single cs2x_vector4;
typedef cs2x_vector128_single cs2x_quaternion;

/* Matrix4x4: sixteen floats row after row, so m23 is row 2, column 3. The same in every build. */
typedef struct cs2x_matrix4x4 {
    cs2x_single m11, m12, m13, m14;
    cs2x_single m21, m22, m23, m24;
    cs2x_single m31, m32, m33, m34;
    cs2x_single m41, m42, m43, m44;
} cs2x_matrix4x4;

#if !defined(CS2X_VECTOR_FUNCTION)

cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w);
cs2x_single cs2x_vector4_get_x(const cs2x_vector4* self);
cs2x_single cs2x_vector4_get_y(const cs2x_vector4* self);
cs2x_single cs2x_vector4_get_z(const cs2x_vector4* self);
cs2x_single cs2x_vector4_get_w(const cs2x_vector4* self);
void cs2x_vector4_set_x(cs2x_vector4* self, cs2x_single value);
void cs2x_vector4_set_y(cs2x_vector4* self, cs2x_single value);
void cs2x_vector4_set_z(cs2x_vector4* self, cs2x_single value);
void cs2x_vector4_set_w(cs2x_vector4* self, cs2x_single value);
cs2x_vector4 cs2x_vector4_transform(cs2x_vector4 vector, cs2x_matrix4x4 matrix);
void cs2x_matrix4x4_multiply_into(cs2x_matrix4x4* result, const cs2x_matrix4x4* left, const cs2x_matrix4x4* right);
cs2x_matrix4x4 cs2x_matrix4x4_multiply(cs2x_matrix4x4 left, cs2x_matrix4x4 right);

#else

#if CS2X_VECTOR128_REGISTER == 128 && defined(CS2X_SIMD_GNU)

CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w)
{
    cs2x_vector4 result = { x, y, z, w };
    return result;
}

#define CS2X_VECTOR4_GET(self, index) cs2x_vector128_single_get_element(self, index)
#define CS2X_VECTOR4_SET(self, index, value) ((*(self))[index] = (value))

#elif CS2X_VECTOR128_REGISTER == 128

CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w)
{
    return _mm_setr_ps(x, y, z, w);
}

#define CS2X_VECTOR4_GET(self, index) cs2x_vector128_single_get_element(self, index)
#define CS2X_VECTOR4_SET(self, index, value) (*(self) = cs2x_vector128_single_with_element(*(self), index, value))

#else

CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w)
{
    cs2x_vector4 result;
    result.e[0] = x;
    result.e[1] = y;
    result.e[2] = z;
    result.e[3] = w;
    return result;
}

#define CS2X_VECTOR4_GET(self, index) ((self)->e[index])
#define CS2X_VECTOR4_SET(self, index, value) ((self)->e[index] = (value))

#endif

/* X, Y, Z and W of a Vector4 or a Quaternion are its four elements. */
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_x(const cs2x_vector4* self) { return CS2X_VECTOR4_GET(self, 0); }
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_y(const cs2x_vector4* self) { return CS2X_VECTOR4_GET(self, 1); }
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_z(const cs2x_vector4* self) { return CS2X_VECTOR4_GET(self, 2); }
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_w(const cs2x_vector4* self) { return CS2X_VECTOR4_GET(self, 3); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_x(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 0, value); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_y(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 1, value); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_z(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 2, value); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_w(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 3, value); }

#if CS2X_VECTOR128_REGISTER == 128

/*
 * x * row 1 + y * row 2 + z * row 3 + w * row 4 of a matrix, added in that order: what
 * System.Numerics computes for a vector (x, y, z, w) times a matrix, and for one row of a
 * product of two matrices. With SIMD it is four multiplications and three additions of whole rows.
 */
CS2X_VECTOR_FUNCTION cs2x_vector128_single cs2x_matrix4x4_combine(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w, const cs2x_matrix4x4* matrix)
{
    cs2x_vector128_single rows[4];
    cs2x_vector128_single result;
    memcpy(rows, matrix, sizeof(rows));
    result = cs2x_vector128_single_multiply(cs2x_vector128_single_create(x), rows[0]);
    result = cs2x_vector128_single_add(result, cs2x_vector128_single_multiply(cs2x_vector128_single_create(y), rows[1]));
    result = cs2x_vector128_single_add(result, cs2x_vector128_single_multiply(cs2x_vector128_single_create(z), rows[2]));
    result = cs2x_vector128_single_add(result, cs2x_vector128_single_multiply(cs2x_vector128_single_create(w), rows[3]));
    return result;
}

/* Vector4.Transform(vector, matrix) */
CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_transform(cs2x_vector4 vector, cs2x_matrix4x4 matrix)
{
    cs2x_single v[4];
    memcpy(v, &vector, sizeof(vector));
    return cs2x_matrix4x4_combine(v[0], v[1], v[2], v[3], &matrix);
}

/* left * right */
CS2X_VECTOR_FUNCTION cs2x_matrix4x4 cs2x_matrix4x4_multiply(cs2x_matrix4x4 left, cs2x_matrix4x4 right)
{
    cs2x_vector128_single rows[4];
    cs2x_matrix4x4 result;
    rows[0] = cs2x_matrix4x4_combine(left.m11, left.m12, left.m13, left.m14, &right);
    rows[1] = cs2x_matrix4x4_combine(left.m21, left.m22, left.m23, left.m24, &right);
    rows[2] = cs2x_matrix4x4_combine(left.m31, left.m32, left.m33, left.m34, &right);
    rows[3] = cs2x_matrix4x4_combine(left.m41, left.m42, left.m43, left.m44, &right);
    memcpy(&result, rows, sizeof(result));
    return result;
}

#else

/*
 * Plain C: the same sums, each float written out. x * row 1 + y * row 2 + z * row 3 + w * row 4
 * is sixteen products and twelve additions, added in that order for each column, so the floats
 * are those of the SIMD code.
 *
 * The statements go a row of the matrix at a time: its four products, then the four
 * additions of them. A compiler that keeps the order of the statements (Clang at -O2) then
 * has no addition right behind the multiplication it waits for, which a processor that runs
 * its instructions in order pays for: on such a RISC-V processor the timing program of
 * DOCS.md took 6.2 s with one statement for each column, and 3.5 s in this order.
 */
#define CS2X_MATRIX4X4_PRODUCTS cs2x_single x1, x2, x3, x4, p1, p2, p3, p4
/* The four sums of scale1 * row 1 + scale2 * row 2 + scale3 * row 3 + scale4 * row 4 of "matrix". */
#define CS2X_MATRIX4X4_COMBINE(sum1, sum2, sum3, sum4, scale1, scale2, scale3, scale4, matrix) \
    x1 = (scale1) * (matrix).m11; \
    x2 = (scale1) * (matrix).m12; \
    x3 = (scale1) * (matrix).m13; \
    x4 = (scale1) * (matrix).m14; \
    p1 = (scale2) * (matrix).m21; \
    p2 = (scale2) * (matrix).m22; \
    p3 = (scale2) * (matrix).m23; \
    p4 = (scale2) * (matrix).m24; \
    x1 = x1 + p1; \
    x2 = x2 + p2; \
    x3 = x3 + p3; \
    x4 = x4 + p4; \
    p1 = (scale3) * (matrix).m31; \
    p2 = (scale3) * (matrix).m32; \
    p3 = (scale3) * (matrix).m33; \
    p4 = (scale3) * (matrix).m34; \
    x1 = x1 + p1; \
    x2 = x2 + p2; \
    x3 = x3 + p3; \
    x4 = x4 + p4; \
    p1 = (scale4) * (matrix).m41; \
    p2 = (scale4) * (matrix).m42; \
    p3 = (scale4) * (matrix).m43; \
    p4 = (scale4) * (matrix).m44; \
    x1 = x1 + p1; \
    x2 = x2 + p2; \
    x3 = x3 + p3; \
    x4 = x4 + p4; \
    (sum1) = x1; \
    (sum2) = x2; \
    (sum3) = x3; \
    (sum4) = x4;

/* Vector4.Transform(vector, matrix) */
CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_transform(cs2x_vector4 vector, cs2x_matrix4x4 matrix)
{
    cs2x_vector4 result;
    CS2X_MATRIX4X4_PRODUCTS;
    CS2X_MATRIX4X4_COMBINE(result.e[0], result.e[1], result.e[2], result.e[3], vector.e[0], vector.e[1], vector.e[2], vector.e[3], matrix)
    return result;
}

/*
 * left * right: a row of the product is the row of "left" times "right". The statements are
 * in a function that gets the three matrices by address, and the function generated code
 * calls only hands them on. A compiler that leaves this many statements a call (GCC at -O2
 * does, for most calls) then passes three addresses, where two matrices by value are 128
 * bytes to copy for each product. "result" is another matrix than "left" and "right".
 */
CS2X_VECTOR_FUNCTION void cs2x_matrix4x4_multiply_into(cs2x_matrix4x4* result, const cs2x_matrix4x4* left, const cs2x_matrix4x4* right)
{
    CS2X_MATRIX4X4_PRODUCTS;
    CS2X_MATRIX4X4_COMBINE(result->m11, result->m12, result->m13, result->m14, left->m11, left->m12, left->m13, left->m14, *right)
    CS2X_MATRIX4X4_COMBINE(result->m21, result->m22, result->m23, result->m24, left->m21, left->m22, left->m23, left->m24, *right)
    CS2X_MATRIX4X4_COMBINE(result->m31, result->m32, result->m33, result->m34, left->m31, left->m32, left->m33, left->m34, *right)
    CS2X_MATRIX4X4_COMBINE(result->m41, result->m42, result->m43, result->m44, left->m41, left->m42, left->m43, left->m44, *right)
}

/* left * right */
CS2X_VECTOR_FUNCTION cs2x_matrix4x4 cs2x_matrix4x4_multiply(cs2x_matrix4x4 left, cs2x_matrix4x4 right)
{
    cs2x_matrix4x4 result;
    cs2x_matrix4x4_multiply_into(&result, &left, &right);
    return result;
}

#endif

#endif /* CS2X_VECTOR_FUNCTION */
#endif /* cs2x-feature */

#if 1 /* cs2x-feature: vectors-t, vectors-128 */
#if !defined(CS2X_VECTOR_FUNCTION)
cs2x_vector_single cs2x_vector4_as_vector(cs2x_vector4 value);
cs2x_vector4 cs2x_vector_as_vector4(cs2x_vector_single value);
#else

/*
 * Vector.AsVector(Vector4): the four floats, and zeros after them where a Vector<float> has
 * more. Vector.AsVector4(Vector<float>): its first four floats. A Vector<float> that is one
 * register wider than four floats takes them in and gives them out as the low part of the
 * register, for the reason the halves of a register do (CS2X_VECTOR_HALVES_OF).
 *
 * The side of the intrinsics widens with the intrinsic that is made for it. Written as four
 * floats put into a register of zeros, Visual C++ (/O2 /arch:AVX2) left the upper half of a
 * product of the result to what lay behind the four floats in memory (Tests/Simd/Geometry).
 * GCC has that intrinsic from version 10 on, so the side of GCC and Clang keeps the other
 * form, which they compile as it is written. Only x64 is given instructions for this; on
 * the other processors the bytes are copied.
 */
#if defined(CS2X_SIMD_X64) && CS2X_VECTOR_BITS == 256 && CS2X_VECTOR_T_REGISTER == 256
#define CS2X_VECTOR_T_BITS __m256i
#if defined(CS2X_SIMD_INTRINSICS)
#define CS2X_VECTOR_T_WIDEN(low) _mm256_zextsi128_si256(low)
#else
#define CS2X_VECTOR_T_WIDEN(low) _mm256_insertf128_si256(_mm256_setzero_si256(), low, 0)
#endif
#define CS2X_VECTOR_T_NARROW(bits) _mm256_castsi256_si128(bits)
#elif defined(CS2X_SIMD_X64) && CS2X_VECTOR_BITS == 512 && CS2X_VECTOR_T_REGISTER == 512
#define CS2X_VECTOR_T_BITS __m512i
#define CS2X_VECTOR_T_WIDEN(low) _mm512_inserti32x4(_mm512_setzero_si512(), low, 0)
#define CS2X_VECTOR_T_NARROW(bits) _mm512_castsi512_si128(bits)
#endif

#if defined(CS2X_VECTOR_T_BITS)
CS2X_VECTOR_FUNCTION cs2x_vector_single cs2x_vector4_as_vector(cs2x_vector4 value)
{
    cs2x_vector_single result;
    CS2X_VECTOR_T_BITS bits;
    __m128i low;
    memcpy(&low, &value, sizeof(low));
    bits = CS2X_VECTOR_T_WIDEN(low);
    memcpy(&result, &bits, sizeof(result));
    return result;
}
CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector_as_vector4(cs2x_vector_single value)
{
    cs2x_vector4 result;
    CS2X_VECTOR_T_BITS bits;
    __m128i low;
    memcpy(&bits, &value, sizeof(bits));
    low = CS2X_VECTOR_T_NARROW(bits);
    memcpy(&result, &low, sizeof(result));
    return result;
}
#elif CS2X_VECTOR128_REGISTER == 0 && CS2X_VECTOR_T_REGISTER == 0
/* Both are plain C: the floats, one by one. */
CS2X_VECTOR_FUNCTION cs2x_vector_single cs2x_vector4_as_vector(cs2x_vector4 value)
{
    cs2x_vector_single result;
    result.e[0] = value.e[0];
    result.e[1] = value.e[1];
    result.e[2] = value.e[2];
    result.e[3] = value.e[3];
#if CS2X_VECTOR_BITS >= 256
    result.e[4] = 0;
    result.e[5] = 0;
    result.e[6] = 0;
    result.e[7] = 0;
#endif
#if CS2X_VECTOR_BITS == 512
    result.e[8] = 0;
    result.e[9] = 0;
    result.e[10] = 0;
    result.e[11] = 0;
    result.e[12] = 0;
    result.e[13] = 0;
    result.e[14] = 0;
    result.e[15] = 0;
#endif
    return result;
}
CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector_as_vector4(cs2x_vector_single value)
{
    cs2x_vector4 result;
    result.e[0] = value.e[0];
    result.e[1] = value.e[1];
    result.e[2] = value.e[2];
    result.e[3] = value.e[3];
    return result;
}
#else
CS2X_VECTOR_FUNCTION cs2x_vector_single cs2x_vector4_as_vector(cs2x_vector4 value)
{
    cs2x_vector_single result;
    memset(&result, 0, sizeof(result));
    memcpy(&result, &value, sizeof(value));
    return result;
}
CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector_as_vector4(cs2x_vector_single value)
{
    cs2x_vector4 result;
    memcpy(&result, &value, sizeof(result));
    return result;
}
#endif

#endif
#endif /* cs2x-feature */

#endif /* CS2X_VECTORS_H */
