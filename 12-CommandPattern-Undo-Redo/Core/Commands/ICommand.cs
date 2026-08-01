namespace _10_CommandPattern.Core.Commands
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}
