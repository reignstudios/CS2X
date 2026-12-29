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
    ///     i32     where the program starts
    ///     i32     the size of the program in bytes
    ///
    /// The metadata says what the shader exposes:
    ///
    ///   text      name, language, language version
    ///   u8        the graphics API the shader was built for (<see cref="ShaderApi"/>)
    ///   u8        the major version of that API
    ///   u8        the minor version of that API
    ///   list      stages:           u8 stage, text entry point, text name, text profile, text language version, list of literals,
    ///                               i32 program (its index among the programs of the file, or -1),
    ///                               i32 threads of a group in x, in y, in z, i32 most vertices, i32 most primitives,
    ///                               i32 control points read, i32 control points written,
    ///                               u8 primitive read, u8 primitive written, u8 patch domain, u8 partitioning, u8 clockwise
    ///   list      vertex inputs:    element
    ///   list      vertex outputs:   element
    ///   list      pixel outputs:    element
    ///   list      constant buffers: text name, i32 slot, i32 register, i32 size, u32 stages, i32 set, i32 binding, list of constants
    ///   list      constants:        the constants that are in no constant buffer
    ///   i32       the slot of the buffer the platform keeps those constants in, or -1
    ///   i32       the size of that buffer in bytes, or 0
    ///   i32       the descriptor set of that buffer, or -1
    ///   i32       the binding of that buffer, or -1
    ///   list      textures:         text name, u8 kind, u8 access, u8 format, i32 slot, u32 stages, i32 set, i32 binding
    ///   list      samplers:         text name, i32 slot, u32 stages, text texture, i32 set, i32 binding
    ///   list      buffers:          text name, u8 access, i32 stride, i32 slot, u32 stages, i32 set, i32 binding,
    ///                               list of constants (the values of one element)
    ///   list      acceleration structures: text name, i32 slot, u32 stages, i32 set, i32 binding
    ///   list      hit groups:       text name, i32 closest hit, i32 any hit, i32 intersection (each the index of a stage, or -1)
    ///   i32       the bytes of the largest payload of a ray, or 0
    ///   i32       the bytes of the largest value an intersection hands on, or 0
    ///
    /// A program is what the graphics API of the shader takes to create one stage, as the
    /// compiler of the shader language wrote it: for Direct3D the bytes fxc or dxc wrote (for
    /// Direct3D 8 the vertex program without the instructions that API does not have, see
    /// <see cref="ShaderLiteral"/>), for
    /// Vulkan a SPIR-V module, for OpenGL and OpenGL ES the GLSL source as UTF-8 text, which
    /// the driver compiles, for Metal a library of Metal. A stage that was not compiled has
    /// no program, so a file can have none at all. Each stage says which program is its own,
    /// and several stages can name one program, which then holds the function of each.
    ///
    /// The graphics API also says which numbers of the metadata it goes by. A slot is what the
    /// shader was written with, for every API, and Direct3D binds by it (the register). Vulkan
    /// binds by set and binding, which are -1 for every other API. A location is the number of
    /// a vertex attribute and of a color attachment where the API has one, and -1 otherwise.
    ///
    /// Where a part starts is counted in bytes from the start of the file. The metadata and
    /// each program start at a multiple of 8, and the bytes that fill up to there are 0, so a
    /// file that is loaded into aligned memory has every program aligned in it.
    ///
    /// A number is little-endian, and an f32 is the four bytes of an IEEE 754 number. A text is a u16 with its length in bytes and then its UTF-8
    /// bytes. A list is a u16 with its count and then its entries. Bytes are an i32 with their
    /// count and then the bytes. A type is u8 scalar, u8 rows, u8 columns. An element is text
    /// name, text semantic, i32 semantic index, type, i32 stream, i32 offset, i32 location. A constant is text
    /// name, type, i32 offset, i32 size, i32 array length, i32 register, i32 register count,
    /// u32 stages, bytes default value. A literal is i32 register and four f32. Stages are one
    /// bit for each stage that uses the thing: 1 shifted left by the number of the stage.
    ///
    /// A change of the format gets a new version, and a reader refuses a version it does not know.
    /// A new stage, a new kind of scalar or of texture, a new format of a texture, a new graphics
    /// API is a new number in a u8 that is already there, and is no change of the format.
    /// </summary>
    public static class ShaderBinaryFormat
    {
        /// <summary>The version this library writes.</summary>
        public const int Version = 6;

        /// <summary>The extension of the file of a shader, with its dot.</summary>
        public const string FileExtension = ".shader";

        internal const byte Magic0 = (byte)'C';
        internal const byte Magic1 = (byte)'S';
        internal const byte Magic2 = (byte)'X';
        internal const byte Magic3 = (byte)'S';

        /// <summary>The bytes of the header in front of its entries for the programs.</summary>
        internal const int HeaderSize = 20;

        /// <summary>The bytes of the entry of one program in the header.</summary>
        internal const int ProgramEntrySize = 8;

        /// <summary>The metadata and each program start at a multiple of this.</summary>
        internal const int Alignment = 8;

        /// <summary>The longest text and the longest list a file can hold.</summary>
        internal const int MaxCount = ushort.MaxValue;
    }
}
