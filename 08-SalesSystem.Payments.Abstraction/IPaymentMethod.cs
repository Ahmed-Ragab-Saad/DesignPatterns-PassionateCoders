namespace _08_SalesSystem.Payments.Abstraction
{
    public interface IPaymentMethod
    {
        Payment Charge(int customerId, double amount);
    }
}
