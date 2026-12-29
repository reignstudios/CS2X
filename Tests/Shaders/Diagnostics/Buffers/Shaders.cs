using CS2X;

namespace Refused
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    public struct Spot
    {
        public Float3 Color;
        public float Power;
    }

    /// <summary>A buffer is what a program gives the shader: no struct holds one.</summary>
    public struct Holder
    {
        public float Value;
        public StructuredBuffer<float> Inside; // expect: CS2X1058
        public RWTexture2D<Float4> Target; // expect: CS2X1058
    }

    public static class Tools
    {
        /// <summary>A buffer and a texture that is written are fields of the shader, and no function takes or returns one.</summary>
        public static float First(StructuredBuffer<float> values) // expect: CS2X1058
        {
            return values[0];
        }

        public static void Store(RWTexture2D<float> target, float value) // expect: CS2X1058
        {
            target[new Int2(0, 0)] = value;
        }
    }

    [ShaderEmit]
    public sealed class Refuses : Shader
    {
        public StructuredBuffer<Spot> Spots;
        public RWStructuredBuffer<float> Numbers;
        public RWTexture2D<Float4> Colors;
        [Slot(3), Format(TextureFormat.Rgba16Float)] public RWTexture2D<Float4> Half;

        // An element is a number, a vector, a matrix or a struct of those.
        public StructuredBuffer<Texture2D> Textures; // expect: CS2X1055
        public RWStructuredBuffer<SamplerState> Samplers; // expect: CS2X1055

        // A texel is four numbers or one.
        public RWTexture2D<Float3> Three; // expect: CS2X1055
        public RWTexture2D<Float2> Two; // expect: CS2X1055
        public RWTexture3D<Spot> Structs; // expect: CS2X1055
        public RWTexture2DArray<bool> Flags; // expect: CS2X1055
        public RWTexture2D<Float4x4> Matrices; // expect: CS2X1055

        // [Format] says what a texel of a texture that is written is, and nothing else has one.
        [Format(TextureFormat.Rgba8Unorm)] public StructuredBuffer<float> Formatted; // expect: CS2X1058
        [Format(TextureFormat.Rgba8Unorm)] public Texture2D Read; // expect: CS2X1058
        [Format(TextureFormat.R32Float)] public float Number; // expect: CS2X1058

        // The format holds what a texel is to the shader.
        [Format(TextureFormat.Rgba8UInt)] public RWTexture2D<Float4> Unsigned; // expect: CS2X1058
        [Format(TextureFormat.R32Float)] public RWTexture2D<Float4> OneOfFour; // expect: CS2X1058
        [Format(TextureFormat.Rgba16Float)] public RWTexture2D<float> FourOfOne; // expect: CS2X1058
        [Format(TextureFormat.Rgba32Int)] public RWTexture2D<UInt4> Signed; // expect: CS2X1058
        [Format(TextureFormat.R32UInt)] public RWTexture2D<int> UnsignedOne; // expect: CS2X1058

        // A shader has no array of buffers and none of textures that are written.
        [ArrayLength(2)] public StructuredBuffer<float>[] Many; // expect: CS2X1055
        [ArrayLength(2)] public RWTexture2D<Float4>[] Targets; // expect: CS2X1055

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            StructuredBuffer<Spot> spots = Spots; // expect: CS2X1058
            RWTexture2D<Float4> colors = Colors; // expect: CS2X1058
            Numbers[0] = Spots[1].Power;
            Half[new Int2(1, 2)] = new Float4(Spots[0].Color, Numbers[1]);
            return new Float4(spots[0].Color, 1f) + new Float4(Tools.First(Formatted));
        }
    }
}
