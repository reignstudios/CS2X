namespace CS2X.Shaders
{
    /// <summary>
    /// The file of a shader. It is one binary file with three parts: a header, the metadata of
    /// the shader, and the compiled program of each of its stages. It is the same on every
    /// platform, and a program that loads a shader reads nothing else.
    ///
    /// The header says where the other parts are:
    ///
    ///   4 bytes   the text "CSXS"
    ///   u16       the format version (<see cref="Version"/>)
    ///   u16       the count of programs
    ///   i32       the size of the file in bytes
    ///   i32       where the metadata starts
    ///   i32       the size of the metadata in bytes
    ///   for each program:
    ///     u8      the stage it is the program of
    ///     3 bytes 0
    ///     i32     where the program starts
    ///     i32     the size of the program in bytes
    ///
    /// The metadata says what the shader exposes:
    ///
    ///   text      name, language, language version
    ///   list      stages:           u8 stage, text entry point, text profile
    ///   list      vertex inputs:    element
    ///   list      vertex outputs:   element
    ///   list      pixel outputs:    element
    ///   list      constant buffers: text name, i32 slot, i32 register, i32 size, u8 stages, list of constants
    ///   list      constants:        the constants that are in no constant buffer
    ///   i32       the slot of the buffer the platform keeps those constants in, or -1
    ///   i32       the size of that buffer in bytes, or 0
    ///   list      textures:         text name, u8 kind, i32 slot, u8 stages
    ///   list      samplers:         text name, i32 slot, u8 stages, text texture
    ///
    /// A program is the bytes the compiler of the shader language wrote for one stage, as they
    /// are: what the graphics API of the platform takes to create that stage. A stage that was
    /// not compiled has no program, so a file can have none at all.
    ///
    /// Where a part starts is counted in bytes from the start of the file. The metadata and
    /// each program start at a multiple of 8, and the bytes that fill up to there are 0, so a
    /// file that is loaded into aligned memory has every program aligned in it.
    ///
    /// A number is little-endian. A text is a u16 with its length in bytes and then its UTF-8
    /// bytes. A list is a u16 with its count and then its entries. Bytes are an i32 with their
    /// count and then the bytes. A type is u8 scalar, u8 rows, u8 columns. An element is text
    /// name, text semantic, i32 semantic index, type, i32 stream, i32 offset. A constant is text
    /// name, type, i32 offset, i32 size, i32 array length, i32 register, i32 register count,
    /// u8 stages, bytes default value.
    ///
    /// A change of the format gets a new version, and a reader refuses a version it does not know.
    /// A new stage, a new kind of scalar or of texture is a new number in a u8 that is already
    /// there, and is no change of the format.
    /// </summary>
    public static class ShaderBinaryFormat
    {
        /// <summary>The version this library writes.</summary>
        public const int Version = 1;

        /// <summary>The extension of the file of a shader, with its dot.</summary>
        public const string FileExtension = ".shader";

        internal const byte Magic0 = (byte)'C';
        internal const byte Magic1 = (byte)'S';
        internal const byte Magic2 = (byte)'X';
        internal const byte Magic3 = (byte)'S';

        /// <summary>The bytes of the header in front of its entries for the programs.</summary>
        internal const int HeaderSize = 20;

        /// <summary>The bytes of the entry of one program in the header.</summary>
        internal const int ProgramEntrySize = 12;

        /// <summary>The metadata and each program start at a multiple of this.</summary>
        internal const int Alignment = 8;

        /// <summary>The longest text and the longest list a file can hold.</summary>
        internal const int MaxCount = ushort.MaxValue;
    }
}
