using CS2X;

namespace Refused
{
    // What a member is in the other shader languages says nothing of the Metal Shading Language: a build for the Metal Shading Language reads
    // [Msl], and [Native] where a member has none. A member that has neither is refused as one without
    // any attribute is.
    public static class Names
    {
        [Msl("fract")] public static extern float Fraction(float x);
        [Native("floor")] public static extern float Whole(float x);
        [Hlsl("frac"), Glsl("fract")] public static extern float Other(float x); // expect: CS2X1040
        [Hlsl("frac")] public static extern float One(float x); // expect: CS2X1040
    }

    // The type is one of the other languages alone, so in the Metal Shading Language it is a struct CS2X writes, and its
    // extern constructor has nothing to make.
    [Hlsl("float2"), Glsl("vec2")]
    public struct Pair
    {
        [Msl("float2")] public extern Pair(float x, float y); // expect: CS2X1041
    }

    // The type is named for every language, the constructor for the others alone.
    [Native("float2")]
    public struct Couple
    {
        [Hlsl("float2"), Glsl("vec2")] public extern Couple(float x, float y); // expect: CS2X1040
    }

    [VertexIn]
    public struct Vertex
    {
        [Position] public Float3 Position;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
    }

    [ShaderEmit]
    public class Named : Shader
    {
        [Vertex]
        public Mid Vertex(Vertex input)
        {
            Mid output;
            output.Position = new Float4(input.Position, Names.Fraction(1f) + Names.Whole(1f));
            return output;
        }
    }
}
