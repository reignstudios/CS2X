' A host in BrightScript that runs a program which was written as a library and does nothing
' else: the Main of a channel that has the file of the library next to this one. It writes
' what CS2X_Main returned the way a program that a test starts writes its exit code
' (cs2x_runtime.brs), so that such a library can be held to what the program prints as a
' channel.
sub Main(args as dynamic)
    code = CS2X_Main(invalid)
    print Chr(31); "exit="; code.ToStr()
end sub
