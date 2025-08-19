using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Difficultylevels
    {
        public int DifficultyID {  get; set; }  

        public string Levels { get; set; }

        public Difficultylevels() { }
        public Difficultylevels(int difficultyID, string levels)
        {
            DifficultyID = difficultyID;
            Levels = levels;
        }

    }
}
