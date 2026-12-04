// Program.cs: copy meetings, and keep templates
var planning = new Meeting { Title = "Sprint planning", Attendees = ["Asha", "Ben"] };

Meeting retro = planning.Clone();
retro.Title = "Sprint retro";
retro.Attendees.Add("Chloe");

Console.WriteLine(planning);
Console.WriteLine(retro);

// Templates: ready-made meetings to copy from.
var templates = new Dictionary<string, Meeting>
{
    ["standup"] = new() { Title = "Daily stand-up", Attendees = ["Whole team"], Room = new("Room 2", 12) },
    ["review"] = new() { Title = "Design review", Attendees = ["Asha", "Lead"] },
};

Meeting monday = templates["standup"].Clone();
monday.Title += " (Monday)";
monday.Attendees.Add("Guest");
Console.WriteLine();
Console.WriteLine(monday);
Console.WriteLine(templates["standup"]);

