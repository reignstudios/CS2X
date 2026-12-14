// platform: hlsl-1.1
using CS2X;

namespace Refused
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
    }

    [ShaderEmit]
    public class Oldest : Shader
    {
        public Float4 Tint;
        public int Pick;

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float4 color = Lerp(input.Color, Tint, Saturate(Dot(input.Color.XYZ, Tint.XYZ)));
            color = Max(color, Tint); // expect: CS2X1054
            float[] steps = { 0.25f, 0.5f };
            color *= steps[1];
            color *= steps[Pick]; // expect: CS2X1054
            return Clamp(color, 0f, 1f); // expect: CS2X1054
        }
    }
}
