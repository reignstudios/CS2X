/*
 * cs2x_threads_native.c - real threads for the CS2X C emitter (CS2X_THREADS_NATIVE). See
 * cs2x_threads.h for the models.
 *
 * Every C# thread is a thread of the operating system. This file is the part of the thread
 * runtime that is the same for every garbage collector: what a thread owns, waiting, locks,
 * Join, Sleep and the end of the program. Starting a thread goes through
 * the collector (cs2x_gc_thread_start, cs2x_gc_<name>_threads.c), which has to know every
 * thread that touches its memory.
 *
 * What it needs of the system is little (see "The system"): an event a thread sleeps on, a
 * clock, a sleep and giving the processor away. Windows has them as functions of its own,
 * declared here by hand because <windows.h> is not C89 and the generated program does not
 * include it either. Every other system gets them from POSIX threads, which is what the
 * hosted platforms have (WebAssembly, Native Client).
 *
 * Speed comes first here, as everywhere outside the emulations:
 *   - A lock nobody else holds is taken and left with one atomic instruction each, in this
 *     program, without a call into the system. A thread that finds it held tries a few more
 *     times and then sleeps.
 *   - No lock is fair: a thread that arrives while the lock is free takes it, even when others
 *     have waited longer. .NET makes no promise of order either.
 *   - Nothing here allocates while it holds one of the short locks of this file (see "Short
 *     locks"), and nothing here is found by the collector through thread-local storage.
 */
#include "cs2x_threads.h"

#include <stdio.h>
#include <stdlib.h>

/* ---- The system -------------------------------------------------------------------------------- */

/*
 *   cs2x_os_event_new()               an event that is not set, or NULL when the system has none
 *   cs2x_os_event_set(event)          sets it
 *   cs2x_os_event_wait(event, time)   waits until it is set or "time" milliseconds are over (never
 *                                     with CS2X_INFINITE). Returns 0 when it was set, which this
 *                                     takes back: one Set ends one wait
 *   cs2x_os_event_close(event)
 *   cs2x_os_sleep(unused, time)       sleeps "time" milliseconds, for ever with CS2X_INFINITE
 *   cs2x_os_yield()                   gives the processor to another thread; not 0 when one took it
 *   cs2x_os_clock_init(), cs2x_now()  a time in microseconds from some fixed point
 */
#define CS2X_INFINITE 0xFFFFFFFFul

#if defined(_WIN32)

/*
 * Microsoft documents each of these for Windows XP and later (the oldest system CS2X has a
 * platform for): "CreateEventA function", "SetEvent function", "WaitForSingleObject function",
 * "CloseHandle function", "Sleep function", "SwitchToThread function",
 * "QueryPerformanceCounter function".
 */
extern void* __stdcall CreateEventA(void* security, int manual_reset, int initial_state, const char* name);
extern int __stdcall SetEvent(void* event);
extern unsigned long __stdcall WaitForSingleObject(void* handle, unsigned long milliseconds);
extern int __stdcall CloseHandle(void* handle);
extern void __stdcall Sleep(unsigned long milliseconds);
extern int __stdcall SwitchToThread(void);
extern int __stdcall QueryPerformanceCounter(cs2x_int64* count);
extern int __stdcall QueryPerformanceFrequency(cs2x_int64* frequency);

/* It resets itself when a wait has been ended by it, and starts out not set. */
#define cs2x_os_event_new() CreateEventA(NULL, 0, 0, NULL)
#define cs2x_os_event_set(event) ((void)SetEvent(event))
#define cs2x_os_event_wait(event, time) WaitForSingleObject((event), (time))
#define cs2x_os_event_close(event) ((void)CloseHandle(event))
#define cs2x_os_sleep(unused, time) Sleep(time)
#define cs2x_os_yield() SwitchToThread()

static cs2x_int64 cs2x_clock_frequency = 1;

static void cs2x_os_clock_init(void)
{
    QueryPerformanceFrequency(&cs2x_clock_frequency);
    if (cs2x_clock_frequency <= 0) cs2x_clock_frequency = 1;
}

static cs2x_int64 cs2x_now(void)
{
    cs2x_int64 count = 0;
    QueryPerformanceCounter(&count);
    return (count / cs2x_clock_frequency) * 1000000 + (count % cs2x_clock_frequency) * 1000000 / cs2x_clock_frequency;
}

#else

/*
 * POSIX threads (The Open Group Base Specifications: "pthread_cond_timedwait",
 * "gettimeofday", "nanosleep", "sched_yield"). An event is a condition with its lock and a
 * flag. The clock is the one a condition waits by, the time of day: these times are only
 * ever used for how long a wait may last.
 */
#include <errno.h>
#include <pthread.h>
#include <sched.h>
#include <sys/time.h>
#include <time.h>

typedef struct cs2x_os_event {
    pthread_mutex_t lock;
    pthread_cond_t condition;
    int set;
} cs2x_os_event;

static void* cs2x_os_event_new(void)
{
    cs2x_os_event* event = (cs2x_os_event*)malloc(sizeof(cs2x_os_event));
    if (event == NULL) return NULL;
    if (pthread_mutex_init(&event->lock, NULL) != 0)
    {
        free(event);
        return NULL;
    }
    if (pthread_cond_init(&event->condition, NULL) != 0)
    {
        (void)pthread_mutex_destroy(&event->lock);
        free(event);
        return NULL;
    }
    event->set = 0;
    return event;
}

static void cs2x_os_event_set(void* handle)
{
    cs2x_os_event* event = (cs2x_os_event*)handle;
    (void)pthread_mutex_lock(&event->lock);
    event->set = 1;
    (void)pthread_cond_signal(&event->condition);
    (void)pthread_mutex_unlock(&event->lock);
}

static unsigned long cs2x_os_event_wait(void* handle, unsigned long milliseconds)
{
    cs2x_os_event* event = (cs2x_os_event*)handle;
    unsigned long result = 0;
    struct timespec end;
    if (milliseconds != CS2X_INFINITE)
    {
        struct timeval now;
        (void)gettimeofday(&now, NULL);
        end.tv_sec = now.tv_sec + (time_t)(milliseconds / 1000);
        end.tv_nsec = (long)now.tv_usec * 1000 + (long)(milliseconds % 1000) * 1000000;
        if (end.tv_nsec >= 1000000000)
        {
            end.tv_nsec -= 1000000000;
            end.tv_sec++;
        }
    }
    (void)pthread_mutex_lock(&event->lock);
    while (!event->set)
    {
        if (milliseconds == CS2X_INFINITE)
        {
            (void)pthread_cond_wait(&event->condition, &event->lock);
        }
        else if (pthread_cond_timedwait(&event->condition, &event->lock, &end) != 0 && !event->set)
        {
            /* The time is over (or the system refused to wait, which ends the wait in the same way). */
            result = 1;
            break;
        }
    }
    if (result == 0) event->set = 0;
    (void)pthread_mutex_unlock(&event->lock);
    return result;
}

static void cs2x_os_event_close(void* handle)
{
    cs2x_os_event* event = (cs2x_os_event*)handle;
    (void)pthread_cond_destroy(&event->condition);
    (void)pthread_mutex_destroy(&event->lock);
    free(event);
}

static unsigned long cs2x_os_sleep(void* unused, unsigned long milliseconds)
{
    struct timespec span;
    (void)unused;
    do
    {
        /* For ever is a day at a time. */
        unsigned long part = milliseconds == CS2X_INFINITE ? 86400000ul : milliseconds;
        span.tv_sec = (time_t)(part / 1000);
        span.tv_nsec = (long)(part % 1000) * 1000000;

        /* A signal ends a sleep early (on Linux a collection stops a thread with one): it goes on for the time that is left. */
        while (nanosleep(&span, &span) != 0 && errno == EINTR) { }
    } while (milliseconds == CS2X_INFINITE);
    return 0;
}

#define cs2x_os_yield() (sched_yield() == 0)
#define cs2x_os_clock_init() ((void)0)

static cs2x_int64 cs2x_now(void)
{
    struct timeval now;
    (void)gettimeofday(&now, NULL);
    return (cs2x_int64)now.tv_sec * 1000000 + (cs2x_int64)now.tv_usec;
}

#endif

/* Tells the processor that this is a loop that waits for another thread; it does nothing else. */
#if defined(__GNUC__) && !defined(__clang__) && (__GNUC__ < 4 || (__GNUC__ == 4 && __GNUC_MINOR__ < 7)) && (defined(__i386__) || defined(__x86_64__))
/* A GCC that old has no name for the instruction. */
#define cs2x_pause() __asm__ __volatile__("pause")
#elif (defined(__GNUC__) || defined(__clang__)) && (defined(__i386__) || defined(__x86_64__))
#define cs2x_pause() __builtin_ia32_pause()
#elif defined(_MSC_VER) && (defined(_M_IX86) || defined(_M_X64))
void _mm_pause(void);
#define cs2x_pause() _mm_pause()
#else
#define cs2x_pause() ((void)0)
#endif

/*
 * A variable one thread writes and others read without a lock (the state of a static
 * constructor, of a thread): the write is seen by the reads that come after it, together with
 * everything the writing thread wrote before.
 */
#if (defined(__clang__) && !defined(__pnacl__)) || (defined(__GNUC__) && !defined(__clang__) && (__GNUC__ > 4 || (__GNUC__ == 4 && __GNUC_MINOR__ >= 7)))
#define cs2x_shared_write(place, value) __atomic_store_n((place), (value), __ATOMIC_RELEASE)
#define cs2x_shared_read(place) __atomic_load_n((place), __ATOMIC_ACQUIRE)
#elif defined(__GNUC__)
/* The compilers of the Native Client SDK: as a volatile field of the program is read and written (cs2x_threads.h). */
#define cs2x_shared_write(place, value) ((void)CS2X_VOLATILE_WRITE(int, *(place), (value)))
#define cs2x_shared_read(place) CS2X_VOLATILE_READ(int, *(place))
#else
#define cs2x_shared_write(place, value) ((void)(*(int volatile*)(place) = (value)))
#define cs2x_shared_read(place) (*(int volatile*)(place))
#endif

/* ---- What a thread owns ------------------------------------------------------------------------ */

/*
 * Thread-local storage of the compiler (CS2X_THREAD_LOCAL, cs2x_runtime.h), which costs one
 * instruction more than a global. The collector does not look into it, so nothing is kept
 * alive from here: the chain of try frames lies on the thread's stack, and the exception, the
 * [ThreadStatic] fields and the thread's object are held by the thread's object, which the
 * list of running threads holds.
 */
static cs2x_object* cs2x_main_exception = NULL;

CS2X_THREAD_LOCAL cs2x_frame* cs2x_try_top = NULL;
CS2X_THREAD_LOCAL cs2x_object** cs2x_exception_place = &cs2x_main_exception;
CS2X_THREAD_LOCAL void* cs2x_thread_statics = NULL;
static CS2X_THREAD_LOCAL cs2x_thread* cs2x_self = NULL;

static size_t cs2x_statics_size = 0;
static cs2x_thread* cs2x_main = NULL;

/* ---- Time -------------------------------------------------------------------------------------- */

/* The milliseconds left until a time (cs2x_now), at least 1. */
static cs2x_int32 cs2x_time_left(cs2x_int64 end, cs2x_int64 now)
{
    cs2x_int64 left = (end - now + 999) / 1000;
    return left < 1 ? 1 : left > 0x7FFFFFFF ? 0x7FFFFFFF : (cs2x_int32)left;
}

/* ---- Short locks ------------------------------------------------------------------------------- */

/*
 * A lock for a handful of instructions (a queue, a table entry): a thread that finds it held
 * tries again until it is free, and gives the processor away when that takes long. Nothing
 * that can take long is done while one is held; above all no allocation, because an
 * allocation can start a collection, which stops every other thread where it stands.
 */
typedef cs2x_int32 cs2x_short_lock;

#define CS2X_SHORT_LOCK_TRIES 64

static void cs2x_short_enter(cs2x_short_lock* lock)
{
    int tries = 0;
    int yields = 0;
    while (cs2x_interlocked_exchange_32(lock, 1) != 0)
    {
        do
        {
            if (++tries < CS2X_SHORT_LOCK_TRIES)
            {
                cs2x_pause();
            }
            else
            {
                /* Giving the processor away only gives way to a thread that is ready for it; now and then really wait. */
                tries = 0;
                if (++yields < 16) (void)cs2x_os_yield();
                else { yields = 0; (void)cs2x_os_sleep(NULL, 1); }
            }
        } while (cs2x_volatile_read_32(lock) != 0);
    }
}

#define cs2x_short_exit(lock) cs2x_volatile_write_32((lock), 0)

/* ---- Waiting ----------------------------------------------------------------------------------- */

/*
 * A thread that has to wait (for a lock, for a thread to end, for a
 * pulse, for an event of the program) sleeps on its own event, an object of the operating system that it has from Start to its
 * end. What it waits for is a key, any address, and the threads that wait are in queues found
 * by their key. So a lock needs nothing of the operating system and has no room for a queue:
 * one word says whether somebody may be waiting.
 *
 *   cs2x_wait(key, still, argument, time)   sleeps until a thread wakes this key or the time
 *       is over. "still" is asked first, with the queue locked: when what is waited for has
 *       already happened the thread does not sleep. That closes the gap between looking and
 *       sleeping: the thread that makes it happen does so first and wakes the key after.
 *   cs2x_wake(key, all)                      wakes the thread that has waited longest for the
 *       key, or all of them.
 *
 * A thread that was woken for a lock may find that another one was faster; such a caller
 * looks again. A thread that was woken by a pulse or by an event has been given what it waited
 * for: threads leave a queue in the order they came, and each is woken exactly once.
 *
 * The two halves of cs2x_wait are also used apart (Monitor.Wait): cs2x_wait_enqueue puts the
 * thread into the queue, and cs2x_wait_sleep sleeps until it has been taken out of it.
 */
#define CS2X_WAIT_QUEUES 64

typedef struct cs2x_wait_queue {
    cs2x_short_lock lock;
    cs2x_thread* first;
    cs2x_thread* last;
} cs2x_wait_queue;

static cs2x_wait_queue cs2x_wait_queues[CS2X_WAIT_QUEUES];

static cs2x_wait_queue* cs2x_wait_queue_of(void* key)
{
    size_t address = (size_t)key;
    return &cs2x_wait_queues[((address >> 4) ^ (address >> 10)) & (CS2X_WAIT_QUEUES - 1)];
}

/* The queue is locked. */
static void cs2x_wait_enqueue(cs2x_wait_queue* queue, cs2x_thread* self, void* key)
{
    self->wait_key = key;
    self->wait_next = NULL;
    if (queue->last != NULL) queue->last->wait_next = self;
    else queue->first = self;
    queue->last = self;
}

/* The thread is in the queue. Returns 1 when it was woken, 0 when the time (in milliseconds, none when negative) is over. */
static int cs2x_wait_sleep(cs2x_thread* self, cs2x_wait_queue* queue, cs2x_int32 milliseconds)
{
    cs2x_thread** link;
    cs2x_thread* before = NULL;

#if defined(CS2X_GC_COOPERATIVE) /* cs2x-feature: threads-cooperative */
    /* While it sleeps, a collection does not wait for this thread (cs2x_gc_portable.h, "Real threads that stop when they are asked"). */
    if (cs2x_gc_wait(cs2x_os_event_wait, self->event, milliseconds < 0 ? CS2X_INFINITE : (unsigned long)milliseconds) == 0) return 1;
#else /* cs2x-feature */
    if (cs2x_os_event_wait(self->event, milliseconds < 0 ? CS2X_INFINITE : (unsigned long)milliseconds) == 0) return 1;
#endif /* cs2x-feature */

    /* The time is over. Still in the queue: leaves it. */
    cs2x_short_enter(&queue->lock);
    if (self->wait_key != NULL)
    {
        for (link = &queue->first; *link != NULL && *link != self; link = &(*link)->wait_next) before = *link;
        if (*link == self)
        {
            *link = self->wait_next;
            if (queue->last == self) queue->last = before;
        }
        self->wait_key = NULL;
        cs2x_short_exit(&queue->lock);
        return 0;
    }
    cs2x_short_exit(&queue->lock);

    /* Not in the queue any more: a thread has taken it out and sets the event, now or in a moment. */
#if defined(CS2X_GC_COOPERATIVE) /* cs2x-feature: threads-cooperative */
    (void)cs2x_gc_wait(cs2x_os_event_wait, self->event, CS2X_INFINITE);
#else /* cs2x-feature */
    (void)cs2x_os_event_wait(self->event, CS2X_INFINITE);
#endif /* cs2x-feature */
    return 1;
}

/* Returns 1 when the thread was woken or did not have to sleep, 0 when the time (in milliseconds, none when negative) is over. */
static int cs2x_wait(void* key, int (*still)(void*), void* argument, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_self;
    cs2x_wait_queue* queue = cs2x_wait_queue_of(key);

    cs2x_short_enter(&queue->lock);
    if (!still(argument))
    {
        cs2x_short_exit(&queue->lock);
        return 1;
    }
    cs2x_wait_enqueue(queue, self, key);
    cs2x_short_exit(&queue->lock);
    return cs2x_wait_sleep(self, queue, milliseconds);
}

/*
 * Takes the thread that has waited longest for the key out of its queue, or all of them, and
 * returns them (linked by wait_next, NULL when none waits) for cs2x_wake_taken to wake.
 * "word", when there is one, is set to 1 while the queue is locked: always, or only when no
 * thread waited. That is what an event needs: whether a thread waits for it and what the event
 * is afterwards are decided in one step, so no thread can come in between and miss both.
 */
static cs2x_thread* cs2x_wait_take(void* key, int all, cs2x_int32* word, int only_when_none)
{
    cs2x_wait_queue* queue = cs2x_wait_queue_of(key);
    cs2x_thread** link;
    cs2x_thread* before = NULL;
    cs2x_thread* woken = NULL;
    cs2x_thread** woken_end = &woken;
    cs2x_thread* thread;

    cs2x_short_enter(&queue->lock);
    link = &queue->first;
    while ((thread = *link) != NULL)
    {
        if (thread->wait_key != key)
        {
            before = thread;
            link = &thread->wait_next;
            continue;
        }
        *link = thread->wait_next;
        if (queue->last == thread) queue->last = before;
        thread->wait_key = NULL;
        thread->wait_next = NULL;
        *woken_end = thread;
        woken_end = &thread->wait_next;
        if (!all) break;
    }
    if (word != NULL && (woken == NULL || !only_when_none)) cs2x_volatile_write_32(word, 1);
    cs2x_short_exit(&queue->lock);
    return woken;
}

/* Wakes threads that were taken out of a queue. */
static void cs2x_wake_taken(cs2x_thread* woken)
{
    /* A woken thread may wait again at once, which uses wait_next: read it before the event is set. */
    while (woken != NULL)
    {
        cs2x_thread* next = woken->wait_next;
        cs2x_os_event_set(woken->event);
        woken = next;
    }
}

#define cs2x_wake(key, all) cs2x_wake_taken(cs2x_wait_take((key), (all), NULL, 0))

/* ---- The lock in one word ---------------------------------------------------------------------- */

/*
 * 0 free, 1 held, 2 held and a thread may be waiting. Entering a free lock is one
 * compare-and-exchange of 0 for 1 and leaving it one exchange for 0; only a thread that finds
 * it held comes here, and only a thread that leaves a 2 behind wakes somebody. A thread that
 * has waited takes the lock as 2, because it cannot know whether it was the only one.
 * (Ulrich Drepper, "Futexes Are Tricky", the second mutex.)
 */
#define CS2X_LOCK_TRIES 40

static int cs2x_word_is_waited_for(void* word)
{
    return cs2x_volatile_read_32((cs2x_int32*)word) == 2;
}

/* The lock was not free. Returns 1 when the thread holds it now, 0 when the time (milliseconds, none when negative) is over. */
static int cs2x_word_wait(cs2x_int32* word, cs2x_int32 milliseconds)
{
    cs2x_int64 end = 0;
    int i;

    /* It is usually held for a moment only: trying again is cheaper than going to sleep. */
    for (i = 0; i < CS2X_LOCK_TRIES; i++)
    {
        if (cs2x_volatile_read_32(word) == 0 && cs2x_interlocked_compare_exchange_32(word, 1, 0) == 0) return 1;
        cs2x_pause();
    }

    if (milliseconds >= 0) end = cs2x_now() + (cs2x_int64)milliseconds * 1000;
    while (cs2x_interlocked_exchange_32(word, 2) != 0)
    {
        cs2x_int32 left = -1;
        if (milliseconds >= 0)
        {
            cs2x_int64 now = cs2x_now();
            if (now >= end) return 0;
            left = cs2x_time_left(end, now);
        }
        (void)cs2x_wait(word, cs2x_word_is_waited_for, word, left);
    }
    return 1;
}

#define cs2x_word_enter(word) ((void)(cs2x_interlocked_compare_exchange_32((word), 1, 0) == 0 || cs2x_word_wait((word), -1)))
#define cs2x_word_exit(word) do { if (cs2x_interlocked_exchange_32((word), 0) == 2) cs2x_wake((word), 0); } while (0)

/* ---- Console ----------------------------------------------------------------------------------- */

static cs2x_int32 cs2x_console_lock = 0;

/* One write of the program is several calls of the C library (cs2x_runtime.c): they are made as one. */
void cs2x_console_enter(void)
{
    cs2x_word_enter(&cs2x_console_lock);
}

void cs2x_console_leave(void)
{
    cs2x_word_exit(&cs2x_console_lock);
}

/* ---- Threads ----------------------------------------------------------------------------------- */

/*
 * The threads that have started and not ended; the main thread is first. The list is what
 * keeps the object of a running thread alive, and with it the thread's [ThreadStatic] fields
 * and its pending exception.
 */
static cs2x_short_lock cs2x_threads_lock = 0;
static cs2x_thread* cs2x_threads = NULL;
static cs2x_thread* cs2x_threads_last = NULL;

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
/*
 * PortableGC follows the references of an object and nothing else in it (cs2x_gc_portable.h),
 * so it is told here where they are in what this file allocates, and which variables of this
 * file refer to objects (cs2x_threads_init).
 *
 * The queue a waiting thread is in is not among them: a thread that waits has not ended, so
 * the list of threads holds it.
 */
#define CS2X_THREAD_REF(member, word) CS2X_REF_SLOT(offsetof(cs2x_thread, member), word)
#define CS2X_THREAD_REFS(word) \
    (CS2X_THREAD_REF(start, word) | CS2X_THREAD_REF(argument, word) | CS2X_THREAD_REF(name, word) | CS2X_THREAD_REF(next, word) \
        | CS2X_THREAD_REF(statics, word) | CS2X_THREAD_REF(exception, word))

/* The dimension does not compile when the struct has grown beyond what the table covers. */
const cs2x_uint32 cs2x_thread_references[4 * 32 * sizeof(void*) >= sizeof(cs2x_thread) ? 4 : -1] = {
    CS2X_THREAD_REFS(0), CS2X_THREAD_REFS(1), CS2X_THREAD_REFS(2), CS2X_THREAD_REFS(3)
};
const cs2x_uint32 cs2x_lock_references[1] = { CS2X_REF_SLOT(offsetof(cs2x_lock, owner), 0) };
const cs2x_type* cs2x_thread_statics_type = NULL;

/* The main thread of a program that has no use for Thread objects, and so no type for one. */
static const cs2x_type cs2x_main_thread_type = { NULL, "System.Threading.Thread", sizeof(cs2x_thread), 0, CS2X_TYPE_CLASS, cs2x_thread_references };

#define CS2X_TYPED(memory, record) (((cs2x_object*)(memory))->type = (record))
static void cs2x_monitor_roots(void);

#else /* cs2x-feature */
#endif /* cs2x-feature */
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

static void* cs2x_new_event(void)
{
    void* event = cs2x_os_event_new();
    if (event == NULL) cs2x_fatal("a thread could not be started: the system has no event for it");
    return event;
}

/* The list is locked. */
static void cs2x_list_add(cs2x_thread* thread)
{
    thread->next = NULL;
    thread->previous = cs2x_threads_last;
    if (cs2x_threads_last != NULL) cs2x_threads_last->next = thread;
    else cs2x_threads = thread;
    cs2x_threads_last = thread;
}

/* The list is locked. */
static void cs2x_list_remove(cs2x_thread* thread)
{
    if (thread->previous != NULL) thread->previous->next = thread->next;
    else cs2x_threads = thread->next;
    if (thread->next != NULL) thread->next->previous = thread->previous;
    else cs2x_threads_last = thread->previous;
    thread->next = NULL;
    thread->previous = NULL;
}

#if defined(CS2X_HOST_THREADS) /* cs2x-feature: host-threads */
/* ---- Threads of a host (a library) ------------------------------------------------------------- */

/*
 * The host of a library calls an exported method from any of its threads while Main runs.
 * Such a thread is one the program did not start, and at its first call it gets what a
 * thread of the program has: a record of the collector, a Thread object (which
 * Thread.CurrentThread returns), its own [ThreadStatic] fields, and what a thread waits
 * with. It keeps them from call to call, until it gives them back (cs2x_thread_detach of
 * cs2x_library.h) or the program ends: nothing tells the program that a thread of the host
 * has ended.
 *
 * While it runs code of the program it is a thread like any other. While it is back in the
 * host it holds no reference, since only numbers and structs of numbers cross, and the
 * collector leaves it alone (cs2x_gc_host_enter and cs2x_gc_host_leave of the adapter).
 *
 * cs2x_host_depth counts the calls from outside that are open on the thread. A thread of
 * the program has 1 from its start, so a call that comes back in through the host (Main
 * calls a function of the host, which calls an exported method) is on a thread that is
 * inside already, and only counts.
 *
 * An exception does not leave an exported method: the chain of try frames is empty while the
 * method runs, so one that nothing in the method catches is an exception nothing caught and
 * ends the program, as it does in .NET. The frames of the caller come back when it returns.
 *
 * The Thread object: a background thread, so the program does not wait for the host at its
 * end. Its ManagedThreadId is a number of a range of its own, counted here, because the
 * program counts the ones of the threads it makes itself.
 */
#define CS2X_HOST_FIRST_ID 0x40000000

static const cs2x_type* cs2x_host_thread_type = NULL;
static cs2x_int32 cs2x_host_last_id = CS2X_HOST_FIRST_ID - 1;
static CS2X_THREAD_LOCAL int cs2x_host_depth = 0;

/* The Thread object of the calling thread, which the program did not start. The thread is inside. */
static void cs2x_host_attach(void)
{
    cs2x_thread* thread;
#if defined(CS2X_SHADOW_STACK)
    /* With a shadow stack nothing of this function is looked at: the object is held in a frame of the chain until it is in the list. */
    struct { cs2x_shadow_frame link; cs2x_thread* thread; } roots;
    roots.thread = NULL;
    CS2X_SHADOW_PUSH(roots);
#endif
    thread = (cs2x_thread*)cs2x_gc_alloc(sizeof(cs2x_thread));
    if (thread == NULL) cs2x_fatal("out of memory");
#if defined(CS2X_SHADOW_STACK)
    roots.thread = thread;
#endif
    thread->object.type = cs2x_host_thread_type;
#if defined(CS2X_GC_PORTABLE)
    if (cs2x_host_thread_type == NULL) CS2X_TYPED(thread, &cs2x_main_thread_type);
#endif
    thread->state = CS2X_THREAD_RUNNING;
    thread->background = 1;
    thread->begun = 1;

    /* The object is held by this function until it is in the list: its static fields are allocated next. */
    thread->statics = cs2x_new_statics();
    thread->event = cs2x_new_event();
    cs2x_short_enter(&cs2x_threads_lock);
    thread->id = ++cs2x_host_last_id;
    cs2x_list_add(thread);
    cs2x_short_exit(&cs2x_threads_lock);
#if defined(CS2X_SHADOW_STACK)
    CS2X_SHADOW_POP(roots);
#endif

    cs2x_self = thread;
    cs2x_exception_place = &thread->exception;
    cs2x_thread_statics = thread->statics;
}

void cs2x_host_enter(cs2x_host_call* call)
{
    call->frames = cs2x_try_top;
    cs2x_try_top = NULL;
    if (cs2x_host_depth++ > 0) return;
    cs2x_gc_host_enter((char*)(call + 1));
    if (cs2x_self == NULL) cs2x_host_attach();
}

void cs2x_host_leave(cs2x_host_call* call)
{
    cs2x_try_top = call->frames;
    if (--cs2x_host_depth > 0) return;
    cs2x_gc_host_leave();
}

/*
 * cs2x_thread_detach: for a thread of the host that is done calling. It does nothing on a
 * thread of the program, on a thread that has not called, and inside a call.
 */
void cs2x_host_detach(void)
{
    cs2x_thread* thread = cs2x_self;
    cs2x_host_call here;
    void* event;
    if (cs2x_host_depth != 0 || thread == NULL) return;

    /* The thread ends as far as the program can tell, which it does inside: it reads the list and wakes threads. */
    cs2x_gc_host_enter((char*)(&here + 1));

    /* Once it is out of the list nothing holds the object, so nothing of it is read or written after that: it is the key of a wait alone. */
    cs2x_short_enter(&cs2x_threads_lock);
    event = thread->event;
    thread->event = NULL;
    cs2x_shared_write(&thread->state, CS2X_THREAD_STOPPED);
    cs2x_list_remove(thread);
    cs2x_short_exit(&cs2x_threads_lock);
    cs2x_wake(thread, 1);
    cs2x_wake(&cs2x_threads, 1);
    cs2x_os_event_close(event);
    cs2x_self = NULL;
    cs2x_exception_place = &cs2x_main_exception;
    cs2x_thread_statics = NULL;
    cs2x_gc_host_leave();
    cs2x_gc_host_detach();
}

#endif /* cs2x-feature */
/* True while a foreground thread other than the main thread has not ended. */
static int cs2x_foreground_threads(void* unused)
{
    cs2x_thread* thread;
    int found = 0;
    (void)unused;
    cs2x_short_enter(&cs2x_threads_lock);
    for (thread = cs2x_threads; thread != NULL && !found; thread = thread->next)
    {
        found = thread != cs2x_main && !thread->background;
    }
    cs2x_short_exit(&cs2x_threads_lock);
    return found;
}

void cs2x_threads_init(const cs2x_type* thread_type, size_t statics_size)
{
    cs2x_thread* thread = (cs2x_thread*)cs2x_gc_alloc(sizeof(cs2x_thread));
    if (thread == NULL) cs2x_fatal("out of memory");
    cs2x_os_clock_init();
    cs2x_statics_size = statics_size;
    thread->object.type = thread_type;
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    if (thread_type == NULL) CS2X_TYPED(thread, &cs2x_main_thread_type);
    cs2x_gc_add_roots(&cs2x_main, 1, sizeof(cs2x_thread*));

    /* Held from here on: its static fields are allocated next, and with a shadow stack nothing of this function is looked at. */
    cs2x_main = thread;
    cs2x_gc_add_roots(&cs2x_threads, 1, sizeof(cs2x_thread*));
    cs2x_monitor_roots();
#else /* cs2x-feature */
#endif /* cs2x-feature */
    thread->id = 1;
    thread->state = CS2X_THREAD_RUNNING;
    thread->begun = 1;
    thread->statics = cs2x_new_statics();
    thread->event = cs2x_new_event();
    cs2x_thread_statics = thread->statics;
    cs2x_main = thread;
    cs2x_self = thread;
    cs2x_list_add(thread);
#if defined(CS2X_HOST_THREADS) /* cs2x-feature: host-threads */
    cs2x_host_thread_type = thread_type;
    cs2x_host_depth = 1;
#endif /* cs2x-feature */
}

void cs2x_thread_start(cs2x_thread* thread)
{
    thread->statics = cs2x_new_statics();
    thread->event = cs2x_new_event();
    cs2x_short_enter(&cs2x_threads_lock);
    thread->state = CS2X_THREAD_RUNNING;
    cs2x_list_add(thread);
    cs2x_short_exit(&cs2x_threads_lock);
    if (!cs2x_gc_thread_start(thread)) cs2x_fatal("a thread could not be started: the system has no memory for it");
}

/*
 * What a new thread runs. Its chain of try frames starts empty, so an exception that nothing
 * in the thread catches ends the program, as in .NET; it can never reach a frame of another
 * thread.
 */
void cs2x_thread_main(cs2x_thread* thread)
{
    void* event;
    cs2x_self = thread;
    cs2x_try_top = NULL;
    cs2x_exception_place = &thread->exception;
    cs2x_thread_statics = thread->statics;
    thread->begun = 1;
#if defined(CS2X_HOST_THREADS) /* cs2x-feature: host-threads */
    cs2x_host_depth = 1;
#endif /* cs2x-feature */

    cs2x_thread_run(thread);

    cs2x_short_enter(&cs2x_threads_lock);
    cs2x_list_remove(thread);
    cs2x_shared_write(&thread->state, CS2X_THREAD_STOPPED);
    cs2x_short_exit(&cs2x_threads_lock);

    /* The threads that join it, and the main thread when it waits for the end of the program. */
    cs2x_wake(thread, 1);
    cs2x_wake(&cs2x_threads, 1);

    /* Nothing sets the event from here on: only a thread that waits is ever woken. */
    event = thread->event;
    thread->event = NULL;
    cs2x_os_event_close(event);
}

void cs2x_threads_exit(void)
{
    /* The main thread has ended as far as the program can tell: a thread that joins it goes on. */
    cs2x_shared_write(&cs2x_main->state, CS2X_THREAD_STOPPED);
    cs2x_wake(cs2x_main, 1);

    /*
     * Every thread that ends wakes this one. IsBackground is a field a thread can set at any
     * time without anybody being told, so the main thread also looks again by itself.
     */
    while (cs2x_foreground_threads(NULL)) (void)cs2x_wait(&cs2x_threads, cs2x_foreground_threads, NULL, 100);
}

cs2x_thread* cs2x_thread_current(void)
{
    return cs2x_self;
}

static int cs2x_thread_has_not_ended(void* thread)
{
    return cs2x_shared_read(&((cs2x_thread*)thread)->state) != CS2X_THREAD_STOPPED;
}

void cs2x_thread_join(cs2x_thread* thread)
{
    (void)cs2x_thread_join_timeout(thread, -1);
}

cs2x_bool cs2x_thread_join_timeout(cs2x_thread* thread, cs2x_int32 milliseconds)
{
    cs2x_int64 end = 0;
    cs2x_int32 state = cs2x_shared_read(&thread->state);
    if (state == CS2X_THREAD_STOPPED) return 1;
    /* A thread that was never started: .NET raises ThreadStateException, which the core library does with argument checks. */
    if (state == CS2X_THREAD_UNSTARTED) return 0;
    if (milliseconds == 0) return 0;
    if (milliseconds > 0) end = cs2x_now() + (cs2x_int64)milliseconds * 1000;
    while (cs2x_thread_has_not_ended(thread))
    {
        cs2x_int32 left = -1;
        if (milliseconds > 0)
        {
            cs2x_int64 now = cs2x_now();
            if (now >= end) return 0;
            left = cs2x_time_left(end, now);
        }
        (void)cs2x_wait(thread, cs2x_thread_has_not_ended, thread, left);
    }
    return 1;
}

void cs2x_thread_sleep(cs2x_int32 milliseconds)
{
#if defined(CS2X_GC_COOPERATIVE) /* cs2x-feature: threads-cooperative */
    (void)cs2x_gc_wait(cs2x_os_sleep, NULL, milliseconds < 0 ? CS2X_INFINITE : (unsigned long)milliseconds);
#else /* cs2x-feature */
    (void)cs2x_os_sleep(NULL, milliseconds < 0 ? CS2X_INFINITE : (unsigned long)milliseconds);
#endif /* cs2x-feature */
}

cs2x_bool cs2x_thread_yield(void)
{
    return (cs2x_bool)(cs2x_os_yield() != 0);
}

/* ---- System.Threading.Lock --------------------------------------------------------------------- */

/*
 * "owner" is only ever compared with the running thread, and only the thread that holds the
 * lock writes it, so a thread that does not hold the lock cannot read its own address there.
 */
void cs2x_lock_enter(cs2x_lock* lock)
{
    cs2x_thread* self = cs2x_self;
    if (cs2x_interlocked_compare_exchange_32(&lock->state, 1, 0) != 0)
    {
        if (lock->owner == self)
        {
            lock->count++;
            return;
        }
        (void)cs2x_word_wait(&lock->state, -1);
    }
    lock->owner = self;
    lock->count = 1;
}

cs2x_bool cs2x_lock_try_enter(cs2x_lock* lock, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_self;
    if (cs2x_interlocked_compare_exchange_32(&lock->state, 1, 0) != 0)
    {
        if (lock->owner == self)
        {
            lock->count++;
            return 1;
        }
        if (milliseconds == 0 || !cs2x_word_wait(&lock->state, milliseconds)) return 0;
    }
    lock->owner = self;
    lock->count = 1;
    return 1;
}

void cs2x_lock_exit(cs2x_lock* lock)
{
    /* Leaving a lock the thread does not hold raises SynchronizationLockException in .NET; here it does nothing. */
    if (lock->owner != cs2x_self) return;
    if (--lock->count > 0) return;
    lock->owner = NULL;
    cs2x_word_exit(&lock->state);
}

void cs2x_lock_exit_cleanup(void* lock)
{
    cs2x_lock_exit((cs2x_lock*)lock);
}

cs2x_bool cs2x_lock_is_held(cs2x_lock* lock)
{
    return (cs2x_bool)(lock->owner == cs2x_self);
}

/* ---- The lock of any object -------------------------------------------------------------------- */

/*
 * Objects have no room for a lock, so the lock of an object that is not a
 * System.Threading.Lock is an entry of a table by the object's address, which only exists
 * while the lock is held or waited for. A part of the table (its entries for some addresses)
 * is guarded by a short lock, so two threads only meet there when their objects fall into the
 * same part. Entries are collector memory that the table refers to: that is what keeps a
 * locked object alive. An entry that is not in use waits in its part for the next object.
 */
typedef struct cs2x_monitor {
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
    cs2x_object header;        /* its type says where the references are */
#else /* cs2x-feature */
#endif /* cs2x-feature */
    struct cs2x_monitor* next; /* in its part of the table, or in the unused entries of that part */
    cs2x_object* object;
    cs2x_thread* owner;
    cs2x_int32 count;
    cs2x_int32 waiters;         /* threads that want the lock */
    cs2x_int32 pulse_waiters;   /* threads in Monitor.Wait that are not back yet; its address is the key they wait for */
} cs2x_monitor;

typedef struct cs2x_monitor_part {
    cs2x_short_lock lock;
    cs2x_monitor* first;
    cs2x_monitor* unused;
} cs2x_monitor_part;

#define CS2X_MONITOR_PARTS 256

static cs2x_monitor_part cs2x_monitors[CS2X_MONITOR_PARTS];

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
static const cs2x_uint32 cs2x_monitor_references[1] = {
    CS2X_REF_SLOT(offsetof(cs2x_monitor, next), 0) | CS2X_REF_SLOT(offsetof(cs2x_monitor, object), 0) | CS2X_REF_SLOT(offsetof(cs2x_monitor, owner), 0)
};
static const cs2x_type cs2x_monitor_type = { NULL, "lock of an object", sizeof(cs2x_monitor), 0, CS2X_TYPE_CLASS, cs2x_monitor_references };

/* The table is a root: its entries are what keeps a locked object alive. */
static void cs2x_monitor_roots(void)
{
    cs2x_gc_add_roots(&cs2x_monitors[0].first, CS2X_MONITOR_PARTS, sizeof(cs2x_monitor_part));
    cs2x_gc_add_roots(&cs2x_monitors[0].unused, CS2X_MONITOR_PARTS, sizeof(cs2x_monitor_part));
}

#else /* cs2x-feature */
#endif /* cs2x-feature */
static cs2x_monitor_part* cs2x_monitor_part_of(cs2x_object* object)
{
    size_t address = (size_t)object;
    return &cs2x_monitors[((address >> 4) ^ (address >> 12)) & (CS2X_MONITOR_PARTS - 1)];
}

/* The part is locked. */
static cs2x_monitor* cs2x_monitor_find(cs2x_monitor_part* part, cs2x_object* object)
{
    cs2x_monitor* monitor = part->first;
    while (monitor != NULL && monitor->object != object) monitor = monitor->next;
    return monitor;
}

/* The part is locked. An entry nobody holds or waits for leaves the table. */
static void cs2x_monitor_release(cs2x_monitor_part* part, cs2x_monitor* monitor)
{
    cs2x_monitor** link = &part->first;
    while (*link != NULL && *link != monitor) link = &(*link)->next;
    if (*link != NULL) *link = monitor->next;
    monitor->object = NULL;
    monitor->next = part->unused;
    part->unused = monitor;
}

static int cs2x_monitor_is_held(void* monitor)
{
    return ((cs2x_monitor*)monitor)->owner != NULL;
}


void cs2x_monitor_enter(cs2x_object* object)
{
    (void)cs2x_monitor_try_enter(object, -1);
}

cs2x_bool cs2x_monitor_try_enter(cs2x_object* object, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_self;
    cs2x_monitor_part* part = cs2x_monitor_part_of(object);
    cs2x_monitor* monitor;
    cs2x_monitor* fresh = NULL;
    cs2x_int64 end = 0;
#if defined(CS2X_ARGUMENT_CHECKS)
    /* .NET raises ArgumentNullException here; without the check the lock of "no object" is a lock like any other. */
    if (object == NULL)
    {
        CS2X_AUDIT("--argument-checks");
        cs2x_throw_null_reference();
        return 0;
    }
#endif

    for (;;)
    {
        cs2x_short_enter(&part->lock);
        monitor = cs2x_monitor_find(part, object);
        if (monitor != NULL) break;

        /* Nobody holds it: it gets an entry, held by this thread. */
        monitor = part->unused;
        if (monitor != NULL)
        {
            part->unused = monitor->next;
        }
        else if (fresh != NULL)
        {
            monitor = fresh;
            fresh = NULL;
        }
        else
        {
            /* The part has no entry left. Memory is not asked for while a short lock is held. */
            cs2x_short_exit(&part->lock);
            fresh = (cs2x_monitor*)cs2x_gc_alloc(sizeof(cs2x_monitor));
            if (fresh == NULL) cs2x_fatal("out of memory");
#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
            CS2X_TYPED(fresh, &cs2x_monitor_type);
#else /* cs2x-feature */
#endif /* cs2x-feature */
            continue;
        }
        monitor->object = object;
        monitor->owner = self;
        monitor->count = 1;
        monitor->waiters = 0;
        monitor->pulse_waiters = 0;
        monitor->next = part->first;
        part->first = monitor;
        cs2x_short_exit(&part->lock);
        return 1;
    }

    /* The part is locked and the object has an entry. One that was made for nothing stays with the part. */
    if (fresh != NULL)
    {
        fresh->object = NULL;
        fresh->next = part->unused;
        part->unused = fresh;
    }
    if (monitor->owner == self)
    {
        monitor->count++;
        cs2x_short_exit(&part->lock);
        return 1;
    }
    if (monitor->owner == NULL)
    {
        /* Left a moment ago, with threads waiting for it that have not come yet, or left by threads that wait for a pulse. */
        monitor->owner = self;
        monitor->count = 1;
        cs2x_short_exit(&part->lock);
        return 1;
    }
    if (milliseconds == 0)
    {
        cs2x_short_exit(&part->lock);
        return 0;
    }

    /* Another thread holds it. The entry stays in the table while this thread is counted as waiting for it. */
    monitor->waiters++;
    cs2x_short_exit(&part->lock);
    if (milliseconds > 0) end = cs2x_now() + (cs2x_int64)milliseconds * 1000;
    for (;;)
    {
        cs2x_int32 left = -1;
        cs2x_short_enter(&part->lock);
        if (monitor->owner == NULL)
        {
            monitor->owner = self;
            monitor->count = 1;
            monitor->waiters--;
            cs2x_short_exit(&part->lock);
            return 1;
        }
        if (milliseconds > 0)
        {
            cs2x_int64 now = cs2x_now();
            if (now >= end)
            {
                monitor->waiters--;
                cs2x_short_exit(&part->lock);
                return 0;
            }
            left = cs2x_time_left(end, now);
        }
        cs2x_short_exit(&part->lock);
        (void)cs2x_wait(monitor, cs2x_monitor_is_held, monitor, left);
    }
}

void cs2x_monitor_exit(cs2x_object* object)
{
    cs2x_monitor_part* part = cs2x_monitor_part_of(object);
    cs2x_monitor* monitor;
    cs2x_short_enter(&part->lock);
    monitor = cs2x_monitor_find(part, object);
    if (monitor == NULL || monitor->owner != cs2x_self || --monitor->count > 0)
    {
        cs2x_short_exit(&part->lock);
        return;
    }
    monitor->owner = NULL;
    if (monitor->waiters > 0)
    {
        /* The entry stays for them. One is woken; when another thread is faster, that one wakes the next when it leaves. */
        cs2x_short_exit(&part->lock);
        cs2x_wake(monitor, 0);
        return;
    }
    /* Threads that wait for a pulse come back to this entry. */
    if (monitor->pulse_waiters == 0) cs2x_monitor_release(part, monitor);
    cs2x_short_exit(&part->lock);
}

void cs2x_monitor_exit_cleanup(void* object)
{
    cs2x_monitor_exit((cs2x_object*)object);
}

cs2x_bool cs2x_monitor_is_entered(cs2x_object* object)
{
    cs2x_monitor_part* part = cs2x_monitor_part_of(object);
    cs2x_monitor* monitor;
    cs2x_bool entered;
    cs2x_short_enter(&part->lock);
    monitor = cs2x_monitor_find(part, object);
    entered = (cs2x_bool)(monitor != NULL && monitor->owner == cs2x_self);
    cs2x_short_exit(&part->lock);
    return entered;
}

/* ---- Monitor.Wait, Pulse and PulseAll ----------------------------------------------------------- */

/*
 * See cs2x_threads.h. The threads that wait for a pulse of an object are in a queue of waiting
 * threads like every other (see "Waiting"), under a key of their own, the address of
 * pulse_waiters in the object's entry. A pulse wakes the first of them or all; a woken thread
 * then waits for the lock like any thread that wants it.
 *
 * A wait of no time at all cannot be pulsed, so it is not put in that queue: it leaves the
 * lock, gives up the processor once, and takes the lock again. It does so even when no thread
 * wants the lock at that moment: a thread that asks in a loop of such waits whether something
 * has happened would otherwise hold the lock all the time, also while the system runs other
 * threads in its place, and the thread that is to make it happen could wait very long.
 */
cs2x_bool cs2x_monitor_wait(cs2x_object* object, cs2x_int32 milliseconds)
{
    cs2x_thread* self = cs2x_self;
    cs2x_monitor_part* part = cs2x_monitor_part_of(object);
    cs2x_monitor* monitor;
    cs2x_wait_queue* queue = NULL;
    void* key;
    cs2x_int32 count;
    cs2x_int32 wanted;
    int pulsed = 0;

    cs2x_short_enter(&part->lock);
    monitor = cs2x_monitor_find(part, object);
    if (monitor == NULL || monitor->owner != self)
    {
        /* Only the thread that holds the lock can wait. */
        cs2x_short_exit(&part->lock);
        return 0;
    }

    if (milliseconds != 0)
    {
        /*
         * Into the queue first, out of the lock second: a thread can only pulse while it holds
         * the lock, so every pulse from now on finds this thread. The entry stays in the table
         * while pulse_waiters counts it.
         */
        key = &monitor->pulse_waiters;
        queue = cs2x_wait_queue_of(key);
        cs2x_short_enter(&queue->lock);
        cs2x_wait_enqueue(queue, self, key);
        cs2x_short_exit(&queue->lock);
        monitor->pulse_waiters++;
    }
    else
    {
        /* It wants the lock back at once, and is counted for that from here on: the entry has to stay. */
        monitor->waiters++;
    }

    /* Leaves the lock, however often it was entered. */
    count = monitor->count;
    wanted = monitor->waiters - (milliseconds == 0);
    monitor->owner = NULL;
    monitor->count = 0;
    cs2x_short_exit(&part->lock);
    if (wanted > 0) cs2x_wake(monitor, 0);

    if (milliseconds != 0) pulsed = cs2x_wait_sleep(self, queue, milliseconds);
    else (void)cs2x_os_yield();

    /* Pulsed or out of time: from here on it is a thread that wants the lock, like any other. */
    cs2x_short_enter(&part->lock);
    if (milliseconds != 0)
    {
        monitor->pulse_waiters--;
        monitor->waiters++;
    }
    while (monitor->owner != NULL)
    {
        cs2x_short_exit(&part->lock);
        (void)cs2x_wait(monitor, cs2x_monitor_is_held, monitor, -1);
        cs2x_short_enter(&part->lock);
    }
    monitor->owner = self;
    monitor->count = count;
    monitor->waiters--;
    cs2x_short_exit(&part->lock);
    return (cs2x_bool)pulsed;
}

static void cs2x_monitor_pulse_threads(cs2x_object* object, int all)
{
    cs2x_monitor_part* part = cs2x_monitor_part_of(object);
    cs2x_monitor* monitor;
    cs2x_int32 waiting = 0;
    cs2x_short_enter(&part->lock);
    monitor = cs2x_monitor_find(part, object);
    if (monitor != NULL && monitor->owner == cs2x_self) waiting = monitor->pulse_waiters;
    cs2x_short_exit(&part->lock);

    /* This thread holds the lock, so the entry stays where it is. */
    if (waiting > 0) cs2x_wake(&monitor->pulse_waiters, all);
}

void cs2x_monitor_pulse(cs2x_object* object)
{
    cs2x_monitor_pulse_threads(object, 0);
}

void cs2x_monitor_pulse_all(cs2x_object* object)
{
    cs2x_monitor_pulse_threads(object, 1);
}

/* ---- Events ------------------------------------------------------------------------------------- */

/*
 * See cs2x_threads.h. The state is the key the waiting threads are found by. What makes an
 * event exact is that Set looks for a waiting thread and changes the state in one step
 * (cs2x_wait_take), and that a thread which finds the event not set gets into the queue in
 * one step with that look (cs2x_wait). What makes it fast is that neither is needed in the
 * common cases: waiting for an event that is set is one read (manual) or one
 * compare-and-exchange (auto), and setting one that is set is one read.
 */
static int cs2x_event_is_not_set(void* state)
{
    return cs2x_volatile_read_32((cs2x_int32*)state) == 0;
}

/* An event that resets itself: finding it set and taking that are one instruction, so two threads cannot both take one Set. */
static int cs2x_event_is_not_taken(void* state)
{
    return cs2x_interlocked_compare_exchange_32((cs2x_int32*)state, 0, 1) != 1;
}

void cs2x_event_set(cs2x_int32* state, cs2x_bool manual_reset)
{
    /* Set already: no thread waits for it (one only gets into the queue while it is not set). */
    if (cs2x_volatile_read_32(state) != 0) return;
    cs2x_wake_taken(cs2x_wait_take(state, manual_reset, state, !manual_reset));
}

void cs2x_event_reset(cs2x_int32* state)
{
    cs2x_volatile_write_32(state, 0);
}

cs2x_bool cs2x_event_wait(cs2x_int32* state, cs2x_bool manual_reset, cs2x_int32 milliseconds)
{
    if (manual_reset ? cs2x_volatile_read_32(state) != 0 : cs2x_interlocked_compare_exchange_32(state, 0, 1) == 1) return 1;
    if (milliseconds == 0) return 0;
    return (cs2x_bool)cs2x_wait(state, manual_reset ? cs2x_event_is_not_set : cs2x_event_is_not_taken, state, milliseconds);
}

/* ---- Atomic operations the compiler has no instruction for -------------------------------------- */

#if defined(_MSC_VER) && !defined(__GNUC__) && !defined(__clang__)

void cs2x_memory_barrier(void)
{
    /* An exchange is a full barrier on every processor Visual C++ has. */
    long volatile place = 0;
    (void)_InterlockedExchange(&place, 1);
}

#if !defined(_WIN64)

/*
 * The first read of a 64-bit value is two instructions on a 32-bit processor and may see half
 * of a write; the compare-and-exchange then fails and the loop goes around.
 */
cs2x_int64 cs2x_atomic_add_64(cs2x_int64 volatile* place, cs2x_int64 value)
{
    cs2x_int64 old;
    cs2x_int64 sum;
    do
    {
        old = *place;
        sum = (cs2x_int64)((cs2x_uint64)old + (cs2x_uint64)value);
    } while (_InterlockedCompareExchange64(place, sum, old) != old);
    return sum;
}

cs2x_int64 cs2x_atomic_exchange_64(cs2x_int64 volatile* place, cs2x_int64 value)
{
    cs2x_int64 old;
    do
    {
        old = *place;
    } while (_InterlockedCompareExchange64(place, value, old) != old);
    return old;
}

#endif

#endif
