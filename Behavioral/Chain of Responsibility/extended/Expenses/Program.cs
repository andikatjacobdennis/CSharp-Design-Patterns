// Program.cs: one more link, between the manager and the director
var approvals = new TeamLead();
approvals.Then(new Manager()).Then(new Finance()).Then(new Director()).Then(new Board());

approvals.Approve(400);
approvals.Approve(3_000);
approvals.Approve(8_000);
approvals.Approve(50_000);

