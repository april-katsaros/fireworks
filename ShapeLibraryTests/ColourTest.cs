namespace ShapeLibraryTests;
using ShapeLibrary;

[TestClass]
public sealed class ColourTest
{
    [TestMethod]
    public void TestConstructor_ValidInput()
    {
        Colour c1 = new Colour(1, 2, 3);

        Assert.IsNotNull(c1);
        Assert.AreEqual(c1.Red, 1);
        Assert.AreEqual(c1.Green, 2);
        Assert.AreEqual(c1.Blue, 3);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Red value must be between 0 and 255")]
    public void TestConstructor_RedLessThan0()
    {
        Colour c1 = new Colour(-1, 5, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Red value must be between 0 and 255")]
    public void TestConstructor_RedGreaterThan255()
    {
        Colour c1 = new Colour(256, 5, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Blue value must be between 0 and 255")]
    public void TestConstructor_BlueLessThan0()
    {
        Colour c1 = new Colour(5, -1, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Blue value must be between 0 and 255")]
    public void TestConstructor_BlueGreaterThan255()
    {
        Colour c1 = new Colour(5, 256, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Green value must be between 0 and 255")]
    public void TestConstructor_GreenLessThan0()
    {
        Colour c1 = new Colour(5, 5, -1);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Green value must be between 0 and 255")]
    public void TestConstructor_GreenGreaterThan255()
    {
        Colour c1 = new Colour(0, 0, 256);
    }

    [TestMethod]
    public void TestAdd()
    {
        Colour c1 = new Colour(5, 5, 5);
        Colour c2 = new Colour(1, 2, 3);

        Colour expected = new Colour(6, 7, 8);
        Colour actual = c1 + c2;

        Assert.AreEqual(expected.Red, actual.Red);
        Assert.AreEqual(expected.Green, actual.Green);
        Assert.AreEqual(expected.Blue, actual.Blue);
    }

    [TestMethod]
    public void TestAdd_ValuesGreaterThan255()
    {
        Colour c1 = new Colour(255, 255, 255);
        Colour c2 = new Colour(1, 1, 1);

        Colour expected = new Colour(255, 255, 255);
        Colour actual = c1 + c2;

        Assert.AreEqual(expected.Red, actual.Red);
        Assert.AreEqual(expected.Green, actual.Green);
        Assert.AreEqual(expected.Blue, actual.Blue);
    }

    [TestMethod]
    public void TestSubtract()
    {
        Colour c1 = new Colour(5, 5, 5);
        Colour c2 = new Colour(1, 2, 3);

        Colour expected = new Colour(4, 3, 2);
        Colour actual = c1 - c2;

        Assert.AreEqual(expected.Red, actual.Red);
        Assert.AreEqual(expected.Green, actual.Green);
        Assert.AreEqual(expected.Blue, actual.Blue);
    }

    [TestMethod]
    public void TestAdd_ValuesLessThan0()
    {
        Colour c1 = new Colour(0, 0, 0);
        Colour c2 = new Colour(1, 1, 1);

        Colour expected = new Colour(0, 0, 0);
        Colour actual = c1 - c2;

        Assert.AreEqual(expected.Red, actual.Red);
        Assert.AreEqual(expected.Green, actual.Green);
        Assert.AreEqual(expected.Blue, actual.Blue);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
        "Green value must be between 0 and 255")]
    public void TestMultiply_NegativeScaler()
    {
        Colour c1 = new Colour(5, 5, 5);

        Colour c2 = c1 * -3;
    }

    [TestMethod]
    public void TestMultiply()
    {
        Colour c1 = new Colour(1, 2, 3);

        Colour expected = new Colour(3, 6, 9);
        Colour actual = c1 * 3;

        Assert.AreEqual(expected.Red, actual.Red);
        Assert.AreEqual(expected.Green, actual.Green);
        Assert.AreEqual(expected.Blue, actual.Blue);
    }

    [TestMethod]
    public void TestMultiply_ValuesGreaterThan255()
    {
        Colour c1 = new Colour(255, 255, 255);

        Colour expected = new Colour(255, 255, 255);
        Colour actual = c1 * 2;

        Assert.AreEqual(expected.Red, actual.Red);
        Assert.AreEqual(expected.Green, actual.Green);
        Assert.AreEqual(expected.Blue, actual.Blue);
    }

    [TestMethod]
    public void TestEquals_True()
    {
        Colour c1 = new Colour(5, 5, 5);
        Colour c2 = new Colour(5, 5, 5);

        Assert.AreEqual(true, c1 == c2);
    }

    [TestMethod]
    public void TestEquals_False()
    {
        Colour c1 = new Colour(5, 5, 5);
        Colour c2 = new Colour(6, 6, 6);

        Assert.AreEqual(false, c1 == c2);
    }

    [TestMethod]
    public void TestNotEquals_True()
    {
        Colour c1 = new Colour(5, 5, 5);
        Colour c2 = new Colour(6, 6, 6);

        Assert.AreEqual(true, c1 != c2);
    }

    [TestMethod]
    public void TestNotEquals_False()
    {
        Colour c1 = new Colour(5, 5, 5);
        Colour c2 = new Colour(5, 5, 5);

        Assert.AreEqual(false, c1 != c2);
    }

    [TestMethod]
    public void TestToString()
    {
        Colour c1 = new Colour(1, 2, 3);

        Assert.AreEqual("rgb(1, 2, 3)", c1.ToString());
    }
}
