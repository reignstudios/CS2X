// Unsigned integers and the operators on the bits of an integer: HLSL from 4.0 on, GLSL from 1.30 on, GLSL ES from 3.00 on.
#if !CS2X_GLSL || CS2X_GLSL_1_30_OR_GREATER || CS2X_GLSL_ES_3_00_OR_GREATER
#define BITS
#endif
using CS2X;

namespace Language
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    public interface IShape
    {
        float Area();
    }

    public struct Circle : IShape
    {
        public float Radius;
        public float Area() { return 3.14159f * Radius * Radius; }
    }

    public struct Box : IShape
    {
        public Float2 Size;
        public int Count;
        public bool Solid;
        public float Area() { return Size.X * Size.Y; }
        public void Grow() { Count++; Size *= 2f; }
        public static Box operator +(Box left, Box right)
        {
            Box sum = left;
            sum.Size += right.Size;
            return sum;
        }
    }

    public struct Kernel
    {
        [ArrayLength(3)] public float[] Weights;
        public float Scale;
    }

    public enum Mode { Off, On = 5 }

    public static class Tools
    {
#if CS2X_METAL || (CS2X_GLSL && !CS2X_GLSL_4_00_OR_GREATER)
        // GLSL has "double" from 4.00 on, and GLSL ES and the Metal Shading Language have none.
        public const float Tau = 6.2831855f;
#else
        public const double Tau = 6.283185307179586;
#endif
        public static readonly Float2 Unit = new Float2(1f, 1f);

        public static float Measure(IShape shape) { return shape.Area() * 2f; }
        public static T Pick<T>(bool first, T a, T b) { return first ? a : b; }
        public static bool Try(float value, out float half)
        {
            half = value * 0.5f;
            return value > 0f;
        }
    }

    [ShaderEmit]
    public class Probe : Shader
    {
#if CS2X_METAL || (CS2X_GLSL && !CS2X_GLSL_4_00_OR_GREATER)
        public float Precise = 0.1f;
#else
        public double Precise = 0.1;
#endif
        public Kernel Blur;
        public Float4x4 Matrix;
        public Mode Switch = Mode.On;
#if BITS
        public uint Flags = 0x10u;
#else
        public int Flags = 0x10;
#endif

        private float Search(float limit)
        {
            float found = -1f;
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 3; x++)
                {
                    if ((float)(x * y) > limit) return (float)(x + y);
                    if (x == y) continue;
                    found += Blur.Weights[x] * Blur.Scale;
                }
                if (found > limit) break;
            }
            int n = 0;
            while (true)
            {
                n += 2;
                if (n > 6) break;
            }
#if CS2X_GLSL || CS2X_METAL
            // What the oldest versions of GLSL write without the words of the newer ones, and the Metal Shading Language with a function or a conversion:
            // a remainder of floats, and the "and" and "or" that compute both sides.
            bool both = found > 0f & limit > 0f | n > 2;
            found += limit % 3f + Fmod(limit, 2f) + (both ? 1f : 0f);
#endif
            return found + (float)(n / 4) + (float)(n % 3) + 7.5f % 2f;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Circle circle;
            circle.Radius = input.UV.X;
            Box box = default(Box);
            box.Size = input.UV;
            box.Grow();
            Box unit = new Box { Size = Tools.Unit, Count = 1, Solid = true };
            Box both = box + unit;
            float area = Tools.Measure(circle) + Tools.Measure(both);
            if (Tools.Try(area, out float half))
            {
                area = half;
            }
            else if (both.Solid)
            {
                area = -area;
            }
#if CS2X_METAL || (CS2X_GLSL && !CS2X_GLSL_4_00_OR_GREATER)
            float wide = Precise * Tools.Tau + 0.25f;
#else
            double wide = Precise * Tools.Tau + 0.25;
#endif
            Float4 color = new Float4(0f);
            color.XY *= 2f;
            color[2] = Matrix.M12 + Matrix[1].Z;
            color.W = Tools.Pick(Switch == Mode.On, 1f, 0.5f) + (float)(int)Switch;
#if BITS
            Mode other = (Mode)(Flags > 3u ? 5 : 0);
#else
            Mode other = (Mode)(Flags > 3 ? 5 : 0);
#endif
            Float3 picked = Tools.Pick(other != Switch, color.XYZ, new Float3((float)wide));
            color.XYZ = picked + Search(area);
#if BITS
            color.X += (float)(Flags & 0xFFu);
#else
            color.X += (float)(Flags % 256);
#endif
            return color;
        }
    }
}