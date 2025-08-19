using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Recipeingredients
    {
    

        public int AllingredientID {get; set;}

        public string Title { get; set; }

        public int UnitID { get; set;}

        public int Quantity { get; set;}

        public int RecipeID { get; set; }

        public string UnitDescription { get; set; }


        public Recipeingredients()
        {
        }

        public Recipeingredients(string title, int unitID, int quantity)
        {
            Title = title;
            UnitID = unitID;
            Quantity = quantity;
        }

        public Recipeingredients(int allingredientID, string title, int unitID, int quantity, int recipeID, string unitDescription)
        {
            AllingredientID = allingredientID;
            Title = title;
            UnitID = unitID;
            Quantity = quantity;
            RecipeID = recipeID;
            UnitDescription = unitDescription;
        }
    }
}
