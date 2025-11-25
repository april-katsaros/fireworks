using Fireworks;
using System.Diagnostics;

namespace FireworksSimulationBenchmarking;

public class FireworksSimulationBenchmarking
{
    public static void Main(string[] args)
    {
        Bench(() =>
        {
            FireworkEnvironment env = new FireworkEnvironment();
        });
    }

    static void Bench(Action action)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        action?.Invoke();
        stopwatch.Stop();
        Console.Write(stopwatch.ElapsedMilliseconds + "ms");
    }
}