using System;

public static class Program
{
    // The methods differ in their names alone, so that the output of two configurations differs in nothing else.
    private static void ReadAsDebug() { Console.WriteLine("read"); }
    private static void ReadAsRelease() { Console.WriteLine("read"); }
    private static void ReadAsProfile() { Console.WriteLine("read"); }
    private static void ReadAsStaging() { Console.WriteLine("read"); }
    private static void ReadAsAnother() { Console.WriteLine("read"); }

    public static void Main()
    {
#if DEBUG
        ReadAsDebug();
#elif PROFILE
        ReadAsProfile();
#elif STAGING
        ReadAsStaging();
#elif NIGHTLY
        ReadAsAnother();
#else
        ReadAsRelease();
#endif
    }
}
