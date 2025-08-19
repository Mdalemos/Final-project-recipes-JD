using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;

namespace Final_project_recipes_JD.Pages
{
    public class RecipeCardModel : PageModel
    {
        public List<Recipes> TitleRecipes { get; set; }
        public void OnGet()
        {
            RecipesService recipesService = new RecipesService();
            TitleRecipes = recipesService.GetTitleRecipes();
        }
    }
}
