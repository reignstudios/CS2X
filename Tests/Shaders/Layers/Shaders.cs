using CS2X;

namespace Stack
{
    [VertexIn]
    public struct Corner
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [TexCoord(1)] public float Height;
    }

    [ShaderEmit]
    public class Layers : Shader
    {
        public Float4x4 ViewProjection;
        public float Layer;
        public Texture2D Base;
        public Texture2DArray Sheets;
        [Slot(4)] public Texture2DArray Masks;
        public TextureCube Sky;
        public SamplerState Linear;

        [Vertex]
        public Mid Vertex(Corner input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), ViewProjection);
            output.UV = input.UV;
            output.Height = Sheets.SampleLevel(Linear, new Float3(input.UV, Layer), 0f).X;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float3 place = new Float3(input.UV, Layer);
            Float4 color = Sheets.Sample(Linear, place);
            color += Sheets.SampleLevel(Linear, place, 1f);
            color += Sheets.SampleBias(Linear, place, 0.5f);
            color += Sheets.SampleGrad(Linear, place, Ddx(input.UV), Ddy(input.UV));
            color += Sheets.Load(new Int4(1, 2, 3, 0));
            color *= Masks.Sample(Linear, new Float3(input.UV, 0f)).X * input.Height;
            return color * Base.Sample(Linear, input.UV) + Sky.Sample(Linear, place);
        }
    }
}