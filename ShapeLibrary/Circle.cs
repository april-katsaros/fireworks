using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

[assembly: InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLibrary;

internal class Circle : ICircle
{
    public float Radius { get; }
    public Vector Center { get; set;  }
    private const double _angle = 2 * Math.PI;
    private const int _numOfPoints = 36;

    public Colour Colour { get; }
    private List<Vector>? _vertices = null;
    public List<Vector> Vertices
    {
        get
        {
            if (_vertices == null)
            {
                _vertices = new List<Vector>(_numOfPoints);
                double q = _angle / _numOfPoints;
                for (int i = 0; i < _numOfPoints; i++)
                {
                    double qi = i * q;
                    float xi = Center.X + Radius * (float)Math.Cos(qi);
                    float yi = Center.Y + Radius * (float)Math.Sin(qi);
                    _vertices.Add(new Vector(xi, yi));
                }
            }
            return _vertices;
        }

        set
        {
            _vertices = value;
        }
    }

    public Circle(float x, float y, float radius, Colour colour)
    {
        Center = new Vector(x, y);
        if (radius <= 0)
        {
            throw new ArgumentOutOfRangeException("Radius of the circle must be greater than zero");
        }
        Radius = radius;
        Colour = colour;
    }

    public void Move(float x, float y)
    {
        Center = new Vector((float)x, (float)y);
        Vertices = null;
    }
}
