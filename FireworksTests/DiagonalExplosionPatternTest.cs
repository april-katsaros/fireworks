using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fireworks;

namespace FireworksTests;

[TestClass]
public class DiagonalExplosionPatternTest
{
    [TestMethod]
    public void TestConstructor_Valid()
    {
        DiagonalExplosionPattern p = new DiagonalExplosionPattern(0, 1);

        Assert.IsNotNull(p);
        Assert.AreEqual(0, p.LaunchVelocity.X);
        Assert.AreEqual(1, p.LaunchVelocity.Y);
    }
}
