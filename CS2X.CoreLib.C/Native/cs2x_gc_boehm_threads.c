/*
 * cs2x_gc_boehm_threads.c - BoehmGC and real threads (CS2X_THREADS_NATIVE): starting a thread.
 *
 * A collector that stops the program to look for references must know every thread: it has
 * to stop them, and it scans their stacks and registers. BoehmGC learns of a thread when the
 * thread is started through it, and forgets it when the thread's function returns. The
 * collector itself is built for threads then (GC_THREADS, THREAD_LOCAL_ALLOC: every thread
 * allocates small objects from lists of its own, without a lock); the program is built with
 * that collector by the C builder of CS2X.
 *
 * GC_beginthreadex is declared here by hand. <gc.h> only declares it when GC_THREADS is
 * defined, and then it includes <windows.h>, which is not C89 and which the generated
 * program does not include. The program's own files need nothing else of the collector's
 * thread support: GC_MALLOC and the other calls of cs2x_gc_boehm.c are the same functions.
 */
#include "cs2x_threads.h"

#if !defined(_WIN32)
#error "CS2X: starting a thread through BoehmGC is implemented for Windows only."
#endif

/* gc.h: GC_API GC_uintptr_t GC_CALL GC_beginthreadex(void*, unsigned, unsigned (__stdcall *)(void*), void*, unsigned, unsigned*); */
extern size_t GC_beginthreadex(void* security, unsigned stack_size, unsigned (__stdcall *start)(void*), void* argument, unsigned flags, unsigned* id);
extern int __stdcall CloseHandle(void* handle);

static unsigned __stdcall cs2x_gc_thread_entry(void* argument)
{
    cs2x_thread_main((cs2x_thread*)argument);
    return 0;
}

int cs2x_gc_thread_start(cs2x_thread* thread)
{
    /* Stack size 0: the default of the executable, which the system commits as the stack grows. */
    size_t handle = GC_beginthreadex(NULL, 0, cs2x_gc_thread_entry, thread, 0, NULL);
    if (handle == 0) return 0;

    /* The handle is not needed: Join waits for the thread's state, not for the thread of the system. */
    (void)CloseHandle((void*)handle);
    return 1;
}
