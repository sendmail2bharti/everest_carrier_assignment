using System;

namespace carriercostestimation
{
    public class CarrierFactory
    {
        public static ICarrier CreateCarrier(string type)
        {
            switch (type.ToLower())
            {
                case "standard":
                    return new StandardCarrier();
                case "express":
                    return new ExpressCarrier();
                default:
                    throw new ArgumentException("Unknown carrier type");
            }
        }
    }
}