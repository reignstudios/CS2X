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

    public struct Glow
    {
        public float Strength;
        public Float3 Color;
    }

    /// <summary>
    /// One element of a buffer, with a member of every kind: where each lies is what the
    /// metadata says, and it differs between the graphics APIs.
    /// </summary>
    public struct Particle
    {
        public Float3 Position;
        public float Life;
        public Float2 UV;
        public Float3 Velocity;
        public float Mass;
        public Float4x4 World;
        public Float3x2 Small;
        [ArrayLength(3)] public float[] Weights;
        public Glow Inside;
        [ArrayLength(2)] public Glow[] Many;
        public int Count;
        public uint Flags;
        public Float3 Tail;
        [ArrayLength(2)] public Float3[] Points;
        public Float2x2 Turn;
    }

    /// <summary>Buffers of elements that a pixel function reads, by a constant, a computed and an unsigned index.</summary>
    [ShaderEmit]
    public class Buffers : Shader
    {
        public Float4x4 Transform;
        public int First;

        [Slot(0)] public Texture2D Diffuse;
        public SamplerState Linear;

        // Without a slot: the next free one, after the texture.
        public StructuredBuffer<Particle> Particles;
        [Slot(4)] public StructuredBuffer<Float3> Directions;
        public StructuredBuffer<Float4x4> Bones;
        public StructuredBuffer<float> Heights;

        [Vertex]
        public PixelInput Vertex(VertexInput input)
        {
            PixelInput output;
            output.Position = Mul(new Float4(input.Position, 1f), Transform);
            output.UV = input.Position.XY;
            return output;
        }

        private Float3 Lit(Particle particle, int direction)
        {
            return (particle.Inside.Color * particle.Inside.Strength) + (Directions[direction] * particle.Weights[1]);
        }

        [Pixel]
        public Float4 Pixel(PixelInput input)
        {
            Particle first = Particles[First];
            Particle next = Particles[First + 1];
            uint last = (uint)first.Count + first.Flags;
            Float3 color = Lit(first, 2) + next.Many[1].Color + next.Points[1] + Particles[last].Tail;
            Float4 moved = Mul(new Float4(first.Position + first.Velocity, 1f), Bones[next.Count]);
            Float2 turned = Mul(first.UV, next.Turn) + first.Small[2];
            float height = Heights[3] + first.Life + first.Mass + first.World[3][2];
            return Diffuse.Sample(Linear, input.UV + turned) * new Float4(color + moved.XYZ, height);
        }
    }
}
