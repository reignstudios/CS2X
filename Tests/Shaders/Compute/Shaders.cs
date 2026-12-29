using CS2X;

namespace Demo
{
    public struct Particle
    {
        public Float3 Position;
        public float Life;
        public Float3 Velocity;
        public uint Seed;
    }

    /// <summary>What changes once a step: a constant buffer.</summary>
    [ConstantBuffer]
    public struct Step
    {
        public Float3 Gravity;
        public float Delta;
        public uint Count;
    }

    public enum Edge
    {
        Stop,
        Bounce,
        Wrap
    }

    /// <summary>
    /// Moves the particles of one buffer into another. A group is 64 threads in a row, and the
    /// function takes every number a thread is told.
    /// </summary>
    [ShaderEmit]
    public class Simulate : Shader
    {
        public Step Frame;
        public float Damping = 0.5f;
        public Edge Edges = Edge.Bounce;

        public StructuredBuffer<Particle> Before;
        public RWStructuredBuffer<Particle> After;
        public RWStructuredBuffer<uint> Alive;

        private static uint Next(uint seed)
        {
            return (seed * 1664525u) + 1013904223u;
        }

        private Particle Move(Particle particle)
        {
            particle.Velocity = particle.Velocity + (Frame.Gravity * Frame.Delta);
            particle.Position = particle.Position + (particle.Velocity * Frame.Delta);
            switch (Edges)
            {
                case Edge.Bounce:
                    if (particle.Position.Y < 0f)
                    {
                        particle.Position.Y = -particle.Position.Y;
                        particle.Velocity.Y = -particle.Velocity.Y * Damping;
                    }
                    break;
                case Edge.Wrap:
                    particle.Position.Y = Frac(particle.Position.Y);
                    break;
                default:
                    particle.Position.Y = Max(particle.Position.Y, 0f);
                    break;
            }
            particle.Life = particle.Life - Frame.Delta;
            particle.Seed = Next(particle.Seed);
            return particle;
        }

        [Compute(64, 1, 1)]
        public void Main([DispatchThreadId] UInt3 thread, [GroupThreadId] UInt3 inGroup, [GroupId] UInt3 group, [GroupIndex] uint index)
        {
            uint at = (group.X * 64u) + inGroup.X;
            if (thread.X >= Frame.Count)
            {
                return;
            }
            Particle particle = Move(Before[at]);
            After[thread.X] = particle;
            Alive[thread.X] = particle.Life > 0f ? index + 1u : 0u;
        }
    }

    /// <summary>
    /// Makes one texture of another: it samples and loads a texture, writes a texture of four
    /// numbers, and reads and writes textures of one number. A group is 8 by 8 threads.
    /// </summary>
    [ShaderEmit]
    public class Filter : Shader
    {
        public Float2 TexelSize;
        public Float4 Tint = new Float4(1f, 0.5f, 0.25f, 1f);

        public Texture2D Source;
        public SamplerState Linear;
        public RWTexture2D<Float4> Target;
        [Format(TextureFormat.Rgba8Unorm)] public RWTexture2D<Float4> Small;
        public RWTexture2D<float> Luma;
        public RWTexture2D<uint> Hits;

        private static readonly Float3 Weights = new Float3(0.299f, 0.587f, 0.114f);

        [Compute(8, 8, 1)]
        public void Main([DispatchThreadId] UInt3 thread)
        {
            UInt2 place = thread.XY;
            Float2 uv = ((Float2)place + new Float2(0.5f)) * TexelSize;
            Float4 smooth = Source.SampleLevel(Linear, uv, 0f);
            Float4 exact = Source.Load(new Int3((int)place.X, (int)place.Y, 0));
            Float4 color = Lerp(exact, smooth, 0.5f) * Tint;
            Target[place] = color;
            Small[place] = Saturate(color);
            Luma[place] = (Luma[place] * 0.5f) + Dot(color.XYZ, Weights);
            Hits[place] = Hits[place] + 1u;
        }
    }

    /// <summary>A compute function of a class others derive from: the class that is written has the override, and the base says the threads of a group.</summary>
    public class Volume : Shader
    {
        public float Scale = 2f;
        public RWTexture3D<float> Cells;

        protected static float Total;

        protected void Add(float value)
        {
            Total = Total + value;
        }

        [Compute(4, 4, 4)]
        public virtual void Fill([DispatchThreadId] UInt3 cell, [GroupIndex] uint index)
        {
            Cells[cell] = 0f;
        }
    }

    [ShaderEmit]
    public class Grow : Volume
    {
        public RWTexture2DArray<int> Slices;

        public override void Fill(UInt3 cell, uint index)
        {
            Total = 0f;
            for (int i = 0; i < 3; i++)
            {
                Add(Cells[cell] * Scale);
            }
            base.Fill(cell, index);
            Cells[cell] = Total + (float)index;
            Slices[cell] = Slices[cell] + (int)cell.Z;
        }
    }
}
