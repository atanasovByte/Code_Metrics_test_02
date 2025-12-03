using DiscountStrategy;
using DiscountStrategy.Strategy;

namespace Metrics_test
{
    class Program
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


            /*DiscountFactory factory = new DiscountFactory();

            try
            {
                IDiscountStrategy strategy = factory.GetStrategy(type);
                double finalPrice = strategy.Calculate(price, discountValue);
                Console.WriteLine($"Final price: {finalPrice:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }*/

            if (type == "percent")
            {
                if (discountValue < 0 || discountValue > 90)
                {
                    Console.WriteLine("Invalid percent value!");
                }
                else
                {
                    result = price - (price * discountValue / 100);
                    Console.WriteLine("Final price: " + result);
                }
            }
            else if (type == "flat")
            {
                if (discountValue < 0)
                {
                    Console.WriteLine("Invalid flat value!");
                }
                else if (discountValue > price)
                {
                    Console.WriteLine("Flat discount bigger than price!");
                }
                else
                {
                    result = price - discountValue;
                    Console.WriteLine("Final price: " + result);
                }
            }
            else if (type == "vip")
            {
                // VIP always 15% + extra if value>100 as bonus
                if (price > 100)
                {
                    result = price - (price * 0.15) - 5;
                }
                else
                {
                    result = price - (price * 0.15);
                }
                if (result < 0)
                {
                    result = 0;
                }
                Console.WriteLine("Final price: " + result);
            }
            else if (type == "blackfriday")
            {
                // BF: base 30%, if value>50 treat value as extra percent cap at 60
                double extra = discountValue;
                if (extra > 30) extra = 30;
                result = price - (price * (0.30 + extra / 100));
                if (result < price * 0.2) // don't go below 20% of original
                {
                    result = price * 0.2;
                }
                Console.WriteLine("Final price: " + result);
            }
            else
            {
                Console.WriteLine("Unknown discount type!");
            }
        }
    }
}
