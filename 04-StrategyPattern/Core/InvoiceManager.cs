using _04_StrategyPattern.Core.DiscountStrategies;

namespace _04_StrategyPattern.Core
{
    public class InvoiceManager
    {
        private ICustomerDiscountStrategy _customerDiscountStrategy;
        public void SetDiscountStrategy(ICustomerDiscountStrategy strategy)
        {
            _customerDiscountStrategy = strategy;
        }
        public Invoice CreateInvoice(Customer customer, double quantity, double unitPrice)
        {
            var Invoice = new Invoice
            {
                Customer = customer,
                Lines = new[]
                    {
                        new InvoiceLine(){ Quantity = quantity, UnitPrice = unitPrice }
                    }
            };
            Invoice.DiscountPercentage = _customerDiscountStrategy.CalculateDiscount(Invoice.TotalPrice);
            return Invoice;
        }
    }
}
