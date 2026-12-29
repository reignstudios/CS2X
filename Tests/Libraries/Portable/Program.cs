// A library for the targets whose library is its source in another language than C: Java,
// Python, JavaScript and BrightScript. Its host is a program in that language
// (Tests/Libraries/Hosts), which runs it with CS2X_Main, calls the methods it exports and
// ends it with CS2X_Shutdown.
//
// Main tells the host that it runs by calling a function of the host, which is what
// [CS2X.Native] names in the language of the target. Where the threads of the host call
// (Java, Python) the host then calls from threads of its own while the program works on
// another one. Where a program has one thread (JavaScript, BrightScript) the host calls
// from that function, inside Main.
#if CS2X_JAVA || CS2X_PYTHON
#define HOST_THREADS
#endif

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace Portable
{
    public enum Mode
    {
        Off,
        On,
        Blinking
    }

    public struct Point
    {
        public int X;
        public int Y;
    }

    // A struct with a 64-bit number in it, which is two numbers on the JavaScript target.
    public struct Stamp
    {
        public long Ticks;
        public int Kind;
    }

    public sealed class Link
    {
        public int Value;
        public Link Next;
    }

    public static class Exported
    {
        public static int Total;
        public static int Wrong;

        // Of the calling thread: every thread of the host has its own, as a thread of the program has.
        [ThreadStatic]
        private static int t_calls;

        [ThreadStatic]
        private static Link t_kept;

        [ThreadStatic]
        private static int t_keptSum;

        private static readonly object s_gate = new object();

        [UnmanagedCallersOnly(EntryPoint = "portable_add")]
        public static int Add(int left, int right)
        {
            return left + right;
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_next")]
        public static Mode Next(Mode mode)
        {
            return mode == Mode.Blinking ? Mode.Off : (Mode)((int)mode + 1);
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_half")]
        public static double Half(double value, float more, short less, char letter, bool yes)
        {
            return yes ? ((value + more + less + (letter - 'A')) / 2) : 0;
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_small")]
        public static int Small(byte first, sbyte second, ushort third)
        {
            return first + second + third;
        }

        // The method changes the struct it was given, which is its own: the host's stays what it was.
        [UnmanagedCallersOnly(EntryPoint = "portable_move")]
        public static Point Move(Point point, int by)
        {
            point.X += by;
            point.Y -= by;
            return point;
        }

        // 64-bit numbers, as a parameter, as a result and in a struct.
        [UnmanagedCallersOnly(EntryPoint = "portable_wide")]
        public static long Wide(long value, int by)
        {
            return (value * by) + 1;
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_later")]
        public static Stamp Later(Stamp stamp, long by)
        {
            stamp.Ticks += by;
            stamp.Kind++;
            return stamp;
        }

#if !HOST_THREADS
        private static Point Offset(Point point, int by)
        {
            Point result = point;
            result.X += by;
            result.Y += by * 2;
            return result;
        }

        // Holds values of its own while it calls the host, which calls it again through
        // portable_around: the values of the first call have to be what they were afterwards.
        public static Point Around(Point point, bool callHost)
        {
            Point first = Offset(point, 1);
            if (callHost) Program.Started();
            Point second = Offset(point, 2);
            Point sum = new Point();
            sum.X = first.X + second.X;
            sum.Y = first.Y + second.Y;
            return sum;
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_around")]
        public static Point AroundAgain(Point point)
        {
            return Around(point, false);
        }
#endif

        [UnmanagedCallersOnly(EntryPoint = "portable_note")]
        public static void Note(int value)
        {
            lock (s_gate)
            {
                Total += value;
            }
        }

        private static int Sum(Link first)
        {
            int sum = 0;
            for (Link link = first; link != null; link = link.Next) sum += link.Value;
            return sum;
        }

        // Makes a chain of objects and returns the sum of its values, which the host computes too.
        // The thread keeps the chain until its next call, which checks that it is still what it was.
        [UnmanagedCallersOnly(EntryPoint = "portable_work")]
        public static int Work(int seed, int length)
        {
            if (t_kept != null && Sum(t_kept) != t_keptSum)
            {
                lock (s_gate)
                {
                    Wrong++;
                }
            }

            Link first = null;
            int sum = 0;
            for (int i = 0; i < length; i++)
            {
                Link link = new Link();
                link.Value = seed + i;
                link.Next = first;
                first = link;
                sum += seed + i;
            }
            t_kept = first;
            t_keptSum = sum;
            t_calls++;
            lock (s_gate)
            {
                Total++;
            }
            return Sum(first);
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_calls")]
        public static int Calls()
        {
            return t_calls;
        }

#if HOST_THREADS
        [UnmanagedCallersOnly(EntryPoint = "portable_thread")]
        public static int ThreadNumber()
        {
            return Thread.CurrentThread.ManagedThreadId;
        }

        [UnmanagedCallersOnly(EntryPoint = "portable_background")]
        public static bool IsBackground()
        {
            return Thread.CurrentThread.IsBackground && Thread.CurrentThread.IsAlive;
        }
#endif

        // An exception nothing in the method catches: it does not come back to the host.
        [UnmanagedCallersOnly(EntryPoint = "portable_fail")]
        public static int Fail(int value)
        {
            if (value != 0) throw new InvalidOperationException("the host asked for " + value);
            return 0;
        }
    }

    public static class Program
    {
        // A function of the host: it is told that Main runs, and on a target with one thread it makes its calls from here.
#if CS2X_JAVA
        [CS2X.Native("host.Host.started")]
#else
        [CS2X.Native("portable_host_started")]
#endif
        internal static extern void Started();

#if HOST_THREADS
        private static volatile bool s_stop;
        private static bool s_right = true;

        // The thread of the program: makes garbage and checks what it made while the threads of the host call.
        private static void Churn()
        {
            int round = 0;
            while (!s_stop)
            {
                List<string> words = new List<string>();
                int length = 0;
                for (int i = 0; i < 20; i++)
                {
                    string word = "round " + round + " word " + i;
                    words.Add(word);
                    length += word.Length;
                }
                int counted = 0;
                foreach (string word in words) counted += word.Length;
                if (counted != length) s_right = false;
                round++;
                Thread.Sleep(1);
            }
        }
#endif

        public static int Main(string[] args)
        {
            Console.WriteLine("library: started with " + args.Length + " arguments");
#if HOST_THREADS
            Thread worker = new Thread(Churn);
            worker.Start();
            Started();
            while (!Environment.HasShutdownStarted) Thread.Sleep(1);
            s_stop = true;
            worker.Join();
            Console.WriteLine("library: its own work was " + (s_right ? "right" : "WRONG"));
#else
            // The host makes its calls from inside this one, a call of portable_around among them, and asks the program to end.
            Point start = new Point();
            start.X = 10;
            start.Y = 20;
            Point around = Exported.Around(start, true);
            Console.WriteLine(Environment.HasShutdownStarted ? "library: asked to end" : "library: NOT ASKED TO END");
            Console.WriteLine("library: what it held while the host called was " + (around.X == 23 && around.Y == 46 ? "right" : "WRONG"));
#endif
            Console.WriteLine("library: " + Exported.Total + " counted, " + Exported.Wrong + " wrong");
            return 7;
        }
    }
}
