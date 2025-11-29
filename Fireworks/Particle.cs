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
    public int Lifespan { get; private set; }

    public Vector Acceleration { get; private set; }

    public Vector Velocity { get; private set;  }

    public Vector Position { get; private set; }

    public ICircle Circle { get; private set; }

    public bool Done { get; private set; }

    private readonly Random _random;
    private float _frame = 1;
    private float _radius = 1;


    public Particle(float x, float y, Colour colour, int lifespan)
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
        Velocity = new Vector(0, 0);
        ApplyGravity();
    }

    public void ApplyGravity()
    {
        Acceleration = new Vector(0, 0.012f);
    }

    public void ApplyVelocity(Vector velocity)
    {
        Velocity += velocity;
    }

    public void Update()
    {
        // set done to true if the lifespan of the particle is complete
        if (Lifespan <= 0)
        {
            Done = true;
            return;
        }
        Velocity = Acceleration * _frame + Velocity;
        Position += Velocity;
        _frame++;
        // instead of creating a new circle each time the position moves, simply move the center to the new position and set vertices to null so they may be rebuilt
        // this change required for the ICircle and IShape interfaces to be changed so that the center and vertices may be changed in the Particle class
        MoveCenter(Position.X, Position.Y);
        Lifespan--;
    }

    public void MoveCenter(float x, float y)
    {
        Circle.Center = new Vector((float)x, (float)y);
        Circle.Vertices = null;
    }
}
