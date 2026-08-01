namespace _03_AdapterPattern.Core
{
    public class PayrollSystemPayItemAdapter
    {
        private readonly PayItem _payItem;

        public PayrollSystemPayItemAdapter(PayItem payItem)
        {
            _payItem = payItem;
        }

        public string Name => _payItem.Name;
        public decimal Value => _payItem.IsDeduction ? -_payItem.Value : _payItem.Value;
    }
}
