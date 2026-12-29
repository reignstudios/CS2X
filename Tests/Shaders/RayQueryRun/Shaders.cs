using CS2X;

namespace Demo
{
    /// <summary>A ray the test asks about.</summary>
    public struct Asked
    {
        public Float3 Origin;
        public float Near;
        public Float3 Direction;
        public float Far;
        public uint Flags;
        public uint Mask;
    }

    /// <summary>All a query says about one ray.</summary>
    public struct Found
    {
        /// <summary>What the ray hit in the end: a CommittedStatus.</summary>
        public uint Status;

        /// <summary>1 where the query stopped at a triangle, 2 where it stopped at a primitive of the program, 3 for both.</summary>
        public uint Stopped;

        public float Distance;
        public uint Instance;
        public uint Id;
        public uint Geometry;
        public uint Primitive;

        /// <summary>1 where the triangle that was hit faces the ray.</summary>
        public uint Front;

        public Float2 Weights;
        public Float3 ObjectOrigin;
        public Float3 ObjectDirection;

        /// <summary>Where the ray hit, in the scene: the place in the instance, moved by the matrix of the instance.</summary>
        public Float3 Place;

        /// <summary>That place taken back to the instance by the other matrix.</summary>
        public Float3 Back;

        public Float3 WorldOrigin;
        public Float3 WorldDirection;
        public float Near;

        // What the query said of the last thing it stopped at.
        public float StoppedDistance;
        public uint StoppedInstance;
        public uint StoppedId;
        public uint StoppedGeometry;
        public uint StoppedPrimitive;
        public uint StoppedFront;
        public uint StoppedOpen;
        public Float2 StoppedWeights;
        public Float3 StoppedOrigin;
        public Float3 StoppedDirection;
        public Float3 StoppedPlace;
        public Float3 StoppedBack;
    }

    /// <summary>
    /// The shader the tests run on a device. Each thread traces the ray of its number through
    /// the scene and writes everything the query says. Where the query stops, the function
    /// decides: a triangle is taken where the weight of its second corner is no more than a
    /// constant, and a primitive of the program is a ball around the middle of its instance,
    /// of the radius another constant says.
    /// </summary>
    [ShaderEmit]
    public class Trace : Shader
    {
        public float Limit;
        public float Radius;
        public RaytracingAccelerationStructure Scene;
        public StructuredBuffer<Asked> Rays;
        public RWStructuredBuffer<Found> Hits;

        /// <summary>Where a ray meets the ball around the middle of its instance, in lengths of its direction, or -1.</summary>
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

        [Compute(4, 1, 1)]
        public void Cs([DispatchThreadId] UInt3 thread)
        {
            Asked asked = Rays[thread.X];
            RayDesc ray = new RayDesc();
            ray.Origin = asked.Origin;
            ray.TMin = asked.Near;
            ray.Direction = asked.Direction;
            ray.TMax = asked.Far;

            Found found = new Found();
            RayQuery query = new RayQuery();
            query.TraceRayInline(Scene, (RayFlags)asked.Flags, asked.Mask, ray);
            uint rounds = 0u;
            while (query.Proceed())
            {
                rounds++;
                if (rounds > 32u)
                {
                    query.Abort();
                }
                else if (query.CandidateType() == CandidateType.NonOpaqueTriangle)
                {
                    found.Stopped = found.Stopped | 1u;
                    found.StoppedDistance = query.CandidateTriangleRayT();
                    found.StoppedWeights = query.CandidateTriangleBarycentrics();
                    found.StoppedFront = query.CandidateTriangleFrontFace() ? 1u : 0u;
                    if (found.StoppedWeights.X <= Limit)
                    {
                        query.CommitNonOpaqueTriangleHit();
                    }
                }
                else
                {
                    found.Stopped = found.Stopped | 2u;
                    found.StoppedOpen = query.CandidateProceduralPrimitiveNonOpaque() ? 1u : 0u;
                    float at = Ball(query.CandidateObjectRayOrigin(), query.CandidateObjectRayDirection());
                    found.StoppedDistance = at;
                    if (at >= query.RayTMin())
                    {
                        query.CommitProceduralPrimitiveHit(at);
                    }
                }
                found.StoppedInstance = query.CandidateInstanceIndex();
                found.StoppedId = query.CandidateInstanceID();
                found.StoppedGeometry = query.CandidateGeometryIndex();
                found.StoppedPrimitive = query.CandidatePrimitiveIndex();
                found.StoppedOrigin = query.CandidateObjectRayOrigin();
                found.StoppedDirection = query.CandidateObjectRayDirection();
                Float3 stopped = found.StoppedOrigin + (found.StoppedDirection * found.StoppedDistance);
                found.StoppedPlace = Mul(query.CandidateObjectToWorld3x4(), new Float4(stopped, 1.0f));
                found.StoppedBack = Mul(query.CandidateWorldToObject3x4(), new Float4(found.StoppedPlace, 1.0f));
            }

            found.Status = (uint)query.CommittedStatus();
            found.WorldOrigin = query.WorldRayOrigin();
            found.WorldDirection = query.WorldRayDirection();
            found.Near = query.RayTMin();
            if (query.CommittedStatus() != CommittedStatus.Nothing)
            {
                found.Distance = query.CommittedRayT();
                found.Instance = query.CommittedInstanceIndex();
                found.Id = query.CommittedInstanceID();
                found.Geometry = query.CommittedGeometryIndex();
                found.Primitive = query.CommittedPrimitiveIndex();
                found.ObjectOrigin = query.CommittedObjectRayOrigin();
                found.ObjectDirection = query.CommittedObjectRayDirection();
                Float3 hit = found.ObjectOrigin + (found.ObjectDirection * found.Distance);
                found.Place = Mul(query.CommittedObjectToWorld3x4(), new Float4(hit, 1.0f));
                found.Back = Mul(query.CommittedWorldToObject3x4(), new Float4(found.Place, 1.0f));
            }
            if (query.CommittedStatus() == CommittedStatus.TriangleHit)
            {
                found.Weights = query.CommittedTriangleBarycentrics();
                found.Front = query.CommittedTriangleFrontFace() ? 1u : 0u;
            }
            Hits[thread.X] = found;
        }
    }
}
