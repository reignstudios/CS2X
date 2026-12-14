using System;
using System.IO;
using System.Text;

namespace CS2X.Shaders
{
    /// <summary>Reads a metadata file (<see cref="ShaderMetadataFormat"/>) and returns what it says as a <see cref="ShaderMetadata"/>.</summary>
    public static class ShaderMetadataReader
    {
        /// <summary>Reads the bytes of a metadata file. Needs no file system.</summary>
        /// <exception cref="ShaderMetadataException">The bytes are no metadata file, end too early, or have a format version this library does not know.</exception>
        public static ShaderMetadata Read(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            var input = new Input(data);

            if (data.Length < 6 || data[0] != ShaderMetadataFormat.Magic0 || data[1] != ShaderMetadataFormat.Magic1
                || data[2] != ShaderMetadataFormat.Magic2 || data[3] != ShaderMetadataFormat.Magic3)
            {
                throw new ShaderMetadataException("The data is not a shader metadata file: it does not start with \"CSXM\".");
            }
            input.Position = 4;

            var metadata = new ShaderMetadata { FormatVersion = input.UInt16() };
            if (metadata.FormatVersion != ShaderMetadataFormat.Version)
            {
                throw new ShaderMetadataException(
                    $"The shader metadata file has format version {metadata.FormatVersion}, and this version of CS2X.Shaders reads version {ShaderMetadataFormat.Version} only.");
            }

            metadata.Name = input.Text();
            metadata.Language = input.Text();
            metadata.LanguageVersion = input.Text();

            metadata.Stages = new ShaderStageInfo[input.UInt16()];
            for (int i = 0; i < metadata.Stages.Length; i++)
            {
                metadata.Stages[i] = new ShaderStageInfo
                {
                    Stage = (ShaderStage)input.Byte(),
                    EntryPoint = input.Text(),
                    Profile = input.Text(),
                    SourceFile = input.Text(),
                    CompiledFile = input.Text()
                };
            }

            metadata.VertexInputs = ReadElements(input);
            metadata.VertexOutputs = ReadElements(input);
            metadata.PixelOutputs = ReadElements(input);

            metadata.ConstantBuffers = new ShaderConstantBuffer[input.UInt16()];
            for (int i = 0; i < metadata.ConstantBuffers.Length; i++)
            {
                var buffer = new ShaderConstantBuffer
                {
                    Name = input.Text(),
                    Slot = input.Int32(),
                    Register = input.Int32(),
                    Size = input.Int32(),
                    Stages = (ShaderStages)input.Byte()
                };
                buffer.Constants = ReadConstants(input);
                metadata.ConstantBuffers[i] = buffer;
            }

            metadata.Constants = ReadConstants(input);
            metadata.ConstantsSlot = input.Int32();
            metadata.ConstantsSize = input.Int32();

            metadata.Textures = new ShaderTextureInfo[input.UInt16()];
            for (int i = 0; i < metadata.Textures.Length; i++)
            {
                metadata.Textures[i] = new ShaderTextureInfo
                {
                    Name = input.Text(),
                    Kind = (ShaderTextureKind)input.Byte(),
                    Slot = input.Int32(),
                    Stages = (ShaderStages)input.Byte()
                };
            }

            metadata.Samplers = new ShaderSamplerInfo[input.UInt16()];
            for (int i = 0; i < metadata.Samplers.Length; i++)
            {
                metadata.Samplers[i] = new ShaderSamplerInfo
                {
                    Name = input.Text(),
                    Slot = input.Int32(),
                    Stages = (ShaderStages)input.Byte(),
                    Texture = input.Text()
                };
            }

            return metadata;
        }

        /// <summary>Reads a metadata file from a stream, from where the stream is to its end.</summary>
        public static ShaderMetadata Read(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            using (var memory = new MemoryStream())
            {
                stream.CopyTo(memory);
                return Read(memory.ToArray());
            }
        }

        public static ShaderMetadata Read(string path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            return Read(File.ReadAllBytes(path));
        }

        /// <summary>
        /// Reads the bytes of a metadata file without throwing for data it cannot read:
        /// false, and why in <paramref name="error"/>.
        /// </summary>
        public static bool TryRead(byte[] data, out ShaderMetadata metadata, out string error)
        {
            try
            {
                metadata = Read(data);
                error = null;
                return true;
            }
            catch (ShaderMetadataException exception)
            {
                metadata = default;
                error = exception.Message;
                return false;
            }
        }

        private static ShaderElement[] ReadElements(Input input)
        {
            var elements = new ShaderElement[input.UInt16()];
            for (int i = 0; i < elements.Length; i++)
            {
                elements[i] = new ShaderElement
                {
                    Name = input.Text(),
                    Semantic = input.Text(),
                    SemanticIndex = input.Int32(),
                    Type = ReadType(input),
                    Stream = input.Int32(),
                    Offset = input.Int32()
                };
            }
            return elements;
        }

        private static ShaderConstant[] ReadConstants(Input input)
        {
            var constants = new ShaderConstant[input.UInt16()];
            for (int i = 0; i < constants.Length; i++)
            {
                constants[i] = new ShaderConstant
                {
                    Name = input.Text(),
                    Type = ReadType(input),
                    Offset = input.Int32(),
                    Size = input.Int32(),
                    ArrayLength = input.Int32(),
                    Register = input.Int32(),
                    RegisterCount = input.Int32(),
                    Stages = (ShaderStages)input.Byte(),
                    DefaultValue = input.Bytes(input.Int32())
                };
            }
            return constants;
        }

        private static ShaderValueType ReadType(Input input)
        {
            var type = new ShaderValueType { Scalar = (ShaderScalarType)input.Byte() };
            type.Rows = input.Byte();
            type.Columns = input.Byte();
            return type;
        }

        private sealed class Input
        {
            private readonly byte[] _data;
            public int Position;

            public Input(byte[] data) => _data = data;

            private void Need(int count)
            {
                if (count < 0 || count > _data.Length - Position)
                {
                    throw new ShaderMetadataException($"The shader metadata file ends too early: {count} more bytes are needed at byte {Position}, and it has {_data.Length}.");
                }
            }

            public byte Byte()
            {
                Need(1);
                return _data[Position++];
            }

            public int UInt16()
            {
                Need(2);
                int value = _data[Position] | (_data[Position + 1] << 8);
                Position += 2;
                return value;
            }

            public int Int32()
            {
                Need(4);
                int value = _data[Position] | (_data[Position + 1] << 8) | (_data[Position + 2] << 16) | (_data[Position + 3] << 24);
                Position += 4;
                return value;
            }

            public byte[] Bytes(int count)
            {
                Need(count);
                var bytes = new byte[count];
                Array.Copy(_data, Position, bytes, 0, count);
                Position += count;
                return bytes;
            }

            public string Text()
            {
                int length = UInt16();
                Need(length);
                string text = Encoding.UTF8.GetString(_data, Position, length);
                Position += length;
                return text;
            }
        }
    }
}
