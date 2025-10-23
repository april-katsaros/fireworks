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
    private const float _minExplosionVelocity = 2f;
    private const float _maxExplosionVelocity = 5f;
    private const float _minLaunchVelocity = -10f;
    private const float _maxLaunchVelocity = 10f;

    public Vector ExplosionVelocity => throw new NotImplementedException();

    public Vector LaunchVelocity => throw new NotImplementedException();
}
