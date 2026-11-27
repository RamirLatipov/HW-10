class Participant
{
    public string Name { get; }
    public Participant(string name) { Name = name; }
}

class Team
{
    public string Country { get; }
    public List<Participant> Members { get; } = new List<Participant>();
    public int Points { get; private set; }
    public Team(string country)
    {
        Country = country;
        for (int i = 1; i <= 15; i++) Members.Add(new Participant("Участник " + i));
    }
    public void AddPoints(int points) { Points += points; }
}
