// States.cs: each state allows only what makes sense
class Pending : OrderState
{
    public override string Name => "Pending";
    public override OrderState Pay() => new Paid();
    public override OrderState Cancel() => new Cancelled();
}

class Paid : OrderState
{
    public override string Name => "Paid";
    public override OrderState Ship() => new Shipped();
    public override OrderState Cancel()
    {
        Console.WriteLine("  Cancelled, refund issued");
        return new Cancelled();
    }
}

class Shipped : OrderState
{
    public override string Name => "Shipped";
    public override OrderState Deliver() => new Delivered();
}

class Delivered : OrderState
{
    public override string Name => "Delivered";
}

class Cancelled : OrderState
{
    public override string Name => "Cancelled";
}

