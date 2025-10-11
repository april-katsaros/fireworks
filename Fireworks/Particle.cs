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
    public float Lifespan { get; private set; }

    public Vector Acceleration { get; private set; }

    public Vector Velocity { get; private set;  }

    public Vector Position { get; private set; }

    public ICircle Circle { get; private set; }

    public bool Done { get; private set; }

    private Random _random;

    private float _max = 10;
    private float _min = -10;
    private float _frame = 1;
    private float _radius = 1;


    public Particle(float x, float y, Colour colour, float lifespan, Vector? velocity = null)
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
        Circle = ShapesFactory.CreateCircle(x, y, _radius, colour);

        _random = new Random();
        if (velocity == null)
        {
            Velocity = new Vector(0, (float)(_random.NextDouble() / 1) * (_max - _min) + _min);
        }
        else
        {
            Velocity = (Vector)velocity;
        }
        ApplyGravity();
    }

    public void ApplyGravity()
    {
        Acceleration = new Vector(0, 0.02f);
    }

    public void ApplyVelocity(Vector velocity)
    {
        Position += velocity;
    }

    public void Update()
    {
        // immediately check if particle no longer needs to be updated
        if (Done)
        {
            return;
        }
        ApplyVelocity(Velocity);
        Velocity = Acceleration * _frame + Velocity;
        _frame++;
        Lifespan--;
        // set done to true if the lifespan of the particle is complete
        if (Lifespan <= 0)
        {
            Done = true;
        }
        Circle = ShapesFactory.CreateCircle(Position.X, Position.Y, _radius, Colour);
    }
}
