/*
 * cs2x_processors.h - Environment.ProcessorCount for the CS2X C emitter.
 *
 * Only a program that reads Environment.ProcessorCount gets this file and cs2x_processors.c:
 * they are the native feature "processors" of CS2X.CoreLib.C.csproj, which the class
 * CS2X.Processors of the core library names.
 */
#ifndef CS2X_PROCESSORS_H
#define CS2X_PROCESSORS_H

#include "cs2x_runtime.h"

/* The logical processors the system has for the program, at least 1. */
cs2x_int32 cs2x_processor_count(void);

#endif /* CS2X_PROCESSORS_H */
