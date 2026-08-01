namespace _10_CommandPattern.Core.Commands
{
    public class AddProductCommand : ICommand
    {
        private readonly Order _order;
        private readonly Product _product;
        private readonly double _quantity;

        public AddProductCommand(Order order, Product product, double quantity)
        {
            this._order = order;
            this._product = product;
            this._quantity = quantity;
        }

        public void Execute()
        {
            _order.AddProduct(_product, _quantity);
        }
    }
}
