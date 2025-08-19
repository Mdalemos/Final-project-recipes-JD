using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services;
using static Services.IngredientService;

namespace Final_project_recipes_JD.Pages.admsettings
{
    public class AdmAddIngredientModel : PageModel
    {
        

        [BindProperty]
        public required string Title { get; set; }


        [BindProperty]
        public string ErrorMessage { get; set; }

        public string? SuccessMessage { get; set; }
        public IActionResult OnPost()
        {
            IngredientService IS1 = new IngredientService();
            ResutadoOperacao resultado = IS1.ValidateIngredient(this.Title);

            if (!resultado.Sucesso)
            {

                ErrorMessage = resultado.Mensagem;
                //HttpContext.Session.SetString("Title", Title);
                return Page();
            }
            else
            {

                SuccessMessage = "Ingredient successfully added!";
                return Page();
            }



            
        }
    }

}
