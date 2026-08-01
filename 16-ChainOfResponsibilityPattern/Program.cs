using _16_ChainOfResponsibilityPattern.Core;
using _16_ChainOfResponsibilityPattern.Core.Workflow;

namespace _16_ChainOfResponsibilityPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Team Leader can approve Developer requests up to 3 days otherwise it goes to Technical Manager
            Technical Manager can approve Developer requests with more than 3 days and Team Leader requests as well
            CTO can approve Technical Manager requests
            CEO can approve CTO requests
            */

            var employee = new Employee
            {
                Id = 1,
                Name = "Ibrahim Nada",
                DateOfBirth = new DateOnly(1995, 1, 1),
                HireDate = new DateOnly(2022, 1, 1),
                JobTitle = JobTitle.Developer
            };

            var request = new VacationRequest
            {
                Employee = employee,
                StartDate = DateTime.Today.AddDays(5),
                EndDate = DateTime.Today.AddDays(2)
            };

            var daysValidationHandler = new RequestDaysValidationHandler();
            var teamLeaderHandler = new TeamLeaderApprovalHandler();
            var technicalManagerHandler = new TechnicalManagerApprovalHandler();
            var ctoHandler = new CTOApprovalHandler();
            var ceoHandler = new CEOApprovalHandler();

            daysValidationHandler.SetNextHandler(teamLeaderHandler);
            teamLeaderHandler.SetNextHandler(technicalManagerHandler);
            technicalManagerHandler.SetNextHandler(ctoHandler);
            ctoHandler.SetNextHandler(ceoHandler);

            daysValidationHandler.Process(request);
        }
    }
}
