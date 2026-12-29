// arch: hlsl-6.5
using CS2X;

namespace Refused
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
    }

    [PixelOut]
    public struct Out
    {
        [Target(0)] public Float4 Color;
    }

    /// <summary>A ray query is a local of a function, and no value of a struct.</summary>
    public struct Kept
    {
        public RayQuery Query; // expect: CS2X1058
        public RaytracingAccelerationStructure Scene; // expect: CS2X1058
    }

    public static class Tools
    {
        /// <summary>A ray query is not handed to a function and not returned by one.</summary>
        public static bool Goes(RayQuery query) // expect: CS2X1058
        {
            return query.Proceed();
        }

        public static RayQuery Made() // expect: CS2X1058
        {
            RayQuery query = new RayQuery();
            return query;
        }

        /// <summary>Not by reference either.</summary>
        public static bool Starts(ref RayQuery query) // expect: CS2X1058
        {
            return query.Proceed();
        }

        /// <summary>The scene is a field of a shader, and nothing a function is handed.</summary>
        public static void Reads(RaytracingAccelerationStructure scene) // expect: CS2X1058
        {
        }
    }

    /// <summary>A ray query is no field of a shader, and a scene has a slot and no other place.</summary>
    [ShaderEmit]
    public class Fields : Shader
    {
        public RayQuery Query; // expect: CS2X1058
        [Slot(1)] public RaytracingAccelerationStructure Scene;
        [Slot(2)] public float Level; // expect: CS2X1058
        public static RaytracingAccelerationStructure Shared; // expect: CS2X1058
        [ArrayLength(2)] public RaytracingAccelerationStructure[] Several; // expect: CS2X1055

        [Pixel]
        public Out Ps(Mid input)
        {
            Out output = new Out();
            output.Color = new Float4(Level, 0f, 0f, 1f);
            return output;
        }
    }

    /// <summary>A ray query is started by TraceRayInline, and is no value that is copied.</summary>
    [ShaderEmit]
    public class Values : Shader
    {
        public RaytracingAccelerationStructure Scene;

        [Pixel]
        public Out Ps(Mid input)
        {
            RayDesc ray = new RayDesc();
            ray.Direction = new Float3(0f, 0f, 1f);
            ray.TMax = 1f;

            RayQuery plain;
            RayQuery made = new RayQuery();
            RayQuery zero = default;
            plain.TraceRayInline(Scene, RayFlags.None, 0xFFu, ray);
            made.TraceRayInline(Scene, RayFlags.None, 0xFFu, ray);
            zero.TraceRayInline(Scene, RayFlags.None, 0xFFu, ray);
            RayQuery copy = plain; // expect: CS2X1052
            made = plain; // expect: CS2X1052
            RaytracingAccelerationStructure scene = Scene; // expect: CS2X1058
            RayQuery[] many = new RayQuery[2]; // expect: CS2X1055

            Out output = new Out();
            output.Color = new Float4(copy.Proceed() ? 1f : 0f, made.Proceed() ? 1f : 0f, zero.Proceed() ? 1f : 0f, 1f);
            return output;
        }
    }
}
