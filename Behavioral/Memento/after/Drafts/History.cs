// History.cs: keeps snapshots, without looking inside them
class History
{
    private readonly Stack<ISnapshot> _snapshots = new();

    public void Push(ISnapshot snapshot) => _snapshots.Push(snapshot);

    public ISnapshot? Pop() => _snapshots.TryPop(out var snapshot) ? snapshot : null;
}

