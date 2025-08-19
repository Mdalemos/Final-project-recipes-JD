using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services;
using static Services.IngredientService;

namespace Final_project_recipes_JD.Pages.admsettings
{
    public class AddCategoryModel : PageModel
    {
        public void OnGet()
        {
        }

        [BindProperty]
        public required string Description { get; set; }


        [BindProperty]
        public string ErrorMessage { get; set; }

        public string? SuccessMessage { get; set; }
        public IActionResult OnPost()
        {
            CategorysService CS1 = new CategorysService();
            ResutadoOperacao resultado = CS1.ValidateCategory(this.Description);

            if (!resultado.Sucesso)
            {

                ErrorMessage = resultado.Mensagem;
                
                return Page();
            }
            else
            {

                SuccessMessage = "category successfully added!";
                return Page();
            }




        }
    }
}
