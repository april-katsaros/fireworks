using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

public class ParticlesFactory
{
    public static IParticle CreateParticle(float x, float y, Colour colour, float lifespan, Vector? velocity = null)
    {
        return new Particle(x, y, colour, lifespan, velocity);
    }
}
