using CS2X;

namespace Demo
{
    [VertexIn]
    public struct Vertex
    {
        [Position] public Float3 Position;
        [Normal] public Float3 Normal;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [TexCoord(1)] public Float3 Normal;
    }

    public struct Light
    {
        public Float3 Direction;
        public Float3 Color;
        public float Power;
    }

    /// <summary>A struct with an array of structs in it.</summary>
    public struct Rig
    {
        [ArrayLength(2)] public Light[] Lights;
        public float Gain;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4x4 ViewProjection;
        public float Lead;
        [ArrayLength(2)] public Light[] Lamps;
        public float After;
        [ArrayLength(2)] public Rig[] Rigs;
        public float End;
    }

    [ShaderEmit]
    public class Arrays : Shader
    {
        public Scene Scene;
        public float Ambient;
        [ArrayLength(3)] public Light[] Lights;
        public float After;
        [ArrayLength(2)] public Rig[] Rigs;
        public float Tail;
#if CS2X_HLSL_5_0_OR_GREATER || CS2X_GLSL_4_00_OR_GREATER
        public double Wide;
        public float Last;
        public double Deep;
#endif

        private Float3 Lit(Float3 normal, Light light)
        {
            return light.Color * (Saturate(Dot(normal, -light.Direction)) * light.Power);
        }

        [Vertex]
        public Mid Vertex(Vertex input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), Scene.ViewProjection);
            float gain = Scene.Lead + Scene.After + Scene.End + Ambient;
            for (int i = 0; i < 2; i++)
            {
                gain += Scene.Lamps[i].Power * Scene.Rigs[i].Gain + Scene.Rigs[i].Lights[1].Power;
            }
            output.UV = input.UV * gain;
            output.Normal = input.Normal;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float3 normal = Normalize(input.Normal);
            Float3 color = new Float3(Ambient, Ambient, Ambient);
            for (int i = 0; i < 3; i++)
            {
                color += Lit(normal, Lights[i]);
            }
            Light first = Rigs[0].Lights[0];
            color += Lit(normal, first) * Rigs[1].Gain + Rigs[1].Lights[1].Color * (After + Tail);
#if CS2X_HLSL_5_0_OR_GREATER || CS2X_GLSL_4_00_OR_GREATER
            color *= (float)(Wide + Deep) + Last;
#endif
            return new Float4(color, input.UV.X);
        }
    }
}