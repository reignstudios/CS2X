// platform: hlsl-6.0
using CS2X;

namespace Refused
{
    [VertexIn]
    public struct Vertex
    {
        [Position] public Float3 Position;
        [TexCoord] public long Id; // expect: CS2X1057
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public ulong Id; // expect: CS2X1057
    }

    public enum Big : long // expect: CS2X1055
    {
        One = 1
    }

    [ShaderEmit]
    public class Wide : Shader
    {
        public long Ticks;
        public short Small; // expect: CS2X1055

        [Vertex]
        public Mid Vertex(Vertex input)
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            output.Id = (ulong)(input.Id + Ticks);
            return output;
        }
    }
}