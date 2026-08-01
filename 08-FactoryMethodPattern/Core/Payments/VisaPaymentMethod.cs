using _08_SalesSystem.Payments.Abstraction;

namespace _05_SimpleFactoryPattern.Core.Payments
{
    public class VisaPaymentMethod : IPaymentMethod
    {
        public Payment Charge(int customerId, double amount)
        {
            // todo.. Charge the customer with amount + 0.02 commission only id amount < 10000
            var commission = amount < 10000 ? amount * 0.02 : 0;
            return new Payment()
            {
                CustomerId = customerId,
                ChargedAmount = amount + commission,
                ReferenceNumber = Guid.NewGuid()
            };
        }
    }
}
