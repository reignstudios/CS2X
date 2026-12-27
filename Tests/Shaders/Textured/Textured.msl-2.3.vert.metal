#include <metal_stdlib>

using namespace metal;

struct VertexInput
{
    float3 Position;
    float3 Normal;
    float2 UV;
    float4 Color;
};

struct PixelInput
{
    float4 Position;
    float2 UV;
    float3 Normal;
    float4 Color;
};

struct PerFrame
{
    float4x4 ViewProjection;
    float3 LightDirection;
    float Ambient;
};

struct Globals
{
    float4x4 World;
    float4 Tint;
    int FogMode;
    float FogDensity;
};

static float3x3 cs2x_op_Explicit(float4x4 x1)
{
    return float3x3(x1[0].xyz, x1[1].xyz, x1[2].xyz);
}

static PixelInput Vertex(constant Globals& globals, constant PerFrame& Frame, VertexInput input)
{
    PixelInput output;
    float4 world = float4(input.Position, 1.0f) * globals.World;
    output.Position = world * Frame.ViewProjection;
    output.UV = input.UV;
    output.Normal = input.Normal * cs2x_op_Explicit(globals.World);
    output.Color = input.Color * globals.Tint;
    return output;
}

struct vertex_in
{
    float3 Position [[attribute(0)]];
    float3 Normal [[attribute(1)]];
    float2 UV [[attribute(2)]];
    float4 Color [[attribute(3)]];
};

struct vertex_out
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
    float3 Normal [[user(TEXCOORD1)]];
    float4 Color [[user(COLOR0)]];
};

vertex vertex_out vertex_main(vertex_in input [[stage_in]], constant Globals& globals [[buffer(0)]], constant PerFrame& Frame [[buffer(1)]])
{
    VertexInput stage_input;
    stage_input.Position = input.Position;
    stage_input.Normal = input.Normal;
    stage_input.UV = input.UV;
    stage_input.Color = input.Color;
    PixelInput stage_output = Vertex(globals, Frame, stage_input);
    vertex_out output;
    output.Position = stage_output.Position;
    output.UV = stage_output.UV;
    output.Normal = stage_output.Normal;
    output.Color = stage_output.Color;
    return output;
}
