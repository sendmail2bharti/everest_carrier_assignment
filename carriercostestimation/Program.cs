using System;
using carriercostestimation.Domain;
using carriercostestimation.Domain.Entities;

namespace carriercostestimation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Courier Cost Estimation");
            Console.Write("Enter carrier type (standard/express): ");
            string type = Console.ReadLine();
            Console.Write("Enter package weight (kg): ");
            double weight;
            if (!double.TryParse(Console.ReadLine(), out weight))
            {
                Console.WriteLine("Invalid weight. Please enter a number.");
                Console.ReadLine();
                return;
            }
            Console.Write("Enter distance (km): ");
            double distance;
            if (!double.TryParse(Console.ReadLine(), out distance))
            {
                Console.WriteLine("Invalid distance. Please enter a number.");
                Console.ReadLine();
                return;
            }
            try
            {
                IShippingCostService shippingService = new ShippingCostService(new CarrierFactory());
                var shipment = new Shipment(CarrierType.FromString(type), new Package(weight, distance));
                var request = new CostEstimationRequest
                {
                    Shipment = shipment
                };
                CostEstimationResult result = shippingService.EstimateCost(request);
                Console.WriteLine("Estimated cost: ${0:F2}", result.ShippingCost.Cost);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadLine();
        }
    }
}
