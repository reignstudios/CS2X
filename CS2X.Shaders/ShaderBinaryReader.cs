using System;
using System.IO;
using System.Text;

namespace CS2X.Shaders
{
    /// <summary>
    /// Reads the file of a shader (<see cref="ShaderBinaryFormat"/>) and returns what it holds
    /// as a <see cref="ShaderBinary"/>: the metadata and the compiled program of each stage.
    /// </summary>
    public static class ShaderBinaryReader
    {
        /// <summary>Reads the bytes of the file of a shader. Needs no file system.</summary>
        /// <exception cref="ShaderBinaryException">The bytes are no file of a shader, end too early, are damaged, or have a format version this library does not know.</exception>
        public static ShaderBinary Read(byte[] data)
        {
            Header header = ReadHeader(data);
            var binary = new ShaderBinary
            {
                FormatVersion = header.Version,
                Metadata = ReadMetadata(data, header),
                Programs = new ShaderProgram[header.Stages.Length]
            };
            for (int i = 0; i < binary.Programs.Length; i++)
            {
                var code = new byte[header.Sizes[i]];
                Array.Copy(data, header.Starts[i], code, 0, code.Length);
                binary.Programs[i] = new ShaderProgram { Stage = header.Stages[i], Code = code };
            }
            return binary;
        }

        /// <summary>Reads the file of a shader from a stream, from where the stream is to its end.</summary>
        public static ShaderBinary Read(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            using (var memory = new MemoryStream())
            {
                stream.CopyTo(memory);
                return Read(memory.ToArray());
            }
        }

        public static ShaderBinary Read(string path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            return Read(File.ReadAllBytes(path));
        }

        /// <summary>
        /// Reads the metadata alone from the bytes of the file of a shader: what a tool needs
        /// that asks what a shader exposes and does not run it. No program is copied.
        /// </summary>
        /// <exception cref="ShaderBinaryException">As for <see cref="Read(byte[])"/>.</exception>
        public static ShaderMetadata ReadMetadata(byte[] data)
        {
            return ReadMetadata(data, ReadHeader(data));
        }

        /// <summary>
        /// Reads the bytes of the file of a shader without throwing for data it cannot read:
        /// false, and why in <paramref name="error"/>.
        /// </summary>
        public static bool TryRead(byte[] data, out ShaderBinary binary, out string error)
        {
            try
            {
                binary = Read(data);
                error = null;
                return true;
            }
            catch (ShaderBinaryException exception)
            {
                binary = default;
                error = exception.Message;
                return false;
            }
        }

        /// <summary>What the header says: where each part is. Every part it names lies inside the data.</summary>
        private sealed class Header
        {
            public int Version;
            public int MetadataStart;
            public int MetadataSize;
            public ShaderStage[] Stages;
            public int[] Starts;
            public int[] Sizes;
        }

        private static Header ReadHeader(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 4 || data[0] != ShaderBinaryFormat.Magic0 || data[1] != ShaderBinaryFormat.Magic1
                || data[2] != ShaderBinaryFormat.Magic2 || data[3] != ShaderBinaryFormat.Magic3)
            {
                throw new ShaderBinaryException("The data is not the file of a shader: it does not start with \"CSXS\".");
            }

            var input = new Input(data, 4, data.Length);
            var header = new Header { Version = input.UInt16() };
            if (header.Version != ShaderBinaryFormat.Version)
            {
                throw new ShaderBinaryException(
                    $"The file of the shader has format version {header.Version}, and this version of CS2X.Shaders reads version {ShaderBinaryFormat.Version} only.");
            }

            int programs = input.UInt16();
            int size = input.Int32();
            if (size < 0 || size > data.Length)
            {
                throw new ShaderBinaryException($"The file of the shader ends too early: it says it is {size} bytes long, and there are {data.Length}.");
            }

            // What comes after the size the file gives itself is not part of it.
            input = new Input(data, input.Position, size);
            header.MetadataStart = input.Int32();
            header.MetadataSize = input.Int32();
            header.Stages = new ShaderStage[programs];
            header.Starts = new int[programs];
            header.Sizes = new int[programs];
            for (int i = 0; i < programs; i++)
            {
                header.Stages[i] = (ShaderStage)input.Byte();
                input.Byte();
                input.Byte();
                input.Byte();
                header.Starts[i] = input.Int32();
                header.Sizes[i] = input.Int32();
            }

            int headerEnd = input.Position;
            Inside("metadata", header.MetadataStart, header.MetadataSize, headerEnd, size);
            for (int i = 0; i < programs; i++) Inside("program of the stage " + header.Stages[i], header.Starts[i], header.Sizes[i], headerEnd, size);
            return header;
        }

        private static void Inside(string what, int start, int size, int headerEnd, int fileSize)
        {
            if (start < headerEnd || size < 0 || size > fileSize - start)
            {
                throw new ShaderBinaryException($"The file of the shader is damaged: its header has the {what} at byte {start} with {size} bytes, and the file has {fileSize} bytes of which the header is the first {headerEnd}.");
            }
        }

        private static ShaderMetadata ReadMetadata(byte[] data, Header header)
        {
            var input = new Input(data, header.MetadataStart, header.MetadataStart + header.MetadataSize);
            var metadata = new ShaderMetadata
            {
                Name = input.Text(),
                Language = input.Text(),
                LanguageVersion = input.Text(),
                Api = (ShaderApi)input.Byte()
            };

            metadata.Stages = new ShaderStageInfo[input.UInt16()];
            for (int i = 0; i < metadata.Stages.Length; i++)
            {
                metadata.Stages[i] = new ShaderStageInfo
                {
                    Stage = (ShaderStage)input.Byte(),
                    EntryPoint = input.Text(),
                    Profile = input.Text()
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
                    Stages = (ShaderStages)input.Byte(),
                    Set = input.Int32(),
                    Binding = input.Int32()
                };
                buffer.Constants = ReadConstants(input);
                metadata.ConstantBuffers[i] = buffer;
            }

            metadata.Constants = ReadConstants(input);
            metadata.ConstantsSlot = input.Int32();
            metadata.ConstantsSize = input.Int32();
            metadata.ConstantsSet = input.Int32();
            metadata.ConstantsBinding = input.Int32();

            metadata.Textures = new ShaderTextureInfo[input.UInt16()];
            for (int i = 0; i < metadata.Textures.Length; i++)
            {
                metadata.Textures[i] = new ShaderTextureInfo
                {
                    Name = input.Text(),
                    Kind = (ShaderTextureKind)input.Byte(),
                    Slot = input.Int32(),
                    Stages = (ShaderStages)input.Byte(),
                    Set = input.Int32(),
                    Binding = input.Int32()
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
                    Texture = input.Text(),
                    Set = input.Int32(),
                    Binding = input.Int32()
                };
            }

            return metadata;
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
                    Offset = input.Int32(),
                    Location = input.Int32()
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

        /// <summary>The bytes of one part of the file, from where it starts to where it ends.</summary>
        private sealed class Input
        {
            private readonly byte[] _data;
            private readonly int _end;
            public int Position;

            public Input(byte[] data, int start, int end)
            {
                _data = data;
                _end = end;
                Position = start;
            }

            private void Need(int count)
            {
                if (count < 0 || count > _end - Position)
                {
                    throw new ShaderBinaryException($"The file of the shader ends too early: {count} more bytes are needed at byte {Position}, and what is read there ends at byte {_end}.");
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
