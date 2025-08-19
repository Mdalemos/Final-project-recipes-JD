using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;

namespace Final_project_recipes_JD.Pages
{
    public class sendrecipeModel : PageModel
    {
        public List<Recipes> MyAprovedRecipes { get; set; }

        public List<Recipes> MyNotAprovedRecipes { get; set; }

        public bool ShowSuccessMessage { get; set; }

        public IActionResult OnGet(bool? success)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            ShowSuccessMessage = success == true;
            RecipesService recipesService = new RecipesService();
            MyAprovedRecipes = recipesService.GetAprovedRecipesByUser(userId.Value);
            MyNotAprovedRecipes = recipesService.GetNotAprovedRecipesByUser(userId.Value);
            return Page();
        }
    }
}

