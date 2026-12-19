using System;
using System.IO;
using System.Text;

// What --argument-checks finds in Math.Clamp, Math.Round, MathF.Round, FileStream and
// Encoding.ASCII: the exception .NET throws. The program passes bad arguments on purpose, so
// it is only ever built with argument checks. It makes its file in the folder it is started in.
public static class Program
{
    private delegate void Case();

    private const string Name = "cs2x-checked.bin";
    private static int s_minusOne = -1;
    private static byte[] s_none = null;
    private static string s_noText = null;
    private static FileStream s_reads;
    private static FileStream s_writes;
    private static FileStream s_closed;

    private static void Run(string name, Case body)
    {
        try
        {
            body();
            Console.WriteLine(name + ": accepted");
        }
        catch (ObjectDisposedException)
        {
            Console.WriteLine(name + ": ObjectDisposedException");
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine(name + ": ArgumentNullException");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine(name + ": ArgumentOutOfRangeException");
        }
        catch (ArgumentException)
        {
            Console.WriteLine(name + ": ArgumentException");
        }
        catch (NotSupportedException)
        {
            Console.WriteLine(name + ": NotSupportedException");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine(name + ": FileNotFoundException");
        }
        catch (IOException)
        {
            Console.WriteLine(name + ": IOException");
        }
    }

    private static void ClampInOrder() { Console.WriteLine("  " + Math.Clamp(5, 1, 10) + " " + Math.Clamp(5, 7, 7)); }
    private static void ClampInt() { Console.WriteLine("  " + Math.Clamp(5, 10, 1)); }
    private static void ClampLong() { Console.WriteLine("  " + Math.Clamp(5L, 10L, 1L)); }
    private static void ClampFloat() { Console.WriteLine("  " + Math.Clamp(5.0f, 10.0f, 1.0f)); }
    private static void ClampDouble() { Console.WriteLine("  " + Math.Clamp(5.0, 10.0, 1.0)); }

    private static void RoundDigits() { Console.WriteLine("  " + Math.Round(1.23456, 15) + " " + Math.Round(1.5, 0) + " " + MathF.Round(1.25f, 6)); }
    private static void RoundTooMany() { Console.WriteLine("  " + Math.Round(1.5, 16)); }
    private static void RoundNegative() { Console.WriteLine("  " + Math.Round(1.5, s_minusOne)); }
    private static void RoundFloatTooMany() { Console.WriteLine("  " + MathF.Round(1.5f, 7)); }

    private static void OpenNull() { new FileStream(s_noText, FileMode.Open).Dispose(); }
    private static void OpenEmpty() { new FileStream("", FileMode.Open).Dispose(); }
    private static void OpenNoMode() { new FileStream(Name, (FileMode)0).Dispose(); }
    private static void OpenNoAccess() { new FileStream(Name, FileMode.Open, (FileAccess)0).Dispose(); }
    private static void CreateToRead() { new FileStream(Name, FileMode.Create, FileAccess.Read).Dispose(); }
    private static void TruncateToRead() { new FileStream(Name, FileMode.Truncate, FileAccess.Read).Dispose(); }
    private static void AppendToRead() { new FileStream(Name, FileMode.Append, FileAccess.ReadWrite).Dispose(); }

    private static void ReadOfWritten() { s_writes.Read(new byte[4], 0, 4); }
    private static void ReadByteOfWritten() { s_writes.ReadByte(); }
    private static void WriteOfRead() { s_reads.Write(new byte[4], 0, 4); }
    private static void WriteByteOfRead() { s_reads.WriteByte(1); }
    private static void ReadNull() { s_reads.Read(s_none, 0, 1); }
    private static void ReadNegative() { s_reads.Read(new byte[4], s_minusOne, 1); }
    private static void ReadTooMany() { s_reads.Read(new byte[4], 2, 3); }
    private static void ReadWhole() { Console.WriteLine("  " + s_reads.Read(new byte[4], 0, 4) + " " + s_reads.Read(new byte[4], 4, 0)); }
    private static void WriteNull() { s_writes.Write(s_none, 0, 1); }
    private static void WriteTooMany() { s_writes.Write(new byte[4], 0, 5); }
    private static void SeekNowhere() { s_reads.Seek(0, (SeekOrigin)3); }

    private static void ClosedRead() { s_closed.Read(new byte[4], 0, 4); }
    private static void ClosedReadByte() { s_closed.ReadByte(); }
    private static void ClosedWrite() { s_closed.Write(new byte[4], 0, 4); }
    private static void ClosedWriteByte() { s_closed.WriteByte(1); }
    private static void ClosedLength() { Console.WriteLine("  " + s_closed.Length); }
    private static void ClosedPosition() { Console.WriteLine("  " + s_closed.Position); }
    private static void ClosedSeek() { s_closed.Seek(0, SeekOrigin.Begin); }
    private static void ClosedFlush() { s_closed.Flush(); }
    private static void ClosedClose() { s_closed.Close(); }

    private static void BytesOfNull() { Encoding.ASCII.GetBytes(s_noText); }
    private static void CountOfNull() { Encoding.ASCII.GetByteCount(s_noText); }
    private static void BytesPastTheText() { Encoding.ASCII.GetBytes("abc", 1, 3, new byte[8], 0); }
    private static void BytesBeforeTheText() { Encoding.ASCII.GetBytes("abc", s_minusOne, 1, new byte[8], 0); }
    private static void BytesIntoNull() { Encoding.ASCII.GetBytes("abc", 0, 3, s_none, 0); }
    private static void BytesPastTheArray() { Encoding.ASCII.GetBytes("abc", 0, 3, new byte[4], 5); }
    private static void BytesWithoutRoom() { Encoding.ASCII.GetBytes("abc", 0, 3, new byte[4], 2); }
    private static void BytesThatFit() { Console.WriteLine("  " + Encoding.ASCII.GetBytes("abc", 0, 3, new byte[4], 1) + " " + Encoding.ASCII.GetBytes("abc", 3, 0, new byte[4], 4)); }
    private static void TextOfNull() { Encoding.ASCII.GetString(s_none); }
    private static void TextPastTheArray() { Encoding.ASCII.GetString(new byte[4], 2, 3); }
    private static void TextBeforeTheArray() { Encoding.ASCII.GetString(new byte[4], s_minusOne, 1); }
    private static void CharsPastTheArray() { Encoding.ASCII.GetCharCount(new byte[4], 0, 5); }

    public static void Main()
    {
        Console.WriteLine("Math:");
        Run("Clamp in order", ClampInOrder);
        Run("Clamp of int with the least above the most", ClampInt);
        Run("Clamp of long with the least above the most", ClampLong);
        Run("Clamp of float with the least above the most", ClampFloat);
        Run("Clamp of double with the least above the most", ClampDouble);
        Run("Round to digits", RoundDigits);
        Run("Round to 16 digits", RoundTooMany);
        Run("Round to -1 digits", RoundNegative);
        Run("Round of float to 7 digits", RoundFloatTooMany);

        Console.WriteLine("Opening a file:");
        using (var file = new FileStream(Name, FileMode.Create, FileAccess.Write))
        {
            file.Write(new byte[] { 1, 2, 3, 4, 5, 6 }, 0, 6);
        }
        Run("A null name", OpenNull);
        Run("An empty name", OpenEmpty);
        Run("No mode", OpenNoMode);
        Run("No access", OpenNoAccess);
        Run("Create to read", CreateToRead);
        Run("Truncate to read", TruncateToRead);
        Run("Append to read and write", AppendToRead);

        Console.WriteLine("Reading and writing:");
        s_reads = new FileStream(Name, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        s_writes = new FileStream(Name, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
        Run("Read of a file that is written", ReadOfWritten);
        Run("ReadByte of a file that is written", ReadByteOfWritten);
        Run("Write of a file that is read", WriteOfRead);
        Run("WriteByte of a file that is read", WriteByteOfRead);
        Run("Read into null", ReadNull);
        Run("Read before the array", ReadNegative);
        Run("Read past the array", ReadTooMany);
        Run("Read of the whole array", ReadWhole);
        Run("Write of null", WriteNull);
        Run("Write past the array", WriteTooMany);
        Run("Seek from nowhere", SeekNowhere);
        s_reads.Dispose();
        s_writes.Dispose();

        Console.WriteLine("A closed file:");
        s_closed = new FileStream(Name, FileMode.Open);
        s_closed.Dispose();
        Run("Read", ClosedRead);
        Run("ReadByte", ClosedReadByte);
        Run("Write", ClosedWrite);
        Run("WriteByte", ClosedWriteByte);
        Run("Length", ClosedLength);
        Run("Position", ClosedPosition);
        Run("Seek", ClosedSeek);
        Run("Flush", ClosedFlush);
        Run("Close", ClosedClose);

        Console.WriteLine("ASCII:");
        Run("Bytes of null", BytesOfNull);
        Run("Byte count of null", CountOfNull);
        Run("Bytes past the text", BytesPastTheText);
        Run("Bytes before the text", BytesBeforeTheText);
        Run("Bytes into null", BytesIntoNull);
        Run("Bytes past the array", BytesPastTheArray);
        Run("Bytes without room", BytesWithoutRoom);
        Run("Bytes that fit", BytesThatFit);
        Run("Text of null", TextOfNull);
        Run("Text past the array", TextPastTheArray);
        Run("Text before the array", TextBeforeTheArray);
        Run("Characters past the array", CharsPastTheArray);
    }
}
