using _09_StatePattern.Core.States;

namespace _09_StatePattern.Core
{
    public class Order
    {
        public Order()
        {
            State = new OrderDraftState(this);
        }

        //public OrderState State { get; private set; }
        public IOrderState State { get; internal set; }
        public List<OrderLine> Lines { get; set; } = new();

        //public void SetState(OrderState newState)
        //{
        //    if (
        //        (State == OrderState.Draft && newState != OrderState.Confirmed) ||
        //        (State == OrderState.Confirmed && newState != OrderState.Canceled && newState != OrderState.UnderProcessing) ||
        //        (State == OrderState.UnderProcessing && newState != OrderState.Shipped) ||
        //        (State == OrderState.Shipped && newState != OrderState.Delivered) ||
        //        (State == OrderState.Delivered && newState != OrderState.Returned)
        //    )
        //        throw new InvalidOperationException($"Moving from state '{State}' to state '{newState}' is not supported");
        //    else
        //        State = newState;
        //}

        public void Cancel()
        {
            State.Cancel();
        }

        public void Confirm()
        {
            State.Confirm();
        }

        public void Deliver()
        {
            State.Deliver();
        }

        public void Process()
        {
            State.Process();
        }

        public void Return()
        {
            State.Return();
        }

        public void Ship()
        {
            State.Ship();
        }
    }
}
