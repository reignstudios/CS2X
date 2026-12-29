package cs2x.runtime;

/**
 * What a program that is built as a library shares with its host (cs2x.Start of a library:
 * CS2X_Main, CS2X_Shutdown).
 *
 * Every program has this class: Environment.HasShutdownStarted reads the flag, and in a
 * program that is an executable nothing sets it.
 */
public final class Library
{
    /** True once the host has asked the program to end (CS2X_Shutdown). Any thread writes it, and any thread reads it. */
    public static volatile boolean shutdown;

    private Library()
    {
    }
}
