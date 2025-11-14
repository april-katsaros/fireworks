using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using ShapeLibrary;

namespace ShapeLibraryTests;

[TestClass]
public sealed class TriangleTest
{
    [TestMethod]
    public void TestConstructor_Valid()
    {
        Triangle t = new Triangle(0, 1, 2, 3, new Colour(253, 254, 255));
    
        Assert.IsNotNull(t);
        Assert.AreEqual(0, t.X);
        Assert.AreEqual(1, t.Y);
        Assert.AreEqual(2, t.Base);
        Assert.AreEqual(3, t.Height);
        Assert.AreEqual(new Colour(253, 254, 255), t.Colour);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Width and height of the rectangle cannot be less than 1")]
    public void TestConstructor_Invalid()
    {
        Triangle t = new Triangle(0, 1, -2, -3, new Colour(253, 254, 255));
    }
}
