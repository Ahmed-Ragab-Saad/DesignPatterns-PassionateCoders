namespace _14_BuilderPattern
{
    public class SalaryCalculatorBuilder
    {
        private int _taxPercentage = 0;
        private decimal _bonusPercentage = 0;
        private decimal _educationPackage = 0;
        private decimal _transportation = 0;
        private bool _sendPayslipToEmployee = true;
        private bool _postResultsToGL = true;

        public SalaryCalculatorBuilder WithTaxes(int taxPercentage)
        {
            LogMessage($"{taxPercentage}% taxes will be deducted.");
            _taxPercentage = taxPercentage;
            return this;
        }

        public SalaryCalculatorBuilder WithBonus(int bonusPercentage)
        {
            LogMessage($"{bonusPercentage}% bonus will be added.");
            _bonusPercentage = bonusPercentage;
            return this;
        }

        public SalaryCalculatorBuilder WithEducationPackage(int package)
        {
            LogMessage($"{package} EGP education package will be added.");
            _educationPackage = package;
            return this;
        }

        public SalaryCalculatorBuilder WithTransportation(int value)
        {
            LogMessage($"{value} EGP transportation will be added.");
            _transportation = value;
            return this;
        }

        public SalaryCalculatorBuilder SendPayslipToEmployee(bool send)
        {
            _sendPayslipToEmployee = send;
            return this;
        }

        public SalaryCalculatorBuilder PostVoucherToGL(bool post)
        {
            _postResultsToGL = post;
            return this;
        }

        private void LogMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public SalaryCalculator Build()
        {
            return new SalaryCalculator(_taxPercentage, _bonusPercentage, _educationPackage, _transportation,
                _sendPayslipToEmployee, _postResultsToGL);
        }
    }
}
