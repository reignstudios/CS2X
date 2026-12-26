// Matrices that are not square: every HLSL, GLSL from 1.20 on, GLSL ES from 3.00 on.
#if !CS2X_GLSL || CS2X_GLSL_1_20_OR_GREATER || CS2X_GLSL_ES_3_00_OR_GREATER
#define RECTANGULAR
#endif
using CS2X;

namespace Features
{
    [VertexIn]
    public struct VertexInput
    {
        [Position] public Float3 Position;
        [Normal] public Float3 Normal;
        [TexCoord(0)] public Float2 UV;
        [BlendWeight, Stream(1)] public Float4 Weights;
        [Semantic("FOG", 0), Stream(1)] public float Fog;
    }

    [VertexOutPixelIn]
    public struct PixelInput
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
        [TexCoord(1)] public Float3 Normal;
        [TexCoord(2)] public float Fog;
    }

    [PixelOut]
    public struct PixelOutput
    {
        [Target(0)] public Float4 Color;
#if !CS2X_GLSL_ES_1_00
        // GLSL ES 1.00 has one color a pixel function writes.
        [Target(1)] public Float4 Bright;
#endif
    }

    /// <summary>A struct that is a value of constants: a constant of this type is its fields, one after the other.</summary>
    public struct Light
    {
        public Float3 Direction;
        public float Power;
        public Float3 Color;
    }

    [ConstantBuffer(2)]
    public struct Scene
    {
        public Float4x4 ViewProjection;
        public Light Sun;
        public float AfterStruct;
        [ArrayLength(2)] public Float3[] Offsets;
        public float AfterArray;
        public Float2 Scale;
        public int Count;
    }

    public enum Quality
    {
        Low = 1,
        Medium = 2,
        High = 4
    }

    /// <summary>A struct with a constructor and methods: each is a function that takes the struct.</summary>
    public struct Accumulator
    {
        public Float3 Sum;
        public float Weight;

        public Accumulator(Float3 start)
        {
            Sum = start;
            Weight = 1f;
        }

        public void Add(Float3 value, float weight)
        {
            Sum += value * weight;
            Weight += weight;
        }

        public Float3 Average()
        {
            return Sum / Weight;
        }
    }

    public static class Maths
    {
        public const int Steps = 4;
        public const float Half = 0.5f;
        public static readonly Float2 Unit = new Float2(1f, 1f);
        public static int Calls;

        public static float Square(float value)
        {
            Calls++;
            return value * value;
        }

        public static Float3 Square(Float3 value)
        {
            return value * value;
        }

        public static void Split(Float4 value, out Float3 color, out float alpha)
        {
            color = value.XYZ;
            alpha = value.W;
        }

        public static void Scale(ref Float3 value, float by)
        {
            value *= by;
        }
    }

    [ShaderEmit]
    public class Features : Shader
    {
        public Scene Scene;
        public Float4x4 World;
        public Light Lamp;
        public float AfterStruct;
        [ArrayLength(2)] public Float3[] Points;
        public float AfterArray;
#if RECTANGULAR
        public Float3x4 Wide;
        public Float4x3 Tall;
#else
        public Float4x4 Wide;
        public Float4x4 Tall;
#endif
        public Float2x2 Small;
        public Float2 Pair = new Float2(0.5f, 2f);
        public Float3 Triple;
        public int Mode = 3;
        public bool Enabled = true;
        public Quality Level = Quality.Medium;
        [Slot(3)] public Texture2D Albedo;
        public TextureCube Sky;
        [Slot(2)] public SamplerState Linear;

        [Vertex]
        public PixelInput Vertex(VertexInput input)
        {
            PixelInput output;
            Float4 world = Mul(new Float4(input.Position, 1f), World);
            for (int i = 0; i < 2; i++)
            {
                world.XYZ += Scene.Offsets[i] * input.Weights.X;
            }
            output.Position = Mul(world, Scene.ViewProjection);
            output.UV = input.UV * Scene.Scale + Pair;
#if RECTANGULAR
            output.Normal = Mul(Tall, input.Normal).XYZ + Mul(input.Normal, (Float3x3)World);
#elif CS2X_GLSL_1_10
            // GLSL 1.10 makes no matrix of a matrix.
            output.Normal = Mul(Tall, new Float4(input.Normal, 0f)).XYZ + Mul(input.Normal, new Float3x3(World[0].XYZ, World[1].XYZ, World[2].XYZ));
#else
            output.Normal = Mul(Tall, new Float4(input.Normal, 0f)).XYZ + Mul(input.Normal, (Float3x3)World);
#endif
            output.Fog = input.Fog * (float)Scene.Count;
            return output;
        }

        private Float3 Lit(Float3 normal, Light light)
        {
            float amount = Saturate(Dot(normal, -light.Direction)) * light.Power;
            return light.Color * amount;
        }

        private float Loops(float start)
        {
            float total = start;
            for (int i = 0; i < Maths.Steps; i++)
            {
                if (i == 2) continue;
                total += Maths.Square(Maths.Half) * (float)i;
                if (total > 10f) break;
            }
            int left = 3;
            while (left > 0)
            {
                total *= 0.5f;
                left--;
            }
            do
            {
                total += 1f;
                left++;
            }
            while (left < 2);
            return total;
        }

        private float Choose(int mode, float value)
        {
            float result = 0f;
            switch (mode)
            {
                case 0:
                    result = value;
                    break;
                case 1:
                case 2:
                    if (value > 0.5f)
                    {
                        result = 1f;
                        break;
                    }
                    result = value * 2f;
                    break;
                default:
                    result = -value;
                    break;
            }
            return result;
        }

        [Pixel]
        public PixelOutput Pixel(PixelInput input)
        {
            PixelOutput output;
            Float3 normal = Normalize(input.Normal);
            Float4 albedo = Albedo.Sample(Linear, input.UV);
            Float3 color;
            float alpha;
            Maths.Split(albedo, out color, out alpha);

            var total = new Accumulator(Lit(normal, Lamp));
            total.Add(Lit(normal, Scene.Sun), Scene.AfterStruct + AfterStruct);
            total.Add(Points[0] + Points[1], AfterArray + Scene.AfterArray);
            color *= total.Average();
            Maths.Scale(ref color, Loops(input.Fog));

#if RECTANGULAR
            Float3 sky = Sky.Sample(Linear, Reflect(-normal, Mul(Wide, new Float4(normal, 0f)))).XYZ;
#else
            Float3 sky = Sky.Sample(Linear, Reflect(-normal, Mul(Wide, new Float4(normal, 0f)).XYZ)).XYZ;
#endif
            color = Enabled && alpha > 0.1f ? Lerp(color, sky, Small.M11 * Small.M22) : Maths.Square(color);
            color += Triple * Choose(Mode, alpha) * Maths.Unit.X;
            if (Level == Quality.High || Level == Quality.Medium)
            {
                color = Pow(Abs(color), new Float3(1f / 2.2f));
            }
#if CS2X_HLSL_4_0_OR_GREATER || CS2X_GLSL_1_30_OR_GREATER || CS2X_GLSL_ES_3_00_OR_GREATER
            int bits = (Mode & 6) | (Mode << 2) ^ ~Mode;
            uint mask = (uint)bits >> 1;
            color.X += (float)(mask % 2u);
#endif
            output.Color = new Float4(color, alpha);
#if !CS2X_GLSL_ES_1_00
            output.Bright = new Float4(Max(color - new Float3(1f), new Float3(0f)), (float)Maths.Calls);
#endif
            return output;
        }
    }

    /// <summary>A second shader of the project, with a pixel function only.</summary>
    [ShaderEmit]
    public class Flat : Shader
    {
        public Float4 Color = new Float4(0f, 1f, 0f, 1f);

        [Pixel]
        public Float4 Pixel(PixelInput input)
        {
            return Color * input.Fog;
        }
    }
}
