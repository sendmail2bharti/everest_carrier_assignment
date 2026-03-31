using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using carriercostestimation;

namespace carriercostestimationtest
{
    [TestClass]
    public class CarrierCost_UnitTest
    {
        [TestMethod]
        public void TestStandardCarrier()
        {
            ICarrier carrier = CarrierFactory.CreateCarrier("standard");
            double cost = carrier.CalculateCost(10, 100);
            Assert.AreEqual(5.0 + 10 * 0.5 + 100 * 0.05, cost);
        }

        [TestMethod]
        public void TestExpressCarrier()
        {
            ICarrier carrier = CarrierFactory.CreateCarrier("express");
            double cost = carrier.CalculateCost(10, 100);
            Assert.AreEqual(10.0 + 10 * 1.0 + 100 * 0.1, cost);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestInvalidCarrier()
        {
            CarrierFactory.CreateCarrier("invalid");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestStandardCarrierInvalidWeight()
        {
            ICarrier carrier = CarrierFactory.CreateCarrier("standard");
            carrier.CalculateCost(-1, 100);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestStandardCarrierInvalidDistance()
        {
            ICarrier carrier = CarrierFactory.CreateCarrier("standard");
            carrier.CalculateCost(10, -1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestExpressCarrierInvalidWeight()
        {
            ICarrier carrier = CarrierFactory.CreateCarrier("express");
            carrier.CalculateCost(0, 100);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestExpressCarrierInvalidDistance()
        {
            ICarrier carrier = CarrierFactory.CreateCarrier("express");
            carrier.CalculateCost(10, 0);
        }
    }
}
