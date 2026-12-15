using System;
using System.Numerics;

// Vector2, Vector3, Vector4, Quaternion and Matrix4x4: what a program prints must be the same
// with SIMD, without it (cs2x --no-simd), as strict C89 and with every C compiler.

public class Body
{
    public string Name;
    public byte Kind;
    public Vector4 Position;
    public Quaternion Rotation;
    public bool Alive;
    public Matrix4x4 World;
    public Vector3 Velocity;
}

public static class Program
{
    private static void Show(string name, Matrix4x4 m)
    {
        Console.WriteLine(name + " =");
        Console.WriteLine("  " + m.M11 + " " + m.M12 + " " + m.M13 + " " + m.M14);
        Console.WriteLine("  " + m.M21 + " " + m.M22 + " " + m.M23 + " " + m.M24);
        Console.WriteLine("  " + m.M31 + " " + m.M32 + " " + m.M33 + " " + m.M34);
        Console.WriteLine("  " + m.M41 + " " + m.M42 + " " + m.M43 + " " + m.M44);
    }

    private static void Vectors2()
    {
        Console.WriteLine("-- Vector2");
        Vector2 a = new Vector2(3, 4);
        Vector2 b = new Vector2(-1, 0.5f);
        Console.WriteLine(a + " " + b + " " + new Vector2(7) + " " + Vector2.Zero + " " + Vector2.One + " " + Vector2.UnitX + " " + Vector2.UnitY);
        Console.WriteLine((a + b) + " " + (a - b) + " " + (a * b) + " " + (a * 2) + " " + (2 * a) + " " + (a / b) + " " + (a / 2) + " " + (-a));
        Console.WriteLine(Vector2.Dot(a, b) + " " + a.Length() + " " + a.LengthSquared() + " " + Vector2.Distance(a, b) + " " + Vector2.DistanceSquared(a, b));
        Console.WriteLine(Vector2.Normalize(a) + " " + Vector2.Min(a, b) + " " + Vector2.Max(a, b) + " " + Vector2.Abs(b) + " " + Vector2.SquareRoot(a));
        Console.WriteLine(Vector2.Clamp(a, Vector2.Zero, Vector2.One) + " " + Vector2.Lerp(a, b, 0.25f) + " " + Vector2.Reflect(a, Vector2.UnitY));
        Console.WriteLine((a == b) + " " + (a != b) + " " + a.Equals(new Vector2(3, 4)) + " " + (a.GetHashCode() == new Vector2(3, 4).GetHashCode()));
        a.X = 9;
        a.Y += 1;
        float[] array = new float[4];
        a.CopyTo(array, 1);
        Console.WriteLine(a + " " + array[0] + " " + array[1] + " " + array[2] + " " + array[3]);
    }

    private static void Vectors3()
    {
        Console.WriteLine("-- Vector3");
        Vector3 a = new Vector3(1, 2, 2);
        Vector3 b = new Vector3(-4, 0.5f, 8);
        Console.WriteLine(a + " " + b + " " + new Vector3(7) + " " + new Vector3(new Vector2(5, 6), 7) + " " + Vector3.Zero + " " + Vector3.One);
        Console.WriteLine(Vector3.UnitX + " " + Vector3.UnitY + " " + Vector3.UnitZ);
        Console.WriteLine((a + b) + " " + (a - b) + " " + (a * b) + " " + (a * 2) + " " + (2 * a) + " " + (a / b) + " " + (a / 2) + " " + (-a));
        Console.WriteLine(Vector3.Dot(a, b) + " " + Vector3.Cross(a, b) + " " + a.Length() + " " + a.LengthSquared() + " " + Vector3.Distance(a, b) + " " + Vector3.DistanceSquared(a, b));
        Console.WriteLine(Vector3.Normalize(a) + " " + Vector3.Min(a, b) + " " + Vector3.Max(a, b) + " " + Vector3.Abs(b) + " " + Vector3.SquareRoot(a));
        Console.WriteLine(Vector3.Clamp(b, Vector3.Zero, Vector3.One) + " " + Vector3.Lerp(a, b, 0.5f) + " " + Vector3.Reflect(a, Vector3.UnitZ));
        Console.WriteLine((a == b) + " " + (a != b) + " " + a.Equals(new Vector3(1, 2, 2)) + " " + (a.GetHashCode() == new Vector3(1, 2, 2).GetHashCode()));

        Matrix4x4 move = Matrix4x4.CreateTranslation(10, 20, 30) * Matrix4x4.CreateScale(2);
        Console.WriteLine(Vector3.Transform(a, move) + " " + Vector3.TransformNormal(a, move));
        Quaternion quarter = Quaternion.CreateFromYawPitchRoll(0, 0, 0) * new Quaternion(0, 0, 0.5f, 0.5f) * 2;
        Console.WriteLine(Vector3.Transform(new Vector3(1, 0, 0), new Quaternion(0, 0, 1, 0)) + " " + quarter);
    }

    private static void Vectors4()
    {
        Console.WriteLine("-- Vector4");
        Vector4 a = new Vector4(1, 2, 2, 4);
        Vector4 b = new Vector4(-4, 0.5f, 8, 0.25f);
        Console.WriteLine(a + " " + b + " " + new Vector4(7) + " " + Vector4.Zero + " " + Vector4.One + " " + default(Vector4));
        Console.WriteLine(Vector4.UnitX + " " + Vector4.UnitY + " " + Vector4.UnitZ + " " + Vector4.UnitW);
        Console.WriteLine(new Vector4(new Vector3(5, 6, 7), 8) + " " + new Vector4(new Vector2(5, 6), 7, 8));
        Console.WriteLine((a + b) + " " + (a - b) + " " + (a * b) + " " + (a * 2) + " " + (2 * a) + " " + (a / b) + " " + (a / 2) + " " + (-a));
        Console.WriteLine(Vector4.Add(a, b) + " " + Vector4.Subtract(a, b) + " " + Vector4.Multiply(a, b) + " " + Vector4.Multiply(a, 3) + " " + Vector4.Multiply(3, a) + " " + Vector4.Divide(a, b) + " " + Vector4.Divide(a, 4) + " " + Vector4.Negate(a));
        Console.WriteLine(Vector4.Dot(a, b) + " " + a.Length() + " " + a.LengthSquared() + " " + Vector4.Distance(a, b) + " " + Vector4.DistanceSquared(a, b));
        Console.WriteLine(Vector4.Normalize(a) + " " + Vector4.Min(a, b) + " " + Vector4.Max(a, b) + " " + Vector4.Abs(b) + " " + Vector4.SquareRoot(a));
        Console.WriteLine(Vector4.Clamp(b, Vector4.Zero, Vector4.One) + " " + Vector4.Lerp(a, b, 0.5f));
        Console.WriteLine((a == b) + " " + (a != b) + " " + a.Equals(new Vector4(1, 2, 2, 4)) + " " + (a.GetHashCode() == new Vector4(1, 2, 2, 4).GetHashCode()));

        a.X = 9;
        a.Y += 1;
        a.Z = a.W * 2;
        a.W = -a.X;
        Console.WriteLine(a + " " + a.X + " " + a.Y + " " + a.Z + " " + a.W);

        float[] array = new float[6];
        a.CopyTo(array, 1);
        Console.WriteLine(array[0] + " " + array[1] + " " + array[2] + " " + array[3] + " " + array[4] + " " + array[5]);

        Vector<float> lanes = Vector.AsVector(b) * new Vector<float>(2);
        Console.WriteLine(Vector.Sum(lanes) + " " + Vector.AsVector4(lanes));

        // Sums that depend on their order: the same with and without SIMD.
        Vector4 parts = new Vector4(1e8f, 1, -1e8f, 1);
        Console.WriteLine(Vector4.Dot(parts, Vector4.One) + " " + new Vector4(3, 0, 0, 4).Length());

        Matrix4x4 matrix = new Matrix4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);
        Console.WriteLine(Vector4.Transform(b, matrix) + " " + Vector4.Transform(new Vector3(1, 2, 3), matrix) + " " + Vector4.Transform(new Vector2(1, 2), matrix));
    }

    private static void Quaternions()
    {
        Console.WriteLine("-- Quaternion");
        Quaternion a = new Quaternion(1, 2, 3, 4);
        Quaternion b = new Quaternion(-0.5f, 0.25f, 2, 1);
        Console.WriteLine(a + " " + b + " " + Quaternion.Identity + " " + default(Quaternion));
        Console.WriteLine((a + b) + " " + (a - b) + " " + (-a) + " " + (a * 2) + " " + (a * b) + " " + (b * a) + " " + Quaternion.Concatenate(a, b));
        Console.WriteLine(Quaternion.Dot(a, b) + " " + a.LengthSquared() + " " + new Quaternion(2, 4, 4, 8).Length() + " " + Quaternion.Normalize(new Quaternion(2, 4, 4, 8)));
        Console.WriteLine(Quaternion.Conjugate(a) + " " + Quaternion.Inverse(new Quaternion(0, 0, 2, 0)) + " " + (a * Quaternion.Identity == a) + " " + Quaternion.Identity.IsIdentity + " " + a.IsIdentity);
        Console.WriteLine((a == b) + " " + (a != b) + " " + a.Equals(new Quaternion(1, 2, 3, 4)));
        a.W = a.X + a.Y;
        a.X = 0;
        Console.WriteLine(a.ToString());

        Quaternion none = Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0);
        Console.WriteLine(none + " " + Quaternion.CreateFromYawPitchRoll(0, 0, 0));
        Show("from rotation", Matrix4x4.CreateFromQuaternion(new Quaternion(0, 0, 1, 0)));
    }

    private static void Matrices()
    {
        Console.WriteLine("-- Matrix4x4");
        Matrix4x4 a = new Matrix4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);
        Matrix4x4 b = new Matrix4x4(2, 0, 0, 1, 0, 3, 0, 0, 0.5f, 0, 4, 0, 1, -2, 3, 1);
        Show("a * b", a * b);
        Show("b * a", b * a);
        Show("a + b", a + b);
        Show("a - b", a - b);
        Show("-b", -b);
        Show("b * 2", b * 2);
        Show("transpose", Matrix4x4.Transpose(a));
        Console.WriteLine((a * Matrix4x4.Identity == a) + " " + (Matrix4x4.Identity * a == a) + " " + (a == b) + " " + (a != b) + " " + a.Equals(a) + " " + Matrix4x4.Identity.IsIdentity + " " + a.IsIdentity);
        Console.WriteLine(a.GetDeterminant() + " " + b.GetDeterminant() + " " + b.Translation + " " + (a.GetHashCode() == Matrix4x4.Transpose(Matrix4x4.Transpose(a)).GetHashCode()));
        Console.WriteLine(b.ToString());

        // Numbers that divide without a rest, so that the inverse is the same on every processor.
        Matrix4x4 c = new Matrix4x4(2, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0.5f, 0, 1, -2, 3, 1);
        Matrix4x4 inverse;
        bool inverted = Matrix4x4.Invert(c, out inverse);
        Console.WriteLine(inverted + " " + c.GetDeterminant());
        Show("inverse", inverse);
        Show("c * inverse", c * inverse);
        Console.WriteLine(Matrix4x4.Invert(a, out inverse) + " " + (inverse == default(Matrix4x4)));

        Show("translation", Matrix4x4.CreateTranslation(new Vector3(1, 2, 3)));
        Show("scale", Matrix4x4.CreateScale(new Vector3(2, 3, 4)) * Matrix4x4.CreateScale(0.5f));
        Show("rotation x", Matrix4x4.CreateRotationX(0));
        Show("rotation y", Matrix4x4.CreateRotationY(0));
        Show("rotation z", Matrix4x4.CreateRotationZ(0));
        Show("look at", Matrix4x4.CreateLookAt(new Vector3(0, 0, 5), Vector3.Zero, Vector3.UnitY));
        Show("orthographic", Matrix4x4.CreateOrthographic(4, 2, 1, 5));

        b.Translation = new Vector3(7, 8, 9);
        b.M11 += 1;
        Console.WriteLine(b.Translation + " " + b.M11 + " " + b.M44);
    }

    // The types in objects and arrays: the collector must put them where a SIMD register can be
    // loaded from, and keep the references next to them.
    private static void Storage()
    {
        Console.WriteLine("-- storage");
        Body[] bodies = new Body[30];
        for (int i = 0; i < bodies.Length; i++)
        {
            Body body = new Body();
            body.Name = "body " + i;
            body.Kind = (byte)i;
            body.Position = new Vector4(i, i * 2, i * 3, 1);
            body.Rotation = new Quaternion(0, 0, 0, 1) * (i + 1);
            body.Alive = i % 2 == 0;
            body.World = Matrix4x4.CreateTranslation(i, 0, -i);
            body.Velocity = new Vector3(i, 1, 0.5f);
            bodies[i] = body;
        }
        GC.Collect();

        Vector4 positions = Vector4.Zero;
        Quaternion rotations = default(Quaternion);
        Vector3 velocities = Vector3.Zero;
        int names = 0;
        for (int i = 0; i < bodies.Length; i++)
        {
            Body body = bodies[i];
            positions += Vector4.Transform(body.Position, body.World);
            rotations += body.Rotation;
            velocities += body.Velocity;
            names += body.Name.Length + body.Kind + (body.Alive ? 1 : 0);
        }
        Console.WriteLine(positions + " " + rotations + " " + velocities + " " + names);

        Vector4[] array = new Vector4[7];
        for (int i = 0; i < array.Length; i++) array[i] = new Vector4(i, 1, 0.5f, -i);
        Vector4 sum = default(Vector4);
        for (int i = 0; i < array.Length; i++) sum += array[i] * array[i];
        array[3].Y = 100;
        Console.WriteLine(sum + " " + array[3] + " " + array[6]);

        Matrix4x4[] matrices = new Matrix4x4[5];
        for (int i = 0; i < matrices.Length; i++) matrices[i] = Matrix4x4.CreateScale(i + 1);
        Matrix4x4 product = Matrix4x4.Identity;
        for (int i = 0; i < matrices.Length; i++) product *= matrices[i];
        Show("product", product);
    }

    public static void Main()
    {
        Vectors2();
        Vectors3();
        Vectors4();
        Quaternions();
        Matrices();
        Storage();
        Console.WriteLine("done");
    }
}
