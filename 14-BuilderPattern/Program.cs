namespace _14_BuilderPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = new SalaryCalculatorBuilder();
            while (true)
            {
                Console.WriteLine("Select an Option:");
                Console.WriteLine("1. Add 20% Bonus");
                Console.WriteLine("2. Deduct 10% Taxes");
                Console.WriteLine("3. Add 2000 Education Package");
                Console.WriteLine("4. Add 1000 Transportation");
                Console.WriteLine("5. Send Payslip to Employee");
                Console.WriteLine("6. Post Voucher to GL");
                Console.WriteLine("0. Build");

                var option = int.Parse(Console.ReadLine());
                if (option == 1)
                    builder.WithBonus(20);
                else if (option == 2)
                    builder.WithTaxes(10);
                else if (option == 3)
                    builder.WithEducationPackage(2000);
                else if (option == 4)
                    builder.WithTransportation(1000);
                else if (option == 5)
                    builder.SendPayslipToEmployee(true);
                else if (option == 6)
                    builder.PostVoucherToGL(true);
                else if (option == 0)
                {
                    var calculator = builder.Build();
                    var employee = new Employee("Eslam Ashraf", "eslam@example.com", 50000);
                    var salary = calculator.Calculate(employee);
                    Console.ReadKey();
                    builder = new SalaryCalculatorBuilder();
                }
            }
        }
    }
}
