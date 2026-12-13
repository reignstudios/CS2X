// The second file of the program of StaticConstructorTests: the files of a project are taken by
// path, so this type follows every type of StaticOrder.cs, whichever file the project lists first.

public static class Zero
{
    public static int Value = Program.Seed(0);
}