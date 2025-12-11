using Microsoft.Win32.SafeHandles;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

[assembly: InternalsVisibleTo("FireworksTests")]
namespace Fireworks;

internal class Firework : IFirework
{
    public bool Exploded => Launcher.Done;
    public IParticle Launcher {  get; private set; }
    // lazy instantiation since the particles are only needed once the explosion occurs
    private List<IParticle>? _particles = null;
    public List<IParticle> Particles
    {
        get
        {
            if (_particles == null)
            {
                int numParticles = ExplosionPattern.NumberOfParticles;
                _particles = new List<IParticle>(numParticles);

                for (int i = 0; i < numParticles; i++)
                {
                    IParticle particle = ParticlesFactory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, Launcher.Colour, _random.Next(_minLifespan, _maxLifespan + 1));
                    particle.ApplyGravity();
                    particle.ApplyVelocity(Launcher.Velocity + ExplosionPattern.ExplosionVelocity);
                    _particles.Add(particle);
                }
            }
            return _particles; 
        }
    }
    public IExplosionPattern ExplosionPattern { get; set; }
    private readonly Random _random;
    private const int _minLifespan = 35;
    private const int _maxLifespan = 40;

    public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
    {
        _random = new Random();
        float x = (float)_random.NextDouble() * width;
        float y = height;
        int lifespan = _random.Next(_minLifespan, _maxLifespan + 1);
        Launcher = new Particle(x, y, colour, lifespan);
        ExplosionPattern = explosionPattern;
    }

    public Firework(int width, int height, float x, float y, Colour colour, int lifespan, IExplosionPattern explosionPattern)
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
        if (!Exploded)
        {
            Launcher.Update();
            return;
        }
        int counter = 0;
        // tried doing this with a foreach loop but couldn't remove since it would change what it's looping through mid loop
        while (counter < Particles.Count)
        {
            IParticle particle = Particles[counter];
            particle.Update();
            // remove particle since once it's lifespan is done, it serves no purpose
            if (particle.Done)
            {
                Particles.RemoveAt(counter);
                // continue after removing prevents issue caused by foreach loop
                continue;
            }
            counter++;
        }
    }
}
