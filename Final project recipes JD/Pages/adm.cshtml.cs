using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services;

namespace Final_project_recipes_JD.Pages
{
    public class admModel : PageModel
    {
        public bool Isadm { get; set; }
        public string Message { get; set; }
        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                
                return RedirectToPage("/Login");
            }

            
            UserService userService = new UserService();
            Isadm = userService.IsUserAdm(userId.Value);

            if (!Isadm)
            {
                
                Message = "You're not an administrator.";
               
            }

            return Page(); 
        }
    }

}

