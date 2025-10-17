namespace FireworksTests;
using Fireworks;
using ShapeLibrary;
using System.Security.Cryptography;

[TestClass]
public class ParticleTest
{
    [TestMethod]
    public void TestConstructor_ValidInput()
    {
        Particle p = new Particle(0, 1, new Colour(255, 255, 255), 10, new Vector(0, 0));

        Assert.IsNotNull(p);
        Assert.AreEqual(0, p.Position.X);
        Assert.AreEqual(1, p.Position.Y);
        Assert.AreEqual(10, p.Lifespan);
        // testing colour and velocity like this until I override == and !=
        Assert.AreEqual(255, p.Colour.Red);
        Assert.AreEqual(255, p.Colour.Blue);
        Assert.AreEqual(255, p.Colour.Green);
        Assert.AreEqual(0, p.Velocity.X);
        Assert.AreEqual(0, p.Velocity.Y);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void TestConstructor_InvalidPosition()
    {
        Particle p = new Particle(-1, -1, new Colour(255, 255, 255), 10, new Vector(0, 0));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void TestConstructor_InvalidLifespan()
    {
        Particle p = new Particle(0, 0, new Colour(255, 255, 255), -10, new Vector(0, 0));
    }

    [TestMethod]
    public void TestApplyGravity()
    {
        Particle p = new Particle(0, 0, new Colour(255, 255, 255), 10, new Vector(0, 0));

        p.ApplyGravity();

        Assert.AreEqual(0, p.Acceleration.X);
        Assert.AreEqual(0.02f, p.Acceleration.Y);
    }

    [TestMethod]
    public void TestApplyVelocity()
    {
        Particle p = new Particle(0, 0, new Colour(255, 255, 255), 10, new Vector(0, 0));

        p.ApplyVelocity(new Vector(1, 1));

        Assert.AreEqual(1, p.Position.X);
        Assert.AreEqual(1, p.Position.Y);
    }

    [TestMethod]
    public void TestUpdate()
    {
        Particle p = new Particle(10, 10, new Colour(255, 255, 255), 10, new Vector(0, 5));

        p.Update();

        Assert.AreEqual(5.02, p.Velocity.Y, 0.01);
        Assert.AreEqual(9, p.Lifespan);
    }

    [TestMethod]
    public void TestUpdate_NoUpdate()
    {
        Particle p = new Particle(10, 10, new Colour(255, 255, 255), 0, new Vector(0, 5));

        p.Update();

        Assert.AreEqual(5, p.Velocity.Y);
        Assert.AreEqual(0, p.Lifespan);
    }
}
