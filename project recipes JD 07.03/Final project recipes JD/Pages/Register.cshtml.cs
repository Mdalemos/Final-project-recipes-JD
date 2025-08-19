using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;
using System.Reflection;

namespace Final_project_recipes_JD.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public required string FirstName { get; set; }
        [BindProperty]
        public required string LastName { get; set; }
        [BindProperty]
        public required string Email { get; set; }


        [BindProperty]

        public required string UserLogin { get; set; }

        [BindProperty]
        public required string Password { get; set; }

        [BindProperty]
        public required bool IsAdmin { get; set; }

        

        public IActionResult OnPost()
        {

            User user1 = new User()
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                UserLogin = UserLogin,
                Password = Password,
                ISadm = IsAdmin


            };


            UserService RS2 = new UserService();
            try
            {

                if (RS2.ValidateField(user1))
                {
                    return new RedirectToPageResult("Login");
                }
            }
            catch
            {
                Console.WriteLine( "Register fail");
                return Page();
            }
            return Page();
        }
    }
}
