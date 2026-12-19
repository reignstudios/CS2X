#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X
namespace System
{
    /// <summary>
    /// A length of time in ticks of 100 nanoseconds, as in .NET: a value with one long. What is
    /// here is what a program needs to measure and print a time. Zero, MinValue and MaxValue
    /// are properties, not fields as in .NET, so the type has no static constructor. Nothing is
    /// checked: a time outside the range of the type is a number that left its range.
    /// </summary>
    public struct TimeSpan : IComparable<TimeSpan>, IEquatable<TimeSpan>
    {
        public const long TicksPerMillisecond = 10000;
        public const long TicksPerSecond = 10000000;
        public const long TicksPerMinute = 600000000;
        public const long TicksPerHour = 36000000000;
        public const long TicksPerDay = 864000000000;

        private long _ticks;

        public TimeSpan(long ticks)
        {
            _ticks = ticks;
        }

        public TimeSpan(int hours, int minutes, int seconds)
        {
            _ticks = hours * TicksPerHour + minutes * TicksPerMinute + seconds * TicksPerSecond;
        }

        public TimeSpan(int days, int hours, int minutes, int seconds)
        {
            _ticks = days * TicksPerDay + hours * TicksPerHour + minutes * TicksPerMinute + seconds * TicksPerSecond;
        }

        public TimeSpan(int days, int hours, int minutes, int seconds, int milliseconds)
        {
            _ticks = days * TicksPerDay + hours * TicksPerHour + minutes * TicksPerMinute + seconds * TicksPerSecond + milliseconds * TicksPerMillisecond;
        }

        public static TimeSpan Zero { get { return new TimeSpan(0); } }
        public static TimeSpan MinValue { get { return new TimeSpan(long.MinValue); } }
        public static TimeSpan MaxValue { get { return new TimeSpan(long.MaxValue); } }

        public long Ticks { get { return _ticks; } }

        // The parts of the time, each less than one of the next larger part; negative for a negative time.
        public int Days { get { return (int)(_ticks / TicksPerDay); } }
        public int Hours { get { return (int)(_ticks / TicksPerHour % 24); } }
        public int Minutes { get { return (int)(_ticks / TicksPerMinute % 60); } }
        public int Seconds { get { return (int)(_ticks / TicksPerSecond % 60); } }
        public int Milliseconds { get { return (int)(_ticks / TicksPerMillisecond % 1000); } }

        // The whole time in one unit, with its fraction.
        public double TotalDays { get { return (double)_ticks / TicksPerDay; } }
        public double TotalHours { get { return (double)_ticks / TicksPerHour; } }
        public double TotalMinutes { get { return (double)_ticks / TicksPerMinute; } }
        public double TotalSeconds { get { return (double)_ticks / TicksPerSecond; } }
        public double TotalMilliseconds { get { return (double)_ticks / TicksPerMillisecond; } }

        public static TimeSpan FromTicks(long value) { return new TimeSpan(value); }
        public static TimeSpan FromDays(double value) { return new TimeSpan((long)(value * TicksPerDay)); }
        public static TimeSpan FromHours(double value) { return new TimeSpan((long)(value * TicksPerHour)); }
        public static TimeSpan FromMinutes(double value) { return new TimeSpan((long)(value * TicksPerMinute)); }
        public static TimeSpan FromSeconds(double value) { return new TimeSpan((long)(value * TicksPerSecond)); }
        public static TimeSpan FromMilliseconds(double value) { return new TimeSpan((long)(value * TicksPerMillisecond)); }

        public TimeSpan Add(TimeSpan ts) { return new TimeSpan(_ticks + ts._ticks); }
        public TimeSpan Subtract(TimeSpan ts) { return new TimeSpan(_ticks - ts._ticks); }
        public TimeSpan Negate() { return new TimeSpan(-_ticks); }
        public TimeSpan Duration() { return new TimeSpan(_ticks < 0 ? -_ticks : _ticks); }

        public static TimeSpan operator +(TimeSpan t1, TimeSpan t2) { return new TimeSpan(t1._ticks + t2._ticks); }
        public static TimeSpan operator -(TimeSpan t1, TimeSpan t2) { return new TimeSpan(t1._ticks - t2._ticks); }
        public static TimeSpan operator -(TimeSpan t) { return new TimeSpan(-t._ticks); }
        public static bool operator ==(TimeSpan t1, TimeSpan t2) { return t1._ticks == t2._ticks; }
        public static bool operator !=(TimeSpan t1, TimeSpan t2) { return t1._ticks != t2._ticks; }
        public static bool operator <(TimeSpan t1, TimeSpan t2) { return t1._ticks < t2._ticks; }
        public static bool operator <=(TimeSpan t1, TimeSpan t2) { return t1._ticks <= t2._ticks; }
        public static bool operator >(TimeSpan t1, TimeSpan t2) { return t1._ticks > t2._ticks; }
        public static bool operator >=(TimeSpan t1, TimeSpan t2) { return t1._ticks >= t2._ticks; }

        public bool Equals(TimeSpan obj) { return _ticks == obj._ticks; }
        public int CompareTo(TimeSpan value) { return _ticks < value._ticks ? -1 : _ticks > value._ticks ? 1 : 0; }
        public override int GetHashCode() { return (int)_ticks ^ (int)(_ticks >> 32); }

        /// <summary>
        /// The time as .NET writes it: hh:mm:ss, the days and a point before it when there are
        /// any, a point and seven digits after it when there is a fraction of a second, and a
        /// minus sign first for a negative time ("00:00:01.5000000", "-2.03:04:05").
        /// </summary>
        public override string ToString()
        {
            // The parts of a negative time are taken from the negative number and then turned around:
            // the smallest long has no positive number, and BrightScript has no unsigned one for it.
            long days = _ticks / TicksPerDay;
            long rest = _ticks % TicksPerDay;
            if (_ticks < 0)
            {
                days = -days;
                rest = -rest;
            }
            int hours = (int)(rest / TicksPerHour);
            rest %= TicksPerHour;
            int minutes = (int)(rest / TicksPerMinute);
            rest %= TicksPerMinute;
            int seconds = (int)(rest / TicksPerSecond);
            int fraction = (int)(rest % TicksPerSecond);

            string text = _ticks < 0 ? "-" : "";
            if (days != 0) text = text + days.ToString() + ".";
            text = text + Digits(hours, 2) + ":" + Digits(minutes, 2) + ":" + Digits(seconds, 2);
            if (fraction != 0) text = text + "." + Digits(fraction, 7);
            return text;
        }

        private static string Digits(int value, int count)
        {
            char[] digits = new char[count];
            for (int i = count - 1; i >= 0; i--)
            {
                digits[i] = (char)('0' + value % 10);
                value /= 10;
            }
            return new string(digits, 0, count);
        }
    }
}
