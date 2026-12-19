/*
 * cs2x_files.c - the files of System.IO.FileStream for the CS2X C emitter. See cs2x_files.h.
 *
 * A file is a FILE of the C library (fopen, fread, fwrite, fseek, fflush, fclose), which is
 * C89 and so the same code on every platform, with the buffer of the C library in front of
 * the system. What C89 does not have is added for the systems that have it:
 *
 *   Windows        The name of the file is given as it is, in UTF-16 (_wfsopen), and with it
 *                  what other programs may do with the file while it is open (FileShare).
 *                  Places in a file are 64 bits (_fseeki64, _ftelli64).
 *   Linux, macOS   The name is given in UTF-8. Places are 64 bits (fseeko, ftello). FileShare
 *                  means nothing: these systems let every program open a file.
 *   anything else  The name is given in UTF-8, and places are a long of C (fseek, ftell).
 *                  Whether there are files at all is up to the host: a program for a
 *                  browser has the files its host gives it, which may be none that last.
 *
 * C opens a file in one of a few ways ("rb", "r+b", "wb", "w+b", "ab"), and a FileMode with
 * a FileAccess is made of them:
 *
 *   CreateNew      the file must not exist; then as Create
 *   Create         "wb", or "w+b" when the file is also read: made, or emptied
 *   Open           "rb", or "r+b" when the file is also written: the file must exist
 *   OpenOrCreate   as Open, and as Create when there is no such file
 *   Truncate       the file must exist; then as Create
 *   Append         "ab": made when it is not there, and every write goes to its end
 *
 * Whether a file exists is found by opening it for reading, which C89 can do, so another
 * program may make or remove the file between that and the open that follows. "r+b" opens
 * for reading as well, so a file that is opened to be written without being emptied needs
 * the right to be read.
 */
#include "cs2x_files.h"

#include <errno.h>
#include <limits.h>
#include <stdio.h>
#include <stdlib.h>

#define CS2X_FILE(file) ((FILE*)(size_t)(file))

#if defined(_WIN32)

#include <share.h>
#include <wchar.h>

/* A string of CS2X is UTF-16 with a zero at its end, which is what Windows takes. */
static FILE* cs2x_file_stream(cs2x_string* path, const char* how, cs2x_int32 share)
{
    wchar_t wide[4];
    int i;
    /* FileShare says what others may do; the C library is told what they may not. */
    int deny = (share & 3) == 3 ? _SH_DENYNO : (share & 3) == 1 ? _SH_DENYWR : (share & 3) == 2 ? _SH_DENYRD : _SH_DENYRW;
    for (i = 0; i < 3 && how[i] != 0; i++) wide[i] = (wchar_t)how[i];
    wide[i] = 0;
    return _wfsopen((const wchar_t*)path->chars, wide, deny);
}

#define CS2X_FILE_SEEK(stream, offset, origin) _fseeki64(stream, offset, origin)
#define CS2X_FILE_TELL(stream) ((cs2x_int64)_ftelli64(stream))

#else

/* The name in UTF-8; a half of a pair that stands alone becomes U+FFFD. */
static FILE* cs2x_file_stream(cs2x_string* path, const char* how, cs2x_int32 share)
{
    unsigned char* name = (unsigned char*)malloc((size_t)path->length * 3 + 1);
    size_t used = 0;
    cs2x_int32 i;
    FILE* stream;
    (void)share;
    if (name == NULL) return NULL;
    for (i = 0; i < path->length; i++)
    {
        unsigned long code = path->chars[i];
        if (code >= 0xD800ul && code <= 0xDBFFul && i + 1 < path->length && path->chars[i + 1] >= 0xDC00u && path->chars[i + 1] <= 0xDFFFu)
        {
            code = 0x10000ul + ((code - 0xD800ul) << 10) + ((unsigned long)path->chars[i + 1] - 0xDC00ul);
            i++;
        }
        else if (code >= 0xD800ul && code <= 0xDFFFul)
        {
            code = 0xFFFDul;
        }

        if (code < 0x80ul)
        {
            name[used++] = (unsigned char)code;
        }
        else if (code < 0x800ul)
        {
            name[used++] = (unsigned char)(0xC0ul | (code >> 6));
            name[used++] = (unsigned char)(0x80ul | (code & 0x3Ful));
        }
        else if (code < 0x10000ul)
        {
            name[used++] = (unsigned char)(0xE0ul | (code >> 12));
            name[used++] = (unsigned char)(0x80ul | ((code >> 6) & 0x3Ful));
            name[used++] = (unsigned char)(0x80ul | (code & 0x3Ful));
        }
        else
        {
            name[used++] = (unsigned char)(0xF0ul | (code >> 18));
            name[used++] = (unsigned char)(0x80ul | ((code >> 12) & 0x3Ful));
            name[used++] = (unsigned char)(0x80ul | ((code >> 6) & 0x3Ful));
            name[used++] = (unsigned char)(0x80ul | (code & 0x3Ful));
        }
    }
    name[used] = 0;
    stream = fopen((const char*)name, how);
    free(name);
    return stream;
}

#if defined(CS2X_LINUX) || defined(CS2X_MACOS)
#include <sys/types.h>
#define CS2X_FILE_SEEK(stream, offset, origin) fseeko(stream, (off_t)(offset), origin)
#define CS2X_FILE_TELL(stream) ((cs2x_int64)ftello(stream))
#else
#define CS2X_FILE_SEEK(stream, offset, origin) ((offset) > (cs2x_int64)LONG_MAX || (offset) < (cs2x_int64)LONG_MIN ? -1 : fseek(stream, (long)(offset), origin))
#define CS2X_FILE_TELL(stream) ((cs2x_int64)ftell(stream))
#endif

#endif

/* True when the open that just failed did so because there is no such file. */
static int cs2x_file_is_missing(void)
{
#if defined(ENOENT)
    return errno == ENOENT;
#else
    return 1;
#endif
}

cs2x_int64 cs2x_file_open(cs2x_string* path, cs2x_int32 mode, cs2x_int32 access, cs2x_int32 share)
{
    const char* existing = (access & 2) != 0 ? "r+b" : "rb";
    const char* made = (access & 1) != 0 ? "w+b" : "wb";
    FILE* stream = NULL;

    if (mode == 1 || mode == 5)
    {
        /* CreateNew and Truncate: whether the file is there decides, and only that. */
        FILE* probe = cs2x_file_stream(path, "rb", 3);
        if (probe != NULL)
        {
            fclose(probe);
            if (mode == 1) return CS2X_FILE_EXISTS;
        }
        else
        {
            if (!cs2x_file_is_missing()) return CS2X_FILE_FAILED;
            if (mode == 5) return CS2X_FILE_NOT_FOUND;
        }
        stream = cs2x_file_stream(path, made, share);
    }
    else if (mode == 2)
    {
        stream = cs2x_file_stream(path, made, share);
    }
    else if (mode == 3 || mode == 4)
    {
        stream = cs2x_file_stream(path, existing, share);
        if (stream == NULL)
        {
            if (!cs2x_file_is_missing()) return CS2X_FILE_FAILED;
            if (mode == 3) return CS2X_FILE_NOT_FOUND;
            stream = cs2x_file_stream(path, made, share);
        }
    }
    else if (mode == 6)
    {
        stream = cs2x_file_stream(path, "ab", share);
        /* Where a file opened this way stands before its first write is up to the C library; FileStream stands at the end. */
        if (stream != NULL) CS2X_FILE_SEEK(stream, 0, SEEK_END);
    }

    if (stream == NULL) return CS2X_FILE_FAILED;
    return (cs2x_int64)(size_t)stream;
}

cs2x_int32 cs2x_file_read(cs2x_int64 file, cs2x_array* buffer, cs2x_int32 offset, cs2x_int32 count)
{
    char* bytes = (char*)buffer + buffer->object.type->data_offset + offset;
    return (cs2x_int32)fread(bytes, 1, (size_t)count, CS2X_FILE(file));
}

cs2x_int32 cs2x_file_write(cs2x_int64 file, cs2x_array* buffer, cs2x_int32 offset, cs2x_int32 count)
{
    const char* bytes = (const char*)buffer + buffer->object.type->data_offset + offset;
    return (cs2x_int32)fwrite(bytes, 1, (size_t)count, CS2X_FILE(file));
}

cs2x_int32 cs2x_file_read_byte(cs2x_int64 file)
{
    int value = fgetc(CS2X_FILE(file));
    return value == EOF ? -1 : (cs2x_int32)value;
}

cs2x_bool cs2x_file_write_byte(cs2x_int64 file, cs2x_uint8 value)
{
    return (cs2x_bool)(fputc(value, CS2X_FILE(file)) != EOF);
}

cs2x_bool cs2x_file_flush(cs2x_int64 file)
{
    return (cs2x_bool)(fflush(CS2X_FILE(file)) == 0);
}

cs2x_bool cs2x_file_close(cs2x_int64 file)
{
    return (cs2x_bool)(fclose(CS2X_FILE(file)) == 0);
}

cs2x_int64 cs2x_file_seek(cs2x_int64 file, cs2x_int64 offset, cs2x_int32 origin)
{
    FILE* stream = CS2X_FILE(file);
    if (CS2X_FILE_SEEK(stream, offset, origin == 0 ? SEEK_SET : origin == 1 ? SEEK_CUR : SEEK_END) != 0) return -1;
    return CS2X_FILE_TELL(stream);
}

cs2x_int64 cs2x_file_length(cs2x_int64 file)
{
    FILE* stream = CS2X_FILE(file);
    cs2x_int64 place = CS2X_FILE_TELL(stream);
    cs2x_int64 length;
    if (place < 0 || CS2X_FILE_SEEK(stream, 0, SEEK_END) != 0) return -1;
    length = CS2X_FILE_TELL(stream);
    if (CS2X_FILE_SEEK(stream, place, SEEK_SET) != 0) return -1;
    return length;
}
