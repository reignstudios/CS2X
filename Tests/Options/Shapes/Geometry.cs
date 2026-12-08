[module: System.Runtime.CompilerServices.SkipLocalsInit]

namespace Shapes
{
    public struct Size
    {
        public int Width;
        public int Height;
    }

    public static class Geometry
    {
        public static int Area(Size size)
        {
            int area;
            area = size.Width * size.Height;
            return area;
        }

        public static int Total(Size[] sizes)
        {
            int total = 0;
            Size current;
            for (int i = 0; i < sizes.Length; i++)
            {
                current = sizes[i];
                total += Area(current);
            }
            return total;
        }

        // Which build options this project sees as conditional compilation symbols. Shapes.csproj
        // defines both symbols itself; CS2X goes by the build, so each is defined here exactly
        // when the whole build has the option.
        public static int OptionsSeen()
        {
            int seen = 0;
#if CS2X_STACK_NULLING
            seen = seen + 1;
#endif
#if CS2X_BOUNDS_CHECKS
            seen = seen + 2;
#endif
            return seen;
        }

        [System.Runtime.CompilerServices.SkipLocalsInit]
        public static string Describe(Size size)
        {
            string text;
            text = size.Width + "x" + size.Height;
            return text;
        }
    }
}
