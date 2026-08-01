namespace _15_DecoratorPattern.Core
{
    public class OrderProcessor : IOrderProcessor
    {
        public virtual void Process(Order order)
        {
            if (order.Lines.Count() == 0)
                throw new Exception("Order is empty.");

            // Simulating order processing work
            Thread.Sleep(Random.Shared.Next(1000, 3000));

            Console.WriteLine("Order has been processed");
        }
    }
}
