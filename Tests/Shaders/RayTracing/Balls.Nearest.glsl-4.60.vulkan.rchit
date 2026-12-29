#version 460 core
// Balls: the closest hit function 'Nearest' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Balls.
#extension GL_EXT_ray_tracing : require

struct Seen
{
    vec3 Color;
    uint Depth;
};

struct OnBall
{
    vec3 Normal;
};

rayPayloadInEXT Seen cs2x_payload;
hitAttributeEXT OnBall cs2x_attributes;

void Nearest(inout Seen seen, OnBall ball)
{
    seen.Color = ((vec4(ball.Normal, 0.0) * transpose(gl_ObjectToWorldEXT)) * 0.5) + 0.5;
    seen.Depth = uint(gl_InstanceID) + uint(gl_HitKindEXT);
}

void main()
{
    Nearest(cs2x_payload, cs2x_attributes);
}
