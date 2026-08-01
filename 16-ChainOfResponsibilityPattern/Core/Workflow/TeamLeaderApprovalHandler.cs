namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public class TeamLeaderApprovalHandler : ApprovalHandler
    {
        // Team Leader can approve Developer requests up to 3 days otherwise it goes to Technical Manager
        public override void Process(VacationRequest request)
        {
            if (request.Employee.JobTitle == JobTitle.Developer && request.TotalDays <= 3)
            {
                Console.WriteLine("Request has been approved by Team Leader");
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
