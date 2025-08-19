using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using static Services.RecipesService;

namespace Final_project_recipes_JD.Pages
{

    public class AddrecipeModel : PageModel
    {
        
        public CategorysService service = new CategorysService();
        public List<Categorys> CategoriesList { get; set; } = new();
        public List<Difficultylevels> DifficultylevelsList { get; set; } = new();


        [BindProperty]
        public required string RecipeTitle { get; set; }

        [BindProperty]
        public int CategoryID { get; set; }


        [BindProperty]
        
        public int DifficultyID {  get; set; }

        [BindProperty]
        [DataType(DataType.Time)]
        public TimeSpan PreparationTime { get; set; }

        [BindProperty]

        public required string PreparationMethod { get; set; }

        [BindProperty]
        public string ErrorMessage { get; set; }
        public IActionResult OnGet()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
         
            LoadCategories();
            LoadDifficultylevels();
            return Page();

            
        }
        public IActionResult OnPost()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            int userIdSave= userID.Value;

            Recipes recipes = new Recipes
            {
                Title = RecipeTitle,
                UserID = userIdSave,
                CategoryID = CategoryID,
                DifficultyID = DifficultyID,
                PreparationTime = PreparationTime,
                PreparationMethod= PreparationMethod

            };

            RecipesService recipesService = new RecipesService();
            ResultadoOperacao resultado = recipesService.Insert(recipes);

            if (!resultado.Sucesso)
            {
                ErrorMessage = resultado.Mensagem;
                LoadCategories();
                LoadDifficultylevels();
                return Page();
            }
           
            LoadCategories();
            LoadDifficultylevels();

            RecipesRepository recipesRepository = new RecipesRepository();
            int? RecipeID = recipesRepository.GET(this.RecipeTitle);

            if (RecipeID.HasValue)
            {
                HttpContext.Session.SetInt32("RecipeID", RecipeID.Value);
            }

            return new RedirectToPageResult("/TitleIngredients");
        }

       
        private void LoadCategories()
        {
            CategorysService categoriesService = new CategorysService();
            CategoriesList = categoriesService.CategoryList();
        }

        private void LoadDifficultylevels()
        {
            DifficultylevelsService difficultylevelsService = new DifficultylevelsService();
            DifficultylevelsList = difficultylevelsService.DifficultylevelsList();
        }

    }
}
