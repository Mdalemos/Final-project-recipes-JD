using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Comments
    {
        public Comments(string descriptionC, int userID)
        {
            DescriptionC = descriptionC;
            UserID = userID;
        }

        public Comments(string descriptionc, int recipeID, int userID)
        {
            DescriptionC = descriptionc;
            RecipeID = recipeID;
            UserID = userID;
        }

        public string DescriptionC { get; set; }

        public int RecipeID { get; set; }

        public int UserID { get; set; }

        public Comments() { }

        public string UserLogin { get; set; }
    }
}
