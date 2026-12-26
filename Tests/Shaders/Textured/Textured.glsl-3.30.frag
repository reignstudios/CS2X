#version 330 core
// Textured: the pixel function 'Pixel' as GLSL 3.30 for OpenGL, written by CS2X from the class Demo.Textured.

const int Fog_None = 0;
const int Fog_Linear = 1;
const int Fog_Squared = 2;

struct PixelOutput
{
    vec4 Color;
};

struct PixelInput
{
    vec4 Position;
    vec2 UV;
    vec3 Normal;
    vec4 Color;
};

struct PerFrame
{
    mat4 ViewProjection;
    vec3 LightDirection;
    float Ambient;
};

layout(std140, row_major) uniform Globals
{
    mat4 World;
    vec4 Tint;
    int FogMode;
    float FogDensity;
};

layout(std140, row_major) uniform Frame
{
    PerFrame Frame_;
};

uniform sampler2D Diffuse;

in vec2 io_TEXCOORD0;
in vec3 io_TEXCOORD1;
in vec4 io_COLOR0;
layout(location = 0) out vec4 out_Color;

vec4 Unlit_Shade(PixelInput input_)
{
    return input_.Color;
}

const vec3 Colors_Luma = vec3(0.299, 0.587, 0.114);

float Colors_Brightness(vec3 color)
{
    return dot(color, Colors_Luma);
}

vec4 Shade(PixelInput input_)
{
    vec4 color = Unlit_Shade(input_) * texture(Diffuse, input_.UV);
    float light = clamp(dot(normalize(input_.Normal), -Frame_.LightDirection), 0.0, 1.0) + Frame_.Ambient;
    color.xyz = color.xyz * light;
    switch (FogMode)
    {
        case Fog_Linear:
        {
            color.xyz = mix(color.xyz, vec3(Colors_Brightness(color.xyz)), FogDensity);
            break;
        }
        case Fog_Squared:
        {
            color.xyz = mix(color.xyz, vec3(Colors_Brightness(color.xyz)), FogDensity * FogDensity);
            break;
        }
    }
    return color;
}

PixelOutput Pixel(PixelInput input_)
{
    PixelOutput output_;
    output_.Color = Shade(input_);
    return output_;
}

void main()
{
    PixelInput stage_input = PixelInput(gl_FragCoord, io_TEXCOORD0, io_TEXCOORD1, io_COLOR0);
    PixelOutput stage_output = Pixel(stage_input);
    out_Color = stage_output.Color;
}
