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
#include <setjmp.h>

/* ---- The Windows of a build -------------------------------------------------------------- */

/*
 * A platform is a version of its system (cs2x --platform win-7), and a program for it calls
 * the functions that version has: it does not look at run time for a function of a newer
 * Windows to use it where it is there. What differs between the versions is chosen here, when
 * the program is compiled, by the macro the emitter gives every file of a Windows program
 * (_WIN32_WINNT, CPlatformSettings in CS2X.Emitter.C): 0x0501 Windows XP, 0x0502 its x64
 * edition, 0x0600 Vista, 0x0601 Windows 7, 0x0602 Windows 8, 0x0A00 Windows 10 and 11.
 * Windows 11 is told from Windows 10 by NTDDI_VERSION (0x0A00000B).
 *
 *   CS2X_WINDOWS_HAS(0x0601)   true in a program for that Windows or a later one
 *   CS2X_WINDOWS_11            true in a program for Windows 11
 *
 * A file compiled without the macro (by hand, outside a build of CS2X) is one for the oldest
 * Windows. What is chosen so far: the count of processors (cs2x_processors.c), the registers
 * behind CONTEXT (cs2x_gc_portable_threads.c). One function is still looked up by name, in a
 * program for a Windows before 11: IsWow64Process2 (cs2x_runtime.c says why).
 */
#if defined(_WIN32_WINNT)
#define CS2X_WINDOWS_HAS(version) (_WIN32_WINNT >= (version))
#else
#define CS2X_WINDOWS_HAS(version) 0
#endif
#if defined(NTDDI_VERSION) && NTDDI_VERSION >= 0x0A00000B
#define CS2X_WINDOWS_11 1
#else
#define CS2X_WINDOWS_11 0
#endif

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

/*
 * CS2X_AGGRESSIVE_INLINING is on the static functions of generated code whose C# method has
 * [MethodImpl(MethodImplOptions.AggressiveInlining)], and nothing in C89, which has no word
 * for it.
 *
 * GCC and Clang get the "inline" of C99. It is a hint, as the attribute is in C#: the compiler
 * weighs the function as one its author wants inlined and still decides by itself. Their
 * "always inline" gained nothing over it. Visual C++ gets __forceinline, because its "inline"
 * weighs too little. Measured on a ray tracer whose inner functions have the attribute
 * (SimpleRayBench; without the word, with "inline", with the "always inline" of the compiler):
 *
 *   Clang 22.1          1.99 s   1.80 s   1.82 s
 *   Visual C++ 14.52    2.60 s   2.08 s   1.88 s
 */
#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 199901L
#if defined(_MSC_VER) && !defined(__clang__)
#define CS2X_AGGRESSIVE_INLINING __forceinline
#else
#define CS2X_AGGRESSIVE_INLINING inline
#endif
#else
#define CS2X_AGGRESSIVE_INLINING
#endif

/*
 * CS2X_LINUX: the program is for Linux itself. The compilers of the hosted platforms are not
 * meant, whatever they define: a program there has the system of its host, and nothing of
 * what this runtime uses of Linux (mmap, signals, the contexts of the C library).
 */
#if defined(__linux__) && !defined(__native_client__) && !defined(__EMSCRIPTEN__)
#define CS2X_LINUX 1
#endif

/*
 * CS2X_MACOS: the program is for macOS. Its compiler is the Clang of Apple's build tools,
 * and the system is the one under macOS, which names itself "Darwin". The runtime reads its
 * stacks and stops its threads as it does on Linux, with what macOS has for it (mmap,
 * signals, POSIX threads).
 */
#if defined(__APPLE__) && defined(__MACH__) && !defined(__EMSCRIPTEN__)
#define CS2X_MACOS 1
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
 *                            element, a call, a delegate, "throw null") raises
 *                            NullReferenceException.
 *   CS2X_BOUNDS_CHECKS       cs2x --bounds-checks. An array or string index out of range raises
 *                            IndexOutOfRangeException, and a negative length of a new array
 *                            raises OverflowException. Without it generated code addresses
 *                            array elements directly and CS2X_INDEX does not exist.
 *   CS2X_CAST_CHECKS         cs2x --cast-checks. A cast to a class the object is not an instance
 *                            of raises InvalidCastException.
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
 *   CS2X_COLLECTIONS_MEMORY  cs2x --collections memory, or a platform that decides so. Not a
 *                            check: the generic collections of the core library keep their items
 *                            in an array exactly as long as the collection, with nothing spare.
 *                            The core library is written in C# for both layouts, and nothing
 *                            of the native runtime depends on the macro.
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

/* A null check of library code written in C# failed (CS2X.NullChecks.Failed): the value of a
 * nullable value type that has none was read. */
#define cs2x_null_check_failed() CS2X_AUDIT("--null-checks")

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

/*
 * A 64-bit integer as a float (cs2x_single_of_int64, cs2x_single_of_uint64): what generated code
 * writes for that conversion, also where C# makes it without a cast. The result is the float
 * nearest to the number, and of two that are equally near the even one, as in .NET.
 *
 * It is the conversion of C but for Visual C++ before Visual Studio 2022, which rounds some
 * numbers above 2^53 twice, to a double first: Visual C++ 14.29 (Visual Studio 2019) for x64
 * where its optimizer computes the conversion of a number it knows, Visual C++ 14.16 (Visual
 * Studio 2017) for x64 at run time for an unsigned number from 2^63 up, and both for x86 at run
 * time for every such number (0x20000020000001 gave 9007199254740992 where 9007200328482816 is
 * nearest). There the conversion is a function at the end of this file. Visual C++ 14.44 and
 * 14.52 are right; no version between 14.29 and 14.44 was tried.
 */
#if defined(_MSC_VER) && !defined(__clang__) && _MSC_VER < 1930
#define CS2X_SINGLE_OF_INT64_BY_HAND 1
#else
#define cs2x_single_of_int64(value) ((cs2x_single)(value))
#define cs2x_single_of_uint64(value) ((cs2x_single)(value))
#endif

/* ---- Object model ---------------------------------------------------------------------- */

#define CS2X_TYPE_CLASS 0u
#define CS2X_TYPE_ARRAY 1u
#define CS2X_TYPE_KIND_MASK 3u
#define CS2X_TYPE_ATOMIC 4u /* instances hold no references, so the collector need not scan them */

/* Runtime type information. Every virtual table starts with one of these. */
typedef struct cs2x_type {
    const struct cs2x_type* base;
    const char* name;
    cs2x_uint32 size;        /* class: instance size. array: element size */
    cs2x_uint32 data_offset; /* array: offset of the first element */
    cs2x_uint32 flags;
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    /*
     * Where the references are: one bit per pointer-sized slot, bit (i % 32) of word (i / 32)
     * for slot i, set when the slot holds a reference. The slots of a class are counted from
     * the start of the object and cover "size" bytes; those of an array of values from the
     * start of one element. NULL when there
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
/*
 * The collector's resize function: the object, of which "old_size" bytes are in use, with room
 * for "size" bytes. It is the same object where the collector can grow or shrink it in place,
 * else another one with a copy of what the old one held; what is new in it is zero. Whether a
 * reference to an object that moved stays usable is the collector's choice (PortableGC: yes,
 * BoehmGC: no), so nothing may rely on it.
 */
void* cs2x_gc_resize(void* object, size_t old_size, size_t size);
void cs2x_gc_collect(void);
cs2x_int64 cs2x_gc_heap_size(void);
cs2x_int32 cs2x_gc_collection_count(void);

/* ---- Runtime services -------------------------------------------------------------------- */

void cs2x_runtime_init(const cs2x_type* string_type);
CS2X_NORETURN void cs2x_fatal(const char* message);

cs2x_object* cs2x_object_new(const cs2x_type* type);
cs2x_array* cs2x_array_new(const cs2x_type* type, cs2x_int32 length);
/* Array.Resize: the array with "length" elements, through the collector's resize function. It is the same array where the collector can resize it in place. */
cs2x_array* cs2x_array_resize(cs2x_array* array, cs2x_int32 length);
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

/* ---- The registers a function must preserve ------------------------------------------------ */

/*
 * Where the collector finds what running code holds by reading its stack (PortableGC with
 * register scanning, and every stack of an emulated thread that does not run), a reference
 * that is only in a register has to be on the stack first. A call leaves alone the registers
 * a function must preserve for its caller, so those are the ones that can still hold a
 * reference of a caller:
 *
 *     CS2X_HOLDS_REGISTERS static void function(void)
 *     {
 *         cs2x_registers registers;
 *         CS2X_HOLD_REGISTERS(registers);
 *         next((void*)registers);      a real call that is given the address
 *     }
 *
 * What those registers held when the function was called is then in the frame of the
 * function, for as long as that frame exists.
 *
 *   Linux, GCC and Clang   __builtin_unwind_init(): the function saves every such register
 *                          in its frame when it is entered. setjmp is of no use there: the C
 *                          library of Linux does not store the frame pointer as it is (glibc
 *                          scrambles it, with the stack pointer and the return address, so
 *                          that a jmp_buf gives no address away), and compilers use that
 *                          register like any other. A reference in it would not be found.
 *                          The registers are saved when the function is entered, so it has
 *                          to be entered where it is called: CS2X_HOLDS_REGISTERS keeps the
 *                          compiler from making it a part of its caller. As a part of a
 *                          caller it would save what the registers held when that caller
 *                          was entered, and a reference the caller has put into one since
 *                          would be saved by a function further down, where no one reads
 *                          (GCC for ARM64 keeps the registers a function saves below its
 *                          local variables, and the collector then freed an array that
 *                          Array.Resize was still copying).
 *   macOS, Clang           the same, for the same reason: the setjmp of macOS scrambles the
 *                          frame pointer, the stack pointer and the return address as well.
 *   everything else        setjmp, which stores them in a jmp_buf of the frame as they are
 *                          at that place, in whatever function that ends up in.
 */
#if (defined(CS2X_LINUX) || defined(CS2X_MACOS)) && (defined(__GNUC__) || defined(__clang__))
typedef void* cs2x_registers[1];
#define CS2X_HOLD_REGISTERS(registers) (__builtin_unwind_init(), (void)((registers)[0] = NULL))
#define CS2X_HOLDS_REGISTERS __attribute__((noinline))
#else
typedef jmp_buf cs2x_registers;
#define CS2X_HOLD_REGISTERS(registers) ((void)setjmp(registers))
#define CS2X_HOLDS_REGISTERS
#endif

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
 *
 * What a function must still have after the jump
 *
 *   The jump of an exception returns into a function in the middle of it, and C promises the
 *   value of a local the function changed after setjmp only when the local is volatile. The
 *   scalar locals of a function with a try statement are volatile (the C emitter writes them
 *   so). Its struct locals are not, and no local whose address the function takes is: a
 *   volatile object may not be used through a pointer that is not volatile, which is what a
 *   method of the struct or a "ref" parameter has, and C does not say what a compiler makes of
 *   a volatile struct that is copied or passed as a whole. Measured with Tests/Apps/TryStructs
 *   when struct locals were volatile: the optimized build of every compiler tried used values
 *   from before the try statement (GCC, Clang and MSVC on Windows, wasm-2.0, asmjs, Native Client),
 *   and pnacl-37 did not build a copy of a struct of 2, 4 or 8 bytes that is aligned to less.
 *
 *   Such locals are members of one struct of the function, "kept", or their addresses are, and
 *   every try frame of the function holds its address in the member of that name. The frame is
 *   on the chain cs2x_try_top, which any function may read, so a compiler has to take every
 *   call as one that may read or change those locals: it stores them before a call and reads
 *   them again after one, and setjmp, when it returns the second time, is such a call. No
 *   "volatile" is involved, so the locals are copied, passed and used through pointers like
 *   any other. Nothing reads the member; it is there for the compiler. (CEmitter.Kept.cs)
 */
typedef struct cs2x_frame {
    struct cs2x_frame* previous;
    void (*cleanup)(void* resource);
} cs2x_frame;

typedef struct cs2x_try_frame {
    cs2x_frame link;
    void* kept; /* the struct "kept" of the function, when it has one: see above */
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

void cs2x_console_write(cs2x_string* text);
void cs2x_console_write_line(cs2x_string* text);
void cs2x_console_error_write_line(cs2x_string* text);

void cs2x_array_copy(cs2x_array* source, cs2x_int32 source_index, cs2x_array* destination, cs2x_int32 destination_index, cs2x_int32 length);
cs2x_object* cs2x_array_clone(cs2x_array* array);

CS2X_NORETURN void cs2x_environment_exit(cs2x_int32 code);

/*
 * Environment.HasShutdownStarted: whether the host of a program that was built as a library
 * has asked it to end. CS2X_Shutdown of the library (cs2x_library.h) sets the flag, from any
 * thread, and nothing ever clears it; in a program that was built as an executable nothing
 * sets it. It is volatile so that every read is one of the memory: C89 has nothing else for
 * a flag another thread sets, and a flag that only ever goes from 0 to 1 needs no more.
 */
extern volatile int cs2x_shutdown_flag;
#define cs2x_shutdown_started() ((cs2x_bool)(cs2x_shutdown_flag != 0))

/*
 * Called by CS2X_Main of a library before it returns to its host: what the program printed is
 * written out, as it is when a program ends.
 */
void cs2x_library_returns(void);

cs2x_double cs2x_math_pow(cs2x_double value, cs2x_double power);
cs2x_double cs2x_math_sin(cs2x_double value);
cs2x_double cs2x_math_cos(cs2x_double value);

/*
 * System.MathF. With C99 or later these are the float functions of the C library (powf,
 * sinf, cosf, and sqrtf, floorf, ceilf and rintf among the small functions below), which is
 * what .NET calls: a float is computed as a float, faster than as a double, and to the same
 * digits as in .NET wherever the C library is the one .NET uses. C89 has no float functions,
 * so there each is the double function with its result made a float again. The square
 * root, the floor, the ceiling and the rounding are the same float both ways. The power,
 * the sine and the cosine can differ in their last digit, because a float function need not
 * round as the double function does.
 */
cs2x_single cs2x_mathf_pow(cs2x_single value, cs2x_single power);
cs2x_single cs2x_mathf_sin(cs2x_single value);
cs2x_single cs2x_mathf_cos(cs2x_single value);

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
cs2x_double cs2x_math_round(cs2x_double value);
cs2x_single cs2x_mathf_sqrt(cs2x_single value);
cs2x_single cs2x_mathf_floor(cs2x_single value);
cs2x_single cs2x_mathf_ceiling(cs2x_single value);
cs2x_single cs2x_mathf_round(cs2x_single value);
#if defined(CS2X_SINGLE_OF_INT64_BY_HAND)
cs2x_single cs2x_single_of_uint64(cs2x_uint64 value);
cs2x_single cs2x_single_of_int64(cs2x_int64 value);
#endif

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

/*
 * Math.Round and MathF.Round: the whole number nearest to the value, and the even one of the
 * two when the value is halfway between them. C99 has it as rint, which rounds the way the
 * processor is set to round, and nothing in a CS2X program sets that to anything but "to
 * nearest, ties to even", the way a program starts. C89 has no such function, so there it
 * is made of floor: the difference between a value and its floor is exact, so the halfway
 * case is found exactly. A value from -0.5 to -0.0 gives -0.0 both ways, as in .NET.
 */
#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 199901L
CS2X_SMALL cs2x_double cs2x_math_round(cs2x_double value) { return rint(value); }
CS2X_SMALL cs2x_single cs2x_mathf_sqrt(cs2x_single value) { return sqrtf(value); }
CS2X_SMALL cs2x_single cs2x_mathf_floor(cs2x_single value) { return floorf(value); }
CS2X_SMALL cs2x_single cs2x_mathf_ceiling(cs2x_single value) { return ceilf(value); }
CS2X_SMALL cs2x_single cs2x_mathf_round(cs2x_single value) { return rintf(value); }
#else
CS2X_SMALL cs2x_double cs2x_math_round(cs2x_double value)
{
    cs2x_double whole = floor(value);
    cs2x_double rest = value - whole;
    if (rest > 0.5 || (rest == 0.5 && floor(whole * 0.5) * 2.0 != whole)) whole += 1.0;
    return whole == 0.0 && value < 0.0 ? -0.0 : whole;
}
CS2X_SMALL cs2x_single cs2x_mathf_sqrt(cs2x_single value) { return (cs2x_single)sqrt((cs2x_double)value); }
CS2X_SMALL cs2x_single cs2x_mathf_floor(cs2x_single value) { return (cs2x_single)floor((cs2x_double)value); }
CS2X_SMALL cs2x_single cs2x_mathf_ceiling(cs2x_single value) { return (cs2x_single)ceil((cs2x_double)value); }
CS2X_SMALL cs2x_single cs2x_mathf_round(cs2x_single value) { return (cs2x_single)cs2x_math_round((cs2x_double)value); }
#endif

#if defined(CS2X_SINGLE_OF_INT64_BY_HAND)
/*
 * A 64-bit integer as a float, rounded once (see "A 64-bit integer as a float" above). A double
 * holds every number below 2^53, and a double as a float is rounded once. A larger number loses
 * its lowest 11 bits first, which are far below what a float keeps, and the lowest bit that is
 * left says whether one of them was set: that is all the rounding asks of them. Every step but
 * the last is exact, so the result is also right where the compiler computes it itself.
 */
CS2X_SMALL cs2x_single cs2x_single_of_uint64(cs2x_uint64 value)
{
    if ((value >> 53) == 0) return (cs2x_single)(cs2x_double)(cs2x_int64)value;
    return (cs2x_single)(cs2x_double)(cs2x_int64)((value >> 11) | (cs2x_uint64)((value & 0x7FFu) != 0)) * 2048.0f;
}

CS2X_SMALL cs2x_single cs2x_single_of_int64(cs2x_int64 value)
{
    return value < 0 ? -cs2x_single_of_uint64((cs2x_uint64)0 - (cs2x_uint64)value) : cs2x_single_of_uint64((cs2x_uint64)value);
}
#endif

#endif /* CS2X_SMALL */

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
/* What a program built with PortableGC tells the collector, for every file of the runtime and of the program. */
#include "cs2x_gc_portable.h"

#else /* cs2x-feature */
#endif /* cs2x-feature */
#endif /* CS2X_RUNTIME_H */
