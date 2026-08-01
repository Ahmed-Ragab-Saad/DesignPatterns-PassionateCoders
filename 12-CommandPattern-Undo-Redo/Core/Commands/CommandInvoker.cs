
namespace _10_CommandPattern.Core.Commands
{
    public class CommandInvoker
    {
        private List<ICommand> _commands = new();
        private Stack<ICommand> _executedCommands = new();
        private Stack<ICommand> _undoneCommands = new();

        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }

        public void ExecuteCommands()
        {
            foreach (var command in _commands)
            {
                ExecuteCommand(command);
            }
            ClearCommands();
        }

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _executedCommands.Push(command);
        }

        public void Undo()
        {
            var command = _executedCommands.Pop();
            command.Undo();
            _undoneCommands.Push(command);
        }

        public void Redo()
        {
            var command = _undoneCommands.Pop();
            ExecuteCommand(command);
        }

        public void ClearCommands()
        {
            _commands.Clear();
        }

        internal IEnumerable<ICommand> GetCommands() => _commands.AsReadOnly();
    }
}
