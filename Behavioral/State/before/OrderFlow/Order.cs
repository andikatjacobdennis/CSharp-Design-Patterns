// Order.cs: every action checks the status
enum Status { Pending, Paid, Shipped, Cancelled }

class Order
{
    public Status Status { get; private set; } = Status.Pending;

    public void Pay()
    {
        if (Status == Status.Pending) Status = Status.Paid;
        else Console.WriteLine($"  Can't pay: the order is {Status}");
    }

    public void Ship()
    {
        if (Status == Status.Paid) Status = Status.Shipped;
        else Console.WriteLine($"  Can't ship: the order is {Status}");
    }

    public void Cancel()
    {
        switch (Status)
        {
            case Status.Cancelled:
                Console.WriteLine("  Already cancelled");
                break;
            default:
                Status = Status.Cancelled;
                Console.WriteLine("  Cancelled, refund issued");
                break;
        }
    }
}

