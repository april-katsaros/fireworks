using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

public class ShapeExplosionPattern : IExplosionPattern
{
    private readonly Random _random;
    private const float _minLaunchVelocity = -9f;
    private const float _maxLaunchVelocity = -11f;
    private IShape _shape;
    private int _counter;

    public int NumberOfParticles { get; }

    public Vector ExplosionVelocity
    {
        get
        {
            Vector v = new Vector(_shape.Vertices[_counter]);
            _counter++;
            return v;
        }
    }

    public Vector LaunchVelocity { get; }

    public ShapeExplosionPattern(IShape shape)
    {
        _random = new Random();
        _shape = shape;
        _counter = 0;
        // use number of vertices for the number of particles instead of it being random
        NumberOfParticles = _shape.Vertices.Count;
        // keep random launch velocity
        LaunchVelocity = new(0, (float)(_random.NextDouble() / 1) * (_maxLaunchVelocity - _minLaunchVelocity) + _minLaunchVelocity);
    }
}
