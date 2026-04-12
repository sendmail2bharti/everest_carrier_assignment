using carriercostestimation.Domain.Entities;

namespace carriercostestimation
{
    public interface ICarrierFactory
    {
        ICarrier CreateCarrier(CarrierType carrierType);
    }
}
