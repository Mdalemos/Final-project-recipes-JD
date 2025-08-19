using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services;
using static Services.IngredientService;

namespace Final_project_recipes_JD.Pages.admsettings
{
    public class AddDifficultyLevelModel : PageModel
    {
        public void OnGet()
        {
        }

        [BindProperty]
        public required string Levels { get; set; }


        [BindProperty]
        public string ErrorMessage { get; set; }

        public string? SuccessMessage { get; set; }
        public IActionResult OnPost()
        {
            DifficultylevelsService CS1 = new DifficultylevelsService();
            ResutadoOperacao resultado = CS1.ValidateDifficultylevels(this.Levels);

            if (!resultado.Sucesso)
            {

                ErrorMessage = resultado.Mensagem;

                return Page();
            }
            else
            {

                SuccessMessage = "Difficulty levels successfully added!";
                return Page();
            }
        }
    }
}
