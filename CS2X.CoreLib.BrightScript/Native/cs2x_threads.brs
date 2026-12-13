' Thread emulation for the BrightScript target: System.Threading in the BrightScript runtime.
'
' BrightScript has one thread that a program can share objects on, and no way to switch from
' one stack to another. So every thread of the program runs on that one thread, in the kind of
' emulation that needs no stack of its own for a thread ("nested"; the C target has the same
' kind for a platform without a stack switch, in its own source):
'
'   Start only queues a thread. It runs later, to its end, on top of the stack of whichever
'   thread then waits (Join, Sleep, Monitor.Wait, an event, the end of Main) or reaches a
'   yield check, which the program has in every loop and in every function that can call
'   itself. A thread that has begun and not ended is therefore always beneath the running
'   one, and can go on only after everything above it has ended.
'
'   What that cannot serve (a thread that waits for something only a thread beneath it can
'   do) is reported on Console.Error, and the program ends with exit code 70.
'
' Behaving like real threads comes before speed here, which is the opposite of the rule for
' everything else in CS2X. This file is only part of a program that uses what it has: a
' program that cannot start a thread and names nothing of this file is written exactly as if
' the file did not exist.
'
' One thread runs at a time, and it only stops running inside a function of this file. So
' nothing here is guarded.
'
' The emitter copies this file into such a program after cs2x_runtime.brs, and leaves out of
' that file the functions this one has too (cs2x_thread_sleep, cs2x_thread_yield). The
' program has two functions this file calls: cs2x_thread_statics(main), which makes the
' [ThreadStatic] fields of a thread, and cs2x_thread_main(thread), which runs a thread
' (System.Threading.Thread.Run) and ends the program for an exception nothing in it caught.
'
' Only ASCII, and a comment is a whole line.

' ---- State ----------------------------------------------------------------------------------
'
' GetGlobalAA().cs2x_th has what this file keeps: the main thread ("main"), the running one
' ("current"), the threads that have started and not ended in the order they started
' ("list"; the main thread is first), how many of them have not begun to run ("waiting"), and
' the counts below. GetGlobalAA().cs2x_ts has the [ThreadStatic] fields of the running thread.
'
' A thread is an associative array:
'
'   id            Thread.ManagedThreadId; 1 is the main thread
'   managed       the Thread object of C#, until the thread has ended
'   name          Thread.Name when the thread was started
'   background    Thread.IsBackground when the thread was started
'   state         0 not started, 1 from Start until its method has returned, 2 ended
'   begun         true once it runs
'   beneath       the thread whose stack it runs on top of
'   wait          what it waits for: 0 nothing, 1 only its time limit (Sleep), 2 the end of a
'                 thread, 3 a lock, 6 the end of every foreground thread (the main thread,
'                 after Main), 8 a pulse (Monitor.Wait), 9 an event
'   wait_object   the thread, the lock or the event it waits for
'   order         the number of its wait: a pulse goes to the thread that has waited longest
'   signaled      true when the pulse or the Set it waits for has come
'   wake          the time its wait ends by, or -1
'   statics       its [ThreadStatic] fields
'   locks         how many locks it holds

function cs2x_thread_record(managed as dynamic, id as integer, name as dynamic, background as boolean) as object
    return { id: id, managed: managed, name: name, background: background, state: 0, begun: false, beneath: invalid, wait: 0, wait_object: invalid, order: 0, signaled: false, wake: -1, statics: invalid, locks: 0 }
end function

' What Main calls before anything of the program runs. "interval" is the number of loop
' rounds between two yield checks that the program was written with. With "deterministic"
' (the tests of CS2X) time is not read from a clock: a time slice is one yield check, and time
' is a count that moves by one slice at every yield check and jumps ahead when a thread
' sleeps, so that a program runs the same way every time. "checks" says that the program was
' built with argument checks.
sub cs2x_threads_begin(interval as integer, deterministic as boolean, checks as boolean)
    g = GetGlobalAA()
    t = { waiting: 0, waits: 0, ids: 0, budget: interval, interval: interval, deterministic: deterministic, checks: checks, time: 0, slice: 0, others: [] }
    t.texts = {}
    t.texts.SetModeCaseSensitive()
    t.clock = CreateObject("roTimespan")
    t.clock.Mark()
    thread = cs2x_thread_record(invalid, 1, invalid, false)
    thread.state = 1
    thread.begun = true
    thread.statics = cs2x_thread_statics(true)
    t.main = thread
    t.current = thread
    t.list = [thread]
    g.cs2x_th = t
    g.cs2x_ts = thread.statics
end sub

' What Main calls when the Main of the program has returned: the program ends when its
' foreground threads have. The main thread has ended as far as the program can tell: a thread
' that joins it goes on.
sub cs2x_threads_exit()
    t = GetGlobalAA().cs2x_th
    t.main.state = 2
    cs2x_wait(6, invalid, -1)
end sub

' ---- Time -----------------------------------------------------------------------------------
'
' Time is a number of milliseconds from the start of the program. A time slice is one
' millisecond: a thread that waits to begin does so at the first yield check after the
' running thread has had that long.

function cs2x_threads_now(t as object) as integer
    if t.deterministic then return t.time
    return t.clock.TotalMilliseconds()
end function

' Lets that much time pass while no thread can run.
sub cs2x_threads_idle(t as object, milliseconds as integer)
    if t.deterministic then
        t.time = t.time + milliseconds
    else if milliseconds > 0 then
        Sleep(milliseconds)
    end if
end sub

function cs2x_slice_is_over(t as object) as boolean
    if t.deterministic then
        t.time = t.time + 1
        return true
    end if
    return t.clock.TotalMilliseconds() - t.slice >= 1
end function

sub cs2x_slice_begin(t as object)
    if not t.deterministic then t.slice = t.clock.TotalMilliseconds()
end sub

' ---- Threads --------------------------------------------------------------------------------

sub cs2x_list_remove(t as object, thread as object)
    list = t.list
    for i = 0 to list.Count() - 1
        if list[i].id = thread.id then
            list.Delete(i)
            return
        end if
    end for
end sub

' True while a foreground thread other than the main thread has not ended.
function cs2x_foreground_threads(t as object) as boolean
    for each thread in t.list
        if thread.id <> 1 then
            if not thread.background then return true
        end if
    end for
    return false
end function

' True when what the thread waits for has happened (a time limit is not looked at).
function cs2x_wait_is_over(t as object, thread as object) as boolean
    kind = thread.wait
    if kind = 0 then return true
    if kind = 2 then return thread.wait_object.state = 2
    if kind = 3 then return thread.wait_object.owner = invalid
    if kind = 6 then return not cs2x_foreground_threads(t)
    if kind = 8 or kind = 9 then return thread.signaled
    return false
end function

' Ends the wait of the thread that has waited longest for a pulse of this lock or for this
' event, or of all of them. The thread goes on when it runs again; until then it still counts
' as waiting, but no second signal goes to it. Returns how many.
function cs2x_signal(t as object, kind as integer, what as object, all as boolean) as integer
    first = invalid
    count = 0
    for each thread in t.list
        if thread.wait = kind and not thread.signaled then
            if thread.wait_object.id = what.id then
                if all then
                    thread.signaled = true
                    count = count + 1
                else if first = invalid then
                    first = thread
                else if thread.order < first.order then
                    first = thread
                end if
            end if
        end if
    end for
    if first <> invalid then
        first.signaled = true
        count = 1
    end if
    return count
end function

' Runs a thread that has not begun, to its end, on top of the stack of the running thread.
' An exception nothing in the new thread catches ends the program (cs2x_thread_main): it does
' not reach the code of the thread beneath.
sub cs2x_run_on_top(t as object, thread as object)
    g = GetGlobalAA()
    below = t.current
    t.waiting = t.waiting - 1
    thread.begun = true
    thread.beneath = below
    t.current = thread
    g.cs2x_ts = thread.statics
    cs2x_slice_begin(t)

    cs2x_thread_main(thread.managed)

    thread.state = 2
    thread.beneath = invalid
    thread.managed = invalid
    cs2x_list_remove(t, thread)
    t.current = below
    g.cs2x_ts = below.statics
    cs2x_slice_begin(t)
end sub

' The first thread that has started and not begun; background threads only when asked for,
' and never once Main has returned: from then on the program ends as soon as its foreground
' threads have, and a background thread begun on top of one of them would have to end first.
function cs2x_first_to_begin(t as object, background as boolean) as dynamic
    if t.waiting = 0 then return invalid
    if t.main.state = 2 then background = false
    for each thread in t.list
        if not thread.begun then
            if background or not thread.background then return thread
        end if
    end for
    return invalid
end function

' ---- Reports --------------------------------------------------------------------------------

function cs2x_thread_text(thread as dynamic) as string
    if thread = invalid then return "a thread that is not known"
    if thread.id = 1 then
        text = "the main thread"
    else
        text = "thread " + thread.id.ToStr()
    end if
    name = thread.name
    if name <> invalid then
        text = text + " '"
        for i = 1 to Len(name)
            c = Asc(Mid(name, i, 1))
            if c >= 32 and c < 127 then
                text = text + Chr(c)
            else
                text = text + "?"
            end if
        end for
        text = text + "'"
    end if
    return text
end function

' Which thread waits, and for what.
function cs2x_wait_text(thread as object) as string
    text = "  " + cs2x_thread_text(thread)
    kind = thread.wait
    if kind = 1 then
        text = text + " sleeps without a time limit"
    else if kind = 2 then
        other = thread.wait_object
        if other.id = thread.id then
            text = text + " waits for its own end"
        else
            text = text + " waits for the end of " + cs2x_thread_text(other)
        end if
    else if kind = 3 then
        other = thread.wait_object.owner
        text = text + " waits for a lock held by " + cs2x_thread_text(other)
        if other <> invalid then
            if other.state = 2 then text = text + ", which has ended without leaving it"
        end if
    else if kind = 6 then
        text = text + " has returned from Main and waits for the end of every foreground thread"
    else if kind = 8 then
        text = text + " waits for a pulse (Monitor.Wait)"
    else if kind = 9 then
        text = text + " waits for an event to be set"
    else
        text = text + " waits"
    end if
    return text
end function

' The running thread waits for something this way of running threads cannot give it.
sub cs2x_report_limit(self as object)
    cs2x_console_error_write_line("CS2X: the program cannot go on with thread emulation that has no stack per thread (nested):")
    cs2x_console_error_write_line(cs2x_wait_text(self))
    if self.beneath <> invalid then
        cs2x_console_error_write_line("  Every other thread that has begun is suspended beneath this one and can only go on after it has ended.")
        cs2x_console_error_write_line("  The BrightScript target has no thread emulation with a stack per thread, which runs such a program.")
    else
        cs2x_console_error_write_line("  No other thread is left that could do it.")
    end if
    cs2x_environment_exit(70)
end sub

' ---- Waiting --------------------------------------------------------------------------------

' Waits as far as that is possible here: while what is waited for has not happened, threads
' that have not begun are run on top of this one. True when it has happened, false when the
' time limit has passed.
function cs2x_wait(kind as integer, what as dynamic, milliseconds as integer) as boolean
    t = GetGlobalAA().cs2x_th
    self = t.current
    self.wait = kind
    self.wait_object = what
    t.waits = t.waits + 1
    self.order = t.waits
    self.signaled = false
    if milliseconds < 0 then
        self.wake = -1
    else
        self.wake = cs2x_threads_now(t) + milliseconds
    end if

    over = false
    while true
        over = cs2x_wait_is_over(t, self)
        if over then exit while
        now = cs2x_threads_now(t)
        if self.wake >= 0 and now >= self.wake then exit while

        nxt = invalid
        if kind = 2 then
            ' A thread that has begun and not ended is beneath this one (or is this one).
            if not what.begun then nxt = what
        else if kind = 1 or kind = 8 or kind = 9 then
            ' Any thread may be the one that pulses the object or sets the event; those that have begun cannot.
            nxt = cs2x_first_to_begin(t, true)
        else if kind = 6 then
            nxt = cs2x_first_to_begin(t, false)
        end if
        ' (A lock: its holder has begun, so no thread that has not can help.)

        if nxt <> invalid then
            cs2x_run_on_top(t, nxt)
        else if self.wake < 0 then
            cs2x_report_limit(self)
        else
            ' It has a time limit and nothing can happen before it: the limit is what happens.
            cs2x_threads_idle(t, self.wake - now)
        end if
    end while
    self.wait = 0
    self.wait_object = invalid
    self.wake = -1
    return over
end function

' ---- Yield checks ---------------------------------------------------------------------------
'
' A thread only stops running where it calls into this file, so the code of a program that
' can start a thread calls it regularly. A loop counts its rounds down in a variable of its
' function, at the start of every round, and calls cs2x_yield when the count has run out:
'
'     y1 = y1 - 1
'     if y1 <= 0 then y1 = cs2x_yield()
'
' The variable starts full in every call, so by itself it would never run out in a function
' whose loops are short, however often the function is called. A function with a loop
' therefore gives the rounds it has counted to one count of the program when it returns
' (cs2x_yield_flush), and a function that can call itself, directly or through others, counts
' its calls there (cs2x_yield_entry): recursion is a loop without a loop statement.
'
' A yield check may begin a thread that waits to begin: that is as close as this way of
' running threads gets to threads that run at the same time. It does not while the running
' thread holds a lock (the new thread might need the lock, and waiting for a thread beneath
' it could not be served), and it does not begin a background thread, which typically never
' ends and would then keep every thread beneath it from running; those begin where a thread
' waits (Sleep, Yield, Join).

sub cs2x_yield_check(t as object)
    if not cs2x_slice_is_over(t) then return
    if t.current.locks > 0 then return
    nxt = cs2x_first_to_begin(t, false)
    if nxt <> invalid then
        cs2x_run_on_top(t, nxt)
    else
        cs2x_slice_begin(t)
    end if
end sub

' The count of a loop has run out. Returns the count the loop goes on with.
function cs2x_yield() as integer
    t = GetGlobalAA().cs2x_th
    if t.waiting > 0 then cs2x_yield_check(t)
    return t.interval
end function

' A function with a loop returns: "count" is what is left of the count of its loops.
sub cs2x_yield_flush(count as integer)
    t = GetGlobalAA().cs2x_th
    budget = t.budget - (t.interval - count)
    if budget < 0 then
        budget = t.interval
        if t.waiting > 0 then cs2x_yield_check(t)
    end if
    t.budget = budget
end sub

' A function that can call itself begins.
sub cs2x_yield_entry()
    t = GetGlobalAA().cs2x_th
    budget = t.budget - 1
    if budget < 0 then
        budget = t.interval
        if t.waiting > 0 then cs2x_yield_check(t)
    end if
    t.budget = budget
end sub

' ---- System.Threading.Thread ----------------------------------------------------------------
'
' The Thread object of C# keeps what cs2x_thread_create returns. The main thread has none:
' where a function here takes a thread, invalid is the main thread.

function cs2x_thread_create(managed as object, id as integer, name as dynamic, background as boolean) as object
    return cs2x_thread_record(managed, id, name, background)
end function

' The thread does not run yet: it begins where the running thread waits or reaches a yield check.
sub cs2x_thread_start(thread as object)
    t = GetGlobalAA().cs2x_th
    thread.state = 1
    thread.wait = 0
    thread.wake = -1
    thread.statics = cs2x_thread_statics(false)
    t.list.Push(thread)
    t.waiting = t.waiting + 1
end sub

function cs2x_thread_is_alive(thread as dynamic) as boolean
    if thread = invalid then thread = GetGlobalAA().cs2x_th.main
    return thread.state = 1
end function

' Thread.Join: true when the thread has ended. A thread that was never started is not waited
' for (.NET throws ThreadStateException, which the core library does with argument checks).
function cs2x_thread_join(thread as dynamic, milliseconds = -1 as integer) as boolean
    if thread = invalid then thread = GetGlobalAA().cs2x_th.main
    if thread.state = 2 then return true
    if thread.state = 0 then return false
    if milliseconds = 0 then return false
    return cs2x_wait(2, thread, milliseconds)
end function

' Thread.Yield: runs a thread that waits to begin, if there is one.
function cs2x_thread_yield() as boolean
    t = GetGlobalAA().cs2x_th
    nxt = cs2x_first_to_begin(t, true)
    if nxt = invalid then return false
    cs2x_run_on_top(t, nxt)
    return true
end function

sub cs2x_thread_sleep(milliseconds as integer)
    if milliseconds = 0 then
        cs2x_thread_yield()
    else
        cs2x_wait(1, invalid, milliseconds)
    end if
end sub

' ---- Locks ----------------------------------------------------------------------------------
'
' A lock is an associative array: the thread that holds it ("owner"), how often that thread
' has entered it ("count"), how many threads want it ("waiters") and how many wait for a pulse
' of it ("pulse"). Where it is kept depends on what is locked:
'
'   an object of a class      in a key of the object: "cs2x_lock" for the lock of the object
'                             (Monitor, "lock (x)"), "cs2x_own" for a System.Threading.Lock,
'                             which is a lock of its own and not the one of its object
'   an array, a delegate,     in a list, for as long as a thread holds it or waits for it:
'   a struct in an object     BrightScript can tell whether two of them are the same one, and
'                             nothing else
'   a string, a number        in a table by its text: BrightScript has no two strings with the
'                             same text. (.NET locks the string object, and two strings with
'                             the same text can be two objects.) null is locked like any other
'                             value; .NET throws for it, and so does a build with argument
'                             checks (cs2x_monitor_try_enter).

function cs2x_lock_record(t as object, place as integer) as object
    t.ids = t.ids + 1
    return { id: t.ids, owner: invalid, count: 0, waiters: 0, pulse: 0, place: place, key: invalid }
end function

function cs2x_lock_of(t as object, what as dynamic, create as boolean) as dynamic
    kind = type(what)
    if kind = "roAssociativeArray" then
        if what.DoesExist("vt") then
            lock = what.cs2x_lock
            if lock = invalid and create then
                lock = cs2x_lock_record(t, 0)
                what.cs2x_lock = lock
            end if
            return lock
        end if
    end if
    if kind = "roAssociativeArray" or kind = "roArray" then
        for each entry in t.others
            if cs2x_same(entry.what, what) then return entry.lock
        end for
        if not create then return invalid
        lock = cs2x_lock_record(t, 1)
        t.others.Push({ what: what, lock: lock })
        return lock
    end if

    if kind = "String" or kind = "roString" then
        key = "s" + what
    else if kind = "Invalid" or kind = "roInvalid" then
        key = "null"
    else if GetInterface(what, "ifToStr") <> invalid then
        key = kind + ":" + what.ToStr()
    else
        key = kind
    end if
    lock = t.texts[key]
    if lock = invalid and create then
        lock = cs2x_lock_record(t, 2)
        lock.key = key
        t.texts[key] = lock
    end if
    return lock
end function

' A lock that nobody holds or waits for, and that the list or the table keeps, leaves it.
sub cs2x_lock_release(t as object, lock as object)
    if lock.place = 0 then return
    if lock.owner <> invalid or lock.waiters > 0 or lock.pulse > 0 then return
    if lock.place = 2 then
        t.texts.Delete(lock.key)
        return
    end if
    others = t.others
    for i = 0 to others.Count() - 1
        if others[i].lock.id = lock.id then
            others.Delete(i)
            return
        end if
    end for
end sub

function cs2x_lock_take(t as object, lock as object, milliseconds as integer) as boolean
    self = t.current
    owner = lock.owner
    if owner <> invalid then
        if owner.id = self.id then
            lock.count = lock.count + 1
            return true
        end if
        if milliseconds = 0 then return false
        ' The lock stays where it is kept while this thread is counted as waiting for it.
        lock.waiters = lock.waiters + 1
        entered = cs2x_wait(3, lock, milliseconds)
        lock.waiters = lock.waiters - 1
        if not entered then
            cs2x_lock_release(t, lock)
            return false
        end if
    end if
    lock.owner = self
    lock.count = 1
    self.locks = self.locks + 1
    return true
end function

' Leaving a lock the thread does not hold throws SynchronizationLockException in .NET; here it does nothing.
sub cs2x_lock_leave(t as object, lock as dynamic)
    if lock = invalid then return
    owner = lock.owner
    if owner = invalid then return
    if owner.id <> t.current.id then return
    lock.count = lock.count - 1
    if lock.count > 0 then return
    lock.owner = invalid
    t.current.locks = t.current.locks - 1
    cs2x_lock_release(t, lock)
end sub

function cs2x_lock_is_owned(t as object, lock as dynamic) as boolean
    if lock = invalid then return false
    owner = lock.owner
    if owner = invalid then return false
    return owner.id = t.current.id
end function

' System.Threading.Lock.
function cs2x_lock_own(t as object, what as object) as object
    lock = what.cs2x_own
    if lock = invalid then
        lock = cs2x_lock_record(t, 0)
        what.cs2x_own = lock
    end if
    return lock
end function

sub cs2x_lock_enter(what as object)
    t = GetGlobalAA().cs2x_th
    cs2x_lock_take(t, cs2x_lock_own(t, what), -1)
end sub

function cs2x_lock_try_enter(what as object, milliseconds as integer) as boolean
    t = GetGlobalAA().cs2x_th
    return cs2x_lock_take(t, cs2x_lock_own(t, what), milliseconds)
end function

sub cs2x_lock_exit(what as object)
    cs2x_lock_leave(GetGlobalAA().cs2x_th, what.cs2x_own)
end sub

function cs2x_lock_is_held(what as object) as boolean
    return cs2x_lock_is_owned(GetGlobalAA().cs2x_th, what.cs2x_own)
end function

' System.Threading.Monitor, and "lock (x)".
sub cs2x_monitor_enter(what as dynamic)
    cs2x_monitor_try_enter(what, -1)
end sub

function cs2x_monitor_try_enter(what as dynamic, milliseconds as integer) as boolean
    t = GetGlobalAA().cs2x_th
    if t.checks and what = invalid then
        cs2x_argument_check_failed()
        cs2x_throw_null_reference()
    end if
    return cs2x_lock_take(t, cs2x_lock_of(t, what, true), milliseconds)
end function

sub cs2x_monitor_exit(what as dynamic)
    t = GetGlobalAA().cs2x_th
    cs2x_lock_leave(t, cs2x_lock_of(t, what, false))
end sub

function cs2x_monitor_is_entered(what as dynamic) as boolean
    t = GetGlobalAA().cs2x_th
    return cs2x_lock_is_owned(t, cs2x_lock_of(t, what, false))
end function

' ---- Monitor.Wait, Pulse and PulseAll -------------------------------------------------------

' Only the thread that holds the lock can wait: any other gets false at once.
function cs2x_monitor_wait(what as dynamic, milliseconds as integer) as boolean
    t = GetGlobalAA().cs2x_th
    self = t.current
    lock = cs2x_lock_of(t, what, false)
    if not cs2x_lock_is_owned(t, lock) then return false

    ' Leaves the lock, however often it was entered. It stays where it is kept while this thread is counted in it.
    count = lock.count
    lock.owner = invalid
    lock.count = 0
    self.locks = self.locks - 1
    pulsed = false
    if milliseconds = 0 then
        ' No time to wait, so no pulse can come: the other threads get a turn while the lock
        ' is free, as they would from Thread.Yield. A loop of such waits then lets the thread
        ' in that is to end it.
        lock.waiters = lock.waiters + 1
        cs2x_thread_yield()
    else
        lock.pulse = lock.pulse + 1
        pulsed = cs2x_wait(8, lock, milliseconds)
        lock.pulse = lock.pulse - 1
        lock.waiters = lock.waiters + 1
    end if

    ' Pulsed or out of time: from here on it is a thread that wants the lock, like any other.
    if lock.owner <> invalid then cs2x_wait(3, lock, -1)
    lock.waiters = lock.waiters - 1
    lock.owner = self
    lock.count = count
    self.locks = self.locks + 1
    return pulsed
end function

sub cs2x_monitor_pulse(what as dynamic)
    t = GetGlobalAA().cs2x_th
    lock = cs2x_lock_of(t, what, false)
    if not cs2x_lock_is_owned(t, lock) then return
    if lock.pulse > 0 then cs2x_signal(t, 8, lock, false)
end sub

sub cs2x_monitor_pulse_all(what as dynamic)
    t = GetGlobalAA().cs2x_th
    lock = cs2x_lock_of(t, what, false)
    if not cs2x_lock_is_owned(t, lock) then return
    if lock.pulse > 0 then cs2x_signal(t, 8, lock, true)
end sub

' ---- Events ---------------------------------------------------------------------------------
'
' The state of an event (EventWaitHandle, ManualResetEventSlim) is an associative array of
' its own: whether it is set ("set").

function cs2x_event_create(initial as boolean) as object
    t = GetGlobalAA().cs2x_th
    t.ids = t.ids + 1
    return { id: t.ids, set: initial }
end function

sub cs2x_event_set(state as object, manual as boolean)
    t = GetGlobalAA().cs2x_th
    if manual then
        state.set = true
        cs2x_signal(t, 9, state, true)
    else if not state.set then
        ' Given to the thread that has waited longest. Nobody waits: it stays set for the first thread that comes.
        if cs2x_signal(t, 9, state, false) = 0 then state.set = true
    end if
end sub

sub cs2x_event_reset(state as object)
    state.set = false
end sub

function cs2x_event_is_set(state as object) as boolean
    return state.set
end function

function cs2x_event_wait(state as object, manual as boolean, milliseconds as integer) as boolean
    if state.set then
        if not manual then state.set = false
        return true
    end if
    if milliseconds = 0 then return false
    return cs2x_wait(9, state, milliseconds)
end function
