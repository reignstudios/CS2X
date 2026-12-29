/*
 * cs2x_runtime.c - native runtime of the CS2X C emitter. Portable C89.
 */

/* This translation unit holds the runtime: see "Small functions" in cs2x_runtime.h. */
#if !defined(CS2X_RUNTIME_SOURCE)
#define CS2X_RUNTIME_SOURCE 1
#endif
#include "cs2x_runtime.h"

#include <float.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>

static const cs2x_type* cs2x_string_type = NULL;

#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
/* With real threads every thread has its own, defined in cs2x_threads_native.c; see cs2x_runtime.h. */
#else /* cs2x-feature */
cs2x_frame* cs2x_try_top = NULL;
cs2x_object* cs2x_exception = NULL;
#endif /* cs2x-feature */

/* ---- Startup and failure ------------------------------------------------------------------ */

cs2x_double cs2x_double_nan = 0.0;
cs2x_double cs2x_double_infinity = 0.0;

#if defined(_WIN32)
/*
 * A CS2X program runs on the kind of processor it was built for and on no other (AGENTS.md,
 * "Targets and Platforms"). Where Windows can start a program made for another processor
 * (x86 on x64 and on ARM64, x64 on ARM64), that is not the machine the program was built
 * and tested for: the program says so and ends, before it does anything else. Nothing
 * makes it run there. A platform with another system gets its part here when it is added.
 *
 * The processor of the machine comes from IsWow64Process2 (Microsoft: "pNativeMachine",
 * the native architecture of the host system; Windows 10 version 1511 and later) and, on an
 * older system, from GetNativeSystemInfo (Windows XP and later; no system that old runs
 * on ARM64). The numbers are the IMAGE_FILE_MACHINE values of <winnt.h>.
 *
 * A program calls the functions the Windows of its platform has and looks for no newer one
 * at run time (cs2x_runtime.h, "The Windows of a build"). So a program for Windows 11 calls
 * IsWow64Process2, and every program calls GetNativeSystemInfo. IsWow64Process2 in a program
 * for an older Windows is the one exception, looked up by name: such a program is started
 * on a newer Windows too, an ARM64 machine with Windows 11 starts x86 and x64 programs, and
 * there GetNativeSystemInfo answers with the processor the program was made for. Without
 * the lookup a program for Windows 10 would run where this rule says it never does.
 */
#if defined(_M_IX86) || defined(__i386__)
#define CS2X_PROCESSOR 0x014c
#define CS2X_PROCESSOR_NAME "x86"
#elif defined(_M_X64) || defined(__x86_64__)
#define CS2X_PROCESSOR 0x8664
#define CS2X_PROCESSOR_NAME "x64"
#elif defined(_M_ARM64) || defined(__aarch64__)
#define CS2X_PROCESSOR 0xaa64
#define CS2X_PROCESSOR_NAME "ARM64"
#endif
#elif defined(CS2X_LINUX)
/*
 * Linux: the same rule, and the same answer for the system itself. A Linux program can be
 * started where it was not built for: a kernel for x64 starts an x86 program, and other
 * systems have a layer that starts Linux programs. The program asks what it runs on with
 * uname (The Linux man-pages project: "uname(2)"), before it does anything else:
 *
 *   sysname   the system. Anything but "Linux" is another system, and the program says so
 *             and ends. A layer that answers "Linux" for another system is not seen.
 *   machine   the processor the kernel was made for: "x86_64", "i386" to "i686", "aarch64",
 *             "riscv64".
 *   release   the version of the kernel, "6.6.36-generic". A Linux platform names the major
 *             version of the oldest kernel its programs start on (cs2x --platform
 *             linux-standard-7; CS2X_LINUX_KERNEL, which the emitter defines), as a Windows
 *             or a macOS platform names its version. Windows refuses to start a program
 *             made for a newer one itself; Linux starts it, so the program says that the
 *             kernel is older and ends.
 *
 * A kernel can be told to give a program the name of the 32-bit form of its processor
 * ("setarch": "i686" from a kernel for x64, "armv8l" from one for ARM64, "riscv" from one
 * for 64-bit RISC-V). A 64-bit program that gets that name is on its own processor, since
 * no 32-bit kernel starts it.
 *
 * The numbers are those of the Windows part above (0x5064 is IMAGE_FILE_MACHINE_RISCV64):
 * they only name the kinds here.
 */
#if defined(__i386__)
#define CS2X_PROCESSOR 0x014c
#define CS2X_PROCESSOR_NAME "x86"
#elif defined(__x86_64__)
#define CS2X_PROCESSOR 0x8664
#define CS2X_PROCESSOR_NAME "x64"
#elif defined(__aarch64__)
#define CS2X_PROCESSOR 0xaa64
#define CS2X_PROCESSOR_NAME "ARM64"
#elif defined(__riscv) && defined(__riscv_xlen) && __riscv_xlen == 64
#define CS2X_PROCESSOR 0x5064
#define CS2X_PROCESSOR_NAME "64-bit RISC-V"
#endif
#elif defined(CS2X_MACOS)
/*
 * macOS: the same rule, and the same answer for the system itself as on Linux. The program
 * asks what it runs on before it does anything else:
 *
 *   uname     sysname is the system, "Darwin" for macOS. Anything else is another system,
 *             and the program says so and ends. machine is the processor: "x86_64", "arm64".
 *   sysctl    A Mac with an ARM64 processor can start an x64 program: macOS translates it
 *             (Rosetta), and tells the program that the machine is "x86_64". Whether a
 *             program is being translated is "sysctl.proc_translated" (Apple: "About the
 *             Rosetta translation environment", "Determine whether your app is running as a
 *             translated binary"): 1 when it is, 0 when not, and no such name on a system
 *             that has no translation. A translated program is on an ARM64 machine.
 *
 *   sysctl    "kern.osproductversion" is the version of macOS, "26.7". A macOS platform
 *             names the oldest macOS its programs start on (cs2x --platform macos-27;
 *             CS2X_MACOS_VERSION, which the emitter defines), and a program started on an
 *             older one says so and ends, as a Linux program does on an older kernel. A
 *             system that does not say its version, and the "10.16" a macOS from 11 on
 *             says to a program made with tools from before it, is not judged.
 *
 * No Mac with an x64 processor starts an ARM64 program, so that one needs no question.
 */
#if defined(__x86_64__)
#define CS2X_PROCESSOR 0x8664
#define CS2X_PROCESSOR_NAME "x64"
#elif defined(__aarch64__) || defined(__arm64__)
#define CS2X_PROCESSOR 0xaa64
#define CS2X_PROCESSOR_NAME "ARM64"
#endif
#endif

#if defined(CS2X_PROCESSOR)
#if defined(_WIN32)
extern void* __stdcall GetCurrentProcess(void);
#if CS2X_WINDOWS_11
extern int __stdcall IsWow64Process2(void* process, unsigned short* process_machine, unsigned short* native_machine);
#else
typedef int (__stdcall *cs2x_system_function)(void);
extern void* __stdcall GetModuleHandleA(const char* name);
extern cs2x_system_function __stdcall GetProcAddress(void* module, const char* name);
#endif

/* SYSTEM_INFO of <sysinfoapi.h>. */
typedef struct cs2x_system_info
{
    unsigned short architecture;
    unsigned short reserved;
    unsigned long page_size;
    void* lowest_address;
    void* highest_address;
    size_t processor_mask;
    unsigned long processors;
    unsigned long processor_type;
    unsigned long granularity;
    unsigned short processor_level;
    unsigned short processor_revision;
} cs2x_system_info;

extern void __stdcall GetNativeSystemInfo(cs2x_system_info* info);

static unsigned cs2x_machine_processor(void)
{
    unsigned short process_machine = 0;
    unsigned short native_machine = 0;
    cs2x_system_info info;
#if CS2X_WINDOWS_11
    if (IsWow64Process2(GetCurrentProcess(), &process_machine, &native_machine)) return native_machine;
#else
    void* kernel = GetModuleHandleA("kernel32.dll");
    if (kernel != NULL)
    {
        int (__stdcall *machines)(void* process, unsigned short* process_machine, unsigned short* native_machine) =
            (int (__stdcall *)(void*, unsigned short*, unsigned short*))GetProcAddress(kernel, "IsWow64Process2");
        if (machines != NULL && machines(GetCurrentProcess(), &process_machine, &native_machine)) return native_machine;
    }
#endif
    memset(&info, 0, sizeof(info));
    info.architecture = 0xffff;
    GetNativeSystemInfo(&info);
    /* PROCESSOR_ARCHITECTURE_INTEL, _AMD64 and _ARM64. */
    if (info.architecture == 0) return 0x014c;
    if (info.architecture == 9) return 0x8664;
    if (info.architecture == 12) return 0xaa64;
    return 0;
}

#else /* CS2X_LINUX, CS2X_MACOS */

#include <sys/utsname.h>

#if defined(CS2X_MACOS)
#include <sys/types.h>
#include <sys/sysctl.h>
#define CS2X_SYSTEM "macOS"
#define CS2X_SYSTEM_SAYS "Darwin"
#else
#define CS2X_SYSTEM "Linux"
#define CS2X_SYSTEM_SAYS "Linux"
#endif
#define CS2X_VERSION_TEXT_OF(number) #number
#define CS2X_VERSION_TEXT(number) CS2X_VERSION_TEXT_OF(number)

static unsigned cs2x_machine_processor(void)
{
    struct utsname said;
    const char* machine;
    if (uname(&said) != 0) return CS2X_PROCESSOR;
    if (strcmp(said.sysname, CS2X_SYSTEM_SAYS) != 0)
    {
        fputs("CS2X: this program was built for " CS2X_SYSTEM " and this system is ", stderr);
        fputs(said.sysname, stderr);
        fputs(". A CS2X program runs only on the system it was built for. Build it for this system (cs2x --platform), or run it on " CS2X_SYSTEM ".\n", stderr);
        fflush(stderr);
        exit(70);
    }
#if defined(CS2X_LINUX_KERNEL)
    {
        /* "6.6.36-generic": the number in front of the first point is the major version. One that does not begin with a number is not judged. */
        const char* text = said.release;
        int major = 0;
        while (*text >= '0' && *text <= '9' && major < 10000) major = major * 10 + (*text++ - '0');
        if (text != said.release && major < CS2X_LINUX_KERNEL)
        {
            fputs("CS2X: this program was built for Linux with kernel " CS2X_VERSION_TEXT(CS2X_LINUX_KERNEL) " or later and this system has kernel ", stderr);
            fputs(said.release, stderr);
            fputs(". A CS2X program runs on the kernel version it was built for and on later ones. Build it for this kernel (cs2x --platform), or run it on a newer one.\n", stderr);
            fflush(stderr);
            exit(70);
        }
    }
#endif
    machine = said.machine;
#if defined(CS2X_MACOS) && defined(CS2X_MACOS_VERSION)
    {
        /* "26.7": the number in front of the first point is the version a platform names. */
        char version[64];
        size_t length = sizeof(version) - 1;
        if (sysctlbyname("kern.osproductversion", version, &length, NULL, 0) == 0 && length > 0)
        {
            const char* text = version;
            int major = 0;
            version[length < sizeof(version) ? length : sizeof(version) - 1] = '\0';
            while (*text >= '0' && *text <= '9' && major < 10000) major = major * 10 + (*text++ - '0');
            if (text != version && major < CS2X_MACOS_VERSION && strncmp(version, "10.16", 5) != 0)
            {
                fputs("CS2X: this program was built for macOS " CS2X_VERSION_TEXT(CS2X_MACOS_VERSION) " or later and this system has macOS ", stderr);
                fputs(version, stderr);
                fputs(". A CS2X program runs on the macOS version it was built for and on later ones. Build it for this macOS (cs2x --platform), or run it on a newer one.\n", stderr);
                fflush(stderr);
                exit(70);
            }
        }
    }
#endif
#if defined(CS2X_MACOS)
    {
        int translated = 0;
        size_t size = sizeof(translated);
        if (sysctlbyname("sysctl.proc_translated", &translated, &size, NULL, 0) == 0 && translated == 1) return 0xaa64;
    }
    if (strncmp(machine, "arm64", 5) == 0) return 0xaa64;
#endif
    if (strcmp(machine, "x86_64") == 0) return 0x8664;
    if (strncmp(machine, "aarch64", 7) == 0) return 0xaa64;
    if (machine[0] == 'i' && machine[1] >= '3' && machine[1] <= '6' && strcmp(machine + 2, "86") == 0)
    {
        return CS2X_PROCESSOR == 0x8664 ? 0x8664 : 0x014c;
    }
    if (CS2X_PROCESSOR == 0xaa64 && strncmp(machine, "armv8", 5) == 0) return 0xaa64;
    if (strcmp(machine, "riscv64") == 0) return 0x5064;
    if (CS2X_PROCESSOR == 0x5064 && strcmp(machine, "riscv") == 0) return 0x5064;
    return 0;
}

#endif

static void cs2x_require_own_processor(void)
{
    unsigned machine = cs2x_machine_processor();
    if (machine == CS2X_PROCESSOR) return;
    fputs("CS2X: this program was built for " CS2X_PROCESSOR_NAME " processors and this machine has ", stderr);
    fputs(machine == 0x014c ? "an x86" : machine == 0x8664 ? "an x64" : machine == 0xaa64 ? "an ARM64" : machine == 0x5064 ? "a 64-bit RISC-V" : "another kind of", stderr);
    fputs(" processor. A CS2X program runs only on the kind of processor it was built for. Build it for this machine (cs2x --arch), or run it on a machine with " CS2X_PROCESSOR_NAME " processors.\n", stderr);
    fflush(stderr);
    exit(70);
}
#endif

/*
 * The width of vector registers (AGENTS.md, "Vectors and SIMD").
 *
 * A program runs on the processors it was built for, and nothing asks a processor whether
 * it has the instructions of the level and the extensions of the build: the one who builds
 * names them. Two extensions are about how wide the vector registers are, which is not a
 * matter of having an instruction: a program that is wrong about the width runs, and
 * computes other numbers without a fault. So the program asks for the width before it does
 * anything else, as the programs of IL2X do.
 *
 * SVE (cs2x --simd-extension sve, and the extensions that bring it): the program is built
 * for registers of 128 bits (-msve-vector-bits=128), which is how wide a Vector<T> of ARM64
 * is. A processor can have wider ones. Linux gives a thread the width it is asked for
 * (The Linux kernel: "Scalable Vector Extension support for AArch64 Linux", PR_SVE_SET_VL):
 * every processor with SVE runs at 128 bits, a thread started later has the width of the
 * thread that starts it, and the registers of NEON keep their content. So the width is set
 * here, on the first thread. Windows has no call that sets it: there the program reads the
 * width from the processor (the instruction RDVL; the compiler, which was told the width,
 * would answer for itself) and ends where it is not 128 bits, or where Windows keeps no SVE
 * registers for a program (IsProcessorFeaturePresent, PF_ARM_SVE_INSTRUCTIONS_AVAILABLE).
 *
 * zvl256b of RISC-V (cs2x --simd-extension zvl256b): the compiler sets the length of a
 * vector of 256 bits without asking, and a processor with registers of 128 bits then
 * computes with the first half of each vector. The program reads the width of the
 * registers (the register vlenb, in bytes) and ends where it is below 256 bits.
 */
#if defined(__aarch64__) && defined(__ARM_FEATURE_SVE) && defined(CS2X_LINUX)
#include <sys/prctl.h>
#if !defined(PR_SVE_SET_VL)
#define PR_SVE_SET_VL 50
#define PR_SVE_GET_VL 51
#endif
static void cs2x_require_sve_width(void)
{
    /* The lower 16 bits are the width in bytes; an error where the processor or the system has no SVE. */
    int width = prctl(PR_SVE_GET_VL);
    if (width >= 0 && (width & 0xffff) != 16) width = prctl(PR_SVE_SET_VL, 16);
    if (width >= 0 && (width & 0xffff) == 16) return;
    fputs(width < 0
        ? "CS2X: this program was built with a SIMD extension that has SVE (cs2x --simd-extension), and this processor or system has no SVE. Build it without the extension, or run it on a machine with SVE.\n"
        : "CS2X: this program was built for SVE registers of 128 bits, and the system did not set that width.\n", stderr);
    fflush(stderr);
    exit(70);
}
#define CS2X_REQUIRE_SVE_WIDTH 1
#elif defined(__aarch64__) && defined(__ARM_FEATURE_SVE) && defined(_WIN32)
extern int __stdcall IsProcessorFeaturePresent(unsigned long feature);
static void cs2x_require_sve_width(void)
{
    size_t width = 0;
    /* PF_ARM_SVE_INSTRUCTIONS_AVAILABLE */
    if (IsProcessorFeaturePresent(46))
    {
        __asm__ volatile("rdvl %0, #1" : "=r"(width));
        if (width == 16) return;
    }
    fputs(width == 0
        ? "CS2X: this program was built with a SIMD extension that has SVE (cs2x --simd-extension), and this processor or system has no SVE. Build it without the extension, or run it on a machine with SVE.\n"
        : "CS2X: this program was built for SVE registers of 128 bits, and this processor has wider ones, which Windows cannot set to that width.\n", stderr);
    fflush(stderr);
    exit(70);
}
#define CS2X_REQUIRE_SVE_WIDTH 1
#endif

#if defined(__riscv) && defined(__riscv_zvl256b) && (defined(__GNUC__) || defined(__clang__))
static void cs2x_require_rvv_width(void)
{
    unsigned long width = 0;
    __asm__ volatile("csrr %0, vlenb" : "=r"(width));
    if (width >= 32) return;
    fprintf(stderr, "CS2X: this program was built with the SIMD extension zvl256b (cs2x --simd-extension), for vector registers of at least 256 bits, and this processor has registers of %lu bits. Build it without the extension, or run it on a machine with such registers.\n", width * 8);
    fflush(stderr);
    exit(70);
}
#define CS2X_REQUIRE_RVV_WIDTH 1
#endif

void cs2x_runtime_init(const cs2x_type* string_type)
{
    /* volatile keeps compilers from folding (and rejecting) the divisions by zero */
    volatile double zero = 0.0;
#if defined(CS2X_PROCESSOR)
    cs2x_require_own_processor();
#endif
#if defined(CS2X_REQUIRE_SVE_WIDTH)
    cs2x_require_sve_width();
#endif
#if defined(CS2X_REQUIRE_RVV_WIDTH)
    cs2x_require_rvv_width();
#endif
    cs2x_gc_init();
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    /*
     * An exception on its way to a handler is referred to by this variable alone. Where every
     * thread has its own, this is the main thread's, and the others are fields of their objects.
     */
    cs2x_gc_add_roots(&cs2x_exception, 1, sizeof(cs2x_object*));
#else /* cs2x-feature */
#endif /* cs2x-feature */
    cs2x_string_type = string_type;
    cs2x_double_nan = zero / zero;
    cs2x_double_infinity = 1.0 / zero;
}

void cs2x_fatal(const char* message)
{
    fflush(stdout);
    fprintf(stderr, "CS2X fatal error: %s\n", message);
    fflush(stderr);
    exit(70);
}

void cs2x_environment_exit(cs2x_int32 code)
{
    fflush(stdout);
    exit((int)code);
}

volatile int cs2x_shutdown_flag = 0;

void cs2x_library_returns(void)
{
    fflush(stdout);
}

#if defined(CS2X_AUDIT_CHECKS)
void cs2x_audit_check(const char* option)
{
    fflush(stdout);
    fprintf(stderr, "CS2X check failed: %s\n", option);
    fflush(stderr);
}
#endif

/* ---- Allocation --------------------------------------------------------------------------- */

static void* cs2x_alloc(const cs2x_type* type, size_t size)
{
    void* memory = (type->flags & CS2X_TYPE_ATOMIC) != 0 ? cs2x_gc_alloc_atomic(size) : cs2x_gc_alloc(size);
    if (memory == NULL) cs2x_fatal("out of memory");
    return memory;
}

cs2x_object* cs2x_object_new(const cs2x_type* type)
{
    cs2x_object* object = (cs2x_object*)cs2x_alloc(type, (size_t)type->size);
    object->type = type;
    return object;
}

cs2x_array* cs2x_array_new(const cs2x_type* type, cs2x_int32 length)
{
    cs2x_array* array;
    size_t size;
#if defined(CS2X_BOUNDS_CHECKS)
    /* .NET raises OverflowException for a negative length. Unchecked, the size below wraps. */
    if (length < 0)
    {
        CS2X_AUDIT("--bounds-checks");
        cs2x_throw_overflow();
        return NULL;
    }
#endif
    size = (size_t)type->data_offset + (size_t)type->size * (size_t)length;
    if (size < sizeof(cs2x_array)) size = sizeof(cs2x_array);
    array = (cs2x_array*)cs2x_alloc(type, size);
    array->object.type = type;
    array->length = length;
    return array;
}

/*
 * Array.Resize. .NET always makes a new array and copies; here the array is resized by the
 * collector, as realloc does, and is the same object wherever the collector has the room: then
 * every reference to it sees the new length. Where it has to move, the result is another
 * object, and a reference to the old one must not be used any more. Elements that are new are
 * zero. The length is written while the array holds that many elements: before the array
 * shrinks and after it has grown, so a collection in between reads none it does not have.
 */
cs2x_array* cs2x_array_resize(cs2x_array* array, cs2x_int32 length)
{
    const cs2x_type* type = array->object.type;
    size_t old_size = (size_t)type->data_offset + (size_t)type->size * (size_t)array->length;
    size_t size = (size_t)type->data_offset + (size_t)type->size * (size_t)length;
    cs2x_array* result;
    if (old_size < sizeof(cs2x_array)) old_size = sizeof(cs2x_array);
    if (size < sizeof(cs2x_array)) size = sizeof(cs2x_array);
    if (length < array->length) array->length = length;
    result = (cs2x_array*)cs2x_gc_resize(array, old_size, size);
    if (result == NULL) cs2x_fatal("out of memory");
    result->length = length;
    return result;
}

cs2x_delegate* cs2x_delegate_new(const cs2x_type* type, cs2x_object* target, cs2x_function method)
{
    cs2x_delegate* result = (cs2x_delegate*)cs2x_object_new(type);
    result->target = target;
    result->method = method;
    return result;
}

/* ---- Type checks -------------------------------------------------------------------------- */

cs2x_object* cs2x_cast(cs2x_object* object, const cs2x_type* type)
{
#if defined(CS2X_CAST_CHECKS)
    if (object != NULL && !cs2x_is_instance(object, type))
    {
        CS2X_AUDIT("--cast-checks");
        cs2x_throw_invalid_cast();
    }
#else
    (void)type;
#endif
    return object;
}


/* ---- Arithmetic --------------------------------------------------------------------------- */

#if defined(CS2X_ARITHMETIC_CHECKS)

static void cs2x_divide_by_zero(void)
{
    CS2X_AUDIT("--arithmetic-checks");
    cs2x_throw_divide_by_zero();
}

static void cs2x_divide_overflow(void)
{
    CS2X_AUDIT("--arithmetic-checks");
    cs2x_throw_overflow();
}

cs2x_int32 cs2x_int32_divide(cs2x_int32 left, cs2x_int32 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    if (right == -1)
    {
        if (left == -2147483647 - 1)
        {
            cs2x_divide_overflow();
            return 0;
        }
        return -left;
    }
    return left / right;
}

cs2x_int32 cs2x_int32_remainder(cs2x_int32 left, cs2x_int32 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    if (right == -1)
    {
        /* C leaves the smallest integer % -1 undefined; C# says 0. */
        if (left == -2147483647 - 1) CS2X_AUDIT("--arithmetic-checks");
        return 0;
    }
    return left % right;
}

cs2x_uint32 cs2x_uint32_divide(cs2x_uint32 left, cs2x_uint32 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    return left / right;
}

cs2x_uint32 cs2x_uint32_remainder(cs2x_uint32 left, cs2x_uint32 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    return left % right;
}

cs2x_int64 cs2x_int64_divide(cs2x_int64 left, cs2x_int64 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    if (right == -1)
    {
        if (left == CS2X_INT64(0x80000000ul, 0))
        {
            cs2x_divide_overflow();
            return 0;
        }
        return -left;
    }
    return left / right;
}

cs2x_int64 cs2x_int64_remainder(cs2x_int64 left, cs2x_int64 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    if (right == -1)
    {
        if (left == CS2X_INT64(0x80000000ul, 0)) CS2X_AUDIT("--arithmetic-checks");
        return 0;
    }
    return left % right;
}

cs2x_uint64 cs2x_uint64_divide(cs2x_uint64 left, cs2x_uint64 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    return left / right;
}

cs2x_uint64 cs2x_uint64_remainder(cs2x_uint64 left, cs2x_uint64 right)
{
    if (right == 0)
    {
        cs2x_divide_by_zero();
        return 0;
    }
    return left % right;
}

#endif /* CS2X_ARITHMETIC_CHECKS */

cs2x_double cs2x_double_remainder(cs2x_double left, cs2x_double right)
{
    return fmod(left, right);
}

/* ---- Exceptions --------------------------------------------------------------------------- */

void cs2x_throw(cs2x_object* exception)
{
    cs2x_frame* frame;
    void* resource;
#if defined(CS2X_NULL_CHECKS)
    /* "throw null" */
    if (exception == NULL)
    {
        CS2X_AUDIT("--null-checks");
        cs2x_throw_null_reference();
    }
#endif
    /*
     * Pops frames down to the innermost try statement. The resource of each using statement on
     * the way is disposed here, before the jump: the functions that hold them are still on the
     * stack. A Dispose that throws lands in this function again with its frame already popped,
     * so its exception replaces this one and goes on from the next frame, as in C#.
     */
    for (;;)
    {
        frame = cs2x_try_top;
        if (frame == NULL)
        {
            cs2x_exception = exception;
            cs2x_unhandled_exception(exception);
            fflush(stdout);
            fflush(stderr);
            exit(1);
        }
        cs2x_try_top = frame->previous;
        if (frame->cleanup == NULL) break;
        resource = ((cs2x_using_frame*)frame)->resource;
        if (resource != NULL) frame->cleanup(resource);
    }
    /* Set last: a Dispose may have caught exceptions of its own in the meantime. */
    cs2x_exception = exception;
    longjmp(((cs2x_try_frame*)frame)->buffer, 1);
}

/* ---- Strings ------------------------------------------------------------------------------ */

cs2x_string* cs2x_string_new(cs2x_int32 length)
{
    cs2x_string* text;
    /* The length is never negative here: every caller computes it from lengths it has checked,
       or (cs2x_string_from_chars, cs2x_string_from_char, cs2x_string_substring) from arguments
       that CS2X_ARGUMENT_CHECKS validates. */
    text = (cs2x_string*)cs2x_gc_alloc_atomic(sizeof(cs2x_string) + sizeof(cs2x_char) * (size_t)length);
    if (text == NULL) cs2x_fatal("out of memory");
    text->object.type = cs2x_string_type;
    text->length = length;
    return text;
}

cs2x_string* cs2x_string_from_ascii(const char* text)
{
    size_t length = strlen(text);
    size_t i;
    cs2x_string* result = cs2x_string_new((cs2x_int32)length);
    for (i = 0; i < length; i++) result->chars[i] = (cs2x_char)(unsigned char)text[i];
    return result;
}

cs2x_string* cs2x_string_from_chars(cs2x_array* chars, cs2x_int32 start, cs2x_int32 length)
{
    cs2x_string* result;
#if defined(CS2X_ARGUMENT_CHECKS)
    if (chars == NULL)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_null_reference();
        return NULL;
    }
    if (start < 0 || length < 0 || start > chars->length - length)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_index_out_of_range();
        return NULL;
    }
#endif
    result = cs2x_string_new(length);
    if (length > 0) memcpy(result->chars, ((cs2x_char_array*)chars)->items + start, sizeof(cs2x_char) * (size_t)length);
    return result;
}

cs2x_string* cs2x_string_from_char(cs2x_char value, cs2x_int32 count)
{
    cs2x_int32 i;
    cs2x_string* result;
#if defined(CS2X_ARGUMENT_CHECKS)
    if (count < 0)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_index_out_of_range();
        return NULL;
    }
#endif
    result = cs2x_string_new(count);
    for (i = 0; i < count; i++) result->chars[i] = value;
    return result;
}

cs2x_string* cs2x_string_concat(cs2x_string* left, cs2x_string* right)
{
    cs2x_int32 left_length = left != NULL ? left->length : 0;
    cs2x_int32 right_length = right != NULL ? right->length : 0;
    cs2x_string* result;
    if (right_length == 0 && left != NULL) return left;
    if (left_length == 0 && right != NULL) return right;
    result = cs2x_string_new(left_length + right_length);
    if (left_length > 0) memcpy(result->chars, left->chars, sizeof(cs2x_char) * (size_t)left_length);
    if (right_length > 0) memcpy(result->chars + left_length, right->chars, sizeof(cs2x_char) * (size_t)right_length);
    return result;
}

cs2x_string* cs2x_string_substring(cs2x_string* text, cs2x_int32 start, cs2x_int32 length)
{
    cs2x_string* result;
#if defined(CS2X_NULL_CHECKS)
    /* Generated code checks the receiver itself; this covers calls from native code. */
    if (text == NULL)
    {
        CS2X_AUDIT("--null-checks");
        cs2x_throw_null_reference();
        return NULL;
    }
#endif
#if defined(CS2X_ARGUMENT_CHECKS)
    if (start < 0 || length < 0 || start > text->length - length)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_index_out_of_range();
        return NULL;
    }
#endif
    if (start == 0 && length == text->length) return text;
    result = cs2x_string_new(length);
    if (length > 0) memcpy(result->chars, text->chars + start, sizeof(cs2x_char) * (size_t)length);
    return result;
}

cs2x_bool cs2x_string_equals(cs2x_string* left, cs2x_string* right)
{
    if (left == right) return 1;
    if (left == NULL || right == NULL) return 0;
    if (left->length != right->length) return 0;
    if (left->length == 0) return 1;
    return (cs2x_bool)(memcmp(left->chars, right->chars, sizeof(cs2x_char) * (size_t)left->length) == 0);
}


cs2x_int32 cs2x_string_get_hash_code(cs2x_string* text)
{
    cs2x_uint32 hash = 5381u;
    cs2x_int32 i;
    for (i = 0; i < text->length; i++) hash = (hash * 33u) ^ (cs2x_uint32)text->chars[i];
    return (cs2x_int32)hash;
}

/*
 * Formats a floating point value the way .NET does by default: the shortest digit string that
 * round-trips, in scientific notation when the exponent is large or very small.
 */
static cs2x_string* cs2x_real_to_string(double value, int is_single)
{
    char buffer[64];
    char digits[32];
    char output[80];
    int precision;
    int max_precision = is_single ? 9 : 17;
    int digit_limit = is_single ? 7 : 15;
    int digit_count = 0;
    int exponent;
    int scale;
    int negative;
    int position = 0;
    int i;
    const char* cursor;
    cs2x_string* result;

    if (value != value) return cs2x_string_from_ascii("NaN");
    if (value > DBL_MAX || value < -DBL_MAX)
    {
        result = cs2x_string_new(value < 0 ? 2 : 1);
        if (value < 0) result->chars[0] = (cs2x_char)'-';
        result->chars[result->length - 1] = (cs2x_char)0x221E;
        return result;
    }
    if (value == 0.0)
    {
        buffer[0] = '\0';
        sprintf(buffer, "%g", value);
        return cs2x_string_from_ascii(buffer[0] == '-' ? "-0" : "0");
    }

    for (precision = 1; precision <= max_precision; precision++)
    {
        double parsed;
        sprintf(buffer, "%.*e", precision - 1, value);
        parsed = strtod(buffer, NULL);
        if (is_single ? ((float)parsed == (float)value) : (parsed == value)) break;
    }

    negative = buffer[0] == '-';
    cursor = buffer + negative;
    while (*cursor != '\0' && *cursor != 'e' && *cursor != 'E')
    {
        if (*cursor >= '0' && *cursor <= '9' && digit_count < (int)sizeof(digits) - 1) digits[digit_count++] = *cursor;
        cursor++;
    }
    exponent = *cursor != '\0' ? atoi(cursor + 1) : 0;
    while (digit_count > 1 && digits[digit_count - 1] == '0') digit_count--;

    scale = exponent + 1;
    if (negative) output[position++] = '-';

    if (scale > (digit_count > digit_limit ? digit_count : digit_limit) || scale < -3)
    {
        int magnitude = exponent < 0 ? -exponent : exponent;
        output[position++] = digits[0];
        if (digit_count > 1)
        {
            output[position++] = '.';
            for (i = 1; i < digit_count; i++) output[position++] = digits[i];
        }
        output[position++] = 'E';
        output[position++] = exponent < 0 ? '-' : '+';
        sprintf(output + position, "%02d", magnitude);
        return cs2x_string_from_ascii(output);
    }

    if (scale <= 0)
    {
        output[position++] = '0';
        output[position++] = '.';
        for (i = 0; i < -scale; i++) output[position++] = '0';
        for (i = 0; i < digit_count; i++) output[position++] = digits[i];
    }
    else
    {
        for (i = 0; i < digit_count; i++)
        {
            if (i == scale) output[position++] = '.';
            output[position++] = digits[i];
        }
        for (i = digit_count; i < scale; i++) output[position++] = '0';
    }
    output[position] = '\0';
    return cs2x_string_from_ascii(output);
}

cs2x_string* cs2x_double_to_string(cs2x_double value)
{
    return cs2x_real_to_string(value, 0);
}

cs2x_string* cs2x_single_to_string(cs2x_single value)
{
    return cs2x_real_to_string((double)value, 1);
}

/* ---- Objects ------------------------------------------------------------------------------ */

cs2x_string* cs2x_object_get_type_name(cs2x_object* object)
{
    return cs2x_string_from_ascii(object->type->name);
}

cs2x_int32 cs2x_object_get_hash_code(cs2x_object* object)
{
    size_t address = (size_t)object;
    return (cs2x_int32)((address >> 4) * 2654435761u);
}

/* ---- Console ------------------------------------------------------------------------------ */

/* Writes UTF-16 text to a stream as UTF-8. */
static void cs2x_write_utf8(FILE* stream, cs2x_string* text)
{
    unsigned char buffer[256];
    size_t used = 0;
    cs2x_int32 i;
    if (text == NULL) return;
    for (i = 0; i < text->length; i++)
    {
        unsigned long code = text->chars[i];
        if (code >= 0xD800ul && code <= 0xDBFFul && i + 1 < text->length
            && text->chars[i + 1] >= 0xDC00u && text->chars[i + 1] <= 0xDFFFu)
        {
            code = 0x10000ul + ((code - 0xD800ul) << 10) + ((unsigned long)text->chars[i + 1] - 0xDC00ul);
            i++;
        }

        if (used + 4 > sizeof(buffer))
        {
            fwrite(buffer, 1, used, stream);
            used = 0;
        }

        if (code < 0x80ul)
        {
            buffer[used++] = (unsigned char)code;
        }
        else if (code < 0x800ul)
        {
            buffer[used++] = (unsigned char)(0xC0ul | (code >> 6));
            buffer[used++] = (unsigned char)(0x80ul | (code & 0x3Ful));
        }
        else if (code < 0x10000ul)
        {
            buffer[used++] = (unsigned char)(0xE0ul | (code >> 12));
            buffer[used++] = (unsigned char)(0x80ul | ((code >> 6) & 0x3Ful));
            buffer[used++] = (unsigned char)(0x80ul | (code & 0x3Ful));
        }
        else
        {
            buffer[used++] = (unsigned char)(0xF0ul | (code >> 18));
            buffer[used++] = (unsigned char)(0x80ul | ((code >> 12) & 0x3Ful));
            buffer[used++] = (unsigned char)(0x80ul | ((code >> 6) & 0x3Ful));
            buffer[used++] = (unsigned char)(0x80ul | (code & 0x3Ful));
        }
    }
    if (used > 0) fwrite(buffer, 1, used, stream);
}

#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
/*
 * A write is several calls of the C library. With real threads the calls of one write are made
 * under a lock, so that what two threads write does not mix within a line; .NET writes a line
 * as one piece. The lock is in cs2x_threads_native.c.
 */
void cs2x_console_enter(void);
void cs2x_console_leave(void);

void cs2x_console_write(cs2x_string* text)
{
    cs2x_console_enter();
    cs2x_write_utf8(stdout, text);
    cs2x_console_leave();
}

void cs2x_console_write_line(cs2x_string* text)
{
    cs2x_console_enter();
    cs2x_write_utf8(stdout, text);
    fputc('\n', stdout);
    cs2x_console_leave();
}

void cs2x_console_error_write_line(cs2x_string* text)
{
    cs2x_console_enter();
    fflush(stdout);
    cs2x_write_utf8(stderr, text);
    fputc('\n', stderr);
    fflush(stderr);
    cs2x_console_leave();
}
#else /* cs2x-feature */
void cs2x_console_write(cs2x_string* text)
{
    cs2x_write_utf8(stdout, text);
}

void cs2x_console_write_line(cs2x_string* text)
{
    cs2x_write_utf8(stdout, text);
    fputc('\n', stdout);
}

void cs2x_console_error_write_line(cs2x_string* text)
{
    fflush(stdout);
    cs2x_write_utf8(stderr, text);
    fputc('\n', stderr);
    fflush(stderr);
}
#endif /* cs2x-feature */

/* ---- Arrays ------------------------------------------------------------------------------- */

void cs2x_array_copy(cs2x_array* source, cs2x_int32 source_index, cs2x_array* destination, cs2x_int32 destination_index, cs2x_int32 length)
{
    const cs2x_type* type;
#if defined(CS2X_ARGUMENT_CHECKS)
    if (source == NULL || destination == NULL)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_null_reference();
        return;
    }
    if (destination->object.type != source->object.type)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_invalid_cast();
        return;
    }
    if (length < 0 || source_index < 0 || destination_index < 0
        || source_index > source->length - length || destination_index > destination->length - length)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_index_out_of_range();
        return;
    }
#endif
    type = source->object.type;
    if (length == 0) return;
    memmove(
        (char*)destination + type->data_offset + (size_t)type->size * (size_t)destination_index,
        (char*)source + type->data_offset + (size_t)type->size * (size_t)source_index,
        (size_t)type->size * (size_t)length);
}

/* Array.Clone: an array of the same type with the same memory after its header. */
cs2x_object* cs2x_array_clone(cs2x_array* array)
{
    const cs2x_type* type = array->object.type;
    cs2x_array* copy = cs2x_array_new(type, array->length);
    if (array->length > 0)
    {
        memcpy((char*)copy + type->data_offset, (char*)array + type->data_offset, (size_t)type->size * (size_t)array->length);
    }
    return (cs2x_object*)copy;
}

/* ---- Math --------------------------------------------------------------------------------- */

/* The square root, the floor, the ceiling and the rounding are small functions of cs2x_runtime.h. */
cs2x_double cs2x_math_pow(cs2x_double value, cs2x_double power) { return pow(value, power); }
cs2x_double cs2x_math_sin(cs2x_double value) { return sin(value); }
cs2x_double cs2x_math_cos(cs2x_double value) { return cos(value); }

/* System.MathF: the float functions of C99, and the double functions in C89, which has no others (cs2x_runtime.h). */
#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 199901L
cs2x_single cs2x_mathf_pow(cs2x_single value, cs2x_single power) { return powf(value, power); }
cs2x_single cs2x_mathf_sin(cs2x_single value) { return sinf(value); }
cs2x_single cs2x_mathf_cos(cs2x_single value) { return cosf(value); }
#else
cs2x_single cs2x_mathf_pow(cs2x_single value, cs2x_single power) { return (cs2x_single)pow((cs2x_double)value, (cs2x_double)power); }
cs2x_single cs2x_mathf_sin(cs2x_single value) { return (cs2x_single)sin((cs2x_double)value); }
cs2x_single cs2x_mathf_cos(cs2x_single value) { return (cs2x_single)cos((cs2x_double)value); }
#endif

/* ---- Random ------------------------------------------------------------------------------- */

#if defined(_WIN32)
extern int __stdcall QueryPerformanceCounter(cs2x_int64* count);
#endif

/*
 * The seed of a "new Random()", which is given none: a number that differs from run to run and
 * from one call to the next. It is neither secret nor evenly spread, and does not have to be:
 * the generator mixes it before use. C89 has the time in seconds and the processor time;
 * Windows has a counter that moves much faster, but not between two calls that follow each
 * other at once, so the calls are counted too. The count is not guarded: two threads that read
 * the same count have their stacks at different addresses, which are part of the seed.
 */
cs2x_int32 cs2x_random_seed(void)
{
    static cs2x_uint32 calls = 0;
    cs2x_uint32 seed = (cs2x_uint32)time(NULL);
#if defined(_WIN32)
    cs2x_int64 count = 0;
    QueryPerformanceCounter(&count);
    seed = seed * 31u + (cs2x_uint32)count;
    seed = seed * 31u + (cs2x_uint32)(count >> 32);
#else
    seed = seed * 31u + (cs2x_uint32)clock();
#endif
    seed = seed * 31u + (cs2x_uint32)(size_t)&seed;
    seed = seed * 31u + ++calls;
    return (cs2x_int32)seed;
}
