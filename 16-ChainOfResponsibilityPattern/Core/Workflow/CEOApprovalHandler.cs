namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public class CEOApprovalHandler : ApprovalHandler
    {
        // CEO can approve CTO requests
        public override void Process(VacationRequest request)
        {
            if (request.Employee.JobTitle == JobTitle.CTO)
            {
                Console.WriteLine("Request has been approved by CEO");
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
