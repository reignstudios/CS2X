using System;
using System.IO;
using System.Text;

// System.IO.FileStream, with the bytes of a text from System.Text.Encoding.ASCII. The program
// makes its files in the folder it is started in, which the test empties first, and prints
// what .NET prints.
public static class Program
{
    private const string Name = "cs2x-files.bin";
    private const string Other = "cs2x-files-\u00e4\u4e2d.bin";

    private static string Text(byte[] bytes, int count)
    {
        string text = "";
        for (int i = 0; i < count; i++)
        {
            if (i != 0) text += " ";
            text += bytes[i];
        }
        return text;
    }

    // A character that is not printed shows as a bar.
    private static string Visible(string text)
    {
        string visible = "";
        for (int i = 0; i < text.Length; i++) visible += text[i] < ' ' || text[i] == '\u007f' ? '|' : text[i];
        return visible;
    }

    private static void State(string what, FileStream file)
    {
        Console.WriteLine(what + ": read " + file.CanRead + ", write " + file.CanWrite + ", seek " + file.CanSeek + ", length " + file.Length + ", position " + file.Position);
    }

    private static void Writes()
    {
        Console.WriteLine("Writing:");
        using (var file = new FileStream(Name, FileMode.Create, FileAccess.Write, FileShare.Read))
        {
            State("Made", file);
            byte[] header = Encoding.ASCII.GetBytes("P6\n4 2\n255\n");
            file.Write(header, 0, header.Length);
            file.WriteByte(200);
            byte[] data = { 1, 2, 3, 4, 5 };
            file.Write(data, 1, 3);
            file.Write(data, 0, 0);
            State("Written", file);
            file.Flush();
            State("Flushed", file);
        }
    }

    private static void Reads()
    {
        Console.WriteLine("Reading:");
        using (var file = new FileStream(Name, FileMode.Open, FileAccess.Read))
        {
            State("Opened", file);
            var buffer = new byte[32];
            int read = file.Read(buffer, 0, 11);
            Console.WriteLine(read + " bytes: " + Visible(Encoding.ASCII.GetString(buffer, 0, read)));
            Console.WriteLine("Byte " + file.ReadByte() + ", position " + file.Position);

            // A read past the end gives what is there, and then nothing.
            read = file.Read(buffer, 4, 20);
            Console.WriteLine(read + " bytes: " + Text(buffer, 8) + ", position " + file.Position);
            Console.WriteLine("At the end: " + file.Read(buffer, 0, 8) + " " + file.ReadByte());

            Console.WriteLine("Seek " + file.Seek(3, SeekOrigin.Begin) + " " + file.ReadByte() + ", " + file.Seek(2, SeekOrigin.Current) + " " + file.ReadByte() + ", " + file.Seek(-2, SeekOrigin.End) + " " + file.ReadByte());
            file.Position = 12;
            Console.WriteLine("Position " + file.Position + " " + file.ReadByte() + " " + file.Position);
        }
    }

    private static void Both()
    {
        Console.WriteLine("Reading and writing:");
        using (var file = new FileStream(Name, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            State("Opened", file);
            // A write straight after a read and a read straight after a write, which a file of C needs a seek for.
            Console.Write(file.ReadByte() + " " + file.ReadByte());
            file.WriteByte(88);
            Console.Write(" " + file.ReadByte());
            file.WriteByte(89);
            file.WriteByte(90);
            Console.WriteLine(" " + file.ReadByte() + ", position " + file.Position);

            file.Seek(0, SeekOrigin.End);
            file.WriteByte(7);
            file.Position = 0;
            var buffer = new byte[32];
            int read = file.Read(buffer, 0, buffer.Length);
            Console.WriteLine(read + " bytes: " + Text(buffer, read));
        }

        // The constructor without a FileAccess reads and writes.
        using (var file = new FileStream(Name, FileMode.OpenOrCreate))
        {
            State("OpenOrCreate of a file that is there", file);
        }
    }

    private static void Modes()
    {
        Console.WriteLine("Modes:");
        using (var file = new FileStream(Name, FileMode.Append))
        {
            State("Append", file);
            file.WriteByte(8);
            file.WriteByte(9);
            State("Appended", file);
        }

        using (var file = new FileStream(Name, FileMode.Truncate, FileAccess.Write))
        {
            State("Truncate", file);
        }

        using (var file = new FileStream(Other, FileMode.CreateNew, FileAccess.ReadWrite))
        {
            State("CreateNew", file);
            byte[] bytes = Encoding.ASCII.GetBytes("caf\u00e9 \u4e2d!");
            file.Write(bytes, 0, bytes.Length);
            file.Position = 0;
            var buffer = new byte[16];
            int read = file.Read(buffer, 0, buffer.Length);
            Console.WriteLine(read + " bytes: " + Text(buffer, read) + " = " + Encoding.ASCII.GetString(buffer, 0, read));
        }

        try
        {
            using (var file = new FileStream(Other, FileMode.CreateNew))
            {
                Console.WriteLine("CreateNew of a file that is there: made");
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("CreateNew of a file that is there: FileNotFoundException");
        }
        catch (IOException)
        {
            Console.WriteLine("CreateNew of a file that is there: IOException");
        }

        try
        {
            using (var file = new FileStream("cs2x-files-missing.bin", FileMode.Open, FileAccess.Read))
            {
                Console.WriteLine("Open of a file that is not there: opened");
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Open of a file that is not there: FileNotFoundException");
        }

        try
        {
            using (var file = new FileStream("cs2x-files-missing.bin", FileMode.Truncate, FileAccess.Write))
            {
                Console.WriteLine("Truncate of a file that is not there: opened");
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Truncate of a file that is not there: FileNotFoundException");
        }

        try
        {
            using (var file = new FileStream("cs2x-files-no-such-folder/file.bin", FileMode.Create))
            {
                Console.WriteLine("Create in a folder that is not there: made");
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Create in a folder that is not there: FileNotFoundException");
        }
        catch (IOException)
        {
            Console.WriteLine("Create in a folder that is not there: IOException");
        }

        var closed = new FileStream(Other, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        closed.Close();
        closed.Dispose();
        Console.WriteLine("Closed: read " + closed.CanRead + ", write " + closed.CanWrite + ", seek " + closed.CanSeek);
    }

    private static void Large()
    {
        // More than the buffer of a C library holds, in pieces and in one piece.
        Console.WriteLine("A megabyte:");
        var block = new byte[4096];
        for (int i = 0; i < block.Length; i++) block[i] = (byte)(i * 7);
        using (var file = new FileStream(Name, FileMode.Create, FileAccess.Write))
        {
            for (int i = 0; i < 256; i++) file.Write(block, 0, block.Length);
        }

        using (var file = new FileStream(Name, FileMode.Open, FileAccess.Read))
        {
            var all = new byte[(int)file.Length];
            int total = 0;
            int read;
            while ((read = file.Read(all, total, all.Length - total)) > 0) total += read;
            uint sum = 0;
            for (int i = 0; i < total; i++) sum = sum * 31 + all[i];
            Console.WriteLine(total + " bytes, sum " + sum);
        }
    }

    private static void Ascii()
    {
        Console.WriteLine("ASCII:");
        Encoding ascii = Encoding.ASCII;
        byte[] bytes = ascii.GetBytes("Hello, \u00e9\u4e2d~\u007f\u0080");
        Console.WriteLine(bytes.Length + ": " + Text(bytes, bytes.Length) + " " + ascii.GetByteCount("caf\u00e9"));
        var target = new byte[8];
        Console.WriteLine(ascii.GetBytes("abcdef", 2, 3, target, 4) + ": " + Text(target, target.Length));
        byte[] back = { 72, 105, 33, 127, 128, 255, 0, 65 };
        Console.WriteLine(Visible(ascii.GetString(back)) + " " + ascii.GetString(back, 1, 2) + " " + ascii.GetCharCount(back, 2, 5) + " " + ascii.GetString(back, 0, 0).Length + " " + ascii.GetBytes("").Length);
        Console.WriteLine(ReferenceEquals(ascii, Encoding.ASCII));
    }

    public static void Main()
    {
        Writes();
        Reads();
        Both();
        Modes();
        Large();
        Ascii();
    }
}
