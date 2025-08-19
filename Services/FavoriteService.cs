using Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class FavoriteService
    {

        FavoriteRespository favoriteRespository = new FavoriteRespository();
        public bool RemoveFavorite(int userId, int RecipeID)
        {
            favoriteRespository.RemoveFavorite(userId, RecipeID);
            return true;


        }
        public bool AddFavorite(int userId, int RecipeID)
        {
            favoriteRespository.AddFavorite(userId, RecipeID);
            return true;
        }
        public bool IsFavorite(int userId, int RecipeID)
        {
            //verificação:
            //if (userId <= 0 || RecipeID <= 0)
            //{
            //    return false;
            //}
            return favoriteRespository.IsFavorite(userId, RecipeID);
            
        }
        public List<Favorite> GET (int UserID)
        {
            FavoriteRespository favoriterepository = new FavoriteRespository();
            return favoriterepository.GET(UserID);
        }

    }
}
