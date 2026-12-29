using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CS2X.Shaders
{
    /// <summary>Writes what a <see cref="ShaderBinaryDesc"/> says as the file of a shader (<see cref="ShaderBinaryFormat"/>).</summary>
    public static class ShaderBinaryWriter
    {
        /// <summary>The bytes of the file. Needs no file system.</summary>
        /// <exception cref="ArgumentException">A stage names a program the file does not have, or a text or a list is longer than the format holds.</exception>
        public static byte[] Write(ShaderBinaryDesc desc)
        {
            ShaderProgram[] programs = desc.Programs ?? new ShaderProgram[0];
            if (programs.Length > ShaderBinaryFormat.MaxCount)
            {
                throw new ArgumentException("The file of a shader holds at most " + Number(ShaderBinaryFormat.MaxCount) + " programs; there are " + Number(programs.Length) + ".");
            }
            ShaderStageInfo[] named = desc.Metadata.Stages ?? new ShaderStageInfo[0];
            for (int i = 0; i < named.Length; i++)
            {
                if (named[i].Program < -1 || named[i].Program >= programs.Length)
                {
                    throw new ArgumentException("The stage " + named[i].Stage.ToString() + " of the shader names the program " + Number(named[i].Program) + ", and the file has " + Number(programs.Length) + " programs: a stage names one of them by its index, or -1 for none.");
                }
            }

            List<byte> metadata = new List<byte>(512);
            WriteMetadata(metadata, desc.Metadata);

            // The header, then the metadata, then the programs, each part at a multiple of 8.
            int position = Align(ShaderBinaryFormat.HeaderSize + programs.Length * ShaderBinaryFormat.ProgramEntrySize);
            int metadataStart = position;
            position = checked(position + metadata.Count);
            int[] starts = new int[programs.Length];
            for (int i = 0; i < programs.Length; i++)
            {
                starts[i] = Align(position);
                position = checked(starts[i] + SizeOf(programs[i].Code));
            }

            List<byte> output = new List<byte>(position);
            output.Add(ShaderBinaryFormat.Magic0);
            output.Add(ShaderBinaryFormat.Magic1);
            output.Add(ShaderBinaryFormat.Magic2);
            output.Add(ShaderBinaryFormat.Magic3);
            WriteUInt16(output, ShaderBinaryFormat.Version);
            WriteUInt16(output, programs.Length);
            WriteInt32(output, position);
            WriteInt32(output, metadataStart);
            WriteInt32(output, metadata.Count);
            for (int i = 0; i < programs.Length; i++)
            {
                WriteInt32(output, starts[i]);
                WriteInt32(output, SizeOf(programs[i].Code));
            }

            Fill(output, metadataStart);
            output.AddRange(metadata);
            for (int i = 0; i < programs.Length; i++)
            {
                Fill(output, starts[i]);
                if (programs[i].Code != null) output.AddRange(programs[i].Code);
            }
            return output.ToArray();
        }

        public static void Write(ShaderBinaryDesc desc, Stream stream)
        {
            if (stream == null) throw new ArgumentNullException("stream");
            byte[] data = Write(desc);
            stream.Write(data, 0, data.Length);
        }

        public static void Write(ShaderBinaryDesc desc, string path)
        {
            if (path == null) throw new ArgumentNullException("path");
            File.WriteAllBytes(path, Write(desc));
        }

        /// <summary>The bytes of a program; one that is null is saved as none.</summary>
        private static int SizeOf(byte[] code)
        {
            return code == null ? 0 : code.Length;
        }

        private static string Number(int value)
        {
            return value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private static int Align(int position)
        {
            return checked(position + ShaderBinaryFormat.Alignment - 1) / ShaderBinaryFormat.Alignment * ShaderBinaryFormat.Alignment;
        }

        private static void Fill(List<byte> output, int until)
        {
            while (output.Count < until) output.Add(0);
        }

        private static byte ApiVersion(int value, string which)
        {
            if (value < 0 || value > byte.MaxValue)
            {
                throw new ShaderBinaryException("The " + which + " version of the graphics API of the shader is " + value.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", and the file of a shader holds a version from 0 to 255.");
            }
            return (byte)value;
        }

        private static void WriteMetadata(List<byte> output, ShaderMetadataDesc desc)
        {
            WriteText(output, desc.Name);
            WriteText(output, desc.Language);
            WriteText(output, desc.LanguageVersion);
            output.Add((byte)desc.Api);
            output.Add(ApiVersion(desc.ApiMajor, "major"));
            output.Add(ApiVersion(desc.ApiMinor, "minor"));

            ShaderStageInfo[] stages = desc.Stages ?? new ShaderStageInfo[0];
            WriteCount(output, stages.Length, "stages");
            foreach (ShaderStageInfo stage in stages)
            {
                output.Add((byte)stage.Stage);
                WriteText(output, stage.EntryPoint);
                WriteText(output, stage.Name == null ? "" : stage.Name);
                WriteText(output, stage.Profile);
                // A stage that names no version of its own has the one of the shader.
                WriteText(output, stage.LanguageVersion == null || stage.LanguageVersion.Length == 0 ? desc.LanguageVersion : stage.LanguageVersion);
                ShaderLiteral[] literals = stage.Literals ?? new ShaderLiteral[0];
                WriteCount(output, literals.Length, "literals of a stage");
                foreach (ShaderLiteral literal in literals)
                {
                    WriteInt32(output, literal.Register);
                    WriteSingle(output, literal.X);
                    WriteSingle(output, literal.Y);
                    WriteSingle(output, literal.Z);
                    WriteSingle(output, literal.W);
                }
                WriteInt32(output, stage.Program);
                WriteInt32(output, stage.GroupSizeX);
                WriteInt32(output, stage.GroupSizeY);
                WriteInt32(output, stage.GroupSizeZ);
                WriteInt32(output, stage.MaxVertices);
                WriteInt32(output, stage.MaxPrimitives);
                WriteInt32(output, stage.InputControlPoints);
                WriteInt32(output, stage.OutputControlPoints);
                output.Add((byte)stage.InputPrimitive);
                output.Add((byte)stage.OutputPrimitive);
                output.Add((byte)stage.PatchDomain);
                output.Add((byte)stage.Partitioning);
                output.Add(stage.Clockwise ? (byte)1 : (byte)0);
            }

            WriteElements(output, desc.VertexInputs, "vertex inputs");
            WriteElements(output, desc.VertexOutputs, "vertex outputs");
            WriteElements(output, desc.PixelOutputs, "pixel outputs");

            ShaderConstantBuffer[] buffers = desc.ConstantBuffers ?? new ShaderConstantBuffer[0];
            WriteCount(output, buffers.Length, "constant buffers");
            foreach (ShaderConstantBuffer buffer in buffers)
            {
                WriteText(output, buffer.Name);
                WriteInt32(output, buffer.Slot);
                WriteInt32(output, buffer.Register);
                WriteInt32(output, buffer.Size);
                WriteStages(output, buffer.Stages);
                WriteInt32(output, buffer.Set);
                WriteInt32(output, buffer.Binding);
                WriteConstants(output, buffer.Constants, "constants of a buffer");
            }

            WriteConstants(output, desc.Constants, "constants");
            WriteInt32(output, desc.ConstantsSlot);
            WriteInt32(output, desc.ConstantsSize);
            WriteInt32(output, desc.ConstantsSet);
            WriteInt32(output, desc.ConstantsBinding);

            ShaderTextureInfo[] textures = desc.Textures ?? new ShaderTextureInfo[0];
            WriteCount(output, textures.Length, "textures");
            foreach (ShaderTextureInfo texture in textures)
            {
                WriteText(output, texture.Name);
                output.Add((byte)texture.Kind);
                output.Add((byte)texture.Access);
                output.Add((byte)texture.Format);
                WriteInt32(output, texture.Slot);
                WriteStages(output, texture.Stages);
                WriteInt32(output, texture.Set);
                WriteInt32(output, texture.Binding);
            }

            ShaderSamplerInfo[] samplers = desc.Samplers ?? new ShaderSamplerInfo[0];
            WriteCount(output, samplers.Length, "samplers");
            foreach (ShaderSamplerInfo sampler in samplers)
            {
                WriteText(output, sampler.Name);
                WriteInt32(output, sampler.Slot);
                WriteStages(output, sampler.Stages);
                WriteText(output, sampler.Texture);
                WriteInt32(output, sampler.Set);
                WriteInt32(output, sampler.Binding);
            }

            ShaderBufferInfo[] structured = desc.Buffers ?? new ShaderBufferInfo[0];
            WriteCount(output, structured.Length, "buffers");
            foreach (ShaderBufferInfo buffer in structured)
            {
                WriteText(output, buffer.Name);
                output.Add((byte)buffer.Access);
                WriteInt32(output, buffer.Stride);
                WriteInt32(output, buffer.Slot);
                WriteStages(output, buffer.Stages);
                WriteInt32(output, buffer.Set);
                WriteInt32(output, buffer.Binding);
                WriteConstants(output, buffer.Fields, "fields of an element of a buffer");
            }

            ShaderAccelerationStructureInfo[] scenes = desc.AccelerationStructures ?? new ShaderAccelerationStructureInfo[0];
            WriteCount(output, scenes.Length, "acceleration structures");
            foreach (ShaderAccelerationStructureInfo scene in scenes)
            {
                WriteText(output, scene.Name);
                WriteInt32(output, scene.Slot);
                WriteStages(output, scene.Stages);
                WriteInt32(output, scene.Set);
                WriteInt32(output, scene.Binding);
            }

            ShaderHitGroup[] groups = desc.HitGroups ?? new ShaderHitGroup[0];
            WriteCount(output, groups.Length, "hit groups");
            foreach (ShaderHitGroup group in groups)
            {
                WriteText(output, group.Name);
                WriteInt32(output, StageOfGroup(group.ClosestHit, stages.Length, group.Name));
                WriteInt32(output, StageOfGroup(group.AnyHit, stages.Length, group.Name));
                WriteInt32(output, StageOfGroup(group.Intersection, stages.Length, group.Name));
            }
            WriteInt32(output, desc.MaxPayloadSize);
            WriteInt32(output, desc.MaxAttributeSize);
        }

        private static int StageOfGroup(int stage, int count, string group)
        {
            if (stage < -1 || stage >= count)
            {
                throw new ArgumentException("The hit group '" + group + "' of the shader names the stage " + Number(stage) + ", and the shader has " + Number(count) + " stages: a hit group names one of them by its index, or -1 for none.");
            }
            return stage;
        }

        private static void WriteStages(List<byte> output, ShaderStages stages)
        {
            WriteInt32(output, unchecked((int)(uint)stages));
        }

        private static void WriteElements(List<byte> output, ShaderElement[] elements, string what)
        {
            if (elements == null) elements = new ShaderElement[0];
            WriteCount(output, elements.Length, what);
            foreach (ShaderElement element in elements)
            {
                WriteText(output, element.Name);
                WriteText(output, element.Semantic);
                WriteInt32(output, element.SemanticIndex);
                WriteType(output, element.Type);
                WriteInt32(output, element.Stream);
                WriteInt32(output, element.Offset);
                WriteInt32(output, element.Location);
            }
        }

        private static void WriteConstants(List<byte> output, ShaderConstant[] constants, string what)
        {
            if (constants == null) constants = new ShaderConstant[0];
            WriteCount(output, constants.Length, what);
            foreach (ShaderConstant constant in constants)
            {
                WriteText(output, constant.Name);
                WriteType(output, constant.Type);
                WriteInt32(output, constant.Offset);
                WriteInt32(output, constant.Size);
                WriteInt32(output, constant.ArrayLength);
                WriteInt32(output, constant.Register);
                WriteInt32(output, constant.RegisterCount);
                WriteStages(output, constant.Stages);
                byte[] value = constant.DefaultValue ?? new byte[0];
                WriteInt32(output, value.Length);
                output.AddRange(value);
            }
        }

        private static void WriteType(List<byte> output, ShaderValueType type)
        {
            output.Add((byte)type.Scalar);
            output.Add(type.Rows);
            output.Add(type.Columns);
        }

        private static void WriteCount(List<byte> output, int count, string what)
        {
            if (count > ShaderBinaryFormat.MaxCount)
            {
                throw new ArgumentException("The file of a shader holds at most " + Number(ShaderBinaryFormat.MaxCount) + " " + what + "; there are " + Number(count) + ".");
            }
            WriteUInt16(output, count);
        }

        private static void WriteText(List<byte> output, string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
            if (bytes.Length > ShaderBinaryFormat.MaxCount)
            {
                throw new ArgumentException("A text of the file of a shader is at most " + Number(ShaderBinaryFormat.MaxCount) + " bytes long; one is " + Number(bytes.Length) + ".");
            }
            WriteUInt16(output, bytes.Length);
            output.AddRange(bytes);
        }

        private static void WriteUInt16(List<byte> output, int value)
        {
            output.Add((byte)value);
            output.Add((byte)(value >> 8));
        }

        private static void WriteInt32(List<byte> output, int value)
        {
            output.Add((byte)value);
            output.Add((byte)(value >> 8));
            output.Add((byte)(value >> 16));
            output.Add((byte)(value >> 24));
        }

        private static void WriteSingle(List<byte> output, float value)
        {
            // The bits of the number as the machine has them, written like every other number.
            WriteInt32(output, BitConverter.ToInt32(BitConverter.GetBytes(value), 0));
        }
    }
}
