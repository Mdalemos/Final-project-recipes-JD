using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;
using Services;
namespace Final_project_recipes_JD.Pages
{
    public class RecipesModel : PageModel
    {
        [BindProperty]

        public string Title { get; set; }
        [BindProperty]

        public string UserID { get; set; }

        [BindProperty]

        public string CategoryID{ get; set; }

        [BindProperty]

        public string Difficultylevel { get; set; }

        [BindProperty]

        public string PreparationTime { get; set; }

        [BindProperty]

        public string Rating { get; set; }

        [BindProperty]

        public string PreparationMethod { get; set; }




       

      

    }

  
}
