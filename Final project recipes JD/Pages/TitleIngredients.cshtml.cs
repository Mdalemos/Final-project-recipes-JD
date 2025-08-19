using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;
using Services;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Http;
using Models;

namespace Final_project_recipes_JD.Pages
{
    public class TitleIngredientsModel : PageModel
    {
        [BindProperty]
        public required string Title { get; set; }

        public List<ingredient> Ingredient { get; set; } = new();

        [BindProperty]
        public int AllingredientsID { get; set; }

        public List<Recipeingredients> RecipeIngredientsList { get; set; }


        public void OnGet()
        {
            LoadIngredients();
            

        int? RecipeId = HttpContext.Session.GetInt32("RecipeID");

            if (RecipeId.HasValue)
            {
                IngredientRepository ingredientsRepository = new IngredientRepository();
                RecipeIngredientsList = ingredientsRepository.GetIngredients(RecipeId.Value);
            }
            else
            {
                RecipeIngredientsList = new List<Recipeingredients>();
            }
        }


        public IActionResult OnPost()
        {
            TitleingredientService IS1 = new TitleingredientService();
           

            if (IS1.ValidateIngredient(Title))
            {

               
                HttpContext.Session.SetString("Title",Title);
               

                return new RedirectToPageResult("recipeingredients1");
            }
            else
            {
                Console.WriteLine("Try again");
                return Page();
            }

           

        }

        private void LoadIngredients()
        {
            IngredientRepository ingredientRepository = new IngredientRepository();
            Ingredient = ingredientRepository.GETALL();
        }

    }

    }

    

