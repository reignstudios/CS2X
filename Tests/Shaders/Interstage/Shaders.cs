using CS2X;

namespace Interstage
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
        [TexCoord(1)] public Float3 Normal;
        [Color] public Float4 Color;
    }

    /// <summary>The first values of <see cref="Written"/>, in its order: each is where the vertex function writes it.</summary>
    [VertexOutPixelIn]
    public struct Leading
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
        [TexCoord(1)] public Float3 Normal;
    }

    public abstract class Base : Shader
    {
        public Float4x4 WorldViewProjection;

        [Vertex]
        public Written Vertex(Vertex input)
        {
            Written output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Normal = input.Position;
            output.Color = input.Color;
            return output;
        }
    }

    [ShaderEmit]
    public class Same : Base
    {
        [Pixel]
        public Float4 Pixel(Written input)
        {
            return input.Color * input.UV.X + new Float4(input.Normal, 0f);
        }
    }

    [ShaderEmit]
    public class Fewer : Base
    {
        [Pixel]
        public Float4 Pixel(Leading input)
        {
            return new Float4(input.Normal * input.UV.Y, 1f);
        }
    }
}
