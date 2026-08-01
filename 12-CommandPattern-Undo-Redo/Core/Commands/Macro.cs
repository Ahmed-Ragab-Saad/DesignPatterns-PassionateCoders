namespace _10_CommandPattern.Core.Commands
{
    public class Macro
    {
        public Macro(int id, IEnumerable<ICommand> commands)
        {
            Id = id;
            Commands = commands;
        }

        public int Id { get; }

        public IEnumerable<ICommand> Commands { get; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
