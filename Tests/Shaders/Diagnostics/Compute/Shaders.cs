using CS2X;

namespace Refused
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
    }

    public static class Tools
    {
        /// <summary>A compute function is a method of a shader.</summary>
        [Compute(1, 1, 1)]
        public static void NotOfAShader([DispatchThreadId] UInt3 thread) // expect: CS2X1056
        {
        }

        /// <summary>The numbers a thread is told are for the compute function alone.</summary>
        public static float Plain([GroupIndex] uint index) // expect: CS2X1056
        {
            return (float)index;
        }
    }

    /// <summary>A compute function returns nothing.</summary>
    [ShaderEmit]
    public class Returns : Shader
    {
        [Compute(8, 8, 1)]
        public float Main([DispatchThreadId] UInt3 thread) // expect: CS2X1056
        {
            return 1f;
        }
    }

    /// <summary>Each parameter is one number of the thread, with its type, by value.</summary>
    [ShaderEmit]
    public class Parameters : Shader
    {
        [Compute(8, 8, 1)]
        public void Main(
            UInt3 unmarked, // expect: CS2X1056
            [DispatchThreadId] UInt2 two, // expect: CS2X1056
            [GroupThreadId] Int3 signed, // expect: CS2X1056
            [GroupIndex] UInt3 wide, // expect: CS2X1056
            [GroupId] ref UInt3 byReference, // expect: CS2X1056
            [GroupId, GroupThreadId] UInt3 both, // expect: CS2X1056
            In vertex) // expect: CS2X1056
        {
        }
    }

    /// <summary>A number of the thread is one parameter.</summary>
    [ShaderEmit]
    public class Twice : Shader
    {
        [Compute(8, 8, 1)]
        public void Main(
            [DispatchThreadId] UInt3 first,
            [GroupIndex] uint index,
            [DispatchThreadId] UInt3 again, // expect: CS2X1056
            [GroupIndex] uint other) // expect: CS2X1056
        {
        }
    }

    /// <summary>A group has threads.</summary>
    [ShaderEmit]
    public class NoThreads : Shader
    {
        [Compute(8, 0, 1)]
        public void Main() // expect: CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class Negative : Shader
    {
        [Compute(-1, 1, 1)]
        public void Main() // expect: CS2X1056
        {
        }
    }

    /// <summary>No graphics API has a group of more than 1024 threads.</summary>
    [ShaderEmit]
    public class TooMany : Shader
    {
        [Compute(64, 32, 1)]
        public void Main() // expect: CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class TooWide : Shader
    {
        [Compute(2048, 1, 1)]
        public void Main() // expect: CS2X1056
        {
        }
    }

    /// <summary>Nor one of more than 64 in the third direction.</summary>
    [ShaderEmit]
    public class TooDeep : Shader
    {
        [Compute(1, 1, 65)]
        public void Main() // expect: CS2X1056
        {
        }
    }

    /// <summary>The largest group there is.</summary>
    [ShaderEmit]
    public class Largest : Shader
    {
        [Compute(4, 4, 64)]
        public void Main()
        {
        }
    }

    [ShaderEmit]
    public class Generic : Shader
    {
        [Compute(1, 1, 1)]
        public void Main<T>() // expect: CS2X1056
        {
        }
    }

    /// <summary>A shader has one compute function.</summary>
    [ShaderEmit]
    public class Two : Shader // expect: CS2X1056
    {
        [Compute(1, 1, 1)]
        public void First()
        {
        }

        [Compute(2, 2, 1)]
        public void Second()
        {
        }
    }

    /// <summary>A compute function is a pipeline by itself: a shader that draws has none.</summary>
    [ShaderEmit]
    public class Mixed : Shader // expect: CS2X1056
    {
        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            return output;
        }

        [Compute(1, 1, 1)]
        public void Main()
        {
        }
    }

    /// <summary>A method is the function of one stage.</summary>
    [ShaderEmit]
    public class Both : Shader // expect: CS2X1056
    {
        [Vertex, Compute(1, 1, 1)]
        public Mid Main(In input) // expect: CS2X1056
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            return output;
        }
    }

    /// <summary>A vertex function is told no number of a thread.</summary>
    [ShaderEmit]
    public class Told : Shader
    {
        [Vertex]
        public Mid Vertex(In input, [DispatchThreadId] UInt3 thread) // expect: CS2X1056 CS2X1056
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            return output;
        }
    }

    /// <summary>An override may say the numbers again, or leave them to what it overrides.</summary>
    public class Base : Shader
    {
        [Compute(4, 4, 1)]
        public virtual void Main([DispatchThreadId] UInt3 thread, [GroupIndex] uint index)
        {
        }
    }

    [ShaderEmit]
    public class Again : Base
    {
        public override void Main([DispatchThreadId] UInt3 thread, [GroupIndex] uint index)
        {
        }
    }

    [ShaderEmit]
    public class Silent : Base
    {
        public override void Main(UInt3 thread, uint index)
        {
        }
    }
}
