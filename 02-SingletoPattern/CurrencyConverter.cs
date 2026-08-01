namespace _02_SingletoPattern
{
    public class CurrencyConverter
    {
        private IEnumerable<ExchangeRate> _exchangeRates;

        //1-Private Ctor
        private CurrencyConverter()
        {
            LoadExchangeRates();
        }

        private static object _lock = new();
        //2-Private static instance
        ////Eager
        //private static CurrencyConverter _instance = new();
        ////Lazy
        private static CurrencyConverter _instance;

        //3
        public static CurrencyConverter Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new();
                        }
                    }
                }
                return _instance;
            }
        }

        private void LoadExchangeRates()
        {
            Thread.Sleep(3000);

            _exchangeRates = new[]
            {
                new ExchangeRate("USD", "SAR", 3.75M),
                new ExchangeRate("USD", "EGP", 30.60M),
                new ExchangeRate("SAR", "EGP", 8.16M)
            };
        }

        public decimal Convert(string baseCurrency, string targetCurrency, decimal amount)
        {
            var exchangeRate = _exchangeRates.FirstOrDefault(rate => rate.BaseCurrency == baseCurrency && rate.TargetCurrency == targetCurrency);
            if (exchangeRate is null)
            {
                return amount;
            }
            return amount * exchangeRate.Rate;
        }
    }
}
