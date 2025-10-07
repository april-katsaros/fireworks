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
    public Vector Center { get; }
    public Colour Colour { get; }
    private List<Vector> _vertices = null;
    public List<Vector> Vertices
    {
        get
        {
            if (_vertices == null)
            {
                _vertices = new List<Vector>();
                int NUM_OF_POINTS = 36;
                double ANGLE_BETWEEN_POINTS = 2 * (double)(Math.PI) / (double)NUM_OF_POINTS;
                for (int i = 0; i < NUM_OF_POINTS; i++)
                {
                    float xi = Center.X + Radius * (float)(Math.Cos(i * ANGLE_BETWEEN_POINTS));
                    float yi = Center.Y + Radius * (float)(Math.Sin(i * ANGLE_BETWEEN_POINTS));
                    _vertices.Add(new Vector(xi, yi));
                }
            }
            return _vertices;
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
}
