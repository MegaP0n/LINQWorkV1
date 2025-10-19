using Info;
using Options;

using (var context = new AppDbContext())
{
    var game1 = new Game()
    {
        Name = "CyberPunk 2077",
        Studio = "CD Project",
        Style = "Cyberpunk",
        Date = new DateOnly(2020, 12, 10)
    };

    var game2 = new Game()
    {
        Name = "GTA 5",
        Studio = "Rockstar Games",
        Style = "Adventure",
        Date = new DateOnly(2013, 09, 17)
    };

    context.games.Add(game1);
    context.games.Add(game2);
    context.SaveChanges();

    var Games = context.games;

    foreach (var game in Games)
    {
        Console.WriteLine(game);
    }
}

