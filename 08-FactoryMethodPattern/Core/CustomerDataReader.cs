namespace _04_StrategyPattern.Core
{
    public class CustomerDataReader
    {
        public IEnumerable<Customer> GetCustomers()
        {
            return new[]
            {
                new Customer
                {
                    Id = 1,
                    Name = "Mohamed Ahmed Elmahdy",
                    Category = CustomerCategory.Gold
                },
                new Customer
                {
                    Id = 2,
                    Name = "Ibrahim Khalid Elnaggar",
                    Category = CustomerCategory.Silver
                },
                new Customer
                {
                    Id = 3,
                    Name = "Lord Voldmort",
                    Category = CustomerCategory.None
                }
            };
        }
    }
}
