namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public interface IApprovalHandler
    {
        void SetNextHandler(IApprovalHandler next);
        void Process(VacationRequest request);
    }
}
