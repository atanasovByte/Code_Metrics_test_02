using DiscountStrategy.Strategy;

namespace DiscountStrategy
{
    public class DiscountFactory
    {
        private readonly Dictionary<string, IDiscountStrategy> _strategies =
    new Dictionary<string, IDiscountStrategy>(StringComparer.OrdinalIgnoreCase)
    {
            { "percent", new PercentDiscount() },
            { "flat", new FlatDiscount() },
            { "vip", new VipDiscount() },
            { "blackfriday", new BlackFridayDiscount() }
    };

        public IDiscountStrategy GetStrategy(string type)
        {
            if (_strategies.TryGetValue(type, out IDiscountStrategy strategy))
                return strategy;

            throw new ArgumentException("Invalid discount type");
        }
    }
}
