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
    public bool Exploded => Launcher.Done;
    public IParticle Launcher {  get; private set; }
    public List<IParticle> Particles { get; private set; }
    public IExplosionPattern ExplosionPattern { get; set; }
    private readonly Random _random;
    private const int _minLifespan = 25;
    private const int _maxLifespan = 50;

    public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
    {
        _random = new Random();
        float x = (float)(_random.NextDouble() / 1 * width);
        float y = 0;
        int lifespan = _random.Next(_minLifespan, _maxLifespan + 1);
        Launcher = new Particle(x, y, colour, lifespan);
        ExplosionPattern = explosionPattern;
    }

    public Firework(int width, int height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern)
    {
        _random = new Random();
        if (x < 0 || x > width || y < 0 || y > height)
        {
            throw new ArgumentOutOfRangeException("x and y postition must be within the screen");
        }
        Launcher = new Particle(x, y, colour, lifespan);
        ExplosionPattern = explosionPattern;
    }

    public void Launch()
    {
        if (Exploded)
        {
            return;
        }
        Launcher.ApplyGravity();
        Launcher.ApplyVelocity(ExplosionPattern.LaunchVelocity);
    }

    public void Update()
    {
        
    }
}
