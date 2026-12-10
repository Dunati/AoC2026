using System;
using System.Numerics;

public readonly record struct Vector2i(int X, int Y)
    : IAdditionOperators<Vector2i, Vector2i, Vector2i>,
      ISubtractionOperators<Vector2i, Vector2i, Vector2i>,
      IUnaryNegationOperators<Vector2i, Vector2i>,
      IMultiplyOperators<Vector2i, int, Vector2i>,
      IDivisionOperators<Vector2i, int, Vector2i>
{
    public static Vector2i Zero => new(0, 0);
    public static Vector2i One => new(1, 1);
    public static Vector2i Up => new(0, 1);
    public static Vector2i Down => new(0, -1);
    public static Vector2i Left => new(-1, 0);
    public static Vector2i Right => new(1, 0);

    public int LengthSquared => (X * X) + (Y * Y);
    public double Length => Math.Sqrt(LengthSquared);

    public Vector2i RotateLeft() => new(-Y, X);
    public Vector2i RotateRight() => new(Y, -X);
    public Vector2i Rotate180() => new(-X, -Y);

    public Vector2 ToVector2() => new(X, Y);

    public static int Dot(Vector2i a, Vector2i b) => (a.X * b.X) + (a.Y * b.Y);
    public static int ManhattanDistance(Vector2i a, Vector2i b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    public static double Distance(Vector2i a, Vector2i b) => (a - b).Length;

    public static Vector2i operator +(Vector2i left, Vector2i right) => new(left.X + right.X, left.Y + right.Y);
    public static Vector2i operator -(Vector2i left, Vector2i right) => new(left.X - right.X, left.Y - right.Y);
    public static Vector2i operator -(Vector2i value) => new(-value.X, -value.Y);
    public static Vector2i operator *(Vector2i left, int right) => new(left.X * right, left.Y * right);
    public static Vector2i operator *(int left, Vector2i right) => new(left * right.X, left * right.Y);
    public static Vector2i operator /(Vector2i left, int right) => new(left.X / right, left.Y / right);

    public static implicit operator Vector2i((int X, int Y) tuple) => new(tuple.X, tuple.Y);

    public override string ToString()
    {
        return $"{X},{Y}";
    }
}