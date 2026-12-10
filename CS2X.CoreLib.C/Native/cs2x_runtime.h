/*
 * cs2x_runtime.h - native runtime of the CS2X C emitter.
 *
 * This file is portable C89 (see "C standard" below for the two things a newer compiler mode
 * adds). It owns everything generated code and CoreLib natives share:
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
#include <math.h> /* for the small functions at the end of this file */

/*
 * GCC on Windows (mingw-w64): setjmp normally records the frame, and longjmp then unwinds the
 * stack through the Windows exception unwinder before it jumps. That is only needed to run C++
 * destructors and __try handlers, which generated C does not have, and it crashed in about one
 * run in ten (an access violation in ntdll while unwinding) when the function holding the try
 * statement saves XMM registers, which happens as soon as it computes with floating point.
 * This macro selects the plain setjmp/longjmp that only restores the registers. It must be
 * defined before <setjmp.h> is first included.
 */
#if defined(__MINGW32__) && !defined(__USE_MINGW_SETJMP_NON_SEH)
#define __USE_MINGW_SETJMP_NON_SEH 1
#endif
#include <setjmp.h>

/* ---- C standard ------------------------------------------------------------------------ */

/*
 * This file, cs2x_runtime.c and all generated code are C89 and compile as strict C89 with every
 * compiler; that is what a legacy platform gets. The platform of a build (cs2x --platform) decides
 * whether the C compiler is asked for a newer standard (CPlatformSettings in CS2X.Emitter.C), and
 * when it is, two features of newer C are used, through the macros below and nowhere else.
 *
 * Each is here because it measurably helps. Measured on Windows 11 x64 with GCC 16.2, Clang 22.1
 * and MSVC 19.52, optimized builds, against the same program compiled as C89; the three numbers
 * are for Clang, GCC and MSVC. Both only matter to multi-file output: in single-file output
 * the C compiler sees every function anyway, and the times are the same with and without them.
 *
 *   CS2X_NORETURN   C11 _Noreturn, on the functions that end in a throw or in exit. The C
 *                   compiler then knows that nothing follows a failed check. In a build with
 *                   all checks, loops over arrays took 18 %, 26 % and 19 % less time. A build
 *                   without checks never calls these functions, and nothing changes.
 *   CS2X_INLINE     C99 static inline, for the small functions at the end of this file. A loop
 *                   over the characters of a string took 40 %, 41 % and 25 % less time, type
 *                   tests ("is", "as") 41 %, 48 % and 33 % less, and a loop of Math.Sqrt, Floor
 *                   and Ceiling 2 %, 5 % and 0 % less.
 *   Both together   The string loop in a build with all checks: 47 %, 15 % and 39 % less.
 *
 * Tried and not kept, because nothing measurable changed: restrict (the copying loops of this
 * runtime are memcpy and memmove, and C# references may alias, so generated code cannot use
 * it), the NAN and INFINITY constants of <math.h> instead of the two variables below, and the
 * <stdint.h> types (they are the same types as the ones chosen below).
 *
 * The compilers' own spellings of the two features (__attribute__, __declspec, __inline) are
 * deliberately not used when the compiler is in C89 mode: that mode stands for the legacy
 * compilers CS2X has to keep working with, and the tests build and run it with every compiler.
 */
#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 201112L
#define CS2X_NORETURN _Noreturn
#else
#define CS2X_NORETURN
#endif

#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 199901L
#define CS2X_INLINE static inline
#endif

/* ---- Garbage collector selection ------------------------------------------------------- */

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
/*
 * PortableGC (cs2x_gc_portable.c), the collector of CS2X itself. It traces the references
 * inside objects exactly, from the type of each object, so a program built with it has more
 * in its type records than one built with BoehmGC, which looks at every word: see cs2x_type
 * below and cs2x_gc_portable.h.
 *
 * The lines with a "feature" mark at their end are for the C emitter: a program built with another
 * collector gets this file without these parts and without those lines
 * (CEmitter.WithoutFeatureParts), so its C is what it was before PortableGC existed.
 */
#else /* cs2x-feature */
#if !defined(CS2X_GC_BOEHM)
#error "CS2X: no garbage collector selected. Define CS2X_GC_BOEHM (the only collector supported in Phase 1)."
#endif
#endif /* cs2x-feature */

/* ---- Build options --------------------------------------------------------------------- */

/*
 * A CS2X program is built for speed by default: neither the generated code nor this runtime
 * checks anything in order to raise a C# exception. What such a check would have caught (a null
 * reference, an index out of range, a wrong cast, a division by zero, a bad argument) is then
 * undefined behaviour, as it is in C. Each option below puts one group of checks back. CS2X
 * defines the macro of every enabled option for every translation unit of a program, generated
 * or native, so a default build defines none of them. They hold for the whole build: there is
 * no per-project setting. C# source sees the same names as conditional compilation symbols
 * (#if CS2X_NULL_CHECKS), which is how the core library leaves out the code of a check, down to
 * its exception class, when the check is off.
 *
 *   CS2X_NULL_CHECKS         cs2x --null-checks. Using a null reference (a field, an array
 *                            element, a call, a delegate, unboxing, "throw null") raises
 *                            NullReferenceException.
 *   CS2X_BOUNDS_CHECKS       cs2x --bounds-checks. An array or string index out of range raises
 *                            IndexOutOfRangeException, and a negative length of a new array
 *                            raises OverflowException. Without it generated code addresses
 *                            array elements directly and CS2X_INDEX does not exist.
 *   CS2X_CAST_CHECKS         cs2x --cast-checks. A cast to a class the object is not an instance
 *                            of, and unboxing to another type, raise InvalidCastException.
 *   CS2X_ARITHMETIC_CHECKS   cs2x --arithmetic-checks. Integer division and remainder by zero
 *                            raise DivideByZeroException, and the smallest integer divided by -1
 *                            raises OverflowException. Without it generated code uses the C
 *                            operators and the checked functions below do not exist.
 *   CS2X_ARGUMENT_CHECKS     cs2x --argument-checks. Library routines validate their arguments:
 *                            Substring, Array.Copy, the String constructors, String.Format and
 *                            the Parse methods (null arguments).
 *   CS2X_STACK_NULLING       cs2x --stack-nulling. Generated functions zero their locals on
 *                            entry instead of leaving them uninitialized. Not a check: C# only
 *                            reads a local after assigning it. Native code may zero its scratch
 *                            locals under the same macro.
 *
 * cs2x --checks enables the five groups of checks together.
 *
 * One thing is checked in every build, because it is a failure of the runtime and not of the
 * program, and no C# exception is involved: running out of memory ends the program through
 * cs2x_fatal instead of writing through a null pointer.
 *
 *   CS2X_AUDIT_CHECKS        Not an option of cs2x; the tests of CS2X define it. Every check
 *                            that fails then names its option on standard error before it
 *                            raises its exception, which shows which options a program relies on.
 */
#if defined(CS2X_AUDIT_CHECKS)
void cs2x_audit_check(const char* option);
#define CS2X_AUDIT(option) cs2x_audit_check(option)
#else
#define CS2X_AUDIT(option) ((void)0)
#endif

/* An argument check of library code written in C# failed (CS2X.ArgumentChecks.Failed). */
#define cs2x_argument_check_failed() CS2X_AUDIT("--argument-checks")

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
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    /*
     * Where the references are: one bit per pointer-sized slot, bit (i % 32) of word (i / 32)
     * for slot i, set when the slot holds a reference. The slots of a class are counted from
     * the start of the object and cover "size" bytes; those of a value type from the start of
     * the value; those of an array of values from the start of one element. NULL when there
     * are none (CS2X_TYPE_ATOMIC), and for an array of references, which is "length"
     * references from data_offset on.
     */
    const cs2x_uint32* references;
#else /* cs2x-feature */
#endif /* cs2x-feature */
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
CS2X_NORETURN void cs2x_fatal(const char* message);

cs2x_object* cs2x_object_new(const cs2x_type* type);
cs2x_array* cs2x_array_new(const cs2x_type* type, cs2x_int32 length);
cs2x_object* cs2x_box(const cs2x_type* type, const void* value);
/* The value inside a box, after the null check and the type check the build has enabled. */
void* cs2x_unbox(cs2x_object* object, const cs2x_type* type);
/* The value inside a box, unchecked: what generated code uses when neither check is enabled. */
#define CS2X_BOX_VALUE(object, type) ((void*)((char*)(object) + (type)->data_offset))
cs2x_delegate* cs2x_delegate_new(const cs2x_type* type, cs2x_object* target, cs2x_function method);

/* cs2x_is_instance and cs2x_as ("is", "as") are among the small functions at the end of this file. */
/* A checked cast to a class (InvalidCastException); generated code casts directly without cast checks. */
cs2x_object* cs2x_cast(cs2x_object* object, const cs2x_type* type);

/*
 * Bounds-checked array index, and with null checks also null-checked. Both arguments are
 * evaluated more than once, so the emitter only passes expressions without side effects (it
 * copies anything else to a temporary). A build without bounds checks must not contain the
 * check, so there the macro is left undefined and a use of it does not compile. The failing
 * side calls the function that throws directly (it is CS2X_NORETURN); the 0 after it only
 * gives the expression its type.
 */
#if defined(CS2X_BOUNDS_CHECKS)
#define CS2X_INDEX_IN_RANGE(array, index) \
    ((cs2x_uint32)(index) < (cs2x_uint32)((const cs2x_array*)(array))->length \
        ? (index) : (CS2X_AUDIT("--bounds-checks"), cs2x_throw_index_out_of_range(), 0))
#if defined(CS2X_NULL_CHECKS)
#define CS2X_INDEX(array, index) \
    ((array) == NULL ? (CS2X_AUDIT("--null-checks"), cs2x_throw_null_reference(), 0) : CS2X_INDEX_IN_RANGE(array, index))
#else
#define CS2X_INDEX(array, index) CS2X_INDEX_IN_RANGE(array, index)
#endif
#endif

/*
 * Yields the pointer, or raises NullReferenceException. The argument is evaluated twice. It
 * only exists with null checks; generated code uses the pointer directly without them.
 */
#if defined(CS2X_NULL_CHECKS)
#define CS2X_NOT_NULL(pointer) \
    ((pointer) != NULL ? (pointer) : (CS2X_AUDIT("--null-checks"), cs2x_throw_null_reference(), (pointer)))
#endif

/*
 * Runs the static constructor of a type on first use. The emitter defines <type>__cctor_state and
 * <type>__cctor_run for every type that needs run-time static initialization.
 */
#define CS2X_CCTOR(type) ((void)(type##__cctor_state != 0 || type##__cctor_run()))

/* ---- Arithmetic that C89 leaves undefined or lacks ------------------------------------------ */

/*
 * Integer division and remainder with the .NET checks (DivideByZeroException, OverflowException).
 * Without arithmetic checks generated code uses the C operators / and % instead: dividing by
 * zero, and dividing the smallest integer by -1, are then undefined behaviour.
 */
#if defined(CS2X_ARITHMETIC_CHECKS)
cs2x_int32 cs2x_int32_divide(cs2x_int32 left, cs2x_int32 right);
cs2x_int32 cs2x_int32_remainder(cs2x_int32 left, cs2x_int32 right);
cs2x_uint32 cs2x_uint32_divide(cs2x_uint32 left, cs2x_uint32 right);
cs2x_uint32 cs2x_uint32_remainder(cs2x_uint32 left, cs2x_uint32 right);
cs2x_int64 cs2x_int64_divide(cs2x_int64 left, cs2x_int64 right);
cs2x_int64 cs2x_int64_remainder(cs2x_int64 left, cs2x_int64 right);
cs2x_uint64 cs2x_uint64_divide(cs2x_uint64 left, cs2x_uint64 right);
cs2x_uint64 cs2x_uint64_remainder(cs2x_uint64 left, cs2x_uint64 right);
#endif

/* The % operator on floating point values. */
cs2x_double cs2x_double_remainder(cs2x_double left, cs2x_double right);

/* C89 has no constants for these; cs2x_runtime_init computes them. */
extern cs2x_double cs2x_double_nan;
extern cs2x_double cs2x_double_infinity;

/* ---- Exceptions (setjmp/longjmp unwinding) ------------------------------------------------ */

/*
 * The statements a thrown exception has to stop at, innermost first: one chain of frames that
 * live in the C stack frames of the functions that entered those statements. A frame is pushed
 * on entry and popped on exit; cs2x_throw pops the ones it passes.
 *
 *   try      cs2x_try_frame: cleanup is NULL. cs2x_throw jumps to buffer, and the code there
 *            runs the catch or finally block.
 *   using    cs2x_using_frame: no jmp_buf and no setjmp. cs2x_throw calls cleanup(resource),
 *            which is the Dispose of the resource, and goes on to the next frame. A NULL
 *            resource is skipped, as "using" does for a null reference.
 */
typedef struct cs2x_frame {
    struct cs2x_frame* previous;
    void (*cleanup)(void* resource);
} cs2x_frame;

typedef struct cs2x_try_frame {
    cs2x_frame link;
    jmp_buf buffer;
} cs2x_try_frame;

typedef struct cs2x_using_frame {
    cs2x_frame link;
    void* resource; /* the object, or the address of the struct variable */
} cs2x_using_frame;

#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
/*
 * The chain and the exception that is on its way. With real threads (cs2x_threads.h) every
 * thread has its own. The chain is a thread-local variable. The exception is not, because the
 * garbage collector does not look into thread-local storage: it is a field of the thread's
 * object, reached through a thread-local pointer. Both are defined in cs2x_threads_native.c.
 *
 * The lines marked "cs2x-feature" are for the C emitter: a program without real threads gets
 * this file without this part and without those lines (CEmitter.WithoutFeatureParts), so that
 * it is the same C as it was before there were threads.
 */
#if defined(_MSC_VER)
#define CS2X_THREAD_LOCAL __declspec(thread)
#else
#define CS2X_THREAD_LOCAL __thread
#endif
extern CS2X_THREAD_LOCAL cs2x_frame* cs2x_try_top;
extern CS2X_THREAD_LOCAL cs2x_object** cs2x_exception_place;
#define cs2x_exception (*cs2x_exception_place)
#else /* cs2x-feature */
extern cs2x_frame* cs2x_try_top;
extern cs2x_object* cs2x_exception;
#endif /* cs2x-feature */

#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */
/* ---- Shadow stack --------------------------------------------------------------------------- */

/*
 * CS2X_SHADOW_STACK: the platform is one whose programs cannot read their own stack
 * (WebAssembly and asm.js), so no collector can find there what running code holds. The
 * platform decides it, for any collector (CPlatformSettings.HasStackScan).
 *
 * A generated function that holds references while something it calls may collect keeps
 * them in one struct on its C stack, which starts with this link and is on a chain while
 * the function runs:
 *
 *     struct { cs2x_shadow_frame link; Node* next; cs2x_string* t1; ... } roots;
 *     CS2X_SHADOW_PUSH(roots);
 *     ...
 *     CS2X_SHADOW_POP(roots);
 *     return ...;
 *
 * In the struct are the locals and temporaries of the function that are references, structs
 * that hold references, or pointers (the address of a field or of an array element keeps
 * the object it points into), except a local that never holds a value while something can
 * collect: that one is an ordinary C variable (the emitter decides, CEmitter.Frames.cs).
 * The collector takes every word of the struct that points into a cell as a reference to
 * that cell, exactly as it takes a word of a stack when it scans registers. So it needs no
 * description of the struct, and the struct is not cleared: a word the function has not
 * written yet is at worst an old reference.
 *
 * PortableGC walks the chain (cs2x_gc_scan_shadow). BoehmGC needs no chain: the structs are
 * on the C stack in the program's memory, the one part of a stack such a program can read,
 * and that collector reads all of it, as it reads any stack. So the same generated C serves
 * both.
 *
 * A function's parameters are not in its frame. The caller holds what it passes until the
 * call returns:
 *
 *   - An argument that is a reference, or a struct that holds some, is a variable of the
 *     caller's frame, a parameter of the caller, or a constant. Anything else (a field that
 *     is read, the result of a call) goes into a temporary of the caller's frame first.
 *   - An argument that is an address inside an object ("ref", "this" of a struct method):
 *     the object is held in the same way, or the address goes into the caller's frame.
 *   - A parameter the function changes (it assigns to it or to a part of it, passes it on
 *     by reference, or calls a method of the struct it is) is copied into the function's
 *     frame on entry: the caller holds the value it passed, not the new one.
 *   - A result comes back in a register and is the caller's to store. Nothing can collect
 *     between the return and that store: a collection starts at an allocation, and with
 *     real threads also at a poll or a wait, and none of them is in between.
 *
 * The native runtime follows the same rule: a function of it that is given a reference may
 * use it for as long as it runs. None of its functions makes an object and then does
 * something that can collect while only the function itself knows the object.
 *
 * A function without anything of the above has no frame, and a function that calls nothing
 * and allocates nothing (and, with real threads, has no loop) has the struct without the
 * link and off the chain: its members are ordinary local variables then.
 *
 * longjmp does not put the top of the chain back. The place a throw lands at (a catch or a
 * finally block) is in a function with a frame of its own, and sets the top to that frame
 * (CS2X_SHADOW_RESET).
 *
 * Every thread of a program has its own chain, and cs2x_shadow_top is the chain of the
 * thread that runs.
 */
typedef struct cs2x_shadow_frame {
    struct cs2x_shadow_frame* previous;
    size_t count; /* the pointer-sized words that follow this link */
} cs2x_shadow_frame;

/* A variable every thread has its own of, in a program with real threads. */
#if defined(CS2X_THREADS_NATIVE)
#define CS2X_SHADOW_PER_THREAD CS2X_THREAD_LOCAL
#else
#define CS2X_SHADOW_PER_THREAD
#endif
extern CS2X_SHADOW_PER_THREAD cs2x_shadow_frame* cs2x_shadow_top;

#define CS2X_SHADOW_PUSH(roots) \
    ((roots).link.previous = cs2x_shadow_top, \
     (roots).link.count = (sizeof(roots) - sizeof(cs2x_shadow_frame)) / sizeof(void*), \
     cs2x_shadow_top = &(roots).link)
#define CS2X_SHADOW_POP(roots) (cs2x_shadow_top = (roots).link.previous)
#define CS2X_SHADOW_RESET(roots) (cs2x_shadow_top = &(roots).link)

#else /* cs2x-feature */
#endif /* cs2x-feature */

CS2X_NORETURN void cs2x_throw(cs2x_object* exception);

/*
 * Implemented by the generated program: they raise the matching managed exception. Each exists
 * only in a build with a check that raises it (see CS2X.RuntimeHooks in the core library, which
 * lists the options next to each), so this runtime may only call one under those options.
 * None of them returns.
 */
CS2X_NORETURN void cs2x_throw_index_out_of_range(void);
CS2X_NORETURN void cs2x_throw_invalid_cast(void);
CS2X_NORETURN void cs2x_throw_null_reference(void);
CS2X_NORETURN void cs2x_throw_divide_by_zero(void);
CS2X_NORETURN void cs2x_throw_overflow(void);
/* Always there: reports an exception that nothing caught. */
void cs2x_unhandled_exception(cs2x_object* exception);

/* ---- Natives used by CoreLib ([CS2X.Native] methods) -------------------------------------- */

cs2x_string* cs2x_string_new(cs2x_int32 length);
cs2x_string* cs2x_string_from_ascii(const char* text);
cs2x_string* cs2x_string_from_chars(cs2x_array* chars, cs2x_int32 start, cs2x_int32 length);
cs2x_string* cs2x_string_from_char(cs2x_char value, cs2x_int32 count);
cs2x_string* cs2x_string_concat(cs2x_string* left, cs2x_string* right);
cs2x_string* cs2x_string_substring(cs2x_string* text, cs2x_int32 start, cs2x_int32 length);
cs2x_bool cs2x_string_equals(cs2x_string* left, cs2x_string* right);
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

CS2X_NORETURN void cs2x_environment_exit(cs2x_int32 code);

cs2x_double cs2x_math_pow(cs2x_double value, cs2x_double power);
cs2x_double cs2x_math_sin(cs2x_double value);
cs2x_double cs2x_math_cos(cs2x_double value);

cs2x_int32 cs2x_random_seed(void);

/* ---- Small functions ---------------------------------------------------------------------- */

/*
 * Functions that do less work than a call to them costs. With C99 or later every translation
 * unit has them as static inline functions (CS2X_INLINE, see "C standard"). In C89 they are
 * ordinary functions that exist once, in the translation unit that holds the native runtime:
 * cs2x_runtime.c, which defines CS2X_RUNTIME_SOURCE before it includes this file, or the one
 * file of single-file output, where cs2x defines CS2X_SINGLE_FILE. Every other translation
 * unit only sees their prototypes. (Plain "static" functions would let a C89 compiler inline
 * them too, but a compiler that does not would keep a copy of each in every file.)
 */
#if defined(CS2X_INLINE)
#define CS2X_SMALL CS2X_INLINE
#elif defined(CS2X_RUNTIME_SOURCE) || defined(CS2X_SINGLE_FILE)
#define CS2X_SMALL
#endif

#if !defined(CS2X_SMALL)

int cs2x_is_instance(const cs2x_object* object, const cs2x_type* type);
cs2x_object* cs2x_as(cs2x_object* object, const cs2x_type* type);
cs2x_char cs2x_string_get_char(cs2x_string* text, cs2x_int32 index);
cs2x_double cs2x_math_sqrt(cs2x_double value);
cs2x_double cs2x_math_floor(cs2x_double value);
cs2x_double cs2x_math_ceiling(cs2x_double value);

#else

/* "object is type": true when the object is not null and its class is the type or derives from it. */
CS2X_SMALL int cs2x_is_instance(const cs2x_object* object, const cs2x_type* type)
{
    const cs2x_type* current;
    if (object == NULL) return 0;
    for (current = object->type; current != NULL; current = current->base)
    {
        if (current == type) return 1;
    }
    return 0;
}

/* "object as type" */
CS2X_SMALL cs2x_object* cs2x_as(cs2x_object* object, const cs2x_type* type)
{
    return cs2x_is_instance(object, type) ? object : NULL;
}

/* text[index] */
CS2X_SMALL cs2x_char cs2x_string_get_char(cs2x_string* text, cs2x_int32 index)
{
#if defined(CS2X_NULL_CHECKS)
    /* Generated code checks the receiver itself; this covers calls from native code. */
    if (text == NULL)
    {
        CS2X_AUDIT("--null-checks");
        cs2x_throw_null_reference();
        return 0;
    }
#endif
#if defined(CS2X_BOUNDS_CHECKS)
    if ((cs2x_uint32)index >= (cs2x_uint32)text->length)
    {
        CS2X_AUDIT("--bounds-checks");
        cs2x_throw_index_out_of_range();
        return 0;
    }
#endif
    return text->chars[index];
}

CS2X_SMALL cs2x_double cs2x_math_sqrt(cs2x_double value) { return sqrt(value); }
CS2X_SMALL cs2x_double cs2x_math_floor(cs2x_double value) { return floor(value); }
CS2X_SMALL cs2x_double cs2x_math_ceiling(cs2x_double value) { return ceil(value); }

#endif /* CS2X_SMALL */

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
/* What a program built with PortableGC tells the collector, for every file of the runtime and of the program. */
#include "cs2x_gc_portable.h"

#else /* cs2x-feature */
#endif /* cs2x-feature */
#endif /* CS2X_RUNTIME_H */
