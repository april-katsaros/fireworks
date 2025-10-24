using Fireworks;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FireworksTests;

[TestClass]
public class FireworkTest
{
    [TestMethod]
    public void TestConstructor_ValidInput()
    {
        Firework f = new Firework(1, 0, new Colour(0, 0, 0), new ExplosionPattern());
    
        Assert.IsNotNull(f);
        Assert.IsTrue(f.Launcher.Position.X >= 0 && f.Launcher.Position.X <= 1);
        Assert.AreEqual(new Colour(0, 0, 0), f.Launcher.Colour);
        Assert.AreEqual(0, f.ExplosionPattern.LaunchVelocity.X);
        Assert.AreEqual(0, f.Launcher.Velocity.X);
    }

    [TestMethod]
    public void TestLaunch()
    {
        Firework f = new Firework(1, 1, 1, 0, new Colour(0, 0, 0), 0, new ExplosionPattern());

        f.Launch();

        Assert.AreEqual(new Vector(0, 0.015f), f.Launcher.Acceleration);
    }

    [TestMethod]
    public void TestLaunch_LifespanZero()
    {
        Firework f = new Firework(1, 1, 1, 0, new Colour(0, 0, 0), 0, new ExplosionPattern());

        f.Launch();

        Assert.AreEqual(true, f.Exploded);
    }
}
