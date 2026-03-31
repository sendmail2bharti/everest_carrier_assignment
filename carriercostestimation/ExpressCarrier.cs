using System;

namespace carriercostestimation
{
    public class ExpressCarrier : ICarrier
    {
        public double CalculateCost(double weight, double distance)
        {
            if (weight <= 0 || distance <= 0)
            {
                throw new ArgumentException("Weight and distance must be positive values.");
            }
            // Higher base and rates for express
            return 10.0 + weight * 1.0 + distance * 0.1;
        }
    }
}