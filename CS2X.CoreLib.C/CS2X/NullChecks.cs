#if CS2X_NULL_CHECKS
namespace CS2X
{
    /// <summary>
    /// What library code written in C# does when a null check of its own fails: reading the value
    /// of a nullable value type that has none. The class only exists in a build with --null-checks.
    /// </summary>
    internal static class NullChecks
    {
        /// <summary>
        /// Called when the check fails, before it throws. It does nothing in a program; the tests
        /// of CS2X build with a macro that makes it report the failed check, as the checks of the
        /// native runtime do (CS2X_AUDIT in cs2x_runtime.h).
        /// </summary>
        [Native("cs2x_null_check_failed")]
        public static extern void Failed();
    }
}
#endif
