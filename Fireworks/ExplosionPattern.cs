using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

public class ExplosionPattern : IExplosionPattern
{
    private readonly Random _random;
    private const int _minParticles = 60;
    private const int _maxParticles = 100;
    private const float _minExplosionVelocity = -5f;
    private const float _maxExplosionVelocity = 5f;
    private const float _minLaunchVelocity = -10f;
    private const float _maxLaunchVelocity = -15f;

    public int NumberOfParticles { get; }

    public Vector ExplosionVelocity
    {
        get
        {
            return new(CalculateExplosionVelocity(), CalculateExplosionVelocity());
        }
    }

    public Vector LaunchVelocity { get; }

    public ExplosionPattern()
    {
        _random = new Random();
        NumberOfParticles = _random.Next(_minParticles, _maxParticles + 1);
        LaunchVelocity = new(0, (float)(_random.NextDouble() / 1) * (_maxLaunchVelocity - _minLaunchVelocity) + _minLaunchVelocity);
    }

    // reduce code duplication since the random velocity will be needed for x and y components
    private float CalculateExplosionVelocity()
    {
        return (float)(_random.NextDouble() / 1) * (_maxExplosionVelocity - _minExplosionVelocity) + _minExplosionVelocity;
    }
}
