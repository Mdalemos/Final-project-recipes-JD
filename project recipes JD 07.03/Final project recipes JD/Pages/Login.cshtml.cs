using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Repository;
using Services;

namespace Final_project_recipes_JD.Pages
{
    public class PersonalAreaModel : PageModel
    {
        

        [BindProperty]

        public required string UserLogin { get; set; }

        [BindProperty]
        public required string Password { get; set; }

        public IActionResult OnPost()
        {
            UserService RS1 = new UserService();
            if (RS1.CheckUserLoginPassword( this.UserLogin,this.Password))
            {
                return new RedirectToPageResult("Recipes");
            }
            else
            {
                Console.WriteLine("Try again");
                return Page();
            }
        }
    }
}
