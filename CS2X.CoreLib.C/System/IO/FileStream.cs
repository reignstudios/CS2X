namespace System.IO
{
    // The numbers are those of .NET.
    public enum FileMode
    {
        CreateNew = 1,
        Create = 2,
        Open = 3,
        OpenOrCreate = 4,
        Truncate = 5,
        Append = 6
    }

    [Flags]
    public enum FileAccess
    {
        Read = 1,
        Write = 2,
        ReadWrite = 3
    }

    /// <summary>
    /// What other programs may do with a file while it is open. Windows keeps to it, but for
    /// Delete, which the C library cannot ask for. Every other system lets any program open a
    /// file, and the value means nothing there.
    /// </summary>
    [Flags]
    public enum FileShare
    {
        None = 0,
        Read = 1,
        Write = 2,
        ReadWrite = 3,
        Delete = 4
    }

    public enum SeekOrigin
    {
        Begin = 0,
        Current = 1,
        End = 2
    }

    public class IOException : SystemException
    {
        public IOException() : base("I/O error occurred.") { }
        public IOException(string message) : base(message) { }
        public IOException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class FileNotFoundException : IOException
    {
        public FileNotFoundException() : base("Unable to find the specified file.") { }
        public FileNotFoundException(string message) : base(message) { }
        public FileNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// A file that is read and written as bytes. It is a file of the C library, which is the
    /// same on every platform and has a buffer of its own (cs2x_files.c says what each system
    /// adds). Unlike .NET it is not a Stream: there is no such base class here.
    ///
    /// What the system refuses is an exception, as in .NET: a file that cannot be opened
    /// (FileNotFoundException where it has to exist and does not, IOException otherwise), and
    /// a write, a flush, a seek or a close that fails (IOException). What only a mistake of the
    /// program causes is checked with --argument-checks and not otherwise: a FileMode and a
    /// FileAccess that do not go together, a buffer that is null or too short, a file that is
    /// read though it was opened to be written, and a file that is used after it was closed.
    ///
    /// A file that is not closed stays open until the program ends; the C library then writes
    /// what is in its buffer. An instance must not be used by two threads at once, as in .NET.
    /// </summary>
    [CS2X.NativeFeature("files")]
    public class FileStream : IDisposable
    {
        // The FILE of the C library as a number; 0 once the file is closed.
        private long _file;
        private FileAccess _access;

        // C does not allow a read after a write, or a write after a read, without a seek in between.
        private const int None = 0;
        private const int Reading = 1;
        private const int Writing = 2;
        private int _last;

        public FileStream(string path, FileMode mode)
            : this(path, mode, mode == FileMode.Append ? FileAccess.Write : FileAccess.ReadWrite, FileShare.Read)
        {
        }

        public FileStream(string path, FileMode mode, FileAccess access)
            : this(path, mode, access, FileShare.Read)
        {
        }

        public FileStream(string path, FileMode mode, FileAccess access, FileShare share)
        {
#if CS2X_ARGUMENT_CHECKS
            if (path == null) CS2X.ArgumentChecks.ThrowNull("path");
            if (path.Length == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentException("The value cannot be an empty string. (Parameter 'path')");
            }
            if (mode < FileMode.CreateNew || mode > FileMode.Append)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("mode");
            }
            if (access < FileAccess.Read || access > FileAccess.ReadWrite)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("access");
            }
            if ((access & FileAccess.Write) == 0 && mode != FileMode.Open && mode != FileMode.OpenOrCreate)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentException("A file that is made, emptied or appended to has to be opened for writing.");
            }
            if (mode == FileMode.Append && access != FileAccess.Write)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentException("Append access can be requested only in write-only mode.");
            }
#endif
            long file = FileOpen(path, (int)mode, (int)access, (int)share);
            if (file == NotFound) throw new FileNotFoundException("Could not find file '" + path + "'.");
            if (file == Exists) throw new IOException("The file '" + path + "' already exists.");
            if (file <= 0) throw new IOException("The file '" + path + "' could not be opened.");
            _file = file;
            _access = access;
        }

        // What FileOpen returns in place of a file (cs2x_files.h).
        private const long NotFound = -1;
        private const long Exists = -2;

        public bool CanRead { get { return _file != 0 && (_access & FileAccess.Read) != 0; } }
        public bool CanWrite { get { return _file != 0 && (_access & FileAccess.Write) != 0; } }
        public bool CanSeek { get { return _file != 0; } }

        /// <summary>The length of the file in bytes, with what was written and is still in the buffer.</summary>
        public long Length
        {
            get
            {
#if CS2X_ARGUMENT_CHECKS
                CheckOpen();
#endif
                long length = FileLength(_file);
                if (length < 0) throw new IOException("The length of the file could not be read.");
                _last = None;
                return length;
            }
        }

        /// <summary>Where the next read or write is, in bytes from the start of the file.</summary>
        public long Position
        {
            get { return Seek(0, SeekOrigin.Current); }
            set { Seek(value, SeekOrigin.Begin); }
        }

        public long Seek(long offset, SeekOrigin origin)
        {
#if CS2X_ARGUMENT_CHECKS
            CheckOpen();
            if (origin < SeekOrigin.Begin || origin > SeekOrigin.End)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentException("Invalid seek origin.");
            }
#endif
            long position = FileSeek(_file, offset, (int)origin);
            if (position < 0) throw new IOException("The file could not be moved to that place.");
            _last = None;
            return position;
        }

        /// <summary>Reads up to count bytes into the buffer at offset. Returns how many were read, which is 0 at the end of the file.</summary>
        public int Read(byte[] buffer, int offset, int count)
        {
#if CS2X_ARGUMENT_CHECKS
            CheckRange(buffer, offset, count);
            CheckOpen();
            if ((_access & FileAccess.Read) == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new NotSupportedException("Stream does not support reading.");
            }
#endif
            if (_last == Writing) FileSeek(_file, 0, (int)SeekOrigin.Current);
            _last = Reading;
            return FileRead(_file, buffer, offset, count);
        }

        /// <summary>The next byte, or -1 at the end of the file.</summary>
        public int ReadByte()
        {
#if CS2X_ARGUMENT_CHECKS
            CheckOpen();
            if ((_access & FileAccess.Read) == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new NotSupportedException("Stream does not support reading.");
            }
#endif
            if (_last == Writing) FileSeek(_file, 0, (int)SeekOrigin.Current);
            _last = Reading;
            return FileReadByte(_file);
        }

        public void Write(byte[] buffer, int offset, int count)
        {
#if CS2X_ARGUMENT_CHECKS
            CheckRange(buffer, offset, count);
            CheckOpen();
            CheckWrites();
#endif
            if (_last == Reading) FileSeek(_file, 0, (int)SeekOrigin.Current);
            _last = Writing;
            if (FileWrite(_file, buffer, offset, count) != count) throw new IOException("The file could not be written.");
        }

        public void WriteByte(byte value)
        {
#if CS2X_ARGUMENT_CHECKS
            CheckOpen();
            CheckWrites();
#endif
            if (_last == Reading) FileSeek(_file, 0, (int)SeekOrigin.Current);
            _last = Writing;
            if (!FileWriteByte(_file, value)) throw new IOException("The file could not be written.");
        }

        /// <summary>Gives what was written and is still in the buffer to the system.</summary>
        public void Flush()
        {
#if CS2X_ARGUMENT_CHECKS
            CheckOpen();
#endif
            if (!FileFlush(_file)) throw new IOException("The file could not be written.");
            _last = None;
        }

        /// <summary>Writes what is in the buffer and closes the file. Closing a closed file does nothing.</summary>
        public void Dispose()
        {
            if (_file != 0)
            {
                long file = _file;
                _file = 0;
                if (!FileClose(file)) throw new IOException("The file could not be written.");
            }
        }

        public void Close()
        {
            Dispose();
        }

#if CS2X_ARGUMENT_CHECKS
        private void CheckOpen()
        {
            if (_file == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ObjectDisposedException(null, "Cannot access a closed file.");
            }
        }

        private void CheckWrites()
        {
            if ((_access & FileAccess.Write) == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new NotSupportedException("Stream does not support writing.");
            }
        }

        private static void CheckRange(byte[] buffer, int offset, int count)
        {
            if (buffer == null) CS2X.ArgumentChecks.ThrowNull("buffer");
            if (offset < 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("offset");
            }
            if (count < 0 || count > buffer.Length - offset)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("count");
            }
        }
#endif

        [CS2X.Native("cs2x_file_open")]
        private static extern long FileOpen(string path, int mode, int access, int share);

        [CS2X.Native("cs2x_file_read")]
        private static extern int FileRead(long file, byte[] buffer, int offset, int count);

        [CS2X.Native("cs2x_file_write")]
        private static extern int FileWrite(long file, byte[] buffer, int offset, int count);

        [CS2X.Native("cs2x_file_read_byte")]
        private static extern int FileReadByte(long file);

        [CS2X.Native("cs2x_file_write_byte")]
        private static extern bool FileWriteByte(long file, byte value);

        [CS2X.Native("cs2x_file_flush")]
        private static extern bool FileFlush(long file);

        [CS2X.Native("cs2x_file_close")]
        private static extern bool FileClose(long file);

        [CS2X.Native("cs2x_file_seek")]
        private static extern long FileSeek(long file, long offset, int origin);

        [CS2X.Native("cs2x_file_length")]
        private static extern long FileLength(long file);
    }
}
