using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Repository;
using Services;
using System.Data.SqlClient;
using System;

namespace Final_project_recipes_JD.Pages.admsettings
{
    public class UserManagementModel : PageModel
    {
        
       
            public List<User> Users { get; set; }

            public void OnGet()
            {
                UserService US1 = new UserService();
                Users = US1.GetAllUsers();
            }

        public IActionResult OnPostToggleStatus(int userID)
        {
            UserService US1 = new UserService();
            US1.ToggleAccountStatus(userID);
            return RedirectToPage(); 
        }
    }

}
