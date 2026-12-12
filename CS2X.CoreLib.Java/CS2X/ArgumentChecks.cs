#if CS2X_ARGUMENT_CHECKS
namespace CS2X
{
    /// <summary>
    /// What library code written in C# does when it finds a bad argument. CS2X builds for maximum
    /// performance by default, so argument validation is opt-in for the library as it is for
    /// generated code: it is written inside "#if CS2X_ARGUMENT_CHECKS", the symbol of the build
    /// option --argument-checks, and this class only exists in such a build.
    /// </summary>
    internal static class ArgumentChecks
    {
        /// <summary>
        /// Called when an argument check fails, before it throws. It does nothing in a program; the
        /// tests of CS2X build with a macro that makes it report the failed check, as the checks of
        /// the native runtime do (CS2X_AUDIT in cs2x_runtime.h).
        /// </summary>
        [Native("cs2x.runtime.Checks.argumentCheckFailed")]
        public static extern void Failed();

        /// <summary>Raises ArgumentNullException for an argument that was found to be null.</summary>
        public static void ThrowNull(string name)
        {
            Failed();
            throw new System.ArgumentNullException(name);
        }
    }
}
#endif
