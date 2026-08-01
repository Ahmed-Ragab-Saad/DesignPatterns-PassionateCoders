namespace _10_CommandPattern.Core.Memento
{
    public class Caretaker
    {
        private List<OrderMemento> _mementos = new();

        public int AddMemento(OrderMemento memento)
        {
            _mementos.Add(memento);
            return _mementos.Count - 1;
        }

        public OrderMemento GetMemento(int index)
        {
            return _mementos[index];
        }
    }
}
