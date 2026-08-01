namespace _10_CommandPattern.Core
{
    public class Product
    {
        public Product(int id, string name, double unitPrice, double stockBalance)
        {
            Id = id;
            Name = name;
            UnitPrice = unitPrice;
            StockBalance = stockBalance;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public double UnitPrice { get; set; }
        public double StockBalance { get; set; }

        public void AddStock(double quantity)
        {
            StockBalance += quantity;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Product `{Name}` stock changed to {StockBalance}");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
