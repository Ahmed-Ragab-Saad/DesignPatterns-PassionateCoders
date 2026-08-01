using System.Diagnostics;

namespace _15_DecoratorPattern.Core
{
    public class OrderProcessingProfilingDecorator : IOrderProcessor
    {
        private readonly IOrderProcessor _orderProcessor;

        public OrderProcessingProfilingDecorator(IOrderProcessor orderProcessor)
        {
            _orderProcessor = orderProcessor;
        }

        public void Process(Order order)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            _orderProcessor.Process(order);
            stopwatch.Stop();
            Console.WriteLine($"Order took '{stopwatch.Elapsed.TotalSeconds}s' to be processed.");
        }
    }
}
