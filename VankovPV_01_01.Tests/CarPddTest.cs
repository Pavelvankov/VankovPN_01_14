using Microsoft.VisualStudio.TestTools.UnitTesting;

using VankovPV_01_01;

namespace VankovPV_01_01.Tests;

[TestClass]
public class CarPdd
{
    [TestInitialize]
    public void SetUp()
    {
        Car.ClearCollection();
    }

    [TestCleanup]
    public void CleanUp()
    {
        Car.ClearCollection();
    }

    [TestMethod]
    public void Constructor()
    {
        var surface = new VankovPV_01_01.CarPdd(1200000, 3, 4, 15000);

        Assert.AreEqual(15000, surface.Pdd, 0.01);
    }

    [TestMethod]
    public void IsValid_Zero()
    {
        var surface = new VankovPV_01_01.CarPdd(1200000, 3, 4, 0);

        Assert.IsTrue(surface.IsValid());
    }

    [TestMethod]
    public void IsValid()
    {
        var surface = new VankovPV_01_01.CarPdd(1200000, 3, 4, -1);

        Assert.IsFalse(surface.IsValid());
    }




    [TestMethod]
    public void AddToCollection_Add()
    {
        var surface = new VankovPV_01_01.CarPdd(1200000, 3, 4, 15000);

        var result = surface.AddToCollection();

        Assert.IsTrue(result);
        Assert.AreEqual(1, Car.Count);
    }

    [TestMethod]
    public void AddToCollection_Invalid()
    {
        var surface = new VankovPV_01_01.CarPdd(1200000, 3, 4, -5);

        var result = surface.AddToCollection();

        Assert.IsFalse(result);
        Assert.AreEqual(0, Car.Count);
    }


}