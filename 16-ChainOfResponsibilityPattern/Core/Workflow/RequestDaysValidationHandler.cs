namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public class RequestDaysValidationHandler : ApprovalHandler
    {
        public override void Process(VacationRequest request)
        {
            if (request.TotalDays < 1)
            {
                Console.WriteLine("Request has been Rejected because of invalid days");
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
