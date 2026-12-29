/*
 * A host of the library Tests/Libraries/Embedded that runs the program on a thread of its own
 * and ends it from its first thread with CS2X_Shutdown. With the argument "early" it asks
 * before the program has started.
 */
#include <stdio.h>
#include <string.h>
#include "cs2x_library.h"

#if defined(_WIN32)
#include <windows.h>
typedef HANDLE host_thread;
#define HOST_THREAD_RESULT DWORD WINAPI
#else
#include <pthread.h>
#include <time.h>
typedef pthread_t host_thread;
#define HOST_THREAD_RESULT void*
#endif

static int result = -1;
static int early;

static HOST_THREAD_RESULT run(void* unused)
{
    char* arguments[] = { "host", "wait", 0 };
    (void)unused;
    if (early) arguments[1] = "early";
    result = CS2X_Main(2, arguments);
    return 0;
}

int main(int argc, char** argv)
{
    host_thread thread;
    early = argc > 1 && strcmp(argv[1], "early") == 0;
    if (early) CS2X_Shutdown();
    printf("host: starts a thread for CS2X_Main\n");
    fflush(stdout);
#if defined(_WIN32)
    thread = CreateThread(NULL, 0, run, NULL, 0, NULL);
    if (!early) Sleep(500);
    CS2X_Shutdown();
    WaitForSingleObject(thread, INFINITE);
    CloseHandle(thread);
#else
    pthread_create(&thread, NULL, run, NULL);
    if (!early)
    {
        struct timespec half;
        half.tv_sec = 0;
        half.tv_nsec = 500000000;
        nanosleep(&half, NULL);
    }
    CS2X_Shutdown();
    pthread_join(thread, NULL);
#endif
    printf("host: CS2X_Main returned %d\n", result);
    return 0;
}
