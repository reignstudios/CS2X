using CS2X;

namespace Refused
{
    public class Helper // expect: CS2X1050
    {
        public float Value;
    }

    public delegate float Curve(float x); // expect: CS2X1052

    public struct Light
    {
        public Float3 Direction;
        public Texture2D Shadow; // expect: CS2X1058
    }

    // An extern constructor makes a value of HLSL, so its type names what that is. This one does not.
    public struct Pair
    {
        public Float2 Value;
        [Native("float2")] public extern Pair(float x, float y); // expect: CS2X1041
    }

    public enum Small : byte // expect: CS2X1055
    {
        One
    }

    public static class Tools
    {
        public static readonly Float3 Up = new Float3(0f, 1f, 0f);
        public static readonly Light Sun = new Light { Direction = new Float3(0f, 1f, 0f) }; // expect: CS2X1058
        public static float Doubled = Twice(2f); // expect: CS2X1058

        // An extern function of a project is the function of HLSL its attribute names. Without the attribute it is nothing.
        [Native("frac")] public static extern float Fraction(float x);
        public static extern float Missing(float x); // expect: CS2X1040

        public static float Twice(float x)
        {
            return x * 2f;
        }
    }

    public abstract class Base : Shader
    {
    }

    [ShaderEmit]
    public abstract class Marked : Shader // expect: CS2X1058
    {
    }

    [ShaderEmit]
    public class Empty : Shader // expect: CS2X1056
    {
    }

    public class Generic<T> : Shader // expect: CS2X1058
    {
    }

    public class Holder : Shader
    {
        public Helper Field; // expect: CS2X1051
        public string Name; // expect: CS2X1055
        public float[] Unsized; // expect: CS2X1058
        [ArrayLength(0)] public float[] Zero; // expect: CS2X1058
        [ArrayLength(2)] public float Single; // expect: CS2X1058
        [ArrayLength(2)] public Light[] Lights;
        [ArrayLength(2)] public Float4[] Fine;
        public byte Tiny; // expect: CS2X1055
        public short Short; // expect: CS2X1055
        public long Wide; // expect: CS2X1054
        public double Precise;
        public object Anything; // expect: CS2X1051
        [Slot(1)] public float NotATexture; // expect: CS2X1058
        [Slot(1)] public Texture2D Texture;
        public float Computed = Tools.Twice(2f); // expect: CS2X1058
        public Float4 Constant = new Float4(1f, -2f, 3f, 4f);
        public static float Counter;
        public float Scale { get; set; }
        public float Doubled { get => field * 2f; set; } // expect: CS2X1028
        public float Kept { get; set { } } // expect: CS2X1028
        public virtual float Gain { get; set; } // expect: CS2X1029

        public Holder()
        {
        }

        public Holder(int start) // expect: CS2X1058
        {
            Counter = (float)start;
        }

        static Holder() // expect: CS2X1058
        {
        }

        public float Run(Helper helper) // expect: CS2X1051
        {
            Helper made = new Helper(); // expect: CS2X1051
            Constant = new Float4(0f); // expect: CS2X1058
            Constant.X = 1f; // expect: CS2X1058
            Fine[1] = Constant; // expect: CS2X1058
            Counter += 1f;
            Texture2D texture = Texture; // expect: CS2X1058
            Texture2DArray sheets = default; // expect: CS2X1058
            Holder self = this; // expect: CS2X1051, CS2X1058
            float[] values = new float[4];
            return this.Precise > 0.0 ? Constant.X : Counter;
        }

        public Texture2D Pick(SamplerState sampler) // expect: CS2X1058
        {
            return Texture;
        }
    }
}
