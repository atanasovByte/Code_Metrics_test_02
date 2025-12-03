namespace DiscountStrategy.Strategy
{
    public interface IDiscountStrategy
    {
        double Calculate(double price, double discountValue);
    }
}
