// arch: hlsl-6.3
using CS2X;

namespace Refused
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
    }

    /// <summary>What a ray carries is a struct marked [RayPayload].</summary>
    [RayPayload]
    public struct Carried
    {
        public Float3 Color;
    }

    /// <summary>A struct that is not marked: what a callable function is given, and what an intersection function reports.</summary>
    public struct Plain
    {
        public float Value;
    }

    public static class Tools
    {
        /// <summary>A function of a stage is a method of a shader.</summary>
        [Miss]
        public static void Outside(ref Carried carried) // expect: CS2X1056
        {
        }
    }

    /// <summary>What the functions of the stages take and return.</summary>
    [ShaderEmit]
    public class Signatures : Shader
    {
        public RaytracingAccelerationStructure Scene;

        [RayGeneration]
        public void Start()
        {
        }

        [RayGeneration]
        public void Numbered(uint run) // expect: CS2X1056
        {
        }

        [RayGeneration]
        public float Returns() // expect: CS2X1056
        {
            return 1f;
        }

        [RayGeneration]
        public void Any<T>() // expect: CS2X1056
        {
        }

        [RayGeneration]
        public static void Shared() // expect: CS2X1056
        {
        }

        [Intersection("Balls")]
        public void Around(ref Carried carried) // expect: CS2X1056
        {
        }

        [Miss]
        public void Nothing(ref Carried carried)
        {
        }

        [Miss]
        public void NoPayload() // expect: CS2X1056
        {
        }

        [Miss]
        public void ByValue(Carried carried) // expect: CS2X1056
        {
        }

        [Miss]
        public void Unmarked(ref Plain plain) // expect: CS2X1056
        {
        }

        [Miss]
        public void Two(ref Carried carried, ref Carried other) // expect: CS2X1056
        {
        }

        [ClosestHit("Surface")]
        public void Nearest(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
        }

        [ClosestHit("Other")]
        public void Alone(ref Carried carried) // expect: CS2X1056
        {
        }

        [ClosestHit("Third")]
        public void Copied(ref Carried carried, BuiltInTriangleIntersectionAttributes attributes) // expect: CS2X1056
        {
        }

        [ClosestHit("Fourth")]
        public void Number(ref Carried carried, in float distance) // expect: CS2X1056
        {
        }

        [AnyHit("Surface")]
        public void Maybe(ref Plain plain, in BuiltInTriangleIntersectionAttributes attributes) // expect: CS2X1056
        {
        }

        [AnyHit("")]
        public void Unnamed(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes) // expect: CS2X1056
        {
        }

        [Callable]
        public void Called(ref Plain plain)
        {
        }

        [Callable]
        public void CalledWithNothing() // expect: CS2X1056
        {
        }

        [Callable]
        public void CalledWithANumber(ref float value) // expect: CS2X1056
        {
        }

        [Callable]
        public void CalledByValue(Plain plain) // expect: CS2X1056
        {
        }

        /// <summary>A method is the function of one stage.</summary>
        [Miss, Callable]
        public void Twice(ref Carried carried) // expect: CS2X1056
        {
        }
    }

    /// <summary>What a ray carries, what a callable function is given, and where an any hit function ends.</summary>
    [ShaderEmit]
    public class Calls : Shader
    {
        public RaytracingAccelerationStructure Scene;

        private void Leaves()
        {
            IgnoreHit(); // expect: CS2X1056
            AcceptHitAndEndSearch(); // expect: CS2X1056
        }

        [RayGeneration]
        public void Start()
        {
            RayDesc ray = new RayDesc();
            ray.Direction = new Float3(0f, 0f, 1f);
            ray.TMax = 1f;
            Carried carried = new Carried();
            TraceRay(Scene, RayFlags.None, 0xFFu, 0u, 1u, 0u, ray, ref carried);
            Plain plain = new Plain();
            TraceRay(Scene, RayFlags.None, 0xFFu, 0u, 1u, 0u, ray, ref plain); // expect: CS2X1056
            CallShader(0u, ref plain);
            float number = 1f;
            CallShader(0u, ref number); // expect: CS2X1056
            Float3 vector = new Float3(0f, 0f, 0f);
            CallShader(0u, ref vector); // expect: CS2X1056
        }

        [Intersection("Balls")]
        public void Around()
        {
            Plain plain = new Plain();
            ReportHit(1f, 0u, plain);
            ReportHit(1f, 0u, 2f); // expect: CS2X1056
        }

        [AnyHit("Surface")]
        public void Maybe(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
            if (attributes.Barycentrics.X > 0.5f) IgnoreHit();
            if (attributes.Barycentrics.Y > 0.5f) AcceptHitAndEndSearch();
            Leaves();
        }

        [ClosestHit("Surface")]
        public void Nearest(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
            IgnoreHit(); // expect: CS2X1056
        }
    }

    /// <summary>The stages of ray tracing are a pipeline by themselves.</summary>
    [ShaderEmit]
    public class Mixed : Shader // expect: CS2X1056
    {
        [RayGeneration]
        public void Start()
        {
        }

        [Compute(1, 1, 1)]
        public void Cs()
        {
        }
    }

    /// <summary>A method is the function of one stage, of ray tracing or another.</summary>
    [ShaderEmit]
    public class Both : Shader // expect: CS2X1056
    {
        [RayGeneration, Compute(1, 1, 1)]
        public void Start() // expect: CS2X1056
        {
        }
    }

    /// <summary>Rays start in a ray generation function.</summary>
    [ShaderEmit]
    public class Headless : Shader // expect: CS2X1056
    {
        [Miss]
        public void Nothing(ref Carried carried)
        {
        }
    }

    /// <summary>A hit group has one function of a kind.</summary>
    [ShaderEmit]
    public class Groups : Shader // expect: CS2X1056 CS2X1056
    {
        [RayGeneration]
        public void Start()
        {
        }

        [ClosestHit("Surface")]
        public void Nearest(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
        }

        [ClosestHit("Surface")]
        public void NearestToo(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
        }

        [AnyHit("Leaves")]
        public void Maybe(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
        }

        [AnyHit("Leaves")]
        public void MaybeToo(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
        }

        /// <summary>One of each kind in a group of its own, and the same kind in another group.</summary>
        [AnyHit("Surface")]
        public void Through(ref Carried carried, in BuiltInTriangleIntersectionAttributes attributes)
        {
        }

        [Intersection("Balls")]
        public void Around()
        {
        }
    }

    /// <summary>A shader that is written has a function of a stage.</summary>
    [ShaderEmit]
    public class Empty : Shader // expect: CS2X1056
    {
        public float Level;
    }
}
