using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;
using System.Net;

namespace Final_project_recipes_JD.Pages
{
    
    public class FavoritesModel : PageModel
    {

        [BindProperty]
       public int RecipeID { get; set; }


        [BindProperty]
        public bool IsFavorited { get; set; }

        public List<Favorite>favoriteList { get; set; }
        public void OnGet()
        {
            
            int? UserID = HttpContext.Session.GetInt32("UserID");
            FavoriteService favoriteService = new FavoriteService();

            if (UserID != null)
            {
                favoriteList = favoriteService.GET(UserID.Value);
            }
            else
            {
                RedirectToPage("/Login");
            }

            this.RecipeID = RecipeID;

            if (RecipeID > 0)
            {
                if (UserID != null)
                {
                    FavoriteService favService = new FavoriteService();
                    IsFavorited = favService.IsFavorite(UserID.Value, RecipeID);
                }


            }


        }


        public IActionResult OnPostRemoveFavorite(int RecipeID)
        {


            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToPage("/Login");

            FavoriteService favService = new FavoriteService();

            favService.RemoveFavorite(userId.Value, RecipeID);

            return RedirectToPage();
        }


    }
}


