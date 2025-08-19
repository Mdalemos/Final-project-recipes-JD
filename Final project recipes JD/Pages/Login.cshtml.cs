using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Repository;
using Services;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Http;
using Models;

namespace Final_project_recipes_JD.Pages
{
    public class LoginModel : PageModel
    {

        public bool ISadm { get; set; }

        [BindProperty]

        public required string UserLogin { get; set; }

        [BindProperty]
        public required string Password { get; set; }

        public IActionResult OnPost()
        {
            UserService RS1 = new UserService();
            if (RS1.CheckUserLoginPassword( this.UserLogin,this.Password))
            {
                int userID = RS1.UserId (UserLogin, Password);
                HttpContext.Session.SetInt32("UserID", userID);
                
                return new RedirectToPageResult("/Menu");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password or user blocked. Please try again.");
                return Page();
               
            }
        }
    }
}
