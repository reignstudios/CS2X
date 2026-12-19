/*
 * cs2x_gc_none_threads.c - real threads (CS2X_THREADS_NATIVE) in the Micro runtime: starting a
 * thread of the system.
 *
 * There is no collector that has to know a thread, so this is only the call of the system. The
 * objects of the program are memory of the C library, whose calloc, realloc and free a program
 * with threads may call from every thread.
 *
 * Windows: _beginthreadex and CloseHandle are declared here by hand, because <windows.h> and
 * <process.h> are not C89 and the generated program does not include them. Every other system
 * has POSIX threads, the hosted platforms included.
 */
#include "cs2x_threads.h"

#if defined(_WIN32)

extern size_t __cdecl _beginthreadex(void* security, unsigned stack_size, unsigned (__stdcall *start)(void*), void* argument, unsigned flags, unsigned* id);
extern int __stdcall CloseHandle(void* handle);

static unsigned __stdcall cs2x_gc_thread_entry(void* argument)
{
    cs2x_thread_main((cs2x_thread*)argument);
    return 0;
}

int cs2x_gc_thread_start(cs2x_thread* thread)
{
    /* Stack size 0: the default of the executable, which the system commits as the stack grows. */
    size_t handle = _beginthreadex(NULL, 0, cs2x_gc_thread_entry, thread, 0, NULL);
    if (handle == 0) return 0;

    /* The handle is not needed: Join waits for the thread's state, not for the thread of the system. */
    (void)CloseHandle((void*)handle);
    return 1;
}

#else

#include <pthread.h>

/*
 * The stack of a thread the program starts: 8 MB on macOS, which is what the main thread of a
 * macOS program has (the system gives a thread 512 KB), and 1 MB on a hosted platform, which is
 * what a thread of a Windows program has. Linux gives a thread the size the system is set to.
 */
#if defined(CS2X_MACOS)
#define CS2X_GC_THREAD_STACK ((size_t)8 * 1024 * 1024)
#elif !defined(CS2X_LINUX)
#define CS2X_GC_THREAD_STACK ((size_t)1024 * 1024)
#endif

static void* cs2x_gc_thread_entry(void* argument)
{
    cs2x_thread_main((cs2x_thread*)argument);
    return NULL;
}

int cs2x_gc_thread_start(cs2x_thread* thread)
{
    pthread_attr_t attributes;
    pthread_t handle;
    int started;
    if (pthread_attr_init(&attributes) != 0) return 0;

    /* Nobody joins the thread of the system: Join waits for the thread's state. */
    (void)pthread_attr_setdetachstate(&attributes, PTHREAD_CREATE_DETACHED);
#if defined(CS2X_GC_THREAD_STACK)
    (void)pthread_attr_setstacksize(&attributes, CS2X_GC_THREAD_STACK);
#endif
    started = pthread_create(&handle, &attributes, cs2x_gc_thread_entry, thread) == 0;
    (void)pthread_attr_destroy(&attributes);
    return started;
}

#endif
