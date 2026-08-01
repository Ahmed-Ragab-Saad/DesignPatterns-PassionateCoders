namespace _08_SalesSystem.Payments.Abstraction
{
    public abstract class PaymentProcessor
    {
        public Payment ProcessPayment(int customerId, double amount)
        {
            var paymentMethod = CreatePaymentMethod();
            var payment = paymentMethod.Charge(customerId, amount);

            // Do extra work (Log payment, Print invoice, Send invoice by mail, etc.)

            return payment;
        }

        protected abstract IPaymentMethod CreatePaymentMethod();
    }
}
