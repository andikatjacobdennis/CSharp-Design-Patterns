// Approver.cs: one link in the chain
abstract class Approver
{
    private Approver? _next;

    protected abstract string Name { get; }
    protected abstract bool CanApprove(decimal amount);

    // Links the next approver, and returns it, so links can be chained.
    public Approver Then(Approver next)
    {
        _next = next;
        return next;
    }

    public void Approve(decimal amount)
    {
        if (CanApprove(amount))
            Console.WriteLine($"{amount,8:N0}: approved by {Name}");
        else if (_next is not null)
            _next.Approve(amount);
        else
            Console.WriteLine($"{amount,8:N0}: nobody can approve this");
    }
}

