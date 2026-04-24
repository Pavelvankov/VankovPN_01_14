using Microsoft.VisualStudio.TestTools.UnitTesting;

using VankovPV_01_01;

namespace VankovPV_01_01.Tests;

[TestClass]
public class CarTests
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
        var surface = new Car(1000000, 2, 5);

        Assert.AreEqual(1000000, surface.Moneycar, 0.01);
        Assert.AreEqual(2, surface.CarCrah, 0.01);
        Assert.AreEqual(5, surface.Carage, 0.01);
    }

    [TestMethod]
    public void Quality_CarrentValue()
    {
        var surface = new Car(1000000, 2, 5);

        Assert.AreEqual(50350, surface.GetQuality(), 0.01);
    }

    [TestMethod]
    public void Quality_Negative()
    {
        var surface = new Car(1000, 0, 10);

        Assert.AreEqual(0, surface.GetQuality(), 0.01);
    }

    [TestMethod]
    public void IsValid()
    {
        var surface = new Car(1000000, 2, 5);

        Assert.IsTrue(surface.IsValid());
    }

    [TestMethod]
    public void IsValid_False_Zero()
    {
        var surface = new Car(0, 2, 5);

        Assert.IsFalse(surface.IsValid());
    }

    [TestMethod]
    public void IsValid_False_Negative()
    {
        var surface = new Car(1000000, -1, 5);

        Assert.IsFalse(surface.IsValid());
    }

    [TestMethod]
    public void IsValid_ReturnFalse_Negative()
    {
        var surface = new Car(1000000, 2, -1);

        Assert.IsFalse(surface.IsValid());
    }

    [TestMethod]
    public void GetInfo()
    {
        var surface = new Car(1000000, 2, 5);

        var info = surface.GetInfo();

        StringAssert.Contains(info, "1000000,00");
        StringAssert.Contains(info, "2");
        StringAssert.Contains(info, "5");
        StringAssert.Contains(info, "50350,00");
    }

    [TestMethod]
    public void AddToCollection()
    {
        var surface = new Car(1000000, 2, 5);

        var result = surface.AddToCollection();

        Assert.IsTrue(result);
        Assert.AreEqual(1, Car.Count);
    }

    [TestMethod]
    public void AddToCollection_AddInvalid()
    {
        var surface = new Car(0, 2, 5);

        var result = surface.AddToCollection();

        Assert.IsFalse(result);
        Assert.AreEqual(0, Car.Count);
    }

    [TestMethod]
    public void RemoveAt()
    {
        new Car(1000000, 2, 5).AddToCollection();
        new Car(800000, 0, 10).AddToCollection();

        Car.RemoveAt(0);

        Assert.AreEqual(1, Car.Count);
        Assert.AreEqual(800000, Car.GetAll()[0].Moneycar, 0.01);
    }

    [TestMethod]
    public void RemoveAt_Several()
    {
        new Car(1000000, 2, 5).AddToCollection();
        new Car(800000, 0, 10).AddToCollection();
        new Car(500000, 1, 3).AddToCollection();

        Car.RemoveAt(0, 2);

        Assert.AreEqual(1, Car.Count);
        Assert.AreEqual(800000, Car.GetAll()[0].Moneycar, 0.01);
    }

    [TestMethod]
    public void GetQuality_CollectionIsEmpty()
    {
        Assert.AreEqual(0, Car.GetAverageQuality(), 0.01);
    }


    [TestMethod]
    public void ClearCollection()
    {
        new Car(1000000, 2, 5).AddToCollection();
        new Car(800000, 0, 10).AddToCollection();

        Car.ClearCollection();

        Assert.AreEqual(0, Car.Count);
    }
}