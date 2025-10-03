using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibraryTests;

[TestClass]
public sealed class RectangleTest
{
    [TestMethod]
    public void TestGetVertices_Positive()
    {
        Rectangle rectangle = new Rectangle(50, 50, 100, 100);
        List<Vector> vertices = rectangle.Vertices;

        Assert.AreEqual(4, vertices.Count);
        Assert.AreEqual(new Vector(50, 50), vertices[0]);
        Assert.AreEqual(new Vector(150, 50), vertices[1]);
        Assert.AreEqual(new Vector(150, 150), vertices[2]);
        Assert.AreEqual(new Vector(50, 150), vertices[3]);
    }

    [TestMethod]
    public void TestGetVertices_Negative()
    {
        Rectangle rectangle = new Rectangle(-100, -100, 50, 50);
        List<Vector> vertices = rectangle.Vertices;

        Assert.AreEqual(4, vertices.Count);
        Assert.AreEqual(new Vector(-100, -100), vertices[0]);
        Assert.AreEqual(new Vector(-50, -100), vertices[1]);
        Assert.AreEqual(new Vector(-50, -50), vertices[2]);
        Assert.AreEqual(new Vector(-100, -50), vertices[3]);
    }
}
