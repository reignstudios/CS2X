/*
 * cs2x_vectors.h - the vector types of System.Numerics for the CS2X C emitter.
 *
 * Only a program that uses one of those types gets this file (the native feature "vectors" of
 * CS2X.CoreLib.C.csproj, which the types name with [CS2X.NativeFeature]). Every other program
 * is the C it was before the types existed.
 *
 * What is here
 *
 *   cs2x_vector_<element>   System.Numerics.Vector<T>, one type for each of the ten element
 *                           types (sbyte, byte, int16, uint16, int32, uint32, int64, uint64,
 *                           single, double). A vector is 128 bits wide on every platform, so
 *                           it has 16, 8, 4 or 2 elements.
 *   cs2x_vector4            System.Numerics.Vector4, and cs2x_quaternion for Quaternion: both
 *                           are cs2x_vector_single, so they share its functions.
 *   cs2x_matrix4x4          System.Numerics.Matrix4x4: sixteen floats in every build. Only
 *                           the functions that multiply with it are here.
 *
 * Generated code is the same for every platform and compiler: it declares, copies and passes
 * values of these types and calls the functions below by name. This file decides what a vector
 * is, in one of three ways ("sides"):
 *
 *   CS2X_SIMD_GNU     GCC and Clang (Microsoft's Clang included) for x64. A vector is a vector
 *                     type of the compiler (__attribute__((vector_size(16)))) and the
 *                     operations are the C operators on it, which the compiler turns into the
 *                     SSE instructions of the baseline it was given.
 *   CS2X_SIMD_SSE2    Visual C++ for x64. A vector is __m128, __m128i or __m128d and the
 *                     operations are the SSE2 intrinsics of <emmintrin.h>. Where SSE2 has no
 *                     instruction (most integer multiplications, divisions and unsigned
 *                     comparisons) the operation is done element by element.
 *   neither           Plain C89: a vector is a struct of an array of its elements and every
 *                     operation is a loop over them. This is what a compiler in C89 mode gets,
 *                     every processor other than x64, every hosted platform, and every build
 *                     with "cs2x --no-simd" (CS2X_NO_SIMD).
 *
 * SSE2 is part of every x64 processor, so neither SIMD side asks for more than the platform
 * guarantees, and the three sides compute the same values: an element is computed with the
 * same C arithmetic or with the instruction a C compiler uses for it. A program prints the
 * same with and without SIMD.
 *
 * In memory a SIMD vector is aligned to 16 bytes. Both garbage collectors align every object
 * to 16 bytes on a 64-bit platform, and the C compiler aligns locals, fields and array
 * elements, so nothing else has to know.
 */
#ifndef CS2X_VECTORS_H
#define CS2X_VECTORS_H

#include "cs2x_runtime.h"
#include <string.h>

/* ---- Which side ---------------------------------------------------------------------------- */

/*
 * SIMD needs a compiler that is not in C89 mode (CS2X_INLINE of cs2x_runtime.h is defined
 * exactly then; the C89 mode stands for the legacy compilers, which get plain C), an x64
 * processor, and no "cs2x --no-simd". Native Client compiles x64 code with a GCC from 2009
 * and is a hosted platform: plain C.
 *
 *   CS2X_SIMD_TEST_INTRINSICS   Not an option of cs2x; the tests of CS2X define it. GCC and
 *                               Clang then take the side of Visual C++, which is how that
 *                               side is compiled and run on a machine without Visual C++.
 */
#if !defined(CS2X_NO_SIMD) && defined(CS2X_INLINE) && !defined(__native_client__) \
    && (defined(__x86_64__) || (defined(_M_X64) && !defined(_M_ARM64EC)))
#if defined(CS2X_SIMD_TEST_INTRINSICS)
#define CS2X_SIMD_SSE2 1
#elif defined(__GNUC__) || defined(__clang__)
#define CS2X_SIMD_GNU 1
#elif defined(_MSC_VER)
#define CS2X_SIMD_SSE2 1
#endif
#endif

#if defined(CS2X_SIMD_GNU) || defined(CS2X_SIMD_SSE2)
#include <emmintrin.h>
#define CS2X_SIMD 1
#endif

/* System.Numerics.Vector.IsHardwareAccelerated */
#if defined(CS2X_SIMD)
#define cs2x_vector_is_hardware_accelerated() ((cs2x_bool)1)
#else
#define cs2x_vector_is_hardware_accelerated() ((cs2x_bool)0)
#endif

/*
 * The functions of this file are small. Like the small functions of cs2x_runtime.h they are
 * static inline functions with C99 or later, and in C89 ordinary functions that exist once: in
 * cs2x_vectors.c, which defines CS2X_VECTORS_SOURCE before it includes this file, or in the one
 * file of single-file output. Every other C89 translation unit only sees their prototypes.
 */
#if defined(CS2X_INLINE)
#define CS2X_VECTOR_FUNCTION CS2X_INLINE
#elif defined(CS2X_VECTORS_SOURCE) || defined(CS2X_SINGLE_FILE)
#define CS2X_VECTOR_FUNCTION
#endif

/* ---- The types ----------------------------------------------------------------------------- */

#if defined(CS2X_SIMD_GNU)

#define CS2X_VECTOR_TYPE(name, element, count) typedef element cs2x_vector_##name __attribute__((vector_size(16)));

#elif defined(CS2X_SIMD_SSE2)

typedef __m128i cs2x_vector_sbyte;
typedef __m128i cs2x_vector_byte;
typedef __m128i cs2x_vector_int16;
typedef __m128i cs2x_vector_uint16;
typedef __m128i cs2x_vector_int32;
typedef __m128i cs2x_vector_uint32;
typedef __m128i cs2x_vector_int64;
typedef __m128i cs2x_vector_uint64;
typedef __m128 cs2x_vector_single;
typedef __m128d cs2x_vector_double;
#define CS2X_VECTOR_TYPE(name, element, count)

#else

#define CS2X_VECTOR_TYPE(name, element, count) typedef struct cs2x_vector_##name { element e[count]; } cs2x_vector_##name;

#endif

/* The layout the C emitter gives an array of the element type: where a vector is loaded from and stored to. */
#define CS2X_VECTOR_ARRAY(name, element, count) \
    CS2X_VECTOR_TYPE(name, element, count) \
    typedef struct cs2x_vector_##name##_array { cs2x_array base; element items[1]; } cs2x_vector_##name##_array;

CS2X_VECTOR_ARRAY(sbyte, cs2x_int8, 16)
CS2X_VECTOR_ARRAY(byte, cs2x_uint8, 16)
CS2X_VECTOR_ARRAY(int16, cs2x_int16, 8)
CS2X_VECTOR_ARRAY(uint16, cs2x_uint16, 8)
CS2X_VECTOR_ARRAY(int32, cs2x_int32, 4)
CS2X_VECTOR_ARRAY(uint32, cs2x_uint32, 4)
CS2X_VECTOR_ARRAY(int64, cs2x_int64, 2)
CS2X_VECTOR_ARRAY(uint64, cs2x_uint64, 2)
CS2X_VECTOR_ARRAY(single, cs2x_single, 4)
CS2X_VECTOR_ARRAY(double, cs2x_double, 2)

/* Vector<T>.Count: a constant of the build, so a loop over the elements of a vector has a fixed length. */
#define cs2x_vector_sbyte_count() 16
#define cs2x_vector_byte_count() 16
#define cs2x_vector_int16_count() 8
#define cs2x_vector_uint16_count() 8
#define cs2x_vector_int32_count() 4
#define cs2x_vector_uint32_count() 4
#define cs2x_vector_int64_count() 2
#define cs2x_vector_uint64_count() 2
#define cs2x_vector_single_count() 4
#define cs2x_vector_double_count() 2

/* Vector4 and Quaternion are four floats: the vector of floats under another name. */
typedef cs2x_vector_single cs2x_vector4;
typedef cs2x_vector_single cs2x_quaternion;

/* Matrix4x4: sixteen floats row after row, so m23 is row 2, column 3. The same on every side. */
typedef struct cs2x_matrix4x4 {
    cs2x_single m11, m12, m13, m14;
    cs2x_single m21, m22, m23, m24;
    cs2x_single m31, m32, m33, m34;
    cs2x_single m41, m42, m43, m44;
} cs2x_matrix4x4;

/* ---- Prototypes ---------------------------------------------------------------------------- */

#if !defined(CS2X_VECTOR_FUNCTION)

/* A C89 translation unit that does not hold the functions (see CS2X_VECTOR_FUNCTION). */
#define CS2X_VECTOR_ALL_ANY_PROTOTYPES(name, operation) \
    cs2x_bool cs2x_vector_##name##_##operation##_all(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_bool cs2x_vector_##name##_##operation##_any(cs2x_vector_##name left, cs2x_vector_##name right);

#define CS2X_VECTOR_PROTOTYPES(name, element) \
    cs2x_vector_##name cs2x_vector_##name##_zero(void); \
    cs2x_vector_##name cs2x_vector_##name##_one(void); \
    cs2x_vector_##name cs2x_vector_##name##_all_bits_set(void); \
    cs2x_vector_##name cs2x_vector_##name##_create(element value); \
    cs2x_vector_##name cs2x_vector_##name##_from_array(cs2x_array* values, cs2x_int32 index); \
    void cs2x_vector_##name##_copy_to(const cs2x_vector_##name* self, cs2x_array* destination, cs2x_int32 index); \
    element cs2x_vector_##name##_get_element(const cs2x_vector_##name* self, cs2x_int32 index); \
    cs2x_vector_##name cs2x_vector_##name##_with_element(cs2x_vector_##name vector, cs2x_int32 index, element value); \
    cs2x_vector_##name cs2x_vector_##name##_add(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_subtract(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_multiply(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_divide(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_negate(cs2x_vector_##name value); \
    cs2x_vector_##name cs2x_vector_##name##_bitwise_and(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_bitwise_or(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_xor(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_and_not(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_ones_complement(cs2x_vector_##name value); \
    cs2x_vector_##name cs2x_vector_##name##_conditional_select(cs2x_vector_##name condition, cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_equals(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_less_than(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_less_than_or_equal(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_greater_than(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_greater_than_or_equal(cs2x_vector_##name left, cs2x_vector_##name right); \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(name, equals) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(name, less_than) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(name, less_than_or_equal) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(name, greater_than) \
    CS2X_VECTOR_ALL_ANY_PROTOTYPES(name, greater_than_or_equal) \
    cs2x_vector_##name cs2x_vector_##name##_min(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_max(cs2x_vector_##name left, cs2x_vector_##name right); \
    cs2x_vector_##name cs2x_vector_##name##_abs(cs2x_vector_##name value); \
    cs2x_vector_##name cs2x_vector_##name##_square_root(cs2x_vector_##name value); \
    element cs2x_vector_##name##_sum(cs2x_vector_##name value); \
    element cs2x_vector_##name##_dot(cs2x_vector_##name left, cs2x_vector_##name right);

CS2X_VECTOR_PROTOTYPES(sbyte, cs2x_int8)
CS2X_VECTOR_PROTOTYPES(byte, cs2x_uint8)
CS2X_VECTOR_PROTOTYPES(int16, cs2x_int16)
CS2X_VECTOR_PROTOTYPES(uint16, cs2x_uint16)
CS2X_VECTOR_PROTOTYPES(int32, cs2x_int32)
CS2X_VECTOR_PROTOTYPES(uint32, cs2x_uint32)
CS2X_VECTOR_PROTOTYPES(int64, cs2x_int64)
CS2X_VECTOR_PROTOTYPES(uint64, cs2x_uint64)
CS2X_VECTOR_PROTOTYPES(single, cs2x_single)
CS2X_VECTOR_PROTOTYPES(double, cs2x_double)

cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w);
cs2x_single cs2x_vector4_get_x(const cs2x_vector4* self);
cs2x_single cs2x_vector4_get_y(const cs2x_vector4* self);
cs2x_single cs2x_vector4_get_z(const cs2x_vector4* self);
cs2x_single cs2x_vector4_get_w(const cs2x_vector4* self);
void cs2x_vector4_set_x(cs2x_vector4* self, cs2x_single value);
void cs2x_vector4_set_y(cs2x_vector4* self, cs2x_single value);
void cs2x_vector4_set_z(cs2x_vector4* self, cs2x_single value);
void cs2x_vector4_set_w(cs2x_vector4* self, cs2x_single value);
cs2x_vector_single cs2x_vector4_as_vector(cs2x_vector4 value);
cs2x_vector4 cs2x_vector4_transform(cs2x_vector4 vector, cs2x_matrix4x4 matrix);
cs2x_matrix4x4 cs2x_matrix4x4_multiply(cs2x_matrix4x4 left, cs2x_matrix4x4 right);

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

/* ---- Operations written once for every side ------------------------------------------------ */

/*
 * The elements of a vector as an array "into", and a vector made from such an array.
 *
 * On the plain side the vector is that array. On a SIMD side the elements are copied out and
 * back with memcpy, which a compiler turns into one move of the register; this is how an
 * operation without an instruction of its own is done element by element.
 */
#if defined(CS2X_SIMD)
#define CS2X_VECTOR_ELEMENTS(element, count, into, vector) element into[count]; memcpy(into, &(vector), sizeof(vector));
#define CS2X_VECTOR_RETURN(from, vector) memcpy(&(vector), from, sizeof(vector)); return vector;
#else
#define CS2X_VECTOR_ELEMENTS(element, count, into, vector) element* into = (vector).e;
#define CS2X_VECTOR_RETURN(from, vector) return vector;
#endif

/* result[i] = EXPRESSION of a[i] and b[i], for every element. */
#define CS2X_VECTOR_EACH_BINARY(name, element, count, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        CS2X_VECTOR_ELEMENTS(element, count, a, left) \
        CS2X_VECTOR_ELEMENTS(element, count, b, right) \
        int i; \
        for (i = 0; i < count; i++) a[i] = (element)(EXPRESSION); \
        CS2X_VECTOR_RETURN(a, left) \
    }

/* result[i] = EXPRESSION of a[i], for every element. */
#define CS2X_VECTOR_EACH_UNARY(name, element, count, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name value) \
    { \
        CS2X_VECTOR_ELEMENTS(element, count, a, value) \
        int i; \
        for (i = 0; i < count; i++) a[i] = (element)(EXPRESSION); \
        CS2X_VECTOR_RETURN(a, value) \
    }

/* result[i] = all bits set where CONDITION of a[i] and b[i] holds, and no bit set where it does not. */
#define CS2X_VECTOR_EACH_COMPARE(name, element, count, operation, CONDITION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        CS2X_VECTOR_ELEMENTS(element, count, a, left) \
        CS2X_VECTOR_ELEMENTS(element, count, b, right) \
        int i; \
        for (i = 0; i < count; i++) memset(&a[i], (CONDITION) ? 0xFF : 0, sizeof(element)); \
        CS2X_VECTOR_RETURN(a, left) \
    }

/* The same on the bytes of the vectors, x[i] and y[i]: the bits of a float cannot be reached through its value. */
#define CS2X_VECTOR_EACH_BYTE(name, element, count, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        CS2X_VECTOR_ELEMENTS(element, count, a, left) \
        CS2X_VECTOR_ELEMENTS(element, count, b, right) \
        unsigned char* x = (unsigned char*)a; \
        const unsigned char* y = (const unsigned char*)b; \
        int i; \
        for (i = 0; i < (int)sizeof(left); i++) x[i] = (unsigned char)(EXPRESSION); \
        CS2X_VECTOR_RETURN(a, left) \
    }

/*
 * Whether a comparison holds for every element, and for at least one. A comparison gives a
 * vector with all bits of an element set where it holds and none where it does not, so these
 * look at the bytes of that vector.
 */
#if defined(CS2X_SIMD)
CS2X_VECTOR_FUNCTION cs2x_bool cs2x_vector_holds_all(const void* comparison)
{
    return _mm_movemask_epi8(_mm_loadu_si128((const __m128i*)comparison)) == 0xFFFF;
}
CS2X_VECTOR_FUNCTION cs2x_bool cs2x_vector_holds_any(const void* comparison)
{
    return _mm_movemask_epi8(_mm_loadu_si128((const __m128i*)comparison)) != 0;
}
#else
CS2X_VECTOR_FUNCTION cs2x_bool cs2x_vector_holds_all(const void* comparison)
{
    const unsigned char* bytes = (const unsigned char*)comparison;
    int i;
    for (i = 0; i < 16; i++)
    {
        if (bytes[i] == 0) return 0;
    }
    return 1;
}
CS2X_VECTOR_FUNCTION cs2x_bool cs2x_vector_holds_any(const void* comparison)
{
    const unsigned char* bytes = (const unsigned char*)comparison;
    int i;
    for (i = 0; i < 16; i++)
    {
        if (bytes[i] != 0) return 1;
    }
    return 0;
}
#endif

#define CS2X_VECTOR_ALL_ANY(name, operation) \
    CS2X_VECTOR_FUNCTION cs2x_bool cs2x_vector_##name##_##operation##_all(cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        cs2x_vector_##name comparison = cs2x_vector_##name##_##operation(left, right); \
        return cs2x_vector_holds_all(&comparison); \
    } \
    CS2X_VECTOR_FUNCTION cs2x_bool cs2x_vector_##name##_##operation##_any(cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        cs2x_vector_##name comparison = cs2x_vector_##name##_##operation(left, right); \
        return cs2x_vector_holds_any(&comparison); \
    }

#define CS2X_VECTOR_COMMON(name, element, count, wide) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_zero(void) \
    { \
        cs2x_vector_##name result; \
        memset(&result, 0, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_all_bits_set(void) \
    { \
        cs2x_vector_##name result; \
        memset(&result, 0xFF, sizeof(result)); \
        return result; \
    } \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_one(void) \
    { \
        return cs2x_vector_##name##_create((element)1); \
    } \
    /* new Vector<T>(values, index): the elements values[index] and up. */ \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_from_array(cs2x_array* values, cs2x_int32 index) \
    { \
        cs2x_vector_##name result; \
        CS2X_VECTOR_NOT_NULL(values) \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index <= values->length - count) \
        memcpy(&result, ((cs2x_vector_##name##_array*)values)->items + index, sizeof(result)); \
        return result; \
    } \
    /* vector.CopyTo(destination, index) */ \
    CS2X_VECTOR_FUNCTION void cs2x_vector_##name##_copy_to(const cs2x_vector_##name* self, cs2x_array* destination, cs2x_int32 index) \
    { \
        CS2X_VECTOR_NOT_NULL(destination) \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index <= destination->length - count) \
        memcpy(((cs2x_vector_##name##_array*)destination)->items + index, self, sizeof(*self)); \
    } \
    /* vector[index] */ \
    CS2X_VECTOR_FUNCTION element cs2x_vector_##name##_get_element(const cs2x_vector_##name* self, cs2x_int32 index) \
    { \
        element elements[count]; \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index < count) \
        memcpy(elements, self, sizeof(*self)); \
        return elements[index]; \
    } \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_with_element(cs2x_vector_##name vector, cs2x_int32 index, element value) \
    { \
        element elements[count]; \
        CS2X_VECTOR_IN_RANGE(index >= 0 && index < count) \
        memcpy(elements, &vector, sizeof(vector)); \
        elements[index] = value; \
        memcpy(&vector, elements, sizeof(vector)); \
        return vector; \
    } \
    /* The elements are added from the first to the last on every side, so that a sum of floats is the same number with and without SIMD. */ \
    /* "wide" is the type they are added in: an unsigned type for integers, where a sum that does not fit wraps around. */ \
    CS2X_VECTOR_FUNCTION element cs2x_vector_##name##_sum(cs2x_vector_##name value) \
    { \
        element elements[count]; \
        element sum; \
        int i; \
        memcpy(elements, &value, sizeof(value)); \
        sum = elements[0]; \
        for (i = 1; i < count; i++) sum = (element)((wide)sum + (wide)elements[i]); \
        return sum; \
    } \
    CS2X_VECTOR_FUNCTION element cs2x_vector_##name##_dot(cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        return cs2x_vector_##name##_sum(cs2x_vector_##name##_multiply(left, right)); \
    } \
    CS2X_VECTOR_ALL_ANY(name, equals) \
    CS2X_VECTOR_ALL_ANY(name, less_than) \
    CS2X_VECTOR_ALL_ANY(name, less_than_or_equal) \
    CS2X_VECTOR_ALL_ANY(name, greater_than) \
    CS2X_VECTOR_ALL_ANY(name, greater_than_or_equal)

/*
 * The operations that have no instruction on a side: element by element. The plain side has
 * all of them this way.
 *
 * "wide" is the type the integers are computed in: an unsigned type of 32 bits or more, where
 * a result that does not fit wraps around, which is what C# does and what the instructions do.
 * (In C the result of two signed integers that does not fit is undefined, and two ushort are
 * multiplied as int.) For floats it is the element type.
 */
#define CS2X_VECTOR_EACH_DIVIDE(name, element, count, kind) CS2X_VECTOR_EACH_BINARY(name, element, count, divide, CS2X_VECTOR_QUOTIENT(kind, a[i], b[i]))
#define CS2X_VECTOR_EACH_MULTIPLY(name, element, count, wide) CS2X_VECTOR_EACH_BINARY(name, element, count, multiply, (wide)a[i] * (wide)b[i])
#define CS2X_VECTOR_EACH_MIN_MAX(name, element, count) \
    CS2X_VECTOR_EACH_BINARY(name, element, count, min, a[i] < b[i] ? a[i] : b[i]) \
    CS2X_VECTOR_EACH_BINARY(name, element, count, max, a[i] > b[i] ? a[i] : b[i])
#define CS2X_VECTOR_EACH_EQUALS(name, element, count) CS2X_VECTOR_EACH_COMPARE(name, element, count, equals, a[i] == b[i])
#define CS2X_VECTOR_EACH_ORDER(name, element, count) \
    CS2X_VECTOR_EACH_COMPARE(name, element, count, less_than, a[i] < b[i]) \
    CS2X_VECTOR_EACH_COMPARE(name, element, count, less_than_or_equal, a[i] <= b[i]) \
    CS2X_VECTOR_EACH_COMPARE(name, element, count, greater_than, a[i] > b[i]) \
    CS2X_VECTOR_EACH_COMPARE(name, element, count, greater_than_or_equal, a[i] >= b[i])
#define CS2X_VECTOR_EACH_SIGNED_ABS(name, element, count, wide) CS2X_VECTOR_EACH_UNARY(name, element, count, abs, a[i] < 0 ? (wide)0 - (wide)a[i] : (wide)a[i])
/* Math.Sqrt of each element, as System.Numerics does for integers too. */
#define CS2X_VECTOR_EACH_SQUARE_ROOT(name, element, count) CS2X_VECTOR_EACH_UNARY(name, element, count, square_root, sqrt((cs2x_double)a[i]))

#if defined(CS2X_SIMD_GNU)

/* ---- GCC and Clang: vector types and the C operators --------------------------------------- */

#define CS2X_VECTOR_SPLAT_2(value) { value, value }
#define CS2X_VECTOR_SPLAT_4(value) { value, value, value, value }
#define CS2X_VECTOR_SPLAT_8(value) { value, value, value, value, value, value, value, value }
#define CS2X_VECTOR_SPLAT_16(value) { value, value, value, value, value, value, value, value, value, value, value, value, value, value, value, value }

#define CS2X_VECTOR_BINARY(name, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name left, cs2x_vector_##name right) { return EXPRESSION; }
#define CS2X_VECTOR_UNARY(name, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name value) { return EXPRESSION; }

/*
 * "bits" is the vector of unsigned integers as wide as the elements. A cast between two
 * vector types keeps the bits, so a vector is cast to it for the operations on bits, and the
 * result of a comparison (all bits of an element set, or none) is cast to the vector type.
 */
#define CS2X_VECTOR_OPERATORS(name, element, count, bits) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_create(element value) \
    { \
        cs2x_vector_##name result = CS2X_VECTOR_SPLAT_##count(value); \
        return result; \
    } \
    CS2X_VECTOR_BINARY(name, bitwise_and, (cs2x_vector_##name)((bits)left & (bits)right)) \
    CS2X_VECTOR_BINARY(name, bitwise_or, (cs2x_vector_##name)((bits)left | (bits)right)) \
    CS2X_VECTOR_BINARY(name, xor, (cs2x_vector_##name)((bits)left ^ (bits)right)) \
    CS2X_VECTOR_BINARY(name, and_not, (cs2x_vector_##name)((bits)left & ~(bits)right)) \
    CS2X_VECTOR_UNARY(name, ones_complement, (cs2x_vector_##name)~(bits)value) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_conditional_select(cs2x_vector_##name condition, cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        return (cs2x_vector_##name)(((bits)condition & (bits)left) | (~(bits)condition & (bits)right)); \
    } \
    CS2X_VECTOR_BINARY(name, equals, (cs2x_vector_##name)(left == right)) \
    CS2X_VECTOR_BINARY(name, less_than, (cs2x_vector_##name)(left < right)) \
    CS2X_VECTOR_BINARY(name, less_than_or_equal, (cs2x_vector_##name)(left <= right)) \
    CS2X_VECTOR_BINARY(name, greater_than, (cs2x_vector_##name)(left > right)) \
    CS2X_VECTOR_BINARY(name, greater_than_or_equal, (cs2x_vector_##name)(left >= right)) \
    /* "left < right ? left : right" for each element, which is also what the instructions for floats do with a NaN. */ \
    CS2X_VECTOR_BINARY(name, min, (cs2x_vector_##name)(((bits)left & (bits)(left < right)) | ((bits)right & ~(bits)(left < right)))) \
    CS2X_VECTOR_BINARY(name, max, (cs2x_vector_##name)(((bits)left & (bits)(left > right)) | ((bits)right & ~(bits)(left > right))))

/*
 * Integers are added, subtracted and multiplied as unsigned integers: the bits are the same,
 * and a result that does not fit wraps around. No processor divides integers in a SIMD
 * register, so they are divided element by element.
 */
#define CS2X_VECTOR_INTEGER(name, element, count, bits, kind) \
    CS2X_VECTOR_OPERATORS(name, element, count, bits) \
    CS2X_VECTOR_EACH_DIVIDE(name, element, count, kind) \
    CS2X_VECTOR_BINARY(name, add, (cs2x_vector_##name)((bits)left + (bits)right)) \
    CS2X_VECTOR_BINARY(name, subtract, (cs2x_vector_##name)((bits)left - (bits)right)) \
    CS2X_VECTOR_BINARY(name, multiply, (cs2x_vector_##name)((bits)left * (bits)right)) \
    CS2X_VECTOR_UNARY(name, negate, (cs2x_vector_##name)(-(bits)value)) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(name, element, count)

/* (value ^ sign) - sign, where sign is all bits set for a negative element: the element negated, or itself. */
#define CS2X_VECTOR_SIGNED(name, element, count, bits, kind) \
    CS2X_VECTOR_INTEGER(name, element, count, bits, kind) \
    CS2X_VECTOR_UNARY(name, abs, (cs2x_vector_##name)((((bits)value) ^ (bits)(value < 0)) - (bits)(value < 0)))

#define CS2X_VECTOR_UNSIGNED(name, element, count, bits, kind) \
    CS2X_VECTOR_INTEGER(name, element, count, bits, kind) \
    CS2X_VECTOR_UNARY(name, abs, value)

/* The sign of a float is its highest bit, which is the one bit of -0.0. */
#define CS2X_VECTOR_FLOAT(name, element, count, bits, SQUARE_ROOT) \
    CS2X_VECTOR_OPERATORS(name, element, count, bits) \
    CS2X_VECTOR_BINARY(name, add, left + right) \
    CS2X_VECTOR_BINARY(name, subtract, left - right) \
    CS2X_VECTOR_BINARY(name, multiply, left * right) \
    CS2X_VECTOR_BINARY(name, divide, left / right) \
    CS2X_VECTOR_UNARY(name, negate, -value) \
    CS2X_VECTOR_UNARY(name, abs, (cs2x_vector_##name)((bits)value & ~(bits)cs2x_vector_##name##_create((element)-0.0))) \
    CS2X_VECTOR_UNARY(name, square_root, SQUARE_ROOT(value))

CS2X_VECTOR_SIGNED(sbyte, cs2x_int8, 16, cs2x_vector_byte, int32)
CS2X_VECTOR_UNSIGNED(byte, cs2x_uint8, 16, cs2x_vector_byte, uint32)
CS2X_VECTOR_SIGNED(int16, cs2x_int16, 8, cs2x_vector_uint16, int32)
CS2X_VECTOR_UNSIGNED(uint16, cs2x_uint16, 8, cs2x_vector_uint16, uint32)
CS2X_VECTOR_SIGNED(int32, cs2x_int32, 4, cs2x_vector_uint32, int32)
CS2X_VECTOR_UNSIGNED(uint32, cs2x_uint32, 4, cs2x_vector_uint32, uint32)
CS2X_VECTOR_SIGNED(int64, cs2x_int64, 2, cs2x_vector_uint64, int64)
CS2X_VECTOR_UNSIGNED(uint64, cs2x_uint64, 2, cs2x_vector_uint64, uint64)
CS2X_VECTOR_FLOAT(single, cs2x_single, 4, cs2x_vector_uint32, _mm_sqrt_ps)
CS2X_VECTOR_FLOAT(double, cs2x_double, 2, cs2x_vector_uint64, _mm_sqrt_pd)

CS2X_VECTOR_COMMON(sbyte, cs2x_int8, 16, cs2x_uint32)
CS2X_VECTOR_COMMON(byte, cs2x_uint8, 16, cs2x_uint32)
CS2X_VECTOR_COMMON(int16, cs2x_int16, 8, cs2x_uint32)
CS2X_VECTOR_COMMON(uint16, cs2x_uint16, 8, cs2x_uint32)
CS2X_VECTOR_COMMON(int32, cs2x_int32, 4, cs2x_uint32)
CS2X_VECTOR_COMMON(uint32, cs2x_uint32, 4, cs2x_uint32)
CS2X_VECTOR_COMMON(int64, cs2x_int64, 2, cs2x_uint64)
CS2X_VECTOR_COMMON(uint64, cs2x_uint64, 2, cs2x_uint64)
CS2X_VECTOR_COMMON(single, cs2x_single, 4, cs2x_single)
CS2X_VECTOR_COMMON(double, cs2x_double, 2, cs2x_double)

CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w)
{
    cs2x_vector4 result = { x, y, z, w };
    return result;
}

#define CS2X_VECTOR4_SET(self, index, value) ((*(self))[index] = (value))

#elif defined(CS2X_SIMD_SSE2)

/* ---- Visual C++: the SSE2 intrinsics ------------------------------------------------------- */

#define CS2X_VECTOR_BINARY(name, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name left, cs2x_vector_##name right) { return EXPRESSION; }
#define CS2X_VECTOR_UNARY(name, operation, EXPRESSION) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_##operation(cs2x_vector_##name value) { return EXPRESSION; }

/* What every integer vector has an instruction for. "width" is the number of bits of an element, as the intrinsics name it. */
#define CS2X_VECTOR_INTEGER(name, element, count, width, kind, CREATE) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_create(element value) { return CREATE; } \
    CS2X_VECTOR_BINARY(name, add, _mm_add_epi##width(left, right)) \
    CS2X_VECTOR_BINARY(name, subtract, _mm_sub_epi##width(left, right)) \
    CS2X_VECTOR_UNARY(name, negate, _mm_sub_epi##width(_mm_setzero_si128(), value)) \
    CS2X_VECTOR_BINARY(name, bitwise_and, _mm_and_si128(left, right)) \
    CS2X_VECTOR_BINARY(name, bitwise_or, _mm_or_si128(left, right)) \
    CS2X_VECTOR_BINARY(name, xor, _mm_xor_si128(left, right)) \
    CS2X_VECTOR_BINARY(name, and_not, _mm_andnot_si128(right, left)) \
    CS2X_VECTOR_UNARY(name, ones_complement, _mm_xor_si128(value, _mm_set1_epi32(-1))) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_conditional_select(cs2x_vector_##name condition, cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        return _mm_or_si128(_mm_and_si128(condition, left), _mm_andnot_si128(condition, right)); \
    } \
    CS2X_VECTOR_EACH_DIVIDE(name, element, count, kind) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(name, element, count)

/* SSE2 compares signed integers of 8, 16 and 32 bits. */
#define CS2X_VECTOR_SIGNED_ORDER(name, width) \
    CS2X_VECTOR_BINARY(name, less_than, _mm_cmplt_epi##width(left, right)) \
    CS2X_VECTOR_BINARY(name, less_than_or_equal, _mm_xor_si128(_mm_cmpgt_epi##width(left, right), _mm_set1_epi32(-1))) \
    CS2X_VECTOR_BINARY(name, greater_than, _mm_cmpgt_epi##width(left, right)) \
    CS2X_VECTOR_BINARY(name, greater_than_or_equal, _mm_xor_si128(_mm_cmplt_epi##width(left, right), _mm_set1_epi32(-1))) \
    CS2X_VECTOR_UNARY(name, abs, _mm_sub_epi##width(_mm_xor_si128(value, _mm_cmplt_epi##width(value, _mm_setzero_si128())), _mm_cmplt_epi##width(value, _mm_setzero_si128())))

/* The smaller or the larger of two elements, chosen by a comparison, where SSE2 has no instruction for it. */
#define CS2X_VECTOR_SIGNED_MIN_MAX(name, width) \
    CS2X_VECTOR_BINARY(name, min, _mm_or_si128(_mm_and_si128(_mm_cmplt_epi##width(left, right), left), _mm_andnot_si128(_mm_cmplt_epi##width(left, right), right))) \
    CS2X_VECTOR_BINARY(name, max, _mm_or_si128(_mm_and_si128(_mm_cmpgt_epi##width(left, right), left), _mm_andnot_si128(_mm_cmpgt_epi##width(left, right), right)))

CS2X_VECTOR_INTEGER(sbyte, cs2x_int8, 16, 8, int32, _mm_set1_epi8((char)value))
CS2X_VECTOR_EACH_MULTIPLY(sbyte, cs2x_int8, 16, cs2x_uint32)
CS2X_VECTOR_BINARY(sbyte, equals, _mm_cmpeq_epi8(left, right))
CS2X_VECTOR_SIGNED_ORDER(sbyte, 8)
CS2X_VECTOR_SIGNED_MIN_MAX(sbyte, 8)

CS2X_VECTOR_INTEGER(byte, cs2x_uint8, 16, 8, uint32, _mm_set1_epi8((char)value))
CS2X_VECTOR_EACH_MULTIPLY(byte, cs2x_uint8, 16, cs2x_uint32)
CS2X_VECTOR_BINARY(byte, equals, _mm_cmpeq_epi8(left, right))
CS2X_VECTOR_EACH_ORDER(byte, cs2x_uint8, 16)
CS2X_VECTOR_BINARY(byte, min, _mm_min_epu8(left, right))
CS2X_VECTOR_BINARY(byte, max, _mm_max_epu8(left, right))
CS2X_VECTOR_UNARY(byte, abs, value)

CS2X_VECTOR_INTEGER(int16, cs2x_int16, 8, 16, int32, _mm_set1_epi16((short)value))
CS2X_VECTOR_BINARY(int16, multiply, _mm_mullo_epi16(left, right))
CS2X_VECTOR_BINARY(int16, equals, _mm_cmpeq_epi16(left, right))
CS2X_VECTOR_SIGNED_ORDER(int16, 16)
CS2X_VECTOR_BINARY(int16, min, _mm_min_epi16(left, right))
CS2X_VECTOR_BINARY(int16, max, _mm_max_epi16(left, right))

CS2X_VECTOR_INTEGER(uint16, cs2x_uint16, 8, 16, uint32, _mm_set1_epi16((short)value))
CS2X_VECTOR_BINARY(uint16, multiply, _mm_mullo_epi16(left, right))
CS2X_VECTOR_BINARY(uint16, equals, _mm_cmpeq_epi16(left, right))
CS2X_VECTOR_EACH_ORDER(uint16, cs2x_uint16, 8)
CS2X_VECTOR_EACH_MIN_MAX(uint16, cs2x_uint16, 8)
CS2X_VECTOR_UNARY(uint16, abs, value)

CS2X_VECTOR_INTEGER(int32, cs2x_int32, 4, 32, int32, _mm_set1_epi32((int)value))
CS2X_VECTOR_EACH_MULTIPLY(int32, cs2x_int32, 4, cs2x_uint32)
CS2X_VECTOR_BINARY(int32, equals, _mm_cmpeq_epi32(left, right))
CS2X_VECTOR_SIGNED_ORDER(int32, 32)
CS2X_VECTOR_SIGNED_MIN_MAX(int32, 32)

CS2X_VECTOR_INTEGER(uint32, cs2x_uint32, 4, 32, uint32, _mm_set1_epi32((int)value))
CS2X_VECTOR_EACH_MULTIPLY(uint32, cs2x_uint32, 4, cs2x_uint32)
CS2X_VECTOR_BINARY(uint32, equals, _mm_cmpeq_epi32(left, right))
CS2X_VECTOR_EACH_ORDER(uint32, cs2x_uint32, 4)
CS2X_VECTOR_EACH_MIN_MAX(uint32, cs2x_uint32, 4)
CS2X_VECTOR_UNARY(uint32, abs, value)

CS2X_VECTOR_INTEGER(int64, cs2x_int64, 2, 64, int64, _mm_set1_epi64x((cs2x_int64)value))
CS2X_VECTOR_EACH_MULTIPLY(int64, cs2x_int64, 2, cs2x_uint64)
CS2X_VECTOR_EACH_EQUALS(int64, cs2x_int64, 2)
CS2X_VECTOR_EACH_ORDER(int64, cs2x_int64, 2)
CS2X_VECTOR_EACH_MIN_MAX(int64, cs2x_int64, 2)
CS2X_VECTOR_EACH_SIGNED_ABS(int64, cs2x_int64, 2, cs2x_uint64)

CS2X_VECTOR_INTEGER(uint64, cs2x_uint64, 2, 64, uint64, _mm_set1_epi64x((cs2x_int64)value))
CS2X_VECTOR_EACH_MULTIPLY(uint64, cs2x_uint64, 2, cs2x_uint64)
CS2X_VECTOR_EACH_EQUALS(uint64, cs2x_uint64, 2)
CS2X_VECTOR_EACH_ORDER(uint64, cs2x_uint64, 2)
CS2X_VECTOR_EACH_MIN_MAX(uint64, cs2x_uint64, 2)
CS2X_VECTOR_UNARY(uint64, abs, value)

/*
 * Floats have an instruction for everything. "kind" is ps or pd, as the intrinsics name it.
 * The sign of a float is its highest bit, which is the one bit of -0.0.
 */
#define CS2X_VECTOR_FLOAT(name, element, kind) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_create(element value) { return _mm_set1_##kind(value); } \
    CS2X_VECTOR_BINARY(name, add, _mm_add_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, subtract, _mm_sub_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, multiply, _mm_mul_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, divide, _mm_div_##kind(left, right)) \
    CS2X_VECTOR_UNARY(name, negate, _mm_xor_##kind(value, _mm_set1_##kind((element)-0.0))) \
    CS2X_VECTOR_BINARY(name, bitwise_and, _mm_and_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, bitwise_or, _mm_or_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, xor, _mm_xor_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, and_not, _mm_andnot_##kind(right, left)) \
    CS2X_VECTOR_UNARY(name, ones_complement, _mm_xor_##kind(value, _mm_castsi128_##kind(_mm_set1_epi32(-1)))) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_conditional_select(cs2x_vector_##name condition, cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        return _mm_or_##kind(_mm_and_##kind(condition, left), _mm_andnot_##kind(condition, right)); \
    } \
    CS2X_VECTOR_BINARY(name, equals, _mm_cmpeq_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, less_than, _mm_cmplt_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, less_than_or_equal, _mm_cmple_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, greater_than, _mm_cmpgt_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, greater_than_or_equal, _mm_cmpge_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, min, _mm_min_##kind(left, right)) \
    CS2X_VECTOR_BINARY(name, max, _mm_max_##kind(left, right)) \
    CS2X_VECTOR_UNARY(name, abs, _mm_andnot_##kind(_mm_set1_##kind((element)-0.0), value)) \
    CS2X_VECTOR_UNARY(name, square_root, _mm_sqrt_##kind(value))

CS2X_VECTOR_FLOAT(single, cs2x_single, ps)
CS2X_VECTOR_FLOAT(double, cs2x_double, pd)

CS2X_VECTOR_COMMON(sbyte, cs2x_int8, 16, cs2x_uint32)
CS2X_VECTOR_COMMON(byte, cs2x_uint8, 16, cs2x_uint32)
CS2X_VECTOR_COMMON(int16, cs2x_int16, 8, cs2x_uint32)
CS2X_VECTOR_COMMON(uint16, cs2x_uint16, 8, cs2x_uint32)
CS2X_VECTOR_COMMON(int32, cs2x_int32, 4, cs2x_uint32)
CS2X_VECTOR_COMMON(uint32, cs2x_uint32, 4, cs2x_uint32)
CS2X_VECTOR_COMMON(int64, cs2x_int64, 2, cs2x_uint64)
CS2X_VECTOR_COMMON(uint64, cs2x_uint64, 2, cs2x_uint64)
CS2X_VECTOR_COMMON(single, cs2x_single, 4, cs2x_single)
CS2X_VECTOR_COMMON(double, cs2x_double, 2, cs2x_double)

CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w)
{
    return _mm_setr_ps(x, y, z, w);
}

#define CS2X_VECTOR4_SET(self, index, value) (*(self) = cs2x_vector_single_with_element(*(self), index, value))

#else

/* ---- Plain C: a struct of the elements, and loops ------------------------------------------ */

#define CS2X_VECTOR_PLAIN(name, element, count, wide) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_create(element value) \
    { \
        cs2x_vector_##name result; \
        int i; \
        for (i = 0; i < count; i++) result.e[i] = value; \
        return result; \
    } \
    CS2X_VECTOR_EACH_BINARY(name, element, count, add, (wide)a[i] + (wide)b[i]) \
    CS2X_VECTOR_EACH_BINARY(name, element, count, subtract, (wide)a[i] - (wide)b[i]) \
    CS2X_VECTOR_EACH_MULTIPLY(name, element, count, wide) \
    CS2X_VECTOR_EACH_BYTE(name, element, count, bitwise_and, x[i] & y[i]) \
    CS2X_VECTOR_EACH_BYTE(name, element, count, bitwise_or, x[i] | y[i]) \
    CS2X_VECTOR_EACH_BYTE(name, element, count, xor, x[i] ^ y[i]) \
    CS2X_VECTOR_EACH_BYTE(name, element, count, and_not, x[i] & ~y[i]) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_ones_complement(cs2x_vector_##name value) \
    { \
        unsigned char* x = (unsigned char*)value.e; \
        int i; \
        for (i = 0; i < (int)sizeof(value); i++) x[i] = (unsigned char)~x[i]; \
        return value; \
    } \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_conditional_select(cs2x_vector_##name condition, cs2x_vector_##name left, cs2x_vector_##name right) \
    { \
        const unsigned char* which = (const unsigned char*)condition.e; \
        unsigned char* x = (unsigned char*)left.e; \
        const unsigned char* y = (const unsigned char*)right.e; \
        int i; \
        for (i = 0; i < (int)sizeof(left); i++) x[i] = (unsigned char)((which[i] & x[i]) | (~which[i] & y[i])); \
        return left; \
    } \
    CS2X_VECTOR_EACH_EQUALS(name, element, count) \
    CS2X_VECTOR_EACH_ORDER(name, element, count) \
    CS2X_VECTOR_EACH_MIN_MAX(name, element, count) \
    CS2X_VECTOR_EACH_SQUARE_ROOT(name, element, count) \
    CS2X_VECTOR_COMMON(name, element, count, wide)

#define CS2X_VECTOR_SIGNED(name, element, count, wide, kind) \
    CS2X_VECTOR_EACH_DIVIDE(name, element, count, kind) \
    CS2X_VECTOR_EACH_UNARY(name, element, count, negate, (wide)0 - (wide)a[i]) \
    CS2X_VECTOR_EACH_SIGNED_ABS(name, element, count, wide) \
    CS2X_VECTOR_PLAIN(name, element, count, wide)

#define CS2X_VECTOR_UNSIGNED(name, element, count, wide, kind) \
    CS2X_VECTOR_EACH_DIVIDE(name, element, count, kind) \
    CS2X_VECTOR_EACH_UNARY(name, element, count, negate, (wide)0 - (wide)a[i]) \
    CS2X_VECTOR_FUNCTION cs2x_vector_##name cs2x_vector_##name##_abs(cs2x_vector_##name value) { return value; } \
    CS2X_VECTOR_PLAIN(name, element, count, wide)

#define CS2X_VECTOR_FLOAT(name, element, count) \
    CS2X_VECTOR_EACH_BINARY(name, element, count, divide, a[i] / b[i]) \
    CS2X_VECTOR_EACH_UNARY(name, element, count, negate, -a[i]) \
    CS2X_VECTOR_EACH_UNARY(name, element, count, abs, fabs(a[i])) \
    CS2X_VECTOR_PLAIN(name, element, count, element)

CS2X_VECTOR_SIGNED(sbyte, cs2x_int8, 16, cs2x_uint32, int32)
CS2X_VECTOR_UNSIGNED(byte, cs2x_uint8, 16, cs2x_uint32, uint32)
CS2X_VECTOR_SIGNED(int16, cs2x_int16, 8, cs2x_uint32, int32)
CS2X_VECTOR_UNSIGNED(uint16, cs2x_uint16, 8, cs2x_uint32, uint32)
CS2X_VECTOR_SIGNED(int32, cs2x_int32, 4, cs2x_uint32, int32)
CS2X_VECTOR_UNSIGNED(uint32, cs2x_uint32, 4, cs2x_uint32, uint32)
CS2X_VECTOR_SIGNED(int64, cs2x_int64, 2, cs2x_uint64, int64)
CS2X_VECTOR_UNSIGNED(uint64, cs2x_uint64, 2, cs2x_uint64, uint64)
CS2X_VECTOR_FLOAT(single, cs2x_single, 4)
CS2X_VECTOR_FLOAT(double, cs2x_double, 2)

CS2X_VECTOR_FUNCTION cs2x_vector4 cs2x_vector4_create(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w)
{
    cs2x_vector4 result;
    result.e[0] = x;
    result.e[1] = y;
    result.e[2] = z;
    result.e[3] = w;
    return result;
}

#define CS2X_VECTOR4_SET(self, index, value) ((self)->e[index] = (value))

#endif

/* ---- Vector4, Quaternion and Matrix4x4 ----------------------------------------------------- */

/* X, Y, Z and W of a Vector4 or a Quaternion are its four elements. */
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_x(const cs2x_vector4* self) { return cs2x_vector_single_get_element(self, 0); }
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_y(const cs2x_vector4* self) { return cs2x_vector_single_get_element(self, 1); }
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_z(const cs2x_vector4* self) { return cs2x_vector_single_get_element(self, 2); }
CS2X_VECTOR_FUNCTION cs2x_single cs2x_vector4_get_w(const cs2x_vector4* self) { return cs2x_vector_single_get_element(self, 3); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_x(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 0, value); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_y(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 1, value); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_z(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 2, value); }
CS2X_VECTOR_FUNCTION void cs2x_vector4_set_w(cs2x_vector4* self, cs2x_single value) { CS2X_VECTOR4_SET(self, 3, value); }

/* Vector.AsVector(Vector4) and Vector.AsVector4(Vector<float>): the same value under its other type. */
CS2X_VECTOR_FUNCTION cs2x_vector_single cs2x_vector4_as_vector(cs2x_vector4 value) { return value; }

/*
 * x * row 1 + y * row 2 + z * row 3 + w * row 4 of a matrix, added in that order: what
 * System.Numerics computes for a vector (x, y, z, w) times a matrix, and for one row of a
 * product of two matrices. With SIMD it is four multiplications and three additions of whole rows.
 */
CS2X_VECTOR_FUNCTION cs2x_vector_single cs2x_matrix4x4_combine(cs2x_single x, cs2x_single y, cs2x_single z, cs2x_single w, const cs2x_matrix4x4* matrix)
{
    cs2x_vector_single rows[4];
    cs2x_vector_single result;
    memcpy(rows, matrix, sizeof(rows));
    result = cs2x_vector_single_multiply(cs2x_vector_single_create(x), rows[0]);
    result = cs2x_vector_single_add(result, cs2x_vector_single_multiply(cs2x_vector_single_create(y), rows[1]));
    result = cs2x_vector_single_add(result, cs2x_vector_single_multiply(cs2x_vector_single_create(z), rows[2]));
    result = cs2x_vector_single_add(result, cs2x_vector_single_multiply(cs2x_vector_single_create(w), rows[3]));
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
    cs2x_vector_single rows[4];
    cs2x_matrix4x4 result;
    rows[0] = cs2x_matrix4x4_combine(left.m11, left.m12, left.m13, left.m14, &right);
    rows[1] = cs2x_matrix4x4_combine(left.m21, left.m22, left.m23, left.m24, &right);
    rows[2] = cs2x_matrix4x4_combine(left.m31, left.m32, left.m33, left.m34, &right);
    rows[3] = cs2x_matrix4x4_combine(left.m41, left.m42, left.m43, left.m44, &right);
    memcpy(&result, rows, sizeof(result));
    return result;
}

#endif /* CS2X_VECTOR_FUNCTION */

#endif /* CS2X_VECTORS_H */
