// Program.cs: copy last week's planning meeting
var planning = new Meeting { Title = "Sprint planning", Attendees = ["Asha", "Ben"] };

Meeting retro = planning.Clone();
retro.Title = "Sprint retro";
retro.Attendees.Add("Chloe");

Console.WriteLine(planning);
Console.WriteLine(retro);

