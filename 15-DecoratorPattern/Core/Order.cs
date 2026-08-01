namespace _15_DecoratorPattern.Core
{
    public class Order
    {
        private List<OrderLine> _lines = new();

        public IEnumerable<OrderLine> Lines => _lines.AsReadOnly();

        public void AddLine(int itemId, double quantity, decimal unitPrice)
        {
            _lines.Add(new OrderLine { ItemId = itemId, Quantity = quantity, UnitPrice = unitPrice });
        }
    }
}
