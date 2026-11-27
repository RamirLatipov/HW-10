// Каждая игра — отдельная стратегия с общим методом Play.
interface IGame
{
    string Name { get; }
    int Play(Team team, Random random);
}

class Beach : IGame
{
    public string Name { get { return "Пляж"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
class Mousetrap : IGame
{
    public string Name { get { return "Мышеловка"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
class Sea : IGame
{
    public string Name { get { return "Море"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
class Fishing : IGame
{
    public string Name { get { return "Рыбалка"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
class Postmen : IGame
{
    public string Name { get { return "Почтальоны"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
class Slide : IGame
{
    public string Name { get { return "Горка"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
// Новая игра добавлена отдельным классом, без изменений в GreatRace.
class Relay : IGame
{
    public string Name { get { return "Эстафета"; } }
    public int Play(Team team, Random random) { return random.Next(1, 16); }
}
