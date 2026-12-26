using CS2X.Core.Platforms;

namespace CS2X.Emitter.JS;

/// <summary>
/// One JavaScript engine from a version on, which a program can be built for alone: what
/// "cs2x --compiler js-chrome-41" names. The program runs in that engine, at that version or a
/// later one, and refuses to start in any other; "cs2x --compiler js" is a program for every
/// engine that has the level of its platform (es6).
///
/// The engine is part of the name of the compiler, not a platform (a decision of the owner:
/// "--compiler js | js-ie6 | js-safari-27"): the platform of a JavaScript program is the level
/// of the language. An engine is one entry of <see cref="All"/>, and its version is the oldest
/// that has everything a program of the level uses (the table is with the platforms,
/// CS2X.Core.Platforms.PlatformCatalog). All four are for es6 and build the same program as
/// "js" does, with two differences: the program looks for its engine and its version when it
/// starts, where the program of "js" looks for the features of the level, and a program for
/// node.js alone has no page that loads it in a browser.
/// </summary>
public sealed class JSEngine
{
    private JSEngine(JavaScriptEngine engine, int minimumVersion)
    {
        Engine = engine;
        MinimumVersion = minimumVersion;
    }

    /// <summary>Every engine that has a compiler name of its own. Another engine, or an older version of one, is another entry.</summary>
    public static IReadOnlyList<JSEngine> All { get; } = new[]
    {
        new JSEngine(JavaScriptEngine.Chrome, 41),
        new JSEngine(JavaScriptEngine.Firefox, 40),
        new JSEngine(JavaScriptEngine.Safari, 9),
        new JSEngine(JavaScriptEngine.Node, 4)
    };

    public JavaScriptEngine Engine { get; }

    /// <summary>The oldest major version of the engine that runs the program.</summary>
    public int MinimumVersion { get; }

    /// <summary>The engine as people write it: "Chrome", "node.js".</summary>
    public string EngineName => NameOf(Engine);

    /// <summary>The engine in a name: "chrome".</summary>
    public string Family => Engine switch
    {
        JavaScriptEngine.Chrome => "chrome",
        JavaScriptEngine.Firefox => "firefox",
        JavaScriptEngine.Safari => "safari",
        _ => "node"
    };

    /// <summary>The engine and its version, as a name has them: "chrome-41".</summary>
    public string Name => Family + "-" + MinimumVersion.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>What "cs2x --compiler" names the engine by: "js-chrome-41".</summary>
    public string CompilerName => JSCompiler.CompilerName + "-" + Name;

    /// <summary>One line for people: "JavaScript for Chrome 41 and later only".</summary>
    public string Description => $"JavaScript for {EngineName} {MinimumVersion} and later only";

    /// <summary>True when a browser runs the programs of this engine: every engine but node.js.</summary>
    public bool IsBrowser => Engine != JavaScriptEngine.Node;

    public static string NameOf(JavaScriptEngine engine) => engine switch
    {
        JavaScriptEngine.Chrome => "Chrome",
        JavaScriptEngine.Firefox => "Firefox",
        JavaScriptEngine.Safari => "Safari",
        _ => "node.js"
    };

    /// <summary>The engine "cs2x --compiler" names with this word ("js-chrome-41"), or null: for "js", and for any other word. Case does not matter.</summary>
    public static JSEngine? Find(string? compilerName)
    {
        return compilerName == null ? null : All.FirstOrDefault(engine => string.Equals(engine.CompilerName, compilerName, StringComparison.OrdinalIgnoreCase));
    }

    public override string ToString() => CompilerName;
}
