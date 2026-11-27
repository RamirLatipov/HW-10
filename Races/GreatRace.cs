class GreatRace
{
    private List<Team> teams;
    private List<IGame> games;
    private Random random;

    public GreatRace(List<Team> teams, List<IGame> games, Random random)
    {
        this.teams = teams;
        this.games = games;
        this.random = random;
    }

    public void Run()
    {
        if (games.Count < 6) throw new InvalidOperationException("Нужно минимум шесть разных игр.");
        List<IGame> remaining = new List<IGame>(games);
        for (int round = 1; round <= 6; round++)
        {
            int index = random.Next(remaining.Count);
            IGame game = remaining[index];
            remaining.RemoveAt(index);
            Console.WriteLine($"\nИспытание {round}: {game.Name}");
            foreach (Team team in teams)
            {
                int points = game.Play(team, random);
                team.AddPoints(points);
                Console.WriteLine($"{team.Country}: +{points} очков");
            }
        }
        Console.WriteLine("\nРезультаты:");
        foreach (Team team in teams) Console.WriteLine($"{team.Country}: {team.Points} очков");
        int best = teams.Max(team => team.Points);
        Console.WriteLine("Победитель или победители:");
        foreach (Team team in teams)
            if (team.Points == best) Console.WriteLine(team.Country);
    }
}
