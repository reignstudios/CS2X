using CS2X;

namespace Demo
{
    /// <summary>What a ray of the picture carries: the color it found, and how many rays were traced to get there.</summary>
    [RayPayload]
    public struct Seen
    {
        public Float3 Color;
        public uint Depth;
    }

    /// <summary>What a ray to the light carries: how much of the light arrives.</summary>
    [RayPayload]
    public struct Shadow
    {
        public float Lit;
    }

    /// <summary>What the callable functions of the materials are given and give back.</summary>
    public struct Material
    {
        public Float3 Place;
        public Float3 Color;
    }

    [ConstantBuffer]
    public struct Camera
    {
        public Float3 Eye;
        public float Near;
        public Float3 Right;
        public float Far;
        public Float3 Up;
        public Float3 Forward;
    }

    /// <summary>
    /// A picture that is traced: the ray generation function sends a ray for each pixel, the
    /// closest hit function of the hit group "Surface" asks a callable function for the color
    /// of the material and sends a second ray to the light, which carries another struct and
    /// so has a miss function of its own, and the any hit function of the hit group "Leaves"
    /// lets that ray through where a texture says a leaf has a hole.
    /// </summary>
    [ShaderEmit]
    public class Paint : Shader
    {
        public Camera View;
        public Float3 Light;
        public Float3 Sky = new Float3(0.25f, 0.5f, 1.0f);
        public RaytracingAccelerationStructure Scene;
        public RWTexture2D<Float4> Picture;
        [Slot(0)] public Texture2D Leaf;
        [Slot(0)] public SamplerState LeafSampler;

        /// <summary>The ray of a pixel: from the eye through the place of the pixel in the picture.</summary>
        private RayDesc Through(UInt3 pixel, UInt3 size)
        {
            Float2 place = ((new Float2((float)pixel.X, (float)pixel.Y) + 0.5f) / new Float2((float)size.X, (float)size.Y) * 2.0f) - 1.0f;
            RayDesc ray = new RayDesc();
            ray.Origin = View.Eye;
            ray.TMin = View.Near;
            ray.Direction = Normalize(View.Forward + (View.Right * place.X) - (View.Up * place.Y));
            ray.TMax = View.Far;
            return ray;
        }

        [RayGeneration]
        public void Render()
        {
            UInt3 pixel = DispatchRaysIndex();
            Seen seen = new Seen();
            TraceRay(Scene, RayFlags.None, 255u, 0u, 1u, 0u, Through(pixel, DispatchRaysDimensions()), ref seen);
            Picture[new UInt2(pixel.X, pixel.Y)] = new Float4(seen.Color, 1.0f);
        }

        [Miss]
        public virtual void Beyond(ref Seen seen)
        {
            seen.Color = Sky * (0.5f + (0.5f * WorldRayDirection().Y));
        }

        [Miss]
        public void Unshadowed(ref Shadow shadow)
        {
            shadow.Lit = 1.0f;
        }

        [ClosestHit("Surface")]
        public void Shade(ref Seen seen, in BuiltInTriangleIntersectionAttributes attributes)
        {
            Float3 place = WorldRayOrigin() + (WorldRayDirection() * RayTCurrent());

            // The callable function of the material of the instance.
            Material material = new Material();
            material.Place = place;
            CallShader(InstanceID() & 1u, ref material);

            // A ray to the light: it only asks whether anything is in the way, so no closest hit function runs for it.
            RayDesc toLight = new RayDesc();
            toLight.Origin = place;
            toLight.TMin = 0.001f;
            toLight.Direction = Normalize(Light - place);
            toLight.TMax = Length(Light - place);
            Shadow shadow = new Shadow();
            TraceRay(Scene, RayFlags.AcceptFirstHitAndEndSearch | RayFlags.SkipClosestHitShader, 255u, 1u, 1u, 1u, toLight, ref shadow);

            float front = HitKind() == HitKindTriangleFrontFace ? 1.0f : 0.5f;
            seen.Color = material.Color * shadow.Lit * front * (1.0f - attributes.Barycentrics.X);
            seen.Depth = seen.Depth + 1u;
        }

        [AnyHit("Leaves")]
        public void Through(ref Shadow shadow, in BuiltInTriangleIntersectionAttributes attributes)
        {
            if (Leaf.SampleLevel(LeafSampler, attributes.Barycentrics, 0.0f).W < 0.5f)
            {
                // A hole in the leaf: the ray goes on.
                IgnoreHit();
            }
            shadow.Lit = 0.0f;
            AcceptHitAndEndSearch();
        }

        [Callable]
        public void Plain(ref Material material)
        {
            material.Color = new Float3(0.75f, 0.75f, 0.75f);
        }

        [Callable]
        public void Checked(ref Material material)
        {
            Float3 cell = Floor(material.Place);
            float odd = Frac((cell.X + cell.Y + cell.Z) * 0.5f) * 2.0f;
            material.Color = Lerp(new Float3(0.125f, 0.125f, 0.125f), new Float3(1.0f, 1.0f, 1.0f), odd);
        }
    }

    /// <summary>The picture at dusk: the shader above with another miss function, which is the one that is written.</summary>
    [ShaderEmit]
    public class Dusk : Paint
    {
        public float Glow;

        public override void Beyond(ref Seen seen)
        {
            seen.Color = new Float3(1.0f, 0.5f, 0.25f) * Glow;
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

    /// <summary>What is known of a hit of a ball: the direction from its middle to the hit.</summary>
    public struct OnBall
    {
        public Float3 Normal;
    }

    /// <summary>
    /// Balls in boxes: the intersection function of the hit group "Balls" says where a ray
    /// meets the ball of its box, and the closest hit function of the group is given what the
    /// intersection function reported. The shader has no scene of triangles and no any hit
    /// function.
    /// </summary>
    [ShaderEmit]
    public class Balls : Shader
    {
        public float Radius;
        public RaytracingAccelerationStructure Scene;
        public StructuredBuffer<Asked> Rays;
        public RWStructuredBuffer<Seen> Found;

        [RayGeneration]
        public void Start()
        {
            uint number = DispatchRaysIndex().X;
            Asked asked = Rays[number];
            RayDesc ray = new RayDesc();
            ray.Origin = asked.Origin;
            ray.TMin = asked.Near;
            ray.Direction = asked.Direction;
            ray.TMax = asked.Far;
            Seen seen = new Seen();
            TraceRay(Scene, RayFlags.CullBackFacingTriangles, 255u, 0u, 0u, 0u, ray, ref seen);
            Found[number] = seen;
        }

        [Miss]
        public void Nothing(ref Seen seen)
        {
            seen.Depth = DispatchRaysDimensions().X;
        }

        [Intersection("Balls")]
        public void Around()
        {
            Float3 origin = ObjectRayOrigin();
            Float3 direction = ObjectRayDirection();
            float a = Dot(direction, direction);
            float b = Dot(origin, direction);
            float inside = (b * b) - (a * (Dot(origin, origin) - (Radius * Radius)));
            if (inside >= 0.0f)
            {
                float at = (-b - Sqrt(inside)) / a;
                OnBall ball = new OnBall();
                ball.Normal = Normalize(origin + (direction * at));
                if (ReportHit(at, PrimitiveIndex(), ball))
                {
                    return;
                }
            }
        }

        [ClosestHit("Balls")]
        public void Nearest(ref Seen seen, in OnBall ball)
        {
            seen.Color = (Mul(ObjectToWorld3x4(), new Float4(ball.Normal, 0.0f)) * 0.5f) + 0.5f;
            seen.Depth = InstanceIndex() + HitKind();
        }
    }
}
