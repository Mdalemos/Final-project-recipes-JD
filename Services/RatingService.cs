using Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class RatingService
    {
        RatingRepository ratingRepository = new RatingRepository();
        public bool AddRating(int UserId,int RecipeID, int Classification)
        {
            return ratingRepository.AddRating(UserId,RecipeID,Classification);
            
        }
        public double GetAverageRatingByRecipe (int RecipeID)
        {
            return ratingRepository.GetAverageRatingByRecipe(RecipeID);
        }
    }
}
