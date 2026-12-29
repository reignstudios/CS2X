/*
 * A host for any program that was built as a library: it runs the program on a thread of its
 * own, with its own arguments, and ends with what CS2X_Main returned. So a test program prints
 * as a library what it prints as an executable.
 *
 * The thread is given a stack of 8 MB, which is what the first thread of a program has on
 * Linux and macOS: a thread a host starts has the stack the host gives it (512 KB on macOS
 * when it says nothing), and the program runs on that stack.
 */
#include <stdio.h>
#include "cs2x_library.h"

#define HOST_STACK_BYTES (8 * 1024 * 1024)

#if defined(_WIN32)
#include <windows.h>
#define HOST_THREAD_RESULT DWORD WINAPI
#else
#include <pthread.h>
#define HOST_THREAD_RESULT void*
#endif

static int count;
static char** arguments;
static int result = -1;

static HOST_THREAD_RESULT run(void* unused)
{
    (void)unused;
    result = CS2X_Main(count, arguments);
    return 0;
}

int main(int argc, char** argv)
{
    count = argc;
    arguments = argv;
#if defined(_WIN32)
    {
        HANDLE thread = CreateThread(NULL, HOST_STACK_BYTES, run, NULL, 0, NULL);
        if (thread == NULL) return 99;
        WaitForSingleObject(thread, INFINITE);
        CloseHandle(thread);
    }
#else
    {
        pthread_t thread;
        pthread_attr_t attributes;
        pthread_attr_init(&attributes);
        pthread_attr_setstacksize(&attributes, HOST_STACK_BYTES);
        if (pthread_create(&thread, &attributes, run, NULL) != 0) return 99;
        pthread_join(thread, NULL);
        pthread_attr_destroy(&attributes);
    }
#endif
    fflush(stdout);
    return result;
}
