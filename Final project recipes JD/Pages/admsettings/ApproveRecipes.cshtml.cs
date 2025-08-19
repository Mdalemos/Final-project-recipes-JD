using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Repository;
using Services;

namespace Final_project_recipes_JD.Pages.admsettings
{
    public class ApproveRecipesModel : PageModel
    {
        
        public List<Recipes> Recipes { get; set; } = new List<Recipes>();
        public void OnGet()
        {
            RecipesService recipesService = new RecipesService();
            var lista = recipesService.GetAllRecipes();
            if (lista != null)
                Recipes = lista;
            else
                Recipes = new List<Recipes>();

        }
        

        public IActionResult OnPostToggleRecipeStatus(int recipeID)
        {
            RecipesService recipesService = new RecipesService();
            recipesService.ToggleRecipeStatus(recipeID);
            return RedirectToPage();
        }
    }
}
