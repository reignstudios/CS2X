using CS2X.Emitter.C;

namespace CS2X.Tests;

/// <summary>
/// A combination of the build-wide options of cs2x (AGENTS.md, "Performance &amp; Size Options"):
/// the five groups of run-time checks and stack nulling. All of them are off by default and can
/// only be turned on.
///
/// The name of a combination is the command line that selects it, without the dashes in front and
/// with "+" between the switches ("null-checks+bounds-checks"), or "default" for no switch. It is
/// used in test names and output folders.
/// </summary>
internal sealed class BuildOptions : IEquatable<BuildOptions>
{
    private const string AllChecksSwitch = "--checks";
    private const string StackNullingSwitch = "--stack-nulling";

    /// <summary>The check groups in the order of "cs2x --help": switch and the property it sets.</summary>
    private static readonly (string Switch, Func<BuildOptions, bool> IsOn)[] CheckSwitches =
    {
        ("--null-checks", options => options.NullChecks),
        ("--bounds-checks", options => options.BoundsChecks),
        ("--cast-checks", options => options.CastChecks),
        ("--arithmetic-checks", options => options.ArithmeticChecks),
        ("--argument-checks", options => options.ArgumentChecks)
    };

    /// <summary>Nothing turned on: maximum performance, what cs2x does without switches.</summary>
    public static readonly BuildOptions Default = new(false, false, false, false, false, false);

    public static readonly BuildOptions NullChecksOnly = Default.With(nullChecks: true);
    public static readonly BuildOptions BoundsChecksOnly = Default.With(boundsChecks: true);
    public static readonly BuildOptions CastChecksOnly = Default.With(castChecks: true);
    public static readonly BuildOptions ArithmeticChecksOnly = Default.With(arithmeticChecks: true);
    public static readonly BuildOptions ArgumentChecksOnly = Default.With(argumentChecks: true);
    public static readonly BuildOptions StackNullingOnly = Default.With(stackNulling: true);

    /// <summary>Every check on, as "cs2x --checks" does.</summary>
    public static readonly BuildOptions Checks = new(true, true, true, true, true, false);

    /// <summary>Every option on.</summary>
    public static readonly BuildOptions Everything = Checks.With(stackNulling: true);

    /// <summary>
    /// The combinations the end-to-end tests run: the default, each option on its own, every check,
    /// and everything. (All 64 combinations would add nothing: the options do not interact, except
    /// that an array index is also null-checked when both of its checks are on, which "checks" covers.)
    /// </summary>
    public static readonly IReadOnlyList<BuildOptions> Matrix = new[]
    {
        Default, NullChecksOnly, BoundsChecksOnly, CastChecksOnly, ArithmeticChecksOnly, ArgumentChecksOnly, StackNullingOnly, Checks, Everything
    };

    private BuildOptions(bool nullChecks, bool boundsChecks, bool castChecks, bool arithmeticChecks, bool argumentChecks, bool stackNulling)
    {
        NullChecks = nullChecks;
        BoundsChecks = boundsChecks;
        CastChecks = castChecks;
        ArithmeticChecks = arithmeticChecks;
        ArgumentChecks = argumentChecks;
        StackNulling = stackNulling;
        string name = string.Join("+", Arguments().Select(argument => argument.TrimStart('-')));
        Name = name.Length == 0 ? "default" : name;
    }

    public string Name { get; }
    public bool NullChecks { get; }
    public bool BoundsChecks { get; }
    public bool CastChecks { get; }
    public bool ArithmeticChecks { get; }
    public bool ArgumentChecks { get; }
    public bool StackNulling { get; }

    public bool IsDefault => Equals(Default);
    public bool AllChecks => NullChecks && BoundsChecks && CastChecks && ArithmeticChecks && ArgumentChecks;

    /// <summary>This combination with some options turned on as well.</summary>
    public BuildOptions With(
        bool nullChecks = false, bool boundsChecks = false, bool castChecks = false,
        bool arithmeticChecks = false, bool argumentChecks = false, bool stackNulling = false)
    {
        return new BuildOptions(
            NullChecks || nullChecks, BoundsChecks || boundsChecks, CastChecks || castChecks,
            ArithmeticChecks || arithmeticChecks, ArgumentChecks || argumentChecks, StackNulling || stackNulling);
    }

    /// <summary>This combination with everything of <paramref name="other"/> turned on as well.</summary>
    public BuildOptions With(BuildOptions other)
    {
        return With(other.NullChecks, other.BoundsChecks, other.CastChecks, other.ArithmeticChecks, other.ArgumentChecks, other.StackNulling);
    }

    /// <summary>True when everything this combination turns on is also on in <paramref name="other"/>.</summary>
    public bool IsSubsetOf(BuildOptions other) => other.With(this).Equals(other);

    /// <summary>The combination a list of cs2x switches selects.</summary>
    public static BuildOptions FromArguments(IEnumerable<string> arguments)
    {
        BuildOptions result = Default;
        foreach (string argument in arguments)
        {
            result = argument switch
            {
                "--null-checks" => result.With(nullChecks: true),
                "--bounds-checks" => result.With(boundsChecks: true),
                "--cast-checks" => result.With(castChecks: true),
                "--arithmetic-checks" => result.With(arithmeticChecks: true),
                "--argument-checks" => result.With(argumentChecks: true),
                AllChecksSwitch => result.With(Checks),
                StackNullingSwitch => result.With(stackNulling: true),
                _ => throw new ArgumentException($"'{argument}' is not a build option of cs2x.")
            };
        }
        return result;
    }

    public static BuildOptions Parse(string name)
    {
        return name == "default" ? Default : FromArguments(name.Split('+').Select(part => "--" + part));
    }

    public CEmitterOptions Apply(CEmitterOptions options)
    {
        options.NullChecks = NullChecks;
        options.BoundsChecks = BoundsChecks;
        options.CastChecks = CastChecks;
        options.ArithmeticChecks = ArithmeticChecks;
        options.ArgumentChecks = ArgumentChecks;
        options.StackNulling = StackNulling;
        return options;
    }

    /// <summary>The cs2x command line arguments that select this combination, in the order of "cs2x --help".</summary>
    public IEnumerable<string> Arguments()
    {
        if (AllChecks)
        {
            yield return AllChecksSwitch;
        }
        else
        {
            foreach ((string name, Func<BuildOptions, bool> isOn) in CheckSwitches)
            {
                if (isOn(this)) yield return name;
            }
        }
        if (StackNulling) yield return StackNullingSwitch;
    }

    /// <summary>The switches of the check groups that are on, one per group ("--checks" is not used here).</summary>
    public IEnumerable<string> CheckArguments()
    {
        foreach ((string name, Func<BuildOptions, bool> isOn) in CheckSwitches)
        {
            if (isOn(this)) yield return name;
        }
    }

    public bool Equals(BuildOptions? other)
    {
        return other != null && NullChecks == other.NullChecks && BoundsChecks == other.BoundsChecks && CastChecks == other.CastChecks
            && ArithmeticChecks == other.ArithmeticChecks && ArgumentChecks == other.ArgumentChecks && StackNulling == other.StackNulling;
    }

    public override bool Equals(object? obj) => Equals(obj as BuildOptions);

    public override int GetHashCode() => Name.GetHashCode(StringComparison.Ordinal);

    public override string ToString() => Name;
}
