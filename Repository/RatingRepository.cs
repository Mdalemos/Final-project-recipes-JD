using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Repository
{
    public class RatingRepository
    {
        private string _connectionString;

        public RatingRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }
        public bool AddRating(int UserId, int RecipeID, int Classification)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Rating (UserID, RecipeID, Classification) VALUES (@UserID, @RecipeID, @Rating)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserId);
                        cmd.Parameters.AddWithValue("@RecipeID", RecipeID);
                        cmd.Parameters.AddWithValue("@Rating", Classification);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0; ;
                    }
                }
            }
            catch (Exception ex)
            {
               return false;
            }
        }
        public double GetAverageRatingByRecipe(int RecipeID)
        {
            double averageRating = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT AVG(CAST(Classification AS FLOAT)) FROM Rating WHERE RecipeID = @RecipeID GROUP BY RecipeID;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RecipeID", RecipeID);

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        averageRating = Convert.ToDouble(result);
                    }
                }
            }

            return averageRating;
        }

    }
}
