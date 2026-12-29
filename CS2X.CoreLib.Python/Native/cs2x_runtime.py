# The Python runtime of CS2X.CoreLib.Python: what the natives of the core library name, and what
# starts and ends a program. The emitter copies this file into the program, after a line that
# sets cs2x_debug and before the code of the program.
#
# A line that is "# [python2]", "# [python3]" or "# [both]" says which platform the lines that
# follow are for: the emitter keeps those of the platform it builds for, so a program carries
# one of the two forms and never tests the version while it runs. Everything else is written
# in what Python 2.7 and Python 3 both read.
#
# Names: everything here begins with cs2x_. No name of a program does.

# [both]
import functools
import gc
import math
import os
import struct
import sys
import time

# ---- Text ------------------------------------------------------------------------------------
#
# A string is the text type of Python: unicode on Python 2.7, str on Python 3. A char is a
# number from 0 to 65535, and a string is a sequence of UTF-16 code units as in .NET: Python 3
# keeps a character above U+FFFF as its two surrogates (it allows them in a string), and so does
# a Python 2.7 that stores UTF-16 (the one for Windows).

# [python2]
cs2x_text = unicode
cs2x_chr = unichr
cs2x_range = xrange

def cs2x_encode(text):
    return text.encode("utf-8")

def cs2x_arguments():
    encoding = sys.getfilesystemencoding() or "utf-8"
    return [argument.decode(encoding, "replace") for argument in sys.argv[1:]]

def cs2x_library_arguments(arguments):
    # The arguments a host gives CS2X_Main, as the texts Main gets: a str of Python 2 is read as UTF-8.
    if arguments is None:
        return []
    return [argument if isinstance(argument, unicode) else argument.decode("utf-8", "replace") for argument in arguments]

# [python3]
cs2x_text = str
cs2x_chr = chr
cs2x_range = range

def cs2x_encode(text):
    try:
        return text.encode("utf-8")
    except UnicodeEncodeError:
        # Surrogates: a pair is one character in UTF-8, and one alone is U+FFFD, as in .NET.
        return text.encode("utf-16-le", "surrogatepass").decode("utf-16-le", "replace").encode("utf-8")

def cs2x_library_arguments(arguments):
    # The arguments a host gives CS2X_Main, as the texts Main gets.
    result = []
    for argument in arguments or ():
        # A character above U+FFFF as its two surrogates.
        units = argument.encode("utf-16-le", "surrogatepass")
        if len(units) != 2 * len(argument):
            argument = u"".join(map(chr, struct.unpack("<%dH" % (len(units) // 2), units)))
        result.append(argument)
    return result

def cs2x_arguments():
    return cs2x_library_arguments(sys.argv[1:])

# [both]
def cs2x_string_from_chars(chars, start, length):
    return u"".join(map(cs2x_chr, chars[start:start + length]))

def cs2x_string_get_char(text, index):
    if index < 0 or index >= len(text):
        cs2x_throw_index_out_of_range()
    return ord(text[index])

def cs2x_string_substring_checked(text, start, length):
    if start < 0 or length < 0 or start > len(text) - length:
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    return text[start:start + length]

def cs2x_string_from_chars_checked(chars, start, length):
    if chars is None:
        cs2x_argument_check_failed()
        cs2x_throw_null_reference()
    if start < 0 or length < 0 or start > len(chars) - length:
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    return cs2x_string_from_chars(chars, start, length)

def cs2x_string_from_char_checked(value, count):
    if count < 0:
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    return cs2x_chr(value) * count

# ---- Console ---------------------------------------------------------------------------------
#
# Output is UTF-8 bytes on both versions: the text layer of Python 2 fails on anything outside
# ASCII when the output is not a console. What is written is kept and handed over in large
# pieces, or line by line when the output is a console.

# [python2]
if sys.platform == "win32":
    import msvcrt
    msvcrt.setmode(sys.stdout.fileno(), os.O_BINARY)
    msvcrt.setmode(sys.stderr.fileno(), os.O_BINARY)
cs2x_stdout = sys.stdout
cs2x_stderr = sys.stderr

# [python3]
cs2x_stdout = sys.stdout.buffer
cs2x_stderr = sys.stderr.buffer

# [both]
cs2x_out = []
cs2x_out_lines = sys.stdout.isatty()

def cs2x_console_flush():
    count = len(cs2x_out)
    if count:
        data = cs2x_encode(u"".join(cs2x_out[:count]))
        del cs2x_out[:count]
        cs2x_stdout.write(data)
        cs2x_stdout.flush()

def cs2x_console_write(text):
    if text is not None:
        cs2x_out.append(text)
        if len(cs2x_out) >= 512:
            cs2x_console_flush()

def cs2x_console_write_line(text):
    if text is not None:
        cs2x_out.append(text)
    cs2x_out.append(u"\n")
    if cs2x_out_lines or len(cs2x_out) >= 512:
        cs2x_console_flush()

def cs2x_console_error_write_line(text):
    cs2x_console_flush()
    cs2x_stderr.write(cs2x_encode(u"\n" if text is None else text + u"\n"))
    cs2x_stderr.flush()

# ---- Numbers ---------------------------------------------------------------------------------

cs2x_nan = float("nan")
cs2x_sqrt = math.sqrt
cs2x_pow = math.pow
cs2x_sin = math.sin
cs2x_cos = math.cos
cs2x_fmod = math.fmod

# Math.Floor and Math.Ceiling give a double. Python 2 does; Python 3 gives an integer, and has
# none for infinity and NaN, which are their own floor and ceiling.

# [python2]
cs2x_floor = math.floor
cs2x_ceil = math.ceil

# [python3]
def cs2x_floor(value):
    try:
        return float(math.floor(value))
    except (OverflowError, ValueError):
        return value

def cs2x_ceil(value):
    try:
        return float(math.ceil(value))
    except (OverflowError, ValueError):
        return value

# [both]
def cs2x_single(value):
    # The value rounded to single precision. One that is too large for it is an infinity.
    try:
        return struct.unpack("<f", struct.pack("<f", value))[0]
    except OverflowError:
        return 1e999 if value > 0.0 else -1e999

# The bits of a float and of a double as an integer, and the number that has such bits
# (CS2X.FloatBits: the operators on the bits of a vector of float or double elements).
def cs2x_single_bits(value):
    # A float of Python is a double: one that is too large for single precision is an infinity.
    try:
        return struct.unpack("<i", struct.pack("<f", value))[0]
    except OverflowError:
        return 0x7F800000 if value > 0.0 else -0x800000

def cs2x_bits_to_single(bits):
    return struct.unpack("<f", struct.pack("<i", bits))[0]

def cs2x_double_bits(value):
    return struct.unpack("<q", struct.pack("<d", value))[0]

def cs2x_bits_to_double(bits):
    return struct.unpack("<d", struct.pack("<q", bits))[0]

def cs2x_real_to_string(value, single):
    # Double.ToString and Single.ToString of .NET: the shortest digits that give the number
    # back, in scientific notation when the exponent is large or very small.
    if value != value:
        return u"NaN"
    if single:
        value = cs2x_single(value)
    if value == 1e999:
        return u"\u221e"
    if value == -1e999:
        return u"-\u221e"
    if value == 0.0:
        return u"-0" if math.copysign(1.0, value) < 0.0 else u"0"
    text = ""
    if single:
        for precision in cs2x_range(1, 10):
            text = "%.*e" % (precision - 1, value)
            if cs2x_single(float(text)) == value:
                break
    else:
        # repr is the shortest text that gives the double back, on both versions.
        shortest = repr(abs(value))
        mark = shortest.find("e")
        if mark >= 0:
            shortest = shortest[:mark]
        count = len(shortest.replace(".", "").strip("0"))
        text = "%.*e" % (max(count, 1) - 1, value)
    negative = text[0] == "-"
    mark = text.find("e")
    digits = text[1 if negative else 0:mark].replace(".", "").rstrip("0")
    if not digits:
        digits = "0"
    exponent = int(text[mark + 1:])
    count = len(digits)
    scale = exponent + 1
    result = "-" if negative else ""
    if scale > max(count, 7 if single else 15) or scale < -3:
        result += digits[0]
        if count > 1:
            result += "." + digits[1:]
        result += "E" + ("-" if exponent < 0 else "+") + ("%02d" % abs(exponent))
    elif scale <= 0:
        result += "0." + "0" * -scale + digits
    elif scale >= count:
        result += digits + "0" * (scale - count)
    else:
        result += digits[:scale] + "." + digits[scale:]
    return cs2x_text(result)

def cs2x_double_to_string(value):
    return cs2x_real_to_string(value, False)

def cs2x_single_to_string(value):
    return cs2x_real_to_string(value, True)

cs2x_random_calls = [0]

def cs2x_random_seed():
    # The seed of "new Random()": different in every run and for every call.
    cs2x_random_calls[0] += 1
    seed = int(time.time()) * 31 + struct.unpack("<i", os.urandom(4))[0]
    seed = seed * 31 + cs2x_random_calls[0]
    return ((seed + 0x80000000) & 0xFFFFFFFF) - 0x80000000

# ---- Objects ---------------------------------------------------------------------------------
#
# A class of the program has the attribute cs2x_name, the name of its C# type. A struct also
# has cs2x_copy, which copies a value into an object of the struct.

# A delegate over a method of something that is no object of a class of the program: the
# function with its receiver.
cs2x_bind = functools.partial

def cs2x_type_name(value):
    name = getattr(value, "cs2x_name", None)
    if name is not None:
        return name
    if isinstance(value, cs2x_text):
        return u"System.String"
    if isinstance(value, list):
        return u"System.Object[]"
    if callable(value):
        return u"System.Delegate"
    return u"System.Object"

def cs2x_is(a, b):
    # The same object. Python warns about "is" where one side is written as a literal, which
    # is what C# code means when it compares a string literal as an object.
    return a is b

def cs2x_hash32(value):
    # Object.GetHashCode and String.GetHashCode: the hash of Python, in 32 bits.
    return ((hash(value) + 0x80000000) & 0xFFFFFFFF) - 0x80000000

# ---- Arrays ----------------------------------------------------------------------------------
#
# An array is a list. An element of a struct array is an object the array owns: copying
# between such arrays copies the values into the objects of the destination.

def cs2x_new_array(make, length):
    # An array of structs: every element has its object from the start.
    return [make() for index in cs2x_range(length)]

def cs2x_array_copy_plain(source, source_index, destination, destination_index, length):
    if length > 0:
        destination[destination_index:destination_index + length] = source[source_index:source_index + length]

def cs2x_array_copy_structs(source, source_index, destination, destination_index, length):
    if length <= 0:
        return
    if source is destination and source_index < destination_index:
        # The ranges overlap and the copy moves up: the last element first.
        for index in cs2x_range(length - 1, -1, -1):
            destination[destination_index + index].cs2x_copy(source[source_index + index])
    else:
        for index in cs2x_range(length):
            destination[destination_index + index].cs2x_copy(source[source_index + index])

def cs2x_array_copy(source, source_index, destination, destination_index, length):
    # Arrays whose element type is not known where the call is written: struct elements are
    # told by the attribute their class has.
    if length <= 0:
        return
    first = destination[destination_index]
    if first is not None and getattr(first, "cs2x_copy", None) is not None and type(source[source_index]) is type(first):
        cs2x_array_copy_structs(source, source_index, destination, destination_index, length)
    else:
        destination[destination_index:destination_index + length] = source[source_index:source_index + length]

# Array.Resize: a list is resized in place. The new elements of one that grows are those of a
# list made for them (zeros, None, or a struct each).

def cs2x_array_truncate(array, length):
    del array[length:]

def cs2x_array_extend(array, added):
    array.extend(added)

# Array.Clone. Where the call says what the array holds, the code has the copy itself: the slice
# of the whole list for numbers and references (measured in Python 3 and in Python 2.7: faster
# than list() for a short list, and as fast as the copy method, which only Python 3 has), and
# cs2x_array_clone_structs for structs, which get an object each. A list comprehension that
# calls a function for each element was within a tenth of map: faster in Python 3, and slower
# in Python 2.7 for a long list.

def cs2x_array_clone_structs(source, clone):
    return [clone(value) for value in source]

def cs2x_struct_clone(value):
    # A new object with the value of a struct whose type is not known here: field by field, and
    # a field that is a struct gets an object of its own.
    result = type(value)()
    for name in value.__slots__:
        field = getattr(value, name)
        setattr(result, name, cs2x_struct_clone(field) if getattr(field, "cs2x_copy", None) is not None else field)
    return result

def cs2x_array_clone(source):
    # An array whose element type is not known where the call is written, and every array of a
    # program whose arrays say what they are (objects of a class that derives from list, which
    # a slice is not). Struct elements are told by the attribute their class has.
    if len(source) > 0 and getattr(source[0], "cs2x_copy", None) is not None:
        result = [cs2x_struct_clone(value) for value in source]
    else:
        result = source[:]
    return result if type(source) is list else type(source)(result)

def cs2x_array_copy_check(source, source_index, destination, destination_index, length):
    if source is None or destination is None:
        cs2x_argument_check_failed()
        cs2x_throw_null_reference()
    if type(source) is not type(destination):
        cs2x_argument_check_failed()
        cs2x_throw_invalid_cast()
    if length < 0 or source_index < 0 or destination_index < 0 or source_index > len(source) - length or destination_index > len(destination) - length:
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()

def cs2x_array_copy_checked(source, source_index, destination, destination_index, length):
    cs2x_array_copy_check(source, source_index, destination, destination_index, length)
    cs2x_array_copy(source, source_index, destination, destination_index, length)

def cs2x_array_copy_plain_checked(source, source_index, destination, destination_index, length):
    cs2x_array_copy_check(source, source_index, destination, destination_index, length)
    cs2x_array_copy_plain(source, source_index, destination, destination_index, length)

def cs2x_array_copy_structs_checked(source, source_index, destination, destination_index, length):
    cs2x_array_copy_check(source, source_index, destination, destination_index, length)
    cs2x_array_copy_structs(source, source_index, destination, destination_index, length)

# ---- Checks ----------------------------------------------------------------------------------
#
# What the code of a build with a check option calls. cs2x_throw_... are written by the
# emitter: each raises the exception of C#.

def cs2x_argument_check_failed():
    # CS2X.ArgumentChecks.Failed: the place the tests of CS2X look for. Nothing to do here.
    pass

def cs2x_not_null(value):
    if value is None:
        cs2x_throw_null_reference()
    return value

def cs2x_load(array, index):
    if index < 0 or index >= len(array):
        cs2x_throw_index_out_of_range()
    return array[index]

def cs2x_store(array, index, value):
    if index < 0 or index >= len(array):
        cs2x_throw_index_out_of_range()
    array[index] = value

def cs2x_element(array, index):
    # The index of an element that is then read or written by the code itself.
    if index < 0 or index >= len(array):
        cs2x_throw_index_out_of_range()
    return index

def cs2x_element_nn(array, index):
    if array is None:
        cs2x_throw_null_reference()
    if index < 0 or index >= len(array):
        cs2x_throw_index_out_of_range()
    return index

def cs2x_index_nn(array, index):
    if array is None:
        cs2x_throw_null_reference()
    return index

def cs2x_new_length(length):
    if length < 0:
        cs2x_throw_overflow()
    return length

def cs2x_cast(value, kind):
    if value is not None and not isinstance(value, kind):
        cs2x_throw_invalid_cast()
    return value

def cs2x_cast_delegate(value):
    if value is not None and (not callable(value) or isinstance(value, type)):
        cs2x_throw_invalid_cast()
    return value

def cs2x_divide_check(divisor, dividend, smallest):
    # The divisor of an integer division or remainder, in a build with arithmetic checks.
    if divisor == 0:
        cs2x_throw_divide_by_zero()
    if divisor == -1 and dividend == smallest:
        cs2x_throw_overflow()
    return divisor

# ---- Garbage collector -----------------------------------------------------------------------
#
# The collector is the one of Python: reference counts, and a collector of cycles. No method of
# GC throws. One that returns a number Python cannot give returns 0, and a debug build says so
# once for each method.

cs2x_gc_warned = {}

def cs2x_gc_warn(method, what):
    if method not in cs2x_gc_warned:
        cs2x_gc_warned[method] = True
        cs2x_console_error_write_line(u"CS2X: warning: GC." + method + u" " + what)

def cs2x_gc_collect():
    gc.collect()

def cs2x_gc_get_total_memory(force_full_collection):
    if cs2x_debug:
        cs2x_gc_warn(u"GetTotalMemory()", u"returns 0 on the Python target: Python does not say how much memory is in use.")
    return 0

# [python2]
def cs2x_gc_collection_count(generation):
    if cs2x_debug:
        cs2x_gc_warn(u"CollectionCount()", u"returns 0 on Python 2.7: it does not count its collections.")
    return 0

# [python3]
def cs2x_gc_collection_count(generation):
    # As in .NET, a collection of a generation is also one of the younger generations.
    statistics = gc.get_stats()
    if generation < 0 or generation >= len(statistics):
        return 0
    count = 0
    for index in range(generation, len(statistics)):
        count += statistics[index]["collections"]
    return count & 0x7FFFFFFF

# [both]
# ---- Clock -----------------------------------------------------------------------------------
#
# Stopwatch counts in ticks of 100 nanoseconds, from the clock of Python that only goes forward
# and counts finest. Python 3 has it as time.perf_counter(). Python 2.7 has it on Windows only,
# as time.clock(); on every other system time.clock() is the processor time of the program, so
# the clock there is time.time(), the time of day, which can be set back.

# [python2]
cs2x_clock = time.clock if sys.platform == "win32" else time.time

# [python3]
cs2x_clock = time.perf_counter

# [both]
def cs2x_stopwatch_timestamp():
    return int(cs2x_clock() * 10000000.0)

# ---- Processors ------------------------------------------------------------------------------

# [python2]
def cs2x_processor_count():
    # The module is loaded only by a program that asks: it is large, and few programs do.
    try:
        import multiprocessing
        return multiprocessing.cpu_count()
    except (ImportError, NotImplementedError):
        return 1

# [python3]
def cs2x_processor_count():
    return os.cpu_count() or 1

# [both]
# ---- Start and end ---------------------------------------------------------------------------

def cs2x_environment_exit(code):
    cs2x_console_flush()
    try:
        sys.stderr.flush()
    except Exception:
        pass
    os._exit(code if sys.platform == "win32" else code & 0xFF)

# How deep calls can nest. Python stops at 1,000 by default. A Python that uses the stack of the
# machine for a call (every Python 2, and Python 3 before 3.11) must stop before that stack is
# full, so the limit follows from the size of the stack Main gets. Windows gives a thread less
# than 256 MB.

# [python2]
cs2x_stack_size = (64 if sys.maxsize < 0x100000000 else 255) * 1024 * 1024
cs2x_recursion_limit = cs2x_stack_size // (1024 if sys.maxsize < 0x100000000 else 2048)

# [python3]
cs2x_stack_size = (64 if sys.maxsize < 0x100000000 else 255) * 1024 * 1024
if sys.version_info >= (3, 11):
    cs2x_recursion_limit = 1000000
else:
    cs2x_recursion_limit = cs2x_stack_size // (1024 if sys.maxsize < 0x100000000 else 2048)

# [both]
# The stack of a thread the program starts.
cs2x_thread_stack_size = (4 if sys.maxsize < 0x100000000 else 16) * 1024 * 1024

def cs2x_start(main):
    # Runs Main on a thread with a large stack, and ends the program with its exit code.
    import threading
    result = [1]

    def run():
        try:
            result[0] = main()
        except BaseException:
            # An error of Python itself (the use of a null reference in a build without null
            # checks): no catch clause of the program sees it, and Python reports it.
            import traceback
            cs2x_console_flush()
            traceback.print_exc()
            result[0] = 1

    # Python looks for cycles after every 700 or 2,000 new objects; that is too often for a program that makes many.
    gc.set_threshold(100000, 10, 10)
    sys.setrecursionlimit(cs2x_recursion_limit)
    threading.stack_size(cs2x_stack_size)
    thread = threading.Thread(target=run)
    thread.start()
    threading.stack_size(cs2x_thread_stack_size)
    thread.join()
    cs2x_environment_exit(result[0])

# ---- A program that is a library -------------------------------------------------------------
#
# The file of a library is a module of Python that starts nothing when it is loaded. The
# emitter writes CS2X_Main, CS2X_Shutdown and the methods the program exports at its end.

# True once the host has asked the program to end (CS2X_Shutdown), which is what
# Environment.HasShutdownStarted reads. An executable has it too, and nothing sets it there.
cs2x_shutdown = [False]

def cs2x_library_python_error():
    # An error of Python itself (the use of a null reference in a build without null checks),
    # in Main or in an exported method: no catch clause of the program sees it, and Python
    # reports it. Called while the error is being handled.
    import traceback
    cs2x_console_flush()
    traceback.print_exc()

def cs2x_library_main(main, arguments, failed):
    # CS2X_Main: what cs2x_start does for an executable, for a host that goes on when the
    # program has ended. Main runs on a thread with the stack a program has, and the thread of
    # the host waits for it. What a program needs of Python that Python has once for all its
    # threads (how deep calls can nest, how often it looks for cycles, the stack of a new
    # thread) is set while the program runs and put back when it has ended. An exception
    # nothing caught ends the program, and the host with it (failed).
    import threading
    result = [1]
    texts = cs2x_library_arguments(arguments)

    def run():
        try:
            result[0] = main(texts)
        except BaseException as error:
            failed(error)

    thresholds = gc.get_threshold()
    limit = sys.getrecursionlimit()
    gc.set_threshold(100000, 10, 10)
    sys.setrecursionlimit(max(limit, cs2x_recursion_limit))
    stack = threading.stack_size(cs2x_stack_size)
    try:
        thread = threading.Thread(target=run)
        thread.daemon = True
        thread.start()
        threading.stack_size(cs2x_thread_stack_size)
        thread.join()
    finally:
        threading.stack_size(stack)
        sys.setrecursionlimit(limit)
        gc.set_threshold(*thresholds)
    # A host goes on where a program ends: what the program printed is written out.
    cs2x_console_flush()
    return result[0]
