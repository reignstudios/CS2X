// A program of the tests of CS2X: it creates the shaders of a built .shader file on a real Direct3D 8 or
// Direct3D 9 device, draws one triangle list with them and reads a pixel back.
//
// Direct3D 8 exists for 32-bit programs alone (d3d8.dll), so the tests cannot call it themselves. They run
// this file in the 32-bit Windows PowerShell every Windows has (Add-Type compiles it), which is why it is
// written in the C# of that compiler (C# 5) and is no part of any project. See Direct3DDevice.cs of the tests.
//
// It reads a job, a text file with one step on each line, and prints what each call of Direct3D returned:
//
//   api 8 | 9
//   vs <file>                         the vertex program, as CreateVertexShader takes it
//   ps <file>                         the pixel program
//   declaration <file>                Direct3D 8: the vertex declaration (DWORDs). Direct3D 9: D3DVERTEXELEMENT9s
//   vertices <file> <stride> <count>  the vertex buffer; without the line nothing is drawn
//   vsconst <register> <file>         float registers of the vertex stage (16 bytes each)
//   psconst <register> <file>         float registers of the pixel stage
//   texture <stage> <width> <height> <file>   a texture of A8R8G8B8
//   pixel <x> <y>                     a pixel of the back buffer to print after the draw
//
// The numbers of Direct3D 9 (the version Direct3DCreate9 is given, the places of the methods, the fields of
// D3DPRESENT_PARAMETERS, the flags) are those of d3d9.h of the DirectX SDK of June 2010, and a test compares
// them with that file where the SDK is installed. That SDK has no header of Direct3D 8: its numbers are those
// of d3d8.h of the DirectX 8.1 SDK (version 220), and that the device draws is what checks them.
//
// Windows gives no Direct3D 8 or 9 device to a program whose desktop is not the one on the screen: while the
// screen saver runs, while the session is locked, while a prompt of Windows is up (CreateDevice returns
// D3DERR_NOTAVAILABLE, 8876086A). The program then prints what it sees of that ("state ..."), so that the test
// can say why nothing was drawn.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

public static class Loader
{
    [DllImport("d3d8.dll")] private static extern IntPtr Direct3DCreate8(uint sdkVersion);
    [DllImport("d3d9.dll")] private static extern IntPtr Direct3DCreate9(uint sdkVersion);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateWindowExW(uint exStyle, string className, string name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] private static extern int DestroyWindow(IntPtr window);
    [DllImport("user32.dll")] private static extern bool SystemParametersInfoW(uint action, uint param, out int value, uint winIni);
    [DllImport("user32.dll")] private static extern IntPtr OpenInputDesktop(uint flags, bool inherit, uint access);
    [DllImport("user32.dll")] private static extern bool CloseDesktop(IntPtr desktop);
    [DllImport("user32.dll")] private static extern IntPtr GetThreadDesktop(uint thread);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetUserObjectInformationW(IntPtr handle, int index, System.Text.StringBuilder text, int bytes, out int needed);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();

    // Every method of the two APIs takes its object and values of four bytes (a float as its bits), and returns four.
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F0(IntPtr self);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F1(IntPtr self, int a);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F2(IntPtr self, int a, int b);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F3(IntPtr self, int a, int b, int c);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F4(IntPtr self, int a, int b, int c, int d);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F5(IntPtr self, int a, int b, int c, int d, int e);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F6(IntPtr self, int a, int b, int c, int d, int e, int f);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F7(IntPtr self, int a, int b, int c, int d, int e, int f, int g);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int F8(IntPtr self, int a, int b, int c, int d, int e, int f, int g, int h);

    private static int Call(IntPtr self, int method, params int[] a)
    {
        IntPtr function = Marshal.ReadIntPtr(Marshal.ReadIntPtr(self), method * IntPtr.Size);
        switch (a.Length)
        {
            case 0: return ((F0)Marshal.GetDelegateForFunctionPointer(function, typeof(F0)))(self);
            case 1: return ((F1)Marshal.GetDelegateForFunctionPointer(function, typeof(F1)))(self, a[0]);
            case 2: return ((F2)Marshal.GetDelegateForFunctionPointer(function, typeof(F2)))(self, a[0], a[1]);
            case 3: return ((F3)Marshal.GetDelegateForFunctionPointer(function, typeof(F3)))(self, a[0], a[1], a[2]);
            case 4: return ((F4)Marshal.GetDelegateForFunctionPointer(function, typeof(F4)))(self, a[0], a[1], a[2], a[3]);
            case 5: return ((F5)Marshal.GetDelegateForFunctionPointer(function, typeof(F5)))(self, a[0], a[1], a[2], a[3], a[4]);
            case 6: return ((F6)Marshal.GetDelegateForFunctionPointer(function, typeof(F6)))(self, a[0], a[1], a[2], a[3], a[4], a[5]);
            case 7: return ((F7)Marshal.GetDelegateForFunctionPointer(function, typeof(F7)))(self, a[0], a[1], a[2], a[3], a[4], a[5], a[6]);
            default: return ((F8)Marshal.GetDelegateForFunctionPointer(function, typeof(F8)))(self, a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7]);
        }
    }

    /// <summary>The numbers of the methods the two APIs have under other numbers (d3d8.h, d3d9.h).</summary>
    private sealed class Methods
    {
        public int DisplayMode, CreateDevice, BackBuffer, CreateTexture, CreateVertexBuffer, BeginScene, EndScene, Clear, SetRenderState, SetTexture, DrawPrimitive;
        public int CreateVertexShader, SetVertexShader, SetVertexConstant, SetStreamSource, CreatePixelShader, SetPixelShader, SetPixelConstant;
        public int CreateDeclaration, SetDeclaration, TextureLock, TextureUnlock, SurfaceLock, SurfaceUnlock;
    }

    private static readonly Methods Of8 = new Methods
    {
        DisplayMode = 8, CreateDevice = 15, BackBuffer = 16, CreateTexture = 20, CreateVertexBuffer = 23, BeginScene = 34, EndScene = 35, Clear = 36, SetRenderState = 50, SetTexture = 61, DrawPrimitive = 70,
        CreateVertexShader = 75, SetVertexShader = 76, SetVertexConstant = 79, SetStreamSource = 83, CreatePixelShader = 87, SetPixelShader = 88, SetPixelConstant = 91,
        TextureLock = 16, TextureUnlock = 17, SurfaceLock = 9, SurfaceUnlock = 10
    };

    private static readonly Methods Of9 = new Methods
    {
        DisplayMode = 8, CreateDevice = 16, BackBuffer = 18, CreateTexture = 23, CreateVertexBuffer = 26, BeginScene = 41, EndScene = 42, Clear = 43, SetRenderState = 57, SetTexture = 65, DrawPrimitive = 81,
        CreateVertexShader = 91, SetVertexShader = 92, SetVertexConstant = 94, SetStreamSource = 100, CreatePixelShader = 106, SetPixelShader = 107, SetPixelConstant = 109,
        CreateDeclaration = 86, SetDeclaration = 87, TextureLock = 19, TextureUnlock = 20, SurfaceLock = 13, SurfaceUnlock = 14
    };

    private const int BufferLock = 11, BufferUnlock = 12, Release = 2;
    private const int Size = 64;

    private static readonly List<GCHandle> pinned = new List<GCHandle>();

    private static int Pin(byte[] bytes)
    {
        GCHandle handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        pinned.Add(handle);
        return (int)handle.AddrOfPinnedObject();
    }

    private static int Out(out IntPtr memory)
    {
        memory = Marshal.AllocHGlobal(16);
        Marshal.WriteInt64(memory, 0);
        Marshal.WriteInt64(memory, 8, 0);
        return (int)memory;
    }

    private static string DesktopName(IntPtr desktop)
    {
        if (desktop == IntPtr.Zero) return "(none)";
        var text = new System.Text.StringBuilder(256);
        int needed;
        // UOI_NAME
        return GetUserObjectInformationW(desktop, 2, text, 512, out needed) && text.Length > 0 ? text.ToString() : "(unnamed)";
    }

    /// <summary>What a test needs to say why there is no device: whether the screen saver runs, and the desktop of this program and the one on the screen.</summary>
    private static void SayState()
    {
        int saver;
        // SPI_GETSCREENSAVERRUNNING
        if (!SystemParametersInfoW(0x0072, 0, out saver, 0)) saver = 0;
        Console.WriteLine("state saver " + (saver != 0 ? 1 : 0));
        // DESKTOP_READOBJECTS. The desktop of a locked session is not opened by a program of the user.
        IntPtr shown = OpenInputDesktop(0, false, 0x0001);
        Console.WriteLine("state desktop " + DesktopName(GetThreadDesktop(GetCurrentThreadId())) + " shown " + DesktopName(shown));
        if (shown != IntPtr.Zero) CloseDesktop(shown);
    }

    private static void Say(string what, int result)
    {
        Console.WriteLine(what + " " + ((uint)result).ToString("X8", CultureInfo.InvariantCulture));
    }

    private static int Number(string text)
    {
        return int.Parse(text, CultureInfo.InvariantCulture);
    }

    public static void Run(string jobFile)
    {
        try
        {
            Work(File.ReadAllLines(jobFile));
        }
        catch (Exception exception)
        {
            Console.WriteLine("failed " + exception.GetType().Name + ": " + exception.Message);
        }
    }

    private static void Work(string[] job)
    {
        int api = 0;
        foreach (string line in job) if (line.StartsWith("api ", StringComparison.Ordinal)) api = Number(line.Substring(4));
        if (api != 8 && api != 9) throw new InvalidOperationException("the job names no API");
        Methods m = api == 8 ? Of8 : Of9;

        IntPtr direct3D = api == 8 ? Direct3DCreate8(220) : Direct3DCreate9(32);
        if (direct3D == IntPtr.Zero)
        {
            Console.WriteLine("device none: Direct3DCreate" + api + " returned nothing");
            SayState();
            return;
        }

        IntPtr mode;
        int result = Call(direct3D, m.DisplayMode, 0, Out(out mode));
        int format = Marshal.ReadInt32(mode, 12);
        IntPtr window = CreateWindowExW(0, "STATIC", "CS2X shader test", 0, 0, 0, Size, Size, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

        // D3DPRESENT_PARAMETERS: Direct3D 9 has one field more, the quality of multisampling, in front of the swap effect.
        int[] present = api == 8
            ? new[] { Size, Size, format, 1, 0, 1, (int)window, 1, 0, 0, 1, 0, 0 }
            : new[] { Size, Size, format, 1, 0, 0, 1, (int)window, 1, 0, 0, 1, 0, 0 };
        IntPtr parameters = Marshal.AllocHGlobal(present.Length * 4);
        IntPtr created;
        int place = Out(out created);
        IntPtr device = IntPtr.Zero;
        // Hardware vertex processing, and software where the device has none.
        foreach (int behavior in new[] { 0x40, 0x20 })
        {
            Marshal.Copy(present, 0, parameters, present.Length);
            result = Call(direct3D, m.CreateDevice, 0, 1, (int)window, behavior, (int)parameters, place);
            device = Marshal.ReadIntPtr(created);
            if (result >= 0 && device != IntPtr.Zero) break;
        }
        if (result < 0 || device == IntPtr.Zero)
        {
            Console.WriteLine("device none: CreateDevice returned " + ((uint)result).ToString("X8", CultureInfo.InvariantCulture));
            SayState();
            return;
        }
        Console.WriteLine("device " + api);

        int vertexShader = 0, pixelShader = 0, declaration = 0, stride = 0, count = 0;
        IntPtr buffer = IntPtr.Zero;
        bool vertexCreated = false, pixelCreated = false, drawn = false;
        var later = new List<string[]>();
        foreach (string line in job)
        {
            string[] words = line.Split(new[] { ' ' }, 5);
            IntPtr got;
            switch (words[0])
            {
                case "declaration":
                    declaration = Pin(File.ReadAllBytes(line.Substring(12)));
                    if (api == 9)
                    {
                        result = Call(device, m.CreateDeclaration, declaration, Out(out got));
                        Say("declaration", result);
                        declaration = (int)Marshal.ReadIntPtr(got);
                    }
                    break;
                case "vs":
                    result = api == 8
                        ? Call(device, m.CreateVertexShader, declaration, Pin(File.ReadAllBytes(line.Substring(3))), Out(out got), 0)
                        : Call(device, m.CreateVertexShader, Pin(File.ReadAllBytes(line.Substring(3))), Out(out got));
                    Say("vs", result);
                    vertexShader = Marshal.ReadInt32(got);
                    vertexCreated = result >= 0;
                    break;
                case "ps":
                    result = Call(device, m.CreatePixelShader, Pin(File.ReadAllBytes(line.Substring(3))), Out(out got));
                    Say("ps", result);
                    pixelShader = Marshal.ReadInt32(got);
                    pixelCreated = result >= 0;
                    break;
                case "vertices":
                {
                    words = line.Split(' ');
                    byte[] data = File.ReadAllBytes(string.Join(" ", words, 3, words.Length - 3));
                    stride = Number(words[1]);
                    count = Number(words[2]);
                    result = api == 8
                        ? Call(device, m.CreateVertexBuffer, data.Length, 0, 0, 1, Out(out got))
                        : Call(device, m.CreateVertexBuffer, data.Length, 0, 0, 1, Out(out got), 0);
                    Say("buffer", result);
                    buffer = Marshal.ReadIntPtr(got);
                    IntPtr memory;
                    result = Call(buffer, BufferLock, 0, 0, Out(out memory), 0);
                    Marshal.Copy(data, 0, Marshal.ReadIntPtr(memory), data.Length);
                    Call(buffer, BufferUnlock);
                    break;
                }
                case "vsconst":
                case "psconst":
                case "texture":
                case "pixel":
                    later.Add(line.Split(' '));
                    break;
            }
        }

        if (buffer != IntPtr.Zero && vertexCreated && pixelCreated)
        {
            // No culling, no depth test: the one triangle is drawn whichever way it turns.
            Call(device, m.SetRenderState, 22, 1);
            Call(device, m.SetRenderState, 7, 0);
            Say("clear", Call(device, m.Clear, 0, 0, 1, unchecked((int)0xFF0000FF), BitConverter.ToInt32(BitConverter.GetBytes(1f), 0), 0));
            Say("begin", Call(device, m.BeginScene));
            if (api == 8)
            {
                Say("stream", Call(device, m.SetStreamSource, 0, (int)buffer, stride));
            }
            else
            {
                Say("stream", Call(device, m.SetStreamSource, 0, (int)buffer, 0, stride));
                Say("set-declaration", Call(device, m.SetDeclaration, declaration));
            }
            Say("set-vs", Call(device, m.SetVertexShader, vertexShader));
            Say("set-ps", Call(device, m.SetPixelShader, pixelShader));
            foreach (string[] words in later)
            {
                if (words[0] == "vsconst" || words[0] == "psconst")
                {
                    byte[] data = File.ReadAllBytes(string.Join(" ", words, 2, words.Length - 2));
                    Say(words[0], Call(device, words[0] == "vsconst" ? m.SetVertexConstant : m.SetPixelConstant, Number(words[1]), Pin(data), data.Length / 16));
                }
                else if (words[0] == "texture")
                {
                    int width = Number(words[2]), height = Number(words[3]);
                    byte[] data = File.ReadAllBytes(string.Join(" ", words, 4, words.Length - 4));
                    IntPtr got, locked;
                    result = api == 8
                        ? Call(device, m.CreateTexture, width, height, 1, 0, 21, 1, Out(out got))
                        : Call(device, m.CreateTexture, width, height, 1, 0, 21, 1, Out(out got), 0);
                    Say("texture", result);
                    IntPtr texture = Marshal.ReadIntPtr(got);
                    Call(texture, m.TextureLock, 0, Out(out locked), 0, 0);
                    int pitch = Marshal.ReadInt32(locked);
                    IntPtr bits = Marshal.ReadIntPtr(locked, 4);
                    for (int row = 0; row < height; row++) Marshal.Copy(data, row * width * 4, new IntPtr((int)bits + (row * pitch)), width * 4);
                    Call(texture, m.TextureUnlock, 0);
                    Say("set-texture", Call(device, m.SetTexture, Number(words[1]), (int)texture));
                }
            }
            Say("draw", Call(device, m.DrawPrimitive, 4, 0, count / 3));
            Say("end", Call(device, m.EndScene));
            drawn = true;
        }

        if (drawn)
        {
            IntPtr got, locked;
            result = api == 8 ? Call(device, m.BackBuffer, 0, 0, Out(out got)) : Call(device, m.BackBuffer, 0, 0, 0, Out(out got));
            Say("back-buffer", result);
            IntPtr surface = Marshal.ReadIntPtr(got);
            result = Call(surface, m.SurfaceLock, Out(out locked), 0, 0x10);
            Say("lock", result);
            if (result >= 0)
            {
                int pitch = Marshal.ReadInt32(locked);
                IntPtr bits = Marshal.ReadIntPtr(locked, 4);
                foreach (string[] words in later)
                {
                    if (words[0] != "pixel") continue;
                    int x = Number(words[1]), y = Number(words[2]);
                    Console.WriteLine("pixel " + x + " " + y + " " + ((uint)Marshal.ReadInt32(bits, (y * pitch) + (x * 4))).ToString("X8", CultureInfo.InvariantCulture));
                }
                Call(surface, m.SurfaceUnlock);
            }
            Call(surface, Release);
        }

        Call(device, Release);
        Call(direct3D, Release);
        DestroyWindow(window);
        foreach (GCHandle handle in pinned) handle.Free();
        pinned.Clear();
        Console.WriteLine("done");
    }
}
