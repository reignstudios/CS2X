' A host in BrightScript of the library Tests/Libraries/Portable: the Main of a channel that
' has the file of the library (Portable.brs) next to this one in its folder "source".
'
' A channel has one thread, so the host calls CS2X_Main and gets it back when the program has
' ended. The program calls a function of the host while it runs
' ([CS2X.Native("portable_host_started")]), and from inside that function the host calls the
' methods the program exports and asks the program to end (CS2X_Shutdown).
'
' The deep-link parameter "mode":
'
'   (none)    the calls, and what each returned.
'   early     CS2X_Shutdown before CS2X_Main, which is called without arguments.
'   fail      the host calls a method that throws and does not get the call back: the program
'             ends the channel.
sub Main(args as dynamic)
    m.mode = ""
    if type(args) = "roAssociativeArray" then
        if args.DoesExist("mode") then m.mode = args.mode
    end if
    m.called = false
    m.numbers = 0
    m.wide = false
    m.structs = false
    m.again = false
    m.calls = 0

    if m.mode = "early" then
        CS2X_Shutdown()
        code = CS2X_Main(invalid)
        print "host: CS2X_Main returned " + code.ToStr()
        if m.called then
            print "host: its function was called"
        else
            print "host: its function was NOT CALLED"
        end if
        return
    end if

    print "host: calls CS2X_Main"
    code = CS2X_Main(["one", "two"])
    print "host: CS2X_Main returned " + code.ToStr()
    print "host: the numbers were " + host_word(m.numbers = 0, "right", "WRONG")
    print "host: the 64-bit numbers were " + host_word(m.wide, "right", "WRONG")
    print "host: its own structs were " + host_word(m.structs, "left as they were", "CHANGED")
    print "host: the function it ran again was " + host_word(m.again, "right", "WRONG")
    print "host: 16 calls from inside Main, " + m.calls.ToStr() + " wrong"
end sub

function host_word(yes as boolean, first as string, second as string) as string
    if yes then return first
    return second
end function

' What portable_work returns: the values seed to seed + length - 1.
function host_expected(seed as integer, length as integer) as integer
    sum = 0
    for i = 0 to length - 1
        sum = sum + seed + i
    end for
    return sum
end function

' Main of the program calls it: the one place the exported methods can be called from.
sub portable_host_started()
    g = GetGlobalAA()
    g.called = true
    if g.mode = "early" then return
    if g.mode = "fail" then
        portable_fail(5)
        print "host: THE CALL CAME BACK"
        return
    end if

    ' The numbers of BrightScript for the numbers of C#: a char is its number.
    numbers = 0
    if portable_add(40, 2) <> 42 then numbers = numbers + 1
    if portable_next(2) <> 0 then numbers = numbers + 1
    if portable_next(0) <> 1 then numbers = numbers + 1
    if portable_half(1.5, 2.5, -3, Asc("C"), true) <> 1.5 then numbers = numbers + 1
    if portable_half(1.5, 2.5, -3, Asc("C"), false) <> 0 then numbers = numbers + 1
    if portable_small(200, -5, 60000) <> 60195 then numbers = numbers + 1
    g.numbers = numbers

    ' A long is a LongInteger: &h100000005 * 3 + 1 is &h300000010, and -2 * 1 + 1 is -1.
    wide = portable_wide(4294967301&, 3) = 12884901904&
    if portable_wide(-2&, 1) <> -1& then wide = false
    g.wide = wide

    ' A struct is an associative array with its fields. The method changes its own copy.
    point = {X: 3, Y: 4}
    moved = portable_move(point, 10)
    structs = moved.X = 13 and moved.Y = -6 and point.X = 3 and point.Y = 4
    stamp = {Ticks: 4294967295&, Kind: 8}
    later = portable_later(stamp, 1&)
    if later.Ticks <> 4294967296& or later.Kind <> 9 or stamp.Ticks <> 4294967295& or stamp.Kind <> 8 then structs = false
    g.structs = structs

    ' The function of the program that called the host is running: this runs it again, with other values.
    moved = portable_around({X: 100, Y: 200})
    g.again = moved.X = 203 and moved.Y = 406

    calls = 0
    for i = 0 to 15
        if portable_work(1000 + i, 16) <> host_expected(1000 + i, 16) then calls = calls + 1
        if portable_calls() <> i + 1 then calls = calls + 1
    end for
    g.calls = calls
    portable_note(1000)
    CS2X_Shutdown()
end sub
