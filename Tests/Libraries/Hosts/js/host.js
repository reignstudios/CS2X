/*
 * A host in JavaScript of the library Tests/Libraries/Portable, for node.js. Its first argument
 * is the file of the library (Portable.js).
 *
 * JavaScript has one thread, so the host calls CS2X_Main and gets it back when the program has
 * ended. The program calls a function of the host while it runs
 * ([CS2X.Native("portable_host_started")], a global function), and from inside that function
 * the host calls the methods the program exports and asks the program to end (CS2X_Shutdown).
 *
 * The second argument:
 *
 *   (none)       the library is a module of node.js: require gives the object.
 *   early        CS2X_Shutdown before CS2X_Main, which is called without arguments.
 *   fail         the host calls a method that throws and does not get the call back: the
 *                program ends node.js.
 *   page         the library is loaded as a page loads a script: in a context of its own that
 *                has no process, no require and no module. The object is then the global
 *                Portable, and what the program prints goes to the functions the page gave it
 *                (cs2x_host).
 *   page-fail    the same, and the host calls the method that throws: nothing ends the engine
 *                there, so the program is left and CS2X_Main returns 1.
 *
 * Everything is written with writeSync, as the program writes, so that what the two print is
 * in one order.
 */
"use strict";

var fs = require("fs");
var path = require("path");

var file = path.resolve(process.argv[2]);
var mode = process.argv.length > 3 ? process.argv[3] : "";
var page = mode === "page" || mode === "page-fail";
var LENGTH = 16;
var CALLS = 16;

function say(text)
{
    fs.writeSync(1, text + "\n");
}

/* What portable_work returns: the values seed to seed + length - 1. */
function expected(seed, length)
{
    var sum = 0, i;
    for (i = 0; i < length; i++) sum += seed + i;
    return sum;
}

var library = null;
var numbers = 0, struct = false, wide = false, calls = 0, again = false, called = false;

/* Main of the program calls it: the one place the exported methods can be called from. */
function started()
{
    var point, moved, stamp, later, result, i;
    called = true;
    if (mode === "early") return;
    if (mode === "fail" || mode === "page-fail")
    {
        library.portable_fail(5);
        say("host: THE CALL CAME BACK");
        return;
    }

    /* The numbers of JavaScript for the numbers of C#: a char is its number. */
    if (library.portable_add(40, 2) !== 42) numbers++;
    if (library.portable_next(2) !== 0 || library.portable_next(0) !== 1) numbers++;
    if (library.portable_half(1.5, 2.5, -3, "C".charCodeAt(0), true) !== 1.5 || library.portable_half(1.5, 2.5, -3, "C".charCodeAt(0), false) !== 0) numbers++;
    if (library.portable_small(200, -5, 60000) !== 60195) numbers++;

    /* A long is two numbers, the low 32 bits first: 0x100000005 * 3 + 1 is 0x300000010, and -2 * 1 + 1 is -1. */
    result = library.portable_wide(5, 1, 3);
    wide = result.length === 2 && result[0] === 16 && result[1] === 3;
    result = library.portable_wide(-2, -1, 1);
    wide = wide && result[0] === -1 && result[1] === -1;

    /* A struct is an object with its fields, and a long in it two of them. The method changes its own copy. */
    point = { X: 3, Y: 4 };
    moved = library.portable_move(point, 10);
    struct = moved !== point && moved.X === 13 && moved.Y === -6 && point.X === 3 && point.Y === 4;
    stamp = { Ticks: -1, Ticks$hi: 0, Kind: 8 };
    later = library.portable_later(stamp, 1, 0);
    struct = struct && later.Ticks === 0 && later.Ticks$hi === 1 && later.Kind === 9 && stamp.Ticks === -1 && stamp.Kind === 8;

    /* The function of the program that called the host is running: this runs it again, with other values. */
    moved = library.portable_around({ X: 100, Y: 200 });
    again = moved.X === 203 && moved.Y === 406;

    for (i = 0; i < CALLS; i++)
    {
        if (library.portable_work(1000 + i, LENGTH) !== expected(1000 + i, LENGTH)) calls++;
        if (library.portable_calls() !== i + 1) calls++;
    }
    library.portable_note(1000);
    library.CS2X_Shutdown();
}

function load()
{
    var vm, context;
    if (!page)
    {
        global.portable_host_started = started;
        return require(file);
    }

    /* What a page has: no process, no require, no module. The script leaves its object in the global Portable. */
    vm = require("vm");
    context = vm.createContext({
        portable_host_started: started,
        cs2x_host: {
            write: function (text) { fs.writeSync(1, text); },
            error: function (text) { fs.writeSync(2, text); }
        }
    });
    vm.runInContext(fs.readFileSync(file, "utf8"), context, { filename: file });
    return context.Portable;
}

var code;
library = load();
if (mode === "early")
{
    library.CS2X_Shutdown();
    code = library.CS2X_Main();
    say("host: CS2X_Main returned " + code);
    say("host: its function was " + (called ? "called" : "NOT CALLED"));
    process.exit(0);
}

say("host: calls CS2X_Main");
code = library.CS2X_Main(["one", "two"]);
say("host: CS2X_Main returned " + code);
if (mode === "page-fail") process.exit(code === 1 ? 0 : 3);

say("host: the numbers were " + (numbers === 0 ? "right" : "WRONG"));
say("host: the 64-bit numbers were " + (wide ? "right" : "WRONG"));
say("host: its own structs were " + (struct ? "left as they were" : "CHANGED"));
say("host: the function it ran again was " + (again ? "right" : "WRONG"));
say("host: " + CALLS + " calls from inside Main, " + calls + " wrong");
process.exit(numbers + (wide ? 0 : 1) + (struct ? 0 : 1) + (again ? 0 : 1) + calls);
