using CS2X;

namespace Drawn
{
    // Shaders a test draws with. The vertex function hands the position on as it is, so a
    // triangle that covers the target is one in every graphics API, and the pixel function
    // computes a color from what the program gave the shader. Each number of that color is a
    // sum in which every value has a weight of its own, so a value read from the wrong place
    // gives another color. The values a test gives are small multiples of 1/8, and so are the
    // weights: every sum is exact, in whatever order the hardware adds.

    [VertexIn]
    public struct DrawVertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    [VertexOutPixelIn]
    public struct DrawPixel
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    public struct Lamp
    {
        public Float3 Direction;
        public float Power;
        public Float3 Color;
    }

    [ConstantBuffer]
    public struct DrawScene
    {
        public float First;
        public Float3 Three;
        public float AfterThree;
        public bool Flag;
        public int Count;
        public Float2 Pair;
        public Lamp Sun;
        [ArrayLength(3)] public float[] Weights;
        [ArrayLength(2)] public Float3[] Offsets;
        public float Last;
    }

    /// <summary>Where each constant lies: in a constant buffer, and among the constants that are in none.</summary>
    [ShaderEmit]
    public class DrawLayout : Shader
    {
        public DrawScene Scene;
        public float Loose;
        public Float3 LooseThree;
        public bool LooseFlag;
        public float LooseAfter;
        public Int2 Cell;
        public uint Bits;

        [Vertex]
        public DrawPixel Vertex(DrawVertex input)
        {
            DrawPixel output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Pixel]
        public Float4 Pixel(DrawPixel input)
        {
            float r = Scene.First + Scene.Three.X * 2f + Scene.Three.Y * 4f + Scene.Three.Z * 8f + Scene.AfterThree * 16f;
            float g = (Scene.Flag ? 1f : 0f) + (float)Scene.Count * 2f + Scene.Pair.X * 4f + Scene.Pair.Y * 8f
                + Scene.Sun.Direction.Z * 16f + Scene.Sun.Power * 32f + Scene.Sun.Color.X * 64f;
            float b = Scene.Weights[0] + Scene.Weights[1] * 2f + Scene.Weights[2] * 4f + Scene.Offsets[0].X * 8f + Scene.Offsets[1].Z * 16f + Scene.Last * 32f;
            float a = Loose + LooseThree.Y * 2f + (LooseFlag ? 4f : 0f) + LooseAfter * 8f + (float)Cell.X * 16f + (float)Cell.Y * 32f + (float)Bits * 64f;
            return new Float4(r, g, b, a);
        }
    }

    /// <summary>An element of a buffer of elements, with a member of every kind.</summary>
    public struct DrawSpot
    {
        public Float3 Color;
        public float Power;
        public Float2 Pair;
        public Float2x2 Turn;
        [ArrayLength(2)] public float[] Weights;
        public Lamp Inner;
        public uint Count;
    }

    /// <summary>Where each value of an element of a buffer of elements lies, and where the next element starts.</summary>
    [ShaderEmit]
    public class DrawBuffers : Shader
    {
        public int Pick;
        public StructuredBuffer<DrawSpot> Spots;
        public StructuredBuffer<Float3> Points;
        public StructuredBuffer<float> Numbers;
        public StructuredBuffer<Float4x4> Bones;

        [Vertex]
        public DrawPixel Vertex(DrawVertex input)
        {
            DrawPixel output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Pixel]
        public Float4 Pixel(DrawPixel input)
        {
            DrawSpot spot = Spots[Pick];
            DrawSpot next = Spots[Pick + 1];
            float r = spot.Color.X + spot.Color.Z * 2f + spot.Power * 4f + spot.Pair.Y * 8f + next.Color.Y * 16f + next.Power * 32f;
            float g = spot.Turn.M12 + spot.Turn.M21 * 2f + spot.Weights[1] * 4f + spot.Inner.Power * 8f + (float)spot.Count * 16f
                + next.Inner.Color.X * 32f + (float)next.Count * 64f;
            float b = Points[1].Z + Points[2].X * 2f + Numbers[3] * 4f + Numbers[0] * 8f;
            float a = Bones[1].M14 + Bones[1].M41 * 2f + Bones[0].M23 * 4f;
            return new Float4(r, g, b, a);
        }
    }

    /// <summary>What a matrix is: its cells, its rows, and its products with vectors and with matrices.</summary>
    [ShaderEmit]
    public class DrawMatrix : Shader
    {
        public Float4x4 World;
        public Float3x4 Wide;
        public Float4x3 Tall;
        public Float2x2 Small;
        public Float4 Point;
        public Float3 Axis;

        [Vertex]
        public DrawPixel Vertex(DrawVertex input)
        {
            DrawPixel output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Pixel]
        public Float4 Pixel(DrawPixel input)
        {
            // A vector in front of a matrix is a row, behind it a column.
            Float4 rowTimes = Mul(Point, World);
            Float4 timesColumn = Mul(World, Point);
            float r = rowTimes.X + rowTimes.Y * 2f + rowTimes.Z * 4f + rowTimes.W * 8f
                + timesColumn.X * 16f + timesColumn.Y * 32f + timesColumn.Z * 64f + timesColumn.W * 128f;

            // Matrices that are not square.
            Float3 wide = Mul(Wide, Point);
            Float4 axisWide = Mul(Axis, Wide);
            Float4 tall = Mul(Tall, Axis);
            float g = wide.X + wide.Y * 2f + wide.Z * 4f + axisWide.X * 8f + axisWide.W * 16f + tall.X * 32f + tall.W * 64f;

            // The cells and the rows.
            Float4 second = World[1];
            Float3 last = Tall[3];
            float b = World.M23 + Wide.M34 * 2f + Tall.M41 * 4f + Small.M21 * 8f + Small.M12 * 16f + second.X * 32f + second.W * 64f + last.Y * 128f;

            // A product of two matrices, and a matrix made of its rows.
            Float4x4 twice = Mul(World, World);
            Float3x3 square = Mul(Wide, Tall);
            Float2x2 made = new Float2x2(new Float2(Point.X, Point.Y), new Float2(Point.Z, Point.W));
            Float2 turned = Mul(made, new Float2(1f, 2f));
            float a = twice.M12 + twice.M31 * 2f + twice.M44 * 4f + square.M13 * 8f + square.M32 * 16f + turned.X * 32f + turned.Y * 64f;
            return new Float4(r, g, b, a);
        }
    }

    public enum DrawMode
    {
        Off,
        Half = 2,
        Full = 5
    }

    public static class DrawCounter
    {
        public static int Calls;

        public static readonly Float3 Luma = new Float3(0.25f, 0.5f, 0.125f);

        public static float Twice(float value)
        {
            Calls++;
            return value * 2f;
        }
    }

    /// <summary>What the languages compute differently by themselves: the rest of a division, bools, a switch, a static field.</summary>
    [ShaderEmit]
    public class DrawMath : Shader
    {
        public int Minus = -7;
        public int Three = 3;
        public float Real = -7.5f;
        public float Two = 2f;
        public uint Bits = 0xF0u;
        public DrawMode Mode = DrawMode.Full;
        public bool Yes = true;
        public bool No;

        [Vertex]
        public DrawPixel Vertex(DrawVertex input)
        {
            DrawPixel output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Pixel]
        public Float4 Pixel(DrawPixel input)
        {
            // The rest of a division has the sign of what is divided, and a division of integers is cut off.
            int rest = Minus % Three;
            int quotient = Minus / Three;
            float realRest = Real % Two;
            float r = (float)rest + (float)quotient * 4f + realRest * 16f;

            bool both = Yes & No;
            bool either = Yes | No;
            bool one = Yes ^ No;
            float g = (both ? 1f : 0f) + (either ? 2f : 0f) + (one ? 4f : 0f) + (float)(Bits >> 4) * 8f + (float)((int)Bits & 0x30);

            float b;
            switch (Mode)
            {
                case DrawMode.Off:
                    b = 1f;
                    break;
                case DrawMode.Half:
                    b = 2f;
                    break;
                case DrawMode.Full:
                    b = 3f;
                    break;
                default:
                    b = 4f;
                    break;
            }
            for (int i = 0; i < Three; i++)
            {
                b += DrawCounter.Twice((float)i);
            }

            float a = (float)DrawCounter.Calls + Dot(DrawCounter.Luma, new Float3(8f, 4f, 16f));
            return new Float4(r, g, b, a);
        }
    }

    [VertexOutPixelIn]
    public struct DrawnValues
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
        [TexCoord(1)] public Float3 Moved;
        [Color] public Float4 Color;
    }

    /// <summary>What the pixel function of <see cref="DrawStages"/> reads: fewer values than the vertex function returns, in another order.</summary>
    [VertexOutPixelIn]
    public struct DrawnRead
    {
        [Color] public Float4 Color;
        [TexCoord(1)] public Float3 Moved;
        [Position] public Float4 Position;
    }

    [PixelOut]
    public struct DrawTargets
    {
        [Target(0)] public Float4 First;
        [Target(1)] public Float4 Second;
    }

    /// <summary>What goes from one stage to the other, two textures with one sampler, and two colors.</summary>
    [ShaderEmit]
    public class DrawStages : Shader
    {
        public Float3 Shift;
        public Float4 Tint;
        public float Gain;
        [Slot(2)] public Texture2D Diffuse;
        [Slot(0)] public Texture2D Detail;
        public SamplerState Linear;

        [Vertex]
        public DrawnValues Vertex(DrawVertex input)
        {
            DrawnValues output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            output.Moved = new Float3(input.UV, 1f) + Shift;
            output.Color = input.Color * Tint;
            return output;
        }

        [Pixel]
        public DrawTargets Pixel(DrawnRead input)
        {
            DrawTargets output;
            Float2 middle = new Float2(0.5f, 0.5f);
            output.First = Diffuse.Sample(Linear, middle) * input.Color;
            output.Second = Detail.Sample(Linear, middle) * Gain + new Float4(input.Moved, 1f);
            return output;
        }
    }
}
