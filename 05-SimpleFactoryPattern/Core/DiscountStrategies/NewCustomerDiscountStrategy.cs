namespace _04_StrategyPattern.Core.DiscountStrategies
{
    public class NewCustomerDiscountStrategy : ICustomerDiscountStrategy
    {
        public double CalculateDiscount(double totalPrice)
        {
            return 0;
        }
    }
}
