namespace _10_CommandPattern.Core.Commands
{
    public class MacroStorage
    {
        private MacroStorage()
        {
        }

        public static MacroStorage Instance { get; } = new();

        private List<Macro> _macros = new();

        public void CreateMacro(IEnumerable<ICommand> commands)
        {
            var macro = new Macro(_macros.Count + 1, commands.ToList());
            _macros.Add(macro);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Macro #{macro.Id} saved.");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public IEnumerable<Macro> GetMacros() => _macros.AsReadOnly();

        public Macro GetMacro(int id)
        {
            return _macros.First(x => x.Id == id);
        }
    }
}
