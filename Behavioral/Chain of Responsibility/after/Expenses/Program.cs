// Program.cs: build the chain once, then send expenses to its start
var approvals = new TeamLead();
approvals.Then(new Manager()).Then(new Director()).Then(new Board());

approvals.Approve(400);
approvals.Approve(3_000);
approvals.Approve(50_000);

