using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Models
{
    public class Recipes 
    {

        public int RecipeID { get; set; }
        public string Title { get; set; }
    
        public int UserID { get; set; }

        public int CategoryID { get; set; }

        public int DifficultyID { get; set; }
        
        public TimeSpan PreparationTime { get; set; }

        public  string PreparationMethod { get; set; }
        public string Description { get; set; }
        public string Levels { get; set; }

        public bool Approved { get; set; }

        public string ImageFileName { get; set; }

        

        public List<Recipeingredients> Recipeingredients { get; set; } = new();

        public Recipes() { }

        public Recipes (string title, int userID, int categoryID, int difficultyID, TimeSpan preparationTime, string preparationMethod)
        {
            Title = title;
            UserID = userID;
            CategoryID = categoryID;
            DifficultyID = difficultyID;
            PreparationTime = preparationTime;
            PreparationMethod = preparationMethod;
        }

        public Recipes(int recipeID, string title, int userID, int categoryID, int difficultyID, TimeSpan preparationTime, string preparationMethod, string description, string levels, bool approved)
        {
            RecipeID = recipeID;
            Title = title;
            UserID = userID;
            CategoryID = categoryID;
            DifficultyID = difficultyID;
            PreparationTime = preparationTime;
            PreparationMethod = preparationMethod;
            Description = description;
            Levels = levels;
            Approved = approved;
        }

        public Recipes(int recipeID, string title, int userID, int categoryID, int difficultyID, TimeSpan preparationTime, string preparationMethod, string description, string levels, bool approved, string imageFileName)
        {
            RecipeID = recipeID;
            Title = title;
            UserID = userID;
            CategoryID = categoryID;
            DifficultyID = difficultyID;
            PreparationTime = preparationTime;
            PreparationMethod = preparationMethod;
            Description = description;
            Levels = levels;
            Approved = approved;
            ImageFileName = imageFileName;
        }

    }
}
