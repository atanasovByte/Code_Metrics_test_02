namespace DiscountStrategy.Strategy
{
    public class BlackFridayDiscount : IDiscountStrategy
    {
        public double Calculate(double price, double value)
        {
            if (value > 30) value = 30;
            double totalDiscount = 0.30 + value / 100;
            double result = price - price * totalDiscount;
            return Math.Max(result, price * 0.2);
        }
    }
}
