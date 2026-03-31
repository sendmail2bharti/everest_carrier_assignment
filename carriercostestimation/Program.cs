using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                ICarrier carrier = CarrierFactory.CreateCarrier(type);
                double cost = carrier.CalculateCost(weight, distance);
                Console.WriteLine($"Estimated cost: ${cost:F2}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadLine();
        }
    }
}
