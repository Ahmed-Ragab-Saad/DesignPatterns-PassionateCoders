namespace _02_SingletoPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter base currency: ");
                var baseCurrency = Console.ReadLine();
                Console.Write("Enter target currency: ");
                var targetCurrency = Console.ReadLine();
                Console.Write("Enter amount: ");
                var amount = decimal.Parse(Console.ReadLine());
                //var converter = new CurrencyConverter();
                var exchangeAmount = CurrencyConverter.Instance.Convert(baseCurrency, targetCurrency, amount);
                Console.WriteLine($"{amount} {baseCurrency} = {exchangeAmount} {targetCurrency}");
                Console.WriteLine("------------------------------------------------------------------");
            }
        }
    }
}
