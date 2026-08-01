namespace _16_ChainOfResponsibilityPattern.Core
{
    public class VacationRequest
    {
        public Employee Employee { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalDays => EndDate.Subtract(StartDate).TotalDays;
    }
}
