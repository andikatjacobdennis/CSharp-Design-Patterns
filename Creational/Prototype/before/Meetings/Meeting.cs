// Meeting.cs: a meeting that can be copied
class Meeting
{
    public string Title { get; set; } = "";
    public List<string> Attendees { get; set; } = [];

    public Meeting Copy() => (Meeting)MemberwiseClone();
}

