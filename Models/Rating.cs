using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Rating
    {
        public int RatingID { get; set; }

        public int UserID { get; set; }

        public int RecipeID { get; set; }

        public int Classification {  get; set; }

        public double AverageRating { get; set; }
    }
}
