using _08_SalesSystem.Payments.Abstraction;

namespace _05_SimpleFactoryPattern.Core.Payments
{
    public class PayPalPaymentProcessor : PaymentProcessor
    {
        protected override IPaymentMethod CreatePaymentMethod()
        {
            return new PayPalPaymentMethod();
        }
    }
}
