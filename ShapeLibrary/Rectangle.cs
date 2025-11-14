using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary;

internal class Rectangle : IRectangle
{
    public float X { get; }

    public float Y { get; }

    public float Width { get; }

    public float Height { get; }

    private List<Vector>? _vertices = null;

    public List<Vector> Vertices
    {
        get
        {
            if (_vertices == null)
            {
                //Vector v0 = new Vector(X, Y);
                //Vector v1 = new Vector(X + Width, Y);
                //Vector v2 = new Vector(X + Width, Y + Height);
                //Vector v3 = new Vector(X, Y + Height);
                Vector v0 = new Vector(X - Width / 2, Y - Height / 2);
                Vector v1 = new Vector(X + Width / 2, Y - Height / 2);
                Vector v2 = new Vector(X + Width / 2, Y + Height) / 2;
                Vector v3 = new Vector(X - Width / 2, Y + Height / 2);

                _vertices = new List<Vector>() { v0, v1, v2, v3 };
            }
            return _vertices;
        }
    }

    public Colour Colour { get; }

    public Rectangle(float x, float y, float width, float height, Colour colour)
    {
        X = x;
        Y = y;
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentOutOfRangeException("Width and height of the rectangle cannot be less than 1");
        }
        Width = width;
        Height = height;
        Colour = colour;
    }
}
