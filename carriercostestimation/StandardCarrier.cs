using System;

namespace carriercostestimation
{
    public class StandardCarrier : ICarrier
    {
        public double CalculateCost(double weight, double distance)
        {
            if (weight <= 0 || distance <= 0)
            {
                throw new ArgumentException("Weight and distance must be positive values.");
            }
            // Base cost + weight cost + distance cost
            return 5.0 + weight * 0.5 + distance * 0.05;
        }
    }
}