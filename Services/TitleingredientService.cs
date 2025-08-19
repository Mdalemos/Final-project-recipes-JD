using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TitleingredientService
    {
        public bool ValidateIngredient(string Title)
        {
            IngredientRepository IR1 = new IngredientRepository();

            if (string.IsNullOrWhiteSpace(Title))
            {
                return false;
            }
            IR1.Insert(Title);
            return true;


        }
    }
}
