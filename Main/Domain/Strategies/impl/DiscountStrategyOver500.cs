namespace Solution2.Domain.Strategies.impl
{
    public class DiscountStrategyOver500 : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal amount)
        {
            if (amount > 500)
            {
                amount *= 0.9m;
            }
            return amount;
        }
    }
}