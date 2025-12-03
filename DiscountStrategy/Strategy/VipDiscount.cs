namespace DiscountStrategy.Strategy
{
    public class VipDiscount : IDiscountStrategy
    {
        public double Calculate(double price, double value)
        {
            double result = price - price * 0.15;
            if (price > 100) result -= 5;
            return Math.Max(result, 0);
        }
    }
}
