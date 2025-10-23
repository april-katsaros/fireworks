using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

internal class Firework : IFirework
{
    public bool Exploded { get; private set; }

    public IParticle Launcher {  get; private set; }

    public List<IParticle> Particles { get; private set; }

    private readonly Random _random;

    public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
    {
        _random = new Random();
        float x = (float)(_random.NextDouble() / 1 * width);
        float y = 0;
        float lifespan = (float)(_random.NextDouble() / 1) * (50 - 25) + 25;
        Launcher = new Particle(x, y, colour, lifespan);
    }

    public Firework(int width, int height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern)
    {
        _random = new Random();
        if (x < 0 || x > width || y < 0 || y > height)
        {
            throw new ArgumentOutOfRangeException("x and y postition must be within the screen");
        }
        Launcher = new Particle(x, y, colour, lifespan);
    }

    public void Launch()
    {

    }

    public void Update()
    {
 
    }
}
