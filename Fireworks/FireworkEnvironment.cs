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
        foreach (var firework in FireworksList)
        {
            firework.Update();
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
