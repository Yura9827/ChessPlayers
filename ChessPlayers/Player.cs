using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessPlayers
{
    internal class Player
    {
        public int Rank {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Country { get; set; }
        public int Rating {  get; set; }
        public int BirthYear { get; set; }


        public override string ToString()
        {
            return $"Rank: {Rank,1} | Full Name: {FirstName + " " + LastName, -23} | Rating: {Rating, 5} | From: {Country, -5} | born in {BirthYear, 4}";
        }


        public static Player ParseFileCsv(string file)
        {
            string[] chessPlayers = file.Split(';');

            return new Player
            {
                Rank = int.Parse(chessPlayers[0]),
                FirstName = chessPlayers[1].Split(',')[0].Trim(),
                LastName = chessPlayers[1].Split(',')[1].Trim(),
                Country = chessPlayers[3],
                Rating = int.Parse(chessPlayers[4]),
                BirthYear = int.Parse(chessPlayers[6])
            };
        }
    }
}
