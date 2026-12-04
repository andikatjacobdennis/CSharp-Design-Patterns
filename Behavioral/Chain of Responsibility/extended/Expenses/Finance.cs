// Finance.cs: a new approver; its rule states its whole range
class Finance : Approver
{
    protected override string Name => "finance";
    protected override bool CanApprove(decimal amount) => amount is > 5_000 and <= 10_000;
}

