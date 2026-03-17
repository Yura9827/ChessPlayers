using System;


namespace ChessPlayers
{
    class Program
    {
        static void Main(string[] args)
        {
            PrintUkrainianPlayers("Top100ChessPlayers.csv");
        }

        static void PrintUkrainianPlayers(string file)
        {
            List<Player> list = File.ReadAllLines(file)
                                    .Skip(1)
                                    .Select(Player.ParseFileCsv)
                                    .Where(players => players.Country == "UKR")
                                    .OrderBy(players => players.BirthYear)
                                    .ToList();

            foreach (var p in list)
            {
                Console.WriteLine(p);
            }
        }
    }
}
