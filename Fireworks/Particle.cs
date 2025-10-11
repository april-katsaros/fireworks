using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

[assembly: InternalsVisibleTo("FireworksTests")]
namespace Fireworks;

internal class Particle : IParticle
{
    public Colour Colour { get; }
    public float Lifespan { get; }

    public Vector Acceleration { get; private set; }

    public Vector Velocity { get; }

    public Vector Position { get; private set; }

    public ICircle Circle { get; }

    public bool Done { get; }

    private Random _random;

    private float _max = 10;
    private float _min = -10;


    public Particle(float x, float y, Colour colour, float lifespan, Vector? velocity)
    {
        if (x  < 0 || y < 0)
        {
            throw new ArgumentOutOfRangeException("x and y position cannot be negative");
        }
        Position = new Vector(x, y);
        Colour = colour;
        if (lifespan < 0)
        {
            throw new ArgumentOutOfRangeException("Lifespan cannot be negative");
        }
        Lifespan = lifespan;
        Circle = ShapesFactory.CreateCircle(x, y, 5, colour);

        _random = new Random();
        if (velocity == null)
        {
            Velocity = new Vector(0, (float)(_random.NextDouble() / 1) * (_max - _min) + _min);
        }
        else
        {
            Velocity = (Vector)velocity;
        }
    }

    public void ApplyGravity()
    {
        Acceleration = new Vector(0, 0.2f);
    }

    public void ApplyVelocity(Vector velocity)
    {
        Position += velocity;
    }

    public void Update()
    {
        throw new NotImplementedException();
    }
}
