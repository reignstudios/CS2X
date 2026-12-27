using CS2X.Core.Targets;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// The extensions of the target glsl ("--target-extension"): what a build writes only when the
/// command line names it. So far they are the limits of GLSL ES 1.00. Appendix A of its
/// specification ("Limitations for ES 2.0") lists what OpenGL ES 2.0 hardware may refuse of the
/// language, and says that hardware may take more "without the use of an extension": whether a
/// shader runs is then a matter of the hardware. A build for GLSL ES 1.00 therefore has only
/// what every OpenGL ES 2.0 has to run, and each thing the appendix makes optional is an
/// extension of CS2X that is off until it is named (a decision of the owner). Every other
/// version of GLSL and of GLSL ES has all of it always, so an extension named for one of them
/// is an error (<see cref="BuildSelection.WrongExtension"/>).
///
/// The code analyzers report none of this: the same C# is built for versions without the
/// limits. The build does (<see cref="GlslShaderWriter"/>), with the name of the extension.
/// </summary>
public static class GlslExtensions
{
    /// <summary>The version the limits are of.</summary>
    private const string Es100 = "glsl-es-1.00";

    private const string ElsewhereText = "only the specification of GLSL ES 1.00 lets graphics hardware refuse that (its appendix A), and every other version of GLSL and of GLSL ES has it without an extension";

    /// <summary>
    /// A "for" loop of any form. Without it a loop is the one appendix A (section 4) makes every
    /// hardware run: one counter of the type int or float, declared in the header with a
    /// constant, compared there with a constant (&lt;, &lt;=, &gt;, &gt;=, ==, !=), stepped there by ++, --,
    /// += constant or -= constant, and not changed in the body.
    /// </summary>
    public const string DynamicLoop = "gles-dynamic-loop";

    /// <summary>"while" and "do" loops, which appendix A (section 4) does not make hardware run at all.</summary>
    public const string WhileLoop = "gles-while-loop";

    /// <summary>
    /// An index of an array, a vector or a matrix that is more than constants and counters of
    /// loops (appendix A, section 5). Without it only a constant of the shader (a uniform) may
    /// have such an index, and only in what the vertex function runs.
    /// </summary>
    public const string DynamicIndex = "gles-dynamic-index";

    /// <summary>Every extension of the target, in the order they are listed in.</summary>
    public static IReadOnlyList<TargetExtension> All { get; } = new[]
    {
        new TargetExtension(DynamicLoop, "a 'for' loop that is not one counter, declared in its header with a constant, compared with a constant and stepped by a constant") { Standards = new[] { Es100 }, Elsewhere = ElsewhereText },
        new TargetExtension(WhileLoop, "'while' and 'do' loops") { Standards = new[] { Es100 }, Elsewhere = ElsewhereText },
        new TargetExtension(DynamicIndex, "an index of an array, a vector or a matrix that is made of more than constants and counters of 'for' loops") { Standards = new[] { Es100 }, Elsewhere = ElsewhereText }
    };

    /// <summary>The extension of a name, or null.</summary>
    public static TargetExtension? Find(string name) => All.FirstOrDefault(each => string.Equals(each.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>How a message ends that refuses something for want of an extension: "..., or add '--target-extension x', ...".</summary>
    public static string Hint(string extension)
    {
        return $"add '{BuildSelection.ExtensionOption} {extension}', which builds it as it is, for the hardware that takes it.";
    }
}
