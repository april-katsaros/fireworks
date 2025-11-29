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
- Firework.Update()
- Particle.Update()
- FireworkEnvironment.Update()

## Performance

### Particle.Update() changes

*BEFORE*
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 10              | 6                 |
| 100                 | 20              | 5                 |
| 500                 | 103             | 17                |

*AFTER*
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 10              | 6                 |
| 100                 | 20              | 2                 |
| 500                 | 92              | 10                |