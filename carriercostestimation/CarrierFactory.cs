using System;
using carriercostestimation.Domain.Entities;

namespace carriercostestimation
{
    public class CarrierFactory : ICarrierFactory
    {
        public ICarrier CreateCarrier(CarrierType carrierType)
        {
            if (carrierType == null)
            {
                throw new ArgumentNullException("carrierType");
            }

            switch (carrierType.Name.ToLower())
            {
                case "standard":
                    return new StandardCarrier();
                case "express":
                    return new ExpressCarrier();
                default:
                    throw new ArgumentException("Unknown carrier type", "carrierType");
            }
        }
    }
}
