using System;
using carriercostestimation.Domain.Entities;

namespace carriercostestimation.Domain
{
    public class ShippingCostService : IShippingCostService
    {
        private readonly ICarrierFactory _carrierFactory;

        public ShippingCostService(ICarrierFactory carrierFactory)
        {
            if (carrierFactory == null)
            {
                throw new ArgumentNullException("carrierFactory");
            }

            _carrierFactory = carrierFactory;
        }

        public CostEstimationResult EstimateCost(CostEstimationRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            if (request.Shipment == null)
            {
                throw new ArgumentException("Shipment information is required.", "request");
            }

            ICarrier carrier = _carrierFactory.CreateCarrier(request.Shipment.CarrierType);
            double cost = carrier.CalculateCost(request.Shipment.Package.Weight, request.Shipment.Package.Distance);

            return new CostEstimationResult
            {
                ShippingCost = new ShippingCost(cost)
            };
        }
    }
}
