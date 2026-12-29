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

    /// <summary>All the stages say about one ray.</summary>
    public struct Found
    {
        /// <summary>What the ray hit in the end: 0 nothing, 1 a triangle, 2 a ball.</summary>
        public uint Status;

        /// <summary>Which miss function ran: 1 or 2, and 0 where none did.</summary>
        public uint Missed;

        public float Distance;
        public uint Instance;
        public uint Id;
        public uint Geometry;
        public uint Primitive;

        /// <summary>What the hit is: the front or the back of a triangle, or the number the intersection function reported.</summary>
        public uint Kind;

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
        public uint Flags;

        /// <summary>The grid the ray generation function is told, and its place in it.</summary>
        public UInt3 Grid;

        public UInt3 Run;

        /// <summary>What the callable function made of the distance.</summary>
        public float Scaled;
    }

    /// <summary>What a ray carries.</summary>
    [RayPayload]
    public struct Carried
    {
        public uint Status;
        public uint Missed;
        public float Distance;
        public uint Instance;
        public uint Id;
        public uint Geometry;
        public uint Primitive;
        public uint Kind;
        public Float2 Weights;
        public Float3 ObjectOrigin;
        public Float3 ObjectDirection;
        public Float3 Place;
        public Float3 Back;
        public Float3 WorldOrigin;
        public Float3 WorldDirection;
        public float Near;
        public uint Flags;
    }

    /// <summary>What is known of a hit of a ball: where on it, as the place in the instance.</summary>
    public struct OnBall
    {
        public Float3 Place;
    }

    /// <summary>What the callable function is given and gives back.</summary>
    public struct Scaling
    {
        public float Value;
        public float Result;
    }

    /// <summary>
    /// The shader the tests run on a device. Each run of the ray generation function traces
    /// the ray of its number through the scene, and the functions that run for the ray write
    /// what they are told into what the ray carries. A triangle that is not opaque is taken
    /// where the weight of its second corner is no more than a constant, and a box holds a
    /// ball around the middle of its instance, of the radius another constant says.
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

        /// <summary>What every function that runs for a hit knows of it.</summary>
        private void Describe(ref Carried carried)
        {
            carried.Distance = RayTCurrent();
            carried.Instance = InstanceIndex();
            carried.Id = InstanceID();
#if CS2X_GLSL || CS2X_HLSL_6_5_OR_GREATER
            // The number of the geometry in its structure, which HLSL has from 6.5 on.
            carried.Geometry = GeometryIndex();
#endif
            carried.Primitive = PrimitiveIndex();
            carried.Kind = HitKind();
            carried.ObjectOrigin = ObjectRayOrigin();
            carried.ObjectDirection = ObjectRayDirection();
            Float3 hit = carried.ObjectOrigin + (carried.ObjectDirection * carried.Distance);
            carried.Place = Mul(ObjectToWorld3x4(), new Float4(hit, 1.0f));
            carried.Back = Mul(WorldToObject3x4(), new Float4(carried.Place, 1.0f));
            carried.WorldOrigin = WorldRayOrigin();
            carried.WorldDirection = WorldRayDirection();
            carried.Near = RayTMin();
            carried.Flags = IncomingRayFlags();
        }

        [RayGeneration]
        public void Start()
        {
            UInt3 run = DispatchRaysIndex();
            UInt3 grid = DispatchRaysDimensions();
            uint number = run.X + (run.Y * grid.X);
            Asked asked = Rays[number];
            RayDesc ray = new RayDesc();
            ray.Origin = asked.Origin;
            ray.TMin = asked.Near;
            ray.Direction = asked.Direction;
            ray.TMax = asked.Far;

            // A ray of an odd number has the second miss function.
            Carried carried = new Carried();
            TraceRay(Scene, (RayFlags)asked.Flags, asked.Mask, 0u, 1u, number & 1u, ray, ref carried);

            Scaling scaling = new Scaling();
            scaling.Value = carried.Distance;
            CallShader(0u, ref scaling);

            Found found = new Found();
            found.Status = carried.Status;
            found.Missed = carried.Missed;
            found.Distance = carried.Distance;
            found.Instance = carried.Instance;
            found.Id = carried.Id;
            found.Geometry = carried.Geometry;
            found.Primitive = carried.Primitive;
            found.Kind = carried.Kind;
            found.Weights = carried.Weights;
            found.ObjectOrigin = carried.ObjectOrigin;
            found.ObjectDirection = carried.ObjectDirection;
            found.Place = carried.Place;
            found.Back = carried.Back;
            found.WorldOrigin = carried.WorldOrigin;
            found.WorldDirection = carried.WorldDirection;
            found.Near = carried.Near;
            found.Flags = carried.Flags;
            found.Grid = grid;
            found.Run = run;
            found.Scaled = scaling.Result;
            Hits[number] = found;
        }

        [Miss]
        public void Nothing(ref Carried carried)
        {
            carried.Missed = 1u;
            carried.WorldOrigin = WorldRayOrigin();
            carried.WorldDirection = WorldRayDirection();
            carried.Near = RayTMin();
            carried.Distance = RayTCurrent();
            carried.Flags = IncomingRayFlags();
        }

        [Miss]
        public void NothingEither(ref Carried carried)
        {
            Nothing(ref carried);
            carried.Missed = 2u;
        }

        [ClosestHit("Triangles")]
        public void Nearest(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
            carried.Status = 1u;
            carried.Weights = attributes.Barycentrics;
            Describe(ref carried);
        }

        [AnyHit("Triangles")]
        public void Maybe(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
            if (attributes.Barycentrics.X > Limit)
            {
                IgnoreHit();
            }
        }

        [Intersection("Balls")]
        public void Around()
        {
            float at = Ball(ObjectRayOrigin(), ObjectRayDirection());
            if (at >= RayTMin())
            {
                OnBall ball = new OnBall();
                ball.Place = ObjectRayOrigin() + (ObjectRayDirection() * at);
                ReportHit(at, 7u, ball);
            }
        }

        [ClosestHit("Balls")]
        public void NearestBall(ref Carried carried, in OnBall ball)
        {
            carried.Status = 2u;
            carried.Weights = new Float2(ball.Place.X, ball.Place.Y);
            Describe(ref carried);
        }

        [Callable]
        public void Twice(ref Scaling scaling)
        {
            scaling.Result = (scaling.Value * 2.0f) + Limit;
        }
    }
}
