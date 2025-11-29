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
- Firework.get_Particles()
*Line 28*
```
IParticle particle = ParticlesFactory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, Launcher.Colour, _random.Next(_minLifespan, _maxLifespan + 1));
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

- Particle.Update()
*Line 72*
```
Circle = ShapeFactory.CreateCircle(Position.X, Position.Y, _radius, _colour);
```

- Particle.ctor
- *Line 46*
```
_random = new Random();
```

## Performance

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