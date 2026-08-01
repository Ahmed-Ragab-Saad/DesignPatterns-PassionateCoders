namespace _09_StatePattern.Core.States
{
    public interface IOrderState
    {
        void Confirm();
        void Cancel();
        void Process();
        void Ship();
        void Deliver();
        void Return();
    }
}
