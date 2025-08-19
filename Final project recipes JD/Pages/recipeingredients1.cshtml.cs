using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Http;
using Models;

namespace Final_project_recipes_JD.Pages
{
    public class recipeingredientsModel1 : PageModel
    {
        [BindProperty]
        public required string Title { get; set; } 

        [BindProperty]

         public required int UnitID { get; set; } 

        [BindProperty]

        public int Quantity { get; set; } 

        //[BindProperty]

        //public int RecipeID { get; set; }

       

        public void OnGet()
        {
            this.Title = HttpContext.Session.GetString("Title") ?? "";

            int? RecipeId = HttpContext.Session.GetInt32("RecipeID");

            
        }
        public IActionResult OnPostRecipeingredients1()
        {   //1
            this.Title = HttpContext.Session.GetString("Title") ?? "";
            IngredientRepository ingredientsRepository = new IngredientRepository();
            int? idIngredient = ingredientsRepository.GET(Title);

            ////2
            int? RecipeId = HttpContext.Session.GetInt32("RecipeID");
          

            if (idIngredient.HasValue)
            {
                ingredientsRepository.Add(idIngredient.Value, this.UnitID, this.Quantity, (int)RecipeId);
                return RedirectToPage("/TitleIngredients");
            }
            else
            {
                //ModelState.AddModelError("", "erro!");
                return Page();
            }
            return Page();
        }
      
        }
}

