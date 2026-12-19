/*
 * cs2x_clock.c - the clock of System.Diagnostics.Stopwatch for the CS2X C emitter. See cs2x_clock.h.
 *
 * C89 has no clock that measures real time finer than a second (time) and none that is not
 * changed when the time of the system is set; clock() counts the processor time of the
 * program, which is another thing. So each system is asked in its own way, and a system
 * without a part here has no Stopwatch: the program does not compile, which is better than
 * a Stopwatch that measures something else.
 *
 *   Windows             QueryPerformanceCounter and QueryPerformanceFrequency, which is what
 *                       .NET uses there. Both exist from Windows XP on and do not fail on it
 *                       or later (Microsoft: "QueryPerformanceCounter function").
 *   Linux, macOS        clock_gettime with CLOCK_MONOTONIC, in nanoseconds, which is what .NET
 *                       uses there (POSIX; macOS has it from 10.12 on).
 *   wasm-2.0, asmjs     emscripten_get_now, the clock of the host (performance.now in a browser),
 *                       in microseconds.
 *   Native Client       nothing yet.
 */
#include "cs2x_clock.h"

#if defined(_WIN32)

/* Declared by hand, as everywhere in this runtime: <windows.h> is not C89. */
extern int __stdcall QueryPerformanceCounter(cs2x_int64* count);
extern int __stdcall QueryPerformanceFrequency(cs2x_int64* frequency);

cs2x_int64 cs2x_stopwatch_timestamp(void)
{
    cs2x_int64 count = 0;
    QueryPerformanceCounter(&count);
    return count;
}

cs2x_int64 cs2x_stopwatch_frequency(void)
{
    cs2x_int64 frequency = 0;
    QueryPerformanceFrequency(&frequency);
    return frequency > 0 ? frequency : 1;
}

#elif defined(CS2X_LINUX) || defined(CS2X_MACOS)

#include <time.h>

cs2x_int64 cs2x_stopwatch_timestamp(void)
{
    struct timespec now;
    clock_gettime(CLOCK_MONOTONIC, &now);
    return (cs2x_int64)now.tv_sec * 1000000000 + (cs2x_int64)now.tv_nsec;
}

cs2x_int64 cs2x_stopwatch_frequency(void)
{
    return 1000000000;
}

#elif defined(__EMSCRIPTEN__)

#include <emscripten.h>

cs2x_int64 cs2x_stopwatch_timestamp(void)
{
    /* Milliseconds with a fraction, from a point the host chooses. */
    return (cs2x_int64)(emscripten_get_now() * 1000.0);
}

cs2x_int64 cs2x_stopwatch_frequency(void)
{
    return 1000000;
}

#else

#error "CS2X: System.Diagnostics.Stopwatch needs a clock that measures real time, and cs2x_clock.c has none for this platform."

#endif
