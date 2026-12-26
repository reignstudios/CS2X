using CS2X;

namespace Demo
{
    [VertexIn]
    public struct VertexInput
    {
        [Position] public Float3 Position;
        [Normal] public Float3 Normal;
        [TexCoord(0)] public Float2 UV;
        [Color(0), Stream(1)] public Float4 Color;
    }

    [VertexOutPixelIn]
    public struct PixelInput
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
        [TexCoord(1)] public Float3 Normal;
        [Color(0)] public Float4 Color;
    }

    [PixelOut]
    public struct PixelOutput
    {
        [Target(0)] public Float4 Color;
    }

    /// <summary>What changes once a frame: a constant buffer.</summary>
    [ConstantBuffer]
    public struct PerFrame
    {
        public Float4x4 ViewProjection;
        public Float3 LightDirection;
        public float Ambient;
    }

    public enum Fog
    {
        None,
        Linear,
        Squared
    }

    public static class Colors
    {
        public const float Gamma = 2.2f;
        public static readonly Float3 Luma = new Float3(0.299f, 0.587f, 0.114f);

        public static float Brightness(Float3 color)
        {
            return Shader.Dot(color, Luma);
        }
    }

    /// <summary>A shader without light: the base of the others. It is not marked [ShaderEmit], so nothing is written for it.</summary>
    public class Unlit : Shader
    {
        public PerFrame Frame;
        public Float4x4 World;
        public Float4 Tint = new Float4(1f, 1f, 1f, 1f);

        [Vertex]
        public PixelInput Vertex(VertexInput input)
        {
            PixelInput output;
            Float4 world = Mul(new Float4(input.Position, 1f), World);
            output.Position = Mul(world, Frame.ViewProjection);
            output.UV = input.UV;
#if CS2X_GLSL_1_10
            // GLSL 1.10 makes no matrix of a matrix.
            output.Normal = Mul(input.Normal, new Float3x3(World[0].XYZ, World[1].XYZ, World[2].XYZ));
#else
            output.Normal = Mul(input.Normal, (Float3x3)World);
#endif
            output.Color = input.Color * Tint;
            return output;
        }

        [Pixel]
        public virtual PixelOutput Pixel(PixelInput input)
        {
            PixelOutput output;
            output.Color = Shade(input);
            return output;
        }

        protected virtual Float4 Shade(PixelInput input)
        {
            return input.Color;
        }
    }

    [ShaderEmit]
    public class Textured : Unlit
    {
        public Texture2D Diffuse;
        public SamplerState Linear;
        public Fog FogMode;
        public float FogDensity = 0.5f;

        protected override Float4 Shade(PixelInput input)
        {
            Float4 color = base.Shade(input) * Diffuse.Sample(Linear, input.UV);
            float light = Saturate(Dot(Normalize(input.Normal), -Frame.LightDirection)) + Frame.Ambient;
            color.XYZ = color.XYZ * light;
            switch (FogMode)
            {
                case Fog.Linear:
                    color.XYZ = Lerp(color.XYZ, new Float3(Colors.Brightness(color.XYZ)), FogDensity);
                    break;
                case Fog.Squared:
                    color.XYZ = Lerp(color.XYZ, new Float3(Colors.Brightness(color.XYZ)), FogDensity * FogDensity);
                    break;
            }
            return color;
        }
    }
}