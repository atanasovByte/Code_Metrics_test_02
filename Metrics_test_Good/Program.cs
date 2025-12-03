using DiscountStrategy;
using DiscountStrategy.Strategy;

namespace Metrics_test_Good
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter product price:");
            double price = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter discount type (percent, flat, vip, blackfriday):");
            string type = Console.ReadLine();

            Console.WriteLine("Enter discount value (number):");
            double discountValue = double.Parse(Console.ReadLine());

            double result = 0;


            DiscountFactory factory = new DiscountFactory();

            try
            {
                IDiscountStrategy strategy = factory.GetStrategy(type);
                double finalPrice = strategy.Calculate(price, discountValue);
                Console.WriteLine($"Final price: {finalPrice:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
