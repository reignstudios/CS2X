/*
 * cs2x_threads.c - thread emulation for the CS2X C emitter. See cs2x_threads.h for the models.
 *
 * Portable C89 with CS2X_THREADS_NESTED. With CS2X_THREADS_FIBERS it additionally calls what
 * its system has to switch stacks. On Windows that is the fiber functions; they are declared
 * here by hand, because <windows.h> is not C89 and the generated program does not include it
 * either. On Linux it is the contexts of the C library (<ucontext.h>).
 *
 * One thread runs at a time, and it only stops running inside a function of this file. So
 * nothing here is guarded: every function runs from its start to the point where it hands
 * over without any other thread of the program running in between.
 */
#include "cs2x_threads.h"

#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>

#if defined(CS2X_LINUX) || defined(CS2X_MACOS)
#include <errno.h>
#endif
#if defined(CS2X_LINUX) && defined(CS2X_THREADS_FIBERS)
#include <sys/mman.h>
#include <ucontext.h>
#endif

/* What a thread waits for (cs2x_thread.wait). */
#define CS2X_WAIT_NONE 0
#define CS2X_WAIT_SLEEP 1   /* only its time limit ends it */
#define CS2X_WAIT_JOIN 2    /* wait_object: the cs2x_thread that must end */
#define CS2X_WAIT_LOCK 3    /* wait_object: the cs2x_lock */
#define CS2X_WAIT_MONITOR 4 /* wait_object: the cs2x_monitor */

#define CS2X_WAIT_EXIT 6    /* the main thread, after Main: every foreground thread must end */
#define CS2X_WAIT_ENDED 7   /* the thread has ended; nothing ends this */
#define CS2X_WAIT_PULSE 8   /* Monitor.Wait. wait_object: the cs2x_monitor; a pulse ends it (cs2x_thread.signaled) */
#define CS2X_WAIT_EVENT 9   /* wait_object: the state of the event (cs2x_int32); Set ends it (cs2x_thread.signaled) */

/* The lock of an object that is not a System.Threading.Lock: an entry of a table by address. */
typedef struct cs2x_monitor {
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    cs2x_object header;        /* its type says where the references are */
#else /* cs2x-feature */
#endif /* cs2x-feature */
    struct cs2x_monitor* next; /* in its bucket, or in the list of unused entries */
    cs2x_object* object;
    cs2x_thread* owner;
    cs2x_int32 count;
    cs2x_int32 waiters;         /* threads that want the lock */
    cs2x_int32 pulse_waiters;   /* threads in Monitor.Wait that have not been pulsed or run out of time */
} cs2x_monitor;

#define CS2X_MONITOR_BUCKETS 64

static size_t cs2x_statics_size = 0;
static cs2x_thread* cs2x_main = NULL;
static cs2x_thread* cs2x_current = NULL;

/* The threads that have started and not ended, in the order they started; the main thread is first. */
static cs2x_thread* cs2x_threads = NULL;
static int cs2x_thread_count = 0;

static cs2x_monitor* cs2x_monitors[CS2X_MONITOR_BUCKETS];
static cs2x_monitor* cs2x_unused_monitors = NULL;


/* How many waits the program has begun (cs2x_thread.wait_order). */
static cs2x_int64 cs2x_waits = 0;

void* cs2x_thread_statics = NULL;
int cs2x_yield_budget = CS2X_YIELD_INTERVAL;

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
/* ---- PortableGC -------------------------------------------------------------------------------- */

/*
 * PortableGC follows the references of an object and nothing else in it (cs2x_gc_portable.h),
 * so it is told here where they are in what this file allocates, and which variables of this
 * file refer to objects (cs2x_threads_init).
 *
 * What a thread waits for (wait_object) is not among them: it is not always an object, and
 * when it is one, something else holds it for as long as the wait lasts. The chain of try
 * frames lies on a stack.
 */
#define CS2X_THREAD_REF(member, word) CS2X_REF_SLOT(offsetof(cs2x_thread, member), word)
#define CS2X_THREAD_REFS(word) \
    (CS2X_THREAD_REF(start, word) | CS2X_THREAD_REF(argument, word) | CS2X_THREAD_REF(name, word) | CS2X_THREAD_REF(next, word) \
        | CS2X_THREAD_REF(statics, word) | CS2X_THREAD_REF(exception, word) | CS2X_THREAD_REF(beneath, word))

/* The dimension does not compile when the struct has grown beyond what the table covers. */
const cs2x_uint32 cs2x_thread_references[2 * 32 * sizeof(void*) >= sizeof(cs2x_thread) ? 2 : -1] = { CS2X_THREAD_REFS(0), CS2X_THREAD_REFS(1) };
const cs2x_uint32 cs2x_lock_references[1] = { CS2X_REF_SLOT(offsetof(cs2x_lock, owner), 0) };
const cs2x_type* cs2x_thread_statics_type = NULL;

static const cs2x_uint32 cs2x_monitor_references[1] = {
    CS2X_REF_SLOT(offsetof(cs2x_monitor, next), 0) | CS2X_REF_SLOT(offsetof(cs2x_monitor, object), 0) | CS2X_REF_SLOT(offsetof(cs2x_monitor, owner), 0)
};
static const cs2x_type cs2x_monitor_type = { NULL, "lock of an object", sizeof(cs2x_monitor), 0, CS2X_TYPE_CLASS, cs2x_monitor_references };

/* The main thread of a program that has no use for Thread objects, and so no type for one. */
static const cs2x_type cs2x_main_thread_type = { NULL, "System.Threading.Thread", sizeof(cs2x_thread), 0, CS2X_TYPE_CLASS, cs2x_thread_references };

#define CS2X_TYPED(memory, record) (((cs2x_object*)(memory))->type = (record))

#else /* cs2x-feature */
#endif /* cs2x-feature */
/* ---- Time ------------------------------------------------------------------------------------- */

/*
 * cs2x_now is a time in microseconds from some fixed point; cs2x_idle lets that much time pass
 * while no thread can run.
 */
#if defined(CS2X_THREADS_DETERMINISTIC)

static cs2x_int64 cs2x_virtual_time = 0;

static cs2x_int64 cs2x_now(void)
{
    return cs2x_virtual_time;
}

static void cs2x_idle(cs2x_int64 microseconds)
{
    cs2x_virtual_time += microseconds;
}

#elif defined(_WIN32)

/*
 * The performance counter, not GetTickCount: Microsoft documents the resolution of GetTickCount
 * as that of the system timer, typically 10 to 16 ms, which cannot measure a 1 ms time slice.
 * Both functions exist on every Windows version CS2X has a platform for (Windows XP and later).
 */
extern int __stdcall QueryPerformanceCounter(cs2x_int64* count);
extern int __stdcall QueryPerformanceFrequency(cs2x_int64* frequency);
extern void __stdcall Sleep(unsigned long milliseconds);

static cs2x_int64 cs2x_now(void)
{
    static cs2x_int64 frequency = 0;
    cs2x_int64 count = 0;
    if (frequency == 0)
    {
        QueryPerformanceFrequency(&frequency);
        if (frequency <= 0) frequency = 1;
    }
    QueryPerformanceCounter(&count);
    return (count / frequency) * 1000000 + (count % frequency) * 1000000 / frequency;
}

static void cs2x_idle(cs2x_int64 microseconds)
{
    Sleep((unsigned long)((microseconds + 999) / 1000));
}

#elif defined(CS2X_LINUX) || defined(CS2X_MACOS)

/*
 * The clock that counts real time and is never set (POSIX: clock_gettime, CLOCK_MONOTONIC),
 * and a wait that uses no processor time (nanosleep). A signal ends that wait early and it
 * says how much is left, so it goes on from there. macOS has both as well (clock_gettime
 * from macOS 10.12 on).
 */
static cs2x_int64 cs2x_now(void)
{
    struct timespec now;
    clock_gettime(CLOCK_MONOTONIC, &now);
    return (cs2x_int64)now.tv_sec * 1000000 + (cs2x_int64)(now.tv_nsec / 1000);
}

static void cs2x_idle(cs2x_int64 microseconds)
{
    struct timespec span;
    span.tv_sec = (time_t)(microseconds / 1000000);
    span.tv_nsec = (long)(microseconds % 1000000) * 1000;
    while (nanosleep(&span, &span) != 0 && errno == EINTR) { }
}

#else

/*
 * C89 has no clock that counts real time finer than a second, and no way to wait. clock()
 * counts processor time, and waiting is a loop that uses it up; a platform with something
 * better gets a branch of its own above.
 */
static cs2x_int64 cs2x_now(void)
{
    return (cs2x_int64)((double)clock() * (1000000.0 / (double)CLOCKS_PER_SEC));
}

static void cs2x_idle(cs2x_int64 microseconds)
{
    cs2x_int64 end = cs2x_now() + microseconds;
    while (cs2x_now() < end) { }
}

#endif

/*
 * Time slices. cs2x_slice_is_over is asked at every yield check that reaches the runtime.
 * It does not read the clock every time: where the checks come quickly it skips some, at most
 * 15 in a row, so that reading the clock stays a small part of the work even where that is
 * slow (the timers of old machines).
 */
#if defined(CS2X_THREADS_DETERMINISTIC)

static int cs2x_slice_is_over(void)
{
    cs2x_virtual_time += CS2X_TIME_SLICE;
    return 1;
}

static void cs2x_slice_begin(void)
{
}

#else

static cs2x_int64 cs2x_slice_start = 0;
static cs2x_int64 cs2x_last_look = 0;
static int cs2x_look_interval = 1;
static int cs2x_looks_to_skip = 0;

static int cs2x_slice_is_over(void)
{
    cs2x_int64 now;
    if (cs2x_looks_to_skip > 0)
    {
        cs2x_looks_to_skip--;
        return 0;
    }
    now = cs2x_now();
    if (now - cs2x_last_look < CS2X_TIME_SLICE / 64)
    {
        if (cs2x_look_interval < 16) cs2x_look_interval *= 2;
    }
    else if (now - cs2x_last_look > CS2X_TIME_SLICE / 8 && cs2x_look_interval > 1)
    {
        cs2x_look_interval /= 2;
    }
    cs2x_last_look = now;
    cs2x_looks_to_skip = cs2x_look_interval - 1;
    return now - cs2x_slice_start >= CS2X_TIME_SLICE;
}

static void cs2x_slice_begin(void)
{
    cs2x_slice_start = cs2x_now();
    cs2x_last_look = cs2x_slice_start;
    cs2x_looks_to_skip = cs2x_look_interval - 1;
}

#endif

/* ---- Threads ---------------------------------------------------------------------------------- */

static void* cs2x_new_statics(void)
{
    void* statics;
    if (cs2x_statics_size == 0) return NULL;
    statics = cs2x_gc_alloc(cs2x_statics_size);
    if (statics == NULL) cs2x_fatal("out of memory");
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    CS2X_TYPED(statics, cs2x_thread_statics_type);
#else /* cs2x-feature */
#endif /* cs2x-feature */
    return statics;
}

static void cs2x_list_add(cs2x_thread* thread)
{
    cs2x_thread** link = &cs2x_threads;
    while (*link != NULL) link = &(*link)->next;
    thread->next = NULL;
    *link = thread;
    cs2x_thread_count++;
}

/* The thread keeps its "next", so a walk that stands on it can still go on. */
static void cs2x_list_remove(cs2x_thread* thread)
{
    cs2x_thread** link = &cs2x_threads;
    while (*link != NULL && *link != thread) link = &(*link)->next;
    if (*link == NULL) return;
    *link = thread->next;
    cs2x_thread_count--;
}

/* True while a foreground thread other than the main thread has not ended. */
static int cs2x_foreground_threads(void)
{
    cs2x_thread* thread;
    for (thread = cs2x_threads; thread != NULL; thread = thread->next)
    {
        if (thread != cs2x_main && !thread->background) return 1;
    }
    return 0;
}

/* True when what the thread waits for has happened (a time limit is not looked at). */
static int cs2x_wait_is_over(cs2x_thread* thread)
{
    switch (thread->wait)
    {
        case CS2X_WAIT_NONE: return 1;
        case CS2X_WAIT_JOIN: return ((cs2x_thread*)thread->wait_object)->state == CS2X_THREAD_STOPPED;
        case CS2X_WAIT_LOCK: return ((cs2x_lock*)thread->wait_object)->owner == NULL;
        case CS2X_WAIT_MONITOR: return ((cs2x_monitor*)thread->wait_object)->owner == NULL;

        case CS2X_WAIT_EXIT: return !cs2x_foreground_threads();
        case CS2X_WAIT_PULSE:
        case CS2X_WAIT_EVENT: return thread->signaled;
        default: return 0;
    }
}

/* What every wait begins with. */
static void cs2x_wait_begin(cs2x_thread* self, cs2x_int32 kind, void* object, cs2x_int32 milliseconds)
{
    self->wait = kind;
    self->wait_object = object;
    self->wait_order = ++cs2x_waits;
    self->signaled = 0;
    self->wake = milliseconds < 0 ? -1 : cs2x_now() + (cs2x_int64)milliseconds * 1000;
}

static void cs2x_wait_end(cs2x_thread* self)
{
    self->wait = CS2X_WAIT_NONE;
    self->wait_object = NULL;
    self->wake = -1;
}

/*
 * Ends the wait of the thread that has waited longest for a pulse of this monitor or for this
 * event, or of all of them. The thread goes on when it is next given the processor; until
 * then it still counts as waiting, but no second signal goes to it. Returns how many.
 */
static int cs2x_signal(cs2x_int32 kind, void* object, int all)
{
    cs2x_thread* thread;
    cs2x_thread* first = NULL;
    int count = 0;
    for (thread = cs2x_threads; thread != NULL; thread = thread->next)
    {
        if (thread->wait != kind || thread->wait_object != object || thread->signaled) continue;
        if (all)
        {
            thread->signaled = 1;
            count++;
        }
        else if (first == NULL || thread->wait_order < first->wait_order)
        {
            first = thread;
        }
    }
    if (first != NULL)
    {
        first->signaled = 1;
        count = 1;
    }
    return count;
}

/* ---- Reports ---------------------------------------------------------------------------------- */

static void cs2x_print_thread(cs2x_thread* thread)
{
    cs2x_int32 i;
    if (thread == NULL)
    {
        fputs("a thread that is not known", stderr);
        return;
    }
    if (thread == cs2x_main) fputs("the main thread", stderr);
    else fprintf(stderr, "thread %ld", (long)thread->id);
    if (thread->name != NULL)
    {
        fputs(" '", stderr);
        for (i = 0; i < thread->name->length; i++)
        {
            cs2x_char c = thread->name->chars[i];
            fputc(c >= 32 && c < 127 ? (int)c : '?', stderr);
        }
        fputc('\'', stderr);
    }
}

/* One line: which thread waits, and for what. */
static void cs2x_print_wait(cs2x_thread* thread)
{
    cs2x_thread* other = NULL;
    fputs("  ", stderr);
    cs2x_print_thread(thread);
    switch (thread->wait)
    {
        case CS2X_WAIT_SLEEP:
            fputs(" sleeps without a time limit", stderr);
            break;
        case CS2X_WAIT_JOIN:
            other = (cs2x_thread*)thread->wait_object;
            fputs(other == thread ? " waits for its own end" : " waits for the end of ", stderr);
            if (other != thread) cs2x_print_thread(other);
            break;
        case CS2X_WAIT_LOCK:
        case CS2X_WAIT_MONITOR:
            other = thread->wait == CS2X_WAIT_LOCK ? ((cs2x_lock*)thread->wait_object)->owner : ((cs2x_monitor*)thread->wait_object)->owner;
            fputs(" waits for a lock held by ", stderr);
            cs2x_print_thread(other);
            if (other != NULL && other->state == CS2X_THREAD_STOPPED) fputs(", which has ended without leaving it", stderr);
            break;

        case CS2X_WAIT_EXIT:
            fputs(" has returned from Main and waits for the end of every foreground thread", stderr);
            break;
        case CS2X_WAIT_PULSE:
            fputs(" waits for a pulse (Monitor.Wait)", stderr);
            break;
        case CS2X_WAIT_EVENT:
            fputs(" waits for an event to be set", stderr);
            break;
        default:
            fputs(" waits", stderr);
            break;
    }
    fputc('\n', stderr);
}

static void cs2x_report_end(void)
{
    fflush(stderr);
    exit(70);
}

/* ---- The table of object locks ------------------------------------------------------------------ */

static unsigned cs2x_monitor_bucket(cs2x_object* object)
{
    size_t address = (size_t)object;
    return (unsigned)((address >> 4) ^ (address >> 11)) & (CS2X_MONITOR_BUCKETS - 1);
}

static cs2x_monitor* cs2x_monitor_find(cs2x_object* object, int create)
{
    unsigned bucket = cs2x_monitor_bucket(object);
    cs2x_monitor* monitor;
    for (monitor = cs2x_monitors[bucket]; monitor != NULL; monitor = monitor->next)
    {
        if (monitor->object == object) return monitor;
    }
    if (!create) return NULL;

    monitor = cs2x_unused_monitors;
    if (monitor != NULL)
    {
        cs2x_unused_monitors = monitor->next;
    }
    else
    {
        /* Collector memory that is scanned: the table is what keeps a locked object alive. */
        monitor = (cs2x_monitor*)cs2x_gc_alloc(sizeof(cs2x_monitor));
        if (monitor == NULL) cs2x_fatal("out of memory");
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
        CS2X_TYPED(monitor, &cs2x_monitor_type);
#else /* cs2x-feature */
#endif /* cs2x-feature */
    }
    monitor->object = object;
    monitor->owner = NULL;
    monitor->count = 0;
    monitor->waiters = 0;
    monitor->pulse_waiters = 0;
    monitor->next = cs2x_monitors[bucket];
    cs2x_monitors[bucket] = monitor;
    return monitor;
}

/* An entry nobody holds or waits for leaves the table. */
static void cs2x_monitor_release(cs2x_monitor* monitor)
{
    cs2x_monitor** link;
    if (monitor->owner != NULL || monitor->waiters > 0 || monitor->pulse_waiters > 0) return;
    link = &cs2x_monitors[cs2x_monitor_bucket(monitor->object)];
    while (*link != NULL && *link != monitor) link = &(*link)->next;
    if (*link != NULL) *link = monitor->next;
    monitor->object = NULL;
    monitor->next = cs2x_unused_monitors;
    cs2x_unused_monitors = monitor;
}

/* ================================================================================================ */
#if defined(CS2X_THREADS_FIBERS)
/* ================================================================================================ */

/*
 * A fiber is a stack plus the saved registers of what runs on it, and a switch to a fiber is a
 * call that returns when some other fiber switches back. What makes one is the system's:
 *
 *   CS2X_FIBER_OF_MAIN()          the fiber of what runs now, on the stack the program started on
 *   CS2X_FIBER_NEW(thread)        a new fiber that begins in cs2x_fiber_main(thread); NULL when
 *                                 there is no memory for its stack
 *   CS2X_FIBER_SWITCH(from, to)   from the running thread to another one
 *   CS2X_FIBER_DELETE(fiber)      frees a fiber that does not run
 */
#if defined(_WIN32)

/*
 * Windows: fibers (Microsoft: "Fibers", CreateFiber, ConvertThreadToFiber, SwitchToFiber,
 * DeleteFiber; all are documented for Windows XP and later).
 *
 * Floating point: a fiber switch does not save the x86 floating point state unless the fiber
 * was made with FIBER_FLAG_FLOAT_SWITCH, which Windows XP does not have. It is not needed: a
 * switch only happens inside a call (to this file), and across a call the C calling
 * conventions keep nothing in the floating point registers that the caller still needs,
 * except the callee-saved XMM registers on x64, which SwitchToFiber does save.
 */
extern void* __stdcall ConvertThreadToFiber(void* parameter);
extern void* __stdcall CreateFiber(size_t stack_size, void (__stdcall *start)(void*), void* parameter);
extern void __stdcall SwitchToFiber(void* fiber);
extern void __stdcall DeleteFiber(void* fiber);

#define CS2X_FIBER_CALL __stdcall
static void CS2X_FIBER_CALL cs2x_fiber_main(void* parameter);

/* Stack size 0: the default of the executable, which the system commits as the stack grows. */
#define CS2X_FIBER_OF_MAIN() ConvertThreadToFiber(NULL)
#define CS2X_FIBER_NEW(thread) CreateFiber(0, cs2x_fiber_main, thread)
#define CS2X_FIBER_SWITCH(from, to) SwitchToFiber((to)->fiber)
#define CS2X_FIBER_DELETE(fiber) DeleteFiber(fiber)

#elif defined(CS2X_LINUX)

/*
 * Linux: a context of the C library (getcontext, makecontext, swapcontext; in glibc and musl
 * for every processor Linux runs on) on a stack mapped for it.
 *
 * The stack is as large as the one Linux gives a thread by default (8 MB; 1 MB where addresses
 * have 32 bits, so that a program can have many). Only the pages a thread has touched use
 * memory. The 64 KB at its far end cannot be read or written, so a thread that runs out of
 * stack ends the program there instead of writing over what lies next to it; that is a
 * multiple of every page size Linux has. The context itself is at the near end, above
 * everything the thread stores.
 *
 * swapcontext also saves and sets which signals are blocked, which is a call into the kernel
 * at every switch. The C library has no switch without it that is allowed everywhere: a
 * longjmp to another stack is refused by glibc where programs are built with checks
 * (_FORTIFY_SOURCE). A switch written in assembly for each processor would avoid it.
 */
#define CS2X_FIBER_CALL
static void CS2X_FIBER_CALL cs2x_fiber_main(void* parameter);

#if !defined(CS2X_FIBER_STACK)
#define CS2X_FIBER_STACK (sizeof(void*) >= 8 ? (size_t)8 * 1024 * 1024 : (size_t)1024 * 1024)
#endif
#define CS2X_FIBER_GUARD ((size_t)65536)

typedef struct cs2x_fiber {
    ucontext_t context;
    char* memory; /* what was mapped for it; NULL for the stack the program started on */
} cs2x_fiber;

static cs2x_fiber cs2x_fiber_of_main;

/* makecontext passes only int arguments: the thread that begins is the one that was just switched to. */
static void cs2x_fiber_entry(void)
{
    cs2x_fiber_main(cs2x_current);
}

static void* cs2x_fiber_new(void)
{
    size_t size = (sizeof(cs2x_fiber) + 63) & ~(size_t)63;
    cs2x_fiber* fiber;
    char* memory = (char*)mmap(NULL, CS2X_FIBER_STACK, PROT_READ | PROT_WRITE, MAP_PRIVATE | MAP_ANONYMOUS | MAP_NORESERVE, -1, 0);
    if (memory == (char*)MAP_FAILED) return NULL;
    fiber = (cs2x_fiber*)(memory + CS2X_FIBER_STACK - size);
    if (mprotect(memory, CS2X_FIBER_GUARD, PROT_NONE) != 0 || getcontext(&fiber->context) != 0)
    {
        munmap(memory, CS2X_FIBER_STACK);
        return NULL;
    }
    fiber->memory = memory;
    fiber->context.uc_stack.ss_sp = memory + CS2X_FIBER_GUARD;
    fiber->context.uc_stack.ss_size = (size_t)((char*)fiber - (memory + CS2X_FIBER_GUARD));
    fiber->context.uc_link = NULL;
    makecontext(&fiber->context, cs2x_fiber_entry, 0);
    return fiber;
}

#define CS2X_FIBER_OF_MAIN() ((void*)&cs2x_fiber_of_main)
#define CS2X_FIBER_NEW(thread) cs2x_fiber_new()
#define CS2X_FIBER_SWITCH(from, to) ((void)swapcontext(&((cs2x_fiber*)(from)->fiber)->context, &((cs2x_fiber*)(to)->fiber)->context))
#define CS2X_FIBER_DELETE(fiber) ((void)munmap(((cs2x_fiber*)(fiber))->memory, CS2X_FIBER_STACK))

#else
/* macOS is here on purpose: a program for it always has real threads (CPlatformSettings.AllowsThreadEmulation). */
#error "CS2X: thread emulation with a stack per thread has no stack switch for this system."
#endif

/* A thread that has ended and whose fiber the next thread to run deletes: a fiber cannot delete itself and go on. */
static cs2x_thread* cs2x_ended_thread = NULL;
static void* volatile cs2x_keep = NULL;

static int cs2x_can_run(cs2x_thread* thread)
{
    if (cs2x_wait_is_over(thread)) return 1;
    return thread->wake >= 0 && cs2x_now() >= thread->wake;
}

/*
 * The thread to run next: the first that can run, in the order the threads started, beginning
 * after the running thread and ending with it. NULL when no thread can run.
 */
static cs2x_thread* cs2x_next_thread(void)
{
    cs2x_thread* thread = cs2x_current;
    int i;
    for (i = 0; i < cs2x_thread_count; i++)
    {
        thread = thread->next != NULL ? thread->next : cs2x_threads;
        if (cs2x_can_run(thread)) return thread;
    }
    return NULL;
}

/* The collector looks for roots: hands it the live part of every stack that does not run. */
static void cs2x_scan_stacks(void)
{
    cs2x_thread* thread;
    for (thread = cs2x_threads; thread != NULL; thread = thread->next)
    {
        if (thread != cs2x_current && thread->stack_base != NULL) cs2x_gc_scan(thread->stack_sp, thread->stack_base);
    }
}

static void cs2x_record_sp(cs2x_thread* thread)
{
    volatile char here = 0;
    thread->stack_sp = (char*)&here;
}

/* Called through a pointer, so that it is a real call and "here" lies below everything of the caller. */
static void (* volatile cs2x_record_sp_call)(cs2x_thread*) = cs2x_record_sp;

/* On the thread that has just been given the processor. */
static void cs2x_switched(void)
{
    if (cs2x_ended_thread != NULL)
    {
        CS2X_FIBER_DELETE(cs2x_ended_thread->fiber);
        cs2x_ended_thread->fiber = NULL;
        cs2x_ended_thread->stack_base = NULL;
        cs2x_ended_thread->next = NULL;
        cs2x_ended_thread = NULL;
    }
    cs2x_slice_begin();
}

CS2X_HOLDS_REGISTERS static void cs2x_switch_to(cs2x_thread* to)
{
    cs2x_registers registers;
    cs2x_thread* from = cs2x_current;
    if (to == from) return;

    /*
     * This stores the registers a function must preserve in this frame (cs2x_runtime.h, "The
     * registers a function must preserve"), and the stack pointer recorded next is below this
     * frame: the collector
     * then finds every reference this thread holds, in registers or on its stack, between
     * that pointer and the cold end of the stack.
     */
    CS2X_HOLD_REGISTERS(registers);
    cs2x_record_sp_call(from);

    from->try_top = cs2x_try_top;
    from->exception = cs2x_exception;
    cs2x_try_top = to->try_top;
    cs2x_exception = to->exception;
    cs2x_thread_statics = to->statics;
    cs2x_current = to;

    /* A thread that has never run sets the cold end of its stack itself, in cs2x_fiber_main. */
    if (to->stack_base != NULL) cs2x_gc_set_stack(to->stack_base);
    CS2X_FIBER_SWITCH(from, to);

    /* Running again. The buffer is used here so that no compiler gives its place to something else before the switch. */
    cs2x_keep = (void*)registers;
    cs2x_switched();
}

/* Every thread waits for something that no thread of the program will do. */
static void cs2x_report_blocked(void)
{
    cs2x_thread* thread;
    fflush(stdout);
    fputs("CS2X: the program cannot go on: every thread waits for something that no thread will do.\n", stderr);
    for (thread = cs2x_threads; thread != NULL; thread = thread->next) cs2x_print_wait(thread);
    cs2x_report_end();
}

/* The running thread cannot go on: runs another one, or lets time pass until one can run. */
static void cs2x_block(void)
{
    for (;;)
    {
        cs2x_thread* next = cs2x_next_thread();
        cs2x_thread* thread;
        cs2x_int64 first = -1;
        cs2x_int64 now;
        if (next == cs2x_current) return;
        if (next != NULL)
        {
            cs2x_switch_to(next);
            return;
        }

        /* Nothing can run. When a wait has a time limit, the first of them is what happens next. */
        for (thread = cs2x_threads; thread != NULL; thread = thread->next)
        {
            if (thread->wake >= 0 && (first < 0 || thread->wake < first)) first = thread->wake;
        }
        if (first < 0) cs2x_report_blocked();
        now = cs2x_now();
        if (first > now) cs2x_idle(first - now);
    }
}

/*
 * Waits until what is described has happened, or until the time limit in milliseconds has
 * passed (none when negative). Returns 1 when it has happened.
 */
static int cs2x_wait(cs2x_int32 kind, void* object, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_current;
    int over;
    cs2x_wait_begin(self, kind, object, milliseconds);
    while (!cs2x_can_run(self)) cs2x_block();
    over = cs2x_wait_is_over(self);
    cs2x_wait_end(self);
    return over;
}

/* Gives the processor to the next thread that can run. Returns 0 when there is none. */
static int cs2x_hand_over(void)
{
    cs2x_thread* next = cs2x_next_thread();
    if (next == NULL || next == cs2x_current) return 0;
    cs2x_switch_to(next);
    return 1;
}

/*
 * A lock with waiters was left: lets them run before this thread can take it again. Without
 * this a thread that leaves and enters a lock in a loop could keep it for ever, because it is
 * only interrupted at yield checks, which may always fall inside the lock.
 */
static void cs2x_pass_on(void)
{
    (void)cs2x_hand_over();
}

static void cs2x_thread_ended(cs2x_thread* self)
{
    self->state = CS2X_THREAD_STOPPED;
    self->wait = CS2X_WAIT_ENDED;
    self->wake = -1;
    cs2x_list_remove(self);
    cs2x_ended_thread = self;
    /* The fiber function must not return (that would end the operating system thread): this never comes back. */
    for (;;) cs2x_block();
}

static void cs2x_thread_main(cs2x_thread* self)
{
    cs2x_switched();
    self->begun = 1;
    cs2x_thread_run(self);
    cs2x_thread_ended(self);
}

/* Called through a pointer, so that its frame and everything it calls lie below "base" of the caller. */
static void (* volatile cs2x_thread_main_call)(cs2x_thread*) = cs2x_thread_main;

static void CS2X_FIBER_CALL cs2x_fiber_main(void* parameter)
{
    volatile char base = 0;
    cs2x_thread* self = (cs2x_thread*)parameter;
    self->stack_base = (char*)&base;
    cs2x_gc_set_stack(self->stack_base);
    cs2x_thread_main_call(self);
}

void cs2x_thread_start(cs2x_thread* thread)
{
    thread->state = CS2X_THREAD_RUNNING;
    thread->wait = CS2X_WAIT_NONE;
    thread->wake = -1;
    thread->statics = cs2x_new_statics();
    thread->fiber = CS2X_FIBER_NEW(thread);
    if (thread->fiber == NULL) cs2x_fatal("a thread could not be started: the system has no memory for its stack");
    cs2x_list_add(thread);
}

void cs2x_yield_check(void)
{
    if (cs2x_thread_count < 2) return;
    if (!cs2x_slice_is_over()) return;
    if (!cs2x_hand_over()) cs2x_slice_begin();
}

cs2x_bool cs2x_thread_yield(void)
{
    return (cs2x_bool)cs2x_hand_over();
}

static void cs2x_model_init(cs2x_thread* thread)
{
    thread->stack_base = (char*)cs2x_gc_stack_base();
    thread->fiber = CS2X_FIBER_OF_MAIN();
    if (thread->fiber == NULL) cs2x_fatal("the main thread could not be made a fiber");
    cs2x_gc_scan_other_stacks(cs2x_scan_stacks);
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    cs2x_gc_add_roots(&cs2x_ended_thread, 1, sizeof(cs2x_thread*));
#else /* cs2x-feature */
#endif /* cs2x-feature */
    cs2x_slice_begin();
}

/* ================================================================================================ */
#else /* CS2X_THREADS_NESTED */
/* ================================================================================================ */

/* How many threads have started and not begun to run. */
static int cs2x_waiting_to_begin = 0;

static void cs2x_pass_on(void)
{
    /* Nothing can wait for a lock here: a thread that would have to is reported instead. */
}

/* Runs a thread that has not begun, to its end, on top of the running thread's stack. */
static void cs2x_run_on_top(cs2x_thread* thread)
{
    cs2x_thread* below = cs2x_current;
    below->try_top = cs2x_try_top;
    below->exception = cs2x_exception;

    cs2x_waiting_to_begin--;
    thread->begun = 1;
    thread->beneath = below;
    cs2x_current = thread;
    /* An exception nothing in the new thread catches ends the program; it must not reach the frames of the thread beneath. */
    cs2x_try_top = NULL;
    cs2x_exception = NULL;
    cs2x_thread_statics = thread->statics;
    cs2x_slice_begin();

    cs2x_thread_run(thread);

    thread->state = CS2X_THREAD_STOPPED;
    thread->beneath = NULL;
    cs2x_list_remove(thread);
    thread->next = NULL;
    cs2x_current = below;
    cs2x_try_top = below->try_top;
    cs2x_exception = below->exception;
    cs2x_thread_statics = below->statics;
    cs2x_slice_begin();
}

/*
 * The first thread that has started and not begun; background threads only when asked for,
 * and never once Main has returned: from then on the program ends as soon as its foreground
 * threads have, and a background thread begun on top of one of them would have to end first.
 */
static cs2x_thread* cs2x_first_to_begin(int background_too)
{
    cs2x_thread* thread;
    if (cs2x_waiting_to_begin == 0) return NULL;
    if (cs2x_main->state == CS2X_THREAD_STOPPED) background_too = 0;
    for (thread = cs2x_threads; thread != NULL; thread = thread->next)
    {
        if (!thread->begun && (background_too || !thread->background)) return thread;
    }
    return NULL;
}

/* The running thread waits for something this way of running threads cannot give it. */
static void cs2x_report_limit(cs2x_thread* self)
{
    fflush(stdout);
    fputs("CS2X: the program cannot go on with thread emulation that has no stack per thread (nested):\n", stderr);
    cs2x_print_wait(self);
    if (self->beneath != NULL)
    {
        fputs("  Every other thread that has begun is suspended beneath this one and can only go on after it has ended.\n", stderr);
        fputs("  Thread emulation with a stack per thread (--thread-emulation=stackful) runs such a program.\n", stderr);
    }
    else
    {
        fputs("  No other thread is left that could do it.\n", stderr);
    }
    cs2x_report_end();
}

/*
 * Waits as far as that is possible here: while what is waited for has not happened, threads
 * that have not begun are run on top of this one. Returns 1 when it has happened, 0 when the
 * time limit has passed.
 */
static int cs2x_wait(cs2x_int32 kind, void* object, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_current;
    int over;
    cs2x_wait_begin(self, kind, object, milliseconds);
    for (;;)
    {
        cs2x_thread* next = NULL;
        cs2x_int64 now;
        over = cs2x_wait_is_over(self);
        if (over) break;
        now = cs2x_now();
        if (self->wake >= 0 && now >= self->wake) break;

        switch (kind)
        {
            case CS2X_WAIT_JOIN:
                /* A thread that has begun and not ended is beneath this one (or is this one). */
                if (!((cs2x_thread*)object)->begun) next = (cs2x_thread*)object;
                break;
            case CS2X_WAIT_SLEEP:
            case CS2X_WAIT_PULSE:
            case CS2X_WAIT_EVENT:
                /* Any thread may be the one that pulses the object or sets the event; those that have begun cannot. */
                next = cs2x_first_to_begin(1);
                break;
            case CS2X_WAIT_EXIT:
                next = cs2x_first_to_begin(0);
                break;
            default:
                /* A lock: its holder has begun, so no thread that has not can help. */
                break;
        }

        if (next != NULL)
        {
            cs2x_run_on_top(next);
            continue;
        }
        if (self->wake < 0) cs2x_report_limit(self);
        /* It has a time limit and nothing can happen before it: the limit is what happens. */
        cs2x_idle(self->wake - now);
    }
    cs2x_wait_end(self);
    return over;
}

void cs2x_thread_start(cs2x_thread* thread)
{
    thread->state = CS2X_THREAD_RUNNING;
    thread->wait = CS2X_WAIT_NONE;
    thread->wake = -1;
    thread->statics = cs2x_new_statics();
    cs2x_list_add(thread);
    cs2x_waiting_to_begin++;
}

/*
 * A yield check may begin a thread that waits to begin: that is as close as this model gets
 * to threads that run at the same time. It does not while the running thread holds a lock
 * (the new thread might need the lock, and waiting for a thread beneath it could not be
 * served), and it does not begin a background thread, which
 * typically never ends and would then keep every thread beneath it from running; those begin
 * where a thread waits (Sleep, Yield, Join).
 */
void cs2x_yield_check(void)
{
    cs2x_thread* next;
    if (cs2x_waiting_to_begin == 0) return;
    if (!cs2x_slice_is_over()) return;
    if (cs2x_current->locks_held > 0) return;
    next = cs2x_first_to_begin(0);
    if (next != NULL) cs2x_run_on_top(next);
    else cs2x_slice_begin();
}

cs2x_bool cs2x_thread_yield(void)
{
    cs2x_thread* next = cs2x_first_to_begin(1);
    if (next == NULL) return 0;
    cs2x_run_on_top(next);
    return 1;
}

static void cs2x_model_init(cs2x_thread* thread)
{
    (void)thread;
    cs2x_slice_begin();
}

#endif

/* ================================================================================================ */

void cs2x_yield_enter(void)
{
    cs2x_yield_budget = CS2X_YIELD_INTERVAL;
    cs2x_yield_check();
}

void cs2x_threads_init(const cs2x_type* thread_type, size_t statics_size)
{
    cs2x_thread* thread = (cs2x_thread*)cs2x_gc_alloc(sizeof(cs2x_thread));
    if (thread == NULL) cs2x_fatal("out of memory");
    cs2x_statics_size = statics_size;
    thread->object.type = thread_type;
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    if (thread_type == NULL) CS2X_TYPED(thread, &cs2x_main_thread_type);
    cs2x_gc_add_roots(&cs2x_main, 1, sizeof(cs2x_thread*));

    /* Held from here on: its static fields are allocated next, and with a shadow stack nothing of this function is looked at. */
    cs2x_main = thread;
    cs2x_gc_add_roots(&cs2x_current, 1, sizeof(cs2x_thread*));
    cs2x_gc_add_roots(&cs2x_threads, 1, sizeof(cs2x_thread*));
    cs2x_gc_add_roots(&cs2x_thread_statics, 1, sizeof(void*));
    cs2x_gc_add_roots(cs2x_monitors, CS2X_MONITOR_BUCKETS, sizeof(cs2x_monitor*));
    cs2x_gc_add_roots(&cs2x_unused_monitors, 1, sizeof(cs2x_monitor*));
#else /* cs2x-feature */
#endif /* cs2x-feature */
    thread->id = 1;
    thread->state = CS2X_THREAD_RUNNING;
    thread->begun = 1;
    thread->wait = CS2X_WAIT_NONE;
    thread->wake = -1;
    thread->statics = cs2x_new_statics();
    cs2x_thread_statics = thread->statics;
    cs2x_main = thread;
    cs2x_current = thread;
    cs2x_list_add(thread);
    cs2x_model_init(thread);
}

void cs2x_threads_exit(void)
{
    /* The main thread has ended as far as the program can tell: a thread that joins it goes on. */
    cs2x_main->state = CS2X_THREAD_STOPPED;
    (void)cs2x_wait(CS2X_WAIT_EXIT, NULL, -1);
}

cs2x_thread* cs2x_thread_current(void)
{
    return cs2x_current;
}

void cs2x_thread_join(cs2x_thread* thread)
{
    (void)cs2x_thread_join_timeout(thread, -1);
}

cs2x_bool cs2x_thread_join_timeout(cs2x_thread* thread, cs2x_int32 milliseconds)
{
    if (thread->state == CS2X_THREAD_STOPPED) return 1;
    /* A thread that was never started: .NET raises ThreadStateException, which the core library does with argument checks. */
    if (thread->state == CS2X_THREAD_UNSTARTED) return 0;
    if (milliseconds == 0) return 0;
    return (cs2x_bool)cs2x_wait(CS2X_WAIT_JOIN, thread, milliseconds);
}

void cs2x_thread_sleep(cs2x_int32 milliseconds)
{
    if (milliseconds == 0)
    {
        (void)cs2x_thread_yield();
        return;
    }
    (void)cs2x_wait(CS2X_WAIT_SLEEP, NULL, milliseconds);
}

/* ---- Locks ------------------------------------------------------------------------------------ */

void cs2x_lock_enter(cs2x_lock* lock)
{
    cs2x_thread* self = cs2x_current;
    if (lock->owner == NULL)
    {
        lock->owner = self;
        lock->count = 1;
        self->locks_held++;
        return;
    }
    if (lock->owner == self)
    {
        lock->count++;
        return;
    }
    (void)cs2x_lock_try_enter(lock, -1);
}

cs2x_bool cs2x_lock_try_enter(cs2x_lock* lock, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_current;
    if (lock->owner == self)
    {
        lock->count++;
        return 1;
    }
    if (lock->owner != NULL)
    {
        int entered;
        if (milliseconds == 0) return 0;
        lock->waiters++;
        entered = cs2x_wait(CS2X_WAIT_LOCK, lock, milliseconds);
        lock->waiters--;
        if (!entered) return 0;
    }
    lock->owner = self;
    lock->count = 1;
    self->locks_held++;
    return 1;
}

void cs2x_lock_exit(cs2x_lock* lock)
{
    /* Leaving a lock the thread does not hold raises SynchronizationLockException in .NET; here it does nothing. */
    if (lock->owner != cs2x_current) return;
    if (--lock->count > 0) return;
    lock->owner = NULL;
    cs2x_current->locks_held--;
    if (lock->waiters > 0) cs2x_pass_on();
}

void cs2x_lock_exit_cleanup(void* lock)
{
    cs2x_lock_exit((cs2x_lock*)lock);
}

cs2x_bool cs2x_lock_is_held(cs2x_lock* lock)
{
    return (cs2x_bool)(lock->owner == cs2x_current);
}

void cs2x_monitor_enter(cs2x_object* object)
{
    (void)cs2x_monitor_try_enter(object, -1);
}

cs2x_bool cs2x_monitor_try_enter(cs2x_object* object, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_current;
    cs2x_monitor* monitor;
#if defined(CS2X_ARGUMENT_CHECKS)
    /* .NET raises ArgumentNullException here; without the check the lock of "no object" is a lock like any other. */
    if (object == NULL)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_null_reference();
        return 0;
    }
#endif
    monitor = cs2x_monitor_find(object, 1);
    if (monitor->owner == self)
    {
        monitor->count++;
        return 1;
    }
    if (monitor->owner != NULL)
    {
        int entered;
        if (milliseconds == 0) return 0;
        /* The entry stays in the table while this thread is counted as waiting for it. */
        monitor->waiters++;
        entered = cs2x_wait(CS2X_WAIT_MONITOR, monitor, milliseconds);
        monitor->waiters--;
        if (!entered)
        {
            cs2x_monitor_release(monitor);
            return 0;
        }
    }
    monitor->owner = self;
    monitor->count = 1;
    self->locks_held++;
    return 1;
}

void cs2x_monitor_exit(cs2x_object* object)
{
    cs2x_monitor* monitor = cs2x_monitor_find(object, 0);
    if (monitor == NULL || monitor->owner != cs2x_current) return;
    if (--monitor->count > 0) return;
    monitor->owner = NULL;
    cs2x_current->locks_held--;
    if (monitor->waiters > 0) cs2x_pass_on();
    else cs2x_monitor_release(monitor);
}

void cs2x_monitor_exit_cleanup(void* object)
{
    cs2x_monitor_exit((cs2x_object*)object);
}

cs2x_bool cs2x_monitor_is_entered(cs2x_object* object)
{
    cs2x_monitor* monitor = cs2x_monitor_find(object, 0);
    return (cs2x_bool)(monitor != NULL && monitor->owner == cs2x_current);
}

/* ---- Monitor.Wait, Pulse and PulseAll ----------------------------------------------------------- */

cs2x_bool cs2x_monitor_wait(cs2x_object* object, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_current;
    cs2x_monitor* monitor = cs2x_monitor_find(object, 0);
    cs2x_int32 count;
    int pulsed = 0;
    /* Only the thread that holds the lock can wait; see cs2x_threads.h. */
    if (monitor == NULL || monitor->owner != self) return 0;

    /* Leaves the lock, however often it was entered. The entry stays in the table while this thread is counted in it. */
    count = monitor->count;
    monitor->owner = NULL;
    monitor->count = 0;
    self->locks_held--;
    if (milliseconds == 0)
    {
        /*
         * No time to wait, so no pulse can come: the other threads get a turn while the lock
         * is free, as they would from Thread.Yield. A loop of such waits then lets the thread
         * in that is to end it.
         */
        monitor->waiters++;
        (void)cs2x_thread_yield();
    }
    else
    {
        monitor->pulse_waiters++;
        pulsed = cs2x_wait(CS2X_WAIT_PULSE, monitor, milliseconds);
        monitor->pulse_waiters--;
        monitor->waiters++;
    }

    /* Pulsed or out of time: from here on it is a thread that wants the lock, like any other. */
    if (monitor->owner != NULL) (void)cs2x_wait(CS2X_WAIT_MONITOR, monitor, -1);
    monitor->waiters--;
    monitor->owner = self;
    monitor->count = count;
    self->locks_held++;
    return (cs2x_bool)pulsed;
}

void cs2x_monitor_pulse(cs2x_object* object)
{
    cs2x_monitor* monitor = cs2x_monitor_find(object, 0);
    if (monitor == NULL || monitor->owner != cs2x_current) return;
    if (monitor->pulse_waiters > 0) (void)cs2x_signal(CS2X_WAIT_PULSE, monitor, 0);
}

void cs2x_monitor_pulse_all(cs2x_object* object)
{
    cs2x_monitor* monitor = cs2x_monitor_find(object, 0);
    if (monitor == NULL || monitor->owner != cs2x_current) return;
    if (monitor->pulse_waiters > 0) (void)cs2x_signal(CS2X_WAIT_PULSE, monitor, 1);
}

/* ---- Events ------------------------------------------------------------------------------------- */

void cs2x_event_set(cs2x_int32* state, cs2x_bool manual_reset)
{
    if (manual_reset)
    {
        *state = 1;
        (void)cs2x_signal(CS2X_WAIT_EVENT, state, 1);
    }
    else if (*state == 0 && !cs2x_signal(CS2X_WAIT_EVENT, state, 0))
    {
        /* Nobody waits: it stays set for the first thread that comes. */
        *state = 1;
    }
}

void cs2x_event_reset(cs2x_int32* state)
{
    *state = 0;
}

cs2x_bool cs2x_event_wait(cs2x_int32* state, cs2x_bool manual_reset, cs2x_int32 milliseconds)
{
    if (*state != 0)
    {
        if (!manual_reset) *state = 0;
        return 1;
    }
    if (milliseconds == 0) return 0;
    return (cs2x_bool)cs2x_wait(CS2X_WAIT_EVENT, state, milliseconds);
}
