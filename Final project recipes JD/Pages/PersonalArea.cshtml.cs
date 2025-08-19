using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;

namespace Final_project_recipes_JD.Pages
{
    public class PersonalAreaModel : PageModel
    {
        [BindProperty]
        public required int UserID { get; set; }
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


        public string Mensagem { get; set; }
        public string MensagemTipo { get; set; }



        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            UserService service = new UserService();
            var user = service.GetUserById(userId.Value);

            if (user != null)
            {
                UserID = user.UserID;
                FirstName = user.FirstName;
                LastName = user.LastName;
                Email = user.Email;
                UserLogin = user.UserLogin;
                Password = user.Password;
            }
            return Page();
        }








        public IActionResult OnPost()
        {
            int? UserID = HttpContext.Session.GetInt32("UserID");

            if (UserID == null)
            {
                return RedirectToPage("/Login");

            }

            
            User user = new User()
            {
                UserID= UserID.Value,
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                UserLogin = UserLogin,
                Password = Password,
              };

            

            UserService userService = new UserService();
            try
            {

                if (userService.UpdatePersonalArea(user))
                {
                    Mensagem = "Your data has been updated successfully!";
                    MensagemTipo = "sucesso";
                }
            }
            catch
            {
                Mensagem = "Update Fails.No changes were made.";
                MensagemTipo = "erro";
                return Page();
            }
            return Page();
        }



        }
    
}
