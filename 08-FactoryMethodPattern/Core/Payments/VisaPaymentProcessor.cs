using _08_SalesSystem.Payments.Abstraction;

namespace _05_SimpleFactoryPattern.Core.Payments
{
    public class VisaPaymentProcessor : PaymentProcessor
    {
        protected override IPaymentMethod CreatePaymentMethod()
        {
            return new VisaPaymentMethod();
        }
    }
}
