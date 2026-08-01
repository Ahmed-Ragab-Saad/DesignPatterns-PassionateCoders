using _08_SalesSystem.Payments.Abstraction;

namespace _05_SimpleFactoryPattern.Core.Payments
{
    public class PayPalPaymentMethod : IPaymentMethod
    {
        public Payment Charge(int customerId, double amount)
        {
            // todo.. Charge the customer with amount + 0.05 commission
            return new Payment()
            {
                CustomerId = customerId,
                ChargedAmount = amount + amount * 0.05,
                ReferenceNumber = Guid.NewGuid()
            };
        }
    }
}
