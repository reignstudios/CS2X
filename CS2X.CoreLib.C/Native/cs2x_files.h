/*
 * cs2x_files.h - the files of System.IO.FileStream for the CS2X C emitter.
 *
 * Only a program that uses FileStream gets this file and cs2x_files.c: they are the native
 * feature "files" of CS2X.CoreLib.C.csproj, which the class names with [CS2X.NativeFeature].
 *
 * A file is a FILE of the C library, which every platform of C has, and C# holds it as a
 * number. Nothing here checks its arguments: FileStream does, in C#, in a build that asks
 * for it (--argument-checks).
 */
#ifndef CS2X_FILES_H
#define CS2X_FILES_H

#include "cs2x_runtime.h"

/* What cs2x_file_open returns in place of a file. */
#define CS2X_FILE_NOT_FOUND (-1) /* the file has to exist and does not */
#define CS2X_FILE_EXISTS (-2)    /* the file must not exist and does */
#define CS2X_FILE_FAILED (-3)    /* the system did not open it: no right to, a folder that is not there, in use */

/*
 * Opens a file. The numbers are those of .NET: mode is a FileMode (CreateNew 1, Create 2,
 * Open 3, OpenOrCreate 4, Truncate 5, Append 6), access a FileAccess (Read 1, Write 2) and
 * share a FileShare (Read 1, Write 2). Returns the file, a number above zero, or one of the
 * three numbers above.
 */
cs2x_int64 cs2x_file_open(cs2x_string* path, cs2x_int32 mode, cs2x_int32 access, cs2x_int32 share);

/* Reads up to count bytes into the array at offset. Returns how many were read: fewer at the end of the file, and 0 there. */
cs2x_int32 cs2x_file_read(cs2x_int64 file, cs2x_array* buffer, cs2x_int32 offset, cs2x_int32 count);

/* Writes count bytes of the array from offset. Returns how many were written: fewer when the system refused. */
cs2x_int32 cs2x_file_write(cs2x_int64 file, cs2x_array* buffer, cs2x_int32 offset, cs2x_int32 count);

/* The next byte, or -1 at the end of the file. */
cs2x_int32 cs2x_file_read_byte(cs2x_int64 file);

/* Each returns 0 when the system refused. */
cs2x_bool cs2x_file_write_byte(cs2x_int64 file, cs2x_uint8 value);
cs2x_bool cs2x_file_flush(cs2x_int64 file);
cs2x_bool cs2x_file_close(cs2x_int64 file);

/*
 * Moves to offset from the start (origin 0), from where the file is (1) or from its end (2).
 * Returns the place from the start, or -1 when the system refused. With offset 0 and origin
 * 1 it only tells the place, and makes a read follow a write or a write a read, which C
 * does not allow without it.
 */
cs2x_int64 cs2x_file_seek(cs2x_int64 file, cs2x_int64 offset, cs2x_int32 origin);

/* The length of the file in bytes, with what was written and not yet flushed, or -1. */
cs2x_int64 cs2x_file_length(cs2x_int64 file);

#endif /* CS2X_FILES_H */
