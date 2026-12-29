#if !CS2X_METAL
namespace CS2X
{
    // What a geometry function writes its vertices to: one of the three types below, which is a
    // parameter of the function and nothing else. The names are those of HLSL. A function appends
    // one vertex after the other; a line strip is a line from each vertex to the next, and a
    // triangle strip a triangle of each vertex and the two before it. RestartStrip ends the strip,
    // so that the next vertex begins a new one.
    //
    // HLSL has the types (PointStream<T>, LineStream<T>, TriangleStream<T>, "inout" parameters).
    // GLSL has none: a geometry shader says what it writes once ("layout(triangle_strip,
    // max_vertices = n) out;", which is the name the type has for GLSL), Append sets the "out"
    // variables and calls EmitVertex(), and RestartStrip is EndPrimitive(). The emitter writes
    // both. The Metal Shading Language has no geometry functions, so the Metal core library has
    // none of the types.

    /// <summary>The points a geometry function writes, each a vertex. T is the struct the pixel function reads. PointStream in HLSL.</summary>
    [Hlsl("PointStream"), Glsl("points"), ShaderModel(4, 0), GlslVersion(150, 320), GlslExtension("gles-geometry")]
    public struct PointStream<T> where T : struct
    {
#if CS2X_SHADER
        /// <summary>Writes one point.</summary>
        [Native("Append")] public extern void Append(T vertex);

        /// <summary>Does nothing for points: every vertex is a primitive of its own.</summary>
        [Native("RestartStrip")] public extern void RestartStrip();
#else
        /// <summary>The vertices that were appended, and after which of them a strip ended, for a shader that runs on the CPU.</summary>
        public System.Collections.Generic.List<T> Vertices;

        public System.Collections.Generic.List<int> Ends;

        public void Append(T vertex) { Vertices.Add(vertex); }
        public void RestartStrip() { Ends.Add(Vertices.Count); }
#endif
    }

    /// <summary>The line strips a geometry function writes. T is the struct the pixel function reads. LineStream in HLSL.</summary>
    [Hlsl("LineStream"), Glsl("line_strip"), ShaderModel(4, 0), GlslVersion(150, 320), GlslExtension("gles-geometry")]
    public struct LineStream<T> where T : struct
    {
#if CS2X_SHADER
        /// <summary>Writes the next vertex of the strip: from the second one on, a line from the vertex before it.</summary>
        [Native("Append")] public extern void Append(T vertex);

        /// <summary>Ends the strip: the next vertex begins a new one.</summary>
        [Native("RestartStrip")] public extern void RestartStrip();
#else
        /// <summary>The vertices that were appended, and after which of them a strip ended, for a shader that runs on the CPU.</summary>
        public System.Collections.Generic.List<T> Vertices;

        public System.Collections.Generic.List<int> Ends;

        public void Append(T vertex) { Vertices.Add(vertex); }
        public void RestartStrip() { Ends.Add(Vertices.Count); }
#endif
    }

    /// <summary>The triangle strips a geometry function writes. T is the struct the pixel function reads. TriangleStream in HLSL.</summary>
    [Hlsl("TriangleStream"), Glsl("triangle_strip"), ShaderModel(4, 0), GlslVersion(150, 320), GlslExtension("gles-geometry")]
    public struct TriangleStream<T> where T : struct
    {
#if CS2X_SHADER
        /// <summary>Writes the next vertex of the strip: from the third one on, a triangle of it and the two before it.</summary>
        [Native("Append")] public extern void Append(T vertex);

        /// <summary>Ends the strip: the next vertex begins a new one.</summary>
        [Native("RestartStrip")] public extern void RestartStrip();
#else
        /// <summary>The vertices that were appended, and after which of them a strip ended, for a shader that runs on the CPU.</summary>
        public System.Collections.Generic.List<T> Vertices;

        public System.Collections.Generic.List<int> Ends;

        public void Append(T vertex) { Vertices.Add(vertex); }
        public void RestartStrip() { Ends.Add(Vertices.Count); }
#endif
    }
}
#endif
