using _15_DecoratorPattern.Core;

namespace _15_DecoratorPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var order = new Order();
            order.AddLine(1, 5, 1000);
            order.AddLine(2, 3, 2500);
            order.AddLine(3, 4, 1200);

            IOrderProcessor processor = new OrderProcessor();
            processor = new OrderProcessingExceptionHandlingDecorator(processor);
            processor = new OrderProcessingProfilingDecorator(processor);
            processor = new OrderProcessorQueuingDecorator(processor);
            processor.Process(order);

            Console.ReadKey();
        }
    }
}
