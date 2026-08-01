namespace _04_StrategyPattern.Core.DiscountStrategies
{
    public class NullCustomerDiscountStrategy : ICustomerDiscountStrategy
    {
        public double CalculateDiscount(double totalPrice)
        {
            return 0;
        }
    }
}
