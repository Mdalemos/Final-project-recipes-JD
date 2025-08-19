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
    public class FavoriteRespository
    {
        private string _connectionString; //*

        

        public FavoriteRespository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }

        public void RemoveFavorite(int userId, int recipeId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Favorites WHERE UserID = @UserID AND RecipeID = @RecipeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@RecipeID", recipeId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void AddFavorite(int userId, int recipeId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Favorites (UserID, RecipeID) VALUES (@UserID, @RecipeID)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@RecipeID", recipeId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public bool IsFavorite(int userId, int recipeId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Favorites WHERE UserID = @UserID AND RecipeID = @RecipeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@RecipeID", recipeId);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public List<Favorite> GET(int UserID)
        {
             List<Favorite> listfavorite = new List<Favorite>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                

                string query = @"SELECT r.RecipeID, r.Title
                              FROM Favorites f
                               INNER JOIN Recipes r ON f.RecipeID = r.RecipeID
                                 WHERE f.UserID = @UserID;";


                using (SqlCommand cmd = new SqlCommand(query, con))
                { 

                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

                    con.Open();


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Favorite favorite = new Favorite();
                            {
                                favorite.RecipeID = reader.GetInt32(0);
                                favorite.Title = reader.GetString(1);
                            } listfavorite.Add(favorite);
                        };
                    }




                }
            }
            return listfavorite;
        }
    }
}

