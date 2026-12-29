# A host in Python of the library Tests/Libraries/Portable, whose module it imports from the
# folder its first argument names: it runs the program on a thread of its own (CS2X_Main),
# calls the methods the program exports from that many threads while the program works, and
# ends it with CS2X_Shutdown. The same file is the host for Python 3 and for Python 2.7.
#
# It prints only when CS2X_Main has returned, so that what the two print is in one order.
#
# With the argument "fail" it calls a method that throws, from a thread of its own, and does
# not get the call back: the program ends Python.
#
# With the argument "early" it calls CS2X_Shutdown before CS2X_Main, which it calls on its
# first thread and without arguments: the program starts, sees that it was asked to end, and
# returns.
import sys
import threading

sys.path.insert(0, sys.argv[1])
import Portable

CALLERS = 4
CALLS = 100
LENGTH = 16
FIRST_NUMBER = 0x40000000

running = threading.Event()
result = [-1]


def started():
    # Main of the program calls it ([CS2X.Native("portable_host_started")]): from here on the exported methods may be called.
    running.set()


Portable.portable_host_started = started


def say(text):
    sys.stdout.write(text + "\n")
    sys.stdout.flush()


def expected(seed, length):
    # What portable_work returns: the values seed to seed + length - 1.
    return sum(range(seed, seed + length))


class Caller(threading.Thread):
    def __init__(self, index):
        threading.Thread.__init__(self)
        self.index = index
        self.number = 0
        self.wrong = 0

    def run(self):
        seed = (self.index + 1) * 1000
        self.number = Portable.portable_thread()
        if self.number < FIRST_NUMBER:
            self.wrong += 1
        if not Portable.portable_background():
            self.wrong += 1
        if Portable.portable_calls() != 0:
            self.wrong += 1
        for i in range(CALLS):
            if Portable.portable_work(seed + i, LENGTH) != expected(seed + i, LENGTH):
                self.wrong += 1
            if Portable.portable_calls() != i + 1:
                self.wrong += 1
            if Portable.portable_thread() != self.number:
                self.wrong += 1


def run_program():
    result[0] = Portable.CS2X_Main(["one", "two"])


def main():
    mode = sys.argv[2] if len(sys.argv) > 2 else ""
    if mode == "early":
        Portable.CS2X_Shutdown()
        code = Portable.CS2X_Main()
        say("host: CS2X_Main returned %d" % code)
        return 0

    say("host: starts a thread for CS2X_Main")
    program = threading.Thread(target=run_program)
    program.start()
    running.wait()

    if mode == "fail":
        thread = threading.Thread(target=Portable.portable_fail, args=(5,))
        thread.start()
        thread.join()
        say("host: STILL RUNS")
        return 3

    # The numbers of Python for the numbers of C#: a char is its number.
    numbers = 0
    if Portable.portable_add(40, 2) != 42:
        numbers += 1
    if Portable.portable_next(2) != 0 or Portable.portable_next(0) != 1:
        numbers += 1
    if Portable.portable_half(1.5, 2.5, -3, ord("C"), True) != 1.5 or Portable.portable_half(1.5, 2.5, -3, ord("C"), False) != 0:
        numbers += 1
    if Portable.portable_small(200, -5, 60000) != 60195:
        numbers += 1
    if Portable.portable_wide(0x100000005, 3) != 0x300000010 or Portable.portable_wide(-2, 1) != -1:
        numbers += 1

    # A struct is an object of its class, made by the function of the module for it. The method changes its own copy.
    point = Portable.Portable_Point_new()
    point.X = 3
    point.Y = 4
    moved = Portable.portable_move(point, 10)
    struct = moved is not point and moved.X == 13 and moved.Y == -6 and point.X == 3 and point.Y == 4

    callers = [Caller(index) for index in range(CALLERS)]
    for caller in callers:
        caller.start()
    wrong = 0
    same = 0
    for i in range(CALLERS):
        callers[i].join()
        wrong += callers[i].wrong
        for j in range(i):
            if callers[i].number == callers[j].number:
                same += 1

    first = 0
    if Portable.portable_work(7, LENGTH) != expected(7, LENGTH):
        first += 1
    if Portable.portable_calls() != 1:
        first += 1
    Portable.portable_note(1000)

    Portable.CS2X_Shutdown()
    program.join()
    say("host: CS2X_Main returned %d" % result[0])
    say("host: the numbers were " + ("right" if numbers == 0 else "WRONG"))
    say("host: its own struct was " + ("left as it was" if struct else "CHANGED"))
    say("host: %d threads called at once, %d wrong" % (CALLERS, wrong))
    say("host: every thread had a number " + ("of its own" if same == 0 else "ANOTHER THREAD HAD"))
    say("host: the first thread called, %d wrong" % first)
    return numbers + (0 if struct else 1) + wrong + same + first


sys.exit(main())
