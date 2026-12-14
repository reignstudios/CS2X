using CS2X;

namespace Demo
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
    }

    public class NotMarked : Shader
    {
        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return input.Color;
        }
    }
}
