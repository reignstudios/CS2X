/*
 * A host of the library Tests/Libraries/Called that calls its exported methods from threads
 * of its own while the program runs on another one: four threads at once, then twenty short
 * ones, then its first thread. Some give back what the program keeps for them
 * (cs2x_thread_detach) and some simply end.
 *
 * It prints only when CS2X_Main has returned, so that what the two print is in one order.
 *
 * With the argument "fail" it calls a method that throws, from a thread of its own, and
 * does not get the call back: the program ends the process.
 */
#include <stdio.h>
#include <string.h>
#include "cs2x_library.h"

#if defined(_WIN32)
#include <windows.h>
typedef HANDLE host_thread;
#define HOST_THREAD_RESULT DWORD WINAPI
static void host_start(host_thread* thread, LPTHREAD_START_ROUTINE run, void* argument) { *thread = CreateThread(NULL, 0, run, argument, 0, NULL); }
static void host_join(host_thread thread) { WaitForSingleObject(thread, INFINITE); CloseHandle(thread); }
static void host_sleep(void) { Sleep(1); }
#else
#include <pthread.h>
#include <time.h>
typedef pthread_t host_thread;
#define HOST_THREAD_RESULT void*
static void host_start(host_thread* thread, void* (*run)(void*), void* argument) { pthread_create(thread, NULL, run, argument); }
static void host_join(host_thread thread) { pthread_join(thread, NULL); }
static void host_sleep(void)
{
    struct timespec moment;
    moment.tv_sec = 0;
    moment.tv_nsec = 1000000;
    nanosleep(&moment, NULL);
}
#endif

/* The exported methods, from their signatures in Program.cs, and the function of called_native.c. */
int called_work(int seed, int length);
int called_calls(void);
int called_thread(void);
unsigned char called_background(void);
int called_ticks(void);
int called_wait(int after);
int called_fail(int value);
int called_running(void);

#define CALLERS 4
#define CALLS 100
#define SHORT_THREADS 20
#define LENGTH 16
#define FIRST_NUMBER 0x40000000

static int result = -1;

static HOST_THREAD_RESULT run(void* unused)
{
    char* arguments[] = { "host", 0 };
    (void)unused;
    result = CS2X_Main(1, arguments);
    return 0;
}

/* What called_work returns: the values seed to seed + length - 1. */
static int expected(int seed, int length)
{
    int sum = 0;
    int i;
    for (i = 0; i < length; i++) sum += seed + i;
    return sum;
}

typedef struct caller {
    int index;
    int number;         /* the ManagedThreadId the program gave the thread */
    int wrong;
} caller;

static HOST_THREAD_RESULT call(void* argument)
{
    caller* self = (caller*)argument;
    int seed = (self->index + 1) * 1000;
    int ticks;
    int i;
    self->number = called_thread();
    if (self->number < FIRST_NUMBER) self->wrong++;
    if (!called_background()) self->wrong++;
    if (called_calls() != 0) self->wrong++;
    for (i = 0; i < CALLS; i++)
    {
        if (called_work(seed + i, LENGTH) != expected(seed + i, LENGTH)) self->wrong++;
        if (called_calls() != i + 1) self->wrong++;
        if (called_thread() != self->number) self->wrong++;
    }

    /* Waits inside the program for its own thread. */
    ticks = called_ticks();
    if (called_wait(ticks) <= ticks) self->wrong++;

    /* Every second thread gives back what the program keeps for it, and is a new thread to the program afterwards. */
    if (self->index % 2 == 1)
    {
        cs2x_thread_detach();
        cs2x_thread_detach();
        if (called_calls() != 0) self->wrong++;
        if (called_thread() == self->number) self->wrong++;
        if (self->index == 3) cs2x_thread_detach();
    }
    return 0;
}

static HOST_THREAD_RESULT call_once(void* argument)
{
    caller* self = (caller*)argument;
    int seed = 50000 + self->index;
    if (called_work(seed, LENGTH) != expected(seed, LENGTH)) self->wrong++;
    if (called_calls() != 1) self->wrong++;
    self->number = called_thread();
    if (self->index % 2 == 1) cs2x_thread_detach();
    return 0;
}

static HOST_THREAD_RESULT fail(void* unused)
{
    (void)unused;
    (void)called_fail(5);
    return 0;
}

int main(int argc, char** argv)
{
    host_thread program;
    host_thread threads[CALLERS];
    caller callers[CALLERS];
    caller once[SHORT_THREADS];
    int wrong = 0;
    int same = 0;
    int short_wrong = 0;
    int first_wrong = 0;
    int i;
    int j;

    /* A thread that has not called has nothing to give back. */
    cs2x_thread_detach();

    printf("host: starts a thread for CS2X_Main\n");
    fflush(stdout);
    host_start(&program, run, NULL);
    while (!called_running()) host_sleep();

    if (argc > 1 && strcmp(argv[1], "fail") == 0)
    {
        host_thread thread;
        host_start(&thread, fail, NULL);
        host_join(thread);
        printf("host: STILL RUNS\n");
        return 3;
    }

    for (i = 0; i < CALLERS; i++)
    {
        callers[i].index = i;
        callers[i].number = 0;
        callers[i].wrong = 0;
        host_start(&threads[i], call, &callers[i]);
    }
    for (i = 0; i < CALLERS; i++) host_join(threads[i]);
    for (i = 0; i < CALLERS; i++)
    {
        wrong += callers[i].wrong;
        for (j = 0; j < i; j++) same += callers[i].number == callers[j].number;
    }

    /* One after another: each is a new thread of the system, which may get what the one before it had. */
    for (i = 0; i < SHORT_THREADS; i++)
    {
        host_thread thread;
        once[i].index = i;
        once[i].number = 0;
        once[i].wrong = 0;
        host_start(&thread, call_once, &once[i]);
        host_join(thread);
        short_wrong += once[i].wrong;
        for (j = 0; j < i; j++) same += once[i].number == once[j].number;
        for (j = 0; j < CALLERS; j++) same += once[i].number == callers[j].number;
    }

    if (called_work(7, LENGTH) != expected(7, LENGTH)) first_wrong++;
    if (called_calls() != 1) first_wrong++;
    cs2x_thread_detach();

    CS2X_Shutdown();
    host_join(program);
    printf("host: CS2X_Main returned %d\n", result);
    printf("host: %d threads called at once, %d wrong\n", CALLERS, wrong);
    printf("host: every thread had a number %s\n", same == 0 ? "of its own" : "ANOTHER THREAD HAD");
    printf("host: %d short threads called, %d wrong\n", SHORT_THREADS, short_wrong);
    printf("host: the first thread called, %d wrong\n", first_wrong);
    return wrong + same + short_wrong + first_wrong;
}
