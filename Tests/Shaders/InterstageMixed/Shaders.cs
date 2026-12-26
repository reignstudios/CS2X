using CS2X;

namespace InterstageMixed
{
    [VertexIn]
    public struct Vertex
    {
        [Position] public Float3 Position;
        [TexCoord(0)] public Float2 UV;
        [Color] public Float4 Color;
    }

    [VertexOutPixelIn]
    public struct Written
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
        [Color] public Float4 Color;
    }

    /// <summary>The values of <see cref="Written"/> in another order: Direct3D finds each by its semantic, Vulkan would read the color where the UV is.</summary>
    [VertexOutPixelIn]
    public struct Reordered
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
        [TexCoord(0)] public Float2 UV;
    }

    [ShaderEmit]
    public class Mixed : Shader
    {
        public Float4x4 WorldViewProjection;

        [Vertex]
        public Written Vertex(Vertex input)
        {
            Written output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Reordered input)
        {
            return input.Color * input.UV.X;
        }
    }
}
