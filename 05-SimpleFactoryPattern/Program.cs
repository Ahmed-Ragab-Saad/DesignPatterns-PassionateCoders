using _04_StrategyPattern.Core;
using _04_StrategyPattern.Core.DiscountStrategies;

namespace _05_SimpleFactoryPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var dataReader = new CustomerDataReader();
            var customers = dataReader.GetCustomers();

            while (true)
            {
                Console.WriteLine("Customer List: [1] Mohamed Ahmed Elmahdy [2] Ibrahim Khalid Elnaggar");
                Console.Write("Enter Customer ID: ");
                var customerId = int.Parse(Console.ReadLine());
                Console.Write("Enter Item Quantity: ");
                var quantity = int.Parse(Console.ReadLine());
                Console.Write("Enter Unit Price: ");
                var unitPrice = int.Parse(Console.ReadLine());

                var customer = customers.First(x => x.Id == customerId);

                ICustomerDiscountStrategy customerDiscountStrategy =
                    new CustomerDiscountStrategyFactory().CreateCustomerDiscountStrategy(customer.Category);

                var invoiceManager = new InvoiceManager();
                invoiceManager.SetDiscountStrategy(customerDiscountStrategy);

                var invoice = invoiceManager.CreateInvoice(customer, quantity, unitPrice);

                Console.WriteLine($"Invoice created for customer `{customer.Name}` with net price: {invoice.NetPrice}");
                Console.WriteLine("Press any key to create anoter invoice");
                Console.ReadKey();
                Console.WriteLine("-----------------------------------------------");
            }
        }
    }
}
