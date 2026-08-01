using _04_StrategyPattern.Core;

namespace _05_SimpleFactoryPattern.Core.ShoppingCarts
{
    public class OnlineShoppingCart : ShoppingCart
    {
        protected override void ApplyDiscount(Invoice invoice)
        {
            if (invoice.TotalPrice >= 10000)
                invoice.DiscountPercentage = 0.05;
        }
    }
}
