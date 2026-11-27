using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Задача: Большие гонки. Четыре команды играют в шесть случайно выбранных испытаний.");
        Console.WriteLine("Баллы условные и выбираются случайно. Ввод не требуется.\n");
        List<Team> teams = new List<Team>
        {
            new Team("Россия"), new Team("Франция"), new Team("Китай"), new Team("Казахстан")
        };
        foreach (Team team in teams) Console.WriteLine($"{team.Country}: {team.Members.Count} участников");
        List<IGame> games = new List<IGame>
        {
            new Beach(), new Mousetrap(), new Sea(), new Fishing(), new Postmen(), new Slide(), new Relay()
        };
        GreatRace show = new GreatRace(teams, games, new Random());
        show.Run();
    }
}
