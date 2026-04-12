using System;

namespace carriercostestimation.Domain.Entities
{
    public class Package
    {
        private readonly double _weight;
        private readonly double _distance;

        public double Weight
        {
            get { return _weight; }
        }

        public double Distance
        {
            get { return _distance; }
        }

        public Package(double weight, double distance)
        {
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be a positive value.", "weight");
            }
            if (distance <= 0)
            {
                throw new ArgumentException("Distance must be a positive value.", "distance");
            }

            _weight = weight;
            _distance = distance;
        }
    }
}
