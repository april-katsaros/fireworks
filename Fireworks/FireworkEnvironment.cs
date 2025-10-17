using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks;

public sealed class FireworkEnvironment
{
    public List<IFirework> FireworksList { get; }

    private static FireworkEnvironment _instance = null;

    // implement singleton pattern since only one FireworkEnvironment will be needed per game
    public static FireworkEnvironment Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new FireworkEnvironment();
            }
            return _instance;
        }
    }

    private FireworkEnvironment()
    {
        FireworksList = new List<IFirework>();
    }

    public void AddFireWork(Firework f)
    {
        FireworksList.Add(f);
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
