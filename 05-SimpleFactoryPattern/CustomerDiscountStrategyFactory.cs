using _04_StrategyPattern.Core;
using _04_StrategyPattern.Core.DiscountStrategies;

namespace _05_SimpleFactoryPattern
{
    public class CustomerDiscountStrategyFactory
    {
        public ICustomerDiscountStrategy CreateCustomerDiscountStrategy(CustomerCategory category)
        {
            if (category == CustomerCategory.Silver)
                return new SilverCustomerDiscountStrategy();
            else if (category == CustomerCategory.Gold)
                return new GoldCustomerDiscountStrategy();
            else if (category == CustomerCategory.New)
                return new NewCustomerDiscountStrategy();
            return null!;
        }
    }
}
