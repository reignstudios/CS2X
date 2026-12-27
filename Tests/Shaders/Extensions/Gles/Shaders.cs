using CS2X;

// What GLSL ES 1.00 has by an extension of GLSL only, each use with the extension on its line
// ("extension: <name>", once for each error of the line in a build without the extension).
// Later versions have all of it always. The reference compiler knows every extension of
// Extended and does not know GL_EXT_draw_buffers, so the second color is a shader of its own.
namespace Extensions
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    [PixelOut]
    public struct Out
    {
        [Target(0)] public Float4 Color;
        [Depth] public float Depth; // extension: gles-frag-depth
    }

    [PixelOut]
    public struct Two
    {
        [Target(0)] public Float4 Color;
        [Target(1)] public Float4 Bright; // extension: gles-draw-buffers
    }

    [ShaderEmit]
    public class Extended : Shader
    {
        public Float4x4 ViewProjection;
        public Texture2D Diffuse;
        public TextureCube Sky;
        public Texture3D Volume; // extension: gles-texture-3d
        public SamplerState Linear;

        private Float4 Soft(Float2 uv)
        {
            Float2 slope = Ddx(uv) + Ddy(uv); // extension: gles-derivatives gles-derivatives
            return Diffuse.SampleGrad(Linear, uv, slope, slope); // extension: gles-texture-lod
        }

        // Both functions call it: it is written for each stage, with the function that stage has.
        private float Base(Float2 uv)
        {
            return Diffuse.SampleLevel(Linear, uv, 3f).X; // extension: gles-texture-lod
        }

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            // A vertex function reads a level it names in every version of GLSL.
            float height = Diffuse.SampleLevel(Linear, input.UV, 0f).X + Sky.SampleLevel(Linear, input.Position, 1f).X;
            height += Volume.SampleLevel(Linear, new Float3(input.UV, 0f), 0f).X + Base(input.UV);
            output.Position = Mul(new Float4(input.Position + new Float3(0f, height, 0f), 1f), ViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Out Pixel(Mid input)
        {
            Float3 around = new Float3(input.UV, 1f);
            float width = Fwidth(input.UV.X); // extension: gles-derivatives
            Float4 color = Soft(input.UV) * Base(input.UV);
            color += Diffuse.SampleLevel(Linear, input.UV, 1f); // extension: gles-texture-lod
            color += Sky.SampleLevel(Linear, around, 2f); // extension: gles-texture-lod
            color += Sky.SampleGrad(Linear, around, around * width, around * width); // extension: gles-texture-lod
            color += Volume.Sample(Linear, around);
            Out output;
            output.Color = color;
            output.Depth = input.UV.Y;
            return output;
        }
    }

    [ShaderEmit]
    public class Buffers : Shader
    {
        public Float4x4 ViewProjection;
        public Float4 Tint;

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), ViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Two Pixel(Mid input)
        {
            Two output;
            output.Color = Tint;
            output.Bright = Tint * input.UV.X;
            return output;
        }
    }
}
