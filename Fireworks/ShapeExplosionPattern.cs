using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

internal class ShapeExplosionPattern : IExplosionPattern
{
    private readonly Random _random;
    private const float _minLaunchVelocity = -9f;
    private const float _maxLaunchVelocity = -11f;
    private float _minExplosionVelocity;
    private float _maxExplosionVelocity;

    public int NumberOfParticles { get; }

    public Vector ExplosionVelocity { get; }

    public Vector LaunchVelocity { get; }

    public ShapeExplosionPattern(IShape shape)
    {
        _random = new Random();
        // use number of vertices for the number of particles instead of it being random
        NumberOfParticles = shape.Vertices.Count;
        ExplosionVelocity = new(CalculateExplosionVelocity(), CalculateExplosionVelocity());
        // keep random launch velocity
        LaunchVelocity = new(0, (float)(_random.NextDouble() / 1) * (_maxLaunchVelocity - _minLaunchVelocity) + _minLaunchVelocity);
    }

    private float CalculateExplosionVelocity()
    {
        return (float)(_random.NextDouble() / 1) * (_maxExplosionVelocity - _minExplosionVelocity) + _minExplosionVelocity;
    }
}
