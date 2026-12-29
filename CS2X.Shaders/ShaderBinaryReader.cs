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
            ShaderBinary binary = new ShaderBinary();
            binary.FormatVersion = header.Version;
            binary.Metadata = ReadMetadata(data, header);
            binary.Programs = new ShaderProgram[header.Starts.Length];
            for (int i = 0; i < binary.Programs.Length; i++)
            {
                byte[] code = new byte[header.Sizes[i]];
                Array.Copy(data, header.Starts[i], code, 0, code.Length);
                ShaderProgram program = new ShaderProgram();
                program.Code = code;
                binary.Programs[i] = program;
            }
            return binary;
        }

        /// <summary>Reads the file of a shader from a stream, from where the stream is to its end.</summary>
        public static ShaderBinary Read(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException("stream");
            using (MemoryStream memory = new MemoryStream())
            {
                byte[] block = new byte[81920];
                for (int count = stream.Read(block, 0, block.Length); count > 0; count = stream.Read(block, 0, block.Length))
                {
                    memory.Write(block, 0, count);
                }
                return Read(memory.ToArray());
            }
        }

        public static ShaderBinary Read(string path)
        {
            if (path == null) throw new ArgumentNullException("path");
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
                binary = default(ShaderBinary);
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
            public int[] Starts;
            public int[] Sizes;
        }

        private static Header ReadHeader(byte[] data)
        {
            if (data == null) throw new ArgumentNullException("data");
            if (data.Length < 4 || data[0] != ShaderBinaryFormat.Magic0 || data[1] != ShaderBinaryFormat.Magic1
                || data[2] != ShaderBinaryFormat.Magic2 || data[3] != ShaderBinaryFormat.Magic3)
            {
                throw new ShaderBinaryException("The data is not the file of a shader: it does not start with \"CSXS\".");
            }

            Input input = new Input(data, 4, data.Length);
            Header header = new Header();
            header.Version = input.UInt16();
            if (header.Version != ShaderBinaryFormat.Version)
            {
                throw new ShaderBinaryException(
                    "The file of the shader has format version " + Number(header.Version) + ", and this version of CS2X.Shaders reads version " + Number(ShaderBinaryFormat.Version) + " only.");
            }

            int programs = input.UInt16();
            int size = input.Int32();
            if (size < 0 || size > data.Length)
            {
                throw new ShaderBinaryException("The file of the shader ends too early: it says it is " + Number(size) + " bytes long, and there are " + Number(data.Length) + ".");
            }

            // What comes after the size the file gives itself is not part of it.
            input = new Input(data, input.Position, size);
            header.MetadataStart = input.Int32();
            header.MetadataSize = input.Int32();
            header.Starts = new int[programs];
            header.Sizes = new int[programs];
            for (int i = 0; i < programs; i++)
            {
                header.Starts[i] = input.Int32();
                header.Sizes[i] = input.Int32();
            }

            int headerEnd = input.Position;
            Inside("metadata", header.MetadataStart, header.MetadataSize, headerEnd, size);
            for (int i = 0; i < programs; i++) Inside("program " + Number(i), header.Starts[i], header.Sizes[i], headerEnd, size);
            return header;
        }

        private static string Number(int value)
        {
            return value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private static void Inside(string what, int start, int size, int headerEnd, int fileSize)
        {
            if (start < headerEnd || size < 0 || size > fileSize - start)
            {
                throw new ShaderBinaryException("The file of the shader is damaged: its header has the " + what + " at byte " + Number(start) + " with " + Number(size) + " bytes, and the file has " + Number(fileSize) + " bytes of which the header is the first " + Number(headerEnd) + ".");
            }
        }

        private static ShaderMetadata ReadMetadata(byte[] data, Header header)
        {
            // The fields are read in the order of the file, one statement for each.
            Input input = new Input(data, header.MetadataStart, header.MetadataStart + header.MetadataSize);
            ShaderMetadata metadata = new ShaderMetadata();
            metadata.Name = input.Text();
            metadata.Language = input.Text();
            metadata.LanguageVersion = input.Text();
            metadata.Api = (ShaderApi)input.Byte();
            metadata.ApiMajor = input.Byte();
            metadata.ApiMinor = input.Byte();

            metadata.Stages = new ShaderStageInfo[input.UInt16()];
            for (int i = 0; i < metadata.Stages.Length; i++)
            {
                ShaderStageInfo stage = new ShaderStageInfo();
                stage.Stage = (ShaderStage)input.Byte();
                stage.EntryPoint = input.Text();
                stage.Name = input.Text();
                stage.Profile = input.Text();
                stage.LanguageVersion = input.Text();
                stage.Literals = new ShaderLiteral[input.UInt16()];
                for (int j = 0; j < stage.Literals.Length; j++)
                {
                    ShaderLiteral literal = new ShaderLiteral();
                    literal.Register = input.Int32();
                    literal.X = input.Single();
                    literal.Y = input.Single();
                    literal.Z = input.Single();
                    literal.W = input.Single();
                    stage.Literals[j] = literal;
                }
                stage.Program = input.Int32();
                if (stage.Program < -1 || stage.Program >= header.Starts.Length)
                {
                    throw new ShaderBinaryException("The file of the shader is damaged: its stage " + stage.Stage.ToString() + " names the program " + Number(stage.Program) + ", and the file has " + Number(header.Starts.Length) + " programs.");
                }
                stage.GroupSizeX = input.Int32();
                stage.GroupSizeY = input.Int32();
                stage.GroupSizeZ = input.Int32();
                stage.MaxVertices = input.Int32();
                stage.MaxPrimitives = input.Int32();
                stage.InputControlPoints = input.Int32();
                stage.OutputControlPoints = input.Int32();
                stage.InputPrimitive = (ShaderPrimitive)input.Byte();
                stage.OutputPrimitive = (ShaderPrimitive)input.Byte();
                stage.PatchDomain = (ShaderPatchDomain)input.Byte();
                stage.Partitioning = (ShaderPartitioning)input.Byte();
                stage.Clockwise = input.Byte() != 0;
                metadata.Stages[i] = stage;
            }

            metadata.VertexInputs = ReadElements(input);
            metadata.VertexOutputs = ReadElements(input);
            metadata.PixelOutputs = ReadElements(input);

            metadata.ConstantBuffers = new ShaderConstantBuffer[input.UInt16()];
            for (int i = 0; i < metadata.ConstantBuffers.Length; i++)
            {
                ShaderConstantBuffer buffer = new ShaderConstantBuffer();
                buffer.Name = input.Text();
                buffer.Slot = input.Int32();
                buffer.Register = input.Int32();
                buffer.Size = input.Int32();
                buffer.Stages = input.Stages();
                buffer.Set = input.Int32();
                buffer.Binding = input.Int32();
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
                ShaderTextureInfo texture = new ShaderTextureInfo();
                texture.Name = input.Text();
                texture.Kind = (ShaderTextureKind)input.Byte();
                texture.Access = (ShaderAccess)input.Byte();
                texture.Format = (ShaderTextureFormat)input.Byte();
                texture.Slot = input.Int32();
                texture.Stages = input.Stages();
                texture.Set = input.Int32();
                texture.Binding = input.Int32();
                metadata.Textures[i] = texture;
            }

            metadata.Samplers = new ShaderSamplerInfo[input.UInt16()];
            for (int i = 0; i < metadata.Samplers.Length; i++)
            {
                ShaderSamplerInfo sampler = new ShaderSamplerInfo();
                sampler.Name = input.Text();
                sampler.Slot = input.Int32();
                sampler.Stages = input.Stages();
                sampler.Texture = input.Text();
                sampler.Set = input.Int32();
                sampler.Binding = input.Int32();
                metadata.Samplers[i] = sampler;
            }

            metadata.Buffers = new ShaderBufferInfo[input.UInt16()];
            for (int i = 0; i < metadata.Buffers.Length; i++)
            {
                ShaderBufferInfo buffer = new ShaderBufferInfo();
                buffer.Name = input.Text();
                buffer.Access = (ShaderAccess)input.Byte();
                buffer.Stride = input.Int32();
                buffer.Slot = input.Int32();
                buffer.Stages = input.Stages();
                buffer.Set = input.Int32();
                buffer.Binding = input.Int32();
                buffer.Fields = ReadConstants(input);
                metadata.Buffers[i] = buffer;
            }

            metadata.AccelerationStructures = new ShaderAccelerationStructureInfo[input.UInt16()];
            for (int i = 0; i < metadata.AccelerationStructures.Length; i++)
            {
                ShaderAccelerationStructureInfo scene = new ShaderAccelerationStructureInfo();
                scene.Name = input.Text();
                scene.Slot = input.Int32();
                scene.Stages = input.Stages();
                scene.Set = input.Int32();
                scene.Binding = input.Int32();
                metadata.AccelerationStructures[i] = scene;
            }

            metadata.HitGroups = new ShaderHitGroup[input.UInt16()];
            for (int i = 0; i < metadata.HitGroups.Length; i++)
            {
                ShaderHitGroup group = new ShaderHitGroup();
                group.Name = input.Text();
                group.ClosestHit = StageOfGroup(input.Int32(), metadata.Stages.Length, group.Name);
                group.AnyHit = StageOfGroup(input.Int32(), metadata.Stages.Length, group.Name);
                group.Intersection = StageOfGroup(input.Int32(), metadata.Stages.Length, group.Name);
                metadata.HitGroups[i] = group;
            }
            metadata.MaxPayloadSize = input.Int32();
            metadata.MaxAttributeSize = input.Int32();

            return metadata;
        }

        private static int StageOfGroup(int stage, int count, string group)
        {
            if (stage < -1 || stage >= count)
            {
                throw new ShaderBinaryException("The file of the shader is damaged: its hit group '" + group + "' names the stage " + Number(stage) + ", and the shader has " + Number(count) + " stages.");
            }
            return stage;
        }

        private static ShaderElement[] ReadElements(Input input)
        {
            ShaderElement[] elements = new ShaderElement[input.UInt16()];
            for (int i = 0; i < elements.Length; i++)
            {
                ShaderElement element = new ShaderElement();
                element.Name = input.Text();
                element.Semantic = input.Text();
                element.SemanticIndex = input.Int32();
                element.Type = ReadType(input);
                element.Stream = input.Int32();
                element.Offset = input.Int32();
                element.Location = input.Int32();
                elements[i] = element;
            }
            return elements;
        }

        private static ShaderConstant[] ReadConstants(Input input)
        {
            ShaderConstant[] constants = new ShaderConstant[input.UInt16()];
            for (int i = 0; i < constants.Length; i++)
            {
                ShaderConstant constant = new ShaderConstant();
                constant.Name = input.Text();
                constant.Type = ReadType(input);
                constant.Offset = input.Int32();
                constant.Size = input.Int32();
                constant.ArrayLength = input.Int32();
                constant.Register = input.Int32();
                constant.RegisterCount = input.Int32();
                constant.Stages = input.Stages();
                constant.DefaultValue = input.Bytes(input.Int32());
                constants[i] = constant;
            }
            return constants;
        }

        private static ShaderValueType ReadType(Input input)
        {
            ShaderValueType type = new ShaderValueType();
            type.Scalar = (ShaderScalarType)input.Byte();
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
                    throw new ShaderBinaryException("The file of the shader ends too early: " + Number(count) + " more bytes are needed at byte " + Number(Position) + ", and what is read there ends at byte " + Number(_end) + ".");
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

            public ShaderStages Stages()
            {
                return (ShaderStages)unchecked((uint)Int32());
            }

            public float Single()
            {
                return BitConverter.ToSingle(BitConverter.GetBytes(Int32()), 0);
            }

            public byte[] Bytes(int count)
            {
                Need(count);
                byte[] bytes = new byte[count];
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
