using CS2X;

namespace Demo
{
    [VertexIn]
    public struct Vertex
    {
        [Position] public Float4 Position;
    }

    [VertexOutPixelIn]
    public struct Seen
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float3 World;
    }

    [PixelOut]
    public struct Shaded
    {
        [Target(0)] public Float4 Color;
    }

    /// <summary>
    /// A pixel function that asks whether anything lies between the place it shades and a
    /// light: one ray that ends at the first thing it meets. The ray is traced by a function
    /// the pixel function calls, so the scene is something a function of the shader reads.
    /// </summary>
    [ShaderEmit]
    public class Shadow : Shader
    {
        public Float4x4 Transform;
        public Float3 Light;
        public RaytracingAccelerationStructure Scene;

        [Vertex]
        public Seen Vs(Vertex input)
        {
            Seen output = new Seen();
            output.Position = Mul(input.Position, Transform);
            output.World = input.Position.XYZ;
            return output;
        }

        /// <summary>1 where nothing is between the two places, and a quarter where something is.</summary>
        private float Reaches(Float3 from, Float3 to)
        {
            RayDesc ray = new RayDesc();
            ray.Origin = from;
            ray.TMin = 0.001f;
            ray.Direction = to - from;
            ray.TMax = 1.0f;

            RayQuery query = new RayQuery();
            query.TraceRayInline(Scene, RayFlags.AcceptFirstHitAndEndSearch | RayFlags.ForceOpaque, 0xFFu, ray);
            query.Proceed();
            return query.CommittedStatus() == CommittedStatus.Nothing ? 1.0f : 0.25f;
        }

        [Pixel]
        public Shaded Ps(Seen input)
        {
            Shaded output = new Shaded();
            float light = Reaches(input.World, Light);
            output.Color = new Float4(light, light, light, 1.0f);
            return output;
        }
    }

    /// <summary>A ray a program asks about.</summary>
    public struct Asked
    {
        public Float3 Origin;
        public float Near;
        public Float3 Direction;
        public float Far;
    }

    /// <summary>What a ray hit.</summary>
    public struct Found
    {
        public float Distance;
        public uint Instance;
        public uint Id;
        public uint Primitive;
        public uint Geometry;
        public uint Kind;
        public Float2 Weights;
        public Float3 Origin;
        public Float3 Direction;
        public Float3 Moved;
        public Float3 Back;
    }

    /// <summary>
    /// A compute function that traces one ray for each thread and writes all a query says
    /// about what the ray hit. It decides itself on everything that is not opaque: a triangle
    /// is taken where the ray meets it near its first corner, and a primitive of the program
    /// is a ball of the radius the shader is given, around the middle of its instance.
    /// </summary>
    [ShaderEmit]
    public class Probe : Shader
    {
        public float Radius;
        public uint Mask;
        [Slot(3)] public RaytracingAccelerationStructure Scene;
        public StructuredBuffer<Asked> Rays;
        public RWStructuredBuffer<Found> Hits;

        /// <summary>Where the ray of a query meets a ball around the middle of the instance it is in, or a negative number.</summary>
        private float Ball(Float3 origin, Float3 direction)
        {
            float a = Dot(direction, direction);
            float b = Dot(origin, direction);
            float c = Dot(origin, origin) - (Radius * Radius);
            float inside = (b * b) - (a * c);
            if (inside < 0.0f)
            {
                return -1.0f;
            }
            return (-b - Sqrt(inside)) / a;
        }

        [Compute(8, 1, 1)]
        public void Cs([DispatchThreadId] UInt3 thread)
        {
            Asked asked = Rays[thread.X];
            RayDesc ray = new RayDesc();
            ray.Origin = asked.Origin;
            ray.TMin = asked.Near;
            ray.Direction = asked.Direction;
            ray.TMax = asked.Far;

            RayQuery query;
            query.TraceRayInline(Scene, RayFlags.CullBackFacingTriangles, Mask, ray);
            uint steps = 0u;
            while (query.Proceed())
            {
                steps++;
                if (steps > 64u)
                {
                    query.Abort();
                }
                else if (query.CandidateType() == CandidateType.NonOpaqueTriangle)
                {
                    Float2 weights = query.CandidateTriangleBarycentrics();
                    if (((weights.X + weights.Y) < 0.5f) && query.CandidateTriangleFrontFace() && (query.CandidateTriangleRayT() > query.RayTMin()))
                    {
                        query.CommitNonOpaqueTriangleHit();
                    }
                }
                else
                {
                    float at = Ball(query.CandidateObjectRayOrigin(), query.CandidateObjectRayDirection());
                    bool counts = query.CandidateProceduralPrimitiveNonOpaque() || (query.CandidateInstanceID() != 7u);
                    if ((at >= query.RayTMin()) && counts && ((query.CandidateInstanceIndex() + query.CandidateGeometryIndex() + query.CandidatePrimitiveIndex()) < 1000u))
                    {
                        query.CommitProceduralPrimitiveHit(at);
                    }
                }
            }

            Found found = new Found();
            found.Kind = (uint)query.CommittedStatus();
            found.Origin = query.WorldRayOrigin();
            found.Direction = query.WorldRayDirection();
            if (query.CommittedStatus() != CommittedStatus.Nothing)
            {
                found.Distance = query.CommittedRayT();
                found.Instance = query.CommittedInstanceIndex();
                found.Id = query.CommittedInstanceID();
                found.Primitive = query.CommittedPrimitiveIndex();
                found.Geometry = query.CommittedGeometryIndex();
                Float3 place = query.CommittedObjectRayOrigin() + (query.CommittedObjectRayDirection() * found.Distance);
                found.Moved = Mul(query.CommittedObjectToWorld3x4(), new Float4(place, 1.0f));
                found.Back = Mul(query.CommittedWorldToObject3x4(), new Float4(found.Moved, 1.0f));
                Float3x4 there = query.CandidateObjectToWorld3x4();
                Float3x4 back = query.CandidateWorldToObject3x4();
                found.Back = found.Back + ((there.M11 - there.M11) * back.M11);
            }
            if (query.CommittedStatus() == CommittedStatus.TriangleHit)
            {
                found.Weights = query.CommittedTriangleBarycentrics();
                if (!query.CommittedTriangleFrontFace())
                {
                    found.Kind = found.Kind + 16u;
                }
            }
            Hits[thread.X] = found;
        }
    }

    public struct Depths
    {
        public float Near;
        public float Far;
    }

    /// <summary>
    /// Two scenes and three queries: a compute function with two queries at once, each in a
    /// scene of its own, and a function it calls with a third. One scene names its slot.
    /// </summary>
    [ShaderEmit]
    public class Both : Shader
    {
        public RaytracingAccelerationStructure Walls;
        [Slot(5)] public RaytracingAccelerationStructure Glass;
        public RWStructuredBuffer<Depths> Hits;

        /// <summary>How far the glass is along a ray, or 100 where the ray meets none.</summary>
        private float Through(Float3 origin, Float3 direction)
        {
            RayDesc ray = new RayDesc();
            ray.Origin = origin;
            ray.TMin = 0.0f;
            ray.Direction = direction;
            ray.TMax = 100.0f;

            RayQuery glass;
            glass.TraceRayInline(Glass, RayFlags.ForceOpaque, 0xFFu, ray);
            glass.Proceed();
            return glass.CommittedStatus() == CommittedStatus.Nothing ? 100.0f : glass.CommittedRayT();
        }

        [Compute(4, 1, 1)]
        public void Cs([DispatchThreadId] UInt3 thread)
        {
            RayDesc ray = new RayDesc();
            ray.Origin = new Float3(thread.X, 0.0f, 0.0f);
            ray.TMin = 0.0f;
            ray.Direction = new Float3(0.0f, 0.0f, 1.0f);
            ray.TMax = 100.0f;

            RayQuery first = new RayQuery();
            RayQuery second = new RayQuery();
            first.TraceRayInline(Walls, RayFlags.ForceOpaque, 0xFFu, ray);
            second.TraceRayInline(Glass, RayFlags.ForceOpaque | RayFlags.CullBackFacingTriangles, 0x0Fu, ray);
            first.Proceed();
            second.Proceed();

            Depths depths = new Depths();
            depths.Near = first.CommittedStatus() == CommittedStatus.Nothing ? Through(ray.Origin, ray.Direction) : first.CommittedRayT();
            depths.Far = second.CommittedStatus() == CommittedStatus.TriangleHit ? second.CommittedRayT() : 0.0f;
            Hits[thread.X] = depths;
        }
    }
}
