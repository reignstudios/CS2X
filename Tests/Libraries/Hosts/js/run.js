/*
 * A host in JavaScript, for node.js, that runs a program which was written as a library and
 * does nothing else: it loads the file its first argument names and ends with what CS2X_Main
 * returned. So such a library prints what the program prints as an executable.
 */
"use strict";

var library = require(require("path").resolve(process.argv[2]));
process.exitCode = library.CS2X_Main(process.argv.slice(3));
