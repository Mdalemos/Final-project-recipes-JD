using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Favorite
    {
        public Favorite()
        {
        }

        public Favorite(int recipeID, int userID)
        {
            RecipeID = recipeID;
            UserID = userID;
        }

        public int RecipeID {  get; set; }

        public int UserID { get; set; }

        public string Title { get; set; }



    }
}
