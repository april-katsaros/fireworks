using ShapeLibrary;

namespace ShapeLibraryTests;

[TestClass]
public class CircleTest
{
    [TestMethod]
    public void TestConstructor_ValidInput()
    {
        Circle c = new Circle(0, 1, 10, new Colour(0, 0, 0));

        Assert.IsNotNull(c);
        Assert.AreEqual(0, c.Center.X);
        Assert.AreEqual(1, c.Center.Y);
        Assert.AreEqual(10, c.Radius);
        Assert.AreEqual(new Colour(0, 0, 0), c.Colour);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void TestConstructor_InvalidInput()
    {
        Circle c = new Circle(0, 1, 0, new Colour(0, 0, 0));
    }

    [TestMethod]
    public void TestVertices()
    {
        Circle c = new Circle(0, 0, 10, new Colour(0, 0, 0));

        Assert.IsNotNull(c.Vertices);
        Assert.AreEqual(10, c.Vertices[0].X);
        Assert.AreEqual(0, c.Vertices[0].Y);
        Assert.AreEqual(9.8481, c.Vertices[35].X, 0.0001);
        Assert.AreEqual(-1.7365, c.Vertices[35].Y, 0.0001);
    }
}
