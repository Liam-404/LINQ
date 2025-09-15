using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Garrison_Jonae
{
    public class Game
    {
        public string Title { get; set; }
        public char Esrb { get; set; }
        public string Genre { get; set; }

        public Game(string title, char esrb, string genre)
        {
            Title = title;
            Esrb = esrb;
            Genre = genre;
        }
    }
}