using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibraryTests;
using ShapeLibrary;

[TestClass]
public sealed class VectorTest
{
    [TestMethod]
    public void TestConstructor()
    {
        Vector v = new Vector(5, 10);

        Assert.IsNotNull(v);
        Assert.AreEqual(5, v.X);
        Assert.AreEqual(10, v.Y);
    }

    [TestMethod]
    public void TestOverloadedConstructor()
    {
        Vector v1 = new Vector(5, 10);
        Vector v2 = new Vector(v1);

        Assert.IsNotNull(v2);
        Assert.AreEqual(5, v2.X);
        Assert.AreEqual(10, v2.Y);
    }

    [TestMethod]
    public void TestAdd()
    {
        Vector v1 = new Vector(1, 2);
        Vector v2 = new Vector(5, 10);

        Vector v3 = v1 + v2;

        Assert.AreEqual(6, v3.X);
        Assert.AreEqual(12, v3.Y);
    }

    [TestMethod]
    public void TestSubtract()
    {
        Vector v1 = new Vector(1, 2);
        Vector v2 = new Vector(5, 10);

        Vector v3 = v1 - v2;

        Assert.AreEqual(-4, v3.X);
        Assert.AreEqual(-8, v3.Y);
    }

    [TestMethod]
    public void TestMultiply_VectorFirst()
    {
        Vector v1 = new Vector(1, 2);
        Vector v2 = v1 * 10;

        Assert.AreEqual(10, v2.X);
        Assert.AreEqual(20, v2.Y);
    }

    [TestMethod]
    public void TestMultiply_ScalarFirst()
    {
        Vector v1 = new Vector(1, 2);
        Vector v2 = 10 * v1;

        Assert.AreEqual(10, v2.X);
        Assert.AreEqual(20, v2.Y);
    }

    [TestMethod]
    public void TestDivide_VectorFirst()
    {
        Vector v1 = new Vector(10, 20);
        Vector v2 = v1 / 10;

        Assert.AreEqual(1, v2.X);
        Assert.AreEqual(2, v2.Y);
    }

    [TestMethod]
    public void TestDivide_ScalarFirst()
    {
        Vector v1 = new Vector(10, 20);
        Vector v2 = 10 / v1;

        Assert.AreEqual(1, v2.X);
        Assert.AreEqual(2, v2.Y);
    }

    [TestMethod]
    public void TestMagnitude_ValidInput()
    {
        Vector v = new Vector(5, 10);
        Assert.AreEqual(11.1803, Vector.Magnitude(v), 0.0001);
    }

    [TestMethod]
    public void TestMagnitude_ZeroVector()
    {
        Vector v = new Vector(0, 0);
        Assert.AreEqual(0, Vector.Magnitude(v));
    }

    [TestMethod]
    public void TestNormalize_ValidInput()
    {
        Vector v = new Vector(5, 10);
        Vector n = Vector.Normalize(v);

        Assert.AreEqual(0.4472, n.X, 0.0001);
        Assert.AreEqual(0.8944, n.Y, 0.0001);
    }

    [TestMethod]
    [ExpectedException(typeof(DivideByZeroException),
        "Cannot normalize a zero vector")]
    public void TestNormalize_ZeroVector()
    {
        Vector v = new Vector(0, 0);
        Vector n = Vector.Normalize(v);
    }

    [TestMethod]
    public void TestToString()
    {
        Vector v = new Vector(5, 10);

        Assert.AreEqual("v = (5, 10)", v.ToString());
    }
}
