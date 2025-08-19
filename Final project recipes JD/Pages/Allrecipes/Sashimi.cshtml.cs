using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace Final_project_recipes_JD.Pages.Allrecipes
{
    public class SashimiModel : PageModel
    {
        public required string Recipe { get; set; }

        public int RecipeID { get; set; }
        public void OnGet(int RecipeID)
        {
            RecipeID = 5;
            RecipesRepository RR = new RecipesRepository();
            //Recipe = RR.GETRecipebyID(RecipeID);
        }
    }
}
