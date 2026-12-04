// Approvals.cs: who approves an expense
class Approvals
{
    public void Approve(decimal amount)
    {
        if (amount <= 1_000)
            Console.WriteLine($"{amount,8:N0}: approved by the team lead");
        else if (amount <= 5_000)
            Console.WriteLine($"{amount,8:N0}: approved by the manager");
        else if (amount > 5_000)
            Console.WriteLine($"{amount,8:N0}: approved by the director");
        else if (amount > 20_000)
            Console.WriteLine($"{amount,8:N0}: sent to the board");
    }
}

