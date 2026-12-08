/*
 * cs2x_runtime.h - native runtime of the CS2X C89 target.
 *
 * This file is portable C89. It owns everything generated code and CoreLib natives share:
 * primitive typedefs, the object header, the layout of strings, arrays and delegates,
 * exception unwinding and the garbage collector seam.
 *
 * Generated code never calls a collector directly. It only uses the cs2x_gc_* functions
 * below, which are implemented by exactly one cs2x_gc_<name>.c adapter chosen at build time.
 */
#ifndef CS2X_RUNTIME_H
#define CS2X_RUNTIME_H

#include <stddef.h>
#include <limits.h>
#include <setjmp.h>

/* ---- Garbage collector selection ------------------------------------------------------- */

#if !defined(CS2X_GC_BOEHM)
#error "CS2X: no garbage collector selected. Define CS2X_GC_BOEHM (the only collector supported in Phase 1)."
#endif

/* ---- Primitive types ------------------------------------------------------------------- */

typedef signed char cs2x_int8;
typedef unsigned char cs2x_uint8;
typedef short cs2x_int16;
typedef unsigned short cs2x_uint16;

#if INT_MAX == 2147483647
typedef int cs2x_int32;
typedef unsigned int cs2x_uint32;
#else
typedef long cs2x_int32;
typedef unsigned long cs2x_uint32;
#endif

/* C89 has no 64-bit integer type, so the compiler's own extension is used. */
/* Clang is tested first: it also defines _MSC_VER when it targets the MSVC ABI. */
#if defined(__GNUC__) || defined(__clang__)
__extension__ typedef long long cs2x_int64;
__extension__ typedef unsigned long long cs2x_uint64;
#elif defined(_MSC_VER) || defined(__BORLANDC__) || defined(__WATCOMC__)
typedef __int64 cs2x_int64;
typedef unsigned __int64 cs2x_uint64;
#elif LONG_MAX > 2147483647L
typedef long cs2x_int64;
typedef unsigned long cs2x_uint64;
#else
#error "CS2X: this compiler has no known 64-bit integer type."
#endif

typedef float cs2x_single;
typedef double cs2x_double;
typedef unsigned char cs2x_bool;
typedef cs2x_uint16 cs2x_char;
typedef ptrdiff_t cs2x_intptr;
typedef size_t cs2x_uintptr;

/* Compile-time checks of the sizes the generated code relies on. */
typedef char cs2x_check_int16[sizeof(cs2x_int16) == 2 ? 1 : -1];
typedef char cs2x_check_int32[sizeof(cs2x_int32) == 4 ? 1 : -1];
typedef char cs2x_check_int64[sizeof(cs2x_int64) == 8 ? 1 : -1];
typedef char cs2x_check_single[sizeof(cs2x_single) == 4 ? 1 : -1];
typedef char cs2x_check_double[sizeof(cs2x_double) == 8 ? 1 : -1];

/* 64-bit constants are built from two 32-bit halves because C89 has no 64-bit literal suffix. */
#define CS2X_UINT64(high, low) ((((cs2x_uint64)(high)) << 32) | ((cs2x_uint64)(low)))
#define CS2X_INT64(high, low) ((cs2x_int64)CS2X_UINT64(high, low))

/* ---- Object model ---------------------------------------------------------------------- */

#define CS2X_TYPE_CLASS 0u
#define CS2X_TYPE_ARRAY 1u
#define CS2X_TYPE_VALUE 2u  /* a value type; instances on the heap are boxes */
#define CS2X_TYPE_KIND_MASK 3u
#define CS2X_TYPE_ATOMIC 4u /* instances hold no references, so the collector need not scan them */

/* Runtime type information. Every virtual table starts with one of these. */
typedef struct cs2x_type {
    const struct cs2x_type* base;
    const char* name;
    cs2x_uint32 size;        /* class: instance size. array: element size. value type: size of the value */
    cs2x_uint32 data_offset; /* array: offset of the first element. value type: offset of the value in its box */
    cs2x_uint32 flags;
} cs2x_type;

/* Header of every heap object (System.Object). */
typedef struct cs2x_object {
    const cs2x_type* type;
} cs2x_object;

/* System.String: immutable UTF-16 text, always followed by a zero terminator. */
typedef struct cs2x_string {
    cs2x_object object;
    cs2x_int32 length;
    cs2x_char chars[1];
} cs2x_string;

/* System.Array: the elements follow at the type's data_offset. */
typedef struct cs2x_array {
    cs2x_object object;
    cs2x_int32 length;
} cs2x_array;

typedef struct cs2x_char_array {
    cs2x_array array;
    cs2x_char items[1];
} cs2x_char_array;

typedef void (*cs2x_function)(void);

/* System.Delegate: a function plus an optional target object (NULL for static methods). */
typedef struct cs2x_delegate {
    cs2x_object object;
    cs2x_object* target;
    cs2x_function method;
} cs2x_delegate;

/* ---- Garbage collector seam -------------------------------------------------------------- */

void cs2x_gc_init(void);
void* cs2x_gc_alloc(size_t size);        /* zeroed memory that may hold references */
void* cs2x_gc_alloc_atomic(size_t size); /* zeroed memory that never holds references */
void cs2x_gc_collect(void);
cs2x_int64 cs2x_gc_heap_size(void);
cs2x_int32 cs2x_gc_collection_count(void);

/* ---- Runtime services -------------------------------------------------------------------- */

void cs2x_runtime_init(const cs2x_type* string_type);
void cs2x_fatal(const char* message);

cs2x_object* cs2x_object_new(const cs2x_type* type);
cs2x_array* cs2x_array_new(const cs2x_type* type, cs2x_int32 length);
cs2x_object* cs2x_box(const cs2x_type* type, const void* value);
void* cs2x_unbox(cs2x_object* object, const cs2x_type* type);
cs2x_delegate* cs2x_delegate_new(const cs2x_type* type, cs2x_object* target, cs2x_function method);

int cs2x_is_instance(const cs2x_object* object, const cs2x_type* type);
cs2x_object* cs2x_cast(cs2x_object* object, const cs2x_type* type);
cs2x_object* cs2x_as(cs2x_object* object, const cs2x_type* type);
cs2x_int32 cs2x_index_out_of_range(void);
cs2x_int32 cs2x_index_null(void);

/*
 * Null- and bounds-checked array index. Both arguments are evaluated more than once, so the
 * emitter only passes expressions without side effects (it copies anything else to a temporary).
 */
#define CS2X_INDEX(array, index) \
    ((array) == NULL ? cs2x_index_null() \
        : (cs2x_uint32)(index) < (cs2x_uint32)((const cs2x_array*)(array))->length ? (index) : cs2x_index_out_of_range())

/* Yields the pointer, or raises NullReferenceException. The argument is evaluated twice. */
#define CS2X_NOT_NULL(pointer) ((pointer) != NULL ? (pointer) : (cs2x_throw_null_reference(), (pointer)))

/*
 * Runs the static constructor of a type on first use. The emitter defines <type>__cctor_state and
 * <type>__cctor_run for every type that needs run-time static initialization.
 */
#define CS2X_CCTOR(type) ((void)(type##__cctor_state != 0 || type##__cctor_run()))

/* ---- Arithmetic that C89 leaves undefined or lacks ------------------------------------------ */

/* Integer division and remainder with the .NET checks (DivideByZeroException, OverflowException). */
cs2x_int32 cs2x_int32_divide(cs2x_int32 left, cs2x_int32 right);
cs2x_int32 cs2x_int32_remainder(cs2x_int32 left, cs2x_int32 right);
cs2x_uint32 cs2x_uint32_divide(cs2x_uint32 left, cs2x_uint32 right);
cs2x_uint32 cs2x_uint32_remainder(cs2x_uint32 left, cs2x_uint32 right);
cs2x_int64 cs2x_int64_divide(cs2x_int64 left, cs2x_int64 right);
cs2x_int64 cs2x_int64_remainder(cs2x_int64 left, cs2x_int64 right);
cs2x_uint64 cs2x_uint64_divide(cs2x_uint64 left, cs2x_uint64 right);
cs2x_uint64 cs2x_uint64_remainder(cs2x_uint64 left, cs2x_uint64 right);

/* The % operator on floating point values. */
cs2x_double cs2x_double_remainder(cs2x_double left, cs2x_double right);

/* C89 has no constants for these; cs2x_runtime_init computes them. */
extern cs2x_double cs2x_double_nan;
extern cs2x_double cs2x_double_infinity;

/* ---- Exceptions (setjmp/longjmp unwinding) ------------------------------------------------ */

typedef struct cs2x_try_frame {
    struct cs2x_try_frame* previous;
    jmp_buf buffer;
} cs2x_try_frame;

extern cs2x_try_frame* cs2x_try_top;
extern cs2x_object* cs2x_exception;

void cs2x_throw(cs2x_object* exception);

/* Implemented by the generated program: they raise the matching managed exception. */
void cs2x_throw_index_out_of_range(void);
void cs2x_throw_invalid_cast(void);
void cs2x_throw_null_reference(void);
void cs2x_throw_divide_by_zero(void);
void cs2x_throw_overflow(void);
void cs2x_unhandled_exception(cs2x_object* exception);

/* ---- Natives used by CoreLib ([CS2X.Native] methods) -------------------------------------- */

cs2x_string* cs2x_string_new(cs2x_int32 length);
cs2x_string* cs2x_string_from_ascii(const char* text);
cs2x_string* cs2x_string_from_chars(cs2x_array* chars, cs2x_int32 start, cs2x_int32 length);
cs2x_string* cs2x_string_from_char(cs2x_char value, cs2x_int32 count);
cs2x_string* cs2x_string_concat(cs2x_string* left, cs2x_string* right);
cs2x_string* cs2x_string_substring(cs2x_string* text, cs2x_int32 start, cs2x_int32 length);
cs2x_bool cs2x_string_equals(cs2x_string* left, cs2x_string* right);
cs2x_char cs2x_string_get_char(cs2x_string* text, cs2x_int32 index);
cs2x_int32 cs2x_string_get_hash_code(cs2x_string* text);
cs2x_string* cs2x_double_to_string(cs2x_double value);
cs2x_string* cs2x_single_to_string(cs2x_single value);

cs2x_string* cs2x_object_get_type_name(cs2x_object* object);
cs2x_int32 cs2x_object_get_hash_code(cs2x_object* object);
cs2x_bool cs2x_value_equals(cs2x_object* object, cs2x_object* other);
cs2x_int32 cs2x_value_get_hash_code(cs2x_object* object);

void cs2x_console_write(cs2x_string* text);
void cs2x_console_write_line(cs2x_string* text);
void cs2x_console_error_write_line(cs2x_string* text);

void cs2x_array_copy(cs2x_array* source, cs2x_int32 source_index, cs2x_array* destination, cs2x_int32 destination_index, cs2x_int32 length);

void cs2x_environment_exit(cs2x_int32 code);

cs2x_double cs2x_math_sqrt(cs2x_double value);
cs2x_double cs2x_math_floor(cs2x_double value);
cs2x_double cs2x_math_ceiling(cs2x_double value);
cs2x_double cs2x_math_pow(cs2x_double value, cs2x_double power);
cs2x_double cs2x_math_sin(cs2x_double value);
cs2x_double cs2x_math_cos(cs2x_double value);

#endif /* CS2X_RUNTIME_H */
