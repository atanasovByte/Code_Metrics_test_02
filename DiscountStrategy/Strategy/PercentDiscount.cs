namespace DiscountStrategy.Strategy
{
    public class PercentDiscount : IDiscountStrategy
    {
        public double Calculate(double price, double discountValue)
        {
            if (discountValue<4 || discountValue>95)
            {
                throw new ArgumentException("Invalid percentage");
            }
            return price-price*discountValue/100;
        }
    }
}
