using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

internal class Particle : IParticle
{
    public float X { get; }
    public float Y { get; }
    public Colour Colour { get; }
    public float Lifespan { get; }

    public Vector Acceleration => new Vector(0, 0.2f);

    public Vector Velocity => throw new NotImplementedException();

    public Vector Position { get; private set; }

    public ICircle Circle => throw new NotImplementedException();

    public bool Done => throw new NotImplementedException();

    public Particle(float x, float y, Colour colour, float lifespan)
    {
        Position = (new Vector(x, y));
        Colour = colour;
        if (lifespan < 0)
        {
            throw new ArgumentOutOfRangeException("Lifespan cannot be negative");
        }
        Lifespan = lifespan;
    }

    public void ApplyGravity()
    {
        throw new NotImplementedException();
    }

    public void ApplyVelocity(Vector velocity)
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        throw new NotImplementedException();
    }
}
