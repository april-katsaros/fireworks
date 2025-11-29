## Analyzing Performance Prep Lab

### Exercise 1
1. 
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 10              | 6                 |
| 100                 | 20              | 5                 |
| 500                 | 103             | 17                |

2. How are the times different between debug and release?
    The release times are lower since it doesn't include all of the code. Release is what would be shipped to clients, which leaves out things like Debug statements.

3. Explain the trend you see with the time and the change in the number of fireworks.
    For the debug times, the trend is linear, where the number of fireworks and time proportionally increase. I would assume the release times would follow the same trend but the data from the three runs isn't telling enough.

4. Describe how you would benchmark other types of fireworks.
    I would just change the firework that is being created.

### Exercise 2

- Particle.Update()
*Line 72*
```
Circle = ShapeFactory.CreateCircle(Position.X, Position.Y, _radius, _colour);
```

- Particle.ctor
*Line 46*
```
_random = new Random();
```

- Firework.get_Particles()
*Line 26*
```
for (int i = 0; i < ExplosionPattern.NumberOfParticles; i++)
{
    IParticle particle = ParticlesFactory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, Launcher.Colour, _random.Next(_minLifespan, _maxLifespan + 1));
    particle.ApplyGravity();
    particle.ApplyVelocity(Launcher.Velocity + ExplosionPattern.ExplosionVelocity);
    _particles.Add(particle);
}
```

- FireworkEnvironment.Update()
*Line 30*
```
FireworksList[counter].Update();
if (FireworksList[counter].Exploded && FireworksList[counter].Particles.Count == 0)
{
    FireworksList.RemoveAt(counter);
    continue;
}
```

## Performance
*NOTE: Changes are compounded, so the before results are the results from the change above it*

*BEFORE*
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 10              | 6                 |
| 100                 | 20              | 5                 |
| 500                 | 103             | 17                |

### Particle.Update() changes

*AFTER (added more entries for moving forward)*
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 9               | 6                 |
| 100                 | 18              | 2                 |
| 500                 | 94              | 9                 |
| 750                 | 140             | 14                |
| 1000                | 194             | 19                |

**Changed code**
- Move Circle's Center each update instead of creating a new circle
- Update ICircle and IShape interfaces to allow for Center and Vertices to be set in Particle class

**Explanation of changes**
- Creating a new Circle on each update is unnecessary since we won't be changing all of the properties
- The Center is the only real property change, so this is all I updated
- I set Vertices to null so that we may leverage lazy instantiation to recalculate them when necessary

**Explanation of results**
- Slight performance improvements across the board
- Greater performance increase for more fireworks
- First entry doesn't change much since it'll always take time to build for the first time

### Particle.ctor change

*AFTER*
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 10              | 6                 |
| 100                 | 18              | 1                 |
| 500                 | 89              | 7                 |
| 750                 | 124             | 11                |
| 1000                | 178             | 15                |

**Changed code**
- Simply removed _random field and instantiation

**Explanation of changes**
- This line was using unnecessary resources since the field was never even being used, so it was an easy decision to remove it

**Explanation of results**
- Decent performance improvements within the larger number of fireworks
- Fewer fireworks doesn't change as much since the constructor is being called fewer times so the change doesn't affect it as much

### Abandoned changes
- Fireworks.get_Particles()
    - Tried improving the performance by using Parallel.For()
    - This increases times for every entry
    - I believe this is because what was because a single iteration wasn't taking many resources
    - Since the iteration was somewhat simple, the overhead of using Parallel.For() decreased the performance
    - All I did for a very very minor increase was set ExplosionPattern.NumberOfParticles in a variable since it was being called multiple times

- FireworkEnvironment.Update()
    - A lot of resources were being used for updating
    - I couldn't find anyway to improve the performance