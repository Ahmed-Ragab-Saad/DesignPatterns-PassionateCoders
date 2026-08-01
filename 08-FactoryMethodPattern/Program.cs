using _04_StrategyPattern.Core;
using _05_SimpleFactoryPattern.Core;
using _05_SimpleFactoryPattern.Core.Payments;
using _05_SimpleFactoryPattern.Core.ShoppingCarts;
using _08_SalesSystem.Payments.Abstraction;

namespace _05_SimpleFactoryPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var customers = new CustomerDataReader().GetCustomers();
            var items = new ItemDataReaders().GetItems();

            while (true)
            {
                Console.WriteLine("Customer List:");
                foreach (var cust in customers)
                    Console.WriteLine($"\t{cust.Id}. {cust.Name} ({cust.Category})");
                Console.WriteLine();

                Console.WriteLine("Item List:");
                foreach (var item in items)
                    Console.WriteLine($"\t{item.Id}. {item.Name} ({item.UnitPrice:00})");
                Console.WriteLine();

                Console.Write("Enter Customer ID: ");
                var customerId = int.Parse(Console.ReadLine());

                Console.Write("Select Shopping Cart Type (Online | InStore): ");
                ShoppingCart shoppingCart = Console.ReadLine().Equals("Online", StringComparison.OrdinalIgnoreCase) ?
                    new OnlineShoppingCart() : new InStoreShoppingCart();

                while (true)
                {
                    Console.Write("Enter Item ID (0 to Complete the order): ");
                    var itemId = int.Parse(Console.ReadLine());

                    if (itemId == 0)
                        break;

                    Console.Write("Enter Item Quantity: ");
                    var quantity = double.Parse(Console.ReadLine());
                    var item = items.First(x => x.Id == itemId);
                    shoppingCart.AddItem(itemId, quantity, item.UnitPrice);
                }

                var selectedCustomer = customers.First(x => x.Id == customerId);

                Console.Write("Select Payment Method (Visa | PayPal): ");
                PaymentProcessor paymentProcessor = Console.ReadLine() == "Visa" ? new VisaPaymentProcessor() : new PayPalPaymentProcessor();
                shoppingCart.Checkout(selectedCustomer, paymentProcessor);

                Console.WriteLine("Press any key to create another invoice");
                Console.ReadKey();
                Console.WriteLine("----------------------------------");
            }
        }
    }
}
