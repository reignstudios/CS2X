using CS2X;

namespace Refused
{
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

    [ConstantBuffer]
    public struct Frame
    {
        public Float4 Tint;
        [ArrayLength(2)] public Light[] Lights;
    }

    /// <summary>C# takes a struct with an array of itself. HLSL cannot: its array is the elements themselves.</summary>
    public struct Node
    {
        public float Value;
        [ArrayLength(2)] public Node[] Children; // expect: CS2X1058
    }

    public struct Outer
    {
        [ArrayLength(2)] public Inner[] Inners; // expect: CS2X1058
    }

    public struct Inner
    {
        [ArrayLength(2)] public Outer[] Outers; // expect: CS2X1058
    }

    [ShaderEmit]
    public class Holder : Shader
    {
        [ArrayLength(2)] public Frame[] Buffers; // expect: CS2X1058
        [ArrayLength(2)] public Texture2D[] Textures; // expect: CS2X1055
        [ArrayLength(2)] public SamplerState[] Samplers; // expect: CS2X1055
        [ArrayLength(4)] public float[,] Grid; // expect: CS2X1055 CS2X1016
        [ArrayLength(2)] public float[][] Jagged; // expect: CS2X1055
        public Light[] Unsized; // expect: CS2X1058
        [ArrayLength(2)] public Light[] Fine;
        public Frame Frame;

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return new Float4(Fine[1].Color, Frame.Lights[0].Power) * Frame.Tint;
        }
    }
}