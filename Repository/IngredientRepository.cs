using Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Intrinsics.X86;

namespace Repository
{
    public class IngredientRepository
    {
        private string _connectionString; //*

        public IngredientRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();


        }

        public void Insert(string Title)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Allingredients (Title) 
                             VALUES (@Title)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;

                        con.Open();
                        cmd.ExecuteNonQuery();


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        public int GET(string Title)
        {
            int? idIngrediente = null;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                string query = @"SELECT * FROM Allingredients WHERE Title = @Title";



                using (SqlCommand cmd = new SqlCommand(query, con))
                { 

                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;

                    con.Open();


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            idIngrediente = reader.GetInt32(0);
                        };
                    }




                }
            }
            return (int)idIngrediente;
        }
        public void Add(int idIngredient, int UnitID, int Quantity, int RecipeID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Recipeingredients (AllingredientID, UnitID, Quantity, RecipeID) 
                                                        VALUES (@AllingredientID, @UnitID, @Quantity, @RecipeID)"
;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.Add("@AllingredientID", SqlDbType.Int).Value = idIngredient;
                        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                        cmd.Parameters.Add("@UnitID", SqlDbType.Int).Value = UnitID;
                        cmd.Parameters.Add("@RecipeID", SqlDbType.Int).Value = RecipeID;

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"Rows affected: {rowsAffected}");

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        public List<ingredient> GETALL()
        {
            var ingredients = new List<ingredient>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                string query = @"SELECT Title FROM Allingredients";



                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ingredients.Add(new ingredient
                            {
                                Title = reader.GetString(0),

                            });


                        }
                    }




                }
            }
            return ingredients;
        }

        public TitleIngredients GetByTitle(string title)
        {
            TitleIngredients titleIngredients = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Allingredients WHERE Title COLLATE Latin1_General_CI_AS = @Title";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            titleIngredients = new TitleIngredients
                            {

                                Title = reader["Title"].ToString(),

                                
                            };
                        }
                    }
                }
            }

            return titleIngredients;
        }

        //public List<Recipeingredients> GetIngredientsByRecipeId(int recipeId)
        //{
        //    List<Recipeingredients> recipeingredients = new List<Recipeingredients>();

        //    using (SqlConnection conn = new SqlConnection(_connectionString))
        //    {
        //        conn.Open();

        //        string sql = "SELECT AllingredientID, UnitID, Quantity, RecipeID FROM RecipeIngredients WHERE RecipeID = @RecipeID";

        //        using (SqlCommand cmd = new SqlCommand(sql, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@RecipeID", recipeId);

        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    recipeingredients.Add(new Recipeingredients
        //                    {
        //                        AllingredientID = reader.GetInt32(0),
        //                        UnitID = reader.GetInt32(1),
        //                        Quantity = reader.GetInt32(2),
        //                        RecipeID = reader.GetInt32(3)
        //                    });
        //                }
        //            }
        //        }
        //    }

        //    return recipeingredients;
        //}

        public List<Recipeingredients> GetIngredients(int recipeId)
        {
            var ingredientes = new List<Recipeingredients>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
              SELECT 
                ai.Title, 
                ri.Quantity,
                u.Description AS UnitDescription
                FROM RecipeIngredients ri
               JOIN AllIngredients ai ON ri.AllingredientID = ai.AllIngredientsID
             JOIN UnitsOfMeasurement u ON ri.UnitID = u.UnitID
                WHERE ri.RecipeID = @RecipeID";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RecipeID", recipeId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ingredientes.Add(new Recipeingredients
                            {
                                Title = reader["Title"].ToString(),
                                UnitDescription = reader["UnitDescription"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"])
                            });
                        }
                    }
                }
            }

            return ingredientes;
        }
    }

}




