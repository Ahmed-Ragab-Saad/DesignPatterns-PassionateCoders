namespace _15_DecoratorPattern.Core
{
    public class OrderProcessorQueuingDecorator : IOrderProcessor
    {
        private readonly IOrderProcessor _orderProcessor;
        private Queue<Order> _orders = new();

        public OrderProcessorQueuingDecorator(IOrderProcessor orderProcessor)
        {
            _orderProcessor = orderProcessor;
        }
        public void Process(Order order)
        {
            _orders.Enqueue(order);
            Console.WriteLine("Order has been queued.");
        }
    }
}
