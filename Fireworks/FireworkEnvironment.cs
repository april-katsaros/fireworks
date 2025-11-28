using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

public class FireworkEnvironment
{
    public List<IFirework> FireworksList { get; }

    public FireworkEnvironment()
    {
        FireworksList = new List<IFirework>();
    }

    public void AddFirework(IFirework f)
    {
        FireworksList.Add(f);
        f.Launch();
    }

    public void Update()
    {
        Clear();
        int counter = 0;
        while (counter < FireworksList.Count)
        {
            FireworksList[counter].Update();
            if (FireworksList[counter].Exploded && FireworksList[counter].Particles.Count == 0)
            {
                FireworksList.RemoveAt(counter);
                continue;
            }
            counter++;
        }
    }

    public void Clear()
    {
        if (FireworksList.Count > 50)
        {
            FireworksList.Clear();
        }
    }
}
