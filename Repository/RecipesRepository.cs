using Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public  class RecipesRepository
    {
        private string _connectionString; 

        public RecipesRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }


        //public List<Recipe> ObterReceitas()
        //{
        //    var recipes = new List<Recipe>(); // 🔹 Criamos uma lista para armazenar os resultados

        //    using (SqlConnection connection = new SqlConnection(_connectionString))
        //    {
        //        string query = "SELECT Id, Title, UserID, CategoryID, DifficultyLevel, PreparationTime, Rating, PreparationMethod FROM Recipes";
        //        SqlCommand command = new SqlCommand(query, connection);
        //        connection.Open();
        //        SqlDataReader reader = command.ExecuteReader();

        //        while (reader.Read())
        //        {
        //            recipes.Add(new Recipe
        //            {

        //                Title = reader["Title"].ToString(),
        //                UserID = Convert.ToInt32(reader["UserID"]),
        //                CategoryID = Convert.ToInt32(reader["CategoryID"]),
        //                Difficultylevel = Convert.ToInt32(reader["DifficultyLevel"]),
        //                PreparationTime = TimeSpan.Parse(reader["PreparationTime"]),

        //                Rating = Convert.ToInt32(reader["Rating"]),
        //                PreparationMethod = reader["PreparationMethod"].ToString()
        //            });
        //        }
        //    }

        //    return recipes;
        //}

        public Recipes GetByTitle(string title)
        {
            Recipes recipe = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Recipes WHERE Title COLLATE Latin1_General_CI_AS = @Title";
                    //"SELECT * FROM Recipes WHERE Title = @Title";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                   

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            recipe = new Recipes
                            {

                                Title = reader["Title"].ToString(),
                              
                                
                            };
                        }
                    }
                }
            }

            return recipe;
        }

        public void Insert(Recipes recipes)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Recipes (Title, PreparationMethod, UserID, CategoryID, PreparationTime, DifficultyID, Approved) " +
                               "VALUES (@Title, @PreparationMethod, @userID, @categoryID,@PreparationTime, @DifficultyID, 0)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", recipes.Title);
                    command.Parameters.AddWithValue("@PreparationMethod", recipes.PreparationMethod);
                    command.Parameters.AddWithValue("@UserID", recipes.UserID);
                    command.Parameters.AddWithValue("@CategoryId", recipes.CategoryID);
                    command.Parameters.AddWithValue("@PreparationTime", recipes.PreparationTime);
                    command.Parameters.AddWithValue("@DifficultyID", recipes.DifficultyID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public int? GET(string RecipeTitle)
        {
            int? RecipeID = null;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                string query = @"SELECT RecipeID FROM Recipes WHERE Title = @Title";

                if (string.IsNullOrEmpty(RecipeTitle))
                {
                    return null;
                }

               
                using (SqlCommand cmd = new SqlCommand(query, con))
                { 

                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar).Value = RecipeTitle;

                    con.Open();


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            RecipeID = reader.GetInt32(0);
                        };
                    }




                }
            }
            return RecipeID;
        }
        public Recipes GetRecipeById(int recipeID)
        {
            Recipes recipe = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = " SELECT \r\nr.RecipeID,  \r\nr.Title,  \r\nr.CategoryID,\r\nc.Description, \r\nr.DifficultyID, \r\nd.Levels,\r\nr.PreparationTime,  \r\nr.PreparationMethod, \r\nr.ImageFileName  \r\nFROM Recipes r\r\nJOIN Categorys c ON r.CategoryID = c.CategoryID JOIN Difficultylevels d ON r.DifficultyID = d.DifficultyID WHERE r.RecipeID  = @RecipeID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RecipeID", recipeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            recipe = new Recipes
                            {
                                RecipeID = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                CategoryID = reader.GetInt32(2),
                                Description = reader.GetString(3),
                                DifficultyID = reader.GetInt32(4),
                                Levels = reader.GetString(5),
                                PreparationTime = reader.GetTimeSpan(6),
                                PreparationMethod = reader.GetString(7),
                                ImageFileName = reader.IsDBNull(3) ? "default.jpg" : reader.GetString(3)
                            };
                        }
                    }
                }
            }
        

            return recipe;
        }

        public List<Recipes> GetTitleRecipes()
        {
            List<Recipes> recipes = new List<Recipes>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = "SELECT RecipeID, Title FROM Recipes WHERE Approved = 1"; 

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Recipes recipe = new Recipes
                            {
                                RecipeID = reader.GetInt32(0),
                                Title = reader.GetString(1)
                            };
                            recipes.Add(recipe);
                        }
                    }
                }
            }

            return recipes;
        }
        public List<Recipes> GetAllRecipes()
        {
            var recipes = new List<Recipes>();

            var query =
        @"SELECT 
    R.RecipeID, 
    R.UserID,  
    R.Title,
    R.PreparationTime, 
    C.Description AS CategoryDescription,
    D.Levels AS DifficultyLevel, 
    R.PreparationMethod, 
    R.Approved,  
    AI.Title AS IngredientTitle,  
    RI.Quantity, 
    U.Description AS UnitDescription 
FROM Recipes R 
INNER JOIN Categorys C ON R.CategoryID = C.CategoryID 
INNER JOIN DifficultyLevels D ON R.DifficultyID = D.DifficultyID 
INNER JOIN RecipeIngredients RI ON R.RecipeID = RI.RecipeID 
INNER JOIN AllIngredients AI ON RI.AllIngredientID = AI.AllIngredientsID 
INNER JOIN UnitsOfMeasurement U ON RI.UnitID = U.UnitID;";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    var lookup = new Dictionary<int, Recipes>();

                    while (reader.Read())
                    {
                        int recipeId = reader.GetInt32(0);

                        if (!lookup.ContainsKey(recipeId))
                        {
                            lookup[recipeId] = new Recipes
                            {
                                RecipeID = recipeId,
                                UserID = reader.GetInt32(1),
                                Title = reader.GetString(2),
                                PreparationTime = reader.GetTimeSpan(3),
                                Description = reader.GetString(4),   // CategoryDescription
                                Levels = reader.GetString(5),        // DifficultyLevel
                                PreparationMethod = reader.GetString(6),
                                Approved = reader.GetBoolean(7),
                                Recipeingredients = new List<Recipeingredients>()
                            };
                        }

                        lookup[recipeId].Recipeingredients.Add(new Recipeingredients
                        {
                            Title = reader.GetString(8),
                            Quantity = reader.IsDBNull(9) ? 0 : reader.GetInt32(9),
                            UnitDescription = reader.GetString(10)
                        });
                    }

                    recipes = lookup.Values.ToList();
                }
            }

            return recipes;
        }
        public void ToggleRecipeStatus(int recipeID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "Update Recipes SET approved = ~approved WHERE RecipeID = @RecipeID";

                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@RecipeID", recipeID);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public List<Recipes> GetAprovedRecipesByUser(int userID)
        {
            List<Recipes> recipesList = new List<Recipes>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Recipes WHERE userID = @userID AND Approved = 1 ORDER BY RecipeID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Recipes recipe = new Recipes
                            {
                                RecipeID = Convert.ToInt32(reader["RecipeID"]),
                                Title = reader["Title"].ToString(),
                                PreparationMethod = reader["PreparationMethod"].ToString(),
                                PreparationTime = (TimeSpan)reader["PreparationTime"],
                                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                                DifficultyID = Convert.ToInt32(reader["DifficultyID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                Approved = (bool)reader["Approved"]

                            };

                            recipesList.Add(recipe);
                        }
                    }
                }
            }

            return recipesList;
        }
        public List<Recipes> GetNotAprovedRecipesByUser(int userID)
        {
            List<Recipes> recipesList = new List<Recipes>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Recipes WHERE userID = @userID AND Approved = 0 ORDER BY RecipeID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Recipes recipe = new Recipes
                            {
                                RecipeID = Convert.ToInt32(reader["RecipeID"]),
                                Title = reader["Title"].ToString(),
                                PreparationMethod = reader["PreparationMethod"].ToString(),
                                PreparationTime = (TimeSpan)reader["PreparationTime"],
                                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                                DifficultyID = Convert.ToInt32(reader["DifficultyID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                Approved = (bool)reader["Approved"]

                            };

                            recipesList.Add(recipe);
                        }
                    }
                }
            }

            return recipesList;
        }

    }

}


