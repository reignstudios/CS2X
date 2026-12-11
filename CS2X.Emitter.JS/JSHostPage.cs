using CS2X.Core.Platforms;

namespace CS2X.Emitter.JS;

/// <summary>
/// The page CS2X writes next to a JavaScript program that a browser can run: "Program.html",
/// which loads "Program.js" with a script element. It is what a hosted program of the C target
/// gets too, and it behaves the same:
///
///   - what the program prints, standard output and standard error alike, is shown in the
///     element with the id "output";
///   - when the program ends, the title of the page ends with its exit code: "(exit code 0)";
///   - a program that was built for another engine is not run: the page shows why, and the exit
///     code is 70 (JSEmitter.WrongEngineExitCode);
///   - an error of the engine itself (the use of a null reference in a build without null
///     checks) shows as "The program crashed: ...", and a script that cannot be loaded as
///     "The program did not load: ...".
///
/// The page gives the program a host object, cs2x_host, before it loads it; the runtime of the
/// program looks for one (cs2x_runtime.js, "Host"). Everything is in the page itself: it loads
/// from a file as well as from a web server. A program for node.js alone has no page.
///
/// Main runs while the script loads, so the page shows the output when Main has returned.
/// The syntax is that of ECMAScript 5, as the program's.
/// </summary>
internal static class JSHostPage
{
    /// <summary>True when a browser can run programs of the platform: every platform but the one of node.js alone.</summary>
    public static bool IsFor(JavaScriptPlatform platform)
    {
        return platform is not JavaScriptEnginePlatform { Engine: JavaScriptEngine.Node };
    }

    /// <summary>The text of the page. <paramref name="programName"/> is the name of the script without ".js": letters, digits and "_" only.</summary>
    public static string Text(string programName)
    {
        return
            "<!doctype html>\n" +
            "<html>\n" +
            "<head><meta charset=\"utf-8\"><title>" + programName + "</title></head>\n" +
            "<body>\n" +
            "<pre id=\"output\"></pre>\n" +
            "<script>\n" +
            "var cs2x_host = (function () {\n" +
            "    var output = document.getElementById(\"output\");\n" +
            "    var ended = false;\n" +
            "    function show(text) {\n" +
            "        output.appendChild(document.createTextNode(text));\n" +
            "    }\n" +
            "    window.onerror = function (message) {\n" +
            "        if (!ended) show(\"The program crashed: \" + message + \"\\n\");\n" +
            "    };\n" +
            "    return {\n" +
            "        write: show,\n" +
            "        error: show,\n" +
            "        exit: function (code) {\n" +
            "            if (ended) return;\n" +
            "            ended = true;\n" +
            "            document.title = \"" + programName + " (exit code \" + code + \")\";\n" +
            "        },\n" +
            "        failed: function () {\n" +
            "            show(\"The program did not load: " + programName + ".js\\n\");\n" +
            "        }\n" +
            "    };\n" +
            "})();\n" +
            "</script>\n" +
            "<script src=\"" + programName + ".js\" onerror=\"cs2x_host.failed()\"></script>\n" +
            "</body>\n" +
            "</html>\n";
    }
}
