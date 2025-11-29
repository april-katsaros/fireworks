using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary;

internal class Triangle : ITriangle
{
    public float X { get; }
    public float Y { get; }
    public float Base { get; }
    public float Height { get; }
    private List<Vector>? _vertices = null;
    public List<Vector> Vertices
    {
        get
        {
            if (_vertices == null)
            {
                Vector v0 = new Vector(X, Y - Height / 2);
                Vector v1 = new Vector(X + Base / 2, Y + Height / 2);
                Vector v2 = new Vector(X - Base / 2, Y + Height / 2);
                
                _vertices = new List<Vector>() { v0, v1, v2 };
            }
            return _vertices;
        }

        set
        {
            _vertices = value;
        }
    }

    public Colour Colour { get; }

    public Triangle(float x, float y, float baseLength, float height, Colour colour)
    {
        X = x;
        Y = y;
        if (baseLength <= 0 || height <= 0)
        {
            throw new ArgumentOutOfRangeException("Base and height of the triangle cannot be less than 1");
        }
        Base = baseLength;
        Height = height;
        Colour = colour;
    }
}
