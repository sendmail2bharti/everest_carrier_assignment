namespace carriercostestimation.Domain.Entities
{
    public class ShippingCost
    {
        private readonly double _cost;

        public double Cost
        {
            get { return _cost; }
        }

        public ShippingCost(double cost)
        {
            _cost = cost;
        }
    }
}
