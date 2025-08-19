using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;
using System.Data.SqlClient;
using System.Reflection;

namespace Final_project_recipes_JD.Pages
{
    public class RegisterModel : PageModel
    {
        public string Message { get; set; } = string.Empty;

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

        //[BindProperty]
        //public required bool IsAdmin { get; set; }

        

        public IActionResult OnPost()
        {

            User user1 = new User()
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                UserLogin = UserLogin,
                Password = Password,
                //ISadm = IsAdmin


            };


            UserService RS2 = new UserService();
            try
            {
                string errorMessage;
                if (RS2.ValidateField(user1,out errorMessage))
                {
                    TempData["SuccessMessage"] = "User registered successfully.";
                    return RedirectToPage("Login");
                }
                else
                {
                    Message = errorMessage;  
                    return Page();
                }
            }
            catch (SqlException ex)
            {
                Message = $"Database error: {ex.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                Message = $"Unexpected error: {ex.Message}";
                return Page();
            }
           
           

        }
    }
}
