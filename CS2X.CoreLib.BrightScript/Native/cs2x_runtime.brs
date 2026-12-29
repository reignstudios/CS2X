' The BrightScript runtime of CS2X.CoreLib.BrightScript: what the natives of the core library
' name, and what starts and ends a program. The emitter copies this file into the program,
' without its comments, before the code of the program.
'
' Names: everything here begins with cs2x_. No name of a program does.
'
' Nothing here uses "m": a function that is called from an associative array (the table of a
' class, a delegate) has that array as "m". What the runtime keeps between calls are keys of
' the global associative array, GetGlobalAA(), which begin with cs2x_ as well.
'
' Only ASCII, and a comment is a whole line: the emitter drops the lines that begin with "'".

' ---- Start and end --------------------------------------------------------------------------
'
' A Roku channel has one output (the debug console), no exit code and no command line. A
' program that "cs2x --run" or a test starts gets the deep-link parameter "cs2x". Then a line
' written to Console.Error begins with Chr(30), the exit code is written after Chr(31) when
' the program ends, and the arguments of the program are the parameters cs2x_a0, cs2x_a1 ...
' (BrightScriptRunner.cs reads all of that). On a device nothing is marked, and Main gets no
' arguments.

sub cs2x_begin(args as dynamic, debug as boolean)
    g = GetGlobalAA()
    g.cs2x_debug = debug
    g.cs2x_host = false
    g.cs2x_args = []
    g.cs2x_hashes = 0
    g.cs2x_seeds = 0
    g.cs2x_warned = {}
    g.cs2x_shutdown = false
    if type(args) = "roAssociativeArray" then
        if args.DoesExist("cs2x") then
            g.cs2x_host = true
            i = 0
            while args.DoesExist("cs2x_a" + i.ToStr())
                g.cs2x_args.Push(cs2x_decode(args["cs2x_a" + i.ToStr()]))
                i = i + 1
            end while
        end if
    end if
end sub

' An argument as the runner writes it: "x", and four hexadecimal digits for each character.
function cs2x_decode(text as string) as string
    s = ""
    i = 2
    n = Len(text)
    while i + 3 <= n
        s = s + Chr(Val(Mid(text, i, 4), 16))
        i = i + 4
    end while
    return s
end function

function cs2x_arguments() as object
    return GetGlobalAA().cs2x_args
end function

' A program that was written as a library (CS2X_Main, which the emitter writes): the arguments
' of Main are the array of strings the host gave, or none. Nothing is marked on the output, and
' the exit code is what CS2X_Main returns. The host may have asked the program to end already
' (CS2X_Shutdown), which this keeps.
sub cs2x_library_begin(args as dynamic, debug as boolean)
    g = GetGlobalAA()
    g.cs2x_debug = debug
    g.cs2x_host = false
    g.cs2x_args = []
    g.cs2x_hashes = 0
    g.cs2x_seeds = 0
    g.cs2x_warned = {}
    if g.cs2x_shutdown = invalid then g.cs2x_shutdown = false
    if type(args) = "roArray" then
        for each text in args
            g.cs2x_args.Push(text)
        end for
    end if
end sub

' Environment.HasShutdownStarted: true once the host of a library has called CS2X_Shutdown.
function cs2x_shutdown_started() as boolean
    return GetGlobalAA().cs2x_shutdown
end function

sub cs2x_end(code as integer)
    if GetGlobalAA().cs2x_host then
        print Chr(31); "exit="; code.ToStr()
    end if
end sub

sub cs2x_environment_exit(code as integer)
    cs2x_end(code)
    end
end sub

' Thread.Sleep and Thread.Yield: the program has one thread, which waits. A program with the
' thread runtime has the two of cs2x_threads.brs instead of these.
sub cs2x_thread_sleep(milliseconds as integer)
    if milliseconds > 0 then Sleep(milliseconds)
end sub

function cs2x_thread_yield() as boolean
    return false
end function

' ---- Console --------------------------------------------------------------------------------

sub cs2x_console_write(text as dynamic)
    if text <> invalid then
        print text;
    end if
end sub

sub cs2x_console_write_line(text as dynamic)
    if text = invalid then
        print ""
    else
        print text
    end if
end sub

sub cs2x_console_error_write_line(text as dynamic)
    if text = invalid then text = ""
    if GetGlobalAA().cs2x_host then
        print Chr(30); text.Replace(Chr(10), Chr(10) + Chr(30))
    else
        print text
    end if
end sub

' ---- Text -----------------------------------------------------------------------------------
'
' A string is the String of BrightScript, and a char is an Integer: the number of a character.

function cs2x_str(text as dynamic) as string
    if text = invalid then return ""
    return text
end function

' Two surrogates that follow each other are one character: BrightScript has no half of one.
function cs2x_string_from_chars(chars as object, start as integer, length as integer) as string
    s = ""
    i = start
    last = start + length
    while i < last
        c = chars[i]
        if c >= &hD800 and c <= &hDBFF and i + 1 < last then
            d = chars[i + 1]
            if d >= &hDC00 and d <= &hDFFF then
                c = &h10000 + ((c - &hD800) * 1024) + (d - &hDC00)
                i = i + 1
            end if
        end if
        s = s + Chr(c)
        i = i + 1
    end while
    return s
end function

function cs2x_string_from_char(c as integer, count as integer) as string
    return String(count, Chr(c))
end function

function cs2x_string_to_chars(text as string) as object
    n = Len(text)
    a = CreateObject("roArray", n, true)
    for i = 1 to n
        a.Push(Asc(Mid(text, i, 1)))
    end for
    return a
end function

function cs2x_string_hash(text as string) as integer
    bytes = CreateObject("roByteArray")
    bytes.FromAsciiString(text)
    return cs2x_i32(bytes.GetCRC32())
end function

function cs2x_string_get_char(text as dynamic, index as integer) as integer
    if index < 0 or index >= Len(text) then cs2x_throw_index_out_of_range()
    return Asc(Mid(text, index + 1, 1))
end function

function cs2x_string_substring_checked(text as dynamic, start as integer, length as integer) as string
    if start < 0 or length < 0 or start > Len(text) - length then
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    end if
    return Mid(text, start + 1, length)
end function

function cs2x_string_from_chars_checked(chars as dynamic, start as integer, length as integer) as string
    if chars = invalid then
        cs2x_argument_check_failed()
        cs2x_throw_null_reference()
    end if
    if start < 0 or length < 0 or start > chars.Count() - length then
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    end if
    return cs2x_string_from_chars(chars, start, length)
end function

function cs2x_string_from_char_checked(c as integer, count as integer) as string
    if count < 0 then
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    end if
    return String(count, Chr(c))
end function

' ---- Numbers --------------------------------------------------------------------------------
'
' A function that says what kind of number it takes and returns makes BrightScript convert:
' that is how a number gets from one kind into another where no operator does it.

' The low 32 bits of a LongInteger, as an Integer: a cast of C# to int.
function cs2x_i32(value as longinteger) as integer
    return ((value + &h80000000&) and &hFFFFFFFF&) - &h80000000&
end function

' A Float or a Double without its fraction, as a LongInteger: a cast of C# to long.
function cs2x_i64(value as double) as longinteger
    return value
end function

' A Double as the nearest Float: a cast of C# to float.
function cs2x_f32(value as float) as float
    return value
end function

' "<<", ">>" and ">>>" of a LongInteger: the shifts of BrightScript are for 32 bits.
function cs2x_shl64(value as longinteger, count as integer) as longinteger
    count = count and 63
    while count > 30
        value = value * 1073741824&
        count = count - 30
    end while
    return value * (1 << count)
end function

function cs2x_shru64(value as longinteger, count as integer) as longinteger
    count = count and 63
    if count = 0 then return value
    if value < 0 then
        value = ((value and &h7FFFFFFFFFFFFFFF&) \ 2) or &h4000000000000000&
        count = count - 1
    end if
    while count > 30
        value = value \ 1073741824&
        count = count - 30
    end while
    return value \ (1 << count)
end function

function cs2x_shr64(value as longinteger, count as integer) as longinteger
    if value >= 0 then return cs2x_shru64(value, count)
    return not cs2x_shru64(not value, count)
end function

function cs2x_infinity() as double
    return 1.0D+308 * 10#
end function

function cs2x_nan() as double
    infinity = 1.0D+308 * 10#
    return infinity - infinity
end function

' A Double without its fraction. Fix() of BrightScript gives an Integer, which is too small.
function cs2x_trunc(value as double) as double
    if value - value <> 0 then return value
    if value >= 9007199254740992# or value <= -9007199254740992# then return value
    return cs2x_i64(value) + 0#
end function

function cs2x_floor(value as double) as double
    whole = cs2x_trunc(value)
    if whole > value then return whole - 1#
    return whole
end function

function cs2x_ceil(value as double) as double
    whole = cs2x_trunc(value)
    if whole < value then return whole + 1#
    return whole
end function

' "%" of C# on floating point numbers: the sign of the result is the sign of the left side.
function cs2x_fmod(left as double, right as double) as double
    if right - right <> 0 then
        if right <> right then return right
        if left - left <> 0 then return cs2x_nan()
        return left
    end if
    return left - (right * cs2x_trunc(left / right))
end function

function cs2x_fmod32(left as float, right as float) as float
    return cs2x_fmod(left, right)
end function

' The seed of "new Random()": different in every run and for every call.
function cs2x_random_seed() as integer
    g = GetGlobalAA()
    g.cs2x_seeds = g.cs2x_seeds + 1
    seed& = CreateObject("roDateTime").AsSeconds()
    seed& = (seed& * 31) + Rnd(2147483647)
    seed& = (seed& * 31) + g.cs2x_seeds
    return cs2x_i32(seed&)
end function

' ---- Clock ----------------------------------------------------------------------------------
'
' Stopwatch counts in milliseconds: a roTimespan that is made the first time the clock is read
' and kept. TotalMilliseconds is a 32-bit integer, so the count starts over after 24.8 days.
' (TotalMicroseconds is finer, but its 32-bit integer starts over after 35 minutes, and the
' functions that give a 64-bit integer are those of Roku OS 15.3.)
function cs2x_stopwatch_timestamp() as longinteger
    g = GetGlobalAA()
    if g.cs2x_clock = invalid then g.cs2x_clock = CreateObject("roTimespan")
    count& = g.cs2x_clock.TotalMilliseconds()
    return count&
end function

' ---- Objects --------------------------------------------------------------------------------
'
' An object of a class is an associative array with the key "vt": the table of its class,
' which has the name of the class ("cs2x_name") and a key for the class and for each class it
' derives from. A delegate is an associative array without "vt": the function ("f") and what
' it is called with ("t"). A string is a String and an array is a roArray.

function cs2x_is_string(value as dynamic) as boolean
    kind = type(value)
    return kind = "String" or kind = "roString"
end function

function cs2x_is_array(value as dynamic) as boolean
    return type(value) = "roArray"
end function

function cs2x_is_delegate(value as dynamic) as boolean
    if type(value) <> "roAssociativeArray" then return false
    return not value.DoesExist("vt")
end function

' "is" for a class: any value, also one that is no object of a class.
function cs2x_is(value as dynamic, key as string) as boolean
    if type(value) <> "roAssociativeArray" then return false
    table = value.vt
    if table = invalid then return false
    return table.DoesExist(key)
end function

' "is" for a class where the value is known to be an object of a class, or null.
function cs2x_is_object(value as dynamic, key as string) as boolean
    if value = invalid then return false
    return value.vt.DoesExist(key)
end function

function cs2x_as(value as dynamic, key as string) as dynamic
    if cs2x_is(value, key) then return value
    return invalid
end function

function cs2x_as_string(value as dynamic) as dynamic
    if cs2x_is_string(value) then return value
    return invalid
end function

function cs2x_as_array(value as dynamic) as dynamic
    if type(value) = "roArray" then return value
    return invalid
end function

function cs2x_as_delegate(value as dynamic) as dynamic
    if cs2x_is_delegate(value) then return value
    return invalid
end function

function cs2x_type_name(value as dynamic) as string
    kind = type(value)
    if kind = "roAssociativeArray" then
        if value.DoesExist("vt") then return value.vt.cs2x_name
        return "System.Delegate"
    end if
    if kind = "String" or kind = "roString" then return "System.String"
    if kind = "roArray" then return "System.Object[]"
    return "System.Object"
end function

' Whether two references are one object. BrightScript has no operator for that: one of the two
' gets a key, and the other one has it or not.
function cs2x_same_object(a as dynamic, b as dynamic) as boolean
    if a = invalid then return b = invalid
    if b = invalid then return false
    a.cs2x_mark = true
    same = b.DoesExist("cs2x_mark")
    a.Delete("cs2x_mark")
    return same
end function

function cs2x_same_string(a as dynamic, b as dynamic) as boolean
    return a = b
end function

' The same for any two values: objects, strings (which are equal when their text is), arrays
' (one array is longer when the other one is), delegates.
function cs2x_same(a as dynamic, b as dynamic) as boolean
    if a = invalid then return b = invalid
    if b = invalid then return false
    kind = type(a)
    other = type(b)
    if kind = "roString" then kind = "String"
    if other = "roString" then other = "String"
    if kind <> other then return false
    if kind = "roAssociativeArray" then
        a.cs2x_mark = true
        same = b.DoesExist("cs2x_mark")
        a.Delete("cs2x_mark")
        return same
    end if
    if kind = "roArray" then
        count = b.Count()
        a.Push(invalid)
        same = b.Count() <> count
        a.Pop()
        return same
    end if
    return a = b
end function

' Delegates are equal when they call the same function with the same object.
function cs2x_delegate_eq(a as dynamic, b as dynamic) as boolean
    if a = invalid then return b = invalid
    if not cs2x_is_delegate(b) then return false
    if a.f = b.f then return cs2x_same(a.t, b.t)
    return false
end function

' Object.GetHashCode: a number an object gets the first time it is asked for one. An array
' cannot keep one, and has 0.
function cs2x_object_hash(value as dynamic) as integer
    if type(value) <> "roAssociativeArray" then return 0
    hash = value.cs2x_hash
    if hash = invalid then
        g = GetGlobalAA()
        hash = g.cs2x_hashes + 1
        g.cs2x_hashes = hash
        value.cs2x_hash = hash
    end if
    return hash
end function

' ---- Arrays ---------------------------------------------------------------------------------
'
' An array is a roArray, which is as long as what was stored into it. A new array of C# has
' its length from the start: every element is stored once, with the zero of its type, or with
' a new object where the elements are structs (an element of a struct array is an object the
' array owns).

function cs2x_array(length as integer, zero as dynamic) as object
    a = CreateObject("roArray", length, true)
    if zero = invalid then
        if length > 0 then a[length - 1] = invalid
    else
        for i = 1 to length
            a.Push(zero)
        end for
    end if
    return a
end function

function cs2x_array_of(length as integer, make as function) as object
    a = CreateObject("roArray", length, true)
    for i = 1 to length
        a.Push(make())
    end for
    return a
end function

' List<T>.Insert: a roArray has no function that puts an element between two others.
sub cs2x_array_insert(a as object, index as integer, value as dynamic)
    i = a.Count()
    a.Push(value)
    while i > index
        a[i] = a[i - 1]
        i = i - 1
    end while
    a[index] = value
end sub

' Array.Copy. The ranges may overlap: a copy that moves up copies the last element first.
sub cs2x_array_copy_plain(source as object, sourceIndex as integer, destination as object, destinationIndex as integer, length as integer)
    if sourceIndex < destinationIndex then
        for i = length - 1 to 0 step -1
            destination[destinationIndex + i] = source[sourceIndex + i]
        end for
    else
        for i = 0 to length - 1
            destination[destinationIndex + i] = source[sourceIndex + i]
        end for
    end if
end sub

' Elements of a struct type are copied into the objects of the destination, by the function
' that copies one.
sub cs2x_array_copy_structs(source as object, sourceIndex as integer, destination as object, destinationIndex as integer, length as integer, copy as function)
    if sourceIndex < destinationIndex then
        for i = length - 1 to 0 step -1
            copy(destination[destinationIndex + i], source[sourceIndex + i])
        end for
    else
        for i = 0 to length - 1
            copy(destination[destinationIndex + i], source[sourceIndex + i])
        end for
    end if
end sub

' Array.Copy where the code that calls it does not say what the arrays are arrays of (they are
' of the type Array). A struct is an associative array without a table of a class, and its
' function is not a function of BrightScript (a delegate is one that has "f"); an array of
' structs has nothing else in it, so its first element says what the array is.
function cs2x_is_struct(value as dynamic) as boolean
    if type(value) <> "roAssociativeArray" then return false
    if value.vt <> invalid then return false
    return type(value.f) <> "Function"
end function

function cs2x_struct_clone(value as object) as object
    made = {}
    for each key in value
        field = value[key]
        if cs2x_is_struct(field) then
            made[key] = cs2x_struct_clone(field)
        else
            made[key] = field
        end if
    end for
    return made
end function

sub cs2x_array_copy(source as object, sourceIndex as integer, destination as object, destinationIndex as integer, length as integer)
    if length <= 0 then return
    if not cs2x_is_struct(source[sourceIndex]) then
        cs2x_array_copy_plain(source, sourceIndex, destination, destinationIndex, length)
    else if sourceIndex < destinationIndex then
        for i = length - 1 to 0 step -1
            destination[destinationIndex + i] = cs2x_struct_clone(source[sourceIndex + i])
        end for
    else
        for i = 0 to length - 1
            destination[destinationIndex + i] = cs2x_struct_clone(source[sourceIndex + i])
        end for
    end if
end sub

sub cs2x_array_copy_checked(source as dynamic, sourceIndex as integer, destination as dynamic, destinationIndex as integer, length as integer)
    cs2x_array_copy_check(source, sourceIndex, destination, destinationIndex, length)
    cs2x_array_copy(source, sourceIndex, destination, destinationIndex, length)
end sub

' Array.Clone. Numbers and references are appended to a new array, which BrightScript does
' itself, in one call. (Append leaves out the elements that are invalid. Where it did, the new
' array is shorter, and the elements are stored one by one, the last one first.)
function cs2x_array_clone_plain(source as object) as object
    n = source.Count()
    made = CreateObject("roArray", n, true)
    made.Append(source)
    if made.Count() <> n then
        for i = n - 1 to 0 step -1
            made[i] = source[i]
        end for
    end if
    return made
end function

' Elements of a struct type each get a new object, by the function that makes one from a value.
function cs2x_array_clone_structs(source as object, clone as function) as object
    n = source.Count()
    made = CreateObject("roArray", n, true)
    for i = 0 to n - 1
        made[i] = clone(source[i])
    end for
    return made
end function

' Array.Clone where the code that calls it does not say what the array is an array of.
function cs2x_array_clone(source as object) as object
    if source.Count() = 0 then return []
    if not cs2x_is_struct(source[0]) then return cs2x_array_clone_plain(source)
    return cs2x_array_clone_structs(source, cs2x_struct_clone)
end function

sub cs2x_array_copy_check(source as dynamic, sourceIndex as integer, destination as dynamic, destinationIndex as integer, length as integer)
    if source = invalid or destination = invalid then
        cs2x_argument_check_failed()
        cs2x_throw_null_reference()
    end if
    if length < 0 or sourceIndex < 0 or destinationIndex < 0 or sourceIndex > source.Count() - length or destinationIndex > destination.Count() - length then
        cs2x_argument_check_failed()
        cs2x_throw_index_out_of_range()
    end if
end sub

sub cs2x_array_copy_plain_checked(source as dynamic, sourceIndex as integer, destination as dynamic, destinationIndex as integer, length as integer)
    cs2x_array_copy_check(source, sourceIndex, destination, destinationIndex, length)
    cs2x_array_copy_plain(source, sourceIndex, destination, destinationIndex, length)
end sub

sub cs2x_array_copy_structs_checked(source as dynamic, sourceIndex as integer, destination as dynamic, destinationIndex as integer, length as integer, copy as function)
    cs2x_array_copy_check(source, sourceIndex, destination, destinationIndex, length)
    cs2x_array_copy_structs(source, sourceIndex, destination, destinationIndex, length, copy)
end sub

' Array.Resize: a roArray is resized in place.
sub cs2x_array_truncate(a as object, length as integer)
    while a.Count() > length
        a.Pop()
    end while
end sub

' (Append leaves out the elements that are invalid, so the new elements are stored one by one,
' the last one first: that store gives the array its new length.)
sub cs2x_array_extend(a as object, added as object)
    n = a.Count()
    for i = added.Count() - 1 to 0 step -1
        a[n + i] = added[i]
    end for
end sub

' ---- Checks ---------------------------------------------------------------------------------
'
' What the code of a build with a check option calls. cs2x_throw_... are written by the
' emitter: each throws the exception of C#.

sub cs2x_argument_check_failed()
end sub

function cs2x_not_null(value as dynamic) as dynamic
    if value = invalid then cs2x_throw_null_reference()
    return value
end function

' The index of an element that is then read or written by the code itself.
function cs2x_element(a as object, index as integer) as integer
    if index < 0 or index >= a.Count() then cs2x_throw_index_out_of_range()
    return index
end function

' The array of an element that is then read or written by the code itself: BrightScript fails
' on an array that is invalid before it looks at the index.
function cs2x_array_at(a as dynamic, index as integer) as object
    if a = invalid then cs2x_throw_null_reference()
    if index < 0 or index >= a.Count() then cs2x_throw_index_out_of_range()
    return a
end function

function cs2x_new_length(length as integer) as integer
    if length < 0 then cs2x_throw_overflow()
    return length
end function

function cs2x_cast(value as dynamic, key as string) as dynamic
    if value <> invalid then
        if not cs2x_is(value, key) then cs2x_throw_invalid_cast()
    end if
    return value
end function

function cs2x_cast_string(value as dynamic) as dynamic
    if value <> invalid then
        if not cs2x_is_string(value) then cs2x_throw_invalid_cast()
    end if
    return value
end function

function cs2x_cast_array(value as dynamic) as dynamic
    if value <> invalid then
        if type(value) <> "roArray" then cs2x_throw_invalid_cast()
    end if
    return value
end function

function cs2x_cast_delegate(value as dynamic) as dynamic
    if value <> invalid then
        if not cs2x_is_delegate(value) then cs2x_throw_invalid_cast()
    end if
    return value
end function

' The divisor of an integer division or remainder, in a build with arithmetic checks.
function cs2x_divide_check(divisor as dynamic, dividend as dynamic, smallest as dynamic) as dynamic
    if divisor = 0 then cs2x_throw_divide_by_zero()
    if divisor = -1 then
        if dividend = smallest then cs2x_throw_overflow()
    end if
    return divisor
end function

' ---- Garbage collector ----------------------------------------------------------------------
'
' The collector is the one of BrightScript: reference counts, and a collector of objects that
' refer to themselves. No method of GC throws. One that returns a number BrightScript cannot
' give returns 0, and a debug build says so once for each method.

sub cs2x_gc_warn(method as string, what as string)
    g = GetGlobalAA()
    if g.cs2x_debug then
        if not g.cs2x_warned.DoesExist(method) then
            g.cs2x_warned[method] = true
            cs2x_console_error_write_line("CS2X: warning: GC." + method + " " + what)
        end if
    end if
end sub

sub cs2x_gc_collect()
    RunGarbageCollector()
end sub

function cs2x_gc_get_total_memory(forceFullCollection as boolean) as longinteger
    cs2x_gc_warn("GetTotalMemory()", "returns 0 on the BrightScript target: BrightScript does not say how much memory is in use.")
    return 0&
end function

function cs2x_gc_collection_count(generation as integer) as integer
    cs2x_gc_warn("CollectionCount()", "returns 0 on the BrightScript target: BrightScript does not count its collections.")
    return 0
end function
