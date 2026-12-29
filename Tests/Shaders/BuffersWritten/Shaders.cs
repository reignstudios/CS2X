using CS2X;

namespace Demo
{
    [VertexIn]
    public struct VertexInput
    {
        [Position] public Float3 Position;
    }

    [VertexOutPixelIn]
    public struct PixelInput
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
    }

    public struct Hit
    {
        public Float3 Color;
        public float Depth;
        public Int2 Place;
        public uint Count;
    }

    /// <summary>
    /// A pixel function that writes a buffer of elements and textures beside the color it
    /// returns. A texture of one number is read and written; one of four is written alone.
    /// </summary>
    [ShaderEmit]
    public class BuffersWritten : Shader
    {
        public Float4x4 Transform;
        public Float4 Tint = new Float4(1f, 0.5f, 0.25f, 1f);

        public StructuredBuffer<Hit> Before;
        public RWStructuredBuffer<Hit> Hits;

        // Seven things are written: Direct3D 11 has eight slots for that, and the color of the pixel function takes one.
        [Format(TextureFormat.Rgba16Float)] public RWTexture2D<Float4> Half;
        public RWTexture2D<float> Depths;
        public RWTexture2D<uint> Counts;
        [Format(TextureFormat.Rgba16Int)] public RWTexture2D<Int4> Places;
        public RWTexture3D<Float4> Volume;
        public RWTexture2DArray<int> Layers;

        [Vertex]
        public PixelInput Vertex(VertexInput input)
        {
            PixelInput output;
            output.Position = Mul(new Float4(input.Position, 1f), Transform);
            output.UV = input.Position.XY;
            return output;
        }

        private void Count(UInt2 place)
        {
            Counts[place] = Counts[place] + 1u;
        }

        [Pixel]
        public Float4 Pixel(PixelInput input)
        {
            Int2 place = new Int2((int)input.Position.X, (int)input.Position.Y);
            Hit hit = Before[place.X];
            hit.Color = hit.Color * Tint.XYZ;
            hit.Depth = Min(hit.Depth, Depths[place]);
            hit.Place = place;
            hit.Count = hit.Count + 1u;
            Hits[place.X] = hit;
            Hit old = Hits[0u];

            Depths[place] = hit.Depth;
            Half[place] = new Float4(old.Color, hit.Depth);
            Places[new UInt2(1u, 2u)] = new Int4(1, 2, 3, 4);
            Places[place] = new Int4(place.X, place.Y, old.Place.X, old.Place.Y);
            Volume[new Int3(place.X, place.Y, 0)] = Tint * hit.Depth;
            Layers[new Int3(place.X, place.Y, 1)] = Layers[new Int3(place.X, place.Y, 0)] + 1;
            Count(new UInt2((uint)place.X, (uint)place.Y));
            return new Float4(hit.Color, hit.Depth);
        }
    }
}
