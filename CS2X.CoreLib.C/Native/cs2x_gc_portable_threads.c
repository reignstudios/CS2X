/*
 * cs2x_gc_portable_threads.c - PortableGC and real threads (CS2X_THREADS_NATIVE): starting a
 * thread, the lock of the heap, and stopping the other threads for a collection.
 *
 * Every thread of the program has a record here (cs2x_gc_thread, cs2x_gc_portable.h) from
 * before it runs until its method has returned. The record holds the thread's own free
 * cells, so that taking a cell needs no lock, and what the collector needs to find the
 * references the thread holds. Everything else of the heap is under one lock, and a
 * collection runs on the thread that found it due, with that lock held.
 *
 * Stopping the others by suspending them (Windows)
 *
 *   The collecting thread suspends every other thread and reads its registers (Microsoft:
 *   "SuspendThread", "GetThreadContext", "ResumeThread"; all are in Windows XP). A thread is
 *   stopped wherever it happens to be, and what it holds is found the way the collecting
 *   thread's own is: every word of its registers and of its stack, from the stack pointer to
 *   the cold end, that points into an object keeps that object.
 *
 *   SuspendThread only asks for the suspension; the thread may run on for a moment. Reading
 *   the registers waits until it has really stopped, which is why they are read here, before
 *   the collection begins, and not while roots are looked for.
 *
 *   All registers are read, not only the general ones: a C compiler, and memmove, move
 *   references through the vector registers. That is XMM0 to XMM15 (MMX and XMM0 to XMM7 in
 *   a 32-bit program, V0 to V31 on ARM64), which are part of CONTEXT, and where the system
 *   has them in use the upper parts of YMM and ZMM, which it hands out in an area behind
 *   CONTEXT (Microsoft: "Working with XState Context"; InitializeContext and the functions
 *   with it exist from Windows 7 SP1 on and are looked up when the program starts, so that
 *   it still starts on an older system, which never has those registers in use).
 *
 *   The registers read are the ones the thread has: the program runs on the kind of
 *   processor it was built for and on no other (cs2x_require_own_processor in
 *   cs2x_runtime.c), so nothing stands between the program and the system.
 *
 *   A thread can be stopped while it holds a lock of the C library (inside malloc or printf).
 *   So between stop and start the collector calls nothing of the C library that takes one:
 *   its own memory comes from the system (cs2x_gc_os_alloc), and before it ends the program
 *   with a message it starts the threads again.
 *
 *   A thread stopped while it takes a cell from its free list has either not taken it yet,
 *   and the cell is kept with the list, or has it in a register. Its free cells stay its own
 *   across the collection (cs2x_gc_keep_free_cells).
 *
 * Stopping the others by suspending them (Linux)
 *
 *   Linux has no call that suspends another thread and hands out its registers. What it has
 *   is a signal sent to one thread (The Linux man-pages project: "pthread_kill(3)",
 *   "sigaction(2)", "sigsuspend(2)", "sem_post(3)"): the system interrupts that thread
 *   wherever it is, puts all its registers on the thread's own stack, the vector registers
 *   with them, and calls the handler there. The handler says where the stack of the thread
 *   now ends, tells the collecting thread that this one stands still, and waits for a second
 *   signal. So a stopped thread is read like the collecting thread itself: every word of its
 *   stack from the handler's frame to the cold end, with the registers among them. Nothing
 *   names a register or a processor.
 *
 *   The collecting thread sends the first signal to every other thread and waits until
 *   each has answered; that is the point where the thread has really stopped. No thread has
 *   a stack of its own for signals, which is what puts the registers on the stack that is
 *   read.
 *
 *   What is said above of a thread that is stopped inside the C library, and of one that
 *   is stopped while it takes a cell, holds here as well: the collector's own memory is
 *   mapped (cs2x_gc_os_alloc), not taken from malloc.
 *
 *   A call of the system that a signal interrupts is made again by the system, except a
 *   sleep, which the thread runtime goes on with for the time that was left
 *   (cs2x_threads_native.c).
 *
 * Stopping the others by suspending them (macOS)
 *
 *   The same as on Linux, with the same code: a signal sent to one thread, whose handler
 *   runs on the stack of that thread with all its registers on it (Apple, the manual pages
 *   of macOS: "pthread_kill(3)", "sigaction(2)", "sigsuspend(2)", "sem_post(2)"). Three
 *   things macOS has differently:
 *
 *     the signals     macOS has no signals without a meaning (no real-time signals), so the
 *                     two are the ones it leaves to a program, SIGUSR1 and SIGUSR2.
 *     the semaphore   macOS has no semaphore without a name (sem_init fails there), so the
 *                     one that counts the stopped threads is made with a name and the name
 *                     is taken away at once: no other program ever sees it.
 *     the stack       macOS gives a thread a stack of 512 KB where the main thread has
 *                     8 MB. A thread a program starts gets 8 MB as well, so that what runs
 *                     in Main runs in a thread; only the pages it touches use memory.
 *
 * Stopping the others by asking them (CS2X_GC_COOPERATIVE: every hosted platform)
 *
 *   Where the system cannot suspend a thread and hand out its registers, no thread is
 *   suspended: the collecting thread asks the others to stop and waits until each has come
 *   to a poll or is in a wait, where it stays until the collection is over.
 *   cs2x_gc_portable.h, "Real threads that stop when they are asked", has the rules. What
 *   a stopped thread holds is in its chain of frames (CS2X_SHADOW_STACK, WebAssembly) or
 *   on its stack, where it has stored its registers before it stopped (Native Client).
 *   Nothing of the above applies then: no register is read from outside, and a thread
 *   never stands still inside the C library. The threads are POSIX threads.
 *
 * The functions of Windows are declared by hand: <windows.h> is not C89, and the generated
 * program does not include it. The size of the registers of a thread, and where the stack
 * pointer is among them, are those of the CONTEXT structure of each processor (<winnt.h>).
 */
#include "cs2x_threads.h"

#include <stdlib.h>
#include <string.h>

CS2X_THREAD_LOCAL cs2x_gc_thread* cs2x_gc_self = NULL;
cs2x_gc_thread cs2x_gc_main_thread;

/* The threads that have a record; the main thread is the last. Guarded by the lock. */
static cs2x_gc_thread* cs2x_gc_threads = NULL;

#if defined(CS2X_GC_COOPERATIVE) /* cs2x-feature: threads-cooperative */
/* ---- Stopping the others by asking them (POSIX threads) ----------------------------------------- */

#include <pthread.h>
#include <sched.h>
#include <time.h>
#if !defined(CS2X_SHADOW_STACK)
#include <setjmp.h>
#endif

/* The stack of a thread the program starts: 1 MB, which is what a thread of a Windows program has. */
#define CS2X_GC_THREAD_STACK ((size_t)1024 * 1024)

static pthread_mutex_t cs2x_gc_mutex = PTHREAD_MUTEX_INITIALIZER;

/* See "Real threads that stop when they are asked" in cs2x_gc_portable.h. Written by the thread that collects, with the lock held. */
cs2x_int32 volatile cs2x_gc_stop_wanted = 0;

typedef unsigned long (*cs2x_gc_wait_function)(void* argument, unsigned long time);

/*
 * A thread is "safe" while it neither touches the heap nor changes what it holds: the
 * collector may then run. The thread says so, makes its wait, and takes it back.
 *
 * Saying it and taking it back: the collector writes cs2x_gc_stop_wanted and then reads
 * "safe"; this writes "safe" and then reads cs2x_gc_stop_wanted. Taking it back is an
 * exchange, which is complete before the read that follows it, so at least one of the two
 * sees what the other wrote: either the collector waits for this thread, or this thread
 * waits for the collector. It waits for the lock of the heap, which the collector holds
 * from before it asks the threads to stop until it has finished; so a thread that has the
 * lock knows that no collection is going on.
 *
 * Where the collector reads stacks, what this thread holds is on its stack from the local
 * variable of this function to the cold end: the callers' frames, and in the frame of the
 * caller the registers a function must preserve ("registers", which is why it is passed).
 * The thread waits for the collector here, in this frame, and not after it has returned: a
 * collector that saw it safe may be reading that part of the stack, and nothing of it
 * changes before this returns.
 */
static unsigned long cs2x_gc_safe_wait(cs2x_gc_wait_function wait, void* argument, unsigned long time, void* registers)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    unsigned long result;
#if !defined(CS2X_SHADOW_STACK)
    volatile char here = 0;
    self->stack_hot = (char*)((size_t)&here & ~(sizeof(void*) - 1));
#endif
    (void)registers;
    cs2x_volatile_write_32(&self->safe, 1);
    result = wait(argument, time);
    (void)cs2x_interlocked_exchange_32(&self->safe, 0);
    while (cs2x_gc_stop_wanted != 0)
    {
        cs2x_volatile_write_32(&self->safe, 1);
        (void)pthread_mutex_lock(&cs2x_gc_mutex);
        (void)cs2x_interlocked_exchange_32(&self->safe, 0);
        (void)pthread_mutex_unlock(&cs2x_gc_mutex);
    }
    return result;
}

#if defined(CS2X_SHADOW_STACK)

#define cs2x_gc_safe(wait, argument, time) cs2x_gc_safe_wait((wait), (argument), (time), NULL)

#else

/* Called through a pointer, so that it is a real call: its frame, and the end of the stack it names, lie below the registers. */
static unsigned long (* volatile cs2x_gc_safe_wait_call)(cs2x_gc_wait_function, void*, unsigned long, void*) = cs2x_gc_safe_wait;

CS2X_HOLDS_REGISTERS static unsigned long cs2x_gc_safe(cs2x_gc_wait_function wait, void* argument, unsigned long time)
{
    /* The registers a function must preserve, which may hold references of the callers, go into this frame (cs2x_runtime.h). */
    cs2x_registers registers;
    CS2X_HOLD_REGISTERS(registers);
    return cs2x_gc_safe_wait_call(wait, argument, time, (void*)registers);
}

#endif

static unsigned long cs2x_gc_wait_for_lock(void* unused, unsigned long time)
{
    (void)unused;
    (void)time;
    (void)pthread_mutex_lock(&cs2x_gc_mutex);
    return 0;
}

unsigned long cs2x_gc_wait(unsigned long (*wait)(void* argument, unsigned long time), void* argument, unsigned long time)
{
    return cs2x_gc_safe(wait, argument, time);
}

/* A poll found that a collection wants this thread to stop: it stops until the collection is over. */
void cs2x_gc_safepoint(void)
{
    (void)cs2x_gc_safe(cs2x_gc_wait_for_lock, NULL, 0);
    (void)pthread_mutex_unlock(&cs2x_gc_mutex);
}

/* A lock that is free is taken as it is. One that is held may be held by a collection, which must not wait for this thread. */
void cs2x_gc_lock(void)
{
    if (pthread_mutex_trylock(&cs2x_gc_mutex) != 0) (void)cs2x_gc_safe(cs2x_gc_wait_for_lock, NULL, 0);
}

void cs2x_gc_unlock(void)
{
    (void)pthread_mutex_unlock(&cs2x_gc_mutex);
}

void cs2x_gc_world_stop(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    unsigned long turns = 0;
    (void)cs2x_interlocked_exchange_32(&cs2x_gc_stop_wanted, 1);
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        if (thread == self) continue;

        /*
         * A thread that runs comes to a poll within about a thousand rounds of a loop, so the
         * wait is short and spent here; one that takes long (it is in a call of the system
         * that is no wait of the thread runtime) is slept for.
         */
        while (cs2x_volatile_read_32(&thread->safe) == 0)
        {
            if (++turns < 20000)
            {
                (void)sched_yield();
            }
            else
            {
                struct timespec moment;
                moment.tv_sec = 0;
                moment.tv_nsec = 1000000;
                (void)nanosleep(&moment, NULL);
            }
        }
    }
}

void cs2x_gc_world_roots(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        cs2x_gc_mark_object(thread->object);
        cs2x_gc_keep_free_cells(thread);

        /* What this thread holds is looked at by the collection itself. A thread that has not begun holds nothing. */
        if (thread == self) continue;
#if defined(CS2X_SHADOW_STACK)
        if (thread->shadow_top != NULL) cs2x_gc_scan_shadow(*(cs2x_shadow_frame**)thread->shadow_top);
#else
        {
            char* hot = thread->stack_hot;
            if (hot != NULL && hot < thread->stack_cold) cs2x_gc_mark_words(hot, thread->stack_cold);
        }
#endif
    }
}

void cs2x_gc_world_start(void)
{
    cs2x_volatile_write_32(&cs2x_gc_stop_wanted, 0);
}

/* On the main thread, before anything is allocated. */
void cs2x_gc_threads_init(void)
{
    memset(&cs2x_gc_main_thread, 0, sizeof(cs2x_gc_main_thread));
#if defined(CS2X_SHADOW_STACK)
    cs2x_gc_main_thread.shadow_top = &cs2x_shadow_top;
#endif
    cs2x_gc_threads = &cs2x_gc_main_thread;
    cs2x_gc_self = &cs2x_gc_main_thread;
}

/* ---- Starting a thread ------------------------------------------------------------------------- */

static void cs2x_gc_thread_run(cs2x_gc_thread* self)
{
    cs2x_gc_thread** link;

    /* It was safe until here, so a collection that is going on has not waited for it: this thread waits for that one. */
    (void)cs2x_interlocked_exchange_32(&self->safe, 0);
    if (cs2x_gc_stop_wanted != 0) cs2x_gc_safepoint();

    cs2x_thread_main(self->object);

    /* The thread holds nothing any more. What is left in its free lists is found unused by the next collection. */
    cs2x_gc_lock();
    link = &cs2x_gc_threads;
    while (*link != self) link = &(*link)->next;
    *link = self->next;
    cs2x_gc_unlock();
    free(self);
}

/* Called through a pointer, so that it is a real call: everything the thread holds lies below the frame of its entry. */
static void (* volatile cs2x_gc_thread_run_call)(cs2x_gc_thread*) = cs2x_gc_thread_run;

static void* cs2x_gc_thread_entry(void* argument)
{
    cs2x_gc_thread* self = (cs2x_gc_thread*)argument;
#if defined(CS2X_SHADOW_STACK)
    cs2x_gc_self = self;
    self->shadow_top = &cs2x_shadow_top;
#else
    /* Nothing tells where the stack of a thread ends, and nothing above this frame is the program's. */
    volatile char here = 0;
    cs2x_gc_self = self;
    self->stack_cold = (char*)(((size_t)&here + sizeof(void*)) & ~(sizeof(void*) - 1));
#endif
    cs2x_gc_thread_run_call(self);
    return NULL;
}

int cs2x_gc_thread_start(cs2x_thread* thread)
{
    cs2x_gc_thread* record = (cs2x_gc_thread*)calloc(1, sizeof(cs2x_gc_thread));
    cs2x_gc_thread** link;
    pthread_attr_t attributes;
    pthread_t handle;
    int started;
    if (record == NULL) return 0;
    record->object = thread;

    /* A thread that has not run yet holds nothing: the collector does not wait for it. */
    record->safe = 1;

    /* Its record is in the list before it runs: from its first instruction on, a collection knows it. */
    cs2x_gc_lock();
    record->next = cs2x_gc_threads;
    cs2x_gc_threads = record;
    cs2x_gc_unlock();

    /* Nobody joins the thread of the system: Thread.Join waits for the state of the Thread object. */
    started = pthread_attr_init(&attributes) == 0;
    if (started)
    {
        (void)pthread_attr_setstacksize(&attributes, CS2X_GC_THREAD_STACK);
        (void)pthread_attr_setdetachstate(&attributes, PTHREAD_CREATE_DETACHED);
        started = pthread_create(&handle, &attributes, cs2x_gc_thread_entry, record) == 0;
        (void)pthread_attr_destroy(&attributes);
    }
    if (!started)
    {
        cs2x_gc_lock();
        link = &cs2x_gc_threads;
        while (*link != record) link = &(*link)->next;
        *link = record->next;
        cs2x_gc_unlock();
        free(record);
        return 0;
    }
    return 1;
}

#else /* cs2x-feature */
#if defined(_WIN32)
/* ---- Stopping the others by suspending them (Windows) ------------------------------------------- */

extern size_t __cdecl _beginthreadex(void* security, unsigned stack_size, unsigned (__stdcall *start)(void*), void* argument, unsigned flags, unsigned* id);
extern int __stdcall CloseHandle(void* handle);
extern void __stdcall Sleep(unsigned long milliseconds);
extern int __stdcall SwitchToThread(void);
extern unsigned long __stdcall SuspendThread(void* thread);
extern unsigned long __stdcall ResumeThread(void* thread);
extern int __stdcall GetThreadContext(void* thread, void* context);
extern void* __stdcall GetCurrentProcess(void);
extern void* __stdcall GetCurrentThread(void);
extern int __stdcall DuplicateHandle(void* source_process, void* source, void* target_process, void** target, unsigned long access, int inherit, unsigned long options);
extern void __stdcall InitializeCriticalSection(void* section);
extern void __stdcall EnterCriticalSection(void* section);
extern void __stdcall LeaveCriticalSection(void* section);
extern void* __stdcall GetModuleHandleA(const char* name);

/* FARPROC: a function of the system that was looked up by name, to be cast to its real type. */
typedef int (__stdcall *cs2x_gc_system_function)(void);
extern cs2x_gc_system_function __stdcall GetProcAddress(void* module, const char* name);

#define CS2X_GC_CREATE_SUSPENDED 0x4u
#define CS2X_GC_DUPLICATE_SAME_ACCESS 0x2ul
#define CS2X_GC_SUSPEND_FAILED ((unsigned long)-1)

/* A CRITICAL_SECTION: 40 bytes where pointers have 8, 24 where they have 4. */
static void* cs2x_gc_section[6];

/*
 * CONTEXT: its size, where its ContextFlags and the stack pointer are, and the flags that
 * ask for the registers. The structure must be aligned to 16 bytes.
 *
 *   CS2X_GC_CONTEXT_FLAGS    control, integer and vector registers
 *   CS2X_GC_CONTEXT_PLAIN    control and integer registers: what is asked for when the
 *                            system refuses the above (a processor without those registers)
 *   CS2X_GC_CONTEXT_XSTATE   the area behind CONTEXT, with the upper parts of YMM and ZMM
 */
#if defined(_M_X64) || defined(__x86_64__)
#define CS2X_GC_CONTEXT_SIZE 1232
#define CS2X_GC_CONTEXT_FLAGS_AT 0x30
#define CS2X_GC_CONTEXT_FLAGS 0x0010000Bul /* CONTEXT_CONTROL | CONTEXT_INTEGER | CONTEXT_FLOATING_POINT */
#define CS2X_GC_CONTEXT_PLAIN 0x00100003ul
#define CS2X_GC_CONTEXT_XSTATE 0x00100040ul
#define CS2X_GC_CONTEXT_SP_AT 0x98
#elif defined(_M_IX86) || defined(__i386__)
#define CS2X_GC_CONTEXT_SIZE 716
#define CS2X_GC_CONTEXT_FLAGS_AT 0
#define CS2X_GC_CONTEXT_FLAGS 0x00010023ul /* CONTEXT_CONTROL | CONTEXT_INTEGER | CONTEXT_EXTENDED_REGISTERS */
#define CS2X_GC_CONTEXT_PLAIN 0x00010003ul
#define CS2X_GC_CONTEXT_XSTATE 0x00010040ul
#define CS2X_GC_CONTEXT_SP_AT 0xC4

#elif defined(_M_ARM64) || defined(__aarch64__)
#define CS2X_GC_CONTEXT_SIZE 912
#define CS2X_GC_CONTEXT_FLAGS_AT 0
#define CS2X_GC_CONTEXT_FLAGS 0x00400007ul /* CONTEXT_CONTROL | CONTEXT_INTEGER | CONTEXT_FLOATING_POINT */
#define CS2X_GC_CONTEXT_PLAIN 0x00400003ul
#define CS2X_GC_CONTEXT_SP_AT 0x100
#else
#error "CS2X: PortableGC does not know the registers of a thread on this processor. The emitter builds a program for such a platform with a shadow stack (CS2X_SHADOW_STACK)."
#endif
#define CS2X_GC_CONTEXT_ALIGN 16

/* The features of the area behind CONTEXT that can hold a reference: AVX (the upper half of YMM0 to YMM15) and AVX-512 (ZMM). */
#define CS2X_GC_FEATURES CS2X_UINT64(0, 0xE4ul)
#define CS2X_GC_FEATURE_FIRST 2
#define CS2X_GC_FEATURE_LAST 7


/* ---- The registers of a thread ------------------------------------------------------------------ */

/* What is asked for (ContextFlags), and the bytes of memory one thread's registers need. */
static unsigned long cs2x_gc_context_flags = CS2X_GC_CONTEXT_FLAGS;
static unsigned long cs2x_gc_context_memory = CS2X_GC_CONTEXT_SIZE + CS2X_GC_CONTEXT_ALIGN;

/* The features of the area behind CONTEXT that are asked for; 0: there is no such area. */
static cs2x_uint64 cs2x_gc_features = 0;

/* InitializeContext, SetXStateFeaturesMask, GetXStateFeaturesMask, LocateXStateFeature. */
static int (__stdcall *cs2x_gc_initialize_context)(void* memory, unsigned long flags, void** context, unsigned long* length) = NULL;
static int (__stdcall *cs2x_gc_set_features)(void* context, cs2x_uint64 features) = NULL;
static int (__stdcall *cs2x_gc_get_features)(void* context, cs2x_uint64* features) = NULL;
static void* (__stdcall *cs2x_gc_locate_feature)(void* context, unsigned long feature, unsigned long* length) = NULL;


/* Makes a CONTEXT in memory of cs2x_gc_context_memory bytes; NULL when the system refuses. */
static void* cs2x_gc_context_in(char* memory)
{
    if (cs2x_gc_features != 0)
    {
        void* context = NULL;
        unsigned long length = cs2x_gc_context_memory;
        if (!cs2x_gc_initialize_context(memory, cs2x_gc_context_flags, &context, &length)) return NULL;
        return context;
    }
    return memory + (CS2X_GC_CONTEXT_ALIGN - ((size_t)memory & (CS2X_GC_CONTEXT_ALIGN - 1))) % CS2X_GC_CONTEXT_ALIGN;
}

/* Reads the registers of a thread that is suspended. */
static int cs2x_gc_context_read(void* thread, void* context)
{
    *(unsigned long*)((char*)context + CS2X_GC_CONTEXT_FLAGS_AT) = cs2x_gc_context_flags;

    /* The system writes there which features the thread had in use; asked for anew every time. */
    if (cs2x_gc_features != 0 && !cs2x_gc_set_features(context, cs2x_gc_features)) return 0;
    return GetThreadContext(thread, context);
}

/* Every word of the registers that were read. */
static void cs2x_gc_context_roots(char* context)
{
    cs2x_gc_mark_words(context, context + CS2X_GC_CONTEXT_SIZE);
    if (cs2x_gc_features != 0)
    {
        /* Only what the thread had in use was written: the rest of the area is not looked at. */
        cs2x_uint64 used = 0;
        unsigned long feature;
        if (!cs2x_gc_get_features(context, &used)) return;
        for (feature = CS2X_GC_FEATURE_FIRST; feature <= CS2X_GC_FEATURE_LAST; feature++)
        {
            unsigned long length = 0;
            char* registers;
            if (((used & cs2x_gc_features) >> feature & 1) == 0) continue;
            registers = (char*)cs2x_gc_locate_feature(context, feature, &length);
            if (registers == NULL) continue;

            /* Vector registers are at multiples of 16 bytes, so every word of them is at a multiple of the size of a pointer. */
            if (((size_t)registers & (sizeof(void*) - 1)) == 0) cs2x_gc_mark_words(registers, registers + length);
        }
    }
}

/*
 * Finds out, once, what can be asked for. The registers of the calling thread are read for
 * it: the system does that without stopping it (what it hands out is then of no use, and
 * not used).
 */
static void cs2x_gc_context_init(void)
{
    void* kernel = GetModuleHandleA("kernel32.dll");
    void* self = GetCurrentThread();
    char* memory;
    void* context;

    if (kernel != NULL)
    {
        cs2x_uint64 (__stdcall *enabled)(void) = (cs2x_uint64 (__stdcall *)(void))GetProcAddress(kernel, "GetEnabledXStateFeatures");

#if defined(CS2X_GC_CONTEXT_XSTATE)
        cs2x_gc_initialize_context = (int (__stdcall *)(void*, unsigned long, void**, unsigned long*))GetProcAddress(kernel, "InitializeContext");
        cs2x_gc_set_features = (int (__stdcall *)(void*, cs2x_uint64))GetProcAddress(kernel, "SetXStateFeaturesMask");
        cs2x_gc_get_features = (int (__stdcall *)(void*, cs2x_uint64*))GetProcAddress(kernel, "GetXStateFeaturesMask");
        cs2x_gc_locate_feature = (void* (__stdcall *)(void*, unsigned long, unsigned long*))GetProcAddress(kernel, "LocateXStateFeature");
        if (enabled != NULL && cs2x_gc_initialize_context != NULL && cs2x_gc_set_features != NULL && cs2x_gc_get_features != NULL && cs2x_gc_locate_feature != NULL)
        {
            cs2x_uint64 features = enabled() & CS2X_GC_FEATURES;
            unsigned long length = 0;

            /* Asked without memory, it tells how much it needs. */
            (void)cs2x_gc_initialize_context(NULL, CS2X_GC_CONTEXT_FLAGS | CS2X_GC_CONTEXT_XSTATE, NULL, &length);
            if (features != 0 && length != 0)
            {
                cs2x_gc_features = features;
                cs2x_gc_context_flags = CS2X_GC_CONTEXT_FLAGS | CS2X_GC_CONTEXT_XSTATE;
                cs2x_gc_context_memory = length;
            }
        }
#else
        (void)enabled;
#endif
    }

    /* Step down until the system reads the registers that way: without the area behind CONTEXT, then without the vector registers. */
    for (;;)
    {
        memory = (char*)calloc(1, cs2x_gc_context_memory);
        if (memory == NULL) cs2x_fatal("out of memory");
        context = cs2x_gc_context_in(memory);
        if (context != NULL && cs2x_gc_context_read(self, context)) break;
        free(memory);
        if (cs2x_gc_features != 0)
        {
            cs2x_gc_features = 0;
            cs2x_gc_context_flags = CS2X_GC_CONTEXT_FLAGS;
            cs2x_gc_context_memory = CS2X_GC_CONTEXT_SIZE + CS2X_GC_CONTEXT_ALIGN;
        }
        else if (cs2x_gc_context_flags != CS2X_GC_CONTEXT_PLAIN)
        {
            cs2x_gc_context_flags = CS2X_GC_CONTEXT_PLAIN;
        }
        else
        {
            cs2x_fatal("the garbage collector cannot read the registers of a thread");
        }
    }
    cs2x_gc_main_thread.context = context;
}

void cs2x_gc_lock(void)
{
    EnterCriticalSection(cs2x_gc_section);
}

/* What is kept behind the record of a thread: its registers, while it is stopped. */
#define CS2X_GC_THREAD_MEMORY cs2x_gc_context_memory

static void cs2x_gc_stopping_init(void)
{
    cs2x_gc_context_init();
}

static int cs2x_gc_thread_prepare(cs2x_gc_thread* record, char* memory)
{
    record->context = cs2x_gc_context_in(memory);
    return record->context != NULL;
}

/* On the new thread, before it runs anything of the program. */
static void cs2x_gc_thread_begin(cs2x_gc_thread* self)
{
    self->stack_cold = cs2x_gc_find_stack_cold();
}

/* Lets the threads that were stopped so far run again. */
static void cs2x_gc_resume_stopped(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        if (thread != self && thread->stopped)
        {
            thread->stopped = 0;
            (void)ResumeThread(thread->handle);
        }
    }
}

/* Stops every other thread and reads its registers. */
void cs2x_gc_world_stop(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        if (thread == self) continue;
        if (SuspendThread(thread->handle) != CS2X_GC_SUSPEND_FAILED)
        {
            thread->stopped = 1;
            if (cs2x_gc_context_read(thread->handle, thread->context)) continue;
        }

        /* The system refused. Nothing can be collected then; the threads run again for the message. */
        cs2x_gc_resume_stopped();
        cs2x_fatal("the garbage collector cannot stop a thread and read its registers");
    }
}

void cs2x_gc_world_roots(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        cs2x_gc_mark_object(thread->object);
        cs2x_gc_keep_free_cells(thread);
        if (thread == self || !thread->stopped) continue;

        cs2x_gc_context_roots((char*)thread->context);

        /* A thread that has not found the cold end of its stack yet has nothing on it. */
        if (thread->stack_cold != NULL)
        {
            size_t hot = *(size_t*)((char*)thread->context + CS2X_GC_CONTEXT_SP_AT) & ~(sizeof(void*) - 1);
            if (hot < (size_t)thread->stack_cold) cs2x_gc_mark_words((void*)hot, thread->stack_cold);
        }
    }
}

void cs2x_gc_world_start(void)
{
    cs2x_gc_resume_stopped();
}

void cs2x_gc_unlock(void)
{
    LeaveCriticalSection(cs2x_gc_section);
}

/* On the main thread, before anything is allocated. */
void cs2x_gc_threads_init(void)
{
    void* process = GetCurrentProcess();
    InitializeCriticalSection(cs2x_gc_section);
    memset(&cs2x_gc_main_thread, 0, sizeof(cs2x_gc_main_thread));
    cs2x_gc_stopping_init();

    /* GetCurrentThread names the calling thread, whichever thread calls: another thread needs a handle of this one. */
    if (!DuplicateHandle(process, GetCurrentThread(), process, &cs2x_gc_main_thread.handle, 0, 0, CS2X_GC_DUPLICATE_SAME_ACCESS))
    {
        cs2x_fatal("the garbage collector cannot get a handle of the main thread");
    }
    cs2x_gc_threads = &cs2x_gc_main_thread;
    cs2x_gc_self = &cs2x_gc_main_thread;
}

/* ---- Starting a thread ------------------------------------------------------------------------- */

static unsigned __stdcall cs2x_gc_thread_entry(void* argument)
{
    cs2x_gc_thread* self = (cs2x_gc_thread*)argument;
    cs2x_gc_thread** link;
    cs2x_gc_self = self;
    cs2x_gc_thread_begin(self);

    cs2x_thread_main(self->object);

    /* The thread holds nothing any more. What is left in its free lists is found unused by the next collection. */
    cs2x_gc_lock();
    link = &cs2x_gc_threads;
    while (*link != self) link = &(*link)->next;
    *link = self->next;
    cs2x_gc_unlock();
    (void)CloseHandle(self->handle);
    free(self);
    return 0;
}

int cs2x_gc_thread_start(cs2x_thread* thread)
{
    char* memory = (char*)calloc(1, sizeof(cs2x_gc_thread) + CS2X_GC_THREAD_MEMORY);
    cs2x_gc_thread* record = (cs2x_gc_thread*)memory;
    size_t handle;
    if (memory == NULL) return 0;
    record->object = thread;
    if (!cs2x_gc_thread_prepare(record, memory + sizeof(cs2x_gc_thread)))
    {
        free(memory);
        return 0;
    }

    /*
     * It does not run before its record is in the list: from its first instruction on, a
     * collection stops it and looks at what it holds. Stack size 0: the default of the
     * executable, which the system commits as the stack grows.
     */
    handle = _beginthreadex(NULL, 0, cs2x_gc_thread_entry, record, CS2X_GC_CREATE_SUSPENDED, NULL);
    if (handle == 0)
    {
        free(memory);
        return 0;
    }
    record->handle = (void*)handle;
    cs2x_gc_lock();
    record->next = cs2x_gc_threads;
    cs2x_gc_threads = record;
    cs2x_gc_unlock();
    (void)ResumeThread(record->handle);
    return 1;
}

#elif defined(CS2X_LINUX) || defined(CS2X_MACOS)
/* ---- Stopping the others by suspending them (Linux, macOS) -------------------------------------- */

#include <errno.h>
#include <pthread.h>
#include <semaphore.h>
#include <signal.h>

#if defined(CS2X_MACOS)
#include <fcntl.h>
#include <stdio.h>
#include <unistd.h>

/*
 * macOS: the two signals the system leaves to a program (Apple: "signal(3)", SIGUSR1 and
 * SIGUSR2, "User defined signal 1" and "2"). It has no real-time signals. A CS2X program has
 * no other use for a signal.
 */
#define CS2X_GC_SIGNAL_STOP SIGUSR1
#define CS2X_GC_SIGNAL_START SIGUSR2

/* The stack of a thread the program starts: 8 MB, which is what the main thread of a macOS program has. */
#define CS2X_GC_THREAD_STACK ((size_t)8 * 1024 * 1024)

/* Counts the threads that have stopped and that the collecting thread has not counted yet. */
static sem_t* cs2x_gc_stopped_semaphore = NULL;
#define CS2X_GC_STOPPED cs2x_gc_stopped_semaphore

/*
 * A semaphore of macOS has a name (Apple: "sem_open(2)"; sem_init is not implemented there).
 * The name holds the number of the process, so no two programs that run ask for the same,
 * and it is taken away as soon as the semaphore exists (sem_unlink): the semaphore lives
 * as long as the program has it open. A name a program left behind that ended between the
 * two calls is passed over.
 */
static int cs2x_gc_stopped_init(void)
{
    char name[32];
    int attempt;
    for (attempt = 0; attempt < 64; attempt++)
    {
        sprintf(name, "/cs2x-%ld-%d", (long)getpid(), attempt);
        cs2x_gc_stopped_semaphore = sem_open(name, O_CREAT | O_EXCL, 0600, 0);
        if (cs2x_gc_stopped_semaphore != SEM_FAILED)
        {
            (void)sem_unlink(name);
            return 1;
        }
        if (errno != EEXIST) return 0;
    }
    return 0;
}
#else
/*
 * The signal that stops a thread and the one that lets it go on. They are two of the
 * signals the system keeps for a program's own use and gives no meaning to (The Linux
 * man-pages project: "signal(7)", "Real-time signals"; the C library takes the first ones
 * for itself, and SIGRTMIN is the first it leaves). A CS2X program has no other use for a
 * signal.
 */
#define CS2X_GC_SIGNAL_STOP (SIGRTMIN + 5)
#define CS2X_GC_SIGNAL_START (SIGRTMIN + 6)

/* Counts the threads that have stopped and that the collecting thread has not counted yet. */
static sem_t cs2x_gc_stopped_semaphore;
#define CS2X_GC_STOPPED (&cs2x_gc_stopped_semaphore)

static int cs2x_gc_stopped_init(void)
{
    return sem_init(&cs2x_gc_stopped_semaphore, 0, 0) == 0;
}
#endif

static pthread_mutex_t cs2x_gc_mutex = PTHREAD_MUTEX_INITIALIZER;

static pthread_t cs2x_gc_main_handle;

void cs2x_gc_lock(void)
{
    (void)pthread_mutex_lock(&cs2x_gc_mutex);
}

void cs2x_gc_unlock(void)
{
    (void)pthread_mutex_unlock(&cs2x_gc_mutex);
}

/*
 * On the thread that is stopped, wherever it was, on its own stack. The system has put all
 * its registers on that stack before it called this, so from the local variable of this
 * function to the cold end is everything the thread holds ("context" is where that begins).
 * The thread says that it has stopped and waits here for the other signal. While it waits
 * every signal but that one is held back, as they all are for as long as this runs: the
 * signal that lets it go on is only taken inside the wait, so it cannot be lost before it.
 *
 * Only what a signal handler may call is called (The Open Group Base Specifications,
 * "Signal Concepts": sem_post, sigfillset, sigdelset, sigsuspend).
 */
static void cs2x_gc_stop_handler(int signal)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    int error = errno;
    sigset_t others;
    volatile char here = 0;
    (void)signal;
    self->context = (void*)((size_t)&here & ~(sizeof(void*) - 1));
    cs2x_volatile_write_32(&self->stopped, 1);
    (void)sem_post(CS2X_GC_STOPPED);

    (void)sigfillset(&others);
    (void)sigdelset(&others, CS2X_GC_SIGNAL_START);
    do
    {
        (void)sigsuspend(&others);
    } while (cs2x_volatile_read_32(&self->stopped) != 0);
    errno = error;
}

/* Ends the wait of cs2x_gc_stop_handler, and does nothing itself. */
static void cs2x_gc_start_handler(int signal)
{
    (void)signal;
}

/* Lets the threads that were stopped run again. */
static void cs2x_gc_resume_stopped(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        if (thread != self && cs2x_volatile_read_32(&thread->stopped) != 0)
        {
            cs2x_volatile_write_32(&thread->stopped, 0);
            (void)pthread_kill(*(pthread_t*)thread->handle, CS2X_GC_SIGNAL_START);
        }
    }
}

/* Stops every other thread: each is sent the signal, and this waits until each has said that it stands still. */
void cs2x_gc_world_stop(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    size_t asked = 0;
    int refused = 0;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        if (thread == self) continue;
        if (pthread_kill(*(pthread_t*)thread->handle, CS2X_GC_SIGNAL_STOP) != 0)
        {
            refused = 1;
            break;
        }
        asked++;
    }
    while (asked > 0)
    {
        if (sem_wait(CS2X_GC_STOPPED) == 0)
        {
            asked--;
        }
        else if (errno != EINTR)
        {
            refused = 1;
            break;
        }
    }
    if (refused)
    {
        /* The system refused. Nothing can be collected then; the threads run again for the message. */
        cs2x_gc_resume_stopped();
        cs2x_fatal("the garbage collector cannot stop a thread");
    }
}

void cs2x_gc_world_roots(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_gc_thread* thread;
    for (thread = cs2x_gc_threads; thread != NULL; thread = thread->next)
    {
        cs2x_gc_mark_object(thread->object);
        cs2x_gc_keep_free_cells(thread);
        if (thread == self || !thread->stopped) continue;

        /* Its registers are on its stack (cs2x_gc_stop_handler). */
        if ((char*)thread->context < thread->stack_cold) cs2x_gc_mark_words(thread->context, thread->stack_cold);
    }
}

void cs2x_gc_world_start(void)
{
    cs2x_gc_resume_stopped();
}

/* On the main thread, before anything is allocated. */
void cs2x_gc_threads_init(void)
{
    struct sigaction action;
    memset(&cs2x_gc_main_thread, 0, sizeof(cs2x_gc_main_thread));
    memset(&action, 0, sizeof(action));
    (void)sigfillset(&action.sa_mask);

    /* A call of the system that the signal interrupts is made again (SA_RESTART), so the program sees nothing of a collection. */
    action.sa_flags = SA_RESTART;
    action.sa_handler = cs2x_gc_stop_handler;
    if (!cs2x_gc_stopped_init() || sigaction(CS2X_GC_SIGNAL_STOP, &action, NULL) != 0)
    {
        cs2x_fatal("the garbage collector cannot set up the signals that stop the threads of the program");
    }
    action.sa_handler = cs2x_gc_start_handler;
    if (sigaction(CS2X_GC_SIGNAL_START, &action, NULL) != 0)
    {
        cs2x_fatal("the garbage collector cannot set up the signals that stop the threads of the program");
    }
    cs2x_gc_main_handle = pthread_self();
    cs2x_gc_main_thread.handle = &cs2x_gc_main_handle;
    cs2x_gc_threads = &cs2x_gc_main_thread;
    cs2x_gc_self = &cs2x_gc_main_thread;
}

/* ---- Starting a thread ------------------------------------------------------------------------- */

static void cs2x_gc_thread_run(cs2x_gc_thread* self)
{
    cs2x_gc_thread** link;
    cs2x_thread_main(self->object);

    /* The thread holds nothing any more. What is left in its free lists is found unused by the next collection. */
    cs2x_gc_lock();
    link = &cs2x_gc_threads;
    while (*link != self) link = &(*link)->next;
    *link = self->next;
    cs2x_gc_unlock();
    free(self);
}

/* Called through a pointer, so that it is a real call: everything the thread holds lies below the frame of its entry. */
static void (* volatile cs2x_gc_thread_run_call)(cs2x_gc_thread*) = cs2x_gc_thread_run;

static void* cs2x_gc_thread_entry(void* argument)
{
    cs2x_gc_thread* self = (cs2x_gc_thread*)argument;
    sigset_t stop;

    /* Nothing tells where the stack of a thread ends, and nothing above this frame is the program's. */
    volatile char here = 0;
    cs2x_gc_self = self;
    self->stack_cold = (char*)(((size_t)&here + sizeof(void*)) & ~(sizeof(void*) - 1));

    /* The thread began with the signal that stops it held back (cs2x_gc_thread_start). From here on a collection finds what it needs. */
    (void)sigemptyset(&stop);
    (void)sigaddset(&stop, CS2X_GC_SIGNAL_STOP);
    (void)pthread_sigmask(SIG_UNBLOCK, &stop, NULL);

    cs2x_gc_thread_run_call(self);
    return NULL;
}

int cs2x_gc_thread_start(cs2x_thread* thread)
{
    /* Behind the record: the thread of the system, which a signal is sent to. */
    char* memory = (char*)calloc(1, sizeof(cs2x_gc_thread) + sizeof(pthread_t));
    cs2x_gc_thread* record = (cs2x_gc_thread*)memory;
    pthread_attr_t attributes;
    sigset_t stop;
    sigset_t before;
    int started;
    if (memory == NULL) return 0;
    record->object = thread;
    record->handle = memory + sizeof(cs2x_gc_thread);

    /*
     * Nobody joins the thread of the system: Thread.Join waits for the state of the Thread
     * object. Its stack has the size the system gives a thread, and gets its memory as it grows.
     * On macOS that size is the one of the main thread (CS2X_GC_THREAD_STACK).
     */
    if (pthread_attr_init(&attributes) != 0)
    {
        free(memory);
        return 0;
    }
    (void)pthread_attr_setdetachstate(&attributes, PTHREAD_CREATE_DETACHED);
#if defined(CS2X_GC_THREAD_STACK)
    (void)pthread_attr_setstacksize(&attributes, CS2X_GC_THREAD_STACK);
#endif
    (void)sigemptyset(&stop);
    (void)sigaddset(&stop, CS2X_GC_SIGNAL_STOP);

    /*
     * The lock is held from before the thread exists until its record is in the list, so no
     * collection runs in between: from the first collection after its first instruction on,
     * a collection stops it and looks at what it holds. A thread begins with the signals its
     * maker holds back, so the signal that stops a thread is held back here while the thread
     * is made: the new thread takes it once it has found its record and its stack
     * (cs2x_gc_thread_entry), and a collection waits for it until then. This thread holds the
     * signal back only while it has the lock, where no collection can ask for it.
     */
    cs2x_gc_lock();
    (void)pthread_sigmask(SIG_BLOCK, &stop, &before);
    started = pthread_create((pthread_t*)record->handle, &attributes, cs2x_gc_thread_entry, record) == 0;
    (void)pthread_sigmask(SIG_SETMASK, &before, NULL);
    if (started)
    {
        record->next = cs2x_gc_threads;
        cs2x_gc_threads = record;
    }
    cs2x_gc_unlock();
    (void)pthread_attr_destroy(&attributes);
    if (!started)
    {
        free(memory);
        return 0;
    }
    return 1;
}

#else
#error "CS2X: PortableGC stops the threads of a program by suspending them on Windows, on Linux and on macOS only. For another system the emitter builds the program with CS2X_GC_COOPERATIVE."
#endif

#endif /* cs2x-feature */
