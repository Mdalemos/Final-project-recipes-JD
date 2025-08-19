using Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CommentsService
    {
        CommentsRepository CR = new CommentsRepository();
        public bool Insert (string DescriptionC, int RecipeID, int UserID)
        {
            if (string.IsNullOrWhiteSpace(DescriptionC))
            {
                return false;
            }
            if (DescriptionC.Length > 100)
            {
                return false;
            }
            
            CR.Insert(DescriptionC, RecipeID, UserID);

            return true;

        }
       

        public List <Comments> GetAllComments(int recipeID)
        {
            return CR.GetAllComments(recipeID);
        }
    }
}
