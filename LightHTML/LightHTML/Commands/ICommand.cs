namespace LightHTML.Commands
{
    // Інтерфейс команди
    public interface ICommand
    {
        void Execute();
        void Undo();
        string GetDescription();
    }
}