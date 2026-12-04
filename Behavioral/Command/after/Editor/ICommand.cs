// ICommand.cs: an action you can do, and undo
interface ICommand
{
    void Execute();
    void Undo();
}

