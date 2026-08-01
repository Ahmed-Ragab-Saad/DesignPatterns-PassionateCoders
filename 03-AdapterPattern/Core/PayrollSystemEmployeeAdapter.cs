namespace _03_AdapterPattern.Core
{
    public class PayrollSystemEmployeeAdapter
    {
        private readonly Employee _employee;
        private readonly IEnumerable<PayrollSystemPayItemAdapter> _payItems;

        public PayrollSystemEmployeeAdapter(Employee employee)
        {
            _employee = employee;
            _payItems = _employee.PayItems.Select(payItem => new PayrollSystemPayItemAdapter(payItem)).ToList();
        }

        public string FullName => _employee.FullName;
        public IEnumerable<PayrollSystemPayItemAdapter> PayItems => _payItems;
    }
}
