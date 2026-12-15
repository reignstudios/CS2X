/*
 * cs2x_vectors.c - the functions of cs2x_vectors.h for a compiler in C89 mode.
 *
 * With C99 or later the functions are static inline functions of the header and this file is
 * empty. In C89, multi-file output has them here once (see CS2X_VECTOR_FUNCTION in the header);
 * single-file output has them in its one file.
 */
#define CS2X_VECTORS_SOURCE
#include "cs2x_vectors.h"

/* A translation unit must declare something. */
typedef int cs2x_vectors_translation_unit;
