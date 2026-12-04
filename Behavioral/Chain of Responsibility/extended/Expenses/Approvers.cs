// Approvers.cs: each approver knows only its own limit
class TeamLead : Approver
{
    protected override string Name => "the team lead";
    protected override bool CanApprove(decimal amount) => amount <= 1_000;
}

class Manager : Approver
{
    protected override string Name => "the manager";
    protected override bool CanApprove(decimal amount) => amount <= 5_000;
}

class Director : Approver
{
    protected override string Name => "the director";
    protected override bool CanApprove(decimal amount) => amount <= 20_000;
}

class Board : Approver
{
    protected override string Name => "the board";
    protected override bool CanApprove(decimal amount) => true;
}

