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
 * "GetActiveProcessorCount function"). It is new in Windows 7, so a program for Windows 7 or
 * later calls it, and one for Windows XP or Vista asks GetSystemInfo, which those have: the
 * Windows of the platform decides, when the program is compiled (cs2x_runtime.h, "The Windows
 * of a build"). A program for Windows XP that runs on a later Windows gets the processors of
 * its group there, 64 at most.
 * The functions are declared by hand, as everywhere in this runtime: <windows.h> is not C89.
 */
#if CS2X_WINDOWS_HAS(0x0601)

extern unsigned long __stdcall GetActiveProcessorCount(unsigned short group);

cs2x_int32 cs2x_processor_count(void)
{
    unsigned long count = GetActiveProcessorCount(0xffff);
    return count > 0 ? (cs2x_int32)count : 1;
}

#else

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
    cs2x_processors_info info;
    memset(&info, 0, sizeof(info));
    GetSystemInfo(&info);
    return info.processors > 0 ? (cs2x_int32)info.processors : 1;
}

#endif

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
