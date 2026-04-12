using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using carriercostestimation;
using carriercostestimation.Domain;
using carriercostestimation.Domain.Entities;

namespace carriercostestimationtest
{
    [TestClass]
    public class CarrierCost_UnitTest
    {
        [TestMethod]
        public void TestStandardCarrierService()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.Standard, new Package(10, 100));
            var request = new CostEstimationRequest { Shipment = shipment };
            CostEstimationResult result = service.EstimateCost(request);
            Assert.AreEqual(5.0 + 10 * 0.5 + 100 * 0.05, result.ShippingCost.Cost);
        }

        [TestMethod]
        public void TestExpressCarrierService()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.Express, new Package(10, 100));
            var request = new CostEstimationRequest { Shipment = shipment };
            CostEstimationResult result = service.EstimateCost(request);
            Assert.AreEqual(10.0 + 10 * 1.0 + 100 * 0.1, result.ShippingCost.Cost);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestInvalidCarrierService()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.FromString("invalid"), new Package(10, 100));
            var request = new CostEstimationRequest { Shipment = shipment };
            service.EstimateCost(request);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestStandardCarrierInvalidWeight()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.Standard, new Package(-1, 100));
            var request = new CostEstimationRequest { Shipment = shipment };
            service.EstimateCost(request);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestStandardCarrierInvalidDistance()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.Standard, new Package(10, -1));
            var request = new CostEstimationRequest { Shipment = shipment };
            service.EstimateCost(request);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestExpressCarrierInvalidWeight()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.Express, new Package(0, 100));
            var request = new CostEstimationRequest { Shipment = shipment };
            service.EstimateCost(request);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestExpressCarrierInvalidDistance()
        {
            IShippingCostService service = new ShippingCostService(new CarrierFactory());
            var shipment = new Shipment(CarrierType.Express, new Package(10, 0));
            var request = new CostEstimationRequest { Shipment = shipment };
            service.EstimateCost(request);
        }
    }
}
