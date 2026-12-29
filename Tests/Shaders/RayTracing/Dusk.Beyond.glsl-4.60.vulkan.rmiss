#version 460 core
// Dusk: the miss function 'Beyond' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Dusk.
#extension GL_EXT_ray_tracing : require

struct Seen
{
    vec3 Color;
    uint Depth;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    vec3 Light;
    vec3 Sky;
    float Glow;
};

rayPayloadInEXT Seen cs2x_payload;

void Beyond(inout Seen seen)
{
    seen.Color = vec3(1.0, 0.5, 0.25) * Glow;
}

void main()
{
    Beyond(cs2x_payload);
}
