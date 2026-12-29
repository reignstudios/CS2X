#version 460 core
// Paint: the miss function 'Beyond' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Paint.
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
};

rayPayloadInEXT Seen cs2x_payload;

void Beyond(inout Seen seen)
{
    seen.Color = Sky * (0.5 + (0.5 * vec3(gl_WorldRayDirectionEXT).y));
}

void main()
{
    Beyond(cs2x_payload);
}
