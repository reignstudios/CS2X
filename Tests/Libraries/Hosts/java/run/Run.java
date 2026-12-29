package run;

/**
 * A host in Java that runs a program which was written as a library and does nothing else:
 * the program runs on a thread of the host, and the host ends with what CS2X_Main returned.
 * So such a library prints what the program prints as an executable.
 */
public final class Run
{
    private static volatile int result = -1;

    private Run()
    {
    }

    public static void main(java.lang.String[] args) throws java.lang.InterruptedException
    {
        java.lang.Thread program = new java.lang.Thread(() -> result = cs2x.Start.CS2X_Main(args));
        program.start();
        program.join();
        java.lang.System.exit(result);
    }
}
