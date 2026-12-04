// Meeting.cs: a meeting that knows how to copy itself
class Meeting
{
    public string Title { get; set; } = "";
    public List<string> Attendees { get; set; } = [];
    public Room Room { get; set; } = new("Room 1", 8);

    public Meeting Clone() => new()
    {
        Title = Title,
        Attendees = [.. Attendees],
        Room = Room,
    };

    public override string ToString() => $"{Title} in {Room.Name}: {string.Join(", ", Attendees)}";
}

