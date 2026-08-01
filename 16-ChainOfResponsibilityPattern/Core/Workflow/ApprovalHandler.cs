namespace _16_ChainOfResponsibilityPattern.Core.Workflow
{
    public abstract class ApprovalHandler : IApprovalHandler
    {
        private IApprovalHandler _next;

        public abstract void Process(VacationRequest request);

        public void SetNextHandler(IApprovalHandler next)
        {
            _next = next;
        }

        protected void CallNext(VacationRequest request)
        {
            if (_next != null)
                _next.Process(request);
        }
    }
}
