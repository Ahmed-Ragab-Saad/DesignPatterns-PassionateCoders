namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public class TechnicalManagerApprovalHandler : ApprovalHandler
    {
        // Technical Manager can approve Developer requests with more than 3 days and Team Leader requests as well
        public override void Process(VacationRequest request)
        {
            if (request.Employee.JobTitle == JobTitle.TeamLeader ||
                (request.Employee.JobTitle == JobTitle.Developer && request.TotalDays > 3))
            {
                Console.WriteLine("Request has been approved by Technical Manager");
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
