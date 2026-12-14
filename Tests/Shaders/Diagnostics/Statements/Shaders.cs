using CS2X;

namespace Refused
{
    public delegate float Curve(float x); // expect: CS2X1052

    public static class Tools
    {
        public static float Twice(float x)
        {
            return x * 2f;
        }

        public static float Down(float x) // expect: CS2X1053
        {
            return x > 0f ? Down(x - 1f) : 0f;
        }
    }

    public class Code : Shader
    {
        private float Ping(float x) // expect: CS2X1053
        {
            return Pong(x);
        }

        private float Pong(float x) // expect: CS2X1053
        {
            return x > 0f ? Ping(x - 1f) : x;
        }

        protected virtual float Shade(float x)
        {
            return x;
        }

        private float Once(float x)
        {
            return Tools.Twice(x) + Tools.Twice(x);
        }

        private float Run(float x)
        {
            try // expect: CS2X1052
            {
                x += 1f;
            }
            finally
            {
                x += 2f;
            }

            if (x > 4f) goto end; // expect: CS2X1052
            x = Once(x);
        end: // expect: CS2X1052
            float Local(float y) // expect: CS2X1052
            {
                return y;
            }

            Curve curve = Tools.Twice; // expect: CS2X1052
            string text = "text"; // expect: CS2X1055, CS2X1052
            char letter = 'a'; // expect: CS2X1055, CS2X1052
            object boxed = x; // expect: CS2X1051, CS2X1033
            return Local(x);
        }
    }

    public class Deeper : Code
    {
        protected override float Shade(float x) // expect: CS2X1053
        {
            return x > 0f ? Shade(x - 1f) : base.Shade(x);
        }
    }
}
