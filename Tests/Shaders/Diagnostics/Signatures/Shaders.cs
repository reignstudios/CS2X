using CS2X;

namespace Refused
{
    [VertexIn]
    public struct Vertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    public struct Light
    {
        public Float3 Color;
        public float Power;
    }

    /// <summary>A method of a struct. Nothing calls any method of this file but the stage functions.</summary>
    public struct Kernel
    {
        [ArrayLength(3)] public float[] Weights;
        public float Scale;

        public float Sum(float[] more) // expect: CS2X1055
        {
            return Scale;
        }

        public void Fill(out float[] made) // expect: CS2X1055
        {
            made = Weights; // expect: CS2X1052
        }

        public float[] All() // expect: CS2X1055
        {
            return Weights;
        }

        public float[] Same // expect: CS2X1055
        {
            get { return Weights; }
        }
    }

    /// <summary>Static functions.</summary>
    public static class Tools
    {
        public static float First(float[] values) // expect: CS2X1055
        {
            return 1f;
        }

        public static float ByRef(ref float[] values) // expect: CS2X1055
        {
            return 1f;
        }

        public static float ByIn(in Float4[] values) // expect: CS2X1055
        {
            return 1f;
        }

        public static void ByOut(out Light[] values) // expect: CS2X1055
        {
            values = new Light[2]; // expect: CS2X1052
        }

        public static float Many(float scale, params float[] values) // expect: CS2X1055
        {
            return scale;
        }

        public static float Of(this float[] values) // expect: CS2X1055
        {
            return 1f;
        }

        public static Light[] Lights() // expect: CS2X1055
        {
            return new Light[2]; // expect: CS2X1052
        }

        public static float Fine(float value, ref float other, out float third)
        {
            third = value;
            return other;
        }
    }

    /// <summary>The methods of a shader that other shaders derive from.</summary>
    public abstract class Base : Shader
    {
        protected abstract float[] Make(); // expect: CS2X1055

        protected abstract float Read(float[] values); // expect: CS2X1055

        protected virtual float Pick(Float2[] values, int index) // expect: CS2X1055
        {
            return 1f;
        }

        private Float4x4[] Bones() // expect: CS2X1055
        {
            return new Float4x4[2]; // expect: CS2X1052
        }
    }

    [ShaderEmit]
    public class Signatures : Base
    {
        public float Gain;

        protected override float[] Make() // expect: CS2X1055
        {
            return new float[3]; // expect: CS2X1052
        }

        protected override float Read(float[] values) // expect: CS2X1055
        {
            return Gain;
        }

        private int[] Steps(int[] from) // expect: CS2X1055
        {
            return from;
        }

        [Vertex]
        public Mid Vertex(Vertex input)
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return new Float4(input.UV.X, input.UV.Y, Gain, 1f);
        }
    }
}
