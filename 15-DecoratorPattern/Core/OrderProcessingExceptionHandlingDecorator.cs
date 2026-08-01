namespace _15_DecoratorPattern.Core
{
    public class OrderProcessingExceptionHandlingDecorator : IOrderProcessor
    {
        private readonly IOrderProcessor _orderProcessor;

        public OrderProcessingExceptionHandlingDecorator(IOrderProcessor orderProcessor)
        {
            _orderProcessor = orderProcessor;
        }
        public void Process(Order order)
        {
            try
            {
                _orderProcessor.Process(order);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
