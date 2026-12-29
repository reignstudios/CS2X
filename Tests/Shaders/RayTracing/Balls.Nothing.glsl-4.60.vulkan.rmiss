#version 460 core
// Balls: the miss function 'Nothing' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Balls.
#extension GL_EXT_ray_tracing : require

struct Seen
{
    vec3 Color;
    uint Depth;
};

rayPayloadInEXT Seen cs2x_payload;

void Nothing(inout Seen seen)
{
    seen.Depth = uvec3(gl_LaunchSizeEXT).x;
}

void main()
{
    Nothing(cs2x_payload);
}
