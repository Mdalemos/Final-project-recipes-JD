using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace Final_project_recipes_JD.Pages.Allrecipes
{
    public class TemakiModel : PageModel
    {
        [BindProperty]

        public string Title { get; set; }
        [BindProperty]

        public string UserID { get; set; }

        [BindProperty]

        public string CategoryID { get; set; }

        [BindProperty]

        public string Difficultylevel { get; set; }

        [BindProperty]

        public string PreparationTime { get; set; }

        [BindProperty]

        public string Rating { get; set; }

        [BindProperty]

        public string PreparationMethod { get; set; }
        public required string Recipe { get; set; }

        public int RecipeID { get; set; }

        
        public void OnGet(int RecipeID)
        {
            RecipeID = 1;
            RecipesRepository RR = new RecipesRepository();
            //Recipe = RR.GETRecipebyID(RecipeID);
        }
    }
}
