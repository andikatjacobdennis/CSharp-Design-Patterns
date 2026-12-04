// OrderState.cs: by default, every action is refused
abstract class OrderState
{
    public abstract string Name { get; }

    public virtual OrderState Pay() => Refuse("pay");
    public virtual OrderState Ship() => Refuse("ship");
    public virtual OrderState Deliver() => Refuse("deliver");
    public virtual OrderState Cancel() => Refuse("cancel");

    protected OrderState Refuse(string action)
    {
        Console.WriteLine($"  Can't {action}: the order is {Name}");
        return this;
    }
}

