namespace Solution2.Domain.Strategies
{
    public interface IDiscountStrategy
    {
        decimal ApplyDiscount(decimal amount);
    }
}