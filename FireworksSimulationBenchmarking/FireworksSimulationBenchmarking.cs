using Fireworks;
using ShapeLibrary;
using System.Diagnostics;

namespace FireworksSimulationBenchmarking;

public class FireworksSimulationBenchmarking
{
    public static void Main(string[] args)
    {
        List<int> fireworksNums = [50, 100, 500];
        Console.ReadLine();
        foreach (var num in fireworksNums)
        {
            Bench(() => RunProgram(num), num);
            Console.ReadLine();
        }
    }

    static void RunProgram(int numFireworks)
    {
        FireworkEnvironment env = new FireworkEnvironment();
            
        for (int i = 0; i < numFireworks; i++)
        {
            Colour colour = new Colour(255, 0, 0);
            env.AddFirework(FireworksFactory.CreateFirework(640, 480, colour, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour))));
            while (env.FireworksList.Count > 0)
            {
                env.Update();
            }
        }
    }

    static void Bench(Action action, int numFireworks)
    {
        Stopwatch entireSW = new Stopwatch();
        //Stopwatch partialSW = new Stopwatch();
        entireSW.Start();
        const int NUM_RUNS = 100;
        for (int i = 0; i < NUM_RUNS; i++)
        {
            //partialSW.Restart();
            //partialSW.Start();
            action?.Invoke();
            //partialSW.Stop();
            //Console.WriteLine($"Run {i + 1} - Time for {numFireworks} fireworks: {partialSW.ElapsedMilliseconds}ms");
        }
        entireSW.Stop();
        Console.WriteLine("---------------------------------------------------------------------------------------");
        Console.WriteLine($"Average time for {numFireworks} fireworks: {entireSW.ElapsedMilliseconds / NUM_RUNS}ms");
        Console.WriteLine("---------------------------------------------------------------------------------------\n");
    }
}