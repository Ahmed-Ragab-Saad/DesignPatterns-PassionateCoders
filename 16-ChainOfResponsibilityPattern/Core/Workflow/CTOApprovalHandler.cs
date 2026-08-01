namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public class CTOApprovalHandler : ApprovalHandler
    {
        // CTO can approve Technical Manager requests
        public override void Process(VacationRequest request)
        {
            if (request.Employee.JobTitle == JobTitle.TechnicalManager)
            {
                Console.WriteLine("Request has been approved by CTO");
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
