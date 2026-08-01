namespace _03_AdapterPattern.Core
{
    public class EmployeesDataReader
    {
        public IEnumerable<Employee> GetEmployees()
        {
            return new List<Employee>()
            {
                new Employee()
                {
                    FirstName = "Mohamed",
                    SecondName = "Ahmed",
                    LastName = "Elmahdy",
                    PayItems = new List<PayItem>
                    {
                        new PayItem() { Name = "Basic Salary", Value = 1000 },
                        new PayItem() { Name = "Transportation", Value = 250 },
                        new PayItem() { Name = "Medical Insurance", Value = 150, IsDeduction = true },
                    }
                },
                new Employee()
                {
                    FirstName = "Ibrahim",
                    SecondName = "Khaled",
                    LastName = "Elnaggar",
                    PayItems = new List<PayItem>
                    {
                        new PayItem() { Name = "Basic Salary", Value = 1000 },
                        new PayItem() { Name = "Transportation", Value = 250 },
                        new PayItem() { Name = "Medical Insurance", Value = -150 },
                    }
                }
            };
        }
    }
}
