#version 100
// Textured: the pixel function 'Pixel' as GLSL ES 1.00 for OpenGL, written by CS2X from the class Demo.Textured.

#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
precision highp int;
precision highp sampler2D;
#else
precision mediump float;
precision mediump int;
precision mediump sampler2D;
#endif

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

uniform PerFrame Frame;
uniform int FogMode;
uniform float FogDensity;

uniform sampler2D Diffuse;

varying vec2 io_TEXCOORD0;
varying vec3 io_TEXCOORD1;
varying vec4 io_COLOR0;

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
    int selector0 = 0;
    vec4 color = Unlit_Shade(input_) * texture2D(Diffuse, input_.UV);
    float light = clamp(dot(normalize(input_.Normal), -Frame.LightDirection), 0.0, 1.0) + Frame.Ambient;
    color.xyz = color.xyz * light;
    selector0 = FogMode;
    if (selector0 == Fog_Linear)
    {
        color.xyz = mix(color.xyz, vec3(Colors_Brightness(color.xyz)), FogDensity);
    }
    else if (selector0 == Fog_Squared)
    {
        color.xyz = mix(color.xyz, vec3(Colors_Brightness(color.xyz)), FogDensity * FogDensity);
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
    gl_FragColor = stage_output.Color;
}
