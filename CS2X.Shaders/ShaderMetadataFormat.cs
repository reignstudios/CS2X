namespace CS2X.Shaders
{
    /// <summary>
    /// The metadata file. It is binary, and the same on every platform:
    ///
    ///   4 bytes   the text "CSXM"
    ///   u16       the format version (<see cref="Version"/>)
    ///   text      name, language, language version
    ///   list      stages:           u8 stage, text entry point, text profile, text source file, text compiled file
    ///   list      vertex inputs:    element
    ///   list      vertex outputs:   element
    ///   list      pixel outputs:    element
    ///   list      constant buffers: text name, i32 slot, i32 size, u8 stages, list of constants
    ///                               (text name, type, i32 offset, i32 size, i32 array length, bytes default value)
    ///   list      textures:         text name, u8 kind, i32 slot, u8 stages
    ///   list      samplers:         text name, i32 slot, u8 stages, text texture
    ///
    /// A number is little-endian. A text is a u16 with its length in bytes and then its UTF-8
    /// bytes. A list is a u16 with its count and then its entries. Bytes are an i32 with their
    /// count and then the bytes. A type is u8 scalar, u8 rows, u8 columns. An element is text
    /// name, text semantic, i32 semantic index, type, i32 stream, i32 offset.
    ///
    /// A change of the format gets a new version, and a reader refuses a version it does not know.
    /// </summary>
    public static class ShaderMetadataFormat
    {
        /// <summary>The version this library writes.</summary>
        public const int Version = 1;

        /// <summary>The extension of a metadata file, with its dot.</summary>
        public const string FileExtension = ".shadermeta";

        internal const byte Magic0 = (byte)'C';
        internal const byte Magic1 = (byte)'S';
        internal const byte Magic2 = (byte)'X';
        internal const byte Magic3 = (byte)'M';

        /// <summary>The longest text and the longest list a file can hold.</summary>
        internal const int MaxCount = ushort.MaxValue;
    }
}
