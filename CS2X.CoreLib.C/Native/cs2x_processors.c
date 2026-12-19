/*
 * cs2x_processors.c - Environment.ProcessorCount for the CS2X C emitter. See cs2x_processors.h.
 *
 * C has no such number, so each system is asked in its own way, and a system this file does
 * not know has one processor.
 */
#include "cs2x_processors.h"

#include <string.h>

#if defined(_WIN32)

/*
 * Windows: GetActiveProcessorCount with ALL_PROCESSOR_GROUPS counts the processors of every
 * group, which is what a machine with more than 64 of them needs (Microsoft:
 * "GetActiveProcessorCount function"). It is new in Windows 7, so it is looked up by name
 * and the program still starts on Windows XP, where GetSystemInfo gives the number.
 * The functions are declared by hand, as everywhere in this runtime: <windows.h> is not C89.
 */
typedef int (__stdcall *cs2x_processors_function)(void);
extern void* __stdcall GetModuleHandleA(const char* name);
extern cs2x_processors_function __stdcall GetProcAddress(void* module, const char* name);

/* SYSTEM_INFO of <sysinfoapi.h>. */
typedef struct cs2x_processors_info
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
} cs2x_processors_info;

extern void __stdcall GetSystemInfo(cs2x_processors_info* info);

cs2x_int32 cs2x_processor_count(void)
{
    void* kernel = GetModuleHandleA("kernel32.dll");
    cs2x_processors_info info;
    if (kernel != NULL)
    {
        unsigned long (__stdcall *active)(unsigned short group) =
            (unsigned long (__stdcall *)(unsigned short))GetProcAddress(kernel, "GetActiveProcessorCount");
        if (active != NULL)
        {
            unsigned long count = active(0xffff);
            if (count > 0) return (cs2x_int32)count;
        }
    }
    memset(&info, 0, sizeof(info));
    GetSystemInfo(&info);
    return info.processors > 0 ? (cs2x_int32)info.processors : 1;
}

#elif defined(CS2X_LINUX) || defined(CS2X_MACOS) || defined(__EMSCRIPTEN__) || defined(__native_client__)

/*
 * POSIX systems, and the hosts whose C library has the same call: the processors that are
 * online (The Linux man-pages project: "sysconf(3)", _SC_NPROCESSORS_ONLN; Apple: "sysconf(3)").
 * In a browser that is what the browser says it has for the page.
 */
#include <unistd.h>

cs2x_int32 cs2x_processor_count(void)
{
#if defined(_SC_NPROCESSORS_ONLN)
    long count = sysconf(_SC_NPROCESSORS_ONLN);
    return count > 0 ? (cs2x_int32)count : 1;
#else
    return 1;
#endif
}

#else

cs2x_int32 cs2x_processor_count(void)
{
    return 1;
}

#endif
