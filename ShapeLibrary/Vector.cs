using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary;

public struct Vector
{
    public float X { get; }
    public float Y { get; }

    public Vector(float x, float y)
    {
        X = x;
        Y = y;
    }

    public Vector(Vector v)
    {
        X = v.X;
        Y = v.Y;
    }

    public static Vector operator +(Vector v1, Vector v2)
    {
        return new Vector(v1.X + v2.X,  v1.Y + v2.Y);
    }

    public static Vector operator -(Vector v1, Vector v2)
    {
        return new Vector(v1.X - v2.X, v1.Y - v2.Y);
    }

    public static Vector operator *(Vector v, float scalar)
    {
        return new Vector(v.X * scalar, v.Y * scalar);
    }

    public static Vector operator *(float scalar, Vector v)
    {
        return v * scalar;
    }

    public static Vector operator /(Vector v, float scalar)
    {
        return new Vector(v.X / scalar, v.Y / scalar);
    }

    public static Vector operator /(float scalar, Vector v)
    {
        return v / scalar;
    }

    public static float Magnitude(Vector v)
    {
        if (v.X == 0 && v.Y == 0) return 0;
        return (float)Math.Sqrt((v.X * v.X) + (v.Y * v.Y));
    }

    // return vector with magnitude of 1
    public static Vector Normalize(Vector v)
    {
        float magnitude = Magnitude(v);
        if (magnitude == 0) throw new DivideByZeroException("Cannot normalize a zero vector");

        return new Vector(v.X / magnitude, v.Y / magnitude);
    }

    public override string ToString()
    {
        return $"v = ({X}, {Y})";
    }

}
