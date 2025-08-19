using Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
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

        public object RecipeID { get; private set; }

        public string GETRecipebyID(int RecipeID)
        {
           string  recipeInfo = null;
            string recipeInfo2 = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT * FROM Recipes WHERE RecipeID = @RecipeID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                { //add os parametros para consulta
                    cmd.Parameters.AddWithValue("@RecipeId", SqlDbType.Int).Value = RecipeID;
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    { //se houver ao menos um resultado, o usuario existe
                        if (reader.Read())
                        {
                           
                            return recipeInfo = $"{reader["Title"]} \n - {reader["CategoryID"]} \n - " +
                                          $"{reader["Difficultylevel"]} \n - {reader["PreparationTime"]} \n- " +
                                          $"{reader["Rating"]} \n - {reader["PreparationMethod"]}";

                           
                        }
                        
                    }



                }
            }
            return recipeInfo;
            
        }

    }
}
