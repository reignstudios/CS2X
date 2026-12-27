using CS2X;

// What GLSL 1.10 and 1.20 have by an extension of GLSL only, each use with the extension on its
// line ("extension: <name>", once for each error of the line in a build without the
// extension: a statement with operators of bits is one error). GLSL 1.40 and later have all of it always. The reference compiler knows
// GL_ARB_shader_texture_lod and does not know GL_EXT_gpu_shader4, so each has its shader.
namespace Extensions
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexIn]
    public struct Numbered
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
        [Semantic("SV_VertexID")] public int Vertex; // extension: opengl-gpu-shader4
        [Semantic("SV_InstanceID")] public int Instance; // extension: opengl-gpu-shader4
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    [ShaderEmit]
    public class Lod : Shader
    {
        public Float4x4 ViewProjection;
        public Texture2D Diffuse;
        public TextureCube Sky;
        public Texture3D Volume;
        public SamplerState Linear;

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            // A vertex function reads a level it names in every version of GLSL.
            float height = Diffuse.SampleLevel(Linear, input.UV, 0f).X + Volume.SampleLevel(Linear, input.Position, 0f).X;
            height += Sky.SampleLevel(Linear, input.Position, 0f).X;
            height += Diffuse.SampleGrad(Linear, input.UV, input.UV, input.UV).X; // extension: opengl-texture-lod
            output.Position = Mul(new Float4(input.Position + new Float3(0f, height, 0f), 1f), ViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float3 around = new Float3(input.UV, 1f);
            Float2 slope = Ddx(input.UV) + Ddy(input.UV);
            Float4 color = Diffuse.SampleLevel(Linear, input.UV, 1f); // extension: opengl-texture-lod
            color += Diffuse.SampleGrad(Linear, input.UV, slope, slope); // extension: opengl-texture-lod
            color += Sky.SampleLevel(Linear, around, 2f); // extension: opengl-texture-lod
            color += Sky.SampleGrad(Linear, around, around, around); // extension: opengl-texture-lod
            color += Volume.SampleLevel(Linear, around, 0f); // extension: opengl-texture-lod
            color += Volume.SampleGrad(Linear, around, around, around); // extension: opengl-texture-lod
            return color;
        }
    }

    [ShaderEmit]
    public class Bits : Shader
    {
        public Float4x4 ViewProjection;
        public Texture2D Diffuse;
        public Texture3D Volume;
        public int Mask;

        private int Mix(int value)
        {
            int low = value & Mask; // extension: opengl-gpu-shader4
            low |= value << 2; // extension: opengl-gpu-shader4
            return (low ^ ~value) >> 1; // extension: opengl-gpu-shader4
        }

        [Vertex]
        public Mid Vertex(Numbered input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position + new Float3(0f, 0f, (float)(input.Vertex + input.Instance)), 1f), ViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float4 color = Diffuse.Load(new Int3(1, 2, 0)); // extension: opengl-gpu-shader4
            color += Volume.Load(new Int4(1, 2, 3, 0)); // extension: opengl-gpu-shader4
            return color * (float)Mix((int)input.UV.X);
        }
    }
}
