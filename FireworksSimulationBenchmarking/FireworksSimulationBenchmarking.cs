using Fireworks;
using ShapeLibrary;
using System.Diagnostics;

namespace FireworksSimulationBenchmarking;

public class FireworksSimulationBenchmarking
{
    public static void Main(string[] args)
    {
        Bench(() =>
        {
            const int NUM_FIREWORKS = 500; 
            FireworkEnvironment env = new FireworkEnvironment();
            
            for (int i = 0; i < NUM_FIREWORKS; i++)
            {
                Colour colour = new Colour(255, 0, 0);
                env.AddFirework(FireworksFactory.CreateFirework(640, 480, colour, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour))));
                while (env.FireworksList.Count > 0)
                {
                    env.Update();
                }
            }

        });
    }

    static void Bench(Action action)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        const int NUM_RUNS = 100;
        for (int i = 0; i <= NUM_RUNS; i++)
        {
            action?.Invoke();
        }
        stopwatch.Stop();
        Console.Write($"Average time: {stopwatch.ElapsedMilliseconds / NUM_RUNS}ms");
    }
}