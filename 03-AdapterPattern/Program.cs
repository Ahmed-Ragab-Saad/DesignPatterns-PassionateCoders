using _03_AdapterPattern.Core;
using System.Text;
using System.Text.Json;

namespace _03_AdapterPattern
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var payrollCalculatorUrl = "https://localhost:7067/api/PayrollCalculator";
            var reader = new EmployeesDataReader();
            var employees = reader.GetEmployees();

            var client = new HttpClient();
            foreach (var employee in employees)
            {
                var request = new HttpRequestMessage(HttpMethod.Post, payrollCalculatorUrl);
                var employeeAdapter = new PayrollSystemEmployeeAdapter(employee);
                request.Content = new StringContent(JsonSerializer.Serialize(employeeAdapter), Encoding.UTF8, "application/json");

                var response = await client.SendAsync(request);
                var responseJson = await response.Content.ReadAsStringAsync();
                var salary = decimal.Parse(responseJson);

                Console.WriteLine($"Salary for employee `{employee.FullName}` as of today = {salary}");
            }
            Console.ReadKey();
        }
    }
}
