using _04_StrategyPattern.Core;

namespace _05_SimpleFactoryPattern.Core.ShoppingCarts
{
    public abstract class ShoppingCart
    {
        private List<InvoiceLine> _lines = new();

        public void AddItem(int itemId, double quantity, double unitPrice)
        {
            _lines.Add(new InvoiceLine() { ItemId = itemId, Quantity = quantity, UnitPrice = unitPrice });
        }

        public void Checkout(Customer customer)
        {
            var invoice = new Invoice()
            {
                Customer = customer,
                Lines = _lines
            };

            ApplyTaxes(invoice);
            ApplyDiscount(invoice);
            ProcessPayment(invoice);
        }

        private void ApplyTaxes(Invoice invoice)
        {
            invoice.Taxes = invoice.TotalPrice * 0.15;
        }

        protected abstract void ApplyDiscount(Invoice invoice);

        private void ProcessPayment(Invoice invoice)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"({GetType().Name}) Invoice created for customer `{invoice.Customer.Name}` with new price: {invoice.NetPrice}");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
