using System;

namespace carriercostestimation.Domain.Entities
{
    public class Shipment
    {
        private readonly CarrierType _carrierType;
        private readonly Package _package;

        public CarrierType CarrierType
        {
            get { return _carrierType; }
        }

        public Package Package
        {
            get { return _package; }
        }

        public Shipment(CarrierType carrierType, Package package)
        {
            if (carrierType == null)
            {
                throw new ArgumentNullException("carrierType");
            }
            if (package == null)
            {
                throw new ArgumentNullException("package");
            }

            _carrierType = carrierType;
            _package = package;
        }
    }
}
