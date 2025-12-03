namespace DiscountStrategy.Strategy
{
    public class FlatDiscount : IDiscountStrategy
    {
        public double Calculate(double price, double discountValue)
        {
            if (discountValue < 0)
            {
                throw new ArgumentException("Invalid value");
            }
            if (discountValue>price)
            {
                discountValue = price;
            }
            return price - discountValue;
        }
    }
}
