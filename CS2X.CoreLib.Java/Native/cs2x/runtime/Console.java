package cs2x.runtime;

/**
 * System.Console and System.Environment.Exit.
 *
 * Text goes out as UTF-8 through one buffer per stream. System.out of Java flushes and locks
 * on every call, which is slow; this stream is flushed when the program ends, before anything
 * is written to standard error, and at every line when standard output is a terminal, as the
 * C runtime does.
 *
 * Each method writes as one step, so that a line one thread prints is not cut by another.
 */
public final class Console
{
    private static final java.io.PrintStream out = open(java.io.FileDescriptor.out);
    private static final java.io.PrintStream err = open(java.io.FileDescriptor.err);
    private static final boolean terminal = isTerminal();

    static
    {
        /* Also when the program ends through an error of Java itself. */
        java.lang.Runtime.getRuntime().addShutdownHook(new java.lang.Thread(Console::flush));
    }

    private Console()
    {
    }

    private static java.io.PrintStream open(java.io.FileDescriptor descriptor)
    {
        return new java.io.PrintStream(
            new java.io.BufferedOutputStream(new java.io.FileOutputStream(descriptor), 1 << 16),
            false, java.nio.charset.StandardCharsets.UTF_8);
    }

    private static boolean isTerminal()
    {
        java.io.Console console = java.lang.System.console();
        return console != null && console.isTerminal();
    }

    public static synchronized void write(java.lang.String text)
    {
        if (text != null) out.print(text);
    }

    public static synchronized void writeLine(java.lang.String text)
    {
        if (text != null) out.print(text);
        out.print('\n');
        if (terminal) out.flush();
    }

    public static synchronized void errorWriteLine(java.lang.String text)
    {
        out.flush();
        if (text != null) err.print(text);
        err.print('\n');
        err.flush();
    }

    public static synchronized void flush()
    {
        out.flush();
        err.flush();
    }

    /** Environment.Exit: ends the program at once, with what it has printed. */
    public static void exit(int code)
    {
        flush();
        java.lang.Runtime.getRuntime().exit(code);
    }
}
