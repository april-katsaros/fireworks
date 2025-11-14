using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

public class FireworksFactory
{
    public static IFirework CreateFirework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
    {
        return new Firework(width, height, colour, explosionPattern);
    }
    public static IFirework CreateFirework(int width, int height, float x, float y, Colour colour, int lifespan, IExplosionPattern explosionPattern)
    {
        return new Firework(width, height, x, y, colour, lifespan, explosionPattern);
    }
}
