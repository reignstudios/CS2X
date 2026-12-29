#version 460 core
// Paint: the miss function 'Unshadowed' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Paint.
#extension GL_EXT_ray_tracing : require

struct Shadow
{
    float Lit;
};

rayPayloadInEXT Shadow cs2x_payload;

void Unshadowed(inout Shadow shadow)
{
    shadow.Lit = 1.0;
}

void main()
{
    Unshadowed(cs2x_payload);
}
