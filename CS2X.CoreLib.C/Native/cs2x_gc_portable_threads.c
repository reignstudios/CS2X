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
 * Stopping the others (register scanning)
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
 * Stopping the others (CS2X_SHADOW_STACK)
 *
 *   With a shadow stack what a thread holds is in its chain of frames, and only at certain
 *   points is everything there. So no thread is suspended: the collecting thread asks the
 *   others to stop and waits until each has come to such a point or is in a wait, where it
 *   stays until the collection is over. cs2x_gc_portable.h, "Shadow stack and real
 *   threads", has the rules. Nothing of the above applies then: no register is read, and
 *   a thread never stands still inside the C library.
 *
 * The functions of Windows are declared by hand: <windows.h> is not C89, and the generated
 * program does not include it. The size of the registers of a thread, and where the stack
 * pointer is among them, are those of the CONTEXT structure of each processor (<winnt.h>).
 */
#include "cs2x_threads.h"

#if !defined(_WIN32)
#error "CS2X: PortableGC with real threads is implemented for Windows only."
#endif

#include <stdlib.h>
#include <string.h>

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

CS2X_THREAD_LOCAL cs2x_gc_thread* cs2x_gc_self = NULL;
cs2x_gc_thread cs2x_gc_main_thread;

/* The threads that have a record; the main thread is the last. Guarded by the lock. */
static cs2x_gc_thread* cs2x_gc_threads = NULL;

/* A CRITICAL_SECTION: 40 bytes where pointers have 8, 24 where they have 4. */
static void* cs2x_gc_section[6];

#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-threads */
/* ---- Stopping the others: a shadow stack -------------------------------------------------------- */

/* See "Shadow stack and real threads" in cs2x_gc_portable.h. Written by the thread that collects, with the lock held. */
cs2x_int32 volatile cs2x_gc_stop_wanted = 0;

/* Nothing is kept behind the record of a thread. */
#define CS2X_GC_THREAD_MEMORY 0

/*
 * A thread is "safe" while it neither touches the heap nor changes its chain of frames: the
 * collector may then run. It stays so until it has the lock of the heap, which the collector
 * holds from before it asks the threads to stop until it has finished; so a thread that
 * has the lock knows that no collection is going on.
 */
void cs2x_gc_safepoint(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_volatile_write_32(&self->safe, 1);
    EnterCriticalSection(cs2x_gc_section);
    cs2x_volatile_write_32(&self->safe, 0);
    LeaveCriticalSection(cs2x_gc_section);
}

void cs2x_gc_safe_enter(void)
{
    cs2x_volatile_write_32(&cs2x_gc_self->safe, 1);
}

/*
 * The collector writes cs2x_gc_stop_wanted and then reads "safe"; this writes "safe" and
 * then reads cs2x_gc_stop_wanted. Each write is an exchange, which is complete before the
 * read that follows it, so at least one of the two sees what the other wrote: either the
 * collector waits for this thread, or this thread waits for the collector.
 */
void cs2x_gc_safe_leave(void)
{
    (void)cs2x_interlocked_exchange_32(&cs2x_gc_self->safe, 0);
    if (cs2x_gc_stop_wanted != 0) cs2x_gc_safepoint();
}

unsigned long cs2x_gc_safe_left(unsigned long result)
{
    cs2x_gc_safe_leave();
    return result;
}

void cs2x_gc_lock(void)
{
    cs2x_gc_thread* self = cs2x_gc_self;
    cs2x_volatile_write_32(&self->safe, 1);
    EnterCriticalSection(cs2x_gc_section);
    cs2x_volatile_write_32(&self->safe, 0);
}

static void cs2x_gc_stopping_init(void)
{
    cs2x_gc_main_thread.shadow_top = &cs2x_shadow_top;
}

/* A thread that has not run yet holds nothing: the collector does not wait for it. */
static int cs2x_gc_thread_prepare(cs2x_gc_thread* record, char* memory)
{
    (void)memory;
    record->safe = 1;
    return 1;
}

/* On the new thread, before it runs anything of the program. */
static void cs2x_gc_thread_begin(cs2x_gc_thread* self)
{
    self->shadow_top = &cs2x_shadow_top;
    cs2x_gc_safe_leave();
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
            if (++turns < 20000) (void)SwitchToThread();
            else Sleep(1);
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

        /* The chain of this thread is looked at by the collection itself. One that has not begun has none. */
        if (thread != self && thread->shadow_top != NULL) cs2x_gc_scan_shadow(*(cs2x_shadow_frame**)thread->shadow_top);
    }
}

void cs2x_gc_world_start(void)
{
    cs2x_volatile_write_32(&cs2x_gc_stop_wanted, 0);
}

#else /* cs2x-feature */
/* ---- Stopping the others: registers ------------------------------------------------------------- */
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
#error "CS2X: PortableGC does not know the registers of a thread on this processor. Build the program with a shadow stack (cs2x --shadow-stack)."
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

#endif /* cs2x-feature */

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
