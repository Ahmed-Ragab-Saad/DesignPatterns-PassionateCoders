
namespace _10_CommandPattern.Core.Commands
{
    public class CommandInvoker
    {
        private List<ICommand> _commands = new();

        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }

        public void ExecuteCommands()
        {
            foreach (var command in _commands)
            {
                command.Execute();
            }
            ClearCommands();
        }

        public void ClearCommands()
        {
            _commands.Clear();
        }

        internal IEnumerable<ICommand> GetCommands() => _commands.AsReadOnly();
    }
}
