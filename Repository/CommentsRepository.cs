using Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class CommentsRepository
    {
        private string _connectionString; //*


        
        public CommentsRepository()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();


        }
        public bool Insert(string descriptionc, int recipeId, int userId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    con.Open();

                    string query = @"
                INSERT INTO Comments (Description, RecipeID, UserID)
                VALUES (@Description, @RecipeID, @UserID)";

                    using (var command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@Description", descriptionc);
                        command.Parameters.AddWithValue("@RecipeID", recipeId);
                        command.Parameters.AddWithValue("@UserID", userId);

                        command.ExecuteNonQuery();
                    }
                    return true;
                }
            }
            catch
            {
                return false;   
            }
        }

        public List<Comments> GetAllComments(int recipeID)
        {
            List <Comments> listcomments = new List<Comments>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = ("SELECT c.Description, u.UserLogin\r\nFROM Comments c\r\nJOIN Users u ON c.UserID = u.UserID\r\nWHERE c.RecipeID = @RecipeID\r\n");

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RecipeID", recipeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Comments comentário = new Comments
                            {
                                DescriptionC = reader.GetString(0),
                                UserLogin = reader.GetString(1)
                            };
                            listcomments.Add(comentário);
                        }
                    }
                }
            }

            return listcomments;
        }
    }

}

