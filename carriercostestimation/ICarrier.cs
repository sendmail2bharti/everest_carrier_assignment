using System;

namespace carriercostestimation
{
    public interface ICarrier
    {
        double CalculateCost(double weight, double distance);
    }
}