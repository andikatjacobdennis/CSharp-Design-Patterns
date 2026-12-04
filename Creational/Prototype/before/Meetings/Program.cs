// Program.cs: copy last week's planning meeting
var planning = new Meeting { Title = "Sprint planning", Attendees = ["Asha", "Ben"] };

Meeting retro = planning.Copy();
retro.Title = "Sprint retro";
retro.Attendees.Add("Chloe");

Console.WriteLine($"{planning.Title}: {string.Join(", ", planning.Attendees)}");
Console.WriteLine($"{retro.Title}: {string.Join(", ", retro.Attendees)}");

