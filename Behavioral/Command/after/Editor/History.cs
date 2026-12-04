// History.cs: runs commands, and keeps them for undo
class History
{
    private readonly Stack<ICommand> _done = new();

    public void Run(ICommand command)
    {
        command.Execute();
        _done.Push(command);
    }

    public void Undo()
    {
        if (_done.TryPop(out var command))
            command.Undo();
        else
            Console.WriteLine("  Nothing to undo");
    }
}

