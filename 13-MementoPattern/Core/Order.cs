using _10_CommandPattern.Core.Memento;

namespace _10_CommandPattern.Core
{
    public class Order
    {

        public int Id { get; } = Random.Shared.Next(1, 1000);

        private List<OrderLine> _lines = new();

        public IEnumerable<OrderLine> Lines => _lines.AsReadOnly();

        public void AddProduct(Product product, double quantity)
        {
            _lines.Add(new OrderLine { ProductId = product.Id, UnitPrice = product.UnitPrice, Quantity = quantity });

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Product `{product.Name}` added, Order now contains {_lines.Count} products");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void RemoveProductAt(int index)
        {
            _lines.RemoveAt(index);
        }

        public OrderMemento SaveStateToMemento()
        {
            return new OrderMemento(_lines.ToArray());
        }

        public void RestoreStateFromMemento(OrderMemento memento)
        {
            _lines = new List<OrderLine>(memento.GetLines());
        }
    }
}
