/*
 * cs2x_clock.h - the clock of System.Diagnostics.Stopwatch for the CS2X C emitter.
 *
 * Only a program that uses Stopwatch gets this file and cs2x_clock.c: they are the native
 * feature "clock" of CS2X.CoreLib.C.csproj, which the class names with [CS2X.NativeFeature].
 */
#ifndef CS2X_CLOCK_H
#define CS2X_CLOCK_H

#include "cs2x_runtime.h"

/*
 * Stopwatch.GetTimestamp: the count of a clock that only goes forward, from some fixed point,
 * and is not changed when the time of the system is set.
 */
cs2x_int64 cs2x_stopwatch_timestamp(void);

/* Stopwatch.Frequency: how many counts of that clock are one second. */
cs2x_int64 cs2x_stopwatch_frequency(void);

#endif /* CS2X_CLOCK_H */
