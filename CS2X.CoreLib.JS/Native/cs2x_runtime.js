/*
 * The JavaScript runtime of CS2X.CoreLib.JS.
 *
 * CS2X writes this file into every generated program, inside the function that holds the whole
 * program, so nothing here is visible to the page or to other scripts. Everything at file level
 * is named cs2x_ or CS2X_; generated code never uses those prefixes for names of its own.
 *
 * A function named by [CS2X.Native("name")] in the core library is found here by that name, with
 * the receiver first and the arguments after it. The emitter finds them by the text
 * "function name(" at the start of a line.
 *
 * The syntax is ES5 (no let, no arrow functions), so that an engine too old
 * for the program can still read the file and say so (the check at the start of the program).
 * The library it uses is that of the platform the program is built for.
 *
 * Before this file the program defines: cs2x_debug (true in a build with "cs2x --debug").
 */

/* ---- Host --------------------------------------------------------------------------------- */

var cs2x_global = typeof globalThis === "object" ? globalThis : typeof self === "object" ? self : typeof window === "object" ? window : typeof global === "object" ? global : {};

/* node.js, as opposed to a browser. */
var cs2x_node = typeof process === "object" && process !== null && typeof process.versions === "object" && process.versions !== null && typeof process.versions.node === "string";

/* The file system module of node.js writes to standard output without returning before the text is out. */
var cs2x_fs = !cs2x_node ? null : typeof require === "function" ? require("fs") : typeof process.getBuiltinModule === "function" ? process.getBuiltinModule("fs") : null;

/*
 * In a browser, the page can give the program a host object before it loads the script:
 *
 *     cs2x_host = { write: function (text) {}, error: function (text) {}, exit: function (code) {}, args: [] };
 *
 * Every member is optional. Without it, output goes to the console of the browser, line by line.
 */
var cs2x_page = cs2x_node || typeof cs2x_global.cs2x_host !== "object" || cs2x_global.cs2x_host === null ? null : cs2x_global.cs2x_host;

/* ---- Console ------------------------------------------------------------------------------ */

/*
 * Standard output is collected here and written in pieces: one write per line would make a
 * program that prints much many times slower. It is written out when it has grown, at every
 * line when a person is watching (a terminal), before anything goes to standard error, and when
 * the program ends, however it ends.
 */
var cs2x_out = "";
var cs2x_out_limit = 8192;
var cs2x_out_lines = cs2x_node ? !!(process.stdout && process.stdout.isTTY) : false;

function cs2x_write(descriptor, text)
{
    var data, offset, lines, i;
    if (text.length === 0) return;
    if (cs2x_node)
    {
        if (cs2x_fs === null)
        {
            (descriptor === 2 ? process.stderr : process.stdout).write(text);
            return;
        }
        data = Buffer.from(text, "utf8");
        offset = 0;
        while (offset < data.length)
        {
            try
            {
                offset += cs2x_fs.writeSync(descriptor, data, offset, data.length - offset);
            }
            catch (error)
            {
                /* A pipe that is full: the reader has to catch up first. */
                if (error === null || typeof error !== "object" || error.code !== "EAGAIN") throw error;
            }
        }
        return;
    }
    if (cs2x_page !== null && typeof (descriptor === 2 ? cs2x_page.error : cs2x_page.write) === "function")
    {
        if (descriptor === 2) cs2x_page.error(text);
        else cs2x_page.write(text);
        return;
    }
    if (typeof console === "object" && console !== null)
    {
        /* The console of a browser takes whole lines. */
        lines = (text.charCodeAt(text.length - 1) === 10 ? text.substring(0, text.length - 1) : text).split("\n");
        for (i = 0; i < lines.length; i++)
        {
            if (descriptor === 2) console.error(lines[i]);
            else console.log(lines[i]);
        }
    }
}

function cs2x_flush()
{
    var text = cs2x_out;
    if (text.length !== 0)
    {
        cs2x_out = "";
        cs2x_write(1, text);
    }
}

function cs2x_console_write(text)
{
    if (text !== null)
    {
        cs2x_out += text;
        if (cs2x_out.length > cs2x_out_limit) cs2x_flush();
    }
}

function cs2x_console_write_line(text)
{
    cs2x_out += text === null ? "\n" : text + "\n";
    if (cs2x_out_lines || cs2x_out.length > cs2x_out_limit) cs2x_flush();
}

function cs2x_console_error_write_line(text)
{
    cs2x_flush();
    cs2x_write(2, text === null ? "\n" : text + "\n");
}

/* ---- Program end -------------------------------------------------------------------------- */

/*
 * Environment.Exit in a browser: a script cannot end itself, so the program is left by throwing
 * this, which no catch clause of C# catches, and the function that called Main takes it.
 */
function cs2x_exit_signal(code)
{
    this.code = code;
}

function cs2x_environment_exit(code)
{
    cs2x_flush();
    if (cs2x_node) process.exit(code);
    throw new cs2x_exit_signal(code);
}

/* The end of the program, with the exit code of Main. */
function cs2x_finish(code)
{
    cs2x_flush();
    if (cs2x_node) process.exitCode = code;
    else if (cs2x_page !== null && typeof cs2x_page.exit === "function") cs2x_page.exit(code);
}

/* The command line: what follows the script in node.js, what the page gives in a browser. */
function cs2x_arguments()
{
    var values = cs2x_node ? process.argv.slice(2) : cs2x_page !== null && cs2x_page.args ? cs2x_page.args : [];
    var result = new Array(values.length), i;
    for (i = 0; i < values.length; i++) result[i] = "" + values[i];
    return result;
}

/* ---- A program built as a library --------------------------------------------------------- */

/*
 * Environment.HasShutdownStarted: set by CS2X_Shutdown, which only a library has
 * (JSEmitter.Library.cs). In a program that starts itself nothing sets it.
 */
var cs2x_shutdown = false;

/* The arguments of Main in a library: what the host gave CS2X_Main, an array or nothing. */
function cs2x_library_arguments(values)
{
    var count = values === null || values === undefined ? 0 : values.length;
    var result = new Array(count), i;
    for (i = 0; i < count; i++) result[i] = "" + values[i];
    return result;
}

/* ---- Numbers ------------------------------------------------------------------------------ */

/*
 * Formats a floating point value the way .NET does by default, with the algorithm of the C
 * runtime (cs2x_real_to_string in cs2x_runtime.c): the shortest digit string that round-trips,
 * in scientific notation when the exponent is large or very small.
 */
function cs2x_real_to_string(value, single)
{
    var maximum = single ? 9 : 17, limit = single ? 7 : 15;
    var precision, text = "", parsed, mark, digits, exponent, scale, negative, result, magnitude, i, count;

    /* A float is a double inside (nothing rounds it after an operation), and it is written as the float nearest to it. */
    if (single) value = Math.fround(value);
    if (value !== value) return "NaN";
    if (value === Infinity) return "\u221E";
    if (value === -Infinity) return "-\u221E";
    if (value === 0) return 1 / value < 0 ? "-0" : "0";

    /* No shorter text than the shortest one JavaScript finds can give a double back, so the search starts there. */
    precision = 1;
    if (!single)
    {
        text = value.toExponential();
        mark = text.indexOf("e");
        precision = mark - (text.charCodeAt(0) === 45 ? 1 : 0) - (mark > 2 && text.indexOf(".") >= 0 ? 1 : 0);
        if (precision < 1) precision = 1;
    }
    for (; precision <= maximum; precision++)
    {
        text = value.toExponential(precision - 1);
        parsed = parseFloat(text);
        if (single ? Math.fround(parsed) === value : parsed === value) break;
    }

    negative = text.charCodeAt(0) === 45;
    mark = text.indexOf("e");
    digits = text.substring(negative ? 1 : 0, mark).replace(".", "");
    exponent = parseInt(text.substring(mark + 1), 10);
    count = digits.length;
    while (count > 1 && digits.charCodeAt(count - 1) === 48) count--;
    digits = digits.substring(0, count);

    scale = exponent + 1;
    result = negative ? "-" : "";
    if (scale > (count > limit ? count : limit) || scale < -3)
    {
        magnitude = exponent < 0 ? -exponent : exponent;
        result += digits.charAt(0);
        if (count > 1) result += "." + digits.substring(1);
        return result + "E" + (exponent < 0 ? "-" : "+") + (magnitude < 10 ? "0" : "") + magnitude;
    }
    if (scale <= 0)
    {
        result += "0.";
        for (i = 0; i < -scale; i++) result += "0";
        return result + digits;
    }
    if (count > scale) return result + digits.substring(0, scale) + "." + digits.substring(scale);
    result += digits;
    for (i = count; i < scale; i++) result += "0";
    return result;
}

function cs2x_double_to_string(value)
{
    return cs2x_real_to_string(value, false);
}

function cs2x_single_to_string(value)
{
    return cs2x_real_to_string(value, true);
}

/* ---- 64-bit integers ---------------------------------------------------------------------- */

/*
 * A long or ulong is two numbers: its low and its high 32 bits, each a signed 32-bit integer
 * (x | 0), also for ulong. Generated code keeps the two in two variables, two fields or two
 * array elements and computes most operations itself; what is here is the rest.
 *
 * A function that returns a long returns the low half and leaves the high half in cs2x_hi.
 * The caller reads cs2x_hi before it calls anything else. That holds for the functions of the
 * program as well as for these.
 */
var cs2x_hi = 0;

/* The remainder of the last cs2x_udivmod64. */
var cs2x_rem_lo = 0;
var cs2x_rem_hi = 0;

/* The low 64 bits of a product. Math.imul keeps every step a 32-bit integer; the high half of low * low is made from 16-bit pieces. */
function cs2x_mul64(alo, ahi, blo, bhi)
{
    var a0 = alo & 65535, a1 = alo >>> 16, b0 = blo & 65535, b1 = blo >>> 16;
    var p0 = Math.imul(a0, b0), p1 = Math.imul(a0, b1), p2 = Math.imul(a1, b0);
    var middle = (p0 >>> 16) + (p1 & 65535) + (p2 & 65535);
    cs2x_hi = (Math.imul(a1, b1) + (p1 >>> 16) + (p2 >>> 16) + (middle >>> 16) + Math.imul(alo, bhi) + Math.imul(ahi, blo)) | 0;
    return Math.imul(alo, blo);
}

/*
 * Division. A division of doubles is exact where both numbers are whole and below 2^53 in
 * size: the quotient, cut off, is the quotient of the integers, and the remainder follows
 * from it without an error. That is the first thing each function tries. Past it:
 *
 *   a divisor of at most 2^30   the high half of the dividend is divided exactly, and what
 *                               is left with the low half by doubles, which gives the
 *                               quotient to within one; the remainder, computed in 32 bits,
 *                               says which way.
 *   a divisor below 2^32        16 bits at a time, each step exact.
 *   a divisor below 2^62        the quotient has at most 32 bits, and doubles give it to
 *                               within one; the remainder (a 64-bit product and difference)
 *                               says which way.
 *   a larger divisor            the quotient is at most 3: subtraction.
 *
 * Dividing by zero gives 0, as the division of the smaller integers does in a build without
 * arithmetic checks, and the smallest long divided by -1 is itself.
 */

/* Unsigned: returns the quotient (its high half in cs2x_hi) and leaves the remainder in cs2x_rem_lo and cs2x_rem_hi. */
function cs2x_udivmod64(alo, ahi, blo, bhi)
{
    var a, b, q, q1, q0, r, t, plo, phi, rlo, rhi;
    if (bhi === 0)
    {
        a = ahi >>> 0;
        b = blo >>> 0;
        cs2x_rem_hi = 0;
        if (b <= 1073741824)
        {
            if (b === 0)
            {
                cs2x_rem_lo = cs2x_hi = 0;
                return 0;
            }
            q1 = 0;
            r = a;
            if (a >= b)
            {
                q1 = Math.floor(a / b);
                r = a - q1 * b;
            }
            q = Math.floor((r * 4294967296 + (alo >>> 0)) / b);
            t = ((alo | 0) - Math.imul(q, b)) | 0;
            if (t < 0)
            {
                q -= 1;
                t = (t + b) | 0;
            }
            else if (t >= b)
            {
                q += 1;
                t = (t - b) | 0;
            }
            cs2x_rem_lo = t;
            cs2x_hi = q1 | 0;
            return q | 0;
        }

        /* Each dividend is a remainder and 16 more bits: below 2^48. */
        q = Math.floor(a / b);
        r = a - q * b;
        t = r * 65536 + (alo >>> 16);
        q1 = Math.floor(t / b);
        r = t - q1 * b;
        t = r * 65536 + (alo & 65535);
        q0 = Math.floor(t / b);
        cs2x_rem_lo = (t - q0 * b) | 0;
        cs2x_hi = q | 0;
        return (q1 * 65536 + q0) | 0;
    }

    rlo = alo | 0;
    rhi = ahi | 0;
    if ((bhi >>> 0) >= 1073741824)
    {
        q = 0;
        while ((rhi >>> 0) > (bhi >>> 0) || (rhi === bhi && (rlo >>> 0) >= (blo >>> 0)))
        {
            t = (rlo - (blo | 0)) | 0;
            rhi = (rhi - (bhi | 0) - (((~rlo & blo) | ((~rlo | blo) & t)) >>> 31)) | 0;
            rlo = t;
            q++;
        }
        cs2x_rem_lo = rlo;
        cs2x_rem_hi = rhi;
        cs2x_hi = 0;
        return q;
    }

    q = Math.floor(((ahi >>> 0) * 4294967296 + (alo >>> 0)) / (bhi * 4294967296 + (blo >>> 0)));
    if (q > 4294967295) q = 4294967295;
    plo = cs2x_mul64(q | 0, 0, blo, bhi);
    phi = cs2x_hi | 0;
    t = (rlo - plo) | 0;
    rhi = (rhi - phi - (((~rlo & plo) | ((~rlo | plo) & t)) >>> 31)) | 0;
    rlo = t;
    if (rhi < 0)
    {
        /* One too many: the divisor is added back. */
        q -= 1;
        t = (rlo + (blo | 0)) | 0;
        rhi = (rhi + (bhi | 0) + (((rlo & blo) | ((rlo | blo) & ~t)) >>> 31)) | 0;
        rlo = t;
    }
    else if ((rhi >>> 0) > (bhi >>> 0) || (rhi === bhi && (rlo >>> 0) >= (blo >>> 0)))
    {
        q += 1;
        t = (rlo - (blo | 0)) | 0;
        rhi = (rhi - (bhi | 0) - (((~rlo & blo) | ((~rlo | blo) & t)) >>> 31)) | 0;
        rlo = t;
    }
    cs2x_rem_lo = rlo;
    cs2x_rem_hi = rhi;
    cs2x_hi = 0;
    return q | 0;
}

function cs2x_udiv64(alo, ahi, blo, bhi)
{
    var q;
    if ((ahi >>> 0) < 2097152 && (bhi >>> 0) < 2097152)
    {
        q = Math.floor((ahi * 4294967296 + (alo >>> 0)) / (bhi * 4294967296 + (blo >>> 0)));
        cs2x_hi = (q * 2.3283064365386963e-10) | 0;
        return q | 0;
    }
    return cs2x_udivmod64(alo, ahi, blo, bhi);
}

function cs2x_urem64(alo, ahi, blo, bhi)
{
    var a, b, r;
    if ((ahi >>> 0) < 2097152 && (bhi >>> 0) < 2097152)
    {
        a = ahi * 4294967296 + (alo >>> 0);
        b = bhi * 4294967296 + (blo >>> 0);
        r = a - Math.floor(a / b) * b;
        cs2x_hi = (r * 2.3283064365386963e-10) | 0;
        return r | 0;
    }
    cs2x_udivmod64(alo, ahi, blo, bhi);
    cs2x_hi = cs2x_rem_hi;
    return cs2x_rem_lo;
}

/* Signed division rounds toward zero. */
function cs2x_div64(alo, ahi, blo, bhi)
{
    var q;
    if ((((ahi | 0) + 2097152) >>> 0) < 4194304 && (((bhi | 0) + 2097152) >>> 0) < 4194304)
    {
        q = Math.trunc((ahi * 4294967296 + (alo >>> 0)) / (bhi * 4294967296 + (blo >>> 0)));
        cs2x_hi = Math.floor(q * 2.3283064365386963e-10) | 0;
        return q | 0;
    }
    return cs2x_div64_wide(alo, ahi, blo, bhi);
}

function cs2x_div64_wide(alo, ahi, blo, bhi)
{
    var q, negative = (ahi ^ bhi) < 0;
    if (ahi < 0)
    {
        alo = (0 - (alo | 0)) | 0;
        ahi = (~ahi + (alo === 0 ? 1 : 0)) | 0;
    }
    if (bhi < 0)
    {
        blo = (0 - (blo | 0)) | 0;
        bhi = (~bhi + (blo === 0 ? 1 : 0)) | 0;
    }
    q = cs2x_udivmod64(alo, ahi, blo, bhi);
    if (negative)
    {
        q = (0 - q) | 0;
        cs2x_hi = (~cs2x_hi + (q === 0 ? 1 : 0)) | 0;
    }
    return q;
}

/* The remainder has the sign of the dividend. */
function cs2x_rem64(alo, ahi, blo, bhi)
{
    var a, b, r;
    if ((((ahi | 0) + 2097152) >>> 0) < 4194304 && (((bhi | 0) + 2097152) >>> 0) < 4194304)
    {
        a = ahi * 4294967296 + (alo >>> 0);
        b = bhi * 4294967296 + (blo >>> 0);
        r = a - Math.trunc(a / b) * b;
        cs2x_hi = Math.floor(r * 2.3283064365386963e-10) | 0;
        return r | 0;
    }
    return cs2x_rem64_wide(alo, ahi, blo, bhi);
}

function cs2x_rem64_wide(alo, ahi, blo, bhi)
{
    var r, negative = ahi < 0;
    if (negative)
    {
        alo = (0 - (alo | 0)) | 0;
        ahi = (~ahi + (alo === 0 ? 1 : 0)) | 0;
    }
    if (bhi < 0)
    {
        blo = (0 - (blo | 0)) | 0;
        bhi = (~bhi + (blo === 0 ? 1 : 0)) | 0;
    }
    cs2x_udivmod64(alo, ahi, blo, bhi);
    r = cs2x_rem_lo;
    cs2x_hi = cs2x_rem_hi;
    if (negative)
    {
        r = (0 - r) | 0;
        cs2x_hi = (~cs2x_hi + (r === 0 ? 1 : 0)) | 0;
    }
    return r;
}
/* Shifts by a count that is not a constant. C# uses the low 6 bits of the count. */
function cs2x_shl64(lo, hi, count)
{
    count &= 63;
    if (count === 0)
    {
        cs2x_hi = hi;
        return lo;
    }
    if (count < 32)
    {
        cs2x_hi = (hi << count) | (lo >>> (32 - count));
        return lo << count;
    }
    cs2x_hi = lo << (count - 32);
    return 0;
}

/* long >> count: the sign fills the top. */
function cs2x_sar64(lo, hi, count)
{
    count &= 63;
    if (count === 0)
    {
        cs2x_hi = hi;
        return lo;
    }
    if (count < 32)
    {
        cs2x_hi = hi >> count;
        return (lo >>> count) | (hi << (32 - count));
    }
    cs2x_hi = hi >> 31;
    return hi >> (count - 32);
}

/* ulong >> count: zeros fill the top. */
function cs2x_shr64(lo, hi, count)
{
    count &= 63;
    if (count === 0)
    {
        cs2x_hi = hi;
        return lo;
    }
    if (count < 32)
    {
        cs2x_hi = (hi >>> count) | 0;
        return (lo >>> count) | (hi << (32 - count));
    }
    cs2x_hi = 0;
    return (hi >>> (count - 32)) | 0;
}

/* (long)double: what is not a long gives the smallest long, as the x64 instruction of the C target does. */
function cs2x_double_to_int64(value)
{
    if (value !== value || value >= 9223372036854775808 || value < -9223372036854775808)
    {
        cs2x_hi = -2147483648;
        return 0;
    }
    value = Math.trunc(value);
    cs2x_hi = Math.floor(value / 4294967296) | 0;
    return value | 0;
}

/* (ulong)double: the whole part, modulo 2^64. "| 0" is the remainder modulo 2^32 of any whole number, however large. */
function cs2x_double_to_uint64(value)
{
    if (value !== value || value === Infinity || value === -Infinity)
    {
        cs2x_hi = -2147483648;
        return 0;
    }
    value = Math.trunc(value);
    cs2x_hi = Math.floor(value / 4294967296) | 0;
    return value | 0;
}

/*
 * (float)long. Below 2^53 the double is the value, and rounding it to a float is the one
 * rounding C does. Above, rounding to a double first and to a float then can give another
 * float than rounding once. So the 11 bits a double cannot hold are folded into the lowest
 * bit it does hold: the double is then exact, and it rounds to the float the long rounds to.
 */
function cs2x_int64_to_single(lo, hi)
{
    if (((hi + 2097152) >>> 0) < 4194304) return Math.fround(hi * 4294967296 + (lo >>> 0));
    return Math.fround(hi * 4294967296 + (((lo & -2048) | ((lo & 2047) !== 0 ? 2048 : 0)) >>> 0));
}

function cs2x_uint64_to_single(lo, hi)
{
    if ((hi >>> 0) < 2097152) return Math.fround((hi >>> 0) * 4294967296 + (lo >>> 0));
    return Math.fround((hi >>> 0) * 4294967296 + (((lo & -2048) | ((lo & 2047) !== 0 ? 2048 : 0)) >>> 0));
}

/* The decimal digits. A number formats a whole value below 2^53 as C# does; a larger one is split at 10^9. */
function cs2x_uint64_to_string(lo, hi)
{
    var high, low;
    if ((hi >>> 0) < 2097152) return "" + ((hi >>> 0) * 4294967296 + (lo >>> 0));
    low = cs2x_udivmod64(lo, hi, 1000000000, 0);
    high = (cs2x_hi >>> 0) * 4294967296 + (low >>> 0);
    low = "" + (cs2x_rem_lo >>> 0);
    return high + "000000000".substring(low.length) + low;
}

function cs2x_int64_to_string(lo, hi)
{
    if (hi === (lo >> 31)) return "" + lo;
    if (hi >= 0) return cs2x_uint64_to_string(lo, hi);
    lo = -lo | 0;
    return "-" + cs2x_uint64_to_string(lo, (~hi + (lo === 0 ? 1 : 0)) | 0);
}

/* pow of C: JavaScript says NaN in these cases. */
function cs2x_math_pow(value, power)
{
    if (value === 1 || power === 0) return 1;
    if (value === -1 && (power === Infinity || power === -Infinity)) return 1;
    return Math.pow(value, power);
}

/* ---- The bits of a float and a double ----------------------------------------------------- */

/*
 * CS2X.FloatBits, for the operators on the bits of a vector of float or double. A number is
 * written into an array of one element and read from an array of integers over the same
 * bytes, which is made when the first number is asked for. cs2x_bits_low is the index of the
 * low half of a double in the array of its halves: 0 where the low byte comes first.
 */
var cs2x_bits_single = null;
var cs2x_bits_int32 = null;
var cs2x_bits_double = null;
var cs2x_bits_halves = null;
var cs2x_bits_low = 0;

function cs2x_bits_start()
{
    cs2x_bits_single = new Float32Array(1);
    cs2x_bits_int32 = new Int32Array(cs2x_bits_single.buffer);
    cs2x_bits_double = new Float64Array(1);
    cs2x_bits_halves = new Int32Array(cs2x_bits_double.buffer);
    cs2x_bits_double[0] = 1;
    cs2x_bits_low = cs2x_bits_halves[0] === 0 ? 0 : 1;
}

function cs2x_single_bits(value)
{
    if (cs2x_bits_single === null) cs2x_bits_start();
    cs2x_bits_single[0] = value;
    return cs2x_bits_int32[0];
}

function cs2x_bits_to_single(bits)
{
    if (cs2x_bits_single === null) cs2x_bits_start();
    cs2x_bits_int32[0] = bits;
    return cs2x_bits_single[0];
}

function cs2x_double_bits(value)
{
    if (cs2x_bits_single === null) cs2x_bits_start();
    cs2x_bits_double[0] = value;
    cs2x_hi = cs2x_bits_halves[1 - cs2x_bits_low];
    return cs2x_bits_halves[cs2x_bits_low];
}

function cs2x_bits_to_double(lo, hi)
{
    if (cs2x_bits_single === null) cs2x_bits_start();
    cs2x_bits_halves[cs2x_bits_low] = lo;
    cs2x_bits_halves[1 - cs2x_bits_low] = hi;
    return cs2x_bits_double[0];
}

/* ---- Strings ------------------------------------------------------------------------------ */

/* new string(char[], start, length): the array is a Uint16Array. */
function cs2x_string_from_chars(chars, start, length)
{
    var result, end, next;
    if (length <= 4096) return String.fromCharCode.apply(null, start === 0 && length === chars.length ? chars : chars.subarray(start, start + length));
    result = "";
    end = start + length;
    while (start < end)
    {
        next = start + 4096 < end ? start + 4096 : end;
        result += String.fromCharCode.apply(null, chars.subarray(start, next));
        start = next;
    }
    return result;
}

function cs2x_string_from_char(value, count)
{
    return count === 1 ? String.fromCharCode(value) : count <= 0 ? "" : String.fromCharCode(value).repeat(count);
}

function cs2x_string_to_char_array(text)
{
    var length = text.length, result = new Uint16Array(length), i;
    for (i = 0; i < length; i++) result[i] = text.charCodeAt(i);
    return result;
}

/* The formula of cs2x_runtime.c, so a string has the same hash code on both targets. */
function cs2x_string_get_hash_code(text)
{
    var hash = 5381, length = text.length, i;
    for (i = 0; i < length; i++) hash = Math.imul(hash, 33) ^ text.charCodeAt(i);
    return hash | 0;
}

/* ---- Objects ------------------------------------------------------------------------------ */

/*
 * What generated code puts on objects, always under a name with a "$" so that no C# name can be
 * the same:
 *
 *     $n   on the prototype of a class: the full name of the C# type
 *     $t   on an array or a delegate, only in a program that tests an object for an array or a
 *          delegate type: the full name of the C# type

 *     $w   on an array of long (1) or ulong (2): see "Arrays"

 *     $copy  on the prototype of a struct: copies the fields of one value into another
 */

var cs2x_array_names = [
    [typeof Int32Array === "function" ? Int32Array : null, "System.Int32[]"],
    [typeof Uint8Array === "function" ? Uint8Array : null, "System.Byte[]"],
    [typeof Uint16Array === "function" ? Uint16Array : null, "System.Char[]"],
    [typeof Float64Array === "function" ? Float64Array : null, "System.Double[]"],
    [typeof Float32Array === "function" ? Float32Array : null, "System.Single[]"],
    [typeof Int8Array === "function" ? Int8Array : null, "System.SByte[]"],
    [typeof Int16Array === "function" ? Int16Array : null, "System.Int16[]"],
    [typeof Uint32Array === "function" ? Uint32Array : null, "System.UInt32[]"]
];

/*
 * Object.ToString of an object that does not override it: the name of its type. An array
 * carries its type only in a program that tests for array types; in every other program the
 * name is the one its storage has (a bool[] is stored as bytes, an enum array as its numbers,
 * and an array of references is an object[]).
 */
function cs2x_object_get_type_name(value)
{
    var i;
    if (typeof value === "string") return "System.String";
    if (typeof value.$n === "string") return value.$n;
    if (typeof value.$t === "string") return value.$t;
    if (typeof value === "function") return "System.Delegate";
    if (Array.isArray(value)) return "System.Object[]";
    if (value.$w === 1) return "System.Int64[]";
    if (value.$w === 2) return "System.UInt64[]";
    for (i = 0; i < cs2x_array_names.length; i++)
    {
        if (cs2x_array_names[i][0] !== null && value instanceof cs2x_array_names[i][0]) return cs2x_array_names[i][1];
    }
    return "System.Object";
}

/* Object.GetHashCode: a number an object keeps for as long as it lives. An object has no address here, so they are counted. */
var cs2x_hash_codes = typeof WeakMap === "function" ? new WeakMap() : null;
var cs2x_hash_count = 0;

function cs2x_object_get_hash_code(value)
{
    var code;
    if (cs2x_hash_codes === null || (typeof value !== "object" && typeof value !== "function")) return 0;
    code = cs2x_hash_codes.get(value);
    if (code === undefined)
    {
        cs2x_hash_count = (cs2x_hash_count + 1) | 0;
        code = Math.imul(cs2x_hash_count, 2654435761 | 0) | 0;
        cs2x_hash_codes.set(value, code);
    }
    return code;
}

/* Marks an array or a delegate with its C# type, in a program that tests for such types. */
function cs2x_tag(value, name)
{
    value.$t = name;
    return value;
}

/* "is" and "as" for an array type or a delegate type. */
function cs2x_has_tag(value, name)
{
    return value !== null && value.$t === name;
}

/* ---- Arrays ------------------------------------------------------------------------------- */

/*
 * An array of numbers is the typed array of its element type. Every other array is a
 * JavaScript array, created with all its elements: references start as null, structs as a
 * zeroed value each.
 *
 * An array of long or ulong is an Int32Array with two numbers for each element, the low half
 * at 2 * index and the high half after it. Its "length" is therefore twice the number of
 * elements, and it carries $w (1 for long, 2 for ulong) so that code which does not know the
 * element type can tell it from an int[].
 */
function cs2x_array_new_wide(length, kind)
{
    var result = new Int32Array(length * 2);
    result.$w = kind;
    return result;
}

/* An array of long or ulong from the halves of its elements. */
function cs2x_array_wide(halves, kind)
{
    var result = new Int32Array(halves);
    result.$w = kind;
    return result;
}

/* Array.Length of an array whose element type is not known where it is asked for. */
function cs2x_array_length(array)
{
    return array.$w === undefined ? array.length : array.length >> 1;
}

function cs2x_array_new(length)
{
    var result = new Array(length), i;
    for (i = 0; i < length; i++) result[i] = null;
    return result;
}

function cs2x_array_new_struct(length, type)
{
    var result = new Array(length), i;
    for (i = 0; i < length; i++) result[i] = new type();
    return result;
}

/*
 * Array.Resize. An array of numbers is a typed array, which has a fixed size: the resized one is
 * a new typed array of the same kind with the elements that stay. Every other array is a
 * JavaScript array and is resized in place: "length" takes elements off its end, and the new
 * elements of one that grows are those of an array made for them (null, or a struct each).
 */
function cs2x_array_is_typed(array)
{
    return ArrayBuffer.isView(array);
}

function cs2x_array_resize_typed(array, length)
{
    var result;
    if (array.$w !== undefined) length *= 2;
    result = new array.constructor(length);
    if (array.$w !== undefined) result.$w = array.$w;
    /* The name of the array type, which a build with --cast-checks gives every array. */
    if (array.$t !== undefined) result.$t = array.$t;
    result.set(length < array.length ? array.subarray(0, length) : array);
    return result;
}

function cs2x_array_truncate(array, length)
{
    array.length = length;
}

function cs2x_array_append(array, added)
{
    var i, length = added.length;
    for (i = 0; i < length; i++) array.push(added[i]);
}

/* "is System.Array". */
function cs2x_is_array(value)
{
    return Array.isArray(value) || (value !== null && typeof value === "object" && ArrayBuffer.isView(value));
}

/* Array.Copy: elements between two arrays of the same element type. The ranges may overlap. */
function cs2x_array_copy(source, source_index, destination, destination_index, length)
{
    var i, first;
    if (length <= 0) return;
    if (ArrayBuffer.isView(source))
    {
        if (source.$w !== undefined)
        {
            source_index *= 2;
            destination_index *= 2;
            length *= 2;
        }
        destination.set(source_index === 0 && length === source.length ? source : source.subarray(source_index, source_index + length), destination_index);
        return;
    }
    first = source[source_index];
    if (first !== null && typeof first === "object" && typeof first.$copy === "function")
    {
        /* Structs are values: each is copied into the element that is there. */
        if (source === destination && source_index < destination_index)
        {
            for (i = length - 1; i >= 0; i--) first.$copy(destination[destination_index + i], source[source_index + i]);
        }
        else
        {
            for (i = 0; i < length; i++) first.$copy(destination[destination_index + i], source[source_index + i]);
        }
        return;
    }
    if (source === destination && source_index < destination_index)
    {
        for (i = length - 1; i >= 0; i--) destination[destination_index + i] = source[source_index + i];
    }
    else
    {
        for (i = 0; i < length; i++) destination[destination_index + i] = source[source_index + i];
    }
}

/*
 * Array.Clone: a new array of the same kind with the same elements, in the way that is fastest
 * for each kind of array (measured in node.js 24 with 16, 1000 and 100000 elements):
 *
 *   numbers     a typed array made from the typed array, which the engine copies as one block.
 *               It was faster than "slice" at every length (by 4 to 30 percent) and as fast as
 *               "set" into a new array or faster, and "slice" of a typed array is missing in
 *               Chrome before version 45 and in Safari before version 10;
 *   structs     a new value for each element, copied from the element;
 *   references  "slice", which was up to twice as fast as a loop.
 */
function cs2x_array_clone(array)
{
    var result, first, i, length;
    if (ArrayBuffer.isView(array))
    {
        result = new array.constructor(array);
        if (array.$w !== undefined) result.$w = array.$w;
    }
    else
    {
        length = array.length;
        first = length === 0 ? null : array[0];
        if (first !== null && typeof first === "object" && typeof first.$copy === "function")
        {
            result = new Array(length);
            for (i = 0; i < length; i++) result[i] = first.$copy(new first.constructor(), array[i]);
        }
        else
        {
            result = array.slice();
        }
    }
    /* The name of the array type, which a build with --cast-checks gives every array. */
    if (array.$t !== undefined) result.$t = array.$t;
    return result;
}

/* ---- Clock -------------------------------------------------------------------------------- */

/*
 * Stopwatch counts in ticks of 100 nanoseconds. The clock is the finest one the engine has that
 * only goes forward, chosen here once:
 *
 *   1  performance.now(): a browser, and node.js from version 16 on (milliseconds with a fraction);
 *   2  process.hrtime() of an older node.js (seconds and nanoseconds);
 *   0  Date.now(), the time of day in milliseconds, which can be set back.
 */
var cs2x_clock = typeof performance === "object" && performance !== null && typeof performance.now === "function" ? 1 : cs2x_node && typeof process.hrtime === "function" ? 2 : 0;

/* The result is a long: its low half, and the high half in cs2x_hi. */
function cs2x_stopwatch_timestamp()
{
    var ticks, time;
    if (cs2x_clock === 1)
    {
        ticks = Math.floor(performance.now() * 10000);
    }
    else if (cs2x_clock === 2)
    {
        time = process.hrtime();
        ticks = time[0] * 10000000 + Math.floor(time[1] / 100);
    }
    else
    {
        ticks = Date.now() * 10000;
    }
    cs2x_hi = Math.floor(ticks / 4294967296) | 0;
    return ticks | 0;
}

function cs2x_stopwatch_is_fine()
{
    return cs2x_clock !== 0;
}

/* ---- Processors --------------------------------------------------------------------------- */

/* Environment.ProcessorCount, found the first time it is asked for. 0: not asked yet. */
var cs2x_processors = 0;

function cs2x_processor_count()
{
    var os, count = 0;
    if (cs2x_processors !== 0) return cs2x_processors;
    if (cs2x_node)
    {
        os = typeof require === "function" ? require("os") : typeof process.getBuiltinModule === "function" ? process.getBuiltinModule("os") : null;
        if (os !== null) count = typeof os.availableParallelism === "function" ? os.availableParallelism() : os.cpus().length;
    }
    else if (typeof navigator === "object" && navigator !== null)
    {
        count = navigator.hardwareConcurrency;
    }
    cs2x_processors = typeof count === "number" && count >= 1 ? count | 0 : 1;
    return cs2x_processors;
}

/* ---- Routines that validate their arguments ------------------------------------------------ */

/*
 * What the core library calls instead of the plain routine in a build with --argument-checks
 * (and --bounds-checks, for the character of a string). A failed check raises the C# exception
 * through a function the program defines in such a build: cs2x_throw_index_out_of_range,
 * cs2x_throw_null_reference, cs2x_throw_invalid_cast. A build without the option calls none of
 * these, and has none of those functions.
 */

/* text[index] with --bounds-checks. */
function cs2x_string_get_char(text, index)
{
    if (index < 0 || index >= text.length) cs2x_throw_index_out_of_range();
    return text.charCodeAt(index);
}

function cs2x_string_substring(text, start, length)
{
    if (start < 0 || length < 0 || start > text.length - length)
    {
        cs2x_argument_check_failed();
        cs2x_throw_index_out_of_range();
    }
    return text.substr(start, length);
}

function cs2x_string_from_chars_checked(chars, start, length)
{
    if (chars === null)
    {
        cs2x_argument_check_failed();
        cs2x_throw_null_reference();
    }
    if (start < 0 || length < 0 || start > chars.length - length)
    {
        cs2x_argument_check_failed();
        cs2x_throw_index_out_of_range();
    }
    return cs2x_string_from_chars(chars, start, length);
}

function cs2x_string_from_char_checked(value, count)
{
    if (count < 0)
    {
        cs2x_argument_check_failed();
        cs2x_throw_index_out_of_range();
    }
    return cs2x_string_from_char(value, count);
}

function cs2x_array_copy_checked(source, source_index, destination, destination_index, length)
{
    if (source === null || destination === null)
    {
        cs2x_argument_check_failed();
        cs2x_throw_null_reference();
    }
    /* Arrays of numbers of different types are different kinds of typed array, or differ in $w. */
    if (source.constructor !== destination.constructor || source.$w !== destination.$w)
    {
        cs2x_argument_check_failed();
        cs2x_throw_invalid_cast();
    }
    if (length < 0 || source_index < 0 || destination_index < 0
        || source_index > cs2x_array_length(source) - length || destination_index > cs2x_array_length(destination) - length)
    {
        cs2x_argument_check_failed();
        cs2x_throw_index_out_of_range();
    }
    cs2x_array_copy(source, source_index, destination, destination_index, length);
}

/* ---- Garbage collector -------------------------------------------------------------------- */

/*
 * The collector is the one of the JavaScript engine: it cannot be told to run and it reports
 * nothing. A method of GC that returns nothing does nothing, and one that returns a value
 * returns the default of its type. None throws. A debug build says so once for each method.
 */
var cs2x_gc_warned = {};

function cs2x_gc_warn(method, what)
{
    if (cs2x_gc_warned[method] !== true)
    {
        cs2x_gc_warned[method] = true;
        cs2x_console_error_write_line("CS2X: warning: GC." + method + " " + what);
    }
}

function cs2x_gc_collect()
{
    if (cs2x_debug) cs2x_gc_warn("Collect()", "does nothing on the JavaScript target: the collector of the JavaScript engine cannot be told to run.");
}

/* The result is a long: its low half, and the high half in cs2x_hi. */
function cs2x_gc_get_total_memory(force_full_collection)
{
    if (cs2x_debug) cs2x_gc_warn("GetTotalMemory()", "returns 0 on the JavaScript target: a JavaScript engine does not say how much memory is in use.");
    cs2x_hi = 0;
    return 0;
}

function cs2x_gc_collection_count(generation)
{
    if (cs2x_debug) cs2x_gc_warn("CollectionCount()", "returns 0 on the JavaScript target: a JavaScript engine does not say when it collects.");
    return 0;
}
/* ---- Other -------------------------------------------------------------------------------- */

/* CS2X.ArgumentChecks.Failed: the place the tests of CS2X look for. Nothing to do here. */
function cs2x_argument_check_failed()
{
}

/* The seed of "new Random()": different in every run and for every call. */
var cs2x_random_calls = 0;

function cs2x_random_seed()
{
    var seed = (Date.now() / 1000) | 0;
    seed = (Math.imul(seed, 31) + ((Math.random() * 4294967296) | 0)) | 0;
    cs2x_random_calls = (cs2x_random_calls + 1) | 0;
    return (Math.imul(seed, 31) + cs2x_random_calls) | 0;
}
